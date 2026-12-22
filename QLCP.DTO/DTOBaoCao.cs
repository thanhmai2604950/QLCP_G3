using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCP.DTO
{
    // Tên thuộc tính phải trùng tên Field trong các file RDLC tương ứng

    public class DTOBaoCaoDoanhThu
    {
        public DateTime Ngay { get; set; }
        public int SoDon { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class DTOBaoCaoSanPham
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string TenLoai { get; set; }
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class DTOBaoCaoKhungGio
    {
        public int Gio { get; set; }
        public string KhungGio { get; set; }
        public int SoDon { get; set; }
        public decimal TyLe { get; set; } // 0..1, RDLC định dạng %
    }

    public class DTOBaoCaoTonKho
    {
        public string MaNguyenVatLieu { get; set; }
        public string TenNguyenVatLieu { get; set; }
        public string DonViTinh { get; set; }
        public decimal SoLuongTon { get; set; }
    }

    public class DTOBaoCaoHoiVien
    {
        public string MaHoiVien { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public int SoLuotMua { get; set; }
        public decimal TongChiTieu { get; set; }
    }

    // Dùng nạp các ComboBox lọc (Ma rỗng = "Tất cả")
    public class DTOLuaChonBaoCao
    {
        public string Ma { get; set; }
        public string Ten { get; set; }
    }
}
