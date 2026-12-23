using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmPhaChe : Form
    {
        private class DonChoView
        {
            public string MaDonHang { get; set; }
            public string TenBan { get; set; }
            public string GioDat { get; set; }
            public int SoMon { get; set; }
        }

        private static readonly Color Cam = Color.FromArgb(232, 105, 47);

        private readonly BLLPhaChe bus = new BLLPhaChe();
        private readonly Timer tmrLamMoi = new Timer { Interval = 5000 };
        private List<DTOMonPhaChe> dsMonTatCa = new List<DTOMonPhaChe>();
        private bool dangTai;   // true: đang nạp lại lưới, bỏ qua SelectionChanged

        public frmPhaChe()
        {
            InitializeComponent();
            KeyPreview = true;

            // Cột "Số lượng" đủ rộng, "Trạng thái" canh trái
            colCtTenSanPham.FillWeight = 150F;
            colCtSoLuong.FillWeight = 100F;
            colCtTrangThai.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgvDonCho.SelectionChanged += (s, e) =>
            {
                if (!dangTai) HienThiChiTiet(LayMaDonDangChon(), null);
            };
            dgvChiTiet.SelectionChanged += (s, e) =>
            {
                if (!dangTai) CapNhatTrangThaiNut();
            };
            dgvChiTiet.CellFormatting += dgvChiTiet_CellFormatting;

            btnBatDauPha.EnabledChanged += (s, e) => ToMauNut();
            btnHoanThanh.EnabledChanged += (s, e) => ToMauNut();
            ToMauNut();

            tmrLamMoi.Tick += (s, e) => TaiDanhSach();
            Shown += (s, e) => TaiDanhSach();
            Disposed += (s, e) => tmrLamMoi.Dispose();
            KeyDown += (s, e) => { if (e.KeyCode == Keys.F5) TaiDanhSach(); };
        }

        private void TaiDanhSach()
        {
            tmrLamMoi.Stop();
            try
            {
                string maDon = LayMaDonDangChon();
                string maChiTiet = LayMonDangChon()?.MaChiTiet;
                int viTriCuon = dgvDonCho.FirstDisplayedScrollingRowIndex;

                dsMonTatCa = bus.LayDanhSachCho() ?? new List<DTOMonPhaChe>();

                var dsDon = dsMonTatCa
                    .GroupBy(m => m.MaDonHang)
                    .Select(g => new DonChoView
                    {
                        MaDonHang = g.Key,
                        TenBan = g.First().TenBan,
                        GioDat = DinhDangGio(g.First().ThoiDiemTao),
                        SoMon = g.Sum(x => x.SoLuong)
                    })
                    .ToList();

                dangTai = true;
                dgvDonCho.DataSource = dsDon;

                // Giữ nguyên đơn đang chọn và vị trí cuộn
                var dong = dgvDonCho.Rows.Cast<DataGridViewRow>().FirstOrDefault(
                               r => ((DonChoView)r.DataBoundItem).MaDonHang == maDon)
                           ?? dgvDonCho.Rows.Cast<DataGridViewRow>().FirstOrDefault();
                if (dong != null)
                {
                    dgvDonCho.CurrentCell = dong.Cells[colDhMaDon.Index];
                    if (viTriCuon >= 0 && viTriCuon < dgvDonCho.RowCount)
                        dgvDonCho.FirstDisplayedScrollingRowIndex = viTriCuon;
                }
                dangTai = false;

                HienThiChiTiet(LayMaDonDangChon(), maChiTiet);
                lblThongBao.Text = dsDon.Count == 0 ? "Hiện không có đơn chờ pha chế." : "";
                tmrLamMoi.Start();
            }
            catch (Exception ex)
            {
                lblThongBao.Text = "Không tải được danh sách. Nhấn F5 để thử lại.";
                MessageBox.Show(ex.Message + "\n\nNhấn F5 để thử lại.", "Không tải được danh sách",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangTai = false;
            }
        }

        // Đơn hôm nay chỉ hiện giờ, đơn ngày khác hiện thêm ngày/tháng
        private static string DinhDangGio(DateTime t)
        {
            return t.ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
        }
        private void HienThiChiTiet(string maDonHang, string maChiTietGiuLai)
        {
            var chiTiet = dsMonTatCa.Where(m => m.MaDonHang == maDonHang).ToList();
            dgvChiTiet.DataSource = chiTiet;

            var dong = dgvChiTiet.Rows.Cast<DataGridViewRow>().FirstOrDefault(
                r => ((DTOMonPhaChe)r.DataBoundItem).MaChiTiet == maChiTietGiuLai);
            if (dong != null)
                dgvChiTiet.CurrentCell = dong.Cells[colCtTenSanPham.Index];

            CapNhatTrangThaiNut();
        }

        private void dgvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colCtTrangThai.Index) return;
            var mon = dgvChiTiet.Rows[e.RowIndex].DataBoundItem as DTOMonPhaChe;
            if (mon != null && mon.TrangThai == BLLPhaChe.DangPha)
                e.CellStyle.ForeColor = Cam;
        }

        private void CapNhatTrangThaiNut()
        {
            var mon = LayMonDangChon();
            btnBatDauPha.Enabled = mon != null && mon.TrangThai == BLLPhaChe.ChoPha;
            btnHoanThanh.Enabled = mon != null && mon.TrangThai == BLLPhaChe.DangPha;
        }

        // Nút bị khóa thì tô xám cho dễ nhận biết
        private void ToMauNut()
        {
            btnBatDauPha.BackColor = btnBatDauPha.Enabled ? Color.White : Color.Gainsboro;
            btnBatDauPha.FlatAppearance.BorderColor = btnBatDauPha.Enabled ? Cam : Color.Silver;
            btnHoanThanh.BackColor = btnHoanThanh.Enabled ? Cam : Color.Gainsboro;
            btnHoanThanh.FlatAppearance.BorderColor = btnHoanThanh.Enabled ? Cam : Color.Silver;
        }

        private string LayMaDonDangChon()
        {
            return (dgvDonCho.CurrentRow?.DataBoundItem as DonChoView)?.MaDonHang;
        }

        private DTOMonPhaChe LayMonDangChon()
        {
            return dgvChiTiet.CurrentRow?.DataBoundItem as DTOMonPhaChe;
        }

        private void btnBatDauPha_Click(object sender, EventArgs e)
        {
            XuLyCapNhatTrangThai(batDau: true);
        }

        private void btnHoanThanh_Click(object sender, EventArgs e)
        {
            XuLyCapNhatTrangThai(batDau: false);
        }

        private void XuLyCapNhatTrangThai(bool batDau)
        {
            var mon = LayMonDangChon();
            if (mon == null) return;

            tmrLamMoi.Stop();
            string thongBao = "";

            try
            {
                bool ok = batDau ? bus.BatDauPha(mon.MaChiTiet) : bus.HoanThanh(mon.MaChiTiet);
                if (!ok) thongBao = "Món này đã được thay đổi ở máy khác.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không cập nhật được",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            TaiDanhSach();
            if (thongBao != "") lblThongBao.Text = thongBao;
        }
    }
}