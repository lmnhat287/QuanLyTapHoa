using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using TransferObject;

namespace DataLayer
{
    public class OrderDetailDL : DataProvider
    {
        private DataProvider dp = new DataProvider();

        public DataTable GetChiTietByHoaDon(string maHD)
        {
            string sql = "SELECT * FROM CHI_TIET_HOA_DON WHERE MaHD=@MaHD";
            var parameters = new List<SqliteParameter> { new SqliteParameter("@MaHD", maHD) };
            return dp.MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        public int InsertChiTiet(string maHH, string maHD, string tenHH, int soLuong, double giaNiemYet)
        {
            string sql = @"INSERT INTO CHI_TIET_HOA_DON (MaHH, MaHD, TenHH, SoLuong, GiaNiemYet) 
                       VALUES (@MaHH, @MaHD, @TenHH, @SoLuong, @GiaNiemYet)";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaHH", maHH),
            new SqliteParameter("@MaHD", maHD),
            new SqliteParameter("@TenHH", tenHH),
            new SqliteParameter("@SoLuong", soLuong),
            new SqliteParameter("@GiaNiemYet", giaNiemYet)
        };
            return dp.MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public int UpdateChiTiet(string maHH, string maHD, int soLuong, double giaNiemYet)
        {
            string sql = @"UPDATE CHI_TIET_HOA_DON 
                       SET SoLuong=@SoLuong, GiaNiemYet=@GiaNiemYet
                       WHERE MaHH=@MaHH AND MaHD=@MaHD";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaHH", maHH),
            new SqliteParameter("@MaHD", maHD),
            new SqliteParameter("@SoLuong", soLuong),
            new SqliteParameter("@GiaNiemYet", giaNiemYet)
        };
            return dp.MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public int DeleteChiTiet(string maHH, string maHD)
        {
            string sql = "DELETE FROM CHI_TIET_HOA_DON WHERE MaHH=@MaHH AND MaHD=@MaHD";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaHH", maHH),
            new SqliteParameter("@MaHD", maHD)
        };
            return dp.MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }
    }
}
