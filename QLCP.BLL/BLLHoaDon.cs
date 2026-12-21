using System;
using System.Collections.Generic;
using QLCP.DAL;
using QLCP.DTO;

namespace QLCP.BLL
{
    public class BLLHoaDon
    {
        private readonly DALHoaDon dal = new DALHoaDon();

        public List<DTOHoaDonIn> TraCuu(string tuKhoa, DateTime? tuNgay, DateTime? denNgay)
        {
            if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
                throw new ArgumentException("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.");

            return dal.TraCuu((tuKhoa ?? "").Trim(),
                              tuNgay.HasValue ? tuNgay.Value.Date : (DateTime?)null,
                              denNgay.HasValue ? denNgay.Value.Date : (DateTime?)null);
        }

        public List<DTODongHoaDon> LayChiTiet(string maDonHang)
        {
            return dal.LayChiTiet(maDonHang);
        }
    }
}