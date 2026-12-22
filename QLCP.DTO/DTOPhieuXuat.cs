using System;

namespace QLCP.DTO
{
    public class DTOPhieuXuatKho
    {
        public string MaPhieuXuat { get; set; } = "";
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string LoaiXuat { get; set; } = "Xuất cho quầy pha chế";
        public string LyDo { get; set; } = "";
        public string TrangThai { get; set; } = "Chờ xác nhận";
        public string MaNhanVien { get; set; } = "";

        // Thuộc tính phụ lấy từ bảng NhanVien (JOIN) để hiển thị lên lưới
        public string TenNhanVien { get; set; } = "";

        public DTOPhieuXuatKho() { }

        public DTOPhieuXuatKho(string maPhieuXuat, DateTime ngayLap, string loaiXuat,
            string lyDo, string trangThai, string maNhanVien, string tenNhanVien = "")
        {
            MaPhieuXuat = maPhieuXuat;
            NgayLap = ngayLap;
            LoaiXuat = loaiXuat;
            LyDo = lyDo;
            TrangThai = trangThai;
            MaNhanVien = maNhanVien;
            TenNhanVien = tenNhanVien;
        }
    }
}