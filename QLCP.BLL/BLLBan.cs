using QLCP.DAL;
using QLCP.DTO;
using System.Collections.Generic;

namespace QLCP.BLL
{
    public class BLLBan
    {
        private readonly DALBan dalBan = new DALBan();

        public List<DTOBan> LayBanTrong()
        {
            return dalBan.LayBanTheoTrangThai("Trống");
        }
    }
}