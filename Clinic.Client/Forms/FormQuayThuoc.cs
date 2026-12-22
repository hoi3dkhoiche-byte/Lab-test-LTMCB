using Clinic.Client.Network;
using Clinic.Protocol.Messages;
using Clinic.Protocol.Models;

namespace Clinic.Client.Forms;

public partial class FormQuayThuoc : Form
{
    private readonly ClinicTcpClient _client;
    private List<QueueItemDto> _pharmacyQueue = new();
    private QueueItemDto? _selectedVisit;

    public FormQuayThuoc(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        var (host, port) = FormQuayNhanBenh.ParseServerAddress(serverAddress);

        _client = new ClinicTcpClient(host, port, StationRole.Pharmacy);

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
        _pharmacyQueue = snapshot.PharmacyQueue;
        dgvChoThuoc.Rows.Clear();
        foreach (var item in _pharmacyQueue)
        {
            dgvChoThuoc.Rows.Add(
                item.QueueNumber,
                item.PatientId,
                item.PatientName,
                PatientStatus.ToDisplayText(item.Status));
        }

        // D4: Keep/restore currently called pharmacy visit across reconnects.
        if (_selectedVisit is not null)
        {
            var updated = _pharmacyQueue.FirstOrDefault(v => v.VisitId == _selectedVisit.VisitId);
            if (updated is not null)
            {
                _selectedVisit = updated;
            }
            else
            {
                _selectedVisit = null;
                lblThongTinToa.Text = "Chưa chọn bệnh nhân";
                dgvChiTietToa.Rows.Clear();
                lblTaiKhamInfo.Text = string.Empty;
            }
        }
        else
        {
            var called = _pharmacyQueue.FirstOrDefault(v => v.Status == PatientStatus.CalledPharmacy);
            if (called is not null)
            {
                _selectedVisit = called;
                lblThongTinToa.Text = $"STT {called.QueueNumber} — {called.PatientName} (Mời đến lấy thuốc)";
            }
        }
    }

    private async void btnGoiLayThuoc_Click(object sender, EventArgs e)
    {
        if (dgvChoThuoc.SelectedRows.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn bệnh nhân trong hàng chờ Quầy thuốc.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var idx = dgvChoThuoc.SelectedRows[0].Index;
        if (idx < 0 || idx >= _pharmacyQueue.Count)
            return;

        var visit = _pharmacyQueue[idx];
        var res = await _client.SendRequestAsync<CallPharmacyRequest, CallPharmacyResponse>(
            ProtocolActions.CallPharmacy,
            new CallPharmacyRequest { VisitId = visit.VisitId });

        if (!res.Ok || res.Data is null)
        {
            MessageBox.Show(res.ErrorMessage ?? "Không thể gọi lấy thuốc.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _selectedVisit = res.Data.Visit ?? visit;
        lblThongTinToa.Text = $"STT {_selectedVisit.QueueNumber} — {_selectedVisit.PatientName} | Chẩn đoán: {res.Data.Diagnosis}";

        dgvChiTietToa.Rows.Clear();
        foreach (var p in res.Data.PrescriptionItems)
        {
            dgvChiTietToa.Rows.Add(p.MedicineName, p.Dosage, p.Quantity);
        }

        lblTaiKhamInfo.Text = res.Data.HasFollowUp
            ? $"Tái khám: {res.Data.FollowUpDate?.ToLocalTime():dd/MM/yyyy} | Chỉ định lần sau: {res.Data.NextVisitOrder ?? "Không"}"
            : "Không có lịch tái khám.";
    }

    private async void btnPhatThuoc_Click(object sender, EventArgs e)
    {
        if (_selectedVisit is null)
        {
            MessageBox.Show("Vui lòng gọi bệnh nhân lấy thuốc trước khi phát thuốc.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = await _client.SendRequestAsync<DispenseMedicineRequest, GenericOkResponse>(
            ProtocolActions.DispenseMedicine,
            new DispenseMedicineRequest { VisitId = _selectedVisit.VisitId });

        if (!res.Ok)
        {
            MessageBox.Show(res.ErrorMessage ?? "Không thể phát thuốc.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Đã phát thuốc. Bệnh nhân hoàn tất khám và rời hệ thống.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _selectedVisit = null;
        lblThongTinToa.Text = "Chưa chọn bệnh nhân";
        dgvChiTietToa.Rows.Clear();
        lblTaiKhamInfo.Text = string.Empty;
    }

    private async void btnPhatTheoStt_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtSttThuPhat.Text.Trim(), out var stt))
        {
            MessageBox.Show("Nhập STT hợp lệ cần phát thuốc.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = await _client.SendRequestAsync<DispenseMedicineRequest, GenericOkResponse>(
            ProtocolActions.DispenseMedicine,
            new DispenseMedicineRequest { QueueNumber = stt });

        if (!res.Ok)
        {
            // D7: Display clear server rejection reason when patient has no prescription yet.
            MessageBox.Show(res.ErrorMessage ?? $"Từ chối phát thuốc cho STT {stt}.", "Từ chối phát thuốc", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show($"Đã phát thuốc cho STT {stt}.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
