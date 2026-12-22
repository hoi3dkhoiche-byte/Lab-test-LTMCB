namespace Clinic.Client.Forms;

public partial class FormQuayThuoc : Form
{
    public FormQuayThuoc(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"â— MÃ¡y chá»§: {serverAddress} (ChÆ°a káº¿t ná»‘i)";
    }

    private void btnGoiLayThuoc_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ gá»i sá»‘ bá»‡nh nhÃ¢n Ä‘ang chá»n vÃ  Ä‘á»•i tráº¡ng thÃ¡i sang 'Má»i Ä‘áº¿n láº¥y thuá»‘c'.", "Quáº§y thuá»‘c", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnPhatThuoc_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ xÃ¡c nháº­n phÃ¡t thuá»‘c qua mÃ¡y chá»§ TCP vÃ  cho bá»‡nh nhÃ¢n rá»i há»‡ thá»‘ng (hoÃ n táº¥t).", "Quáº§y thuá»‘c", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnPhatTheoStt_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSttThuPhat.Text))
        {
            MessageBox.Show("Nháº­p STT bá»‡nh nhÃ¢n cáº§n phÃ¡t thuá»‘c.", "Quáº§y thuá»‘c", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show($"Sáº½ gá»­i lá»‡nh phÃ¡t thuá»‘c cho STT {txtSttThuPhat.Text.Trim()}. Náº¿u bá»‡nh nhÃ¢n chÆ°a cÃ³ toa (VD Ä‘ang chá» PhÃ²ng 1), mÃ¡y chá»§ sáº½ tá»« chá»‘i kÃ¨m lÃ½ do (ká»‹ch báº£n D7).", "Kiá»ƒm tra phÃ¡t thuá»‘c", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
