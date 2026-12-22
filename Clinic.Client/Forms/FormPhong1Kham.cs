namespace Clinic.Client.Forms;

public partial class FormPhong1Kham : Form
{
    public FormPhong1Kham(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"● Máy chủ: {serverAddress} (Chưa kết nối)";
        cboChiDinhLanSau.SelectedIndex = 0;
    }

    private void btnGoiTiepTheo_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ gọi bệnh nhân đầu hàng chờ Phòng 1 từ máy chủ TCP.", "Phòng 1", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnChiDinhThinhLuc_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ gửi yêu cầu chuyển bệnh nhân sang Phòng 2 (Đo thính lực). Nếu lần khám này đã đo rồi, máy chủ sẽ từ chối kèm lý do.", "Chỉ định đo thính lực", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnChiDinhNoiSoi_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ gửi yêu cầu chuyển bệnh nhân sang Phòng 3 (Nội soi). Nếu lần khám này đã nội soi rồi, máy chủ sẽ từ chối kèm lý do.", "Chỉ định nội soi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private void btnHoanTatKham_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ lưu kết quả khám, toa thuốc, chỉ định lần sau (nếu có) và chuyển bệnh nhân sang Quầy thuốc.", "Hoàn tất khám", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
