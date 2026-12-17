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
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCapNhatTrangThai = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.pnlChuThichTrong = new System.Windows.Forms.Panel();
            this.lblChuThichTrong = new System.Windows.Forms.Label();
            this.pnlChuThichDangPV = new System.Windows.Forms.Panel();
            this.lblChuThichDangPV = new System.Windows.Forms.Label();
            this.flpBan = new System.Windows.Forms.FlowLayoutPanel();
            this.tmrLamMoi = new System.Windows.Forms.Timer(this.components);
            this.pnlTieuDe.SuspendLayout();
            this.pnlThanhCongCu.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(253, 235, 223);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1334, 66);
            this.pnlTieuDe.TabIndex = 0;
            //
            // lblTieuDe
            //
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 98, 44);
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1334, 66);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "DANH MỤC BÀN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlThanhCongCu
            //
            this.pnlThanhCongCu.BackColor = System.Drawing.Color.FromArgb(255, 246, 240);
            this.pnlThanhCongCu.Controls.Add(this.flpNut);
            this.pnlThanhCongCu.Controls.Add(this.pnlChuThichTrong);
            this.pnlThanhCongCu.Controls.Add(this.lblChuThichTrong);
            this.pnlThanhCongCu.Controls.Add(this.pnlChuThichDangPV);
            this.pnlThanhCongCu.Controls.Add(this.lblChuThichDangPV);
            this.pnlThanhCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThanhCongCu.Location = new System.Drawing.Point(0, 66);
            this.pnlThanhCongCu.Name = "pnlThanhCongCu";
            this.pnlThanhCongCu.Size = new System.Drawing.Size(1334, 80);
            this.pnlThanhCongCu.TabIndex = 1;
            //
            // flpNut  (nút ẩn do phân quyền sẽ tự co lại, không để khoảng trống)
            //
            this.flpNut.AutoSize = true;
            this.flpNut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpNut.Controls.Add(this.btnCapNhatTrangThai);
            this.flpNut.Controls.Add(this.btnThem);
            this.flpNut.Controls.Add(this.btnSua);
            this.flpNut.Controls.Add(this.btnXoa);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flpNut.Location = new System.Drawing.Point(540, 0);
            this.flpNut.Name = "flpNut";
            this.flpNut.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.flpNut.Size = new System.Drawing.Size(794, 80);
            this.flpNut.TabIndex = 0;
            this.flpNut.WrapContents = false;
            //
            // btnCapNhatTrangThai
            //
            this.btnCapNhatTrangThai.BackColor = System.Drawing.Color.FromArgb(232, 98, 44);
            this.btnCapNhatTrangThai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatTrangThai.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 98, 44);
            this.btnCapNhatTrangThai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCapNhatTrangThai.ForeColor = System.Drawing.Color.White;
            this.btnCapNhatTrangThai.Location = new System.Drawing.Point(0, 20);
            this.btnCapNhatTrangThai.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btnCapNhatTrangThai.Name = "btnCapNhatTrangThai";
            this.btnCapNhatTrangThai.Size = new System.Drawing.Size(215, 40);
            this.btnCapNhatTrangThai.TabIndex = 0;
            this.btnCapNhatTrangThai.Text = "Cập nhật trạng thái";
            this.btnCapNhatTrangThai.UseVisualStyleBackColor = false;
            this.btnCapNhatTrangThai.Click += new System.EventHandler(this.btnCapNhatTrangThai_Click);
            //
            // btnThem
            //
            this.btnThem.BackColor = System.Drawing.Color.White;
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 98, 44);
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.FromArgb(232, 98, 44);
            this.btnThem.Location = new System.Drawing.Point(230, 20);
            this.btnThem.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(150, 40);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "+  Thêm bàn";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnSua
            //
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 98, 44);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(232, 98, 44);
            this.btnSua.Location = new System.Drawing.Point(395, 20);
            this.btnSua.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(205, 40);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa thông tin bàn";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.btnXoa.Location = new System.Drawing.Point(615, 20);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(0, 0, 25, 0);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(154, 40);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xóa bàn";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // pnlChuThichTrong
            //
            this.pnlChuThichTrong.BackColor = System.Drawing.Color.White;
            this.pnlChuThichTrong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChuThichTrong.Location = new System.Drawing.Point(25, 32);
            this.pnlChuThichTrong.Name = "pnlChuThichTrong";
            this.pnlChuThichTrong.Size = new System.Drawing.Size(18, 18);
            this.pnlChuThichTrong.TabIndex = 1;
            //
            // lblChuThichTrong
            //
            this.lblChuThichTrong.AutoSize = true;
            this.lblChuThichTrong.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChuThichTrong.Location = new System.Drawing.Point(50, 29);
            this.lblChuThichTrong.Name = "lblChuThichTrong";
            this.lblChuThichTrong.Size = new System.Drawing.Size(40, 19);
            this.lblChuThichTrong.TabIndex = 2;
            this.lblChuThichTrong.Text = "Trống";
            //
            // pnlChuThichDangPV
            //
            this.pnlChuThichDangPV.BackColor = System.Drawing.Color.FromArgb(253, 233, 220);
            this.pnlChuThichDangPV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChuThichDangPV.Location = new System.Drawing.Point(115, 32);
            this.pnlChuThichDangPV.Name = "pnlChuThichDangPV";
            this.pnlChuThichDangPV.Size = new System.Drawing.Size(18, 18);
            this.pnlChuThichDangPV.TabIndex = 3;
            //
            // lblChuThichDangPV
            //
            this.lblChuThichDangPV.AutoSize = true;
            this.lblChuThichDangPV.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblChuThichDangPV.Location = new System.Drawing.Point(140, 29);
            this.lblChuThichDangPV.Name = "lblChuThichDangPV";
            this.lblChuThichDangPV.Size = new System.Drawing.Size(87, 19);
            this.lblChuThichDangPV.TabIndex = 4;
            this.lblChuThichDangPV.Text = "Đang phục vụ";
            //
            // flpBan  (nơi sinh các thẻ bàn bằng code)
            //
            this.flpBan.AutoScroll = true;
            this.flpBan.BackColor = System.Drawing.Color.FromArgb(255, 246, 240);
            this.flpBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBan.Location = new System.Drawing.Point(0, 146);
            this.flpBan.Name = "flpBan";
            this.flpBan.Padding = new System.Windows.Forms.Padding(25, 10, 10, 10);
            this.flpBan.Size = new System.Drawing.Size(1334, 404);
            this.flpBan.TabIndex = 2;
            //
            // tmrLamMoi  (tải lại sơ đồ bàn mỗi 5 giây để đồng bộ giữa các máy)
            //
            this.tmrLamMoi.Interval = 5000;
            this.tmrLamMoi.Tick += new System.EventHandler(this.tmrLamMoi_Tick);
            //
            // frmBan
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 246, 240);
            this.ClientSize = new System.Drawing.Size(1334, 550);
            this.Controls.Add(this.flpBan);
            this.Controls.Add(this.pnlThanhCongCu);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmBan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh mục bàn";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBan_FormClosing);
            this.Load += new System.EventHandler(this.frmBan_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlThanhCongCu.ResumeLayout(false);
            this.pnlThanhCongCu.PerformLayout();
            this.flpNut.ResumeLayout(false);
            this.flpNut.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlThanhCongCu;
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