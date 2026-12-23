using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmDatMon : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam,
            [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        private readonly BLLLoaiSanPham bllLoai = new BLLLoaiSanPham();
        private readonly BLLSanPham bllSanPham = new BLLSanPham();
        private readonly BLLDonHang bllDonHang = new BLLDonHang();

        private readonly string maNVHienTai;
        private readonly string maDHKhoiTao;
        private DTODonHang donHangHienTai;
        private List<DTOChiTietDonHang> dsChiTietHienTai = new List<DTOChiTietDonHang>();
        private bool dangNapDuLieu = true;
        private static string maDonDangLam; // static: giữ lại khi chuyển màn hình

        // Lưu màu gốc: [0] = nền, [1] = chữ, [2] = viền
        private readonly Dictionary<Button, Color[]> mauGoc = new Dictionary<Button, Color[]>();

        private class LopPhuToi : Form
        {
            public LopPhuToi()
            {
                FormBorderStyle = FormBorderStyle.None;
                StartPosition = FormStartPosition.Manual;
                ShowInTaskbar = false;
                BackColor = Color.Black;
                Opacity = 0.55; // độ tối
            }

            protected override bool ShowWithoutActivation { get { return true; } }

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams cp = base.CreateParams;
                    cp.ExStyle |= 0x08000000; // không giành focus của màn hình chính
                    return cp;
                }
            }
        }

        private LopPhuToi lopPhu;
        private frmTaoDonMoi formTao;
        private Form cuaSoChinh;

        public frmDatMon(string maNV = null, string maDH = null)
        {
            InitializeComponent();
            maNVHienTai = maNV;
            maDHKhoiTao = maDH;
            SizeChanged += (s, e) => LenLichLopPhu();
        }

        private void frmDatMon_Load(object sender, EventArgs e)
        {
            SendMessage(txtTimMon.Handle, EM_SETCUEBANNER, 0, "Nhập mã hoặc tên món...");

            bool taiThanhCong = false;
            try
            {
                dangNapDuLieu = true;
                NapDanhMucLoai();
                NapThucDon();

                string maCanMo = !string.IsNullOrWhiteSpace(maDHKhoiTao) ? maDHKhoiTao : maDonDangLam;

                if (!string.IsNullOrWhiteSpace(maCanMo))
                    TaiLaiDonHang(maCanMo);
                else
                    LamMoiKhungDonHang();

                taiThanhCong = true;
                if (donHangHienTai != null && donHangHienTai.TrangThai != "Chưa thanh toán")
                    LamMoiKhungDonHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu đặt món: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangNapDuLieu = false;
            }

            // Vào từ menu (không có sẵn mã đơn) -> tự mở cửa sổ tạo đơn
            if (taiThanhCong && string.IsNullOrWhiteSpace(maDHKhoiTao))
            {
                // BeginInvoke: đợi màn hình Đặt món hiện xong rồi mới mở
                BeginInvoke((Action)(() => btnTaoDonMoi_Click(btnTaoDonMoi, EventArgs.Empty)));
            }
        }

        private void NapDanhMucLoai()
        {
            List<DTOLoaiSanPham> dsLoai = new List<DTOLoaiSanPham>
            {
                new DTOLoaiSanPham { MaLoai = "", TenLoai = "Tất cả" }
            };
            dsLoai.AddRange(bllLoai.loadLoaiSanPham());

            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";
            cboLoai.DataSource = dsLoai;
            cboLoai.SelectedIndex = 0;
        }

        private void NapThucDon()
        {
            string tuKhoa = txtTimMon.Text.Trim();
            string maLoai = cboLoai.SelectedValue != null ? cboLoai.SelectedValue.ToString() : "";
            List<DTOSanPham> dsSP = bllSanPham.timVaLocSanPham(tuKhoa, maLoai);

            dgvDoUong.DataSource = null;
            dgvDoUong.DataSource = dsSP;
        }

        private void TaiLaiDonHang(string maDH)
        {
            donHangHienTai = bllDonHang.LayDonHangTheoMa(maDH);
            if (donHangHienTai == null)
            {
                LamMoiKhungDonHang();
                return;
            }

            dsChiTietHienTai = bllDonHang.LayChiTietDonHang(maDH);

            lblMaDHVal.Text = donHangHienTai.MaDonHang;
            lblHinhThucVal.Text = donHangHienTai.HinhThuc;
            lblBanVal.Text = donHangHienTai.HinhThuc == "Tại chỗ"
                ? donHangHienTai.TenBan
                : "Không dùng bàn";
            lblHoiVienVal.Text = string.IsNullOrEmpty(donHangHienTai.MaHoiVien)
                ? "(Chưa gắn)"
                : string.Format("{0} - {1}", donHangHienTai.MaHoiVien, donHangHienTai.TenHoiVien);
            lblTrangThaiDon.Text = donHangHienTai.TrangThai;

            dgvChiTietDon.DataSource = null;
            dgvChiTietDon.DataSource = dsChiTietHienTai;
            txtTongTien.Text = donHangHienTai.TongTien.ToString("N0");

            CapNhatTrangThaiNut();
        }

        private void LamMoiKhungDonHang()
        {
            donHangHienTai = null;
            dsChiTietHienTai.Clear();

            lblMaDHVal.Text = "--";
            lblHinhThucVal.Text = "--";
            lblBanVal.Text = "--";
            lblHoiVienVal.Text = "--";
            lblTrangThaiDon.Text = "Chưa có đơn hàng";

            dgvChiTietDon.DataSource = null;
            txtTongTien.Text = "0";

            CapNhatTrangThaiNut();
        }

        private void CapNhatTrangThaiNut()
        {
            bool coDon = donHangHienTai != null && donHangHienTai.TrangThai == "Chưa thanh toán";
            bool coMon = dsChiTietHienTai.Count > 0;

            pnlMain.Enabled = coDon; // chặn cả bàn phím ở khu giữa
            btnThemMon.Enabled = coDon;
            btnSuaMon.Enabled = coDon && coMon;
            btnXoaMon.Enabled = coDon && coMon;
            btnHuyDon.Enabled = coDon;
            btnGanHoiVien.Enabled = coDon;
            btnThanhToan.Enabled = coDon && coMon;

            btnThanhToan.BackColor = btnThanhToan.Enabled
                ? Color.FromArgb(232, 105, 47)
                : Color.FromArgb(228, 200, 178);
            maDonDangLam = coDon ? donHangHienTai.MaDonHang : null;

            btnTaoDonMoi.Enabled = !coDon;
            btnTaoDonMoi.BackColor = coDon ? Color.FromArgb(200, 200, 200) : Color.FromArgb(232, 105, 47);
            btnTaoDonMoi.FlatAppearance.BorderColor = btnTaoDonMoi.BackColor;
            LenLichLopPhu();
        }

        private void LenLichLopPhu()
        {
            // Đợi giao diện vẽ xong rồi mới phủ
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke((Action)CapNhatLopPhu);
        }

        private void CapNhatLopPhu()
        {
            if (IsDisposed) return;

            if (cuaSoChinh == null)
            {
                cuaSoChinh = TopLevelControl as Form;
                if (cuaSoChinh == null) return;
                cuaSoChinh.Move += CuaSoChinh_ThayDoi;
                cuaSoChinh.Resize += CuaSoChinh_ThayDoi;
                Disposed += DonLopPhu;
            }

            if (cuaSoChinh.WindowState == FormWindowState.Minimized) return;

            bool coDon = donHangHienTai != null && donHangHienTai.TrangThai == "Chưa thanh toán";
            if (coDon && formTao == null)
            {
                if (lopPhu != null) lopPhu.Hide();
                return;
            }

            if (lopPhu == null) lopPhu = new LopPhuToi();
            lopPhu.Bounds = RectangleToScreen(ClientRectangle);

            Region vung = new Region(new Rectangle(Point.Empty, lopPhu.Size));
            if (formTao == null) // chừa lỗ cho nút Tạo đơn mới
                vung.Exclude(RectangleToClient(btnTaoDonMoi.RectangleToScreen(btnTaoDonMoi.ClientRectangle)));
            lopPhu.Region = vung;

            if (!lopPhu.Visible) lopPhu.Show(cuaSoChinh);
        }

        private void CuaSoChinh_ThayDoi(object sender, EventArgs e)
        {
            CapNhatLopPhu();
        }

        private void DonLopPhu(object sender, EventArgs e)
        {
            cuaSoChinh.Move -= CuaSoChinh_ThayDoi;
            cuaSoChinh.Resize -= CuaSoChinh_ThayDoi;
            if (formTao != null)
            {
                formTao.FormClosed -= FormTao_FormClosed;
                formTao.Dispose();
            }
            if (lopPhu != null) lopPhu.Dispose();
        }

        private void txtTimMon_TextChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu) return;
            try
            {
                NapThucDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm đồ uống: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu) return;
            try
            {
                NapThucDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc loại đồ uống: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTaoDonMoi_Click(object sender, EventArgs e)
        {
            if (formTao != null) return;

            formTao = new frmTaoDonMoi { StartPosition = FormStartPosition.Manual, ShowInTaskbar = false };
            formTao.FormClosed += FormTao_FormClosed;
            CapNhatLopPhu();
            if (lopPhu == null) return;

            Rectangle khung = lopPhu.Bounds;
            formTao.Location = new Point(
                khung.Left + (khung.Width - formTao.Width) / 2,
                khung.Top + (khung.Height - formTao.Height) / 2);
            formTao.Show(lopPhu); // không dùng ShowDialog nên menu vẫn bấm được
        }

        private void FormTao_FormClosed(object sender, FormClosedEventArgs e)
        {
            frmTaoDonMoi f = (frmTaoDonMoi)sender;
            f.Hide(); // Ẩn ngay cửa sổ Tạo đơn trước khi hiện MessageBox
            formTao = null;
            CapNhatLopPhu();

            if (f.DialogResult != DialogResult.OK) return;

            try
            {
                DTODonHang dhMoi = bllDonHang.TaoDonHang(f.HinhThucDaChon, f.MaBanDaChon, maNVHienTai);
                TaiLaiDonHang(dhMoi.MaDonHang);
                MessageBox.Show("Đã tạo đơn hàng " + dhMoi.MaDonHang + " thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tạo được đơn hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThemMon_Click(object sender, EventArgs e)
        {
            ThemMonDangChon();
        }

        private void dgvDoUong_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !btnThemMon.Enabled) return;
            ThemMonDangChon();
        }

        private void ThemMonDangChon()
        {
            if (donHangHienTai == null)
            {
                MessageBox.Show("Vui lòng bấm \"+ Tạo đơn mới\" trước khi thêm món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DTOSanPham sp = dgvDoUong.CurrentRow != null
                ? dgvDoUong.CurrentRow.DataBoundItem as DTOSanPham
                : null;
            if (sp == null)
            {
                MessageBox.Show("Vui lòng chọn một đồ uống trong danh sách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (frmNhapMon f = new frmNhapMon(
                "THÊM MÓN VÀO ĐƠN",
                string.Format("{0}  —  {1:N0} đ", sp.TenSanPham, sp.GiaBan),
                1,
                ""))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    bllDonHang.ThemMonVaoDon(donHangHienTai.MaDonHang, sp.MaSanPham, f.SoLuong, f.YeuCau);
                    TaiLaiDonHang(donHangHienTai.MaDonHang);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thêm được món: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSuaMon_Click(object sender, EventArgs e)
        {
            SuaMonDangChon();
        }

        private void dgvChiTietDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !btnSuaMon.Enabled) return;
            SuaMonDangChon();
        }

        private void SuaMonDangChon()
        {
            if (donHangHienTai == null) return;

            DTOChiTietDonHang ct = dgvChiTietDon.CurrentRow != null
                ? dgvChiTietDon.CurrentRow.DataBoundItem as DTOChiTietDonHang
                : null;
            if (ct == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng món cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (frmNhapMon f = new frmNhapMon(
                "SỬA MÓN TRONG ĐƠN",
                string.Format("{0}  —  {1:N0} đ", ct.TenSanPham, ct.DonGia),
                ct.SoLuong,
                ct.YeuCau))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    bllDonHang.SuaMonTrongDon(ct.MaCTDH, donHangHienTai.MaDonHang, f.SoLuong, f.YeuCau);
                    TaiLaiDonHang(donHangHienTai.MaDonHang);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không sửa được món: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (donHangHienTai == null) return;

            DTOChiTietDonHang ct = dgvChiTietDon.CurrentRow != null
                ? dgvChiTietDon.CurrentRow.DataBoundItem as DTOChiTietDonHang
                : null;
            if (ct == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng món cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult kq = MessageBox.Show(
                string.Format("Bạn có chắc muốn xóa món \"{0}\" (SL: {1}) khỏi đơn?", ct.TenSanPham, ct.SoLuong),
                "Xác nhận xóa món", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                bllDonHang.XoaMonKhoiDon(ct.MaCTDH, donHangHienTai.MaDonHang);
                TaiLaiDonHang(donHangHienTai.MaDonHang);

                if (dsChiTietHienTai.Count == 0)
                {
                    MessageBox.Show("Đơn hàng hiện chưa còn món nào. Bạn có thể thêm món mới hoặc hủy đơn.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xóa được món: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGanHoiVien_Click(object sender, EventArgs e)
        {
            if (donHangHienTai == null) return;

            DTOHoiVien hvMoi;
            using (frmGanHoiVien f = new frmGanHoiVien())
            {
                if (f.ShowDialog(this) != DialogResult.OK || f.HoiVienDaChon == null) return;
                hvMoi = f.HoiVienDaChon;
            }

            if (!string.IsNullOrEmpty(donHangHienTai.MaHoiVien) && donHangHienTai.MaHoiVien != hvMoi.MaHoiVien)
            {
                DialogResult kq = MessageBox.Show(
                    string.Format("Đơn đang gắn hội viên {0} - {1}.\nBạn có muốn thay bằng {2} - {3} không?",
                        donHangHienTai.MaHoiVien, donHangHienTai.TenHoiVien, hvMoi.MaHoiVien, hvMoi.HoTen),
                    "Xác nhận đổi hội viên", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq != DialogResult.Yes) return;
            }

            try
            {
                if (bllDonHang.GanHoiVien(donHangHienTai.MaDonHang, hvMoi.MaHoiVien))
                {
                    TaiLaiDonHang(donHangHienTai.MaDonHang);
                    MessageBox.Show("Đã gắn hội viên " + hvMoi.HoTen + " vào đơn hàng!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không thể gắn hội viên (đơn có thể đã thanh toán hoặc đã hủy).",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gắn hội viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            if (donHangHienTai == null) return;

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn hủy đơn hàng " + donHangHienTai.MaDonHang + "?\nToàn bộ món trong đơn sẽ bị hủy.",
                "Xác nhận hủy đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (kq != DialogResult.Yes) return;

            try
            {
                bllDonHang.HuyDonHang(donHangHienTai.MaDonHang);
                MessageBox.Show("Hủy đơn hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiKhungDonHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không hủy được đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (donHangHienTai == null || dsChiTietHienTai.Count == 0) return;

            frmMain main = TopLevelControl as frmMain;
            if (main == null) return;

            string maDH = donHangHienTai.MaDonHang;
            main.BeginInvoke((Action)(() => main.MoThanhToan(maDH)));
        }
    }
}