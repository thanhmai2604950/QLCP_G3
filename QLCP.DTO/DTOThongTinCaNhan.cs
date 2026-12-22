using System;

namespace QLCP.DTO
{
    public class DTOThongTinCaNhan
    {
        // Thông tin từ bảng NhanVien
        public string MaNhanVien { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; } = DateTime.Today;
        public string GioiTinh { get; set; } = "";
        public string SoDienThoai { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string ViTriCongViec { get; set; } = "";

        // Thông tin tài khoản đi kèm từ bảng TaiKhoan (chỉ để hiển thị, không cho nhân viên tự sửa)
        public string MaTaiKhoan { get; set; } = "";
        public string TenDangNhap { get; set; } = "";
        public string VaiTro { get; set; } = "";
        public string TrangThai { get; set; } = "";

        public DTOThongTinCaNhan() { }

        public DTOThongTinCaNhan(string maNhanVien, string hoTen, DateTime ngaySinh,
            string gioiTinh, string soDienThoai, string diaChi, string viTriCongViec,
            string maTaiKhoan = "", string tenDangNhap = "", string vaiTro = "", string trangThai = "")
        {
            MaNhanVien = maNhanVien;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            SoDienThoai = soDienThoai;
            DiaChi = diaChi;
            ViTriCongViec = viTriCongViec;
            MaTaiKhoan = maTaiKhoan;
            TenDangNhap = tenDangNhap;
            VaiTro = vaiTro;
            TrangThai = trangThai;
        }
    }
}
