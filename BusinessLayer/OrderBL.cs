using System.Data;
using DataLayer;
using TransferObject;

namespace BusinessLayer 
{
    public class OrderBL
    {
        private OrderDL dl = new OrderDL();

        public DataTable GetAllHoaDon() => dl.GetAllHoaDon();

        public bool AddHoaDon(string maHD, string ngayLap, string phuongThuc, double tongTien, string trangThai = "ChuaThanhToan")
        {
            return dl.InsertHoaDon(maHD, ngayLap, phuongThuc, tongTien, trangThai) > 0;
        }

        public bool UpdateHoaDon(string maHD, string phuongThuc, double tongTien, string trangThai)
        {
            return dl.UpdateHoaDon(maHD, phuongThuc, tongTien, trangThai) > 0;
        }

        public bool DeleteHoaDon(string maHD)
        {
            return dl.DeleteHoaDon(maHD) > 0;
        }
    }

    public class OrderDetailBL
    {
        private OrderDetailDL dl = new OrderDetailDL();

        public DataTable GetChiTietByHoaDon(string maHD) => dl.GetChiTietByHoaDon(maHD);

        public bool AddChiTiet(string maHH, string maHD, string tenHH, int soLuong, double giaNiemYet)
        {
            return dl.InsertChiTiet(maHH, maHD, tenHH, soLuong, giaNiemYet) > 0;
        }

        public bool UpdateChiTiet(string maHH, string maHD, int soLuong, double giaNiemYet)
        {
            return dl.UpdateChiTiet(maHH, maHD, soLuong, giaNiemYet) > 0;
        }

        public bool DeleteChiTiet(string maHH, string maHD)
        {
            return dl.DeleteChiTiet(maHH, maHD) > 0;
        }

    }
}
