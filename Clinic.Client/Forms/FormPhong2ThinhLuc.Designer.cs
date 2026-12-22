namespace Clinic.Client.Forms;

partial class FormPhong2ThinhLuc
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
        dgvHangChoP2 = new DataGridView();
        colStt = new DataGridViewTextBoxColumn();
        colMaBN = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        btnGoiTiepTheo = new Button();
        grpKetQua = new GroupBox();
        btnHoanTat = new Button();
        txtKetLuan = new TextBox();
        lblKetLuan = new Label();
        picThinhLuc = new PictureBox();
        pnlChonAnh = new Panel();
        lblFileInfo = new Label();
        btnChonAnh = new Button();
        lblBenhNhan = new Label();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpHangCho.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHangChoP2).BeginInit();
        grpKetQua.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picThinhLuc).BeginInit();
        pnlChonAnh.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(2, 136, 209);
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
        lblTitle.Size = new Size(275, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "PHÃ’NG 2 â€” ÄO THÃNH Lá»°C";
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
        grpHangCho.Controls.Add(dgvHangChoP2);
        grpHangCho.Controls.Add(btnGoiTiepTheo);
        grpHangCho.Dock = DockStyle.Fill;
        grpHangCho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpHangCho.Location = new Point(10, 10);
        grpHangCho.Name = "grpHangCho";
        grpHangCho.Size = new Size(350, 587);
        grpHangCho.TabIndex = 0;
        grpHangCho.TabStop = false;
        grpHangCho.Text = "HÃ ng chá» PhÃ²ng 2 (Äo thÃ­nh lá»±c)";
        // 
        // btnGoiTiepTheo
        // 
        btnGoiTiepTheo.BackColor = Color.FromArgb(2, 136, 209);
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
        // dgvHangChoP2
        // 
        dgvHangChoP2.AllowUserToAddRows = false;
        dgvHangChoP2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHangChoP2.BackgroundColor = Color.White;
        dgvHangChoP2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHangChoP2.Columns.AddRange(new DataGridViewColumn[] { colStt, colMaBN, colHoTen, colTrangThai });
        dgvHangChoP2.Dock = DockStyle.Fill;
        dgvHangChoP2.Location = new Point(3, 60);
        dgvHangChoP2.MultiSelect = false;
        dgvHangChoP2.Name = "dgvHangChoP2";
        dgvHangChoP2.ReadOnly = true;
        dgvHangChoP2.RowHeadersVisible = false;
        dgvHangChoP2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHangChoP2.Size = new Size(344, 524);
        dgvHangChoP2.TabIndex = 1;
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
        grpKetQua.Controls.Add(picThinhLuc);
        grpKetQua.Controls.Add(lblKetLuan);
        grpKetQua.Controls.Add(txtKetLuan);
        grpKetQua.Controls.Add(btnHoanTat);
        grpKetQua.Controls.Add(pnlChonAnh);
        grpKetQua.Controls.Add(lblBenhNhan);
        grpKetQua.Dock = DockStyle.Fill;
        grpKetQua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpKetQua.Location = new Point(10, 10);
        grpKetQua.Name = "grpKetQua";
        grpKetQua.Padding = new Padding(10);
        grpKetQua.Size = new Size(690, 587);
        grpKetQua.TabIndex = 0;
        grpKetQua.TabStop = false;
        grpKetQua.Text = "Nháº­p káº¿t quáº£ Ä‘o thÃ­nh lá»±c";
        // 
        // lblBenhNhan
        // 
        lblBenhNhan.BackColor = Color.FromArgb(225, 245, 254);
        lblBenhNhan.BorderStyle = BorderStyle.FixedSingle;
        lblBenhNhan.Dock = DockStyle.Top;
        lblBenhNhan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblBenhNhan.ForeColor = Color.FromArgb(1, 87, 155);
        lblBenhNhan.Location = new Point(10, 27);
        lblBenhNhan.Name = "lblBenhNhan";
        lblBenhNhan.Padding = new Padding(10, 0, 10, 0);
        lblBenhNhan.Size = new Size(670, 44);
        lblBenhNhan.TabIndex = 0;
        lblBenhNhan.Text = "Äang Ä‘o: (ChÆ°a gá»i bá»‡nh nhÃ¢n) â€” STT: ---";
        lblBenhNhan.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlChonAnh
        // 
        pnlChonAnh.Controls.Add(lblFileInfo);
        pnlChonAnh.Controls.Add(btnChonAnh);
        pnlChonAnh.Dock = DockStyle.Top;
        pnlChonAnh.Location = new Point(10, 71);
        pnlChonAnh.Name = "pnlChonAnh";
        pnlChonAnh.Size = new Size(670, 44);
        pnlChonAnh.TabIndex = 1;
        // 
        // btnChonAnh
        // 
        btnChonAnh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnChonAnh.Location = new Point(0, 8);
        btnChonAnh.Name = "btnChonAnh";
        btnChonAnh.Size = new Size(195, 30);
        btnChonAnh.TabIndex = 0;
        btnChonAnh.Text = "Chá»n áº£nh thÃ­nh lá»±c Ä‘á»“...";
        btnChonAnh.UseVisualStyleBackColor = true;
        btnChonAnh.Click += btnChonAnh_Click;
        // 
        // lblFileInfo
        // 
        lblFileInfo.AutoSize = true;
        lblFileInfo.Font = new Font("Segoe UI", 9F);
        lblFileInfo.ForeColor = Color.DimGray;
        lblFileInfo.Location = new Point(206, 15);
        lblFileInfo.Name = "lblFileInfo";
        lblFileInfo.Size = new Size(161, 15);
        lblFileInfo.TabIndex = 1;
        lblFileInfo.Text = "(ChÆ°a chá»n tá»‡p hÃ¬nh áº£nh)";
        // 
        // picThinhLuc
        // 
        picThinhLuc.BackColor = Color.White;
        picThinhLuc.BorderStyle = BorderStyle.FixedSingle;
        picThinhLuc.Dock = DockStyle.Fill;
        picThinhLuc.Location = new Point(10, 115);
        picThinhLuc.Name = "picThinhLuc";
        picThinhLuc.Size = new Size(670, 303);
        picThinhLuc.SizeMode = PictureBoxSizeMode.Zoom;
        picThinhLuc.TabIndex = 2;
        picThinhLuc.TabStop = false;
        // 
        // lblKetLuan
        // 
        lblKetLuan.Dock = DockStyle.Bottom;
        lblKetLuan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblKetLuan.Location = new Point(10, 418);
        lblKetLuan.Name = "lblKetLuan";
        lblKetLuan.Padding = new Padding(0, 6, 0, 2);
        lblKetLuan.Size = new Size(670, 26);
        lblKetLuan.TabIndex = 3;
        lblKetLuan.Text = "MÃ´ táº£ / Káº¿t luáº­n Ä‘o thÃ­nh lá»±c:";
        // 
        // txtKetLuan
        // 
        txtKetLuan.Dock = DockStyle.Bottom;
        txtKetLuan.Font = new Font("Segoe UI", 9.5F);
        txtKetLuan.Location = new Point(10, 444);
        txtKetLuan.Multiline = true;
        txtKetLuan.Name = "txtKetLuan";
        txtKetLuan.PlaceholderText = "Nháº­p nháº­n xÃ©t thÃ­nh lá»±c tai trÃ¡i / tai pháº£i...";
        txtKetLuan.ScrollBars = ScrollBars.Vertical;
        txtKetLuan.Size = new Size(670, 88);
        txtKetLuan.TabIndex = 4;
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
        btnHoanTat.TabIndex = 5;
        btnHoanTat.Text = "LÆ°u káº¿t quáº£ & ÄÃ¡nh dáº¥u Ä‘Ã£ Ä‘o thÃ­nh lá»±c (Chuyá»ƒn vá» PhÃ²ng 1)";
        btnHoanTat.UseVisualStyleBackColor = false;
        btnHoanTat.Click += btnHoanTat_Click;
        // 
        // FormPhong2ThinhLuc
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1084, 661);
        Controls.Add(splitMain);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(920, 580);
        Name = "FormPhong2ThinhLuc";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PhÃ²ng 2 - Äo thÃ­nh lá»±c - PhÃ²ng khÃ¡m Tai MÅ©i Há»ng";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpHangCho.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHangChoP2).EndInit();
        grpKetQua.ResumeLayout(false);
        grpKetQua.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picThinhLuc).EndInit();
        pnlChonAnh.ResumeLayout(false);
        pnlChonAnh.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblTrangThaiKetNoi;
    private SplitContainer splitMain;
    private GroupBox grpHangCho;
    private Button btnGoiTiepTheo;
    private DataGridView dgvHangChoP2;
    private DataGridViewTextBoxColumn colStt;
    private DataGridViewTextBoxColumn colMaBN;
    private DataGridViewTextBoxColumn colHoTen;
    private DataGridViewTextBoxColumn colTrangThai;
    private GroupBox grpKetQua;
    private Label lblBenhNhan;
    private Panel pnlChonAnh;
    private Button btnChonAnh;
    private Label lblFileInfo;
    private PictureBox picThinhLuc;
    private Label lblKetLuan;
    private TextBox txtKetLuan;
    private Button btnHoanTat;
}
