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
            this.pnlTab = new System.Windows.Forms.Panel();
            this.btnTabLoaiSanPham = new System.Windows.Forms.Button();
            this.btnTabSanPham = new System.Windows.Forms.Button();
            this.pnlNoiDungTab = new System.Windows.Forms.Panel();
            this.pnlTab.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTab
            // 
            this.pnlTab.BackColor = System.Drawing.Color.White;
            this.pnlTab.Controls.Add(this.btnTabLoaiSanPham);
            this.pnlTab.Controls.Add(this.btnTabSanPham);
            this.pnlTab.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTab.Location = new System.Drawing.Point(0, 0);
            this.pnlTab.Name = "pnlTab";
            this.pnlTab.Size = new System.Drawing.Size(1020, 56);
            this.pnlTab.TabIndex = 0;
            // 
            // btnTabLoaiSanPham
            // 
            this.btnTabLoaiSanPham.BackColor = System.Drawing.Color.White;
            this.btnTabLoaiSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabLoaiSanPham.FlatAppearance.BorderSize = 0;
            this.btnTabLoaiSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabLoaiSanPham.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabLoaiSanPham.ForeColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnTabLoaiSanPham.Location = new System.Drawing.Point(12, 8);
            this.btnTabLoaiSanPham.Name = "btnTabLoaiSanPham";
            this.btnTabLoaiSanPham.Size = new System.Drawing.Size(170, 40);
            this.btnTabLoaiSanPham.TabIndex = 0;
            this.btnTabLoaiSanPham.Text = "Loại sản phẩm";
            this.btnTabLoaiSanPham.UseVisualStyleBackColor = false;
            this.btnTabLoaiSanPham.Click += new System.EventHandler(this.btnTabLoaiSanPham_Click);
            // 
            // btnTabSanPham
            // 
            this.btnTabSanPham.BackColor = System.Drawing.Color.White;
            this.btnTabSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTabSanPham.FlatAppearance.BorderSize = 0;
            this.btnTabSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTabSanPham.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTabSanPham.ForeColor = System.Drawing.Color.FromArgb(74, 49, 33);
            this.btnTabSanPham.Location = new System.Drawing.Point(186, 8);
            this.btnTabSanPham.Name = "btnTabSanPham";
            this.btnTabSanPham.Size = new System.Drawing.Size(170, 40);
            this.btnTabSanPham.TabIndex = 1;
            this.btnTabSanPham.Text = "Sản phẩm";
            this.btnTabSanPham.UseVisualStyleBackColor = false;
            this.btnTabSanPham.Click += new System.EventHandler(this.btnTabSanPham_Click);
            // 
            // pnlNoiDungTab
            // 
            this.pnlNoiDungTab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDungTab.Location = new System.Drawing.Point(0, 56);
            this.pnlNoiDungTab.Name = "pnlNoiDungTab";
            this.pnlNoiDungTab.Size = new System.Drawing.Size(1020, 644);
            this.pnlNoiDungTab.TabIndex = 1;
            // 
            // frmThucDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);
            this.ClientSize = new System.Drawing.Size(1020, 700);
            this.Controls.Add(this.pnlNoiDungTab);
            this.Controls.Add(this.pnlTab);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmThucDon";
            this.Text = "Thực đơn";
            this.Load += new System.EventHandler(this.frmThucDon_Load);
            this.pnlTab.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTab;
        private System.Windows.Forms.Button btnTabLoaiSanPham;
        private System.Windows.Forms.Button btnTabSanPham;
        private System.Windows.Forms.Panel pnlNoiDungTab;
    }
}