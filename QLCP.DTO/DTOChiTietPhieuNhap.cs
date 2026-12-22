namespace QLCP.DTO
{
    public class DTOChiTietPhieuNhap
    {
        public string MaPhieuNhap { get; set; } = "";
        public string MaNguyenVatLieu { get; set; } = "";
        public decimal SoLuongNhap { get; set; }

        // Thuộc tính phụ lấy từ bảng NguyenVatLieu (JOIN) để hiển thị tên và đơn vị tính lên lưới
        public string TenNguyenVatLieu { get; set; } = "";
        public string DonViTinh { get; set; } = "";

        public DTOChiTietPhieuNhap() { }

        public DTOChiTietPhieuNhap(string maPhieuNhap, string maNguyenVatLieu, decimal soLuongNhap,
            string tenNguyenVatLieu = "", string donViTinh = "")
        {
            MaPhieuNhap = maPhieuNhap;
            MaNguyenVatLieu = maNguyenVatLieu;
            SoLuongNhap = soLuongNhap;
            TenNguyenVatLieu = tenNguyenVatLieu;
            DonViTinh = donViTinh;
        }
    }
}

