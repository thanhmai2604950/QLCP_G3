using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using QLCP.GUI.EF_QLCP;

namespace QLCP.GUI
{
    // Form Danh mục bàn - dùng Entity Framework trực tiếp trong GUI
    // (phần chính của đồ án vẫn là ADO.NET 3 lớp; form này là phần minh họa EF)
    public partial class frmBan : Form
    {
        private const string TT_TRONG = "Trống";
        private const string TT_DANG_PV = "Đang phục vụ";

        private static readonly Color MauCam = Color.FromArgb(232, 98, 44);
        private static readonly Color MauNenCam = Color.FromArgb(253, 233, 220);
        private static readonly Color MauXanh = Color.FromArgb(46, 125, 50);
        private static readonly Color MauChon = Color.FromArgb(62, 39, 35);

        private string maBanChon = null;   // bàn đang được chọn
        private string vaiTro;             // vai trò của người đăng nhập
        private string chuKyBan = "";      // lưu dữ liệu lần tải trước để tránh vẽ lại

        public frmBan() : this("Quản lý") { }

        // Truyền vai trò từ form đăng nhập: TaiKhoan.VaiTro
        public frmBan(string vaiTro)
        {
            InitializeComponent();
            this.vaiTro = vaiTro;
            this.DoubleBuffered = true;
            BatDoubleBuffer(flpBan);
        }

        private static void BatDoubleBuffer(Control c)
        {
            PropertyInfo prop = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (prop != null)
                prop.SetValue(c, true, null);
        }

        private void frmBan_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            TaiDanhSachBan();
            tmrLamMoi.Start();
        }

        private void frmBan_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrLamMoi.Stop();
        }

        // Đồng bộ trạng thái bàn giữa các máy trong mạng nội bộ
        private void tmrLamMoi_Tick(object sender, EventArgs e)
        {
            TaiDanhSachBan();
        }

        // Quản lý (và Admin) được thêm/sửa/xóa bàn.
        // Thu ngân, phục vụ chỉ được cập nhật trạng thái (UC 4.4).
        private void ApDungPhanQuyen()
        {
            bool quanLy = vaiTro == "Quản lý" || vaiTro == "Admin";
            btnThem.Visible = quanLy;
            btnSua.Visible = quanLy;
            btnXoa.Visible = quanLy;
            btnCapNhatTrangThai.Visible = !PhanQuyen.LaVaiTro("Quản lý");
        }

        // ========== Vẽ sơ đồ bàn ==========

        private void TaiDanhSachBan()
        {
            List<Ban> ds;
            try
            {
                using (QLCPEntities db = new QLCPEntities())
                {
                    ds = db.Bans.OrderBy(x => x.MaBan).ToList();
                }
            }
            catch (Exception ex)
            {
                // Mất kết nối: giữ nguyên sơ đồ cũ, dừng timer để không báo lỗi liên tục
                tmrLamMoi.Stop();
                CanhBao("Không tải được danh sách bàn: " + ex.Message);
                return;
            }

            // Bàn đang chọn đã bị xóa từ máy khác thì bỏ chọn
            if (maBanChon != null && !ds.Any(x => x.MaBan == maBanChon))
                maBanChon = null;

            // Dữ liệu không đổi -> không vẽ lại để tránh nhấp nháy mỗi 5 giây
            string chuKyMoi = string.Join(";", ds.Select(x => x.MaBan + "|" + x.TenBan + "|" + x.TrangThai));
            if (chuKyMoi == chuKyBan && flpBan.Controls.Count == ds.Count)
                return;
            chuKyBan = chuKyMoi;

            // Danh sách mã bàn giữ nguyên -> chỉ cập nhật thẻ thay đổi tại chỗ
            bool cungDanhSach = flpBan.Controls.Count == ds.Count;
            if (cungDanhSach)
            {
                for (int i = 0; i < ds.Count; i++)
                {
                    if ((string)flpBan.Controls[i].Tag != ds[i].MaBan)
                    {
                        cungDanhSach = false;
                        break;
                    }
                }
            }

            if (cungDanhSach)
            {
                for (int i = 0; i < ds.Count; i++)
                    CapNhatTheBan((Panel)flpBan.Controls[i], ds[i]);
                return;
            }

            // Chỉ tạo lại khi thêm hoặc xóa bàn
            flpBan.SuspendLayout();
            while (flpBan.Controls.Count > 0)
            {
                Control c = flpBan.Controls[0];
                flpBan.Controls.RemoveAt(0);
                c.Dispose();
            }
            foreach (Ban b in ds)
                flpBan.Controls.Add(TaoTheBan(b));
            flpBan.ResumeLayout();
        }

        private void CapNhatTheBan(Panel p, Ban b)
        {
            bool dangPV = b.TrangThai == TT_DANG_PV;
            Color mauNen = dangPV ? MauNenCam : Color.White;
            Color mauChu = dangPV ? MauCam : MauXanh;
            bool coThayDoi = false;

            if (p.BackColor.ToArgb() != mauNen.ToArgb())
            {
                p.BackColor = mauNen;
                coThayDoi = true;
            }

            Label lblTen = p.Controls["lblTen"] as Label;
            if (lblTen != null && (lblTen.Text != b.TenBan || lblTen.BackColor.ToArgb() != mauNen.ToArgb()))
            {
                lblTen.Text = b.TenBan;
                lblTen.BackColor = mauNen;
                coThayDoi = true;
            }

            Label lblTT = p.Controls["lblTT"] as Label;
            if (lblTT != null && (lblTT.Text != b.TrangThai || lblTT.ForeColor.ToArgb() != mauChu.ToArgb() || lblTT.BackColor.ToArgb() != mauNen.ToArgb()))
            {
                lblTT.Text = b.TrangThai;
                lblTT.ForeColor = mauChu;
                lblTT.BackColor = mauNen;
                coThayDoi = true;
            }

            if (coThayDoi)
                p.Invalidate();
        }

        private Panel TaoTheBan(Ban b)
        {
            bool dangPV = b.TrangThai == TT_DANG_PV;
            Color mauNen = dangPV ? MauNenCam : Color.White;
            Color mauChu = dangPV ? MauCam : MauXanh;

            Panel p = new Panel();
            p.Size = new Size(150, 112);
            p.Margin = new Padding(0, 0, 15, 15);
            p.BackColor = mauNen;
            p.Cursor = Cursors.Hand;
            p.Tag = b.MaBan;
            BatDoubleBuffer(p);

            Label lblTen = new Label();
            lblTen.Name = "lblTen";
            lblTen.Text = b.TenBan;
            lblTen.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTen.ForeColor = Color.FromArgb(62, 39, 35);
            lblTen.BackColor = mauNen;
            lblTen.TextAlign = ContentAlignment.MiddleCenter;
            lblTen.SetBounds(4, 30, 142, 26); // chừa 4px mỗi bên để không đè lên viền
            lblTen.Tag = b.MaBan;

            Label lblTT = new Label();
            lblTT.Name = "lblTT";
            lblTT.Text = b.TrangThai;
            lblTT.Font = new Font("Segoe UI", 10F);
            lblTT.ForeColor = mauChu;
            lblTT.BackColor = mauNen;
            lblTT.TextAlign = ContentAlignment.MiddleCenter;
            lblTT.SetBounds(4, 60, 142, 24);  // chừa 4px mỗi bên để không đè lên viền
            lblTT.Tag = b.MaBan;

            p.Controls.Add(lblTen);
            p.Controls.Add(lblTT);

            // Click vào panel hay nhãn đều chọn bàn
            p.Click += TheBan_Click;
            lblTen.Click += TheBan_Click;
            lblTT.Click += TheBan_Click;

            // Viền: xanh (Trống) / cam (Đang phục vụ); bàn được chọn viền đậm màu nâu
            p.Paint += (s, e) =>
            {
                bool chon = (string)p.Tag == maBanChon;
                bool theDangPV = p.BackColor.ToArgb() == MauNenCam.ToArgb();
                Color mauVien = chon ? MauChon : (theDangPV ? MauCam : MauXanh);
                int dayVien = chon ? 3 : 1;
                using (Pen pen = new Pen(mauVien, dayVien))
                {
                    e.Graphics.DrawRectangle(pen, dayVien / 2, dayVien / 2,
                        p.Width - dayVien, p.Height - dayVien);
                }
            };
            return p;
        }

        private void TheBan_Click(object sender, EventArgs e)
        {
            string maMoi = (string)((Control)sender).Tag;
            if (maMoi == maBanChon) return;

            string maCu = maBanChon;
            maBanChon = maMoi;

            foreach (Control c in flpBan.Controls)
            {
                string tag = (string)c.Tag;
                if (tag == maCu || tag == maMoi)
                    c.Invalidate();
            }
        }

        // ========== Cập nhật trạng thái bàn (UC 4.4) ==========

        private void btnCapNhatTrangThai_Click(object sender, EventArgs e)
        {
            if (maBanChon == null)
            {
                CanhBao("Vui lòng chọn bàn cần cập nhật trạng thái.");
                return;
            }

            string tenBan, trangThaiMoi;
            using (QLCPEntities db = new QLCPEntities())
            {
                Ban b = db.Bans.FirstOrDefault(x => x.MaBan == maBanChon);
                if (b == null)
                {
                    CanhBao("Bàn này không còn trong danh mục.");
                    TaiDanhSachBan();
                    return;
                }

                // Hai trạng thái chuyển qua lại: Trống <-> Đang phục vụ
                trangThaiMoi = b.TrangThai == TT_TRONG ? TT_DANG_PV : TT_TRONG;
                tenBan = b.TenBan;

                // Không trả bàn về Trống khi còn đơn chưa thanh toán
                if (trangThaiMoi == TT_TRONG &&
                    db.DonHangs.Any(x => x.MaBan == b.MaBan && x.TrangThai == "Chưa thanh toán"))
                {
                    CanhBao(tenBan + " còn đơn chưa thanh toán. " +
                        "Hãy thanh toán hoặc hủy đơn trước khi chuyển bàn về Trống.");
                    return;
                }

                DialogResult kq = MessageBox.Show(
                    "Chuyển " + tenBan + " từ \"" + b.TrangThai + "\" sang \"" + trangThaiMoi + "\"?",
                    "Cập nhật trạng thái bàn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq != DialogResult.Yes) return;

                b.TrangThai = trangThaiMoi;
                if (!Luu(db)) return;
            }

            TaiDanhSachBan();
            ThongBao(tenBan + " đã chuyển sang \"" + trangThaiMoi + "\".");
        }

        // ========== Thêm / sửa / xóa bàn (UC 4.1, chỉ Quản lý) ==========

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ten = HopThoaiNhap("Thêm bàn", "Tên bàn:", "");
            if (ten == null) return;
            ten = ten.Trim();
            if (ten == "")
            {
                CanhBao("Tên bàn không được để trống.");
                return;
            }
            if (ten.Length > 50)
            {
                CanhBao("Tên bàn tối đa 50 ký tự.");
                return;
            }

            using (QLCPEntities db = new QLCPEntities())
            {
                if (db.Bans.Any(x => x.TenBan == ten))
                {
                    CanhBao("Tên bàn đã tồn tại.");
                    return;
                }

                string[] dsMa = db.Bans.Select(x => x.MaBan).ToArray();
                Ban b = new Ban();
                b.MaBan = TaoMa(dsMa, "B", 2);   // B21, B22...
                b.TenBan = ten;
                b.TrangThai = TT_TRONG;          // bàn mới mặc định Trống
                db.Bans.Add(b);
                if (!Luu(db)) return;
                maBanChon = b.MaBan;
            }

            TaiDanhSachBan();
            ThongBao("Đã thêm bàn.");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maBanChon == null)
            {
                CanhBao("Vui lòng chọn bàn cần sửa.");
                return;
            }

            using (QLCPEntities db = new QLCPEntities())
            {
                Ban b = db.Bans.FirstOrDefault(x => x.MaBan == maBanChon);
                if (b == null)
                {
                    CanhBao("Bàn này không còn trong danh mục.");
                    TaiDanhSachBan();
                    return;
                }

                // Chỉ sửa tên; mã bàn không đổi sau khi tạo
                string ten = HopThoaiNhap("Sửa thông tin bàn", "Tên bàn (mã " + b.MaBan + "):", b.TenBan);
                if (ten == null) return;
                ten = ten.Trim();
                if (ten == "")
                {
                    CanhBao("Tên bàn không được để trống.");
                    return;
                }
                if (ten.Length > 50)
                {
                    CanhBao("Tên bàn tối đa 50 ký tự.");
                    return;
                }
                if (db.Bans.Any(x => x.TenBan == ten && x.MaBan != b.MaBan))
                {
                    CanhBao("Tên bàn đã tồn tại.");
                    return;
                }

                b.TenBan = ten;
                if (!Luu(db)) return;
            }

            TaiDanhSachBan();
            ThongBao("Đã cập nhật thông tin bàn.");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maBanChon == null)
            {
                CanhBao("Vui lòng chọn bàn cần xóa.");
                return;
            }

            using (QLCPEntities db = new QLCPEntities())
            {
                Ban b = db.Bans.FirstOrDefault(x => x.MaBan == maBanChon);
                if (b == null)
                {
                    CanhBao("Bàn này không còn trong danh mục.");
                    TaiDanhSachBan();
                    return;
                }
                if (b.TrangThai == TT_DANG_PV)
                {
                    CanhBao("Không thể xóa " + b.TenBan + " vì đang phục vụ.");
                    return;
                }
                // FK_DonHang_Ban (NO ACTION): bàn đã có đơn thì DB cũng từ chối xóa,
                // kiểm tra trước để báo lỗi dễ hiểu
                if (db.DonHangs.Any(x => x.MaBan == b.MaBan))
                {
                    CanhBao(b.TenBan + " đã phát sinh đơn hàng nên không thể xóa.");
                    return;
                }

                DialogResult kq = MessageBox.Show("Bạn có chắc muốn xóa " + b.TenBan + "?",
                    "Xóa bàn", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (kq != DialogResult.Yes) return;

                db.Bans.Remove(b);
                if (!Luu(db)) return;
            }

            maBanChon = null;
            TaiDanhSachBan();
            ThongBao("Đã xóa bàn.");
        }

        // Hộp thoại nhập một dòng văn bản; trả về null nếu bấm Hủy
        private static string HopThoaiNhap(string tieuDe, string nhan, string macDinh)
        {
            using (Form f = new Form())
            using (Label lbl = new Label())
            using (TextBox txt = new TextBox())
            using (Button btnOk = new Button())
            using (Button btnHuy = new Button())
            {
                f.Text = tieuDe;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.StartPosition = FormStartPosition.CenterParent;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ClientSize = new Size(340, 120);
                f.Font = new Font("Segoe UI", 9F);

                lbl.Text = nhan;
                lbl.AutoSize = true;
                lbl.Location = new Point(15, 15);

                txt.Text = macDinh;
                txt.MaxLength = 50;
                txt.SetBounds(15, 40, 310, 25);

                btnOk.Text = "Lưu";
                btnOk.DialogResult = DialogResult.OK;
                btnOk.SetBounds(165, 80, 75, 28);

                btnHuy.Text = "Hủy";
                btnHuy.DialogResult = DialogResult.Cancel;
                btnHuy.SetBounds(250, 80, 75, 28);

                f.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnHuy });
                f.AcceptButton = btnOk;
                f.CancelButton = btnHuy;

                return f.ShowDialog() == DialogResult.OK ? txt.Text : null;
            }
        }

        // ========== Các hàm hỗ trợ nội bộ (thay cho class TienIch) ==========

        private static void ThongBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void CanhBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static bool Luu(QLCPEntities db)
        {
            try
            {
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                CanhBao("Không lưu được dữ liệu: " + ex.Message);
                return false;
            }
        }

        private static string TaoMa(IEnumerable<string> ds, string tienTo, int soChuSo)
        {
            int max = 0;
            if (ds != null)
            {
                foreach (string ma in ds)
                {
                    if (string.IsNullOrWhiteSpace(ma) || !ma.StartsWith(tienTo))
                        continue;

                    string phanSo = ma.Substring(tienTo.Length);
                    if (int.TryParse(phanSo, out int so) && so > max)
                        max = so;
                }
            }
            return tienTo + (max + 1).ToString().PadLeft(soChuSo, '0');
        }
    }
}