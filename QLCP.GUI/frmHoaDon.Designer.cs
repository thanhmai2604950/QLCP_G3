namespace QLCP.GUI
{
    partial class frmHoaDon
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
            System.Windows.Forms.DataGridViewCellStyle style1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle style2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle style3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.lblTuKhoa = new System.Windows.Forms.Label();
            this.txtTuKhoa = new System.Windows.Forms.TextBox();
            this.chkNgay = new System.Windows.Forms.CheckBox();
            this.dtpTu = new System.Windows.Forms.DateTimePicker();
            this.dtpDen = new System.Windows.Forms.DateTimePicker();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.rpv = new Microsoft.Reporting.WinForms.ReportViewer();
            this.pnlHeader.SuspendLayout();
            this.pnlTimKiem.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 72);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.lblTieuDe.Text = "TRA CỨU HÓA ĐƠN";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 72);
            this.lblTieuDe.TabIndex = 0;
            // 
            // pnlTimKiem
            // 
            this.pnlTimKiem.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(0, 72);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(1080, 64);
            this.pnlTimKiem.TabIndex = 1;
            this.pnlTimKiem.Controls.Add(this.lblTuKhoa);
            this.pnlTimKiem.Controls.Add(this.txtTuKhoa);
            this.pnlTimKiem.Controls.Add(this.chkNgay);
            this.pnlTimKiem.Controls.Add(this.dtpTu);
            this.pnlTimKiem.Controls.Add(this.dtpDen);
            this.pnlTimKiem.Controls.Add(this.btnTim);
            this.pnlTimKiem.Controls.Add(this.btnIn);
            // 
            // lblTuKhoa
            // 
            this.lblTuKhoa.AutoSize = true;
            this.lblTuKhoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTuKhoa.ForeColor = System.Drawing.Color.FromArgb(139, 46, 31);
            this.lblTuKhoa.Text = "Mã đơn";
            this.lblTuKhoa.Location = new System.Drawing.Point(24, 23);
            this.lblTuKhoa.Name = "lblTuKhoa";
            this.lblTuKhoa.Size = new System.Drawing.Size(61, 19);
            this.lblTuKhoa.TabIndex = 0;
            this.lblTuKhoa.Click += new System.EventHandler(this.lblTuKhoa_Click);
            // 
            // txtTuKhoa
            // 
            this.txtTuKhoa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTuKhoa.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtTuKhoa.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.txtTuKhoa.Location = new System.Drawing.Point(94, 20);
            this.txtTuKhoa.Name = "txtTuKhoa";
            this.txtTuKhoa.Size = new System.Drawing.Size(260, 25);
            this.txtTuKhoa.TabIndex = 1;
            // 
            // chkNgay
            // 
            this.chkNgay.AutoSize = true;
            this.chkNgay.Checked = true;
            this.chkNgay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.chkNgay.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.chkNgay.Text = "Lọc theo ngày";
            this.chkNgay.UseVisualStyleBackColor = true;
            this.chkNgay.Location = new System.Drawing.Point(390, 22);
            this.chkNgay.Name = "chkNgay";
            this.chkNgay.Size = new System.Drawing.Size(113, 21);
            this.chkNgay.TabIndex = 2;
            // 
            // dtpTu
            // 
            this.dtpTu.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpTu.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTu.Location = new System.Drawing.Point(520, 20);
            this.dtpTu.Name = "dtpTu";
            this.dtpTu.Size = new System.Drawing.Size(124, 25);
            this.dtpTu.TabIndex = 3;
            // 
            // dtpDen
            // 
            this.dtpDen.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpDen.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDen.Location = new System.Drawing.Point(656, 20);
            this.dtpDen.Name = "dtpDen";
            this.dtpDen.Size = new System.Drawing.Size(124, 25);
            this.dtpDen.TabIndex = 4;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.White;
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnTim.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            this.btnTim.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 235, 221);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnTim.Text = "Tra cứu";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Location = new System.Drawing.Point(804, 14);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(110, 36);
            this.btnTim.TabIndex = 5;
            // 
            // btnIn
            // 
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 105, 47);
            this.btnIn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(184, 74, 24);
            this.btnIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(210, 88, 31);
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Text = "In hóa đơn";
            this.btnIn.Visible = false;
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Location = new System.Drawing.Point(926, 14);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(130, 36);
            this.btnIn.TabIndex = 6;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Padding = new System.Windows.Forms.Padding(24, 0, 24, 24);
            this.pnlMain.Location = new System.Drawing.Point(0, 136);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1080, 552);
            this.pnlMain.TabIndex = 2;
            this.pnlMain.Controls.Add(this.splitMain);
            // 
            // splitMain
            // 
            this.splitMain.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(24, 0);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.dgvHoaDon);
            this.splitMain.Panel2.BackColor = System.Drawing.Color.White;
            this.splitMain.Panel2.Controls.Add(this.rpv);
            this.splitMain.Size = new System.Drawing.Size(1032, 528);
            this.splitMain.SplitterDistance = 580;
            this.splitMain.TabIndex = 0;
            style1.BackColor = System.Drawing.Color.FromArgb(255, 243, 232);
            style2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            style2.BackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            style2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            style2.ForeColor = System.Drawing.Color.White;
            style2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            style2.SelectionBackColor = System.Drawing.Color.FromArgb(107, 62, 38);
            style2.SelectionForeColor = System.Drawing.Color.White;
            style3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            style3.BackColor = System.Drawing.Color.White;
            style3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            style3.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            style3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            style3.SelectionBackColor = System.Drawing.Color.FromArgb(249, 201, 165);
            style3.SelectionForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            // 
            // dgvHoaDon
            // 
            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.AllowUserToDeleteRows = false;
            this.dgvHoaDon.AllowUserToResizeRows = false;
            this.dgvHoaDon.AlternatingRowsDefaultCellStyle = style1;
            this.dgvHoaDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoaDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvHoaDon.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHoaDon.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvHoaDon.ColumnHeadersDefaultCellStyle = style2;
            this.dgvHoaDon.ColumnHeadersHeight = 34;
            this.dgvHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHoaDon.DefaultCellStyle = style3;
            this.dgvHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHoaDon.EnableHeadersVisualStyles = false;
            this.dgvHoaDon.GridColor = System.Drawing.Color.FromArgb(232, 216, 200);
            this.dgvHoaDon.MultiSelect = false;
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.RowHeadersVisible = false;
            this.dgvHoaDon.RowTemplate.Height = 28;
            this.dgvHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.Location = new System.Drawing.Point(0, 0);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.Size = new System.Drawing.Size(580, 528);
            this.dgvHoaDon.RowHeadersWidth = 51;
            this.dgvHoaDon.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvHoaDon.TabIndex = 0;
            // 
            // rpv
            // 
            this.rpv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rpv.Location = new System.Drawing.Point(0, 0);
            this.rpv.Name = "rpv";
            this.rpv.ShowToolBar = true;
            this.rpv.Size = new System.Drawing.Size(448, 528);
            this.rpv.TabIndex = 0;
            // 
            // frmHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 247, 240);
            this.ClientSize = new System.Drawing.Size(1080, 688);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTimKiem);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(43, 26, 18);
            this.Name = "frmHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tra cứu và in hóa đơn";
            this.pnlHeader.ResumeLayout(false);
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTuKhoa;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.CheckBox chkNgay;
        private System.Windows.Forms.DateTimePicker dtpTu;
        private System.Windows.Forms.DateTimePicker dtpDen;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.SplitContainer splitMain;
        private Microsoft.Reporting.WinForms.ReportViewer rpv;
    }
}