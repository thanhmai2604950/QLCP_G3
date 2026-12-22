namespace QLCP.GUI
{
    partial class frmTonKho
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
            this.pnlThanhThe = new System.Windows.Forms.Panel();
            this.btnTheNguyenVatLieu = new System.Windows.Forms.Button();
            this.btnTheNhapKho = new System.Windows.Forms.Button();
            this.btnTheXuatKho = new System.Windows.Forms.Button();
            this.pnlKeDuoi = new System.Windows.Forms.Panel();
            this.pnlNoiDungTonKho = new System.Windows.Forms.Panel();

            this.pnlThanhThe.SuspendLayout();
            this.SuspendLayout();

            // pnlThanhThe (Thanh chứa 3 thẻ ngang ở trên cùng)
            this.pnlThanhThe.BackColor = System.Drawing.Color.White;
            this.pnlThanhThe.Controls.Add(this.btnTheNguyenVatLieu);
            this.pnlThanhThe.Controls.Add(this.btnTheNhapKho);
            this.pnlThanhThe.Controls.Add(this.btnTheXuatKho);
            this.pnlThanhThe.Controls.Add(this.pnlKeDuoi);
            this.pnlThanhThe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThanhThe.Location = new System.Drawing.Point(0, 0);
            this.pnlThanhThe.Name = "pnlThanhThe";
            this.pnlThanhThe.Size = new System.Drawing.Size(1020, 54);
            this.pnlThanhThe.TabIndex = 0;

            // 3 nút thẻ ngang: Nguyên vật liệu | Nhập kho | Xuất kho
            TaoKieuNutThe(this.btnTheNguyenVatLieu, "btnTheNguyenVatLieu", "Nguyên vật liệu", 16, 148, 0);
            this.btnTheNguyenVatLieu.Click += new System.EventHandler(this.btnTheNguyenVatLieu_Click);

            TaoKieuNutThe(this.btnTheNhapKho, "btnTheNhapKho", "Nhập kho", 174, 114, 1);
            this.btnTheNhapKho.Click += new System.EventHandler(this.btnTheNhapKho_Click);

            TaoKieuNutThe(this.btnTheXuatKho, "btnTheXuatKho", "Xuất kho", 298, 114, 2);
            this.btnTheXuatKho.Click += new System.EventHandler(this.btnTheXuatKho_Click);

            // Đường kẻ mảnh phân cách thanh thẻ với nội dung bên dưới
            this.pnlKeDuoi.BackColor = System.Drawing.Color.FromArgb(228, 228, 228);
            this.pnlKeDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlKeDuoi.Location = new System.Drawing.Point(0, 53);
            this.pnlKeDuoi.Name = "pnlKeDuoi";
            this.pnlKeDuoi.Size = new System.Drawing.Size(1020, 1);
            this.pnlKeDuoi.TabIndex = 3;

            // pnlNoiDungTonKho (Khung hiển thị form con tương ứng từng thẻ)
            this.pnlNoiDungTonKho.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);
            this.pnlNoiDungTonKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDungTonKho.Location = new System.Drawing.Point(0, 54);
            this.pnlNoiDungTonKho.Name = "pnlNoiDungTonKho";
            this.pnlNoiDungTonKho.Size = new System.Drawing.Size(1020, 646);
            this.pnlNoiDungTonKho.TabIndex = 1;

            // frmTonKho
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);
            this.ClientSize = new System.Drawing.Size(1020, 700);
            this.Controls.Add(this.pnlNoiDungTonKho);
            this.Controls.Add(this.pnlThanhThe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmTonKho";
            this.Text = "Quản lý tồn kho";
            this.Load += new System.EventHandler(this.frmTonKho_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmTonKho_FormClosed);

            this.pnlThanhThe.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void TaoKieuNutThe(System.Windows.Forms.Button btn, string name, string text, int x, int width, int tabIndex)
        {
            btn.BackColor = System.Drawing.Color.White;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(245, 240, 236);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            btn.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            btn.Location = new System.Drawing.Point(x, 10);
            btn.Name = name;
            btn.Size = new System.Drawing.Size(width, 34);
            btn.TabIndex = tabIndex;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        #endregion

        private System.Windows.Forms.Panel pnlThanhThe;
        private System.Windows.Forms.Button btnTheNguyenVatLieu;
        private System.Windows.Forms.Button btnTheNhapKho;
        private System.Windows.Forms.Button btnTheXuatKho;
        private System.Windows.Forms.Panel pnlKeDuoi;
        private System.Windows.Forms.Panel pnlNoiDungTonKho;
    }
}