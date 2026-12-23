using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmSanPham : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private class MucLoaiSanPham
        {
            public string MaLoai { get; set; } = "";
            public string TenHienThi { get; set; } = "";
        }

        private readonly BLLSanPham bLLSanPham = new BLLSanPham();
        private readonly BLLLoaiSanPham bLLLoaiSanPham = new BLLLoaiSanPham();

        private readonly Color MauCam = Color.FromArgb(232, 106, 40);
        private readonly Color MauChuPhu = Color.FromArgb(120, 88, 68);
        private readonly Color MauVienBoLoc = Color.FromArgb(218, 178, 142);
        private readonly Color MauVienO = Color.FromArgb(196, 186, 176);
        private readonly Color MauNenKhoa = Color.FromArgb(245, 240, 235);

        private List<DTOSanPham> danhSachGoc = new List<DTOSanPham>();
        private Dictionary<string, string> banDoTenLoai = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private bool dangMoBoLoc = true;
        private bool dangNapDanhMuc = false;
        private bool dangTaiXong = false;
        private bool dangChonDong = false;
        private string maSanPhamDangChon = "";

        public frmSanPham()
        {
            InitializeComponent();
            // Vẽ lại viền sắc nét khi co giãn kích thước Form trong frmMain
            pnlBoLoc.Resize += (s, e) => pnlBoLoc.Invalidate();
            pnlThongTin.Resize += (s, e) => pnlThongTin.Invalidate();
            pnlTimKiemBox.Resize += (s, e) => pnlTimKiemBox.Invalidate();
            pnlDonGiaTu.Resize += (s, e) => pnlDonGiaTu.Invalidate();
            pnlDonGiaDen.Resize += (s, e) => pnlDonGiaDen.Invalidate();
            pnlMaSanPham.Resize += (s, e) => pnlMaSanPham.Invalidate();
            pnlTenSanPham.Resize += (s, e) => pnlTenSanPham.Invalidate();
            pnlDonGia.Resize += (s, e) => pnlDonGia.Invalidate();
            pnlMoTa.Resize += (s, e) => pnlMoTa.Invalidate();
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            SendMessage(txtTimKiem.Handle, EM_SETCUEBANNER, (IntPtr)1, "Nhập mã, tên hoặc loại sản phẩm...");
            SendMessage(txtMaSanPham.Handle, EM_SETCUEBANNER, (IntPtr)1, "VD: SP016");
            SendMessage(txtDonGia.Handle, EM_SETCUEBANNER, (IntPtr)1, "VD: 35000");
            SendMessage(txtMoTa.Handle, EM_SETCUEBANNER, (IntPtr)1, "Có thể để trống");

            TaiDuLieuTuSQL(false);
            DatLaiFormNhap();
            dangTaiXong = true;
        }

        private void CauHinhLuoi()
        {
            if (dgvSanPham.Columns["MaSanPham"] != null)
                dgvSanPham.Columns["MaSanPham"].HeaderText = "Mã sản phẩm";

            if (dgvSanPham.Columns["TenSanPham"] != null)
                dgvSanPham.Columns["TenSanPham"].HeaderText = "Tên sản phẩm";

            if (dgvSanPham.Columns["DonGia"] != null)
            {
                dgvSanPham.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvSanPham.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvSanPham.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvSanPham.Columns["DonGia"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvSanPham.Columns["MoTa"] != null)
                dgvSanPham.Columns["MoTa"].HeaderText = "Mô tả";

            if (dgvSanPham.Columns["TrangThai"] != null)
                dgvSanPham.Columns["TrangThai"].HeaderText = "Trạng thái";

            if (dgvSanPham.Columns["MaLoai"] != null)
                dgvSanPham.Columns["MaLoai"].HeaderText = "Mã loại";
        }

        // ==================== 1. TẢI DỮ LIỆU TỪ SQL ====================

        private void TaiDuLieuTuSQL(bool giuBoLoc)
        {
            try
            {
                dangNapDanhMuc = true;
                string maLoaiLocCu = giuBoLoc ? (cboLoaiSanPham.SelectedValue as string ?? "") : "";
                banDoTenLoai.Clear();

                List<DTOLoaiSanPham> dsLoai = bLLLoaiSanPham.loadLoaiSanPham();

                List<DTOLoaiSanPham> nguonComboLoc = new List<DTOLoaiSanPham>
                {
                    new DTOLoaiSanPham { MaLoai = "", TenLoai = "Tất cả" }
                };
                List<MucLoaiSanPham> nguonComboNhap = new List<MucLoaiSanPham>();

                if (dsLoai != null)
                {
                    foreach (DTOLoaiSanPham loai in dsLoai)
                    {
                        if (string.IsNullOrWhiteSpace(loai.MaLoai)) continue;
                        string ma = loai.MaLoai.Trim();
                        string ten = loai.TenLoai ?? "";
                        banDoTenLoai[ma] = ten;

                        nguonComboLoc.Add(new DTOLoaiSanPham { MaLoai = ma, TenLoai = ten });
                        nguonComboNhap.Add(new MucLoaiSanPham
                        {
                            MaLoai = ma,
                            TenHienThi = string.IsNullOrWhiteSpace(ten) ? ma : (ma + " - " + ten)
                        });
                    }
                }

                cboLoaiSanPham.DataSource = null;
                cboLoaiSanPham.DisplayMember = "TenLoai";
                cboLoaiSanPham.ValueMember = "MaLoai";
                cboLoaiSanPham.DataSource = nguonComboLoc;

                if (giuBoLoc && maLoaiLocCu != "" && banDoTenLoai.ContainsKey(maLoaiLocCu))
                    cboLoaiSanPham.SelectedValue = maLoaiLocCu;
                else
                    cboLoaiSanPham.SelectedIndex = 0;

                cboMaLoai.DataSource = null;
                cboMaLoai.DisplayMember = "TenHienThi";
                cboMaLoai.ValueMember = "MaLoai";
                cboMaLoai.DataSource = nguonComboNhap;
                if (cboMaLoai.Items.Count > 0)
                    cboMaLoai.SelectedIndex = 0;

                danhSachGoc = bLLSanPham.loadSanPham() ?? new List<DTOSanPham>();

                if (giuBoLoc)
                {
                    ApDungLoc(false);
                }
                else
                {
                    txtTimKiem.Clear();
                    txtDonGiaTu.Clear();
                    txtDonGiaDen.Clear();
                    HienThiLenLuoi(danhSachGoc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không tải được danh sách sản phẩm:\n" + ex.Message,
                    "Lỗi kết nối dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                dangNapDanhMuc = false;
            }
        }

        private string LayTenLoai(string maLoai)
        {
            if (string.IsNullOrWhiteSpace(maLoai)) return "";
            string ten;
            return banDoTenLoai.TryGetValue(maLoai.Trim(), out ten) ? ten : maLoai.Trim();
        }

        private void HienThiLenLuoi(List<DTOSanPham> ds)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaSanPham", typeof(string));
            dt.Columns.Add("TenSanPham", typeof(string));
            dt.Columns.Add("DonGia", typeof(int));
            dt.Columns.Add("MoTa", typeof(string));
            dt.Columns.Add("TrangThai", typeof(string));
            dt.Columns.Add("MaLoai", typeof(string));

            foreach (DTOSanPham sp in ds)
            {
                dt.Rows.Add(
                    sp.MaSanPham ?? "",
                    sp.TenSanPham ?? "",
                    sp.GiaBan,
                    sp.MoTa ?? "",
                    sp.TrangThai ?? "",
                    sp.MaLoai ?? "");
            }

            dgvSanPham.DataSource = dt;
            CauHinhLuoi();
            dgvSanPham.ClearSelection();
        }

        private DTOSanPham TimTheoMaTrongDanhSach(string maSanPham)
        {
            if (string.IsNullOrWhiteSpace(maSanPham)) return null;
            foreach (DTOSanPham sp in danhSachGoc)
            {
                if (string.Equals((sp.MaSanPham ?? "").Trim(), maSanPham.Trim(), StringComparison.OrdinalIgnoreCase))
                    return sp;
            }
            return null;
        }

        private void DatLaiFormNhap()
        {
            dangChonDong = false;
            maSanPhamDangChon = "";

            txtMaSanPham.ReadOnly = false;
            txtMaSanPham.BackColor = Color.White;
            pnlMaSanPham.BackColor = Color.White;

            txtMaSanPham.Clear();
            txtTenSanPham.Clear();
            txtDonGia.Clear();
            txtMoTa.Clear();

            if (cboMaLoai.Items.Count > 0)
                cboMaLoai.SelectedIndex = 0;

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0; // Mặc định: "Đang kinh doanh"

            lblCheDo.Text = "Chế độ: Thêm sản phẩm mới";
            lblCheDo.ForeColor = MauChuPhu;

            if (dgvSanPham.Rows.Count > 0)
            {
                dgvSanPham.ClearSelection();
                dgvSanPham.CurrentCell = null;
            }
        }

        private void HienThiLenONhap(DTOSanPham sp)
        {
            dangChonDong = true;
            maSanPhamDangChon = (sp.MaSanPham ?? "").Trim();

            txtMaSanPham.Text = maSanPhamDangChon;
            txtMaSanPham.ReadOnly = true;
            txtMaSanPham.BackColor = MauNenKhoa;
            pnlMaSanPham.BackColor = MauNenKhoa;

            txtTenSanPham.Text = sp.TenSanPham ?? "";
            txtDonGia.Text = sp.GiaBan.ToString();
            txtMoTa.Text = sp.MoTa ?? "";

            if (!string.IsNullOrWhiteSpace(sp.TrangThai) && cboTrangThai.Items.Contains(sp.TrangThai))
                cboTrangThai.SelectedItem = sp.TrangThai;
            else if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            if (!string.IsNullOrWhiteSpace(sp.MaLoai))
                cboMaLoai.SelectedValue = sp.MaLoai.Trim();

            lblCheDo.Text = "Đang chọn: " + maSanPhamDangChon + "  (có thể Sửa hoặc Xóa)";
            lblCheDo.ForeColor = MauCam;
        }

        private bool ChonDongTheoMa(string maSanPham)
        {
            foreach (DataGridViewRow row in dgvSanPham.Rows)
            {
                string ma = row.Cells["MaSanPham"].Value?.ToString().Trim() ?? "";
                if (string.Equals(ma, maSanPham, StringComparison.OrdinalIgnoreCase))
                {
                    dgvSanPham.ClearSelection();
                    dgvSanPham.CurrentCell = row.Cells["MaSanPham"];
                    row.Selected = true;

                    DTOSanPham sp = TimTheoMaTrongDanhSach(ma);
                    if (sp != null) HienThiLenONhap(sp);
                    return true;
                }
            }
            return false;
        }

        // ==================== 2. KIỂM TRA DỮ LIỆU THÊM / SỬA ====================

        private bool LayVaKiemTraDuLieu(bool laThemMoi, out DTOSanPham sanPham)
        {
            sanPham = null;

            string maSP = laThemMoi ? (txtMaSanPham.Text ?? "").Trim() : maSanPhamDangChon;
            string tenSP = (txtTenSanPham.Text ?? "").Trim();
            string donGiaText = (txtDonGia.Text ?? "").Trim();
            string moTa = (txtMoTa.Text ?? "").Trim();
            string maLoai = cboMaLoai.SelectedValue as string ?? "";
            string trangThai = cboTrangThai.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(maSP))
            {
                MessageBox.Show("Mã sản phẩm không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSanPham.Focus();
                return false;
            }

            if (laThemMoi)
            {
                if (maSP.Length > 10 || !Regex.IsMatch(maSP, @"^[A-Za-z0-9_-]+$"))
                {
                    MessageBox.Show("Mã sản phẩm chỉ gồm chữ cái không dấu, số, '-' hoặc '_' (tối đa 10 ký tự)!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaSanPham.Focus();
                    return false;
                }

                if (TimTheoMaTrongDanhSach(maSP) != null)
                {
                    MessageBox.Show("Mã sản phẩm '" + maSP + "' đã tồn tại!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaSanPham.Focus();
                    return false;
                }
            }

            if (string.IsNullOrEmpty(tenSP))
            {
                MessageBox.Show("Tên sản phẩm không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSanPham.Focus();
                return false;
            }

            if (tenSP.Length > 100)
            {
                MessageBox.Show("Tên sản phẩm tối đa 100 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSanPham.Focus();
                return false;
            }

            // Ràng buộc UNIQUE trên cột TenSanPham
            foreach (DTOSanPham item in danhSachGoc)
            {
                if (string.Equals((item.TenSanPham ?? "").Trim(), tenSP, StringComparison.OrdinalIgnoreCase))
                {
                    if (laThemMoi || !string.Equals((item.MaSanPham ?? "").Trim(), maSP, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Tên sản phẩm '" + tenSP + "' đã tồn tại!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTenSanPham.Focus();
                        return false;
                    }
                }
            }

            if (string.IsNullOrEmpty(donGiaText))
            {
                MessageBox.Show("Đơn giá không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return false;
            }

            int? giaBan;
            string loiGia;
            if (!PhanTichDonGia(donGiaText, "Đơn giá", out giaBan, out loiGia))
            {
                MessageBox.Show(loiGia, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return false;
            }

            // Ràng buộc CHECK (DonGia > 0) trong bảng SanPham
            if (!giaBan.HasValue || giaBan.Value <= 0)
            {
                MessageBox.Show("Đơn giá phải lớn hơn 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return false;
            }

            if (moTa.Length > 255)
            {
                MessageBox.Show("Mô tả tối đa 255 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMoTa.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(maLoai))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm! (Nếu danh sách trống, hãy thêm Loại sản phẩm trước.)", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaLoai.Focus();
                return false;
            }

            if (trangThai != "Đang kinh doanh" && trangThai != "Ngừng kinh doanh")
            {
                MessageBox.Show("Trạng thái sản phẩm không hợp lệ!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTrangThai.Focus();
                return false;
            }

            sanPham = new DTOSanPham
            {
                MaSanPham = maSP,
                TenSanPham = tenSP,
                DonViTinh = "",
                GiaBan = giaBan.Value,
                MoTa = moTa,
                TrangThai = trangThai,
                MaLoai = maLoai
            };
            return true;
        }

        // ==================== 3. SỰ KIỆN THÊM / SỬA / XÓA / CHỌN DÒNG ====================

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string ma = dgvSanPham.Rows[e.RowIndex].Cells["MaSanPham"].Value?.ToString() ?? "";
            DTOSanPham sp = TimTheoMaTrongDanhSach(ma);
            if (sp != null)
            {
                HienThiLenONhap(sp);
            }
        }

        private void btnNhapMoi_Click(object sender, EventArgs e)
        {
            DatLaiFormNhap();
            txtMaSanPham.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChonDong)
            {
                MessageBox.Show(
                    "Bạn đang chọn sản phẩm '" + maSanPhamDangChon + "'.\n" +
                    "Hãy bấm nút 'Nhập mới' để xóa trắng ô nhập trước khi thêm sản phẩm mới!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DTOSanPham sp;
            if (!LayVaKiemTraDuLieu(true, out sp)) return;

            try
            {
                if (bLLSanPham.themSanPham(sp))
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDuLieuTuSQL(false);
                    DatLaiFormNhap();
                    txtMaSanPham.Focus();
                }
                else
                {
                    MessageBox.Show("Không thêm được sản phẩm!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Mã sản phẩm hoặc Tên sản phẩm đã tồn tại trong CSDL!", "Lỗi trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (ex.Number == 547)
                {
                    MessageBox.Show("Mã loại sản phẩm không tồn tại hoặc dữ liệu không đạt ràng buộc SQL!", "Lỗi ràng buộc",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL khi thêm sản phẩm:\n" + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thêm được sản phẩm:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChonDong)
            {
                MessageBox.Show("Hãy bấm chọn một sản phẩm trên lưới trước khi sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DTOSanPham sp;
            if (!LayVaKiemTraDuLieu(false, out sp)) return;

            try
            {
                if (bLLSanPham.suaSanPham(sp))
                {
                    MessageBox.Show("Cập nhật thông tin sản phẩm thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    string maVuaSua = sp.MaSanPham;
                    TaiDuLieuTuSQL(true);
                    if (!ChonDongTheoMa(maVuaSua))
                    {
                        DatLaiFormNhap();
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm để cập nhật!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Tên sản phẩm đã trùng với một sản phẩm khác!", "Lỗi trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (ex.Number == 547)
                {
                    MessageBox.Show("Dữ liệu cập nhật vi phạm ràng buộc SQL (Đơn giá > 0, Mã loại tồn tại, Trạng thái hợp lệ)!", "Lỗi ràng buộc",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL khi sửa sản phẩm:\n" + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không cập nhật được sản phẩm:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChonDong)
            {
                MessageBox.Show("Hãy bấm chọn một sản phẩm trên lưới trước khi xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maCanXoa = maSanPhamDangChon;
            string tenCanXoa = (txtTenSanPham.Text ?? "").Trim();

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm '" + tenCanXoa + "' (" + maCanXoa + ") không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes) return;

            try
            {
                if (bLLSanPham.xoaSanPham(maCanXoa))
                {
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDuLieuTuSQL(true);
                    DatLaiFormNhap();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm để xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa sản phẩm '" + maCanXoa + "' vì đã phát sinh trong đơn hàng (ChiTietDonHang).\n\n" +
                        "Gợi ý: Hãy đổi Trạng thái sang 'Ngừng kinh doanh' rồi bấm nút 'Sửa'.",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi SQL khi xóa sản phẩm:\n" + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xóa được sản phẩm:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== 4. TÌM KIẾM & LỌC ====================

        private void ApDungLoc(bool hienThongBaoLoi)
        {
            string tuKhoa = (txtTimKiem.Text ?? "").Trim();
            string maLoaiChon = cboLoaiSanPham.SelectedValue as string ?? "";

            int? giaTu;
            string loiTu;
            if (!PhanTichDonGia(txtDonGiaTu.Text, "Đơn giá từ", out giaTu, out loiTu))
            {
                if (hienThongBaoLoi)
                {
                    MessageBox.Show(loiTu, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDonGiaTu.Focus();
                    return;
                }
                giaTu = null;
            }

            int? giaDen;
            string loiDen;
            if (!PhanTichDonGia(txtDonGiaDen.Text, "Đơn giá đến", out giaDen, out loiDen))
            {
                if (hienThongBaoLoi)
                {
                    MessageBox.Show(loiDen, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDonGiaDen.Focus();
                    return;
                }
                giaDen = null;
            }

            if (giaTu.HasValue && giaDen.HasValue && giaTu.Value > giaDen.Value)
            {
                if (hienThongBaoLoi)
                {
                    MessageBox.Show("Đơn giá từ không được lớn hơn Đơn giá đến!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDonGiaTu.Focus();
                    return;
                }
                return;
            }

            List<DTOSanPham> ketQua = new List<DTOSanPham>();
            foreach (DTOSanPham sp in danhSachGoc)
            {
                string ma = sp.MaSanPham ?? "";
                string ten = sp.TenSanPham ?? "";
                string maLoai = sp.MaLoai ?? "";
                string tenLoai = LayTenLoai(maLoai);

                if (maLoaiChon != "" && !string.Equals(maLoai.Trim(), maLoaiChon, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (tuKhoa != "")
                {
                    bool khop =
                        ma.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        ten.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        maLoai.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        tenLoai.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (!khop) continue;
                }

                if (giaTu.HasValue && sp.GiaBan < giaTu.Value)
                    continue;

                if (giaDen.HasValue && sp.GiaBan > giaDen.Value)
                    continue;

                ketQua.Add(sp);
            }

            HienThiLenLuoi(ketQua);
        }

        private bool PhanTichDonGia(string chuoiNhap, string tenO, out int? giaTri, out string loi)
        {
            giaTri = null;
            loi = null;

            string sach = (chuoiNhap ?? "").Trim();
            if (sach == "") return true;

            if (Regex.IsMatch(sach, @"^-\d+([., ]\d+)*$"))
            {
                loi = tenO + " không được là số âm!";
                return false;
            }

            bool laSoThuan = Regex.IsMatch(sach, @"^\d+$");
            bool laSoNganCach = Regex.IsMatch(sach, @"^\d{1,3}([., ]\d{3})+$");
            if (!laSoThuan && !laSoNganCach)
            {
                loi = tenO + " không hợp lệ! Vui lòng nhập số nguyên VNĐ (ví dụ: 35000 hoặc 35,000).";
                return false;
            }

            string soSach = sach.Replace(",", "").Replace(".", "").Replace(" ", "");
            int ketQua;
            if (!int.TryParse(soSach, NumberStyles.None, CultureInfo.InvariantCulture, out ketQua))
            {
                loi = tenO + " vượt quá giới hạn cho phép!";
                return false;
            }

            giaTri = ketQua;
            return true;
        }

        private void btnThuGon_Click(object sender, EventArgs e)
        {
            dangMoBoLoc = !dangMoBoLoc;
            pnlBoLoc.Visible = dangMoBoLoc;

            int topMoi = dangMoBoLoc ? pnlBoLoc.Bottom + 10 : pnlBoLoc.Top;
            int dayBang = pnlThongTin.Top - 10;
            dgvSanPham.Top = topMoi;
            dgvSanPham.Height = Math.Max(120, dayBang - topMoi);

            btnThuGon.Text = dangMoBoLoc ? "Thu gọn" : "Tìm kiếm nâng cao";
            btnThuGon.Invalidate();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieuTuSQL(false);
            DatLaiFormNhap();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            ApDungLoc(true);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!dangTaiXong || dangNapDanhMuc) return;
            ApDungLoc(false);
        }

        private void cboLoaiSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangTaiXong || dangNapDanhMuc) return;
            ApDungLoc(false);
        }

        private void OTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ApDungLoc(true);
            }
        }

        // ==================== 5. VẼ VIỀN & ICON ====================

        private void VeVienO_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            if (pnl == null) return;
            using (Pen pen = new Pen(MauVienO, 1f))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }

        private void pnlKhung_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            if (pnl == null) return;
            using (Pen pen = new Pen(MauVienBoLoc, 1f))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }

        private void btnThuGon_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = 33f;
            float cy = btnThuGon.Height / 2f;

            using (Pen pen = new Pen(MauCam, 1.6f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                if (dangMoBoLoc)
                {
                    e.Graphics.DrawLines(pen, new PointF[]
                    {
                        new PointF(cx - 5f, cy + 2.5f),
                        new PointF(cx, cy - 2.5f),
                        new PointF(cx + 5f, cy + 2.5f)
                    });
                }
                else
                {
                    e.Graphics.DrawLines(pen, new PointF[]
                    {
                        new PointF(cx - 5f, cy - 2.5f),
                        new PointF(cx, cy + 2.5f),
                        new PointF(cx + 5f, cy - 2.5f)
                    });
                }
            }
        }

        private void btnLamMoi_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(14f, 10.5f, 12f, 12f);

            using (Pen pen = new Pen(MauCam, 1.6f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                e.Graphics.DrawArc(pen, rect, 35f, 290f);
                e.Graphics.DrawLines(pen, new PointF[]
                {
                    new PointF(25.9f, 9.6f),
                    new PointF(25.9f, 13.1f),
                    new PointF(22.4f, 13.1f)
                });
            }
        }
    }
}