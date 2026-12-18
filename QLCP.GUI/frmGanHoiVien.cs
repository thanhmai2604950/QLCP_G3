using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmGanHoiVien : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam,
            [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        private readonly BLLHoiVien bllHoiVien = new BLLHoiVien();
        public DTOHoiVien HoiVienDaChon { get; private set; }

        public frmGanHoiVien()
        {
            InitializeComponent();
        }

        private void frmGanHoiVien_Load(object sender, EventArgs e)
        {
            SendMessage(txtTimKiem.Handle, EM_SETCUEBANNER, 0, "Nhập mã hội viên, họ tên hoặc số điện thoại...");
            TimVaHienThi("");
            txtTimKiem.Focus();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimVaHienThi(txtTimKiem.Text.Trim());
        }

        private void TimVaHienThi(string tuKhoa)
        {
            try
            {
                List<DTOHoiVien> ds = bllHoiVien.LayDanhSach(tuKhoa);
                dgvHoiVien.DataSource = null;
                dgvHoiVien.DataSource = ds;
                lblThongBao.Text = ds.Count == 0 ? "Không tìm thấy hội viên phù hợp." : "";
            }
            catch (Exception ex)
            {
                lblThongBao.Text = "Lỗi tải danh sách hội viên.";
                MessageBox.Show("Lỗi tra cứu hội viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            XacNhanChon();
        }

        private void dgvHoiVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            XacNhanChon();
        }

        private void XacNhanChon()
        {
            DTOHoiVien hv = dgvHoiVien.CurrentRow != null
                ? dgvHoiVien.CurrentRow.DataBoundItem as DTOHoiVien
                : null;
            if (hv == null)
            {
                MessageBox.Show("Vui lòng chọn một hội viên trong danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HoiVienDaChon = hv;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}