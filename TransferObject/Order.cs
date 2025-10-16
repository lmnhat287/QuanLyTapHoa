using System;
using System.Collections.Generic;
using System.Text;

namespace TransferObject
{
    public class Order
    {
        public string MaHD { get; set; }
        public DateTime NgayLap { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public string Tongtien { get; set; }
        public string TrangThai { get; set; }
        public Order(string maHD, DateTime ngayLap, string phuongThucThanhToan, string tongtien, string trangThai)
        {
            this.MaHD = maHD;
            this.NgayLap = ngayLap;
            this.PhuongThucThanhToan = phuongThucThanhToan;
            this.Tongtien = tongtien;
            this.TrangThai = trangThai;
        }
    }
    public class OrderDetail
    {
        public string MaHH { get; set; }
        public string MaHD { get; set; }
        public string TenHH { get; set; }
        public int SoLuong { get; set; }
        public double GiaNiemYet { get; set; }
        public OrderDetail(string maHH, string maHD, string tenHH, int soLuong, double giaNiemYet)
        {
            this.MaHH = maHH;
            this.MaHD = maHD;
            this.TenHH = tenHH;
            this.SoLuong = soLuong;
            this.GiaNiemYet = giaNiemYet;
        }
    }
}
