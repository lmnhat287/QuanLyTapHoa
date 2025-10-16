using DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TransferObject;


namespace BusinessLayer
{
    public class ImportBL
    {
        private ImportDL dl = new ImportDL();
        private static ProductDL ProductDL = new ProductDL();
        private ImportDetailDL idl = new ImportDetailDL();

        public DataTable GetAll() => dl.GetAll();

        public void Add(string maPN, DateTime ngayNhap, double tongTien, string trangThai, string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maPN)) throw new Exception("Mã phiếu nhập không được rỗng");
            dl.Insert(maPN, ngayNhap.ToString("yyyy-MM-dd"), tongTien, trangThai, maNCC);
        }

        public void Edit(string maPN, DateTime ngayNhap, double tongTien, string trangThai, string maNCC)
        {
            dl.Update(maPN, ngayNhap.ToString("yyyy-MM-dd"), tongTien, trangThai, maNCC);
        }

        public void Remove(string maPN)
        {
            dl.Delete(maPN);
        }
        public void AdjustTrangThai(string maPN, string trangThai)
        {
            dl.UpdateTrangThai(maPN, trangThai);

            if (trangThai == "DaXuLy")
            {
                DataTable details = idl.GetByPhieu(maPN);
                foreach (DataRow row in details.Rows)
                {
                    string maHH = row["MaHH"].ToString();
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    DateTime nhh = Convert.ToDateTime(row["NgayHetHan"]);

                    ProductDL.ImportSoLuong(maHH, soLuong, nhh);
                }
            }
        }
        public void SumTongTien(string maPN)
        {
            dl.UpdateTongTien(maPN);
        }
        public string GetTrangThai(string maPhieu)
        {
            return dl.GetTrangThai(maPhieu);
        }
        public DataTable Search(string keyword, string criteria, DateTime? fromDate = null, DateTime? toDate = null)
        {
            return dl.Search(keyword, criteria, fromDate, toDate);
        }

    }

    public class ImportDetailBL
    {
        private ImportDetailDL dl = new ImportDetailDL();
        public DataTable GetByPhieu(string maPN) => dl.GetByPhieu(maPN);
        public void Add(string maPN, string maHH, string tenHH,int soLuong, double giaNhap, string ngayHetHan)
        {
            if (string.IsNullOrWhiteSpace(maPN)) throw new Exception("Mã phiếu nhập không được rỗng");
            if (string.IsNullOrWhiteSpace(maHH)) throw new Exception("Mã hàng hóa không được rỗng");
            dl.Insert(maPN, maHH, tenHH, soLuong, giaNhap, ngayHetHan);
        }
        public void Edit(string maPN, string maHH, int soLuong, double giaNhap, string ngayHetHan)
        { if (string.IsNullOrWhiteSpace(maHH)) throw new Exception("Mã hàng hóa không được rỗng");
            dl.Update(maPN, maHH, soLuong, giaNhap, ngayHetHan);
        }
        public void Remove(string maPN, string maHH)
        {
            dl.Delete(maPN, maHH);
        }
        public decimal SumTongTien(string maPN)
        {
            return dl.GetTongTien(maPN);
        }
        public string GetMaNCC(string maPN)
        {
            return dl.GetMaNCC(maPN);
        }
    }
}
