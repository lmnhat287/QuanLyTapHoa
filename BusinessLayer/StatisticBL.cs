using System;
using System.Data;

namespace BusinessLayer
{
    public class ThongKeBL
    {
        private DataLayer.ThongKeDL dl = new DataLayer.ThongKeDL();

        public DataTable LayDoanhThuChiPhiTheoThang(int nam)
        {
            return dl.GetDoanhThuChiPhiTheoThang(nam);
        }

        public DataTable LayThongKeTheoDanhMuc()
        {
            return dl.GetThongKeTheoDanhMuc();
        }

        public DataTable LayTongHopDoanhThuChiPhi(int nam)
        {
            return dl.GetTongHopDoanhThuChiPhi(nam);
        }
    }
}
