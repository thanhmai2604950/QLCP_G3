using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QLCP.GUI
{
    // Bộ lọc nâng cao dùng chung: mỗi màn hình tạo một đối tượng BoLoc
    public class BoLoc
    {
        private class Cot
        {
            public string Ten, ThuocTinh;
            public Type Kieu;
            public override string ToString() { return Ten; }
        }

        private class DieuKien
        {
            public bool Va;
            public string ThuocTinh, ToanTu, MoTa;
            public object GiaTri, Den;
        }

        private static readonly Color Cam = Color.FromArgb(232, 105, 47);
        private List<DieuKien> ds = new List<DieuKien>();

        // Lọc danh sách theo các điều kiện đang có (xét lần lượt từ trên xuống)
        public List<T> Ap<T>(IEnumerable<T> nguon)
        {
            if (ds.Count == 0) return nguon.ToList();

            PropertyDescriptorCollection props = TypeDescriptor.GetProperties(typeof(T));
            return nguon.Where(item =>
            {
                bool kq = true;
                for (int i = 0; i < ds.Count; i++)
                {
                    PropertyDescriptor p = props[ds[i].ThuocTinh];
                    bool khop = p != null && Khop(p.GetValue(item), ds[i]);
                    kq = i == 0 ? khop : ds[i].Va ? kq && khop : kq || khop;
                }
                return kq;
            }).ToList();
        }

        // Mở cửa sổ lọc. Trả về true nếu người dùng bấm Tìm kiếm hoặc Xóa bộ lọc
        public bool Mo<T>(IWin32Window cha, DataGridView dgv)
        {
            PropertyDescriptorCollection props = TypeDescriptor.GetProperties(typeof(T));
            Cot[] cacCot = dgv.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible && props[c.DataPropertyName] != null)
                .Select(c => new Cot
                {
                    Ten = c.HeaderText,
                    ThuocTinh = c.DataPropertyName,
                    Kieu = Nullable.GetUnderlyingType(props[c.DataPropertyName].PropertyType)
                           ?? props[c.DataPropertyName].PropertyType
                })
                .Where(c => c.Kieu != typeof(bool))
                .ToArray();
            if (cacCot.Length == 0) return false;

            var tam = new List<DieuKien>(ds);

            using (var f = new Form
            {
                Text = "Tìm kiếm nâng cao",
                Font = new Font("Segoe UI", 9.75F),
                BackColor = Color.FromArgb(255, 247, 240),
                ClientSize = new Size(520, 300),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            })
            {
                var cboCot = new ComboBox { Location = new Point(12, 34), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
                var cboToanTu = new ComboBox { Location = new Point(164, 34), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
                var txtGiaTri = new TextBox { Location = new Point(306, 34), Width = 100 };
                var txtDen = new TextBox { Location = new Point(414, 34), Width = 94 };
                var lblDen = new Label { Text = "Đến", Location = new Point(411, 12), AutoSize = true };
                var radVa = new RadioButton { Text = "VÀ", Location = new Point(14, 76), AutoSize = true, Checked = true };
                var radHoac = new RadioButton { Text = "HOẶC", Location = new Point(84, 76), AutoSize = true };
                var lst = new ListBox { Location = new Point(12, 114), Size = new Size(496, 130), HorizontalScrollbar = true };
                var btnThem = TaoNut("Thêm", 408, 72, 100, false);
                var btnBo = TaoNut("Bỏ dòng chọn", 12, 256, 130, false);
                var btnXoa = TaoNut("Xóa bộ lọc", 290, 256, 100, false);
                var btnTim = TaoNut("Tìm kiếm", 408, 256, 100, true);

                f.Controls.AddRange(new Control[] {
                    new Label { Text = "Cột", Location = new Point(9, 12), AutoSize = true },
                    new Label { Text = "Toán tử", Location = new Point(161, 12), AutoSize = true },
                    new Label { Text = "Giá trị", Location = new Point(303, 12), AutoSize = true },
                    lblDen, cboCot, cboToanTu, txtGiaTri, txtDen, radVa, radHoac,
                    btnThem, lst, btnBo, btnXoa, btnTim });

                Action hien = () =>
                {
                    lst.Items.Clear();
                    for (int i = 0; i < tam.Count; i++)
                        lst.Items.Add((i == 0 ? "" : tam[i].Va ? "VÀ  " : "HOẶC  ") + "(" + tam[i].MoTa + ")");
                };

                cboToanTu.SelectedIndexChanged += (s, e) =>
                    txtDen.Visible = lblDen.Visible = cboToanTu.Text == "trong khoảng";

                cboCot.SelectedIndexChanged += (s, e) =>
                {
                    var cot = (Cot)cboCot.SelectedItem;
                    cboToanTu.Items.Clear();
                    cboToanTu.Items.AddRange(cot.Kieu == typeof(string)
                        ? new object[] { "chứa", "bắt đầu bằng", "=", "khác" }
                        : new object[] { "=", ">", "<", ">=", "<=", "trong khoảng" });
                    cboToanTu.SelectedIndex = 0;
                };
                cboCot.Items.AddRange(cacCot);
                cboCot.SelectedIndex = 0;

                Func<bool> them = () =>
                {
                    var cot = (Cot)cboCot.SelectedItem;
                    var dk = new DieuKien { Va = radVa.Checked, ThuocTinh = cot.ThuocTinh, ToanTu = cboToanTu.Text };
                    bool khoang = dk.ToanTu == "trong khoảng";

                    if (!Doc(txtGiaTri.Text, cot.Kieu, out dk.GiaTri) ||
                        (khoang && !Doc(txtDen.Text, cot.Kieu, out dk.Den)))
                    {
                        MessageBox.Show("Giá trị không hợp lệ.\nSố: 30000 hoặc 30k. Ngày: 23/12/2026.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    dk.MoTa = khoang
                        ? cot.Ten + " từ " + txtGiaTri.Text.Trim() + " đến " + txtDen.Text.Trim()
                        : cot.Ten + " " + dk.ToanTu + " " + txtGiaTri.Text.Trim();
                    tam.Add(dk);
                    txtGiaTri.Clear();
                    txtDen.Clear();
                    hien();
                    return true;
                };

                btnThem.Click += (s, e) => them();
                btnBo.Click += (s, e) =>
                {
                    if (lst.SelectedIndex < 0) return;
                    tam.RemoveAt(lst.SelectedIndex);
                    hien();
                };
                btnXoa.Click += (s, e) => { tam.Clear(); f.DialogResult = DialogResult.OK; };
                btnTim.Click += (s, e) =>
                {
                    // Đã nhập mà quên bấm Thêm thì tự thêm
                    if (txtGiaTri.Text.Trim() != "" && !them()) return;
                    f.DialogResult = DialogResult.OK;
                };
                f.AcceptButton = btnTim;

                hien();
                if (f.ShowDialog(cha) != DialogResult.OK) return false;
            }

            ds = tam;
            return true;
        }

        private static bool Doc(string chu, Type kieu, out object giaTri)
        {
            chu = chu.Trim();
            giaTri = chu;
            if (chu == "") return false;
            if (kieu == typeof(string)) return true;

            if (kieu == typeof(DateTime))
            {
                DateTime ngay;
                bool okNgay = DateTime.TryParseExact(chu, "d/M/yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out ngay);
                giaTri = ngay;
                return okNgay;
            }

            string so = chu.ToLower().Replace(".", "").Replace(",", "");
            decimal heSo = 1, gt;
            if (so.EndsWith("k"))
            {
                heSo = 1000;
                so = so.Substring(0, so.Length - 1);
            }
            bool ok = decimal.TryParse(so, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out gt);
            giaTri = gt * heSo;
            return ok;
        }

        private static bool Khop(object v, DieuKien dk)
        {
            if (v == null) return false;

            if (dk.GiaTri is string)
            {
                string chuoi = v.ToString(), tim = (string)dk.GiaTri;
                CompareInfo ci = CultureInfo.InvariantCulture.CompareInfo;
                var tc = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
                if (dk.ToanTu == "chứa") return ci.IndexOf(chuoi, tim, tc) >= 0;
                if (dk.ToanTu == "bắt đầu bằng") return ci.IsPrefix(chuoi, tim, tc);
                return (ci.Compare(chuoi, tim, tc) == 0) == (dk.ToanTu == "=");
            }

            // Ngày chỉ so phần ngày, không tính giờ
            IComparable a = v is DateTime
                ? (IComparable)((DateTime)v).Date
                : Convert.ToDecimal(v);

            int s = a.CompareTo(dk.GiaTri);
            if (dk.ToanTu == "=") return s == 0;
            if (dk.ToanTu == ">") return s > 0;
            if (dk.ToanTu == "<") return s < 0;
            if (dk.ToanTu == ">=") return s >= 0;
            if (dk.ToanTu == "<=") return s <= 0;
            return s >= 0 && a.CompareTo(dk.Den) <= 0;
        }

        private static Button TaoNut(string chu, int x, int y, int rong, bool nutChinh)
        {
            var b = new Button
            {
                Text = chu,
                Location = new Point(x, y),
                Size = new Size(rong, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = nutChinh ? Cam : Color.White,
                ForeColor = nutChinh ? Color.White : Cam
            };
            b.FlatAppearance.BorderColor = Cam;
            return b;
        }
    }
}