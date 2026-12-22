namespace Clinic.Client.Forms;

public partial class FormQuayNhanBenh : Form
{
    public FormQuayNhanBenh(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"â— MÃ¡y chá»§: {serverAddress} (ChÆ°a káº¿t ná»‘i)";
        cboGioiTinh.SelectedIndex = 0;
        cboLocPhong.SelectedIndex = 0;
        cboLocTrangThai.SelectedIndex = 0;
    }

    private void btnTimKiem_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Chá»©c nÄƒng tÃ¬m há»“ sÆ¡ bá»‡nh nhÃ¢n cÅ© sáº½ ná»‘i vá»›i táº§ng TCP Server.", "Quáº§y nháº­n bá»‡nh", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        lblChiDinhTreo.Text = "KhÃ´ng cÃ³ chá»‰ Ä‘á»‹nh treo â†’ VÃ o hÃ ng chá» PhÃ²ng 1";
        lblChiDinhTreo.BackColor = Color.FromArgb(232, 245, 233);
        lblChiDinhTreo.ForeColor = Color.FromArgb(27, 94, 32);
        txtHoTen.Focus();
    }

    private void btnDangKy_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Vui lÃ²ng nháº­p há» tÃªn bá»‡nh nhÃ¢n.", "Thiáº¿u thÃ´ng tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return;
        }

        MessageBox.Show("Sáº½ gá»­i yÃªu cáº§u Ä‘Äƒng kÃ½ & cáº¥p STT qua socket TCP (cÃ³ Idempotency Key).", "Quáº§y nháº­n bá»‡nh", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDangKy10_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ gá»­i 10 yÃªu cáº§u Ä‘Äƒng kÃ½ liÃªn tiáº¿p qua socket TCP (ká»‹ch báº£n D5).", "ÄÄƒng kÃ½ 10 bá»‡nh nhÃ¢n", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ táº£i láº¡i danh sÃ¡ch hÃ ng chá» tá»« mÃ¡y chá»§.", "LÃ m má»›i", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
