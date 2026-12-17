using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmHoiVien : Form
    {
        private BLLHoiVien bll = new BLLHoiVien();

        public frmHoiVien()
        {
            InitializeComponent();
        }

        private void frmHoiVien_Load(object sender, EventArgs e)
        {
            TaiDanhSach("");
        }

        private void TaiDanhSach(string tuKhoa)
        {
            try
            {
                dgvHoiVien.DataSource = bll.LayDanhSach(tuKhoa);
                dgvHoiVien.Columns["MaHoiVien"].HeaderText = "Mã hội viên";
                dgvHoiVien.Columns["HoTen"].HeaderText = "Họ tên";
                dgvHoiVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                dgvHoiVien.Columns["ThongTinLienHe"].HeaderText = "Thông tin liên hệ";
                dgvHoiVien.Columns["DiemTichLuy"].HeaderText = "Điểm tích lũy";
                dgvHoiVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy xuất dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            txtMaHoiVien.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtThongTinLienHe.Clear();
            txtDiemTichLuy.Clear();
            txtHoTen.Focus();
        }

        // Lấy dữ liệu từ các ô nhập thành DTO
        private DTOHoiVien LayDuLieuTuForm()
        {
            return new DTOHoiVien
            {
                MaHoiVien = txtMaHoiVien.Text,
                HoTen = txtHoTen.Text,
                SoDienThoai = txtSoDienThoai.Text,
                ThongTinLienHe = txtThongTinLienHe.Text
            };
        }

        private void dgvHoiVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DTOHoiVien hv = (DTOHoiVien)dgvHoiVien.Rows[e.RowIndex].DataBoundItem;
            txtMaHoiVien.Text = hv.MaHoiVien;
            txtHoTen.Text = hv.HoTen;
            txtSoDienThoai.Text = hv.SoDienThoai;
            txtThongTinLienHe.Text = hv.ThongTinLienHe;
            txtDiemTichLuy.Text = hv.DiemTichLuy.ToString();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSach(txtTimKiem.Text);
            if (dgvHoiVien.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy hội viên.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoiForm();
            TaiDanhSach("");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Nếu đang chọn 1 hội viên có sẵn thì bấm Thêm sẽ không hợp lý
            if (txtMaHoiVien.Text != "")
            {
                MessageBox.Show("Bấm \"Làm mới\" để nhập hội viên mới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                DTOHoiVien hv = LayDuLieuTuForm();
                string loi = bll.Them(hv);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Thêm hội viên thành công. Mã: " + hv.MaHoiVien, "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                TaiDanhSach("");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string loi = bll.Sua(LayDuLieuTuForm());
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Cập nhật thành công.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSach(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaHoiVien.Text == "")
            {
                MessageBox.Show("Hãy chọn hội viên cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult kq = MessageBox.Show(
                "Xóa hội viên " + txtHoTen.Text + "? Lịch sử đơn hàng vẫn được giữ.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                string loi = bll.Xoa(txtMaHoiVien.Text);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LamMoiForm();
                TaiDanhSach(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmHoiVien
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "frmHoiVien";
            this.ResumeLayout(false);

        }


        //đoạn này code báo lỗi nên t tạm xoá đi


        /*private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmHoiVien
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "frmHoiVien";
            this.ResumeLayout(false);

        }*/
    }
}
