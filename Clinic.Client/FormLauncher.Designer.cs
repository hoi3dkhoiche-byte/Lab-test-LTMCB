namespace Clinic.Client;

partial class FormLauncher
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        grpServer = new GroupBox();
        lblIp = new Label();
        txtServerIp = new TextBox();
        lblPort = new Label();
        numPort = new NumericUpDown();
        grpStations = new GroupBox();
        btnQuayNhanBenh = new Button();
        btnPhong1 = new Button();
        btnPhong2 = new Button();
        btnPhong3 = new Button();
        btnQuayThuoc = new Button();
        btnMoTatCa = new Button();
        pnlHeader.SuspendLayout();
        grpServer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
        grpStations.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(15, 76, 129);
        pnlHeader.Controls.Add(lblSubtitle);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(464, 78);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(20, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(341, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "PHÃ’NG KHÃM TAI MÅ¨I Há»ŒNG";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(207, 226, 243);
        lblSubtitle.Location = new Point(21, 45);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(275, 17);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Chá»n vai trÃ² mÃ¡y khÃ¡ch Ä‘á»ƒ má»Ÿ cá»­a sá»• lÃ m viá»‡c";
        // 
        // grpServer
        // 
        grpServer.Controls.Add(numPort);
        grpServer.Controls.Add(lblPort);
        grpServer.Controls.Add(txtServerIp);
        grpServer.Controls.Add(lblIp);
        grpServer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpServer.Location = new Point(20, 94);
        grpServer.Name = "grpServer";
        grpServer.Size = new Size(424, 68);
        grpServer.TabIndex = 1;
        grpServer.TabStop = false;
        grpServer.Text = "Cáº¥u hÃ¬nh mÃ¡y chá»§ TCP";
        // 
        // lblIp
        // 
        lblIp.AutoSize = true;
        lblIp.Font = new Font("Segoe UI", 9.5F);
        lblIp.Location = new Point(14, 30);
        lblIp.Name = "lblIp";
        lblIp.Size = new Size(65, 17);
        lblIp.TabIndex = 0;
        lblIp.Text = "IP Server:";
        // 
        // txtServerIp
        // 
        txtServerIp.Font = new Font("Segoe UI", 9.5F);
        txtServerIp.Location = new Point(85, 27);
        txtServerIp.Name = "txtServerIp";
        txtServerIp.Size = new Size(165, 24);
        txtServerIp.TabIndex = 1;
        txtServerIp.Text = "127.0.0.1";
        // 
        // lblPort
        // 
        lblPort.AutoSize = true;
        lblPort.Font = new Font("Segoe UI", 9.5F);
        lblPort.Location = new Point(268, 30);
        lblPort.Name = "lblPort";
        lblPort.Size = new Size(40, 17);
        lblPort.TabIndex = 2;
        lblPort.Text = "Cá»•ng:";
        // 
        // numPort
        // 
        numPort.Font = new Font("Segoe UI", 9.5F);
        numPort.Location = new Point(314, 27);
        numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numPort.Name = "numPort";
        numPort.Size = new Size(94, 24);
        numPort.TabIndex = 3;
        numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
        // 
        // grpStations
        // 
        grpStations.Controls.Add(btnMoTatCa);
        grpStations.Controls.Add(btnQuayThuoc);
        grpStations.Controls.Add(btnPhong3);
        grpStations.Controls.Add(btnPhong2);
        grpStations.Controls.Add(btnPhong1);
        grpStations.Controls.Add(btnQuayNhanBenh);
        grpStations.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpStations.Location = new Point(20, 174);
        grpStations.Name = "grpStations";
        grpStations.Size = new Size(424, 314);
        grpStations.TabIndex = 2;
        grpStations.TabStop = false;
        grpStations.Text = "Má»Ÿ mÃ n hÃ¬nh tráº¡m lÃ m viá»‡c";
        // 
        // btnQuayNhanBenh
        // 
        btnQuayNhanBenh.BackColor = Color.FromArgb(25, 118, 210);
        btnQuayNhanBenh.FlatAppearance.BorderSize = 0;
        btnQuayNhanBenh.FlatStyle = FlatStyle.Flat;
        btnQuayNhanBenh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnQuayNhanBenh.ForeColor = Color.White;
        btnQuayNhanBenh.Location = new Point(16, 30);
        btnQuayNhanBenh.Name = "btnQuayNhanBenh";
        btnQuayNhanBenh.Size = new Size(392, 40);
        btnQuayNhanBenh.TabIndex = 0;
        btnQuayNhanBenh.Text = "1. Quáº§y nháº­n bá»‡nh (ÄÄƒng kÃ½ & Äiá»u phá»‘i)";
        btnQuayNhanBenh.UseVisualStyleBackColor = false;
        btnQuayNhanBenh.Click += btnQuayNhanBenh_Click;
        // 
        // btnPhong1
        // 
        btnPhong1.BackColor = Color.FromArgb(0, 137, 123);
        btnPhong1.FlatAppearance.BorderSize = 0;
        btnPhong1.FlatStyle = FlatStyle.Flat;
        btnPhong1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPhong1.ForeColor = Color.White;
        btnPhong1.Location = new Point(16, 78);
        btnPhong1.Name = "btnPhong1";
        btnPhong1.Size = new Size(392, 40);
        btnPhong1.TabIndex = 1;
        btnPhong1.Text = "2. PhÃ²ng 1 - BÃ¡c sÄ© khÃ¡m & KÃª toa";
        btnPhong1.UseVisualStyleBackColor = false;
        btnPhong1.Click += btnPhong1_Click;
        // 
        // btnPhong2
        // 
        btnPhong2.BackColor = Color.FromArgb(2, 136, 209);
        btnPhong2.FlatAppearance.BorderSize = 0;
        btnPhong2.FlatStyle = FlatStyle.Flat;
        btnPhong2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPhong2.ForeColor = Color.White;
        btnPhong2.Location = new Point(16, 126);
        btnPhong2.Name = "btnPhong2";
        btnPhong2.Size = new Size(392, 40);
        btnPhong2.TabIndex = 2;
        btnPhong2.Text = "3. PhÃ²ng 2 - Äo thÃ­nh lá»±c";
        btnPhong2.UseVisualStyleBackColor = false;
        btnPhong2.Click += btnPhong2_Click;
        // 
        // btnPhong3
        // 
        btnPhong3.BackColor = Color.FromArgb(123, 31, 162);
        btnPhong3.FlatAppearance.BorderSize = 0;
        btnPhong3.FlatStyle = FlatStyle.Flat;
        btnPhong3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPhong3.ForeColor = Color.White;
        btnPhong3.Location = new Point(16, 174);
        btnPhong3.Name = "btnPhong3";
        btnPhong3.Size = new Size(392, 40);
        btnPhong3.TabIndex = 3;
        btnPhong3.Text = "4. PhÃ²ng 3 - Ná»™i soi Tai MÅ©i Há»ng";
        btnPhong3.UseVisualStyleBackColor = false;
        btnPhong3.Click += btnPhong3_Click;
        // 
        // btnQuayThuoc
        // 
        btnQuayThuoc.BackColor = Color.FromArgb(230, 81, 0);
        btnQuayThuoc.FlatAppearance.BorderSize = 0;
        btnQuayThuoc.FlatStyle = FlatStyle.Flat;
        btnQuayThuoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnQuayThuoc.ForeColor = Color.White;
        btnQuayThuoc.Location = new Point(16, 222);
        btnQuayThuoc.Name = "btnQuayThuoc";
        btnQuayThuoc.Size = new Size(392, 40);
        btnQuayThuoc.TabIndex = 4;
        btnQuayThuoc.Text = "5. PhÃ²ng 4 - Quáº§y thuá»‘c";
        btnQuayThuoc.UseVisualStyleBackColor = false;
        btnQuayThuoc.Click += btnQuayThuoc_Click;
        // 
        // btnMoTatCa
        // 
        btnMoTatCa.BackColor = Color.FromArgb(55, 71, 79);
        btnMoTatCa.FlatAppearance.BorderSize = 0;
        btnMoTatCa.FlatStyle = FlatStyle.Flat;
        btnMoTatCa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnMoTatCa.ForeColor = Color.White;
        btnMoTatCa.Location = new Point(16, 270);
        btnMoTatCa.Name = "btnMoTatCa";
        btnMoTatCa.Size = new Size(392, 32);
        btnMoTatCa.TabIndex = 5;
        btnMoTatCa.Text = "Má»Ÿ nhanh táº¥t cáº£ 5 cá»­a sá»•";
        btnMoTatCa.UseVisualStyleBackColor = false;
        btnMoTatCa.Click += btnMoTatCa_Click;
        // 
        // FormLauncher
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(464, 504);
        Controls.Add(grpStations);
        Controls.Add(grpServer);
        Controls.Add(pnlHeader);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormLauncher";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PhÃ²ng khÃ¡m TMH - Khá»Ÿi cháº¡y tráº¡m mÃ¡y khÃ¡ch";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpServer.ResumeLayout(false);
        grpServer.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
        grpStations.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblSubtitle;
    private GroupBox grpServer;
    private Label lblIp;
    private TextBox txtServerIp;
    private Label lblPort;
    private NumericUpDown numPort;
    private GroupBox grpStations;
    private Button btnQuayNhanBenh;
    private Button btnPhong1;
    private Button btnPhong2;
    private Button btnPhong3;
    private Button btnQuayThuoc;
    private Button btnMoTatCa;
}
