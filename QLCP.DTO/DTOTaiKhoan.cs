namespace QLCP.DTO
{
    public class DTOTaiKhoan
    {
        public string MaTaiKhoan { get; set; } = "";
        public string TenDangNhap { get; set; } = "";
        public string MatKhau { get; set; } = "";
        public string VaiTro { get; set; } = "";
        public string TrangThai { get; set; } = "Đang hoạt động";
        public string MaNhanVien { get; set; } = "";
        public string HoTen { get; set; } = "";

        public DTOTaiKhoan() { }

        public DTOTaiKhoan(string maTaiKhoan, string tenDangNhap, string matKhau,
                           string vaiTro, string trangThai, string maNhanVien, string hoTen = "")
        {
            MaTaiKhoan = maTaiKhoan;
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            VaiTro = vaiTro;
            TrangThai = trangThai;
            MaNhanVien = maNhanVien;
            HoTen = hoTen;
        }
    }
}
//

