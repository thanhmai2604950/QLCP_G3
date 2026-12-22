namespace QLCP.GUI
{
    partial class frmTaiKhoan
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

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();

            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.pnlOtimKiemVien = new System.Windows.Forms.Panel();
            this.pnlOtimKiemNen = new System.Windows.Forms.Panel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();

            this.pnlChucNang = new System.Windows.Forms.Panel();
            this.btnTaoTaiKhoan = new System.Windows.Forms.Button();
            this.btnKhoaTaiKhoan = new System.Windows.Forms.Button();
            this.btnMoKhoa = new System.Windows.Forms.Button();
            this.btnDoiMatKhau = new System.Windows.Forms.Button();
            this.btnPhanQuyen = new System.Windows.Forms.Button();

            this.pnlBangWrapper = new System.Windows.Forms.Panel();
            this.pnlKhungBang = new System.Windows.Forms.Panel();
            this.dgvTaiKhoan = new System.Windows.Forms.DataGridView();

            this.pnlHeader.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.pnlOtimKiemVien.SuspendLayout();
            this.pnlOtimKiemNen.SuspendLayout();
            this.pnlChucNang.SuspendLayout();
            this.pnlBangWrapper.SuspendLayout();
            this.pnlKhungBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).BeginInit();
            this.SuspendLayout();

            // 
            // pnlHeader (Banner cam #EA8025 đồng bộ The Coffee House)
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(234, 128, 37);
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(960, 62);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblTieuDe (QUẢN LÝ TÀI KHOẢN in hoa, căn giữa)
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(960, 62);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlTimKiem (Dòng 1 dưới banner: Tìm kiếm + ô nhập lọc tức thì)
            // 
            this.pnlTimKiem.BackColor = System.Drawing.Color.White;
            this.pnlTimKiem.Controls.Add(this.lblTimKiem);
            this.pnlTimKiem.Controls.Add(this.pnlOtimKiemVien);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(0, 62);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(960, 56);
            this.pnlTimKiem.TabIndex = 1;

            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.lblTimKiem.Location = new System.Drawing.Point(24, 19);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(72, 19);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";

            // 
            // pnlOtimKiemVien (Viền mảnh 1px quanh ô tìm kiếm)
            // 
            this.pnlOtimKiemVien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOtimKiemVien.BackColor = System.Drawing.Color.FromArgb(215, 200, 188);
            this.pnlOtimKiemVien.Controls.Add(this.pnlOtimKiemNen);
            this.pnlOtimKiemVien.Location = new System.Drawing.Point(104, 13);
            this.pnlOtimKiemVien.Name = "pnlOtimKiemVien";
            this.pnlOtimKiemVien.Padding = new System.Windows.Forms.Padding(1);
            this.pnlOtimKiemVien.Size = new System.Drawing.Size(832, 34);
            this.pnlOtimKiemVien.TabIndex = 1;

            // 
            // pnlOtimKiemNen
            // 
            this.pnlOtimKiemNen.BackColor = System.Drawing.Color.White;
            this.pnlOtimKiemNen.Controls.Add(this.txtTimKiem);
            this.pnlOtimKiemNen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOtimKiemNen.Location = new System.Drawing.Point(1, 1);
            this.pnlOtimKiemNen.Name = "pnlOtimKiemNen";
            this.pnlOtimKiemNen.Size = new System.Drawing.Size(830, 32);
            this.pnlOtimKiemNen.TabIndex = 0;

            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimKiem.ForeColor = System.Drawing.Color.Gray;
            this.txtTimKiem.Location = new System.Drawing.Point(10, 7);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(810, 18);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.Enter += new System.EventHandler(this.txtTimKiem_Enter);
            this.txtTimKiem.Leave += new System.EventHandler(this.txtTimKiem_Leave);
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);

            // 
            // pnlChucNang (Dòng 2: 5 nút chức năng xếp 1 hàng ngang NGAY TRÊN BẢNG)
            // 
            this.pnlChucNang.BackColor = System.Drawing.Color.White;
            this.pnlChucNang.Controls.Add(this.btnTaoTaiKhoan);
            this.pnlChucNang.Controls.Add(this.btnKhoaTaiKhoan);
            this.pnlChucNang.Controls.Add(this.btnMoKhoa);
            this.pnlChucNang.Controls.Add(this.btnDoiMatKhau);
            this.pnlChucNang.Controls.Add(this.btnPhanQuyen);
            this.pnlChucNang.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChucNang.Location = new System.Drawing.Point(0, 118);
            this.pnlChucNang.Name = "pnlChucNang";
            this.pnlChucNang.Size = new System.Drawing.Size(960, 52);
            this.pnlChucNang.TabIndex = 2;

            // 
            // btnTaoTaiKhoan (Nút chính màu cam #EA8025 chữ trắng)
            // 
            this.btnTaoTaiKhoan.BackColor = System.Drawing.Color.FromArgb(234, 128, 37);
            this.btnTaoTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaoTaiKhoan.FlatAppearance.BorderSize = 0;
            this.btnTaoTaiKhoan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(214, 110, 22);
            this.btnTaoTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTaoTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.btnTaoTaiKhoan.Location = new System.Drawing.Point(24, 6);
            this.btnTaoTaiKhoan.Name = "btnTaoTaiKhoan";
            this.btnTaoTaiKhoan.Size = new System.Drawing.Size(152, 36);
            this.btnTaoTaiKhoan.TabIndex = 0;
            this.btnTaoTaiKhoan.Text = "+ Tạo tài khoản";
            this.btnTaoTaiKhoan.UseVisualStyleBackColor = false;
            this.btnTaoTaiKhoan.Click += new System.EventHandler(this.btnTaoTaiKhoan_Click);

            // 
            // btnKhoaTaiKhoan
            // 
            this.btnKhoaTaiKhoan.BackColor = System.Drawing.Color.White;
            this.btnKhoaTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKhoaTaiKhoan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 195, 175);
            this.btnKhoaTaiKhoan.FlatAppearance.BorderSize = 1;
            this.btnKhoaTaiKhoan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 243, 234);
            this.btnKhoaTaiKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhoaTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKhoaTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(190, 52, 42);
            this.btnKhoaTaiKhoan.Location = new System.Drawing.Point(188, 6);
            this.btnKhoaTaiKhoan.Name = "btnKhoaTaiKhoan";
            this.btnKhoaTaiKhoan.Size = new System.Drawing.Size(148, 36);
            this.btnKhoaTaiKhoan.TabIndex = 1;
            this.btnKhoaTaiKhoan.Text = "Khóa tài khoản";
            this.btnKhoaTaiKhoan.UseVisualStyleBackColor = false;
            this.btnKhoaTaiKhoan.Click += new System.EventHandler(this.btnKhoaTaiKhoan_Click);

            // 
            // btnMoKhoa
            // 
            this.btnMoKhoa.BackColor = System.Drawing.Color.White;
            this.btnMoKhoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoKhoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 195, 175);
            this.btnMoKhoa.FlatAppearance.BorderSize = 1;
            this.btnMoKhoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 243, 234);
            this.btnMoKhoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoKhoa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMoKhoa.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnMoKhoa.Location = new System.Drawing.Point(348, 6);
            this.btnMoKhoa.Name = "btnMoKhoa";
            this.btnMoKhoa.Size = new System.Drawing.Size(166, 36);
            this.btnMoKhoa.TabIndex = 2;
            this.btnMoKhoa.Text = "Mở khóa tài khoản";
            this.btnMoKhoa.UseVisualStyleBackColor = false;
            this.btnMoKhoa.Click += new System.EventHandler(this.btnMoKhoa_Click);

            // 
            // btnDoiMatKhau
            // 
            this.btnDoiMatKhau.BackColor = System.Drawing.Color.White;
            this.btnDoiMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoiMatKhau.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 195, 175);
            this.btnDoiMatKhau.FlatAppearance.BorderSize = 1;
            this.btnDoiMatKhau.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 243, 234);
            this.btnDoiMatKhau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoiMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDoiMatKhau.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68);
            this.btnDoiMatKhau.Location = new System.Drawing.Point(526, 6);
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(138, 36);
            this.btnDoiMatKhau.TabIndex = 3;
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.UseVisualStyleBackColor = false;
            this.btnDoiMatKhau.Click += new System.EventHandler(this.btnDoiMatKhau_Click);

            // 
            // btnPhanQuyen
            // 
            this.btnPhanQuyen.BackColor = System.Drawing.Color.White;
            this.btnPhanQuyen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPhanQuyen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(220, 195, 175);
            this.btnPhanQuyen.FlatAppearance.BorderSize = 1;
            this.btnPhanQuyen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 243, 234);
            this.btnPhanQuyen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhanQuyen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPhanQuyen.ForeColor = System.Drawing.Color.FromArgb(68, 68, 68);
            this.btnPhanQuyen.Location = new System.Drawing.Point(676, 6);
            this.btnPhanQuyen.Name = "btnPhanQuyen";
            this.btnPhanQuyen.Size = new System.Drawing.Size(132, 36);
            this.btnPhanQuyen.TabIndex = 4;
            this.btnPhanQuyen.Text = "Phân quyền";
            this.btnPhanQuyen.UseVisualStyleBackColor = false;
            this.btnPhanQuyen.Click += new System.EventHandler(this.btnPhanQuyen_Click);

            // 
            // pnlBangWrapper (Khoảng đệm đều 24px bao quanh khung bảng)
            // 
            this.pnlBangWrapper.BackColor = System.Drawing.Color.White;
            this.pnlBangWrapper.Controls.Add(this.pnlKhungBang);
            this.pnlBangWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBangWrapper.Location = new System.Drawing.Point(0, 170);
            this.pnlBangWrapper.Name = "pnlBangWrapper";
            this.pnlBangWrapper.Padding = new System.Windows.Forms.Padding(24, 6, 24, 24);
            this.pnlBangWrapper.Size = new System.Drawing.Size(960, 410);
            this.pnlBangWrapper.TabIndex = 3;

            // 
            // pnlKhungBang (Khung viền sắc nét 1px quanh DataGridView)
            // 
            this.pnlKhungBang.BackColor = System.Drawing.Color.FromArgb(228, 212, 198);
            this.pnlKhungBang.Controls.Add(this.dgvTaiKhoan);
            this.pnlKhungBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKhungBang.Location = new System.Drawing.Point(24, 6);
            this.pnlKhungBang.Name = "pnlKhungBang";
            this.pnlKhungBang.Padding = new System.Windows.Forms.Padding(1);
            this.pnlKhungBang.Size = new System.Drawing.Size(912, 380);
            this.pnlKhungBang.TabIndex = 0;

            // 
            // dgvTaiKhoan (Chỉ tô hàng khi click, không tô cột)
            // 
            this.dgvTaiKhoan.AllowUserToAddRows = false;
            this.dgvTaiKhoan.AllowUserToDeleteRows = false;
            this.dgvTaiKhoan.AllowUserToResizeRows = false;
            this.dgvTaiKhoan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTaiKhoan.BackgroundColor = System.Drawing.Color.White;
            this.dgvTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTaiKhoan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTaiKhoan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(253, 241, 229);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(148, 68, 14);
            headerStyle.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            // Khóa màu chọn của tiêu đề cột trùng màu nền -> click ô không bị tô cột
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(253, 241, 229);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(148, 68, 14);
            this.dgvTaiKhoan.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvTaiKhoan.ColumnHeadersHeight = 42;
            this.dgvTaiKhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            rowStyle.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 232, 208);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.dgvTaiKhoan.DefaultCellStyle = rowStyle;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 250, 245);
            this.dgvTaiKhoan.AlternatingRowsDefaultCellStyle = altRowStyle;

            this.dgvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTaiKhoan.EnableHeadersVisualStyles = false;
            this.dgvTaiKhoan.GridColor = System.Drawing.Color.FromArgb(238, 226, 214);
            this.dgvTaiKhoan.MultiSelect = false;
            this.dgvTaiKhoan.Name = "dgvTaiKhoan";
            this.dgvTaiKhoan.ReadOnly = true;
            this.dgvTaiKhoan.RowHeadersVisible = false;
            this.dgvTaiKhoan.RowTemplate.Height = 40;
            this.dgvTaiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTaiKhoan.TabIndex = 0;
            this.dgvTaiKhoan.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTaiKhoan_CellFormatting);
            this.dgvTaiKhoan.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvTaiKhoan_CellPainting);
            this.dgvTaiKhoan.SelectionChanged += new System.EventHandler(this.dgvTaiKhoan_SelectionChanged);

            // 
            // frmTaiKhoan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(960, 580);
            this.Controls.Add(this.pnlBangWrapper);
            this.Controls.Add(this.pnlChucNang);
            this.Controls.Add(this.pnlTimKiem);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(880, 520);
            this.Name = "frmTaiKhoan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý tài khoản - THE COFFEE HOUSE";
            this.Load += new System.EventHandler(this.frmTaiKhoan_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.pnlOtimKiemVien.ResumeLayout(false);
            this.pnlOtimKiemNen.ResumeLayout(false);
            this.pnlOtimKiemNen.PerformLayout();
            this.pnlChucNang.ResumeLayout(false);
            this.pnlBangWrapper.ResumeLayout(false);
            this.pnlKhungBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.Panel pnlOtimKiemVien;
        private System.Windows.Forms.Panel pnlOtimKiemNen;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Panel pnlChucNang;
        private System.Windows.Forms.Button btnTaoTaiKhoan;
        private System.Windows.Forms.Button btnKhoaTaiKhoan;
        private System.Windows.Forms.Button btnMoKhoa;
        private System.Windows.Forms.Button btnDoiMatKhau;
        private System.Windows.Forms.Button btnPhanQuyen;
        private System.Windows.Forms.Panel pnlBangWrapper;
        private System.Windows.Forms.Panel pnlKhungBang;
        private System.Windows.Forms.DataGridView dgvTaiKhoan;
    }
}

