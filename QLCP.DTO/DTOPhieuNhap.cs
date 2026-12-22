using System;

namespace QLCP.DTO
{
    public class DTOPhieuNhapKho
    {
        public string MaPhieuNhap { get; set; } = "";
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string TrangThai { get; set; } = "Chờ xác nhận";
        public string MaNhanVien { get; set; } = "";

        // Thuộc tính phụ lấy từ bảng NhanVien (JOIN) để hiển thị tên nhân viên lên lưới cho dễ nhìn
        public string TenNhanVien { get; set; } = "";

        public DTOPhieuNhapKho() { }

        public DTOPhieuNhapKho(string maPhieuNhap, DateTime ngayLap, string trangThai, string maNhanVien, string tenNhanVien = "")
        {
            MaPhieuNhap = maPhieuNhap;
            NgayLap = ngayLap;
            TrangThai = trangThai;
            MaNhanVien = maNhanVien;
            TenNhanVien = tenNhanVien;
        }
    }
}

