using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QLCP.BLL;
using QLCP.DTO;

namespace QLCP.GUI
{
    public partial class frmGiaoMon : Form
    {
        private class DonGiaoView
        {
            public string MaDonHang { get; set; }
            public string TenBan { get; set; }
            public int SoMon { get; set; }
        }

        private readonly BLLGiaoMon bus = new BLLGiaoMon();
        private readonly Timer tmrLamMoi = new Timer { Interval = 5000 };
        private List<DTOMonGiao> dsMonTatCa = new List<DTOMonGiao>();

        public frmGiaoMon()
        {
            InitializeComponent();
            KeyPreview = true;

            dgvDonGiao.SelectionChanged += dgvDonGiao_SelectionChanged;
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

                // Chỉ tải danh sách chờ giao
                dsMonTatCa = (bus.LayDanhSach("Chờ giao") ?? new List<DTOMonGiao>())
                    .Where(m => m.TrangThai == BLLGiaoMon.ChoGiao)
                    .ToList();

                var dsDon = dsMonTatCa
                    .GroupBy(m => m.MaDonHang)
                    .Select(g => new DonGiaoView
                    {
                        MaDonHang = g.Key,
                        TenBan = g.FirstOrDefault()?.TenBan ?? "-",
                        SoMon = g.Sum(x => x.SoLuong)
                    })
                    .ToList();

                dgvDonGiao.DataSource = dsDon;

                if (dsDon.Count == 0)
                {
                    dgvChiTiet.DataSource = new List<DTOMonGiao>();
                    lblThongBao.Text = "Hiện không có món chờ giao.";
                    CapNhatTrangThaiNut();
                    tmrLamMoi.Start();
                    return;
                }

                // Khôi phục đơn đang chọn
                var dongDon = dgvDonGiao.Rows.Cast<DataGridViewRow>().FirstOrDefault(
                    r => ((DonGiaoView)r.DataBoundItem).MaDonHang == maDonDangChon);
                if (dongDon != null)
                {
                    dgvDonGiao.CurrentCell = dongDon.Cells[colDhMaDon.Index];
                }
                else
                {
                    dgvDonGiao.CurrentCell = dgvDonGiao.Rows[0].Cells[colDhMaDon.Index];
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

        private void dgvDonGiao_SelectionChanged(object sender, EventArgs e)
        {
            HienThiChiTietTheoDon(LayMaDonDangChon(), null);
        }

        private void HienThiChiTietTheoDon(string maDonHang, string maChiTietGiuLai)
        {
            if (string.IsNullOrEmpty(maDonHang))
            {
                dgvChiTiet.DataSource = new List<DTOMonGiao>();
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
                    r => ((DTOMonGiao)r.DataBoundItem).MaChiTiet == maChiTietGiuLai);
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
            var mon = dgvChiTiet.Rows[e.RowIndex].DataBoundItem as DTOMonGiao;
            if (mon == null) return;

            if (mon.TrangThai == BLLGiaoMon.ChoGiao)
                e.CellStyle.ForeColor = Color.FromArgb(232, 105, 47); // Cam chờ giao
            else
                e.CellStyle.ForeColor = Color.FromArgb(46, 125, 50);  // Xanh lá đã giao
        }

        private void CapNhatTrangThaiNut()
        {
            var mon = LayMonDangChon();
            btnGiaoMon.Enabled = (mon != null && mon.TrangThai == BLLGiaoMon.ChoGiao);
        }

        private string LayMaDonDangChon()
        {
            if (dgvDonGiao.CurrentRow == null) return null;
            var don = dgvDonGiao.CurrentRow.DataBoundItem as DonGiaoView;
            return don?.MaDonHang;
        }

        private DTOMonGiao LayMonDangChon()
        {
            if (dgvChiTiet.CurrentRow == null) return null;
            return dgvChiTiet.CurrentRow.DataBoundItem as DTOMonGiao;
        }

        private void btnGiaoMon_Click(object sender, EventArgs e)
        {
            var mon = LayMonDangChon();
            if (mon == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng để thực hiện thao tác.", "Cảnh báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mon.TrangThai != BLLGiaoMon.ChoGiao) return;

            tmrLamMoi.Stop();
            string cauHoi = "Đã giao đủ " + mon.SoLuong + " \"" + mon.TenSanPham + "\" cho "
                          + mon.TenBan + " (đơn " + mon.MaDonHang + ")?";
            if (MessageBox.Show(cauHoi, "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bool ok = bus.XacNhanDaGiao(mon.MaChiTiet);
                    if (ok)
                    {
                        lblThongBao.Text = "Đã giao '" + mon.TenSanPham + "' cho " + mon.TenBan + ".";
                        MessageBox.Show("Đã xác nhận giao món.", "Thông báo",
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
                    lblThongBao.Text = "Không cập nhật được trạng thái giao món.";
                    MessageBox.Show(ex.Message, "Không cập nhật được",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            TaiDanhSach();
        }
    }
}