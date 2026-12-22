namespace Clinic.Client.Forms;

public partial class FormQuayNhanBenh : Form
{
    public FormQuayNhanBenh(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"● Máy chủ: {serverAddress} (Chưa kết nối)";
        cboGioiTinh.SelectedIndex = 0;
        cboLocPhong.SelectedIndex = 0;
        cboLocTrangThai.SelectedIndex = 0;
    }

    private void btnTimKiem_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Chức năng tìm hồ sơ bệnh nhân cũ sẽ nối với tầng TCP Server.", "Quầy nhận bệnh", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        txtHoTen.Focus();
    }

    private void btnDangKy_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Vui lòng nhập họ tên bệnh nhân.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return;
        }

        MessageBox.Show("Sẽ gửi yêu cầu đăng ký & cấp STT qua socket TCP (có Idempotency Key).", "Quầy nhận bệnh", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDangKy10_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ gửi 10 yêu cầu đăng ký liên tiếp qua socket TCP (kịch bản D5).", "Đăng ký 10 bệnh nhân", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ tải lại danh sách hàng chờ từ máy chủ.", "Làm mới", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
