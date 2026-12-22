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

            // 15 nút chức năng
            this.btnSoDoBan = new System.Windows.Forms.Button();
            this.btnDatMon = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnHoaDon = new System.Windows.Forms.Button();
            this.btnPhaChe = new System.Windows.Forms.Button();
            this.btnGiaoMon = new System.Windows.Forms.Button();
            this.btnHoiVien = new System.Windows.Forms.Button();

            this.btnNguyenVatLieu = new System.Windows.Forms.Button();
            this.btnNhapKho = new System.Windows.Forms.Button();
            this.btnXuatKho = new System.Windows.Forms.Button();

            this.btnLoaiSanPham = new System.Windows.Forms.Button();
            this.btnSanPham = new System.Windows.Forms.Button();
            this.btnNhanVien = new System.Windows.Forms.Button();
            this.btnTaiKhoan = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();

            // Khu vực tài khoản ở TRÊN CÙNG
            this.pnlNguoiDung = new System.Windows.Forms.Panel();
            this.pnlAvatar = new System.Windows.Forms.Panel();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lblTenNguoiDung = new System.Windows.Forms.Label();
            this.pnlKeNguoiDung = new System.Windows.Forms.Panel();

            // Khu vực đăng xuất ở DƯỚI CÙNG
            this.pnlDangXuat = new System.Windows.Forms.Panel();
            this.pnlKeDangXuat = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();

            this.pnlNoiDung = new System.Windows.Forms.Panel();

            this.pnlMenu.SuspendLayout();
            this.pnlDanhSachMenu.SuspendLayout();
            this.pnlNguoiDung.SuspendLayout();
            this.pnlDangXuat.SuspendLayout();
            this.SuspendLayout();

            // pnlNguoiDung (Đặt ở TRÊN CÙNG, bấm vào để mở frmThongTinCaNhan)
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

            // pnlAvatar (Vẽ hình tròn kem + icon người bằng GDI+)
            this.pnlAvatar.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlAvatar.Location = new System.Drawing.Point(71, 16);
            this.pnlAvatar.Name = "pnlAvatar";
            this.pnlAvatar.Size = new System.Drawing.Size(78, 78);
            this.pnlAvatar.TabIndex = 0;
            this.pnlAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAvatar_Paint);

            // lblVaiTro (Nằm ngay dưới avatar, chữ mảnh be nhạt)
            this.lblVaiTro.AutoEllipsis = true;
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(228, 214, 202);
            this.lblVaiTro.Location = new System.Drawing.Point(8, 102);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(204, 20);
            this.lblVaiTro.TabIndex = 1;
            this.lblVaiTro.Text = "Chế độ Test";
            this.lblVaiTro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblTenNguoiDung 
            this.lblTenNguoiDung.AutoEllipsis = true;
            this.lblTenNguoiDung.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTenNguoiDung.ForeColor = System.Drawing.Color.White;
            this.lblTenNguoiDung.Location = new System.Drawing.Point(8, 122);
            this.lblTenNguoiDung.Name = "lblTenNguoiDung";
            this.lblTenNguoiDung.Size = new System.Drawing.Size(204, 26);
            this.lblTenNguoiDung.TabIndex = 2;
            this.lblTenNguoiDung.Text = "Toàn quyền";
            this.lblTenNguoiDung.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlKeNguoiDung 
            this.pnlKeNguoiDung.BackColor = System.Drawing.Color.FromArgb(56, 36, 24);
            this.pnlKeNguoiDung.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlKeNguoiDung.Location = new System.Drawing.Point(0, 161);
            this.pnlKeNguoiDung.Name = "pnlKeNguoiDung";
            this.pnlKeNguoiDung.Size = new System.Drawing.Size(220, 1);
            this.pnlKeNguoiDung.TabIndex = 3;

            // pnlDangXuat 
            this.pnlDangXuat.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlDangXuat.Controls.Add(this.btnDangXuat);
            this.pnlDangXuat.Controls.Add(this.pnlKeDangXuat);
            this.pnlDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDangXuat.Location = new System.Drawing.Point(0, 648);
            this.pnlDangXuat.Name = "pnlDangXuat";
            this.pnlDangXuat.Size = new System.Drawing.Size(220, 52);
            this.pnlDangXuat.TabIndex = 2;

            this.pnlKeDangXuat.BackColor = System.Drawing.Color.FromArgb(56, 36, 24);
            this.pnlKeDangXuat.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKeDangXuat.Location = new System.Drawing.Point(0, 0);
            this.pnlKeDangXuat.Name = "pnlKeDangXuat";
            this.pnlKeDangXuat.Size = new System.Drawing.Size(220, 1);
            this.pnlKeDangXuat.TabIndex = 0;

            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.Location = new System.Drawing.Point(0, 1);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnDangXuat.Size = new System.Drawing.Size(220, 51);
            this.btnDangXuat.TabIndex = 1;
            this.btnDangXuat.Text = "  Đăng xuất";
            this.btnDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);

            // 15 NÚT MENU 
            TaoKieuNutMenu(this.btnSoDoBan, "btnSoDoBan", "Sơ đồ bàn", 0);
            this.btnSoDoBan.Click += new System.EventHandler(this.btnSoDoBan_Click);

            TaoKieuNutMenu(this.btnDatMon, "btnDatMon", "Đặt món", 1);
            this.btnDatMon.Click += new System.EventHandler(this.btnDatMon_Click);

            TaoKieuNutMenu(this.btnThanhToan, "btnThanhToan", "Thanh toán", 2);
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);

            TaoKieuNutMenu(this.btnGiaoMon, "btnGiaoMon", "Giao món", 3);
            this.btnGiaoMon.Click += new System.EventHandler(this.btnGiaoMon_Click);

            TaoKieuNutMenu(this.btnPhaChe, "btnPhaChe", "Pha chế", 4);
            this.btnPhaChe.Click += new System.EventHandler(this.btnPhaChe_Click);

            TaoKieuNutMenu(this.btnHoaDon, "btnHoaDon", "Hóa đơn", 5);
            this.btnHoaDon.Click += new System.EventHandler(this.btnHoaDon_Click);

            TaoKieuNutMenu(this.btnHoiVien, "btnHoiVien", "Hội viên", 6);
            this.btnHoiVien.Click += new System.EventHandler(this.btnHoiVien_Click);

            TaoKieuNutMenu(this.btnNguyenVatLieu, "btnNguyenVatLieu", "Nguyên vật liệu", 7);
            this.btnNguyenVatLieu.Click += new System.EventHandler(this.btnNguyenVatLieu_Click);

            TaoKieuNutMenu(this.btnNhapKho, "btnNhapKho", "Nhập kho", 8);
            this.btnNhapKho.Click += new System.EventHandler(this.btnNhapKho_Click);

            TaoKieuNutMenu(this.btnXuatKho, "btnXuatKho", "Xuất kho", 9);
            this.btnXuatKho.Click += new System.EventHandler(this.btnXuatKho_Click);

            TaoKieuNutMenu(this.btnLoaiSanPham, "btnLoaiSanPham", "Loại sản phẩm", 10);
            this.btnLoaiSanPham.Click += new System.EventHandler(this.btnLoaiSanPham_Click);

            TaoKieuNutMenu(this.btnSanPham, "btnSanPham", "Sản phẩm", 11);
            this.btnSanPham.Click += new System.EventHandler(this.btnSanPham_Click);

            TaoKieuNutMenu(this.btnNhanVien, "btnNhanVien", "Nhân viên", 12);
            this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);

            TaoKieuNutMenu(this.btnTaiKhoan, "btnTaiKhoan", "Tài khoản", 13);
            this.btnTaiKhoan.Click += new System.EventHandler(this.btnTaiKhoan_Click);

            TaoKieuNutMenu(this.btnThongKe, "btnThongKe", "Thống kê", 14);
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);

            // pnlDanhSachMenu
            this.pnlDanhSachMenu.AutoScroll = true;
            this.pnlDanhSachMenu.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlDanhSachMenu.Controls.Add(this.btnSoDoBan);
            this.pnlDanhSachMenu.Controls.Add(this.btnDatMon);
            this.pnlDanhSachMenu.Controls.Add(this.btnThanhToan);
            this.pnlDanhSachMenu.Controls.Add(this.btnGiaoMon);
            this.pnlDanhSachMenu.Controls.Add(this.btnPhaChe);
            this.pnlDanhSachMenu.Controls.Add(this.btnHoaDon);
            this.pnlDanhSachMenu.Controls.Add(this.btnHoiVien);
            this.pnlDanhSachMenu.Controls.Add(this.btnNguyenVatLieu);
            this.pnlDanhSachMenu.Controls.Add(this.btnNhapKho);
            this.pnlDanhSachMenu.Controls.Add(this.btnXuatKho);
            this.pnlDanhSachMenu.Controls.Add(this.btnLoaiSanPham);
            this.pnlDanhSachMenu.Controls.Add(this.btnSanPham);
            this.pnlDanhSachMenu.Controls.Add(this.btnNhanVien);
            this.pnlDanhSachMenu.Controls.Add(this.btnTaiKhoan);
            this.pnlDanhSachMenu.Controls.Add(this.btnThongKe);
            this.pnlDanhSachMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSachMenu.Location = new System.Drawing.Point(0, 162);
            this.pnlDanhSachMenu.Name = "pnlDanhSachMenu";
            this.pnlDanhSachMenu.Size = new System.Drawing.Size(220, 486);
            this.pnlDanhSachMenu.TabIndex = 1;
            this.pnlDanhSachMenu.Resize += new System.EventHandler(this.pnlDanhSachMenu_Resize);

            // pnlMenu 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.pnlMenu.Controls.Add(this.pnlDanhSachMenu);
            this.pnlMenu.Controls.Add(this.pnlDangXuat);
            this.pnlMenu.Controls.Add(this.pnlNguoiDung);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(220, 700);
            this.pnlMenu.TabIndex = 0;

            // pnlNoiDung
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(220, 0);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(1020, 700);
            this.pnlNoiDung.TabIndex = 1;


            // frmMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 700);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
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

        private void TaoKieuNutMenu(System.Windows.Forms.Button btn, string name, string text, int tabIndex)
        {
            btn.BackColor = System.Drawing.Color.FromArgb(74, 49, 33);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(96, 65, 44);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            btn.ForeColor = System.Drawing.Color.White;
            btn.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btn.Location = new System.Drawing.Point(0, tabIndex * 76);
            btn.Name = name;
            btn.Padding = new System.Windows.Forms.Padding(0, 8, 0, 6);
            btn.Size = new System.Drawing.Size(220, 76);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            btn.UseVisualStyleBackColor = false;
        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlNguoiDung;
        private System.Windows.Forms.Panel pnlAvatar;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Label lblTenNguoiDung;
        private System.Windows.Forms.Panel pnlKeNguoiDung;
        private System.Windows.Forms.Panel pnlDanhSachMenu;
        private System.Windows.Forms.Panel pnlDangXuat;
        private System.Windows.Forms.Panel pnlKeDangXuat;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel pnlNoiDung;

        private System.Windows.Forms.Button btnSoDoBan;
        private System.Windows.Forms.Button btnDatMon;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnHoaDon;
        private System.Windows.Forms.Button btnPhaChe;
        private System.Windows.Forms.Button btnGiaoMon;
        private System.Windows.Forms.Button btnHoiVien;

        private System.Windows.Forms.Button btnNguyenVatLieu;
        private System.Windows.Forms.Button btnNhapKho;
        private System.Windows.Forms.Button btnXuatKho;

        private System.Windows.Forms.Button btnLoaiSanPham;
        private System.Windows.Forms.Button btnSanPham;
        private System.Windows.Forms.Button btnNhanVien;
        private System.Windows.Forms.Button btnTaiKhoan;
        private System.Windows.Forms.Button btnThongKe;
    }
}