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
        // Chờ người dùng chọn xong rồi mới vẽ report, tránh ngắt ngang lần vẽ trước
        private readonly Timer henVe = new Timer { Interval = 300 };
        private bool dangVe;

        // vaiTro: vai trò của người đăng nhập; maHoaDon: truyền vào khi mở từ form thanh toán
        public frmHoaDon(string vaiTro, string maHoaDon = null)
        {
            duocIn = vaiTro == "Thu ngân";
            InitializeComponent();
            CaiDatGiaoDien();

            dtpTu.Value = DateTime.Today.AddDays(-30);
            dtpDen.Value = DateTime.Today;
            if (maHoaDon != null)
            {
                txtTuKhoa.Text = maHoaDon;
                chkNgay.Checked = false;
            }

            btnTim.Click += (s, e) => TraCuu();
            btnIn.Click += (s, e) => InHoaDon();
            dgvHoaDon.SelectionChanged += (s, e) => HenVeHoaDon();
            henVe.Tick += (s, e) =>
            {
                if (dangVe) return; // đang vẽ thì đợi lượt sau
                henVe.Stop();
                HienHoaDon();
            };
            Disposed += (s, e) => henVe.Dispose();
            chkNgay.CheckedChanged += (s, e) => dtpTu.Enabled = dtpDen.Enabled = chkNgay.Checked;
            dtpTu.Enabled = dtpDen.Enabled = chkNgay.Checked;
            rpv.RenderingComplete += (s, e) =>
            {
                dangVe = false;
                btnIn.Enabled = duocIn && e.Exception == null;
            };
            rpv.ReportError += (s, e) =>
            {
                e.Handled = true;
                dangVe = false;
                BaoLoi("Không hiển thị được hóa đơn", e.Exception);
            };
            Shown += (s, e) => TraCuu();
        }

        private void CaiDatGiaoDien()
        {
            AcceptButton = btnTim;
            btnIn.Visible = false; // Dùng nút In trực tiếp trên thanh công cụ ReportViewer

            dgvHoaDon.AutoGenerateColumns = false;
            dgvHoaDon.Columns.Clear();
            ThemCot("MaHoaDon", "Mã hóa đơn", null);
            ThemCot("ThoiDiemLap", "Thời điểm lập", "dd/MM/yyyy HH:mm");
            ThemCot("TongTien", "Tổng tiền", "N0");
            ThemCot("PhuongThuc", "Phương thức", null);
            ThemCot("TenNhanVien", "Thu ngân", null);

            rpv.Dock = DockStyle.Fill;
            rpv.ShowToolBar = true;
            rpv.ShowPrintButton = duocIn;  // Hiện nút In ngay trên ReportViewer theo quyền
            rpv.ShowExportButton = duocIn; // Hiện nút Xuất theo quyền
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

                dgvHoaDon.DataSource = ds;
                HenVeHoaDon();

                if (ds.Count == 0)
                    MessageBox.Show("Không tìm thấy hóa đơn.", "Thông báo");
            }
            catch (Exception ex)
            {
                BaoLoi("Không tra cứu được", ex);
            }
        }

        private void HenVeHoaDon()
        {
            henVe.Stop();
            henVe.Start();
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
                rpv.ZoomMode = ZoomMode.PageWidth; // phải đặt sau SetDisplayMode
                dangVe = true;
                rpv.RefreshReport();
            }
            catch (Exception ex)
            {
                dangVe = false;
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
            MessageBox.Show(ex.GetBaseException().Message, tieuDe,
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void lblTuKhoa_Click(object sender, EventArgs e)
        {

        }
    }
}