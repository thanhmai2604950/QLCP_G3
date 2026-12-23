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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnNangCao = new System.Windows.Forms.Button();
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
            // pnlTieuDe (Dải tiêu đề cao 72px, nền #FDEBDD)
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1080, 72);
            this.pnlTieuDe.TabIndex = 0;

            // 
            // lblTieuDe (24px đậm, cam #E8692F, IN HOA, căn giữa)
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 72);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "DANH SÁCH HỘI VIÊN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlTimKiem (Nền nội dung #FFF7F0, cao 60px)
            // 
            this.pnlTimKiem.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlTimKiem.Controls.Add(this.btnNangCao);
            this.pnlTimKiem.Controls.Add(this.btnTimKiem);
            this.pnlTimKiem.Controls.Add(this.txtTimKiem);
            this.pnlTimKiem.Controls.Add(this.lblTimKiem);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(0, 72);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(1080, 60);
            this.pnlTimKiem.TabIndex = 1;

            // 
            // lblTimKiem (Đỏ nâu #8B2E1F đậm theo Mẫu A)
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(139, 46, 31);
            this.lblTimKiem.Location = new System.Drawing.Point(24, 18);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(84, 21);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";

            // 
            // txtTimKiem (Rộng 320px, nền trắng, viền phẳng FixedSingle)
            // 
            this.txtTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTimKiem.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtTimKiem.Location = new System.Drawing.Point(116, 17);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(320, 25);
            this.txtTimKiem.TabIndex = 1;

            // 
            // btnTimKiem (Nút chính cam #E8692F, hover #D2581F, pressed #B84A18)
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnTimKiem.FlatAppearance.BorderSize = 1;
            this.btnTimKiem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnTimKiem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(448, 12);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(110, 36);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            // 
            // btnNangCao (nút thường viền cam)
            // 
            this.btnNangCao.BackColor = System.Drawing.Color.White;
            this.btnNangCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNangCao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnNangCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNangCao.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnNangCao.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnNangCao.Location = new System.Drawing.Point(570, 12);
            this.btnNangCao.Name = "btnNangCao";
            this.btnNangCao.Size = new System.Drawing.Size(170, 36);
            this.btnNangCao.TabIndex = 3;
            this.btnNangCao.Text = "Tìm kiếm nâng cao";
            this.btnNangCao.UseVisualStyleBackColor = false;
            this.btnNangCao.Click += new System.EventHandler(this.btnNangCao_Click);

            // 
            // pnlBang (Padding 24px đều hai bên)
            // 
            this.pnlBang.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlBang.Controls.Add(this.dgvHoiVien);
            this.pnlBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBang.Location = new System.Drawing.Point(0, 132);
            this.pnlBang.Name = "pnlBang";
            this.pnlBang.Padding = new System.Windows.Forms.Padding(24, 0, 24, 12);
            this.pnlBang.Size = new System.Drawing.Size(1080, 376);
            this.pnlBang.TabIndex = 2;

            // 
            // dgvHoiVien (Mẫu A: header #6B3E26 cao 34px, dòng xen kẽ #FFF3E8 cao 28px, chọn #F9C9A5)
            // 
            this.dgvHoiVien.AllowUserToAddRows = false;
            this.dgvHoiVien.AllowUserToDeleteRows = false;
            this.dgvHoiVien.AllowUserToResizeRows = false;
            this.dgvHoiVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoiVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvHoiVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvHoiVien.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHoiVien.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvHoiVien.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvHoiVien.ColumnHeadersHeight = 34;
            this.dgvHoiVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            defaultRowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            defaultRowStyle.BackColor = System.Drawing.Color.White;
            defaultRowStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            defaultRowStyle.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            defaultRowStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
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
            this.dgvHoiVien.Location = new System.Drawing.Point(24, 0);
            this.dgvHoiVien.MultiSelect = false;
            this.dgvHoiVien.Name = "dgvHoiVien";
            this.dgvHoiVien.ReadOnly = true;
            this.dgvHoiVien.RowHeadersVisible = false;
            this.dgvHoiVien.RowTemplate.Height = 28;
            this.dgvHoiVien.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvHoiVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoiVien.Size = new System.Drawing.Size(1032, 364);
            this.dgvHoiVien.TabIndex = 0;
            this.dgvHoiVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoiVien_CellClick);

            // 
            // pnlDuoi (Padding 24px dưới/trái/phải)
            // 
            this.pnlDuoi.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlDuoi.Controls.Add(this.grpThongTin);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 508);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Padding = new System.Windows.Forms.Padding(24, 0, 24, 24);
            this.pnlDuoi.Size = new System.Drawing.Size(1080, 180);
            this.pnlDuoi.TabIndex = 3;

            // 
            // grpThongTin (Nền trắng, viền chuẩn, tiêu đề nâu đậm #3B2418)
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
            this.grpThongTin.Location = new System.Drawing.Point(24, 0);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(1032, 156);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin hội viên";

            // 
            // lblMaHoiVien
            // 
            this.lblMaHoiVien.AutoSize = true;
            this.lblMaHoiVien.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMaHoiVien.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblMaHoiVien.Location = new System.Drawing.Point(24, 34);
            this.lblMaHoiVien.Name = "lblMaHoiVien";
            this.lblMaHoiVien.Size = new System.Drawing.Size(87, 17);
            this.lblMaHoiVien.TabIndex = 0;
            this.lblMaHoiVien.Text = "Mã hội viên:";

            // 
            // txtMaHoiVien (Ô chỉ đọc #F0F0F0, viền phẳng FixedSingle)
            // 
            this.txtMaHoiVien.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.txtMaHoiVien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaHoiVien.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtMaHoiVien.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtMaHoiVien.Location = new System.Drawing.Point(140, 30);
            this.txtMaHoiVien.Name = "txtMaHoiVien";
            this.txtMaHoiVien.ReadOnly = true;
            this.txtMaHoiVien.Size = new System.Drawing.Size(280, 25);
            this.txtMaHoiVien.TabIndex = 1;
            this.txtMaHoiVien.TabStop = false;

            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblHoTen.Location = new System.Drawing.Point(24, 72);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(55, 17);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.Text = "Họ tên:";

            // 
            // txtHoTen
            // 
            this.txtHoTen.BackColor = System.Drawing.Color.White;
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtHoTen.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtHoTen.Location = new System.Drawing.Point(140, 68);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(280, 25);
            this.txtHoTen.TabIndex = 3;

            // 
            // lblSoDienThoai
            // 
            this.lblSoDienThoai.AutoSize = true;
            this.lblSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSoDienThoai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblSoDienThoai.Location = new System.Drawing.Point(24, 110);
            this.lblSoDienThoai.Name = "lblSoDienThoai";
            this.lblSoDienThoai.Size = new System.Drawing.Size(96, 17);
            this.lblSoDienThoai.TabIndex = 4;
            this.lblSoDienThoai.Text = "Số điện thoại:";

            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.BackColor = System.Drawing.Color.White;
            this.txtSoDienThoai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtSoDienThoai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtSoDienThoai.Location = new System.Drawing.Point(140, 106);
            this.txtSoDienThoai.MaxLength = 10;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.Size = new System.Drawing.Size(280, 25);
            this.txtSoDienThoai.TabIndex = 5;

            // 
            // lblThongTinLienHe
            // 
            this.lblThongTinLienHe.AutoSize = true;
            this.lblThongTinLienHe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblThongTinLienHe.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblThongTinLienHe.Location = new System.Drawing.Point(464, 34);
            this.lblThongTinLienHe.Name = "lblThongTinLienHe";
            this.lblThongTinLienHe.Size = new System.Drawing.Size(121, 17);
            this.lblThongTinLienHe.TabIndex = 6;
            this.lblThongTinLienHe.Text = "Thông tin liên hệ:";

            // 
            // txtThongTinLienHe
            // 
            this.txtThongTinLienHe.BackColor = System.Drawing.Color.White;
            this.txtThongTinLienHe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtThongTinLienHe.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtThongTinLienHe.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtThongTinLienHe.Location = new System.Drawing.Point(604, 30);
            this.txtThongTinLienHe.Name = "txtThongTinLienHe";
            this.txtThongTinLienHe.Size = new System.Drawing.Size(344, 25);
            this.txtThongTinLienHe.TabIndex = 7;

            // 
            // lblDiemTichLuy
            // 
            this.lblDiemTichLuy.AutoSize = true;
            this.lblDiemTichLuy.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDiemTichLuy.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblDiemTichLuy.Location = new System.Drawing.Point(464, 72);
            this.lblDiemTichLuy.Name = "lblDiemTichLuy";
            this.lblDiemTichLuy.Size = new System.Drawing.Size(96, 17);
            this.lblDiemTichLuy.TabIndex = 8;
            this.lblDiemTichLuy.Text = "Điểm tích lũy:";

            // 
            // txtDiemTichLuy (Ô chỉ đọc #F0F0F0, viền phẳng FixedSingle)
            // 
            this.txtDiemTichLuy.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.txtDiemTichLuy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiemTichLuy.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDiemTichLuy.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtDiemTichLuy.Location = new System.Drawing.Point(604, 68);
            this.txtDiemTichLuy.Name = "txtDiemTichLuy";
            this.txtDiemTichLuy.ReadOnly = true;
            this.txtDiemTichLuy.Size = new System.Drawing.Size(344, 25);
            this.txtDiemTichLuy.TabIndex = 9;
            this.txtDiemTichLuy.TabStop = false;

            // 
            // btnThem (Nút chính 110x36, nền cam #E8692F, chữ trắng đậm)
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThem.FlatAppearance.BorderSize = 1;
            this.btnThem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnThem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(464, 102);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(110, 36);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // 
            // btnSua (Nút thường 110x36, nền trắng, viền & chữ cam #E8692F)
            // 
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnSua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnSua.Location = new System.Drawing.Point(586, 102);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(110, 36);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            // 
            // btnXoa (Nút xóa 110x36, nền trắng, viền & chữ đỏ #C62828)
            // 
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(255, 224, 224);
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 240, 240);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXoa.Location = new System.Drawing.Point(708, 102);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(110, 36);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // 
            // btnLamMoi (Nút thường 118x36, nền trắng, viền & chữ cam #E8692F)
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnLamMoi.FlatAppearance.BorderSize = 1;
            this.btnLamMoi.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnLamMoi.Location = new System.Drawing.Point(830, 102);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(118, 36);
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
            this.ClientSize = new System.Drawing.Size(1080, 688);
            // Thứ tự Add cho Dock: Fill -> Bottom -> Top dưới -> Top trên cùng
            this.Controls.Add(this.pnlBang);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.pnlTimKiem);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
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
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnNangCao;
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