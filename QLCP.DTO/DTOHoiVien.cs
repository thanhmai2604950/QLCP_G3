using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCP.DTO
{
    public class DTOHoiVien
    {
        public string MaHoiVien { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; } = "";
        public string ThongTinLienHe { get; set; }
        public int DiemTichLuy { get; set; }
        public bool DaXoa { get; set; }
    }
}
