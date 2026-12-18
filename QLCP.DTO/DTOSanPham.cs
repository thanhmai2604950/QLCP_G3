namespace QLCP.DTO
{
    public class DTOSanPham
    {
        public string MaSanPham { get; set; } = "";
        public string TenSanPham { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public int GiaBan { get; set; }
        public string MoTa { get; set; } = "";
        public string TrangThai { get; set; } = "Đang kinh doanh";
        public string MaLoai { get; set; } = "";
    }
}