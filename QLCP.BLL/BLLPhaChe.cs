using System.Collections.Generic;
using QLCP.DAL;
using QLCP.DTO;

namespace QLCP.BLL
{
    public class BLLPhaChe
    {
        public const string ChoPha = "Chờ pha chế";
        public const string DangPha = "Đang pha chế";
        public const string DaPha = "Đã pha chế";

        private readonly DALPhaChe dal = new DALPhaChe();

        public List<DTOMonPhaChe> LayDanhSachCho()
        {
            return dal.LayDanhSachCho();
        }

        public bool BatDauPha(string maChiTiet)
        {
            return dal.DoiTrangThai(maChiTiet, ChoPha, DangPha);
        }

        public bool HoanThanh(string maChiTiet)
        {
            return dal.DoiTrangThai(maChiTiet, DangPha, DaPha);
        }
    }
}
