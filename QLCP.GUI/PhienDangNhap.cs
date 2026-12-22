using QLCP.DTO;

namespace QLCP.GUI
{
    public static class PhienDangNhap
    {
        // Lưu thông tin tài khoản đang đăng nhập hiện tại
        public static DTOTaiKhoan TaiKhoanHienTai { get; set; }

        public static bool DaDangNhap
        {
            get { return TaiKhoanHienTai != null; }
        }

        // Gọi khi người dùng bấm Đăng xuất
        public static void DangXuat()
        {
            TaiKhoanHienTai = null;
        }
    }
}

