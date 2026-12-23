using QLCP.BLL;
using QLCP.DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QLCP.GUI
{
    public partial class frmTaoDonMoi : Form
    {
        private readonly BLLBan bllBan = new BLLBan();

        public string HinhThucDaChon { get; private set; } = "Tại chỗ";
        public string MaBanDaChon { get; private set; }

        public frmTaoDonMoi()
        {
            InitializeComponent();
        }

        private void frmTaoDonMoi_Load(object sender, EventArgs e)
        {
            try
            {
                List<DTOBan> dsBanTrong = bllBan.LayBanTrong();

                // Hiện trạng thái kế bên tên bàn (phải gắn trước khi gán DataSource)
                cboBan.FormattingEnabled = true;
                cboBan.Format += (s, ev) =>
                {
                    DTOBan ban = ev.ListItem as DTOBan;
                    if (ban != null) ev.Value = ban.TenBan + " (Trống)";
                };

                cboBan.DisplayMember = "TenBan";
                cboBan.ValueMember = "MaBan";
                cboBan.DataSource = dsBanTrong;

                if (dsBanTrong.Count == 0)
                {
                    rdoMangDi.Checked = true;
                    rdoTaiCho.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách bàn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CapNhatGiaoDienBan();
        }
        private void rdoHinhThuc_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatGiaoDienBan();
        }

        private void CapNhatGiaoDienBan()
        {
            bool taiCho = rdoTaiCho.Checked;
            lblChonBan.Enabled = taiCho;
            cboBan.Enabled = taiCho;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (rdoTaiCho.Checked)
            {
                if (cboBan.SelectedValue == null)
                {
                    MessageBox.Show("Hiện không có bàn trống hoặc bạn chưa chọn bàn!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                HinhThucDaChon = "Tại chỗ";
                MaBanDaChon = cboBan.SelectedValue.ToString();
            }
            else
            {
                HinhThucDaChon = "Mang đi";
                MaBanDaChon = null;
            }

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