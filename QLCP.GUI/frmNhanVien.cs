using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmNhanVien : Form
    {
        private BLLNhanVien bLLNhanVien = new BLLNhanVien();
        private bool dangKhoiTao = true;
        private bool dangChonDong = false;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;

            // Nạp ComboBox lọc vị trí ở trên
            cboLocViTri.Items.Clear();
            cboLocViTri.Items.Add(BLLNhanVien.TatCaViTri);
            cboLocViTri.Items.AddRange(BLLNhanVien.DanhSachViTri);
            cboLocViTri.SelectedIndex = 0;

            // Nạp ComboBox nhập liệu ở khung dưới
            cboViTri.Items.Clear();
            cboViTri.Items.AddRange(BLLNhanVien.DanhSachViTri);

            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.AddRange(BLLNhanVien.DanhSachGioiTinh);

            dangKhoiTao = false;

            TaiDanhSachNhanVien();
            LamMoiForm();
        }

        // ==================== TẢI DỮ LIỆU & LÀM MỚI FORM ====================

        private void TaiDanhSachNhanVien()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                string viTri = cboLocViTri.SelectedItem != null
                    ? cboLocViTri.SelectedItem.ToString()
                    : BLLNhanVien.TatCaViTri;

                List<DTONhanVien> tatCa = bLLNhanVien.loadNhanVien();
                List<DTONhanVien> ketQua = (tuKhoa == "" && viTri == BLLNhanVien.TatCaViTri)
                    ? tatCa
                    : bLLNhanVien.timVaLocNhanVien(tuKhoa, viTri);

                dgvNhanVien.DataSource = null;
                dgvNhanVien.DataSource = ketQua;
                dgvNhanVien.ClearSelection();

                lblThongKe.Text = "Hiển thị " + ketQua.Count + " / " + tatCa.Count + " nhân viên";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách nhân viên.\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Xóa trắng ô nhập và tự sinh mã NV mới để sẵn sàng thêm mới
        private void LamMoiForm()
        {
            dangChonDong = false;

            try
            {
                txtMaNV.Text = bLLNhanVien.taoMaNhanVienMoi();
            }
            catch
            {
                txtMaNV.Text = "NV001";
            }

            txtHoTen.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            if (cboGioiTinh.Items.Count > 0) cboGioiTinh.SelectedIndex = 0;
            txtSoDienThoai.Clear();
            if (cboViTri.Items.Count > 2) cboViTri.SelectedIndex = 2; // Mặc định Phục vụ
            else if (cboViTri.Items.Count > 0) cboViTri.SelectedIndex = 0;
            txtDiaChi.Clear();

            dgvNhanVien.ClearSelection();
            txtHoTen.Focus();
        }

        // Gom dữ liệu từ các ô nhập thành 1 đối tượng DTONhanVien
        private DTONhanVien LayDuLieuTuForm()
        {
            return new DTONhanVien
            {
                MaNhanVien = txtMaNV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = cboGioiTinh.SelectedItem != null ? cboGioiTinh.SelectedItem.ToString() : "",
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                ViTriCongViec = cboViTri.SelectedItem != null ? cboViTri.SelectedItem.ToString() : ""
            };
        }

        // ==================== TÌM KIẾM, LỌC & CHỌN DÒNG ====================

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSachNhanVien();
            if (dgvNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhân viên phù hợp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachNhanVien();
            }
        }

        private void cboLocViTri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangKhoiTao) return;
            TaiDanhSachNhanVien();
        }

        // Bấm vào 1 dòng trên lưới -> đổ đủ thông tin xuống khung Thông tin nhân viên
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DTONhanVien nv = dgvNhanVien.Rows[e.RowIndex].DataBoundItem as DTONhanVien;
            if (nv == null) return;

            dangChonDong = true;
            txtMaNV.Text = nv.MaNhanVien;
            txtHoTen.Text = nv.HoTen;

            if (nv.NgaySinh >= dtpNgaySinh.MinDate && nv.NgaySinh <= dtpNgaySinh.MaxDate)
                dtpNgaySinh.Value = nv.NgaySinh;

            if (cboGioiTinh.Items.Contains(nv.GioiTinh))
                cboGioiTinh.SelectedItem = nv.GioiTinh;
            else if (cboGioiTinh.Items.Count > 0)
                cboGioiTinh.SelectedIndex = 0;

            txtSoDienThoai.Text = nv.SoDienThoai;

            if (cboViTri.Items.Contains(nv.ViTriCongViec))
                cboViTri.SelectedItem = nv.ViTriCongViec;

            txtDiaChi.Text = nv.DiaChi ?? "";
        }

        // Chỉ cho nhập chữ số ở ô Số điện thoại
        private void txtSoDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // ==================== CÁC NÚT THÊM / SỬA / XÓA / LÀM MỚI ====================

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChonDong)
            {
                MessageBox.Show("Bạn đang chọn một nhân viên trên danh sách. Hãy bấm \"Làm mới\" trước khi thêm mới.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DTONhanVien nv = LayDuLieuTuForm();
                string loi = bLLNhanVien.themNhanVien(nv);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Thêm nhân viên thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachNhanVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm nhân viên:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChonDong || string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa trên danh sách.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DTONhanVien nv = LayDuLieuTuForm();
                string loi = bLLNhanVien.suaNhanVien(nv);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachNhanVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhân viên:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChonDong || string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa trên danh sách.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maNV = txtMaNV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên '" + hoTen + "' (" + maNV + ") không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                string loi = bLLNhanVien.xoaNhanVien(maNV);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể xóa nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đã xóa nhân viên thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachNhanVien();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhân viên:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            txtTimKiem.Clear();
            if (cboLocViTri.Items.Count > 0) cboLocViTri.SelectedIndex = 0;
            dangKhoiTao = false;

            TaiDanhSachNhanVien();
            LamMoiForm();
        }
    }
}