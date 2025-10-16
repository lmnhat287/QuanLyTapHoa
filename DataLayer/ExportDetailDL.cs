using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;

namespace DataLayer
{
    public class ExportDetailDL
    {
        private DataProvider db = new DataProvider();

        public DataTable GetByPhieu(string maPX)
        {
            string sql = "SELECT * FROM CHI_TIET_PHIEU_XUAT WHERE MaPhieuXuat=@MaPX";
            var prms = new List<SqliteParameter> { new SqliteParameter("@MaPX", maPX) };
            return db.MyExecuteQuery(sql, CommandType.Text, prms);
        }

        public void Insert(string maPX, string maHH, string tenHH, int soLuong, double giaNhap, string ngayHetHan)
        {
            string sql = @"INSERT INTO CHI_TIET_PHIEU_XUAT(MaPhieuXuat,MaHH,TenHH,SoLuong,GiaNhap,NgayHetHan) 
                           VALUES(@MaPX,@MaHH,@TenHH,@SoLuong,@GiaNhap,@NgayHetHan)";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPX", maPX),
                new SqliteParameter("@MaHH", maHH),
                new SqliteParameter("@TenHH", tenHH),
                new SqliteParameter("@SoLuong", soLuong),
                new SqliteParameter("@GiaNhap", giaNhap),
                new SqliteParameter("@NgayHetHan", ngayHetHan)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public void Update(string maPX, string maHH, int soLuong, double giaNhap, string ngayHetHan)
        {
            string sql = @"UPDATE CHI_TIET_PHIEU_XUAT 
                           SET SoLuong=@SoLuong, GiaNhap=@GiaNhap, NgayHetHan=@NgayHetHan 
                           WHERE MaPhieuXuat=@MaPX AND MaHH=@MaHH";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPX", maPX),
                new SqliteParameter("@MaHH", maHH),
                new SqliteParameter("@SoLuong", soLuong),
                new SqliteParameter("@GiaNhap", giaNhap),
                new SqliteParameter("@NgayHetHan", ngayHetHan)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public void Delete(string maPX, string maHH)
        {
            string sql = "DELETE FROM CHI_TIET_PHIEU_XUAT WHERE MaPhieuXuat=@MaPX AND MaHH=@MaHH";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPX", maPX),
                new SqliteParameter("@MaHH", maHH)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public decimal GetTongTien(string maPX)
        {
            string sql = "SELECT SUM(SoLuong * GiaNhap) FROM CHI_TIET_PHIEU_XUAT WHERE MaPhieuXuat = @maPX";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@maPX", maPX)
            };
            object result = db.MyExecuteScalar(sql, CommandType.Text, prms);
            return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }

        public string GetMaNCC(string maPX)
        {
            string sql = "SELECT MaNCC FROM PHIEU_XUAT WHERE MaPhieuXuat = @maPX";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@maPX", maPX)
            };
            object result = db.MyExecuteScalar(sql, CommandType.Text, prms);
            return result?.ToString();
        }
    }
}
