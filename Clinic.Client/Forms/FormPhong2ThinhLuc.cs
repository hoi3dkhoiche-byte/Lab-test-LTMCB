using Clinic.Client.Network;
using Clinic.Protocol.Messages;
using Clinic.Protocol.Models;

namespace Clinic.Client.Forms;

public partial class FormPhong2ThinhLuc : Form
{
    private readonly ClinicTcpClient _client;
    private QueueItemDto? _currentVisit;
    private string? _selectedImagePath;

    public FormPhong2ThinhLuc(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        var (host, port) = FormQuayNhanBenh.ParseServerAddress(serverAddress);

        _client = new ClinicTcpClient(host, port, StationRole.Room2);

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
        dgvHangChoP2.Rows.Clear();
        foreach (var item in snapshot.Room2Queue)
        {
            dgvHangChoP2.Rows.Add(
                item.QueueNumber,
                item.PatientId,
                item.PatientName,
                PatientStatus.ToDisplayText(item.Status));
        }

        // D4: Restore active patient in Room 2 after reconnect.
        var active = snapshot.AllVisits.FirstOrDefault(v => v.Status == PatientStatus.InRoom2);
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
            ProtocolActions.CallNextRoom2,
            new { });

        if (!res.Ok)
        {
            MessageBox.Show(res.ErrorMessage ?? "Không thể gọi bệnh nhân.", "Phòng 2", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (res.Data?.Visit is null)
        {
            MessageBox.Show(res.Data?.Message ?? "Hàng chờ Phòng 2 hiện đang trống.", "Phòng 2", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _currentVisit = res.Data.Visit;
        lblBenhNhan.Text = $"STT {_currentVisit.QueueNumber} — {_currentVisit.PatientName} ({_currentVisit.PatientId})";
    }

    private void btnChonAnh_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn hình ảnh thính lực đồ",
            Filter = "Hình ảnh (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Tất cả tệp (*.*)|*.*"
        };

        if (ofd.ShowDialog() != DialogResult.OK)
            return;

        _selectedImagePath = ofd.FileName;
        var info = new FileInfo(_selectedImagePath);
        lblFileInfo.Text = $"{info.Name} ({info.Length / 1024.0 / 1024.0:F2} MB)";

        try
        {
            picThinhLuc.Image?.Dispose();
            picThinhLuc.Image = UiThreadHelper.LoadImageSafe(_selectedImagePath);
        }
        catch
        {
            picThinhLuc.Image = null;
        }
    }

    private async void btnHoanTat_Click(object sender, EventArgs e)
    {
        if (_currentVisit is null)
        {
            MessageBox.Show("Vui lòng gọi bệnh nhân trước khi lưu kết quả.", "Phòng 2", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrEmpty(_selectedImagePath))
        {
            MessageBox.Show("Vui lòng chọn hình ảnh thính lực đồ trước khi lưu.", "Thiếu tệp kết quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnHoanTat.Enabled = false;
        try
        {
            var uploadRes = await _client.UploadFileAsync(
                _selectedImagePath,
                _currentVisit.VisitId,
                "AUDIOMETRY",
                txtKetLuan.Text.Trim());

            if (!uploadRes.Ok || uploadRes.Data is null)
            {
                MessageBox.Show(uploadRes.ErrorMessage ?? "Tải ảnh thính lực đồ thất bại.", "Phòng 2", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var submitRes = await _client.SendRequestAsync<SubmitAudiometryRequest, GenericOkResponse>(
                ProtocolActions.SubmitAudiometry,
                new SubmitAudiometryRequest
                {
                    VisitId = _currentVisit.VisitId,
                    FileId = uploadRes.Data.FileId,
                    Conclusion = txtKetLuan.Text.Trim()
                });

            if (!submitRes.Ok)
            {
                MessageBox.Show(submitRes.ErrorMessage ?? "Không thể lưu kết quả đo thính lực.", "Phòng 2", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show($"Đã lưu kết quả & chuyển bệnh nhân quay lại hàng chờ Phòng 1.\nSHA-256: {uploadRes.Data.Sha256}", "Phòng 2 - Đo thính lực", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _currentVisit = null;
            _selectedImagePath = null;
            lblBenhNhan.Text = "Chưa gọi bệnh nhân";
            lblFileInfo.Text = "Chưa chọn tệp";
            txtKetLuan.Clear();
            picThinhLuc.Image?.Dispose();
            picThinhLuc.Image = null;
        }
        finally
        {
            btnHoanTat.Enabled = true;
        }
    }
}
