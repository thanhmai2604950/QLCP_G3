namespace QLCP.GUI
{
    partial class frmDangNhap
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
            this.lblThuongHieu = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.pnlTenDangNhap = new System.Windows.Forms.Panel();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.pnlMatKhau = new System.Windows.Forms.Panel();
            this.btnHienMatKhau = new System.Windows.Forms.Button();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlTenDangNhap.SuspendLayout();
            this.pnlMatKhau.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader (Banner cam THE COFFEE HOUSE)
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(102)))), ((int)(((byte)(42)))));
            this.pnlHeader.Controls.Add(this.lblThuongHieu);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(540, 108);
            this.pnlHeader.TabIndex = 3;
            // 
            // lblThuongHieu
            // 
            this.lblThuongHieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThuongHieu.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblThuongHieu.ForeColor = System.Drawing.Color.White;
            this.lblThuongHieu.Location = new System.Drawing.Point(0, 0);
            this.lblThuongHieu.Name = "lblThuongHieu";
            this.lblThuongHieu.Size = new System.Drawing.Size(540, 108);
            this.lblThuongHieu.TabIndex = 0;
            this.lblThuongHieu.Text = "THE COFFEE HOUSE";
            this.lblThuongHieu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(38)))), ((int)(((byte)(34)))));
            this.lblTenDangNhap.Location = new System.Drawing.Point(44, 158);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(140, 34);
            this.lblTenDangNhap.TabIndex = 4;
            this.lblTenDangNhap.Text = "Tên đăng nhập";
            this.lblTenDangNhap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlTenDangNhap (Khung viền mảnh bao quanh ô nhập)
            // 
            this.pnlTenDangNhap.BackColor = System.Drawing.Color.White;
            this.pnlTenDangNhap.Controls.Add(this.txtTenDangNhap);
            this.pnlTenDangNhap.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlTenDangNhap.Location = new System.Drawing.Point(196, 156);
            this.pnlTenDangNhap.Name = "pnlTenDangNhap";
            this.pnlTenDangNhap.Size = new System.Drawing.Size(270, 38);
            this.pnlTenDangNhap.TabIndex = 0;
            this.pnlTenDangNhap.Click += new System.EventHandler(this.pnlTenDangNhap_Click);
            this.pnlTenDangNhap.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInput_Paint);
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(38)))), ((int)(((byte)(34)))));
            this.txtTenDangNhap.Location = new System.Drawing.Point(10, 9);
            this.txtTenDangNhap.MaxLength = 50;
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(250, 20);
            this.txtTenDangNhap.TabIndex = 0;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(38)))), ((int)(((byte)(34)))));
            this.lblMatKhau.Location = new System.Drawing.Point(44, 214);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(140, 34);
            this.lblMatKhau.TabIndex = 5;
            this.lblMatKhau.Text = "Mật khẩu";
            this.lblMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlMatKhau (Khung viền mảnh bao quanh ô mật khẩu + nút con mắt)
            // 
            this.pnlMatKhau.BackColor = System.Drawing.Color.White;
            this.pnlMatKhau.Controls.Add(this.btnHienMatKhau);
            this.pnlMatKhau.Controls.Add(this.txtMatKhau);
            this.pnlMatKhau.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlMatKhau.Location = new System.Drawing.Point(196, 212);
            this.pnlMatKhau.Name = "pnlMatKhau";
            this.pnlMatKhau.Size = new System.Drawing.Size(270, 38);
            this.pnlMatKhau.TabIndex = 1;
            this.pnlMatKhau.Click += new System.EventHandler(this.pnlMatKhau_Click);
            this.pnlMatKhau.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlInput_Paint);
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(38)))), ((int)(((byte)(34)))));
            this.txtMatKhau.Location = new System.Drawing.Point(10, 9);
            this.txtMatKhau.MaxLength = 100;
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(214, 20);
            this.txtMatKhau.TabIndex = 0;
            this.txtMatKhau.UseSystemPasswordChar = true;
            // 
            // btnHienMatKhau (Icon con mắt nằm bên trong góc phải ô mật khẩu)
            // 
            this.btnHienMatKhau.BackColor = System.Drawing.Color.White;
            this.btnHienMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHienMatKhau.FlatAppearance.BorderSize = 0;
            this.btnHienMatKhau.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnHienMatKhau.FlatAppearance.MouseOverBackColor = System.Drawing.Color.White;
            this.btnHienMatKhau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHienMatKhau.Location = new System.Drawing.Point(229, 3);
            this.btnHienMatKhau.Name = "btnHienMatKhau";
            this.btnHienMatKhau.Size = new System.Drawing.Size(36, 32);
            this.btnHienMatKhau.TabIndex = 1;
            this.btnHienMatKhau.TabStop = false;
            this.btnHienMatKhau.UseVisualStyleBackColor = false;
            this.btnHienMatKhau.Click += new System.EventHandler(this.btnHienMatKhau_Click);
            this.btnHienMatKhau.Paint += new System.Windows.Forms.PaintEventHandler(this.btnHienMatKhau_Paint);
            // 
            // btnDangNhap (Nút cam kèm icon mũi tên)
            // 
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(102)))), ((int)(((byte)(42)))));
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            this.btnDangNhap.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(75)))), ((int)(((byte)(24)))));
            this.btnDangNhap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(86)))), ((int)(((byte)(30)))));
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Location = new System.Drawing.Point(190, 288);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.btnDangNhap.Size = new System.Drawing.Size(160, 46);
            this.btnDangNhap.TabIndex = 2;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            this.btnDangNhap.Paint += new System.Windows.Forms.PaintEventHandler(this.btnDangNhap_Paint);
            // 
            // frmDangNhap
            // 
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(540, 394);
            this.Controls.Add(this.btnDangNhap);
            this.Controls.Add(this.pnlMatKhau);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.pnlTenDangNhap);
            this.Controls.Add(this.lblTenDangNhap);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Coffee Management System";
            this.Load += new System.EventHandler(this.frmDangNhap_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlTenDangNhap.ResumeLayout(false);
            this.pnlTenDangNhap.PerformLayout();
            this.pnlMatKhau.ResumeLayout(false);
            this.pnlMatKhau.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblThuongHieu;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.Panel pnlTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.Panel pnlMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Button btnHienMatKhau;
        private System.Windows.Forms.Button btnDangNhap;
    }
}

