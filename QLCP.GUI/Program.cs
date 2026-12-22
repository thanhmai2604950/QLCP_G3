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

            
            bool vaoThangMainLanDau = false;

            while (true)
            {
                if (!vaoThangMainLanDau)
                {
                    using (frmDangNhap fDangNhap = new frmDangNhap())
                    {
                        if (fDangNhap.ShowDialog() != DialogResult.OK)
                        {
                            break;
                        }
                    }
                }

                
                vaoThangMainLanDau = false;

                using (frmMain fMain = new frmMain())
                {
                    Application.Run(fMain);

                   
                    if (!fMain.DaDangXuat)
                    {
                        break;
                    }
                }
            }
        }
    }
}

