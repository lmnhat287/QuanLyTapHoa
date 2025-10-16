using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite; 


namespace DataLayer
{
    public class ImportDetailDL
    {
        private DataProvider db = new DataProvider();

        public DataTable GetByPhieu(string maPN)
        {
            string sql = "SELECT * FROM CHI_TIET_PHIEU_NHAP WHERE MaPhieuNhap=@MaPN";
            var prms = new List<SqliteParameter> { new SqliteParameter("@MaPN", maPN) };
            return db.MyExecuteQuery(sql, CommandType.Text, prms);
        }

        public void Insert(string maPN, string maHH, string tenHH, int soLuong, double giaNhap, string ngayHetHan)
        {
            string sql = @"INSERT INTO CHI_TIET_PHIEU_NHAP(MaPhieuNhap,MaHH,TenHH,SoLuong,GiaNhap,NgayHetHan) 
                           VALUES(@MaPN,@MaHH,@TenHH,@SoLuong,@GiaNhap,@NgayHetHan)";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPN", maPN),
                new SqliteParameter("@MaHH", maHH),
                new SqliteParameter("@TenHH", tenHH),
                new SqliteParameter("@SoLuong", soLuong),
                new SqliteParameter("@GiaNhap", giaNhap),
                new SqliteParameter("@NgayHetHan", ngayHetHan)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public void Update(string maPN, string maHH, int soLuong, double giaNhap, string ngayHetHan)
        {
            string sql = @"UPDATE CHI_TIET_PHIEU_NHAP 
                           SET SoLuong=@SoLuong, GiaNhap=@GiaNhap, NgayHetHan=@NgayHetHan 
                           WHERE MaPhieuNhap=@MaPN AND MaHH=@MaHH";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPN", maPN),
                new SqliteParameter("@MaHH", maHH),
                new SqliteParameter("@SoLuong", soLuong),
                new SqliteParameter("@GiaNhap", giaNhap),
                new SqliteParameter("@NgayHetHan", ngayHetHan)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public void Delete(string maPN, string maHH)
        {
            string sql = "DELETE FROM CHI_TIET_PHIEU_NHAP WHERE MaPhieuNhap=@MaPN AND MaHH=@MaHH";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPN", maPN),
                new SqliteParameter("@MaHH", maHH)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public decimal GetTongTien(string maPN)
        {
            string sql = "SELECT SUM(SoLuong * GiaNhap) FROM CHI_TIET_PHIEU_NHAP WHERE MaPhieuNhap = @maPN";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@maPN", maPN)
            };
            object result = db.MyExecuteScalar(sql, CommandType.Text, prms);
            return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }

        public string GetMaNCC(string maPN)
        {
            string sql = "SELECT MaNCC FROM PHIEU_NHAP WHERE MaPhieuNhap = @maPN";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@maPN", maPN)
            };
            object result = db.MyExecuteScalar(sql, CommandType.Text, prms);
            return result?.ToString();
        }
    }
}
