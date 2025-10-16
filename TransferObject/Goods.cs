using System;
using System.Collections.Generic;
using System.Text;

namespace TransferObject
{
    public class Goods
    {
        public string MaHH { get; set; }
        public string MaNCC { get; set; }
        public string TenHH { get; set; }
        public string TenNCC { get; set; }
        public string DanhMuc { get; set; }
        
        public Goods(string maHH, string maNCC, string tenHH, string tenNCC, string danhMuc)
        {
            this.MaHH = maHH;
            this.MaNCC = maNCC;
            this.TenHH = tenHH;
            this.TenNCC = tenNCC;
            this.DanhMuc = danhMuc;
        }
    }
}
