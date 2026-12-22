namespace QLCP.DTO
{
    public class DTOChiTietPhieuXuat
    {
        public string MaPhieuXuat { get; set; } = "";
        public string MaNguyenVatLieu { get; set; } = "";
        public decimal SoLuongXuat { get; set; }

        // Thuộc tính phụ lấy từ bảng NguyenVatLieu (JOIN) để hiển thị lên lưới
        public string TenNguyenVatLieu { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public decimal SoLuongTon { get; set; }

        public DTOChiTietPhieuXuat() { }

        public DTOChiTietPhieuXuat(string maPhieuXuat, string maNguyenVatLieu, decimal soLuongXuat,
            string tenNguyenVatLieu = "", string donViTinh = "", decimal soLuongTon = 0)
        {
            MaPhieuXuat = maPhieuXuat;
            MaNguyenVatLieu = maNguyenVatLieu;
            SoLuongXuat = soLuongXuat;
            TenNguyenVatLieu = tenNguyenVatLieu;
            DonViTinh = donViTinh;
            SoLuongTon = soLuongTon;
        }
    }
}