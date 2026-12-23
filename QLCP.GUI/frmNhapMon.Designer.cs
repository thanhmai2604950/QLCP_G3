namespace QLCP.GUI
{
    partial class frmNhapMon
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTenMon = new System.Windows.Forms.Label();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblYeuCau = new System.Windows.Forms.Label();
            this.txtYeuCau = new System.Windows.Forms.TextBox();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.SuspendLayout();

            // 
            // lblTitle (dải tiêu đề nền #FDEBDD, chữ cam #E8692F đậm IN HOA)
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "THÊM MÓN VÀO ĐƠN";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblTenMon (hiển thị tên đồ uống chỉ đọc, nền trắng, chữ nâu đậm #3B2418)
            // 
            this.lblTenMon.BackColor = System.Drawing.Color.White;
            this.lblTenMon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTenMon.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTenMon.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            this.lblTenMon.Location = new System.Drawing.Point(24, 66);
            this.lblTenMon.Name = "lblTenMon";
            this.lblTenMon.Size = new System.Drawing.Size(372, 30);
            this.lblTenMon.TabIndex = 1;
            this.lblTenMon.Text = "Tên đồ uống";
            this.lblTenMon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // lblSoLuong (nhãn semibold, màu chữ chính #2B1A12)
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoLuong.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblSoLuong.Location = new System.Drawing.Point(24, 114);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(70, 19);
            this.lblSoLuong.TabIndex = 2;
            this.lblSoLuong.Text = "Số lượng:";

            // 
            // nudSoLuong (nền trắng, viền phẳng #BFA896)
            // 
            this.nudSoLuong.BackColor = System.Drawing.Color.White;
            this.nudSoLuong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudSoLuong.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.nudSoLuong.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.nudSoLuong.Location = new System.Drawing.Point(124, 111);
            this.nudSoLuong.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(110, 26);
            this.nudSoLuong.TabIndex = 3;
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // 
            // lblYeuCau (nhãn semibold, màu chữ chính #2B1A12)
            // 
            this.lblYeuCau.AutoSize = true;
            this.lblYeuCau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblYeuCau.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblYeuCau.Location = new System.Drawing.Point(24, 154);
            this.lblYeuCau.Name = "lblYeuCau";
            this.lblYeuCau.Size = new System.Drawing.Size(64, 19);
            this.lblYeuCau.TabIndex = 4;
            this.lblYeuCau.Text = "Yêu cầu:";

            // 
            // txtYeuCau (nền trắng, viền phẳng FixedSingle)
            // 
            this.txtYeuCau.BackColor = System.Drawing.Color.White;
            this.txtYeuCau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYeuCau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.txtYeuCau.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtYeuCau.Location = new System.Drawing.Point(124, 151);
            this.txtYeuCau.MaxLength = 200;
            this.txtYeuCau.Name = "txtYeuCau";
            this.txtYeuCau.Size = new System.Drawing.Size(272, 25);
            this.txtYeuCau.TabIndex = 5;

            // 
            // btnXacNhan (nút hộp thoại chính 96x32, nền cam #E8692F, hover #D2581F, pressed #B84A18)
            // 
            this.btnXacNhan.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnXacNhan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXacNhan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnXacNhan.FlatAppearance.BorderSize = 1;
            this.btnXacNhan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnXacNhan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.Location = new System.Drawing.Point(192, 198);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(96, 32);
            this.btnXacNhan.TabIndex = 6;
            this.btnXacNhan.Text = "Xác nhận";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);

            // 
            // btnHuy (nút hộp thoại viền 96x32, nền trắng, viền và chữ cam #E8692F)
            // 
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnHuy.FlatAppearance.BorderSize = 1;
            this.btnHuy.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnHuy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnHuy.Location = new System.Drawing.Point(300, 198);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 32);
            this.btnHuy.TabIndex = 7;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // 
            // frmNhapMon
            // 
            this.AcceptButton = this.btnXacNhan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(420, 248);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTenMon);
            this.Controls.Add(this.lblSoLuong);
            this.Controls.Add(this.nudSoLuong);
            this.Controls.Add(this.lblYeuCau);
            this.Controls.Add(this.txtYeuCau);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmNhapMon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông tin món";
            this.Load += new System.EventHandler(this.frmNhapMon_Load);

            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTenMon;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Label lblYeuCau;
        private System.Windows.Forms.TextBox txtYeuCau;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuy;
    }
}