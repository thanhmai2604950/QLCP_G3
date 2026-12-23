using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmLoaiSanPham : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly Color MauCam = Color.FromArgb(232, 106, 40);
        private readonly Color MauChuPhu = Color.FromArgb(120, 88, 68);
        private readonly Color MauVienBoLoc = Color.FromArgb(218, 178, 142);
        private readonly Color MauVienO = Color.FromArgb(196, 186, 176);
        private readonly Color MauNenKhoa = Color.FromArgb(245, 240, 235);

        private bool _dangChonDong = false;

        public frmLoaiSanPham()
        {
            InitializeComponent();
            pnlThongTin.Resize += (s, e) => pnlThongTin.Invalidate();
            pnlTimKiemBox.Resize += (s, e) => pnlTimKiemBox.Invalidate();
            pnlMaLoai.Resize += (s, e) => pnlMaLoai.Invalidate();
            pnlTenLoai.Resize += (s, e) => pnlTenLoai.Invalidate();
        }

        private void frmLoaiSanPham_Load(object sender, EventArgs e)
        {
            SendMessage(txtTimKiem.Handle, EM_SETCUEBANNER, (IntPtr)1, "Nhập mã hoặc tên loại sản phẩm...");
            SendMessage(txtMaLoai.Handle, EM_SETCUEBANNER, (IntPtr)1, "VD: CF, TE, SN...");
            SendMessage(txtTenLoai.Handle, EM_SETCUEBANNER, (IntPtr)1, "Nhập tên loại sản phẩm");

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
            txtMaLoai.BackColor = Color.White;
            pnlMaLoai.BackColor = Color.White;

            txtMaLoai.Clear();
            txtTenLoai.Clear();
            dgvLoaiSanPham.ClearSelection();

            lblCheDo.Text = "Chế độ: Thêm loại sản phẩm mới";
            lblCheDo.ForeColor = MauChuPhu;
            txtMaLoai.Focus();
        }

        // Khi bấm chọn một dòng trên lưới
        private void dgvLoaiSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLoaiSanPham.Rows[e.RowIndex];
            string ma = row.Cells["MaLoai"].Value != null ? row.Cells["MaLoai"].Value.ToString() : "";
            string ten = row.Cells["TenLoai"].Value != null ? row.Cells["TenLoai"].Value.ToString() : "";

            txtMaLoai.Text = ma;
            txtTenLoai.Text = ten;

            _dangChonDong = true;
            txtMaLoai.ReadOnly = true;
            txtMaLoai.BackColor = MauNenKhoa;
            pnlMaLoai.BackColor = MauNenKhoa;

            lblCheDo.Text = "Đang chọn: " + ma + "  (có thể Sửa hoặc Xóa)";
            lblCheDo.ForeColor = MauCam;
        }

        private void btnNhapMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        // 2. THÊM mới bằng InsertOnSubmit + SubmitChanges
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (_dangChonDong)
            {
                MessageBox.Show("Hãy bấm \"Nhập mới\" trước khi nhập loại sản phẩm mới.", "Thông báo",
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

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimKiem.PerformClick();
            }
        }

        // 6. LÀM MỚI
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadDuLieu("");
            LamMoiForm();
        }

        // ==================== VẼ VIỀN & ICON ĐỒNG BỘ frmSanPham ====================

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