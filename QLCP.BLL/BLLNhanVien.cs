using QLCP.DAL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace QLCP.BLL
{
    public class BLLNhanVien
    {
        // Khởi tạo đối tượng DAL để thao tác CSDL (BLL không chứa câu SQL hay MessageBox)
        DALNhanVien dALNhanVien = new DALNhanVien();

        public const string TatCaViTri = "Tất cả vị trí";

        public static readonly string[] DanhSachGioiTinh =
        {
            "Nam",
            "Nữ",
            "Khác"
        };

        // Khớp với dữ liệu mẫu và mô hình bảng NhanVien trong QLCP
        public static readonly string[] DanhSachViTri =
        {
            "Quản lý",
            "Thu ngân",
            "Phục vụ",
            "Pha chế",
            "Nhân viên kho"
        };

        // 1. Lấy toàn bộ danh sách nhân viên
        public List<DTONhanVien> loadNhanVien()
        {
            return dALNhanVien.loadNhanVien();
        }

        // 2. Tìm kiếm theo tên/SĐT/mã NV kết hợp lọc theo vị trí công việc
        public List<DTONhanVien> timVaLocNhanVien(string tuKhoa, string viTri)
        {
            tuKhoa = (tuKhoa ?? "").Trim();
            viTri = (viTri ?? "").Trim();

            if (string.Equals(viTri, TatCaViTri, StringComparison.OrdinalIgnoreCase))
            {
                viTri = "";
            }

            if (tuKhoa == "" && viTri == "")
            {
                return dALNhanVien.loadNhanVien();
            }

            return dALNhanVien.timVaLocNhanVien(tuKhoa, viTri);
        }

        // 3. Lấy thông tin 1 nhân viên theo mã
        public DTONhanVien layNhanVienTheoMa(string maNhanVien)
        {
            maNhanVien = (maNhanVien ?? "").Trim();
            if (maNhanVien == "") return null;
            return dALNhanVien.layNhanVienTheoMa(maNhanVien);
        }

        // 4. Tự sinh mã nhân viên mới theo mẫu NV001, NV002, ..., NV009, NV010
        public string taoMaNhanVienMoi()
        {
            string maLonNhat = dALNhanVien.layMaNhanVienLonNhat();
            if (string.IsNullOrEmpty(maLonNhat) || maLonNhat.Length <= 2)
            {
                return "NV001";
            }

            string phanSo = maLonNhat.Substring(2);
            int soThuTu;
            if (int.TryParse(phanSo, out soThuTu))
            {
                return "NV" + (soThuTu + 1).ToString("D3");
            }

            return "NV001";
        }

        // Hàm nội bộ kiểm tra toàn bộ quy tắc dữ liệu trước khi Thêm / Sửa
        private string kiemTraDuLieu(DTONhanVien nv, bool laThemMoi)
        {
            nv.HoTen = (nv.HoTen ?? "").Trim();
            nv.GioiTinh = (nv.GioiTinh ?? "").Trim();
            nv.SoDienThoai = (nv.SoDienThoai ?? "").Trim();
            nv.DiaChi = (nv.DiaChi ?? "").Trim();
            nv.ViTriCongViec = (nv.ViTriCongViec ?? "").Trim();

            // Kiểm tra Họ tên (NOT NULL, NVARCHAR(100))
            if (nv.HoTen == "")
            {
                return "Vui lòng nhập họ và tên nhân viên!";
            }

            if (nv.HoTen.Length > 100)
            {
                return "Họ và tên không được vượt quá 100 ký tự!";
            }

            // Kiểm tra Ngày sinh (NOT NULL, DATE, đủ tuổi lao động tối thiểu 16 tuổi)
            if (nv.NgaySinh.Date > DateTime.Today)
            {
                return "Ngày sinh không được lớn hơn ngày hiện tại!";
            }

            if (nv.NgaySinh.Date > DateTime.Today.AddYears(-16))
            {
                return "Nhân viên phải đủ từ 16 tuổi trở lên!";
            }

            if (nv.NgaySinh.Year < 1940)
            {
                return "Ngày sinh không hợp lệ!";
            }

            // Kiểm tra Giới tính (cho phép để trống, nếu nhập phải khớp CHECK)
            if (nv.GioiTinh != "" && !DanhSachGioiTinh.Contains(nv.GioiTinh))
            {
                return "Giới tính không hợp lệ! Vui lòng chọn Nam, Nữ hoặc Khác.";
            }

            // Kiểm tra Số điện thoại (NOT NULL, UNIQUE, 10 chữ số bắt đầu bằng 0)
            if (nv.SoDienThoai == "")
            {
                return "Vui lòng nhập số điện thoại!";
            }

            if (!Regex.IsMatch(nv.SoDienThoai, @"^0[0-9]{9}$"))
            {
                return "Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0!";
            }

            string maBoQua = laThemMoi ? "" : nv.MaNhanVien;
            if (dALNhanVien.tonTaiSoDienThoai(nv.SoDienThoai, maBoQua))
            {
                return "Số điện thoại '" + nv.SoDienThoai + "' đã được sử dụng cho nhân viên khác!";
            }

            // Kiểm tra Địa chỉ (cho phép NULL, tối đa 255 ký tự)
            if (nv.DiaChi.Length > 255)
            {
                return "Địa chỉ không được vượt quá 255 ký tự!";
            }

            // Kiểm tra Vị trí công việc (NOT NULL, thuộc 5 vị trí quy định)
            if (nv.ViTriCongViec == "")
            {
                return "Vui lòng chọn vị trí công việc!";
            }

            if (!DanhSachViTri.Contains(nv.ViTriCongViec))
            {
                return "Vị trí công việc không hợp lệ! Vui lòng chọn trong danh sách vị trí của quán.";
            }

            return null;
        }

        // 5. Chức năng nút "Thêm nhân viên"
        // Trả về null nếu thành công; trả về chuỗi thông báo lỗi nếu vi phạm nghiệp vụ
        public string themNhanVien(DTONhanVien nv)
        {
            if (nv == null)
            {
                return "Dữ liệu nhân viên không hợp lệ!";
            }

            nv.MaNhanVien = (nv.MaNhanVien ?? "").Trim().ToUpper();
            if (nv.MaNhanVien == "")
            {
                nv.MaNhanVien = taoMaNhanVienMoi();
            }

            if (nv.MaNhanVien.Length > 10)
            {
                return "Mã nhân viên không được vượt quá 10 ký tự!";
            }

            if (!Regex.IsMatch(nv.MaNhanVien, @"^[a-zA-Z0-9_-]+$"))
            {
                return "Mã nhân viên chỉ được chứa chữ không dấu và số (không có khoảng trắng)!";
            }

            if (dALNhanVien.tonTaiMaNhanVien(nv.MaNhanVien))
            {
                return "Mã nhân viên '" + nv.MaNhanVien + "' đã tồn tại!";
            }

            string loiDuLieu = kiemTraDuLieu(nv, true);
            if (loiDuLieu != null)
            {
                return loiDuLieu;
            }

            if (!dALNhanVien.themNhanVien(nv))
            {
                return "Không thể thêm nhân viên mới. Vui lòng thử lại!";
            }

            return null;
        }

        // 6. Chức năng nút "Sửa" (biểu tượng cây bút trên lưới)
        public string suaNhanVien(DTONhanVien nv)
        {
            if (nv == null)
            {
                return "Dữ liệu nhân viên không hợp lệ!";
            }

            nv.MaNhanVien = (nv.MaNhanVien ?? "").Trim();
            if (nv.MaNhanVien == "")
            {
                return "Vui lòng chọn nhân viên cần sửa!";
            }

            if (!dALNhanVien.tonTaiMaNhanVien(nv.MaNhanVien))
            {
                return "Không tìm thấy nhân viên có mã '" + nv.MaNhanVien + "'!";
            }

            string loiDuLieu = kiemTraDuLieu(nv, false);
            if (loiDuLieu != null)
            {
                return loiDuLieu;
            }

            if (!dALNhanVien.suaNhanVien(nv))
            {
                return "Cập nhật thông tin nhân viên thất bại!";
            }

            return null;
        }

        // 7. Chức năng nút "Xóa" (biểu tượng thùng rác trên lưới)
        public string xoaNhanVien(string maNhanVien)
        {
            maNhanVien = (maNhanVien ?? "").Trim();
            if (maNhanVien == "")
            {
                return "Vui lòng chọn nhân viên cần xóa!";
            }

            if (!dALNhanVien.tonTaiMaNhanVien(maNhanVien))
            {
                return "Không tìm thấy nhân viên cần xóa!";
            }

            if (dALNhanVien.daCoTaiKhoan(maNhanVien))
            {
                return "Không thể xóa nhân viên '" + maNhanVien + "' vì nhân viên đang có tài khoản đăng nhập! Hãy khóa tài khoản trong mục Quản lý tài khoản.";
            }

            if (dALNhanVien.daPhatSinhChungTu(maNhanVien))
            {
                return "Không thể xóa nhân viên '" + maNhanVien + "' vì đã phát sinh đơn hàng hoặc phiếu nhập/xuất kho trong hệ thống!";
            }

            if (!dALNhanVien.xoaNhanVien(maNhanVien))
            {
                return "Xóa nhân viên thất bại!";
            }

            return null;
        }
    }
}
