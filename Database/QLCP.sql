IF DB_ID(N'QLCP') IS NULL
    CREATE DATABASE QLCP
GO
USE [QLCP]
GO
/****** Object:  Table [dbo].[NhanVien]    Nhân viên ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NhanVien](
	[MaNhanVien] [varchar](10) NOT NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[NgaySinh] [date] NOT NULL,
	[GioiTinh] [nvarchar](5) NULL,
	[SoDienThoai] [varchar](10) NOT NULL,
	[DiaChi] [nvarchar](255) NULL,
	[ViTriCongViec] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_NhanVien] PRIMARY KEY CLUSTERED 
(
	[MaNhanVien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_NhanVien_SoDienThoai] UNIQUE NONCLUSTERED ([SoDienThoai] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_NhanVien_GioiTinh] CHECK ([GioiTinh] IN (N'Nam', N'Nữ', N'Khác'))
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TaiKhoan]    Tài khoản ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TaiKhoan](
	[MaTaiKhoan] [varchar](10) NOT NULL,
	[TenDangNhap] [varchar](50) NOT NULL,
	[MatKhau] [varchar](255) NOT NULL,
	[VaiTro] [nvarchar](20) NOT NULL,
	[TrangThai] [nvarchar](20) NOT NULL CONSTRAINT [DF_TaiKhoan_TrangThai] DEFAULT (N'Đang hoạt động'),
	[MaNhanVien] [varchar](10) NOT NULL,
 CONSTRAINT [PK_TaiKhoan] PRIMARY KEY CLUSTERED 
(
	[MaTaiKhoan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_TaiKhoan_TenDangNhap] UNIQUE NONCLUSTERED ([TenDangNhap] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_TaiKhoan_MaNhanVien] UNIQUE NONCLUSTERED ([MaNhanVien] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_TaiKhoan_VaiTro] CHECK ([VaiTro] IN (N'Quản lý', N'Thu ngân', N'Phục vụ', N'Pha chế', N'Nhân Viên Kho')),
	CONSTRAINT [CK_TaiKhoan_TrangThai] CHECK ([TrangThai] IN (N'Đang hoạt động', N'Đã khóa'))
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LoaiSanPham]    Loại sản phẩm ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LoaiSanPham](
	[MaLoai] [varchar](10) NOT NULL,
	[TenLoai] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_LoaiSanPham] PRIMARY KEY CLUSTERED 
(
	[MaLoai] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_LoaiSanPham_TenLoai] UNIQUE NONCLUSTERED ([TenLoai] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SanPham]    Sản phẩm ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SanPham](
	[MaSanPham] [varchar](10) NOT NULL,
	[TenSanPham] [nvarchar](100) NOT NULL,
	[DonGia] [decimal](12, 0) NOT NULL,
	[MoTa] [nvarchar](255) NULL,
	[TrangThai] [nvarchar](20) NOT NULL CONSTRAINT [DF_SanPham_TrangThai] DEFAULT (N'Đang kinh doanh'),
	[MaLoai] [varchar](10) NOT NULL,
 CONSTRAINT [PK_SanPham] PRIMARY KEY CLUSTERED 
(
	[MaSanPham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_SanPham_TenSanPham] UNIQUE NONCLUSTERED ([TenSanPham] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_SanPham_DonGia] CHECK ([DonGia] > 0),
	CONSTRAINT [CK_SanPham_TrangThai] CHECK ([TrangThai] IN (N'Đang kinh doanh', N'Ngừng kinh doanh'))
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Ban]    Bàn ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Ban](
	[MaBan] [varchar](10) NOT NULL,
	[TenBan] [nvarchar](50) NOT NULL,
	[TrangThai] [nvarchar](20) NOT NULL CONSTRAINT [DF_Ban_TrangThai] DEFAULT (N'Trống'),
 CONSTRAINT [PK_Ban] PRIMARY KEY CLUSTERED 
(
	[MaBan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_Ban_TenBan] UNIQUE NONCLUSTERED ([TenBan] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_Ban_TrangThai] CHECK ([TrangThai] IN (N'Trống', N'Đang phục vụ'))
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HoiVien]    Hội viên ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HoiVien](
	[MaHoiVien] [varchar](10) NOT NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[SoDienThoai] [varchar](10) NOT NULL,
	[ThongTinLienHe] [nvarchar](255) NULL,
	[DiemTichLuy] [int] NOT NULL CONSTRAINT [DF_HoiVien_DiemTichLuy] DEFAULT (0),
	[DaXoa] [bit] NOT NULL CONSTRAINT [DF_HoiVien_DaXoa] DEFAULT (0),
 CONSTRAINT [PK_HoiVien] PRIMARY KEY CLUSTERED 
(
	[MaHoiVien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_HoiVien_SoDienThoai] UNIQUE NONCLUSTERED ([SoDienThoai] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_HoiVien_SoDienThoai] CHECK ([SoDienThoai] LIKE '0[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
	CONSTRAINT [CK_HoiVien_DiemTichLuy] CHECK ([DiemTichLuy] >= 0)
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DonHang]    Đơn hàng ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DonHang](
	[MaDonHang] [varchar](15) NOT NULL,
	[HinhThucPhucVu] [nvarchar](10) NULL,
	[TrangThai] [nvarchar](20) NOT NULL CONSTRAINT [DF_DonHang_TrangThai] DEFAULT (N'Chưa thanh toán'),
	[ThoiDiemTao] [datetime] NOT NULL CONSTRAINT [DF_DonHang_ThoiDiemTao] DEFAULT (GETDATE()),
	[TongTien] [decimal](12, 0) NOT NULL CONSTRAINT [DF_DonHang_TongTien] DEFAULT (0),
	[MaBan] [varchar](10) NULL,
	[MaHoiVien] [varchar](10) NULL,
	[MaNhanVien] [varchar](10) NOT NULL,
 CONSTRAINT [PK_DonHang] PRIMARY KEY CLUSTERED 
(
	[MaDonHang] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_DonHang_HinhThucPhucVu] CHECK ([HinhThucPhucVu] IN (N'Tại chỗ', N'Mang đi')),
	CONSTRAINT [CK_DonHang_TrangThai] CHECK ([TrangThai] IN (N'Chưa thanh toán', N'Đã thanh toán', N'Đã hủy')),
	CONSTRAINT [CK_DonHang_TongTien] CHECK ([TongTien] >= 0),
	CONSTRAINT [CK_DonHang_MaBan] CHECK (([HinhThucPhucVu] = N'Tại chỗ' AND [MaBan] IS NOT NULL) OR ([HinhThucPhucVu] = N'Mang đi' AND [MaBan] IS NULL))
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChiTietDonHang]    Chi tiết đơn hàng (dòng món) ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietDonHang](
	[MaChiTiet] [varchar](15) NOT NULL,
	[MaDonHang] [varchar](15) NOT NULL,
	[MaSanPham] [varchar](10) NOT NULL,
	[SoLuong] [int] NOT NULL,
	[DonGia] [decimal](12, 0) NOT NULL,
	[YeuCauTuyChinh] [nvarchar](255) NULL,
	[TrangThai] [nvarchar](20) NULL,
 CONSTRAINT [PK_ChiTietDonHang] PRIMARY KEY CLUSTERED 
(
	[MaChiTiet] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_ChiTietDonHang_SoLuong] CHECK ([SoLuong] >= 1),
	CONSTRAINT [CK_ChiTietDonHang_DonGia] CHECK ([DonGia] > 0),
	CONSTRAINT [CK_ChiTietDonHang_TrangThai] CHECK ([TrangThai] IN (N'Chờ pha chế', N'Đang pha chế', N'Đã pha chế', N'Đã giao'))
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThanhToan]    Thanh toán ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThanhToan](
	[MaGiaoDich] [varchar](20) NOT NULL,
	[MaDonHang] [varchar](15) NOT NULL,
	[SoTien] [decimal](12, 0) NOT NULL,
	[PhuongThuc] [nvarchar](10) NULL,
	[ThoiDiemThanhToan] [datetime] NOT NULL,
 CONSTRAINT [PK_ThanhToan] PRIMARY KEY CLUSTERED 
(
	[MaGiaoDich] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_ThanhToan_SoTien] CHECK ([SoTien] > 0),
	CONSTRAINT [CK_ThanhToan_PhuongThuc] CHECK ([PhuongThuc] IN (N'Tiền mặt', N'Điện tử'))
) ON [PRIMARY]
GO
-- Lưu ý: ràng buộc SoTienKhachDua >= SoTien tham chiếu cột của bảng ThanhToan nên CHECK không viết được; kiểm tra ở tầng BUS.
/****** Object:  Table [dbo].[ThanhToanTienMat]    Thanh toán tiền mặt ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThanhToanTienMat](
	[MaGiaoDich] [varchar](20) NOT NULL,
	[SoTienKhachDua] [decimal](12, 0) NOT NULL,
 CONSTRAINT [PK_ThanhToanTienMat] PRIMARY KEY CLUSTERED 
(
	[MaGiaoDich] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ThanhToanDienTu]    Thanh toán điện tử ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ThanhToanDienTu](
	[MaGiaoDich] [varchar](20) NOT NULL,
	[MaThamChieu] [varchar](50) NULL,
	[TenDichVu] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_ThanhToanDienTu] PRIMARY KEY CLUSTERED 
(
	[MaGiaoDich] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
-- MaThamChieu Unique nhưng cho phép NULL: dùng filtered unique index (UNIQUE thường chỉ cho phép một NULL).
CREATE UNIQUE NONCLUSTERED INDEX [UX_ThanhToanDienTu_MaThamChieu] ON [dbo].[ThanhToanDienTu]([MaThamChieu] ASC) WHERE [MaThamChieu] IS NOT NULL
GO
/****** Object:  Table [dbo].[HoaDon]    Hóa đơn ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HoaDon](
	[MaHoaDon] [varchar](15) NOT NULL,
	[ThoiDiemLap] [datetime] NOT NULL,
	[TongTien] [decimal](12, 0) NOT NULL,
	[MaDonHang] [varchar](15) NOT NULL,
 CONSTRAINT [PK_HoaDon] PRIMARY KEY CLUSTERED 
(
	[MaHoaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_HoaDon_MaDonHang] UNIQUE NONCLUSTERED ([MaDonHang] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_HoaDon_TongTien] CHECK ([TongTien] > 0)
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[NguyenVatLieu]    Nguyên vật liệu ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NguyenVatLieu](
	[MaNguyenVatLieu] [varchar](10) NOT NULL,
	[TenNguyenVatLieu] [nvarchar](100) NOT NULL,
	[DonViTinh] [nvarchar](20) NOT NULL,
	[SoLuongTon] [decimal](12, 2) NOT NULL CONSTRAINT [DF_NguyenVatLieu_SoLuongTon] DEFAULT (0),
 CONSTRAINT [PK_NguyenVatLieu] PRIMARY KEY CLUSTERED 
(
	[MaNguyenVatLieu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [UQ_NguyenVatLieu_TenNguyenVatLieu] UNIQUE NONCLUSTERED ([TenNguyenVatLieu] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_NguyenVatLieu_SoLuongTon] CHECK ([SoLuongTon] >= 0)
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PhieuNhapKho]    Phiếu nhập kho ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhieuNhapKho](
	[MaPhieuNhap] [varchar](15) NOT NULL,
	[NgayLap] [datetime] NOT NULL,
	[TrangThai] [nvarchar](20) NOT NULL CONSTRAINT [DF_PhieuNhapKho_TrangThai] DEFAULT (N'Chờ xác nhận'),
	[MaNhanVien] [varchar](10) NOT NULL,
 CONSTRAINT [PK_PhieuNhapKho] PRIMARY KEY CLUSTERED 
(
	[MaPhieuNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_PhieuNhapKho_TrangThai] CHECK ([TrangThai] IN (N'Chờ xác nhận', N'Đã xác nhận'))
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChiTietPhieuNhap]    Chi tiết phiếu nhập ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietPhieuNhap](
	[MaPhieuNhap] [varchar](15) NOT NULL,
	[MaNguyenVatLieu] [varchar](10) NOT NULL,
	[SoLuongNhap] [decimal](12, 2) NOT NULL,
 CONSTRAINT [PK_ChiTietPhieuNhap] PRIMARY KEY CLUSTERED 
(
	[MaPhieuNhap] ASC,
	[MaNguyenVatLieu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_ChiTietPhieuNhap_SoLuongNhap] CHECK ([SoLuongNhap] > 0)
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PhieuXuatKho]    Phiếu xuất kho ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhieuXuatKho](
	[MaPhieuXuat] [varchar](15) NOT NULL,
	[NgayLap] [datetime] NOT NULL,
	[LoaiXuat] [nvarchar](30) NULL,
	[LyDo] [nvarchar](255) NULL,
	[TrangThai] [nvarchar](20) NOT NULL CONSTRAINT [DF_PhieuXuatKho_TrangThai] DEFAULT (N'Chờ xác nhận'),
	[MaNhanVien] [varchar](10) NOT NULL,
 CONSTRAINT [PK_PhieuXuatKho] PRIMARY KEY CLUSTERED 
(
	[MaPhieuXuat] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_PhieuXuatKho_LoaiXuat] CHECK ([LoaiXuat] IN (N'Xuất cho quầy pha chế', N'Xuất hủy')),
	CONSTRAINT [CK_PhieuXuatKho_LyDo] CHECK ([LoaiXuat] <> N'Xuất hủy' OR ([LyDo] IS NOT NULL AND LEN(LTRIM(RTRIM([LyDo]))) > 0)),
	CONSTRAINT [CK_PhieuXuatKho_TrangThai] CHECK ([TrangThai] IN (N'Chờ xác nhận', N'Đã xác nhận'))
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChiTietPhieuXuat]    Chi tiết phiếu xuất ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietPhieuXuat](
	[MaPhieuXuat] [varchar](15) NOT NULL,
	[MaNguyenVatLieu] [varchar](10) NOT NULL,
	[SoLuongXuat] [decimal](12, 2) NOT NULL,
 CONSTRAINT [PK_ChiTietPhieuXuat] PRIMARY KEY CLUSTERED 
(
	[MaPhieuXuat] ASC,
	[MaNguyenVatLieu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
	CONSTRAINT [CK_ChiTietPhieuXuat_SoLuongXuat] CHECK ([SoLuongXuat] > 0)
) ON [PRIMARY]
GO
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec]) VALUES (N'NV001', N'Nguyễn Văn Minh', CAST(N'1990-05-12' AS Date), N'Nam', N'0901234567', N'12 Nguyễn Huệ, Quận 1, TP.HCM', N'Quản lý')
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec]) VALUES (N'NV002', N'Trần Thị Lan', CAST(N'1998-03-21' AS Date), N'Nữ', N'0912345678', N'45 Lê Lợi, Quận 1, TP.HCM', N'Thu ngân')
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec]) VALUES (N'NV003', N'Lê Hoàng Nam', CAST(N'1999-07-09' AS Date), N'Nam', N'0923456789', N'88 Cách Mạng Tháng Tám, Quận 3, TP.HCM', N'Thu ngân')
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec]) VALUES (N'NV004', N'Phạm Thu Hà', CAST(N'2001-11-02' AS Date), N'Nữ', N'0934567890', N'27 Nguyễn Trãi, Quận 5, TP.HCM', N'Phục vụ')
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec]) VALUES (N'NV005', N'Võ Quốc Bảo', CAST(N'2000-01-15' AS Date), N'Nam', N'0945678901', N'102 Lý Thường Kiệt, Quận 10, TP.HCM', N'Phục vụ')
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec]) VALUES (N'NV006', N'Đặng Ngọc Anh', CAST(N'1997-09-30' AS Date), N'Nữ', N'0956789012', N'15 Hoàng Văn Thụ, Phú Nhuận, TP.HCM', N'Pha chế')
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec]) VALUES (N'NV007', N'Bùi Minh Khoa', CAST(N'1996-04-18' AS Date), N'Nam', N'0967890123', N'63 Phan Xích Long, Phú Nhuận, TP.HCM', N'Pha chế')
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec]) VALUES (N'NV008', N'Hoàng Thị Mai', CAST(N'1995-12-25' AS Date), N'Nữ', N'0978901234', N'9 Trần Hưng Đạo, Quận 5, TP.HCM', N'Nhân viên kho')
GO
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien]) VALUES (N'TK001', N'quanly', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Quản lý', N'Đang hoạt động', N'NV001')
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien]) VALUES (N'TK002', N'thungan1', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Thu ngân', N'Đang hoạt động', N'NV002')
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien]) VALUES (N'TK003', N'thungan2', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Thu ngân', N'Đang hoạt động', N'NV003')
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien]) VALUES (N'TK004', N'phucvu1', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Phục vụ', N'Đang hoạt động', N'NV004')
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien]) VALUES (N'TK005', N'phucvu2', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Phục vụ', N'Đã khóa', N'NV005')
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien]) VALUES (N'TK006', N'phache1', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Pha chế', N'Đang hoạt động', N'NV006')
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien]) VALUES (N'TK007', N'phache2', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Pha chế', N'Đang hoạt động', N'NV007')
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien]) VALUES (N'TK008', N'nhanvienkho', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Nhân Viên Kho', N'Đang hoạt động', N'NV008')
GO
INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L001', N'Cà phê')
INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L002', N'Trà trái cây')
INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L003', N'Trà sữa')
INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L004', N'Sinh tố và nước ép')
INSERT [dbo].[LoaiSanPham] ([MaLoai], [TenLoai]) VALUES (N'L005', N'Bánh ngọt')
GO
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP001', N'Cà phê đen', 25000, N'Cà phê pha phin truyền thống, vị đậm', N'Đang kinh doanh', N'L001')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP002', N'Cà phê sữa', 29000, N'Cà phê phin pha sữa đặc', N'Đang kinh doanh', N'L001')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP003', N'Bạc xỉu', 32000, N'Nhiều sữa, ít cà phê', N'Đang kinh doanh', N'L001')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP004', N'Cappuccino', 45000, N'Espresso, sữa nóng và lớp bọt sữa', N'Đang kinh doanh', N'L001')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP005', N'Latte', 45000, N'Espresso và sữa tươi đánh nóng', N'Đang kinh doanh', N'L001')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP006', N'Trà đào cam sả', 42000, N'Trà đen, đào miếng, cam tươi, sả', N'Đang kinh doanh', N'L002')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP007', N'Trà vải', 40000, NULL, N'Đang kinh doanh', N'L002')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP008', N'Trà chanh mật ong', 35000, NULL, N'Đang kinh doanh', N'L002')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP009', N'Trà sữa trân châu', 39000, N'Trà sữa kèm trân châu đen', N'Đang kinh doanh', N'L003')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP010', N'Trà sữa matcha', 45000, N'Matcha Nhật pha sữa tươi', N'Đang kinh doanh', N'L003')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP011', N'Hồng trà sữa', 35000, NULL, N'Đang kinh doanh', N'L003')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP012', N'Sinh tố bơ', 49000, N'Bơ sáp xay cùng sữa đặc', N'Đang kinh doanh', N'L004')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP013', N'Nước ép cam', 42000, N'Cam tươi vắt, không đường', N'Đang kinh doanh', N'L004')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP014', N'Bánh tiramisu', 55000, NULL, N'Đang kinh doanh', N'L005')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP015', N'Bánh croissant', 35000, N'Bánh sừng bò bơ nướng giòn', N'Đang kinh doanh', N'L005')
INSERT [dbo].[SanPham] ([MaSanPham], [TenSanPham], [DonGia], [MoTa], [TrangThai], [MaLoai]) VALUES (N'SP016', N'Bánh cookie sô cô la', 25000, NULL, N'Ngừng kinh doanh', N'L005')
GO
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B01', N'Bàn 01', N'Trống')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B02', N'Bàn 02', N'Trống')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B03', N'Bàn 03', N'Đang phục vụ')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B04', N'Bàn 04', N'Trống')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B05', N'Bàn 05', N'Trống')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B06', N'Bàn 06', N'Trống')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B07', N'Bàn 07', N'Trống')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B08', N'Bàn 08', N'Trống')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B09', N'Bàn 09', N'Trống')
INSERT [dbo].[Ban] ([MaBan], [TenBan], [TrangThai]) VALUES (N'B10', N'Bàn 10', N'Trống')
GO
INSERT [dbo].[HoiVien] ([MaHoiVien], [HoTen], [SoDienThoai], [ThongTinLienHe], [DiemTichLuy], [DaXoa]) VALUES (N'HV001', N'Nguyễn Thị Hương', N'0987654321', N'Zalo: 0987654321', 120, 0)
INSERT [dbo].[HoiVien] ([MaHoiVien], [HoTen], [SoDienThoai], [ThongTinLienHe], [DiemTichLuy], [DaXoa]) VALUES (N'HV002', N'Trần Quốc Việt', N'0976543210', N'viet.tran@gmail.com', 85, 0)
INSERT [dbo].[HoiVien] ([MaHoiVien], [HoTen], [SoDienThoai], [ThongTinLienHe], [DiemTichLuy], [DaXoa]) VALUES (N'HV003', N'Lê Thanh Tâm', N'0965432109', NULL, 210, 0)
INSERT [dbo].[HoiVien] ([MaHoiVien], [HoTen], [SoDienThoai], [ThongTinLienHe], [DiemTichLuy], [DaXoa]) VALUES (N'HV004', N'Phạm Gia Hân', N'0354321098', N'Facebook: Gia Han', 150, 0)
INSERT [dbo].[HoiVien] ([MaHoiVien], [HoTen], [SoDienThoai], [ThongTinLienHe], [DiemTichLuy], [DaXoa]) VALUES (N'HV005', N'Ngô Đức Thịnh', N'0343210987', NULL, 40, 0)
INSERT [dbo].[HoiVien] ([MaHoiVien], [HoTen], [SoDienThoai], [ThongTinLienHe], [DiemTichLuy], [DaXoa]) VALUES (N'HV006', N'Đỗ Khánh Linh', N'0332109876', NULL, 0, 1)
GO
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261210001', N'Tại chỗ', N'Đã thanh toán', CAST(N'2026-12-10T08:15:00.000' AS DateTime), 113000, N'B02', N'HV001', N'NV002')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261210002', N'Mang đi', N'Đã thanh toán', CAST(N'2026-12-10T10:40:00.000' AS DateTime), 120000, NULL, NULL, N'NV002')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261211001', N'Tại chỗ', N'Đã thanh toán', CAST(N'2026-12-11T09:30:00.000' AS DateTime), 160000, N'B05', N'HV002', N'NV003')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261211002', N'Mang đi', N'Đã thanh toán', CAST(N'2026-12-11T15:20:00.000' AS DateTime), 115000, NULL, NULL, N'NV003')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261212001', N'Tại chỗ', N'Đã thanh toán', CAST(N'2026-12-12T19:05:00.000' AS DateTime), 194000, N'B07', N'HV003', N'NV002')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261213001', N'Mang đi', N'Đã thanh toán', CAST(N'2026-12-13T08:10:00.000' AS DateTime), 61000, NULL, N'HV001', N'NV003')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261213002', N'Tại chỗ', N'Đã thanh toán', CAST(N'2026-12-13T14:00:00.000' AS DateTime), 161000, N'B01', NULL, N'NV002')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261214001', N'Tại chỗ', N'Đã hủy', CAST(N'2026-12-14T10:00:00.000' AS DateTime), 45000, N'B04', NULL, N'NV003')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261214002', N'Mang đi', N'Đã thanh toán', CAST(N'2026-12-14T17:45:00.000' AS DateTime), 74000, NULL, N'HV004', N'NV002')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261215001', N'Tại chỗ', N'Đã thanh toán', CAST(N'2026-12-15T09:00:00.000' AS DateTime), 200000, N'B03', N'HV005', N'NV003')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261216001', N'Tại chỗ', N'Chưa thanh toán', CAST(N'2026-12-16T08:30:00.000' AS DateTime), 109000, N'B03', NULL, N'NV002')
INSERT [dbo].[DonHang] ([MaDonHang], [HinhThucPhucVu], [TrangThai], [ThoiDiemTao], [TongTien], [MaBan], [MaHoiVien], [MaNhanVien]) VALUES (N'DH20261216002', N'Mang đi', N'Chưa thanh toán', CAST(N'2026-12-16T09:10:00.000' AS DateTime), 88000, NULL, N'HV002', N'NV003')
GO
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00001', N'DH20261210001', N'SP002', 2, 29000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00002', N'DH20261210001', N'SP014', 1, 55000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00003', N'DH20261210002', N'SP009', 2, 39000, N'Ít đường, thêm trân châu', N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00004', N'DH20261210002', N'SP006', 1, 42000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00005', N'DH20261211001', N'SP004', 1, 45000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00006', N'DH20261211001', N'SP005', 1, 45000, N'Ít sữa', N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00007', N'DH20261211001', N'SP015', 2, 35000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00008', N'DH20261211002', N'SP001', 3, 25000, N'Không đường', N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00009', N'DH20261211002', N'SP007', 1, 40000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00010', N'DH20261212001', N'SP010', 2, 45000, N'Ít ngọt', N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00011', N'DH20261212001', N'SP012', 1, 49000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00012', N'DH20261212001', N'SP014', 1, 55000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00013', N'DH20261213001', N'SP002', 1, 29000, N'Ít đá', N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00014', N'DH20261213001', N'SP003', 1, 32000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00015', N'DH20261213002', N'SP006', 2, 42000, N'Ít đá', N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00016', N'DH20261213002', N'SP013', 1, 42000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00017', N'DH20261213002', N'SP015', 1, 35000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00018', N'DH20261214001', N'SP005', 1, 45000, NULL, N'Chờ pha chế')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00019', N'DH20261214002', N'SP009', 1, 39000, N'Ít đường', N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00020', N'DH20261214002', N'SP011', 1, 35000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00021', N'DH20261215001', N'SP004', 2, 45000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00022', N'DH20261215001', N'SP014', 2, 55000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00023', N'DH20261216001', N'SP002', 1, 29000, NULL, N'Đã giao')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00024', N'DH20261216001', N'SP005', 1, 45000, N'Thêm một shot', N'Đã pha chế')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00025', N'DH20261216001', N'SP015', 1, 35000, N'Hâm nóng', N'Đang pha chế')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00026', N'DH20261216002', N'SP009', 1, 39000, NULL, N'Chờ pha chế')
INSERT [dbo].[ChiTietDonHang] ([MaChiTiet], [MaDonHang], [MaSanPham], [SoLuong], [DonGia], [YeuCauTuyChinh], [TrangThai]) VALUES (N'CT00027', N'DH20261216002', N'SP012', 1, 49000, N'Ít đường', N'Chờ pha chế')
GO
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261210001', N'DH20261210001', 113000, N'Tiền mặt', CAST(N'2026-12-10T09:05:00.000' AS DateTime))
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261210002', N'DH20261210002', 120000, N'Điện tử', CAST(N'2026-12-10T10:41:00.000' AS DateTime))
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261211001', N'DH20261211001', 160000, N'Tiền mặt', CAST(N'2026-12-11T10:20:00.000' AS DateTime))
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261211002', N'DH20261211002', 115000, N'Điện tử', CAST(N'2026-12-11T15:21:00.000' AS DateTime))
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261212001', N'DH20261212001', 194000, N'Điện tử', CAST(N'2026-12-12T19:50:00.000' AS DateTime))
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261213001', N'DH20261213001', 61000, N'Tiền mặt', CAST(N'2026-12-13T08:12:00.000' AS DateTime))
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261213002', N'DH20261213002', 161000, N'Tiền mặt', CAST(N'2026-12-13T14:55:00.000' AS DateTime))
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261214002', N'DH20261214002', 74000, N'Điện tử', CAST(N'2026-12-14T17:46:00.000' AS DateTime))
INSERT [dbo].[ThanhToan] ([MaGiaoDich], [MaDonHang], [SoTien], [PhuongThuc], [ThoiDiemThanhToan]) VALUES (N'GD20261215001', N'DH20261215001', 200000, N'Tiền mặt', CAST(N'2026-12-15T09:50:00.000' AS DateTime))
GO
INSERT [dbo].[ThanhToanTienMat] ([MaGiaoDich], [SoTienKhachDua]) VALUES (N'GD20261210001', 150000)
INSERT [dbo].[ThanhToanTienMat] ([MaGiaoDich], [SoTienKhachDua]) VALUES (N'GD20261211001', 200000)
INSERT [dbo].[ThanhToanTienMat] ([MaGiaoDich], [SoTienKhachDua]) VALUES (N'GD20261213001', 100000)
INSERT [dbo].[ThanhToanTienMat] ([MaGiaoDich], [SoTienKhachDua]) VALUES (N'GD20261213002', 200000)
INSERT [dbo].[ThanhToanTienMat] ([MaGiaoDich], [SoTienKhachDua]) VALUES (N'GD20261215001', 200000)
GO
INSERT [dbo].[ThanhToanDienTu] ([MaGiaoDich], [MaThamChieu], [TenDichVu]) VALUES (N'GD20261210002', N'MM20261210104512', N'MoMo')
INSERT [dbo].[ThanhToanDienTu] ([MaGiaoDich], [MaThamChieu], [TenDichVu]) VALUES (N'GD20261211002', N'VNP20261211152033', N'VNPay')
INSERT [dbo].[ThanhToanDienTu] ([MaGiaoDich], [MaThamChieu], [TenDichVu]) VALUES (N'GD20261212001', N'ZLP20261212195011', N'ZaloPay')
INSERT [dbo].[ThanhToanDienTu] ([MaGiaoDich], [MaThamChieu], [TenDichVu]) VALUES (N'GD20261214002', N'VCB20261214174602', N'Vietcombank')
GO
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261210001', CAST(N'2026-12-10T09:05:00.000' AS DateTime), 113000, N'DH20261210001')
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261210002', CAST(N'2026-12-10T10:41:00.000' AS DateTime), 120000, N'DH20261210002')
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261211001', CAST(N'2026-12-11T10:20:00.000' AS DateTime), 160000, N'DH20261211001')
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261211002', CAST(N'2026-12-11T15:21:00.000' AS DateTime), 115000, N'DH20261211002')
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261212001', CAST(N'2026-12-12T19:50:00.000' AS DateTime), 194000, N'DH20261212001')
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261213001', CAST(N'2026-12-13T08:12:00.000' AS DateTime), 61000, N'DH20261213001')
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261213002', CAST(N'2026-12-13T14:55:00.000' AS DateTime), 161000, N'DH20261213002')
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261214002', CAST(N'2026-12-14T17:46:00.000' AS DateTime), 74000, N'DH20261214002')
INSERT [dbo].[HoaDon] ([MaHoaDon], [ThoiDiemLap], [TongTien], [MaDonHang]) VALUES (N'HD20261215001', CAST(N'2026-12-15T09:50:00.000' AS DateTime), 200000, N'DH20261215001')
GO
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL001', N'Hạt cà phê Robusta', N'kg', 19.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL002', N'Hạt cà phê Arabica', N'kg', 8.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL003', N'Sữa đặc có đường', N'hộp', 42.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL004', N'Sữa tươi không đường', N'lít', 60.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL005', N'Trà đen', N'kg', 8.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL006', N'Bột matcha', N'kg', 2.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL007', N'Trân châu đen', N'kg', 8.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL008', N'Đường cát', N'kg', 20.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL009', N'Siro đào', N'chai', 8.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL010', N'Cam tươi', N'kg', 10.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL011', N'Bơ sáp', N'kg', 8.00)
INSERT [dbo].[NguyenVatLieu] ([MaNguyenVatLieu], [TenNguyenVatLieu], [DonViTinh], [SoLuongTon]) VALUES (N'NVL012', N'Ly nhựa 500ml', N'cái', 350.00)
GO
INSERT [dbo].[PhieuNhapKho] ([MaPhieuNhap], [NgayLap], [TrangThai], [MaNhanVien]) VALUES (N'PN20261201001', CAST(N'2026-12-01T08:00:00.000' AS DateTime), N'Đã xác nhận', N'NV008')
INSERT [dbo].[PhieuNhapKho] ([MaPhieuNhap], [NgayLap], [TrangThai], [MaNhanVien]) VALUES (N'PN20261205001', CAST(N'2026-12-05T09:00:00.000' AS DateTime), N'Đã xác nhận', N'NV008')
INSERT [dbo].[PhieuNhapKho] ([MaPhieuNhap], [NgayLap], [TrangThai], [MaNhanVien]) VALUES (N'PN20261212001', CAST(N'2026-12-12T08:30:00.000' AS DateTime), N'Đã xác nhận', N'NV008')
INSERT [dbo].[PhieuNhapKho] ([MaPhieuNhap], [NgayLap], [TrangThai], [MaNhanVien]) VALUES (N'PN20261215001', CAST(N'2026-12-15T15:00:00.000' AS DateTime), N'Chờ xác nhận', N'NV008')
GO
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261201001', N'NVL001', 20.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261201001', N'NVL002', 15.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261201001', N'NVL003', 40.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261201001', N'NVL004', 60.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261201001', N'NVL005', 10.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261201001', N'NVL008', 25.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261205001', N'NVL006', 3.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261205001', N'NVL007', 12.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261205001', N'NVL009', 10.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261205001', N'NVL010', 15.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261205001', N'NVL012', 500.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261212001', N'NVL001', 10.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261212001', N'NVL003', 20.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261212001', N'NVL004', 40.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261212001', N'NVL011', 8.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261215001', N'NVL002', 10.00)
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieuNhap], [MaNguyenVatLieu], [SoLuongNhap]) VALUES (N'PN20261215001', N'NVL008', 20.00)
GO
INSERT [dbo].[PhieuXuatKho] ([MaPhieuXuat], [NgayLap], [LoaiXuat], [LyDo], [TrangThai], [MaNhanVien]) VALUES (N'PX20261202001', CAST(N'2026-12-02T07:30:00.000' AS DateTime), N'Xuất cho quầy pha chế', NULL, N'Đã xác nhận', N'NV008')
INSERT [dbo].[PhieuXuatKho] ([MaPhieuXuat], [NgayLap], [LoaiXuat], [LyDo], [TrangThai], [MaNhanVien]) VALUES (N'PX20261208001', CAST(N'2026-12-08T07:30:00.000' AS DateTime), N'Xuất cho quầy pha chế', NULL, N'Đã xác nhận', N'NV008')
INSERT [dbo].[PhieuXuatKho] ([MaPhieuXuat], [NgayLap], [LoaiXuat], [LyDo], [TrangThai], [MaNhanVien]) VALUES (N'PX20261211001', CAST(N'2026-12-11T16:00:00.000' AS DateTime), N'Xuất hủy', N'Sữa tươi hết hạn sử dụng', N'Đã xác nhận', N'NV008')
INSERT [dbo].[PhieuXuatKho] ([MaPhieuXuat], [NgayLap], [LoaiXuat], [LyDo], [TrangThai], [MaNhanVien]) VALUES (N'PX20261216001', CAST(N'2026-12-16T07:30:00.000' AS DateTime), N'Xuất cho quầy pha chế', NULL, N'Chờ xác nhận', N'NV008')
GO
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261202001', N'NVL001', 5.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261202001', N'NVL002', 3.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261202001', N'NVL003', 10.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261202001', N'NVL004', 15.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261202001', N'NVL005', 2.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261202001', N'NVL008', 5.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL001', 6.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL002', 4.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL003', 8.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL004', 20.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL006', 1.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL007', 4.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL009', 2.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL010', 5.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261208001', N'NVL012', 150.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261211001', N'NVL004', 5.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261216001', N'NVL001', 4.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261216001', N'NVL004', 10.00)
INSERT [dbo].[ChiTietPhieuXuat] ([MaPhieuXuat], [MaNguyenVatLieu], [SoLuongXuat]) VALUES (N'PX20261216001', N'NVL012', 100.00)
GO
ALTER TABLE [dbo].[TaiKhoan]  WITH CHECK ADD  CONSTRAINT [FK_TaiKhoan_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO
ALTER TABLE [dbo].[TaiKhoan] CHECK CONSTRAINT [FK_TaiKhoan_NhanVien]
GO
ALTER TABLE [dbo].[SanPham]  WITH CHECK ADD  CONSTRAINT [FK_SanPham_LoaiSanPham] FOREIGN KEY([MaLoai])
REFERENCES [dbo].[LoaiSanPham] ([MaLoai])
GO
ALTER TABLE [dbo].[SanPham] CHECK CONSTRAINT [FK_SanPham_LoaiSanPham]
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD  CONSTRAINT [FK_DonHang_Ban] FOREIGN KEY([MaBan])
REFERENCES [dbo].[Ban] ([MaBan])
GO
ALTER TABLE [dbo].[DonHang] CHECK CONSTRAINT [FK_DonHang_Ban]
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD  CONSTRAINT [FK_DonHang_HoiVien] FOREIGN KEY([MaHoiVien])
REFERENCES [dbo].[HoiVien] ([MaHoiVien])
GO
ALTER TABLE [dbo].[DonHang] CHECK CONSTRAINT [FK_DonHang_HoiVien]
GO
ALTER TABLE [dbo].[DonHang]  WITH CHECK ADD  CONSTRAINT [FK_DonHang_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO
ALTER TABLE [dbo].[DonHang] CHECK CONSTRAINT [FK_DonHang_NhanVien]
GO
ALTER TABLE [dbo].[ChiTietDonHang]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietDonHang_DonHang] FOREIGN KEY([MaDonHang])
REFERENCES [dbo].[DonHang] ([MaDonHang])
GO
ALTER TABLE [dbo].[ChiTietDonHang] CHECK CONSTRAINT [FK_ChiTietDonHang_DonHang]
GO
ALTER TABLE [dbo].[ChiTietDonHang]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietDonHang_SanPham] FOREIGN KEY([MaSanPham])
REFERENCES [dbo].[SanPham] ([MaSanPham])
GO
ALTER TABLE [dbo].[ChiTietDonHang] CHECK CONSTRAINT [FK_ChiTietDonHang_SanPham]
GO
ALTER TABLE [dbo].[ThanhToan]  WITH CHECK ADD  CONSTRAINT [FK_ThanhToan_DonHang] FOREIGN KEY([MaDonHang])
REFERENCES [dbo].[DonHang] ([MaDonHang])
GO
ALTER TABLE [dbo].[ThanhToan] CHECK CONSTRAINT [FK_ThanhToan_DonHang]
GO
ALTER TABLE [dbo].[ThanhToanTienMat]  WITH CHECK ADD  CONSTRAINT [FK_ThanhToanTienMat_ThanhToan] FOREIGN KEY([MaGiaoDich])
REFERENCES [dbo].[ThanhToan] ([MaGiaoDich])
GO
ALTER TABLE [dbo].[ThanhToanTienMat] CHECK CONSTRAINT [FK_ThanhToanTienMat_ThanhToan]
GO
ALTER TABLE [dbo].[ThanhToanDienTu]  WITH CHECK ADD  CONSTRAINT [FK_ThanhToanDienTu_ThanhToan] FOREIGN KEY([MaGiaoDich])
REFERENCES [dbo].[ThanhToan] ([MaGiaoDich])
GO
ALTER TABLE [dbo].[ThanhToanDienTu] CHECK CONSTRAINT [FK_ThanhToanDienTu_ThanhToan]
GO
ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD  CONSTRAINT [FK_HoaDon_DonHang] FOREIGN KEY([MaDonHang])
REFERENCES [dbo].[DonHang] ([MaDonHang])
GO
ALTER TABLE [dbo].[HoaDon] CHECK CONSTRAINT [FK_HoaDon_DonHang]
GO
ALTER TABLE [dbo].[PhieuNhapKho]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhapKho_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO
ALTER TABLE [dbo].[PhieuNhapKho] CHECK CONSTRAINT [FK_PhieuNhapKho_NhanVien]
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuNhap_PhieuNhapKho] FOREIGN KEY([MaPhieuNhap])
REFERENCES [dbo].[PhieuNhapKho] ([MaPhieuNhap])
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap] CHECK CONSTRAINT [FK_ChiTietPhieuNhap_PhieuNhapKho]
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuNhap_NguyenVatLieu] FOREIGN KEY([MaNguyenVatLieu])
REFERENCES [dbo].[NguyenVatLieu] ([MaNguyenVatLieu])
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap] CHECK CONSTRAINT [FK_ChiTietPhieuNhap_NguyenVatLieu]
GO
ALTER TABLE [dbo].[PhieuXuatKho]  WITH CHECK ADD  CONSTRAINT [FK_PhieuXuatKho_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO
ALTER TABLE [dbo].[PhieuXuatKho] CHECK CONSTRAINT [FK_PhieuXuatKho_NhanVien]
GO
ALTER TABLE [dbo].[ChiTietPhieuXuat]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuXuat_PhieuXuatKho] FOREIGN KEY([MaPhieuXuat])
REFERENCES [dbo].[PhieuXuatKho] ([MaPhieuXuat])
GO
ALTER TABLE [dbo].[ChiTietPhieuXuat] CHECK CONSTRAINT [FK_ChiTietPhieuXuat_PhieuXuatKho]
GO
ALTER TABLE [dbo].[ChiTietPhieuXuat]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuXuat_NguyenVatLieu] FOREIGN KEY([MaNguyenVatLieu])
REFERENCES [dbo].[NguyenVatLieu] ([MaNguyenVatLieu])
GO
ALTER TABLE [dbo].[ChiTietPhieuXuat] CHECK CONSTRAINT [FK_ChiTietPhieuXuat_NguyenVatLieu]
GO
USE [master]
GO
ALTER DATABASE [QLCP] SET  READ_WRITE 
GO
USE [QLCP]
GO

-- 1. Cập nhật ràng buộc CHECK của bảng TaiKhoan để cho phép thêm vai trò N'Admin'
ALTER TABLE [dbo].[TaiKhoan] DROP CONSTRAINT [CK_TaiKhoan_VaiTro]
GO

ALTER TABLE [dbo].[TaiKhoan] WITH CHECK ADD CONSTRAINT [CK_TaiKhoan_VaiTro]
CHECK ([VaiTro] IN (N'Admin', N'Quản lý', N'Thu ngân', N'Phục vụ', N'Pha chế', N'Nhân Viên Kho'))
GO

-- 2. Thêm một nhân viên đại diện cho Admin (vì TaiKhoan yêu cầu khóa ngoại MaNhanVien và NOT NULL)
INSERT [dbo].[NhanVien] ([MaNhanVien], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [DiaChi], [ViTriCongViec])
VALUES (N'NV000', N'Quản trị viên Hệ thống', CAST(N'1990-01-01' AS Date), N'Khác', N'0900000000', N'Hệ thống', N'Admin')
GO

-- 3. Thêm tài khoản Admin (mật khẩu mặc định là '123456' đã băm SHA-256 giống các tài khoản khác)
INSERT [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [MaNhanVien])
VALUES (N'TK000', N'admin', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Admin', N'Đang hoạt động', N'NV000')
GO
