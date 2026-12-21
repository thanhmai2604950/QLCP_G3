using System.Collections.Generic;
using QLCP.DAL;
using QLCP.DTO;

namespace QLCP.BLL
{
    public class BLLGiaoMon
    {
        public const string ChoGiao = "Đã pha chế";
        public const string DaGiao = "Đã giao";

        private readonly DALGiaoMon dal = new DALGiaoMon();

        // boLoc là nội dung đang chọn trong cboHienThi
        public List<DTOMonGiao> LayDanhSach(string boLoc)
        {
            string trangThai = boLoc == "Chờ giao" ? ChoGiao
                             : boLoc == "Đã giao" ? DaGiao
                             : null;
            return dal.LayDanhSach(trangThai);
        }

        public bool XacNhanDaGiao(string maChiTiet)
        {
            return dal.XacNhanDaGiao(maChiTiet);
        }
    }
}