using System;
using System.Collections.Generic;
using System.Text;

namespace TransferObject
{
    public class Product
    {
        public string MaHangHoa { get; set; }
        public string TenHangHoa { get; set; }
        public string DanhMuc { get; set; }
        public decimal GiaNiemYet { get; set; }
        public decimal GiaNhap { get; set; }
        public DateTime NgayHetHan { get; set; }
        public int SoLuong { get; set; }

        public Product(string maHangHoa, string tenHangHoa, string danhMuc, decimal giaNiemYet, decimal giaNhap, DateTime ngayHetHan, int soLuong)
        {
            this.MaHangHoa = maHangHoa;
            this.TenHangHoa = tenHangHoa;
            this.DanhMuc = danhMuc;
            this.GiaNiemYet = giaNiemYet;
            this.GiaNhap = giaNhap;
            this.NgayHetHan = ngayHetHan;
            this.SoLuong = soLuong;
        }
    }
}
