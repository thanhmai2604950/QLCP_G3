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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleAlt = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleHeader = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleDefault = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleSoLuong = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleTrangThai = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleBtnBatDau = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleBtnHoanThanh = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.dgvPhaChe = new System.Windows.Forms.DataGridView();
            this.colMaChiTiet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaDonHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colYeuCau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBatDauPha = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colHoanThanh = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhaChe)).BeginInit();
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
            this.lblTieuDe.Text = "DANH SÁCH MÓN PHA CHẾ";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.White;
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDivider.Location = new System.Drawing.Point(0, 80);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(1134, 5);
            this.pnlDivider.TabIndex = 1;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.pnlMain.Controls.Add(this.dgvPhaChe);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 85);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(24, 24, 10, 24);
            this.pnlMain.Size = new System.Drawing.Size(1134, 535);
            this.pnlMain.TabIndex = 2;
            // 
            // dgvPhaChe
            // 
            this.dgvPhaChe.AllowUserToAddRows = false;
            this.dgvPhaChe.AllowUserToDeleteRows = false;
            this.dgvPhaChe.AllowUserToResizeRows = false;
            dataGridViewCellStyleAlt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(236)))));
            dataGridViewCellStyleAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            dataGridViewCellStyleAlt.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(238)))), ((int)(((byte)(220)))));
            dataGridViewCellStyleAlt.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.dgvPhaChe.AlternatingRowsDefaultCellStyle = dataGridViewCellStyleAlt;
            this.dgvPhaChe.AutoGenerateColumns = false;
            this.dgvPhaChe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhaChe.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhaChe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPhaChe.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Single;
            this.dgvPhaChe.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyleHeader.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyleHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            dataGridViewCellStyleHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleHeader.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyleHeader.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyleHeader.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            dataGridViewCellStyleHeader.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyleHeader.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPhaChe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyleHeader;
            this.dgvPhaChe.ColumnHeadersHeight = 42;
            this.dgvPhaChe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPhaChe.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaChiTiet,
            this.colMaDonHang,
            this.colTenSanPham,
            this.colSoLuong,
            this.colYeuCau,
            this.colTrangThai,
            this.colBatDauPha,
            this.colHoanThanh});
            dataGridViewCellStyleDefault.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyleDefault.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyleDefault.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleDefault.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            dataGridViewCellStyleDefault.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyleDefault.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(226)))));
            dataGridViewCellStyleDefault.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            dataGridViewCellStyleDefault.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPhaChe.DefaultCellStyle = dataGridViewCellStyleDefault;
            this.dgvPhaChe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhaChe.EnableHeadersVisualStyles = false;
            this.dgvPhaChe.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(220)))), ((int)(((byte)(210)))));
            this.dgvPhaChe.Location = new System.Drawing.Point(24, 24);
            this.dgvPhaChe.MultiSelect = false;
            this.dgvPhaChe.Name = "dgvPhaChe";
            this.dgvPhaChe.ReadOnly = true;
            this.dgvPhaChe.RowHeadersVisible = false;
            this.dgvPhaChe.RowTemplate.Height = 40;
            this.dgvPhaChe.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvPhaChe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhaChe.Size = new System.Drawing.Size(1100, 487);
            this.dgvPhaChe.TabIndex = 0;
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
            this.colMaDonHang.FillWeight = 110F;
            this.colMaDonHang.HeaderText = "Mã đơn";
            this.colMaDonHang.MinimumWidth = 115;
            this.colMaDonHang.Name = "colMaDonHang";
            this.colMaDonHang.ReadOnly = true;
            // 
            // colTenSanPham
            // 
            this.colTenSanPham.DataPropertyName = "TenSanPham";
            this.colTenSanPham.FillWeight = 200F;
            this.colTenSanPham.HeaderText = "Tên món";
            this.colTenSanPham.MinimumWidth = 160;
            this.colTenSanPham.Name = "colTenSanPham";
            this.colTenSanPham.ReadOnly = true;
            // 
            // colSoLuong
            // 
            this.colSoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyleSoLuong.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyleSoLuong.Padding = new System.Windows.Forms.Padding(4, 0, 10, 0);
            this.colSoLuong.DefaultCellStyle = dataGridViewCellStyleSoLuong;
            this.colSoLuong.FillWeight = 80F;
            this.colSoLuong.HeaderText = "Số lượng";
            this.colSoLuong.MinimumWidth = 75;
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colYeuCau
            // 
            this.colYeuCau.DataPropertyName = "YeuCauTuyChinh";
            this.colYeuCau.FillWeight = 180F;
            this.colYeuCau.HeaderText = "Yêu cầu kèm theo";
            this.colYeuCau.MinimumWidth = 150;
            this.colYeuCau.Name = "colYeuCau";
            this.colYeuCau.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "TrangThai";
            dataGridViewCellStyleTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(80)))), ((int)(((byte)(72)))));
            this.colTrangThai.DefaultCellStyle = dataGridViewCellStyleTrangThai;
            this.colTrangThai.FillWeight = 125F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 115;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // colBatDauPha
            // 
            dataGridViewCellStyleBtnBatDau.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyleBtnBatDau.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyleBtnBatDau.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleBtnBatDau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            dataGridViewCellStyleBtnBatDau.Padding = new System.Windows.Forms.Padding(8, 6, 4, 6);
            dataGridViewCellStyleBtnBatDau.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyleBtnBatDau.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            this.colBatDauPha.DefaultCellStyle = dataGridViewCellStyleBtnBatDau;
            this.colBatDauPha.FillWeight = 105F;
            this.colBatDauPha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colBatDauPha.HeaderText = "Thao tác";
            this.colBatDauPha.MinimumWidth = 105;
            this.colBatDauPha.Name = "colBatDauPha";
            this.colBatDauPha.ReadOnly = true;
            this.colBatDauPha.Text = "Bắt đầu pha";
            this.colBatDauPha.UseColumnTextForButtonValue = true;
            // 
            // colHoanThanh
            // 
            dataGridViewCellStyleBtnHoanThanh.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyleBtnHoanThanh.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyleBtnHoanThanh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyleBtnHoanThanh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            dataGridViewCellStyleBtnHoanThanh.Padding = new System.Windows.Forms.Padding(4, 6, 8, 6);
            dataGridViewCellStyleBtnHoanThanh.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyleBtnHoanThanh.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            this.colHoanThanh.DefaultCellStyle = dataGridViewCellStyleBtnHoanThanh;
            this.colHoanThanh.FillWeight = 105F;
            this.colHoanThanh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colHoanThanh.HeaderText = "";
            this.colHoanThanh.MinimumWidth = 105;
            this.colHoanThanh.Name = "colHoanThanh";
            this.colHoanThanh.ReadOnly = true;
            this.colHoanThanh.Text = "Hoàn thành";
            this.colHoanThanh.UseColumnTextForButtonValue = true;
            // 
            // frmPhaChe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1134, 620);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlDivider);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(960, 480);
            this.Name = "frmPhaChe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh sách món pha chế";
            this.pnlHeader.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhaChe)).EndInit();
            this.ResumeLayout(false);
            // Căn phải tiêu đề cột Số lượng sau khi bảng đã thêm cột
            this.colSoLuong.HeaderCell.Style.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridView dgvPhaChe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDonHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colYeuCau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewButtonColumn colBatDauPha;
        private System.Windows.Forms.DataGridViewButtonColumn colHoanThanh;
    }
}
