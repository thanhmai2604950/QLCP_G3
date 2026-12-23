namespace QLCP.GUI
{
    partial class frmNguyenVatLieu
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

            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.tlpTimKiem = new System.Windows.Forms.TableLayoutPanel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();

            this.pnlLuoi = new System.Windows.Forms.Panel();
            this.dgvNguyenVatLieu = new System.Windows.Forms.DataGridView();

            this.pnlNhapLieu = new System.Windows.Forms.Panel();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.tlpNhapLieu = new System.Windows.Forms.TableLayoutPanel();
            this.lblMaNVL = new System.Windows.Forms.Label();
            this.txtMaNVL = new System.Windows.Forms.TextBox();
            this.lblTenNVL = new System.Windows.Forms.Label();
            this.txtTenNVL = new System.Windows.Forms.TextBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.txtDonViTinh = new System.Windows.Forms.TextBox();
            this.lblSoLuongTon = new System.Windows.Forms.Label();
            this.nudSoLuongTon = new System.Windows.Forms.NumericUpDown();

            this.pnlNutThaoTac = new System.Windows.Forms.Panel();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();

            this.pnlTieuDe.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.tlpTimKiem.SuspendLayout();
            this.pnlLuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenVatLieu)).BeginInit();
            this.pnlNhapLieu.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.tlpNhapLieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongTon)).BeginInit();
            this.pnlNutThaoTac.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.SuspendLayout();

            // ==================== DẢI TIÊU ĐỀ (cao 72px, nền #FDEBDD) ====================
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1080, 72);

            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "QUẢN LÝ NGUYÊN VẬT LIỆU";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ==================== THANH TÌM KIẾM (nền #FFF7F0, padding 24px) ====================
            this.pnlTimKiem.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlTimKiem.Controls.Add(this.tlpTimKiem);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this.pnlTimKiem.Size = new System.Drawing.Size(1080, 60);

            this.tlpTimKiem.ColumnCount = 4;
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpTimKiem.Controls.Add(this.lblTimKiem, 0, 0);
            this.tlpTimKiem.Controls.Add(this.txtTimKiem, 1, 0);
            this.tlpTimKiem.Controls.Add(this.btnTim, 2, 0);
            this.tlpTimKiem.Controls.Add(this.btnLamMoi, 3, 0);
            this.tlpTimKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTimKiem.Name = "tlpTimKiem";
            this.tlpTimKiem.RowCount = 1;
            this.tlpTimKiem.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.lblTimKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(139, 46, 31);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Text = "Tìm kiếm:";
            this.lblTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTimKiem.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(0, 4, 12, 4);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.TabIndex = 0;

            TaoNutChinh(this.btnTim, "btnTim", "Tìm kiếm", 1);
            this.btnTim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTim.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);

            TaoNutPhu(this.btnLamMoi, "btnLamMoi", "Làm mới", 2);
            this.btnLamMoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(0);
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            // ==================== BẢNG DANH SÁCH (Mẫu A) ====================
            this.pnlLuoi.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlLuoi.Controls.Add(this.dgvNguyenVatLieu);
            this.pnlLuoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLuoi.Name = "pnlLuoi";
            this.pnlLuoi.Padding = new System.Windows.Forms.Padding(24, 0, 24, 12);

            CauHinhLuoi(this.dgvNguyenVatLieu, "dgvNguyenVatLieu", 3);
            this.dgvNguyenVatLieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNguyenVatLieu_CellClick);

            // ==================== KHUNG THÔNG TIN & THAO TÁC ====================
            this.pnlNhapLieu.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlNhapLieu.Controls.Add(this.grpThongTin);
            this.pnlNhapLieu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNhapLieu.Name = "pnlNhapLieu";
            this.pnlNhapLieu.Padding = new System.Windows.Forms.Padding(24, 0, 24, 24);
            this.pnlNhapLieu.Size = new System.Drawing.Size(1080, 192);

            this.grpThongTin.BackColor = System.Drawing.Color.White;
            this.grpThongTin.Controls.Add(this.tlpNhapLieu);
            this.grpThongTin.Controls.Add(this.pnlNutThaoTac);
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.grpThongTin.Text = "Thông tin nguyên vật liệu";

            // Lưới nhập liệu 2 hàng x 4 cột tự co giãn
            this.tlpNhapLieu.ColumnCount = 4;
            this.tlpNhapLieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpNhapLieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNhapLieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpNhapLieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNhapLieu.Controls.Add(this.lblMaNVL, 0, 0);
            this.tlpNhapLieu.Controls.Add(this.txtMaNVL, 1, 0);
            this.tlpNhapLieu.Controls.Add(this.lblTenNVL, 2, 0);
            this.tlpNhapLieu.Controls.Add(this.txtTenNVL, 3, 0);
            this.tlpNhapLieu.Controls.Add(this.lblDonViTinh, 0, 1);
            this.tlpNhapLieu.Controls.Add(this.txtDonViTinh, 1, 1);
            this.tlpNhapLieu.Controls.Add(this.lblSoLuongTon, 2, 1);
            this.tlpNhapLieu.Controls.Add(this.nudSoLuongTon, 3, 1);
            this.tlpNhapLieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNhapLieu.Name = "tlpNhapLieu";
            this.tlpNhapLieu.RowCount = 2;
            this.tlpNhapLieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNhapLieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));

            TaoNhan(this.lblMaNVL, "lblMaNVL", "Mã NVL:");
            TaoONhap(this.txtMaNVL, "txtMaNVL", 4, false);
            this.txtMaNVL.Margin = new System.Windows.Forms.Padding(0, 4, 24, 4);

            TaoNhan(this.lblTenNVL, "lblTenNVL", "Tên nguyên vật liệu:");
            TaoONhap(this.txtTenNVL, "txtTenNVL", 5, false);
            this.txtTenNVL.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);

            TaoNhan(this.lblDonViTinh, "lblDonViTinh", "Đơn vị tính:");
            TaoONhap(this.txtDonViTinh, "txtDonViTinh", 6, false);
            this.txtDonViTinh.Margin = new System.Windows.Forms.Padding(0, 4, 24, 4);

            TaoNhan(this.lblSoLuongTon, "lblSoLuongTon", "Số lượng tồn:");
            this.nudSoLuongTon.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.nudSoLuongTon.BackColor = System.Drawing.Color.White;
            this.nudSoLuongTon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudSoLuongTon.DecimalPlaces = 2;
            this.nudSoLuongTon.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.nudSoLuongTon.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.nudSoLuongTon.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.nudSoLuongTon.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudSoLuongTon.Name = "nudSoLuongTon";
            this.nudSoLuongTon.TabIndex = 7;
            this.nudSoLuongTon.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            // Thanh 3 nút Thêm / Sửa / Xóa căn phải
            this.pnlNutThaoTac.BackColor = System.Drawing.Color.White;
            this.pnlNutThaoTac.Controls.Add(this.flpNut);
            this.pnlNutThaoTac.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlNutThaoTac.Name = "pnlNutThaoTac";
            this.pnlNutThaoTac.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlNutThaoTac.Size = new System.Drawing.Size(1000, 46);

            this.flpNut.AutoSize = true;
            this.flpNut.Controls.Add(this.btnThem);
            this.flpNut.Controls.Add(this.btnSua);
            this.flpNut.Controls.Add(this.btnXoa);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flpNut.Name = "flpNut";
            this.flpNut.WrapContents = false;

            TaoNutChinh(this.btnThem, "btnThem", "Thêm mới", 8);
            this.btnThem.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnThem.Size = new System.Drawing.Size(116, 36);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            TaoNutPhu(this.btnSua, "btnSua", "Cập nhật", 9);
            this.btnSua.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnSua.Size = new System.Drawing.Size(110, 36);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            TaoNutXoa(this.btnXoa, "btnXoa", "Xóa", 10);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(0);
            this.btnXoa.Size = new System.Drawing.Size(110, 36);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // ==================== FORM CHÍNH (1080 x 688) ====================
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(1080, 688);
            this.Controls.Add(this.pnlLuoi);
            this.Controls.Add(this.pnlNhapLieu);
            this.Controls.Add(this.pnlTimKiem);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.Name = "frmNguyenVatLieu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý nguyên vật liệu";
            this.Load += new System.EventHandler(this.frmNguyenVatLieu_Load);

            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTimKiem.ResumeLayout(false);
            this.tlpTimKiem.ResumeLayout(false);
            this.tlpTimKiem.PerformLayout();
            this.pnlLuoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenVatLieu)).EndInit();
            this.pnlNhapLieu.ResumeLayout(false);
            this.grpThongTin.ResumeLayout(false);
            this.tlpNhapLieu.ResumeLayout(false);
            this.tlpNhapLieu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongTon)).EndInit();
            this.pnlNutThaoTac.ResumeLayout(false);
            this.pnlNutThaoTac.PerformLayout();
            this.flpNut.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void CauHinhLuoi(System.Windows.Forms.DataGridView dgv, string name, int tabIndex)
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            headerStyle.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;

            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            cellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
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
            dgv.ColumnHeadersHeight = 34;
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
            dgv.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgv.TabIndex = tabIndex;
        }

        private void TaoNhan(System.Windows.Forms.Label lbl, string name, string text)
        {
            lbl.Dock = System.Windows.Forms.DockStyle.Fill;
            lbl.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            lbl.Name = name;
            lbl.Text = text;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        }

        private void TaoONhap(System.Windows.Forms.TextBox txt, string name, int tabIndex, bool chiDoc)
        {
            txt.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txt.BackColor = chiDoc ? System.Drawing.Color.FromArgb(240, 240, 240) : System.Drawing.Color.White;
            txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txt.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            txt.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            txt.Name = name;
            txt.ReadOnly = chiDoc;
            txt.TabIndex = tabIndex;
        }

        private void TaoNutChinh(System.Windows.Forms.Button btn, string name, string text, int tabIndex)
        {
            btn.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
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
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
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
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(255, 224, 224);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 240, 240);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            btn.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            btn.Name = name;
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.TableLayoutPanel tlpTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel pnlLuoi;
        private System.Windows.Forms.DataGridView dgvNguyenVatLieu;
        private System.Windows.Forms.Panel pnlNhapLieu;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.TableLayoutPanel tlpNhapLieu;
        private System.Windows.Forms.Label lblMaNVL;
        private System.Windows.Forms.TextBox txtMaNVL;
        private System.Windows.Forms.Label lblTenNVL;
        private System.Windows.Forms.TextBox txtTenNVL;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.TextBox txtDonViTinh;
        private System.Windows.Forms.Label lblSoLuongTon;
        private System.Windows.Forms.NumericUpDown nudSoLuongTon;
        private System.Windows.Forms.Panel pnlNutThaoTac;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}