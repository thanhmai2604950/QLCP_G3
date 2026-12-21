using System;
using System.Collections.Generic;

namespace QLCP.DTO
{
    public class DTODonHangChoThanhToan
    {
        public string MaDonHang { get; set; }
        public string HinhThucPhucVu { get; set; }
        public string TrangThai { get; set; }
        public DateTime ThoiDiemTao { get; set; }
        public decimal TongTien { get; set; }
        public int SoDongMon { get; set; }

        public string MaBan { get; set; }
        public string TenBan { get; set; }

        public string MaHoiVien { get; set; }
        public string TenHoiVien { get; set; }
        public string SdtHoiVien { get; set; }
        public int DiemHienTai { get; set; }

        public string MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }

        public string TenBanHienThi
        {
            get
            {
                if (string.Equals(HinhThucPhucVu, "Mang đi", StringComparison.OrdinalIgnoreCase))
                {
                    return "Mang đi";
                }
                return string.IsNullOrEmpty(TenBan) ? (MaBan ?? "-") : TenBan;
            }
        }
    }

    public class DTOThanhToan
    {
        public string MaGiaoDich { get; set; }
        public string MaDonHang { get; set; }
        public decimal SoTien { get; set; }
        public string PhuongThuc { get; set; }
        public DateTime ThoiDiemThanhToan { get; set; }
    }

    public class DTOThanhToanTienMat : DTOThanhToan
    {
        public decimal SoTienKhachDua { get; set; }

        public decimal TienTraLai
        {
            get { return SoTienKhachDua - SoTien; }
        }
    }

    public class DTOThanhToanDienTu : DTOThanhToan
    {
        public string MaThamChieu { get; set; }
        public string TenDichVu { get; set; }
    }

    public class DTOHoaDon
    {
        public string MaHoaDon { get; set; }
        public DateTime ThoiDiemLap { get; set; }
        public decimal TongTien { get; set; }
        public string MaDonHang { get; set; }
    }

    public class DTOYeuCauThanhToan
    {
        public string MaDonHang { get; set; }
        public string PhuongThuc { get; set; } // "Tiền mặt" hoặc "Điện tử"
        public decimal SoTienKhachDua { get; set; }
        public string TenDichVu { get; set; }
        public string MaThamChieu { get; set; }
        public bool GiaLapThatBai { get; set; }
    }

    public class DTOKetQuaDichVuDienTu
    {
        public bool ThanhCong { get; set; }
        public string TenDichVu { get; set; }
        public string MaThamChieu { get; set; }
        public string ThongBao { get; set; }
    }

    public class DTOKetQuaThanhToan
    {
        public bool ThanhCong { get; set; }
        public string ThongBao { get; set; }

        public DTODonHangChoThanhToan DonHang { get; set; }
        public List<DTOChiTietDonHang> ChiTietDonHang { get; set; }
        public DTOThanhToan ThanhToan { get; set; }
        public DTOHoaDon HoaDon { get; set; }

        public decimal TienKhachDua { get; set; }
        public decimal TienTraLai { get; set; }
        public string TenDichVu { get; set; }
        public string MaThamChieu { get; set; }

        public int DiemCong { get; set; }
        public int DiemSauKhiCong { get; set; }

        public DTOKetQuaThanhToan()
        {
            ChiTietDonHang = new List<DTOChiTietDonHang>();
        }
    }
}



