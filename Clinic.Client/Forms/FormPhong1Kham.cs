namespace Clinic.Client.Forms;

public partial class FormPhong1Kham : Form
{
    public FormPhong1Kham(string serverAddress = "127.0.0.1:5000")
    {
        InitializeComponent();
        lblTrangThaiKetNoi.Text = $"â— MÃ¡y chá»§: {serverAddress} (ChÆ°a káº¿t ná»‘i)";
        cboChiDinhLanSau.SelectedIndex = 0;
    }

    private void btnGoiTiepTheo_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ gá»i bá»‡nh nhÃ¢n Ä‘áº§u hÃ ng chá» PhÃ²ng 1 tá»« mÃ¡y chá»§ TCP.", "PhÃ²ng 1", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnChiDinhThinhLuc_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ gá»­i yÃªu cáº§u chuyá»ƒn bá»‡nh nhÃ¢n sang PhÃ²ng 2 (Äo thÃ­nh lá»±c). Náº¿u láº§n khÃ¡m nÃ y Ä‘Ã£ Ä‘o rá»“i, mÃ¡y chá»§ sáº½ tá»« chá»‘i kÃ¨m lÃ½ do.", "Chá»‰ Ä‘á»‹nh Ä‘o thÃ­nh lá»±c", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnChiDinhNoiSoi_Click(object sender, EventArgs e)
    {
        MessageBox.Show("Sáº½ gá»­i yÃªu cáº§u chuyá»ƒn bá»‡nh nhÃ¢n sang PhÃ²ng 3 (Ná»™i soi). Náº¿u láº§n khÃ¡m nÃ y Ä‘Ã£ ná»™i soi rá»“i, mÃ¡y chá»§ sáº½ tá»« chá»‘i kÃ¨m lÃ½ do.", "Chá»‰ Ä‘á»‹nh ná»™i soi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnThemThuoc_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTenThuoc.Text))
        {
            MessageBox.Show("Vui lÃ²ng nháº­p tÃªn thuá»‘c.", "KÃª toa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        MessageBox.Show("Sáº½ lÆ°u káº¿t quáº£ khÃ¡m, toa thuá»‘c, chá»‰ Ä‘á»‹nh láº§n sau (náº¿u cÃ³) vÃ  chuyá»ƒn bá»‡nh nhÃ¢n sang Quáº§y thuá»‘c.", "HoÃ n táº¥t khÃ¡m", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
