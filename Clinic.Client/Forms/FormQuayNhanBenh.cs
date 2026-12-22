using Clinic.Client.Network;
using Clinic.Protocol.Messages;
using Clinic.Protocol.Models;

namespace Clinic.Client.Forms;

public partial class FormQuayNhanBenh : Form
{
    private readonly ClinicTcpClient _client;
    private readonly IdempotentRegistrationQueue _regQueue;
    private ClinicStateSnapshotDto? _lastSnapshot;
    private string? _autoFilledPatientId;
    private string? _autoFilledPatientName;
    private DateTime? _detectedAppointmentTime;
    private static readonly TimeSpan MaxAppointmentOffset = TimeSpan.FromMinutes(15);

    public FormQuayNhanBenh(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        var (host, port) = ParseServerAddress(serverAddress);

        _client = new ClinicTcpClient(host, port, StationRole.Reception);
        _regQueue = new IdempotentRegistrationQueue(_client);

        cboGioiTinh.SelectedIndex = 0;
        cboLocPhong.SelectedIndex = 0;
        cboLocTrangThai.SelectedIndex = 0;

        cboLocPhong.SelectedIndexChanged += (_, _) => RenderSnapshot();
        cboLocTrangThai.SelectedIndexChanged += (_, _) => RenderSnapshot();
        txtHoTen.TextChanged += (_, _) => ClearAutoFilledIdIfNameChanged();

        _client.ConnectionStateChanged += (state, addr) =>
            this.SafeInvoke(() => UpdateConnectionBadge(state, addr));

        _client.StateSynced += snapshot =>
            this.SafeInvoke(() =>
            {
                _lastSnapshot = snapshot;
                RenderSnapshot();
            });

        _regQueue.BatchProgress += (done, total, resp) =>
            this.SafeInvoke(() =>
            {
                lblSttVuaCap.Text = $"Lô: {done}/{total} | Vừa cấp STT: {resp.QueueNumber}";
            });

        _regQueue.BatchStatusChanged += msg =>
            this.SafeInvoke(() => lblThongKe.Text = msg);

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

    private void RenderSnapshot()
    {
        if (_lastSnapshot is null)
            return;

        dgvDanhSachBenhNhan.Rows.Clear();
        var roomFilter = cboLocPhong.SelectedIndex;
        var statusFilter = cboLocTrangThai.SelectedIndex;

        foreach (var v in _lastSnapshot.AllVisits)
        {
            if (roomFilter == 1 && v.CurrentRoom != StationRole.Room1) continue;
            if (roomFilter == 2 && v.CurrentRoom != StationRole.Room2) continue;
            if (roomFilter == 3 && v.CurrentRoom != StationRole.Room3) continue;
            if (roomFilter == 4 && v.CurrentRoom != StationRole.Pharmacy) continue;

            if (statusFilter > 0)
            {
                var statusText = cboLocTrangThai.SelectedItem?.ToString() ?? string.Empty;
                if (!string.Equals(PatientStatus.ToDisplayText(v.Status), statusText, StringComparison.OrdinalIgnoreCase))
                    continue;
            }

            dgvDanhSachBenhNhan.Rows.Add(
                v.QueueNumber,
                v.RegistrationType == RegistrationType.Appointment ? "Có hẹn" : "Vãng lai",
                v.PatientId,
                v.PatientName,
                v.CurrentRoom,
                PatientStatus.ToDisplayText(v.Status),
                v.QueuePosition,
                v.RegisteredAt.ToLocalTime().ToString("HH:mm:ss"));
        }

        var s = _lastSnapshot.Stats;
        lblThongKe.Text = $"Tổng: {s.TotalRegistered} | Chờ P1: {s.WaitingRoom1} | Đang khám: {s.InExamRoom1} | Chờ P2: {s.WaitingRoom2} | Chờ P3: {s.WaitingRoom3} | Quay lại P1: {s.ReturnedRoom1} | Thuốc: {s.WaitingPharmacy} | Xong: {s.Completed}";
    }

    private async void btnTimKiem_Click(object sender, EventArgs e)
    {
        var keyword = txtTimKiem.Text.Trim();
        if (string.IsNullOrEmpty(keyword))
            return;

        var res = await _client.SendRequestAsync<SearchPatientRequest, SearchPatientResponse>(
            ProtocolActions.SearchPatient,
            new SearchPatientRequest { Keyword = keyword });

        if (!res.Ok || res.Data is null)
        {
            MessageBox.Show(res.ErrorMessage ?? "Không tìm thấy bệnh nhân.", "Tìm hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var p = res.Data.Patients.FirstOrDefault();
        if (p is null)
        {
            MessageBox.Show("Không tìm thấy bệnh nhân khớp từ khóa.", "Tìm hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        txtMaBN.Text = p.PatientId;
        txtHoTen.Text = p.FullName;
        numNamSinh.Value = Math.Clamp(p.BirthYear, (int)numNamSinh.Minimum, (int)numNamSinh.Maximum);
        cboGioiTinh.SelectedItem = p.Gender;
        txtSoDienThoai.Text = p.Phone;
        txtDiaChi.Text = p.Address;
        _autoFilledPatientId = null;
        _autoFilledPatientName = null;
        _regQueue.ResetSingleKey();

        var apptNote = AutoDetectRegistrationType(p);

        if (p.PendingOrderType == "AUDIOMETRY")
        {
            lblChiDinhTreo.Text = $"Có chỉ định đo thính lực cũ → Vào thẳng Phòng 2  |  {apptNote}";
            lblChiDinhTreo.BackColor = Color.FromArgb(227, 242, 253);
            lblChiDinhTreo.ForeColor = Color.FromArgb(13, 71, 161);
        }
        else if (p.PendingOrderType == "ENDOSCOPY")
        {
            lblChiDinhTreo.Text = $"Có chỉ định nội soi cũ → Vào thẳng Phòng 3  |  {apptNote}";
            lblChiDinhTreo.BackColor = Color.FromArgb(243, 229, 245);
            lblChiDinhTreo.ForeColor = Color.FromArgb(74, 20, 140);
        }
        else
        {
            lblChiDinhTreo.Text = $"Không có chỉ định treo → Vào hàng chờ Phòng 1  |  {apptNote}";
            lblChiDinhTreo.BackColor = Color.FromArgb(232, 245, 233);
            lblChiDinhTreo.ForeColor = Color.FromArgb(27, 94, 32);
        }
    }

    private string AutoDetectRegistrationType(PatientDto patient)
    {
        if (patient.AppointmentTime is DateTime apptTime)
        {
            var localTime = apptTime.ToLocalTime();
            var diffMinutes = Math.Abs((DateTime.Now - localTime).TotalMinutes);
            if (diffMinutes <= MaxAppointmentOffset.TotalMinutes)
            {
                radCoHen.Checked = true;
                _detectedAppointmentTime = apptTime;
                return $"Có lịch hẹn {localTime:HH:mm} (đúng giờ)";
            }

            radVangLai.Checked = true;
            _detectedAppointmentTime = null;
            return $"Có lịch hẹn {localTime:HH:mm} nhưng lệch >15p → Vãng lai";
        }

        if (patient.HasAppointment ||
            string.Equals(patient.SuggestedRegistrationType, RegistrationType.Appointment, StringComparison.OrdinalIgnoreCase))
        {
            radCoHen.Checked = true;
            _detectedAppointmentTime = null;
            return "Có lịch hẹn hôm nay";
        }

        radVangLai.Checked = true;
        _detectedAppointmentTime = null;
        return "Khách vãng lai";
    }

    private void btnTaoMoi_Click(object sender, EventArgs e)
    {
        txtMaBN.Clear();
        txtHoTen.Clear();
        numNamSinh.Value = 1995;
        cboGioiTinh.SelectedIndex = 0;
        txtSoDienThoai.Clear();
        txtDiaChi.Clear();
        radVangLai.Checked = true;
        lblChiDinhTreo.Text = "Không có chỉ định treo → Vào hàng chờ Phòng 1";
        lblChiDinhTreo.BackColor = Color.FromArgb(232, 245, 233);
        lblChiDinhTreo.ForeColor = Color.FromArgb(27, 94, 32);
        _autoFilledPatientId = null;
        _autoFilledPatientName = null;
        _detectedAppointmentTime = null;
        _regQueue.ResetSingleKey();
        txtHoTen.Focus();
    }

    private void ClearAutoFilledIdIfNameChanged()
    {
        // If the previous new patient was auto-assigned a PatientId and the operator overwrites
        // the name without clicking "Tạo mới", clear the read-only PatientId so the new person
        // isn't registered under the previous patient's ID.
        if (_autoFilledPatientId is not null &&
            !string.Equals(txtHoTen.Text.Trim(), _autoFilledPatientName, StringComparison.Ordinal))
        {
            if (txtMaBN.Text == _autoFilledPatientId)
            {
                txtMaBN.Clear();
            }
            _autoFilledPatientId = null;
            _autoFilledPatientName = null;
            _detectedAppointmentTime = null;
            _regQueue.ResetSingleKey();
        }
    }

    private async void btnDangKy_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Vui lòng nhập họ tên bệnh nhân.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return;
        }

        btnDangKy.Enabled = false;
        try
        {
            var req = new RegisterPatientRequest
            {
                PatientId = string.IsNullOrWhiteSpace(txtMaBN.Text) ? null : txtMaBN.Text.Trim(),
                FullName = txtHoTen.Text.Trim(),
                BirthYear = (int)numNamSinh.Value,
                Gender = cboGioiTinh.SelectedItem?.ToString() ?? "Nam",
                Phone = txtSoDienThoai.Text.Trim(),
                Address = txtDiaChi.Text.Trim(),
                RegistrationType = radCoHen.Checked ? RegistrationType.Appointment : RegistrationType.WalkIn,
                AppointmentTime = radCoHen.Checked ? _detectedAppointmentTime : null
            };

            var wasNewPatient = string.IsNullOrWhiteSpace(req.PatientId);
            // D5: Reuse CurrentSingleKey for retries of the same patient; auto-rotates if patient info changes.
            var res = await _regQueue.RegisterSingleAsync(req);
            if (res.Ok && res.Data is not null)
            {
                var d = res.Data;
                txtMaBN.Text = d.PatientId;
                if (wasNewPatient)
                {
                    _autoFilledPatientId = d.PatientId;
                    _autoFilledPatientName = req.FullName;
                }
                var retryTag = d.IsDuplicateRetry ? " (Idempotent retry)" : string.Empty;
                lblSttVuaCap.Text = $"STT: {d.QueueNumber} → {d.AssignedRoom} (VT #{d.QueuePosition}){retryTag}";
            }
            else
            {
                MessageBox.Show(
                    $"{res.ErrorMessage}\n\n(Giữ nguyên mã Idempotency Key để bấm lại an toàn khi có mạng.)",
                    "Quầy nhận bệnh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        finally
        {
            btnDangKy.Enabled = true;
        }
    }

    private async void btnDangKy10_Click(object sender, EventArgs e)
    {
        var batch = Enumerable.Range(1, 10).Select(i => new RegisterPatientRequest
        {
            FullName = $"Bệnh nhân Demo D5-{Environment.TickCount64 % 10000}-{i}",
            BirthYear = 1985 + i,
            Gender = i % 2 == 0 ? "Nữ" : "Nam",
            Phone = $"090000{i:D4}",
            Address = "TP.HCM",
            RegistrationType = i % 2 == 0 ? RegistrationType.Appointment : RegistrationType.WalkIn
        });

        await _regQueue.EnqueueAndFlushBatchAsync(batch);
    }

    private async void btnLamMoi_Click(object sender, EventArgs e)
    {
        await _client.SyncStateAsync();
    }

    internal static (string Host, int Port) ParseServerAddress(string serverAddress)
    {
        var parts = serverAddress.Split(':', StringSplitOptions.TrimEntries);
        var host = parts.Length > 0 && !string.IsNullOrWhiteSpace(parts[0]) ? parts[0] : "127.0.0.1";
        var port = parts.Length > 1 && int.TryParse(parts[1], out var p) ? p : 5000;
        return (host, port);
    }
}
