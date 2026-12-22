namespace QLCP.GUI
{
    partial class frmSanPham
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
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblTimKiem = new System.Windows.Forms.Label();
            this.pnlTimKiemBox = new System.Windows.Forms.Panel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnThuGon = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();

            this.pnlBoLoc = new System.Windows.Forms.Panel();
            this.tlpBoLoc = new System.Windows.Forms.TableLayoutPanel();
            this.lblLoaiSanPham = new System.Windows.Forms.Label();
            this.lblDonGiaTu = new System.Windows.Forms.Label();
            this.lblDonGiaDen = new System.Windows.Forms.Label();
            this.cboLoaiSanPham = new System.Windows.Forms.ComboBox();
            this.pnlDonGiaTu = new System.Windows.Forms.Panel();
            this.txtDonGiaTu = new System.Windows.Forms.TextBox();
            this.pnlDonGiaDen = new System.Windows.Forms.Panel();
            this.txtDonGiaDen = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();

            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.colMaSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.lblTieuDeThongTin = new System.Windows.Forms.Label();
            this.lblCheDo = new System.Windows.Forms.Label();
            this.tlpThongTin = new System.Windows.Forms.TableLayoutPanel();
            this.lblMaSanPham = new System.Windows.Forms.Label();
            this.lblTenSanPham = new System.Windows.Forms.Label();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.pnlMaSanPham = new System.Windows.Forms.Panel();
            this.txtMaSanPham = new System.Windows.Forms.TextBox();
            this.pnlTenSanPham = new System.Windows.Forms.Panel();
            this.txtTenSanPham = new System.Windows.Forms.TextBox();
            this.pnlDonGia = new System.Windows.Forms.Panel();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.lblMaLoai = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.cboMaLoai = new System.Windows.Forms.ComboBox();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.pnlMoTa = new System.Windows.Forms.Panel();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnNhapMoi = new System.Windows.Forms.Button();

            this.pnlTimKiemBox.SuspendLayout();
            this.pnlBoLoc.SuspendLayout();
            this.tlpBoLoc.SuspendLayout();
            this.pnlDonGiaTu.SuspendLayout();
            this.pnlDonGiaDen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.pnlThongTin.SuspendLayout();
            this.tlpThongTin.SuspendLayout();
            this.pnlMaSanPham.SuspendLayout();
            this.pnlTenSanPham.SuspendLayout();
            this.pnlDonGia.SuspendLayout();
            this.pnlMoTa.SuspendLayout();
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
            this.txtTimKiem.Size = new System.Drawing.Size(320, 18);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OTimKiem_KeyDown);

            // 
            // btnThuGon
            // 
            this.btnThuGon.BackColor = System.Drawing.Color.White;
            this.btnThuGon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThuGon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnThuGon.FlatAppearance.BorderSize = 1;
            this.btnThuGon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 245, 236);
            this.btnThuGon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThuGon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnThuGon.ForeColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnThuGon.Location = new System.Drawing.Point(452, 12);
            this.btnThuGon.Name = "btnThuGon";
            this.btnThuGon.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnThuGon.Size = new System.Drawing.Size(136, 34);
            this.btnThuGon.TabIndex = 2;
            this.btnThuGon.Text = "Thu gọn";
            this.btnThuGon.UseVisualStyleBackColor = false;
            this.btnThuGon.Click += new System.EventHandler(this.btnThuGon_Click);
            this.btnThuGon.Paint += new System.Windows.Forms.PaintEventHandler(this.btnThuGon_Paint);

            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnLamMoi.FlatAppearance.BorderSize = 1;
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 245, 236);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnLamMoi.Location = new System.Drawing.Point(600, 12);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnLamMoi.Size = new System.Drawing.Size(112, 34);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            this.btnLamMoi.Paint += new System.Windows.Forms.PaintEventHandler(this.btnLamMoi_Paint);

            // 
            // pnlBoLoc
            // 
            this.pnlBoLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBoLoc.BackColor = System.Drawing.Color.White;
            this.pnlBoLoc.Controls.Add(this.btnTimKiem);
            this.pnlBoLoc.Controls.Add(this.tlpBoLoc);
            this.pnlBoLoc.Location = new System.Drawing.Point(18, 56);
            this.pnlBoLoc.Name = "pnlBoLoc";
            this.pnlBoLoc.Size = new System.Drawing.Size(974, 108);
            this.pnlBoLoc.TabIndex = 4;
            this.pnlBoLoc.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKhung_Paint);

            // 
            // tlpBoLoc
            // 
            this.tlpBoLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpBoLoc.ColumnCount = 3;
            this.tlpBoLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpBoLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpBoLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpBoLoc.Controls.Add(this.lblLoaiSanPham, 0, 0);
            this.tlpBoLoc.Controls.Add(this.lblDonGiaTu, 1, 0);
            this.tlpBoLoc.Controls.Add(this.lblDonGiaDen, 2, 0);
            this.tlpBoLoc.Controls.Add(this.cboLoaiSanPham, 0, 1);
            this.tlpBoLoc.Controls.Add(this.pnlDonGiaTu, 1, 1);
            this.tlpBoLoc.Controls.Add(this.pnlDonGiaDen, 2, 1);
            this.tlpBoLoc.Location = new System.Drawing.Point(16, 8);
            this.tlpBoLoc.Name = "tlpBoLoc";
            this.tlpBoLoc.RowCount = 2;
            this.tlpBoLoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpBoLoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpBoLoc.Size = new System.Drawing.Size(942, 56);
            this.tlpBoLoc.TabIndex = 0;

            // 
            // lblLoaiSanPham
            // 
            this.lblLoaiSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoaiSanPham.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblLoaiSanPham.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblLoaiSanPham.Location = new System.Drawing.Point(0, 0);
            this.lblLoaiSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblLoaiSanPham.Name = "lblLoaiSanPham";
            this.lblLoaiSanPham.Size = new System.Drawing.Size(298, 22);
            this.lblLoaiSanPham.TabIndex = 0;
            this.lblLoaiSanPham.Text = "Loại sản phẩm";
            this.lblLoaiSanPham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblDonGiaTu
            // 
            this.lblDonGiaTu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDonGiaTu.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblDonGiaTu.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblDonGiaTu.Location = new System.Drawing.Point(314, 0);
            this.lblDonGiaTu.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblDonGiaTu.Name = "lblDonGiaTu";
            this.lblDonGiaTu.Size = new System.Drawing.Size(298, 22);
            this.lblDonGiaTu.TabIndex = 1;
            this.lblDonGiaTu.Text = "Đơn giá từ";
            this.lblDonGiaTu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblDonGiaDen
            // 
            this.lblDonGiaDen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDonGiaDen.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblDonGiaDen.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblDonGiaDen.Location = new System.Drawing.Point(628, 0);
            this.lblDonGiaDen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblDonGiaDen.Name = "lblDonGiaDen";
            this.lblDonGiaDen.Size = new System.Drawing.Size(314, 22);
            this.lblDonGiaDen.TabIndex = 2;
            this.lblDonGiaDen.Text = "Đơn giá đến";
            this.lblDonGiaDen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // cboLoaiSanPham
            // 
            this.cboLoaiSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLoaiSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiSanPham.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboLoaiSanPham.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.cboLoaiSanPham.FormattingEnabled = true;
            this.cboLoaiSanPham.Location = new System.Drawing.Point(0, 26);
            this.cboLoaiSanPham.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this.cboLoaiSanPham.Name = "cboLoaiSanPham";
            this.cboLoaiSanPham.Size = new System.Drawing.Size(298, 25);
            this.cboLoaiSanPham.TabIndex = 3;
            this.cboLoaiSanPham.SelectedIndexChanged += new System.EventHandler(this.cboLoaiSanPham_SelectedIndexChanged);

            // 
            // pnlDonGiaTu
            // 
            this.pnlDonGiaTu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDonGiaTu.BackColor = System.Drawing.Color.White;
            this.pnlDonGiaTu.Controls.Add(this.txtDonGiaTu);
            this.pnlDonGiaTu.Location = new System.Drawing.Point(314, 24);
            this.pnlDonGiaTu.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlDonGiaTu.Name = "pnlDonGiaTu";
            this.pnlDonGiaTu.Size = new System.Drawing.Size(298, 29);
            this.pnlDonGiaTu.TabIndex = 4;
            this.pnlDonGiaTu.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtDonGiaTu
            // 
            this.txtDonGiaTu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDonGiaTu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDonGiaTu.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDonGiaTu.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtDonGiaTu.Location = new System.Drawing.Point(10, 6);
            this.txtDonGiaTu.MaxLength = 15;
            this.txtDonGiaTu.Name = "txtDonGiaTu";
            this.txtDonGiaTu.Size = new System.Drawing.Size(278, 18);
            this.txtDonGiaTu.TabIndex = 0;
            this.txtDonGiaTu.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OTimKiem_KeyDown);

            // 
            // pnlDonGiaDen
            // 
            this.pnlDonGiaDen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDonGiaDen.BackColor = System.Drawing.Color.White;
            this.pnlDonGiaDen.Controls.Add(this.txtDonGiaDen);
            this.pnlDonGiaDen.Location = new System.Drawing.Point(628, 24);
            this.pnlDonGiaDen.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.pnlDonGiaDen.Name = "pnlDonGiaDen";
            this.pnlDonGiaDen.Size = new System.Drawing.Size(314, 29);
            this.pnlDonGiaDen.TabIndex = 5;
            this.pnlDonGiaDen.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtDonGiaDen
            // 
            this.txtDonGiaDen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDonGiaDen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDonGiaDen.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDonGiaDen.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtDonGiaDen.Location = new System.Drawing.Point(10, 6);
            this.txtDonGiaDen.MaxLength = 15;
            this.txtDonGiaDen.Name = "txtDonGiaDen";
            this.txtDonGiaDen.Size = new System.Drawing.Size(294, 18);
            this.txtDonGiaDen.TabIndex = 0;
            this.txtDonGiaDen.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OTimKiem_KeyDown);

            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnTimKiem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiem.FlatAppearance.BorderSize = 0;
            this.btnTimKiem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(212, 92, 30);
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(854, 68);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(104, 30);
            this.btnTimKiem.TabIndex = 1;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);


            // 
            // dgvSanPham
            // 
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.AllowUserToDeleteRows = false;
            this.dgvSanPham.AllowUserToResizeRows = false;
            this.dgvSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSanPham.AutoGenerateColumns = false;
            this.dgvSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dgvSanPham.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvSanPham.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvSanPham.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(120, 68, 38);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(120, 68, 38);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSanPham.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvSanPham.ColumnHeadersHeight = 36;
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvSanPham.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaSanPham,
                this.colTenSanPham,
                this.colDonGia,
                this.colMoTa,
                this.colTrangThai,
                this.colMaLoai
            });

            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            rowStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(252, 217, 182);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(45, 28, 18);
            this.dgvSanPham.DefaultCellStyle = rowStyle;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 243, 230);
            altRowStyle.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            altRowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(252, 217, 182);
            altRowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(45, 28, 18);
            this.dgvSanPham.AlternatingRowsDefaultCellStyle = altRowStyle;

            this.dgvSanPham.EnableHeadersVisualStyles = false;
            this.dgvSanPham.GridColor = System.Drawing.Color.FromArgb(235, 224, 212);
            this.dgvSanPham.Location = new System.Drawing.Point(18, 174);
            this.dgvSanPham.MultiSelect = false;
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersVisible = false;
            this.dgvSanPham.RowTemplate.Height = 32;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(974, 246);
            this.dgvSanPham.TabIndex = 5;
            this.dgvSanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSanPham_CellClick);

            // 
            // colMaSanPham
            // 
            this.colMaSanPham.DataPropertyName = "MaSanPham";
            this.colMaSanPham.HeaderText = "Mã sản phẩm";
            this.colMaSanPham.MinimumWidth = 95;
            this.colMaSanPham.Name = "colMaSanPham";
            this.colMaSanPham.ReadOnly = true;
            this.colMaSanPham.Width = 110;

            // 
            // colTenSanPham
            // 
            this.colTenSanPham.DataPropertyName = "TenSanPham";
            this.colTenSanPham.HeaderText = "Tên sản phẩm";
            this.colTenSanPham.MinimumWidth = 150;
            this.colTenSanPham.Name = "colTenSanPham";
            this.colTenSanPham.ReadOnly = true;
            this.colTenSanPham.Width = 200;

            // 
            // colDonGia
            // 
            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.MinimumWidth = 90;
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            this.colDonGia.Width = 105;

            // 
            // colMoTa
            // 
            this.colMoTa.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colMoTa.DataPropertyName = "MoTa";
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.MinimumWidth = 180;
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.ReadOnly = true;

            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 130;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.Width = 150;

            // 
            // colMaLoai
            // 
            this.colMaLoai.DataPropertyName = "MaLoai";
            this.colMaLoai.HeaderText = "Mã loại";
            this.colMaLoai.MinimumWidth = 80;
            this.colMaLoai.Name = "colMaLoai";
            this.colMaLoai.ReadOnly = true;
            this.colMaLoai.Width = 95;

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
            this.pnlThongTin.Location = new System.Drawing.Point(18, 430);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new System.Drawing.Size(974, 206);
            this.pnlThongTin.TabIndex = 6;
            this.pnlThongTin.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKhung_Paint);

            // 
            // lblTieuDeThongTin
            // 
            this.lblTieuDeThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeThongTin.ForeColor = System.Drawing.Color.FromArgb(120, 68, 38);
            this.lblTieuDeThongTin.Location = new System.Drawing.Point(16, 8);
            this.lblTieuDeThongTin.Name = "lblTieuDeThongTin";
            this.lblTieuDeThongTin.Size = new System.Drawing.Size(200, 24);
            this.lblTieuDeThongTin.TabIndex = 0;
            this.lblTieuDeThongTin.Text = "Thông tin sản phẩm";
            this.lblTieuDeThongTin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblCheDo
            // 
            this.lblCheDo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCheDo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCheDo.ForeColor = System.Drawing.Color.FromArgb(120, 88, 68);
            this.lblCheDo.Location = new System.Drawing.Point(220, 8);
            this.lblCheDo.Name = "lblCheDo";
            this.lblCheDo.Size = new System.Drawing.Size(738, 24);
            this.lblCheDo.TabIndex = 1;
            this.lblCheDo.Text = "Chế độ: Thêm sản phẩm mới";
            this.lblCheDo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // tlpThongTin
            // 
            this.tlpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpThongTin.ColumnCount = 3;
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpThongTin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpThongTin.Controls.Add(this.lblMaSanPham, 0, 0);
            this.tlpThongTin.Controls.Add(this.lblTenSanPham, 1, 0);
            this.tlpThongTin.Controls.Add(this.lblDonGia, 2, 0);
            this.tlpThongTin.Controls.Add(this.pnlMaSanPham, 0, 1);
            this.tlpThongTin.Controls.Add(this.pnlTenSanPham, 1, 1);
            this.tlpThongTin.Controls.Add(this.pnlDonGia, 2, 1);
            this.tlpThongTin.Controls.Add(this.lblMaLoai, 0, 2);
            this.tlpThongTin.Controls.Add(this.lblTrangThai, 1, 2);
            this.tlpThongTin.Controls.Add(this.lblMoTa, 2, 2);
            this.tlpThongTin.Controls.Add(this.cboMaLoai, 0, 3);
            this.tlpThongTin.Controls.Add(this.cboTrangThai, 1, 3);
            this.tlpThongTin.Controls.Add(this.pnlMoTa, 2, 3);
            this.tlpThongTin.Location = new System.Drawing.Point(16, 36);
            this.tlpThongTin.Name = "tlpThongTin";
            this.tlpThongTin.RowCount = 4;
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpThongTin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpThongTin.Size = new System.Drawing.Size(942, 114);
            this.tlpThongTin.TabIndex = 2;

            // 
            // lblMaSanPham
            // 
            this.lblMaSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaSanPham.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblMaSanPham.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblMaSanPham.Location = new System.Drawing.Point(0, 0);
            this.lblMaSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblMaSanPham.Name = "lblMaSanPham";
            this.lblMaSanPham.Size = new System.Drawing.Size(298, 22);
            this.lblMaSanPham.TabIndex = 0;
            this.lblMaSanPham.Text = "Mã sản phẩm *";
            this.lblMaSanPham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblTenSanPham
            // 
            this.lblTenSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTenSanPham.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblTenSanPham.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblTenSanPham.Location = new System.Drawing.Point(314, 0);
            this.lblTenSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblTenSanPham.Name = "lblTenSanPham";
            this.lblTenSanPham.Size = new System.Drawing.Size(298, 22);
            this.lblTenSanPham.TabIndex = 1;
            this.lblTenSanPham.Text = "Tên sản phẩm *";
            this.lblTenSanPham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblDonGia
            // 
            this.lblDonGia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDonGia.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblDonGia.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblDonGia.Location = new System.Drawing.Point(628, 0);
            this.lblDonGia.Margin = new System.Windows.Forms.Padding(0);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(314, 22);
            this.lblDonGia.TabIndex = 2;
            this.lblDonGia.Text = "Đơn giá (VNĐ) *";
            this.lblDonGia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlMaSanPham
            // 
            this.pnlMaSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMaSanPham.BackColor = System.Drawing.Color.White;
            this.pnlMaSanPham.Controls.Add(this.txtMaSanPham);
            this.pnlMaSanPham.Location = new System.Drawing.Point(0, 24);
            this.pnlMaSanPham.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlMaSanPham.Name = "pnlMaSanPham";
            this.pnlMaSanPham.Size = new System.Drawing.Size(298, 29);
            this.pnlMaSanPham.TabIndex = 3;
            this.pnlMaSanPham.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtMaSanPham
            // 
            this.txtMaSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaSanPham.BackColor = System.Drawing.Color.White;
            this.txtMaSanPham.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMaSanPham.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtMaSanPham.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtMaSanPham.Location = new System.Drawing.Point(10, 6);
            this.txtMaSanPham.MaxLength = 10;
            this.txtMaSanPham.Name = "txtMaSanPham";
            this.txtMaSanPham.Size = new System.Drawing.Size(278, 18);
            this.txtMaSanPham.TabIndex = 0;

            // 
            // pnlTenSanPham
            // 
            this.pnlTenSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTenSanPham.BackColor = System.Drawing.Color.White;
            this.pnlTenSanPham.Controls.Add(this.txtTenSanPham);
            this.pnlTenSanPham.Location = new System.Drawing.Point(314, 24);
            this.pnlTenSanPham.Margin = new System.Windows.Forms.Padding(0, 2, 16, 0);
            this.pnlTenSanPham.Name = "pnlTenSanPham";
            this.pnlTenSanPham.Size = new System.Drawing.Size(298, 29);
            this.pnlTenSanPham.TabIndex = 4;
            this.pnlTenSanPham.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtTenSanPham
            // 
            this.txtTenSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenSanPham.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenSanPham.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTenSanPham.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtTenSanPham.Location = new System.Drawing.Point(10, 6);
            this.txtTenSanPham.MaxLength = 100;
            this.txtTenSanPham.Name = "txtTenSanPham";
            this.txtTenSanPham.Size = new System.Drawing.Size(278, 18);
            this.txtTenSanPham.TabIndex = 0;

            // 
            // pnlDonGia
            // 
            this.pnlDonGia.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDonGia.BackColor = System.Drawing.Color.White;
            this.pnlDonGia.Controls.Add(this.txtDonGia);
            this.pnlDonGia.Location = new System.Drawing.Point(628, 24);
            this.pnlDonGia.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.pnlDonGia.Name = "pnlDonGia";
            this.pnlDonGia.Size = new System.Drawing.Size(314, 29);
            this.pnlDonGia.TabIndex = 5;
            this.pnlDonGia.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtDonGia
            // 
            this.txtDonGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDonGia.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDonGia.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtDonGia.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtDonGia.Location = new System.Drawing.Point(10, 6);
            this.txtDonGia.MaxLength = 13;
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Size = new System.Drawing.Size(294, 18);
            this.txtDonGia.TabIndex = 0;

            // 
            // lblMaLoai
            // 
            this.lblMaLoai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaLoai.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblMaLoai.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblMaLoai.Location = new System.Drawing.Point(0, 57);
            this.lblMaLoai.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblMaLoai.Name = "lblMaLoai";
            this.lblMaLoai.Size = new System.Drawing.Size(298, 22);
            this.lblMaLoai.TabIndex = 6;
            this.lblMaLoai.Text = "Loại sản phẩm *";
            this.lblMaLoai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblTrangThai.Location = new System.Drawing.Point(314, 57);
            this.lblTrangThai.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(298, 22);
            this.lblTrangThai.TabIndex = 7;
            this.lblTrangThai.Text = "Trạng thái *";
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblMoTa
            // 
            this.lblMoTa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this.lblMoTa.Location = new System.Drawing.Point(628, 57);
            this.lblMoTa.Margin = new System.Windows.Forms.Padding(0);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(314, 22);
            this.lblMoTa.TabIndex = 8;
            this.lblMoTa.Text = "Mô tả";
            this.lblMoTa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // cboMaLoai
            // 
            this.cboMaLoai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.cboMaLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaLoai.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboMaLoai.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.cboMaLoai.FormattingEnabled = true;
            this.cboMaLoai.Location = new System.Drawing.Point(0, 82);
            this.cboMaLoai.Margin = new System.Windows.Forms.Padding(0, 3, 16, 0);
            this.cboMaLoai.Name = "cboMaLoai";
            this.cboMaLoai.Size = new System.Drawing.Size(298, 25);
            this.cboMaLoai.TabIndex = 9;

            // 
            // cboTrangThai
            // 
            this.cboTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboTrangThai.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.cboTrangThai.FormattingEnabled = true;
            this.cboTrangThai.Items.AddRange(new object[] {
                "Đang kinh doanh",
                "Ngừng kinh doanh"
            });
            this.cboTrangThai.Location = new System.Drawing.Point(314, 82);
            this.cboTrangThai.Margin = new System.Windows.Forms.Padding(0, 3, 16, 0);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(298, 25);
            this.cboTrangThai.TabIndex = 10;

            // 
            // pnlMoTa
            // 
            this.pnlMoTa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMoTa.BackColor = System.Drawing.Color.White;
            this.pnlMoTa.Controls.Add(this.txtMoTa);
            this.pnlMoTa.Location = new System.Drawing.Point(628, 81);
            this.pnlMoTa.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.pnlMoTa.Name = "pnlMoTa";
            this.pnlMoTa.Size = new System.Drawing.Size(314, 29);
            this.pnlMoTa.TabIndex = 11;
            this.pnlMoTa.Paint += new System.Windows.Forms.PaintEventHandler(this.VeVienO_Paint);

            // 
            // txtMoTa
            // 
            this.txtMoTa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMoTa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtMoTa.ForeColor = System.Drawing.Color.FromArgb(55, 38, 28);
            this.txtMoTa.Location = new System.Drawing.Point(10, 6);
            this.txtMoTa.MaxLength = 255;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(294, 18);
            this.txtMoTa.TabIndex = 0;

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
            this.btnThem.Location = new System.Drawing.Point(518, 160);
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
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 245, 236);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(232, 106, 40);
            this.btnSua.Location = new System.Drawing.Point(630, 160);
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
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 238, 236);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(198, 65, 48);
            this.btnXoa.Location = new System.Drawing.Point(742, 160);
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
            this.btnNhapMoi.FlatAppearance.BorderSize = 1;
            this.btnNhapMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(248, 243, 238);
            this.btnNhapMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNhapMoi.ForeColor = System.Drawing.Color.FromArgb(92, 68, 50);
            this.btnNhapMoi.Location = new System.Drawing.Point(854, 160);
            this.btnNhapMoi.Name = "btnNhapMoi";
            this.btnNhapMoi.Size = new System.Drawing.Size(104, 34);
            this.btnNhapMoi.TabIndex = 6;
            this.btnNhapMoi.Text = "Nhập mới";
            this.btnNhapMoi.UseVisualStyleBackColor = false;
            this.btnNhapMoi.Click += new System.EventHandler(this.btnNhapMoi_Click);

            // 
            // frmSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1010, 650);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.dgvSanPham);
            this.Controls.Add(this.pnlBoLoc);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnThuGon);
            this.Controls.Add(this.pnlTimKiemBox);
            this.Controls.Add(this.lblTimKiem);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý sản phẩm";
            this.Load += new System.EventHandler(this.frmSanPham_Load);

            this.pnlTimKiemBox.ResumeLayout(false);
            this.pnlTimKiemBox.PerformLayout();
            this.pnlBoLoc.ResumeLayout(false);
            this.tlpBoLoc.ResumeLayout(false);
            this.pnlDonGiaTu.ResumeLayout(false);
            this.pnlDonGiaTu.PerformLayout();
            this.pnlDonGiaDen.ResumeLayout(false);
            this.pnlDonGiaDen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.pnlThongTin.ResumeLayout(false);
            this.tlpThongTin.ResumeLayout(false);
            this.pnlMaSanPham.ResumeLayout(false);
            this.pnlMaSanPham.PerformLayout();
            this.pnlTenSanPham.ResumeLayout(false);
            this.pnlTenSanPham.PerformLayout();
            this.pnlDonGia.ResumeLayout(false);
            this.pnlDonGia.PerformLayout();
            this.pnlMoTa.ResumeLayout(false);
            this.pnlMoTa.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.Panel pnlTimKiemBox;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnThuGon;
        private System.Windows.Forms.Button btnLamMoi;

        private System.Windows.Forms.Panel pnlBoLoc;
        private System.Windows.Forms.TableLayoutPanel tlpBoLoc;
        private System.Windows.Forms.Label lblLoaiSanPham;
        private System.Windows.Forms.Label lblDonGiaTu;
        private System.Windows.Forms.Label lblDonGiaDen;
        private System.Windows.Forms.ComboBox cboLoaiSanPham;
        private System.Windows.Forms.Panel pnlDonGiaTu;
        private System.Windows.Forms.TextBox txtDonGiaTu;
        private System.Windows.Forms.Panel pnlDonGiaDen;
        private System.Windows.Forms.TextBox txtDonGiaDen;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnXoaBoLoc;

        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLoai;

        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Label lblTieuDeThongTin;
        private System.Windows.Forms.Label lblCheDo;
        private System.Windows.Forms.TableLayoutPanel tlpThongTin;
        private System.Windows.Forms.Label lblMaSanPham;
        private System.Windows.Forms.Label lblTenSanPham;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.Panel pnlMaSanPham;
        private System.Windows.Forms.TextBox txtMaSanPham;
        private System.Windows.Forms.Panel pnlTenSanPham;
        private System.Windows.Forms.TextBox txtTenSanPham;
        private System.Windows.Forms.Panel pnlDonGia;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label lblMaLoai;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.ComboBox cboMaLoai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Panel pnlMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnNhapMoi;
    }
}
