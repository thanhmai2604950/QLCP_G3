namespace QLCP.GUI
{
    partial class frmNhanVien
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
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle maStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle hoTenStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle ngaySinhStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle gioiTinhStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle thaoTacHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.btnThemNhanVien = new System.Windows.Forms.Button();
            this.pnlBoLoc = new System.Windows.Forms.Panel();
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblLocViTri = new System.Windows.Forms.Label();
            this.cboLocViTri = new System.Windows.Forms.ComboBox();
            this.pnlKhoangCach = new System.Windows.Forms.Panel();
            this.pnlBang = new System.Windows.Forms.Panel();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.colMaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colViTri = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThaoTac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlChanBang = new System.Windows.Forms.Panel();
            this.lblThongKe = new System.Windows.Forms.Label();

            this.pnlHeader.SuspendLayout();
            this.pnlBoLoc.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.pnlBang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.pnlChanBang.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.btnThemNhanVien);
            this.pnlHeader.Controls.Add(this.lblMoTa);
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(24, 18);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1012, 78);
            this.pnlHeader.TabIndex = 0;

            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(74, 44, 29);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(244, 36);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản lý nhân viên";

            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(140, 114, 98);
            this.lblMoTa.Location = new System.Drawing.Point(3, 40);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(405, 17);
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Quản lý danh sách nhân sự, chức vụ và thông tin liên hệ của quán.";

            // 
            // btnThemNhanVien
            // 
            this.btnThemNhanVien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemNhanVien.BackColor = System.Drawing.Color.FromArgb(234, 128, 37);
            this.btnThemNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemNhanVien.FlatAppearance.BorderSize = 0;
            this.btnThemNhanVien.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(196, 98, 22);
            this.btnThemNhanVien.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(214, 111, 26);
            this.btnThemNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemNhanVien.ForeColor = System.Drawing.Color.White;
            this.btnThemNhanVien.Location = new System.Drawing.Point(842, 14);
            this.btnThemNhanVien.Name = "btnThemNhanVien";
            this.btnThemNhanVien.Size = new System.Drawing.Size(170, 42);
            this.btnThemNhanVien.TabIndex = 2;
            this.btnThemNhanVien.Text = "+  Thêm nhân viên";
            this.btnThemNhanVien.UseVisualStyleBackColor = false;
            this.btnThemNhanVien.Click += new System.EventHandler(this.btnThemNhanVien_Click);

            // 
            // pnlBoLoc
            // 
            this.pnlBoLoc.BackColor = System.Drawing.Color.White;
            this.pnlBoLoc.Controls.Add(this.cboLocViTri);
            this.pnlBoLoc.Controls.Add(this.lblLocViTri);
            this.pnlBoLoc.Controls.Add(this.pnlTimKiem);
            this.pnlBoLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBoLoc.Location = new System.Drawing.Point(24, 96);
            this.pnlBoLoc.Name = "pnlBoLoc";
            this.pnlBoLoc.Size = new System.Drawing.Size(1012, 66);
            this.pnlBoLoc.TabIndex = 1;
            this.pnlBoLoc.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);

            // 
            // pnlTimKiem
            // 
            this.pnlTimKiem.BackColor = System.Drawing.Color.FromArgb(250, 247, 244);
            this.pnlTimKiem.Controls.Add(this.txtTimKiem);
            this.pnlTimKiem.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlTimKiem.Location = new System.Drawing.Point(16, 14);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(370, 38);
            this.pnlTimKiem.TabIndex = 0;
            this.pnlTimKiem.Click += new System.EventHandler(this.pnlTimKiem_Click);
            this.pnlTimKiem.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTimKiem_Paint);

            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BackColor = System.Drawing.Color.FromArgb(250, 247, 244);
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiem.ForeColor = System.Drawing.Color.FromArgb(160, 142, 130);
            this.txtTimKiem.Location = new System.Drawing.Point(36, 10);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(320, 18);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.Text = "Tìm kiếm theo tên hoặc SĐT...";
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            this.txtTimKiem.Enter += new System.EventHandler(this.txtTimKiem_Enter);
            this.txtTimKiem.Leave += new System.EventHandler(this.txtTimKiem_Leave);

            // 
            // lblLocViTri
            // 
            this.lblLocViTri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLocViTri.AutoSize = true;
            this.lblLocViTri.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocViTri.ForeColor = System.Drawing.Color.FromArgb(120, 98, 84);
            this.lblLocViTri.Location = new System.Drawing.Point(718, 24);
            this.lblLocViTri.Name = "lblLocViTri";
            this.lblLocViTri.Size = new System.Drawing.Size(80, 17);
            this.lblLocViTri.TabIndex = 1;
            this.lblLocViTri.Text = "Lọc vị trí:";

            // 
            // cboLocViTri
            // 
            this.cboLocViTri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLocViTri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocViTri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboLocViTri.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLocViTri.ForeColor = System.Drawing.Color.FromArgb(74, 44, 29);
            this.cboLocViTri.FormattingEnabled = true;
            this.cboLocViTri.Location = new System.Drawing.Point(796, 19);
            this.cboLocViTri.Name = "cboLocViTri";
            this.cboLocViTri.Size = new System.Drawing.Size(200, 25);
            this.cboLocViTri.TabIndex = 2;
            this.cboLocViTri.SelectedIndexChanged += new System.EventHandler(this.cboLocViTri_SelectedIndexChanged);

            // 
            // pnlKhoangCach
            // 
            this.pnlKhoangCach.BackColor = System.Drawing.Color.Transparent;
            this.pnlKhoangCach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKhoangCach.Location = new System.Drawing.Point(24, 162);
            this.pnlKhoangCach.Name = "pnlKhoangCach";
            this.pnlKhoangCach.Size = new System.Drawing.Size(1012, 14);
            this.pnlKhoangCach.TabIndex = 2;

            // 
            // pnlBang
            // 
            this.pnlBang.BackColor = System.Drawing.Color.White;
            this.pnlBang.Controls.Add(this.dgvNhanVien);
            this.pnlBang.Controls.Add(this.pnlChanBang);
            this.pnlBang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBang.Location = new System.Drawing.Point(24, 176);
            this.pnlBang.Name = "pnlBang";
            this.pnlBang.Padding = new System.Windows.Forms.Padding(1);
            this.pnlBang.Size = new System.Drawing.Size(1012, 456);
            this.pnlBang.TabIndex = 3;
            this.pnlBang.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCard_Paint);

            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.AllowUserToDeleteRows = false;
            this.dgvNhanVien.AllowUserToResizeRows = false;
            this.dgvNhanVien.AutoGenerateColumns = false;
            this.dgvNhanVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhanVien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNhanVien.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvNhanVien.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;

            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(248, 242, 236);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(118, 92, 74);
            headerStyle.Padding = new System.Windows.Forms.Padding(10, 0, 6, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(248, 242, 236);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(118, 92, 74);
            this.dgvNhanVien.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvNhanVien.ColumnHeadersHeight = 44;
            this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvNhanVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaNV,
                this.colHoTen,
                this.colNgaySinh,
                this.colGioiTinh,
                this.colSoDienThoai,
                this.colViTri,
                this.colThaoTac});

            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(74, 58, 48);
            cellStyle.Padding = new System.Windows.Forms.Padding(10, 0, 6, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 244, 232);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(74, 44, 29);
            this.dgvNhanVien.DefaultCellStyle = cellStyle;

            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.EnableHeadersVisualStyles = false;
            this.dgvNhanVien.GridColor = System.Drawing.Color.FromArgb(240, 231, 222);
            this.dgvNhanVien.Location = new System.Drawing.Point(1, 1);
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersVisible = false;
            this.dgvNhanVien.RowTemplate.Height = 48;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.Size = new System.Drawing.Size(1010, 410);
            this.dgvNhanVien.TabIndex = 0;
            this.dgvNhanVien.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellDoubleClick);
            this.dgvNhanVien.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvNhanVien_CellMouseClick);
            this.dgvNhanVien.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellMouseLeave);
            this.dgvNhanVien.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvNhanVien_CellMouseMove);
            this.dgvNhanVien.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvNhanVien_CellPainting);

            // 
            // colMaNV
            // 
            this.colMaNV.DataPropertyName = "MaNhanVien";
            maStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            maStyle.ForeColor = System.Drawing.Color.FromArgb(74, 44, 29);
            this.colMaNV.DefaultCellStyle = maStyle;
            this.colMaNV.FillWeight = 62F;
            this.colMaNV.HeaderText = "MÃ NV";
            this.colMaNV.Name = "colMaNV";
            this.colMaNV.ReadOnly = true;

            // 
            // colHoTen
            // 
            this.colHoTen.DataPropertyName = "HoTen";
            hoTenStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            hoTenStyle.ForeColor = System.Drawing.Color.FromArgb(62, 42, 32);
            this.colHoTen.DefaultCellStyle = hoTenStyle;
            this.colHoTen.FillWeight = 140F;
            this.colHoTen.HeaderText = "HỌ VÀ TÊN";
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;

            // 
            // colNgaySinh
            // 
            this.colNgaySinh.DataPropertyName = "NgaySinh";
            ngaySinhStyle.Format = "dd/MM/yyyy";
            this.colNgaySinh.DefaultCellStyle = ngaySinhStyle;
            this.colNgaySinh.FillWeight = 85F;
            this.colNgaySinh.HeaderText = "NGÀY SINH";
            this.colNgaySinh.Name = "colNgaySinh";
            this.colNgaySinh.ReadOnly = true;

            // 
            // colGioiTinh
            // 
            this.colGioiTinh.DataPropertyName = "GioiTinh";
            gioiTinhStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colGioiTinh.DefaultCellStyle = gioiTinhStyle;
            this.colGioiTinh.FillWeight = 65F;
            this.colGioiTinh.HeaderText = "GIỚI TÍNH";
            this.colGioiTinh.Name = "colGioiTinh";
            this.colGioiTinh.ReadOnly = true;

            // 
            // colSoDienThoai
            // 
            this.colSoDienThoai.DataPropertyName = "SoDienThoai";
            this.colSoDienThoai.FillWeight = 95F;
            this.colSoDienThoai.HeaderText = "SỐ ĐIỆN THOẠI";
            this.colSoDienThoai.Name = "colSoDienThoai";
            this.colSoDienThoai.ReadOnly = true;

            // 
            // colViTri
            // 
            this.colViTri.DataPropertyName = "ViTriCongViec";
            this.colViTri.FillWeight = 115F;
            this.colViTri.HeaderText = "VỊ TRÍ CÔNG VIỆC";
            this.colViTri.Name = "colViTri";
            this.colViTri.ReadOnly = true;

            // 
            // colThaoTac
            // 
            this.colThaoTac.FillWeight = 72F;
            thaoTacHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colThaoTac.HeaderCell.Style = thaoTacHeaderStyle;
            this.colThaoTac.HeaderText = "THAO TÁC";
            this.colThaoTac.Name = "colThaoTac";
            this.colThaoTac.ReadOnly = true;
            this.colThaoTac.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;

            // 
            // pnlChanBang
            // 
            this.pnlChanBang.BackColor = System.Drawing.Color.White;
            this.pnlChanBang.Controls.Add(this.lblThongKe);
            this.pnlChanBang.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChanBang.Location = new System.Drawing.Point(1, 411);
            this.pnlChanBang.Name = "pnlChanBang";
            this.pnlChanBang.Size = new System.Drawing.Size(1010, 44);
            this.pnlChanBang.TabIndex = 1;
            this.pnlChanBang.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChanBang_Paint);

            // 
            // lblThongKe
            // 
            this.lblThongKe.AutoSize = true;
            this.lblThongKe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongKe.ForeColor = System.Drawing.Color.FromArgb(136, 114, 100);
            this.lblThongKe.Location = new System.Drawing.Point(14, 14);
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Size = new System.Drawing.Size(220, 15);
            this.lblThongKe.TabIndex = 0;
            this.lblThongKe.Text = "Hiển thị 0 trên tổng số 0 nhân viên";

            // 
            // frmNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(251, 246, 241);
            this.ClientSize = new System.Drawing.Size(1060, 650);
            // Thứ tự Add bảo đảm Dock hoạt động chính xác: Fill trước, Top sau từ dưới lên trên
            this.Controls.Add(this.pnlBang);
            this.Controls.Add(this.pnlKhoangCach);
            this.Controls.Add(this.pnlBoLoc);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(920, 560);
            this.Name = "frmNhanVien";
            this.Padding = new System.Windows.Forms.Padding(24, 18, 24, 18);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý nhân viên - The Coffee House";
            this.Load += new System.EventHandler(this.frmNhanVien_Load);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBoLoc.ResumeLayout(false);
            this.pnlBoLoc.PerformLayout();
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.pnlBang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.pnlChanBang.ResumeLayout(false);
            this.pnlChanBang.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Button btnThemNhanVien;
        private System.Windows.Forms.Panel pnlBoLoc;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblLocViTri;
        private System.Windows.Forms.ComboBox cboLocViTri;
        private System.Windows.Forms.Panel pnlKhoangCach;
        private System.Windows.Forms.Panel pnlBang;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colViTri;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThaoTac;
        private System.Windows.Forms.Panel pnlChanBang;
        private System.Windows.Forms.Label lblThongKe;
    }
}
