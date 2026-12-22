using QLCP.DAL;
using QLCP.DTO;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace QLCP.BLL
{
    public class BLLThongTinCaNhan
    {
        // Khởi tạo đối tượng DAL để gọi các hàm thao tác CSDL (BLL không viết câu SQL hay MessageBox)
        DALThongTinCaNhan dALThongTinCaNhan = new DALThongTinCaNhan();

        // Danh sách giới tính khớp chính xác ràng buộc CK_NhanVien_GioiTinh trong SQL QLCP
        public static readonly string[] DanhSachGioiTinh = { "Nam", "Nữ", "Khác" };

        // 1. Lấy đầy đủ thông tin cá nhân + thông tin tài khoản theo MaNhanVien đang đăng nhập
        public DTOThongTinCaNhan layThongTinCaNhan(string maNhanVien)
        {
            if (string.IsNullOrWhiteSpace(maNhanVien))
            {
                return null;
            }

            return dALThongTinCaNhan.layThongTinCaNhan(maNhanVien.Trim());
        }

        // 2. Cập nhật thông tin cá nhân (chỉ cho sửa HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi)
        // Trả về null nếu cập nhật thành công; trả về chuỗi thông báo lỗi nếu vi phạm nghiệp vụ
        public string capNhatThongTinCaNhan(DTOThongTinCaNhan tt)
        {
            if (tt == null)
            {
                return "Dữ liệu thông tin cá nhân không hợp lệ!";
            }

            // Chuẩn hóa khoảng trắng đầu/cuối trước khi kiểm tra
            tt.MaNhanVien = (tt.MaNhanVien ?? "").Trim();
            tt.HoTen = (tt.HoTen ?? "").Trim();
            tt.GioiTinh = (tt.GioiTinh ?? "").Trim();
            tt.SoDienThoai = (tt.SoDienThoai ?? "").Trim();
            tt.DiaChi = (tt.DiaChi ?? "").Trim();

            // Kiểm tra mã nhân viên
            if (tt.MaNhanVien == "")
            {
                return "Không xác định được mã nhân viên đang đăng nhập!";
            }

            // Kiểm tra họ tên (NOT NULL, NVARCHAR(100))
            if (tt.HoTen == "")
            {
                return "Họ tên không được để trống!";
            }

            if (tt.HoTen.Length > 100)
            {
                return "Họ tên tối đa 100 ký tự!";
            }

            // Kiểm tra ngày sinh (NOT NULL, DATE)
            if (tt.NgaySinh.Date >= DateTime.Today)
            {
                return "Ngày sinh phải nhỏ hơn ngày hiện tại!";
            }

            int tuoi = DateTime.Today.Year - tt.NgaySinh.Year;
            if (tt.NgaySinh.Date > DateTime.Today.AddYears(-tuoi))
            {
                tuoi--;
            }

            if (tuoi < 15 || tuoi > 100)
            {
                return "Ngày sinh không hợp lệ (nhân viên phải từ 15 tuổi trở lên)!";
            }

            // Kiểm tra giới tính (CHECK: Nam / Nữ / Khác; SQL cho phép NULL nên bỏ trống vẫn hợp lệ)
            if (tt.GioiTinh != "" && !DanhSachGioiTinh.Contains(tt.GioiTinh))
            {
                return "Giới tính chỉ được chọn Nam, Nữ hoặc Khác!";
            }

            // Kiểm tra số điện thoại (NOT NULL, VARCHAR(10), UNIQUE)
            if (tt.SoDienThoai == "")
            {
                return "Số điện thoại không được để trống!";
            }

            if (!Regex.IsMatch(tt.SoDienThoai, @"^0\d{9}$"))
            {
                return "Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0!";
            }

            if (dALThongTinCaNhan.tonTaiSoDienThoai(tt.SoDienThoai, tt.MaNhanVien))
            {
                return "Số điện thoại '" + tt.SoDienThoai + "' đã được sử dụng bởi nhân viên khác!";
            }

            // Kiểm tra địa chỉ (NULL được phép, NVARCHAR(255))
            if (tt.DiaChi.Length > 255)
            {
                return "Địa chỉ tối đa 255 ký tự!";
            }

            // Đạt toàn bộ quy tắc nghiệp vụ -> gọi DAL thực hiện UPDATE xuống SQL
            if (!dALThongTinCaNhan.capNhatThongTinCaNhan(tt))
            {
                return "Cập nhật thông tin cá nhân thất bại! Vui lòng thử lại.";
            }

            return null;
        }
    }
}
