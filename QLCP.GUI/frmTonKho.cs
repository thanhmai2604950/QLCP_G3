using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmTonKho : Form
    {
        private Form formDangMo = null;
        private Button theDangChon = null;

        // Màu đồng bộ theo thanh thẻ ngang của frmQuanLyBaoCao
        private readonly Color MauNenTheDangChon = Color.FromArgb(232, 111, 51);
        private readonly Color MauNenTheThuong = Color.White;
        private readonly Color MauHoverTheThuong = Color.FromArgb(245, 240, 236);
        private readonly Color MauChuTheThuong = Color.FromArgb(64, 64, 64);

        private readonly Font FontTheThuong = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private readonly Font FontTheDam = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public frmTonKho()
        {
            InitializeComponent();
        }

        private void frmTonKho_Load(object sender, EventArgs e)
        {
            BoGocNut(btnTheNguyenVatLieu, 6);
            BoGocNut(btnTheNhapKho, 6);
            BoGocNut(btnTheXuatKho, 6);
            bool quanLy = PhanQuyen.LaVaiTro("Quản lý");
            btnTheNhapKho.Visible = !quanLy;
            btnTheXuatKho.Visible = !quanLy;
            // Mặc định mở thẻ đầu tiên: Nguyên vật liệu
            btnTheNguyenVatLieu.PerformClick();
        }

        private void frmTonKho_FormClosed(object sender, FormClosedEventArgs e)
        {
            DongFormConHienTai();
            FontTheThuong.Dispose();
            FontTheDam.Dispose();
        }

        private void DongFormConHienTai()
        {
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
                formDangMo = null;
            }
        }

        private void MoTheForm(Form formCon, Button nutThe)
        {
            DongFormConHienTai();
            DanhDauTheDangChon(nutThe);

            formDangMo = formCon;
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.MinimumSize = Size.Empty;
            formCon.Dock = DockStyle.Fill;

            pnlNoiDungTonKho.Controls.Clear();
            pnlNoiDungTonKho.Controls.Add(formCon);
            formCon.Show();
            if (formCon is frmNguyenVatLieu && PhanQuyen.LaVaiTro("Nhân Viên Kho"))
                PhanQuyen.AnNutThemSuaXoa(formCon);
        }

        private void DanhDauTheDangChon(Button nutMoi)
        {
            if (theDangChon != null)
            {
                theDangChon.BackColor = MauNenTheThuong;
                theDangChon.ForeColor = MauChuTheThuong;
                theDangChon.FlatAppearance.MouseOverBackColor = MauHoverTheThuong;
                theDangChon.Font = FontTheThuong;
            }

            theDangChon = nutMoi;

            if (theDangChon != null)
            {
                theDangChon.BackColor = MauNenTheDangChon;
                theDangChon.ForeColor = Color.White;
                theDangChon.FlatAppearance.MouseOverBackColor = MauNenTheDangChon;
                theDangChon.Font = FontTheDam;
            }
        }

        private void BoGocNut(Button btn, int banKinh)
        {
            int d = banKinh * 2;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(btn.Width - d, 0, d, d, 270, 90);
                path.AddArc(btn.Width - d, btn.Height - d, d, d, 0, 90);
                path.AddArc(0, btn.Height - d, d, d, 90, 90);
                path.CloseFigure();
                btn.Region = new Region(path);
            }
        }

        // ==================== SỰ KIỆN 3 THẺ NGANG ====================

        private void btnTheNguyenVatLieu_Click(object sender, EventArgs e)
        {
            MoTheForm(new frmNguyenVatLieu(), btnTheNguyenVatLieu);
        }

        private void btnTheNhapKho_Click(object sender, EventArgs e)
        {
            MoTheForm(new frmPhieuNhapKho(), btnTheNhapKho);
        }

        private void btnTheXuatKho_Click(object sender, EventArgs e)
        {
            MoTheForm(new frmPhieuXuatKho(), btnTheXuatKho);
        }
    }
}