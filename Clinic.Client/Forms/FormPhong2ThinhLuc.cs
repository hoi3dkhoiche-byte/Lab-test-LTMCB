namespace Clinic.Client.Forms;

public partial class FormPhong2ThinhLuc : Form
{
    private string? _selectedImagePath;

    public FormPhong2ThinhLuc(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"● Máy chủ: {serverAddress} (Chưa kết nối)";
    }

    private void btnGoiTiepTheo_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ gọi bệnh nhân tiếp theo trong hàng chờ Phòng 2 từ máy chủ TCP.", "Phòng 2 - Đo thính lực", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnChonAnh_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn hình ảnh thính lực đồ",
            Filter = "Hình ảnh (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Tất cả tệp (*.*)|*.*"
        };

        if (ofd.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        _selectedImagePath = ofd.FileName;
        var info = new FileInfo(_selectedImagePath);
        lblFileInfo.Text = $"{info.Name} ({info.Length / 1024.0 / 1024.0:F2} MB)";

        try
        {
            picThinhLuc.Image?.Dispose();
            using var fs = new FileStream(_selectedImagePath, FileMode.Open, FileAccess.Read);
            picThinhLuc.Image = Image.FromStream(fs);
        }
        catch
        {
            picThinhLuc.Image = null;
        }
    }

    private void btnHoanTat_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_selectedImagePath))
        {
            MessageBox.Show("Vui lòng chọn hình ảnh thính lực đồ trước khi lưu.", "Thiếu tệp kết quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Sẽ gửi ảnh thính lực đồ & kết luận lên máy chủ TCP và chuyển bệnh nhân quay lại hàng chờ Phòng 1.", "Phòng 2 - Đo thính lực", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
