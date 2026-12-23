using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmThucDon : Form
    {
        private readonly Color MauTabChon = Color.White;
        private readonly Color MauTabChuaChon = Color.FromArgb(243, 228, 214); // #F3E4D6
        private readonly Color MauChuChinh = Color.FromArgb(43, 26, 18);      // #2B1A12
        private readonly Color MauVienTab = Color.FromArgb(224, 203, 184);    // #E0CBB8

        private Form formDangMo = null;
        private Button tabDangChon = null;

        public frmThucDon()
        {
            InitializeComponent();
        }
        private bool ChiTraCuu()
        {
            return PhanQuyen.LaVaiTro("Thu ngân") || PhanQuyen.LaVaiTro("Phục vụ");
        }

        private void frmThucDon_Load(object sender, EventArgs e)
        {
            btnTabLoaiSanPham.Visible = !ChiTraCuu();
            // Mặc định mở tab Sản phẩm giống ảnh mẫu
            btnTabSanPham.PerformClick();
        }

        private void btnTabSanPham_Click(object sender, EventArgs e)
        {
            if (tabDangChon != btnTabSanPham)
                MoTab(new frmSanPham(), btnTabSanPham);
        }

        private void btnTabLoaiSanPham_Click(object sender, EventArgs e)
        {
            if (tabDangChon != btnTabLoaiSanPham)
                MoTab(new frmLoaiSanPham(), btnTabLoaiSanPham);
        }

        private void MoTab(Form formCon, Button tab)
        {
            ToMauTab(btnTabSanPham, pnlTabSanPhamIndicator, tab == btnTabSanPham);
            ToMauTab(btnTabLoaiSanPham, pnlTabLoaiIndicator, tab == btnTabLoaiSanPham);
            tabDangChon = tab;

            // Tạo lại form mỗi lần chuyển tab để dữ liệu luôn mới
            pnlNoiDungTab.Controls.Clear();
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
            }

            formDangMo = formCon;
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.MinimumSize = Size.Empty;
            formCon.Dock = DockStyle.Fill;
            pnlNoiDungTab.Controls.Add(formCon);
            formCon.Show();
            if (ChiTraCuu()) PhanQuyen.AnNutThemSuaXoa(formCon);

            // Giống frmMain: gọi OnShown cho form con
            MethodInfo onShown = typeof(Form).GetMethod("OnShown", BindingFlags.Instance | BindingFlags.NonPublic);
            if (onShown != null)
            {
                formCon.BeginInvoke((Action)(() =>
                {
                    if (!formCon.IsDisposed && formCon.IsHandleCreated)
                    {
                        onShown.Invoke(formCon, new object[] { EventArgs.Empty });
                    }
                }));
            }
        }

        private void ToMauTab(Button tab, Panel indicator, bool dangChon)
        {
            tab.BackColor = dangChon ? MauTabChon : MauTabChuaChon;
            tab.ForeColor = MauChuChinh;
            tab.Font = new Font("Segoe UI", 9.75F, dangChon ? FontStyle.Bold : FontStyle.Regular);
            tab.FlatAppearance.BorderColor = MauVienTab;
            tab.FlatAppearance.MouseOverBackColor = dangChon ? MauTabChon : Color.FromArgb(253, 235, 221);
            tab.FlatAppearance.MouseDownBackColor = MauTabChon;

            // Hiện thanh viền cam 3px phía trên cho tab đang chọn
            indicator.Visible = dangChon;
            if (dangChon)
            {
                indicator.BringToFront();
            }
        }
    }
}