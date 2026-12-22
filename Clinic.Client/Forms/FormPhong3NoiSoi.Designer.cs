namespace Clinic.Client.Forms;

partial class FormPhong3NoiSoi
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
        lblTrangThaiKetNoi = new Label();
        lblTitle = new Label();
        splitMain = new SplitContainer();
        grpHangCho = new GroupBox();
        dgvHangChoP3 = new DataGridView();
        colStt = new DataGridViewTextBoxColumn();
        colMaBN = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        btnGoiTiepTheo = new Button();
        grpKetQua = new GroupBox();
        btnHoanTat = new Button();
        prgUpload = new ProgressBar();
        txtMoTaNoiSoi = new TextBox();
        lblMoTa = new Label();
        picNoiSoi = new PictureBox();
        pnlChonFile = new Panel();
        lblFileInfo = new Label();
        btnChonFile = new Button();
        lblBenhNhan = new Label();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpHangCho.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHangChoP3).BeginInit();
        grpKetQua.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picNoiSoi).BeginInit();
        pnlChonFile.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(123, 31, 162);
        pnlHeader.Controls.Add(lblTrangThaiKetNoi);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1084, 54);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(16, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(320, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "PHÃ’NG 3 â€” Ná»˜I SOI TAI MÅ¨I Há»ŒNG";
        // 
        // lblTrangThaiKetNoi
        // 
        lblTrangThaiKetNoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTrangThaiKetNoi.AutoSize = true;
        lblTrangThaiKetNoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThaiKetNoi.ForeColor = Color.FromArgb(255, 241, 118);
        lblTrangThaiKetNoi.Location = new Point(780, 18);
        lblTrangThaiKetNoi.Name = "lblTrangThaiKetNoi";
        lblTrangThaiKetNoi.Size = new Size(288, 17);
        lblTrangThaiKetNoi.TabIndex = 1;
        lblTrangThaiKetNoi.Text = "â— MÃ¡y chá»§: 127.0.0.1:5000 (ChÆ°a káº¿t ná»‘i)";
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel1;
        splitMain.Location = new Point(0, 54);
        splitMain.Name = "splitMain";
        splitMain.Padding = new Padding(10);
        // 
        // splitMain.Panel1
        // 
        splitMain.Panel1.Controls.Add(grpHangCho);
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(grpKetQua);
        splitMain.Size = new Size(1084, 607);
        splitMain.SplitterDistance = 370;
        splitMain.TabIndex = 1;
        // 
        // grpHangCho
        // 
        grpHangCho.Controls.Add(dgvHangChoP3);
        grpHangCho.Controls.Add(btnGoiTiepTheo);
        grpHangCho.Dock = DockStyle.Fill;
        grpHangCho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpHangCho.Location = new Point(10, 10);
        grpHangCho.Name = "grpHangCho";
        grpHangCho.Size = new Size(350, 587);
        grpHangCho.TabIndex = 0;
        grpHangCho.TabStop = false;
        grpHangCho.Text = "HÃ ng chá» PhÃ²ng 3 (Ná»™i soi)";
        // 
        // btnGoiTiepTheo
        // 
        btnGoiTiepTheo.BackColor = Color.FromArgb(123, 31, 162);
        btnGoiTiepTheo.Dock = DockStyle.Top;
        btnGoiTiepTheo.FlatAppearance.BorderSize = 0;
        btnGoiTiepTheo.FlatStyle = FlatStyle.Flat;
        btnGoiTiepTheo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGoiTiepTheo.ForeColor = Color.White;
        btnGoiTiepTheo.Location = new Point(3, 20);
        btnGoiTiepTheo.Name = "btnGoiTiepTheo";
        btnGoiTiepTheo.Size = new Size(344, 40);
        btnGoiTiepTheo.TabIndex = 0;
        btnGoiTiepTheo.Text = "Gá»i bá»‡nh nhÃ¢n tiáº¿p theo";
        btnGoiTiepTheo.UseVisualStyleBackColor = false;
        btnGoiTiepTheo.Click += btnGoiTiepTheo_Click;
        // 
        // dgvHangChoP3
        // 
        dgvHangChoP3.AllowUserToAddRows = false;
        dgvHangChoP3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHangChoP3.BackgroundColor = Color.White;
        dgvHangChoP3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHangChoP3.Columns.AddRange(new DataGridViewColumn[] { colStt, colMaBN, colHoTen, colTrangThai });
        dgvHangChoP3.Dock = DockStyle.Fill;
        dgvHangChoP3.Location = new Point(3, 60);
        dgvHangChoP3.MultiSelect = false;
        dgvHangChoP3.Name = "dgvHangChoP3";
        dgvHangChoP3.ReadOnly = true;
        dgvHangChoP3.RowHeadersVisible = false;
        dgvHangChoP3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHangChoP3.Size = new Size(344, 524);
        dgvHangChoP3.TabIndex = 1;
        // 
        // colStt
        // 
        colStt.FillWeight = 55F;
        colStt.HeaderText = "STT";
        colStt.Name = "colStt";
        colStt.ReadOnly = true;
        // 
        // colMaBN
        // 
        colMaBN.FillWeight = 75F;
        colMaBN.HeaderText = "MÃ£ BN";
        colMaBN.Name = "colMaBN";
        colMaBN.ReadOnly = true;
        // 
        // colHoTen
        // 
        colHoTen.FillWeight = 135F;
        colHoTen.HeaderText = "Há» tÃªn";
        colHoTen.Name = "colHoTen";
        colHoTen.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.FillWeight = 90F;
        colTrangThai.HeaderText = "Tráº¡ng thÃ¡i";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // grpKetQua
        // 
        grpKetQua.Controls.Add(picNoiSoi);
        grpKetQua.Controls.Add(lblMoTa);
        grpKetQua.Controls.Add(txtMoTaNoiSoi);
        grpKetQua.Controls.Add(prgUpload);
        grpKetQua.Controls.Add(btnHoanTat);
        grpKetQua.Controls.Add(pnlChonFile);
        grpKetQua.Controls.Add(lblBenhNhan);
        grpKetQua.Dock = DockStyle.Fill;
        grpKetQua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpKetQua.Location = new Point(10, 10);
        grpKetQua.Name = "grpKetQua";
        grpKetQua.Padding = new Padding(10);
        grpKetQua.Size = new Size(690, 587);
        grpKetQua.TabIndex = 0;
        grpKetQua.TabStop = false;
        grpKetQua.Text = "Táº£i lÃªn hÃ¬nh áº£nh & MÃ´ táº£ káº¿t quáº£ ná»™i soi";
        // 
        // lblBenhNhan
        // 
        lblBenhNhan.BackColor = Color.FromArgb(243, 229, 245);
        lblBenhNhan.BorderStyle = BorderStyle.FixedSingle;
        lblBenhNhan.Dock = DockStyle.Top;
        lblBenhNhan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblBenhNhan.ForeColor = Color.FromArgb(74, 20, 140);
        lblBenhNhan.Location = new Point(10, 27);
        lblBenhNhan.Name = "lblBenhNhan";
        lblBenhNhan.Padding = new Padding(10, 0, 10, 0);
        lblBenhNhan.Size = new Size(670, 44);
        lblBenhNhan.TabIndex = 0;
        lblBenhNhan.Text = "Äang ná»™i soi: (ChÆ°a gá»i bá»‡nh nhÃ¢n) â€” STT: ---";
        lblBenhNhan.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlChonFile
        // 
        pnlChonFile.Controls.Add(lblFileInfo);
        pnlChonFile.Controls.Add(btnChonFile);
        pnlChonFile.Dock = DockStyle.Top;
        pnlChonFile.Location = new Point(10, 71);
        pnlChonFile.Name = "pnlChonFile";
        pnlChonFile.Size = new Size(670, 44);
        pnlChonFile.TabIndex = 1;
        // 
        // btnChonFile
        // 
        btnChonFile.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnChonFile.Location = new Point(0, 8);
        btnChonFile.Name = "btnChonFile";
        btnChonFile.Size = new Size(210, 30);
        btnChonFile.TabIndex = 0;
        btnChonFile.Text = "Chá»n file / áº£nh ná»™i soi (>=2MB)...";
        btnChonFile.UseVisualStyleBackColor = true;
        btnChonFile.Click += btnChonFile_Click;
        // 
        // lblFileInfo
        // 
        lblFileInfo.AutoSize = true;
        lblFileInfo.Font = new Font("Segoe UI", 9F);
        lblFileInfo.ForeColor = Color.DimGray;
        lblFileInfo.Location = new Point(220, 15);
        lblFileInfo.Name = "lblFileInfo";
        lblFileInfo.Size = new Size(165, 15);
        lblFileInfo.TabIndex = 1;
        lblFileInfo.Text = "(ChÆ°a chá»n tá»‡p káº¿t quáº£ ná»™i soi)";
        // 
        // picNoiSoi
        // 
        picNoiSoi.BackColor = Color.FromArgb(30, 30, 30);
        picNoiSoi.BorderStyle = BorderStyle.FixedSingle;
        picNoiSoi.Dock = DockStyle.Fill;
        picNoiSoi.Location = new Point(10, 115);
        picNoiSoi.Name = "picNoiSoi";
        picNoiSoi.Size = new Size(670, 287);
        picNoiSoi.SizeMode = PictureBoxSizeMode.Zoom;
        picNoiSoi.TabIndex = 2;
        picNoiSoi.TabStop = false;
        // 
        // lblMoTa
        // 
        lblMoTa.Dock = DockStyle.Bottom;
        lblMoTa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMoTa.Location = new Point(10, 402);
        lblMoTa.Name = "lblMoTa";
        lblMoTa.Padding = new Padding(0, 6, 0, 2);
        lblMoTa.Size = new Size(670, 26);
        lblMoTa.TabIndex = 3;
        lblMoTa.Text = "MÃ´ táº£ hÃ¬nh áº£nh ná»™i soi & Káº¿t luáº­n:";
        // 
        // txtMoTaNoiSoi
        // 
        txtMoTaNoiSoi.Dock = DockStyle.Bottom;
        txtMoTaNoiSoi.Font = new Font("Segoe UI", 9.5F);
        txtMoTaNoiSoi.Location = new Point(10, 428);
        txtMoTaNoiSoi.Multiline = true;
        txtMoTaNoiSoi.Name = "txtMoTaNoiSoi";
        txtMoTaNoiSoi.PlaceholderText = "Nháº­p mÃ´ táº£ niÃªm máº¡c mÅ©i, vÃ²m há»ng, mÃ ng nhÄ©...";
        txtMoTaNoiSoi.ScrollBars = ScrollBars.Vertical;
        txtMoTaNoiSoi.Size = new Size(670, 88);
        txtMoTaNoiSoi.TabIndex = 4;
        // 
        // prgUpload
        // 
        prgUpload.Dock = DockStyle.Bottom;
        prgUpload.Location = new Point(10, 516);
        prgUpload.Name = "prgUpload";
        prgUpload.Size = new Size(670, 16);
        prgUpload.TabIndex = 5;
        // 
        // btnHoanTat
        // 
        btnHoanTat.BackColor = Color.FromArgb(46, 125, 50);
        btnHoanTat.Dock = DockStyle.Bottom;
        btnHoanTat.FlatAppearance.BorderSize = 0;
        btnHoanTat.FlatStyle = FlatStyle.Flat;
        btnHoanTat.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnHoanTat.ForeColor = Color.White;
        btnHoanTat.Location = new Point(10, 532);
        btnHoanTat.Name = "btnHoanTat";
        btnHoanTat.Size = new Size(670, 45);
        btnHoanTat.TabIndex = 6;
        btnHoanTat.Text = "Táº£i lÃªn áº£nh & ÄÃ¡nh dáº¥u Ä‘Ã£ ná»™i soi (Chuyá»ƒn vá» PhÃ²ng 1)";
        btnHoanTat.UseVisualStyleBackColor = false;
        btnHoanTat.Click += btnHoanTat_Click;
        // 
        // FormPhong3NoiSoi
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1084, 661);
        Controls.Add(splitMain);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(920, 580);
        Name = "FormPhong3NoiSoi";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PhÃ²ng 3 - Ná»™i soi - PhÃ²ng khÃ¡m Tai MÅ©i Há»ng";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpHangCho.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHangChoP3).EndInit();
        grpKetQua.ResumeLayout(false);
        grpKetQua.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picNoiSoi).EndInit();
        pnlChonFile.ResumeLayout(false);
        pnlChonFile.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblTrangThaiKetNoi;
    private SplitContainer splitMain;
    private GroupBox grpHangCho;
    private Button btnGoiTiepTheo;
    private DataGridView dgvHangChoP3;
    private DataGridViewTextBoxColumn colStt;
    private DataGridViewTextBoxColumn colMaBN;
    private DataGridViewTextBoxColumn colHoTen;
    private DataGridViewTextBoxColumn colTrangThai;
    private GroupBox grpKetQua;
    private Label lblBenhNhan;
    private Panel pnlChonFile;
    private Button btnChonFile;
    private Label lblFileInfo;
    private PictureBox picNoiSoi;
    private Label lblMoTa;
    private TextBox txtMoTaNoiSoi;
    private ProgressBar prgUpload;
    private Button btnHoanTat;
}
