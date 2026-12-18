using QLCP.DAL;
using QLCP.DTO;
using System.Collections.Generic;

namespace QLCP.BLL
{
    public class BLLSanPham
    {
        private readonly DALSanPham dALSanPham = new DALSanPham();

        public List<DTOSanPham> loadSanPham()
        {
            return dALSanPham.loadSanPham();
        }

        public List<DTOSanPham> timSanPham(string tuKhoa)
        {
            return dALSanPham.timSanPham(tuKhoa);
        }

        public List<DTOSanPham> locSanPham(string maLoai)
        {
            return dALSanPham.locSanPham(maLoai);
        }

        public List<DTOSanPham> timVaLocSanPham(string tuKhoa, string maLoai, bool chiDangKinhDoanh = true)
        {
            return dALSanPham.timVaLocSanPham(tuKhoa, maLoai, chiDangKinhDoanh);
        }

        public bool themSanPham(DTOSanPham sp)
        {
            return dALSanPham.themSanPham(sp);
        }

        public bool suaSanPham(DTOSanPham sp)
        {
            return dALSanPham.suaSanPham(sp);
        }

        public bool xoaSanPham(string maSanPham)
        {
            return dALSanPham.xoaSanPham(maSanPham);
        }
    }
}