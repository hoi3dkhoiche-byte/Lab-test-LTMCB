using Clinic.Client.Network;
using Clinic.Protocol.Messages;
using Clinic.Protocol.Models;

namespace Clinic.Client.Forms;

public partial class FormPhong1Kham : Form
{
    private readonly ClinicTcpClient _client;
    private QueueItemDto? _currentVisit;
    private PatientHistoryResponse? _currentHistory;

    public FormPhong1Kham(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        var (host, port) = FormQuayNhanBenh.ParseServerAddress(serverAddress);

        _client = new ClinicTcpClient(host, port, StationRole.Room1);
        cboChiDinhLanSau.SelectedIndex = 0;

        _client.ConnectionStateChanged += (state, addr) =>
            this.SafeInvoke(() => UpdateConnectionBadge(state, addr));

        _client.StateSynced += snapshot =>
            this.SafeInvoke(() => RenderQueue(snapshot));

        dgvLichSuKham.SelectionChanged += (_, _) => ShowSelectedPrescriptionHistory();
        dgvLichSuNoiSoi.SelectionChanged += async (_, _) => await ShowSelectedEndoscopyAsync();
        dgvLichSuThinhLuc.SelectionChanged += async (_, _) => await ShowSelectedAudiometryAsync();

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
        dgvHangChoP1.Rows.Clear();
        foreach (var item in snapshot.Room1Queue)
        {
            dgvHangChoP1.Rows.Add(
                item.QueuePosition,
                item.QueueNumber,
                item.RegistrationType == RegistrationType.Appointment ? "Có hẹn" : "Vãng lai",
                item.PatientName,
                PatientStatus.ToDisplayText(item.Status));
        }

        // D4: Restore active in-exam patient after server restart / reconnect.
        var active = snapshot.AllVisits.FirstOrDefault(v => v.Status == PatientStatus.InExamRoom1);
        if (active is not null)
        {
            var visitChanged = _currentVisit?.VisitId != active.VisitId;
            _currentVisit = active;
            lblBenhNhanDangKham.Text = $"STT {active.QueueNumber} — {active.PatientName} ({active.PatientId})";
            UpdateSubclinicalBadge();
            if (visitChanged)
            {
                _ = LoadPatientHistoryAsync(active.PatientId);
            }
        }
        else if (_currentVisit is not null && snapshot.AllVisits.Count > 0)
        {
            _currentVisit = null;
            _currentHistory = null;
            lblBenhNhanDangKham.Text = "Chưa gọi bệnh nhân";
            UpdateSubclinicalBadge();
        }
    }

    private async void btnGoiTiepTheo_Click(object sender, EventArgs e)
    {
        var res = await _client.SendRequestAsync<object, CallNextResponse>(
            ProtocolActions.CallNextRoom1,
            new { });

        if (!res.Ok)
        {
            MessageBox.Show(res.ErrorMessage ?? "Không thể gọi bệnh nhân tiếp theo.", "Phòng 1", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (res.Data?.Visit is null)
        {
            MessageBox.Show(res.Data?.Message ?? "Hàng chờ Phòng 1 hiện đang trống.", "Phòng 1", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _currentVisit = res.Data.Visit;
        lblBenhNhanDangKham.Text = $"STT {_currentVisit.QueueNumber} — {_currentVisit.PatientName} ({_currentVisit.PatientId})";
        UpdateSubclinicalBadge();
        await LoadPatientHistoryAsync(_currentVisit.PatientId);
    }

    private void UpdateSubclinicalBadge()
    {
        if (_currentVisit is null)
        {
            lblTrangThaiCLS.Text = "Chưa có bệnh nhân đang khám";
            return;
        }

        var tl = _currentVisit.HasAudiometry ? "Đã đo thính lực" : "Chưa đo thính lực";
        var ns = _currentVisit.HasEndoscopy ? "Đã nội soi" : "Chưa nội soi";
        lblTrangThaiCLS.Text = $"{tl}  |  {ns}";
    }

    private async Task LoadPatientHistoryAsync(string patientId)
    {
        var res = await _client.SendRequestAsync<PatientHistoryRequest, PatientHistoryResponse>(
            ProtocolActions.GetPatientHistory,
            new PatientHistoryRequest { PatientId = patientId });

        if (!res.Ok || res.Data is null || _currentVisit?.PatientId != patientId)
            return;

        _currentHistory = res.Data;

        dgvLichSuKham.Rows.Clear();
        foreach (var v in _currentHistory.Visits)
        {
            dgvLichSuKham.Rows.Add(
                v.VisitDate.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                v.Diagnosis,
                v.NextVisitOrder ?? "Không",
                v.FollowUpDate?.ToLocalTime().ToString("dd/MM/yyyy") ?? string.Empty);
        }

        dgvLichSuNoiSoi.Rows.Clear();
        foreach (var ns in _currentHistory.EndoscopyRecords)
        {
            dgvLichSuNoiSoi.Rows.Add(
                ns.PerformedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                ns.Description);
        }

        dgvLichSuThinhLuc.Rows.Clear();
        foreach (var tl in _currentHistory.AudiometryRecords)
        {
            dgvLichSuThinhLuc.Rows.Add(
                tl.PerformedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                tl.Conclusion);
        }
    }

    private void ShowSelectedPrescriptionHistory()
    {
        if (_currentHistory is null || dgvLichSuKham.SelectedRows.Count == 0)
            return;

        var idx = dgvLichSuKham.SelectedRows[0].Index;
        if (idx < 0 || idx >= _currentHistory.Visits.Count)
            return;

        var visit = _currentHistory.Visits[idx];
        var lines = visit.PrescriptionItems.Select(p => $"- {p.MedicineName} | {p.Dosage} | SL: {p.Quantity}");
        txtChiTietToaCu.Text = string.Join(Environment.NewLine, lines);
    }

    private async Task ShowSelectedEndoscopyAsync()
    {
        if (_currentHistory is null || dgvLichSuNoiSoi.SelectedRows.Count == 0)
            return;

        var idx = dgvLichSuNoiSoi.SelectedRows[0].Index;
        if (idx < 0 || idx >= _currentHistory.EndoscopyRecords.Count)
            return;

        var rec = _currentHistory.EndoscopyRecords[idx];
        txtMoTaNoiSoi.Text = rec.Description;
        lblInfoAnhNoiSoi.Text = $"Đang tải {rec.FileName} ({rec.FileSize / 1024.0 / 1024.0:F2} MB)...";

        var dl = await _client.DownloadFileAsync(rec.FileId);
        if (!dl.Ok || dl.Data is null)
        {
            lblInfoAnhNoiSoi.Text = $"Lỗi tải ảnh: {dl.ErrorMessage}";
            return;
        }

        picNoiSoi.Image?.Dispose();
        picNoiSoi.Image = UiThreadHelper.LoadImageSafe(dl.Data);
        lblInfoAnhNoiSoi.Text = $"{rec.FileName} | SHA-256: {rec.Sha256[..Math.Min(16, rec.Sha256.Length)]}...";
    }

    private async Task ShowSelectedAudiometryAsync()
    {
        if (_currentHistory is null || dgvLichSuThinhLuc.SelectedRows.Count == 0)
            return;

        var idx = dgvLichSuThinhLuc.SelectedRows[0].Index;
        if (idx < 0 || idx >= _currentHistory.AudiometryRecords.Count)
            return;

        var rec = _currentHistory.AudiometryRecords[idx];
        txtMoTaThinhLuc.Text = rec.Conclusion;
        lblInfoAnhThinhLuc.Text = $"Đang tải {rec.FileName} ({rec.FileSize / 1024.0 / 1024.0:F2} MB)...";

        var dl = await _client.DownloadFileAsync(rec.FileId);
        if (!dl.Ok || dl.Data is null)
        {
            lblInfoAnhThinhLuc.Text = $"Lỗi tải ảnh: {dl.ErrorMessage}";
            return;
        }

        picThinhLuc.Image?.Dispose();
        picThinhLuc.Image = UiThreadHelper.LoadImageSafe(dl.Data);
        lblInfoAnhThinhLuc.Text = $"{rec.FileName} | SHA-256: {rec.Sha256[..Math.Min(16, rec.Sha256.Length)]}...";
    }

    private async void btnChiDinhThinhLuc_Click(object sender, EventArgs e)
    {
        if (_currentVisit is null)
        {
            MessageBox.Show("Vui lòng gọi bệnh nhân trước khi chỉ định.", "Phòng 1", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = await _client.SendRequestAsync<OrderSubclinicalRequest, GenericOkResponse>(
            ProtocolActions.OrderAudiometry,
            new OrderSubclinicalRequest { VisitId = _currentVisit.VisitId });

        if (!res.Ok)
        {
            // D3: Show explicit rejection reason returned by server.
            MessageBox.Show(res.ErrorMessage ?? "Chỉ định đo thính lực bị từ chối.", "Từ chối chỉ định", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Đã chuyển bệnh nhân sang hàng chờ Phòng 2 (Đo thính lực).", "Chỉ định đo thính lực", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _currentVisit = null;
        lblBenhNhanDangKham.Text = "Chưa gọi bệnh nhân";
        UpdateSubclinicalBadge();
    }

    private async void btnChiDinhNoiSoi_Click(object sender, EventArgs e)
    {
        if (_currentVisit is null)
        {
            MessageBox.Show("Vui lòng gọi bệnh nhân trước khi chỉ định.", "Phòng 1", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = await _client.SendRequestAsync<OrderSubclinicalRequest, GenericOkResponse>(
            ProtocolActions.OrderEndoscopy,
            new OrderSubclinicalRequest { VisitId = _currentVisit.VisitId });

        if (!res.Ok)
        {
            MessageBox.Show(res.ErrorMessage ?? "Chỉ định nội soi bị từ chối.", "Từ chối chỉ định", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Đã chuyển bệnh nhân sang hàng chờ Phòng 3 (Nội soi).", "Chỉ định nội soi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _currentVisit = null;
        lblBenhNhanDangKham.Text = "Chưa gọi bệnh nhân";
        UpdateSubclinicalBadge();
    }

    private void btnThemThuoc_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTenThuoc.Text))
        {
            MessageBox.Show("Vui lòng nhập tên thuốc.", "Kê toa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenThuoc.Focus();
            return;
        }

        dgvToaThuoc.Rows.Add(
            txtTenThuoc.Text.Trim(),
            txtLieuDung.Text.Trim(),
            numSoLuongThuoc.Value.ToString());

        txtTenThuoc.Clear();
        txtLieuDung.Clear();
        numSoLuongThuoc.Value = 1;
        txtTenThuoc.Focus();
    }

    private void btnXoaThuoc_Click(object sender, EventArgs e)
    {
        if (dgvToaThuoc.SelectedRows.Count > 0)
        {
            dgvToaThuoc.Rows.RemoveAt(dgvToaThuoc.SelectedRows[0].Index);
        }
    }

    private void chkTaiKham_CheckedChanged(object sender, EventArgs e)
    {
        dtpNgayTaiKham.Enabled = chkTaiKham.Checked;
        cboChiDinhLanSau.Enabled = chkTaiKham.Checked;
    }

    private async void btnHoanTatKham_Click(object sender, EventArgs e)
    {
        if (_currentVisit is null)
        {
            MessageBox.Show("Chưa có bệnh nhân đang khám.", "Hoàn tất khám", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var items = new List<PrescriptionItemDto>();
        foreach (DataGridViewRow row in dgvToaThuoc.Rows)
        {
            if (row.IsNewRow) continue;
            items.Add(new PrescriptionItemDto
            {
                MedicineName = row.Cells[0].Value?.ToString() ?? string.Empty,
                Dosage = row.Cells[1].Value?.ToString() ?? string.Empty,
                Quantity = int.TryParse(row.Cells[2].Value?.ToString(), out var q) ? q : 1
            });
        }

        var nextOrder = cboChiDinhLanSau.SelectedIndex switch
        {
            1 => "AUDIOMETRY",
            2 => "ENDOSCOPY",
            _ => "NONE"
        };

        var res = await _client.SendRequestAsync<CompleteExamRequest, GenericOkResponse>(
            ProtocolActions.CompleteExam,
            new CompleteExamRequest
            {
                VisitId = _currentVisit.VisitId,
                Symptoms = txtTrieuChung.Text.Trim(),
                Diagnosis = txtChanDoan.Text.Trim(),
                PrescriptionItems = items,
                HasFollowUp = chkTaiKham.Checked,
                FollowUpDate = chkTaiKham.Checked ? dtpNgayTaiKham.Value.Date : null,
                NextVisitOrder = chkTaiKham.Checked ? nextOrder : "NONE"
            });

        if (!res.Ok)
        {
            MessageBox.Show(res.ErrorMessage ?? "Không thể hoàn tất khám.", "Hoàn tất khám", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Đã lưu toa thuốc và chuyển bệnh nhân sang Quầy thuốc.", "Hoàn tất khám", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _currentVisit = null;
        lblBenhNhanDangKham.Text = "Chưa gọi bệnh nhân";
        txtTrieuChung.Clear();
        txtChanDoan.Clear();
        dgvToaThuoc.Rows.Clear();
        chkTaiKham.Checked = false;
        UpdateSubclinicalBadge();
    }
}
