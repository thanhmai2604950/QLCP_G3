namespace QLCP.GUI
{
    partial class frmBan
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
            this.components = new System.ComponentModel.Container();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlThanhCongCu = new System.Windows.Forms.Panel();
            this.tlpThanhCongCu = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChuThich = new System.Windows.Forms.Panel();
            this.pnlChuThichTrong = new System.Windows.Forms.Panel();
            this.lblChuThichTrong = new System.Windows.Forms.Label();
            this.pnlChuThichDangPV = new System.Windows.Forms.Panel();
            this.lblChuThichDangPV = new System.Windows.Forms.Label();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCapNhatTrangThai = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.flpBan = new System.Windows.Forms.FlowLayoutPanel();
            this.tmrLamMoi = new System.Windows.Forms.Timer(this.components);

            this.pnlTieuDe.SuspendLayout();
            this.pnlThanhCongCu.SuspendLayout();
            this.tlpThanhCongCu.SuspendLayout();
            this.pnlChuThich.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlTieuDe (cao 72px, nền #FDEBDD)
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1080, 72);
            this.pnlTieuDe.TabIndex = 0;

            // 
            // lblTieuDe (24px ≈ 18F đậm, cam #E8692F, IN HOA, căn giữa)
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 72);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "DANH MỤC BÀN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlThanhCongCu (padding theo lưới 8px: trái/phải/trên 24px, dưới 12px)
            // 
            this.pnlThanhCongCu.AutoSize = true;
            this.pnlThanhCongCu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlThanhCongCu.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlThanhCongCu.Controls.Add(this.tlpThanhCongCu);
            this.pnlThanhCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThanhCongCu.Location = new System.Drawing.Point(0, 72);
            this.pnlThanhCongCu.MinimumSize = new System.Drawing.Size(0, 80);
            this.pnlThanhCongCu.Name = "pnlThanhCongCu";
            this.pnlThanhCongCu.Padding = new System.Windows.Forms.Padding(24, 24, 24, 12);
            this.pnlThanhCongCu.Size = new System.Drawing.Size(1080, 80);
            this.pnlThanhCongCu.TabIndex = 1;

            // 
            // tlpThanhCongCu (cột trái: Chú thích, cột phải: Cụm nút)
            // 
            this.tlpThanhCongCu.AutoSize = true;
            this.tlpThanhCongCu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpThanhCongCu.BackColor = System.Drawing.Color.Transparent;
            this.tlpThanhCongCu.ColumnCount = 2;
            this.tlpThanhCongCu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpThanhCongCu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThanhCongCu.Controls.Add(this.pnlChuThich, 0, 0);
            this.tlpThanhCongCu.Controls.Add(this.flpNut, 1, 0);
            this.tlpThanhCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpThanhCongCu.Location = new System.Drawing.Point(24, 24);
            this.tlpThanhCongCu.Margin = new System.Windows.Forms.Padding(0);
            this.tlpThanhCongCu.Name = "tlpThanhCongCu";
            this.tlpThanhCongCu.RowCount = 1;
            this.tlpThanhCongCu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpThanhCongCu.Size = new System.Drawing.Size(1032, 44);
            this.tlpThanhCongCu.TabIndex = 0;

            // 
            // pnlChuThich
            // 
            this.pnlChuThich.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.pnlChuThich.AutoSize = true;
            this.pnlChuThich.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlChuThich.BackColor = System.Drawing.Color.Transparent;
            this.pnlChuThich.Controls.Add(this.pnlChuThichTrong);
            this.pnlChuThich.Controls.Add(this.lblChuThichTrong);
            this.pnlChuThich.Controls.Add(this.pnlChuThichDangPV);
            this.pnlChuThich.Controls.Add(this.lblChuThichDangPV);
            this.pnlChuThich.Location = new System.Drawing.Point(0, 4);
            this.pnlChuThich.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlChuThich.MinimumSize = new System.Drawing.Size(220, 36);
            this.pnlChuThich.Name = "pnlChuThich";
            this.pnlChuThich.Size = new System.Drawing.Size(220, 36);
            this.pnlChuThich.TabIndex = 1;

            // 
            // pnlChuThichTrong (nền trắng, viền xanh lá #2E7D32)
            // 
            this.pnlChuThichTrong.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.pnlChuThichTrong.Padding = new System.Windows.Forms.Padding(1);
            this.pnlChuThichTrong.Location = new System.Drawing.Point(0, 9);
            this.pnlChuThichTrong.Name = "pnlChuThichTrong";
            this.pnlChuThichTrong.Size = new System.Drawing.Size(18, 18);
            this.pnlChuThichTrong.TabIndex = 0;
            this.pnlChuThichTrong.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(System.Drawing.Brushes.White, 1, 1, 16, 16);
            };

            // 
            // lblChuThichTrong
            // 
            this.lblChuThichTrong.AutoSize = true;
            this.lblChuThichTrong.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.lblChuThichTrong.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblChuThichTrong.Location = new System.Drawing.Point(26, 9);
            this.lblChuThichTrong.Name = "lblChuThichTrong";
            this.lblChuThichTrong.Size = new System.Drawing.Size(42, 17);
            this.lblChuThichTrong.TabIndex = 1;
            this.lblChuThichTrong.Text = "Trống";

            // 
            // pnlChuThichDangPV (nền #FDEBDD, viền cam #E8692F)
            // 
            this.pnlChuThichDangPV.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.pnlChuThichDangPV.Location = new System.Drawing.Point(88, 9);
            this.pnlChuThichDangPV.Name = "pnlChuThichDangPV";
            this.pnlChuThichDangPV.Size = new System.Drawing.Size(18, 18);
            this.pnlChuThichDangPV.TabIndex = 2;
            this.pnlChuThichDangPV.Paint += (s, e) =>
            {
                using (var br = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(253, 235, 221)))
                {
                    e.Graphics.FillRectangle(br, 1, 1, 16, 16);
                }
            };

            // 
            // lblChuThichDangPV
            // 
            this.lblChuThichDangPV.AutoSize = true;
            this.lblChuThichDangPV.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.lblChuThichDangPV.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblChuThichDangPV.Location = new System.Drawing.Point(114, 9);
            this.lblChuThichDangPV.Name = "lblChuThichDangPV";
            this.lblChuThichDangPV.Size = new System.Drawing.Size(89, 17);
            this.lblChuThichDangPV.TabIndex = 3;
            this.lblChuThichDangPV.Text = "Đang phục vụ";

            // 
            // flpNut (căn phải, khoảng cách giữa các control 12px)
            // 
            this.flpNut.AutoSize = true;
            this.flpNut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpNut.BackColor = System.Drawing.Color.Transparent;
            // Thêm ngược vì FlowDirection = RightToLeft -> hiển thị từ trái sang phải: Cập nhật -> Thêm -> Sửa -> Xóa
            this.flpNut.Controls.Add(this.btnXoa);
            this.flpNut.Controls.Add(this.btnSua);
            this.flpNut.Controls.Add(this.btnThem);
            this.flpNut.Controls.Add(this.btnCapNhatTrangThai);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNut.Location = new System.Drawing.Point(232, 0);
            this.flpNut.Margin = new System.Windows.Forms.Padding(0);
            this.flpNut.Name = "flpNut";
            this.flpNut.Size = new System.Drawing.Size(800, 44);
            this.flpNut.TabIndex = 0;
            this.flpNut.WrapContents = true;

            // 
            // btnCapNhatTrangThai (Nút chính: cao 44px, nền cam #E8692F, chữ trắng 14px đậm)
            // 
            this.btnCapNhatTrangThai.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnCapNhatTrangThai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatTrangThai.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnCapNhatTrangThai.FlatAppearance.BorderSize = 1;
            this.btnCapNhatTrangThai.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnCapNhatTrangThai.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnCapNhatTrangThai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatTrangThai.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCapNhatTrangThai.ForeColor = System.Drawing.Color.White;
            this.btnCapNhatTrangThai.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnCapNhatTrangThai.Name = "btnCapNhatTrangThai";
            this.btnCapNhatTrangThai.Size = new System.Drawing.Size(176, 44);
            this.btnCapNhatTrangThai.TabIndex = 0;
            this.btnCapNhatTrangThai.Text = "Cập nhật trạng thái";
            this.btnCapNhatTrangThai.UseVisualStyleBackColor = false;
            this.btnCapNhatTrangThai.Click += new System.EventHandler(this.btnCapNhatTrangThai_Click);

            // 
            // btnThem (Nút thường: cao 36px, nền trắng, viền 1px cam #E8692F)
            // 
            this.btnThem.BackColor = System.Drawing.Color.White;
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThem.FlatAppearance.BorderSize = 1;
            this.btnThem.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnThem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnThem.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnThem.Margin = new System.Windows.Forms.Padding(12, 4, 0, 4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(116, 36);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "+ Thêm bàn";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // 
            // btnSua (Nút thường: cao 36px, nền trắng, viền 1px cam #E8692F)
            // 
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnSua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnSua.Margin = new System.Windows.Forms.Padding(12, 4, 0, 4);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(144, 36);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa thông tin bàn";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            // 
            // btnXoa (Nút xóa: cao 36px, nền trắng, viền và chữ đỏ #C62828)
            // 
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(255, 224, 224);
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(255, 240, 240);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(12, 4, 0, 4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(110, 36);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xóa bàn";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // 
            // flpBan (padding trái/phải 24px, chứa các thẻ bàn 120x90)
            // 
            this.flpBan.AutoScroll = true;
            this.flpBan.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.flpBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBan.Location = new System.Drawing.Point(0, 152);
            this.flpBan.Name = "flpBan";
            this.flpBan.Padding = new System.Windows.Forms.Padding(24, 12, 16, 24);
            this.flpBan.Size = new System.Drawing.Size(1080, 536);
            this.flpBan.TabIndex = 2;

            // 
            // tmrLamMoi
            // 
            this.tmrLamMoi.Interval = 5000;
            this.tmrLamMoi.Tick += new System.EventHandler(this.tmrLamMoi_Tick);

            // 
            // frmBan (kích thước chuẩn panel phải 1080 x 688, nền #FFF7F0)
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(1080, 688);
            this.Controls.Add(this.flpBan);
            this.Controls.Add(this.pnlThanhCongCu);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.Name = "frmBan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh mục bàn";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBan_FormClosing);
            this.Load += new System.EventHandler(this.frmBan_Load);

            this.pnlTieuDe.ResumeLayout(false);
            this.pnlThanhCongCu.ResumeLayout(false);
            this.pnlThanhCongCu.PerformLayout();
            this.tlpThanhCongCu.ResumeLayout(false);
            this.tlpThanhCongCu.PerformLayout();
            this.pnlChuThich.ResumeLayout(false);
            this.pnlChuThich.PerformLayout();
            this.flpNut.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlThanhCongCu;
        private System.Windows.Forms.TableLayoutPanel tlpThanhCongCu;
        private System.Windows.Forms.Panel pnlChuThich;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private System.Windows.Forms.Button btnCapNhatTrangThai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Panel pnlChuThichTrong;
        private System.Windows.Forms.Label lblChuThichTrong;
        private System.Windows.Forms.Panel pnlChuThichDangPV;
        private System.Windows.Forms.Label lblChuThichDangPV;
        private System.Windows.Forms.FlowLayoutPanel flpBan;
        private System.Windows.Forms.Timer tmrLamMoi;
    }
}