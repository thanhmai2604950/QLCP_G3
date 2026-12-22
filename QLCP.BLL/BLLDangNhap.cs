using QLCP.DAL;
using QLCP.DTO;
using System;
using System.Security.Cryptography;
using System.Text;

namespace QLCP.BLL
{
    public class BLLDangNhap
    {
        // Khởi tạo đối tượng DAL (theo đúng cấu trúc 3 tầng của giảng viên)
        DALDangNhap dALDangNhap = new DALDangNhap();

        // Hằng số khớp với database QLCP
        public const string MatKhauMacDinh = "123456";
        public const string TrangThaiHoatDong = "Đang hoạt động";
        public const string TrangThaiDaKhoa = "Đã khóa";

        /// <summary>
        /// Hàm băm mật khẩu một chiều bằng thuật toán SHA-256 (trả về chuỗi 64 ký tự hex chữ thường).
        /// Đặt static để cả frmDangNhap lẫn frmTaiKhoan (Quản lý tạo/đổi mật khẩu) đều dùng chung 1 chuẩn băm.
        /// Ví dụ: "123456" -> "8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92"
        /// </summary>
        public static string bamMatKhau(string matKhauGoc)
        {
            if (string.IsNullOrEmpty(matKhauGoc))
            {
                return "";
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] duLieuBytes = Encoding.UTF8.GetBytes(matKhauGoc);
                byte[] mangBam = sha256.ComputeHash(duLieuBytes);

                StringBuilder ketQua = new StringBuilder();
                for (int i = 0; i < mangBam.Length; i++)
                {
                    ketQua.Append(mangBam[i].ToString("x2"));
                }
                return ketQua.ToString();
            }
        }

        /// <summary>
        /// Kiểm tra thông tin đăng nhập của nhân viên.
        /// - Trả về null nếu đăng nhập thành công (thông tin tài khoản được gán vào biến out taiKhoanHopLe).
        /// - Trả về chuỗi thông báo lỗi nếu nhập thiếu, sai thông tin hoặc tài khoản đã bị khóa.
        /// </summary>
        public string kiemTraDangNhap(string tenDangNhap, string matKhau, out DTOTaiKhoan taiKhoanHopLe)
        {
            taiKhoanHopLe = null;

            tenDangNhap = (tenDangNhap ?? "").Trim();
            matKhau = matKhau ?? "";

            // 1. Kiểm tra dữ liệu đầu vào
            if (tenDangNhap == "")
            {
                return "Vui lòng nhập tên đăng nhập!";
            }

            if (matKhau == "")
            {
                return "Vui lòng nhập mật khẩu!";
            }

            // 2. Lấy tài khoản từ tầng DAL theo tên đăng nhập
            DTOTaiKhoan tk = dALDangNhap.layTaiKhoanTheoTenDangNhap(tenDangNhap);
            if (tk == null)
            {
                // Báo lỗi chung để không lộ tên đăng nhập nào có tồn tại trong hệ thống
                return "Tên đăng nhập hoặc mật khẩu không đúng!";
            }

            // 3. Băm mật khẩu người dùng vừa nhập rồi so sánh với chuỗi băm trong SQL
            string matKhauDaBam = bamMatKhau(matKhau);
            if (!string.Equals(tk.MatKhau, matKhauDaBam, StringComparison.OrdinalIgnoreCase))
            {
                return "Tên đăng nhập hoặc mật khẩu không đúng!";
            }

            // 4. Kiểm tra trạng thái hoạt động của tài khoản
            if (tk.TrangThai == TrangThaiDaKhoa)
            {
                return "Tài khoản này đã bị khóa. Vui lòng liên hệ Quản lý!";
            }

            // 5. Xóa chuỗi mật khẩu băm trước khi trả đối tượng lên tầng GUI để tăng bảo mật
            tk.MatKhau = "";
            taiKhoanHopLe = tk;
            return null;
        }
    }
}


