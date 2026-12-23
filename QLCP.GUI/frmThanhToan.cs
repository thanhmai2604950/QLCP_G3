using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using QLCP.BLL;
using QLCP.DTO;

namespace QLCP.GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly BLLThanhToan _bll = new BLLThanhToan();
        private readonly CultureInfo _viCulture = CultureInfo.GetCultureInfo("vi-VN");
        private readonly string _maDonHangBanDau;

        private DTODonHangChoThanhToan _donHangHienTai;
        private List<DTOChiTietDonHang> _chiTietHienTai = new List<DTOChiTietDonHang>();
        private DTOKetQuaThanhToan _ketQuaHoaDonHienTai;

        private bool _dangTaiDuLieu;
        private bool _giuHoaDonSauKhiTaiLai;

        public bool DaThanhToanThanhCong { get; private set; }
        public DTOKetQuaThanhToan KetQuaThanhToanCuoi { get; private set; }

        public frmThanhToan()
        {
            InitializeComponent();
            CauHinhLuoi();
        }

        public frmThanhToan(string maDonHang) : this()
        {
            _maDonHangBanDau = maDonHang;
        }

        private void CauHinhLuoi()
        {
            dgvDonHang.AutoGenerateColumns = false;
            dgvChiTiet.AutoGenerateColumns = false;

            colDhThoiDiem.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            colDhSoMon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDhTongTien.DefaultCellStyle.Format = "N0";
            colDhTongTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colCtSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colCtDonGia.DefaultCellStyle.Format = "N0";
            colCtDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCtThanhTien.DefaultCellStyle.Format = "N0";
            colCtThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            DataGridViewCellStyle normalFont = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular)
            };
            dgvDonHang.DefaultCellStyle = normalFont;
            dgvChiTiet.DefaultCellStyle = normalFont;
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            if (cboDichVuDienTu.Items.Count > 0) cboDichVuDienTu.SelectedIndex = 0;
            CapNhatGiaoDienPhuongThuc();
            grpDonCho.Visible = false; // bỏ danh sách chờ
            txtMaThamChieu.ReadOnly = true;
            txtMaThamChieu.BackColor = Color.FromArgb(240, 240, 240);
            lblMaThamChieuNote.Text = "(Hệ thống tự sinh)";
            lblGhiChuDienTu.Text = "Hệ thống gửi mã đơn và số tiền tới dịch vụ đã chọn. " +
                "Nếu giao dịch thất bại hoặc quá hạn, vui lòng thanh toán lại cho đến khi thành công.";
            TaoMaThamChieu();

            if (string.IsNullOrWhiteSpace(_maDonHangBanDau))
            {
                HienThiThongTinDonHang(null);
                pnlMain.Enabled = false;
                PhuToi.Gan(this, "Chưa có đơn cần thanh toán.\nHãy vào Đặt món và bấm Thanh toán.");
                return;
            }
            pnlActions.SizeChanged += (s, ev) => XepNutThaoTac();
            XepNutThaoTac();
            btnDong.Text = "← Quay lại đơn hàng";

            try
            {
                TaiMotDon();
            }
            catch (Exception ex)
            {
                btnXacNhanThanhToan.Enabled = false;
                MessageBox.Show("Không tải được đơn hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void XepNutThaoTac()
        {
            const int khoangCach = 8;
            int rong = pnlActions.ClientSize.Width - khoangCach * 2;

            // Xác nhận 42%, In hóa đơn 23%, Quay lại phần còn lại (35%)
            btnXacNhanThanhToan.Width = rong * 42 / 100;

            btnInHoaDon.Left = btnXacNhanThanhToan.Right + khoangCach;
            btnInHoaDon.Width = rong * 23 / 100;

            btnDong.Left = btnInHoaDon.Right + khoangCach;
            btnDong.Width = pnlActions.ClientSize.Width - btnDong.Left;
        }
        private void TaiMotDon()
        {
            _donHangHienTai = _bll.LayDanhSachDonChoThanhToan(null).Find(d =>
                string.Equals(d.MaDonHang, _maDonHangBanDau, StringComparison.OrdinalIgnoreCase));

            _chiTietHienTai = _donHangHienTai == null
                ? new List<DTOChiTietDonHang>()
                : _bll.LayChiTietDonHang(_donHangHienTai.MaDonHang);

            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _chiTietHienTai;

            if (_donHangHienTai != null)
            {
                decimal tong = 0m;
                foreach (DTOChiTietDonHang item in _chiTietHienTai)
                    tong += (decimal)item.SoLuong * item.DonGia;

                _donHangHienTai.TongTien = tong;
                _donHangHienTai.SoDongMon = _chiTietHienTai.Count;
            }

            HienThiThongTinDonHang(_donHangHienTai);
            btnXacNhanThanhToan.Enabled = _donHangHienTai != null;
        }
        private void TaiDanhSachDonCho(string tuKhoa, string maDonCanChon)
        {
            if (!string.IsNullOrWhiteSpace(_maDonHangBanDau))
            {
                grpDonCho.Visible = false; // ẩn danh sách, chi tiết món tự giãn ra
                TaiMotDon();
                return;
            }
            try
            {
                _dangTaiDuLieu = true;
                List<DTODonHangChoThanhToan> danhSach = _bll.LayDanhSachDonChoThanhToan(tuKhoa);
                dgvDonHang.DataSource = null;
                dgvDonHang.DataSource = danhSach;

                if (danhSach.Count == 0)
                {
                    _donHangHienTai = null;
                    _chiTietHienTai = new List<DTOChiTietDonHang>();
                    dgvChiTiet.DataSource = null;
                    HienThiThongTinDonHang(null);
                    btnXacNhanThanhToan.Enabled = false;
                    return;
                }

                int viTriChon = 0;
                if (!string.IsNullOrWhiteSpace(maDonCanChon))
                {
                    for (int i = 0; i < danhSach.Count; i++)
                    {
                        if (string.Equals(danhSach[i].MaDonHang, maDonCanChon.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            viTriChon = i;
                            break;
                        }
                    }
                }

                dgvDonHang.ClearSelection();
                dgvDonHang.Rows[viTriChon].Selected = true;
                dgvDonHang.CurrentCell = dgvDonHang.Rows[viTriChon].Cells[0];
                _dangTaiDuLieu = false;

                if (!_giuHoaDonSauKhiTaiLai)
                {
                    ChonDonHangDangHighlight();
                }
                else
                {
                    // Sau khi vừa thanh toán xong: cập nhật đơn mới ở bên trái nhưng vẫn giữ bản hóa đơn vừa in
                    DTODonHangChoThanhToan dhMoi = dgvDonHang.Rows[viTriChon].DataBoundItem as DTODonHangChoThanhToan;
                    _donHangHienTai = dhMoi;
                    if (dhMoi != null)
                    {
                        _chiTietHienTai = _bll.LayChiTietDonHang(dhMoi.MaDonHang);
                        dgvChiTiet.DataSource = null;
                        dgvChiTiet.DataSource = _chiTietHienTai;
                        HienThiThongTinDonHang(dhMoi);
                        btnXacNhanThanhToan.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách đơn hàng chờ thanh toán.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _dangTaiDuLieu = false;
                _giuHoaDonSauKhiTaiLai = false;
            }
        }

        private void dgvDonHang_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangTaiDuLieu)
            {
                return;
            }
            ChonDonHangDangHighlight();
        }

        private void ChonDonHangDangHighlight()
        {
            if (dgvDonHang.SelectedRows.Count == 0)
            {
                _donHangHienTai = null;
                _chiTietHienTai = new List<DTOChiTietDonHang>();
                dgvChiTiet.DataSource = null;
                HienThiThongTinDonHang(null);
                btnXacNhanThanhToan.Enabled = false;
                return;
            }

            DTODonHangChoThanhToan dh = dgvDonHang.SelectedRows[0].DataBoundItem as DTODonHangChoThanhToan;
            if (dh == null)
            {
                return;
            }

            _donHangHienTai = dh;
            try
            {
                _chiTietHienTai = _bll.LayChiTietDonHang(dh.MaDonHang);
                dgvChiTiet.DataSource = null;
                dgvChiTiet.DataSource = _chiTietHienTai;

                decimal tongTinhLai = 0m;
                foreach (DTOChiTietDonHang item in _chiTietHienTai)
                {
                    tongTinhLai += (decimal)item.SoLuong * item.DonGia;
                }
                _donHangHienTai.TongTien = tongTinhLai;
                _donHangHienTai.SoDongMon = _chiTietHienTai.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải chi tiết đơn hàng.\nChi tiết: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            // Khi chuyển sang đơn chờ khác, reset ô nhập tiền và bản xem trước hóa đơn cũ
            txtTienKhachDua.Clear();
            txtMaThamChieu.Clear();
            chkGiaLapThatBai.Checked = false;
            lblCanhBaoTienMat.Text = string.Empty;
            lblTienTraLaiVal.Text = "0 đ";
            lblTienTraLaiVal.ForeColor = Color.FromArgb(46, 125, 50);

            if (!_giuHoaDonSauKhiTaiLai)
            {
                _ketQuaHoaDonHienTai = null;
                rtbHoaDonPreview.Clear();
                btnInHoaDon.Enabled = false;
            }

            HienThiThongTinDonHang(_donHangHienTai);
            btnXacNhanThanhToan.Enabled = true;
        }

        private void HienThiThongTinDonHang(DTODonHangChoThanhToan dh)
        {
            if (dh == null)
            {
                lblMaDonHangVal.Text = "-";
                lblHinhThucVal.Text = "-";
                lblBanVal.Text = "-";
                lblThuNganVal.Text = "-";
                lblHoiVienVal.Text = "Khách vãng lai";
                lblDiemVal.Text = "-";
                lblTongTienVal.Text = "0 đ";
                return;
            }

            lblMaDonHangVal.Text = dh.MaDonHang;
            lblHinhThucVal.Text = string.IsNullOrEmpty(dh.HinhThucPhucVu) ? "-" : dh.HinhThucPhucVu;
            lblBanVal.Text = dh.TenBanHienThi;
            lblThuNganVal.Text = string.IsNullOrEmpty(dh.TenNhanVien) ? dh.MaNhanVien : dh.TenNhanVien;

            if (!string.IsNullOrEmpty(dh.MaHoiVien))
            {
                string tenHv = string.IsNullOrEmpty(dh.TenHoiVien) ? dh.MaHoiVien : dh.TenHoiVien;
                lblHoiVienVal.Text = tenHv + " (" + dh.MaHoiVien + ")";
                lblDiemVal.Text = dh.DiemHienTai.ToString("N0", _viCulture) + " điểm";
            }
            else
            {
                lblHoiVienVal.Text = "Khách vãng lai";
                lblDiemVal.Text = "-";
            }

            lblTongTienVal.Text = DinhDangTien(dh.TongTien);
        }

        private void rdoPhuongThuc_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatGiaoDienPhuongThuc();
        }

        private void CapNhatGiaoDienPhuongThuc()
        {
            bool laTienMat = rdoTienMat.Checked;
            pnlTienMat.Visible = laTienMat;
            pnlDienTu.Visible = !laTienMat;

            if (laTienMat)
            {
                TinhVaHienThiTienTraLai();
            }
        }

        private void txtTienKhachDua_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số, phím Backspace và dấu phân tách nghìn
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void txtTienKhachDua_TextChanged(object sender, EventArgs e)
        {
            TinhVaHienThiTienTraLai();
        }

        private void TinhVaHienThiTienTraLai()
        {
            lblCanhBaoTienMat.Text = string.Empty;

            if (_donHangHienTai == null)
            {
                lblTienTraLaiVal.Text = "0 đ";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTienKhachDua.Text))
            {
                lblTienTraLaiVal.Text = "0 đ";
                lblTienTraLaiVal.ForeColor = Color.FromArgb(46, 125, 50);
                return;
            }

            decimal tienKhachDua;
            if (!ThuChuyenDoiSoTien(txtTienKhachDua.Text, out tienKhachDua))
            {
                lblTienTraLaiVal.Text = "0 đ";
                lblCanhBaoTienMat.Text = "Số tiền không hợp lệ";
                return;
            }

            decimal tienTraLai;
            if (_bll.KiemTraTienKhachDua(_donHangHienTai.TongTien, tienKhachDua, out tienTraLai))
            {
                lblTienTraLaiVal.ForeColor = Color.FromArgb(46, 125, 50);
                lblTienTraLaiVal.Text = DinhDangTien(tienTraLai);
            }
            else
            {
                decimal conThieu = _donHangHienTai.TongTien - tienKhachDua;
                lblTienTraLaiVal.ForeColor = Color.FromArgb(198, 40, 40);
                lblTienTraLaiVal.Text = "Thiếu " + DinhDangTien(conThieu > 0m ? conThieu : 0m);
                lblCanhBaoTienMat.Text = "Số tiền không hợp lệ";
            }
        }

        private void btnTienDung_Click(object sender, EventArgs e)
        {
            if (_donHangHienTai != null)
            {
                txtTienKhachDua.Text = _donHangHienTai.TongTien.ToString("0");
            }
        }

        private void btnMenhGia_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag != null)
            {
                txtTienKhachDua.Text = btn.Tag.ToString();
            }
        }

        private void btnXoaTien_Click(object sender, EventArgs e)
        {
            txtTienKhachDua.Clear();
            txtTienKhachDua.Focus();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSachDonCho(txtTimKiem.Text, null);
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachDonCho(txtTimKiem.Text, null);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSachDonCho(null, null);
        }

        private void btnXacNhanThanhToan_Click(object sender, EventArgs e)
        {
            if (_donHangHienTai == null)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần thanh toán.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_chiTietHienTai == null || _chiTietHienTai.Count == 0)
            {
                MessageBox.Show("Đơn hàng chưa có món nào, không thể thanh toán.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DTOYeuCauThanhToan request = new DTOYeuCauThanhToan
            {
                MaDonHang = _donHangHienTai.MaDonHang
            };

            if (rdoTienMat.Checked)
            {
                decimal tienKhachDua;
                decimal tienTraLai;
                if (!ThuChuyenDoiSoTien(txtTienKhachDua.Text, out tienKhachDua)
                    || !_bll.KiemTraTienKhachDua(_donHangHienTai.TongTien, tienKhachDua, out tienTraLai))
                {
                    MessageBox.Show("Số tiền không hợp lệ", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTienKhachDua.Focus();
                    txtTienKhachDua.SelectAll();
                    return;
                }

                request.PhuongThuc = BLLThanhToan.PhuongThucTienMat;
                request.SoTienKhachDua = tienKhachDua;

                DialogResult confirm = MessageBox.Show(
                    "Xác nhận thanh toán tiền mặt cho đơn " + _donHangHienTai.MaDonHang + "?\n\n" +
                    "Tổng tiền: " + DinhDangTien(_donHangHienTai.TongTien) + "\n" +
                    "Khách đưa: " + DinhDangTien(tienKhachDua) + "\n" +
                    "Tiền trả lại: " + DinhDangTien(tienTraLai),
                    "Xác nhận thanh toán",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }
            else
            {
                if (cboDichVuDienTu.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn dịch vụ thanh toán điện tử.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                request.PhuongThuc = BLLThanhToan.PhuongThucDienTu;
                request.TenDichVu = cboDichVuDienTu.SelectedItem.ToString();
                request.MaThamChieu = txtMaThamChieu.Text;
                request.GiaLapThatBai = chkGiaLapThatBai.Checked;

                DialogResult confirm = MessageBox.Show(
                    "Gửi yêu cầu thanh toán điện tử qua " + request.TenDichVu + " cho đơn " + _donHangHienTai.MaDonHang + "?\n\n" +
                    "Số tiền: " + DinhDangTien(_donHangHienTai.TongTien),
                    "Xác nhận thanh toán điện tử",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            Cursor = Cursors.WaitCursor;
            DTOKetQuaThanhToan ketQua;
            try
            {
                ketQua = _bll.ThanhToanDonHang(request);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (!ketQua.ThanhCong)
            {
                string loi = rdoDienTu.Checked && chkGiaLapThatBai.Checked
                    ? "Giao dịch thất bại hoặc quá hạn."
                    : ketQua.ThongBao;

                MessageBox.Show(loi + "\nVui lòng thực hiện thanh toán lại.", "Thanh toán không thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (rdoDienTu.Checked)
                {
                    TaoMaThamChieu(); // mỗi lần thử lại dùng mã mới
                }
                else
                {
                    txtTienKhachDua.Focus();
                    txtTienKhachDua.SelectAll();
                }
                return;
            }

            // Thành công: hiển thị hóa đơn, bật nút In hóa đơn, làm mới danh sách đơn chờ
            _ketQuaHoaDonHienTai = ketQua;
            KetQuaThanhToanCuoi = ketQua;
            DaThanhToanThanhCong = true;

            rtbHoaDonPreview.Text = TaoNoiDungHoaDonText(ketQua);
            rtbHoaDonPreview.Text = TaoNoiDungHoaDonText(ketQua);
            btnInHoaDon.Enabled = true;

            StringBuilder thongBao = new StringBuilder();
            thongBao.AppendLine("Thanh toán thành công!");
            thongBao.AppendLine("Mã hóa đơn: " + ketQua.HoaDon.MaHoaDon);
            thongBao.AppendLine("Tổng tiền: " + DinhDangTien(ketQua.HoaDon.TongTien));
            if (ketQua.ThanhToan.PhuongThuc == BLLThanhToan.PhuongThucTienMat)
            {
                thongBao.AppendLine("Tiền trả lại: " + DinhDangTien(ketQua.TienTraLai));
            }
            else
            {
                thongBao.AppendLine("Dịch vụ: " + ketQua.TenDichVu);
                thongBao.AppendLine("Mã tham chiếu: " + ketQua.MaThamChieu);
            }
            if (!string.IsNullOrEmpty(ketQua.DonHang.MaHoiVien))
            {
                thongBao.AppendLine("Điểm cộng hội viên: +" + ketQua.DiemCong + " (tổng: " + ketQua.DiemSauKhiCong + " điểm)");
            }

            MessageBox.Show(thongBao.ToString(), "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Đã trả tiền: khóa nút xác nhận, mở lại menu
            btnXacNhanThanhToan.Enabled = false;
            grpPhuongThuc.Enabled = false;
            btnDong.Text = "Đóng";

            frmMain main = TopLevelControl as frmMain;
            if (main != null) main.KhoaMenu(false);
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (_ketQuaHoaDonHienTai == null || _ketQuaHoaDonHienTai.HoaDon == null)
            {
                MessageBox.Show("Chưa có hóa đơn để in.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                printDocHoaDon.DocumentName = _ketQuaHoaDonHienTai.HoaDon.MaHoaDon;
                printPreviewHoaDon.ShowDialog(this);
            }
            catch (Exception)
            {
                MessageBox.Show("Lỗi máy in", "Lỗi in hóa đơn",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void printDocHoaDon_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_ketQuaHoaDonHienTai == null)
            {
                return;
            }

            Graphics g = e.Graphics;
            float left = 40f;
            float width = e.PageBounds.Width - 80f;
            float y = 30f;

            Font fStore = new Font("Segoe UI", 16F, FontStyle.Bold);
            Font fTitle = new Font("Segoe UI", 13F, FontStyle.Bold);
            Font fBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Font fRegular = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            Font fItalic = new Font("Segoe UI", 9F, FontStyle.Italic);

            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat rightAlign = new StringFormat { Alignment = StringAlignment.Far };
            Pen dashPen = new Pen(Color.Black, 1f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };

            try
            {
                RectangleF headerRect = new RectangleF(left, y, width, 30f);
                g.DrawString("THE COFFEE HOUSE", fStore, Brushes.Black, headerRect, center);
                y += 30f;

                g.DrawString("HÓA ĐƠN THANH TOÁN", fTitle, Brushes.Black, new RectangleF(left, y, width, 24f), center);
                y += 28f;

                g.DrawLine(dashPen, left, y, left + width, y);
                y += 10f;

                DTOKetQuaThanhToan kq = _ketQuaHoaDonHienTai;
                g.DrawString("Mã hóa đơn: " + kq.HoaDon.MaHoaDon, fBold, Brushes.Black, left, y);
                y += 20f;
                g.DrawString("Mã đơn hàng: " + kq.DonHang.MaDonHang, fRegular, Brushes.Black, left, y);
                y += 18f;
                g.DrawString("Ngày giờ: " + kq.HoaDon.ThoiDiemLap.ToString("dd/MM/yyyy HH:mm:ss"), fRegular, Brushes.Black, left, y);
                y += 18f;
                g.DrawString("Hình thức: " + kq.DonHang.HinhThucPhucVu + "  |  Bàn: " + kq.DonHang.TenBanHienThi, fRegular, Brushes.Black, left, y);
                y += 18f;
                g.DrawString("Thu ngân: " + (kq.DonHang.TenNhanVien ?? kq.DonHang.MaNhanVien), fRegular, Brushes.Black, left, y);
                y += 18f;
                if (!string.IsNullOrEmpty(kq.DonHang.MaHoiVien))
                {
                    g.DrawString("Hội viên: " + (kq.DonHang.TenHoiVien ?? kq.DonHang.MaHoiVien) + " (" + kq.DonHang.MaHoiVien + ")",
                        fRegular, Brushes.Black, left, y);
                    y += 18f;
                }

                y += 6f;
                g.DrawLine(dashPen, left, y, left + width, y);
                y += 8f;

                float colSl = left + width * 0.48f;
                float colGia = left + width * 0.62f;

                g.DrawString("Tên món", fBold, Brushes.Black, left, y);
                g.DrawString("SL", fBold, Brushes.Black, colSl, y);
                g.DrawString("Đơn giá", fBold, Brushes.Black, colGia, y);
                g.DrawString("Thành tiền", fBold, Brushes.Black, new RectangleF(colGia, y, width * 0.38f, 20f), rightAlign);
                y += 22f;

                foreach (DTOChiTietDonHang item in kq.ChiTietDonHang)
                {
                    g.DrawString(item.TenSanPham, fRegular, Brushes.Black, new RectangleF(left, y, width * 0.46f, 20f));
                    g.DrawString(item.SoLuong.ToString(), fRegular, Brushes.Black, colSl, y);
                    g.DrawString(item.DonGia.ToString("N0", _viCulture), fRegular, Brushes.Black, colGia, y);
                    g.DrawString(item.ThanhTien.ToString("N0", _viCulture), fRegular, Brushes.Black,
                        new RectangleF(colGia, y, width * 0.38f, 20f), rightAlign);
                    y += 19f;

                    if (!string.IsNullOrWhiteSpace(item.YeuCau))
                    {
                        g.DrawString("  (" + item.YeuCau + ")", fItalic, Brushes.DimGray, left, y);
                        y += 17f;
                    }
                }

                y += 6f;
                g.DrawLine(dashPen, left, y, left + width, y);
                y += 10f;

                g.DrawString("TỔNG CỘNG:", fTitle, Brushes.Black, left, y);
                g.DrawString(DinhDangTien(kq.HoaDon.TongTien), fTitle, Brushes.Black,
                    new RectangleF(left, y, width, 26f), rightAlign);
                y += 28f;

                g.DrawString("Phương thức: " + kq.ThanhToan.PhuongThuc, fRegular, Brushes.Black, left, y);
                y += 19f;

                if (kq.ThanhToan.PhuongThuc == BLLThanhToan.PhuongThucTienMat)
                {
                    g.DrawString("Tiền khách đưa: " + DinhDangTien(kq.TienKhachDua), fRegular, Brushes.Black, left, y);
                    y += 19f;
                    g.DrawString("Tiền trả lại: " + DinhDangTien(kq.TienTraLai), fBold, Brushes.Black, left, y);
                    y += 20f;
                }
                else
                {
                    g.DrawString("Dịch vụ: " + kq.TenDichVu, fRegular, Brushes.Black, left, y);
                    y += 19f;
                    g.DrawString("Mã tham chiếu: " + (kq.MaThamChieu ?? "-"), fRegular, Brushes.Black, left, y);
                    y += 20f;
                }

                if (!string.IsNullOrEmpty(kq.DonHang.MaHoiVien))
                {
                    g.DrawString("Điểm cộng: +" + kq.DiemCong + "  |  Tổng điểm: " + kq.DiemSauKhiCong,
                        fRegular, Brushes.Black, left, y);
                    y += 22f;
                }

                y += 10f;
                g.DrawLine(dashPen, left, y, left + width, y);
                y += 12f;
                g.DrawString("Cảm ơn quý khách và hẹn gặp lại!", fItalic, Brushes.Black,
                    new RectangleF(left, y, width, 22f), center);

                e.HasMorePages = false;
            }
            finally
            {
                fStore.Dispose();
                fTitle.Dispose();
                fBold.Dispose();
                fRegular.Dispose();
                fItalic.Dispose();
                center.Dispose();
                rightAlign.Dispose();
                dashPen.Dispose();
            }
        }

        private string TaoNoiDungHoaDonText(DTOKetQuaThanhToan kq)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("                THE COFFEE HOUSE                ");
            sb.AppendLine("               HÓA ĐƠN THANH TOÁN               ");
            sb.AppendLine("------------------------------------------------");
            sb.AppendLine("Mã hóa đơn : " + kq.HoaDon.MaHoaDon);
            sb.AppendLine("Mã đơn hàng: " + kq.DonHang.MaDonHang);
            sb.AppendLine("Thời điểm  : " + kq.HoaDon.ThoiDiemLap.ToString("dd/MM/yyyy HH:mm:ss"));
            sb.AppendLine("Hình thức  : " + kq.DonHang.HinhThucPhucVu + " | Bàn: " + kq.DonHang.TenBanHienThi);
            sb.AppendLine("Thu ngân   : " + (kq.DonHang.TenNhanVien ?? kq.DonHang.MaNhanVien));
            if (!string.IsNullOrEmpty(kq.DonHang.MaHoiVien))
            {
                sb.AppendLine("Hội viên   : " + (kq.DonHang.TenHoiVien ?? kq.DonHang.MaHoiVien) + " (" + kq.DonHang.MaHoiVien + ")");
            }
            sb.AppendLine("------------------------------------------------");
            sb.AppendLine(string.Format("{0,-24} {1,3} {2,9} {3,9}", "Tên món", "SL", "Đơn giá", "T.Tiền"));
            sb.AppendLine("------------------------------------------------");
            foreach (DTOChiTietDonHang item in kq.ChiTietDonHang)
            {
                string ten = item.TenSanPham.Length > 24 ? item.TenSanPham.Substring(0, 21) + "..." : item.TenSanPham;
                sb.AppendLine(string.Format("{0,-24} {1,3} {2,9:N0} {3,9:N0}", ten, item.SoLuong, item.DonGia, item.ThanhTien));
                if (!string.IsNullOrWhiteSpace(item.YeuCau))
                {
                    sb.AppendLine("   * " + item.YeuCau);
                }
            }
            sb.AppendLine("------------------------------------------------");
            sb.AppendLine(string.Format("{0,-28} {1,19}", "TỔNG CỘNG:", DinhDangTien(kq.HoaDon.TongTien)));
            sb.AppendLine("Phương thức: " + kq.ThanhToan.PhuongThuc);
            if (kq.ThanhToan.PhuongThuc == BLLThanhToan.PhuongThucTienMat)
            {
                sb.AppendLine("Khách đưa  : " + DinhDangTien(kq.TienKhachDua));
                sb.AppendLine("Tiền thừa  : " + DinhDangTien(kq.TienTraLai));
            }
            else
            {
                sb.AppendLine("Dịch vụ    : " + kq.TenDichVu);
                sb.AppendLine("Mã GD cổng : " + (kq.MaThamChieu ?? "-"));
            }
            if (!string.IsNullOrEmpty(kq.DonHang.MaHoiVien))
            {
                sb.AppendLine("Điểm cộng  : +" + kq.DiemCong + " (Tổng: " + kq.DiemSauKhiCong + " điểm)");
            }
            sb.AppendLine("------------------------------------------------");
            sb.AppendLine("        Cảm ơn quý khách và hẹn gặp lại!        ");
            return sb.ToString();
        }

        private bool ThuChuyenDoiSoTien(string text, out decimal soTien)
        {
            soTien = 0m;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string clean = text.Replace(".", "").Replace(",", "").Replace(" ", "").Replace("đ", "").Replace("Đ", "").Trim();
            if (clean.Length == 0)
            {
                return false;
            }

            return decimal.TryParse(clean, NumberStyles.Integer, CultureInfo.InvariantCulture, out soTien) && soTien > 0m;
        }

        private string DinhDangTien(decimal soTien)
        {
            return soTien.ToString("N0", _viCulture) + " đ";
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            frmMain main = TopLevelControl as frmMain;
            if (main == null || string.IsNullOrWhiteSpace(_maDonHangBanDau))
            {
                Close();
                return;
            }

            if (DaThanhToanThanhCong)
                main.BeginInvoke((Action)(() => main.VeManHinhThanhToan()));
            else
                main.BeginInvoke((Action)(() => main.QuayLaiDatMon(_maDonHangBanDau)));
        }
        private void TaoMaThamChieu()
        {
            txtMaThamChieu.Text = "GD" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }
    }
}
