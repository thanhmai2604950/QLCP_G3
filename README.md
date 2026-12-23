# Hệ Thống Quản Lý Quán Cà Phê - The Coffee House

Ứng dụng Desktop hỗ trợ quản lý và vận hành toàn diện các nghiệp vụ tại cửa hàng cà phê, được xây dựng bằng **C# (Windows Forms)** trên nền tảng **.NET Framework 4.8** và hệ quản trị cơ sở dữ liệu **SQL Server**.

---

## Tính năng chính

* **Quản lý tài khoản & Phân quyền:** Tạo, khóa/mở khóa tài khoản, phân quyền theo vai trò (`Admin`, `Quản lý`, `Thu ngân`, `Phục vụ`, `Pha chế`, `Nhân Viên Kho`).
* **Thông tin cá nhân:** Xem thông tin tài khoản, hồ sơ nhân viên và chỉnh sửa thông tin cá nhân được phép.
* **Quản lý nhân viên:** Thêm, sửa, xóa và tra cứu hồ sơ nhân viên.
* **Quản lý thực đơn:** Quản lý danh mục loại sản phẩm và sản phẩm (đơn giá, mô tả, trạng thái kinh doanh).
* **Quản lý bàn:** Thêm, cập nhật thông tin và theo dõi trạng thái bàn (`Trống`, `Đang phục vụ`).
* **Quản lý đặt món:** Hỗ trợ đơn hàng `Tại chỗ` và `Mang đi`, ghi chú tùy chỉnh, tự động tính tiền và gắn thông tin hội viên.
* **Quản lý pha chế:** Theo dõi món chờ pha chế và cập nhật tiến độ (`Chờ pha chế` → `Đang pha chế` → `Đã pha chế`).
* **Quản lý giao món:** Nhân viên phục vụ theo dõi các đơn chờ giao và xác nhận trạng thái `Đã giao`.
* **Quản lý thanh toán & Hóa đơn:** Hỗ trợ thanh toán `Tiền mặt` (tính tiền thừa) và `Điện tử` (MoMo, VNPay, ZaloPay...), lập, tra cứu và in hóa đơn.
* **Quản lý hội viên:** Lưu trữ thông tin khách hàng thân thiết, tích lũy điểm và thống kê lượt mua.
* **Quản lý nguyên vật liệu (Kho):** Theo dõi tồn kho, lập phiếu nhập kho và phiếu xuất kho (`Xuất cho quầy pha chế`, `Xuất hủy` kèm lý do).
* **Báo cáo kinh doanh (RDLC):** Thống kê doanh thu, sản phẩm bán chạy, số đơn hàng theo khung giờ, tồn kho nguyên vật liệu và lượt mua hội viên.

---

## Kiến trúc hệ thống & Công nghệ

Hệ thống chủ yếu được tổ chức theo **kiến trúc 3 lớp** (`GUI` → `BLL` → `DAL` kết hợp `DTO`), đồng thời kết hợp 3 công nghệ truy cập dữ liệu:

| Thành phần | Công nghệ / Vai trò |
| :--- | :--- |
| **Giao diện (GUI)** | Windows Forms (C#) |
| **Nghiệp vụ (BLL)** | C# – kiểm tra dữ liệu và xử lý quy tắc nghiệp vụ |
| **Truy xuất dữ liệu (DAL)** | ADO.NET – kết nối và thao tác phần lớn chức năng với SQL Server |
| **Truyền dữ liệu (DTO)** | C# – đóng gói đối tượng trao đổi giữa các tầng |
| **Quản lý bàn** | Entity Framework (EDMX) – thao tác trực tiếp tại GUI |
| **Quản lý loại sản phẩm** | LINQ to SQL (DBML) – thao tác trực tiếp tại GUI |
| **Báo cáo** | RDLC / Report Designer |
| **Cơ sở dữ liệu** | Microsoft SQL Server (`QLCP`) |

### Công cụ phát triển
* Visual Studio (IDE & Windows Forms Designer)
* SQL Server Management Studio (SSMS)
* Report Designer / RDLC

---

## Cơ sở dữ liệu (`QLCP`)

Cơ sở dữ liệu gồm 16 bảng chính có ràng buộc khóa chính, khóa ngoại và các ràng buộc `CHECK`/`UNIQUE`:

* **Nhân sự & Tài khoản:** `NhanVien`, `TaiKhoan`
* **Thực đơn & Bàn:** `LoaiSanPham`, `SanPham`, `Ban`
* **Bán hàng & Hội viên:** `HoiVien`, `DonHang`, `ChiTietDonHang`
* **Thanh toán & Hóa đơn:** `ThanhToan`, `ThanhToanTienMat`, `ThanhToanDienTu`, `HoaDon`
* **Kho nguyên vật liệu:** `NguyenVatLieu`, `PhieuNhapKho`, `ChiTietPhieuNhap`, `PhieuXuatKho`, `ChiTietPhieuXuat`

---

## Hướng dẫn cài đặt và chạy chương trình

1. **Khởi tạo cơ sở dữ liệu:**
   * Mở **SQL Server Management Studio (SSMS)**.
   * Mở và chạy file script SQL của dự án để tạo cơ sở dữ liệu `QLCP`, các bảng và dữ liệu mẫu.
2. **Mở dự án:**
   * Clone hoặc tải mã nguồn về máy.
   * Mở file `.sln` bằng **Visual Studio**.
3. **Cấu hình chuỗi kết nối (Connection String):**
   * Cập nhật lại tên SQL Server (`Data Source` / `Server Name`) trong `App.config` (và các file cấu hình DAL/EDMX/DBML nếu có) cho khớp với máy của bạn.
4. **Chạy chương trình:**
   * Nhấn **Start** (`F5`) trong Visual Studio để biên dịch và khởi chạy.

---

## Tài khoản đăng nhập mẫu

Tất cả tài khoản mẫu đều sử dụng chung mật khẩu mặc định là: **`123456`** (đã băm SHA-256 trong cơ sở dữ liệu).

| Vai trò | Tên đăng nhập | Trạng thái |
| :--- | :--- | :--- |
| **Admin** | `admin` | Đang hoạt động |
| **Quản lý** | `quanly` | Đang hoạt động |
| **Thu ngân** | `thungan1` / `thungan2` | Đang hoạt động |
| **Phục vụ** | `phucvu1` | Đang hoạt động |
| **Phục vụ** | `phucvu2` | Đã khóa |
| **Pha chế** | `phache1` / `phache2` | Đang hoạt động |
| **Nhân Viên Kho** | `nhanvienkho` | Đang hoạt động |
