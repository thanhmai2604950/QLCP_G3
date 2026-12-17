using System;
using System.Linq;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmLoaiSanPham : Form
    {
        private bool _dangChonDong = false;

        public frmLoaiSanPham()
        {
            InitializeComponent();
        }

        private void frmLoaiSanPham_Load(object sender, EventArgs e)
        {
            LoadDuLieu("");
            LamMoiForm();
        }

        // 1. LOAD & TÌM KIẾM bằng LINQ to SQL
        private void LoadDuLieu(string tuKhoa)
        {
            try
            {
                using (QLCPDataContext db = new QLCPDataContext())
                {
                    tuKhoa = tuKhoa.Trim();

                    var ds = from lsp in db.LoaiSanPhams
                             where tuKhoa == ""
                                || lsp.MaLoai.Contains(tuKhoa)
                                || lsp.TenLoai.Contains(tuKhoa)
                             orderby lsp.MaLoai
                             select new
                             {
                                 lsp.MaLoai,
                                 lsp.TenLoai
                             };

                    dgvLoaiSanPham.DataSource = ds.ToList();

                    if (dgvLoaiSanPham.Columns["MaLoai"] != null)
                        dgvLoaiSanPham.Columns["MaLoai"].HeaderText = "Mã loại";
                    if (dgvLoaiSanPham.Columns["TenLoai"] != null)
                        dgvLoaiSanPham.Columns["TenLoai"].HeaderText = "Tên loại sản phẩm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa trắng ô nhập để sẵn sàng thêm mới
        private void LamMoiForm()
        {
            _dangChonDong = false;
            txtMaLoai.ReadOnly = false;
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            dgvLoaiSanPham.ClearSelection();
            txtMaLoai.Focus();
        }

        // Khi bấm chọn một dòng trên lưới
        private void dgvLoaiSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLoaiSanPham.Rows[e.RowIndex];
            txtMaLoai.Text = row.Cells["MaLoai"].Value != null ? row.Cells["MaLoai"].Value.ToString() : "";
            txtTenLoai.Text = row.Cells["TenLoai"].Value != null ? row.Cells["TenLoai"].Value.ToString() : "";

            _dangChonDong = true;
            txtMaLoai.ReadOnly = true; // Không cho sửa khóa chính MaLoai
        }

        // 2. THÊM mới bằng InsertOnSubmit + SubmitChanges
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (_dangChonDong)
            {
                MessageBox.Show("Hãy bấm \"Làm mới\" trước khi nhập loại sản phẩm mới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maLoai = txtMaLoai.Text.Trim();
            string tenLoai = txtTenLoai.Text.Trim();

            if (maLoai == "" || tenLoai == "")
            {
                MessageBox.Show("Mã loại và Tên loại không được để trống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (QLCPDataContext db = new QLCPDataContext())
                {
                    if (db.LoaiSanPhams.Any(l => l.MaLoai == maLoai))
                    {
                        MessageBox.Show("Mã loại sản phẩm đã tồn tại!", "Cảnh báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (db.LoaiSanPhams.Any(l => l.TenLoai == tenLoai))
                    {
                        MessageBox.Show("Tên loại sản phẩm đã tồn tại!", "Cảnh báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    LoaiSanPham lspMoi = new LoaiSanPham();
                    lspMoi.MaLoai = maLoai;
                    lspMoi.TenLoai = tenLoai;

                    db.LoaiSanPhams.InsertOnSubmit(lspMoi);
                    db.SubmitChanges();

                    MessageBox.Show("Thêm thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDuLieu(txtTimKiem.Text);
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. SỬA thông tin bằng FirstOrDefault + SubmitChanges
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!_dangChonDong)
            {
                MessageBox.Show("Hãy chọn loại sản phẩm cần sửa trên lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maLoai = txtMaLoai.Text.Trim();
            string tenLoai = txtTenLoai.Text.Trim();

            if (tenLoai == "")
            {
                MessageBox.Show("Tên loại không được để trống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (QLCPDataContext db = new QLCPDataContext())
                {
                    LoaiSanPham lspSua = db.LoaiSanPhams.FirstOrDefault(l => l.MaLoai == maLoai);
                    if (lspSua == null)
                    {
                        MessageBox.Show("Không tìm thấy loại sản phẩm để sửa!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (db.LoaiSanPhams.Any(l => l.TenLoai == tenLoai && l.MaLoai != maLoai))
                    {
                        MessageBox.Show("Tên loại sản phẩm đã tồn tại ở loại khác!", "Cảnh báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    lspSua.TenLoai = tenLoai;
                    db.SubmitChanges();

                    MessageBox.Show("Sửa thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDuLieu(txtTimKiem.Text);
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. XÓA bằng DeleteOnSubmit + SubmitChanges
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!_dangChonDong)
            {
                MessageBox.Show("Hãy chọn loại sản phẩm cần xóa trên lưới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maLoai = txtMaLoai.Text.Trim();
            string tenLoai = txtTenLoai.Text.Trim();

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa loại sản phẩm '" + tenLoai + "' (" + maLoai + ") không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes)
                return;

            try
            {
                using (QLCPDataContext db = new QLCPDataContext())
                {
                    if (db.SanPhams.Any(sp => sp.MaLoai == maLoai))
                    {
                        MessageBox.Show("Không thể xóa vì vẫn còn sản phẩm thuộc loại này!", "Cảnh báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    LoaiSanPham lspXoa = db.LoaiSanPhams.FirstOrDefault(l => l.MaLoai == maLoai);
                    if (lspXoa == null)
                    {
                        MessageBox.Show("Không tìm thấy loại sản phẩm để xóa!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    db.LoaiSanPhams.DeleteOnSubmit(lspXoa);
                    db.SubmitChanges();

                    MessageBox.Show("Xóa thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDuLieu(txtTimKiem.Text);
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. TÌM KIẾM
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDuLieu(txtTimKiem.Text);
            if (dgvLoaiSanPham.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy loại sản phẩm nào.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // 6. LÀM MỚI
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadDuLieu("");
            LamMoiForm();
        }
    }
}