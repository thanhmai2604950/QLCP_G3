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
        private readonly BLLGiaoMon bus = new BLLGiaoMon();
        private readonly Timer tmrLamMoi = new Timer { Interval = 5000 };
        private readonly Label lblTrong = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 36,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        public frmGiaoMon()
        {
            InitializeComponent();
            pnlMain.Controls.Add(lblTrong);
            KeyPreview = true;
            if (cboHienThi.Items.Count > 0) cboHienThi.SelectedIndex = 0;
            colSoLuong.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            cboHienThi.SelectedIndexChanged += (s, e) => TaiDanhSach();
            dgvGiaoMon.CellContentClick += dgvGiaoMon_CellContentClick;
            dgvGiaoMon.CellFormatting += dgvGiaoMon_CellFormatting;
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
                List<DTOMonGiao> ds = bus.LayDanhSach(cboHienThi.Text);

                // Giữ dòng đang chọn và vị trí cuộn sau khi làm mới
                var dangChon = dgvGiaoMon.CurrentRow == null
                    ? null : dgvGiaoMon.CurrentRow.DataBoundItem as DTOMonGiao;
                int dongDau = dgvGiaoMon.FirstDisplayedScrollingRowIndex;

                dgvGiaoMon.DataSource = ds;

                lblTrong.Text = cboHienThi.Text == "Chờ giao"
                    ? "Hiện không có món chờ giao" : "Không có món nào";
                lblTrong.Visible = ds.Count == 0;

                if (dangChon != null)
                {
                    var dong = dgvGiaoMon.Rows.Cast<DataGridViewRow>().FirstOrDefault(
                        r => ((DTOMonGiao)r.DataBoundItem).MaChiTiet == dangChon.MaChiTiet);
                    if (dong != null) dgvGiaoMon.CurrentCell = dong.Cells[colMaDonHang.Index];
                }
                if (dongDau >= 0 && dongDau < dgvGiaoMon.RowCount)
                    dgvGiaoMon.FirstDisplayedScrollingRowIndex = dongDau;

                tmrLamMoi.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\nNhấn F5 để thử lại.", "Không tải được danh sách",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Làm mờ nút với món chưa pha xong hoặc đã giao
        private void dgvGiaoMon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colDaGiao.Index) return;
            var mon = dgvGiaoMon.Rows[e.RowIndex].DataBoundItem as DTOMonGiao;
            if (mon != null && mon.TrangThai != BLLGiaoMon.ChoGiao)
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = Color.Silver;
        }

        private void dgvGiaoMon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colDaGiao.Index) return;
            var mon = dgvGiaoMon.Rows[e.RowIndex].DataBoundItem as DTOMonGiao;
            if (mon == null || mon.TrangThai != BLLGiaoMon.ChoGiao) return;

            tmrLamMoi.Stop();
            string cauHoi = "Đã giao đủ " + mon.SoLuong + " \"" + mon.TenSanPham + "\" cho "
                          + mon.TenBan + " (đơn " + mon.MaDonHang + ")?";
            if (MessageBox.Show(cauHoi, "Xác nhận", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bool ok = bus.XacNhanDaGiao(mon.MaChiTiet);
                    MessageBox.Show(ok ? "Đã xác nhận giao món."
                                       : "Món này đã được thay đổi ở máy khác.", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Không cập nhật được",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            TaiDanhSach();
        }
    }
}