namespace Clinic.Client.Forms;

partial class FormPhong1Kham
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
        dgvHangChoP1 = new DataGridView();
        colViTri = new DataGridViewTextBoxColumn();
        colStt = new DataGridViewTextBoxColumn();
        colLoai = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        btnGoiTiepTheo = new Button();
        pnlDangKham = new Panel();
        lblTrangThaiCLS = new Label();
        lblBenhNhanDangKham = new Label();
        tabHoSo = new TabControl();
        tabKhamKeToa = new TabPage();
        btnHoanTatKham = new Button();
        grpTaiKham = new GroupBox();
        cboChiDinhLanSau = new ComboBox();
        lblChiDinhLanSau = new Label();
        dtpNgayTaiKham = new DateTimePicker();
        chkTaiKham = new CheckBox();
        grpToaThuoc = new GroupBox();
        dgvToaThuoc = new DataGridView();
        colTenThuoc = new DataGridViewTextBoxColumn();
        colLieuDung = new DataGridViewTextBoxColumn();
        colSoLuong = new DataGridViewTextBoxColumn();
        pnlThemThuoc = new Panel();
        btnXoaThuoc = new Button();
        btnThemThuoc = new Button();
        numSoLuongThuoc = new NumericUpDown();
        lblSl = new Label();
        txtLieuDung = new TextBox();
        txtTenThuoc = new TextBox();
        grpKetQuaKham = new GroupBox();
        btnChiDinhNoiSoi = new Button();
        btnChiDinhThinhLuc = new Button();
        txtChanDoan = new TextBox();
        lblChanDoan = new Label();
        txtTrieuChung = new TextBox();
        lblTrieuChung = new Label();
        tabLichSuToa = new TabPage();
        splitLichSuToa = new SplitContainer();
        dgvLichSuKham = new DataGridView();
        colLsNgay = new DataGridViewTextBoxColumn();
        colLsChanDoan = new DataGridViewTextBoxColumn();
        colLsChiDinhSau = new DataGridViewTextBoxColumn();
        colLsTaiKham = new DataGridViewTextBoxColumn();
        txtChiTietToaCu = new TextBox();
        lblChiTietToaCu = new Label();
        tabNoiSoi = new TabPage();
        splitNoiSoi = new SplitContainer();
        dgvLichSuNoiSoi = new DataGridView();
        colNsThoiGian = new DataGridViewTextBoxColumn();
        colNsMoTa = new DataGridViewTextBoxColumn();
        txtMoTaNoiSoi = new TextBox();
        lblInfoAnhNoiSoi = new Label();
        picNoiSoi = new PictureBox();
        tabThinhLuc = new TabPage();
        splitThinhLuc = new SplitContainer();
        dgvLichSuThinhLuc = new DataGridView();
        colTlThoiGian = new DataGridViewTextBoxColumn();
        colTlKetLuan = new DataGridViewTextBoxColumn();
        txtMoTaThinhLuc = new TextBox();
        lblInfoAnhThinhLuc = new Label();
        picThinhLuc = new PictureBox();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpHangCho.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHangChoP1).BeginInit();
        pnlDangKham.SuspendLayout();
        tabHoSo.SuspendLayout();
        tabKhamKeToa.SuspendLayout();
        grpTaiKham.SuspendLayout();
        grpToaThuoc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvToaThuoc).BeginInit();
        pnlThemThuoc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numSoLuongThuoc).BeginInit();
        grpKetQuaKham.SuspendLayout();
        tabLichSuToa.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitLichSuToa).BeginInit();
        splitLichSuToa.Panel1.SuspendLayout();
        splitLichSuToa.Panel2.SuspendLayout();
        splitLichSuToa.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuKham).BeginInit();
        tabNoiSoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitNoiSoi).BeginInit();
        splitNoiSoi.Panel1.SuspendLayout();
        splitNoiSoi.Panel2.SuspendLayout();
        splitNoiSoi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuNoiSoi).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picNoiSoi).BeginInit();
        tabThinhLuc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitThinhLuc).BeginInit();
        splitThinhLuc.Panel1.SuspendLayout();
        splitThinhLuc.Panel2.SuspendLayout();
        splitThinhLuc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuThinhLuc).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picThinhLuc).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(0, 137, 123);
        pnlHeader.Controls.Add(lblTrangThaiKetNoi);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1244, 54);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(16, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(340, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "PHÃ’NG 1 â€” BÃC SÄ¨ KHÃM & KÃŠ TOA";
        // 
        // lblTrangThaiKetNoi
        // 
        lblTrangThaiKetNoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTrangThaiKetNoi.AutoSize = true;
        lblTrangThaiKetNoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThaiKetNoi.ForeColor = Color.FromArgb(255, 241, 118);
        lblTrangThaiKetNoi.Location = new Point(940, 18);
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
        splitMain.Panel2.Controls.Add(tabHoSo);
        splitMain.Panel2.Controls.Add(pnlDangKham);
        splitMain.Size = new Size(1244, 677);
        splitMain.SplitterDistance = 400;
        splitMain.TabIndex = 1;
        // 
        // grpHangCho
        // 
        grpHangCho.Controls.Add(dgvHangChoP1);
        grpHangCho.Controls.Add(btnGoiTiepTheo);
        grpHangCho.Dock = DockStyle.Fill;
        grpHangCho.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpHangCho.Location = new Point(10, 10);
        grpHangCho.Name = "grpHangCho";
        grpHangCho.Size = new Size(380, 657);
        grpHangCho.TabIndex = 0;
        grpHangCho.TabStop = false;
        grpHangCho.Text = "HÃ ng chá» PhÃ²ng 1 (Theo thá»© tá»± gá»i)";
        // 
        // btnGoiTiepTheo
        // 
        btnGoiTiepTheo.BackColor = Color.FromArgb(0, 137, 123);
        btnGoiTiepTheo.Dock = DockStyle.Top;
        btnGoiTiepTheo.FlatAppearance.BorderSize = 0;
        btnGoiTiepTheo.FlatStyle = FlatStyle.Flat;
        btnGoiTiepTheo.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnGoiTiepTheo.ForeColor = Color.White;
        btnGoiTiepTheo.Location = new Point(3, 20);
        btnGoiTiepTheo.Name = "btnGoiTiepTheo";
        btnGoiTiepTheo.Size = new Size(374, 42);
        btnGoiTiepTheo.TabIndex = 0;
        btnGoiTiepTheo.Text = "Gá»i bá»‡nh nhÃ¢n tiáº¿p theo";
        btnGoiTiepTheo.UseVisualStyleBackColor = false;
        btnGoiTiepTheo.Click += btnGoiTiepTheo_Click;
        // 
        // dgvHangChoP1
        // 
        dgvHangChoP1.AllowUserToAddRows = false;
        dgvHangChoP1.AllowUserToDeleteRows = false;
        dgvHangChoP1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHangChoP1.BackgroundColor = Color.White;
        dgvHangChoP1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHangChoP1.Columns.AddRange(new DataGridViewColumn[] { colViTri, colStt, colLoai, colHoTen, colTrangThai });
        dgvHangChoP1.Dock = DockStyle.Fill;
        dgvHangChoP1.Location = new Point(3, 62);
        dgvHangChoP1.MultiSelect = false;
        dgvHangChoP1.Name = "dgvHangChoP1";
        dgvHangChoP1.ReadOnly = true;
        dgvHangChoP1.RowHeadersVisible = false;
        dgvHangChoP1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHangChoP1.Size = new Size(374, 592);
        dgvHangChoP1.TabIndex = 1;
        // 
        // colViTri
        // 
        colViTri.FillWeight = 42F;
        colViTri.HeaderText = "#";
        colViTri.Name = "colViTri";
        colViTri.ReadOnly = true;
        // 
        // colStt
        // 
        colStt.FillWeight = 62F;
        colStt.HeaderText = "STT";
        colStt.Name = "colStt";
        colStt.ReadOnly = true;
        // 
        // colLoai
        // 
        colLoai.FillWeight = 82F;
        colLoai.HeaderText = "Loáº¡i";
        colLoai.Name = "colLoai";
        colLoai.ReadOnly = true;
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
        colTrangThai.FillWeight = 95F;
        colTrangThai.HeaderText = "Tráº¡ng thÃ¡i";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // pnlDangKham
        // 
        pnlDangKham.BackColor = Color.FromArgb(224, 242, 241);
        pnlDangKham.BorderStyle = BorderStyle.FixedSingle;
        pnlDangKham.Controls.Add(lblTrangThaiCLS);
        pnlDangKham.Controls.Add(lblBenhNhanDangKham);
        pnlDangKham.Dock = DockStyle.Top;
        pnlDangKham.Location = new Point(10, 10);
        pnlDangKham.Name = "pnlDangKham";
        pnlDangKham.Padding = new Padding(10, 6, 10, 6);
        pnlDangKham.Size = new Size(820, 66);
        pnlDangKham.TabIndex = 0;
        // 
        // lblBenhNhanDangKham
        // 
        lblBenhNhanDangKham.AutoSize = true;
        lblBenhNhanDangKham.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblBenhNhanDangKham.ForeColor = Color.FromArgb(0, 77, 64);
        lblBenhNhanDangKham.Location = new Point(12, 8);
        lblBenhNhanDangKham.Name = "lblBenhNhanDangKham";
        lblBenhNhanDangKham.Size = new Size(344, 20);
        lblBenhNhanDangKham.TabIndex = 0;
        lblBenhNhanDangKham.Text = "Äang khÃ¡m: (ChÆ°a gá»i bá»‡nh nhÃ¢n) â€” STT: ---";
        // 
        // lblTrangThaiCLS
        // 
        lblTrangThaiCLS.AutoSize = true;
        lblTrangThaiCLS.Font = new Font("Segoe UI", 9.5F);
        lblTrangThaiCLS.ForeColor = Color.FromArgb(38, 50, 56);
        lblTrangThaiCLS.Location = new Point(13, 36);
        lblTrangThaiCLS.Name = "lblTrangThaiCLS";
        lblTrangThaiCLS.Size = new Size(364, 17);
        lblTrangThaiCLS.TabIndex = 1;
        lblTrangThaiCLS.Text = "Cáº­n lÃ¢m sÃ ng láº§n khÃ¡m nÃ y:  Äo thÃ­nh lá»±c: ChÆ°a  |  Ná»™i soi: ChÆ°a";
        // 
        // tabHoSo
        // 
        tabHoSo.Controls.Add(tabKhamKeToa);
        tabHoSo.Controls.Add(tabLichSuToa);
        tabHoSo.Controls.Add(tabNoiSoi);
        tabHoSo.Controls.Add(tabThinhLuc);
        tabHoSo.Dock = DockStyle.Fill;
        tabHoSo.Font = new Font("Segoe UI", 9.5F);
        tabHoSo.Location = new Point(10, 76);
        tabHoSo.Name = "tabHoSo";
        tabHoSo.SelectedIndex = 0;
        tabHoSo.Size = new Size(820, 591);
        tabHoSo.TabIndex = 1;
        // 
        // tabKhamKeToa
        // 
        tabKhamKeToa.BackColor = Color.White;
        tabKhamKeToa.Controls.Add(grpToaThuoc);
        tabKhamKeToa.Controls.Add(grpTaiKham);
        tabKhamKeToa.Controls.Add(grpKetQuaKham);
        tabKhamKeToa.Controls.Add(btnHoanTatKham);
        tabKhamKeToa.Location = new Point(4, 26);
        tabKhamKeToa.Name = "tabKhamKeToa";
        tabKhamKeToa.Padding = new Padding(8);
        tabKhamKeToa.Size = new Size(812, 561);
        tabKhamKeToa.TabIndex = 0;
        tabKhamKeToa.Text = "KhÃ¡m hiá»‡n táº¡i & KÃª toa";
        // 
        // grpKetQuaKham
        // 
        grpKetQuaKham.Controls.Add(btnChiDinhNoiSoi);
        grpKetQuaKham.Controls.Add(btnChiDinhThinhLuc);
        grpKetQuaKham.Controls.Add(txtChanDoan);
        grpKetQuaKham.Controls.Add(lblChanDoan);
        grpKetQuaKham.Controls.Add(txtTrieuChung);
        grpKetQuaKham.Controls.Add(lblTrieuChung);
        grpKetQuaKham.Dock = DockStyle.Top;
        grpKetQuaKham.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpKetQuaKham.Location = new Point(8, 8);
        grpKetQuaKham.Name = "grpKetQuaKham";
        grpKetQuaKham.Size = new Size(796, 178);
        grpKetQuaKham.TabIndex = 0;
        grpKetQuaKham.TabStop = false;
        grpKetQuaKham.Text = "Káº¿t quáº£ khÃ¡m & Chá»‰ Ä‘á»‹nh cáº­n lÃ¢m sÃ ng";
        // 
        // lblTrieuChung
        // 
        lblTrieuChung.AutoSize = true;
        lblTrieuChung.Font = new Font("Segoe UI", 9F);
        lblTrieuChung.Location = new Point(12, 28);
        lblTrieuChung.Name = "lblTrieuChung";
        lblTrieuChung.Size = new Size(77, 15);
        lblTrieuChung.TabIndex = 0;
        lblTrieuChung.Text = "Triá»‡u chá»©ng:";
        // 
        // txtTrieuChung
        // 
        txtTrieuChung.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTrieuChung.Font = new Font("Segoe UI", 9.5F);
        txtTrieuChung.Location = new Point(112, 24);
        txtTrieuChung.Multiline = true;
        txtTrieuChung.Name = "txtTrieuChung";
        txtTrieuChung.Size = new Size(670, 44);
        txtTrieuChung.TabIndex = 1;
        // 
        // lblChanDoan
        // 
        lblChanDoan.AutoSize = true;
        lblChanDoan.Font = new Font("Segoe UI", 9F);
        lblChanDoan.Location = new Point(12, 78);
        lblChanDoan.Name = "lblChanDoan";
        lblChanDoan.Size = new Size(93, 15);
        lblChanDoan.TabIndex = 2;
        lblChanDoan.Text = "Cháº©n Ä‘oÃ¡n / KQ:";
        // 
        // txtChanDoan
        // 
        txtChanDoan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtChanDoan.Font = new Font("Segoe UI", 9.5F);
        txtChanDoan.Location = new Point(112, 74);
        txtChanDoan.Multiline = true;
        txtChanDoan.Name = "txtChanDoan";
        txtChanDoan.Size = new Size(670, 48);
        txtChanDoan.TabIndex = 3;
        // 
        // btnChiDinhThinhLuc
        // 
        btnChiDinhThinhLuc.BackColor = Color.FromArgb(2, 136, 209);
        btnChiDinhThinhLuc.FlatAppearance.BorderSize = 0;
        btnChiDinhThinhLuc.FlatStyle = FlatStyle.Flat;
        btnChiDinhThinhLuc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnChiDinhThinhLuc.ForeColor = Color.White;
        btnChiDinhThinhLuc.Location = new Point(112, 132);
        btnChiDinhThinhLuc.Name = "btnChiDinhThinhLuc";
        btnChiDinhThinhLuc.Size = new Size(235, 34);
        btnChiDinhThinhLuc.TabIndex = 4;
        btnChiDinhThinhLuc.Text = "Chá»‰ Ä‘á»‹nh Ä‘o thÃ­nh lá»±c (â†’ PhÃ²ng 2)";
        btnChiDinhThinhLuc.UseVisualStyleBackColor = false;
        btnChiDinhThinhLuc.Click += btnChiDinhThinhLuc_Click;
        // 
        // btnChiDinhNoiSoi
        // 
        btnChiDinhNoiSoi.BackColor = Color.FromArgb(123, 31, 162);
        btnChiDinhNoiSoi.FlatAppearance.BorderSize = 0;
        btnChiDinhNoiSoi.FlatStyle = FlatStyle.Flat;
        btnChiDinhNoiSoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnChiDinhNoiSoi.ForeColor = Color.White;
        btnChiDinhNoiSoi.Location = new Point(362, 132);
        btnChiDinhNoiSoi.Name = "btnChiDinhNoiSoi";
        btnChiDinhNoiSoi.Size = new Size(215, 34);
        btnChiDinhNoiSoi.TabIndex = 5;
        btnChiDinhNoiSoi.Text = "Chá»‰ Ä‘á»‹nh ná»™i soi (â†’ PhÃ²ng 3)";
        btnChiDinhNoiSoi.UseVisualStyleBackColor = false;
        btnChiDinhNoiSoi.Click += btnChiDinhNoiSoi_Click;
        // 
        // grpToaThuoc
        // 
        grpToaThuoc.Controls.Add(dgvToaThuoc);
        grpToaThuoc.Controls.Add(pnlThemThuoc);
        grpToaThuoc.Dock = DockStyle.Fill;
        grpToaThuoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpToaThuoc.Location = new Point(8, 186);
        grpToaThuoc.Name = "grpToaThuoc";
        grpToaThuoc.Size = new Size(796, 257);
        grpToaThuoc.TabIndex = 1;
        grpToaThuoc.TabStop = false;
        grpToaThuoc.Text = "KÃª toa thuá»‘c";
        // 
        // pnlThemThuoc
        // 
        pnlThemThuoc.Controls.Add(btnXoaThuoc);
        pnlThemThuoc.Controls.Add(btnThemThuoc);
        pnlThemThuoc.Controls.Add(numSoLuongThuoc);
        pnlThemThuoc.Controls.Add(lblSl);
        pnlThemThuoc.Controls.Add(txtLieuDung);
        pnlThemThuoc.Controls.Add(txtTenThuoc);
        pnlThemThuoc.Dock = DockStyle.Top;
        pnlThemThuoc.Location = new Point(3, 20);
        pnlThemThuoc.Name = "pnlThemThuoc";
        pnlThemThuoc.Size = new Size(790, 38);
        pnlThemThuoc.TabIndex = 0;
        // 
        // txtTenThuoc
        // 
        txtTenThuoc.Font = new Font("Segoe UI", 9F);
        txtTenThuoc.Location = new Point(8, 7);
        txtTenThuoc.Name = "txtTenThuoc";
        txtTenThuoc.PlaceholderText = "TÃªn thuá»‘c...";
        txtTenThuoc.Size = new Size(230, 23);
        txtTenThuoc.TabIndex = 0;
        // 
        // txtLieuDung
        // 
        txtLieuDung.Font = new Font("Segoe UI", 9F);
        txtLieuDung.Location = new Point(246, 7);
        txtLieuDung.Name = "txtLieuDung";
        txtLieuDung.PlaceholderText = "Liá»u dÃ¹ng (VD: SÃ¡ng 1v, Tá»‘i 1v)";
        txtLieuDung.Size = new Size(245, 23);
        txtLieuDung.TabIndex = 1;
        // 
        // lblSl
        // 
        lblSl.AutoSize = true;
        lblSl.Font = new Font("Segoe UI", 9F);
        lblSl.Location = new Point(499, 10);
        lblSl.Name = "lblSl";
        lblSl.Size = new Size(24, 15);
        lblSl.TabIndex = 2;
        lblSl.Text = "SL:";
        // 
        // numSoLuongThuoc
        // 
        numSoLuongThuoc.Font = new Font("Segoe UI", 9F);
        numSoLuongThuoc.Location = new Point(527, 7);
        numSoLuongThuoc.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
        numSoLuongThuoc.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numSoLuongThuoc.Name = "numSoLuongThuoc";
        numSoLuongThuoc.Size = new Size(58, 23);
        numSoLuongThuoc.TabIndex = 3;
        numSoLuongThuoc.Value = new decimal(new int[] { 10, 0, 0, 0 });
        // 
        // btnThemThuoc
        // 
        btnThemThuoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnThemThuoc.Location = new Point(595, 6);
        btnThemThuoc.Name = "btnThemThuoc";
        btnThemThuoc.Size = new Size(92, 25);
        btnThemThuoc.TabIndex = 4;
        btnThemThuoc.Text = "+ ThÃªm";
        btnThemThuoc.UseVisualStyleBackColor = true;
        btnThemThuoc.Click += btnThemThuoc_Click;
        // 
        // btnXoaThuoc
        // 
        btnXoaThuoc.Font = new Font("Segoe UI", 9F);
        btnXoaThuoc.Location = new Point(693, 6);
        btnXoaThuoc.Name = "btnXoaThuoc";
        btnXoaThuoc.Size = new Size(86, 25);
        btnXoaThuoc.TabIndex = 5;
        btnXoaThuoc.Text = "XÃ³a dÃ²ng";
        btnXoaThuoc.UseVisualStyleBackColor = true;
        btnXoaThuoc.Click += btnXoaThuoc_Click;
        // 
        // dgvToaThuoc
        // 
        dgvToaThuoc.AllowUserToAddRows = false;
        dgvToaThuoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvToaThuoc.BackgroundColor = Color.White;
        dgvToaThuoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvToaThuoc.Columns.AddRange(new DataGridViewColumn[] { colTenThuoc, colLieuDung, colSoLuong });
        dgvToaThuoc.Dock = DockStyle.Fill;
        dgvToaThuoc.Location = new Point(3, 58);
        dgvToaThuoc.MultiSelect = false;
        dgvToaThuoc.Name = "dgvToaThuoc";
        dgvToaThuoc.ReadOnly = true;
        dgvToaThuoc.RowHeadersVisible = false;
        dgvToaThuoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvToaThuoc.Size = new Size(790, 196);
        dgvToaThuoc.TabIndex = 1;
        // 
        // colTenThuoc
        // 
        colTenThuoc.FillWeight = 130F;
        colTenThuoc.HeaderText = "TÃªn thuá»‘c";
        colTenThuoc.Name = "colTenThuoc";
        colTenThuoc.ReadOnly = true;
        // 
        // colLieuDung
        // 
        colLieuDung.FillWeight = 150F;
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
        // grpTaiKham
        // 
        grpTaiKham.Controls.Add(cboChiDinhLanSau);
        grpTaiKham.Controls.Add(lblChiDinhLanSau);
        grpTaiKham.Controls.Add(dtpNgayTaiKham);
        grpTaiKham.Controls.Add(chkTaiKham);
        grpTaiKham.Dock = DockStyle.Bottom;
        grpTaiKham.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpTaiKham.Location = new Point(8, 443);
        grpTaiKham.Name = "grpTaiKham";
        grpTaiKham.Size = new Size(796, 68);
        grpTaiKham.TabIndex = 2;
        grpTaiKham.TabStop = false;
        grpTaiKham.Text = "Háº¹n tÃ¡i khÃ¡m & Chá»‰ Ä‘á»‹nh cho láº§n tÃ¡i khÃ¡m sau";
        // 
        // chkTaiKham
        // 
        chkTaiKham.AutoSize = true;
        chkTaiKham.Font = new Font("Segoe UI", 9.5F);
        chkTaiKham.Location = new Point(12, 29);
        chkTaiKham.Name = "chkTaiKham";
        chkTaiKham.Size = new Size(109, 21);
        chkTaiKham.TabIndex = 0;
        chkTaiKham.Text = "Háº¹n tÃ¡i khÃ¡m:";
        chkTaiKham.UseVisualStyleBackColor = true;
        chkTaiKham.CheckedChanged += chkTaiKham_CheckedChanged;
        // 
        // dtpNgayTaiKham
        // 
        dtpNgayTaiKham.Enabled = false;
        dtpNgayTaiKham.Font = new Font("Segoe UI", 9.5F);
        dtpNgayTaiKham.Format = DateTimePickerFormat.Short;
        dtpNgayTaiKham.Location = new Point(128, 26);
        dtpNgayTaiKham.Name = "dtpNgayTaiKham";
        dtpNgayTaiKham.Size = new Size(125, 24);
        dtpNgayTaiKham.TabIndex = 1;
        // 
        // lblChiDinhLanSau
        // 
        lblChiDinhLanSau.AutoSize = true;
        lblChiDinhLanSau.Font = new Font("Segoe UI", 9F);
        lblChiDinhLanSau.Location = new Point(275, 31);
        lblChiDinhLanSau.Name = "lblChiDinhLanSau";
        lblChiDinhLanSau.Size = new Size(153, 15);
        lblChiDinhLanSau.TabIndex = 2;
        lblChiDinhLanSau.Text = "Chá»‰ Ä‘á»‹nh cáº§n lÃ m láº§n sau:";
        // 
        // cboChiDinhLanSau
        // 
        cboChiDinhLanSau.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cboChiDinhLanSau.DropDownStyle = ComboBoxStyle.DropDownList;
        cboChiDinhLanSau.Enabled = false;
        cboChiDinhLanSau.Font = new Font("Segoe UI", 9.5F);
        cboChiDinhLanSau.FormattingEnabled = true;
        cboChiDinhLanSau.Items.AddRange(new object[] { "KhÃ´ng cÃ³", "Äo thÃ­nh lá»±c (vÃ o tháº³ng PhÃ²ng 2)", "Ná»™i soi (vÃ o tháº³ng PhÃ²ng 3)" });
        cboChiDinhLanSau.Location = new Point(434, 26);
        cboChiDinhLanSau.Name = "cboChiDinhLanSau";
        cboChiDinhLanSau.Size = new Size(348, 24);
        cboChiDinhLanSau.TabIndex = 3;
        // 
        // btnHoanTatKham
        // 
        btnHoanTatKham.BackColor = Color.FromArgb(46, 125, 50);
        btnHoanTatKham.Dock = DockStyle.Bottom;
        btnHoanTatKham.FlatAppearance.BorderSize = 0;
        btnHoanTatKham.FlatStyle = FlatStyle.Flat;
        btnHoanTatKham.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnHoanTatKham.ForeColor = Color.White;
        btnHoanTatKham.Location = new Point(8, 511);
        btnHoanTatKham.Name = "btnHoanTatKham";
        btnHoanTatKham.Size = new Size(796, 42);
        btnHoanTatKham.TabIndex = 3;
        btnHoanTatKham.Text = "HoÃ n táº¥t khÃ¡m, lÆ°u toa thuá»‘c & Chuyá»ƒn Quáº§y thuá»‘c (PhÃ²ng 4)";
        btnHoanTatKham.UseVisualStyleBackColor = false;
        btnHoanTatKham.Click += btnHoanTatKham_Click;
        // 
        // tabLichSuToa
        // 
        tabLichSuToa.BackColor = Color.White;
        tabLichSuToa.Controls.Add(splitLichSuToa);
        tabLichSuToa.Location = new Point(4, 26);
        tabLichSuToa.Name = "tabLichSuToa";
        tabLichSuToa.Padding = new Padding(8);
        tabLichSuToa.Size = new Size(812, 561);
        tabLichSuToa.TabIndex = 1;
        tabLichSuToa.Text = "Lá»‹ch sá»­ khÃ¡m & Toa thuá»‘c cÅ©";
        // 
        // splitLichSuToa
        // 
        splitLichSuToa.Dock = DockStyle.Fill;
        splitLichSuToa.Location = new Point(8, 8);
        splitLichSuToa.Name = "splitLichSuToa";
        splitLichSuToa.Orientation = Orientation.Horizontal;
        // 
        // splitLichSuToa.Panel1
        // 
        splitLichSuToa.Panel1.Controls.Add(dgvLichSuKham);
        // 
        // splitLichSuToa.Panel2
        // 
        splitLichSuToa.Panel2.Controls.Add(txtChiTietToaCu);
        splitLichSuToa.Panel2.Controls.Add(lblChiTietToaCu);
        splitLichSuToa.Size = new Size(796, 545);
        splitLichSuToa.SplitterDistance = 285;
        splitLichSuToa.TabIndex = 0;
        // 
        // dgvLichSuKham
        // 
        dgvLichSuKham.AllowUserToAddRows = false;
        dgvLichSuKham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLichSuKham.BackgroundColor = Color.White;
        dgvLichSuKham.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLichSuKham.Columns.AddRange(new DataGridViewColumn[] { colLsNgay, colLsChanDoan, colLsChiDinhSau, colLsTaiKham });
        dgvLichSuKham.Dock = DockStyle.Fill;
        dgvLichSuKham.Location = new Point(0, 0);
        dgvLichSuKham.MultiSelect = false;
        dgvLichSuKham.Name = "dgvLichSuKham";
        dgvLichSuKham.ReadOnly = true;
        dgvLichSuKham.RowHeadersVisible = false;
        dgvLichSuKham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLichSuKham.Size = new Size(796, 285);
        dgvLichSuKham.TabIndex = 0;
        // 
        // colLsNgay
        // 
        colLsNgay.FillWeight = 90F;
        colLsNgay.HeaderText = "Thá»i gian khÃ¡m";
        colLsNgay.Name = "colLsNgay";
        colLsNgay.ReadOnly = true;
        // 
        // colLsChanDoan
        // 
        colLsChanDoan.FillWeight = 160F;
        colLsChanDoan.HeaderText = "Cháº©n Ä‘oÃ¡n";
        colLsChanDoan.Name = "colLsChanDoan";
        colLsChanDoan.ReadOnly = true;
        // 
        // colLsChiDinhSau
        // 
        colLsChiDinhSau.FillWeight = 110F;
        colLsChiDinhSau.HeaderText = "Chá»‰ Ä‘á»‹nh láº§n sau";
        colLsChiDinhSau.Name = "colLsChiDinhSau";
        colLsChiDinhSau.ReadOnly = true;
        // 
        // colLsTaiKham
        // 
        colLsTaiKham.FillWeight = 85F;
        colLsTaiKham.HeaderText = "NgÃ y tÃ¡i khÃ¡m";
        colLsTaiKham.Name = "colLsTaiKham";
        colLsTaiKham.ReadOnly = true;
        // 
        // lblChiTietToaCu
        // 
        lblChiTietToaCu.Dock = DockStyle.Top;
        lblChiTietToaCu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblChiTietToaCu.Location = new Point(0, 0);
        lblChiTietToaCu.Name = "lblChiTietToaCu";
        lblChiTietToaCu.Padding = new Padding(0, 4, 0, 4);
        lblChiTietToaCu.Size = new Size(796, 26);
        lblChiTietToaCu.TabIndex = 0;
        lblChiTietToaCu.Text = "Chi tiáº¿t toa thuá»‘c láº§n khÃ¡m Ä‘Ã£ chá»n:";
        // 
        // txtChiTietToaCu
        // 
        txtChiTietToaCu.Dock = DockStyle.Fill;
        txtChiTietToaCu.Font = new Font("Segoe UI", 9.5F);
        txtChiTietToaCu.Location = new Point(0, 26);
        txtChiTietToaCu.Multiline = true;
        txtChiTietToaCu.Name = "txtChiTietToaCu";
        txtChiTietToaCu.ReadOnly = true;
        txtChiTietToaCu.ScrollBars = ScrollBars.Vertical;
        txtChiTietToaCu.Size = new Size(796, 230);
        txtChiTietToaCu.TabIndex = 1;
        // 
        // tabNoiSoi
        // 
        tabNoiSoi.BackColor = Color.White;
        tabNoiSoi.Controls.Add(splitNoiSoi);
        tabNoiSoi.Location = new Point(4, 26);
        tabNoiSoi.Name = "tabNoiSoi";
        tabNoiSoi.Padding = new Padding(8);
        tabNoiSoi.Size = new Size(812, 561);
        tabNoiSoi.TabIndex = 2;
        tabNoiSoi.Text = "Káº¿t quáº£ Ná»™i soi (CÃ¡c láº§n)";
        // 
        // splitNoiSoi
        // 
        splitNoiSoi.Dock = DockStyle.Fill;
        splitNoiSoi.Location = new Point(8, 8);
        splitNoiSoi.Name = "splitNoiSoi";
        // 
        // splitNoiSoi.Panel1
        // 
        splitNoiSoi.Panel1.Controls.Add(dgvLichSuNoiSoi);
        // 
        // splitNoiSoi.Panel2
        // 
        splitNoiSoi.Panel2.Controls.Add(picNoiSoi);
        splitNoiSoi.Panel2.Controls.Add(txtMoTaNoiSoi);
        splitNoiSoi.Panel2.Controls.Add(lblInfoAnhNoiSoi);
        splitNoiSoi.Size = new Size(796, 545);
        splitNoiSoi.SplitterDistance = 285;
        splitNoiSoi.TabIndex = 0;
        // 
        // dgvLichSuNoiSoi
        // 
        dgvLichSuNoiSoi.AllowUserToAddRows = false;
        dgvLichSuNoiSoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLichSuNoiSoi.BackgroundColor = Color.White;
        dgvLichSuNoiSoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLichSuNoiSoi.Columns.AddRange(new DataGridViewColumn[] { colNsThoiGian, colNsMoTa });
        dgvLichSuNoiSoi.Dock = DockStyle.Fill;
        dgvLichSuNoiSoi.Location = new Point(0, 0);
        dgvLichSuNoiSoi.MultiSelect = false;
        dgvLichSuNoiSoi.Name = "dgvLichSuNoiSoi";
        dgvLichSuNoiSoi.ReadOnly = true;
        dgvLichSuNoiSoi.RowHeadersVisible = false;
        dgvLichSuNoiSoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLichSuNoiSoi.Size = new Size(285, 545);
        dgvLichSuNoiSoi.TabIndex = 0;
        // 
        // colNsThoiGian
        // 
        colNsThoiGian.FillWeight = 90F;
        colNsThoiGian.HeaderText = "Thá»i gian";
        colNsThoiGian.Name = "colNsThoiGian";
        colNsThoiGian.ReadOnly = true;
        // 
        // colNsMoTa
        // 
        colNsMoTa.FillWeight = 130F;
        colNsMoTa.HeaderText = "MÃ´ táº£ ná»™i soi";
        colNsMoTa.Name = "colNsMoTa";
        colNsMoTa.ReadOnly = true;
        // 
        // lblInfoAnhNoiSoi
        // 
        lblInfoAnhNoiSoi.Dock = DockStyle.Top;
        lblInfoAnhNoiSoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblInfoAnhNoiSoi.Location = new Point(0, 0);
        lblInfoAnhNoiSoi.Name = "lblInfoAnhNoiSoi";
        lblInfoAnhNoiSoi.Padding = new Padding(4, 4, 4, 4);
        lblInfoAnhNoiSoi.Size = new Size(507, 26);
        lblInfoAnhNoiSoi.TabIndex = 0;
        lblInfoAnhNoiSoi.Text = "HÃ¬nh áº£nh ná»™i soi (Chá»n má»™t láº§n bÃªn trÃ¡i Ä‘á»ƒ xem)";
        // 
        // picNoiSoi
        // 
        picNoiSoi.BackColor = Color.FromArgb(30, 30, 30);
        picNoiSoi.BorderStyle = BorderStyle.FixedSingle;
        picNoiSoi.Dock = DockStyle.Fill;
        picNoiSoi.Location = new Point(0, 26);
        picNoiSoi.Name = "picNoiSoi";
        picNoiSoi.Size = new Size(507, 389);
        picNoiSoi.SizeMode = PictureBoxSizeMode.Zoom;
        picNoiSoi.TabIndex = 1;
        picNoiSoi.TabStop = false;
        // 
        // txtMoTaNoiSoi
        // 
        txtMoTaNoiSoi.Dock = DockStyle.Bottom;
        txtMoTaNoiSoi.Font = new Font("Segoe UI", 9.5F);
        txtMoTaNoiSoi.Location = new Point(0, 415);
        txtMoTaNoiSoi.Multiline = true;
        txtMoTaNoiSoi.Name = "txtMoTaNoiSoi";
        txtMoTaNoiSoi.PlaceholderText = "MÃ´ táº£ chi tiáº¿t hÃ¬nh áº£nh ná»™i soi...";
        txtMoTaNoiSoi.ReadOnly = true;
        txtMoTaNoiSoi.ScrollBars = ScrollBars.Vertical;
        txtMoTaNoiSoi.Size = new Size(507, 130);
        txtMoTaNoiSoi.TabIndex = 2;
        // 
        // tabThinhLuc
        // 
        tabThinhLuc.BackColor = Color.White;
        tabThinhLuc.Controls.Add(splitThinhLuc);
        tabThinhLuc.Location = new Point(4, 26);
        tabThinhLuc.Name = "tabThinhLuc";
        tabThinhLuc.Padding = new Padding(8);
        tabThinhLuc.Size = new Size(812, 561);
        tabThinhLuc.TabIndex = 3;
        tabThinhLuc.Text = "ThÃ­nh lá»±c Ä‘á»“ (CÃ¡c láº§n)";
        // 
        // splitThinhLuc
        // 
        splitThinhLuc.Dock = DockStyle.Fill;
        splitThinhLuc.Location = new Point(8, 8);
        splitThinhLuc.Name = "splitThinhLuc";
        // 
        // splitThinhLuc.Panel1
        // 
        splitThinhLuc.Panel1.Controls.Add(dgvLichSuThinhLuc);
        // 
        // splitThinhLuc.Panel2
        // 
        splitThinhLuc.Panel2.Controls.Add(picThinhLuc);
        splitThinhLuc.Panel2.Controls.Add(txtMoTaThinhLuc);
        splitThinhLuc.Panel2.Controls.Add(lblInfoAnhThinhLuc);
        splitThinhLuc.Size = new Size(796, 545);
        splitThinhLuc.SplitterDistance = 285;
        splitThinhLuc.TabIndex = 0;
        // 
        // dgvLichSuThinhLuc
        // 
        dgvLichSuThinhLuc.AllowUserToAddRows = false;
        dgvLichSuThinhLuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLichSuThinhLuc.BackgroundColor = Color.White;
        dgvLichSuThinhLuc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLichSuThinhLuc.Columns.AddRange(new DataGridViewColumn[] { colTlThoiGian, colTlKetLuan });
        dgvLichSuThinhLuc.Dock = DockStyle.Fill;
        dgvLichSuThinhLuc.Location = new Point(0, 0);
        dgvLichSuThinhLuc.MultiSelect = false;
        dgvLichSuThinhLuc.Name = "dgvLichSuThinhLuc";
        dgvLichSuThinhLuc.ReadOnly = true;
        dgvLichSuThinhLuc.RowHeadersVisible = false;
        dgvLichSuThinhLuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLichSuThinhLuc.Size = new Size(285, 545);
        dgvLichSuThinhLuc.TabIndex = 0;
        // 
        // colTlThoiGian
        // 
        colTlThoiGian.FillWeight = 90F;
        colTlThoiGian.HeaderText = "Thá»i gian";
        colTlThoiGian.Name = "colTlThoiGian";
        colTlThoiGian.ReadOnly = true;
        // 
        // colTlKetLuan
        // 
        colTlKetLuan.FillWeight = 130F;
        colTlKetLuan.HeaderText = "Káº¿t luáº­n thÃ­nh lá»±c";
        colTlKetLuan.Name = "colTlKetLuan";
        colTlKetLuan.ReadOnly = true;
        // 
        // lblInfoAnhThinhLuc
        // 
        lblInfoAnhThinhLuc.Dock = DockStyle.Top;
        lblInfoAnhThinhLuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblInfoAnhThinhLuc.Location = new Point(0, 0);
        lblInfoAnhThinhLuc.Name = "lblInfoAnhThinhLuc";
        lblInfoAnhThinhLuc.Padding = new Padding(4, 4, 4, 4);
        lblInfoAnhThinhLuc.Size = new Size(507, 26);
        lblInfoAnhThinhLuc.TabIndex = 0;
        lblInfoAnhThinhLuc.Text = "HÃ¬nh áº£nh thÃ­nh lá»±c Ä‘á»“ (Chá»n má»™t láº§n bÃªn trÃ¡i Ä‘á»ƒ xem)";
        // 
        // picThinhLuc
        // 
        picThinhLuc.BackColor = Color.FromArgb(245, 245, 245);
        picThinhLuc.BorderStyle = BorderStyle.FixedSingle;
        picThinhLuc.Dock = DockStyle.Fill;
        picThinhLuc.Location = new Point(0, 26);
        picThinhLuc.Name = "picThinhLuc";
        picThinhLuc.Size = new Size(507, 389);
        picThinhLuc.SizeMode = PictureBoxSizeMode.Zoom;
        picThinhLuc.TabIndex = 1;
        picThinhLuc.TabStop = false;
        // 
        // txtMoTaThinhLuc
        // 
        txtMoTaThinhLuc.Dock = DockStyle.Bottom;
        txtMoTaThinhLuc.Font = new Font("Segoe UI", 9.5F);
        txtMoTaThinhLuc.Location = new Point(0, 415);
        txtMoTaThinhLuc.Multiline = true;
        txtMoTaThinhLuc.Name = "txtMoTaThinhLuc";
        txtMoTaThinhLuc.PlaceholderText = "Ghi chÃº / Káº¿t luáº­n Ä‘o thÃ­nh lá»±c...";
        txtMoTaThinhLuc.ReadOnly = true;
        txtMoTaThinhLuc.ScrollBars = ScrollBars.Vertical;
        txtMoTaThinhLuc.Size = new Size(507, 130);
        txtMoTaThinhLuc.TabIndex = 2;
        // 
        // FormPhong1Kham
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1244, 731);
        Controls.Add(splitMain);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(1050, 650);
        Name = "FormPhong1Kham";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "PhÃ²ng 1 - BÃ¡c sÄ© khÃ¡m bá»‡nh - PhÃ²ng khÃ¡m Tai MÅ©i Há»ng";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpHangCho.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHangChoP1).EndInit();
        pnlDangKham.ResumeLayout(false);
        pnlDangKham.PerformLayout();
        tabHoSo.ResumeLayout(false);
        tabKhamKeToa.ResumeLayout(false);
        grpTaiKham.ResumeLayout(false);
        grpTaiKham.PerformLayout();
        grpToaThuoc.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvToaThuoc).EndInit();
        pnlThemThuoc.ResumeLayout(false);
        pnlThemThuoc.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numSoLuongThuoc).EndInit();
        grpKetQuaKham.ResumeLayout(false);
        grpKetQuaKham.PerformLayout();
        tabLichSuToa.ResumeLayout(false);
        splitLichSuToa.Panel1.ResumeLayout(false);
        splitLichSuToa.Panel2.ResumeLayout(false);
        splitLichSuToa.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)splitLichSuToa).EndInit();
        splitLichSuToa.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvLichSuKham).EndInit();
        tabNoiSoi.ResumeLayout(false);
        splitNoiSoi.Panel1.ResumeLayout(false);
        splitNoiSoi.Panel2.ResumeLayout(false);
        splitNoiSoi.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)splitNoiSoi).EndInit();
        splitNoiSoi.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvLichSuNoiSoi).EndInit();
        ((System.ComponentModel.ISupportInitialize)picNoiSoi).EndInit();
        tabThinhLuc.ResumeLayout(false);
        splitThinhLuc.Panel1.ResumeLayout(false);
        splitThinhLuc.Panel2.ResumeLayout(false);
        splitThinhLuc.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)splitThinhLuc).EndInit();
        splitThinhLuc.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvLichSuThinhLuc).EndInit();
        ((System.ComponentModel.ISupportInitialize)picThinhLuc).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblTrangThaiKetNoi;
    private SplitContainer splitMain;
    private GroupBox grpHangCho;
    private Button btnGoiTiepTheo;
    private DataGridView dgvHangChoP1;
    private DataGridViewTextBoxColumn colViTri;
    private DataGridViewTextBoxColumn colStt;
    private DataGridViewTextBoxColumn colLoai;
    private DataGridViewTextBoxColumn colHoTen;
    private DataGridViewTextBoxColumn colTrangThai;
    private Panel pnlDangKham;
    private Label lblBenhNhanDangKham;
    private Label lblTrangThaiCLS;
    private TabControl tabHoSo;
    private TabPage tabKhamKeToa;
    private GroupBox grpKetQuaKham;
    private Label lblTrieuChung;
    private TextBox txtTrieuChung;
    private Label lblChanDoan;
    private TextBox txtChanDoan;
    private Button btnChiDinhThinhLuc;
    private Button btnChiDinhNoiSoi;
    private GroupBox grpToaThuoc;
    private Panel pnlThemThuoc;
    private TextBox txtTenThuoc;
    private TextBox txtLieuDung;
    private Label lblSl;
    private NumericUpDown numSoLuongThuoc;
    private Button btnThemThuoc;
    private Button btnXoaThuoc;
    private DataGridView dgvToaThuoc;
    private DataGridViewTextBoxColumn colTenThuoc;
    private DataGridViewTextBoxColumn colLieuDung;
    private DataGridViewTextBoxColumn colSoLuong;
    private GroupBox grpTaiKham;
    private CheckBox chkTaiKham;
    private DateTimePicker dtpNgayTaiKham;
    private Label lblChiDinhLanSau;
    private ComboBox cboChiDinhLanSau;
    private Button btnHoanTatKham;
    private TabPage tabLichSuToa;
    private SplitContainer splitLichSuToa;
    private DataGridView dgvLichSuKham;
    private DataGridViewTextBoxColumn colLsNgay;
    private DataGridViewTextBoxColumn colLsChanDoan;
    private DataGridViewTextBoxColumn colLsChiDinhSau;
    private DataGridViewTextBoxColumn colLsTaiKham;
    private Label lblChiTietToaCu;
    private TextBox txtChiTietToaCu;
    private TabPage tabNoiSoi;
    private SplitContainer splitNoiSoi;
    private DataGridView dgvLichSuNoiSoi;
    private DataGridViewTextBoxColumn colNsThoiGian;
    private DataGridViewTextBoxColumn colNsMoTa;
    private Label lblInfoAnhNoiSoi;
    private PictureBox picNoiSoi;
    private TextBox txtMoTaNoiSoi;
    private TabPage tabThinhLuc;
    private SplitContainer splitThinhLuc;
    private DataGridView dgvLichSuThinhLuc;
    private DataGridViewTextBoxColumn colTlThoiGian;
    private DataGridViewTextBoxColumn colTlKetLuan;
    private Label lblInfoAnhThinhLuc;
    private PictureBox picThinhLuc;
    private TextBox txtMoTaThinhLuc;
}
