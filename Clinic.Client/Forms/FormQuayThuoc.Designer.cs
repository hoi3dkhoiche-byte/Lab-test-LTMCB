namespace Clinic.Client.Forms;

partial class FormQuayThuoc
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
        grpChoThuoc = new GroupBox();
        dgvChoThuoc = new DataGridView();
        colStt = new DataGridViewTextBoxColumn();
        colMaBN = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        btnGoiLayThuoc = new Button();
        grpToaThuoc = new GroupBox();
        pnlThuPhat = new Panel();
        btnPhatTheoStt = new Button();
        txtSttThuPhat = new TextBox();
        lblThuPhat = new Label();
        btnPhatThuoc = new Button();
        lblTaiKhamInfo = new Label();
        dgvChiTietToa = new DataGridView();
        colTenThuoc = new DataGridViewTextBoxColumn();
        colLieuDung = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        lblThongTinToa = new Label();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpChoThuoc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChoThuoc).BeginInit();
        grpToaThuoc.SuspendLayout();
        pnlThuPhat.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietToa).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(230, 81, 0);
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
        lblTitle.Text = "PHÃ’NG 4 â€” QUáº¦Y PHÃT THUá»C";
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
        splitMain.Panel1.Controls.Add(grpChoThuoc);
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(grpToaThuoc);
        splitMain.Size = new Size(1084, 607);
        splitMain.SplitterDistance = 420;
        splitMain.TabIndex = 1;
        // 
        // grpChoThuoc
        // 
        grpChoThuoc.Controls.Add(dgvChoThuoc);
        grpChoThuoc.Controls.Add(btnGoiLayThuoc);
        grpChoThuoc.Dock = DockStyle.Fill;
        grpChoThuoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpChoThuoc.Location = new Point(10, 10);
        grpChoThuoc.Name = "grpChoThuoc";
        grpChoThuoc.Size = new Size(400, 587);
        grpChoThuoc.TabIndex = 0;
        grpChoThuoc.TabStop = false;
        grpChoThuoc.Text = "HÃ ng chá» Quáº§y thuá»‘c";
        // 
        // btnGoiLayThuoc
        // 
        btnGoiLayThuoc.BackColor = Color.FromArgb(230, 81, 0);
        btnGoiLayThuoc.Dock = DockStyle.Top;
        btnGoiLayThuoc.FlatAppearance.BorderSize = 0;
        btnGoiLayThuoc.FlatStyle = FlatStyle.Flat;
        btnGoiLayThuoc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGoiLayThuoc.ForeColor = Color.White;
        btnGoiLayThuoc.Location = new Point(3, 20);
        btnGoiLayThuoc.Name = "btnGoiLayThuoc";
        btnGoiLayThuoc.Size = new Size(394, 40);
        btnGoiLayThuoc.TabIndex = 0;
        btnGoiLayThuoc.Text = "Gá»i sá»‘ (Má»i Ä‘áº¿n láº¥y thuá»‘c)";
        btnGoiLayThuoc.UseVisualStyleBackColor = false;
        btnGoiLayThuoc.Click += btnGoiLayThuoc_Click;
        // 
        // dgvChoThuoc
        // 
        dgvChoThuoc.AllowUserToAddRows = false;
        dgvChoThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChoThuoc.BackgroundColor = Color.White;
        dgvChoThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvChoThuoc.Columns.AddRange(new DataGridViewColumn[] { colStt, colMaBN, colHoTen, colTrangThai });
        dgvChoThuoc.Dock = DockStyle.Fill;
        dgvChoThuoc.Location = new Point(3, 60);
        dgvChoThuoc.MultiSelect = false;
        dgvChoThuoc.Name = "dgvChoThuoc";
        dgvChoThuoc.ReadOnly = true;
        dgvChoThuoc.RowHeadersVisible = false;
        dgvChoThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChoThuoc.Size = new Size(394, 524);
        dgvChoThuoc.TabIndex = 1;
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
        colTrangThai.FillWeight = 115F;
        colTrangThai.HeaderText = "Tráº¡ng thÃ¡i";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // grpToaThuoc
        // 
        grpToaThuoc.Controls.Add(dgvChiTietToa);
        grpToaThuoc.Controls.Add(lblTaiKhamInfo);
        grpToaThuoc.Controls.Add(btnPhatThuoc);
        grpToaThuoc.Controls.Add(pnlThuPhat);
        grpToaThuoc.Controls.Add(lblThongTinToa);
        grpToaThuoc.Dock = DockStyle.Fill;
        grpToaThuoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpToaThuoc.Location = new Point(10, 10);
        grpToaThuoc.Name = "grpToaThuoc";
        grpToaThuoc.Padding = new Padding(10);
        grpToaThuoc.Size = new Size(640, 587);
        grpToaThuoc.TabIndex = 0;
        grpToaThuoc.TabStop = false;
        grpToaThuoc.Text = "Chi tiáº¿t toa thuá»‘c & PhÃ¡t thuá»‘c";
        // 
        // lblThongTinToa
        // 
        lblThongTinToa.BackColor = Color.FromArgb(255, 243, 224);
        lblThongTinToa.BorderStyle = BorderStyle.FixedSingle;
        lblThongTinToa.Dock = DockStyle.Top;
        lblThongTinToa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblThongTinToa.ForeColor = Color.FromArgb(191, 54, 12);
        lblThongTinToa.Location = new Point(10, 27);
        lblThongTinToa.Name = "lblThongTinToa";
        lblThongTinToa.Padding = new Padding(10, 8, 10, 8);
        lblThongTinToa.Size = new Size(620, 62);
        lblThongTinToa.TabIndex = 0;
        lblThongTinToa.Text = "Bá»‡nh nhÃ¢n: (ChÆ°a chá»n) â€” STT: ---\r\nCháº©n Ä‘oÃ¡n: ---";
        // 
        // dgvChiTietToa
        // 
        dgvChiTietToa.AllowUserToAddRows = false;
        dgvChiTietToa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTietToa.BackgroundColor = Color.White;
        dgvChiTietToa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvChiTietToa.Columns.AddRange(new DataGridViewColumn[] { colTenThuoc, colLieuDung, colSoLuong });
        dgvChiTietToa.Dock = DockStyle.Fill;
        dgvChiTietToa.Location = new Point(10, 89);
        dgvChiTietToa.MultiSelect = false;
        dgvChiTietToa.Name = "dgvChiTietToa";
        dgvChiTietToa.ReadOnly = true;
        dgvChiTietToa.RowHeadersVisible = false;
        dgvChiTietToa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTietToa.Size = new Size(620, 342);
        dgvChiTietToa.TabIndex = 1;
        // 
        // colTenThuoc
        // 
        colTenThuoc.FillWeight = 135F;
        colTenThuoc.HeaderText = "TÃªn thuá»‘c";
        colTenThuoc.Name = "colTenThuoc";
        colTenThuoc.ReadOnly = true;
        // 
        // colLieuDung
        // 
        colLieuDung.FillWeight = 155F;
        colLieuDung.HeaderText = "Liá»u dÃ¹ng / CÃ¡ch dÃ¹ng";
        colLieuDung.Name = "colLieuDung";
        colLieuDung.ReadOnly = true;
        // 
        // colSoLuong
        // 
        colSoLuong.FillWeight = 55F;
        colSoLuong.HeaderText = "Sá»‘ lÆ°á»£ng";
        colSoLuong.Name = "colSoLuong";
        colSoLuong.ReadOnly = true;
        // 
        // lblTaiKhamInfo
        // 
        lblTaiKhamInfo.BackColor = Color.FromArgb(232, 245, 233);
        lblTaiKhamInfo.BorderStyle = BorderStyle.FixedSingle;
        lblTaiKhamInfo.Dock = DockStyle.Bottom;
        lblTaiKhamInfo.Font = new Font("Segoe UI", 9.5F);
        lblTaiKhamInfo.ForeColor = Color.FromArgb(27, 94, 32);
        lblTaiKhamInfo.Location = new Point(10, 431);
        lblTaiKhamInfo.Name = "lblTaiKhamInfo";
        lblTaiKhamInfo.Padding = new Padding(10, 0, 10, 0);
        lblTaiKhamInfo.Size = new Size(620, 46);
        lblTaiKhamInfo.TabIndex = 2;
        lblTaiKhamInfo.Text = "NgÃ y tÃ¡i khÃ¡m: KhÃ´ng  |  Chá»‰ Ä‘á»‹nh láº§n tÃ¡i khÃ¡m sau: KhÃ´ng";
        lblTaiKhamInfo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnPhatThuoc
        // 
        btnPhatThuoc.BackColor = Color.FromArgb(46, 125, 50);
        btnPhatThuoc.Dock = DockStyle.Bottom;
        btnPhatThuoc.FlatAppearance.BorderSize = 0;
        btnPhatThuoc.FlatStyle = FlatStyle.Flat;
        btnPhatThuoc.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnPhatThuoc.ForeColor = Color.White;
        btnPhatThuoc.Location = new Point(10, 477);
        btnPhatThuoc.Name = "btnPhatThuoc";
        btnPhatThuoc.Size = new Size(620, 46);
        btnPhatThuoc.TabIndex = 3;
        btnPhatThuoc.Text = "XÃ¡c nháº­n phÃ¡t thuá»‘c (HoÃ n táº¥t lÆ°á»£t khÃ¡m)";
        btnPhatThuoc.UseVisualStyleBackColor = false;
        btnPhatThuoc.Click += btnPhatThuoc_Click;
        // 
        // pnlThuPhat
        // 
        pnlThuPhat.Controls.Add(btnPhatTheoStt);
        pnlThuPhat.Controls.Add(txtSttThuPhat);
        pnlThuPhat.Controls.Add(lblThuPhat);
        pnlThuPhat.Dock = DockStyle.Bottom;
        pnlThuPhat.Location = new Point(10, 523);
        pnlThuPhat.Name = "pnlThuPhat";
        pnlThuPhat.Size = new Size(620, 54);
        pnlThuPhat.TabIndex = 4;
        // 
        // lblThuPhat
        // 
        lblThuPhat.AutoSize = true;
        lblThuPhat.Font = new Font("Segoe UI", 9F);
        lblThuPhat.Location = new Point(0, 20);
        lblThuPhat.Name = "lblThuPhat";
        lblThuPhat.Size = new Size(182, 15);
        lblThuPhat.TabIndex = 0;
        lblThuPhat.Text = "PhÃ¡t nhanh theo STT (kiá»ƒm tra D7):";
        // 
        // txtSttThuPhat
        // 
        txtSttThuPhat.Font = new Font("Segoe UI", 9.5F);
        txtSttThuPhat.Location = new Point(190, 16);
        txtSttThuPhat.Name = "txtSttThuPhat";
        txtSttThuPhat.PlaceholderText = "Nháº­p STT...";
        txtSttThuPhat.Size = new Size(125, 24);
        txtSttThuPhat.TabIndex = 1;
        // 
        // btnPhatTheoStt
        // 
        btnPhatTheoStt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnPhatTheoStt.Location = new Point(323, 15);
        btnPhatTheoStt.Name = "btnPhatTheoStt";
        btnPhatTheoStt.Size = new Size(145, 26);
        btnPhatTheoStt.TabIndex = 2;
        btnPhatTheoStt.Text = "Gá»­i lá»‡nh phÃ¡t thuá»‘c";
        btnPhatTheoStt.UseVisualStyleBackColor = true;
        btnPhatTheoStt.Click += btnPhatTheoStt_Click;
        // 
        // FormQuayThuoc
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1084, 661);
        Controls.Add(splitMain);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(920, 580);
        Name = "FormQuayThuoc";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PhÃ²ng 4 - Quáº§y thuá»‘c - PhÃ²ng khÃ¡m Tai MÅ©i Há»ng";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpChoThuoc.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvChoThuoc).EndInit();
        grpToaThuoc.ResumeLayout(false);
        pnlThuPhat.ResumeLayout(false);
        pnlThuPhat.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvChiTietToa).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblTrangThaiKetNoi;
    private SplitContainer splitMain;
    private GroupBox grpChoThuoc;
    private Button btnGoiLayThuoc;
    private DataGridView dgvChoThuoc;
    private DataGridViewTextBoxColumn colStt;
    private DataGridViewTextBoxColumn colMaBN;
    private DataGridViewTextBoxColumn colHoTen;
    private DataGridViewTextBoxColumn colTrangThai;
    private GroupBox grpToaThuoc;
    private Label lblThongTinToa;
    private DataGridView dgvChiTietToa;
    private DataGridViewTextBoxColumn colTenThuoc;
    private DataGridViewTextBoxColumn colLieuDung;
    private DataGridViewTextBoxColumn colSoLuong;
    private Label lblTaiKhamInfo;
    private Button btnPhatThuoc;
    private Panel pnlThuPhat;
    private Label lblThuPhat;
    private TextBox txtSttThuPhat;
    private Button btnPhatTheoStt;
}
