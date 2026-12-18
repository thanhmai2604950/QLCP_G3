using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCP.DTO
{
    public class DTOChiTietDonHang
    {
        public string MaCTDH { get; set; } = "";
        public int STT { get; set; }
        public string MaDonHang { get; set; } = "";
        public string MaSanPham { get; set; } = "";
        public string TenSanPham { get; set; } = "";
        public int SoLuong { get; set; }
        public int DonGia { get; set; }
        public int ThanhTien
        {
            get { return SoLuong * DonGia; }
        }
        public string YeuCau { get; set; } = "";
        public string TrangThai { get; set; } = "Chờ pha chế";
    }
}
