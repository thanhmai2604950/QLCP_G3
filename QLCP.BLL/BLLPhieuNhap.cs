using QLCP.DAL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QLCP.BLL
{
    public class BLLPhieuNhapKho
    {
        DALPhieuNhapKho dALPhieuNhapKho = new DALPhieuNhapKho();

        // ============================================================
        // PHẦN 1: XỬ LÝ NGHIỆP VỤ PHIẾU NHẬP KHO (MASTER)
        // ============================================================

        // 1. Lấy toàn bộ danh sách phiếu nhập kho
        public List<DTOPhieuNhapKho> loadPhieuNhapKho()
        {
            return dALPhieuNhapKho.loadPhieuNhapKho();
        }

        // 2. Tìm kiếm phiếu nhập theo mã phiếu, mã/tên nhân viên hoặc trạng thái
        public List<DTOPhieuNhapKho> timPhieuNhapKho(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return dALPhieuNhapKho.loadPhieuNhapKho();
            }
            return dALPhieuNhapKho.timPhieuNhapKho(tuKhoa.Trim());
        }

        // 3. Lọc danh sách phiếu theo trạng thái ('Tất cả', 'Chờ xác nhận', 'Đã xác nhận')
        public List<DTOPhieuNhapKho> locTheoTrangThai(string trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai) || trangThai == "Tất cả")
            {
                return dALPhieuNhapKho.loadPhieuNhapKho();
            }
            return dALPhieuNhapKho.locTheoTrangThai(trangThai.Trim());
        }

        // 4. Lấy danh sách nhân viên để đổ vào ComboBox trên Form
        public DataTable loadNhanVien()
        {
            return dALPhieuNhapKho.loadNhanVien();
        }

        // 5. Tự sinh mã phiếu nhập mới theo chuẩn dữ liệu mẫu: PN + yyyyMMdd + 001 (VD: PN20261218001)
        public string taoMaPhieuNhapMoi(DateTime ngayLap)
        {
            string tienTo = "PN" + ngayLap.ToString("yyyyMMdd");
            string maLonNhat = dALPhieuNhapKho.layMaPhieuLonNhatTrongNgay(tienTo);

            if (string.IsNullOrEmpty(maLonNhat))
            {
                return tienTo + "001";
            }

            string phanSo = maLonNhat.Substring(tienTo.Length);
            if (int.TryParse(phanSo, out int soThuTu))
            {
                return tienTo + (soThuTu + 1).ToString("D3");
            }

            return tienTo + "001";
        }

        // 6. Thêm phiếu nhập kho mới (trả về null nếu thành công, ngược lại trả về thông báo lỗi)
        public string themPhieuNhapKho(DTOPhieuNhapKho pn)
        {
            if (pn == null)
            {
                return "Dữ liệu phiếu nhập không hợp lệ.";
            }

            pn.MaPhieuNhap = (pn.MaPhieuNhap ?? "").Trim();
            pn.MaNhanVien = (pn.MaNhanVien ?? "").Trim();

            if (pn.MaPhieuNhap == "")
            {
                return "Mã phiếu nhập không được để trống.";
            }

            if (pn.MaPhieuNhap.Length > 15)
            {
                return "Mã phiếu nhập tối đa 15 ký tự.";
            }

            if (pn.MaNhanVien == "")
            {
                return "Hãy chọn nhân viên lập phiếu.";
            }

            if (dALPhieuNhapKho.tonTaiMaPhieu(pn.MaPhieuNhap))
            {
                return "Mã phiếu nhập '" + pn.MaPhieuNhap + "' đã tồn tại.";
            }

            // Quy tắc nghiệp vụ: Phiếu mới tạo luôn bắt đầu ở trạng thái 'Chờ xác nhận'
            pn.TrangThai = "Chờ xác nhận";

            if (!dALPhieuNhapKho.themPhieuNhapKho(pn))
            {
                return "Không thể thêm phiếu nhập kho.";
            }

            return null;
        }

        // 7. Sửa thông tin phiếu nhập (ngày lập, nhân viên) - chỉ cho sửa khi 'Chờ xác nhận'
        public string suaPhieuNhapKho(DTOPhieuNhapKho pn)
        {
            if (pn == null)
            {
                return "Dữ liệu phiếu nhập không hợp lệ.";
            }

            pn.MaPhieuNhap = (pn.MaPhieuNhap ?? "").Trim();
            pn.MaNhanVien = (pn.MaNhanVien ?? "").Trim();

            if (pn.MaPhieuNhap == "")
            {
                return "Hãy chọn phiếu nhập cần sửa.";
            }

            if (pn.MaNhanVien == "")
            {
                return "Hãy chọn nhân viên lập phiếu.";
            }

            string trangThaiHienTai = dALPhieuNhapKho.layTrangThaiPhieu(pn.MaPhieuNhap);
            if (trangThaiHienTai == null)
            {
                return "Không tìm thấy phiếu nhập kho.";
            }

            if (trangThaiHienTai != "Chờ xác nhận")
            {
                return "Phiếu nhập đã xác nhận, không được phép sửa thông tin.";
            }

            if (!dALPhieuNhapKho.suaPhieuNhapKho(pn))
            {
                return "Không thể cập nhật phiếu nhập kho.";
            }

            return null;
        }

        // 8. Xóa phiếu nhập kho (xóa kèm chi tiết) - chỉ cho xóa khi 'Chờ xác nhận'
        public string xoaPhieuNhapKho(string maPhieuNhap)
        {
            maPhieuNhap = (maPhieuNhap ?? "").Trim();
            if (maPhieuNhap == "")
            {
                return "Hãy chọn phiếu nhập cần xóa.";
            }

            string trangThaiHienTai = dALPhieuNhapKho.layTrangThaiPhieu(maPhieuNhap);
            if (trangThaiHienTai == null)
            {
                return "Không tìm thấy phiếu nhập kho.";
            }

            if (trangThaiHienTai != "Chờ xác nhận")
            {
                return "Phiếu nhập đã xác nhận (đã cộng tồn kho), không được phép xóa.";
            }

            if (!dALPhieuNhapKho.xoaPhieuNhapKho(maPhieuNhap))
            {
                return "Không thể xóa phiếu nhập kho.";
            }

            return null;
        }

        // 9. Xác nhận phiếu nhập kho: bắt buộc có ít nhất 1 nguyên vật liệu, sau đó cộng vào SoLuongTon
        public string xacNhanPhieuNhap(string maPhieuNhap)
        {
            maPhieuNhap = (maPhieuNhap ?? "").Trim();
            if (maPhieuNhap == "")
            {
                return "Hãy chọn phiếu nhập cần xác nhận.";
            }

            string trangThaiHienTai = dALPhieuNhapKho.layTrangThaiPhieu(maPhieuNhap);
            if (trangThaiHienTai == null)
            {
                return "Không tìm thấy phiếu nhập kho.";
            }

            if (trangThaiHienTai == "Đã xác nhận")
            {
                return "Phiếu nhập này đã được xác nhận trước đó.";
            }

            List<DTOChiTietPhieuNhap> dsChiTiet = dALPhieuNhapKho.loadChiTietPhieuNhap(maPhieuNhap);
            if (dsChiTiet == null || dsChiTiet.Count == 0)
            {
                return "Phiếu nhập chưa có nguyên vật liệu nào! Hãy thêm ít nhất 1 chi tiết trước khi xác nhận.";
            }

            if (!dALPhieuNhapKho.xacNhanPhieuNhap(maPhieuNhap))
            {
                return "Xác nhận phiếu nhập thất bại.";
            }

            return null;
        }

        // ============================================================
        // PHẦN 2: XỬ LÝ NGHIỆP VỤ CHI TIẾT PHIẾU NHẬP (DETAIL)
        // ============================================================

        // 10. Lấy danh sách nguyên vật liệu trong 1 phiếu nhập cụ thể
        public List<DTOChiTietPhieuNhap> loadChiTietPhieuNhap(string maPhieuNhap)
        {
            if (string.IsNullOrWhiteSpace(maPhieuNhap))
            {
                return new List<DTOChiTietPhieuNhap>();
            }
            return dALPhieuNhapKho.loadChiTietPhieuNhap(maPhieuNhap.Trim());
        }

        // 11. Thêm 1 nguyên vật liệu vào phiếu nhập
        public string themChiTietPhieuNhap(DTOChiTietPhieuNhap ct)
        {
            if (ct == null)
            {
                return "Dữ liệu chi tiết không hợp lệ.";
            }

            ct.MaPhieuNhap = (ct.MaPhieuNhap ?? "").Trim();
            ct.MaNguyenVatLieu = (ct.MaNguyenVatLieu ?? "").Trim();

            string loiTrangThai = KiemTraPhieuChoXacNhan(ct.MaPhieuNhap);
            if (loiTrangThai != null)
            {
                return loiTrangThai;
            }

            if (ct.MaNguyenVatLieu == "")
            {
                return "Hãy chọn nguyên vật liệu cần nhập.";
            }

            if (ct.SoLuongNhap <= 0)
            {
                return "Số lượng nhập phải lớn hơn 0.";
            }

            if (dALPhieuNhapKho.tonTaiChiTiet(ct.MaPhieuNhap, ct.MaNguyenVatLieu))
            {
                return "Nguyên vật liệu này đã có trong phiếu nhập! Hãy chọn dòng đó và bấm Sửa số lượng.";
            }

            if (!dALPhieuNhapKho.themChiTietPhieuNhap(ct))
            {
                return "Không thể thêm chi tiết phiếu nhập.";
            }

            return null;
        }

        // 12. Sửa số lượng nhập của 1 nguyên vật liệu trong phiếu
        public string suaChiTietPhieuNhap(DTOChiTietPhieuNhap ct)
        {
            if (ct == null)
            {
                return "Dữ liệu chi tiết không hợp lệ.";
            }

            ct.MaPhieuNhap = (ct.MaPhieuNhap ?? "").Trim();
            ct.MaNguyenVatLieu = (ct.MaNguyenVatLieu ?? "").Trim();

            string loiTrangThai = KiemTraPhieuChoXacNhan(ct.MaPhieuNhap);
            if (loiTrangThai != null)
            {
                return loiTrangThai;
            }

            if (ct.MaNguyenVatLieu == "")
            {
                return "Hãy chọn nguyên vật liệu cần sửa trong chi tiết phiếu.";
            }

            if (ct.SoLuongNhap <= 0)
            {
                return "Số lượng nhập phải lớn hơn 0.";
            }

            if (!dALPhieuNhapKho.suaChiTietPhieuNhap(ct))
            {
                return "Không tìm thấy chi tiết để sửa.";
            }

            return null;
        }

        // 13. Xóa 1 nguyên vật liệu khỏi phiếu nhập
        public string xoaChiTietPhieuNhap(string maPhieuNhap, string maNguyenVatLieu)
        {
            maPhieuNhap = (maPhieuNhap ?? "").Trim();
            maNguyenVatLieu = (maNguyenVatLieu ?? "").Trim();

            string loiTrangThai = KiemTraPhieuChoXacNhan(maPhieuNhap);
            if (loiTrangThai != null)
            {
                return loiTrangThai;
            }

            if (maNguyenVatLieu == "")
            {
                return "Hãy chọn nguyên vật liệu cần xóa trong chi tiết phiếu.";
            }

            if (!dALPhieuNhapKho.xoaChiTietPhieuNhap(maPhieuNhap, maNguyenVatLieu))
            {
                return "Không tìm thấy chi tiết để xóa.";
            }

            return null;
        }

        // Hàm nội bộ dùng chung: kiểm tra phiếu có tồn tại và đang 'Chờ xác nhận' hay không
        private string KiemTraPhieuChoXacNhan(string maPhieuNhap)
        {
            if (maPhieuNhap == "")
            {
                return "Hãy chọn hoặc tạo một phiếu nhập kho trước.";
            }

            string trangThai = dALPhieuNhapKho.layTrangThaiPhieu(maPhieuNhap);
            if (trangThai == null)
            {
                return "Không tìm thấy phiếu nhập kho.";
            }

            if (trangThai != "Chờ xác nhận")
            {
                return "Phiếu nhập đã xác nhận, không thể thay đổi chi tiết.";
            }

            return null;
        }
    }
}

