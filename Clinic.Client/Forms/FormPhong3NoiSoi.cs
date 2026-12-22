using Clinic.Client.Network;
using Clinic.Protocol.Messages;
using Clinic.Protocol.Models;

namespace Clinic.Client.Forms;

public partial class FormPhong3NoiSoi : Form
{
    private readonly ClinicTcpClient _client;
    private QueueItemDto? _currentVisit;
    private string? _selectedFilePath;

    public FormPhong3NoiSoi(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        var (host, port) = FormQuayNhanBenh.ParseServerAddress(serverAddress);

        _client = new ClinicTcpClient(host, port, StationRole.Room3);

        _client.ConnectionStateChanged += (state, addr) =>
            this.SafeInvoke(() => UpdateConnectionBadge(state, addr));

        _client.StateSynced += snapshot =>
            this.SafeInvoke(() => RenderQueue(snapshot));

        Load += (_, _) => _client.Start();
        FormClosing += (_, _) => _ = _client.DisposeAsync();
    }

    private void UpdateConnectionBadge(ConnectionState state, string addr)
    {
        switch (state)
        {
            case ConnectionState.Connected:
                lblTrangThaiKetNoi.Text = $"● Máy chủ: {addr} (Đã kết nối)";
                lblTrangThaiKetNoi.ForeColor = Color.FromArgb(165, 214, 167);
                break;
            case ConnectionState.Reconnecting:
                lblTrangThaiKetNoi.Text = $"● Máy chủ: {addr} (Đang nối lại...)";
                lblTrangThaiKetNoi.ForeColor = Color.FromArgb(255, 204, 128);
                break;
            default:
                lblTrangThaiKetNoi.Text = $"● Máy chủ: {addr} (Chưa kết nối)";
                lblTrangThaiKetNoi.ForeColor = Color.FromArgb(255, 241, 118);
                break;
        }
    }

    private void RenderQueue(ClinicStateSnapshotDto snapshot)
    {
        dgvHangChoP3.Rows.Clear();
        foreach (var item in snapshot.Room3Queue)
        {
            dgvHangChoP3.Rows.Add(
                item.QueueNumber,
                item.PatientId,
                item.PatientName,
                PatientStatus.ToDisplayText(item.Status));
        }

        // D4: Restore active patient in Room 3 after reconnect.
        var active = snapshot.AllVisits.FirstOrDefault(v => v.Status == PatientStatus.InRoom3);
        if (active is not null)
        {
            _currentVisit = active;
            lblBenhNhan.Text = $"STT {active.QueueNumber} — {active.PatientName} ({active.PatientId})";
        }
        else if (_currentVisit is not null && snapshot.AllVisits.Count > 0)
        {
            _currentVisit = null;
            lblBenhNhan.Text = "Chưa gọi bệnh nhân";
        }
    }

    private async void btnGoiTiepTheo_Click(object sender, EventArgs e)
    {
        var res = await _client.SendRequestAsync<object, CallNextResponse>(
            ProtocolActions.CallNextRoom3,
            new { });

        if (!res.Ok)
        {
            MessageBox.Show(res.ErrorMessage ?? "Không thể gọi bệnh nhân.", "Phòng 3", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (res.Data?.Visit is null)
        {
            MessageBox.Show(res.Data?.Message ?? "Hàng chờ Phòng 3 hiện đang trống.", "Phòng 3", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _currentVisit = res.Data.Visit;
        lblBenhNhan.Text = $"STT {_currentVisit.QueueNumber} — {_currentVisit.PatientName} ({_currentVisit.PatientId})";
    }

    private void btnChonFile_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn tệp / hình ảnh kết quả nội soi",
            Filter = "Hình ảnh & Tài liệu (*.png;*.jpg;*.jpeg;*.bmp;*.pdf;*.zip)|*.png;*.jpg;*.jpeg;*.bmp;*.pdf;*.zip|Tất cả tệp (*.*)|*.*"
        };

        if (ofd.ShowDialog() != DialogResult.OK)
            return;

        _selectedFilePath = ofd.FileName;
        var info = new FileInfo(_selectedFilePath);
        lblFileInfo.Text = $"{info.Name} ({info.Length / 1024.0 / 1024.0:F2} MB)";

        try
        {
            picNoiSoi.Image?.Dispose();
            picNoiSoi.Image = UiThreadHelper.LoadImageSafe(_selectedFilePath);
        }
        catch
        {
            picNoiSoi.Image = null;
        }
    }

    private async void btnHoanTat_Click(object sender, EventArgs e)
    {
        if (_currentVisit is null)
        {
            MessageBox.Show("Vui lòng gọi bệnh nhân trước khi tải kết quả.", "Phòng 3", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrEmpty(_selectedFilePath))
        {
            MessageBox.Show("Vui lòng chọn file / ảnh kết quả nội soi trước khi tải lên.", "Thiếu tệp kết quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnHoanTat.Enabled = false;
        prgUpload.Value = 0;

        try
        {
            // D6: Non-blocking chunked 64KB upload with live progress bar.
            var progress = new Progress<int>(pct => prgUpload.Value = Math.Clamp(pct, 0, 100));
            var uploadRes = await _client.UploadFileAsync(
                _selectedFilePath,
                _currentVisit.VisitId,
                "ENDOSCOPY",
                txtMoTaNoiSoi.Text.Trim(),
                progress);

            if (!uploadRes.Ok || uploadRes.Data is null)
            {
                MessageBox.Show(uploadRes.ErrorMessage ?? "Truyền file nội soi thất bại.", "Phòng 3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var submitRes = await _client.SendRequestAsync<SubmitEndoscopyRequest, GenericOkResponse>(
                ProtocolActions.SubmitEndoscopy,
                new SubmitEndoscopyRequest
                {
                    VisitId = _currentVisit.VisitId,
                    FileId = uploadRes.Data.FileId,
                    Description = txtMoTaNoiSoi.Text.Trim()
                });

            if (!submitRes.Ok)
            {
                MessageBox.Show(submitRes.ErrorMessage ?? "Không thể lưu kết quả nội soi.", "Phòng 3", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Đã tải lên & đánh dấu đã nội soi.\nSHA-256: {uploadRes.Data.Sha256}", "Phòng 3 - Nội soi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _currentVisit = null;
            _selectedFilePath = null;
            lblBenhNhan.Text = "Chưa gọi bệnh nhân";
            lblFileInfo.Text = "Chưa chọn tệp";
            txtMoTaNoiSoi.Clear();
            prgUpload.Value = 0;
            picNoiSoi.Image?.Dispose();
            picNoiSoi.Image = null;
        }
        finally
        {
            btnHoanTat.Enabled = true;
        }
    }
}
