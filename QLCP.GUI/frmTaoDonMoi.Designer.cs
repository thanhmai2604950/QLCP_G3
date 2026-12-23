namespace QLCP.GUI
{
    partial class frmTaoDonMoi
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
            this.grpHinhThuc = new System.Windows.Forms.GroupBox();
            this.rdoTaiCho = new System.Windows.Forms.RadioButton();
            this.rdoMangDi = new System.Windows.Forms.RadioButton();
            this.lblChonBan = new System.Windows.Forms.Label();
            this.cboBan = new System.Windows.Forms.ComboBox();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.grpHinhThuc.SuspendLayout();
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
            this.lblTitle.Text = "TẠO ĐƠN HÀNG MỚI";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // grpHinhThuc (nền trắng, chữ tiêu đề nâu đậm #3B2418)
            // 
            this.grpHinhThuc.BackColor = System.Drawing.Color.White;
            this.grpHinhThuc.Controls.Add(this.rdoTaiCho);
            this.grpHinhThuc.Controls.Add(this.rdoMangDi);
            this.grpHinhThuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpHinhThuc.ForeColor = System.Drawing.Color.FromArgb(59, 36, 24);
            this.grpHinhThuc.Location = new System.Drawing.Point(24, 66);
            this.grpHinhThuc.Name = "grpHinhThuc";
            this.grpHinhThuc.Size = new System.Drawing.Size(372, 74);
            this.grpHinhThuc.TabIndex = 1;
            this.grpHinhThuc.TabStop = false;
            this.grpHinhThuc.Text = "Hình thức phục vụ";

            // 
            // rdoTaiCho
            // 
            this.rdoTaiCho.AutoSize = true;
            this.rdoTaiCho.Checked = true;
            this.rdoTaiCho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.rdoTaiCho.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.rdoTaiCho.Location = new System.Drawing.Point(24, 32);
            this.rdoTaiCho.Name = "rdoTaiCho";
            this.rdoTaiCho.Size = new System.Drawing.Size(134, 23);
            this.rdoTaiCho.TabIndex = 0;
            this.rdoTaiCho.TabStop = true;
            this.rdoTaiCho.Text = "Tại chỗ (Dine-in)";
            this.rdoTaiCho.UseVisualStyleBackColor = true;
            this.rdoTaiCho.CheckedChanged += new System.EventHandler(this.rdoHinhThuc_CheckedChanged);

            // 
            // rdoMangDi
            // 
            this.rdoMangDi.AutoSize = true;
            this.rdoMangDi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.rdoMangDi.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.rdoMangDi.Location = new System.Drawing.Point(190, 32);
            this.rdoMangDi.Name = "rdoMangDi";
            this.rdoMangDi.Size = new System.Drawing.Size(156, 23);
            this.rdoMangDi.TabIndex = 1;
            this.rdoMangDi.Text = "Mang đi (Take-away)";
            this.rdoMangDi.UseVisualStyleBackColor = true;
            this.rdoMangDi.CheckedChanged += new System.EventHandler(this.rdoHinhThuc_CheckedChanged);

            // 
            // lblChonBan (nhãn semibold, màu chữ chính #2B1A12)
            // 
            this.lblChonBan.AutoSize = true;
            this.lblChonBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChonBan.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.lblChonBan.Location = new System.Drawing.Point(24, 160);
            this.lblChonBan.Name = "lblChonBan";
            this.lblChonBan.Size = new System.Drawing.Size(113, 19);
            this.lblChonBan.TabIndex = 2;
            this.lblChonBan.Text = "Chọn bàn trống:";

            // 
            // cboBan (ComboBox phẳng, nền trắng, chữ #2B1A12)
            // 
            this.cboBan.BackColor = System.Drawing.Color.White;
            this.cboBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboBan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cboBan.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.cboBan.FormattingEnabled = true;
            this.cboBan.Location = new System.Drawing.Point(148, 156);
            this.cboBan.Name = "cboBan";
            this.cboBan.Size = new System.Drawing.Size(248, 25);
            this.cboBan.TabIndex = 3;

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
            this.btnXacNhan.Location = new System.Drawing.Point(192, 206);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(96, 32);
            this.btnXacNhan.TabIndex = 4;
            this.btnXacNhan.Text = "Tạo đơn";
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
            this.btnHuy.Location = new System.Drawing.Point(300, 206);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(96, 32);
            this.btnHuy.TabIndex = 5;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // 
            // frmTaoDonMoi
            // 
            this.AcceptButton = this.btnXacNhan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(420, 260);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpHinhThuc);
            this.Controls.Add(this.lblChonBan);
            this.Controls.Add(this.cboBan);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTaoDonMoi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tạo đơn hàng mới";
            this.Load += new System.EventHandler(this.frmTaoDonMoi_Load);

            this.grpHinhThuc.ResumeLayout(false);
            this.grpHinhThuc.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpHinhThuc;
        private System.Windows.Forms.RadioButton rdoTaiCho;
        private System.Windows.Forms.RadioButton rdoMangDi;
        private System.Windows.Forms.Label lblChonBan;
        private System.Windows.Forms.ComboBox cboBan;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuy;
    }
}