using System;

namespace QLCP.DTO
{
    // Một dòng trong danh sách tra cứu, đồng thời là phần đầu của hóa đơn in
    public class DTOHoaDonIn
    {
        public string MaHoaDon { get; set; }
        public DateTime ThoiDiemLap { get; set; }
        public decimal TongTien { get; set; }
        public string MaDonHang { get; set; }
        public string HinhThucPhucVu { get; set; }
        public string TenBan { get; set; }
        public string TenNhanVien { get; set; }
        public string TenHoiVien { get; set; }
        public string PhuongThuc { get; set; }
        public decimal? SoTienKhachDua { get; set; }
        public string TenDichVu { get; set; }
        public string MaThamChieu { get; set; }
    }

    // Một dòng món trên hóa đơn (nguồn của DataSet dsChiTiet trong RDLC)
    public class DTODongHoaDon
    {
        public string TenMon { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get { return SoLuong * DonGia; } }
    }
}