namespace QLCP.GUI
{
    partial class frmDatMon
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
            System.Windows.Forms.DataGridViewCellStyle headerStyleMenu = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyleMenu = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyleMenu = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle giaStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyleOrder = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyleOrder = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyleOrder = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle centerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle moneyStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnTaoDonMoi = new System.Windows.Forms.Button();
            this.btnHuyDon = new System.Windows.Forms.Button();
            this.btnGanHoiVien = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.tlpTimKiem = new System.Windows.Forms.TableLayoutPanel();
            this.lblTimMon = new System.Windows.Forms.Label();
            this.txtTimMon = new System.Windows.Forms.TextBox();
            this.lblLoai = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.pnlBangDoUong = new System.Windows.Forms.Panel();
            this.dgvDoUong = new System.Windows.Forms.DataGridView();
            this.colMaSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblDonHangTitle = new System.Windows.Forms.Label();
            this.lblTrangThaiDon = new System.Windows.Forms.Label();
            this.lblMaDHTitle = new System.Windows.Forms.Label();
            this.lblMaDHVal = new System.Windows.Forms.Label();
            this.lblHinhThucTitle = new System.Windows.Forms.Label();
            this.lblHinhThucVal = new System.Windows.Forms.Label();
            this.lblBanTitle = new System.Windows.Forms.Label();
            this.lblBanVal = new System.Windows.Forms.Label();
            this.lblHoiVienTitle = new System.Windows.Forms.Label();
            this.lblHoiVienVal = new System.Windows.Forms.Label();
            this.dgvChiTietDon = new System.Windows.Forms.DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDoUongCT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colYeuCau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTongTienTitle = new System.Windows.Forms.Label();
            this.txtTongTien = new System.Windows.Forms.TextBox();
            this.btnSuaMon = new System.Windows.Forms.Button();
            this.btnXoaMon = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.tlpTimKiem.SuspendLayout();
            this.pnlBangDoUong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoUong)).BeginInit();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDon)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlHeader (cao 72px, nền #FDEBDD)
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 72);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblTitle (24px ≈ 18F đậm, cam #E8692F, IN HOA, căn giữa)
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1080, 72);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ĐƠN HÀNG";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlFooter (thanh trạng thái cao 56px, nền #FDEBDD)
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlFooter.Controls.Add(this.btnTaoDonMoi);
            this.pnlFooter.Controls.Add(this.btnGanHoiVien);
            this.pnlFooter.Controls.Add(this.btnHuyDon);
            this.pnlFooter.Controls.Add(this.btnThanhToan);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 632);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1080, 56);
            this.pnlFooter.TabIndex = 1;

            // 
            // btnTaoDonMoi (nút chính trái)
            // 
            this.btnTaoDonMoi.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.btnTaoDonMoi.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnTaoDonMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaoDonMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnTaoDonMoi.FlatAppearance.BorderSize = 1;
            this.btnTaoDonMoi.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnTaoDonMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnTaoDonMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoDonMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTaoDonMoi.ForeColor = System.Drawing.Color.White;
            this.btnTaoDonMoi.Location = new System.Drawing.Point(24, 8);
            this.btnTaoDonMoi.Name = "btnTaoDonMoi";
            this.btnTaoDonMoi.Size = new System.Drawing.Size(150, 40);
            this.btnTaoDonMoi.TabIndex = 0;
            this.btnTaoDonMoi.Text = "+ Tạo đơn mới";
            this.btnTaoDonMoi.UseVisualStyleBackColor = false;
            this.btnTaoDonMoi.Click += new System.EventHandler(this.btnTaoDonMoi_Click);

            // 
            // btnGanHoiVien (phải - thứ tự 1: Gắn hội viên)
            // 
            this.btnGanHoiVien.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnGanHoiVien.BackColor = System.Drawing.Color.White;
            this.btnGanHoiVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGanHoiVien.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnGanHoiVien.FlatAppearance.BorderSize = 1;
            this.btnGanHoiVien.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnGanHoiVien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnGanHoiVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGanHoiVien.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnGanHoiVien.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnGanHoiVien.Location = new System.Drawing.Point(654, 10);
            this.btnGanHoiVien.Name = "btnGanHoiVien";
            this.btnGanHoiVien.Size = new System.Drawing.Size(124, 36);
            this.btnGanHoiVien.TabIndex = 1;
            this.btnGanHoiVien.Text = "Gắn hội viên";
            this.btnGanHoiVien.UseVisualStyleBackColor = false;
            this.btnGanHoiVien.Click += new System.EventHandler(this.btnGanHoiVien_Click);

            // 
            // btnHuyDon (phải - thứ tự 2: Hủy đơn, viền/chữ đỏ #C62828)
            // 
            this.btnHuyDon.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnHuyDon.BackColor = System.Drawing.Color.White;
            this.btnHuyDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyDon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnHuyDon.FlatAppearance.BorderSize = 1;
            this.btnHuyDon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(255, 224, 224);
            this.btnHuyDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 240, 240);
            this.btnHuyDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnHuyDon.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnHuyDon.Location = new System.Drawing.Point(790, 10);
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Size = new System.Drawing.Size(114, 36);
            this.btnHuyDon.TabIndex = 2;
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.UseVisualStyleBackColor = false;
            this.btnHuyDon.Click += new System.EventHandler(this.btnHuyDon_Click);

            // 
            // btnThanhToan (phải - thứ tự 3: Thanh toán, nút chính cam #E8692F)
            // 
            this.btnThanhToan.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThanhToan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThanhToan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThanhToan.FlatAppearance.BorderSize = 1;
            this.btnThanhToan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnThanhToan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(916, 6);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(140, 44);
            this.btnThanhToan.TabIndex = 3;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);

            // 
            // pnlMain (nền nội dung #FFF7F0)
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlMain.Controls.Add(this.pnlLeft);
            this.pnlMain.Controls.Add(this.pnlDivider);
            this.pnlMain.Controls.Add(this.pnlRight);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 72);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1080, 560);
            this.pnlMain.TabIndex = 2;

            // 
            // pnlLeft (trái: Thực đơn)
            // 
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlLeft.Controls.Add(this.pnlBangDoUong);
            this.pnlLeft.Controls.Add(this.pnlTimKiem);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(583, 560);
            this.pnlLeft.TabIndex = 0;

            // 
            // pnlTimKiem (padding trái 24px, phải 12px, trên 16px, dưới 8px)
            // 
            this.pnlTimKiem.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlTimKiem.Controls.Add(this.tlpTimKiem);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(0, 0);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Padding = new System.Windows.Forms.Padding(24, 16, 12, 8);
            this.pnlTimKiem.Size = new System.Drawing.Size(583, 60);
            this.pnlTimKiem.TabIndex = 0;

            // 
            // tlpTimKiem
            // 
            this.tlpTimKiem.BackColor = System.Drawing.Color.Transparent;
            this.tlpTimKiem.ColumnCount = 5;
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpTimKiem.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpTimKiem.Controls.Add(this.lblTimMon, 0, 0);
            this.tlpTimKiem.Controls.Add(this.txtTimMon, 1, 0);
            this.tlpTimKiem.Controls.Add(this.lblLoai, 2, 0);
            this.tlpTimKiem.Controls.Add(this.cboLoai, 3, 0);
            this.tlpTimKiem.Controls.Add(this.btnThemMon, 4, 0);
            this.tlpTimKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTimKiem.Location = new System.Drawing.Point(24, 16);
            this.tlpTimKiem.Margin = new System.Windows.Forms.Padding(0);
            this.tlpTimKiem.Name = "tlpTimKiem";
            this.tlpTimKiem.RowCount = 1;
            this.tlpTimKiem.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTimKiem.Size = new System.Drawing.Size(547, 36);
            this.tlpTimKiem.TabIndex = 0;

            // lblTimMon
            this.lblTimMon.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimMon.AutoSize = true;
            this.lblTimMon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTimMon.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblTimMon.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblTimMon.Name = "lblTimMon";
            this.lblTimMon.TabIndex = 0;
            this.lblTimMon.Text = "Tìm món:";

            // txtTimMon (cao 32px, viền #BFA896)
            this.txtTimMon.Anchor = (System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.txtTimMon.BackColor = System.Drawing.Color.White;
            this.txtTimMon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimMon.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTimMon.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtTimMon.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.txtTimMon.Name = "txtTimMon";
            this.txtTimMon.Size = new System.Drawing.Size(150, 25);
            this.txtTimMon.TabIndex = 1;
            this.txtTimMon.TextChanged += new System.EventHandler(this.txtTimMon_TextChanged);

            // lblLoai
            this.lblLoai.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLoai.AutoSize = true;
            this.lblLoai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblLoai.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.TabIndex = 2;
            this.lblLoai.Text = "Loại:";

            // cboLoai
            this.cboLoai.Anchor = (System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.cboLoai.BackColor = System.Drawing.Color.White;
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLoai.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.cboLoai.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.cboLoai.FormattingEnabled = true;
            this.cboLoai.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(128, 25);
            this.cboLoai.TabIndex = 3;
            this.cboLoai.SelectedIndexChanged += new System.EventHandler(this.cboLoai_SelectedIndexChanged);

            // btnThemMon (nút thường viền cam, cao 36px)
            this.btnThemMon.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnThemMon.BackColor = System.Drawing.Color.White;
            this.btnThemMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemMon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThemMon.FlatAppearance.BorderSize = 1;
            this.btnThemMon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnThemMon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnThemMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnThemMon.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThemMon.Margin = new System.Windows.Forms.Padding(0);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(110, 34);
            this.btnThemMon.TabIndex = 4;
            this.btnThemMon.Text = "+ Thêm món";
            this.btnThemMon.UseVisualStyleBackColor = false;
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);

            // 
            // pnlBangDoUong
            // 
            this.pnlBangDoUong.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlBangDoUong.Controls.Add(this.dgvDoUong);
            this.pnlBangDoUong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBangDoUong.Location = new System.Drawing.Point(0, 60);
            this.pnlBangDoUong.Name = "pnlBangDoUong";
            this.pnlBangDoUong.Padding = new System.Windows.Forms.Padding(24, 4, 12, 24);
            this.pnlBangDoUong.Size = new System.Drawing.Size(583, 500);
            this.pnlBangDoUong.TabIndex = 1;

            // 
            // dgvDoUong (Mẫu A: header #6B3E26 cao 34px, dòng xen kẽ #FFF3E8 cao 28px, chọn #F9C9A5)
            // 
            this.dgvDoUong.AllowUserToAddRows = false;
            this.dgvDoUong.AllowUserToDeleteRows = false;
            this.dgvDoUong.AllowUserToResizeRows = false;
            this.dgvDoUong.AutoGenerateColumns = false;
            this.dgvDoUong.BackgroundColor = System.Drawing.Color.White;
            this.dgvDoUong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDoUong.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDoUong.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyleMenu.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyleMenu.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyleMenu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            headerStyleMenu.ForeColor = System.Drawing.Color.White;
            headerStyleMenu.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            headerStyleMenu.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyleMenu.SelectionForeColor = System.Drawing.Color.White;
            this.dgvDoUong.ColumnHeadersDefaultCellStyle = headerStyleMenu;
            this.dgvDoUong.ColumnHeadersHeight = 34;
            this.dgvDoUong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDoUong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaSP,
                this.colTenSP,
                this.colMaLoai,
                this.colDonGia
            });
            altRowStyleMenu.BackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            this.dgvDoUong.AlternatingRowsDefaultCellStyle = altRowStyleMenu;
            rowStyleMenu.BackColor = System.Drawing.Color.White;
            rowStyleMenu.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            rowStyleMenu.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            rowStyleMenu.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            rowStyleMenu.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            rowStyleMenu.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.dgvDoUong.DefaultCellStyle = rowStyleMenu;
            this.dgvDoUong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoUong.EnableHeadersVisualStyles = false;
            this.dgvDoUong.GridColor = System.Drawing.Color.FromArgb(232, 216, 200);
            this.dgvDoUong.Location = new System.Drawing.Point(24, 4);
            this.dgvDoUong.MultiSelect = false;
            this.dgvDoUong.Name = "dgvDoUong";
            this.dgvDoUong.ReadOnly = true;
            this.dgvDoUong.RowHeadersVisible = false;
            this.dgvDoUong.RowTemplate.Height = 28;
            this.dgvDoUong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoUong.Size = new System.Drawing.Size(547, 472);
            this.dgvDoUong.TabIndex = 0;
            this.dgvDoUong.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDoUong_CellDoubleClick);

            // colMaSP
            this.colMaSP.DataPropertyName = "MaSanPham";
            this.colMaSP.HeaderText = "Mã đồ uống";
            this.colMaSP.Name = "colMaSP";
            this.colMaSP.ReadOnly = true;
            this.colMaSP.Width = 100;

            // colTenSP
            this.colTenSP.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTenSP.DataPropertyName = "TenSanPham";
            this.colTenSP.HeaderText = "Tên đồ uống";
            this.colTenSP.MinimumWidth = 180;
            this.colTenSP.Name = "colTenSP";
            this.colTenSP.ReadOnly = true;

            // colMaLoai
            this.colMaLoai.DataPropertyName = "MaLoai";
            this.colMaLoai.HeaderText = "Loại";
            this.colMaLoai.Name = "colMaLoai";
            this.colMaLoai.ReadOnly = true;
            this.colMaLoai.Width = 70;

            // colDonGia
            this.colDonGia.DataPropertyName = "GiaBan";
            giaStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            giaStyle.Format = "N0";
            this.colDonGia.DefaultCellStyle = giaStyle;
            this.colDonGia.HeaderText = "Giá bán";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            this.colDonGia.Width = 100;

            // 
            // pnlDivider (viền #E0CBB8)
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(224, 203, 184);
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDivider.Location = new System.Drawing.Point(583, 0);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(1, 560);
            this.pnlDivider.TabIndex = 1;

            // 
            // pnlRight (496px theo đặc tả, nền #FFF7F0)
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlRight.Controls.Add(this.lblDonHangTitle);
            this.pnlRight.Controls.Add(this.lblTrangThaiDon);
            this.pnlRight.Controls.Add(this.lblMaDHTitle);
            this.pnlRight.Controls.Add(this.lblMaDHVal);
            this.pnlRight.Controls.Add(this.lblHinhThucTitle);
            this.pnlRight.Controls.Add(this.lblHinhThucVal);
            this.pnlRight.Controls.Add(this.lblBanTitle);
            this.pnlRight.Controls.Add(this.lblBanVal);
            this.pnlRight.Controls.Add(this.lblHoiVienTitle);
            this.pnlRight.Controls.Add(this.lblHoiVienVal);
            this.pnlRight.Controls.Add(this.dgvChiTietDon);
            this.pnlRight.Controls.Add(this.lblTongTienTitle);
            this.pnlRight.Controls.Add(this.txtTongTien);
            this.pnlRight.Controls.Add(this.btnSuaMon);
            this.pnlRight.Controls.Add(this.btnXoaMon);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRight.Location = new System.Drawing.Point(584, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(496, 560);
            this.pnlRight.TabIndex = 2;

            // lblDonHangTitle (tiêu đề phần 16px semibold #3B2418)
            this.lblDonHangTitle.AutoSize = true;
            this.lblDonHangTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDonHangTitle.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            this.lblDonHangTitle.Location = new System.Drawing.Point(12, 16);
            this.lblDonHangTitle.Name = "lblDonHangTitle";
            this.lblDonHangTitle.Size = new System.Drawing.Size(148, 21);
            this.lblDonHangTitle.TabIndex = 0;
            this.lblDonHangTitle.Text = "Món trong đơn";

            // lblTrangThaiDon
            this.lblTrangThaiDon.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            this.lblTrangThaiDon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblTrangThaiDon.ForeColor = System.Drawing.Color.FromArgb(122, 101, 88);
            this.lblTrangThaiDon.Location = new System.Drawing.Point(272, 18);
            this.lblTrangThaiDon.Name = "lblTrangThaiDon";
            this.lblTrangThaiDon.Size = new System.Drawing.Size(200, 20);
            this.lblTrangThaiDon.TabIndex = 1;
            this.lblTrangThaiDon.Text = "Chưa có đơn hàng";
            this.lblTrangThaiDon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblMaDHTitle
            this.lblMaDHTitle.AutoSize = true;
            this.lblMaDHTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblMaDHTitle.ForeColor = System.Drawing.Color.FromArgb(122, 101, 88);
            this.lblMaDHTitle.Location = new System.Drawing.Point(12, 48);
            this.lblMaDHTitle.Name = "lblMaDHTitle";
            this.lblMaDHTitle.Size = new System.Drawing.Size(58, 17);
            this.lblMaDHTitle.TabIndex = 2;
            this.lblMaDHTitle.Text = "Mã đơn:";

            // lblMaDHVal
            this.lblMaDHVal.AutoSize = true;
            this.lblMaDHVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMaDHVal.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblMaDHVal.Location = new System.Drawing.Point(94, 48);
            this.lblMaDHVal.Name = "lblMaDHVal";
            this.lblMaDHVal.Size = new System.Drawing.Size(21, 17);
            this.lblMaDHVal.TabIndex = 3;
            this.lblMaDHVal.Text = "--";

            // lblHinhThucTitle
            this.lblHinhThucTitle.AutoSize = true;
            this.lblHinhThucTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblHinhThucTitle.ForeColor = System.Drawing.Color.FromArgb(122, 101, 88);
            this.lblHinhThucTitle.Location = new System.Drawing.Point(12, 72);
            this.lblHinhThucTitle.Name = "lblHinhThucTitle";
            this.lblHinhThucTitle.Size = new System.Drawing.Size(67, 17);
            this.lblHinhThucTitle.TabIndex = 4;
            this.lblHinhThucTitle.Text = "Hình thức:";

            // lblHinhThucVal
            this.lblHinhThucVal.AutoSize = true;
            this.lblHinhThucVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHinhThucVal.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblHinhThucVal.Location = new System.Drawing.Point(94, 72);
            this.lblHinhThucVal.Name = "lblHinhThucVal";
            this.lblHinhThucVal.Size = new System.Drawing.Size(21, 17);
            this.lblHinhThucVal.TabIndex = 5;
            this.lblHinhThucVal.Text = "--";

            // lblBanTitle
            this.lblBanTitle.AutoSize = true;
            this.lblBanTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblBanTitle.ForeColor = System.Drawing.Color.FromArgb(122, 101, 88);
            this.lblBanTitle.Location = new System.Drawing.Point(12, 96);
            this.lblBanTitle.Name = "lblBanTitle";
            this.lblBanTitle.Size = new System.Drawing.Size(33, 17);
            this.lblBanTitle.TabIndex = 6;
            this.lblBanTitle.Text = "Bàn:";

            // lblBanVal
            this.lblBanVal.AutoSize = true;
            this.lblBanVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblBanVal.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblBanVal.Location = new System.Drawing.Point(94, 96);
            this.lblBanVal.Name = "lblBanVal";
            this.lblBanVal.Size = new System.Drawing.Size(21, 17);
            this.lblBanVal.TabIndex = 7;
            this.lblBanVal.Text = "--";

            // lblHoiVienTitle
            this.lblHoiVienTitle.AutoSize = true;
            this.lblHoiVienTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblHoiVienTitle.ForeColor = System.Drawing.Color.FromArgb(122, 101, 88);
            this.lblHoiVienTitle.Location = new System.Drawing.Point(12, 120);
            this.lblHoiVienTitle.Name = "lblHoiVienTitle";
            this.lblHoiVienTitle.Size = new System.Drawing.Size(60, 17);
            this.lblHoiVienTitle.TabIndex = 8;
            this.lblHoiVienTitle.Text = "Hội viên:";

            // lblHoiVienVal
            this.lblHoiVienVal.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
            this.lblHoiVienVal.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblHoiVienVal.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblHoiVienVal.Location = new System.Drawing.Point(94, 120);
            this.lblHoiVienVal.Name = "lblHoiVienVal";
            this.lblHoiVienVal.Size = new System.Drawing.Size(378, 19);
            this.lblHoiVienVal.TabIndex = 9;
            this.lblHoiVienVal.Text = "--";

            // 
            // dgvChiTietDon (Mẫu A)
            // 
            this.dgvChiTietDon.AllowUserToAddRows = false;
            this.dgvChiTietDon.AllowUserToDeleteRows = false;
            this.dgvChiTietDon.AllowUserToResizeRows = false;
            this.dgvChiTietDon.Anchor = ((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | (System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvChiTietDon.AutoGenerateColumns = false;
            this.dgvChiTietDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTietDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvChiTietDon.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvChiTietDon.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyleOrder.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyleOrder.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyleOrder.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            headerStyleOrder.ForeColor = System.Drawing.Color.White;
            headerStyleOrder.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            headerStyleOrder.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            headerStyleOrder.SelectionForeColor = System.Drawing.Color.White;
            this.dgvChiTietDon.ColumnHeadersDefaultCellStyle = headerStyleOrder;
            this.dgvChiTietDon.ColumnHeadersHeight = 34;
            this.dgvChiTietDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChiTietDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSTT,
                this.colTenDoUongCT,
                this.colSL,
                this.colThanhTien,
                this.colYeuCau
            });
            altRowStyleOrder.BackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            this.dgvChiTietDon.AlternatingRowsDefaultCellStyle = altRowStyleOrder;
            rowStyleOrder.BackColor = System.Drawing.Color.White;
            rowStyleOrder.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            rowStyleOrder.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            rowStyleOrder.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            rowStyleOrder.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            rowStyleOrder.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.dgvChiTietDon.DefaultCellStyle = rowStyleOrder;
            this.dgvChiTietDon.EnableHeadersVisualStyles = false;
            this.dgvChiTietDon.GridColor = System.Drawing.Color.FromArgb(232, 216, 200);
            this.dgvChiTietDon.Location = new System.Drawing.Point(12, 148);
            this.dgvChiTietDon.MultiSelect = false;
            this.dgvChiTietDon.Name = "dgvChiTietDon";
            this.dgvChiTietDon.ReadOnly = true;
            this.dgvChiTietDon.RowHeadersVisible = false;
            this.dgvChiTietDon.RowTemplate.Height = 28;
            this.dgvChiTietDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietDon.Size = new System.Drawing.Size(460, 294);
            this.dgvChiTietDon.TabIndex = 10;
            this.dgvChiTietDon.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTietDon_CellDoubleClick);

            // colSTT
            this.colSTT.DataPropertyName = "STT";
            centerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colSTT.DefaultCellStyle = centerStyle;
            this.colSTT.HeaderText = "STT";
            this.colSTT.Name = "colSTT";
            this.colSTT.ReadOnly = true;
            this.colSTT.Width = 44;

            // colTenDoUongCT
            this.colTenDoUongCT.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTenDoUongCT.DataPropertyName = "TenSanPham";
            this.colTenDoUongCT.HeaderText = "Tên đồ uống";
            this.colTenDoUongCT.MinimumWidth = 140;
            this.colTenDoUongCT.Name = "colTenDoUongCT";
            this.colTenDoUongCT.ReadOnly = true;

            // colSL
            this.colSL.DataPropertyName = "SoLuong";
            this.colSL.DefaultCellStyle = centerStyle;
            this.colSL.HeaderText = "SL";
            this.colSL.Name = "colSL";
            this.colSL.ReadOnly = true;
            this.colSL.Width = 44;

            // colThanhTien
            this.colThanhTien.DataPropertyName = "ThanhTien";
            moneyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            moneyStyle.Format = "N0";
            this.colThanhTien.DefaultCellStyle = moneyStyle;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            this.colThanhTien.Width = 90;

            // colYeuCau
            this.colYeuCau.DataPropertyName = "YeuCau";
            this.colYeuCau.HeaderText = "Yêu cầu";
            this.colYeuCau.Name = "colYeuCau";
            this.colYeuCau.ReadOnly = true;
            this.colYeuCau.Width = 98;

            // lblTongTienTitle
            this.lblTongTienTitle.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.lblTongTienTitle.AutoSize = true;
            this.lblTongTienTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongTienTitle.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblTongTienTitle.Location = new System.Drawing.Point(186, 462);
            this.lblTongTienTitle.Name = "lblTongTienTitle";
            this.lblTongTienTitle.Size = new System.Drawing.Size(79, 19);
            this.lblTongTienTitle.TabIndex = 11;
            this.lblTongTienTitle.Text = "Tổng tiền:";

            // txtTongTien (nền #F9D9BB, chữ đỏ #C62828 đậm căn phải)
            this.txtTongTien.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.txtTongTien.BackColor = System.Drawing.Color.FromArgb(249, 217, 187);
            this.txtTongTien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTongTien.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.txtTongTien.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.txtTongTien.Location = new System.Drawing.Point(272, 456);
            this.txtTongTien.Name = "txtTongTien";
            this.txtTongTien.ReadOnly = true;
            this.txtTongTien.Size = new System.Drawing.Size(200, 31);
            this.txtTongTien.TabIndex = 12;
            this.txtTongTien.Text = "0";
            this.txtTongTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            // btnSuaMon (nút thường viền/chữ cam #E8692F)
            this.btnSuaMon.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnSuaMon.BackColor = System.Drawing.Color.White;
            this.btnSuaMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuaMon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnSuaMon.FlatAppearance.BorderSize = 1;
            this.btnSuaMon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnSuaMon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnSuaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaMon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnSuaMon.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnSuaMon.Location = new System.Drawing.Point(240, 500);
            this.btnSuaMon.Name = "btnSuaMon";
            this.btnSuaMon.Size = new System.Drawing.Size(110, 36);
            this.btnSuaMon.TabIndex = 13;
            this.btnSuaMon.Text = "Sửa món";
            this.btnSuaMon.UseVisualStyleBackColor = false;
            this.btnSuaMon.Click += new System.EventHandler(this.btnSuaMon_Click);

            // btnXoaMon (nút xóa viền/chữ đỏ #C62828)
            this.btnXoaMon.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnXoaMon.BackColor = System.Drawing.Color.White;
            this.btnXoaMon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaMon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXoaMon.FlatAppearance.BorderSize = 1;
            this.btnXoaMon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(255, 224, 224);
            this.btnXoaMon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 240, 240);
            this.btnXoaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaMon.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnXoaMon.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXoaMon.Location = new System.Drawing.Point(362, 500);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(110, 36);
            this.btnXoaMon.TabIndex = 14;
            this.btnXoaMon.Text = "Xóa món";
            this.btnXoaMon.UseVisualStyleBackColor = false;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);

            // 
            // frmDatMon (kích thước chuẩn panel phải 1080 x 688, nền #FFF7F0)
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(1080, 688);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.MinimumSize = new System.Drawing.Size(940, 580);
            this.Name = "frmDatMon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đơn hàng - The Coffee House";
            this.Load += new System.EventHandler(this.frmDatMon_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlTimKiem.ResumeLayout(false);
            this.tlpTimKiem.ResumeLayout(false);
            this.tlpTimKiem.PerformLayout();
            this.pnlBangDoUong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoUong)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDon)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnTaoDonMoi;
        private System.Windows.Forms.Button btnHuyDon;
        private System.Windows.Forms.Button btnGanHoiVien;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.TableLayoutPanel tlpTimKiem;
        private System.Windows.Forms.Label lblTimMon;
        private System.Windows.Forms.TextBox txtTimMon;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.Panel pnlBangDoUong;
        private System.Windows.Forms.DataGridView dgvDoUong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblDonHangTitle;
        private System.Windows.Forms.Label lblTrangThaiDon;
        private System.Windows.Forms.Label lblMaDHTitle;
        private System.Windows.Forms.Label lblMaDHVal;
        private System.Windows.Forms.Label lblHinhThucTitle;
        private System.Windows.Forms.Label lblHinhThucVal;
        private System.Windows.Forms.Label lblBanTitle;
        private System.Windows.Forms.Label lblBanVal;
        private System.Windows.Forms.Label lblHoiVienTitle;
        private System.Windows.Forms.Label lblHoiVienVal;
        private System.Windows.Forms.DataGridView dgvChiTietDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDoUongCT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colYeuCau;
        private System.Windows.Forms.Label lblTongTienTitle;
        private System.Windows.Forms.TextBox txtTongTien;
        private System.Windows.Forms.Button btnSuaMon;
        private System.Windows.Forms.Button btnXoaMon;
    }
}