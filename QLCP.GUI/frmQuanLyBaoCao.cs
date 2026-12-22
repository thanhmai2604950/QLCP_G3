using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QLCP.BLL;
using QLCP.DTO;

namespace QLCP.GUI
{
    public partial class frmQuanLyBaoCao : Form
    {
        // Thứ tự trùng với các mục của cboLoaiBaoCao trong Designer
        private const int DoanhThu = 0, SanPham = 1, KhungGio = 2, TonKho = 3, HoiVien = 4;

        private readonly BLLBaoCao bll = new BLLBaoCao();

        public frmQuanLyBaoCao()
        {
            InitializeComponent();

            rpvBaoCao.ShowPrintButton = true;
            rpvBaoCao.ShowExportButton = true;   // xuất PDF / Excel / Word trên thanh công cụ

            DatMacDinh();
            cboLoaiBaoCao.SelectedIndexChanged += (s, e) => { CapNhatBoLoc(); rpvBaoCao.Clear(); };
            btnXemBaoCao.Click += (s, e) => XemBaoCao();
            btnLamMoi.Click += (s, e) => LamMoi();
            Load += (s, e) =>
            {
                NapDanhSachLoc();
                cboLoaiBaoCao.SelectedIndex = DoanhThu;
                CapNhatBoLoc();
            };
        }

        // ---------- Bộ lọc ----------
        private void DatMacDinh()
        {
            DateTime hn = DateTime.Today;
            dtpTuNgay.Value = new DateTime(hn.Year, hn.Month, 1);
            dtpDenNgay.Value = hn;
        }

        private void NapDanhSachLoc()
        {
            try
            {
                NapCombo(cboLoaiSanPham, bll.DanhSachLoaiSanPham());
                NapCombo(cboNguyenVatLieu, bll.DanhSachNguyenVatLieu());
                NapCombo(cboHoiVien, bll.DanhSachHoiVien());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Không tải được danh sách bộ lọc",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void NapCombo(ComboBox cbo, List<DTOLuaChonBaoCao> ds)
        {
            cbo.DisplayMember = "Ten";
            cbo.ValueMember = "Ma";
            cbo.DataSource = ds;
        }

        // Chỉ hiện bộ lọc liên quan đến loại báo cáo đang chọn
        private void CapNhatBoLoc()
        {
            int loai = cboLoaiBaoCao.SelectedIndex;
            bool coNgay = loai != TonKho;

            pnlTuNgay.Visible = pnlDenNgay.Visible = coNgay;
            pnlLoaiSanPham.Visible = loai == SanPham;
            pnlNguyenVatLieu.Visible = loai == TonKho;
            pnlHoiVien.Visible = loai == HoiVien;
            lblGhiChuLoc.Visible = loai == TonKho;
        }

        private void LamMoi()
        {
            DatMacDinh();
            foreach (ComboBox c in new[] { cboLoaiSanPham, cboNguyenVatLieu, cboHoiVien })
                if (c.Items.Count > 0) c.SelectedIndex = 0;
            rpvBaoCao.Clear();
        }

        // ---------- Xem báo cáo ----------
        private void XemBaoCao()
        {
            try
            {
                DateTime tu = dtpTuNgay.Value.Date, den = dtpDenNgay.Value.Date;
                string khoang = "Từ ngày " + tu.ToString("dd/MM/yyyy") + " đến ngày " + den.ToString("dd/MM/yyyy");

                switch (cboLoaiBaoCao.SelectedIndex)
                {
                    case DoanhThu:
                        NapBaoCao("rptDoanhThu.rdlc", "dsDoanhThu", bll.DoanhThu(tu, den), khoang);
                        break;

                    case SanPham:
                        string loai = MaDaChon(cboLoaiSanPham);
                        string locLoai = loai == null ? "Tất cả loại sản phẩm"
                                       : "Loại sản phẩm: " + cboLoaiSanPham.Text;
                        NapBaoCao("rptSanPhamBanChay.rdlc", "dsSanPham",
                                  bll.SanPhamBanChay(tu, den, loai), khoang + "\n" + locLoai);
                        break;

                    case KhungGio:
                        NapBaoCao("rptDonHangTheoKhungGio.rdlc", "dsKhungGio",
                                  bll.DonTheoKhungGio(tu, den), khoang);
                        break;

                    case TonKho:
                        string nvl = MaDaChon(cboNguyenVatLieu);
                        string locNvl = nvl == null ? "Tất cả nguyên vật liệu"
                                      : "Nguyên vật liệu: " + cboNguyenVatLieu.Text;
                        NapBaoCao("rptTonKhoNguyenVatLieu.rdlc", "dsTonKho",
                                  bll.TonKho(nvl), "Tồn kho tại thời điểm xem báo cáo\n" + locNvl);
                        break;

                    case HoiVien:
                        string hv = MaDaChon(cboHoiVien);
                        string locHv = hv == null ? "Tất cả hội viên" : "Hội viên: " + cboHoiVien.Text;
                        NapBaoCao("rptLuotMuaHoiVien.rdlc", "dsHoiVien",
                                  bll.LuotMuaHoiVien(tu, den, hv), khoang + "\n" + locHv);
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Không lập được báo cáo",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // null = "Tất cả"
        private static string MaDaChon(ComboBox cbo)
        {
            string ma = cbo.SelectedValue as string;
            return string.IsNullOrEmpty(ma) ? null : ma;
        }

        // Hàm dùng chung: nạp RDLC + dữ liệu + tham số vào cùng một ReportViewer
        private void NapBaoCao(string tenFileRdlc, string tenDataSet, IEnumerable duLieu, string thoiGian)
        {
            rpvBaoCao.Reset();
            LocalReport lr = rpvBaoCao.LocalReport;
            lr.ReportPath = Path.Combine(Application.StartupPath, "Reports", tenFileRdlc);
            lr.DataSources.Clear();
            lr.DataSources.Add(new ReportDataSource(tenDataSet, duLieu));
            lr.SetParameters(new[]
            {
                new ReportParameter("ThoiGian", thoiGian),
                new ReportParameter("NgayLap", DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
            });
            rpvBaoCao.SetDisplayMode(DisplayMode.PrintLayout);
            rpvBaoCao.ZoomMode = ZoomMode.PageWidth;
            rpvBaoCao.RefreshReport();
        }
    }
}