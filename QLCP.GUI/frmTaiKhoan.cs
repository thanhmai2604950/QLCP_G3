using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmTaiKhoan : Form
    {
        private BLLTaiKhoan bll = new BLLTaiKhoan();
        private const string PlaceholderTimKiem = "Nhập tên đăng nhập, họ tên hoặc vai trò...";

        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        // ============================================================
        // 1. KHỞI TẠO FORM & HIỂN THỊ DANH SÁCH
        // ============================================================

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            DatPlaceholderTimKiem();
            CauHinhCotDataGridView();
            TaiDanhSachTaiKhoan();
            this.ActiveControl = dgvTaiKhoan;
        }

        private void CauHinhCotDataGridView()
        {
            dgvTaiKhoan.AutoGenerateColumns = false;
            dgvTaiKhoan.Columns.Clear();

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaTaiKhoan",
                DataPropertyName = "MaTaiKhoan",
                HeaderText = "Mã TK",
                Visible = false
            });

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenDangNhap",
                DataPropertyName = "TenDangNhap",
                HeaderText = "Tên đăng nhập",
                FillWeight = 24
            });

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HoTen",
                DataPropertyName = "HoTen",
                HeaderText = "Họ tên",
                FillWeight = 32
            });

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "VaiTro",
                DataPropertyName = "VaiTro",
                HeaderText = "Vai trò",
                FillWeight = 22
            });

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                DataPropertyName = "TrangThai",
                HeaderText = "Trạng thái",
                FillWeight = 22
            });

            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaNhanVien",
                DataPropertyName = "MaNhanVien",
                HeaderText = "Mã NV",
                Visible = false
            });
        }

        private void TaiDanhSachTaiKhoan(string tuKhoa = "")
        {
            try
            {
                List<DTOTaiKhoan> ds = string.IsNullOrWhiteSpace(tuKhoa)
                    ? bll.loadTaiKhoan()
                    : bll.timTaiKhoan(tuKhoa);

                dgvTaiKhoan.DataSource = null;
                dgvTaiKhoan.DataSource = ds;

                CapNhatTrangThaiNut();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài khoản:\n" + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DTOTaiKhoan LayTaiKhoanDangChon()
        {
            if (dgvTaiKhoan.CurrentRow == null)
                return null;

            return dgvTaiKhoan.CurrentRow.DataBoundItem as DTOTaiKhoan;
        }

        private string LayMaTaiKhoanDangDangNhap()
        {
            return PhienDangNhap.TaiKhoanHienTai != null
                ? PhienDangNhap.TaiKhoanHienTai.MaTaiKhoan
                : "";
        }

        private void CapNhatTrangThaiNut()
        {
            DTOTaiKhoan tk = LayTaiKhoanDangChon();
            bool coDong = tk != null;

            btnDoiMatKhau.Enabled = coDong;
            btnPhanQuyen.Enabled = coDong;
            btnKhoaTaiKhoan.Enabled = coDong && tk.TrangThai == BLLTaiKhoan.TrangThaiHoatDong;
            btnMoKhoa.Enabled = coDong && tk.TrangThai == BLLTaiKhoan.TrangThaiDaKhoa;
        }

        // Tô màu cột Trạng thái (Xanh = Đang hoạt động, Đỏ = Đã khóa)
        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvTaiKhoan.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value != null)
            {
                string trangThai = e.Value.ToString();
                if (trangThai == BLLTaiKhoan.TrangThaiHoatDong)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(46, 125, 50);
                    e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(198, 40, 40);
                    e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatTrangThaiNut();
        }

        // ============================================================
        // 2. TÌM KIẾM & LÀM MỚI
        // ============================================================

        private void DatPlaceholderTimKiem()
        {
            txtTimKiem.Text = PlaceholderTimKiem;
            txtTimKiem.ForeColor = Color.Gray;
        }

        private string LayTuKhoaTimKiem()
        {
            if (txtTimKiem.Text == PlaceholderTimKiem && txtTimKiem.ForeColor == Color.Gray)
                return "";

            return txtTimKiem.Text.Trim();
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == PlaceholderTimKiem && txtTimKiem.ForeColor == Color.Gray)
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.FromArgb(62, 39, 35);
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                DatPlaceholderTimKiem();
            }
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachTaiKhoan(LayTuKhoaTimKiem());
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TaiDanhSachTaiKhoan(LayTuKhoaTimKiem());
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            DatPlaceholderTimKiem();
            TaiDanhSachTaiKhoan();
        }

        // ============================================================
        // 3. CÁC NÚT CHỨC NĂNG CHÍNH (TẠO / KHÓA / MỞ KHÓA / ĐỔI MK / PHÂN QUYỀN)
        // ============================================================

        private void btnTaoTaiKhoan_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dtNhanVien = bll.loadNhanVienChuaCoTaiKhoan();
                if (dtNhanVien.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Tất cả nhân viên hiện có đều đã được cấp tài khoản!\n" +
                        "Hãy thêm nhân viên mới trong bảng NhanVien trước khi tạo tài khoản mới.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                HienHopThoaiTaoTaiKhoan(dtNhanVien);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở hộp thoại tạo tài khoản:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoaTaiKhoan_Click(object sender, EventArgs e)
        {
            DTOTaiKhoan tk = LayTaiKhoanDangChon();
            if (tk == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản cần khóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn KHÓA tài khoản '" + tk.TenDangNhap + "' (" + tk.HoTen + ")?",
                "Xác nhận khóa tài khoản", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                string loi = bll.khoaTaiKhoan(tk.MaTaiKhoan, LayMaTaiKhoanDangDangNhap());
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đã khóa tài khoản '" + tk.TenDangNhap + "' thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTaiKhoan(LayTuKhoaTimKiem());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khóa tài khoản:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            DTOTaiKhoan tk = LayTaiKhoanDangChon();
            if (tk == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản cần mở khóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn MỞ KHÓA tài khoản '" + tk.TenDangNhap + "' (" + tk.HoTen + ")?",
                "Xác nhận mở khóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                string loi = bll.moKhoaTaiKhoan(tk.MaTaiKhoan);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể mở khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đã mở khóa tài khoản '" + tk.TenDangNhap + "' thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTaiKhoan(LayTuKhoaTimKiem());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở khóa tài khoản:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            DTOTaiKhoan tk = LayTaiKhoanDangChon();
            if (tk == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản cần đổi mật khẩu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HienHopThoaiDoiMatKhau(tk);
        }

        private void btnPhanQuyen_Click(object sender, EventArgs e)
        {
            DTOTaiKhoan tk = LayTaiKhoanDangChon();
            if (tk == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản cần phân quyền!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HienHopThoaiPhanQuyen(tk);
        }

        // ============================================================
        // 4. HỘP THOẠI NHẬP LIỆU ĐỒNG BỘ TÔNG MÀU CÀ PHÊ
        // ============================================================

        private void HienHopThoaiTaoTaiKhoan(DataTable dtNhanVien)
        {
            using (Form dlg = TaoFormHopThoai("Tạo tài khoản mới", 430, 305))
            {
                Label lblNV = TaoNhan("Nhân viên:", 24, 24);
                ComboBox cboNV = new ComboBox
                {
                    Location = new Point(24, 48),
                    Size = new Size(365, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F),
                    DataSource = dtNhanVien,
                    DisplayMember = "HienThi",
                    ValueMember = "MaNhanVien"
                };

                Label lblTenDN = TaoNhan("Tên đăng nhập:", 24, 88);
                TextBox txtTenDN = new TextBox
                {
                    Location = new Point(24, 112),
                    Size = new Size(365, 26),
                    Font = new Font("Segoe UI", 10F),
                    MaxLength = 50
                };

                Label lblVaiTro = TaoNhan("Vai trò:", 24, 150);
                ComboBox cboVaiTro = new ComboBox
                {
                    Location = new Point(24, 174),
                    Size = new Size(365, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F)
                };
                cboVaiTro.Items.AddRange(BLLTaiKhoan.DanhSachVaiTro);
                cboVaiTro.SelectedIndex = 1; // Mặc định chọn "Thu ngân"

                Label lblGhiChuMK = new Label
                {
                    Text = "Mật khẩu mặc định ban đầu: " + BLLDangNhap.MatKhauMacDinh + " (lưu mã hóa SHA-256)",
                    Location = new Point(24, 212),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(148, 68, 14)
                };

                Button btnLuu = TaoNutHopThoai("Tạo tài khoản", Color.FromArgb(198, 108, 45), Color.White, 185, 244, 120);
                Button btnHuy = TaoNutHopThoai("Hủy", Color.FromArgb(225, 215, 200), Color.FromArgb(62, 39, 35), 315, 244, 74);
                btnHuy.DialogResult = DialogResult.Cancel;

                btnLuu.Click += (s, ev) =>
                {
                    try
                    {
                        string maNV = cboNV.SelectedValue != null ? cboNV.SelectedValue.ToString() : "";
                        string vaiTro = cboVaiTro.SelectedItem != null ? cboVaiTro.SelectedItem.ToString() : "";

                        string loi = bll.taoTaiKhoan(txtTenDN.Text, BLLDangNhap.MatKhauMacDinh, vaiTro, maNV);
                        if (loi != null)
                        {
                            MessageBox.Show(loi, "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        MessageBox.Show(
                            "Tạo tài khoản '" + txtTenDN.Text.Trim() + "' thành công!\n" +
                            "Mật khẩu mặc định ban đầu: " + BLLDangNhap.MatKhauMacDinh,
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tạo tài khoản:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[] { lblNV, cboNV, lblTenDN, txtTenDN, lblVaiTro, cboVaiTro, lblGhiChuMK, btnLuu, btnHuy });
                dlg.AcceptButton = btnLuu;
                dlg.CancelButton = btnHuy;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    TaiDanhSachTaiKhoan(LayTuKhoaTimKiem());
                }
            }
        }

        private void HienHopThoaiDoiMatKhau(DTOTaiKhoan tk)
        {
            using (Form dlg = TaoFormHopThoai("Đổi mật khẩu tài khoản", 430, 295))
            {
                Label lblThongTin = new Label
                {
                    Text = "Tài khoản: " + tk.TenDangNhap + " (" + tk.HoTen + ")",
                    Location = new Point(24, 20),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(198, 108, 45)
                };

                Label lblMKMoi = TaoNhan("Mật khẩu mới (tối thiểu 6 ký tự):", 24, 56);
                TextBox txtMKMoi = new TextBox
                {
                    Location = new Point(24, 80),
                    Size = new Size(365, 26),
                    Font = new Font("Segoe UI", 10F),
                    UseSystemPasswordChar = true
                };

                Label lblXacNhan = TaoNhan("Xác nhận mật khẩu mới:", 24, 118);
                TextBox txtXacNhan = new TextBox
                {
                    Location = new Point(24, 142),
                    Size = new Size(365, 26),
                    Font = new Font("Segoe UI", 10F),
                    UseSystemPasswordChar = true
                };

                CheckBox chkHien = new CheckBox
                {
                    Text = "Hiện mật khẩu",
                    Location = new Point(24, 180),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Color.FromArgb(78, 52, 46)
                };
                chkHien.CheckedChanged += (s, ev) =>
                {
                    txtMKMoi.UseSystemPasswordChar = !chkHien.Checked;
                    txtXacNhan.UseSystemPasswordChar = !chkHien.Checked;
                };

                Button btnLuu = TaoNutHopThoai("Lưu mật khẩu", Color.FromArgb(93, 64, 55), Color.White, 185, 224, 120);
                Button btnHuy = TaoNutHopThoai("Hủy", Color.FromArgb(225, 215, 200), Color.FromArgb(62, 39, 35), 315, 224, 74);
                btnHuy.DialogResult = DialogResult.Cancel;

                btnLuu.Click += (s, ev) =>
                {
                    try
                    {
                        string loi = bll.doiMatKhau(tk.MaTaiKhoan, txtMKMoi.Text, txtXacNhan.Text);
                        if (loi != null)
                        {
                            MessageBox.Show(loi, "Không thể đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        MessageBox.Show("Đã cập nhật mật khẩu mới cho '" + tk.TenDangNhap + "' thành công!",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi đổi mật khẩu:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[] { lblThongTin, lblMKMoi, txtMKMoi, lblXacNhan, txtXacNhan, chkHien, btnLuu, btnHuy });
                dlg.AcceptButton = btnLuu;
                dlg.CancelButton = btnHuy;
                dlg.ShowDialog(this);
            }
        }

        private void HienHopThoaiPhanQuyen(DTOTaiKhoan tk)
        {
            using (Form dlg = TaoFormHopThoai("Phân quyền tài khoản", 410, 225))
            {
                Label lblThongTin = new Label
                {
                    Text = "Tài khoản: " + tk.TenDangNhap + " (" + tk.HoTen + ")",
                    Location = new Point(24, 20),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(198, 108, 45)
                };

                Label lblVaiTro = TaoNhan("Chọn vai trò mới:", 24, 60);
                ComboBox cboVaiTro = new ComboBox
                {
                    Location = new Point(24, 84),
                    Size = new Size(345, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F)
                };
                cboVaiTro.Items.AddRange(BLLTaiKhoan.DanhSachVaiTro);
                cboVaiTro.SelectedItem = tk.VaiTro;

                Button btnLuu = TaoNutHopThoai("Cập nhật", Color.FromArgb(121, 85, 72), Color.White, 175, 145, 110);
                Button btnHuy = TaoNutHopThoai("Hủy", Color.FromArgb(225, 215, 200), Color.FromArgb(62, 39, 35), 295, 145, 74);
                btnHuy.DialogResult = DialogResult.Cancel;

                btnLuu.Click += (s, ev) =>
                {
                    try
                    {
                        string vaiTroMoi = cboVaiTro.SelectedItem != null ? cboVaiTro.SelectedItem.ToString() : "";
                        string loi = bll.phanQuyen(tk.MaTaiKhoan, vaiTroMoi, LayMaTaiKhoanDangDangNhap());
                        if (loi != null)
                        {
                            MessageBox.Show(loi, "Không thể phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        MessageBox.Show("Đã đổi vai trò của '" + tk.TenDangNhap + "' thành '" + vaiTroMoi + "'!",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi phân quyền:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[] { lblThongTin, lblVaiTro, cboVaiTro, btnLuu, btnHuy });
                dlg.AcceptButton = btnLuu;
                dlg.CancelButton = btnHuy;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    TaiDanhSachTaiKhoan(LayTuKhoaTimKiem());
                }
            }
        }

        private Form TaoFormHopThoai(string tieuDe, int rong, int cao)
        {
            return new Form
            {
                Text = tieuDe,
                ClientSize = new Size(rong, cao),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(245, 240, 232)
            };
        }

        private Label TaoNhan(string noiDung, int x, int y)
        {
            return new Label
            {
                Text = noiDung,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(78, 52, 46)
            };
        }

        private Button TaoNutHopThoai(string chu, Color mauNen, Color mauChu, int x, int y, int rong)
        {
            Button btn = new Button
            {
                Text = chu,
                Location = new Point(x, y),
                Size = new Size(rong, 36),
                BackColor = mauNen,
                ForeColor = mauChu,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
        // Tự động lọc danh sách khi gõ vào ô tìm kiếm
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            // Tránh chạy truy vấn khi form chưa khởi tạo xong
            if (!this.IsHandleCreated || !txtTimKiem.Focused) return;

            string tuKhoa = txtTimKiem.Text.Trim();

            // Bỏ qua nếu đang hiển thị chữ gợi ý (sửa lại chuỗi này nếu Designer đặt chữ khác)
            if (tuKhoa == "Tìm kiếm tài khoản" || tuKhoa == "Tìm kiếm tài khoản...") return;

            TaiDanhSachTaiKhoan(tuKhoa);
        }

        // Bỏ khung nét đứt (focus rectangle) quanh ô khi bấm chọn dòng trên lưới
        private void dgvTaiKhoan_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Focus);
                e.Handled = true;
            }
        }
    }
}

