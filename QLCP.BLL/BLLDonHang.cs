using QLCP.DAL;
using QLCP.DTO;
using System;
using System.Collections.Generic;

namespace QLCP.BLL
{
    public class BLLDonHang
    {
        private readonly DALDonHang dalDonHang = new DALDonHang();

        public DTODonHang LayDonHangTheoMa(string maDonHang)
        {
            if (string.IsNullOrWhiteSpace(maDonHang)) return null;
            return dalDonHang.LayDonHangTheoMa(maDonHang);
        }

        public List<DTOChiTietDonHang> LayChiTietDonHang(string maDonHang)
        {
            if (string.IsNullOrWhiteSpace(maDonHang)) return new List<DTOChiTietDonHang>();
            return dalDonHang.LayChiTietDonHang(maDonHang);
        }

        public DTODonHang TaoDonHang(string hinhThuc, string maBan, string maNhanVien)
        {
            if (hinhThuc != "Tại chỗ" && hinhThuc != "Mang đi")
                throw new ArgumentException("Hình thức phục vụ không hợp lệ!");

            if (hinhThuc == "Tại chỗ" && string.IsNullOrWhiteSpace(maBan))
                throw new ArgumentException("Vui lòng chọn bàn cho đơn dùng tại chỗ!");

            if (string.IsNullOrWhiteSpace(maNhanVien))
                throw new ArgumentException("Thiếu mã nhân viên lập đơn! Khi test riêng frmDatMon, hãy truyền mã NV hợp lệ (VD: new frmDatMon(\"NV002\")).");

            DTODonHang dh = new DTODonHang
            {
                NgayTao = DateTime.Now,
                HinhThuc = hinhThuc,
                MaBan = hinhThuc == "Tại chỗ" ? maBan : null,
                MaNhanVien = maNhanVien.Trim(),
                TrangThai = "Chưa thanh toán",
                TongTien = 0
            };

            dalDonHang.TaoDonHang(dh);
            return dalDonHang.LayDonHangTheoMa(dh.MaDonHang) ?? dh;
        }

        public bool ThemMonVaoDon(string maDonHang, string maSanPham, int soLuong, string yeuCau)
        {
            if (string.IsNullOrWhiteSpace(maDonHang))
                throw new ArgumentException("Chưa có đơn hàng đang mở!");
            if (string.IsNullOrWhiteSpace(maSanPham))
                throw new ArgumentException("Vui lòng chọn đồ uống cần thêm!");
            if (soLuong < 1)
                throw new ArgumentException("Số lượng không hợp lệ, vui lòng nhập lại!");

            return dalDonHang.ThemMonVaoDon(maDonHang, maSanPham, soLuong, yeuCau);
        }

        public bool SuaMonTrongDon(string maCTDH, string maDonHang, int soLuong, string yeuCau)
        {
            if (string.IsNullOrWhiteSpace(maDonHang) || string.IsNullOrWhiteSpace(maCTDH))
                throw new ArgumentException("Dòng món cần sửa không hợp lệ!");
            if (soLuong < 1)
                throw new ArgumentException("Số lượng không hợp lệ, vui lòng nhập lại!");

            return dalDonHang.SuaMonTrongDon(maCTDH, maDonHang, soLuong, yeuCau);
        }

        public bool XoaMonKhoiDon(string maCTDH, string maDonHang)
        {
            if (string.IsNullOrWhiteSpace(maDonHang) || string.IsNullOrWhiteSpace(maCTDH))
                throw new ArgumentException("Dòng món cần xóa không hợp lệ!");

            return dalDonHang.XoaMonKhoiDon(maCTDH, maDonHang);
        }

        public bool GanHoiVien(string maDonHang, string maHoiVien)
        {
            if (string.IsNullOrWhiteSpace(maDonHang))
                throw new ArgumentException("Chưa có đơn hàng đang mở!");
            if (string.IsNullOrWhiteSpace(maHoiVien))
                throw new ArgumentException("Vui lòng chọn hội viên cần gắn!");

            return dalDonHang.GanHoiVien(maDonHang, maHoiVien);
        }

        public bool HuyDonHang(string maDonHang)
        {
            if (string.IsNullOrWhiteSpace(maDonHang))
                throw new ArgumentException("Chưa có đơn hàng để hủy!");

            return dalDonHang.HuyDonHang(maDonHang);
        }
    }
}