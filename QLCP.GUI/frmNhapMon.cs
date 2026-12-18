using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmNhapMon : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam,
            [MarshalAs(UnmanagedType.LPWStr)] string lParam);

        public int SoLuong { get; private set; }
        public string YeuCau { get; private set; } = "";

        public frmNhapMon(string tieuDe, string tenMonHienThi, int soLuongMacDinh = 1, string yeuCauMacDinh = "")
        {
            InitializeComponent();
            lblTitle.Text = tieuDe;
            Text = tieuDe;
            lblTenMon.Text = tenMonHienThi;
            nudSoLuong.Value = soLuongMacDinh < 1 ? 1 : soLuongMacDinh;
            txtYeuCau.Text = yeuCauMacDinh ?? "";
        }

        private void frmNhapMon_Load(object sender, EventArgs e)
        {
            SendMessage(txtYeuCau.Handle, EM_SETCUEBANNER, 0, "VD: ít đá, ít đường, nóng...");
            nudSoLuong.Select(0, nudSoLuong.Text.Length);
            nudSoLuong.Focus();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            SoLuong = (int)nudSoLuong.Value;
            if (SoLuong < 1)
            {
                MessageBox.Show("Số lượng không hợp lệ, vui lòng nhập lại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            YeuCau = txtYeuCau.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}