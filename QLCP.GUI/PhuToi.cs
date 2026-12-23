using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLCP.GUI
{
    internal class PhuToi : Form
    {
        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000; // không giành focus
                return cp;
            }
        }

        public static void Gan(Form manHinh, string loiNhan)
        {
            Form chu = manHinh.TopLevelControl as Form;
            if (chu == null) return;

            PhuToi phu = new PhuToi
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                ShowInTaskbar = false,
                BackColor = Color.Black,
                Opacity = 0.6
            };
            phu.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Text = loiNhan,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });

            EventHandler capNhat = (s, e) =>
            {
                if (!manHinh.IsDisposed && chu.WindowState != FormWindowState.Minimized)
                    phu.Bounds = manHinh.RectangleToScreen(manHinh.ClientRectangle);
            };
            chu.Move += capNhat;
            chu.Resize += capNhat;
            manHinh.SizeChanged += capNhat;
            manHinh.Disposed += (s, e) =>
            {
                chu.Move -= capNhat;
                chu.Resize -= capNhat;
                phu.Dispose();
            };

            manHinh.BeginInvoke((Action)(() =>
            {
                capNhat(null, EventArgs.Empty);
                phu.Show(chu);
                capNhat(null, EventArgs.Empty);
            }));
        }
    }
}