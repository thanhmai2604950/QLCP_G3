namespace QLCP.GUI
{
    partial class frmHoiVien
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle defaultRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternatingRowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.pnlDuongKeHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.pnlBang = new System.Windows.Forms.Panel();
            this.dgvHoiVien = new System.Windows.Forms.DataGridView();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaHoiVien = new System.Windows.Forms.Label();
            this.txtMaHoiVien = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSoDienThoai = new System.Windows.Forms.Label();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.lblThongTinLienHe = new System.Windows.Forms.Label();
            this.txtThongTinLienHe = new System.Windows.Forms.TextBox();
            this.lblDiemTichLuy = new System.Windows.Forms.Label();
            this.txtDiemTichLuy = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();

            this.pnlTieuDe.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.pnlBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoiVien)).BeginInit();
            this.pnlDuoi.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlTieuDe (Dải tiêu đề kem cam #FDEBDD)
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Controls.Add(this.pnlDuongKeHeader);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(960, 62);
            this.pnlTieuDe.TabIndex = 0;

            // 
            // pnlDuongKeHeader (Đường nhấn cam #E8692F)
            // 
            this.pnlDuongKeHeader.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.pnlDuongKeHeader.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuongKeHeader.Location = new System.Drawing.Point(0, 59);
            this.pnlDuongKeHeader.Name = "pnlDuongKeHeader";
            this.pnlDuongKeHeader.Size = new System.Drawing.Size(960, 3);
            this.pnlDuongKeHeader.TabIndex = 0;

            // 
            // lblTieuDe (DANH SÁCH HỘI VIÊN)
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(960, 59);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "DANH SÁCH HỘI VIÊN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlTimKiem
            // 
            this.pnlTimKiem.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlTimKiem.Controls.Add(this.btnTimKiem);
            this.pnlTimKiem.Controls.Add(this.txtTimKiem);
            this.pnlTimKiem.Controls.Add(this.lblTimKiem);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(0, 62);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(960, 56);
            this.pnlTimKiem.TabIndex = 1;

            // 
            // lblTimKiem (Đỏ nâu đậm #8B2E1F)
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(139, 46, 31);
            this.lblTimKiem.Location = new System.Drawing.Point(20, 19);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(68, 17);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";

            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtTimKiem.Location = new System.Drawing.Point(96, 15);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(320, 25);
            this.txtTimKiem.TabIndex = 1;

            // 
            // btnTimKiem (Nút chính cam #E8692F)
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnTimKiem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(426, 12);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(110, 32);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            // 
            // pnlBang (Bọc DataGridView để tạo lề đều 2 bên)
            // 
            this.pnlBang.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlBang.Controls.Add(this.dgvHoiVien);
            this.pnlBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBang.Location = new System.Drawing.Point(0, 118);
            this.pnlBang.Name = "pnlBang";
            this.pnlBang.Padding = new System.Windows.Forms.Padding(20, 2, 20, 8);
            this.pnlBang.Size = new System.Drawing.Size(960, 322);
            this.pnlBang.TabIndex = 2;

            // 
            // dgvHoiVien (Đồng bộ bảng nâu cà phê #6B3E26 / xen kẽ #FFF3E8 / chọn #F9C9A5)
            // 
            this.dgvHoiVien.AllowUserToAddRows = false;
            this.dgvHoiVien.AllowUserToDeleteRows = false;
            this.dgvHoiVien.AllowUserToResizeRows = false;
            this.dgvHoiVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoiVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvHoiVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvHoiVien.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHoiVien.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHoiVien.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvHoiVien.ColumnHeadersHeight = 38;
            this.dgvHoiVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            defaultRowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            defaultRowStyle.BackColor = System.Drawing.Color.White;
            defaultRowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            defaultRowStyle.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            defaultRowStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            defaultRowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            defaultRowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            defaultRowStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvHoiVien.DefaultCellStyle = defaultRowStyle;

            alternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            alternatingRowStyle.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            alternatingRowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            alternatingRowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.dgvHoiVien.AlternatingRowsDefaultCellStyle = alternatingRowStyle;

            this.dgvHoiVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoiVien.EnableHeadersVisualStyles = false;
            this.dgvHoiVien.GridColor = System.Drawing.Color.FromArgb(232, 216, 200);
            this.dgvHoiVien.Location = new System.Drawing.Point(20, 2);
            this.dgvHoiVien.MultiSelect = false;
            this.dgvHoiVien.Name = "dgvHoiVien";
            this.dgvHoiVien.ReadOnly = true;
            this.dgvHoiVien.RowHeadersVisible = false;
            this.dgvHoiVien.RowTemplate.Height = 34;
            this.dgvHoiVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoiVien.Size = new System.Drawing.Size(920, 312);
            this.dgvHoiVien.TabIndex = 0;
            this.dgvHoiVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoiVien_CellClick);

            // 
            // pnlDuoi
            // 
            this.pnlDuoi.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlDuoi.Controls.Add(this.grpThongTin);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 440);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Padding = new System.Windows.Forms.Padding(20, 6, 20, 16);
            this.pnlDuoi.Size = new System.Drawing.Size(960, 180);
            this.pnlDuoi.TabIndex = 3;

            // 
            // grpThongTin (Khung trắng nổi trên nền kem, tiêu đề nâu đậm #3B2418)
            // 
            this.grpThongTin.BackColor = System.Drawing.Color.White;
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            this.grpThongTin.Controls.Add(this.btnXoa);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.txtDiemTichLuy);
            this.grpThongTin.Controls.Add(this.lblDiemTichLuy);
            this.grpThongTin.Controls.Add(this.txtThongTinLienHe);
            this.grpThongTin.Controls.Add(this.lblThongTinLienHe);
            this.grpThongTin.Controls.Add(this.txtSoDienThoai);
            this.grpThongTin.Controls.Add(this.lblSoDienThoai);
            this.grpThongTin.Controls.Add(this.txtHoTen);
            this.grpThongTin.Controls.Add(this.lblHoTen);
            this.grpThongTin.Controls.Add(this.txtMaHoiVien);
            this.grpThongTin.Controls.Add(this.lblMaHoiVien);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            this.grpThongTin.Location = new System.Drawing.Point(20, 6);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(920, 158);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin hội viên";

            // 
            // lblMaHoiVien
            // 
            this.lblMaHoiVien.AutoSize = true;
            this.lblMaHoiVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMaHoiVien.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblMaHoiVien.Location = new System.Drawing.Point(20, 32);
            this.lblMaHoiVien.Name = "lblMaHoiVien";
            this.lblMaHoiVien.Size = new System.Drawing.Size(87, 17);
            this.lblMaHoiVien.TabIndex = 0;
            this.lblMaHoiVien.Text = "Mã hội viên:";

            // 
            // txtMaHoiVien (Ô chỉ đọc #F0F0F0)
            // 
            this.txtMaHoiVien.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.txtMaHoiVien.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMaHoiVien.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtMaHoiVien.Location = new System.Drawing.Point(132, 28);
            this.txtMaHoiVien.Name = "txtMaHoiVien";
            this.txtMaHoiVien.ReadOnly = true;
            this.txtMaHoiVien.Size = new System.Drawing.Size(240, 25);
            this.txtMaHoiVien.TabIndex = 1;
            this.txtMaHoiVien.TabStop = false;

            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblHoTen.Location = new System.Drawing.Point(20, 69);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(55, 17);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.Text = "Họ tên:";

            // 
            // txtHoTen
            // 
            this.txtHoTen.BackColor = System.Drawing.Color.White;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHoTen.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtHoTen.Location = new System.Drawing.Point(132, 65);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(240, 25);
            this.txtHoTen.TabIndex = 3;

            // 
            // lblSoDienThoai
            // 
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSoDienThoai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblSoDienThoai.Location = new System.Drawing.Point(20, 106);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(96, 17);
            this.lblSoDienThoai.TabIndex = 4;
            this.lblSoDienThoai.Text = "Số điện thoại:";

            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.BackColor = System.Drawing.Color.White;
            this.txtSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoDienThoai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtSoDienThoai.Location = new System.Drawing.Point(132, 102);
            this.txtSoDienThoai.MaxLength = 10;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(240, 25);
            this.txtSoDienThoai.TabIndex = 5;

            // 
            // lblThongTinLienHe
            // 
            this.lblThongTinLienHe.AutoSize = true;
            this.lblThongTinLienHe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThongTinLienHe.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblThongTinLienHe.Location = new System.Drawing.Point(410, 32);
            this.lblThongTinLienHe.Name = "lblThongTinLienHe";
            this.lblThongTinLienHe.Size = new System.Drawing.Size(121, 17);
            this.lblThongTinLienHe.TabIndex = 6;
            this.lblThongTinLienHe.Text = "Thông tin liên hệ:";

            // 
            // txtThongTinLienHe
            // 
            this.txtThongTinLienHe.BackColor = System.Drawing.Color.White;
            this.txtThongTinLienHe.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtThongTinLienHe.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtThongTinLienHe.Location = new System.Drawing.Point(540, 28);
            this.txtThongTinLienHe.Name = "txtThongTinLienHe";
            this.txtThongTinLienHe.Size = new System.Drawing.Size(290, 25);
            this.txtThongTinLienHe.TabIndex = 7;

            // 
            // lblDiemTichLuy
            // 
            this.lblDiemTichLuy.AutoSize = true;
            this.lblDiemTichLuy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDiemTichLuy.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblDiemTichLuy.Location = new System.Drawing.Point(410, 69);
            this.lblDiemTichLuy.Name = "lblDiemTichLuy";
            this.lblDiemTichLuy.Size = new System.Drawing.Size(96, 17);
            this.lblDiemTichLuy.TabIndex = 8;
            this.lblDiemTichLuy.Text = "Điểm tích lũy:";

            // 
            // txtDiemTichLuy (Ô chỉ đọc #F0F0F0)
            // 
            this.txtDiemTichLuy.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.txtDiemTichLuy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDiemTichLuy.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtDiemTichLuy.Location = new System.Drawing.Point(540, 65);
            this.txtDiemTichLuy.Name = "txtDiemTichLuy";
            this.txtDiemTichLuy.ReadOnly = true;
            this.txtDiemTichLuy.Size = new System.Drawing.Size(290, 25);
            this.txtDiemTichLuy.TabIndex = 9;
            this.txtDiemTichLuy.TabStop = false;

            // 
            // btnThem (Nút chính cam #E8692F)
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnThem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(410, 102);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(96, 34);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // 
            // btnSua (Nút phụ: nền trắng, viền & chữ cam #E8692F)
            // 
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnSua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnSua.Location = new System.Drawing.Point(516, 102);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(96, 34);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            // 
            // btnXoa (Nút xóa: nền trắng, viền & chữ đỏ #C62828)
            // 
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(255, 224, 224);
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 240, 240);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXoa.Location = new System.Drawing.Point(622, 102);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(96, 34);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // 
            // btnLamMoi (Nút phụ: nền trắng, viền & chữ cam #E8692F)
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnLamMoi.FlatAppearance.BorderSize = 1;
            this.btnLamMoi.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnLamMoi.Location = new System.Drawing.Point(728, 102);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(102, 34);
            this.btnLamMoi.TabIndex = 13;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // 
            // frmHoiVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(960, 620);
            // Thứ tự Add cho Dock: Fill -> Bottom -> Top dưới -> Top trên cùng
            this.Controls.Add(this.pnlBang);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.pnlTimKiem);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmHoiVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý hội viên";
            this.Load += new System.EventHandler(this.frmHoiVien_Load);

            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.pnlBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoiVien)).EndInit();
            this.pnlDuoi.ResumeLayout(false);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Panel pnlDuongKeHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Panel pnlBang;
        private System.Windows.Forms.DataGridView dgvHoiVien;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaHoiVien;
        private System.Windows.Forms.TextBox txtMaHoiVien;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblThongTinLienHe;
        private System.Windows.Forms.TextBox txtThongTinLienHe;
        private System.Windows.Forms.Label lblDiemTichLuy;
        private System.Windows.Forms.TextBox txtDiemTichLuy;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
    }
}