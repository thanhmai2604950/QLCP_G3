namespace QLCP.GUI
{
    partial class frmMain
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
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.pnlDanhSachMenu = new System.Windows.Forms.Panel();
            this.pnlNguoiDung = new System.Windows.Forms.Panel();
            this.pnlAvatar = new System.Windows.Forms.Panel();
            this.pnlKeNguoiDung = new System.Windows.Forms.Panel();
            this.pnlDangXuat = new System.Windows.Forms.Panel();
            this.pnlKeDangXuat = new System.Windows.Forms.Panel();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lblTenNguoiDung = new System.Windows.Forms.Label();
            this.btnSoDoBan = new System.Windows.Forms.Button();
            this.btnDatMon = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnPhaChe = new System.Windows.Forms.Button();
            this.btnGiaoMon = new System.Windows.Forms.Button();
            this.btnHoaDon = new System.Windows.Forms.Button();
            this.btnHoiVien = new System.Windows.Forms.Button();
            this.btnTonKho = new System.Windows.Forms.Button();
            this.btnThucDon = new System.Windows.Forms.Button();
            this.btnNhanVien = new System.Windows.Forms.Button();
            this.btnTaiKhoan = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.pnlMenu.SuspendLayout();
            this.pnlDanhSachMenu.SuspendLayout();
            this.pnlNguoiDung.SuspendLayout();
            this.pnlDangXuat.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlNguoiDung
            // 
            this.pnlNguoiDung.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlNguoiDung.Controls.Add(this.pnlAvatar);
            this.pnlNguoiDung.Controls.Add(this.lblVaiTro);
            this.pnlNguoiDung.Controls.Add(this.lblTenNguoiDung);
            this.pnlNguoiDung.Controls.Add(this.pnlKeNguoiDung);
            this.pnlNguoiDung.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNguoiDung.Location = new System.Drawing.Point(0, 0);
            this.pnlNguoiDung.Name = "pnlNguoiDung";
            this.pnlNguoiDung.Size = new System.Drawing.Size(220, 162);
            this.pnlNguoiDung.TabIndex = 0;
            // 
            // pnlAvatar
            // 
            this.pnlAvatar.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlAvatar.Location = new System.Drawing.Point(71, 16);
            this.pnlAvatar.Name = "pnlAvatar";
            this.pnlAvatar.Size = new System.Drawing.Size(78, 78);
            this.pnlAvatar.TabIndex = 0;
            this.pnlAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAvatar_Paint);
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.AutoEllipsis = true;
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(228, 214, 202);
            this.lblVaiTro.Location = new System.Drawing.Point(8, 102);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(204, 20);
            this.lblVaiTro.TabIndex = 1;
            this.lblVaiTro.Text = "Chế độ Test";
            this.lblVaiTro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTenNguoiDung
            // 
            this.lblTenNguoiDung.AutoEllipsis = true;
            this.lblTenNguoiDung.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTenNguoiDung.ForeColor = System.Drawing.Color.White;
            this.lblTenNguoiDung.Location = new System.Drawing.Point(8, 122);
            this.lblTenNguoiDung.Name = "lblTenNguoiDung";
            this.lblTenNguoiDung.Size = new System.Drawing.Size(204, 26);
            this.lblTenNguoiDung.TabIndex = 2;
            this.lblTenNguoiDung.Text = "Toàn quyền";
            this.lblTenNguoiDung.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKeNguoiDung
            // 
            this.pnlKeNguoiDung.BackColor = System.Drawing.Color.FromArgb(56, 36, 24);
            this.pnlKeNguoiDung.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlKeNguoiDung.Location = new System.Drawing.Point(0, 161);
            this.pnlKeNguoiDung.Name = "pnlKeNguoiDung";
            this.pnlKeNguoiDung.Size = new System.Drawing.Size(220, 1);
            this.pnlKeNguoiDung.TabIndex = 3;
            // 
            // pnlDangXuat
            // 
            this.pnlDangXuat.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlDangXuat.Controls.Add(this.btnDangXuat);
            this.pnlDangXuat.Controls.Add(this.pnlKeDangXuat);
            this.pnlDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDangXuat.Location = new System.Drawing.Point(0, 648);
            this.pnlDangXuat.Name = "pnlDangXuat";
            this.pnlDangXuat.Size = new System.Drawing.Size(220, 52);
            this.pnlDangXuat.TabIndex = 2;
            // 
            // pnlKeDangXuat
            // 
            this.pnlKeDangXuat.BackColor = System.Drawing.Color.FromArgb(56, 36, 24);
            this.pnlKeDangXuat.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKeDangXuat.Location = new System.Drawing.Point(0, 0);
            this.pnlKeDangXuat.Name = "pnlKeDangXuat";
            this.pnlKeDangXuat.Size = new System.Drawing.Size(220, 1);
            this.pnlKeDangXuat.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnDangXuat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.Location = new System.Drawing.Point(0, 1);
            this.btnDangXuat.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnDangXuat.Size = new System.Drawing.Size(220, 51);
            this.btnDangXuat.TabIndex = 1;
            this.btnDangXuat.Text = "  Đăng xuất";
            this.btnDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnSoDoBan
            // 
            this.btnSoDoBan.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnSoDoBan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSoDoBan.FlatAppearance.BorderSize = 0;
            this.btnSoDoBan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnSoDoBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSoDoBan.ForeColor = System.Drawing.Color.White;
            this.btnSoDoBan.Name = "btnSoDoBan";
            this.btnSoDoBan.UseVisualStyleBackColor = false;
            this.btnSoDoBan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnSoDoBan.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSoDoBan.Location = new System.Drawing.Point(0, 0);
            this.btnSoDoBan.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnSoDoBan.Size = new System.Drawing.Size(220, 76);
            this.btnSoDoBan.TabIndex = 0;
            this.btnSoDoBan.Text = "Sơ đồ bàn";
            this.btnSoDoBan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSoDoBan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnSoDoBan.Click += new System.EventHandler(this.btnSoDoBan_Click);
            // 
            // btnDatMon
            // 
            this.btnDatMon.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnDatMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDatMon.FlatAppearance.BorderSize = 0;
            this.btnDatMon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnDatMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatMon.ForeColor = System.Drawing.Color.White;
            this.btnDatMon.Name = "btnDatMon";
            this.btnDatMon.UseVisualStyleBackColor = false;
            this.btnDatMon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnDatMon.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDatMon.Location = new System.Drawing.Point(0, 76);
            this.btnDatMon.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnDatMon.Size = new System.Drawing.Size(220, 76);
            this.btnDatMon.TabIndex = 1;
            this.btnDatMon.Text = "Đặt món";
            this.btnDatMon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDatMon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnDatMon.Click += new System.EventHandler(this.btnDatMon_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnThanhToan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThanhToan.FlatAppearance.BorderSize = 0;
            this.btnThanhToan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnThanhToan.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnThanhToan.Location = new System.Drawing.Point(0, 152);
            this.btnThanhToan.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnThanhToan.Size = new System.Drawing.Size(220, 76);
            this.btnThanhToan.TabIndex = 2;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnThanhToan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // btnPhaChe
            // 
            this.btnPhaChe.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnPhaChe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPhaChe.FlatAppearance.BorderSize = 0;
            this.btnPhaChe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnPhaChe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhaChe.ForeColor = System.Drawing.Color.White;
            this.btnPhaChe.Name = "btnPhaChe";
            this.btnPhaChe.UseVisualStyleBackColor = false;
            this.btnPhaChe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnPhaChe.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPhaChe.Location = new System.Drawing.Point(0, 228);
            this.btnPhaChe.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnPhaChe.Size = new System.Drawing.Size(220, 76);
            this.btnPhaChe.TabIndex = 3;
            this.btnPhaChe.Text = "Pha chế";
            this.btnPhaChe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPhaChe.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnPhaChe.Click += new System.EventHandler(this.btnPhaChe_Click);
            // 
            // btnGiaoMon
            // 
            this.btnGiaoMon.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnGiaoMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiaoMon.FlatAppearance.BorderSize = 0;
            this.btnGiaoMon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnGiaoMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiaoMon.ForeColor = System.Drawing.Color.White;
            this.btnGiaoMon.Name = "btnGiaoMon";
            this.btnGiaoMon.UseVisualStyleBackColor = false;
            this.btnGiaoMon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnGiaoMon.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGiaoMon.Location = new System.Drawing.Point(0, 304);
            this.btnGiaoMon.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnGiaoMon.Size = new System.Drawing.Size(220, 76);
            this.btnGiaoMon.TabIndex = 4;
            this.btnGiaoMon.Text = "Giao món";
            this.btnGiaoMon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGiaoMon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnGiaoMon.Click += new System.EventHandler(this.btnGiaoMon_Click);
            // 
            // btnHoaDon
            // 
            this.btnHoaDon.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHoaDon.FlatAppearance.BorderSize = 0;
            this.btnHoaDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnHoaDon.Name = "btnHoaDon";
            this.btnHoaDon.UseVisualStyleBackColor = false;
            this.btnHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnHoaDon.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHoaDon.Location = new System.Drawing.Point(0, 380);
            this.btnHoaDon.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnHoaDon.Size = new System.Drawing.Size(220, 76);
            this.btnHoaDon.TabIndex = 5;
            this.btnHoaDon.Text = "Hóa đơn";
            this.btnHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHoaDon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnHoaDon.Click += new System.EventHandler(this.btnHoaDon_Click);
            // 
            // btnHoiVien
            // 
            this.btnHoiVien.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnHoiVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHoiVien.FlatAppearance.BorderSize = 0;
            this.btnHoiVien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnHoiVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoiVien.ForeColor = System.Drawing.Color.White;
            this.btnHoiVien.Name = "btnHoiVien";
            this.btnHoiVien.UseVisualStyleBackColor = false;
            this.btnHoiVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnHoiVien.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHoiVien.Location = new System.Drawing.Point(0, 456);
            this.btnHoiVien.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnHoiVien.Size = new System.Drawing.Size(220, 76);
            this.btnHoiVien.TabIndex = 6;
            this.btnHoiVien.Text = "Hội viên";
            this.btnHoiVien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnHoiVien.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnHoiVien.Click += new System.EventHandler(this.btnHoiVien_Click);
            // 
            // btnTonKho
            // 
            this.btnTonKho.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnTonKho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTonKho.FlatAppearance.BorderSize = 0;
            this.btnTonKho.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnTonKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTonKho.ForeColor = System.Drawing.Color.White;
            this.btnTonKho.Name = "btnTonKho";
            this.btnTonKho.UseVisualStyleBackColor = false;
            this.btnTonKho.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnTonKho.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTonKho.Location = new System.Drawing.Point(0, 532);
            this.btnTonKho.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnTonKho.Size = new System.Drawing.Size(220, 76);
            this.btnTonKho.TabIndex = 7;
            this.btnTonKho.Text = "Tồn kho";
            this.btnTonKho.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTonKho.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnTonKho.Click += new System.EventHandler(this.btnTonKho_Click);
            // 
            // btnThucDon
            // 
            this.btnThucDon.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnThucDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThucDon.FlatAppearance.BorderSize = 0;
            this.btnThucDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnThucDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThucDon.ForeColor = System.Drawing.Color.White;
            this.btnThucDon.Name = "btnThucDon";
            this.btnThucDon.UseVisualStyleBackColor = false;
            this.btnThucDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnThucDon.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnThucDon.Location = new System.Drawing.Point(0, 608);
            this.btnThucDon.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnThucDon.Size = new System.Drawing.Size(220, 76);
            this.btnThucDon.TabIndex = 8;
            this.btnThucDon.Text = "Thực đơn";
            this.btnThucDon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnThucDon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnThucDon.Click += new System.EventHandler(this.btnThucDon_Click);
            // 
            // btnNhanVien
            // 
            this.btnNhanVien.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhanVien.FlatAppearance.BorderSize = 0;
            this.btnNhanVien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhanVien.ForeColor = System.Drawing.Color.White;
            this.btnNhanVien.Name = "btnNhanVien";
            this.btnNhanVien.UseVisualStyleBackColor = false;
            this.btnNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnNhanVien.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNhanVien.Location = new System.Drawing.Point(0, 684);
            this.btnNhanVien.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnNhanVien.Size = new System.Drawing.Size(220, 76);
            this.btnNhanVien.TabIndex = 9;
            this.btnNhanVien.Text = "Nhân viên";
            this.btnNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNhanVien.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);
            // 
            // btnTaiKhoan
            // 
            this.btnTaiKhoan.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaiKhoan.FlatAppearance.BorderSize = 0;
            this.btnTaiKhoan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.btnTaiKhoan.Name = "btnTaiKhoan";
            this.btnTaiKhoan.UseVisualStyleBackColor = false;
            this.btnTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnTaiKhoan.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTaiKhoan.Location = new System.Drawing.Point(0, 760);
            this.btnTaiKhoan.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnTaiKhoan.Size = new System.Drawing.Size(220, 76);
            this.btnTaiKhoan.TabIndex = 10;
            this.btnTaiKhoan.Text = "Tài khoản";
            this.btnTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTaiKhoan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnTaiKhoan.Click += new System.EventHandler(this.btnTaiKhoan_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnThongKe.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnThongKe.Location = new System.Drawing.Point(0, 836);
            this.btnThongKe.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            this.btnThongKe.Size = new System.Drawing.Size(220, 76);
            this.btnThongKe.TabIndex = 11;
            this.btnThongKe.Text = "Báo cáo";
            this.btnThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnThongKe.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // pnlDanhSachMenu
            // 
            this.pnlDanhSachMenu.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlDanhSachMenu.Controls.Add(this.btnSoDoBan);
            this.pnlDanhSachMenu.Controls.Add(this.btnDatMon);
            this.pnlDanhSachMenu.Controls.Add(this.btnThanhToan);
            this.pnlDanhSachMenu.Controls.Add(this.btnPhaChe);
            this.pnlDanhSachMenu.Controls.Add(this.btnGiaoMon);
            this.pnlDanhSachMenu.Controls.Add(this.btnHoaDon);
            this.pnlDanhSachMenu.Controls.Add(this.btnHoiVien);
            this.pnlDanhSachMenu.Controls.Add(this.btnTonKho);
            this.pnlDanhSachMenu.Controls.Add(this.btnThucDon);
            this.pnlDanhSachMenu.Controls.Add(this.btnNhanVien);
            this.pnlDanhSachMenu.Controls.Add(this.btnTaiKhoan);
            this.pnlDanhSachMenu.Controls.Add(this.btnThongKe);
            this.pnlDanhSachMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSachMenu.Location = new System.Drawing.Point(0, 162);
            this.pnlDanhSachMenu.Name = "pnlDanhSachMenu";
            this.pnlDanhSachMenu.Size = new System.Drawing.Size(220, 486);
            this.pnlDanhSachMenu.TabIndex = 1;
            this.pnlDanhSachMenu.Resize += new System.EventHandler(this.pnlDanhSachMenu_Resize);
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlMenu.Controls.Add(this.pnlDanhSachMenu);
            this.pnlMenu.Controls.Add(this.pnlDangXuat);
            this.pnlMenu.Controls.Add(this.pnlNguoiDung);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(220, 700);
            this.pnlMenu.TabIndex = 0;
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(220, 0);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(1020, 700);
            this.pnlNoiDung.TabIndex = 1;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 700);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(1160, 660);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coffee Management System";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlDanhSachMenu.ResumeLayout(false);
            this.pnlNguoiDung.ResumeLayout(false);
            this.pnlDangXuat.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlDanhSachMenu;
        private System.Windows.Forms.Panel pnlNguoiDung;
        private System.Windows.Forms.Panel pnlAvatar;
        private System.Windows.Forms.Panel pnlKeNguoiDung;
        private System.Windows.Forms.Panel pnlDangXuat;
        private System.Windows.Forms.Panel pnlKeDangXuat;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Label lblTenNguoiDung;
        private System.Windows.Forms.Button btnSoDoBan;
        private System.Windows.Forms.Button btnDatMon;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnPhaChe;
        private System.Windows.Forms.Button btnGiaoMon;
        private System.Windows.Forms.Button btnHoaDon;
        private System.Windows.Forms.Button btnHoiVien;
        private System.Windows.Forms.Button btnTonKho;
        private System.Windows.Forms.Button btnThucDon;
        private System.Windows.Forms.Button btnNhanVien;
        private System.Windows.Forms.Button btnTaiKhoan;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnDangXuat;
    }
}