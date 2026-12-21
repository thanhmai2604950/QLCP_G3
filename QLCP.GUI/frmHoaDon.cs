using Microsoft.Reporting.WinForms;
using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmHoaDon : Form
    {
        private static readonly CultureInfo VN = new CultureInfo("vi-VN");
        private readonly BLLHoaDon bus = new BLLHoaDon();
        private readonly bool duocIn;

        private readonly ReportViewer rpv = new ReportViewer();

        // vaiTro: vai trò của người đăng nhập; maHoaDon: truyền vào khi mở từ form thanh toán
        public frmHoaDon(string vaiTro, string maHoaDon = null)
        {
            duocIn = vaiTro == "Thu ngân";
            InitializeComponent();
            CaiDatGiaoDien(); // phần không kéo thả được

            dtpTu.Value = DateTime.Today.AddDays(-30);
            dtpDen.Value = DateTime.Today;
            if (maHoaDon != null)
            {
                txtTuKhoa.Text = maHoaDon;
                chkNgay.Checked = false;
            }

            btnTim.Click += (s, e) => TraCuu();
            btnIn.Click += (s, e) => InHoaDon();
            dgvHoaDon.SelectionChanged += (s, e) => HienHoaDon();
            chkNgay.CheckedChanged += (s, e) => dtpTu.Enabled = dtpDen.Enabled = chkNgay.Checked;
            dtpTu.Enabled = dtpDen.Enabled = chkNgay.Checked;
            rpv.RenderingComplete += (s, e) => btnIn.Enabled = duocIn && e.Exception == null;
            rpv.ReportError += (s, e) =>
            {
                e.Handled = true;
                BaoLoi("Không hiển thị được hóa đơn", e.Exception);
            };
            Shown += (s, e) => TraCuu();
        }

        private void CaiDatGiaoDien()
        {
            AcceptButton = btnTim;
            btnIn.Visible = duocIn;
            btnIn.Enabled = false;

            dgvHoaDon.AutoGenerateColumns = false;
            dgvHoaDon.Columns.Clear();
            ThemCot("MaHoaDon", "Mã hóa đơn", null);
            ThemCot("ThoiDiemLap", "Thời điểm lập", "dd/MM/yyyy HH:mm");
            ThemCot("TongTien", "Tổng tiền", "N0");
            ThemCot("PhuongThuc", "Phương thức", null);
            ThemCot("TenNhanVien", "Thu ngân", null);

            rpv.Dock = DockStyle.Fill;
            rpv.ShowPrintButton = false;       // in bằng btnIn để kiểm soát quyền
            rpv.ShowExportButton = duocIn;
            splitMain.Panel2.Controls.Add(rpv);
        }

        private void ThemCot(string thuocTinh, string tieuDe, string dinhDang)
        {
            var cot = new DataGridViewTextBoxColumn { DataPropertyName = thuocTinh, HeaderText = tieuDe };
            if (dinhDang != null)
            {
                cot.DefaultCellStyle.Format = dinhDang;
                cot.DefaultCellStyle.FormatProvider = VN;
            }
            dgvHoaDon.Columns.Add(cot);
        }

        private void TraCuu()
        {
            try
            {
                List<DTOHoaDonIn> ds = bus.TraCuu(txtTuKhoa.Text,
                    chkNgay.Checked ? dtpTu.Value : (DateTime?)null,
                    chkNgay.Checked ? dtpDen.Value : (DateTime?)null);

                XoaXemTruoc();
                dgvHoaDon.DataSource = ds;
                HienHoaDon();

                if (ds.Count == 0)
                    MessageBox.Show("Không tìm thấy hóa đơn.", "Thông báo");
            }
            catch (Exception ex)
            {
                BaoLoi("Không tra cứu được", ex);
            }
        }

        private void XoaXemTruoc()
        {
            btnIn.Enabled = false;
            rpv.Clear();
        }

        private void HienHoaDon()
        {
            var hd = dgvHoaDon.CurrentRow == null ? null : dgvHoaDon.CurrentRow.DataBoundItem as DTOHoaDonIn;
            XoaXemTruoc();
            if (hd == null) return;

            try
            {
                List<DTODongHoaDon> chiTiet = bus.LayChiTiet(hd.MaDonHang);

                rpv.LocalReport.ReportPath = Path.Combine(Application.StartupPath, "Reports", "rptHoaDon.rdlc");
                rpv.LocalReport.DataSources.Clear();
                rpv.LocalReport.DataSources.Add(new ReportDataSource("dsChiTiet", chiTiet));
                rpv.LocalReport.SetParameters(new[]
                {
                    new ReportParameter("ThongTin", ThongTinChung(hd)),
                    new ReportParameter("TongTien", Tien(hd.TongTien)),
                    new ReportParameter("ThanhToan", ThongTinThanhToan(hd))
                });
                rpv.SetDisplayMode(DisplayMode.PrintLayout);
                rpv.RefreshReport();
            }
            catch (Exception ex)
            {
                BaoLoi("Không hiển thị được hóa đơn", ex);
            }
        }

        private static string Tien(decimal so)
        {
            return so.ToString("N0", VN) + " đ";
        }

        private static string ThongTinChung(DTOHoaDonIn hd)
        {
            string s = "Số HĐ: " + hd.MaHoaDon
                     + "\nMã đơn: " + hd.MaDonHang
                     + "\nNgày: " + hd.ThoiDiemLap.ToString("dd/MM/yyyy HH:mm")
                     + "\nThu ngân: " + hd.TenNhanVien
                     + "\nPhục vụ: " + hd.HinhThucPhucVu;
            if (hd.TenBan != "") s += " - " + hd.TenBan;
            if (hd.TenHoiVien != "") s += "\nHội viên: " + hd.TenHoiVien;
            return s;
        }

        private static string ThongTinThanhToan(DTOHoaDonIn hd)
        {
            string s = "Thanh toán: " + hd.PhuongThuc;
            if (hd.SoTienKhachDua.HasValue)
            {
                s += "\nKhách đưa: " + Tien(hd.SoTienKhachDua.Value)
                   + "\nTiền thừa: " + Tien(hd.SoTienKhachDua.Value - hd.TongTien);
            }
            if (hd.TenDichVu != "") s += "\nDịch vụ: " + hd.TenDichVu;
            if (hd.MaThamChieu != "") s += "\nMã tham chiếu: " + hd.MaThamChieu;
            return s;
        }

        private void InHoaDon()
        {
            try
            {
                if (rpv.PrintDialog() == DialogResult.OK)
                    MessageBox.Show("Đã gửi hóa đơn đến máy in.", "Thông báo");
            }
            catch (Exception ex)
            {
                BaoLoi("Lỗi máy in", ex);
            }
        }

        private static void BaoLoi(string tieuDe, Exception ex)
        {
            // Lỗi RDLC thường nằm ở InnerException trong cùng
            MessageBox.Show(ex.GetBaseException().Message, tieuDe,
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}