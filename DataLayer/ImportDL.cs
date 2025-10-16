using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;

namespace DataLayer
{
    public class ImportDL
    {
        private DataProvider db = new DataProvider();

        public DataTable GetAll()
        {
            string sql = "SELECT * FROM PHIEU_NHAP";
            return db.MyExecuteQuery(sql, CommandType.Text, null);
        }

        public void Insert(string maPN, string ngayNhap, double tongTien, string trangThai, string maNCC)
        {
            string sql = @"INSERT INTO PHIEU_NHAP(MaPhieuNhap, NgayNhap, TongTien, TrangThai, MaNCC)
                           VALUES(@MaPN,@NgayNhap,0,'ChuaXuLy',@MaNCC)";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPN", maPN),
                new SqliteParameter("@NgayNhap", ngayNhap),
                new SqliteParameter("@TongTien", tongTien),
                new SqliteParameter("@TrangThai", trangThai),
                new SqliteParameter("@MaNCC", maNCC)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public void Update(string maPN, string ngayNhap, double tongTien, string trangThai, string maNCC)
        {
            string sql = @"UPDATE PHIEU_NHAP 
                           SET NgayNhap=@NgayNhap,TongTien=@TongTien,TrangThai=@TrangThai,MaNCC=@MaNCC 
                           WHERE MaPhieuNhap=@MaPN";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@NgayNhap", ngayNhap),
                new SqliteParameter("@TongTien", tongTien),
                new SqliteParameter("@TrangThai", trangThai),
                new SqliteParameter("@MaNCC", maNCC),
                new SqliteParameter("@MaPN", maPN)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public void Delete(string maPN)
        {
            string sql = "DELETE FROM PHIEU_NHAP WHERE MaPhieuNhap=@MaPN";
            var prms = new List<SqliteParameter> { new SqliteParameter("@MaPN", maPN) };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public string GetTrangThai(string maPhieu)
        {
            string sql = "SELECT TrangThai FROM PHIEU_NHAP WHERE MaPhieuNhap = @ma";
            List<SqliteParameter> parameters = new List<SqliteParameter>()
            {
                new SqliteParameter("@ma", maPhieu)
            };
            return db.MyExecuteScalar(sql, CommandType.Text, parameters).ToString();
        }

        public void UpdateTrangThai(string maPN, string trangThai)
        {
            string sql = "UPDATE PHIEU_NHAP SET TrangThai=@TrangThai WHERE MaPhieuNhap=@MaPN";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@TrangThai", trangThai),
                new SqliteParameter("@MaPN", maPN)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }
        public void UpdateTongTien(string maPN)
        {
            string sql = @"
                    UPDATE PHIEU_NHAP
                    SET TongTien = (
                        SELECT SUM(SoLuong * GiaNhap)
                        FROM CHI_TIET_PHIEU_NHAP
                        WHERE MaPhieuNhap = @MaPN
                    )
                    WHERE MaPhieuNhap = @MaPN";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPN", maPN)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public DataTable Search(string keyword, string criteria, DateTime? fromDate = null, DateTime? toDate = null)
        {
            string sql = "SELECT * FROM PHIEU_NHAP WHERE 1=1";
            List<SqliteParameter> parameters = new List<SqliteParameter>();

            switch (criteria)
            {
                case "Mã phiếu nhập":
                    sql += " AND MaPhieuNhap LIKE @keyword";
                    parameters.Add(new SqliteParameter("@keyword", "%" + keyword + "%"));
                    break;

                case "Mã nhà cung cấp":
                    sql += " AND MaNCC LIKE @keyword";
                    parameters.Add(new SqliteParameter("@keyword", "%" + keyword + "%"));
                    break;

                case "Trạng thái":
                    sql += " AND TrangThai = @keyword";
                    parameters.Add(new SqliteParameter("@keyword", keyword));
                    break;

                case "Ngày lập":
                    if (fromDate.HasValue && toDate.HasValue)
                    {
                        sql += " AND NgayNhap BETWEEN @fromDate AND @toDate";
                        parameters.Add(new SqliteParameter("@fromDate", fromDate.Value));
                        parameters.Add(new SqliteParameter("@toDate", toDate.Value));
                    }
                    break;

                case "Tổng tiền":
                    if (double.TryParse(keyword, out double tongTien))
                    {
                        sql += " AND TongTien >= @tongTien";
                        parameters.Add(new SqliteParameter("@tongTien", tongTien));
                    }
                    break;
            }

            return db.MyExecuteQuery(sql, CommandType.Text, parameters);
        }

    }
}
