using System;
using System.Collections.Generic;
using System.Text;

namespace TransferObject
{
    public class Import
    {
        public string MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public string TongTien { get; set; }
        public string TrangThai { get; set; }
        public string NhaCungCap { get; set; }

        public Import(string maPN, DateTime ngayNhap, string tongTien, string trangThai, string nhaCungCap)
        {
            this.MaPN = maPN;
            this.NgayNhap = ngayNhap;
            this.TongTien = tongTien;
            this.TrangThai = trangThai;
            this.NhaCungCap = nhaCungCap;
        }
    }

    public class ImportDetail
    {
        public string MaHH { get; set; }
        public string MaPN { get; set; }
        public string TenHH { get; set; }
        public int SoLuong { get; set; }
        public double GiaNiemYet { get; set; }
        public DateTime NgayHetHan { get; set; }
        public ImportDetail(string maHH, string maPN, string tenHH, int soLuong, double giaNiemYet, DateTime ngayHetHan)
        {
            this.MaHH = maHH;
            this.MaPN = maPN;
            this.TenHH = tenHH;
            this.SoLuong = soLuong;
            this.GiaNiemYet = giaNiemYet;
            NgayHetHan = ngayHetHan;
        }
    }
}
