using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using QLCP.DAL;
using QLCP.DTO;

namespace QLCP.BLL
{
    public class BLLThanhToan
    {
        public const string PhuongThucTienMat = "Tiền mặt";
        public const string PhuongThucDienTu = "Điện tử";

        // Quy tắc tích điểm mặc định: 10.000 VNĐ = 1 điểm (chỉnh lại tại đây theo quy định cửa hàng)
        public const decimal TyLeQuyDoiDiem = 10000m;

        // Giới hạn kiểu DECIMAL(12, 0) trong CSDL
        private const decimal GiaTriTienToiDa = 999999999999m;

        private static readonly Random _random = new Random();
        private readonly DALThanhToan _dal = new DALThanhToan();

        public List<DTODonHangChoThanhToan> LayDanhSachDonChoThanhToan(string tuKhoa)
        {
            return _dal.LayDanhSachDonChoThanhToan(tuKhoa);
        }

        public DTODonHangChoThanhToan LayDonHangTheoMa(string maDonHang)
        {
            if (string.IsNullOrWhiteSpace(maDonHang))
            {
                return null;
            }
            return _dal.LayDonHangTheoMa(maDonHang.Trim());
        }

        public List<DTOChiTietDonHang> LayChiTietDonHang(string maDonHang)
        {
            if (string.IsNullOrWhiteSpace(maDonHang))
            {
                return new List<DTOChiTietDonHang>();
            }
            return _dal.LayChiTietDonHang(maDonHang.Trim());
        }

        public bool KiemTraTienKhachDua(decimal tongTien, decimal soTienKhachDua, out decimal tienTraLai)
        {
            tienTraLai = 0m;
            if (tongTien <= 0m || soTienKhachDua <= 0m)
            {
                return false;
            }
            if (soTienKhachDua > GiaTriTienToiDa || soTienKhachDua != Math.Truncate(soTienKhachDua))
            {
                return false;
            }
            if (soTienKhachDua < tongTien)
            {
                return false;
            }

            tienTraLai = soTienKhachDua - tongTien;
            return true;
        }

        /// <summary>
        /// Giả lập gọi dịch vụ thanh toán điện tử bên ngoài (tác nhân phụ trong UC-7.1).
        /// Khi triển khai thực tế, thay thân hàm này bằng API/SDK của cổng thanh toán tương ứng.
        /// </summary>
        public DTOKetQuaDichVuDienTu GoiDichVuThanhToanDienTu(
            string maDonHang,
            decimal soTien,
            string tenDichVu,
            string maThamChieuNhapTay,
            bool giaLapThatBai)
        {
            DTOKetQuaDichVuDienTu ketQua = new DTOKetQuaDichVuDienTu
            {
                TenDichVu = tenDichVu
            };

            if (string.IsNullOrWhiteSpace(tenDichVu) || tenDichVu.Trim().Length > 50)
            {
                ketQua.ThanhCong = false;
                ketQua.ThongBao = "Giao dịch thất bại";
                return ketQua;
            }

            if (giaLapThatBai || soTien <= 0m)
            {
                ketQua.ThanhCong = false;
                ketQua.ThongBao = "Giao dịch thất bại";
                return ketQua;
            }

            string maThamChieu;
            if (!string.IsNullOrWhiteSpace(maThamChieuNhapTay))
            {
                maThamChieu = maThamChieuNhapTay.Trim();
                if (maThamChieu.Length > 50)
                {
                    ketQua.ThanhCong = false;
                    ketQua.ThongBao = "Mã tham chiếu không được vượt quá 50 ký tự.";
                    return ketQua;
                }
            }
            else
            {
                string prefix = LayTienToDichVu(tenDichVu);
                int soNgauNhien;
                lock (_random)
                {
                    soNgauNhien = _random.Next(10, 99);
                }
                maThamChieu = prefix + DateTime.Now.ToString("yyyyMMddHHmmss") + soNgauNhien.ToString();
            }

            ketQua.ThanhCong = true;
            ketQua.MaThamChieu = maThamChieu;
            ketQua.ThongBao = "Xác nhận giao dịch điện tử thành công.";
            return ketQua;
        }

        public DTOKetQuaThanhToan ThanhToanDonHang(DTOYeuCauThanhToan request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.MaDonHang))
            {
                return Loi("Vui lòng chọn đơn hàng cần thanh toán.");
            }

            if (request.PhuongThuc != PhuongThucTienMat && request.PhuongThuc != PhuongThucDienTu)
            {
                return Loi("Phương thức thanh toán không hợp lệ.");
            }

            try
            {
                // 1. Kiểm tra đơn hàng và chi tiết đơn trước khi xử lý thanh toán
                DTODonHangChoThanhToan donHang = _dal.LayDonHangTheoMa(request.MaDonHang.Trim());
                if (donHang == null)
                {
                    return Loi("Không tìm thấy đơn hàng cần thanh toán.");
                }

                if (!string.Equals(donHang.TrangThai, "Chưa thanh toán", StringComparison.Ordinal))
                {
                    return Loi("Đơn hàng ở trạng thái '" + donHang.TrangThai + "', không thể thanh toán.");
                }

                List<DTOChiTietDonHang> chiTiet = _dal.LayChiTietDonHang(donHang.MaDonHang);
                if (chiTiet.Count == 0)
                {
                    return Loi("Đơn hàng chưa có món nào, không thể thanh toán.");
                }

                decimal tongTien = 0m;
                foreach (DTOChiTietDonHang item in chiTiet)
                {
                    tongTien += (decimal)item.SoLuong * item.DonGia;
                }

                if (tongTien <= 0m)
                {
                    return Loi("Tổng tiền đơn hàng không hợp lệ.");
                }

                // 2. Xác thực theo phương thức thanh toán
                if (request.PhuongThuc == PhuongThucTienMat)
                {
                    decimal tienTraLai;
                    if (!KiemTraTienKhachDua(tongTien, request.SoTienKhachDua, out tienTraLai))
                    {
                        return Loi("Số tiền không hợp lệ");
                    }
                }
                else
                {
                    DTOKetQuaDichVuDienTu kqDienTu = GoiDichVuThanhToanDienTu(
                        donHang.MaDonHang,
                        tongTien,
                        request.TenDichVu,
                        request.MaThamChieu,
                        request.GiaLapThatBai);

                    if (!kqDienTu.ThanhCong)
                    {
                        return Loi("Giao dịch thất bại");
                    }

                    request.TenDichVu = kqDienTu.TenDichVu;
                    request.MaThamChieu = kqDienTu.MaThamChieu;
                }

                // 3. Thực thi giao dịch nguyên tử dưới DAL
                return _dal.ThucHienThanhToan(request, TyLeQuyDoiDiem);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    return Loi("Dữ liệu bị trùng (mã hóa đơn, mã giao dịch hoặc mã tham chiếu điện tử đã tồn tại).");
                }
                if (ex.Number == 547)
                {
                    return Loi("Dữ liệu vi phạm ràng buộc cơ sở dữ liệu.");
                }
                return Loi("Lỗi cơ sở dữ liệu: " + ex.Message);
            }
            catch (Exception ex)
            {
                return Loi("Đã xảy ra lỗi khi thanh toán: " + ex.Message);
            }
        }

        private string LayTienToDichVu(string tenDichVu)
        {
            switch (tenDichVu.Trim().ToLowerInvariant())
            {
                case "momo":
                    return "MM";
                case "vnpay":
                    return "VNP";
                case "zalopay":
                    return "ZLP";
                case "vietcombank":
                    return "VCB";
                default:
                    return "EDT";
            }
        }

        private DTOKetQuaThanhToan Loi(string thongBao)
        {
            return new DTOKetQuaThanhToan
            {
                ThanhCong = false,
                ThongBao = thongBao
            };
        }
    }
}



