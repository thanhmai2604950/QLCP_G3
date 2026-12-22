using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmPhieuNhapKho : Form
    {
        private BLLPhieuNhapKho bLLPhieuNhap = new BLLPhieuNhapKho();
        private BLLNguyenVatLieu bLLNguyenVatLieu = new BLLNguyenVatLieu();
        private bool dangKhoiTao = true;
        private bool dangChonPhieu = false;

        public frmPhieuNhapKho()
        {
            InitializeComponent();
        }

        private void frmPhieuNhapKho_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            NapComboBox();
            TaiDanhSachPhieu(bLLPhieuNhap.loadPhieuNhapKho());
            LamMoiForm();
            dangKhoiTao = false;
        }

        // Nạp dữ liệu cho các ComboBox (Trạng thái, Nhân viên, Nguyên vật liệu)
        private void NapComboBox()
        {
            try
            {
                cboLocTrangThai.Items.Clear();
                cboLocTrangThai.Items.Add("Tất cả");
                cboLocTrangThai.Items.Add("Chờ xác nhận");
                cboLocTrangThai.Items.Add("Đã xác nhận");
                cboLocTrangThai.SelectedIndex = 0;

                cboNhanVien.DataSource = bLLPhieuNhap.loadNhanVien();
                cboNhanVien.DisplayMember = "HienThi";
                cboNhanVien.ValueMember = "MaNhanVien";

                cboNguyenVatLieu.DataSource = bLLNguyenVatLieu.loadNguyenVatLieu();
                cboNguyenVatLieu.DisplayMember = "TenNguyenVatLieu";
                cboNguyenVatLieu.ValueMember = "MaNguyenVatLieu";
                CapNhatDonViTinh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đổ danh sách phiếu nhập lên lưới trên
        private void TaiDanhSachPhieu(List<DTOPhieuNhapKho> ds)
        {
            try
            {
                dgvPhieuNhap.DataSource = null;
                dgvPhieuNhap.DataSource = ds;

                if (dgvPhieuNhap.Columns["MaPhieuNhap"] != null)
                    dgvPhieuNhap.Columns["MaPhieuNhap"].HeaderText = "Mã phiếu nhập";
                if (dgvPhieuNhap.Columns["NgayLap"] != null)
                {
                    dgvPhieuNhap.Columns["NgayLap"].HeaderText = "Ngày lập";
                    dgvPhieuNhap.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvPhieuNhap.Columns["TrangThai"] != null)
                    dgvPhieuNhap.Columns["TrangThai"].HeaderText = "Trạng thái";
                if (dgvPhieuNhap.Columns["TenNhanVien"] != null)
                    dgvPhieuNhap.Columns["TenNhanVien"].HeaderText = "Nhân viên lập";
                if (dgvPhieuNhap.Columns["MaNhanVien"] != null)
                    dgvPhieuNhap.Columns["MaNhanVien"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đổ danh sách chi tiết của 1 phiếu lên lưới dưới
        private void TaiChiTietPhieu(string maPhieuNhap)
        {
            try
            {
                dgvChiTiet.DataSource = null;
                dgvChiTiet.DataSource = bLLPhieuNhap.loadChiTietPhieuNhap(maPhieuNhap);

                if (dgvChiTiet.Columns["MaPhieuNhap"] != null)
                    dgvChiTiet.Columns["MaPhieuNhap"].Visible = false;
                if (dgvChiTiet.Columns["MaNguyenVatLieu"] != null)
                    dgvChiTiet.Columns["MaNguyenVatLieu"].HeaderText = "Mã NVL";
                if (dgvChiTiet.Columns["TenNguyenVatLieu"] != null)
                    dgvChiTiet.Columns["TenNguyenVatLieu"].HeaderText = "Tên nguyên vật liệu";
                if (dgvChiTiet.Columns["DonViTinh"] != null)
                    dgvChiTiet.Columns["DonViTinh"].HeaderText = "ĐVT";
                if (dgvChiTiet.Columns["SoLuongNhap"] != null)
                {
                    dgvChiTiet.Columns["SoLuongNhap"].HeaderText = "Số lượng nhập";
                    dgvChiTiet.Columns["SoLuongNhap"].DefaultCellStyle.Format = "N2";
                }

                dgvChiTiet.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa trắng ô nhập, đưa form về trạng thái sẵn sàng tạo phiếu mới
        private void LamMoiForm()
        {
            dangChonPhieu = false;
            txtMaPhieuNhap.ReadOnly = false;
            txtMaPhieuNhap.Clear();
            dtpNgayLap.Value = DateTime.Now;
            if (cboNhanVien.Items.Count > 0) cboNhanVien.SelectedIndex = 0;
            txtTrangThai.Text = "Chờ xác nhận";

            nudSoLuongNhap.Value = 0;
            dgvPhieuNhap.ClearSelection();
            dgvChiTiet.DataSource = null;

            CapNhatTrangThaiNut(false, false);
            txtMaPhieuNhap.Focus();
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

        // Hiển thị dữ liệu của 1 DTOPhieuNhapKho lên các ô nhập và tải chi tiết kèm theo
        private void HienThiPhieu(DTOPhieuNhapKho pn)
        {
            if (pn == null) return;

            dangChonPhieu = true;
            txtMaPhieuNhap.ReadOnly = true;
            txtMaPhieuNhap.Text = pn.MaPhieuNhap;
            dtpNgayLap.Value = pn.NgayLap;
            cboNhanVien.SelectedValue = pn.MaNhanVien;
            txtTrangThai.Text = pn.TrangThai;

            bool choSua = (pn.TrangThai == "Chờ xác nhận");
            CapNhatTrangThaiNut(true, choSua);

            TaiChiTietPhieu(pn.MaPhieuNhap);
            nudSoLuongNhap.Value = 0;
        }

        // Tìm và chọn lại đúng dòng phiếu trên lưới sau khi thêm/sửa/xác nhận
        private void ChonPhieuTheoMa(string maPhieu)
        {
            foreach (DataGridViewRow row in dgvPhieuNhap.Rows)
            {
                DTOPhieuNhapKho pn = row.DataBoundItem as DTOPhieuNhapKho;
                if (pn != null && pn.MaPhieuNhap == maPhieu)
                {
                    row.Selected = true;
                    dgvPhieuNhap.CurrentCell = row.Cells["MaPhieuNhap"];
                    HienThiPhieu(pn);
                    return;
                }
            }
        }

        private void CapNhatDonViTinh()
        {
            DTONguyenVatLieu nvl = cboNguyenVatLieu.SelectedItem as DTONguyenVatLieu;
            txtDonViTinh.Text = (nvl != null) ? nvl.DonViTinh : "";
        }

        // ============================================================
        // SỰ KIỆN THANH TÌM KIẾM & LỌC
        // ============================================================

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSachPhieu(bLLPhieuNhap.timPhieuNhapKho(txtTimKiem.Text));
            LamMoiForm();
            if (dgvPhieuNhap.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phiếu nhập kho phù hợp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cboLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangKhoiTao || cboLocTrangThai.SelectedItem == null) return;
            string trangThai = cboLocTrangThai.SelectedItem.ToString();
            TaiDanhSachPhieu(bLLPhieuNhap.locTheoTrangThai(trangThai));
            LamMoiForm();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            txtTimKiem.Clear();
            cboLocTrangThai.SelectedIndex = 0;
            cboNguyenVatLieu.DataSource = bLLNguyenVatLieu.loadNguyenVatLieu();
            CapNhatDonViTinh();
            TaiDanhSachPhieu(bLLPhieuNhap.loadPhieuNhapKho());
            LamMoiForm();
            dangKhoiTao = false;
        }

        // ============================================================
        // SỰ KIỆN PHIẾU NHẬP KHO (MASTER)
        // ============================================================

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DTOPhieuNhapKho pn = dgvPhieuNhap.Rows[e.RowIndex].DataBoundItem as DTOPhieuNhapKho;
            HienThiPhieu(pn);
        }

        private void btnTaoMa_Click(object sender, EventArgs e)
        {
            try
            {
                txtMaPhieuNhap.Text = bLLPhieuNhap.taoMaPhieuNhapMoi(dtpNgayLap.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tạo được mã tự động: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemPhieu_Click(object sender, EventArgs e)
        {
            if (dangChonPhieu)
            {
                MessageBox.Show("Bấm \"Làm mới\" trước khi tạo phiếu nhập kho mới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Nếu người dùng chưa gõ mã thì tự sinh mã giúp luôn
                if (string.IsNullOrWhiteSpace(txtMaPhieuNhap.Text))
                {
                    txtMaPhieuNhap.Text = bLLPhieuNhap.taoMaPhieuNhapMoi(dtpNgayLap.Value);
                }

                DTOPhieuNhapKho pn = new DTOPhieuNhapKho
                {
                    MaPhieuNhap = txtMaPhieuNhap.Text.Trim(),
                    NgayLap = dtpNgayLap.Value,
                    MaNhanVien = cboNhanVien.SelectedValue != null ? cboNhanVien.SelectedValue.ToString() : "",
                    TrangThai = "Chờ xác nhận"
                };

                string loi = bLLPhieuNhap.themPhieuNhapKho(pn);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Tạo phiếu nhập '" + pn.MaPhieuNhap + "' thành công! Bây giờ bạn có thể thêm nguyên vật liệu ở khung bên dưới.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachPhieu(bLLPhieuNhap.loadPhieuNhapKho());
                ChonPhieuTheoMa(pn.MaPhieuNhap);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaPhieu_Click(object sender, EventArgs e)
        {
            if (!dangChonPhieu)
            {
                MessageBox.Show("Hãy chọn phiếu nhập cần sửa trên lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DTOPhieuNhapKho pn = new DTOPhieuNhapKho
                {
                    MaPhieuNhap = txtMaPhieuNhap.Text.Trim(),
                    NgayLap = dtpNgayLap.Value,
                    MaNhanVien = cboNhanVien.SelectedValue != null ? cboNhanVien.SelectedValue.ToString() : ""
                };

                string loi = bLLPhieuNhap.suaPhieuNhapKho(pn);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cập nhật phiếu nhập thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachPhieu(bLLPhieuNhap.loadPhieuNhapKho());
                ChonPhieuTheoMa(pn.MaPhieuNhap);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaPhieu_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text.Trim();
            if (!dangChonPhieu || maPhieu == "")
            {
                MessageBox.Show("Hãy chọn phiếu nhập cần xóa trên lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Xóa phiếu nhập '" + maPhieu + "' cùng toàn bộ chi tiết bên trong?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                string loi = bLLPhieuNhap.xoaPhieuNhapKho(maPhieu);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đã xóa phiếu nhập thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachPhieu(bLLPhieuNhap.loadPhieuNhapKho());
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuNhap.Text.Trim();
            if (!dangChonPhieu || maPhieu == "")
            {
                MessageBox.Show("Hãy chọn phiếu nhập cần xác nhận.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Xác nhận phiếu nhập '" + maPhieu + "'?\n" +
                "Hệ thống sẽ cộng số lượng nhập vào tồn kho nguyên vật liệu và khóa phiếu (không thể sửa/xóa sau này).",
                "Xác nhận nhập kho", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                string loi = bLLPhieuNhap.xacNhanPhieuNhap(maPhieu);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể xác nhận", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Xác nhận nhập kho thành công! Số lượng tồn kho đã được cập nhật.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                TaiDanhSachPhieu(bLLPhieuNhap.loadPhieuNhapKho());
                ChonPhieuTheoMa(maPhieu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xác nhận nhập kho: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // SỰ KIỆN CHI TIẾT PHIẾU NHẬP (DETAIL)
        // ============================================================

        private void cboNguyenVatLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatDonViTinh();
        }

        private void dgvChiTiet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DTOChiTietPhieuNhap ct = dgvChiTiet.Rows[e.RowIndex].DataBoundItem as DTOChiTietPhieuNhap;
            if (ct == null) return;

            cboNguyenVatLieu.SelectedValue = ct.MaNguyenVatLieu;
            txtDonViTinh.Text = ct.DonViTinh;

            decimal sl = ct.SoLuongNhap;
            if (sl < nudSoLuongNhap.Minimum) sl = nudSoLuongNhap.Minimum;
            if (sl > nudSoLuongNhap.Maximum) sl = nudSoLuongNhap.Maximum;
            nudSoLuongNhap.Value = sl;
        }

        private void btnThemCT_Click(object sender, EventArgs e)
        {
            if (!dangChonPhieu)
            {
                MessageBox.Show("Hãy chọn hoặc tạo một phiếu nhập kho trước.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DTOChiTietPhieuNhap ct = new DTOChiTietPhieuNhap
                {
                    MaPhieuNhap = txtMaPhieuNhap.Text.Trim(),
                    MaNguyenVatLieu = cboNguyenVatLieu.SelectedValue != null ? cboNguyenVatLieu.SelectedValue.ToString() : "",
                    SoLuongNhap = nudSoLuongNhap.Value
                };

                string loi = bLLPhieuNhap.themChiTietPhieuNhap(ct);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiChiTietPhieu(ct.MaPhieuNhap);
                nudSoLuongNhap.Value = 0;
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
                MessageBox.Show("Hãy chọn phiếu nhập và dòng nguyên vật liệu cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DTOChiTietPhieuNhap ct = new DTOChiTietPhieuNhap
                {
                    MaPhieuNhap = txtMaPhieuNhap.Text.Trim(),
                    MaNguyenVatLieu = cboNguyenVatLieu.SelectedValue != null ? cboNguyenVatLieu.SelectedValue.ToString() : "",
                    SoLuongNhap = nudSoLuongNhap.Value
                };

                string loi = bLLPhieuNhap.suaChiTietPhieuNhap(ct);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đã cập nhật số lượng nhập!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiChiTietPhieu(ct.MaPhieuNhap);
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

            string maPhieu = txtMaPhieuNhap.Text.Trim();
            string maNVL = cboNguyenVatLieu.SelectedValue != null ? cboNguyenVatLieu.SelectedValue.ToString() : "";

            DialogResult kq = MessageBox.Show(
                "Xóa nguyên vật liệu '" + cboNguyenVatLieu.Text + "' khỏi phiếu '" + maPhieu + "'?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                string loi = bLLPhieuNhap.xoaChiTietPhieuNhap(maPhieu, maNVL);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TaiChiTietPhieu(maPhieu);
                nudSoLuongNhap.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa chi tiết: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

