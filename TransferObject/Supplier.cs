using System;
using System.Collections.Generic;
using System.Text;

namespace TransferObject
{
    public class Supplier
    {
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public Supplier(string maNCC, string tenNCC, string diaChi, string sdt, string email)
        {
            this.MaNCC = maNCC;
            this.TenNCC = tenNCC;
            this.DiaChi = diaChi;
            this.SDT = sdt;
            this.Email = email;
        }
    }
}
