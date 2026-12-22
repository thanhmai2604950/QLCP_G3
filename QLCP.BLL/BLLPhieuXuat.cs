using QLCP.DAL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace QLCP.BLL
{
    public class BLLPhieuXuatKho
    {
        DALPhieuXuatKho dALPhieuXuatKho = new DALPhieuXuatKho();

        // Hằng số khớp chính xác ràng buộc CHECK của bảng PhieuXuatKho trong SQL QLCP
        public const string LoaiXuatPhaChe = "Xuất cho quầy pha chế";
        public const string LoaiXuatHuy = "Xuất hủy";
        public const string TrangThaiChoXacNhan = "Chờ xác nhận";
        public const string TrangThaiDaXacNhan = "Đã xác nhận";

        // ============================================================
        // PHẦN 1: XỬ LÝ NGHIỆP VỤ PHIẾU XUẤT KHO (MASTER)
        // ============================================================

        // 1. Lấy toàn bộ danh sách phiếu xuất kho
        public List<DTOPhieuXuatKho> loadPhieuXuatKho()
        {
            return dALPhieuXuatKho.loadPhieuXuatKho();
        }

        // 2. Tìm kiếm phiếu xuất theo mã phiếu, mã/tên nhân viên, loại xuất, lý do hoặc trạng thái
        public List<DTOPhieuXuatKho> timPhieuXuatKho(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return dALPhieuXuatKho.loadPhieuXuatKho();
            }
            return dALPhieuXuatKho.timPhieuXuatKho(tuKhoa.Trim());
        }

        // 3. Lọc theo Trạng thái và Loại xuất ('Tất cả' = bỏ qua điều kiện lọc đó)
        public List<DTOPhieuXuatKho> locPhieuXuatKho(string trangThai, string loaiXuat)
        {
            string tt = (trangThai ?? "").Trim();
            string lx = (loaiXuat ?? "").Trim();

            if (tt == "Tất cả") tt = "";
            if (lx == "Tất cả") lx = "";

            if (tt == "" && lx == "")
            {
                return dALPhieuXuatKho.loadPhieuXuatKho();
            }
            return dALPhieuXuatKho.locPhieuXuatKho(tt, lx);
        }

        // 4. Lấy danh sách nhân viên đổ vào ComboBox
        public DataTable loadNhanVien()
        {
            return dALPhieuXuatKho.loadNhanVien();
        }

        // 5. Tự sinh mã phiếu xuất mới theo chuẩn dữ liệu mẫu: PX + yyyyMMdd + 001 (VD: PX20261222001)
        public string taoMaPhieuXuatMoi(DateTime ngayLap)
        {
            string tienTo = "PX" + ngayLap.ToString("yyyyMMdd");
            string maLonNhat = dALPhieuXuatKho.layMaPhieuLonNhatTrongNgay(tienTo);

            if (string.IsNullOrEmpty(maLonNhat) || maLonNhat.Length <= tienTo.Length)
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

        // 6. Thêm phiếu xuất kho mới (trả về null nếu thành công, ngược lại trả về thông báo lỗi)
        public string themPhieuXuatKho(DTOPhieuXuatKho px)
        {
            if (px == null)
            {
                return "Dữ liệu phiếu xuất không hợp lệ.";
            }

            px.MaPhieuXuat = (px.MaPhieuXuat ?? "").Trim();
            px.LoaiXuat = (px.LoaiXuat ?? "").Trim();
            px.LyDo = (px.LyDo ?? "").Trim();
            px.MaNhanVien = (px.MaNhanVien ?? "").Trim();

            if (px.MaPhieuXuat == "")
            {
                return "Mã phiếu xuất không được để trống.";
            }
            if (px.MaPhieuXuat.Length > 15)
            {
                return "Mã phiếu xuất tối đa 15 ký tự.";
            }

            string loiThongTin = KiemTraThongTinPhieu(px);
            if (loiThongTin != null)
            {
                return loiThongTin;
            }

            if (dALPhieuXuatKho.tonTaiMaPhieu(px.MaPhieuXuat))
            {
                return "Mã phiếu xuất '" + px.MaPhieuXuat + "' đã tồn tại.";
            }

            // Quy tắc nghiệp vụ: Phiếu mới tạo luôn bắt đầu ở trạng thái 'Chờ xác nhận'
            px.TrangThai = TrangThaiChoXacNhan;

            if (!dALPhieuXuatKho.themPhieuXuatKho(px))
            {
                return "Không thể thêm phiếu xuất kho.";
            }

            return null;
        }

        // 7. Sửa thông tin phiếu xuất - chỉ cho sửa khi đang 'Chờ xác nhận'
        public string suaPhieuXuatKho(DTOPhieuXuatKho px)
        {
            if (px == null)
            {
                return "Dữ liệu phiếu xuất không hợp lệ.";
            }

            px.MaPhieuXuat = (px.MaPhieuXuat ?? "").Trim();
            px.LoaiXuat = (px.LoaiXuat ?? "").Trim();
            px.LyDo = (px.LyDo ?? "").Trim();
            px.MaNhanVien = (px.MaNhanVien ?? "").Trim();

            if (px.MaPhieuXuat == "")
            {
                return "Hãy chọn phiếu xuất cần sửa.";
            }

            string trangThaiHienTai = dALPhieuXuatKho.layTrangThaiPhieu(px.MaPhieuXuat);
            if (trangThaiHienTai == null)
            {
                return "Không tìm thấy phiếu xuất kho.";
            }
            if (trangThaiHienTai != TrangThaiChoXacNhan)
            {
                return "Phiếu xuất đã xác nhận, không được phép sửa thông tin.";
            }

            string loiThongTin = KiemTraThongTinPhieu(px);
            if (loiThongTin != null)
            {
                return loiThongTin;
            }

            if (!dALPhieuXuatKho.suaPhieuXuatKho(px))
            {
                return "Không thể cập nhật phiếu xuất kho.";
            }

            return null;
        }

        // 8. Xóa phiếu xuất kho (xóa kèm chi tiết) - chỉ cho xóa khi đang 'Chờ xác nhận'
        public string xoaPhieuXuatKho(string maPhieuXuat)
        {
            maPhieuXuat = (maPhieuXuat ?? "").Trim();
            if (maPhieuXuat == "")
            {
                return "Hãy chọn phiếu xuất cần xóa.";
            }

            string trangThaiHienTai = dALPhieuXuatKho.layTrangThaiPhieu(maPhieuXuat);
            if (trangThaiHienTai == null)
            {
                return "Không tìm thấy phiếu xuất kho.";
            }
            if (trangThaiHienTai != TrangThaiChoXacNhan)
            {
                return "Phiếu xuất đã xác nhận (đã trừ tồn kho), không được phép xóa.";
            }

            if (!dALPhieuXuatKho.xoaPhieuXuatKho(maPhieuXuat))
            {
                return "Không thể xóa phiếu xuất kho.";
            }

            return null;
        }

        // 9. Xác nhận phiếu xuất kho: có ít nhất 1 chi tiết + kiểm tra lại tồn kho trước khi trừ
        public string xacNhanPhieuXuat(string maPhieuXuat)
        {
            maPhieuXuat = (maPhieuXuat ?? "").Trim();
            if (maPhieuXuat == "")
            {
                return "Hãy chọn phiếu xuất cần xác nhận.";
            }

            string trangThaiHienTai = dALPhieuXuatKho.layTrangThaiPhieu(maPhieuXuat);
            if (trangThaiHienTai == null)
            {
                return "Không tìm thấy phiếu xuất kho.";
            }
            if (trangThaiHienTai == TrangThaiDaXacNhan)
            {
                return "Phiếu xuất này đã được xác nhận trước đó.";
            }

            List<DTOChiTietPhieuXuat> dsChiTiet = dALPhieuXuatKho.loadChiTietPhieuXuat(maPhieuXuat);
            if (dsChiTiet == null || dsChiTiet.Count == 0)
            {
                return "Phiếu xuất chưa có nguyên vật liệu nào! Hãy thêm ít nhất 1 chi tiết trước khi xác nhận.";
            }

            // Kiểm tra lại tồn kho mới nhất cho từng nguyên vật liệu trong phiếu
            foreach (DTOChiTietPhieuXuat ct in dsChiTiet)
            {
                if (ct.SoLuongXuat <= 0)
                {
                    return "Số lượng xuất của nguyên vật liệu '" + ct.MaNguyenVatLieu + "' phải lớn hơn 0.";
                }

                decimal? tonHienTai = dALPhieuXuatKho.laySoLuongTon(ct.MaNguyenVatLieu);
                if (tonHienTai == null)
                {
                    return "Không tìm thấy nguyên vật liệu '" + ct.MaNguyenVatLieu + "' trong kho.";
                }

                if (ct.SoLuongXuat > tonHienTai.Value)
                {
                    string tenHienThi = string.IsNullOrWhiteSpace(ct.TenNguyenVatLieu)
                        ? ct.MaNguyenVatLieu
                        : ct.TenNguyenVatLieu;
                    string donVi = string.IsNullOrWhiteSpace(ct.DonViTinh) ? "" : " " + ct.DonViTinh;

                    return "Nguyên vật liệu '" + tenHienThi + "' không đủ tồn kho! " +
                           "Tồn hiện tại: " + tonHienTai.Value.ToString("N2") + donVi +
                           ", số lượng cần xuất: " + ct.SoLuongXuat.ToString("N2") + donVi + ".";
                }
            }

            if (!dALPhieuXuatKho.xacNhanPhieuXuat(maPhieuXuat))
            {
                return "Xác nhận phiếu xuất thất bại (vui lòng kiểm tra lại số lượng tồn kho).";
            }

            return null;
        }

        // ============================================================
        // PHẦN 2: XỬ LÝ NGHIỆP VỤ CHI TIẾT PHIẾU XUẤT (DETAIL)
        // ============================================================

        // 10. Lấy danh sách nguyên vật liệu trong 1 phiếu xuất cụ thể
        public List<DTOChiTietPhieuXuat> loadChiTietPhieuXuat(string maPhieuXuat)
        {
            if (string.IsNullOrWhiteSpace(maPhieuXuat))
            {
                return new List<DTOChiTietPhieuXuat>();
            }
            return dALPhieuXuatKho.loadChiTietPhieuXuat(maPhieuXuat.Trim());
        }

        // 11. Thêm 1 nguyên vật liệu vào phiếu xuất (kiểm tra SoLuongXuat > 0 và <= SoLuongTon)
        public string themChiTietPhieuXuat(DTOChiTietPhieuXuat ct)
        {
            if (ct == null)
            {
                return "Dữ liệu chi tiết không hợp lệ.";
            }

            ct.MaPhieuXuat = (ct.MaPhieuXuat ?? "").Trim();
            ct.MaNguyenVatLieu = (ct.MaNguyenVatLieu ?? "").Trim();

            string loiTrangThai = KiemTraPhieuChoXacNhan(ct.MaPhieuXuat);
            if (loiTrangThai != null)
            {
                return loiTrangThai;
            }

            if (ct.MaNguyenVatLieu == "")
            {
                return "Hãy chọn nguyên vật liệu cần xuất.";
            }
            if (ct.SoLuongXuat <= 0)
            {
                return "Số lượng xuất phải lớn hơn 0.";
            }
            if (dALPhieuXuatKho.tonTaiChiTiet(ct.MaPhieuXuat, ct.MaNguyenVatLieu))
            {
                return "Nguyên vật liệu này đã có trong phiếu xuất! Hãy chọn dòng đó và bấm Sửa số lượng.";
            }

            string loiTonKho = KiemTraDuTonKho(ct.MaNguyenVatLieu, ct.SoLuongXuat);
            if (loiTonKho != null)
            {
                return loiTonKho;
            }

            if (!dALPhieuXuatKho.themChiTietPhieuXuat(ct))
            {
                return "Không thể thêm chi tiết phiếu xuất.";
            }

            return null;
        }

        // 12. Sửa số lượng xuất của 1 nguyên vật liệu trong phiếu (kiểm tra lại <= SoLuongTon)
        public string suaChiTietPhieuXuat(DTOChiTietPhieuXuat ct)
        {
            if (ct == null)
            {
                return "Dữ liệu chi tiết không hợp lệ.";
            }

            ct.MaPhieuXuat = (ct.MaPhieuXuat ?? "").Trim();
            ct.MaNguyenVatLieu = (ct.MaNguyenVatLieu ?? "").Trim();

            string loiTrangThai = KiemTraPhieuChoXacNhan(ct.MaPhieuXuat);
            if (loiTrangThai != null)
            {
                return loiTrangThai;
            }

            if (ct.MaNguyenVatLieu == "")
            {
                return "Hãy chọn nguyên vật liệu cần sửa trong chi tiết phiếu.";
            }
            if (ct.SoLuongXuat <= 0)
            {
                return "Số lượng xuất phải lớn hơn 0.";
            }

            string loiTonKho = KiemTraDuTonKho(ct.MaNguyenVatLieu, ct.SoLuongXuat);
            if (loiTonKho != null)
            {
                return loiTonKho;
            }

            if (!dALPhieuXuatKho.suaChiTietPhieuXuat(ct))
            {
                return "Không tìm thấy chi tiết để sửa.";
            }

            return null;
        }

        // 13. Xóa 1 nguyên vật liệu khỏi phiếu xuất
        public string xoaChiTietPhieuXuat(string maPhieuXuat, string maNguyenVatLieu)
        {
            maPhieuXuat = (maPhieuXuat ?? "").Trim();
            maNguyenVatLieu = (maNguyenVatLieu ?? "").Trim();

            string loiTrangThai = KiemTraPhieuChoXacNhan(maPhieuXuat);
            if (loiTrangThai != null)
            {
                return loiTrangThai;
            }

            if (maNguyenVatLieu == "")
            {
                return "Hãy chọn nguyên vật liệu cần xóa trong chi tiết phiếu.";
            }

            if (!dALPhieuXuatKho.xoaChiTietPhieuXuat(maPhieuXuat, maNguyenVatLieu))
            {
                return "Không tìm thấy chi tiết để xóa.";
            }

            return null;
        }

        // ============================================================
        // CÁC HÀM NỘI BỘ KIỂM TRA RÀNG BUỘC DÙNG CHUNG
        // ============================================================

        private string KiemTraThongTinPhieu(DTOPhieuXuatKho px)
        {
            if (px.LoaiXuat != LoaiXuatPhaChe && px.LoaiXuat != LoaiXuatHuy)
            {
                return "Loại xuất chỉ được chọn 'Xuất cho quầy pha chế' hoặc 'Xuất hủy'.";
            }

            if (px.LoaiXuat == LoaiXuatHuy && px.LyDo == "")
            {
                return "Phiếu 'Xuất hủy' bắt buộc phải nhập lý do xuất!";
            }

            if (px.LyDo.Length > 255)
            {
                return "Lý do xuất tối đa 255 ký tự.";
            }

            if (px.MaNhanVien == "")
            {
                return "Hãy chọn nhân viên lập phiếu.";
            }

            if (px.MaNhanVien.Length > 10)
            {
                return "Mã nhân viên tối đa 10 ký tự.";
            }

            return null;
        }

        private string KiemTraPhieuChoXacNhan(string maPhieuXuat)
        {
            if (maPhieuXuat == "")
            {
                return "Hãy chọn hoặc tạo một phiếu xuất kho trước.";
            }

            string trangThai = dALPhieuXuatKho.layTrangThaiPhieu(maPhieuXuat);
            if (trangThai == null)
            {
                return "Không tìm thấy phiếu xuất kho.";
            }
            if (trangThai != TrangThaiChoXacNhan)
            {
                return "Phiếu xuất đã xác nhận, không thể thay đổi chi tiết.";
            }

            return null;
        }

        private string KiemTraDuTonKho(string maNguyenVatLieu, decimal soLuongXuat)
        {
            decimal? tonHienTai = dALPhieuXuatKho.laySoLuongTon(maNguyenVatLieu);
            if (tonHienTai == null)
            {
                return "Không tìm thấy nguyên vật liệu '" + maNguyenVatLieu + "' trong kho.";
            }

            if (soLuongXuat > tonHienTai.Value)
            {
                return "Số lượng xuất (" + soLuongXuat.ToString("N2") +
                       ") vượt quá số lượng tồn hiện tại (" + tonHienTai.Value.ToString("N2") + ")!";
            }

            return null;
        }
    }
}