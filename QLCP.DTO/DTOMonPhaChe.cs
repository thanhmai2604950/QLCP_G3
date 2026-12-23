using System;

namespace QLCP.DTO
{
    // Tên thuộc tính phải trùng DataPropertyName của các cột trong dgvPhaChe
    public class DTOMonPhaChe
    {
        public string MaChiTiet { get; set; }
        public string MaDonHang { get; set; }
        public string TenBan { get; set; }
        public DateTime ThoiDiemTao { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuong { get; set; }
        public string YeuCauTuyChinh { get; set; }
        public string TrangThai { get; set; }
    }
}