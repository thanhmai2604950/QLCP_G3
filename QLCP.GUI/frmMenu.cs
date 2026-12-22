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
    public partial class frmMain : Form
    {
        public bool DaDangXuat { get; private set; } = false;

        private Form formDangMo = null;
        private Button nutDangChon = null;
        private ToolTip tipTaiKhoan = new ToolTip();

        private Button[] tatCaNutMenu;

        // Bảng màu đồng bộ đúng ảnh Coffee Management System
        private readonly Color MauNenMacDinh = Color.FromArgb(74, 49, 33);     
        private readonly Color MauNenHover = Color.FromArgb(96, 65, 44);        
        private readonly Color MauNenDangChon = Color.FromArgb(232, 111, 51);   
        private readonly Color MauNenAvatar = Color.FromArgb(252, 237, 224);   

        private readonly Font FontNutThuong = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private readonly Font FontNutDam = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private readonly Font FontTenBinhThuong = new Font("Segoe UI", 11F, FontStyle.Bold);
        private readonly Font FontTenHover = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Underline);

        private const int ChieuCaoNutMenu = 76;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            tatCaNutMenu = new Button[]
            {
                btnSoDoBan, btnDatMon, btnThanhToan, btnGiaoMon,
                btnPhaChe, btnHoaDon, btnHoiVien,
                btnNguyenVatLieu, btnNhapKho, btnXuatKho,
                btnLoaiSanPham, btnSanPham, btnNhanVien, btnTaiKhoan, btnThongKe
            };

            GanIconChoMenu();
            HienThiThongTinNguoiDung();
            GanSuKienMoThongTinCaNhan();
            PhanQuyenMenu();
            SapXepLaiMenu();
            MoManHinhMacDinh();
        }


        private string LayVaiTroHienTai()
        {
            DTOTaiKhoan tk = PhienDangNhap.TaiKhoanHienTai;
            return (tk != null && !string.IsNullOrWhiteSpace(tk.VaiTro)) ? tk.VaiTro : "Quản lý";
        }

        private string LayMaNhanVienHienTai()
        {
            DTOTaiKhoan tk = PhienDangNhap.TaiKhoanHienTai;
            return (tk != null && !string.IsNullOrWhiteSpace(tk.MaNhanVien)) ? tk.MaNhanVien : "NV001";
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
            DanhDauNutDangChon(null);
          //  MoManHinhCon(new frmThongTinCaNhan());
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
            DanhDauNutDangChon(nutMenu);
            MoManHinhCon(formCon);
        }

        private void MoTrangCho(string tenChucNang, Button nutMenu)
        {
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
                formDangMo = null;
            }

            DanhDauNutDangChon(nutMenu);
            pnlNoiDung.Controls.Clear();

            Label lbl = new Label
            {
                Text = tenChucNang + "\n\n(Chức năng này đang chờ nhóm hoàn thiện Form)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(130, 130, 130)
            };
            pnlNoiDung.Controls.Add(lbl);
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

            if (tk == null || tk.VaiTro == "Quản lý")
            {
                DatHienTatCaNut(true);
                return;
            }

            DatHienTatCaNut(false);

            if (tk.VaiTro == "Thu ngân")
            {
                btnSoDoBan.Visible = true;
                btnDatMon.Visible = true;
                btnThanhToan.Visible = true;
                btnHoaDon.Visible = true;
                btnHoiVien.Visible = true;
            }
            else if (tk.VaiTro == "Pha chế")
            {
                btnPhaChe.Visible = true;
            }
            else if (tk.VaiTro == "Phục vụ")
            {
                btnGiaoMon.Visible = true;
                btnSoDoBan.Visible = true;
            }
            else if (tk.VaiTro == "Nhân Viên Kho")
            {
                btnNguyenVatLieu.Visible = true;
                btnNhapKho.Visible = true;
                btnXuatKho.Visible = true;
            }
        }

        private void SapXepLaiMenu()
        {
            if (tatCaNutMenu == null) return;

            pnlDanhSachMenu.AutoScrollPosition = new Point(0, 0);

            int soNutHien = 0;
            foreach (Button nut in tatCaNutMenu)
            {
                if (nut.Visible) soNutHien++;
            }

            int rong = pnlDanhSachMenu.Width;
            if (soNutHien * ChieuCaoNutMenu > pnlDanhSachMenu.Height)
            {
                rong -= SystemInformation.VerticalScrollBarWidth;
            }

            int y = 0;
            foreach (Button nut in tatCaNutMenu)
            {
                if (nut.Visible)
                {
                    nut.Location = new Point(0, y);
                    nut.Size = new Size(rong, ChieuCaoNutMenu);
                    y += ChieuCaoNutMenu;
                }
            }
        }

        private void pnlDanhSachMenu_Resize(object sender, EventArgs e)
        {
            SapXepLaiMenu();
        }

        private void MoManHinhMacDinh()
        {
            DTOTaiKhoan tk = PhienDangNhap.TaiKhoanHienTai;
            string vaiTro = tk != null ? tk.VaiTro : "";

            if (vaiTro == "Thu ngân")
                btnSoDoBan.PerformClick();
            else if (vaiTro == "Pha chế")
                btnPhaChe.PerformClick();
            else if (vaiTro == "Phục vụ")
                btnGiaoMon.PerformClick();
            else if (vaiTro == "Nhân Viên Kho")
                btnNguyenVatLieu.PerformClick();
            else
                btnSoDoBan.PerformClick();
        }


        private void GanIconChoMenu()
        {
            btnSoDoBan.Image = VeIconMenu("SoDoBan", 26);
            btnDatMon.Image = VeIconMenu("DatMon", 26);
            btnThanhToan.Image = VeIconMenu("ThanhToan", 26);
            btnGiaoMon.Image = VeIconMenu("GiaoMon", 26);
            btnPhaChe.Image = VeIconMenu("PhaChe", 26);
            btnHoaDon.Image = VeIconMenu("HoaDon", 26);
            btnHoiVien.Image = VeIconMenu("HoiVien", 26);
            btnNguyenVatLieu.Image = VeIconMenu("NguyenVatLieu", 26);
            btnNhapKho.Image = VeIconMenu("NhapKho", 26);
            btnXuatKho.Image = VeIconMenu("XuatKho", 26);
            btnLoaiSanPham.Image = VeIconMenu("LoaiSanPham", 26);
            btnSanPham.Image = VeIconMenu("SanPham", 26);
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

                        case "GiaoMon": 
                            g.DrawEllipse(pen, 12.2f, 5.5f, 3.6f, 3.2f);
                            g.DrawArc(pen, 5f, 9f, 18f, 20f, 180f, 180f);
                            g.DrawLine(pen, 3f, 19f, 25f, 19f);
                            g.DrawLine(pen, 6f, 22f, 22f, 22f);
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

                        case "NguyenVatLieu": 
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

                        case "NhapKho": 
                            g.DrawLines(pen, new PointF[]
                            {
                                new PointF(5f, 16f), new PointF(5f, 23f),
                                new PointF(23f, 23f), new PointF(23f, 16f)
                            });
                            g.DrawLine(pen, 14f, 4f, 14f, 16f);
                            g.DrawLines(pen, new PointF[]
                            {
                                new PointF(9.5f, 12f), new PointF(14f, 16.5f), new PointF(18.5f, 12f)
                            });
                            break;

                        case "XuatKho": 
                            g.DrawLines(pen, new PointF[]
                            {
                                new PointF(5f, 16f), new PointF(5f, 23f),
                                new PointF(23f, 23f), new PointF(23f, 16f)
                            });
                            g.DrawLine(pen, 14f, 16f, 14f, 4f);
                            g.DrawLines(pen, new PointF[]
                            {
                                new PointF(9.5f, 8.5f), new PointF(14f, 4f), new PointF(18.5f, 8.5f)
                            });
                            break;

                        case "LoaiSanPham":
                            g.DrawPolygon(pen, new PointF[]
                            {
                                new PointF(14f, 4f), new PointF(24f, 9f),
                                new PointF(14f, 14f), new PointF(4f, 9f)
                            });
                            g.DrawLines(pen, new PointF[] { new PointF(4f, 14f), new PointF(14f, 19f), new PointF(24f, 14f) });
                            g.DrawLines(pen, new PointF[] { new PointF(4f, 19f), new PointF(14f, 24f), new PointF(24f, 19f) });
                            break;

                        case "SanPham": 
                            g.DrawPolygon(pen, new PointF[]
                            {
                                new PointF(14f, 8f), new PointF(4f, 5.5f),
                                new PointF(4f, 20f), new PointF(14f, 22.5f)
                            });
                            g.DrawPolygon(pen, new PointF[]
                            {
                                new PointF(14f, 8f), new PointF(24f, 5.5f),
                                new PointF(24f, 20f), new PointF(14f, 22.5f)
                            });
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

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmHoaDon(LayVaiTroHienTai()), btnHoaDon);
        }

        private void btnPhaChe_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmPhaChe(), btnPhaChe);
        }

        private void btnGiaoMon_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmGiaoMon(), btnGiaoMon);
        }

        private void btnHoiVien_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmHoiVien(), btnHoiVien);
        }

        private void btnNguyenVatLieu_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmNguyenVatLieu(), btnNguyenVatLieu);
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            MoTrangCho("Lập phiếu nhập kho", btnNhapKho);
        }

        private void btnXuatKho_Click(object sender, EventArgs e)
        {
            MoTrangCho("Lập phiếu xuất kho", btnXuatKho);
        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmLoaiSanPham(), btnLoaiSanPham);
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
           // MoFormTuMenu(new frmSanPham(), btnSanPham);
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
      //      MoFormTuMenu(new frmNhanVien(), btnNhanVien);
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            MoFormTuMenu(new frmTaiKhoan(), btnTaiKhoan);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            MoTrangCho("Thống kê doanh thu", btnThongKe);
        }


        private void btnDangXuat_Click(object sender, EventArgs e)
        {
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
    }
}