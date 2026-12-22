using System.Collections.Concurrent;
using Clinic.Protocol.Messages;
using Clinic.Protocol.Models;

namespace Clinic.Client.Network;

/// <summary>
/// D5: Holds fixed IdempotencyKeys for unacknowledged patient registrations and
/// automatically retries them after server reconnect so no duplicates are created.
/// </summary>
public sealed class IdempotentRegistrationQueue
{
    private readonly ClinicTcpClient _client;
    private readonly ConcurrentDictionary<string, RegisterPatientRequest> _pendingBatch = new();
    private int _isFlushing;
    private string? _lastSingleFingerprint;
    private string? _lastConfirmedPatientId;

    public string CurrentSingleKey { get; private set; } = NewKey();
    public int PendingBatchCount => _pendingBatch.Count;

    public event Action<int, int, RegisterPatientResponse>? BatchProgress;
    public event Action<string>? BatchStatusChanged;

    private int _batchTotal;
    private int _batchDone;

    public IdempotentRegistrationQueue(ClinicTcpClient client)
    {
        _client = client;
        _client.ConnectionStateChanged += (state, addr) =>
        {
            if (state == ConnectionState.Connected && !_pendingBatch.IsEmpty)
            {
                _ = FlushPendingBatchAsync();
            }
        };
    }

    public void ResetSingleKey()
    {
        CurrentSingleKey = NewKey();
        _lastSingleFingerprint = null;
        _lastConfirmedPatientId = null;
    }

    /// <summary>
    /// Keeps the same IdempotencyKey while retrying the exact same patient payload (D5),
    /// but automatically rotates the key if the operator enters a different patient without clicking "Tạo mới".
    /// </summary>
    public async Task<ApiResult<RegisterPatientResponse>> RegisterSingleAsync(
        RegisterPatientRequest request,
        CancellationToken ct = default)
    {
        var fp = BuildFingerprint(request, _lastConfirmedPatientId);
        if (_lastSingleFingerprint is not null && !string.Equals(_lastSingleFingerprint, fp, StringComparison.Ordinal))
        {
            CurrentSingleKey = NewKey();
            _lastConfirmedPatientId = null;
            fp = BuildFingerprint(request, confirmedPatientId: null);
        }

        _lastSingleFingerprint = fp;

        var res = await _client.SendRequestAsync<RegisterPatientRequest, RegisterPatientResponse>(
            ProtocolActions.RegisterPatient,
            request,
            idempotencyKey: CurrentSingleKey,
            timeout: TimeSpan.FromSeconds(8),
            ct: ct).ConfigureAwait(false);

        if (res.Ok && res.Data is not null)
        {
            _lastConfirmedPatientId = res.Data.PatientId;
        }

        return res;
    }

    public Task EnqueueAndFlushBatchAsync(IEnumerable<RegisterPatientRequest> requests)
    {
        var list = requests.ToList();
        if (_pendingBatch.IsEmpty)
        {
            _batchTotal = list.Count;
            _batchDone = 0;
        }
        else
        {
            Interlocked.Add(ref _batchTotal, list.Count);
        }

        foreach (var req in list)
        {
            var key = NewKey();
            _pendingBatch[key] = req;
        }

        BatchStatusChanged?.Invoke($"Đang gửi lô {_batchTotal} bệnh nhân (có retry tự động)...");
        return FlushPendingBatchAsync();
    }

    public async Task FlushPendingBatchAsync()
    {
        if (Interlocked.Exchange(ref _isFlushing, 1) == 1)
            return;

        try
        {
            while (!_pendingBatch.IsEmpty && _client.State == ConnectionState.Connected)
            {
                var snapshot = _pendingBatch.ToArray();
                foreach (var (key, req) in snapshot)
                {
                    if (_client.State != ConnectionState.Connected)
                        break;

                    var res = await _client.SendRequestAsync<RegisterPatientRequest, RegisterPatientResponse>(
                        ProtocolActions.RegisterPatient,
                        req,
                        idempotencyKey: key,
                        timeout: TimeSpan.FromSeconds(6)).ConfigureAwait(false);

                    if (res.Ok && res.Data is not null)
                    {
                        if (_pendingBatch.TryRemove(key, out _))
                        {
                            var done = Interlocked.Increment(ref _batchDone);
                            BatchProgress?.Invoke(done, _batchTotal, res.Data);
                        }
                    }
                    else if (res.IsNetworkError)
                    {
                        BatchStatusChanged?.Invoke($"Đang chờ nối lại để gửi tiếp {_pendingBatch.Count} hồ sơ chưa có ACK...");
                        break;
                    }
                }

                if (!_pendingBatch.IsEmpty && _client.State == ConnectionState.Connected)
                {
                    await Task.Delay(500).ConfigureAwait(false);
                }
            }

            if (_pendingBatch.IsEmpty && _batchTotal > 0)
            {
                BatchStatusChanged?.Invoke($"Hoàn tất lô {_batchTotal}/{_batchTotal} bệnh nhân (0 trùng lặp).");
            }
        }
        finally
        {
            Interlocked.Exchange(ref _isFlushing, 0);
        }
    }

    private static string BuildFingerprint(RegisterPatientRequest r, string? confirmedPatientId)
    {
        var effectiveId = !string.IsNullOrEmpty(confirmedPatientId) &&
                          string.Equals(r.PatientId, confirmedPatientId, StringComparison.Ordinal)
            ? string.Empty
            : (r.PatientId ?? string.Empty).Trim();

        return string.Join("|",
            effectiveId,
            r.FullName.Trim(),
            r.BirthYear,
            r.Gender.Trim(),
            r.Phone.Trim(),
            r.Address.Trim(),
            r.RegistrationType.Trim());
    }

    private static string NewKey() => Guid.NewGuid().ToString("N");
}
