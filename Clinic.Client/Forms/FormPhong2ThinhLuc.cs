namespace Clinic.Client.Forms;

public partial class FormPhong2ThinhLuc : Form
{
    private string? _selectedImagePath;

    public FormPhong2ThinhLuc(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"â— MÃ¡y chá»§: {serverAddress} (ChÆ°a káº¿t ná»‘i)";
    }

    private void btnGoiTiepTheo_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ gá»i bá»‡nh nhÃ¢n tiáº¿p theo trong hÃ ng chá» PhÃ²ng 2 tá»« mÃ¡y chá»§ TCP.", "PhÃ²ng 2 - Äo thÃ­nh lá»±c", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnChonAnh_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chá»n hÃ¬nh áº£nh thÃ­nh lá»±c Ä‘á»“",
            Filter = "HÃ¬nh áº£nh (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Táº¥t cáº£ tá»‡p (*.*)|*.*"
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
            MessageBox.Show("Vui lÃ²ng chá»n hÃ¬nh áº£nh thÃ­nh lá»±c Ä‘á»“ trÆ°á»›c khi lÆ°u.", "Thiáº¿u tá»‡p káº¿t quáº£", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Sáº½ gá»­i áº£nh thÃ­nh lá»±c Ä‘á»“ & káº¿t luáº­n lÃªn mÃ¡y chá»§ TCP vÃ  chuyá»ƒn bá»‡nh nhÃ¢n quay láº¡i hÃ ng chá» PhÃ²ng 1.", "PhÃ²ng 2 - Äo thÃ­nh lá»±c", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
