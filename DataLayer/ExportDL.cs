using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;

namespace DataLayer
{
    public class ExportDL
    {
        private DataProvider db = new DataProvider();

        public DataTable GetAll()
        {
            string sql = "SELECT * FROM PHIEU_XUAT";
            return db.MyExecuteQuery(sql, CommandType.Text, null);
        }

        public void Insert(string maPX, string ngayXuat, double tongTien, string trangThai, string maNCC)
        {
            string sql = @"INSERT INTO PHIEU_XUAT(MaPhieuXuat, NgayXuat, TongTien, TrangThai, MaNCC)
                           VALUES(@MaPX,@NgayXuat,0,'ChuaXuLy',@MaNCC)";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPX", maPX),
                new SqliteParameter("@NgayXuat", ngayXuat),
                new SqliteParameter("@TongTien", tongTien),
                new SqliteParameter("@TrangThai", trangThai),
                new SqliteParameter("@MaNCC", maNCC)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public void Update(string maPX, string ngayXuat, double tongTien, string trangThai, string maNCC)
        {
            string sql = @"UPDATE PHIEU_XUAT 
                           SET NgayXuat=@NgayXuat,TongTien=@TongTien,TrangThai=@TrangThai,MaNCC=@MaNCC 
                           WHERE MaPhieuXuat=@MaPX";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@NgayXuat", ngayXuat),
                new SqliteParameter("@TongTien", tongTien),
                new SqliteParameter("@TrangThai", trangThai),
                new SqliteParameter("@MaNCC", maNCC),
                new SqliteParameter("@MaPX", maPX)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public void Delete(string maPX)
        {
            string sql = "DELETE FROM PHIEU_XUAT WHERE MaPhieuXuat=@MaPX";
            var prms = new List<SqliteParameter> { new SqliteParameter("@MaPX", maPX) };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public string GetTrangThai(string maPhieu)
        {
            string sql = "SELECT TrangThai FROM PHIEU_XUAT WHERE MaPhieuXuat = @ma";
            List<SqliteParameter> parameters = new List<SqliteParameter>()
            {
                new SqliteParameter("@ma", maPhieu)
            };
            return db.MyExecuteScalar(sql, CommandType.Text, parameters).ToString();
        }
        public void UpdateTrangThai(string maPX, string trangThai)
        {
            string sql = "UPDATE PHIEU_XUAT SET TrangThai=@TrangThai WHERE MaPhieuXuat=@MaPX";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@TrangThai", trangThai),
                new SqliteParameter("@MaPN", maPX)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }
        public void UpdateTongTien(string maPX)
        {
            string sql = @"
                    UPDATE PHIEU_XUAT
                    SET TongTien = (
                        SELECT SUM(SoLuong * GiaNhap)
                        FROM CHI_TIET_PHIEU_XUAT
                        WHERE MaPhieuXuat = @MaPX
                    )
                    WHERE MaPhieuXuat = @MaPX";
            var prms = new List<SqliteParameter>
            {
                new SqliteParameter("@MaPX", maPX)
            };
            db.MyExecuteNonQuery(sql, CommandType.Text, prms);
        }

        public DataTable Search(string keyword, string criteria, DateTime? fromDate = null, DateTime? toDate = null)
        {
            string sql = "SELECT * FROM PHIEU_XUAT WHERE 1=1";
            List<SqliteParameter> parameters = new List<SqliteParameter>();

            switch (criteria)
            {
                case "Mã phiếu xuất":
                    sql += " AND MaPhieuXuat LIKE @keyword";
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
                        sql += " AND NgayXuat BETWEEN @fromDate AND @toDate";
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
