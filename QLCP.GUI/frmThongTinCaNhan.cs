using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmThongTinCaNhan : Form
    {
        private BLLThongTinCaNhan bLLThongTinCaNhan = new BLLThongTinCaNhan();
        private DTOThongTinCaNhan thongTinHienTai = null;
        private string maNhanVienDangXem = "";

        public frmThongTinCaNhan()
        {
            InitializeComponent();
        }

        private void frmThongTinCaNhan_Load(object sender, EventArgs e)
        {
            // Nạp danh sách giới tính chuẩn theo ràng buộc SQL từ tầng BLL
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.AddRange(BLLThongTinCaNhan.DanhSachGioiTinh);

            // Lấy MaNhanVien từ phiên đăng nhập hiện tại (nếu chạy test riêng chưa đăng nhập thì dùng tạm NV001)
            if (PhienDangNhap.TaiKhoanHienTai != null &&
                !string.IsNullOrWhiteSpace(PhienDangNhap.TaiKhoanHienTai.MaNhanVien))
            {
                maNhanVienDangXem = PhienDangNhap.TaiKhoanHienTai.MaNhanVien;
            }
            else
            {
                maNhanVienDangXem = "NV001";
            }

            TaiThongTinCaNhan();
            DatCheDoChinhSua(false);
        }

        // Tải dữ liệu mới nhất từ SQL qua tầng BLL
        private void TaiThongTinCaNhan()
        {
            try
            {
                thongTinHienTai = bLLThongTinCaNhan.layThongTinCaNhan(maNhanVienDangXem);
                if (thongTinHienTai == null)
                {
                    MessageBox.Show(
                        "Không tìm thấy thông tin cá nhân cho mã nhân viên '" + maNhanVienDangXem + "'!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    btnChinhSua.Enabled = false;
                    return;
                }

                HienThiLenForm(thongTinHienTai);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải thông tin cá nhân từ cơ sở dữ liệu QLCP.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Đổ dữ liệu DTO lên thẻ trái và các ô bên phải
        private void HienThiLenForm(DTOThongTinCaNhan tt)
        {
            if (tt == null) return;

            // Thẻ tóm tắt tài khoản bên trái
            lblAvatar.Text = LayChuCaiDau(tt.HoTen);
            lblHoTenCard.Text = tt.HoTen;
            lblVaiTroCard.Text = string.IsNullOrEmpty(tt.VaiTro) ? tt.ViTriCongViec : tt.VaiTro;
            lblMaTaiKhoan.Text = string.IsNullOrEmpty(tt.MaTaiKhoan) ? "(Chưa cấp)" : tt.MaTaiKhoan;
            lblTenDangNhap.Text = string.IsNullOrEmpty(tt.TenDangNhap) ? "(Chưa cấp)" : tt.TenDangNhap;
            lblTrangThai.Text = string.IsNullOrEmpty(tt.TrangThai) ? "Không xác định" : tt.TrangThai;

            lblTrangThai.ForeColor = string.Equals(tt.TrangThai, "Đang hoạt động", StringComparison.OrdinalIgnoreCase)
                ? Color.FromArgb(46, 125, 50)
                : Color.FromArgb(198, 40, 40);

            // Hồ sơ nhân viên bên phải
            txtMaNhanVien.Text = tt.MaNhanVien;
            txtViTriCongViec.Text = tt.ViTriCongViec;
            txtHoTen.Text = tt.HoTen;
            dtpNgaySinh.Value = tt.NgaySinh;

            if (!string.IsNullOrEmpty(tt.GioiTinh) && cboGioiTinh.Items.Contains(tt.GioiTinh))
            {
                cboGioiTinh.SelectedItem = tt.GioiTinh;
            }
            else
            {
                cboGioiTinh.SelectedIndex = -1;
            }

            txtSoDienThoai.Text = tt.SoDienThoai;
            txtDiaChi.Text = tt.DiaChi;
        }

        // Bật / tắt chế độ chỉnh sửa cho 5 ô được phép sửa
        private void DatCheDoChinhSua(bool dangSua)
        {
            txtHoTen.ReadOnly = !dangSua;
            txtSoDienThoai.ReadOnly = !dangSua;
            txtDiaChi.ReadOnly = !dangSua;
            dtpNgaySinh.Enabled = dangSua;
            cboGioiTinh.Enabled = dangSua;

            Color mauNen = dangSua ? Color.White : Color.FromArgb(245, 245, 245);
            txtHoTen.BackColor = mauNen;
            txtSoDienThoai.BackColor = mauNen;
            txtDiaChi.BackColor = mauNen;

            btnChinhSua.Enabled = !dangSua && thongTinHienTai != null;
            btnLuu.Enabled = dangSua;
            btnHuy.Enabled = dangSua;
        }

        // Lấy 2 chữ cái đầu từ Họ và Tên để hiện trong ô Avatar (VD: "Nguyễn Văn Minh" -> "NM")
        private string LayChuCaiDau(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                return "NV";

            string[] tu = hoTen.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tu.Length == 1)
                return tu[0].Substring(0, 1).ToUpper();

            return (tu[0].Substring(0, 1) + tu[tu.Length - 1].Substring(0, 1)).ToUpper();
        }

        // Nút Chỉnh sửa
        private void btnChinhSua_Click(object sender, EventArgs e)
        {
            DatCheDoChinhSua(true);
            txtHoTen.Focus();
            txtHoTen.SelectionStart = txtHoTen.Text.Length;
        }

        // Nút Lưu thay đổi
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                DTOThongTinCaNhan ttMoi = new DTOThongTinCaNhan();
                ttMoi.MaNhanVien = maNhanVienDangXem;
                ttMoi.HoTen = txtHoTen.Text;
                ttMoi.NgaySinh = dtpNgaySinh.Value.Date;
                ttMoi.GioiTinh = cboGioiTinh.SelectedItem == null ? "" : cboGioiTinh.SelectedItem.ToString();
                ttMoi.SoDienThoai = txtSoDienThoai.Text;
                ttMoi.DiaChi = txtDiaChi.Text;

                // Gọi tầng BLL kiểm tra toàn bộ quy tắc nghiệp vụ rồi mới UPDATE xuống SQL
                string loi = bLLThongTinCaNhan.capNhatThongTinCaNhan(ttMoi);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Thông tin chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Đồng bộ lại Họ tên trong phiên đăng nhập (nếu đang chạy qua frmDangNhap)
                if (PhienDangNhap.TaiKhoanHienTai != null)
                {
                    PhienDangNhap.TaiKhoanHienTai.HoTen = ttMoi.HoTen.Trim();
                }

                // Tải lại từ SQL để xác nhận dữ liệu mới nhất và khóa về chế độ xem
                TaiThongTinCaNhan();
                DatCheDoChinhSua(false);

                MessageBox.Show(
                    "Cập nhật thông tin cá nhân thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi lưu thông tin cá nhân.\nChi tiết: " + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Nút Hủy -> khôi phục lại dữ liệu ban đầu và thoát chế độ sửa
        private void btnHuy_Click(object sender, EventArgs e)
        {
            HienThiLenForm(thongTinHienTai);
            DatCheDoChinhSua(false);
        }
    }
}
