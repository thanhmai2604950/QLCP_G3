namespace QLCP.GUI
{
    partial class frmGiaoMon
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleAlt = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleHeader = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleDefault = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleSoLuong = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleTrangThai = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleBtnDaGiao = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.cboHienThi = new System.Windows.Forms.ComboBox();
            this.lblHienThi = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.dgvGiaoMon = new System.Windows.Forms.DataGridView();
            this.colMaChiTiet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaDonHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colYeuCau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaGiao = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoMon)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(234)))), ((int)(((byte)(217)))));
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1134, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1134, 80);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "DANH SÁCH MÓN CHỜ GIAO";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.pnlFilter.Controls.Add(this.cboHienThi);
            this.pnlFilter.Controls.Add(this.lblHienThi);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 80);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1134, 60);
            this.pnlFilter.TabIndex = 1;
            // 
            // cboHienThi
            // 
            this.cboHienThi.BackColor = System.Drawing.Color.White;
            this.cboHienThi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHienThi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboHienThi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.cboHienThi.FormattingEnabled = true;
            this.cboHienThi.Items.AddRange(new object[] {
            "Chờ giao",
            "Đã giao",
            "Tất cả"});
            this.cboHienThi.Location = new System.Drawing.Point(99, 17);
            this.cboHienThi.Name = "cboHienThi";
            this.cboHienThi.Size = new System.Drawing.Size(172, 29);
            this.cboHienThi.TabIndex = 1;
            // 
            // lblHienThi
            // 
            this.lblHienThi.AutoSize = true;
            this.lblHienThi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHienThi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.lblHienThi.Location = new System.Drawing.Point(12, 20);
            this.lblHienThi.Name = "lblHienThi";
            this.lblHienThi.Size = new System.Drawing.Size(71, 21);
            this.lblHienThi.TabIndex = 0;
            this.lblHienThi.Text = "Hiển thị";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.pnlMain.Controls.Add(this.dgvGiaoMon);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 140);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(12, 0, 10, 20);
            this.pnlMain.Size = new System.Drawing.Size(1134, 480);
            this.pnlMain.TabIndex = 2;
            // 
            // dgvGiaoMon
            // 
            this.dgvGiaoMon.AllowUserToAddRows = false;
            this.dgvGiaoMon.AllowUserToDeleteRows = false;
            this.dgvGiaoMon.AllowUserToResizeRows = false;
            dataGridViewCellStyleAlt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(236)))));
            dataGridViewCellStyleAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            dataGridViewCellStyleAlt.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(238)))), ((int)(((byte)(220)))));
            dataGridViewCellStyleAlt.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.dgvGiaoMon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyleAlt;
            this.dgvGiaoMon.AutoGenerateColumns = false;
            this.dgvGiaoMon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGiaoMon.BackgroundColor = System.Drawing.Color.White;
            this.dgvGiaoMon.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGiaoMon.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvGiaoMon.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyleHeader.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyleHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            dataGridViewCellStyleHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleHeader.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyleHeader.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyleHeader.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            dataGridViewCellStyleHeader.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyleHeader.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGiaoMon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyleHeader;
            this.dgvGiaoMon.ColumnHeadersHeight = 42;
            this.dgvGiaoMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvGiaoMon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaChiTiet,
            this.colMaDonHang,
            this.colTenBan,
            this.colTenSanPham,
            this.colSoLuong,
            this.colYeuCau,
            this.colTrangThai,
            this.colDaGiao});
            dataGridViewCellStyleDefault.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyleDefault.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyleDefault.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleDefault.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            dataGridViewCellStyleDefault.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyleDefault.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(226)))));
            dataGridViewCellStyleDefault.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            dataGridViewCellStyleDefault.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGiaoMon.DefaultCellStyle = dataGridViewCellStyleDefault;
            this.dgvGiaoMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGiaoMon.EnableHeadersVisualStyles = false;
            this.dgvGiaoMon.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(220)))), ((int)(((byte)(210)))));
            this.dgvGiaoMon.Location = new System.Drawing.Point(12, 0);
            this.dgvGiaoMon.MultiSelect = false;
            this.dgvGiaoMon.Name = "dgvGiaoMon";
            this.dgvGiaoMon.ReadOnly = true;
            this.dgvGiaoMon.RowHeadersVisible = false;
            this.dgvGiaoMon.RowHeadersWidth = 51;
            this.dgvGiaoMon.RowTemplate.Height = 40;
            this.dgvGiaoMon.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvGiaoMon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGiaoMon.Size = new System.Drawing.Size(1112, 460);
            this.dgvGiaoMon.TabIndex = 0;
            // 
            // colMaChiTiet
            // 
            this.colMaChiTiet.DataPropertyName = "MaChiTiet";
            this.colMaChiTiet.HeaderText = "Mã CT";
            this.colMaChiTiet.Name = "colMaChiTiet";
            this.colMaChiTiet.ReadOnly = true;
            this.colMaChiTiet.Visible = false;
            // 
            // colMaDonHang
            // 
            this.colMaDonHang.DataPropertyName = "MaDonHang";
            this.colMaDonHang.FillWeight = 95F;
            this.colMaDonHang.HeaderText = "Mã đơn";
            this.colMaDonHang.MinimumWidth = 95;
            this.colMaDonHang.Name = "colMaDonHang";
            this.colMaDonHang.ReadOnly = true;
            // 
            // colTenBan
            // 
            this.colTenBan.DataPropertyName = "TenBan";
            this.colTenBan.FillWeight = 90F;
            this.colTenBan.HeaderText = "Bàn";
            this.colTenBan.MinimumWidth = 90;
            this.colTenBan.Name = "colTenBan";
            this.colTenBan.ReadOnly = true;
            // 
            // colTenSanPham
            // 
            this.colTenSanPham.DataPropertyName = "TenSanPham";
            this.colTenSanPham.FillWeight = 245F;
            this.colTenSanPham.HeaderText = "Tên món";
            this.colTenSanPham.MinimumWidth = 180;
            this.colTenSanPham.Name = "colTenSanPham";
            this.colTenSanPham.ReadOnly = true;
            // 
            // colSoLuong
            // 
            this.colSoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyleSoLuong.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyleSoLuong.Padding = new System.Windows.Forms.Padding(4, 0, 10, 0);
            this.colSoLuong.DefaultCellStyle = dataGridViewCellStyleSoLuong;
            this.colSoLuong.FillWeight = 95F;
            this.colSoLuong.HeaderText = "Số lượng";
            this.colSoLuong.MinimumWidth = 85;
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colYeuCau
            // 
            this.colYeuCau.DataPropertyName = "YeuCauTuyChinh";
            this.colYeuCau.FillWeight = 195F;
            this.colYeuCau.HeaderText = "Yêu cầu kèm theo";
            this.colYeuCau.MinimumWidth = 150;
            this.colYeuCau.Name = "colYeuCau";
            this.colYeuCau.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "TrangThai";
            dataGridViewCellStyleTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(35)))), ((int)(((byte)(30)))));
            this.colTrangThai.DefaultCellStyle = dataGridViewCellStyleTrangThai;
            this.colTrangThai.FillWeight = 120F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 115;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // colDaGiao
            // 
            dataGridViewCellStyleBtnDaGiao.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyleBtnDaGiao.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyleBtnDaGiao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleBtnDaGiao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            dataGridViewCellStyleBtnDaGiao.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            dataGridViewCellStyleBtnDaGiao.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyleBtnDaGiao.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            this.colDaGiao.DefaultCellStyle = dataGridViewCellStyleBtnDaGiao;
            this.colDaGiao.FillWeight = 140F;
            this.colDaGiao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colDaGiao.HeaderText = "Thao tác";
            this.colDaGiao.MinimumWidth = 125;
            this.colDaGiao.Name = "colDaGiao";
            this.colDaGiao.ReadOnly = true;
            this.colDaGiao.Text = "Đã giao";
            this.colDaGiao.UseColumnTextForButtonValue = true;
            // 
            // frmGiaoMon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1134, 620);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(960, 480);
            this.Name = "frmGiaoMon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh sách món chờ giao";
            this.pnlHeader.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoMon)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblHienThi;
        private System.Windows.Forms.ComboBox cboHienThi;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridView dgvGiaoMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDonHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colYeuCau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewButtonColumn colDaGiao;
    }
}