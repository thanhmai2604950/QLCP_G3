namespace QLCP.GUI
{
    partial class frmThongTinCaNhan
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
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.pnlDuongKeHeader = new System.Windows.Forms.Panel();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlTheHoSo = new System.Windows.Forms.Panel();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnChinhSua = new System.Windows.Forms.Button();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtViTriCongViec = new System.Windows.Forms.TextBox();
            this.lblViTriCongViec = new System.Windows.Forms.Label();
            this.txtMaNhanVien = new System.Windows.Forms.TextBox();
            this.lblMaNhanVien = new System.Windows.Forms.Label();
            this.pnlKeHoSo = new System.Windows.Forms.Panel();
            this.lblTieuDeHoSo = new System.Windows.Forms.Label();
            this.pnlTheTaiKhoan = new System.Windows.Forms.Panel();
            this.pnlLuuY = new System.Windows.Forms.Panel();
            this.lblLuuY = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblTitleTrangThai = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.lblTitleTenDN = new System.Windows.Forms.Label();
            this.lblMaTaiKhoan = new System.Windows.Forms.Label();
            this.lblTitleMaTK = new System.Windows.Forms.Label();
            this.pnlKeCard = new System.Windows.Forms.Panel();
            this.lblVaiTroCard = new System.Windows.Forms.Label();
            this.lblHoTenCard = new System.Windows.Forms.Label();
            this.lblAvatar = new System.Windows.Forms.Label();
            this.pnlTopCam = new System.Windows.Forms.Panel();

            this.pnlTieuDe.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.pnlTheHoSo.SuspendLayout();
            this.pnlTheTaiKhoan.SuspendLayout();
            this.pnlLuuY.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlTieuDe (Dải tiêu đề kem cam #FDEBDD, chiều cao 62px đồng bộ frmTaiKhoan)
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Controls.Add(this.pnlDuongKeHeader);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(920, 62);
            this.pnlTieuDe.TabIndex = 0;

            // 
            // pnlDuongKeHeader (Đường nhấn cam #E8692F)
            // 
            this.pnlDuongKeHeader.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.pnlDuongKeHeader.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuongKeHeader.Location = new System.Drawing.Point(0, 59);
            this.pnlDuongKeHeader.Name = "pnlDuongKeHeader";
            this.pnlDuongKeHeader.Size = new System.Drawing.Size(920, 3);
            this.pnlDuongKeHeader.TabIndex = 0;

            // 
            // lblTieuDe (Chữ to 17pt, tự căn giữa theo chiều dọc)
            // 
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Padding = new System.Windows.Forms.Padding(24, 0, 0, 0);
            this.lblTieuDe.Size = new System.Drawing.Size(920, 59);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "THÔNG TIN CÁ NHÂN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;



            // 
            // pnlNoiDung (Nền nội dung kem ấm #FFF7F0)
            // 
            this.pnlNoiDung.AutoScroll = true;
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlNoiDung.Controls.Add(this.pnlTheHoSo);
            this.pnlNoiDung.Controls.Add(this.pnlTheTaiKhoan);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(0, 70);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Size = new System.Drawing.Size(920, 530);
            this.pnlNoiDung.TabIndex = 1;

            // 
            // pnlTheTaiKhoan (Thẻ trắng nổi trên nền kem)
            // 
            this.pnlTheTaiKhoan.BackColor = System.Drawing.Color.White;
            this.pnlTheTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTheTaiKhoan.Controls.Add(this.pnlLuuY);
            this.pnlTheTaiKhoan.Controls.Add(this.lblTrangThai);
            this.pnlTheTaiKhoan.Controls.Add(this.lblTitleTrangThai);
            this.pnlTheTaiKhoan.Controls.Add(this.lblTenDangNhap);
            this.pnlTheTaiKhoan.Controls.Add(this.lblTitleTenDN);
            this.pnlTheTaiKhoan.Controls.Add(this.lblMaTaiKhoan);
            this.pnlTheTaiKhoan.Controls.Add(this.lblTitleMaTK);
            this.pnlTheTaiKhoan.Controls.Add(this.pnlKeCard);
            this.pnlTheTaiKhoan.Controls.Add(this.lblVaiTroCard);
            this.pnlTheTaiKhoan.Controls.Add(this.lblHoTenCard);
            this.pnlTheTaiKhoan.Controls.Add(this.lblAvatar);
            this.pnlTheTaiKhoan.Controls.Add(this.pnlTopCam);
            this.pnlTheTaiKhoan.Location = new System.Drawing.Point(24, 20);
            this.pnlTheTaiKhoan.Name = "pnlTheTaiKhoan";
            this.pnlTheTaiKhoan.Size = new System.Drawing.Size(280, 490);
            this.pnlTheTaiKhoan.TabIndex = 0;

            // 
            // pnlTopCam
            // 
            this.pnlTopCam.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.pnlTopCam.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopCam.Location = new System.Drawing.Point(0, 0);
            this.pnlTopCam.Name = "pnlTopCam";
            this.pnlTopCam.Size = new System.Drawing.Size(278, 6);
            this.pnlTopCam.TabIndex = 0;

            // 
            // lblAvatar
            // 
            this.lblAvatar.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblAvatar.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblAvatar.ForeColor = System.Drawing.Color.White;
            this.lblAvatar.Location = new System.Drawing.Point(99, 28);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(80, 80);
            this.lblAvatar.TabIndex = 1;
            this.lblAvatar.Text = "NV";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblHoTenCard
            // 
            this.lblHoTenCard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHoTenCard.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblHoTenCard.Location = new System.Drawing.Point(12, 120);
            this.lblHoTenCard.Name = "lblHoTenCard";
            this.lblHoTenCard.Size = new System.Drawing.Size(254, 28);
            this.lblHoTenCard.TabIndex = 2;
            this.lblHoTenCard.Text = "Tên nhân viên";
            this.lblHoTenCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblVaiTroCard
            // 
            this.lblVaiTroCard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVaiTroCard.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblVaiTroCard.Location = new System.Drawing.Point(12, 148);
            this.lblVaiTroCard.Name = "lblVaiTroCard";
            this.lblVaiTroCard.Size = new System.Drawing.Size(254, 24);
            this.lblVaiTroCard.TabIndex = 3;
            this.lblVaiTroCard.Text = "Vai trò";
            this.lblVaiTroCard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlKeCard (Đường kẻ kem nâu #E8D8C8)
            // 
            this.pnlKeCard.BackColor = System.Drawing.Color.FromArgb(232, 216, 200);
            this.pnlKeCard.Location = new System.Drawing.Point(20, 186);
            this.pnlKeCard.Name = "pnlKeCard";
            this.pnlKeCard.Size = new System.Drawing.Size(238, 1);
            this.pnlKeCard.TabIndex = 4;

            // 
            // lblTitleMaTK
            // 
            this.lblTitleMaTK.AutoSize = true;
            this.lblTitleMaTK.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTitleMaTK.ForeColor = System.Drawing.Color.FromArgb(122, 101, 88);
            this.lblTitleMaTK.Location = new System.Drawing.Point(20, 200);
            this.lblTitleMaTK.Name = "lblTitleMaTK";
            this.lblTitleMaTK.Size = new System.Drawing.Size(75, 15);
            this.lblTitleMaTK.TabIndex = 5;
            this.lblTitleMaTK.Text = "Mã tài khoản";

            // 
            // lblMaTaiKhoan
            // 
            this.lblMaTaiKhoan.AutoSize = true;
            this.lblMaTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblMaTaiKhoan.Location = new System.Drawing.Point(20, 218);
            this.lblMaTaiKhoan.Name = "lblMaTaiKhoan";
            this.lblMaTaiKhoan.Size = new System.Drawing.Size(52, 19);
            this.lblMaTaiKhoan.TabIndex = 6;
            this.lblMaTaiKhoan.Text = "TK001";

            // 
            // lblTitleTenDN
            // 
            this.lblTitleTenDN.AutoSize = true;
            this.lblTitleTenDN.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTitleTenDN.ForeColor = System.Drawing.Color.FromArgb(122, 101, 88);
            this.lblTitleTenDN.Location = new System.Drawing.Point(20, 252);
            this.lblTitleTenDN.Name = "lblTitleTenDN";
            this.lblTitleTenDN.Size = new System.Drawing.Size(87, 15);
            this.lblTitleTenDN.TabIndex = 7;
            this.lblTitleTenDN.Text = "Tên đăng nhập";

            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblTenDangNhap.Location = new System.Drawing.Point(20, 270);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(58, 19);
            this.lblTenDangNhap.TabIndex = 8;
            this.lblTenDangNhap.Text = "quanly";

            // 
            // lblTitleTrangThai
            // 
            this.lblTitleTrangThai.AutoSize = true;
            this.lblTitleTrangThai.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTitleTrangThai.ForeColor = System.Drawing.Color.FromArgb(122, 101, 88);
            this.lblTitleTrangThai.Location = new System.Drawing.Point(20, 304);
            this.lblTitleTrangThai.Name = "lblTitleTrangThai";
            this.lblTitleTrangThai.Size = new System.Drawing.Size(113, 15);
            this.lblTitleTrangThai.TabIndex = 9;
            this.lblTitleTrangThai.Text = "Trạng thái tài khoản";

            // 
            // lblTrangThai (Xanh #2E7D32 khi hoạt động)
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblTrangThai.Location = new System.Drawing.Point(20, 322);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(116, 19);
            this.lblTrangThai.TabIndex = 10;
            this.lblTrangThai.Text = "Đang hoạt động";

            // 
            // pnlLuuY (Nền kem nhấn #FFF3E8)
            // 
            this.pnlLuuY.BackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            this.pnlLuuY.Controls.Add(this.lblLuuY);
            this.pnlLuuY.Location = new System.Drawing.Point(18, 382);
            this.pnlLuuY.Name = "pnlLuuY";
            this.pnlLuuY.Size = new System.Drawing.Size(242, 86);
            this.pnlLuuY.TabIndex = 11;

            // 
            // lblLuuY (Chữ đỏ nâu #8B2E1F)
            // 
            this.lblLuuY.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLuuY.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblLuuY.ForeColor = System.Drawing.Color.FromArgb(139, 46, 31);
            this.lblLuuY.Location = new System.Drawing.Point(0, 0);
            this.lblLuuY.Name = "lblLuuY";
            this.lblLuuY.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.lblLuuY.Size = new System.Drawing.Size(242, 86);
            this.lblLuuY.TabIndex = 0;
            this.lblLuuY.Text = "Lưu ý: Để đổi mật khẩu hoặc thay đổi vị trí công việc / vai trò, vui lòng liên hệ Quản lý.";
            this.lblLuuY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlTheHoSo (Thẻ trắng nổi trên nền kem)
            // 
            this.pnlTheHoSo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTheHoSo.BackColor = System.Drawing.Color.White;
            this.pnlTheHoSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTheHoSo.Controls.Add(this.btnHuy);
            this.pnlTheHoSo.Controls.Add(this.btnLuu);
            this.pnlTheHoSo.Controls.Add(this.btnChinhSua);
            this.pnlTheHoSo.Controls.Add(this.txtDiaChi);
            this.pnlTheHoSo.Controls.Add(this.lblDiaChi);
            this.pnlTheHoSo.Controls.Add(this.txtSoDienThoai);
            this.pnlTheHoSo.Controls.Add(this.lblSoDienThoai);
            this.pnlTheHoSo.Controls.Add(this.cboGioiTinh);
            this.pnlTheHoSo.Controls.Add(this.lblGioiTinh);
            this.pnlTheHoSo.Controls.Add(this.dtpNgaySinh);
            this.pnlTheHoSo.Controls.Add(this.lblNgaySinh);
            this.pnlTheHoSo.Controls.Add(this.txtHoTen);
            this.pnlTheHoSo.Controls.Add(this.lblHoTen);
            this.pnlTheHoSo.Controls.Add(this.txtViTriCongViec);
            this.pnlTheHoSo.Controls.Add(this.lblViTriCongViec);
            this.pnlTheHoSo.Controls.Add(this.txtMaNhanVien);
            this.pnlTheHoSo.Controls.Add(this.lblMaNhanVien);
            this.pnlTheHoSo.Controls.Add(this.pnlKeHoSo);
            this.pnlTheHoSo.Controls.Add(this.lblTieuDeHoSo);
            this.pnlTheHoSo.Location = new System.Drawing.Point(324, 20);
            this.pnlTheHoSo.Name = "pnlTheHoSo";
            this.pnlTheHoSo.Size = new System.Drawing.Size(572, 490);
            this.pnlTheHoSo.TabIndex = 1;

            // 
            // lblTieuDeHoSo (Nâu cà phê đậm #3B2418)
            // 
            this.lblTieuDeHoSo.AutoSize = true;
            this.lblTieuDeHoSo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeHoSo.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            this.lblTieuDeHoSo.Location = new System.Drawing.Point(28, 20);
            this.lblTieuDeHoSo.Name = "lblTieuDeHoSo";
            this.lblTieuDeHoSo.Size = new System.Drawing.Size(166, 21);
            this.lblTieuDeHoSo.TabIndex = 0;
            this.lblTieuDeHoSo.Text = "HỒ SƠ NHÂN VIÊN";

            // 
            // pnlKeHoSo (Đường kẻ kem nâu #E8D8C8)
            // 
            this.pnlKeHoSo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlKeHoSo.BackColor = System.Drawing.Color.FromArgb(232, 216, 200);
            this.pnlKeHoSo.Location = new System.Drawing.Point(28, 52);
            this.pnlKeHoSo.Name = "pnlKeHoSo";
            this.pnlKeHoSo.Size = new System.Drawing.Size(516, 1);
            this.pnlKeHoSo.TabIndex = 1;

            // 
            // lblMaNhanVien
            // 
            this.lblMaNhanVien.AutoSize = true;
            this.lblMaNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMaNhanVien.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblMaNhanVien.Location = new System.Drawing.Point(28, 68);
            this.lblMaNhanVien.Name = "lblMaNhanVien";
            this.lblMaNhanVien.Size = new System.Drawing.Size(96, 17);
            this.lblMaNhanVien.TabIndex = 2;
            this.lblMaNhanVien.Text = "Mã nhân viên";

            // 
            // txtMaNhanVien (Ô chỉ đọc #F0F0F0)
            // 
            this.txtMaNhanVien.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.txtMaNhanVien.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMaNhanVien.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtMaNhanVien.Location = new System.Drawing.Point(28, 90);
            this.txtMaNhanVien.Name = "txtMaNhanVien";
            this.txtMaNhanVien.ReadOnly = true;
            this.txtMaNhanVien.Size = new System.Drawing.Size(242, 26);
            this.txtMaNhanVien.TabIndex = 3;
            this.txtMaNhanVien.TabStop = false;

            // 
            // lblViTriCongViec
            // 
            this.lblViTriCongViec.AutoSize = true;
            this.lblViTriCongViec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblViTriCongViec.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblViTriCongViec.Location = new System.Drawing.Point(302, 68);
            this.lblViTriCongViec.Name = "lblViTriCongViec";
            this.lblViTriCongViec.Size = new System.Drawing.Size(106, 17);
            this.lblViTriCongViec.TabIndex = 4;
            this.lblViTriCongViec.Text = "Vị trí công việc";

            // 
            // txtViTriCongViec (Ô chỉ đọc #F0F0F0)
            // 
            this.txtViTriCongViec.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtViTriCongViec.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.txtViTriCongViec.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtViTriCongViec.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtViTriCongViec.Location = new System.Drawing.Point(302, 90);
            this.txtViTriCongViec.Name = "txtViTriCongViec";
            this.txtViTriCongViec.ReadOnly = true;
            this.txtViTriCongViec.Size = new System.Drawing.Size(242, 26);
            this.txtViTriCongViec.TabIndex = 5;
            this.txtViTriCongViec.TabStop = false;

            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblHoTen.Location = new System.Drawing.Point(28, 134);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(78, 17);
            this.lblHoTen.TabIndex = 6;
            this.lblHoTen.Text = "Họ và tên *";

            // 
            // txtHoTen
            // 
            this.txtHoTen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHoTen.BackColor = System.Drawing.Color.White;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtHoTen.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtHoTen.Location = new System.Drawing.Point(28, 156);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(516, 26);
            this.txtHoTen.TabIndex = 7;

            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNgaySinh.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblNgaySinh.Location = new System.Drawing.Point(28, 200);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(80, 17);
            this.lblNgaySinh.TabIndex = 8;
            this.lblNgaySinh.Text = "Ngày sinh *";

            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(28, 222);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(242, 26);
            this.dtpNgaySinh.TabIndex = 9;

            // 
            // lblGioiTinh
            // 
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGioiTinh.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblGioiTinh.Location = new System.Drawing.Point(302, 200);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Size = new System.Drawing.Size(64, 17);
            this.lblGioiTinh.TabIndex = 10;
            this.lblGioiTinh.Text = "Giới tính";

            // 
            // cboGioiTinh
            // 
            this.cboGioiTinh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboGioiTinh.BackColor = System.Drawing.Color.White;
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboGioiTinh.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.cboGioiTinh.FormattingEnabled = true;
            this.cboGioiTinh.Location = new System.Drawing.Point(302, 222);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(242, 27);
            this.cboGioiTinh.TabIndex = 11;

            // 
            // lblSoDienThoai
            // 
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSoDienThoai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblSoDienThoai.Location = new System.Drawing.Point(28, 266);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(102, 17);
            this.lblSoDienThoai.TabIndex = 12;
            this.lblSoDienThoai.Text = "Số điện thoại *";

            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoDienThoai.BackColor = System.Drawing.Color.White;
            this.txtSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSoDienThoai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtSoDienThoai.Location = new System.Drawing.Point(28, 288);
            this.txtSoDienThoai.MaxLength = 10;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(516, 26);
            this.txtSoDienThoai.TabIndex = 13;

            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblDiaChi.Location = new System.Drawing.Point(28, 332);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(55, 17);
            this.lblDiaChi.TabIndex = 14;
            this.lblDiaChi.Text = "Địa chỉ";

            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiaChi.BackColor = System.Drawing.Color.White;
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDiaChi.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtDiaChi.Location = new System.Drawing.Point(28, 354);
            this.txtDiaChi.MaxLength = 255;
            this.txtDiaChi.Multiline = true;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDiaChi.Size = new System.Drawing.Size(516, 58);
            this.txtDiaChi.TabIndex = 15;

            // 
            // btnChinhSua (Nút chính cam #E8692F chữ trắng)
            // 
            this.btnChinhSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChinhSua.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnChinhSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChinhSua.FlatAppearance.BorderSize = 0;
            this.btnChinhSua.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnChinhSua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnChinhSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChinhSua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChinhSua.ForeColor = System.Drawing.Color.White;
            this.btnChinhSua.Location = new System.Drawing.Point(184, 432);
            this.btnChinhSua.Name = "btnChinhSua";
            this.btnChinhSua.Size = new System.Drawing.Size(115, 38);
            this.btnChinhSua.TabIndex = 16;
            this.btnChinhSua.Text = "Chỉnh sửa";
            this.btnChinhSua.UseVisualStyleBackColor = false;
            this.btnChinhSua.Click += new System.EventHandler(this.btnChinhSua_Click);

            // 
            // btnLuu (Nút lưu xanh #2E7D32 chữ trắng)
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this.btnLuu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(35, 102, 39);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(309, 432);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(125, 38);
            this.btnLuu.TabIndex = 17;
            this.btnLuu.Text = "Lưu thay đổi";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            // 
            // btnHuy (Nút phụ: nền trắng, viền & chữ cam #E8692F)
            // 
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnHuy.FlatAppearance.BorderSize = 1;
            this.btnHuy.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnHuy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnHuy.Location = new System.Drawing.Point(444, 432);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 38);
            this.btnHuy.TabIndex = 18;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // 
            // frmThongTinCaNhan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(920, 600);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlTieuDe);
            this.Name = "frmThongTinCaNhan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thông tin cá nhân - THE COFFEE HOUSE";
            this.Load += new System.EventHandler(this.frmThongTinCaNhan_Load);

            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlTheHoSo.ResumeLayout(false);
            this.pnlTheHoSo.PerformLayout();
            this.pnlTheTaiKhoan.ResumeLayout(false);
            this.pnlTheTaiKhoan.PerformLayout();
            this.pnlLuuY.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Panel pnlDuongKeHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlTheTaiKhoan;
        private System.Windows.Forms.Panel pnlTopCam;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblHoTenCard;
        private System.Windows.Forms.Label lblVaiTroCard;
        private System.Windows.Forms.Panel pnlKeCard;
        private System.Windows.Forms.Label lblTitleMaTK;
        private System.Windows.Forms.Label lblMaTaiKhoan;
        private System.Windows.Forms.Label lblTitleTenDN;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.Label lblTitleTrangThai;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Panel pnlLuuY;
        private System.Windows.Forms.Label lblLuuY;
        private System.Windows.Forms.Panel pnlTheHoSo;
        private System.Windows.Forms.Label lblTieuDeHoSo;
        private System.Windows.Forms.Panel pnlKeHoSo;
        private System.Windows.Forms.Label lblMaNhanVien;
        private System.Windows.Forms.TextBox txtMaNhanVien;
        private System.Windows.Forms.Label lblViTriCongViec;
        private System.Windows.Forms.TextBox txtViTriCongViec;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Button btnChinhSua;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}