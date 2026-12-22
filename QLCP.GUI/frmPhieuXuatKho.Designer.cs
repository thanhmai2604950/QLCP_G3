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
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlKeTieuDe = new System.Windows.Forms.Panel();

            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.tlpTimKiem = new System.Windows.Forms.TableLayoutPanel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.lblLocLoaiXuat = new System.Windows.Forms.Label();
            this.cboLocLoaiXuat = new System.Windows.Forms.ComboBox();
            this.btnLamMoi = new System.Windows.Forms.Button();

            this.pnlThan = new System.Windows.Forms.Panel();
            this.tlpChinh = new System.Windows.Forms.TableLayoutPanel();

            this.grpDanhSachPhieu = new System.Windows.Forms.GroupBox();
            this.dgvPhieuXuat = new System.Windows.Forms.DataGridView();

            this.grpThongTinPhieu = new System.Windows.Forms.GroupBox();
            this.tlpThongTinPhieu = new System.Windows.Forms.TableLayoutPanel();
            this.lblMaPhieuXuat = new System.Windows.Forms.Label();
            this.tlpMaPhieu = new System.Windows.Forms.TableLayoutPanel();
            this.txtMaPhieuXuat = new System.Windows.Forms.TextBox();
            this.btnTaoMa = new System.Windows.Forms.Button();
            this.lblNgayLap = new System.Windows.Forms.Label();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblLoaiXuat = new System.Windows.Forms.Label();
            this.cboLoaiXuat = new System.Windows.Forms.ComboBox();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.txtTrangThai = new System.Windows.Forms.TextBox();
            this.tlpNutPhieu = new System.Windows.Forms.TableLayoutPanel();
            this.btnThemPhieu = new System.Windows.Forms.Button();
            this.btnSuaPhieu = new System.Windows.Forms.Button();
            this.btnXoaPhieu = new System.Windows.Forms.Button();
            this.btnXacNhan = new System.Windows.Forms.Button();

            this.grpDanhSachCT = new System.Windows.Forms.GroupBox();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();

            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.tlpChiTiet = new System.Windows.Forms.TableLayoutPanel();
            this.lblNguyenVatLieu = new System.Windows.Forms.Label();
            this.cboNguyenVatLieu = new System.Windows.Forms.ComboBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.tlpDvtTon = new System.Windows.Forms.TableLayoutPanel();
            this.txtDonViTinh = new System.Windows.Forms.TextBox();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.txtTonKho = new System.Windows.Forms.TextBox();
            this.lblSoLuongXuat = new System.Windows.Forms.Label();
            this.nudSoLuongXuat = new System.Windows.Forms.NumericUpDown();
            this.tlpNutCT = new System.Windows.Forms.TableLayoutPanel();
            this.btnThemCT = new System.Windows.Forms.Button();
            this.btnSuaCT = new System.Windows.Forms.Button();
            this.btnXoaCT = new System.Windows.Forms.Button();

            this.pnlTieuDe.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.tlpTimKiem.SuspendLayout();
            this.pnlThan.SuspendLayout();
            this.tlpChinh.SuspendLayout();
            this.grpDanhSachPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuXuat)).BeginInit();
            this.grpThongTinPhieu.SuspendLayout();
            this.tlpThongTinPhieu.SuspendLayout();
            this.tlpMaPhieu.SuspendLayout();
            this.tlpNutPhieu.SuspendLayout();
            this.grpDanhSachCT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.grpChiTiet.SuspendLayout();
            this.tlpChiTiet.SuspendLayout();
            this.tlpDvtTon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongXuat)).BeginInit();
            this.tlpNutCT.SuspendLayout();
            this.SuspendLayout();

            // ==================== DẢI TIÊU ĐỀ ====================
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Controls.Add(this.pnlKeTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1020, 48);

            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "QUẢN LÝ PHIẾU XUẤT KHO";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlKeTieuDe.BackColor = System.Drawing.Color.FromArgb(224, 203, 184);
            this.pnlKeTieuDe.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlKeTieuDe.Name = "pnlKeTieuDe";
            this.pnlKeTieuDe.Size = new System.Drawing.Size(1020, 1);

            // ==================== THANH TÌM KIẾM & LỌC ====================
            this.pnlTimKiem.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlTimKiem.Controls.Add(this.tlpTimKiem);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Padding = new System.Windows.Forms.Padding(16, 8, 16, 6);
            this.pnlTimKiem.Size = new System.Drawing.Size(1020, 50);

            this.tlpTimKiem.ColumnCount = 8;
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 74F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            this.tlpTimKiem.Controls.Add(this.lblTimKiem, 0, 0);
            this.tlpTimKiem.Controls.Add(this.txtTimKiem, 1, 0);
            this.tlpTimKiem.Controls.Add(this.btnTimKiem, 2, 0);
            this.tlpTimKiem.Controls.Add(this.lblLocTrangThai, 3, 0);
            this.tlpTimKiem.Controls.Add(this.cboLocTrangThai, 4, 0);
            this.tlpTimKiem.Controls.Add(this.lblLocLoaiXuat, 5, 0);
            this.tlpTimKiem.Controls.Add(this.cboLocLoaiXuat, 6, 0);
            this.tlpTimKiem.Controls.Add(this.btnLamMoi, 7, 0);
            this.tlpTimKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTimKiem.Name = "tlpTimKiem";
            this.tlpTimKiem.RowCount = 1;
            this.tlpTimKiem.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.lblTimKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(139, 46, 31);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Text = "Tìm kiếm:";
            this.lblTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            TaoONhap(this.txtTimKiem, "txtTimKiem", 0, false);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(0, 3, 6, 3);

            TaoNutChinh(this.btnTimKiem, "btnTimKiem", "Tìm kiếm", 1);
            this.btnTimKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(0, 1, 6, 1);
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.lblLocTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLocTrangThai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Text = "Trạng thái:";
            this.lblLocTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.cboLocTrangThai.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboLocTrangThai.BackColor = System.Drawing.Color.White;
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboLocTrangThai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.cboLocTrangThai.Margin = new System.Windows.Forms.Padding(4, 3, 6, 3);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.TabIndex = 2;
            this.cboLocTrangThai.SelectedIndexChanged += new System.EventHandler(this.cboLocTrangThai_SelectedIndexChanged);

            this.lblLocLoaiXuat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLocLoaiXuat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLocLoaiXuat.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblLocLoaiXuat.Name = "lblLocLoaiXuat";
            this.lblLocLoaiXuat.Text = "Loại xuất:";
            this.lblLocLoaiXuat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.cboLocLoaiXuat.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboLocLoaiXuat.BackColor = System.Drawing.Color.White;
            this.cboLocLoaiXuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLoaiXuat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboLocLoaiXuat.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.cboLocLoaiXuat.Margin = new System.Windows.Forms.Padding(4, 3, 8, 3);
            this.cboLocLoaiXuat.Name = "cboLocLoaiXuat";
            this.cboLocLoaiXuat.TabIndex = 3;
            this.cboLocLoaiXuat.SelectedIndexChanged += new System.EventHandler(this.cboLocLoaiXuat_SelectedIndexChanged);

            TaoNutPhu(this.btnLamMoi, "btnLamMoi", "Làm mới", 4);
            this.btnLamMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // ==================== THÂN CHÍNH (CHIA 2 HÀNG x 2 CỘT CO GIÃN ĐỀU) ====================
            this.pnlThan.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlThan.Controls.Add(this.tlpChinh);
            this.pnlThan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThan.Name = "pnlThan";
            this.pnlThan.Padding = new System.Windows.Forms.Padding(16, 4, 16, 12);

            this.tlpChinh.ColumnCount = 2;
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpChinh.Controls.Add(this.grpDanhSachPhieu, 0, 0);
            this.tlpChinh.Controls.Add(this.grpThongTinPhieu, 1, 0);
            this.tlpChinh.Controls.Add(this.grpDanhSachCT, 0, 1);
            this.tlpChinh.Controls.Add(this.grpChiTiet, 1, 1);
            this.tlpChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChinh.Name = "tlpChinh";
            this.tlpChinh.RowCount = 2;
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));

            // --- Ô (0,0): Danh sách phiếu xuất ---
            TaoGroupBox(this.grpDanhSachPhieu, "grpDanhSachPhieu", "Danh sách phiếu xuất kho", new System.Windows.Forms.Padding(0, 0, 8, 6));
            this.grpDanhSachPhieu.Controls.Add(this.dgvPhieuXuat);
            CauHinhLuoi(this.dgvPhieuXuat, "dgvPhieuXuat", 5);
            this.dgvPhieuXuat.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieuXuat_CellClick);

            // --- Ô (1,0): Thông tin phiếu xuất ---
            TaoGroupBox(this.grpThongTinPhieu, "grpThongTinPhieu", "Thông tin phiếu xuất", new System.Windows.Forms.Padding(4, 0, 0, 6));
            this.grpThongTinPhieu.Controls.Add(this.tlpThongTinPhieu);

            this.tlpThongTinPhieu.ColumnCount = 2;
            this.tlpThongTinPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpThongTinPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThongTinPhieu.Controls.Add(this.lblMaPhieuXuat, 0, 0);
            this.tlpThongTinPhieu.Controls.Add(this.tlpMaPhieu, 1, 0);
            this.tlpThongTinPhieu.Controls.Add(this.lblNgayLap, 0, 1);
            this.tlpThongTinPhieu.Controls.Add(this.dtpNgayLap, 1, 1);
            this.tlpThongTinPhieu.Controls.Add(this.lblNhanVien, 0, 2);
            this.tlpThongTinPhieu.Controls.Add(this.cboNhanVien, 1, 2);
            this.tlpThongTinPhieu.Controls.Add(this.lblLoaiXuat, 0, 3);
            this.tlpThongTinPhieu.Controls.Add(this.cboLoaiXuat, 1, 3);
            this.tlpThongTinPhieu.Controls.Add(this.lblLyDo, 0, 4);
            this.tlpThongTinPhieu.Controls.Add(this.txtLyDo, 1, 4);
            this.tlpThongTinPhieu.Controls.Add(this.lblTrangThai, 0, 5);
            this.tlpThongTinPhieu.Controls.Add(this.txtTrangThai, 1, 5);
            this.tlpThongTinPhieu.Controls.Add(this.tlpNutPhieu, 0, 6);
            this.tlpThongTinPhieu.SetColumnSpan(this.tlpNutPhieu, 2);
            this.tlpThongTinPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpThongTinPhieu.Name = "tlpThongTinPhieu";
            this.tlpThongTinPhieu.RowCount = 7;
            this.tlpThongTinPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.tlpThongTinPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.tlpThongTinPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.tlpThongTinPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.tlpThongTinPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.tlpThongTinPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.tlpThongTinPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));

            TaoNhan(this.lblMaPhieuXuat, "lblMaPhieuXuat", "Mã phiếu:");

            this.tlpMaPhieu.ColumnCount = 2;
            this.tlpMaPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMaPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpMaPhieu.Controls.Add(this.txtMaPhieuXuat, 0, 0);
            this.tlpMaPhieu.Controls.Add(this.btnTaoMa, 1, 0);
            this.tlpMaPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMaPhieu.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMaPhieu.Name = "tlpMaPhieu";
            this.tlpMaPhieu.RowCount = 1;
            this.tlpMaPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            TaoONhap(this.txtMaPhieuXuat, "txtMaPhieuXuat", 6, false);
            this.txtMaPhieuXuat.Margin = new System.Windows.Forms.Padding(0, 1, 6, 1);

            TaoNutPhu(this.btnTaoMa, "btnTaoMa", "Tạo mã", 7);
            this.btnTaoMa.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnTaoMa.Height = 25;
            this.btnTaoMa.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnTaoMa.Click += new System.EventHandler(this.btnTaoMa_Click);

            TaoNhan(this.lblNgayLap, "lblNgayLap", "Ngày lập:");
            this.dtpNgayLap.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dtpNgayLap.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayLap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayLap.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.TabIndex = 8;

            TaoNhan(this.lblNhanVien, "lblNhanVien", "Nhân viên:");
            this.cboNhanVien.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboNhanVien.BackColor = System.Drawing.Color.White;
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNhanVien.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.cboNhanVien.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.TabIndex = 9;

            TaoNhan(this.lblLoaiXuat, "lblLoaiXuat", "Loại xuất:");
            this.cboLoaiXuat.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboLoaiXuat.BackColor = System.Drawing.Color.White;
            this.cboLoaiXuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiXuat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboLoaiXuat.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.cboLoaiXuat.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.cboLoaiXuat.Name = "cboLoaiXuat";
            this.cboLoaiXuat.TabIndex = 10;
            this.cboLoaiXuat.SelectedIndexChanged += new System.EventHandler(this.cboLoaiXuat_SelectedIndexChanged);

            TaoNhan(this.lblLyDo, "lblLyDo", "Lý do:");
            TaoONhap(this.txtLyDo, "txtLyDo", 11, false);
            this.txtLyDo.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);

            TaoNhan(this.lblTrangThai, "lblTrangThai", "Trạng thái:");
            TaoONhap(this.txtTrangThai, "txtTrangThai", 12, true);
            this.txtTrangThai.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);

            this.tlpNutPhieu.ColumnCount = 4;
            this.tlpNutPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNutPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNutPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNutPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpNutPhieu.Controls.Add(this.btnThemPhieu, 0, 0);
            this.tlpNutPhieu.Controls.Add(this.btnSuaPhieu, 1, 0);
            this.tlpNutPhieu.Controls.Add(this.btnXoaPhieu, 2, 0);
            this.tlpNutPhieu.Controls.Add(this.btnXacNhan, 3, 0);
            this.tlpNutPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutPhieu.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.tlpNutPhieu.Name = "tlpNutPhieu";
            this.tlpNutPhieu.RowCount = 1;
            this.tlpNutPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            TaoNutChinh(this.btnThemPhieu, "btnThemPhieu", "Tạo phiếu", 13);
            this.btnThemPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThemPhieu.Margin = new System.Windows.Forms.Padding(0, 2, 4, 2);
            this.btnThemPhieu.Click += new System.EventHandler(this.btnThemPhieu_Click);

            TaoNutPhu(this.btnSuaPhieu, "btnSuaPhieu", "Sửa", 14);
            this.btnSuaPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSuaPhieu.Margin = new System.Windows.Forms.Padding(2, 2, 4, 2);
            this.btnSuaPhieu.Click += new System.EventHandler(this.btnSuaPhieu_Click);

            TaoNutXoa(this.btnXoaPhieu, "btnXoaPhieu", "Xóa", 15);
            this.btnXoaPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoaPhieu.Margin = new System.Windows.Forms.Padding(2, 2, 4, 2);
            this.btnXoaPhieu.Click += new System.EventHandler(this.btnXoaPhieu_Click);

            TaoNutXacNhan(this.btnXacNhan, "btnXacNhan", "Xác nhận", 16);
            this.btnXacNhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXacNhan.Margin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);

            // --- Ô (0,1): Danh sách chi tiết phiếu xuất ---
            TaoGroupBox(this.grpDanhSachCT, "grpDanhSachCT", "Chi tiết nguyên vật liệu xuất", new System.Windows.Forms.Padding(0, 6, 8, 0));
            this.grpDanhSachCT.Controls.Add(this.dgvChiTiet);
            CauHinhLuoi(this.dgvChiTiet, "dgvChiTiet", 17);
            this.dgvChiTiet.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTiet_CellClick);

            // --- Ô (1,1): Thêm / sửa chi tiết xuất ---
            TaoGroupBox(this.grpChiTiet, "grpChiTiet", "Thêm / sửa nguyên vật liệu xuất", new System.Windows.Forms.Padding(4, 6, 0, 0));
            this.grpChiTiet.Controls.Add(this.tlpChiTiet);

            this.tlpChiTiet.ColumnCount = 2;
            this.tlpChiTiet.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpChiTiet.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpChiTiet.Controls.Add(this.lblNguyenVatLieu, 0, 0);
            this.tlpChiTiet.Controls.Add(this.cboNguyenVatLieu, 1, 0);
            this.tlpChiTiet.Controls.Add(this.lblDonViTinh, 0, 1);
            this.tlpChiTiet.Controls.Add(this.tlpDvtTon, 1, 1);
            this.tlpChiTiet.Controls.Add(this.lblSoLuongXuat, 0, 2);
            this.tlpChiTiet.Controls.Add(this.nudSoLuongXuat, 1, 2);
            this.tlpChiTiet.Controls.Add(this.tlpNutCT, 0, 3);
            this.tlpChiTiet.SetColumnSpan(this.tlpNutCT, 2);
            this.tlpChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpChiTiet.Name = "tlpChiTiet";
            this.tlpChiTiet.RowCount = 4;
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpChiTiet.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));

            TaoNhan(this.lblNguyenVatLieu, "lblNguyenVatLieu", "Nguyên liệu:");
            this.cboNguyenVatLieu.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.cboNguyenVatLieu.BackColor = System.Drawing.Color.White;
            this.cboNguyenVatLieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguyenVatLieu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNguyenVatLieu.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.cboNguyenVatLieu.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.cboNguyenVatLieu.Name = "cboNguyenVatLieu";
            this.cboNguyenVatLieu.TabIndex = 18;
            this.cboNguyenVatLieu.SelectedIndexChanged += new System.EventHandler(this.cboNguyenVatLieu_SelectedIndexChanged);

            TaoNhan(this.lblDonViTinh, "lblDonViTinh", "Đơn vị tính:");

            // Ghép ĐVT và Tồn kho trên cùng 1 hàng cho thoáng và đều với frmPhieuNhapKho
            this.tlpDvtTon.ColumnCount = 3;
            this.tlpDvtTon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpDvtTon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpDvtTon.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpDvtTon.Controls.Add(this.txtDonViTinh, 0, 0);
            this.tlpDvtTon.Controls.Add(this.lblTonKho, 1, 0);
            this.tlpDvtTon.Controls.Add(this.txtTonKho, 2, 0);
            this.tlpDvtTon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDvtTon.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDvtTon.Name = "tlpDvtTon";
            this.tlpDvtTon.RowCount = 1;
            this.tlpDvtTon.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            TaoONhap(this.txtDonViTinh, "txtDonViTinh", 19, true);
            this.txtDonViTinh.Margin = new System.Windows.Forms.Padding(0, 2, 4, 2);

            this.lblTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTonKho.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTonKho.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Text = "Tồn kho:";
            this.lblTonKho.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            TaoONhap(this.txtTonKho, "txtTonKho", 20, true);
            this.txtTonKho.Margin = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.txtTonKho.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            TaoNhan(this.lblSoLuongXuat, "lblSoLuongXuat", "SL xuất:");
            this.nudSoLuongXuat.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.nudSoLuongXuat.BackColor = System.Drawing.Color.White;
            this.nudSoLuongXuat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudSoLuongXuat.DecimalPlaces = 2;
            this.nudSoLuongXuat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudSoLuongXuat.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.nudSoLuongXuat.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.nudSoLuongXuat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudSoLuongXuat.Name = "nudSoLuongXuat";
            this.nudSoLuongXuat.TabIndex = 21;
            this.nudSoLuongXuat.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            this.tlpNutCT.ColumnCount = 3;
            this.tlpNutCT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpNutCT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpNutCT.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpNutCT.Controls.Add(this.btnThemCT, 0, 0);
            this.tlpNutCT.Controls.Add(this.btnSuaCT, 1, 0);
            this.tlpNutCT.Controls.Add(this.btnXoaCT, 2, 0);
            this.tlpNutCT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutCT.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.tlpNutCT.Name = "tlpNutCT";
            this.tlpNutCT.RowCount = 1;
            this.tlpNutCT.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            TaoNutChinh(this.btnThemCT, "btnThemCT", "Thêm NVL", 22);
            this.btnThemCT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThemCT.Margin = new System.Windows.Forms.Padding(0, 2, 5, 2);
            this.btnThemCT.Click += new System.EventHandler(this.btnThemCT_Click);

            TaoNutPhu(this.btnSuaCT, "btnSuaCT", "Sửa SL", 23);
            this.btnSuaCT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSuaCT.Margin = new System.Windows.Forms.Padding(3, 2, 5, 2);
            this.btnSuaCT.Click += new System.EventHandler(this.btnSuaCT_Click);

            TaoNutXoa(this.btnXoaCT, "btnXoaCT", "Xóa NVL", 24);
            this.btnXoaCT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoaCT.Margin = new System.Windows.Forms.Padding(3, 2, 0, 2);
            this.btnXoaCT.Click += new System.EventHandler(this.btnXoaCT_Click);

            // ==================== FORM CHÍNH ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(1020, 646);
            this.Controls.Add(this.pnlThan);
            this.Controls.Add(this.pnlTimKiem);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmPhieuXuatKho";
            this.Text = "Quản lý phiếu xuất kho";
            this.Load += new System.EventHandler(this.frmPhieuXuatKho_Load);

            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTimKiem.ResumeLayout(false);
            this.tlpTimKiem.ResumeLayout(false);
            this.tlpTimKiem.PerformLayout();
            this.pnlThan.ResumeLayout(false);
            this.tlpChinh.ResumeLayout(false);
            this.grpDanhSachPhieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuXuat)).EndInit();
            this.grpThongTinPhieu.ResumeLayout(false);
            this.tlpThongTinPhieu.ResumeLayout(false);
            this.tlpThongTinPhieu.PerformLayout();
            this.tlpMaPhieu.ResumeLayout(false);
            this.tlpMaPhieu.PerformLayout();
            this.tlpNutPhieu.ResumeLayout(false);
            this.grpDanhSachCT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.grpChiTiet.ResumeLayout(false);
            this.tlpChiTiet.ResumeLayout(false);
            this.tlpChiTiet.PerformLayout();
            this.tlpDvtTon.ResumeLayout(false);
            this.tlpDvtTon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongXuat)).EndInit();
            this.tlpNutCT.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void TaoGroupBox(System.Windows.Forms.GroupBox grp, string name, string text, System.Windows.Forms.Padding margin)
        {
            grp.BackColor = System.Drawing.Color.White;
            grp.Dock = System.Windows.Forms.DockStyle.Fill;
            grp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            grp.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            grp.Margin = margin;
            grp.Name = name;
            grp.Padding = new System.Windows.Forms.Padding(10, 6, 10, 8);
            grp.Text = text;
        }

        private void CauHinhLuoi(System.Windows.Forms.DataGridView dgv, string name, int tabIndex)
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            headerStyle.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;

            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            cellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);

            System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();
            altStyle.BackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            altStyle.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            altStyle.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            altStyle.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AlternatingRowsDefaultCellStyle = altStyle;
            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = System.Drawing.Color.White;
            dgv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle = headerStyle;
            dgv.ColumnHeadersHeight = 32;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.DefaultCellStyle = cellStyle;
            dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = System.Drawing.Color.FromArgb(232, 216, 200);
            dgv.MultiSelect = false;
            dgv.Name = name;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 28;
            dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgv.TabIndex = tabIndex;
        }

        private void TaoNhan(System.Windows.Forms.Label lbl, string name, string text)
        {
            lbl.Dock = System.Windows.Forms.DockStyle.Fill;
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            lbl.Name = name;
            lbl.Text = text;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        }

        private void TaoONhap(System.Windows.Forms.TextBox txt, string name, int tabIndex, bool chiDoc)
        {
            txt.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txt.BackColor = chiDoc ? System.Drawing.Color.FromArgb(242, 236, 230) : System.Drawing.Color.White;
            txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            txt.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            txt.Name = name;
            txt.ReadOnly = chiDoc;
            txt.TabIndex = tabIndex;
        }

        private void TaoNutChinh(System.Windows.Forms.Button btn, string name, string text, int tabIndex)
        {
            btn.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Name = name;
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        private void TaoNutPhu(System.Windows.Forms.Button btn, string name, string text, int tabIndex)
        {
            btn.BackColor = System.Drawing.Color.White;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            btn.Name = name;
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        private void TaoNutXoa(System.Windows.Forms.Button btn, string name, string text, int tabIndex)
        {
            btn.BackColor = System.Drawing.Color.White;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(198, 40, 40);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 236, 236);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            btn.Name = name;
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        private void TaoNutXacNhan(System.Windows.Forms.Button btn, string name, string text, int tabIndex)
        {
            btn.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 102, 40);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.White;
            btn.Name = name;
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlKeTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.TableLayoutPanel tlpTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Label lblLocLoaiXuat;
        private System.Windows.Forms.ComboBox cboLocLoaiXuat;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel pnlThan;
        private System.Windows.Forms.TableLayoutPanel tlpChinh;
        private System.Windows.Forms.GroupBox grpDanhSachPhieu;
        private System.Windows.Forms.DataGridView dgvPhieuXuat;
        private System.Windows.Forms.GroupBox grpThongTinPhieu;
        private System.Windows.Forms.TableLayoutPanel tlpThongTinPhieu;
        private System.Windows.Forms.Label lblMaPhieuXuat;
        private System.Windows.Forms.TableLayoutPanel tlpMaPhieu;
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
        private System.Windows.Forms.TableLayoutPanel tlpNutPhieu;
        private System.Windows.Forms.Button btnThemPhieu;
        private System.Windows.Forms.Button btnSuaPhieu;
        private System.Windows.Forms.Button btnXoaPhieu;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.GroupBox grpDanhSachCT;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.TableLayoutPanel tlpChiTiet;
        private System.Windows.Forms.Label lblNguyenVatLieu;
        private System.Windows.Forms.ComboBox cboNguyenVatLieu;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.TableLayoutPanel tlpDvtTon;
        private System.Windows.Forms.TextBox txtDonViTinh;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.TextBox txtTonKho;
        private System.Windows.Forms.Label lblSoLuongXuat;
        private System.Windows.Forms.NumericUpDown nudSoLuongXuat;
        private System.Windows.Forms.TableLayoutPanel tlpNutCT;
        private System.Windows.Forms.Button btnThemCT;
        private System.Windows.Forms.Button btnSuaCT;
        private System.Windows.Forms.Button btnXoaCT;
    }
}