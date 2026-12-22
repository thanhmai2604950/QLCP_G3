using System;
using System.Collections.Generic;
using System.Linq;
using QLCP.DAL;
using QLCP.DTO;

namespace QLCP.BLL
{
    public class BLLBaoCao
    {
        private readonly DALBaoCao dal = new DALBaoCao();

        private static void KiemTraNgay(DateTime tu, DateTime den)
        {
            if (tu.Date > den.Date)
                throw new ArgumentException("Khoảng ngày không hợp lệ: Từ ngày phải nhỏ hơn hoặc bằng Đến ngày.");
        }

        public List<DTOBaoCaoDoanhThu> DoanhThu(DateTime tu, DateTime den)
        {
            KiemTraNgay(tu, den);
            return dal.DoanhThu(tu, den);
        }

        public List<DTOBaoCaoSanPham> SanPhamBanChay(DateTime tu, DateTime den, string maLoai)
        {
            KiemTraNgay(tu, den);
            return dal.SanPhamBanChay(tu, den, maLoai);
        }

        public List<DTOBaoCaoKhungGio> DonTheoKhungGio(DateTime tu, DateTime den)
        {
            KiemTraNgay(tu, den);
            List<DTOBaoCaoKhungGio> ds = dal.DonTheoKhungGio(tu, den);
            int tong = ds.Sum(x => x.SoDon);
            foreach (var x in ds)
            {
                x.KhungGio = string.Format("{0:00}:00 - {1:00}:00", x.Gio, x.Gio + 1);
                x.TyLe = tong == 0 ? 0m : (decimal)x.SoDon / tong;
            }
            return ds;
        }

        public List<DTOBaoCaoTonKho> TonKho(string maNguyenVatLieu)
        {
            return dal.TonKho(maNguyenVatLieu);
        }

        public List<DTOBaoCaoHoiVien> LuotMuaHoiVien(DateTime tu, DateTime den, string maHoiVien)
        {
            KiemTraNgay(tu, den);
            return dal.LuotMuaHoiVien(tu, den, maHoiVien);
        }

        // Thêm mục "Tất cả" (Ma rỗng) lên đầu danh sách
        private static List<DTOLuaChonBaoCao> ThemTatCa(List<DTOLuaChonBaoCao> ds)
        {
            ds.Insert(0, new DTOLuaChonBaoCao { Ma = "", Ten = "-- Tất cả --" });
            return ds;
        }

        public List<DTOLuaChonBaoCao> DanhSachLoaiSanPham() { return ThemTatCa(dal.DanhSachLoaiSanPham()); }
        public List<DTOLuaChonBaoCao> DanhSachNguyenVatLieu() { return ThemTatCa(dal.DanhSachNguyenVatLieu()); }
        public List<DTOLuaChonBaoCao> DanhSachHoiVien() { return ThemTatCa(dal.DanhSachHoiVien()); }
    }
}