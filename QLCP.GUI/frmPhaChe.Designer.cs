namespace QLCP.GUI
{
    partial class frmPhaChe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rightCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rightCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblDonCho = new System.Windows.Forms.Label();
            this.dgvDonCho = new System.Windows.Forms.DataGridView();
            this.colDhMaDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDhBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDhGioDat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDhSoMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblChiTiet = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.colCtMaChiTiet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtTenSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCtTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlStatusBar = new System.Windows.Forms.Panel();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.btnBatDauPha = new System.Windows.Forms.Button();
            this.btnHoanThanh = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonCho)).BeginInit();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnlStatusBar.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlHeader (dải tiêu đề cao 72px, nền #FDEBDD)
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 72);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblTieuDe (24px đậm, cam #E8692F, IN HOA, căn giữa)
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 72);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "PHA CHẾ";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlStatusBar (thanh trạng thái cao 56px, nền #FDEBDD)
            // 
            this.pnlStatusBar.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlStatusBar.Controls.Add(this.lblThongBao);
            this.pnlStatusBar.Controls.Add(this.btnBatDauPha);
            this.pnlStatusBar.Controls.Add(this.btnHoanThanh);
            this.pnlStatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatusBar.Location = new System.Drawing.Point(0, 632);
            this.pnlStatusBar.Name = "pnlStatusBar";
            this.pnlStatusBar.Size = new System.Drawing.Size(1080, 56);
            this.pnlStatusBar.TabIndex = 2;

            // 
            // lblThongBao (trái: dòng thông báo 12px chữ đỏ #C62828 đậm)
            // 
            this.lblThongBao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblThongBao.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblThongBao.Location = new System.Drawing.Point(24, 16);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.Size = new System.Drawing.Size(740, 24);
            this.lblThongBao.TabIndex = 0;
            this.lblThongBao.Text = "";
            this.lblThongBao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // btnBatDauPha (nút thường viền cam 140x40, nền trắng, chữ cam #E8692F đậm)
            // 
            this.btnBatDauPha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBatDauPha.BackColor = System.Drawing.Color.White;
            this.btnBatDauPha.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBatDauPha.Enabled = false;
            this.btnBatDauPha.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnBatDauPha.FlatAppearance.BorderSize = 1;
            this.btnBatDauPha.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnBatDauPha.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnBatDauPha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatDauPha.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBatDauPha.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnBatDauPha.Location = new System.Drawing.Point(776, 8);
            this.btnBatDauPha.Name = "btnBatDauPha";
            this.btnBatDauPha.Size = new System.Drawing.Size(134, 40);
            this.btnBatDauPha.TabIndex = 1;
            this.btnBatDauPha.Text = "Bắt đầu pha";
            this.btnBatDauPha.UseVisualStyleBackColor = false;
            this.btnBatDauPha.Click += new System.EventHandler(this.btnBatDauPha_Click);

            // 
            // btnHoanThanh (nút chính nền cam #E8692F, hover #D2581F, pressed #B84A18)
            // 
            this.btnHoanThanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHoanThanh.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnHoanThanh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHoanThanh.Enabled = false;
            this.btnHoanThanh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnHoanThanh.FlatAppearance.BorderSize = 1;
            this.btnHoanThanh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnHoanThanh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnHoanThanh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoanThanh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHoanThanh.ForeColor = System.Drawing.Color.White;
            this.btnHoanThanh.Location = new System.Drawing.Point(922, 8);
            this.btnHoanThanh.Name = "btnHoanThanh";
            this.btnHoanThanh.Size = new System.Drawing.Size(134, 40);
            this.btnHoanThanh.TabIndex = 2;
            this.btnHoanThanh.Text = "Hoàn thành";
            this.btnHoanThanh.UseVisualStyleBackColor = false;
            this.btnHoanThanh.Click += new System.EventHandler(this.btnHoanThanh_Click);

            // 
            // pnlMain (nền nội dung #FFF7F0, padding 24px)
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlMain.Controls.Add(this.pnlRight);
            this.pnlMain.Controls.Add(this.pnlLeft);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 72);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlMain.Size = new System.Drawing.Size(1080, 560);
            this.pnlMain.TabIndex = 1;

            // 
            // pnlLeft (Đơn chờ pha chế)
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlLeft.Controls.Add(this.dgvDonCho);
            this.pnlLeft.Controls.Add(this.lblDonCho);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(24, 20);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlLeft.Size = new System.Drawing.Size(520, 520);
            this.pnlLeft.TabIndex = 0;

            // 
            // lblDonCho (tiêu đề phần 16px semibold #3B2418)
            // 
            this.lblDonCho.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDonCho.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDonCho.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            this.lblDonCho.Location = new System.Drawing.Point(0, 0);
            this.lblDonCho.Name = "lblDonCho";
            this.lblDonCho.Size = new System.Drawing.Size(508, 30);
            this.lblDonCho.TabIndex = 0;
            this.lblDonCho.Text = "Đơn chờ pha chế";
            this.lblDonCho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dgvDonCho (Mẫu A: header #6B3E26 cao 34px, dòng xen kẽ #FFF3E8 cao 28px, chọn #F9C9A5)
            // 
            this.dgvDonCho.AllowUserToAddRows = false;
            this.dgvDonCho.AllowUserToDeleteRows = false;
            this.dgvDonCho.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            this.dgvDonCho.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvDonCho.AutoGenerateColumns = false;
            this.dgvDonCho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonCho.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonCho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDonCho.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDonCho.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDonCho.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvDonCho.ColumnHeadersHeight = 34;
            this.dgvDonCho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDonCho.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDhMaDon,
            this.colDhBan,
            this.colDhGioDat,
            this.colDhSoMon});
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            rowStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.dgvDonCho.DefaultCellStyle = rowStyle;
            this.dgvDonCho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDonCho.EnableHeadersVisualStyles = false;
            this.dgvDonCho.GridColor = System.Drawing.Color.FromArgb(232, 216, 200);
            this.dgvDonCho.Location = new System.Drawing.Point(0, 30);
            this.dgvDonCho.MultiSelect = false;
            this.dgvDonCho.Name = "dgvDonCho";
            this.dgvDonCho.ReadOnly = true;
            this.dgvDonCho.RowHeadersVisible = false;
            this.dgvDonCho.RowTemplate.Height = 28;
            this.dgvDonCho.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvDonCho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonCho.Size = new System.Drawing.Size(508, 490);
            this.dgvDonCho.TabIndex = 1;

            // colDhMaDon
            this.colDhMaDon.DataPropertyName = "MaDonHang";
            this.colDhMaDon.FillWeight = 160F;
            this.colDhMaDon.HeaderText = "Mã đơn";
            this.colDhMaDon.Name = "colDhMaDon";
            this.colDhMaDon.ReadOnly = true;

            // colDhBan
            this.colDhBan.DataPropertyName = "TenBan";
            this.colDhBan.FillWeight = 90F;
            this.colDhBan.HeaderText = "Bàn";
            this.colDhBan.Name = "colDhBan";
            this.colDhBan.ReadOnly = true;

            // colDhGioDat
            this.colDhGioDat.DataPropertyName = "GioDat";
            this.colDhGioDat.FillWeight = 85F;
            this.colDhGioDat.HeaderText = "Giờ đặt";
            this.colDhGioDat.Name = "colDhGioDat";
            this.colDhGioDat.ReadOnly = true;

            // colDhSoMon
            this.colDhSoMon.DataPropertyName = "SoMon";
            rightCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            rightCellStyle.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.colDhSoMon.DefaultCellStyle = rightCellStyle;
            this.colDhSoMon.FillWeight = 80F;
            this.colDhSoMon.HeaderText = "Số món";
            this.colDhSoMon.Name = "colDhSoMon";
            this.colDhSoMon.ReadOnly = true;

            // 
            // pnlRight (Chi tiết món)
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlRight.Controls.Add(this.dgvChiTiet);
            this.pnlRight.Controls.Add(this.lblChiTiet);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(544, 20);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.pnlRight.Size = new System.Drawing.Size(512, 520);
            this.pnlRight.TabIndex = 1;

            // 
            // lblChiTiet (tiêu đề phần 16px semibold #3B2418)
            // 
            this.lblChiTiet.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChiTiet.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblChiTiet.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            this.lblChiTiet.Location = new System.Drawing.Point(12, 0);
            this.lblChiTiet.Name = "lblChiTiet";
            this.lblChiTiet.Size = new System.Drawing.Size(500, 30);
            this.lblChiTiet.TabIndex = 0;
            this.lblChiTiet.Text = "Chi tiết món";
            this.lblChiTiet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dgvChiTiet (Mẫu A)
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AllowUserToResizeRows = false;
            altRowStyle2.BackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            this.dgvChiTiet.AlternatingRowsDefaultCellStyle = altRowStyle2;
            this.dgvChiTiet.AutoGenerateColumns = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvChiTiet.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvChiTiet.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle2.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            headerStyle2.ForeColor = System.Drawing.Color.White;
            headerStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            headerStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvChiTiet.ColumnHeadersDefaultCellStyle = headerStyle2;
            this.dgvChiTiet.ColumnHeadersHeight = 34;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCtMaChiTiet,
            this.colCtTenSanPham,
            this.colCtSoLuong,
            this.colCtGhiChu,
            this.colCtTrangThai});
            rowStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle2.BackColor = System.Drawing.Color.White;
            rowStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            rowStyle2.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            rowStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            rowStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            rowStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.dgvChiTiet.DefaultCellStyle = rowStyle2;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.EnableHeadersVisualStyles = false;
            this.dgvChiTiet.GridColor = System.Drawing.Color.FromArgb(232, 216, 200);
            this.dgvChiTiet.Location = new System.Drawing.Point(12, 30);
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.RowTemplate.Height = 28;
            this.dgvChiTiet.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(500, 490);
            this.dgvChiTiet.TabIndex = 1;

            // colCtMaChiTiet
            this.colCtMaChiTiet.DataPropertyName = "MaChiTiet";
            this.colCtMaChiTiet.HeaderText = "Mã CT";
            this.colCtMaChiTiet.Name = "colCtMaChiTiet";
            this.colCtMaChiTiet.ReadOnly = true;
            this.colCtMaChiTiet.Visible = false;

            // colCtTenSanPham
            this.colCtTenSanPham.DataPropertyName = "TenSanPham";
            this.colCtTenSanPham.FillWeight = 165F;
            this.colCtTenSanPham.HeaderText = "Tên đồ uống";
            this.colCtTenSanPham.Name = "colCtTenSanPham";
            this.colCtTenSanPham.ReadOnly = true;

            // colCtSoLuong
            this.colCtSoLuong.DataPropertyName = "SoLuong";
            rightCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            rightCellStyle2.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.colCtSoLuong.DefaultCellStyle = rightCellStyle2;
            this.colCtSoLuong.FillWeight = 75F;
            this.colCtSoLuong.HeaderText = "Số lượng";
            this.colCtSoLuong.Name = "colCtSoLuong";
            this.colCtSoLuong.ReadOnly = true;

            // colCtGhiChu
            this.colCtGhiChu.DataPropertyName = "YeuCauTuyChinh";
            this.colCtGhiChu.FillWeight = 110F;
            this.colCtGhiChu.HeaderText = "Ghi chú";
            this.colCtGhiChu.Name = "colCtGhiChu";
            this.colCtGhiChu.ReadOnly = true;

            // colCtTrangThai
            this.colCtTrangThai.DataPropertyName = "TrangThai";
            this.colCtTrangThai.FillWeight = 100F;
            this.colCtTrangThai.HeaderText = "Trạng thái";
            this.colCtTrangThai.Name = "colCtTrangThai";
            this.colCtTrangThai.ReadOnly = true;

            // 
            // frmPhaChe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(1080, 688);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlStatusBar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "frmPhaChe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pha chế";
            this.pnlHeader.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonCho)).EndInit();
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnlStatusBar.ResumeLayout(false);
            this.ResumeLayout(false);

            this.colDhSoMon.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colCtSoLuong.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblDonCho;
        private System.Windows.Forms.DataGridView dgvDonCho;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDhMaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDhBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDhGioDat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDhSoMon;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblChiTiet;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtMaChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtTenSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtGhiChu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCtTrangThai;
        private System.Windows.Forms.Panel pnlStatusBar;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.Button btnBatDauPha;
        private System.Windows.Forms.Button btnHoanThanh;
    }
}