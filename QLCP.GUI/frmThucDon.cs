using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmThucDon : Form
    {
        private readonly Color MauTabThuong = Color.White;
        private readonly Color MauChuThuong = Color.FromArgb(74, 49, 33);
        private readonly Color MauTabChon = Color.FromArgb(232, 111, 51);

        private Form formDangMo = null;
        private Button tabDangChon = null;

        public frmThucDon()
        {
            InitializeComponent();
        }

        private void frmThucDon_Load(object sender, EventArgs e)
        {
            btnTabLoaiSanPham.PerformClick();
        }

        private void btnTabLoaiSanPham_Click(object sender, EventArgs e)
        {
            if (tabDangChon != btnTabLoaiSanPham) MoTab(new frmLoaiSanPham(), btnTabLoaiSanPham);
        }

        private void btnTabSanPham_Click(object sender, EventArgs e)
        {
            if (tabDangChon != btnTabSanPham) MoTab(new frmSanPham(), btnTabSanPham);
        }

        private void MoTab(Form formCon, Button tab)
        {
            ToMauTab(btnTabLoaiSanPham, tab == btnTabLoaiSanPham);
            ToMauTab(btnTabSanPham, tab == btnTabSanPham);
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

        private void ToMauTab(Button tab, bool dangChon)
        {
            tab.BackColor = dangChon ? MauTabChon : MauTabThuong;
            tab.ForeColor = dangChon ? Color.White : MauChuThuong;
            tab.FlatAppearance.MouseOverBackColor = dangChon ? MauTabChon : Color.FromArgb(252, 237, 224);
        }
    }
}