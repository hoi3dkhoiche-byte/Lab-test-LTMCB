namespace Clinic.Client.Forms;

public partial class FormPhong3NoiSoi : Form
{
    private string? _selectedFilePath;

    public FormPhong3NoiSoi(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"â— MÃ¡y chá»§: {serverAddress} (ChÆ°a káº¿t ná»‘i)";
    }

    private void btnGoiTiepTheo_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ gá»i bá»‡nh nhÃ¢n tiáº¿p theo trong hÃ ng chá» PhÃ²ng 3 tá»« mÃ¡y chá»§ TCP.", "PhÃ²ng 3 - Ná»™i soi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnChonFile_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Chá»n tá»‡p / hÃ¬nh áº£nh káº¿t quáº£ ná»™i soi",
            Filter = "HÃ¬nh áº£nh & TÃ i liá»‡u (*.png;*.jpg;*.jpeg;*.bmp;*.pdf;*.zip)|*.png;*.jpg;*.jpeg;*.bmp;*.pdf;*.zip|Táº¥t cáº£ tá»‡p (*.*)|*.*"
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
            MessageBox.Show("Vui lÃ²ng chá»n file / áº£nh káº¿t quáº£ ná»™i soi trÆ°á»›c khi táº£i lÃªn.", "Thiáº¿u tá»‡p káº¿t quáº£", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Sáº½ truyá»n file áº£nh ná»™i soi qua lá»›p Ä‘Ã³ng khung TCP tá»± viáº¿t (ká»‹ch báº£n D6) vÃ  Ä‘Ã¡nh dáº¥u Ä‘Ã£ ná»™i soi Ä‘á»ƒ chuyá»ƒn bá»‡nh nhÃ¢n vá» hÃ ng chá» PhÃ²ng 1.", "PhÃ²ng 3 - Ná»™i soi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
