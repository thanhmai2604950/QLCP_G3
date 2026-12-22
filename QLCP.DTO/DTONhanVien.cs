using System;

namespace QLCP.DTO
{
    public class DTONhanVien
    {
        public string MaNhanVien { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; } = new DateTime(2000, 1, 1);
        public string GioiTinh { get; set; } = "Nam";
        public string SoDienThoai { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string ViTriCongViec { get; set; } = "";

        public DTONhanVien() { }

        public DTONhanVien(string maNhanVien, string hoTen, DateTime ngaySinh,
                           string gioiTinh, string soDienThoai, string diaChi, string viTriCongViec)
        {
            MaNhanVien = maNhanVien;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            SoDienThoai = soDienThoai;
            DiaChi = diaChi;
            ViTriCongViec = viTriCongViec;
        }
    }
}
