using QLCP.DAL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace QLCP.BLL
{
    public class BLLHoiVien
    {
        private DALHoiVien dal = new DALHoiVien();

        public List<DTOHoiVien> LayDanhSach(string tuKhoa)
        {
            return dal.LayDanhSach((tuKhoa ?? "").Trim());
        }

        public DTOHoiVien LayTheoMa(string ma)
        {
            return dal.LayTheoMa(ma);
        }

        // Trả về chuỗi lỗi, hoặc null nếu hợp lệ
        private string KiemTra(DTOHoiVien hv)
        {
            if (string.IsNullOrWhiteSpace(hv.HoTen))
                return "Họ tên không được để trống.";
            if (string.IsNullOrWhiteSpace(hv.SoDienThoai))
                return "Số điện thoại không được để trống.";
            if (!Regex.IsMatch(hv.SoDienThoai, @"^0\d{9}$"))
                return "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.";
            if (dal.SDTDaTonTai(hv.SoDienThoai, hv.MaHoiVien))
                return "Số điện thoại đã tồn tại (có thể thuộc hội viên khác hoặc hội viên đã xóa).";
            return null;
        }

        private void ChuanHoa(DTOHoiVien hv)
        {
            hv.HoTen = (hv.HoTen ?? "").Trim();
            hv.SoDienThoai = (hv.SoDienThoai ?? "").Trim();
            hv.ThongTinLienHe = string.IsNullOrWhiteSpace(hv.ThongTinLienHe)
                ? null : hv.ThongTinLienHe.Trim();
        }

        public string Them(DTOHoiVien hv)
        {
            ChuanHoa(hv);
            hv.MaHoiVien = "";                 // chưa có mã nên không loại trừ ai khi check trùng SĐT
            string loi = KiemTra(hv);
            if (loi != null) return loi;

            hv.MaHoiVien = dal.SinhMaMoi();    // mã tự sinh
            return dal.Them(hv) ? null : "Không thêm được hội viên.";
        }

        public string Sua(DTOHoiVien hv)
        {
            ChuanHoa(hv);
            if (string.IsNullOrEmpty(hv.MaHoiVien))
                return "Chưa chọn hội viên cần sửa.";
            string loi = KiemTra(hv);
            if (loi != null) return loi;

            return dal.Sua(hv) ? null : "Không sửa được (hội viên không còn tồn tại).";
        }

        public string Xoa(string ma)
        {
            if (string.IsNullOrEmpty(ma))
                return "Chưa chọn hội viên cần xóa.";
            return dal.Xoa(ma) ? null : "Không xóa được hội viên.";
        }
    }
}
