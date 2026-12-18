using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace QLCP.DTO
{
    public class DTODonHang
    {
        public string MaDonHang { get; set; } = "";
        public DateTime NgayTao { get; set; }
        public string HinhThuc { get; set; } = "Tại chỗ"; // "Tại chỗ" hoặc "Mang đi"
        public string MaBan { get; set; }
        public string TenBan { get; set; } = "";
        public string MaNhanVien { get; set; }
        public string MaHoiVien { get; set; }
        public string TenHoiVien { get; set; } = "";
        public string TrangThai { get; set; } = "Chưa thanh toán";
        public int TongTien { get; set; }
    }
}