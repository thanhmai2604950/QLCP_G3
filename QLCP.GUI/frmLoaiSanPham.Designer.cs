namespace QLCP.GUI
{
    partial class frmLoaiSanPham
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
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblTimKiem = new System.Windows.Forms.Label();
            this.pnlTimKiemBox = new System.Windows.Forms.Panel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();

            this.dgvLoaiSanPham = new System.Windows.Forms.DataGridView();

            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.lblTieuDeThongTin = new System.Windows.Forms.Label();
            this.lblCheDo = new System.Windows.Forms.Label();
            this.tlpThongTin = new System.Windows.Forms.TableLayoutPanel();
            this.lblMaLoai = new System.Windows.Forms.Label();
            this.lblTenLoai = new System.Windows.Forms.Label();
            this.pnlMaLoai = new System.Windows.Forms.Panel();
            this.txtMaLoai = new System.Windows.Forms.TextBox();
            this.pnlTenLoai = new System.Windows.Forms.Panel();
            this.txtTenLoai = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnNhapMoi = new System.Windows.Forms.Button();

            this.pnlTimKiemBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiSanPham)).BeginInit();
            this.pnlThongTin.SuspendLayout();
            this.tlpThongTin.SuspendLayout();
            this.pnlMaLoai.SuspendLayout();
            this.pnlTenLoai.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTimKiem
            // 
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblTimKiem.Location = new System.Drawing.Point(18, 12);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(78, 34);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";
            this.lblTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlTimKiemBox
            // 
            this.pnlTimKiemBox.BackColor = System.Drawing.Color.White;
            this.pnlTimKiemBox.Controls.Add(this.txtTimKiem);
            this.pnlTimKiemBox.Location = new System.Drawing.Point(100, 12);
            this.pnlTimKiemBox.Name = "pnlTimKiemBox";
            this.pnlTimKiemBox.Size = new System.Drawing.Size(340, 34);
            this.pnlTimKiemBox.TabIndex = 1;
            this.pnlTimKiemBox.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTimKiem.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtTimKiem.Location = new System.Drawing.Point(10, 8);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(320, 22);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);

            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(212, 92, 30);
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(452, 12);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(108, 34);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 245, 236);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnLamMoi.Location = new System.Drawing.Point(572, 12);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnLamMoi.Size = new System.Drawing.Size(112, 34);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.btnLamMoi.Paint += new System.Windows.Forms.PaintEventHandler(this.btnLamMoi_Paint);

            // 
            // dgvLoaiSanPham
            // 
            this.dgvLoaiSanPham.AllowUserToAddRows = false;
            this.dgvLoaiSanPham.AllowUserToDeleteRows = false;
            this.dgvLoaiSanPham.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 243, 230);
            altRowStyle.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            altRowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(252, 217, 182);
            altRowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(45, 28, 18);
            this.dgvLoaiSanPham.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvLoaiSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLoaiSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoaiSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dgvLoaiSanPham.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(120, 68, 38);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(120, 68, 38);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLoaiSanPham.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvLoaiSanPham.ColumnHeadersHeight = 36;
            this.dgvLoaiSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            rowStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(252, 217, 182);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(45, 28, 18);
            rowStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLoaiSanPham.DefaultCellStyle = rowStyle;
            this.dgvLoaiSanPham.EnableHeadersVisualStyles = false;
            this.dgvLoaiSanPham.GridColor = System.Drawing.Color.FromArgb(235, 224, 212);
            this.dgvLoaiSanPham.Location = new System.Drawing.Point(18, 56);
            this.dgvLoaiSanPham.MultiSelect = false;
            this.dgvLoaiSanPham.Name = "dgvLoaiSanPham";
            this.dgvLoaiSanPham.ReadOnly = true;
            this.dgvLoaiSanPham.RowHeadersVisible = false;
            this.dgvLoaiSanPham.RowHeadersWidth = 51;
            this.dgvLoaiSanPham.RowTemplate.Height = 32;
            this.dgvLoaiSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoaiSanPham.Size = new System.Drawing.Size(974, 416);
            this.dgvLoaiSanPham.TabIndex = 4;
            this.dgvLoaiSanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoaiSanPham_CellClick);

            // 
            // pnlThongTin
            // 
            this.pnlThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlThongTin.BackColor = System.Drawing.Color.White;
            this.pnlThongTin.Controls.Add(this.btnThem);
            this.pnlThongTin.Controls.Add(this.btnSua);
            this.pnlThongTin.Controls.Add(this.btnXoa);
            this.pnlThongTin.Controls.Add(this.btnNhapMoi);
            this.pnlThongTin.Controls.Add(this.tlpThongTin);
            this.pnlThongTin.Controls.Add(this.lblCheDo);
            this.pnlThongTin.Controls.Add(this.lblTieuDeThongTin);
            this.pnlThongTin.Location = new System.Drawing.Point(18, 482);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(974, 154);
            this.pnlThongTin.TabIndex = 5;
            this.pnlThongTin.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKhung_Paint);

            // 
            // lblTieuDeThongTin
            // 
            this.lblTieuDeThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeThongTin.ForeColor = System.Drawing.Color.FromArgb(120, 68, 38);
            this.lblTieuDeThongTin.Location = new System.Drawing.Point(16, 8);
            this.lblTieuDeThongTin.Name = "lblTieuDeThongTin";
            this.lblTieuDeThongTin.Size = new System.Drawing.Size(220, 24);
            this.lblTieuDeThongTin.TabIndex = 0;
            this.lblTieuDeThongTin.Text = "Thông tin loại sản phẩm";
            this.lblTieuDeThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblCheDo
            // 
            this.lblCheDo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCheDo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCheDo.ForeColor = System.Drawing.Color.FromArgb(120, 88, 68);
            this.lblCheDo.Location = new System.Drawing.Point(240, 8);
            this.lblCheDo.Name = "lblCheDo";
            this.lblCheDo.Size = new System.Drawing.Size(718, 24);
            this.lblCheDo.TabIndex = 1;
            this.lblCheDo.Text = "Chế độ: Thêm loại sản phẩm mới";
            this.lblCheDo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // tlpThongTin
            // 
            this.tlpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpThongTin.ColumnCount = 2;
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpThongTin.Controls.Add(this.lblMaLoai, 0, 0);
            this.tlpThongTin.Controls.Add(this.lblTenLoai, 1, 0);
            this.tlpThongTin.Controls.Add(this.pnlMaLoai, 0, 1);
            this.tlpThongTin.Controls.Add(this.pnlTenLoai, 1, 1);
            this.tlpThongTin.Location = new System.Drawing.Point(16, 36);
            this.tlpThongTin.Name = "tlpThongTin";
            this.tlpThongTin.RowCount = 2;
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpThongTin.Size = new System.Drawing.Size(942, 58);
            this.tlpThongTin.TabIndex = 2;

            // 
            // lblMaLoai
            // 
            this.lblMaLoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaLoai.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblMaLoai.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblMaLoai.Location = new System.Drawing.Point(0, 0);
            this.lblMaLoai.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblMaLoai.Name = "lblMaLoai";
            this.lblMaLoai.Size = new System.Drawing.Size(360, 22);
            this.lblMaLoai.TabIndex = 0;
            this.lblMaLoai.Text = "Mã loại *";
            this.lblMaLoai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblTenLoai
            // 
            this.lblTenLoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTenLoai.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblTenLoai.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblTenLoai.Location = new System.Drawing.Point(376, 0);
            this.lblTenLoai.Margin = new System.Windows.Forms.Padding(0);
            this.lblTenLoai.Name = "lblTenLoai";
            this.lblTenLoai.Size = new System.Drawing.Size(566, 22);
            this.lblTenLoai.TabIndex = 1;
            this.lblTenLoai.Text = "Tên loại *";
            this.lblTenLoai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlMaLoai
            // 
            this.pnlMaLoai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMaLoai.BackColor = System.Drawing.Color.White;
            this.pnlMaLoai.Controls.Add(this.txtMaLoai);
            this.pnlMaLoai.Location = new System.Drawing.Point(0, 24);
            this.pnlMaLoai.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlMaLoai.Name = "pnlMaLoai";
            this.pnlMaLoai.Size = new System.Drawing.Size(360, 29);
            this.pnlMaLoai.TabIndex = 2;
            this.pnlMaLoai.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtMaLoai
            // 
            this.txtMaLoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaLoai.BackColor = System.Drawing.Color.White;
            this.txtMaLoai.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMaLoai.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtMaLoai.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtMaLoai.Location = new System.Drawing.Point(10, 6);
            this.txtMaLoai.MaxLength = 10;
            this.txtMaLoai.Name = "txtMaLoai";
            this.txtMaLoai.Size = new System.Drawing.Size(340, 22);
            this.txtMaLoai.TabIndex = 0;

            // 
            // pnlTenLoai
            // 
            this.pnlTenLoai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTenLoai.BackColor = System.Drawing.Color.White;
            this.pnlTenLoai.Controls.Add(this.txtTenLoai);
            this.pnlTenLoai.Location = new System.Drawing.Point(376, 24);
            this.pnlTenLoai.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.pnlTenLoai.Name = "pnlTenLoai";
            this.pnlTenLoai.Size = new System.Drawing.Size(566, 29);
            this.pnlTenLoai.TabIndex = 3;
            this.pnlTenLoai.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtTenLoai
            // 
            this.txtTenLoai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenLoai.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenLoai.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTenLoai.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtTenLoai.Location = new System.Drawing.Point(10, 6);
            this.txtTenLoai.MaxLength = 100;
            this.txtTenLoai.Name = "txtTenLoai";
            this.txtTenLoai.Size = new System.Drawing.Size(546, 22);
            this.txtTenLoai.TabIndex = 0;

            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(212, 92, 30);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(518, 106);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(102, 34);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnSua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 245, 236);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnSua.Location = new System.Drawing.Point(630, 106);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(102, 34);
            this.btnSua.TabIndex = 4;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(198, 65, 48);
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 238, 236);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(198, 65, 48);
            this.btnXoa.Location = new System.Drawing.Point(742, 106);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(102, 34);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // 
            // btnNhapMoi
            // 
            this.btnNhapMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNhapMoi.BackColor = System.Drawing.Color.White;
            this.btnNhapMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhapMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(140, 114, 90);
            this.btnNhapMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.btnNhapMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNhapMoi.ForeColor = System.Drawing.Color.FromArgb(92, 68, 50);
            this.btnNhapMoi.Location = new System.Drawing.Point(854, 106);
            this.btnNhapMoi.Name = "btnNhapMoi";
            this.btnNhapMoi.Size = new System.Drawing.Size(104, 34);
            this.btnNhapMoi.TabIndex = 6;
            this.btnNhapMoi.Text = "Nhập mới";
            this.btnNhapMoi.UseVisualStyleBackColor = false;
            this.btnNhapMoi.Click += new System.EventHandler(this.btnNhapMoi_Click);

            // 
            // frmLoaiSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1010, 650);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.dgvLoaiSanPham);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.pnlTimKiemBox);
            this.Controls.Add(this.lblTimKiem);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmLoaiSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý loại sản phẩm";
            this.Load += new System.EventHandler(this.frmLoaiSanPham_Load);

            this.pnlTimKiemBox.ResumeLayout(false);
            this.pnlTimKiemBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiSanPham)).EndInit();
            this.pnlThongTin.ResumeLayout(false);
            this.tlpThongTin.ResumeLayout(false);
            this.pnlMaLoai.ResumeLayout(false);
            this.pnlMaLoai.PerformLayout();
            this.pnlTenLoai.ResumeLayout(false);
            this.pnlTenLoai.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.Panel pnlTimKiemBox;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvLoaiSanPham;
        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Label lblTieuDeThongTin;
        private System.Windows.Forms.Label lblCheDo;
        private System.Windows.Forms.TableLayoutPanel tlpThongTin;
        private System.Windows.Forms.Label lblMaLoai;
        private System.Windows.Forms.Label lblTenLoai;
        private System.Windows.Forms.Panel pnlMaLoai;
        private System.Windows.Forms.TextBox txtMaLoai;
        private System.Windows.Forms.Panel pnlTenLoai;
        private System.Windows.Forms.TextBox txtTenLoai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnNhapMoi;
    }
}