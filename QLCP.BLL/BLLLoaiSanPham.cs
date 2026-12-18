using QLCP.DAL;
using QLCP.DTO;
using System.Collections.Generic;

namespace QLCP.BLL
{
    public class BLLLoaiSanPham
    {
        private readonly DALLoaiSanPham dALLoaiSanPham = new DALLoaiSanPham();

        public List<DTOLoaiSanPham> loadLoaiSanPham()
        {
            return dALLoaiSanPham.loadLoaiSanPham();
        }
    }
}