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

        private readonly BLLPhaChe bus = new BLLPhaChe();
        private readonly Timer tmrLamMoi = new Timer { Interval = 5000 };
        private List<DTOMonPhaChe> dsMonTatCa = new List<DTOMonPhaChe>();

        public frmPhaChe()
        {
            InitializeComponent();
            KeyPreview = true;

            dgvDonCho.SelectionChanged += dgvDonCho_SelectionChanged;
            dgvChiTiet.SelectionChanged += dgvChiTiet_SelectionChanged;
            dgvChiTiet.CellFormatting += dgvChiTiet_CellFormatting;

            tmrLamMoi.Tick += (s, e) => TaiDanhSach();
            Shown += (s, e) => TaiDanhSach();
            FormClosed += (s, e) => tmrLamMoi.Dispose();
            KeyDown += (s, e) => { if (e.KeyCode == Keys.F5) TaiDanhSach(); };
        }

        private void TaiDanhSach()
        {
            tmrLamMoi.Stop();
            try
            {
                string maDonDangChon = LayMaDonDangChon();
                string maChiTietDangChon = LayMonDangChon()?.MaChiTiet;

                dsMonTatCa = bus.LayDanhSachCho() ?? new List<DTOMonPhaChe>();

                var dsDon = dsMonTatCa
                    .GroupBy(m => m.MaDonHang)
                    .Select(g => new DonChoView
                    {
                        MaDonHang = g.Key,
                        TenBan = "-",   // Có thể map từ DTO nếu BLL trả về tên bàn
                        GioDat = "-",   // Có thể map từ DTO nếu BLL trả về giờ đặt
                        SoMon = g.Sum(x => x.SoLuong)
                    })
                    .ToList();

                dgvDonCho.DataSource = dsDon;

                if (dsDon.Count == 0)
                {
                    dgvChiTiet.DataSource = new List<DTOMonPhaChe>();
                    lblThongBao.Text = "Hiện không có đơn chờ pha chế.";
                    CapNhatTrangThaiNut();
                    tmrLamMoi.Start();
                    return;
                }

                // Khôi phục đơn đang chọn
                var dongDon = dgvDonCho.Rows.Cast<DataGridViewRow>().FirstOrDefault(
                    r => ((DonChoView)r.DataBoundItem).MaDonHang == maDonDangChon);
                if (dongDon != null)
                {
                    dgvDonCho.CurrentCell = dongDon.Cells[colDhMaDon.Index];
                }
                else
                {
                    dgvDonCho.CurrentCell = dgvDonCho.Rows[0].Cells[colDhMaDon.Index];
                }

                HienThiChiTietTheoDon(LayMaDonDangChon(), maChiTietDangChon);
                lblThongBao.Text = "";
                tmrLamMoi.Start();
            }
            catch (Exception ex)
            {
                lblThongBao.Text = "Không tải được danh sách. Nhấn F5 để thử lại.";
                MessageBox.Show(ex.Message + "\n\nNhấn F5 để thử lại.", "Không tải được danh sách",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDonCho_SelectionChanged(object sender, EventArgs e)
        {
            HienThiChiTietTheoDon(LayMaDonDangChon(), null);
        }

        private void HienThiChiTietTheoDon(string maDonHang, string maChiTietGiuLai)
        {
            if (string.IsNullOrEmpty(maDonHang))
            {
                dgvChiTiet.DataSource = new List<DTOMonPhaChe>();
                CapNhatTrangThaiNut();
                return;
            }

            var chiTiet = dsMonTatCa
                .Where(m => m.MaDonHang == maDonHang)
                .ToList();

            dgvChiTiet.DataSource = chiTiet;

            if (!string.IsNullOrEmpty(maChiTietGiuLai) && chiTiet.Count > 0)
            {
                var dongCt = dgvChiTiet.Rows.Cast<DataGridViewRow>().FirstOrDefault(
                    r => ((DTOMonPhaChe)r.DataBoundItem).MaChiTiet == maChiTietGiuLai);
                if (dongCt != null)
                    dgvChiTiet.CurrentCell = dongCt.Cells[colCtTenSanPham.Index];
            }

            CapNhatTrangThaiNut();
        }

        private void dgvChiTiet_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatTrangThaiNut();
        }

        private void dgvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colCtTrangThai.Index) return;
            var mon = dgvChiTiet.Rows[e.RowIndex].DataBoundItem as DTOMonPhaChe;
            if (mon == null) return;

            if (mon.TrangThai == BLLPhaChe.DangPha)
                e.CellStyle.ForeColor = Color.FromArgb(232, 105, 47); // Cam đang pha
            else if (mon.TrangThai == BLLPhaChe.ChoPha)
                e.CellStyle.ForeColor = Color.FromArgb(43, 26, 18);   // Chữ chính
            else
                e.CellStyle.ForeColor = Color.FromArgb(46, 125, 50);  // Xanh lá hoàn thành
        }

        private void CapNhatTrangThaiNut()
        {
            var mon = LayMonDangChon();
            btnBatDauPha.Enabled = (mon != null && mon.TrangThai == BLLPhaChe.ChoPha);
            btnHoanThanh.Enabled = (mon != null && mon.TrangThai == BLLPhaChe.DangPha);
        }

        private string LayMaDonDangChon()
        {
            if (dgvDonCho.CurrentRow == null) return null;
            var don = dgvDonCho.CurrentRow.DataBoundItem as DonChoView;
            return don?.MaDonHang;
        }

        private DTOMonPhaChe LayMonDangChon()
        {
            if (dgvChiTiet.CurrentRow == null) return null;
            return dgvChiTiet.CurrentRow.DataBoundItem as DTOMonPhaChe;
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
            if (mon == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để thực hiện thao tác.", "Cảnh báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool hopLe = batDau
                ? mon.TrangThai == BLLPhaChe.ChoPha
                : mon.TrangThai == BLLPhaChe.DangPha;

            if (!hopLe) return;

            tmrLamMoi.Stop();
            string hanhDong = batDau ? "Bắt đầu pha" : "Hoàn thành";
            if (MessageBox.Show(hanhDong + " món \"" + mon.TenSanPham + "\"?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bool ok = batDau ? bus.BatDauPha(mon.MaChiTiet) : bus.HoanThanh(mon.MaChiTiet);
                    if (ok)
                    {
                        lblThongBao.Text = batDau
                            ? "Đã bắt đầu pha '" + mon.TenSanPham + "'."
                            : "Đã hoàn thành '" + mon.TenSanPham + "'.";
                        MessageBox.Show("Cập nhật trạng thái thành công.", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblThongBao.Text = "Món này đã được thay đổi ở máy khác.";
                        MessageBox.Show("Món này đã được thay đổi ở máy khác.", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    lblThongBao.Text = "Không cập nhật được trạng thái món.";
                    MessageBox.Show(ex.Message, "Không cập nhật được",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            TaiDanhSach();
        }
    }
}