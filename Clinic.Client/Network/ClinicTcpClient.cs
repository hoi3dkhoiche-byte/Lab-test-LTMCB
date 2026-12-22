using System.Collections.Concurrent;
using System.Net.Sockets;
using Clinic.Protocol.Framing;
using Clinic.Protocol.Messages;
using Clinic.Protocol.Models;

namespace Clinic.Client.Network;

public sealed class ClinicTcpClient : IAsyncDisposable
{
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private readonly ConcurrentDictionary<string, TaskCompletionSource<ProtocolMessage>> _pendingRequests = new();
    private readonly ConcurrentDictionary<Guid, ActiveDownload> _activeDownloads = new();
    private readonly ConcurrentDictionary<string, Guid> _fileIdToTransferId = new();

    private CancellationTokenSource? _lifeCts;
    private Task? _connectionLoopTask;
    private TcpClient? _tcpClient;
    private NetworkStream? _stream;
    private long _lastActivityUtcTicks;
    private ConnectionState _state = ConnectionState.Disconnected;

    public string Host { get; }
    public int Port { get; }
    public string StationRole { get; }
    public string StationId { get; }
    public ConnectionState State => _state;

    public event Action<ConnectionState, string>? ConnectionStateChanged;
    public event Action<ProtocolMessage>? PushReceived;
    public event Action<ClinicStateSnapshotDto>? StateSynced;

    public ClinicTcpClient(string host, int port, string stationRole, string? stationId = null)
    {
        Host = string.IsNullOrWhiteSpace(host) ? "127.0.0.1" : host.Trim();
        Port = port;
        StationRole = stationRole;
        StationId = stationId ?? $"{stationRole}-{Environment.MachineName}-{Guid.NewGuid():N}"[..Math.Min(32, $"{stationRole}-{Environment.MachineName}-{Guid.NewGuid():N}".Length)];
    }

    public void Start()
    {
        if (_lifeCts is not null)
            return;

        _lifeCts = new CancellationTokenSource();
        _connectionLoopTask = Task.Run(() => ConnectionLoopAsync(_lifeCts.Token));
    }

    private void SetState(ConnectionState newState, string detail)
    {
        _state = newState;
        ConnectionStateChanged?.Invoke(newState, detail);
    }

    private async Task ConnectionLoopAsync(CancellationToken ct)
    {
        var hasConnectedBefore = false;

        while (!ct.IsCancellationRequested)
        {
            SetState(hasConnectedBefore ? ConnectionState.Reconnecting : ConnectionState.Connecting,
                $"{Host}:{Port}");

            TcpClient? client = null;
            using var sessionCts = CancellationTokenSource.CreateLinkedTokenSource(ct);

            try
            {
                client = new TcpClient { NoDelay = true };
                await client.ConnectAsync(Host, Port, sessionCts.Token).ConfigureAwait(false);
                var stream = client.GetStream();

                _tcpClient = client;
                _stream = stream;
                Volatile.Write(ref _lastActivityUtcTicks, DateTime.UtcNow.Ticks);
                hasConnectedBefore = true;

                var readTask = Task.Run(async () =>
                {
                    try
                    {
                        await ReadLoopAsync(stream, sessionCts.Token).ConfigureAwait(false);
                    }
                    finally
                    {
                        sessionCts.Cancel();
                    }
                }, sessionCts.Token);
                var heartbeatTask = Task.Run(() => HeartbeatLoopAsync(sessionCts.Token), sessionCts.Token);

                try
                {
                    // D4/D5: Complete AUTH_STATION + SYNC_STATE before announcing Connected
                    // so retry queues never race ahead of station authentication.
                    await AuthenticateAndSyncAsync(sessionCts.Token).ConfigureAwait(false);

                    SetState(ConnectionState.Connected, $"{Host}:{Port}");

                    await Task.WhenAny(readTask, heartbeatTask).ConfigureAwait(false);
                }
                finally
                {
                    sessionCts.Cancel();
                    CloseCurrentSocket(client);
                    if (!ct.IsCancellationRequested)
                    {
                        _state = ConnectionState.Reconnecting;
                    }
                    FailAllPending("Mất kết nối tới máy chủ TCP.");
                    try { await Task.WhenAll(readTask, heartbeatTask).ConfigureAwait(false); } catch { }
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch
            {
                // Will retry after short delay.
            }
            finally
            {
                CloseCurrentSocket(client);
                FailAllPending("Mất kết nối tới máy chủ TCP.");
            }

            if (!ct.IsCancellationRequested)
            {
                SetState(ConnectionState.Reconnecting, $"{Host}:{Port}");
                try
                {
                    await Task.Delay(1500, ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        SetState(ConnectionState.Disconnected, $"{Host}:{Port}");
    }

    private async Task AuthenticateAndSyncAsync(CancellationToken ct)
    {
        var authRes = await SendRequestCoreAsync<AuthStationRequest, AuthStationResponse>(
            ProtocolActions.AuthStation,
            new AuthStationRequest { Role = StationRole, StationId = StationId },
            idempotencyKey: null,
            timeout: TimeSpan.FromSeconds(5),
            requireConnectedState: false,
            ct: ct).ConfigureAwait(false);

        if (!authRes.Ok)
            throw new IOException($"AUTH_STATION failed: {authRes.ErrorMessage}");

        var syncRes = await SendRequestCoreAsync<object, ClinicStateSnapshotDto>(
            ProtocolActions.SyncState,
            new { },
            idempotencyKey: null,
            timeout: TimeSpan.FromSeconds(6),
            requireConnectedState: false,
            ct: ct).ConfigureAwait(false);

        if (!syncRes.Ok)
            throw new IOException($"SYNC_STATE failed: {syncRes.ErrorMessage}");

        if (syncRes.Data is not null)
        {
            StateSynced?.Invoke(syncRes.Data);
        }
    }

    public async Task<ApiResult<ClinicStateSnapshotDto>> SyncStateAsync(CancellationToken ct = default)
    {
        var res = await SendRequestAsync<object, ClinicStateSnapshotDto>(
            ProtocolActions.SyncState,
            new { },
            timeout: TimeSpan.FromSeconds(6),
            ct: ct).ConfigureAwait(false);

        if (res.Ok && res.Data is not null)
        {
            StateSynced?.Invoke(res.Data);
        }

        return res;
    }

    private async Task HeartbeatLoopAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
        {
            var lastTicks = Volatile.Read(ref _lastActivityUtcTicks);
            var elapsed = DateTime.UtcNow - new DateTime(lastTicks, DateTimeKind.Utc);
            if (elapsed > TimeSpan.FromSeconds(12))
            {
                throw new TimeoutException("Server heartbeat timeout.");
            }

            await SendRawFrameAsync(FrameType.Ping, ReadOnlyMemory<byte>.Empty, ct).ConfigureAwait(false);
        }
    }

    private async Task ReadLoopAsync(NetworkStream stream, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var frame = await FrameCodec.ReadFrameAsync(stream, ct).ConfigureAwait(false);
            if (frame is null)
                break;

            Volatile.Write(ref _lastActivityUtcTicks, DateTime.UtcNow.Ticks);

            switch (frame.Value.Type)
            {
                case FrameType.Ping:
                    _ = SendRawFrameAsync(FrameType.Pong, ReadOnlyMemory<byte>.Empty, ct);
                    break;

                case FrameType.Pong:
                    break;

                case FrameType.BinaryChunk:
                    HandleBinaryChunk(frame.Value.Payload);
                    break;

                case FrameType.Json:
                    var msg = ProtocolMessage.FromUtf8Bytes(frame.Value.Payload);
                    HandleJsonMessage(msg);
                    break;
            }
        }
    }

    private void HandleJsonMessage(ProtocolMessage msg)
    {
        if (msg.Type == MessageTypes.Response && msg.CorrelationId is not null)
        {
            if (_pendingRequests.TryRemove(msg.CorrelationId, out var tcs))
            {
                tcs.TrySetResult(msg);
            }
            return;
        }

        if (msg.Type == MessageTypes.Push)
        {
            if (msg.Action == ProtocolActions.FileDownloadStart)
            {
                var start = msg.GetData<FileDownloadStartPush>();
                if (start is not null && Guid.TryParse(start.TransferId, out var tid))
                {
                    if (_activeDownloads.TryGetValue(tid, out var dl))
                    {
                        dl.ExpectedSha256 = start.Sha256;
                        dl.ExpectedSize = start.FileSize;
                    }
                    else if (_fileIdToTransferId.TryGetValue(start.FileId, out var mappedTid) &&
                             _activeDownloads.TryGetValue(mappedTid, out var mappedDl))
                    {
                        mappedDl.ExpectedSha256 = start.Sha256;
                        mappedDl.ExpectedSize = start.FileSize;
                        if (mappedDl.TrySetServerTransferId(tid))
                        {
                            _activeDownloads[tid] = mappedDl;
                        }
                    }
                }
                return;
            }

            if (msg.Action == ProtocolActions.FileDownloadEnd)
            {
                var end = msg.GetData<FileDownloadEndPush>();
                if (end is not null && Guid.TryParse(end.TransferId, out var tid) &&
                    _activeDownloads.TryGetValue(tid, out var dl))
                {
                    dl.Complete();
                }
                return;
            }

            if (msg.Action is ProtocolActions.PushStateUpdated or ProtocolActions.PushQueueUpdated)
            {
                var snapshot = msg.GetData<ClinicStateSnapshotDto>();
                if (snapshot is not null)
                {
                    StateSynced?.Invoke(snapshot);
                }
            }

            PushReceived?.Invoke(msg);
        }
    }

    private void HandleBinaryChunk(byte[] payload)
    {
        var (transferId, _, data) = BinaryChunkFrame.Unpack(payload);
        if (_activeDownloads.TryGetValue(transferId, out var dl))
        {
            dl.WriteChunk(data.Span);
        }
    }

    public Task<ApiResult<TResp>> SendRequestAsync<TReq, TResp>(
        string action,
        TReq payload,
        string? idempotencyKey = null,
        TimeSpan? timeout = null,
        CancellationToken ct = default)
    {
        return SendRequestCoreAsync<TReq, TResp>(
            action,
            payload,
            idempotencyKey,
            timeout,
            requireConnectedState: true,
            ct);
    }

    private async Task<ApiResult<TResp>> SendRequestCoreAsync<TReq, TResp>(
        string action,
        TReq payload,
        string? idempotencyKey,
        TimeSpan? timeout,
        bool requireConnectedState,
        CancellationToken ct)
    {
        var stream = _stream;
        if (stream is null || (requireConnectedState && _state != ConnectionState.Connected))
        {
            return ApiResult<TResp>.Failure("NOT_CONNECTED", "Chưa kết nối tới máy chủ TCP.", isNetworkError: true);
        }

        var request = ProtocolMessage.CreateRequest(action, payload, idempotencyKey);
        var tcs = new TaskCompletionSource<ProtocolMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingRequests[request.CorrelationId!] = tcs;

        try
        {
            await SendRawFrameAsync(FrameType.Json, request.ToUtf8Bytes(), ct).ConfigureAwait(false);

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(timeout ?? TimeSpan.FromSeconds(10));
            using var reg = timeoutCts.Token.Register(() =>
                tcs.TrySetCanceled(timeoutCts.Token));

            var response = await tcs.Task.ConfigureAwait(false);
            if (!response.Ok)
            {
                return ApiResult<TResp>.Failure(response.ErrorCode, response.ErrorMessage ?? "Máy chủ từ chối yêu cầu.");
            }

            return ApiResult<TResp>.Success(response.GetData<TResp>());
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApiResult<TResp>.Failure("TIMEOUT", "Quá thời gian chờ phản hồi từ máy chủ.", isNetworkError: true);
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            return ApiResult<TResp>.Failure("NETWORK_ERROR", $"Lỗi mạng: {ex.Message}", isNetworkError: true);
        }
        finally
        {
            _pendingRequests.TryRemove(request.CorrelationId!, out _);
        }
    }

    /// <summary>
    /// D6: Uploads a file asynchronously in 64KB BinaryChunk frames with SHA-256 verification.
    /// </summary>
    public async Task<ApiResult<FileUploadAckResponse>> UploadFileAsync(
        string filePath,
        string visitId,
        string resultType,
        string? note,
        IProgress<int>? progress = null,
        CancellationToken ct = default)
    {
        if (!File.Exists(filePath))
            return ApiResult<FileUploadAckResponse>.Failure("FILE_NOT_FOUND", "Không tìm thấy tệp kết quả.");

        var fileInfo = new FileInfo(filePath);
        string sha256;
        await using (var hashStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            sha256 = await HashHelper.ComputeSha256HexAsync(hashStream, ct).ConfigureAwait(false);
        }

        var transferId = Guid.NewGuid();
        var startRes = await SendRequestAsync<FileUploadStartRequest, GenericOkResponse>(
            ProtocolActions.FileUploadStart,
            new FileUploadStartRequest
            {
                TransferId = transferId.ToString("N"),
                VisitId = visitId,
                ResultType = resultType,
                FileName = fileInfo.Name,
                FileSize = fileInfo.Length,
                Sha256 = sha256,
                Note = note
            },
            timeout: TimeSpan.FromSeconds(10),
            ct: ct).ConfigureAwait(false);

        if (!startRes.Ok)
            return ApiResult<FileUploadAckResponse>.Failure(startRes.ErrorCode, startRes.ErrorMessage, startRes.IsNetworkError);

        var buffer = new byte[BinaryChunkFrame.MaxChunkSize];
        var chunkIndex = 0;
        long totalSent = 0;

        try
        {
            await using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            int read;
            while ((read = await fs.ReadAsync(buffer, ct).ConfigureAwait(false)) > 0)
            {
                var chunkPayload = BinaryChunkFrame.Pack(transferId, chunkIndex++, buffer.AsSpan(0, read));
                await SendRawFrameAsync(FrameType.BinaryChunk, chunkPayload, ct).ConfigureAwait(false);

                totalSent += read;
                if (fileInfo.Length > 0)
                {
                    var pct = (int)Math.Clamp(totalSent * 100 / fileInfo.Length, 0, 100);
                    progress?.Report(pct);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            return ApiResult<FileUploadAckResponse>.Failure("UPLOAD_FAILED", $"Truyền tệp thất bại: {ex.Message}", isNetworkError: true);
        }

        var endRes = await SendRequestAsync<FileUploadEndRequest, FileUploadAckResponse>(
            ProtocolActions.FileUploadEnd,
            new FileUploadEndRequest
            {
                TransferId = transferId.ToString("N"),
                TotalChunks = chunkIndex
            },
            timeout: TimeSpan.FromSeconds(20),
            ct: ct).ConfigureAwait(false);

        if (endRes.Ok)
            progress?.Report(100);

        return endRes;
    }

    /// <summary>
    /// D6: Requests and downloads a file in 64KB BinaryChunk frames and verifies its SHA-256 hash.
    /// </summary>
    public async Task<ApiResult<byte[]>> DownloadFileAsync(string fileId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fileId))
            return ApiResult<byte[]>.Failure("INVALID_FILE_ID", "Mã tệp không hợp lệ.");

        var localTid = Guid.NewGuid();
        var dl = new ActiveDownload();
        _activeDownloads[localTid] = dl;
        _fileIdToTransferId[fileId] = localTid;

        try
        {
            var reqRes = await SendRequestAsync<FileDownloadRequest, GenericOkResponse>(
                ProtocolActions.FileDownloadRequest,
                new FileDownloadRequest { FileId = fileId },
                timeout: TimeSpan.FromSeconds(10),
                ct: ct).ConfigureAwait(false);

            if (!reqRes.Ok)
                return ApiResult<byte[]>.Failure(reqRes.ErrorCode, reqRes.ErrorMessage, reqRes.IsNetworkError);

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(30));
            using var reg = timeoutCts.Token.Register(() => dl.TryCancel());

            await dl.Completion.ConfigureAwait(false);

            var bytes = dl.ToArray();
            if (!string.IsNullOrEmpty(dl.ExpectedSha256))
            {
                var actualHash = HashHelper.ComputeSha256Hex(bytes);
                if (!string.Equals(actualHash, dl.ExpectedSha256, StringComparison.OrdinalIgnoreCase))
                {
                    return ApiResult<byte[]>.Failure("HASH_MISMATCH", "Mã băm SHA-256 không khớp! Tệp tải về bị lỗi.");
                }
            }

            return ApiResult<byte[]>.Success(bytes);
        }
        catch (OperationCanceledException)
        {
            return ApiResult<byte[]>.Failure("DOWNLOAD_TIMEOUT", "Quá thời gian tải tệp từ máy chủ.", isNetworkError: true);
        }
        finally
        {
            _fileIdToTransferId.TryRemove(new KeyValuePair<string, Guid>(fileId, localTid));
            var serverTid = dl.DisposeAndGetServerTransferId();
            _activeDownloads.TryRemove(localTid, out _);
            if (serverTid is Guid tid)
            {
                _activeDownloads.TryRemove(tid, out _);
            }
        }
    }

    private async Task SendRawFrameAsync(FrameType type, ReadOnlyMemory<byte> payload, CancellationToken ct)
    {
        var stream = _stream ?? throw new IOException("Socket is not connected.");
        await _writeLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            await FrameCodec.WriteFrameAsync(stream, type, payload, ct).ConfigureAwait(false);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    private void FailAllPending(string message)
    {
        foreach (var kv in _pendingRequests)
        {
            if (_pendingRequests.TryRemove(kv.Key, out var tcs))
            {
                tcs.TrySetException(new IOException(message));
            }
        }

        foreach (var kv in _activeDownloads)
        {
            kv.Value.TryCancel();
        }
    }

    private void CloseCurrentSocket(TcpClient? client)
    {
        _stream = null;
        _tcpClient = null;
        try { client?.Dispose(); } catch { }
    }

    public async ValueTask DisposeAsync()
    {
        if (_lifeCts is not null)
        {
            _lifeCts.Cancel();
            CloseCurrentSocket(_tcpClient);
            if (_connectionLoopTask is not null)
            {
                try { await _connectionLoopTask.ConfigureAwait(false); } catch { }
            }
            _lifeCts.Dispose();
            _lifeCts = null;
        }
        _writeLock.Dispose();
    }

    private sealed class ActiveDownload
    {
        private readonly object _sync = new();
        private readonly TaskCompletionSource<bool> _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly MemoryStream _stream = new();
        private Guid? _serverTransferId;
        private bool _disposed;

        public string? ExpectedSha256 { get; set; }
        public long ExpectedSize { get; set; }
        public Task Completion => _tcs.Task;

        public bool TrySetServerTransferId(Guid transferId)
        {
            lock (_sync)
            {
                if (_disposed)
                    return false;
                _serverTransferId = transferId;
                return true;
            }
        }

        public void WriteChunk(ReadOnlySpan<byte> data)
        {
            lock (_sync)
            {
                if (_disposed)
                    return;
                _stream.Write(data);
            }
        }

        public byte[] ToArray()
        {
            lock (_sync)
            {
                return _disposed ? Array.Empty<byte>() : _stream.ToArray();
            }
        }

        public void Complete() => _tcs.TrySetResult(true);
        public void TryCancel() => _tcs.TrySetCanceled();

        public Guid? DisposeAndGetServerTransferId()
        {
            lock (_sync)
            {
                if (!_disposed)
                {
                    _disposed = true;
                    _stream.Dispose();
                }
                return _serverTransferId;
            }
        }
    }
}
