namespace QLCP.GUI
{
    partial class frmQuanLyBaoCao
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.flpBoLoc = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlTuNgay = new System.Windows.Forms.Panel();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.pnlDenNgay = new System.Windows.Forms.Panel();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.pnlLoaiSanPham = new System.Windows.Forms.Panel();
            this.cboLoaiSanPham = new System.Windows.Forms.ComboBox();
            this.lblLoaiSanPham = new System.Windows.Forms.Label();
            this.pnlNguyenVatLieu = new System.Windows.Forms.Panel();
            this.cboNguyenVatLieu = new System.Windows.Forms.ComboBox();
            this.lblNguyenVatLieu = new System.Windows.Forms.Label();
            this.pnlHoiVien = new System.Windows.Forms.Panel();
            this.cboHoiVien = new System.Windows.Forms.ComboBox();
            this.lblHoiVien = new System.Windows.Forms.Label();
            this.lblGhiChuLoc = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.cboLoaiBaoCao = new System.Windows.Forms.ComboBox();
            this.lblLoaiBaoCao = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pnlReport = new System.Windows.Forms.Panel();
            this.rpvBaoCao = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlHeader.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.flpBoLoc.SuspendLayout();
            this.pnlTuNgay.SuspendLayout();
            this.pnlDenNgay.SuspendLayout();
            this.pnlLoaiSanPham.SuspendLayout();
            this.pnlNguyenVatLieu.SuspendLayout();
            this.pnlHoiVien.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(234)))), ((int)(((byte)(217)))));
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1200, 80);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ BÁO CÁO";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.pnlFilter.Controls.Add(this.flpBoLoc);
            this.pnlFilter.Controls.Add(this.pnlTopBar);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 80);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1200, 128);
            this.pnlFilter.TabIndex = 1;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.pnlTopBar.Controls.Add(this.btnLamMoi);
            this.pnlTopBar.Controls.Add(this.btnXemBaoCao);
            this.pnlTopBar.Controls.Add(this.cboLoaiBaoCao);
            this.pnlTopBar.Controls.Add(this.lblLoaiBaoCao);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1200, 56);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblLoaiBaoCao
            // 
            this.lblLoaiBaoCao.AutoSize = true;
            this.lblLoaiBaoCao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoaiBaoCao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblLoaiBaoCao.Location = new System.Drawing.Point(16, 17);
            this.lblLoaiBaoCao.Name = "lblLoaiBaoCao";
            this.lblLoaiBaoCao.Size = new System.Drawing.Size(113, 21);
            this.lblLoaiBaoCao.TabIndex = 0;
            this.lblLoaiBaoCao.Text = "Loại báo cáo:";
            // 
            // cboLoaiBaoCao
            // 
            this.cboLoaiBaoCao.BackColor = System.Drawing.Color.White;
            this.cboLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiBaoCao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLoaiBaoCao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.cboLoaiBaoCao.FormattingEnabled = true;
            this.cboLoaiBaoCao.Items.AddRange(new object[] {
            "Thống kê doanh thu",
            "Thống kê sản phẩm bán chạy",
            "Thống kê số đơn hàng theo khung giờ",
            "Báo cáo tồn kho nguyên vật liệu hiện tại",
            "Thống kê lượt mua của hội viên"});
            this.cboLoaiBaoCao.Location = new System.Drawing.Point(135, 13);
            this.cboLoaiBaoCao.Name = "cboLoaiBaoCao";
            this.cboLoaiBaoCao.Size = new System.Drawing.Size(345, 29);
            this.cboLoaiBaoCao.TabIndex = 1;
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            this.btnXemBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemBaoCao.FlatAppearance.BorderSize = 0;
            this.btnXemBaoCao.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(96)))), ((int)(((byte)(32)))));
            this.btnXemBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemBaoCao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnXemBaoCao.Location = new System.Drawing.Point(500, 11);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(140, 34);
            this.btnXemBaoCao.TabIndex = 2;
            this.btnXemBaoCao.Text = "Xem báo cáo";
            this.btnXemBaoCao.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.White;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 1;
            this.btnLamMoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(226)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(110)))), ((int)(((byte)(42)))));
            this.btnLamMoi.Location = new System.Drawing.Point(652, 11);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(115, 34);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // flpBoLoc
            // 
            this.flpBoLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.flpBoLoc.Controls.Add(this.pnlTuNgay);
            this.flpBoLoc.Controls.Add(this.pnlDenNgay);
            this.flpBoLoc.Controls.Add(this.pnlLoaiSanPham);
            this.flpBoLoc.Controls.Add(this.pnlNguyenVatLieu);
            this.flpBoLoc.Controls.Add(this.pnlHoiVien);
            this.flpBoLoc.Controls.Add(this.lblGhiChuLoc);
            this.flpBoLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBoLoc.Location = new System.Drawing.Point(0, 56);
            this.flpBoLoc.Name = "flpBoLoc";
            this.flpBoLoc.Padding = new System.Windows.Forms.Padding(16, 4, 16, 8);
            this.flpBoLoc.Size = new System.Drawing.Size(1200, 72);
            this.flpBoLoc.TabIndex = 1;
            // 
            // pnlTuNgay
            // 
            this.pnlTuNgay.Controls.Add(this.dtpTuNgay);
            this.pnlTuNgay.Controls.Add(this.lblTuNgay);
            this.pnlTuNgay.Location = new System.Drawing.Point(16, 4);
            this.pnlTuNgay.Margin = new System.Windows.Forms.Padding(0, 0, 16, 4);
            this.pnlTuNgay.Name = "pnlTuNgay";
            this.pnlTuNgay.Size = new System.Drawing.Size(165, 56);
            this.pnlTuNgay.TabIndex = 0;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            this.lblTuNgay.Location = new System.Drawing.Point(0, 0);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(68, 20);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(0, 23);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(160, 29);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // pnlDenNgay
            // 
            this.pnlDenNgay.Controls.Add(this.dtpDenNgay);
            this.pnlDenNgay.Controls.Add(this.lblDenNgay);
            this.pnlDenNgay.Location = new System.Drawing.Point(197, 4);
            this.pnlDenNgay.Margin = new System.Windows.Forms.Padding(0, 0, 16, 4);
            this.pnlDenNgay.Name = "pnlDenNgay";
            this.pnlDenNgay.Size = new System.Drawing.Size(165, 56);
            this.pnlDenNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDenNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            this.lblDenNgay.Location = new System.Drawing.Point(0, 0);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(78, 20);
            this.lblDenNgay.TabIndex = 0;
            this.lblDenNgay.Text = "Đến ngày";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(0, 23);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(160, 29);
            this.dtpDenNgay.TabIndex = 1;
            // 
            // pnlLoaiSanPham
            // 
            this.pnlLoaiSanPham.Controls.Add(this.cboLoaiSanPham);
            this.pnlLoaiSanPham.Controls.Add(this.lblLoaiSanPham);
            this.pnlLoaiSanPham.Location = new System.Drawing.Point(378, 4);
            this.pnlLoaiSanPham.Margin = new System.Windows.Forms.Padding(0, 0, 16, 4);
            this.pnlLoaiSanPham.Name = "pnlLoaiSanPham";
            this.pnlLoaiSanPham.Size = new System.Drawing.Size(235, 56);
            this.pnlLoaiSanPham.TabIndex = 2;
            this.pnlLoaiSanPham.Visible = false;
            // 
            // lblLoaiSanPham
            // 
            this.lblLoaiSanPham.AutoSize = true;
            this.lblLoaiSanPham.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoaiSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            this.lblLoaiSanPham.Location = new System.Drawing.Point(0, 0);
            this.lblLoaiSanPham.Name = "lblLoaiSanPham";
            this.lblLoaiSanPham.Size = new System.Drawing.Size(113, 20);
            this.lblLoaiSanPham.TabIndex = 0;
            this.lblLoaiSanPham.Text = "Loại sản phẩm";
            // 
            // cboLoaiSanPham
            // 
            this.cboLoaiSanPham.BackColor = System.Drawing.Color.White;
            this.cboLoaiSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiSanPham.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLoaiSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.cboLoaiSanPham.FormattingEnabled = true;
            this.cboLoaiSanPham.Location = new System.Drawing.Point(0, 23);
            this.cboLoaiSanPham.Name = "cboLoaiSanPham";
            this.cboLoaiSanPham.Size = new System.Drawing.Size(230, 29);
            this.cboLoaiSanPham.TabIndex = 1;
            // 
            // pnlNguyenVatLieu
            // 
            this.pnlNguyenVatLieu.Controls.Add(this.cboNguyenVatLieu);
            this.pnlNguyenVatLieu.Controls.Add(this.lblNguyenVatLieu);
            this.pnlNguyenVatLieu.Location = new System.Drawing.Point(629, 4);
            this.pnlNguyenVatLieu.Margin = new System.Windows.Forms.Padding(0, 0, 16, 4);
            this.pnlNguyenVatLieu.Name = "pnlNguyenVatLieu";
            this.pnlNguyenVatLieu.Size = new System.Drawing.Size(260, 56);
            this.pnlNguyenVatLieu.TabIndex = 3;
            this.pnlNguyenVatLieu.Visible = false;
            // 
            // lblNguyenVatLieu
            // 
            this.lblNguyenVatLieu.AutoSize = true;
            this.lblNguyenVatLieu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNguyenVatLieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            this.lblNguyenVatLieu.Location = new System.Drawing.Point(0, 0);
            this.lblNguyenVatLieu.Name = "lblNguyenVatLieu";
            this.lblNguyenVatLieu.Size = new System.Drawing.Size(124, 20);
            this.lblNguyenVatLieu.TabIndex = 0;
            this.lblNguyenVatLieu.Text = "Nguyên vật liệu";
            // 
            // cboNguyenVatLieu
            // 
            this.cboNguyenVatLieu.BackColor = System.Drawing.Color.White;
            this.cboNguyenVatLieu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNguyenVatLieu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboNguyenVatLieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.cboNguyenVatLieu.FormattingEnabled = true;
            this.cboNguyenVatLieu.Location = new System.Drawing.Point(0, 23);
            this.cboNguyenVatLieu.Name = "cboNguyenVatLieu";
            this.cboNguyenVatLieu.Size = new System.Drawing.Size(255, 29);
            this.cboNguyenVatLieu.TabIndex = 1;
            // 
            // pnlHoiVien
            // 
            this.pnlHoiVien.Controls.Add(this.cboHoiVien);
            this.pnlHoiVien.Controls.Add(this.lblHoiVien);
            this.pnlHoiVien.Location = new System.Drawing.Point(905, 4);
            this.pnlHoiVien.Margin = new System.Windows.Forms.Padding(0, 0, 16, 4);
            this.pnlHoiVien.Name = "pnlHoiVien";
            this.pnlHoiVien.Size = new System.Drawing.Size(260, 56);
            this.pnlHoiVien.TabIndex = 4;
            this.pnlHoiVien.Visible = false;
            // 
            // lblHoiVien
            // 
            this.lblHoiVien.AutoSize = true;
            this.lblHoiVien.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoiVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(58)))), ((int)(((byte)(34)))));
            this.lblHoiVien.Location = new System.Drawing.Point(0, 0);
            this.lblHoiVien.Name = "lblHoiVien";
            this.lblHoiVien.Size = new System.Drawing.Size(70, 20);
            this.lblHoiVien.TabIndex = 0;
            this.lblHoiVien.Text = "Hội viên";
            // 
            // cboHoiVien
            // 
            this.cboHoiVien.BackColor = System.Drawing.Color.White;
            this.cboHoiVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHoiVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboHoiVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.cboHoiVien.FormattingEnabled = true;
            this.cboHoiVien.Location = new System.Drawing.Point(0, 23);
            this.cboHoiVien.Name = "cboHoiVien";
            this.cboHoiVien.Size = new System.Drawing.Size(255, 29);
            this.cboHoiVien.TabIndex = 1;
            // 
            // lblGhiChuLoc
            // 
            this.lblGhiChuLoc.AutoSize = true;
            this.lblGhiChuLoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGhiChuLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(92)))), ((int)(((byte)(68)))));
            this.lblGhiChuLoc.Location = new System.Drawing.Point(1185, 32);
            this.lblGhiChuLoc.Margin = new System.Windows.Forms.Padding(4, 28, 8, 0);
            this.lblGhiChuLoc.Name = "lblGhiChuLoc";
            this.lblGhiChuLoc.Size = new System.Drawing.Size(417, 20);
            this.lblGhiChuLoc.TabIndex = 5;
            this.lblGhiChuLoc.Text = "Báo cáo hiển thị tồn kho tại thời điểm hiện tại (không lọc theo ngày).";
            this.lblGhiChuLoc.Visible = false;
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(220)))), ((int)(((byte)(210)))));
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDivider.Location = new System.Drawing.Point(0, 208);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(1200, 2);
            this.pnlDivider.TabIndex = 2;
            // 
            // pnlReport
            // 
            this.pnlReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.pnlReport.Controls.Add(this.rpvBaoCao);
            this.pnlReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReport.Location = new System.Drawing.Point(0, 210);
            this.pnlReport.Name = "pnlReport";
            this.pnlReport.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlReport.Size = new System.Drawing.Size(1200, 510);
            this.pnlReport.TabIndex = 3;
            // 
            // rpvBaoCao
            // 
            this.rpvBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rpvBaoCao.Location = new System.Drawing.Point(16, 12);
            this.rpvBaoCao.Name = "rpvBaoCao";
            this.rpvBaoCao.Size = new System.Drawing.Size(1168, 486);
            this.rpvBaoCao.TabIndex = 0;
            // 
            // frmQuanLyBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlReport);
            this.Controls.Add(this.pnlDivider);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "frmQuanLyBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý báo cáo";
            this.pnlHeader.ResumeLayout(false);
            this.pnlFilter.ResumeLayout(false);
            this.flpBoLoc.ResumeLayout(false);
            this.flpBoLoc.PerformLayout();
            this.pnlTuNgay.ResumeLayout(false);
            this.pnlTuNgay.PerformLayout();
            this.pnlDenNgay.ResumeLayout(false);
            this.pnlDenNgay.PerformLayout();
            this.pnlLoaiSanPham.ResumeLayout(false);
            this.pnlLoaiSanPham.PerformLayout();
            this.pnlNguyenVatLieu.ResumeLayout(false);
            this.pnlNguyenVatLieu.PerformLayout();
            this.pnlHoiVien.ResumeLayout(false);
            this.pnlHoiVien.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlReport.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblLoaiBaoCao;
        private System.Windows.Forms.ComboBox cboLoaiBaoCao;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.FlowLayoutPanel flpBoLoc;
        private System.Windows.Forms.Panel pnlTuNgay;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Panel pnlDenNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Panel pnlLoaiSanPham;
        private System.Windows.Forms.Label lblLoaiSanPham;
        private System.Windows.Forms.ComboBox cboLoaiSanPham;
        private System.Windows.Forms.Panel pnlNguyenVatLieu;
        private System.Windows.Forms.Label lblNguyenVatLieu;
        private System.Windows.Forms.ComboBox cboNguyenVatLieu;
        private System.Windows.Forms.Panel pnlHoiVien;
        private System.Windows.Forms.Label lblHoiVien;
        private System.Windows.Forms.ComboBox cboHoiVien;
        private System.Windows.Forms.Label lblGhiChuLoc;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Panel pnlReport;
        private Microsoft.Reporting.WinForms.ReportViewer rpvBaoCao;
    }
}