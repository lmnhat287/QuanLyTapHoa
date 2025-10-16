using System;
using System.Collections.Generic;
using System.Text;

namespace TransferObject
{
    public class Export
    {
        public string MaPX { get; set; }
        public DateTime NgayXuat { get; set; }
        public string TongTien { get; set; }
        public string TrangThai { get; set; }
        public string KhachHang { get; set; }
        public Export(string maPX, DateTime ngayXuat, string tongTien, string trangThai, string khachHang)
        {
            this.MaPX = maPX;
            this.NgayXuat = ngayXuat;
            this.TongTien = tongTien;
            this.TrangThai = trangThai;
            this.KhachHang = khachHang;
        }
    }
    public class ExportDetail
    {
        public string MaHH { get; set; }
        public string MaPX { get; set; }
        public string TenHH { get; set; }
        public int SoLuong { get; set; }
        public double GiaNiemYet { get; set; }
        public DateTime NgayHetHan { get; set; }
        public ExportDetail(string maHH, string maPX, string tenHH, int soLuong, double giaNiemYet, DateTime ngayHetHan)
        {
            this.MaHH = maHH;
            this.MaPX = maPX;
            this.TenHH = tenHH;
            this.SoLuong = soLuong;
            this.GiaNiemYet = giaNiemYet;
            NgayHetHan = ngayHetHan;
        }
    }
}
