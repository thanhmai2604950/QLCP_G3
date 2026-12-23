namespace QLCP.GUI
{
    partial class frmThucDon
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlTab = new System.Windows.Forms.Panel();
            this.pnlTabBorderBottom = new System.Windows.Forms.Panel();
            this.pnlTabSanPhamIndicator = new System.Windows.Forms.Panel();
            this.pnlTabLoaiIndicator = new System.Windows.Forms.Panel();
            this.btnTabSanPham = new System.Windows.Forms.Button();
            this.btnTabLoaiSanPham = new System.Windows.Forms.Button();
            this.pnlNoiDungTab = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlTab.SuspendLayout();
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
            this.lblTieuDe.Text = "THỰC ĐƠN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // pnlTab (nền #FFF7F0, thanh tab vuông cao 32px)
            // 
            this.pnlTab.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlTab.Controls.Add(this.pnlTabSanPhamIndicator);
            this.pnlTab.Controls.Add(this.pnlTabLoaiIndicator);
            this.pnlTab.Controls.Add(this.btnTabSanPham);
            this.pnlTab.Controls.Add(this.btnTabLoaiSanPham);
            this.pnlTab.Controls.Add(this.pnlTabBorderBottom);
            this.pnlTab.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTab.Location = new System.Drawing.Point(0, 72);
            this.pnlTab.Name = "pnlTab";
            this.pnlTab.Size = new System.Drawing.Size(1080, 48);
            this.pnlTab.TabIndex = 1;

            // 
            // pnlTabBorderBottom (đường kẻ ngang 1px #E0CBB8 dưới thanh tab)
            // 
            this.pnlTabBorderBottom.BackColor = System.Drawing.Color.FromArgb(224, 203, 184);
            this.pnlTabBorderBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTabBorderBottom.Location = new System.Drawing.Point(0, 47);
            this.pnlTabBorderBottom.Name = "pnlTabBorderBottom";
            this.pnlTabBorderBottom.Size = new System.Drawing.Size(1080, 1);
            this.pnlTabBorderBottom.TabIndex = 4;

            // 
            // btnTabSanPham (tab vuông bên trái, 120x32)
            // 
            this.btnTabSanPham.BackColor = System.Drawing.Color.White;
            this.btnTabSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabSanPham.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 203, 184);
            this.btnTabSanPham.FlatAppearance.BorderSize = 1;
            this.btnTabSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabSanPham.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnTabSanPham.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.btnTabSanPham.Location = new System.Drawing.Point(24, 16);
            this.btnTabSanPham.Name = "btnTabSanPham";
            this.btnTabSanPham.Size = new System.Drawing.Size(120, 32);
            this.btnTabSanPham.TabIndex = 0;
            this.btnTabSanPham.Text = "Sản phẩm";
            this.btnTabSanPham.UseVisualStyleBackColor = false;
            this.btnTabSanPham.Click += new System.EventHandler(this.btnTabSanPham_Click);

            // 
            // pnlTabSanPhamIndicator (viền trên 3px cam #E8692F khi tab đang chọn)
            // 
            this.pnlTabSanPhamIndicator.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.pnlTabSanPhamIndicator.Location = new System.Drawing.Point(24, 16);
            this.pnlTabSanPhamIndicator.Name = "pnlTabSanPhamIndicator";
            this.pnlTabSanPhamIndicator.Size = new System.Drawing.Size(120, 3);
            this.pnlTabSanPhamIndicator.TabIndex = 2;

            // 
            // btnTabLoaiSanPham (tab vuông bên phải, 140x32)
            // 
            this.btnTabLoaiSanPham.BackColor = System.Drawing.Color.FromArgb(243, 228, 214);
            this.btnTabLoaiSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabLoaiSanPham.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 203, 184);
            this.btnTabLoaiSanPham.FlatAppearance.BorderSize = 1;
            this.btnTabLoaiSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabLoaiSanPham.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnTabLoaiSanPham.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.btnTabLoaiSanPham.Location = new System.Drawing.Point(144, 16);
            this.btnTabLoaiSanPham.Name = "btnTabLoaiSanPham";
            this.btnTabLoaiSanPham.Size = new System.Drawing.Size(140, 32);
            this.btnTabLoaiSanPham.TabIndex = 1;
            this.btnTabLoaiSanPham.Text = "Loại sản phẩm";
            this.btnTabLoaiSanPham.UseVisualStyleBackColor = false;
            this.btnTabLoaiSanPham.Click += new System.EventHandler(this.btnTabLoaiSanPham_Click);

            // 
            // pnlTabLoaiIndicator (viền trên 3px cam #E8692F khi tab đang chọn)
            // 
            this.pnlTabLoaiIndicator.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.pnlTabLoaiIndicator.Location = new System.Drawing.Point(144, 16);
            this.pnlTabLoaiIndicator.Name = "pnlTabLoaiIndicator";
            this.pnlTabLoaiIndicator.Size = new System.Drawing.Size(140, 3);
            this.pnlTabLoaiIndicator.TabIndex = 3;
            this.pnlTabLoaiIndicator.Visible = false;

            // 
            // pnlNoiDungTab (nền #FFF7F0 chứa form con)
            // 
            this.pnlNoiDungTab.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlNoiDungTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDungTab.Location = new System.Drawing.Point(0, 120);
            this.pnlNoiDungTab.Name = "pnlNoiDungTab";
            this.pnlNoiDungTab.Size = new System.Drawing.Size(1080, 568);
            this.pnlNoiDungTab.TabIndex = 2;

            // 
            // frmThucDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(1080, 688);
            this.Controls.Add(this.pnlNoiDungTab);
            this.Controls.Add(this.pnlTab);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.Name = "frmThucDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thực đơn";
            this.Load += new System.EventHandler(this.frmThucDon_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlTab.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTab;
        private System.Windows.Forms.Panel pnlTabBorderBottom;
        private System.Windows.Forms.Panel pnlTabSanPhamIndicator;
        private System.Windows.Forms.Panel pnlTabLoaiIndicator;
        private System.Windows.Forms.Button btnTabSanPham;
        private System.Windows.Forms.Button btnTabLoaiSanPham;
        private System.Windows.Forms.Panel pnlNoiDungTab;
    }
}