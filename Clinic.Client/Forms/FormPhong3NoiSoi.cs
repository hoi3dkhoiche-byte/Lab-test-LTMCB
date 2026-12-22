namespace Clinic.Client.Forms;

public partial class FormPhong3NoiSoi : Form
{
    private string? _selectedFilePath;

    public FormPhong3NoiSoi(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"● Máy chủ: {serverAddress} (Chưa kết nối)";
    }

    private void btnGoiTiepTheo_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sẽ gọi bệnh nhân tiếp theo trong hàng chờ Phòng 3 từ máy chủ TCP.", "Phòng 3 - Nội soi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnChonFile_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chọn tệp / hình ảnh kết quả nội soi",
            Filter = "Hình ảnh & Tài liệu (*.png;*.jpg;*.jpeg;*.bmp;*.pdf;*.zip)|*.png;*.jpg;*.jpeg;*.bmp;*.pdf;*.zip|Tất cả tệp (*.*)|*.*"
        };

        if (ofd.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        _selectedFilePath = ofd.FileName;
        var info = new FileInfo(_selectedFilePath);
        lblFileInfo.Text = $"{info.Name} ({info.Length / 1024.0 / 1024.0:F2} MB)";

        try
        {
            picNoiSoi.Image?.Dispose();
            using var fs = new FileStream(_selectedFilePath, FileMode.Open, FileAccess.Read);
            picNoiSoi.Image = Image.FromStream(fs);
        }
        catch
        {
            picNoiSoi.Image = null;
        }
    }

    private void btnHoanTat_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_selectedFilePath))
        {
            MessageBox.Show("Vui lòng chọn file / ảnh kết quả nội soi trước khi tải lên.", "Thiếu tệp kết quả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Sẽ truyền file ảnh nội soi qua lớp đóng khung TCP tự viết (kịch bản D6) và đánh dấu đã nội soi để chuyển bệnh nhân về hàng chờ Phòng 1.", "Phòng 3 - Nội soi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
