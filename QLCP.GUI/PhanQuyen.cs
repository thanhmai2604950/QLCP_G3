using System.Windows.Forms;
using QLCP.BLL;
using QLCP.DTO;

namespace QLCP.GUI
{
    internal static class PhanQuyen
    {
        public static bool LaVaiTro(string vaiTro)
        {
            return PhienDangNhap.TaiKhoanHienTai?.VaiTro?.Trim() == vaiTro;
        }

        // Ẩn các nút Thêm / Sửa / Xóa (tìm theo chữ trên nút)
        public static void AnNutThemSuaXoa(Control cha)
        {
            foreach (Control c in cha.Controls)
            {
                if (c is Button)
                {
                    string chu = c.Text;
                    if (chu.Contains("Thêm") || chu.Contains("Sửa") ||
                        chu.Contains("Xóa") || chu.Contains("Xoá") || chu.Contains("Ngừng"))
                        c.Visible = false;
                }
                AnNutThemSuaXoa(c);
            }
        }
    }
}