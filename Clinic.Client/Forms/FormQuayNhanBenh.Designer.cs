namespace Clinic.Client.Forms;

partial class FormQuayNhanBenh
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
        grpHoSo = new GroupBox();
        lblSttVuaCap = new Label();
        btnDangKy10 = new Button();
        btnDangKy = new Button();
        lblChiDinhTreo = new Label();
        grpLoaiDangKy = new GroupBox();
        radVangLai = new RadioButton();
        radCoHen = new RadioButton();
        txtDiaChi = new TextBox();
        lblDiaChi = new Label();
        txtSoDienThoai = new TextBox();
        lblSdt = new Label();
        cboGioiTinh = new ComboBox();
        lblGioiTinh = new Label();
        numNamSinh = new NumericUpDown();
        lblNamSinh = new Label();
        txtHoTen = new TextBox();
        lblHoTen = new Label();
        txtMaBN = new TextBox();
        lblMaBN = new Label();
        btnTaoMoi = new Button();
        btnTimKiem = new Button();
        txtTimKiem = new TextBox();
        lblTimKiem = new Label();
        grpDanhSach = new GroupBox();
        lblThongKe = new Label();
        dgvDanhSachBenhNhan = new DataGridView();
        colStt = new DataGridViewTextBoxColumn();
        colLoai = new DataGridViewTextBoxColumn();
        colMaBN = new DataGridViewTextBoxColumn();
        colHoTen = new DataGridViewTextBoxColumn();
        colPhong = new DataGridViewTextBoxColumn();
        colTrangThai = new DataGridViewTextBoxColumn();
        colViTri = new DataGridViewTextBoxColumn();
        colGioDangKy = new DataGridViewTextBoxColumn();
        pnlFilter = new Panel();
        btnLamMoi = new Button();
        cboLocTrangThai = new ComboBox();
        lblLocTrangThai = new Label();
        cboLocPhong = new ComboBox();
        lblLocPhong = new Label();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        grpHoSo.SuspendLayout();
        grpLoaiDangKy.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numNamSinh).BeginInit();
        grpDanhSach.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDanhSachBenhNhan).BeginInit();
        pnlFilter.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(25, 118, 210);
        pnlHeader.Controls.Add(lblTrangThaiKetNoi);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1184, 54);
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
        lblTitle.Text = "QUáº¦Y NHáº¬N Bá»†NH â€” ÄÄ‚NG KÃ KHÃM";
        // 
        // lblTrangThaiKetNoi
        // 
        lblTrangThaiKetNoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTrangThaiKetNoi.AutoSize = true;
        lblTrangThaiKetNoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTrangThaiKetNoi.ForeColor = Color.FromArgb(255, 241, 118);
        lblTrangThaiKetNoi.Location = new Point(880, 18);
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
        splitMain.Panel1.Controls.Add(grpHoSo);
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(grpDanhSach);
        splitMain.Size = new Size(1184, 627);
        splitMain.SplitterDistance = 395;
        splitMain.TabIndex = 1;
        // 
        // grpHoSo
        // 
        grpHoSo.Controls.Add(lblSttVuaCap);
        grpHoSo.Controls.Add(btnDangKy10);
        grpHoSo.Controls.Add(btnDangKy);
        grpHoSo.Controls.Add(lblChiDinhTreo);
        grpHoSo.Controls.Add(grpLoaiDangKy);
        grpHoSo.Controls.Add(txtDiaChi);
        grpHoSo.Controls.Add(lblDiaChi);
        grpHoSo.Controls.Add(txtSoDienThoai);
        grpHoSo.Controls.Add(lblSdt);
        grpHoSo.Controls.Add(cboGioiTinh);
        grpHoSo.Controls.Add(lblGioiTinh);
        grpHoSo.Controls.Add(numNamSinh);
        grpHoSo.Controls.Add(lblNamSinh);
        grpHoSo.Controls.Add(txtHoTen);
        grpHoSo.Controls.Add(lblHoTen);
        grpHoSo.Controls.Add(txtMaBN);
        grpHoSo.Controls.Add(lblMaBN);
        grpHoSo.Controls.Add(btnTaoMoi);
        grpHoSo.Controls.Add(btnTimKiem);
        grpHoSo.Controls.Add(txtTimKiem);
        grpHoSo.Controls.Add(lblTimKiem);
        grpHoSo.Dock = DockStyle.Fill;
        grpHoSo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpHoSo.Location = new Point(10, 10);
        grpHoSo.Name = "grpHoSo";
        grpHoSo.Size = new Size(375, 607);
        grpHoSo.TabIndex = 0;
        grpHoSo.TabStop = false;
        grpHoSo.Text = "Há»“ sÆ¡ bá»‡nh nhÃ¢n (CÅ© / Má»›i)";
        // 
        // lblTimKiem
        // 
        lblTimKiem.AutoSize = true;
        lblTimKiem.Font = new Font("Segoe UI", 9F);
        lblTimKiem.Location = new Point(14, 28);
        lblTimKiem.Name = "lblTimKiem";
        lblTimKiem.Size = new Size(197, 15);
        lblTimKiem.TabIndex = 0;
        lblTimKiem.Text = "TÃ¬m BN cÅ© (MÃ£ BN / SÄT / Há» tÃªn):";
        // 
        // txtTimKiem
        // 
        txtTimKiem.Font = new Font("Segoe UI", 9.5F);
        txtTimKiem.Location = new Point(14, 48);
        txtTimKiem.Name = "txtTimKiem";
        txtTimKiem.PlaceholderText = "Nháº­p SÄT hoáº·c MÃ£ BN...";
        txtTimKiem.Size = new Size(218, 24);
        txtTimKiem.TabIndex = 1;
        // 
        // btnTimKiem
        // 
        btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnTimKiem.Location = new Point(238, 47);
        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Size = new Size(56, 26);
        btnTimKiem.TabIndex = 2;
        btnTimKiem.Text = "TÃ¬m";
        btnTimKiem.UseVisualStyleBackColor = true;
        btnTimKiem.Click += btnTimKiem_Click;
        // 
        // btnTaoMoi
        // 
        btnTaoMoi.Font = new Font("Segoe UI", 9F);
        btnTaoMoi.Location = new Point(298, 47);
        btnTaoMoi.Name = "btnTaoMoi";
        btnTaoMoi.Size = new Size(62, 26);
        btnTaoMoi.TabIndex = 3;
        btnTaoMoi.Text = "BN má»›i";
        btnTaoMoi.UseVisualStyleBackColor = true;
        btnTaoMoi.Click += btnTaoMoi_Click;
        // 
        // lblMaBN
        // 
        lblMaBN.AutoSize = true;
        lblMaBN.Font = new Font("Segoe UI", 9F);
        lblMaBN.Location = new Point(14, 88);
        lblMaBN.Name = "lblMaBN";
        lblMaBN.Size = new Size(48, 15);
        lblMaBN.TabIndex = 4;
        lblMaBN.Text = "MÃ£ BN:";
        // 
        // txtMaBN
        // 
        txtMaBN.BackColor = Color.FromArgb(240, 240, 240);
        txtMaBN.Font = new Font("Segoe UI", 9.5F);
        txtMaBN.Location = new Point(108, 85);
        txtMaBN.Name = "txtMaBN";
        txtMaBN.PlaceholderText = "(Tá»± Ä‘á»™ng táº¡o cho BN má»›i)";
        txtMaBN.ReadOnly = true;
        txtMaBN.Size = new Size(252, 24);
        txtMaBN.TabIndex = 5;
        // 
        // lblHoTen
        // 
        lblHoTen.AutoSize = true;
        lblHoTen.Font = new Font("Segoe UI", 9F);
        lblHoTen.Location = new Point(14, 122);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.Size = new Size(52, 15);
        lblHoTen.TabIndex = 6;
        lblHoTen.Text = "Há» tÃªn:*";
        // 
        // txtHoTen
        // 
        txtHoTen.Font = new Font("Segoe UI", 9.5F);
        txtHoTen.Location = new Point(108, 119);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(252, 24);
        txtHoTen.TabIndex = 7;
        // 
        // lblNamSinh
        // 
        lblNamSinh.AutoSize = true;
        lblNamSinh.Font = new Font("Segoe UI", 9F);
        lblNamSinh.Location = new Point(14, 156);
        lblNamSinh.Name = "lblNamSinh";
        lblNamSinh.Size = new Size(63, 15);
        lblNamSinh.TabIndex = 8;
        lblNamSinh.Text = "NÄƒm sinh:";
        // 
        // numNamSinh
        // 
        numNamSinh.Font = new Font("Segoe UI", 9.5F);
        numNamSinh.Location = new Point(108, 153);
        numNamSinh.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
        numNamSinh.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
        numNamSinh.Name = "numNamSinh";
        numNamSinh.Size = new Size(88, 24);
        numNamSinh.TabIndex = 9;
        numNamSinh.Value = new decimal(new int[] { 1995, 0, 0, 0 });
        // 
        // lblGioiTinh
        // 
        lblGioiTinh.AutoSize = true;
        lblGioiTinh.Font = new Font("Segoe UI", 9F);
        lblGioiTinh.Location = new Point(208, 156);
        lblGioiTinh.Name = "lblGioiTinh";
        lblGioiTinh.Size = new Size(57, 15);
        lblGioiTinh.TabIndex = 10;
        lblGioiTinh.Text = "Giá»›i tÃ­nh:";
        // 
        // cboGioiTinh
        // 
        cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
        cboGioiTinh.Font = new Font("Segoe UI", 9.5F);
        cboGioiTinh.FormattingEnabled = true;
        cboGioiTinh.Items.AddRange(new object[] { "Nam", "Ná»¯", "KhÃ¡c" });
        cboGioiTinh.Location = new Point(272, 153);
        cboGioiTinh.Name = "cboGioiTinh";
        cboGioiTinh.Size = new Size(88, 24);
        cboGioiTinh.TabIndex = 11;
        // 
        // lblSdt
        // 
        lblSdt.AutoSize = true;
        lblSdt.Font = new Font("Segoe UI", 9F);
        lblSdt.Location = new Point(14, 190);
        lblSdt.Name = "lblSdt";
        lblSdt.Size = new Size(81, 15);
        lblSdt.TabIndex = 12;
        lblSdt.Text = "Sá»‘ Ä‘iá»‡n thoáº¡i:";
        // 
        // txtSoDienThoai
        // 
        txtSoDienThoai.Font = new Font("Segoe UI", 9.5F);
        txtSoDienThoai.Location = new Point(108, 187);
        txtSoDienThoai.Name = "txtSoDienThoai";
        txtSoDienThoai.Size = new Size(252, 24);
        txtSoDienThoai.TabIndex = 13;
        // 
        // lblDiaChi
        // 
        lblDiaChi.AutoSize = true;
        lblDiaChi.Font = new Font("Segoe UI", 9F);
        lblDiaChi.Location = new Point(14, 224);
        lblDiaChi.Name = "lblDiaChi";
        lblDiaChi.Size = new Size(49, 15);
        lblDiaChi.TabIndex = 14;
        lblDiaChi.Text = "Äá»‹a chá»‰:";
        // 
        // txtDiaChi
        // 
        txtDiaChi.Font = new Font("Segoe UI", 9.5F);
        txtDiaChi.Location = new Point(108, 221);
        txtDiaChi.Name = "txtDiaChi";
        txtDiaChi.Size = new Size(252, 24);
        txtDiaChi.TabIndex = 15;
        // 
        // grpLoaiDangKy
        // 
        grpLoaiDangKy.Controls.Add(radVangLai);
        grpLoaiDangKy.Controls.Add(radCoHen);
        grpLoaiDangKy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grpLoaiDangKy.Location = new Point(14, 260);
        grpLoaiDangKy.Name = "grpLoaiDangKy";
        grpLoaiDangKy.Size = new Size(346, 62);
        grpLoaiDangKy.TabIndex = 16;
        grpLoaiDangKy.TabStop = false;
        grpLoaiDangKy.Text = "PhÃ¢n loáº¡i tiáº¿p nháº­n";
        // 
        // radCoHen
        // 
        radCoHen.AutoSize = true;
        radCoHen.Font = new Font("Segoe UI", 9.5F);
        radCoHen.Location = new Point(16, 28);
        radCoHen.Name = "radCoHen";
        radCoHen.Size = new Size(153, 21);
        radCoHen.TabIndex = 0;
        radCoHen.Text = "CÃ³ Ä‘áº·t lá»‹ch háº¹n trÆ°á»›c";
        radCoHen.UseVisualStyleBackColor = true;
        // 
        // radVangLai
        // 
        radVangLai.AutoSize = true;
        radVangLai.Checked = true;
        radVangLai.Font = new Font("Segoe UI", 9.5F);
        radVangLai.Location = new Point(195, 28);
        radVangLai.Name = "radVangLai";
        radVangLai.Size = new Size(117, 21);
        radVangLai.TabIndex = 1;
        radVangLai.TabStop = true;
        radVangLai.Text = "KhÃ¡m vÃ£ng lai";
        radVangLai.UseVisualStyleBackColor = true;
        // 
        // lblChiDinhTreo
        // 
        lblChiDinhTreo.BackColor = Color.FromArgb(232, 245, 233);
        lblChiDinhTreo.BorderStyle = BorderStyle.FixedSingle;
        lblChiDinhTreo.Font = new Font("Segoe UI", 9F);
        lblChiDinhTreo.ForeColor = Color.FromArgb(27, 94, 32);
        lblChiDinhTreo.Location = new Point(14, 334);
        lblChiDinhTreo.Name = "lblChiDinhTreo";
        lblChiDinhTreo.Padding = new Padding(8);
        lblChiDinhTreo.Size = new Size(346, 52);
        lblChiDinhTreo.TabIndex = 17;
        lblChiDinhTreo.Text = "KhÃ´ng cÃ³ chá»‰ Ä‘á»‹nh treo tá»« láº§n khÃ¡m trÆ°á»›c â†’ VÃ o hÃ ng chá» PhÃ²ng 1";
        lblChiDinhTreo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnDangKy
        // 
        btnDangKy.BackColor = Color.FromArgb(25, 118, 210);
        btnDangKy.FlatAppearance.BorderSize = 0;
        btnDangKy.FlatStyle = FlatStyle.Flat;
        btnDangKy.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnDangKy.ForeColor = Color.White;
        btnDangKy.Location = new Point(14, 400);
        btnDangKy.Name = "btnDangKy";
        btnDangKy.Size = new Size(346, 42);
        btnDangKy.TabIndex = 18;
        btnDangKy.Text = "ÄÄƒng kÃ½ & Cáº¥p sá»‘ thá»© tá»±";
        btnDangKy.UseVisualStyleBackColor = false;
        btnDangKy.Click += btnDangKy_Click;
        // 
        // btnDangKy10
        // 
        btnDangKy10.BackColor = Color.FromArgb(69, 90, 100);
        btnDangKy10.FlatAppearance.BorderSize = 0;
        btnDangKy10.FlatStyle = FlatStyle.Flat;
        btnDangKy10.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDangKy10.ForeColor = Color.White;
        btnDangKy10.Location = new Point(14, 452);
        btnDangKy10.Name = "btnDangKy10";
        btnDangKy10.Size = new Size(346, 36);
        btnDangKy10.TabIndex = 19;
        btnDangKy10.Text = "ÄÄƒng kÃ½ 10 bá»‡nh nhÃ¢n";
        btnDangKy10.UseVisualStyleBackColor = false;
        btnDangKy10.Click += btnDangKy10_Click;
        // 
        // lblSttVuaCap
        // 
        lblSttVuaCap.BackColor = Color.FromArgb(227, 242, 253);
        lblSttVuaCap.BorderStyle = BorderStyle.FixedSingle;
        lblSttVuaCap.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblSttVuaCap.ForeColor = Color.FromArgb(13, 71, 161);
        lblSttVuaCap.Location = new Point(14, 502);
        lblSttVuaCap.Name = "lblSttVuaCap";
        lblSttVuaCap.Size = new Size(346, 86);
        lblSttVuaCap.TabIndex = 20;
        lblSttVuaCap.Text = "Sá» THá»¨ Tá»° Vá»ªA Cáº¤P: ---\r\n(ÄÃ­ch Ä‘áº¿n: ---)";
        lblSttVuaCap.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // grpDanhSach
        // 
        grpDanhSach.Controls.Add(dgvDanhSachBenhNhan);
        grpDanhSach.Controls.Add(lblThongKe);
        grpDanhSach.Controls.Add(pnlFilter);
        grpDanhSach.Dock = DockStyle.Fill;
        grpDanhSach.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpDanhSach.Location = new Point(10, 10);
        grpDanhSach.Name = "grpDanhSach";
        grpDanhSach.Size = new Size(765, 607);
        grpDanhSach.TabIndex = 0;
        grpDanhSach.TabStop = false;
        grpDanhSach.Text = "Danh sÃ¡ch thá»© tá»± & Tráº¡ng thÃ¡i bá»‡nh nhÃ¢n á»Ÿ cÃ¡c phÃ²ng";
        // 
        // pnlFilter
        // 
        pnlFilter.Controls.Add(btnLamMoi);
        pnlFilter.Controls.Add(cboLocTrangThai);
        pnlFilter.Controls.Add(lblLocTrangThai);
        pnlFilter.Controls.Add(cboLocPhong);
        pnlFilter.Controls.Add(lblLocPhong);
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Location = new Point(3, 20);
        pnlFilter.Name = "pnlFilter";
        pnlFilter.Size = new Size(759, 44);
        pnlFilter.TabIndex = 0;
        // 
        // lblLocPhong
        // 
        lblLocPhong.AutoSize = true;
        lblLocPhong.Font = new Font("Segoe UI", 9F);
        lblLocPhong.Location = new Point(10, 13);
        lblLocPhong.Name = "lblLocPhong";
        lblLocPhong.Size = new Size(45, 15);
        lblLocPhong.TabIndex = 0;
        lblLocPhong.Text = "PhÃ²ng:";
        // 
        // cboLocPhong
        // 
        cboLocPhong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocPhong.Font = new Font("Segoe UI", 9F);
        cboLocPhong.FormattingEnabled = true;
        cboLocPhong.Items.AddRange(new object[] { "Táº¥t cáº£ phÃ²ng", "PhÃ²ng 1 - KhÃ¡m", "PhÃ²ng 2 - Äo thÃ­nh lá»±c", "PhÃ²ng 3 - Ná»™i soi", "PhÃ²ng 4 - Quáº§y thuá»‘c" });
        cboLocPhong.Location = new Point(61, 10);
        cboLocPhong.Name = "cboLocPhong";
        cboLocPhong.Size = new Size(175, 23);
        cboLocPhong.TabIndex = 1;
        // 
        // lblLocTrangThai
        // 
        lblLocTrangThai.AutoSize = true;
        lblLocTrangThai.Font = new Font("Segoe UI", 9F);
        lblLocTrangThai.Location = new Point(252, 13);
        lblLocTrangThai.Name = "lblLocTrangThai";
        lblLocTrangThai.Size = new Size(65, 15);
        lblLocTrangThai.TabIndex = 2;
        lblLocTrangThai.Text = "Tráº¡ng thÃ¡i:";
        // 
        // cboLocTrangThai
        // 
        cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocTrangThai.Font = new Font("Segoe UI", 9F);
        cboLocTrangThai.FormattingEnabled = true;
        cboLocTrangThai.Items.AddRange(new object[] { "Táº¥t cáº£ tráº¡ng thÃ¡i", "Chá» phÃ²ng 1", "Äang khÃ¡m phÃ²ng 1", "Chá» phÃ²ng 2", "Chá» phÃ²ng 3", "ÄÃ£ quay láº¡i phÃ²ng 1", "Chá» quáº§y thuá»‘c", "Má»i Ä‘áº¿n láº¥y thuá»‘c", "ÄÃ£ láº¥y thuá»‘c" });
        cboLocTrangThai.Location = new Point(323, 10);
        cboLocTrangThai.Name = "cboLocTrangThai";
        cboLocTrangThai.Size = new Size(185, 23);
        cboLocTrangThai.TabIndex = 3;
        // 
        // btnLamMoi
        // 
        btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLamMoi.Font = new Font("Segoe UI", 9F);
        btnLamMoi.Location = new Point(658, 9);
        btnLamMoi.Name = "btnLamMoi";
        btnLamMoi.Size = new Size(90, 25);
        btnLamMoi.TabIndex = 4;
        btnLamMoi.Text = "LÃ m má»›i";
        btnLamMoi.UseVisualStyleBackColor = true;
        btnLamMoi.Click += btnLamMoi_Click;
        // 
        // dgvDanhSachBenhNhan
        // 
        dgvDanhSachBenhNhan.AllowUserToAddRows = false;
        dgvDanhSachBenhNhan.AllowUserToDeleteRows = false;
        dgvDanhSachBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDanhSachBenhNhan.BackgroundColor = Color.White;
        dgvDanhSachBenhNhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDanhSachBenhNhan.Columns.AddRange(new DataGridViewColumn[] { colStt, colLoai, colMaBN, colHoTen, colPhong, colTrangThai, colViTri, colGioDangKy });
        dgvDanhSachBenhNhan.Dock = DockStyle.Fill;
        dgvDanhSachBenhNhan.Location = new Point(3, 64);
        dgvDanhSachBenhNhan.MultiSelect = false;
        dgvDanhSachBenhNhan.Name = "dgvDanhSachBenhNhan";
        dgvDanhSachBenhNhan.ReadOnly = true;
        dgvDanhSachBenhNhan.RowHeadersVisible = false;
        dgvDanhSachBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDanhSachBenhNhan.Size = new Size(759, 508);
        dgvDanhSachBenhNhan.TabIndex = 1;
        // 
        // colStt
        // 
        colStt.FillWeight = 55F;
        colStt.HeaderText = "STT";
        colStt.Name = "colStt";
        colStt.ReadOnly = true;
        // 
        // colLoai
        // 
        colLoai.FillWeight = 80F;
        colLoai.HeaderText = "Loáº¡i";
        colLoai.Name = "colLoai";
        colLoai.ReadOnly = true;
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
        // colPhong
        // 
        colPhong.FillWeight = 95F;
        colPhong.HeaderText = "PhÃ²ng";
        colPhong.Name = "colPhong";
        colPhong.ReadOnly = true;
        // 
        // colTrangThai
        // 
        colTrangThai.FillWeight = 120F;
        colTrangThai.HeaderText = "Tráº¡ng thÃ¡i";
        colTrangThai.Name = "colTrangThai";
        colTrangThai.ReadOnly = true;
        // 
        // colViTri
        // 
        colViTri.FillWeight = 65F;
        colViTri.HeaderText = "Vá»‹ trÃ­";
        colViTri.Name = "colViTri";
        colViTri.ReadOnly = true;
        // 
        // colGioDangKy
        // 
        colGioDangKy.FillWeight = 75F;
        colGioDangKy.HeaderText = "Giá» ÄK";
        colGioDangKy.Name = "colGioDangKy";
        colGioDangKy.ReadOnly = true;
        // 
        // lblThongKe
        // 
        lblThongKe.BackColor = Color.FromArgb(245, 247, 250);
        lblThongKe.Dock = DockStyle.Bottom;
        lblThongKe.Font = new Font("Segoe UI", 9F);
        lblThongKe.Location = new Point(3, 572);
        lblThongKe.Name = "lblThongKe";
        lblThongKe.Padding = new Padding(8, 0, 8, 0);
        lblThongKe.Size = new Size(759, 32);
        lblThongKe.TabIndex = 2;
        lblThongKe.Text = "Tá»•ng lÆ°á»£t hÃ´m nay: 0  |  Chá» P1: 0  |  Chá» P2: 0  |  Chá» P3: 0  |  Chá» thuá»‘c: 0  |  HoÃ n táº¥t: 0";
        lblThongKe.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // FormQuayNhanBenh
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1184, 681);
        Controls.Add(splitMain);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(1000, 620);
        Name = "FormQuayNhanBenh";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quáº§y nháº­n bá»‡nh - PhÃ²ng khÃ¡m Tai MÅ©i Há»ng";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        grpHoSo.ResumeLayout(false);
        grpHoSo.PerformLayout();
        grpLoaiDangKy.ResumeLayout(false);
        grpLoaiDangKy.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numNamSinh).EndInit();
        grpDanhSach.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDanhSachBenhNhan).EndInit();
        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblTitle;
    private Label lblTrangThaiKetNoi;
    private SplitContainer splitMain;
    private GroupBox grpHoSo;
    private Label lblTimKiem;
    private TextBox txtTimKiem;
    private Button btnTimKiem;
    private Button btnTaoMoi;
    private Label lblMaBN;
    private TextBox txtMaBN;
    private Label lblHoTen;
    private TextBox txtHoTen;
    private Label lblNamSinh;
    private NumericUpDown numNamSinh;
    private Label lblGioiTinh;
    private ComboBox cboGioiTinh;
    private Label lblSdt;
    private TextBox txtSoDienThoai;
    private Label lblDiaChi;
    private TextBox txtDiaChi;
    private GroupBox grpLoaiDangKy;
    private RadioButton radCoHen;
    private RadioButton radVangLai;
    private Label lblChiDinhTreo;
    private Button btnDangKy;
    private Button btnDangKy10;
    private Label lblSttVuaCap;
    private GroupBox grpDanhSach;
    private Panel pnlFilter;
    private Label lblLocPhong;
    private ComboBox cboLocPhong;
    private Label lblLocTrangThai;
    private ComboBox cboLocTrangThai;
    private Button btnLamMoi;
    private DataGridView dgvDanhSachBenhNhan;
    private DataGridViewTextBoxColumn colStt;
    private DataGridViewTextBoxColumn colLoai;
    private DataGridViewTextBoxColumn colMaBN;
    private DataGridViewTextBoxColumn colHoTen;
    private DataGridViewTextBoxColumn colPhong;
    private DataGridViewTextBoxColumn colTrangThai;
    private DataGridViewTextBoxColumn colViTri;
    private DataGridViewTextBoxColumn colGioDangKy;
    private Label lblThongKe;
}
