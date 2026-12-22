using System;
using System.Windows.Forms;

namespace QLCP.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // =====================================================================
            // CÔNG TẮC KHỞI ĐỘNG LẦN ĐẦU:
            // - true : Mới bấm F5 sẽ vào thẳng frmMain cho tiện test,
            //          nhưng khi bấm "Đăng xuất -> Yes" VẪN quay ra frmDangNhap.
            // - false: Chạy chuẩn từ màn hình Đăng nhập ngay từ lúc mở app.
            // =====================================================================
            bool vaoThangMainLanDau = false;

            while (true)
            {
                if (!vaoThangMainLanDau)
                {
                    using (frmDangNhap fDangNhap = new frmDangNhap())
                    {
                        if (fDangNhap.ShowDialog() != DialogResult.OK)
                        {
                            // Bấm dấu X ở màn hình Đăng nhập -> thoát hẳn chương trình
                            break;
                        }
                    }
                }

                // Tắt cờ bỏ qua để từ lần sau (khi bấm Đăng xuất) LUÔN mở lại frmDangNhap
                vaoThangMainLanDau = false;

                using (frmMain fMain = new frmMain())
                {
                    Application.Run(fMain);

                    // Nếu bấm dấu X trên frmMain (không phải bấm Đăng xuất) -> thoát hẳn chương trình
                    if (!fMain.DaDangXuat)
                    {
                        break;
                    }
                }
            }
        }
    }
}

