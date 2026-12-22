namespace QLCP.GUI
{
    partial class frmPhieuXuatKho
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
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.lblLocLoaiXuat = new System.Windows.Forms.Label();
            this.cboLocLoaiXuat = new System.Windows.Forms.ComboBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.grpPhieuXuat = new System.Windows.Forms.GroupBox();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnXoaPhieu = new System.Windows.Forms.Button();
            this.btnSuaPhieu = new System.Windows.Forms.Button();
            this.btnThemPhieu = new System.Windows.Forms.Button();
            this.txtTrangThai = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.cboLoaiXuat = new System.Windows.Forms.ComboBox();
            this.lblLoaiXuat = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.lblNgayLap = new System.Windows.Forms.Label();
            this.btnTaoMa = new System.Windows.Forms.Button();
            this.txtMaPhieuXuat = new System.Windows.Forms.TextBox();
            this.lblMaPhieuXuat = new System.Windows.Forms.Label();
            this.dgvPhieuXuat = new System.Windows.Forms.DataGridView();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.lblGhiChuCT = new System.Windows.Forms.Label();
            this.btnXoaCT = new System.Windows.Forms.Button();
            this.btnSuaCT = new System.Windows.Forms.Button();
            this.btnThemCT = new System.Windows.Forms.Button();
            this.nudSoLuongXuat = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuongXuat = new System.Windows.Forms.Label();
            this.txtTonKho = new System.Windows.Forms.TextBox();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.txtDonViTinh = new System.Windows.Forms.TextBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.cboNguyenVatLieu = new System.Windows.Forms.ComboBox();
            this.lblNguyenVatLieu = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.grpPhieuXuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuXuat)).BeginInit();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongXuat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(16, 18);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(66, 17);
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(86, 15);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(195, 25);
            this.txtTimKiem.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(288, 14);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(86, 28);
            this.btnTimKiem.TabIndex = 1;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // lblLocTrangThai
            // 
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Location = new System.Drawing.Point(388, 18);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Size = new System.Drawing.Size(74, 17);
            this.lblLocTrangThai.Text = "Trạng thái:";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Location = new System.Drawing.Point(464, 15);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(140, 25);
            this.cboLocTrangThai.TabIndex = 2;
            this.cboLocTrangThai.SelectedIndexChanged += new System.EventHandler(this.cboLocTrangThai_SelectedIndexChanged);
            // 
            // lblLocLoaiXuat
            // 
            this.lblLocLoaiXuat.AutoSize = true;
            this.lblLocLoaiXuat.Location = new System.Drawing.Point(618, 18);
            this.lblLocLoaiXuat.Name = "lblLocLoaiXuat";
            this.lblLocLoaiXuat.Size = new System.Drawing.Size(68, 17);
            this.lblLocLoaiXuat.Text = "Loại xuất:";
            // 
            // cboLocLoaiXuat
            // 
            this.cboLocLoaiXuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLoaiXuat.FormattingEnabled = true;
            this.cboLocLoaiXuat.Location = new System.Drawing.Point(690, 15);
            this.cboLocLoaiXuat.Name = "cboLocLoaiXuat";
            this.cboLocLoaiXuat.Size = new System.Drawing.Size(200, 25);
            this.cboLocLoaiXuat.TabIndex = 3;
            this.cboLocLoaiXuat.SelectedIndexChanged += new System.EventHandler(this.cboLocLoaiXuat_SelectedIndexChanged);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(944, 14);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(100, 28);
            this.btnLamMoi.TabIndex = 4;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // grpPhieuXuat
            // 
            this.grpPhieuXuat.Controls.Add(this.btnXacNhan);
            this.grpPhieuXuat.Controls.Add(this.btnXoaPhieu);
            this.grpPhieuXuat.Controls.Add(this.btnSuaPhieu);
            this.grpPhieuXuat.Controls.Add(this.btnThemPhieu);
            this.grpPhieuXuat.Controls.Add(this.txtTrangThai);
            this.grpPhieuXuat.Controls.Add(this.lblTrangThai);
            this.grpPhieuXuat.Controls.Add(this.txtLyDo);
            this.grpPhieuXuat.Controls.Add(this.lblLyDo);
            this.grpPhieuXuat.Controls.Add(this.cboLoaiXuat);
            this.grpPhieuXuat.Controls.Add(this.lblLoaiXuat);
            this.grpPhieuXuat.Controls.Add(this.cboNhanVien);
            this.grpPhieuXuat.Controls.Add(this.lblNhanVien);
            this.grpPhieuXuat.Controls.Add(this.dtpNgayLap);
            this.grpPhieuXuat.Controls.Add(this.lblNgayLap);
            this.grpPhieuXuat.Controls.Add(this.btnTaoMa);
            this.grpPhieuXuat.Controls.Add(this.txtMaPhieuXuat);
            this.grpPhieuXuat.Controls.Add(this.lblMaPhieuXuat);
            this.grpPhieuXuat.Controls.Add(this.dgvPhieuXuat);
            this.grpPhieuXuat.Location = new System.Drawing.Point(16, 54);
            this.grpPhieuXuat.Name = "grpPhieuXuat";
            this.grpPhieuXuat.Size = new System.Drawing.Size(1028, 360);
            this.grpPhieuXuat.TabIndex = 5;
            this.grpPhieuXuat.TabStop = false;
            this.grpPhieuXuat.Text = "Danh sách & Thông tin phiếu xuất kho";
            // 
            // dgvPhieuXuat
            // 
            this.dgvPhieuXuat.AllowUserToAddRows = false;
            this.dgvPhieuXuat.AllowUserToDeleteRows = false;
            this.dgvPhieuXuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieuXuat.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvPhieuXuat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuXuat.Location = new System.Drawing.Point(12, 26);
            this.dgvPhieuXuat.MultiSelect = false;
            this.dgvPhieuXuat.Name = "dgvPhieuXuat";
            this.dgvPhieuXuat.ReadOnly = true;
            this.dgvPhieuXuat.RowHeadersVisible = false;
            this.dgvPhieuXuat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuXuat.Size = new System.Drawing.Size(600, 320);
            this.dgvPhieuXuat.TabIndex = 0;
            this.dgvPhieuXuat.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuXuat_CellClick);
            // 
            // lblMaPhieuXuat
            // 
            this.lblMaPhieuXuat.AutoSize = true;
            this.lblMaPhieuXuat.Location = new System.Drawing.Point(628, 31);
            this.lblMaPhieuXuat.Name = "lblMaPhieuXuat";
            this.lblMaPhieuXuat.Size = new System.Drawing.Size(69, 17);
            this.lblMaPhieuXuat.Text = "Mã phiếu:";
            // 
            // txtMaPhieuXuat
            // 
            this.txtMaPhieuXuat.Location = new System.Drawing.Point(722, 28);
            this.txtMaPhieuXuat.MaxLength = 15;
            this.txtMaPhieuXuat.Name = "txtMaPhieuXuat";
            this.txtMaPhieuXuat.Size = new System.Drawing.Size(198, 25);
            this.txtMaPhieuXuat.TabIndex = 1;
            // 
            // btnTaoMa
            // 
            this.btnTaoMa.Location = new System.Drawing.Point(926, 27);
            this.btnTaoMa.Name = "btnTaoMa";
            this.btnTaoMa.Size = new System.Drawing.Size(88, 27);
            this.btnTaoMa.TabIndex = 2;
            this.btnTaoMa.Text = "Tạo mã";
            this.btnTaoMa.UseVisualStyleBackColor = true;
            this.btnTaoMa.Click += new System.EventHandler(this.btnTaoMa_Click);
            // 
            // lblNgayLap
            // 
            this.lblNgayLap.AutoSize = true;
            this.lblNgayLap.Location = new System.Drawing.Point(628, 66);
            this.lblNgayLap.Name = "lblNgayLap";
            this.lblNgayLap.Size = new System.Drawing.Size(68, 17);
            this.lblNgayLap.Text = "Ngày lập:";
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayLap.Location = new System.Drawing.Point(722, 63);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(292, 25);
            this.dtpNgayLap.TabIndex = 3;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Location = new System.Drawing.Point(628, 101);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(75, 17);
            this.lblNhanVien.Text = "Nhân viên:";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(722, 98);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(292, 25);
            this.cboNhanVien.TabIndex = 4;
            // 
            // lblLoaiXuat
            // 
            this.lblLoaiXuat.AutoSize = true;
            this.lblLoaiXuat.Location = new System.Drawing.Point(628, 136);
            this.lblLoaiXuat.Name = "lblLoaiXuat";
            this.lblLoaiXuat.Size = new System.Drawing.Size(68, 17);
            this.lblLoaiXuat.Text = "Loại xuất:";
            // 
            // cboLoaiXuat
            // 
            this.cboLoaiXuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiXuat.FormattingEnabled = true;
            this.cboLoaiXuat.Location = new System.Drawing.Point(722, 133);
            this.cboLoaiXuat.Name = "cboLoaiXuat";
            this.cboLoaiXuat.Size = new System.Drawing.Size(292, 25);
            this.cboLoaiXuat.TabIndex = 5;
            this.cboLoaiXuat.SelectedIndexChanged += new System.EventHandler(this.cboLoaiXuat_SelectedIndexChanged);
            // 
            // lblLyDo
            // 
            this.lblLyDo.AutoSize = true;
            this.lblLyDo.Location = new System.Drawing.Point(628, 171);
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.Size = new System.Drawing.Size(44, 17);
            this.lblLyDo.Text = "Lý do:";
            // 
            // txtLyDo
            // 
            this.txtLyDo.Location = new System.Drawing.Point(722, 168);
            this.txtLyDo.MaxLength = 255;
            this.txtLyDo.Multiline = true;
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Size = new System.Drawing.Size(292, 46);
            this.txtLyDo.TabIndex = 6;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Location = new System.Drawing.Point(628, 227);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(74, 17);
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // txtTrangThai
            // 
            this.txtTrangThai.Location = new System.Drawing.Point(722, 224);
            this.txtTrangThai.Name = "txtTrangThai";
            this.txtTrangThai.ReadOnly = true;
            this.txtTrangThai.Size = new System.Drawing.Size(292, 25);
            this.txtTrangThai.TabIndex = 7;
            this.txtTrangThai.Text = "Chờ xác nhận";
            // 
            // btnThemPhieu
            // 
            this.btnThemPhieu.Location = new System.Drawing.Point(628, 262);
            this.btnThemPhieu.Name = "btnThemPhieu";
            this.btnThemPhieu.Size = new System.Drawing.Size(122, 34);
            this.btnThemPhieu.TabIndex = 8;
            this.btnThemPhieu.Text = "Thêm phiếu";
            this.btnThemPhieu.UseVisualStyleBackColor = true;
            this.btnThemPhieu.Click += new System.EventHandler(this.btnThemPhieu_Click);
            // 
            // btnSuaPhieu
            // 
            this.btnSuaPhieu.Location = new System.Drawing.Point(760, 262);
            this.btnSuaPhieu.Name = "btnSuaPhieu";
            this.btnSuaPhieu.Size = new System.Drawing.Size(122, 34);
            this.btnSuaPhieu.TabIndex = 9;
            this.btnSuaPhieu.Text = "Sửa phiếu";
            this.btnSuaPhieu.UseVisualStyleBackColor = true;
            this.btnSuaPhieu.Click += new System.EventHandler(this.btnSuaPhieu_Click);
            // 
            // btnXoaPhieu
            // 
            this.btnXoaPhieu.Location = new System.Drawing.Point(892, 262);
            this.btnXoaPhieu.Name = "btnXoaPhieu";
            this.btnXoaPhieu.Size = new System.Drawing.Size(122, 34);
            this.btnXoaPhieu.TabIndex = 10;
            this.btnXoaPhieu.Text = "Xóa phiếu";
            this.btnXoaPhieu.UseVisualStyleBackColor = true;
            this.btnXoaPhieu.Click += new System.EventHandler(this.btnXoaPhieu_Click);
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(628, 306);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(386, 38);
            this.btnXacNhan.TabIndex = 11;
            this.btnXacNhan.Text = "Xác nhận xuất kho (Trừ tồn kho)";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.lblGhiChuCT);
            this.grpChiTiet.Controls.Add(this.btnXoaCT);
            this.grpChiTiet.Controls.Add(this.btnSuaCT);
            this.grpChiTiet.Controls.Add(this.btnThemCT);
            this.grpChiTiet.Controls.Add(this.nudSoLuongXuat);
            this.grpChiTiet.Controls.Add(this.lblSoLuongXuat);
            this.grpChiTiet.Controls.Add(this.txtTonKho);
            this.grpChiTiet.Controls.Add(this.lblTonKho);
            this.grpChiTiet.Controls.Add(this.txtDonViTinh);
            this.grpChiTiet.Controls.Add(this.lblDonViTinh);
            this.grpChiTiet.Controls.Add(this.cboNguyenVatLieu);
            this.grpChiTiet.Controls.Add(this.lblNguyenVatLieu);
            this.grpChiTiet.Controls.Add(this.dgvChiTiet);
            this.grpChiTiet.Location = new System.Drawing.Point(16, 424);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(1028, 282);
            this.grpChiTiet.TabIndex = 6;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết nguyên vật liệu trong phiếu xuất";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Location = new System.Drawing.Point(12, 26);
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(600, 244);
            this.dgvChiTiet.TabIndex = 0;
            this.dgvChiTiet.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTiet_CellClick);
            // 
            // lblNguyenVatLieu
            // 
            this.lblNguyenVatLieu.AutoSize = true;
            this.lblNguyenVatLieu.Location = new System.Drawing.Point(628, 33);
            this.lblNguyenVatLieu.Name = "lblNguyenVatLieu";
            this.lblNguyenVatLieu.Size = new System.Drawing.Size(80, 17);
            this.lblNguyenVatLieu.Text = "Nguyên VL:";
            // 
            // cboNguyenVatLieu
            // 
            this.cboNguyenVatLieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguyenVatLieu.FormattingEnabled = true;
            this.cboNguyenVatLieu.Location = new System.Drawing.Point(722, 30);
            this.cboNguyenVatLieu.Name = "cboNguyenVatLieu";
            this.cboNguyenVatLieu.Size = new System.Drawing.Size(292, 25);
            this.cboNguyenVatLieu.TabIndex = 1;
            this.cboNguyenVatLieu.SelectedIndexChanged += new System.EventHandler(this.cboNguyenVatLieu_SelectedIndexChanged);
            // 
            // lblDonViTinh
            // 
            this.lblDonViTinh.AutoSize = true;
            this.lblDonViTinh.Location = new System.Drawing.Point(628, 71);
            this.lblDonViTinh.Name = "lblDonViTinh";
            this.lblDonViTinh.Size = new System.Drawing.Size(81, 17);
            this.lblDonViTinh.Text = "Đơn vị tính:";
            // 
            // txtDonViTinh
            // 
            this.txtDonViTinh.Location = new System.Drawing.Point(722, 68);
            this.txtDonViTinh.Name = "txtDonViTinh";
            this.txtDonViTinh.ReadOnly = true;
            this.txtDonViTinh.Size = new System.Drawing.Size(100, 25);
            this.txtDonViTinh.TabIndex = 2;
            // 
            // lblTonKho
            // 
            this.lblTonKho.AutoSize = true;
            this.lblTonKho.Location = new System.Drawing.Point(834, 71);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Size = new System.Drawing.Size(60, 17);
            this.lblTonKho.Text = "Tồn kho:";
            // 
            // txtTonKho
            // 
            this.txtTonKho.Location = new System.Drawing.Point(902, 68);
            this.txtTonKho.Name = "txtTonKho";
            this.txtTonKho.ReadOnly = true;
            this.txtTonKho.Size = new System.Drawing.Size(112, 25);
            this.txtTonKho.TabIndex = 3;
            this.txtTonKho.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSoLuongXuat
            // 
            this.lblSoLuongXuat.AutoSize = true;
            this.lblSoLuongXuat.Location = new System.Drawing.Point(628, 109);
            this.lblSoLuongXuat.Name = "lblSoLuongXuat";
            this.lblSoLuongXuat.Size = new System.Drawing.Size(68, 17);
            this.lblSoLuongXuat.Text = "Số lượng:";
            // 
            // nudSoLuongXuat
            // 
            this.nudSoLuongXuat.DecimalPlaces = 2;
            this.nudSoLuongXuat.Location = new System.Drawing.Point(722, 106);
            this.nudSoLuongXuat.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            this.nudSoLuongXuat.Name = "nudSoLuongXuat";
            this.nudSoLuongXuat.Size = new System.Drawing.Size(292, 25);
            this.nudSoLuongXuat.TabIndex = 4;
            // 
            // btnThemCT
            // 
            this.btnThemCT.Location = new System.Drawing.Point(628, 152);
            this.btnThemCT.Name = "btnThemCT";
            this.btnThemCT.Size = new System.Drawing.Size(122, 36);
            this.btnThemCT.TabIndex = 5;
            this.btnThemCT.Text = "Thêm NVL";
            this.btnThemCT.UseVisualStyleBackColor = true;
            this.btnThemCT.Click += new System.EventHandler(this.btnThemCT_Click);
            // 
            // btnSuaCT
            // 
            this.btnSuaCT.Location = new System.Drawing.Point(760, 152);
            this.btnSuaCT.Name = "btnSuaCT";
            this.btnSuaCT.Size = new System.Drawing.Size(122, 36);
            this.btnSuaCT.TabIndex = 6;
            this.btnSuaCT.Text = "Sửa SL";
            this.btnSuaCT.UseVisualStyleBackColor = true;
            this.btnSuaCT.Click += new System.EventHandler(this.btnSuaCT_Click);
            // 
            // btnXoaCT
            // 
            this.btnXoaCT.Location = new System.Drawing.Point(892, 152);
            this.btnXoaCT.Name = "btnXoaCT";
            this.btnXoaCT.Size = new System.Drawing.Size(122, 36);
            this.btnXoaCT.TabIndex = 7;
            this.btnXoaCT.Text = "Xóa NVL";
            this.btnXoaCT.UseVisualStyleBackColor = true;
            this.btnXoaCT.Click += new System.EventHandler(this.btnXoaCT_Click);
            // 
            // lblGhiChuCT
            // 
            this.lblGhiChuCT.ForeColor = System.Drawing.Color.DimGray;
            this.lblGhiChuCT.Location = new System.Drawing.Point(628, 202);
            this.lblGhiChuCT.Name = "lblGhiChuCT";
            this.lblGhiChuCT.Size = new System.Drawing.Size(386, 56);
            this.lblGhiChuCT.Text = "Lưu ý: Chỉ phiếu đang \"Chờ xác nhận\" mới được sửa/xóa và chỉnh chi tiết. Phiếu \"Xuất hủy\" bắt buộc nhập lý do; số lượng xuất không được vượt quá tồn kho.";
            // 
            // frmPhieuXuatKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 720);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpPhieuXuat);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.cboLocLoaiXuat);
            this.Controls.Add(this.lblLocLoaiXuat);
            this.Controls.Add(this.cboLocTrangThai);
            this.Controls.Add(this.lblLocTrangThai);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.lblTimKiem);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "frmPhieuXuatKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý phiếu xuất kho";
            this.Load += new System.EventHandler(this.frmPhieuXuatKho_Load);
            this.grpPhieuXuat.ResumeLayout(false);
            this.grpPhieuXuat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuXuat)).EndInit();
            this.grpChiTiet.ResumeLayout(false);
            this.grpChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongXuat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Label lblLocLoaiXuat;
        private System.Windows.Forms.ComboBox cboLocLoaiXuat;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpPhieuXuat;
        private System.Windows.Forms.DataGridView dgvPhieuXuat;
        private System.Windows.Forms.Label lblMaPhieuXuat;
        private System.Windows.Forms.TextBox txtMaPhieuXuat;
        private System.Windows.Forms.Button btnTaoMa;
        private System.Windows.Forms.Label lblNgayLap;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblLoaiXuat;
        private System.Windows.Forms.ComboBox cboLoaiXuat;
        private System.Windows.Forms.Label lblLyDo;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.TextBox txtTrangThai;
        private System.Windows.Forms.Button btnThemPhieu;
        private System.Windows.Forms.Button btnSuaPhieu;
        private System.Windows.Forms.Button btnXoaPhieu;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Label lblNguyenVatLieu;
        private System.Windows.Forms.ComboBox cboNguyenVatLieu;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.TextBox txtDonViTinh;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.TextBox txtTonKho;
        private System.Windows.Forms.Label lblSoLuongXuat;
        private System.Windows.Forms.NumericUpDown nudSoLuongXuat;
        private System.Windows.Forms.Button btnThemCT;
        private System.Windows.Forms.Button btnSuaCT;
        private System.Windows.Forms.Button btnXoaCT;
        private System.Windows.Forms.Label lblGhiChuCT;
    }
}