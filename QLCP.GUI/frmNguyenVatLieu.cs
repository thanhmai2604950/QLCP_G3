using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmNguyenVatLieu : Form
    {
        private BLLNguyenVatLieu bLLNguyenVatLieu = new BLLNguyenVatLieu();
        private bool dangChonDong = false; // true khi người dùng vừa bấm chọn 1 dòng trên lưới

        public frmNguyenVatLieu()
        {
            InitializeComponent();
        }

        private void frmNguyenVatLieu_Load(object sender, EventArgs e)
        {
            TaiDanhSach("");
            LamMoiForm();
        }

        // Tải toàn bộ danh sách hoặc danh sách theo từ khóa (KHÔNG tự đổ dòng đầu lên ô nhập)
        private void TaiDanhSach(string tuKhoa)
        {
            try
            {
                tuKhoa = tuKhoa.Trim();
                if (tuKhoa == "")
                    dgvNguyenVatLieu.DataSource = bLLNguyenVatLieu.loadNguyenVatLieu();
                else
                    dgvNguyenVatLieu.DataSource = bLLNguyenVatLieu.timNguyenVatLieu(tuKhoa);

                dgvNguyenVatLieu.Columns["MaNguyenVatLieu"].HeaderText = "Mã NVL";
                dgvNguyenVatLieu.Columns["TenNguyenVatLieu"].HeaderText = "Tên nguyên vật liệu";
                dgvNguyenVatLieu.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
                dgvNguyenVatLieu.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
                dgvNguyenVatLieu.Columns["SoLuongTon"].DefaultCellStyle.Format = "N2";
                dgvNguyenVatLieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy xuất dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa trắng tất cả các ô, đưa số lượng tồn về 0 và mở khóa ô Mã để sẵn sàng thêm mới
        private void LamMoiForm()
        {
            dangChonDong = false;
            txtMaNVL.ReadOnly = false;
            txtMaNVL.Clear();
            txtTenNVL.Clear();
            txtDonViTinh.Clear();
            nudSoLuongTon.Value = 0;
            dgvNguyenVatLieu.ClearSelection();
            txtMaNVL.Focus();
        }

        // Lấy dữ liệu từ các ô nhập thành DTO, trả về null nếu thiếu dữ liệu
        private DTONguyenVatLieu LayDuLieuTuForm()
        {
            if (txtMaNVL.Text.Trim() == "" || txtTenNVL.Text.Trim() == "" || txtDonViTinh.Text.Trim() == "")
            {
                MessageBox.Show("Mã NVL, Tên nguyên vật liệu và Đơn vị tính không được để trống!",
                    "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return new DTONguyenVatLieu
            {
                MaNguyenVatLieu = txtMaNVL.Text.Trim(),
                TenNguyenVatLieu = txtTenNVL.Text.Trim(),
                DonViTinh = txtDonViTinh.Text.Trim(),
                SoLuongTon = nudSoLuongTon.Value
            };
        }

        // Khi bấm vào 1 dòng trên lưới -> đổ dữ liệu lên các ô và khóa ô Mã
        private void dgvNguyenVatLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DTONguyenVatLieu nvl = dgvNguyenVatLieu.Rows[e.RowIndex].DataBoundItem as DTONguyenVatLieu;
            if (nvl == null) return;

            dangChonDong = true;
            txtMaNVL.ReadOnly = true;
            txtMaNVL.Text = nvl.MaNguyenVatLieu;
            txtTenNVL.Text = nvl.TenNguyenVatLieu;
            txtDonViTinh.Text = nvl.DonViTinh;

            decimal slt = nvl.SoLuongTon;
            if (slt < nudSoLuongTon.Minimum) slt = nudSoLuongTon.Minimum;
            if (slt > nudSoLuongTon.Maximum) slt = nudSoLuongTon.Maximum;
            nudSoLuongTon.Value = slt;
        }

        // TÌM KIẾM
        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDanhSach(txtTimKiem.Text);
            if (dgvNguyenVatLieu.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nguyên vật liệu.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // LÀM MỚI: xóa từ khóa tìm kiếm, tải lại toàn bộ lưới và xóa trắng form về số lượng 0
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDanhSach("");
            LamMoiForm();
        }

        // THÊM: ghi trực tiếp nguyên vật liệu mới vào SQL
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangChonDong)
            {
                MessageBox.Show("Bấm \"Làm mới\" để nhập nguyên vật liệu mới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DTONguyenVatLieu nvl = LayDuLieuTuForm();
            if (nvl == null) return;

            try
            {
                if (bLLNguyenVatLieu.themNguyenVatLieu(nvl))
                {
                    MessageBox.Show("Thêm nguyên vật liệu thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach("");
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thêm được (có thể trùng mã hoặc trùng tên nguyên vật liệu): " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SỬA: cập nhật nguyên vật liệu đang chọn
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!dangChonDong || txtMaNVL.Text.Trim() == "")
            {
                MessageBox.Show("Hãy chọn nguyên vật liệu cần sửa trên lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DTONguyenVatLieu nvl = LayDuLieuTuForm();
            if (nvl == null) return;

            try
            {
                if (bLLNguyenVatLieu.suaNguyenVatLieu(nvl))
                {
                    MessageBox.Show("Cập nhật thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach(txtTimKiem.Text);
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nguyên vật liệu để sửa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không sửa được: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // XÓA: xóa nguyên vật liệu đang chọn
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!dangChonDong || txtMaNVL.Text.Trim() == "")
            {
                MessageBox.Show("Hãy chọn nguyên vật liệu cần xóa trên lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nguyên vật liệu '" + txtTenNVL.Text.Trim() + "' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq != DialogResult.Yes) return;

            try
            {
                if (bLLNguyenVatLieu.xoaNguyenVatLieu(txtMaNVL.Text.Trim()))
                {
                    MessageBox.Show("Xóa thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    TaiDanhSach(txtTimKiem.Text);
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nguyên vật liệu để xóa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xóa được (nguyên vật liệu này đang có trong phiếu nhập hoặc công thức): " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}