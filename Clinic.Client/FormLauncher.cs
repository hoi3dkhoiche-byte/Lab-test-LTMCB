using Clinic.Client.Forms;

namespace Clinic.Client;

public partial class FormLauncher : Form
{
    public FormLauncher()
    {
        InitializeComponent();
    }

    private string ServerAddress => $"{txtServerIp.Text.Trim()}:{(int)numPort.Value}";

    private void btnQuayNhanBenh_Click(object sender, EventArgs e)
    {
        new FormQuayNhanBenh(ServerAddress).Show();
    }

    private void btnPhong1_Click(object sender, EventArgs e)
    {
        new FormPhong1Kham(ServerAddress).Show();
    }

    private void btnPhong2_Click(object sender, EventArgs e)
    {
        new FormPhong2ThinhLuc(ServerAddress).Show();
    }

    private void btnPhong3_Click(object sender, EventArgs e)
    {
        new FormPhong3NoiSoi(ServerAddress).Show();
    }

    private void btnQuayThuoc_Click(object sender, EventArgs e)
    {
        new FormQuayThuoc(ServerAddress).Show();
    }

    private void btnMoTatCa_Click(object sender, EventArgs e)
    {
        new FormQuayNhanBenh(ServerAddress).Show();
        new FormPhong1Kham(ServerAddress).Show();
        new FormPhong2ThinhLuc(ServerAddress).Show();
        new FormPhong3NoiSoi(ServerAddress).Show();
        new FormQuayThuoc(ServerAddress).Show();
    }
}
