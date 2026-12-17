using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCP.DTO
{
    public class DTONguyenVatLieu
    {
        public string MaNguyenVatLieu { get; set; } = "";
        public string TenNguyenVatLieu { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        public decimal SoLuongTon { get; set; }

        public DTONguyenVatLieu() { }

        public DTONguyenVatLieu(string maNguyenVatLieu, string tenNguyenVatLieu, string donViTinh, decimal soLuongTon)
        {
            MaNguyenVatLieu = maNguyenVatLieu;
            TenNguyenVatLieu = tenNguyenVatLieu;
            DonViTinh = donViTinh;
            SoLuongTon = soLuongTon;
        }
    }
}
