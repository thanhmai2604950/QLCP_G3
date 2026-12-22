using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmDangNhap : Form
    {
        private BLLDangNhap bLLDangNhap = new BLLDangNhap();
        private bool dangHienMatKhau = false;

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // Căn giữa dọc các ô TextBox và nút con mắt để hiển thị cân đối ở cả màn hình 100% và 125% DPI
            txtTenDangNhap.Left = 10;
            txtTenDangNhap.Top = (pnlTenDangNhap.ClientSize.Height - txtTenDangNhap.Height) / 2;
            txtTenDangNhap.Width = pnlTenDangNhap.ClientSize.Width - 20;

            btnHienMatKhau.Left = pnlMatKhau.ClientSize.Width - btnHienMatKhau.Width - 4;
            btnHienMatKhau.Top = (pnlMatKhau.ClientSize.Height - btnHienMatKhau.Height) / 2;

            txtMatKhau.Left = 10;
            txtMatKhau.Top = (pnlMatKhau.ClientSize.Height - txtMatKhau.Height) / 2;
            txtMatKhau.Width = btnHienMatKhau.Left - 14;

            txtTenDangNhap.Focus();
        }

        // Vẽ viền mảnh màu xám nâu đồng bộ cho 2 ô nhập
        private void pnlInput_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            if (pnl == null) return;

            using (Pen pen = new Pen(Color.FromArgb(175, 160, 148), 1F))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }

        private void pnlTenDangNhap_Click(object sender, EventArgs e)
        {
            txtTenDangNhap.Focus();
        }

        private void pnlMatKhau_Click(object sender, EventArgs e)
        {
            txtMatKhau.Focus();
        }

        // Vẽ icon con mắt sắc nét (tự gạch chéo khi đang hiện mật khẩu)
        private void btnHienMatKhau_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float cx = btnHienMatKhau.Width / 2F;
            float cy = btnHienMatKhau.Height / 2F;
            Color mauIcon = Color.FromArgb(110, 96, 86);

            using (Pen pen = new Pen(mauIcon, 1.5F))
            using (SolidBrush brush = new SolidBrush(mauIcon))
            using (GraphicsPath path = new GraphicsPath())
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                float w = 9.5F;
                float h = 6.5F;
                path.AddBezier(cx - w, cy, cx - 4.5F, cy - h, cx + 4.5F, cy - h, cx + w, cy);
                path.AddBezier(cx + w, cy, cx + 4.5F, cy + h, cx - 4.5F, cy + h, cx - w, cy);
                g.DrawPath(pen, path);

                // Con ngươi mắt
                g.DrawEllipse(pen, cx - 2.6F, cy - 2.6F, 5.2F, 5.2F);
                g.FillEllipse(brush, cx - 1.1F, cy - 1.1F, 2.2F, 2.2F);

                // Nếu đang hiện mật khẩu -> vẽ thêm nét gạch chéo biểu thị "bấm để ẩn"
                if (dangHienMatKhau)
                {
                    g.DrawLine(pen, cx - 7.5F, cy + 5.5F, cx + 7.5F, cy - 5.5F);
                }
            }
        }

        // Bật / tắt hiển thị mật khẩu
        private void btnHienMatKhau_Click(object sender, EventArgs e)
        {
            dangHienMatKhau = !dangHienMatKhau;
            txtMatKhau.UseSystemPasswordChar = !dangHienMatKhau;
            btnHienMatKhau.Invalidate();
            txtMatKhau.Focus();
            txtMatKhau.SelectionStart = txtMatKhau.Text.Length;
        }

        // Vẽ icon mũi tên đăng nhập màu trắng nằm ngay bên trái chữ "Đăng nhập"
        private void btnDangNhap_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int textWidth = TextRenderer.MeasureText(btnDangNhap.Text, btnDangNhap.Font).Width;
            int textX = btnDangNhap.Padding.Left + (btnDangNhap.Width - btnDangNhap.Padding.Left - textWidth) / 2;
            int iconX = textX - 22;
            if (iconX < 10) iconX = 10;
            int iconY = (btnDangNhap.Height - 16) / 2;

            using (Pen pen = new Pen(Color.White, 1.8F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                // Khung cửa bên phải
                g.DrawLines(pen, new Point[]
                {
                    new Point(iconX + 7, iconY + 1),
                    new Point(iconX + 14, iconY + 1),
                    new Point(iconX + 14, iconY + 15),
                    new Point(iconX + 7, iconY + 15)
                });

                // Mũi tên hướng vào khung cửa
                g.DrawLine(pen, iconX, iconY + 8, iconX + 9, iconY + 8);
                g.DrawLines(pen, new Point[]
                {
                    new Point(iconX + 5, iconY + 4),
                    new Point(iconX + 9, iconY + 8),
                    new Point(iconX + 5, iconY + 12)
                });
            }
        }

        // Xử lý bấm nút Đăng nhập (hoặc nhấn Enter)
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDangNhap = txtTenDangNhap.Text;
                string matKhau = txtMatKhau.Text;
                DTOTaiKhoan taiKhoan;

                string loi = bLLDangNhap.kiemTraDangNhap(tenDangNhap, matKhau, out taiKhoan);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Thông báo đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    if (string.IsNullOrWhiteSpace(tenDangNhap))
                    {
                        txtTenDangNhap.Focus();
                    }
                    else
                    {
                        txtMatKhau.SelectAll();
                        txtMatKhau.Focus();
                    }
                    return;
                }

                // Lưu phiên làm việc hiện tại (dùng cho phân quyền và frmTaiKhoan sau này)
                PhienDangNhap.TaiKhoanHienTai = taiKhoan;

                /// Đóng frmDangNhap với kết quả OK để Program.cs tự mở frmMain
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối cơ sở dữ liệu QLCP.\nChi tiết: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

