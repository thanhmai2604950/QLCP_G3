using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmNhanVien : Form
    {
        private const string PlaceholderTimKiem = "Tìm kiếm theo tên hoặc SĐT...";

        private BLLNhanVien bLLNhanVien = new BLLNhanVien();
        private bool dangKhoiTao = true;
        private bool dangHienPlaceholder = true;
        private int tongSoNhanVien = 0;

        public frmNhanVien()
        {
            InitializeComponent();

            // Bật DoubleBuffered cho DataGridView để vẽ icon Sửa/Xóa mượt, không nháy màn hình
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                dgvNhanVien,
                new object[] { true });
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;

            // Đổ danh sách lọc vị trí
            cboLocViTri.Items.Clear();
            cboLocViTri.Items.Add(BLLNhanVien.TatCaViTri);
            cboLocViTri.Items.AddRange(BLLNhanVien.DanhSachViTri);
            cboLocViTri.SelectedIndex = 0;

            // Đặt trạng thái chữ gợi ý ban đầu cho ô tìm kiếm
            DatPlaceholderTimKiem();

            dangKhoiTao = false;

            // Tải danh sách nhân viên từ SQL
            TaiDanhSachNhanVien();

            // Đưa focus ban đầu sang lưới để ô tìm kiếm không bị kích hoạt Leave ngoài ý muốn
            this.ActiveControl = dgvNhanVien;
        }

        // ==================== TẢI DỮ LIỆU & TÌM KIẾM / LỌC ====================

        private string LayTuKhoaTimKiem()
        {
            if (dangHienPlaceholder) return "";
            string text = txtTimKiem.Text.Trim();
            return text == PlaceholderTimKiem ? "" : text;
        }

        private string LayViTriDangLoc()
        {
            return cboLocViTri.SelectedItem != null ? cboLocViTri.SelectedItem.ToString() : BLLNhanVien.TatCaViTri;
        }

        private void TaiDanhSachNhanVien()
        {
            try
            {
                string tuKhoa = LayTuKhoaTimKiem();
                string viTri = LayViTriDangLoc();

                // Luôn cập nhật tổng số nhân viên thực tế trong CSDL để hiển thị dòng chân bảng
                List<DTONhanVien> tatCa = bLLNhanVien.loadNhanVien();
                tongSoNhanVien = tatCa.Count;

                List<DTONhanVien> ketQua;
                if (tuKhoa == "" && viTri == BLLNhanVien.TatCaViTri)
                {
                    ketQua = tatCa;
                }
                else
                {
                    ketQua = bLLNhanVien.timVaLocNhanVien(tuKhoa, viTri);
                }

                dgvNhanVien.DataSource = null;
                dgvNhanVien.DataSource = ketQua;

                lblThongKe.Text = "Hiển thị " + ketQua.Count + " trên tổng số " + tongSoNhanVien + " nhân viên";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách nhân viên từ cơ sở dữ liệu QLCP.\nChi tiết: " + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DatPlaceholderTimKiem()
        {
            dangHienPlaceholder = true;
            txtTimKiem.Text = PlaceholderTimKiem;
            txtTimKiem.ForeColor = Color.FromArgb(160, 142, 130);
        }

        private void pnlTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Focus();
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (dangHienPlaceholder)
            {
                dangHienPlaceholder = false;
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.FromArgb(74, 44, 29);
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                DatPlaceholderTimKiem();
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dangKhoiTao || !this.IsHandleCreated || !txtTimKiem.Focused || dangHienPlaceholder)
                return;

            TaiDanhSachNhanVien();
        }

        private void cboLocViTri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangKhoiTao) return;
            TaiDanhSachNhanVien();
        }

        // ==================== VẼ VIỀN THẺ, ICON KÍNH LÚP, NHÃN VỊ TRÍ & NÚT THAO TÁC ====================

        private void pnlCard_Paint(object sender, PaintEventArgs e)
        {
            Panel pnl = sender as Panel;
            if (pnl == null) return;

            using (Pen pen = new Pen(Color.FromArgb(236, 224, 212), 1F))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            }
        }

        private void pnlChanBang_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.FromArgb(240, 231, 222), 1F))
            {
                e.Graphics.DrawLine(pen, 0, 0, pnlChanBang.Width, 0);
            }
        }

        private void pnlTimKiem_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen borderPen = new Pen(Color.FromArgb(228, 215, 202), 1F))
            {
                g.DrawRectangle(borderPen, 0, 0, pnlTimKiem.Width - 1, pnlTimKiem.Height - 1);
            }

            // Vẽ icon kính lúp bên trái ô tìm kiếm
            using (Pen iconPen = new Pen(Color.FromArgb(156, 136, 122), 1.6F))
            {
                iconPen.StartCap = LineCap.Round;
                iconPen.EndCap = LineCap.Round;
                g.DrawEllipse(iconPen, 12, 12, 11, 11);
                g.DrawLine(iconPen, 21.5F, 21.5F, 26F, 26F);
            }
        }

        // Tạo hình chữ nhật bo góc (dùng cho nhãn vị trí công việc)
        private GraphicsPath TaoHinhBoGoc(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Trả về màu nền & màu chữ cho từng vị trí công việc giống Hình 2
        private void LayMauNhanViTri(string viTri, out Color mauNen, out Color mauChu)
        {
            switch (viTri)
            {
                case "Quản lý":
                    mauNen = Color.FromArgb(253, 235, 215);
                    mauChu = Color.FromArgb(196, 98, 22);
                    break;
                case "Thu ngân":
                    mauNen = Color.FromArgb(238, 242, 246);
                    mauChu = Color.FromArgb(71, 85, 105);
                    break;
                case "Phục vụ":
                    mauNen = Color.FromArgb(230, 244, 234);
                    mauChu = Color.FromArgb(30, 126, 52);
                    break;
                case "Pha chế":
                    mauNen = Color.FromArgb(243, 232, 222);
                    mauChu = Color.FromArgb(123, 75, 42);
                    break;
                default: // Nhân viên kho
                    mauNen = Color.FromArgb(241, 238, 246);
                    mauChu = Color.FromArgb(94, 75, 139);
                    break;
            }
        }

        // Tính tọa độ chính xác 2 nút Sửa (trái) và Xóa (phải) trong ô THAO TÁC
        private void LayKhungNutThaoTac(Rectangle cellBounds, out Rectangle rectSua, out Rectangle rectXoa)
        {
            int btnSize = 28;
            int gap = 10;
            int totalW = btnSize * 2 + gap;
            int startX = cellBounds.X + (cellBounds.Width - totalW) / 2;
            int startY = cellBounds.Y + (cellBounds.Height - btnSize) / 2;
            rectSua = new Rectangle(startX, startY, btnSize, btnSize);
            rectXoa = new Rectangle(startX + btnSize + gap, startY, btnSize, btnSize);
        }

        private void dgvNhanVien_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // 1. Vẽ nhãn bo tròn cho cột Vị trí công việc
            if (e.ColumnIndex == colViTri.Index)
            {
                e.PaintBackground(e.CellBounds, true);

                string viTri = e.FormattedValue != null ? e.FormattedValue.ToString() : "";
                if (!string.IsNullOrEmpty(viTri))
                {
                    Color mauNen, mauChu;
                    LayMauNhanViTri(viTri, out mauNen, out mauChu);

                    using (Font pillFont = new Font("Segoe UI", 8.75F, FontStyle.Bold))
                    {
                        Size textSize = TextRenderer.MeasureText(viTri, pillFont);
                        int pillW = textSize.Width + 16;
                        int pillH = 26;
                        int pillX = e.CellBounds.X + 10;
                        int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;
                        Rectangle pillRect = new Rectangle(pillX, pillY, pillW, pillH);

                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        using (GraphicsPath path = TaoHinhBoGoc(pillRect, 12))
                        using (SolidBrush brush = new SolidBrush(mauNen))
                        {
                            e.Graphics.FillPath(brush, path);
                        }

                        TextRenderer.DrawText(
                            e.Graphics,
                            viTri,
                            pillFont,
                            pillRect,
                            mauChu,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                }

                e.Handled = true;
                return;
            }

            // 2. Vẽ 2 icon Sửa (bút chì) và Xóa (thùng rác) trong cột THAO TÁC
            if (e.ColumnIndex == colThaoTac.Index)
            {
                e.PaintBackground(e.CellBounds, true);

                Rectangle rectSua, rectXoa;
                LayKhungNutThaoTac(e.CellBounds, out rectSua, out rectXoa);

                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Icon Sửa (cây bút) màu nâu đậm
                using (Pen penSua = new Pen(Color.FromArgb(110, 88, 74), 1.6F))
                {
                    penSua.StartCap = LineCap.Round;
                    penSua.EndCap = LineCap.Round;
                    penSua.LineJoin = LineJoin.Round;

                    int x = rectSua.X + 6;
                    int y = rectSua.Y + 6;
                    // Thân bút chéo
                    g.DrawPolygon(penSua, new PointF[]
                    {
                        new PointF(x + 11, y + 1),
                        new PointF(x + 15, y + 5),
                        new PointF(x + 5, y + 15),
                        new PointF(x + 1, y + 15),
                        new PointF(x + 1, y + 11)
                    });
                    g.DrawLine(penSua, x + 9, y + 3, x + 13, y + 7);
                }

                // Icon Xóa (thùng rác) màu đỏ nhẹ
                using (Pen penXoa = new Pen(Color.FromArgb(196, 69, 69), 1.6F))
                {
                    penXoa.StartCap = LineCap.Round;
                    penXoa.EndCap = LineCap.Round;
                    penXoa.LineJoin = LineJoin.Round;

                    int x = rectXoa.X + 7;
                    int y = rectXoa.Y + 6;
                    // Nắp thùng rác
                    g.DrawLine(penXoa, x, y + 3, x + 14, y + 3);
                    g.DrawLine(penXoa, x + 4.5F, y + 3, x + 4.5F, y + 1);
                    g.DrawLine(penXoa, x + 4.5F, y + 1, x + 9.5F, y + 1);
                    g.DrawLine(penXoa, x + 9.5F, y + 1, x + 9.5F, y + 3);
                    // Thân thùng rác
                    g.DrawLines(penXoa, new PointF[]
                    {
                        new PointF(x + 2, y + 3),
                        new PointF(x + 3, y + 15),
                        new PointF(x + 11, y + 15),
                        new PointF(x + 12, y + 3)
                    });
                    // 2 sọc dọc bên trong
                    g.DrawLine(penXoa, x + 5.5F, y + 6.5F, x + 5.5F, y + 12F);
                    g.DrawLine(penXoa, x + 8.5F, y + 6.5F, x + 8.5F, y + 12F);
                }

                e.Handled = true;
            }
        }

        // Đổi con trỏ thành bàn tay khi di chuột vào icon Sửa hoặc Xóa
        private void dgvNhanVien_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colThaoTac.Index)
            {
                Rectangle cellRect = dgvNhanVien.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                Rectangle localBounds = new Rectangle(0, 0, cellRect.Width, cellRect.Height);
                Rectangle rectSua, rectXoa;
                LayKhungNutThaoTac(localBounds, out rectSua, out rectXoa);

                dgvNhanVien.Cursor = (rectSua.Contains(e.Location) || rectXoa.Contains(e.Location))
                    ? Cursors.Hand
                    : Cursors.Default;
            }
            else
            {
                dgvNhanVien.Cursor = Cursors.Default;
            }
        }

        private void dgvNhanVien_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            dgvNhanVien.Cursor = Cursors.Default;
        }

        // Bắt sự kiện bấm vào icon Sửa hoặc icon Xóa trên từng dòng
        private void dgvNhanVien_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colThaoTac.Index) return;

            DTONhanVien nv = dgvNhanVien.Rows[e.RowIndex].DataBoundItem as DTONhanVien;
            if (nv == null) return;

            Rectangle cellRect = dgvNhanVien.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            Rectangle localBounds = new Rectangle(0, 0, cellRect.Width, cellRect.Height);
            Rectangle rectSua, rectXoa;
            LayKhungNutThaoTac(localBounds, out rectSua, out rectXoa);

            if (rectSua.Contains(e.Location))
            {
                HienHopThoaiNhanVien(nv);
            }
            else if (rectXoa.Contains(e.Location))
            {
                XuLyXoaNhanVien(nv);
            }
        }

        // Nhấp đúp vào dòng cũng mở nhanh hộp thoại Sửa thông tin (tiện xem cả Địa chỉ)
        private void dgvNhanVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == colThaoTac.Index) return;

            DTONhanVien nv = dgvNhanVien.Rows[e.RowIndex].DataBoundItem as DTONhanVien;
            if (nv != null)
            {
                HienHopThoaiNhanVien(nv);
            }
        }

        // ==================== CHỨC NĂNG THÊM / SỬA / XÓA NHÂN VIÊN ====================

        private void btnThemNhanVien_Click(object sender, EventArgs e)
        {
            HienHopThoaiNhanVien(null);
        }

        private void XuLyXoaNhanVien(DTONhanVien nv)
        {
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên '" + nv.HoTen + "' (" + nv.MaNhanVien + ")?",
                "Xác nhận xóa nhân viên",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                string loi = bLLNhanVien.xoaNhanVien(nv.MaNhanVien);
                if (loi != null)
                {
                    MessageBox.Show(loi, "Không thể xóa nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đã xóa nhân viên '" + nv.HoTen + "' thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachNhanVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhân viên:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Label TaoNhanHopThoai(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(74, 44, 29)
            };
        }

        // Hộp thoại dùng chung cho cả Thêm mới (nvSua == null) và Sửa (nvSua != null)
        private void HienHopThoaiNhanVien(DTONhanVien nvSua)
        {
            bool laThemMoi = (nvSua == null);

            string maMacDinh = "";
            if (laThemMoi)
            {
                try
                {
                    maMacDinh = bLLNhanVien.taoMaNhanVienMoi();
                }
                catch
                {
                    maMacDinh = "NV001";
                }
            }
            else
            {
                maMacDinh = nvSua.MaNhanVien;
            }

            using (Form dlg = new Form())
            {
                dlg.Text = laThemMoi ? "Thêm nhân viên mới" : "Cập nhật thông tin nhân viên";
                dlg.Size = new Size(470, 505);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Color.FromArgb(251, 246, 241);
                dlg.Font = new Font("Segoe UI", 9.5F);

                Label lblTieuDeDlg = new Label
                {
                    Text = laThemMoi ? "Thông tin nhân viên mới" : "Chỉnh sửa nhân viên " + maMacDinh,
                    Location = new Point(24, 16),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(234, 128, 37)
                };

                // Dòng 1: Mã nhân viên & Vị trí công việc
                Label lblMa = TaoNhanHopThoai("Mã nhân viên:", 24, 54);
                TextBox txtMa = new TextBox
                {
                    Location = new Point(24, 78),
                    Size = new Size(140, 26),
                    Text = maMacDinh,
                    ReadOnly = true,
                    BackColor = Color.FromArgb(242, 236, 230),
                    ForeColor = Color.FromArgb(90, 70, 58),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };

                Label lblViTri = TaoNhanHopThoai("Vị trí công việc (*):", 184, 54);
                ComboBox cboViTri = new ComboBox
                {
                    Location = new Point(184, 78),
                    Size = new Size(244, 26),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F)
                };
                cboViTri.Items.AddRange(BLLNhanVien.DanhSachViTri);
                if (!laThemMoi && cboViTri.Items.Contains(nvSua.ViTriCongViec))
                    cboViTri.SelectedItem = nvSua.ViTriCongViec;
                else
                    cboViTri.SelectedIndex = 2; // Mặc định Phục vụ

                // Dòng 2: Họ và tên
                Label lblHoTen = TaoNhanHopThoai("Họ và tên (*):", 24, 118);
                TextBox txtHoTen = new TextBox
                {
                    Location = new Point(24, 142),
                    Size = new Size(404, 26),
                    MaxLength = 100,
                    Font = new Font("Segoe UI", 10F),
                    Text = laThemMoi ? "" : nvSua.HoTen
                };

                // Dòng 3: Ngày sinh & Giới tính
                Label lblNgaySinh = TaoNhanHopThoai("Ngày sinh (*):", 24, 182);
                DateTimePicker dtpNgaySinh = new DateTimePicker
                {
                    Location = new Point(24, 206),
                    Size = new Size(200, 26),
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "dd/MM/yyyy",
                    Font = new Font("Segoe UI", 10F),
                    Value = laThemMoi ? new DateTime(2000, 1, 1) : nvSua.NgaySinh
                };

                Label lblGioiTinh = TaoNhanHopThoai("Giới tính:", 244, 182);
                ComboBox cboGioiTinh = new ComboBox
                {
                    Location = new Point(244, 206),
                    Size = new Size(184, 26),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10F)
                };
                cboGioiTinh.Items.AddRange(BLLNhanVien.DanhSachGioiTinh);
                if (!laThemMoi && cboGioiTinh.Items.Contains(nvSua.GioiTinh))
                    cboGioiTinh.SelectedItem = nvSua.GioiTinh;
                else
                    cboGioiTinh.SelectedIndex = 0;

                // Dòng 4: Số điện thoại
                Label lblSDT = TaoNhanHopThoai("Số điện thoại (*) (10 số, bắt đầu bằng 0):", 24, 246);
                TextBox txtSDT = new TextBox
                {
                    Location = new Point(24, 270),
                    Size = new Size(404, 26),
                    MaxLength = 10,
                    Font = new Font("Segoe UI", 10F),
                    Text = laThemMoi ? "" : nvSua.SoDienThoai
                };
                // Chỉ cho nhập chữ số vào ô Số điện thoại
                txtSDT.KeyPress += (s, ev) =>
                {
                    if (!char.IsControl(ev.KeyChar) && !char.IsDigit(ev.KeyChar))
                    {
                        ev.Handled = true;
                    }
                };

                // Dòng 5: Địa chỉ
                Label lblDiaChi = TaoNhanHopThoai("Địa chỉ:", 24, 310);
                TextBox txtDiaChi = new TextBox
                {
                    Location = new Point(24, 334),
                    Size = new Size(404, 62),
                    Multiline = true,
                    MaxLength = 255,
                    Font = new Font("Segoe UI", 10F),
                    Text = laThemMoi ? "" : nvSua.DiaChi
                };

                // Nút Lưu & Hủy
                Button btnLuu = new Button
                {
                    Text = laThemMoi ? "Thêm nhân viên" : "Lưu thay đổi",
                    Location = new Point(194, 412),
                    Size = new Size(140, 38),
                    BackColor = Color.FromArgb(234, 128, 37),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnLuu.FlatAppearance.BorderSize = 0;

                Button btnHuy = new Button
                {
                    Text = "Hủy",
                    Location = new Point(344, 412),
                    Size = new Size(84, 38),
                    BackColor = Color.FromArgb(238, 230, 222),
                    ForeColor = Color.FromArgb(74, 44, 29),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.75F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    DialogResult = DialogResult.Cancel
                };
                btnHuy.FlatAppearance.BorderSize = 0;

                btnLuu.Click += (s, ev) =>
                {
                    try
                    {
                        DTONhanVien duLieu = new DTONhanVien
                        {
                            MaNhanVien = txtMa.Text.Trim(),
                            HoTen = txtHoTen.Text.Trim(),
                            NgaySinh = dtpNgaySinh.Value.Date,
                            GioiTinh = cboGioiTinh.SelectedItem != null ? cboGioiTinh.SelectedItem.ToString() : "",
                            SoDienThoai = txtSDT.Text.Trim(),
                            DiaChi = txtDiaChi.Text.Trim(),
                            ViTriCongViec = cboViTri.SelectedItem != null ? cboViTri.SelectedItem.ToString() : ""
                        };

                        string loi = laThemMoi
                            ? bLLNhanVien.themNhanVien(duLieu)
                            : bLLNhanVien.suaNhanVien(duLieu);

                        if (loi != null)
                        {
                            MessageBox.Show(loi, "Dữ liệu chưa hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        MessageBox.Show(
                            laThemMoi ? "Thêm nhân viên mới thành công!" : "Cập nhật thông tin nhân viên thành công!",
                            "Thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu thông tin nhân viên:\n" + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[]
                {
                    lblTieuDeDlg,
                    lblMa, txtMa, lblViTri, cboViTri,
                    lblHoTen, txtHoTen,
                    lblNgaySinh, dtpNgaySinh, lblGioiTinh, cboGioiTinh,
                    lblSDT, txtSDT,
                    lblDiaChi, txtDiaChi,
                    btnLuu, btnHuy
                });

                dlg.AcceptButton = btnLuu;
                dlg.CancelButton = btnHuy;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    TaiDanhSachNhanVien();
                }
            }
        }
    }
}
