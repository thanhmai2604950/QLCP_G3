using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmPhieuXuatKho : Form
    {
        private BLLPhieuXuatKho bLLPhieuXuat = new BLLPhieuXuatKho();
        private BLLNguyenVatLieu bLLNguyenVatLieu = new BLLNguyenVatLieu();
        private bool dangKhoiTao = true;
        private bool dangChonPhieu = false;

        public frmPhieuXuatKho()
        {
            InitializeComponent();
        }

        private void frmPhieuXuatKho_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            NapComboBox();
            TaiDanhSachPhieu(bLLPhieuXuat.loadPhieuXuatKho());
            LamMoiForm();
            dangKhoiTao = false;
        }

        // Nạp dữ liệu cho các ComboBox (Trạng thái, Loại xuất, Nhân viên, Nguyên vật liệu)
        private void NapComboBox()
        {
            try
            {
                cboLocTrangThai.Items.Clear();
                cboLocTrangThai.Items.Add("Tất cả");
                cboLocTrangThai.Items.Add(BLLPhieuXuatKho.TrangThaiChoXacNhan);
                cboLocTrangThai.Items.Add(BLLPhieuXuatKho.TrangThaiDaXacNhan);
                cboLocTrangThai.SelectedIndex = 0;

                cboLocLoaiXuat.Items.Clear();
                cboLocLoaiXuat.Items.Add("Tất cả");
                cboLocLoaiXuat.Items.Add(BLLPhieuXuatKho.LoaiXuatPhaChe);
                cboLocLoaiXuat.Items.Add(BLLPhieuXuatKho.LoaiXuatHuy);
                cboLocLoaiXuat.SelectedIndex = 0;

                cboLoaiXuat.Items.Clear();
                cboLoaiXuat.Items.Add(BLLPhieuXuatKho.LoaiXuatPhaChe);
                cboLoaiXuat.Items.Add(BLLPhieuXuatKho.LoaiXuatHuy);
                cboLoaiXuat.SelectedIndex = 0;

                cboNhanVien.DataSource = bLLPhieuXuat.loadNhanVien();
                cboNhanVien.DisplayMember = "HienThi";
                cboNhanVien.ValueMember = "MaNhanVien";

                NapDanhSachNguyenVatLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nạp lại danh sách NVL (dùng lúc mở form, bấm Làm mới, hoặc sau khi Xác nhận trừ tồn)
        private void NapDanhSachNguyenVatLieu()
        {
            string maDangChon = cboNguyenVatLieu.SelectedValue != null
                ? cboNguyenVatLieu.SelectedValue.ToString()
                : "";

            cboNguyenVatLieu.DataSource = bLLNguyenVatLieu.loadNguyenVatLieu();
            cboNguyenVatLieu.DisplayMember = "TenNguyenVatLieu";
            cboNguyenVatLieu.ValueMember = "MaNguyenVatLieu";

            if (!string.IsNullOrEmpty(maDangChon))
            {
                cboNguyenVatLieu.SelectedValue = maDangChon;
            }
            CapNhatThongTinNVL();
        }

        // Đổ danh sách phiếu xuất lên lưới trên
        private void TaiDanhSachPhieu(List<DTOPhieuXuatKho> ds)
        {
            try
            {
                dgvPhieuXuat.DataSource = null;
                dgvPhieuXuat.DataSource = ds;

                if (dgvPhieuXuat.Columns["MaPhieuXuat"] != null)
                    dgvPhieuXuat.Columns["MaPhieuXuat"].HeaderText = "Mã phiếu xuất";
                if (dgvPhieuXuat.Columns["NgayLap"] != null)
                {
                    dgvPhieuXuat.Columns["NgayLap"].HeaderText = "Ngày lập";
                    dgvPhieuXuat.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvPhieuXuat.Columns["LoaiXuat"] != null)
                    dgvPhieuXuat.Columns["LoaiXuat"].HeaderText = "Loại xuất";
                if (dgvPhieuXuat.Columns["LyDo"] != null)
                    dgvPhieuXuat.Columns["LyDo"].HeaderText = "Lý do";
                if (dgvPhieuXuat.Columns["TrangThai"] != null)
                    dgvPhieuXuat.Columns["TrangThai"].HeaderText = "Trạng thái";
                if (dgvPhieuXuat.Columns["TenNhanVien"] != null)
                    dgvPhieuXuat.Columns["TenNhanVien"].HeaderText = "Nhân viên lập";
                if (dgvPhieuXuat.Columns["MaNhanVien"] != null)
                    dgvPhieuXuat.Columns["MaNhanVien"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiếu xuất: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đổ danh sách chi tiết của 1 phiếu lên lưới dưới
        private void TaiChiTietPhieu(string maPhieuXuat)
        {
            try
            {
                dgvChiTiet.DataSource = null;
                dgvChiTiet.DataSource = bLLPhieuXuat.loadChiTietPhieuXuat(maPhieuXuat);

                if (dgvChiTiet.Columns["MaPhieuXuat"] != null)
                    dgvChiTiet.Columns["MaPhieuXuat"].Visible = false;
                if (dgvChiTiet.Columns["MaNguyenVatLieu"] != null)
                    dgvChiTiet.Columns["MaNguyenVatLieu"].HeaderText = "Mã NVL";
                if (dgvChiTiet.Columns["TenNguyenVatLieu"] != null)
                    dgvChiTiet.Columns["TenNguyenVatLieu"].HeaderText = "Tên nguyên vật liệu";
                if (dgvChiTiet.Columns["DonViTinh"] != null)
                    dgvChiTiet.Columns["DonViTinh"].HeaderText = "ĐVT";
                if (dgvChiTiet.Columns["SoLuongTon"] != null)
                {
                    dgvChiTiet.Columns["SoLuongTon"].HeaderText = "Tồn hiện tại";
                    dgvChiTiet.Columns["SoLuongTon"].DefaultCellStyle.Format = "N2";
                }
                if (dgvChiTiet.Columns["SoLuongXuat"] != null)
                {
                    dgvChiTiet.Columns["SoLuongXuat"].HeaderText = "Số lượng xuất";
                    dgvChiTiet.Columns["SoLuongXuat"].DefaultCellStyle.Format = "N2";
                }
                dgvChiTiet.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết phiếu xuất: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa trắng ô nhập, đưa form về trạng thái sẵn sàng tạo phiếu mới
        private void LamMoiForm()
        {
            dangChonPhieu = false;
            txtMaPhieuXuat.ReadOnly = false;
            txtMaPhieuXuat.Clear();
            dtpNgayLap.Value = DateTime.Now;
            if (cboNhanVien.Items.Count > 0) cboNhanVien.SelectedIndex = 0;
            if (cboLoaiXuat.Items.Count > 0) cboLoaiXuat.SelectedIndex = 0;
            txtLyDo.Clear();
            txtTrangThai.Text = BLLPhieuXuatKho.TrangThaiChoXacNhan;
            nudSoLuongXuat.Value = 0;
            dgvPhieuXuat.ClearSelection();
            dgvChiTiet.DataSource = null;
            CapNhatNhanLyDo();
            CapNhatTrangThaiNut(false, false);
            txtMaPhieuXuat.Focus();
        }

        // Bật/tắt các nút tùy theo phiếu đang chọn là Chờ xác nhận hay Đã xác nhận
        private void CapNhatTrangThaiNut(bool coChonPhieu, bool choPhepChinhSua)
        {
            btnTaoMa.Enabled = !coChonPhieu;
            btnSuaPhieu.Enabled = coChonPhieu && choPhepChinhSua;
            btnXoaPhieu.Enabled = coChonPhieu && choPhepChinhSua;
            btnXacNhan.Enabled = coChonPhieu && choPhepChinhSua;
            btnThemCT.Enabled = coChonPhieu && choPhepChinhSua;
            btnSuaCT.Enabled = coChonPhieu && choPhepChinhSua;
            btnXoaCT.Enabled = coChonPhieu && choPhepChinhSua;
        }

        // Đánh dấu (*) ở nhãn Lý do khi người dùng chọn "Xuất hủy"
        private void CapNhatNhanLyDo()
        {
            string loaiXuat = cboLoaiXuat.SelectedItem != null ? cboLoaiXuat.SelectedItem.ToString() : "";
            lblLyDo.Text = (loaiXuat == BLLPhieuXuatKho.LoaiXuatHuy) ? "Lý do (*):" : "Lý do:";
        }

        // Hiển thị dữ liệu của 1 DTOPhieuXuatKho lên các ô nhập và tải chi tiết kèm theo
        private void HienThiPhieu(DTOPhieuXuatKho px)
        {
            if (px == null) return;

            dangChonPhieu = true;
            txtMaPhieuXuat.ReadOnly = true;
            txtMaPhieuXuat.Text = px.MaPhieuXuat;
            dtpNgayLap.Value = px.NgayLap;
            cboNhanVien.SelectedValue = px.MaNhanVien;
            cboLoaiXuat.SelectedItem = px.LoaiXuat;
            txtLyDo.Text = px.LyDo;
            txtTrangThai.Text = px.TrangThai;

            CapNhatNhanLyDo();
            bool choSua = (px.TrangThai == BLLPhieuXuatKho.TrangThaiChoXacNhan);
            CapNhatTrangThaiNut(true, choSua);
            TaiChiTietPhieu(px.MaPhieuXuat);
            nudSoLuongXuat.Value = 0;
        }

        // Tìm và chọn lại đúng dòng phiếu trên lưới sau khi thêm/sửa/xác nhận
        private void ChonPhieuTheoMa(string maPhieu)
        {
            foreach (DataGridViewRow row in dgvPhieuXuat.Rows)
            {
                DTOPhieuXuatKho px = row.DataBoundItem as DTOPhieuXuatKho;
                if (px != null && px.MaPhieuXuat == maPhieu)
                {
                    row.Selected = true;
                    dgvPhieuXuat.CurrentCell = row.Cells["MaPhieuXuat"];
                    HienThiPhieu(px);
                    return;
                }
            }
        }

        // Cập nhật Đơn vị tính và Tồn kho mỗi khi đổi nguyên vật liệu trong ComboBox
        private void CapNhatThongTinNVL()
        {
            DTONguyenVatLieu nvl = cboNguyenVatLieu.SelectedItem as DTONguyenVatLieu;
            if (nvl != null)
            {
                txtDonViTinh.Text = nvl.DonViTinh;
                txtTonKho.Text = nvl.SoLuongTon.ToString("N2");
            }
            else
            {
                txtDonViTinh.Text = "";
                txtTonKho.Text = "0.00";
            }
        }

        // Lọc kết hợp theo cả Trạng thái và Loại xuất
        private void ApDungBoLoc()
        {
            if (dangKhoiTao) return;
            string trangThai = cboLocTrangThai.SelectedItem != null ? cboLocTrangThai.SelectedItem.ToString() : "Tất cả";
            string loaiXuat = cboLocLoaiXuat.SelectedItem != null ? cboLocLoaiXuat.SelectedItem.ToString() : "Tất cả";
            TaiDanhSachPhieu(bLLPhieuXuat.locPhieuXuatKho(trangThai, loaiXuat));
            LamMoiForm();
        }

        // ============================================================
        // SỰ KIỆN THANH TÌM KIẾM & LỌC
        // ============================================================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSachPhieu(bLLPhieuXuat.timPhieuXuatKho(txtTimKiem.Text));
            LamMoiForm();
            if (dgvPhieuXuat.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phiếu xuất kho phù hợp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cboLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void cboLocLoaiXuat_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            txtTimKiem.Clear();
            cboLocTrangThai.SelectedIndex = 0;
            cboLocLoaiXuat.SelectedIndex = 0;
            NapDanhSachNguyenVatLieu();
            TaiDanhSachPhieu(bLLPhieuXuat.loadPhieuXuatKho());
            LamMoiForm();
            dangKhoiTao = false;
        }

        // ============================================================
        // SỰ KIỆN PHIẾU XUẤT KHO (MASTER)
        // ============================================================
        private void dgvPhieuXuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DTOPhieuXuatKho px = dgvPhieuXuat.Rows[e.RowIndex].DataBoundItem as DTOPhieuXuatKho;
            HienThiPhieu(px);
        }

        private void btnTaoMa_Click(object sender, EventArgs e)
        {
            try
            {
                txtMaPhieuXuat.Text = bLLPhieuXuat.taoMaPhieuXuatMoi(dtpNgayLap.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tạo được mã tự động: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLoaiXuat_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatNhanLyDo();
        }

        private void btnThemPhieu_Click(object sender, EventArgs e)
        {
            if (dangChonPhieu)
            {
                MessageBox.Show("Bấm \"Làm mới\" trước khi tạo phiếu xuất kho mới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Nếu người dùng chưa gõ mã thì tự sinh mã giúp luôn
                if (string.IsNullOrWhiteSpace(txtMaPhieuXuat.Text))
                {
                    txtMaPhieuXuat.Text = bLLPhieuXuat.taoMaPhieuXuatMoi(dtpNgayLap.Value);
                }

                DTOPhieuXuatKho px = new DTOPhieuXuatKho
                {
                    MaPhieuXuat = txtMaPhieuXuat.Text.Trim(),
                    NgayLap = dtpNgayLap.Value,
                    LoaiXuat = cboLoaiXuat.SelectedItem != null ? cboLoaiXuat.SelectedItem.ToString() : "",
                    LyDo = txtLyDo.Text.Trim(),
                    MaNhanVien = cboNhanVien.SelectedValue != null ? cboNhanVien.SelectedValue.ToString() : "",
                    TrangThai = BLLPhieuXuatKho.TrangThaiChoXacNhan
                };

                string loi = bLLPhieuXuat.themPhieuXuatKho(px);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Tạo phiếu xuất '" + px.MaPhieuXuat + "' thành công! Bây giờ bạn có thể thêm nguyên vật liệu ở khung bên dưới.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachPhieu(bLLPhieuXuat.loadPhieuXuatKho());
                ChonPhieuTheoMa(px.MaPhieuXuat);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm phiếu xuất: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaPhieu_Click(object sender, EventArgs e)
        {
            if (!dangChonPhieu)
            {
                MessageBox.Show("Hãy chọn phiếu xuất cần sửa trên lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DTOPhieuXuatKho px = new DTOPhieuXuatKho
                {
                    MaPhieuXuat = txtMaPhieuXuat.Text.Trim(),
                    NgayLap = dtpNgayLap.Value,
                    LoaiXuat = cboLoaiXuat.SelectedItem != null ? cboLoaiXuat.SelectedItem.ToString() : "",
                    LyDo = txtLyDo.Text.Trim(),
                    MaNhanVien = cboNhanVien.SelectedValue != null ? cboNhanVien.SelectedValue.ToString() : ""
                };

                string loi = bLLPhieuXuat.suaPhieuXuatKho(px);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cập nhật phiếu xuất thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachPhieu(bLLPhieuXuat.loadPhieuXuatKho());
                ChonPhieuTheoMa(px.MaPhieuXuat);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa phiếu xuất: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuXuat.Text.Trim();
            if (!dangChonPhieu || maPhieu == "")
            {
                MessageBox.Show("Hãy chọn phiếu xuất cần xóa trên lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Xóa phiếu xuất '" + maPhieu + "' cùng toàn bộ chi tiết bên trong?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                string loi = bLLPhieuXuat.xoaPhieuXuatKho(maPhieu);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đã xóa phiếu xuất thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachPhieu(bLLPhieuXuat.loadPhieuXuatKho());
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa phiếu xuất: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuXuat.Text.Trim();
            if (!dangChonPhieu || maPhieu == "")
            {
                MessageBox.Show("Hãy chọn phiếu xuất cần xác nhận.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Xác nhận phiếu xuất '" + maPhieu + "'?\n" +
                "Hệ thống sẽ TRỪ số lượng xuất khỏi tồn kho nguyên vật liệu và khóa phiếu (không thể sửa/xóa sau này).",
                "Xác nhận xuất kho", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                string loi = bLLPhieuXuat.xacNhanPhieuXuat(maPhieu);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Xác nhận xuất kho thành công! Số lượng tồn kho đã được trừ.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Tải lại danh sách NVL để cập nhật số tồn mới trên ô Tồn kho và lưới chi tiết
                NapDanhSachNguyenVatLieu();
                TaiDanhSachPhieu(bLLPhieuXuat.loadPhieuXuatKho());
                ChonPhieuTheoMa(maPhieu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xác nhận xuất kho: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // SỰ KIỆN CHI TIẾT PHIẾU XUẤT (DETAIL)
        // ============================================================
        private void cboNguyenVatLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatThongTinNVL();
        }

        private void dgvChiTiet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DTOChiTietPhieuXuat ct = dgvChiTiet.Rows[e.RowIndex].DataBoundItem as DTOChiTietPhieuXuat;
            if (ct == null) return;

            cboNguyenVatLieu.SelectedValue = ct.MaNguyenVatLieu;
            txtDonViTinh.Text = ct.DonViTinh;
            txtTonKho.Text = ct.SoLuongTon.ToString("N2");

            decimal sl = ct.SoLuongXuat;
            if (sl < nudSoLuongXuat.Minimum) sl = nudSoLuongXuat.Minimum;
            if (sl > nudSoLuongXuat.Maximum) sl = nudSoLuongXuat.Maximum;
            nudSoLuongXuat.Value = sl;
        }

        private void btnThemCT_Click(object sender, EventArgs e)
        {
            if (!dangChonPhieu)
            {
                MessageBox.Show("Hãy chọn hoặc tạo một phiếu xuất kho trước.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DTOChiTietPhieuXuat ct = new DTOChiTietPhieuXuat
                {
                    MaPhieuXuat = txtMaPhieuXuat.Text.Trim(),
                    MaNguyenVatLieu = cboNguyenVatLieu.SelectedValue != null ? cboNguyenVatLieu.SelectedValue.ToString() : "",
                    SoLuongXuat = nudSoLuongXuat.Value
                };

                string loi = bLLPhieuXuat.themChiTietPhieuXuat(ct);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiChiTietPhieu(ct.MaPhieuXuat);
                nudSoLuongXuat.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm chi tiết: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaCT_Click(object sender, EventArgs e)
        {
            if (!dangChonPhieu)
            {
                MessageBox.Show("Hãy chọn phiếu xuất và dòng nguyên vật liệu cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DTOChiTietPhieuXuat ct = new DTOChiTietPhieuXuat
                {
                    MaPhieuXuat = txtMaPhieuXuat.Text.Trim(),
                    MaNguyenVatLieu = cboNguyenVatLieu.SelectedValue != null ? cboNguyenVatLieu.SelectedValue.ToString() : "",
                    SoLuongXuat = nudSoLuongXuat.Value
                };

                string loi = bLLPhieuXuat.suaChiTietPhieuXuat(ct);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đã cập nhật số lượng xuất!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiChiTietPhieu(ct.MaPhieuXuat);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa chi tiết: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaCT_Click(object sender, EventArgs e)
        {
            if (!dangChonPhieu)
            {
                MessageBox.Show("Hãy chọn dòng nguyên vật liệu cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maPhieu = txtMaPhieuXuat.Text.Trim();
            string maNVL = cboNguyenVatLieu.SelectedValue != null ? cboNguyenVatLieu.SelectedValue.ToString() : "";

            DialogResult kq = MessageBox.Show(
                "Xóa nguyên vật liệu '" + cboNguyenVatLieu.Text + "' khỏi phiếu '" + maPhieu + "'?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                string loi = bLLPhieuXuat.xoaChiTietPhieuXuat(maPhieu, maNVL);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiChiTietPhieu(maPhieu);
                nudSoLuongXuat.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa chi tiết: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}