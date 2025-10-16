using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;
using DataLayer;

namespace BusinessLayer
{
    public class ExportBL
    {
        private ExportDL dl = new ExportDL();
        private ExportDetailDL edl = new ExportDetailDL();
        private ProductDL ProductDL = new ProductDL();
        public DataTable GetAll() => dl.GetAll();

        public void Add(string maPX, DateTime ngayXuat, double tongTien, string trangThai, string maNCC)
        {
            if (string.IsNullOrWhiteSpace(maPX)) throw new Exception("Mã phiếu nhập không được rỗng");
            dl.Insert(maPX, ngayXuat.ToString("yyyy-MM-dd"), tongTien, trangThai, maNCC);
        }

        public void Edit(string maPX, DateTime ngayXuat, double tongTien, string trangThai, string maNCC)
        {
            dl.Update(maPX, ngayXuat.ToString("yyyy-MM-dd"), tongTien, trangThai, maNCC);
        }

        public void Remove(string maPN)
        {
            dl.Delete(maPN);
        }

        public void AdjustTrangThai(string maPX, string trangThai)
        {
            dl.UpdateTrangThai(maPX, trangThai);

            if (trangThai == "DaXuLy")
            {
                DataTable details = edl.GetByPhieu(maPX);
                foreach (DataRow row in details.Rows)
                {
                    string maHH = row["MaHH"].ToString();
                    int soLuong = Convert.ToInt32(row["SoLuong"]);

                    ProductDL.ExportSoLuong(maHH, soLuong);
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

    public class ExportDetailBL
    {
        private ExportDetailDL dl = new ExportDetailDL();
        public DataTable GetByPhieu(string maPX) => dl.GetByPhieu(maPX);
        public void Add(string maPX, string maHH, string tenHH, int soLuong, double giaNhap, string ngayHetHan)
        {
            if (string.IsNullOrWhiteSpace(maPX)) throw new Exception("Mã phiếu nhập không được rỗng");
            if (string.IsNullOrWhiteSpace(maHH)) throw new Exception("Mã hàng hóa không được rỗng");
            dl.Insert(maPX, maHH, tenHH, soLuong, giaNhap, ngayHetHan);
        }
        public void Edit(string maPX, string maHH, int soLuong, double giaNhap, string ngayHetHan)
        {
            if (string.IsNullOrWhiteSpace(maHH)) throw new Exception("Mã hàng hóa không được rỗng");
            dl.Update(maPX, maHH, soLuong, giaNhap, ngayHetHan);
        }
        public void Remove(string maPX, string maHH)
        {
            dl.Delete(maPX, maHH);
        }
        public decimal SumTongTien(string maPX)
        {
            return dl.GetTongTien(maPX);
        }
        public string GetMaNCC(string maPX)
        {
            return dl.GetMaNCC(maPX);
        }

    }
}
