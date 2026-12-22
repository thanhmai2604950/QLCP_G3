using QLCP.DAL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;

namespace QLCP.BLL
{
    public class BLLTaiKhoan
    {
        // Khởi tạo đối tượng DAL để gọi xuống CSDL (BLL không chứa câu SQL hay MessageBox)
        DALTaiKhoan dALTaiKhoan = new DALTaiKhoan();

        // Hằng số khớp chính xác ràng buộc CHECK trong bảng TaiKhoan của database QLCP
        public const string TrangThaiHoatDong = "Đang hoạt động";
        public const string TrangThaiDaKhoa = "Đã khóa";

        public static readonly string[] DanhSachVaiTro =
        {
            "Quản lý",
            "Thu ngân",
            "Phục vụ",
            "Pha chế",
            "Nhân Viên Kho"
        };

        // 1. Lấy toàn bộ danh sách tài khoản để hiển thị lên DataGridView
        public List<DTOTaiKhoan> loadTaiKhoan()
        {
            return dALTaiKhoan.loadTaiKhoan();
        }

        // 2. Tìm kiếm theo tên đăng nhập, họ tên, mã TK hoặc vai trò (trống từ khóa -> tải lại tất cả)
        public List<DTOTaiKhoan> timTaiKhoan(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return dALTaiKhoan.loadTaiKhoan();
            }
            return dALTaiKhoan.timTaiKhoan(tuKhoa.Trim());
        }

        // 3. Lấy danh sách nhân viên chưa có tài khoản (đổ ComboBox khi tạo mới)
        public DataTable loadNhanVienChuaCoTaiKhoan()
        {
            return dALTaiKhoan.loadNhanVienChuaCoTaiKhoan();
        }

        // 4. Tự sinh mã tài khoản mới theo mẫu TK001, TK002, ..., TK009, TK010
        public string taoMaTaiKhoanMoi()
        {
            string maLonNhat = dALTaiKhoan.layMaTaiKhoanLonNhat();
            if (string.IsNullOrEmpty(maLonNhat) || maLonNhat.Length <= 2)
            {
                return "TK001";
            }

            string phanSo = maLonNhat.Substring(2);
            int soThuTu;
            if (int.TryParse(phanSo, out soThuTu))
            {
                return "TK" + (soThuTu + 1).ToString("D3");
            }

            return "TK001";
        }

        // 5. Nghiệp vụ nút "Tạo tài khoản"
        // Trả về null nếu thành công; trả về chuỗi thông báo lỗi nếu vi phạm nghiệp vụ
        public string taoTaiKhoan(string tenDangNhap, string matKhau, string vaiTro, string maNhanVien)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();
            vaiTro = (vaiTro ?? "").Trim();
            maNhanVien = (maNhanVien ?? "").Trim();

            // Kiểm tra nhân viên sở hữu (FK + UNIQUE)
            if (maNhanVien == "")
            {
                return "Vui lòng chọn nhân viên được cấp tài khoản!";
            }

            if (dALTaiKhoan.tonTaiMaNhanVien(maNhanVien))
            {
                return "Nhân viên này đã có tài khoản! Mỗi nhân viên chỉ được cấp 1 tài khoản.";
            }

            // Kiểm tra tên đăng nhập (NOT NULL + UNIQUE + VARCHAR(50))
            if (tenDangNhap == "")
            {
                return "Vui lòng nhập tên đăng nhập!";
            }

            if (tenDangNhap.Length < 3 || tenDangNhap.Length > 50)
            {
                return "Tên đăng nhập phải từ 3 đến 50 ký tự!";
            }

            if (!Regex.IsMatch(tenDangNhap, @"^[a-zA-Z0-9._-]+$"))
            {
                return "Tên đăng nhập chỉ được gồm chữ không dấu, số và dấu chấm/gạch ngang/gạch dưới (không có khoảng trắng)!";
            }

            if (dALTaiKhoan.tonTaiTenDangNhap(tenDangNhap))
            {
                return "Tên đăng nhập '" + tenDangNhap + "' đã tồn tại! Vui lòng chọn tên khác.";
            }

            // Nếu bỏ trống mật khẩu khi tạo -> tự gán mật khẩu mặc định "123456"
            if (string.IsNullOrEmpty(matKhau))
            {
                matKhau = BLLDangNhap.MatKhauMacDinh;
            }
            else if (matKhau.Length < 6)
            {
                return "Mật khẩu phải có ít nhất 6 ký tự!";
            }

            // Kiểm tra vai trò khớp ràng buộc CHECK trong SQL
            if (!DanhSachVaiTro.Contains(vaiTro))
            {
                return "Vai trò không hợp lệ! Vui lòng chọn 1 trong 5 vai trò của hệ thống.";
            }

            DTOTaiKhoan tkMoi = new DTOTaiKhoan();
            tkMoi.MaTaiKhoan = taoMaTaiKhoanMoi();
            tkMoi.TenDangNhap = tenDangNhap;
            tkMoi.MatKhau = BLLDangNhap.bamMatKhau(matKhau); // Băm SHA-256 trước khi chuyển xuống DAL
            tkMoi.VaiTro = vaiTro;
            tkMoi.TrangThai = TrangThaiHoatDong;
            tkMoi.MaNhanVien = maNhanVien;

            if (!dALTaiKhoan.taoTaiKhoan(tkMoi))
            {
                return "Không thể tạo tài khoản mới. Vui lòng thử lại!";
            }

            return null;
        }

        // 6. Nghiệp vụ nút "Khóa tài khoản"
        public string khoaTaiKhoan(string maTaiKhoan, string maTaiKhoanDangDangNhap)
        {
            maTaiKhoan = (maTaiKhoan ?? "").Trim();
            if (maTaiKhoan == "")
            {
                return "Vui lòng chọn một tài khoản trên danh sách để khóa!";
            }

            // Chặn Quản lý tự khóa chính tài khoản đang đăng nhập
            if (!string.IsNullOrEmpty(maTaiKhoanDangDangNhap) &&
                string.Equals(maTaiKhoan, maTaiKhoanDangDangNhap, StringComparison.OrdinalIgnoreCase))
            {
                return "Bạn không thể tự khóa tài khoản đang đăng nhập!";
            }

            DTOTaiKhoan tk = dALTaiKhoan.layTaiKhoanTheoMa(maTaiKhoan);
            if (tk == null)
            {
                return "Không tìm thấy tài khoản cần khóa!";
            }

            if (tk.TrangThai == TrangThaiDaKhoa)
            {
                return "Tài khoản '" + tk.TenDangNhap + "' hiện đang ở trạng thái Đã khóa!";
            }

            if (!dALTaiKhoan.capNhatTrangThai(maTaiKhoan, TrangThaiDaKhoa))
            {
                return "Khóa tài khoản thất bại!";
            }

            return null;
        }

        // 7. Nghiệp vụ nút "Mở khóa tài khoản"
        public string moKhoaTaiKhoan(string maTaiKhoan)
        {
            maTaiKhoan = (maTaiKhoan ?? "").Trim();
            if (maTaiKhoan == "")
            {
                return "Vui lòng chọn một tài khoản trên danh sách để mở khóa!";
            }

            DTOTaiKhoan tk = dALTaiKhoan.layTaiKhoanTheoMa(maTaiKhoan);
            if (tk == null)
            {
                return "Không tìm thấy tài khoản cần mở khóa!";
            }

            if (tk.TrangThai == TrangThaiHoatDong)
            {
                return "Tài khoản '" + tk.TenDangNhap + "' hiện đang hoạt động bình thường!";
            }

            if (!dALTaiKhoan.capNhatTrangThai(maTaiKhoan, TrangThaiHoatDong))
            {
                return "Mở khóa tài khoản thất bại!";
            }

            return null;
        }

        // 8. Nghiệp vụ nút "Đổi mật khẩu" (dành cho Quản lý cấp lại mật khẩu, không cần mật khẩu cũ)
        public string doiMatKhau(string maTaiKhoan, string matKhauMoi, string xacNhanMatKhau)
        {
            maTaiKhoan = (maTaiKhoan ?? "").Trim();
            if (maTaiKhoan == "")
            {
                return "Vui lòng chọn một tài khoản trên danh sách để đổi mật khẩu!";
            }

            if (string.IsNullOrEmpty(matKhauMoi))
            {
                return "Vui lòng nhập mật khẩu mới!";
            }

            if (matKhauMoi.Length < 6)
            {
                return "Mật khẩu mới phải có ít nhất 6 ký tự!";
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                return "Xác nhận mật khẩu mới không khớp!";
            }

            DTOTaiKhoan tk = dALTaiKhoan.layTaiKhoanTheoMa(maTaiKhoan);
            if (tk == null)
            {
                return "Không tìm thấy tài khoản cần đổi mật khẩu!";
            }

            string matKhauDaBam = BLLDangNhap.bamMatKhau(matKhauMoi);
            if (!dALTaiKhoan.capNhatMatKhau(maTaiKhoan, matKhauDaBam))
            {
                return "Đổi mật khẩu thất bại!";
            }

            return null;
        }

        // 9. Nghiệp vụ nút "Phân quyền" (thay đổi vai trò tài khoản)
        public string phanQuyen(string maTaiKhoan, string vaiTroMoi, string maTaiKhoanDangDangNhap)
        {
            maTaiKhoan = (maTaiKhoan ?? "").Trim();
            vaiTroMoi = (vaiTroMoi ?? "").Trim();

            if (maTaiKhoan == "")
            {
                return "Vui lòng chọn một tài khoản trên danh sách để phân quyền!";
            }

            if (!DanhSachVaiTro.Contains(vaiTroMoi))
            {
                return "Vai trò không hợp lệ! Vui lòng chọn 1 trong 5 vai trò của hệ thống.";
            }

            // Chặn Quản lý tự hạ vai trò chính mình để tránh mất quyền quản trị
            if (!string.IsNullOrEmpty(maTaiKhoanDangDangNhap) &&
                string.Equals(maTaiKhoan, maTaiKhoanDangDangNhap, StringComparison.OrdinalIgnoreCase) &&
                vaiTroMoi != "Quản lý")
            {
                return "Bạn không thể tự thay đổi vai trò của tài khoản Quản lý đang đăng nhập!";
            }

            DTOTaiKhoan tk = dALTaiKhoan.layTaiKhoanTheoMa(maTaiKhoan);
            if (tk == null)
            {
                return "Không tìm thấy tài khoản cần phân quyền!";
            }

            if (tk.VaiTro == vaiTroMoi)
            {
                return "Tài khoản '" + tk.TenDangNhap + "' hiện đã có vai trò '" + vaiTroMoi + "'!";
            }

            if (!dALTaiKhoan.capNhatVaiTro(maTaiKhoan, vaiTroMoi))
            {
                return "Cập nhật phân quyền thất bại!";
            }

            return null;
        }
    }
}

