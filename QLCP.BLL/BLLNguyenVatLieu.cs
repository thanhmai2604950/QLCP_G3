using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLCP.DAL;
using QLCP.DTO;
using System.Collections.Generic;

namespace QLCP.BLL
{
    public class BLLNguyenVatLieu
    {
        // Khởi tạo đối tượng DAL để gọi các hàm thao tác CSDL
        DALNguyenVatLieu dALNguyenVatLieu = new DALNguyenVatLieu();

        // 1. Lấy toàn bộ danh sách nguyên vật liệu
        public List<DTONguyenVatLieu> loadNguyenVatLieu()
        {
            return dALNguyenVatLieu.loadNguyenVatLieu();
        }

        // 2. Tìm kiếm nguyên vật liệu theo từ khóa
        public List<DTONguyenVatLieu> timNguyenVatLieu(string tuKhoa)
        {
            return dALNguyenVatLieu.timNguyenVatLieu(tuKhoa);
        }

        // 3. Thêm nguyên vật liệu mới
        public bool themNguyenVatLieu(DTONguyenVatLieu nvl)
        {
            return dALNguyenVatLieu.themNguyenVatLieu(nvl);
        }

        // 4. Sửa thông tin nguyên vật liệu
        public bool suaNguyenVatLieu(DTONguyenVatLieu nvl)
        {
            return dALNguyenVatLieu.suaNguyenVatLieu(nvl);
        }

        // 5. Xóa nguyên vật liệu theo mã
        public bool xoaNguyenVatLieu(string maNVL)
        {
            return dALNguyenVatLieu.xoaNguyenVatLieu(maNVL);
        }
    }
}
