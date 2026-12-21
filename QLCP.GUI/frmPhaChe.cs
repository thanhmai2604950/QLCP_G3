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
        private readonly BLLPhaChe bus = new BLLPhaChe();
        private readonly Timer tmrLamMoi = new Timer { Interval = 5000 };
        private readonly Label lblTrong = new Label
        {
            Text = "Hiện không có món chờ pha chế",
            Dock = DockStyle.Bottom,
            Height = 36,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };

        public frmPhaChe()
        {
            InitializeComponent();
            pnlMain.Controls.Add(lblTrong);
            KeyPreview = true;

            dgvPhaChe.CellContentClick += dgvPhaChe_CellContentClick;
            dgvPhaChe.CellFormatting += dgvPhaChe_CellFormatting;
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
                List<DTOMonPhaChe> ds = bus.LayDanhSachCho();

                // Giữ dòng đang chọn và vị trí cuộn sau khi làm mới
                var dangChon = dgvPhaChe.CurrentRow == null
                    ? null : dgvPhaChe.CurrentRow.DataBoundItem as DTOMonPhaChe;
                int dongDau = dgvPhaChe.FirstDisplayedScrollingRowIndex;

                dgvPhaChe.DataSource = ds;
                lblTrong.Visible = ds.Count == 0;

                if (dangChon != null)
                {
                    var dong = dgvPhaChe.Rows.Cast<DataGridViewRow>().FirstOrDefault(
                        r => ((DTOMonPhaChe)r.DataBoundItem).MaChiTiet == dangChon.MaChiTiet);
                    if (dong != null) dgvPhaChe.CurrentCell = dong.Cells[colMaDonHang.Index];
                }
                if (dongDau >= 0 && dongDau < dgvPhaChe.RowCount)
                    dgvPhaChe.FirstDisplayedScrollingRowIndex = dongDau;

                tmrLamMoi.Start();
            }
            catch (Exception ex)
            {
                // Dừng tự làm mới để không hiện lỗi liên tục; nhấn F5 để thử lại
                MessageBox.Show(ex.Message + "\n\nNhấn F5 để thử lại.", "Không tải được danh sách",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Làm mờ nút không hợp lệ với trạng thái hiện tại
        private void dgvPhaChe_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var mon = dgvPhaChe.Rows[e.RowIndex].DataBoundItem as DTOMonPhaChe;
            if (mon == null) return;

            bool lamMo =
                (e.ColumnIndex == colBatDauPha.Index && mon.TrangThai != BLLPhaChe.ChoPha) ||
                (e.ColumnIndex == colHoanThanh.Index && mon.TrangThai != BLLPhaChe.DangPha);

            if (lamMo)
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = Color.Silver;
        }

        private void dgvPhaChe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var mon = dgvPhaChe.Rows[e.RowIndex].DataBoundItem as DTOMonPhaChe;
            if (mon == null) return;

            bool batDau = e.ColumnIndex == colBatDauPha.Index && mon.TrangThai == BLLPhaChe.ChoPha;
            bool xong = e.ColumnIndex == colHoanThanh.Index && mon.TrangThai == BLLPhaChe.DangPha;
            if (!batDau && !xong) return;

            tmrLamMoi.Stop();
            string hanhDong = batDau ? "Bắt đầu pha" : "Hoàn thành";
            if (MessageBox.Show(hanhDong + " món \"" + mon.TenSanPham + "\"?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bool ok = batDau ? bus.BatDauPha(mon.MaChiTiet) : bus.HoanThanh(mon.MaChiTiet);
                    MessageBox.Show(ok ? "Cập nhật trạng thái thành công."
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
