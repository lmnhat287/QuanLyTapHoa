using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using TransferObject;

namespace DataLayer
{
    public class OrderDL : DataProvider
    {
        private DataProvider dp = new DataProvider();

        public DataTable GetAllHoaDon()
        {
            string sql = "SELECT * FROM HOA_DON";
            return dp.MyExecuteQuery(sql, CommandType.Text, null);
        }

        public int InsertHoaDon(string maHD, string ngayLap, string phuongThuc, double tongTien, string trangThai)
        {
            string sql = @"INSERT INTO HOA_DON (MaHD, NgayLapHD, PhuongThucThanhToan, TongTien, TrangThai) 
                       VALUES (@MaHD, @NgayLapHD, @PhuongThucThanhToan, @TongTien, @TrangThai)";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaHD", maHD),
            new SqliteParameter("@NgayLapHD", ngayLap),
            new SqliteParameter("@PhuongThucThanhToan", phuongThuc),
            new SqliteParameter("@TongTien", tongTien),
            new SqliteParameter("@TrangThai", trangThai)
        };
            return dp.MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public int UpdateHoaDon(string maHD, string phuongThuc, double tongTien, string trangThai)
        {
            string sql = @"UPDATE HOA_DON 
                       SET PhuongThucThanhToan=@PhuongThucThanhToan, TongTien=@TongTien, TrangThai=@TrangThai 
                       WHERE MaHD=@MaHD";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaHD", maHD),
            new SqliteParameter("@PhuongThucThanhToan", phuongThuc),
            new SqliteParameter("@TongTien", tongTien),
            new SqliteParameter("@TrangThai", trangThai)
        };
            return dp.MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public int DeleteHoaDon(string maHD)
        {
            string sql = "DELETE FROM HOA_DON WHERE MaHD=@MaHD";
            var parameters = new List<SqliteParameter> { new SqliteParameter("@MaHD", maHD) };
            return dp.MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }



    }
}
