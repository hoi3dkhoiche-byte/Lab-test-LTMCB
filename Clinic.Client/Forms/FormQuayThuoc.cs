namespace Clinic.Client.Forms;

public partial class FormQuayThuoc : Form
{
    public FormQuayThuoc(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"● Máy chủ: {serverAddress} (Chưa kết nối)";
    }

    private void btnGoiLayThuoc_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ gọi số bệnh nhân đang chọn và đổi trạng thái sang 'Mời đến lấy thuốc'.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnPhatThuoc_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ xác nhận phát thuốc qua máy chủ TCP và cho bệnh nhân rời hệ thống (hoàn tất).", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnPhatTheoStt_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSttThuPhat.Text))
        {
            MessageBox.Show("Nhập STT bệnh nhân cần phát thuốc.", "Quầy thuốc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show($"Sẽ gửi lệnh phát thuốc cho STT {txtSttThuPhat.Text.Trim()}. Nếu bệnh nhân chưa có toa (VD đang chờ Phòng 1), máy chủ sẽ từ chối kèm lý do (kịch bản D7).", "Kiểm tra phát thuốc", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
