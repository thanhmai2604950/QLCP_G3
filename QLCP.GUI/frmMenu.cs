using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmMain : Form, IMessageFilter
    {
        public bool DaDangXuat { get; private set; } = false;

        private Form formDangMo = null;
        private Button nutDangChon = null;
        private ToolTip tipTaiKhoan = new ToolTip();
        private Button[] tatCaNutMenu;

        // Bảng màu đồng bộ giao diện Coffee Management System
        private readonly Color MauNenMacDinh = Color.FromArgb(74, 49, 33);
        private readonly Color MauNenHover = Color.FromArgb(96, 65, 44);
        private readonly Color MauNenDangChon = Color.FromArgb(232, 111, 51);
        private readonly Color MauNenAvatar = Color.FromArgb(252, 237, 224);

        private readonly Font FontNutThuong = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private readonly Font FontNutDam = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private readonly Font FontTenBinhThuong = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font FontTenHover = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Underline);

        private const int ChieuCaoNutMenu = 76;
        private int viTriCuonMenu = 0;
        private const int BuocCuonMenu = 48;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // 12 nút menu theo luồng: Bán hàng & Phục vụ -> Tồn kho (gồm 3 thẻ) -> Quản trị & Báo cáo
            tatCaNutMenu = new Button[]
            {
                btnSoDoBan, btnDatMon, btnThanhToan, btnPhaChe, btnGiaoMon,
                btnHoaDon, btnHoiVien,
                btnTonKho,
                btnThucDon, btnNhanVien, btnTaiKhoan, btnThongKe
            };

            GanIconChoMenu();
            HienThiThongTinNguoiDung();
            GanSuKienMoThongTinCaNhan();
            PhanQuyenMenu();
            // Ẩn thanh cuộn mặc định và bật DoubleBuffered để cuộn mượt không nháy
            pnlDanhSachMenu.AutoScroll = false;
            typeof(Panel).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                pnlDanhSachMenu,
                new object[] { true });

            // Đăng ký bắt sự kiện lăn chuột toàn form cho riêng vùng menu
            Application.AddMessageFilter(this);
            SapXepLaiMenu();
            MoManHinhMacDinh();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Application.RemoveMessageFilter(this);
            base.OnFormClosed(e);
        }

        private string LayVaiTroHienTai()
        {
            DTOTaiKhoan tk = PhienDangNhap.TaiKhoanHienTai;
            return (tk != null && !string.IsNullOrWhiteSpace(tk.VaiTro)) ? tk.VaiTro.Trim() : "Quản lý";
        }

        private string LayMaNhanVienHienTai()
        {
            DTOTaiKhoan tk = PhienDangNhap.TaiKhoanHienTai;
            return (tk != null && !string.IsNullOrWhiteSpace(tk.MaNhanVien)) ? tk.MaNhanVien.Trim() : "NV001";
        }

        private static bool LaVaiTro(string vaiTroHienTai, string vaiTroCanSoSanh)
        {
            return string.Equals(vaiTroHienTai?.Trim(), vaiTroCanSoSanh, StringComparison.OrdinalIgnoreCase);
        }

        public void HienThiThongTinNguoiDung()
        {
            DTOTaiKhoan tk = PhienDangNhap.TaiKhoanHienTai;
            if (tk == null)
            {
                lblVaiTro.Text = "Chế độ Test";
                lblTenNguoiDung.Text = "Toàn quyền";
            }
            else
            {
                lblVaiTro.Text = tk.VaiTro;
                lblTenNguoiDung.Text = string.IsNullOrWhiteSpace(tk.HoTen) ? tk.TenDangNhap : tk.HoTen;
            }
        }

        private void pnlAvatar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush br = new SolidBrush(MauNenAvatar))
            {
                g.FillEllipse(br, 1, 1, pnlAvatar.Width - 3, pnlAvatar.Height - 3);
            }

            using (Pen pen = new Pen(MauNenMacDinh, 2.8f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                g.DrawEllipse(pen, 30f, 19f, 18f, 18f);
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddLine(21f, 56f, 21f, 53f);
                    path.AddArc(21f, 44f, 18f, 18f, 180f, 90f);
                    path.AddLine(30f, 44f, 48f, 44f);
                    path.AddArc(39f, 44f, 18f, 18f, 270f, 90f);
                    path.AddLine(57f, 53f, 57f, 56f);
                    g.DrawPath(pen, path);
                }
            }
        }

        private void GanSuKienMoThongTinCaNhan()
        {
            string goiY = "Bấm để xem / chỉnh sửa thông tin cá nhân";
            pnlNguoiDung.Cursor = Cursors.Hand;
            pnlNguoiDung.Click += MoThongTinCaNhan_Click;
            pnlNguoiDung.MouseEnter += KhungTaiKhoan_MouseEnter;
            pnlNguoiDung.MouseLeave += KhungTaiKhoan_MouseLeave;
            tipTaiKhoan.SetToolTip(pnlNguoiDung, goiY);

            foreach (Control ctrl in pnlNguoiDung.Controls)
            {
                if (ctrl == pnlKeNguoiDung) continue;
                ctrl.Cursor = Cursors.Hand;
                ctrl.Click += MoThongTinCaNhan_Click;
                ctrl.MouseEnter += KhungTaiKhoan_MouseEnter;
                ctrl.MouseLeave += KhungTaiKhoan_MouseLeave;
                tipTaiKhoan.SetToolTip(ctrl, goiY);
            }
        }

        private void KhungTaiKhoan_MouseEnter(object sender, EventArgs e)
        {
            lblTenNguoiDung.Font = FontTenHover;
        }

        private void KhungTaiKhoan_MouseLeave(object sender, EventArgs e)
        {
            if (!pnlNguoiDung.ClientRectangle.Contains(pnlNguoiDung.PointToClient(Cursor.Position)))
            {
                lblTenNguoiDung.Font = FontTenBinhThuong;
            }
        }

        private void MoThongTinCaNhan_Click(object sender, EventArgs e)
        {
            if (dangThanhToan) return;
            DanhDauNutDangChon(null);
            MoManHinhCon(new frmThongTinCaNhan());
        }

        public void MoManHinhCon(Form formCon)
        {
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
                formDangMo = null;
            }

            HienThiThongTinNguoiDung();

            formDangMo = formCon;
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.MinimumSize = Size.Empty;
            formCon.Dock = DockStyle.Fill;

            pnlNoiDung.Controls.Clear();
            pnlNoiDung.Controls.Add(formCon);
            formCon.Show();

            MethodInfo onShown = typeof(Form).GetMethod("OnShown", BindingFlags.Instance | BindingFlags.NonPublic);
            if (onShown != null)
            {
                formCon.BeginInvoke((Action)(() =>
                {
                    if (!formCon.IsDisposed && formCon.IsHandleCreated)
                    {
                        onShown.Invoke(formCon, new object[] { EventArgs.Empty });
                    }
                }));
            }
        }

        private void MoFormTuMenu(Form formCon, Button nutMenu)
        {
            if (dangThanhToan) return;
            DanhDauNutDangChon(nutMenu);
            MoManHinhCon(formCon);
        }
        private bool dangThanhToan = false;
        public void KhoaMenu(bool khoa)
        {
            dangThanhToan = khoa; // không dùng Enabled nên menu không bị đổi màu
        }

        public void QuayLaiDatMon(string maDH)
        {
            KhoaMenu(false);
            MoFormTuMenu(new frmDatMon(LayMaNhanVienHienTai(), maDH), btnDatMon);
        }
        public void MoThanhToan(string maDH)
        {
            MoFormTuMenu(new frmThanhToan(maDH), btnThanhToan);
            KhoaMenu(true);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (dangThanhToan && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                MessageBox.Show("Vui lòng xác nhận thanh toán hoặc quay lại đơn hàng trước khi thoát.",
                    "Đang thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            base.OnFormClosing(e);
        }

        private void DanhDauNutDangChon(Button nutMoi)
        {
            if (nutDangChon != null)
            {
                nutDangChon.BackColor = MauNenMacDinh;
                nutDangChon.FlatAppearance.MouseOverBackColor = MauNenHover;
                nutDangChon.Font = FontNutThuong;
            }

            nutDangChon = nutMoi;

            if (nutDangChon != null)
            {
                nutDangChon.BackColor = MauNenDangChon;
                nutDangChon.FlatAppearance.MouseOverBackColor = MauNenDangChon;
                nutDangChon.Font = FontNutDam;
            }
        }

        private void DatHienTatCaNut(bool hien)
        {
            foreach (Button b in tatCaNutMenu) b.Visible = hien;
        }

        private void PhanQuyenMenu()
        {
            DTOTaiKhoan tk = PhienDangNhap.TaiKhoanHienTai;

            // Tạm thời mở toàn bộ 12 nút cho Quản lý (và chế độ Test) để kiểm tra giao diện
            if (tk == null || LaVaiTro(tk.VaiTro, "Quản lý"))
            {
                DatHienTatCaNut(true);
                return;
            }

            DatHienTatCaNut(false);

            if (LaVaiTro(tk.VaiTro, "Thu ngân"))
            {
                btnSoDoBan.Visible = true;
                btnDatMon.Visible = true;
                btnThanhToan.Visible = true;
                btnHoaDon.Visible = true;
                btnHoiVien.Visible = true;
            }
            else if (LaVaiTro(tk.VaiTro, "Pha chế"))
            {
                btnPhaChe.Visible = true;
            }
            else if (LaVaiTro(tk.VaiTro, "Phục vụ"))
            {
                btnGiaoMon.Visible = true;
                btnSoDoBan.Visible = true;
            }
            else if (LaVaiTro(tk.VaiTro, "Nhân Viên Kho"))
            {
                // Chỉ hiện nhóm Tồn kho (gồm 3 thẻ Nguyên vật liệu, Nhập kho, Xuất kho)
                btnTonKho.Visible = true;
            }
        }

        private void SapXepLaiMenu()
        {
            if (tatCaNutMenu == null) return;

            int soNutHien = 0;
            foreach (Button nut in tatCaNutMenu)
            {
                if (nut.Visible) soNutHien++;
            }

            // Giới hạn khoảng cuộn theo chiều cao hiện tại của khung menu
            int tongChieuCao = soNutHien * ChieuCaoNutMenu;
            int maxCuon = Math.Max(0, tongChieuCao - pnlDanhSachMenu.Height);
            if (viTriCuonMenu > maxCuon) viTriCuonMenu = maxCuon;
            if (viTriCuonMenu < 0) viTriCuonMenu = 0;

            // Không còn trừ chiều rộng thanh cuộn -> nút menu tràn kín 100% chiều ngang sidebar
            int rong = pnlDanhSachMenu.Width;

            pnlDanhSachMenu.SuspendLayout();
            int y = -viTriCuonMenu;
            foreach (Button nut in tatCaNutMenu)
            {
                if (nut.Visible)
                {
                    nut.Location = new Point(0, y);
                    nut.Size = new Size(rong, ChieuCaoNutMenu);
                    y += ChieuCaoNutMenu;
                }
            }
            pnlDanhSachMenu.ResumeLayout(true);
        }

        public bool PreFilterMessage(ref Message m)
        {
            // 0x200 - 0x209: di chuột và bấm chuột
            if (dangThanhToan && m.Msg >= 0x0200 && m.Msg <= 0x0209)
            {
                Control c = Control.FromHandle(m.HWnd);
                if (c != null && (c == pnlMenu || pnlMenu.Contains(c))) return true;
            }
            const int WM_MOUSEWHEEL = 0x020A;
            if (m.Msg == WM_MOUSEWHEEL && this.Visible && !this.IsDisposed && Form.ActiveForm == this)
            {
                if (pnlDanhSachMenu != null && pnlDanhSachMenu.IsHandleCreated)
                {
                    Point viTriChuot = pnlDanhSachMenu.PointToClient(Cursor.Position);
                    if (pnlDanhSachMenu.ClientRectangle.Contains(viTriChuot))
                    {
                        int delta = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF);
                        CuonMenu(delta);
                        return true; // Chặn không cho bảng bên phải cuộn theo khi đang cuộn menu
                    }
                }
            }
            return false;
        }

        private void CuonMenu(int delta)
        {
            if (tatCaNutMenu == null) return;

            int soNutHien = 0;
            foreach (Button nut in tatCaNutMenu)
            {
                if (nut.Visible) soNutHien++;
            }

            int maxCuon = Math.Max(0, soNutHien * ChieuCaoNutMenu - pnlDanhSachMenu.Height);
            if (maxCuon == 0) return;

            int buoc = -(int)Math.Round(delta / 120.0 * BuocCuonMenu);
            if (buoc == 0) buoc = (delta > 0) ? -12 : 12;

            int viTriMoi = Math.Max(0, Math.Min(maxCuon, viTriCuonMenu + buoc));
            if (viTriMoi == viTriCuonMenu) return;

            viTriCuonMenu = viTriMoi;
            SapXepLaiMenu();
        }

        private void pnlDanhSachMenu_Resize(object sender, EventArgs e)
        {
            SapXepLaiMenu();
        }

        private void MoManHinhMacDinh()
        {
            DTOTaiKhoan tk = PhienDangNhap.TaiKhoanHienTai;
            string vaiTro = tk != null ? tk.VaiTro : "";

            if (LaVaiTro(vaiTro, "Thu ngân"))
                btnSoDoBan.PerformClick();
            else if (LaVaiTro(vaiTro, "Pha chế"))
                btnPhaChe.PerformClick();
            else if (LaVaiTro(vaiTro, "Phục vụ"))
                btnGiaoMon.PerformClick();
            else if (LaVaiTro(vaiTro, "Nhân Viên Kho"))
                btnTonKho.PerformClick();
            else
                btnSoDoBan.PerformClick();
        }

        private void GanIconChoMenu()
        {
            btnSoDoBan.Image = VeIconMenu("SoDoBan", 26);
            btnDatMon.Image = VeIconMenu("DatMon", 26);
            btnThanhToan.Image = VeIconMenu("ThanhToan", 26);
            btnPhaChe.Image = VeIconMenu("PhaChe", 26);
            btnGiaoMon.Image = VeIconMenu("GiaoMon", 26);
            btnHoaDon.Image = VeIconMenu("HoaDon", 26);
            btnHoiVien.Image = VeIconMenu("HoiVien", 26);
            btnTonKho.Image = VeIconMenu("TonKho", 26);
            btnThucDon.Image = VeIconMenu("ThucDon", 26);
            btnNhanVien.Image = VeIconMenu("NhanVien", 26);
            btnTaiKhoan.Image = VeIconMenu("TaiKhoan", 26);
            btnThongKe.Image = VeIconMenu("ThongKe", 26);
            btnDangXuat.Image = VeIconMenu("DangXuat", 22);
        }

        private Bitmap VeIconMenu(string loai, int kichThuoc)
        {
            Bitmap bmp = new Bitmap(kichThuoc, kichThuoc, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.ScaleTransform(kichThuoc / 28f, kichThuoc / 28f);

                using (Pen pen = new Pen(Color.White, 1.9f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    switch (loai)
                    {
                        case "SoDoBan":
                            VeHinhChuNhatBoGoc(g, pen, 4f, 4f, 8f, 8f, 2f);
                            VeHinhChuNhatBoGoc(g, pen, 16f, 4f, 8f, 8f, 2f);
                            VeHinhChuNhatBoGoc(g, pen, 4f, 16f, 8f, 8f, 2f);
                            VeHinhChuNhatBoGoc(g, pen, 16f, 16f, 8f, 8f, 2f);
                            break;
                        case "DatMon":
                            VeHinhChuNhatBoGoc(g, pen, 6f, 5f, 16f, 19f, 2f);
                            VeHinhChuNhatBoGoc(g, pen, 10f, 3f, 8f, 4f, 1.5f);
                            g.DrawLine(pen, 10f, 12f, 18f, 12f);
                            g.DrawLine(pen, 10f, 17f, 16f, 17f);
                            break;
                        case "ThanhToan":
                            VeHinhChuNhatBoGoc(g, pen, 3f, 6f, 22f, 16f, 2.5f);
                            g.DrawLine(pen, 3f, 11f, 25f, 11f);
                            g.DrawLine(pen, 7f, 17f, 12f, 17f);
                            break;
                        case "PhaChe":
                            g.DrawLine(pen, 6f, 11f, 6f, 19f);
                            g.DrawLine(pen, 19f, 11f, 19f, 19f);
                            g.DrawLine(pen, 6f, 11f, 19f, 11f);
                            g.DrawArc(pen, 6f, 15f, 13f, 8f, 0f, 180f);
                            g.DrawArc(pen, 16.5f, 12.5f, 6.5f, 6f, -90f, 180f);
                            g.DrawLine(pen, 4f, 24.5f, 21f, 24.5f);
                            g.DrawLine(pen, 10f, 4.5f, 10f, 7.5f);
                            g.DrawLine(pen, 15f, 4.5f, 15f, 7.5f);
                            break;
                        case "GiaoMon":
                            g.DrawEllipse(pen, 12.2f, 5.5f, 3.6f, 3.2f);
                            g.DrawArc(pen, 5f, 9f, 18f, 20f, 180f, 180f);
                            g.DrawLine(pen, 3f, 19f, 25f, 19f);
                            g.DrawLine(pen, 6f, 22f, 22f, 22f);
                            break;
                        case "HoaDon":
                            PointF[] vien = new PointF[]
                            {
                                new PointF(6f, 4f), new PointF(9.5f, 6f), new PointF(14f, 4f),
                                new PointF(18.5f, 6f), new PointF(22f, 4f), new PointF(22f, 24f),
                                new PointF(18.5f, 22f), new PointF(14f, 24f), new PointF(9.5f, 22f),
                                new PointF(6f, 24f)
                            };
                            g.DrawPolygon(pen, vien);
                            using (Font f = new Font("Segoe UI", 11.5f, FontStyle.Bold, GraphicsUnit.Pixel))
                            using (SolidBrush br = new SolidBrush(Color.White))
                            using (StringFormat sf = new StringFormat())
                            {
                                sf.Alignment = StringAlignment.Center;
                                sf.LineAlignment = StringAlignment.Center;
                                g.DrawString("$", f, br, new RectangleF(6f, 6f, 16f, 16f), sf);
                            }
                            break;
                        case "HoiVien":
                            g.DrawEllipse(pen, 6f, 5.5f, 7.5f, 7.5f);
                            g.DrawArc(pen, 3f, 15f, 13.5f, 13f, 180f, 180f);
                            g.DrawArc(pen, 15.5f, 6.5f, 6.5f, 6.5f, -100f, 200f);
                            g.DrawArc(pen, 15f, 15f, 9.5f, 11f, 215f, 125f);
                            break;
                        case "TonKho":
                            PointF[] lucGiac = new PointF[]
                            {
                                new PointF(14f, 3.5f), new PointF(23f, 8.5f), new PointF(23f, 19.5f),
                                new PointF(14f, 24.5f), new PointF(5f, 19.5f), new PointF(5f, 8.5f)
                            };
                            g.DrawPolygon(pen, lucGiac);
                            g.DrawLine(pen, 5f, 8.5f, 14f, 14f);
                            g.DrawLine(pen, 23f, 8.5f, 14f, 14f);
                            g.DrawLine(pen, 14f, 14f, 14f, 24.5f);
                            break;
                        case "ThucDon":
                            VeHinhChuNhatBoGoc(g, pen, 5f, 3f, 18f, 22f, 2.5f);
                            // Ly cà phê
                            g.DrawLine(pen, 10f, 8.5f, 16f, 8.5f);
                            g.DrawLine(pen, 10f, 8.5f, 10f, 11f);
                            g.DrawLine(pen, 16f, 8.5f, 16f, 11f);
                            g.DrawArc(pen, 10f, 8f, 6f, 6f, 0f, 180f);
                            g.DrawArc(pen, 14.5f, 9f, 4f, 3.5f, -90f, 180f);
                            // Dòng món
                            g.DrawLine(pen, 9.5f, 17.5f, 18.5f, 17.5f);
                            g.DrawLine(pen, 9.5f, 21f, 15.5f, 21f);
                            break;
                        case "NhanVien":
                            VeHinhChuNhatBoGoc(g, pen, 4f, 6f, 20f, 16f, 2f);
                            g.DrawEllipse(pen, 8f, 10f, 4.5f, 4.5f);
                            g.DrawArc(pen, 6.5f, 15.5f, 7.5f, 6f, 180f, 180f);
                            g.DrawLine(pen, 15.5f, 12f, 20.5f, 12f);
                            g.DrawLine(pen, 15.5f, 16f, 20.5f, 16f);
                            break;
                        case "TaiKhoan":
                            VeHinhChuNhatBoGoc(g, pen, 6f, 12f, 16f, 12f, 2.5f);
                            g.DrawArc(pen, 9f, 5f, 10f, 14f, 180f, 180f);
                            g.DrawLine(pen, 14f, 16.5f, 14f, 19.5f);
                            break;
                        case "ThongKe":
                            g.DrawLines(pen, new PointF[] { new PointF(4f, 4f), new PointF(4f, 23f), new PointF(24f, 23f) });
                            g.DrawLine(pen, 9.5f, 20f, 9.5f, 15f);
                            g.DrawLine(pen, 14.5f, 20f, 14.5f, 10f);
                            g.DrawLine(pen, 19.5f, 20f, 19.5f, 6f);
                            break;
                        case "DangXuat":
                            g.DrawLines(pen, new PointF[]
                            {
                                new PointF(12f, 5f), new PointF(5f, 5f),
                                new PointF(5f, 23f), new PointF(12f, 23f)
                            });
                            g.DrawLine(pen, 10f, 14f, 23f, 14f);
                            g.DrawLines(pen, new PointF[]
                            {
                                new PointF(18.5f, 9.5f), new PointF(23f, 14f), new PointF(18.5f, 18.5f)
                            });
                            break;
                    }
                }
            }
            return bmp;
        }

        private void VeHinhChuNhatBoGoc(Graphics g, Pen pen, float x, float y, float w, float h, float r)
        {
            float d = r * 2f;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(x, y, d, d, 180f, 90f);
                path.AddArc(x + w - d, y, d, d, 270f, 90f);
                path.AddArc(x + w - d, y + h - d, d, d, 0f, 90f);
                path.AddArc(x, y + h - d, d, d, 90f, 90f);
                path.CloseFigure();
                g.DrawPath(pen, path);
            }
        }

        // ==================== SỰ KIỆN 12 NÚT MENU ====================

        // 1. Luồng đặt hàng, thanh toán & phục vụ
        private void btnSoDoBan_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmBan(LayVaiTroHienTai()), btnSoDoBan);
        }

        private void btnDatMon_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmDatMon(LayMaNhanVienHienTai()), btnDatMon);
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmThanhToan(), btnThanhToan);
        }

        private void btnPhaChe_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmPhaChe(), btnPhaChe);
        }

        private void btnGiaoMon_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmGiaoMon(), btnGiaoMon);
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmHoaDon(LayVaiTroHienTai()), btnHoaDon);
        }

        private void btnHoiVien_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmHoiVien(), btnHoiVien);
        }

        // 2. Nhóm tồn kho (mở frmTonKho gồm 3 thẻ ngang: Nguyên vật liệu, Nhập kho, Xuất kho)
        private void btnTonKho_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmTonKho(), btnTonKho);
        }

        // 3. Luồng quản trị & báo cáo
        private void btnThucDon_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmThucDon(), btnThucDon);
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmNhanVien(), btnNhanVien);
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmTaiKhoan(), btnTaiKhoan);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmQuanLyBaoCao(), btnThongKe);
        }

        // 4. Đăng xuất
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (dangThanhToan) return;
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                PhienDangNhap.DangXuat();
                DaDangXuat = true;
                this.Close();
            }
        }
        public void VeManHinhThanhToan()
        {
            KhoaMenu(false);
            MoFormTuMenu(new frmThanhToan(), btnThanhToan); // không có mã đơn -> phủ tối
        }
    }
}