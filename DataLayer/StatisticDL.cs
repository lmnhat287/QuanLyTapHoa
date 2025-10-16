using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace DataLayer
{
    public class ThongKeDL
    {
        private DataProvider dp = new DataProvider();

        // Doanh thu & Chi phí theo tháng
        public DataTable GetDoanhThuChiPhiTheoThang(int nam)
        {
            string sql = @"
                SELECT 
                    strftime('%m', NgayLapHD) AS Thang,
                    IFNULL(SUM(TongTien), 0) AS GiaTri,
                    'DoanhThu' AS Loai
                FROM HOA_DON
                WHERE TrangThai='DaThanhToan' 
                  AND strftime('%Y', NgayLapHD)=@Nam
                GROUP BY Thang

                UNION ALL

                SELECT 
                    strftime('%m', NgayNhap) AS Thang,
                    IFNULL(SUM(TongTien), 0) AS GiaTri,
                    'ChiPhi' AS Loai
                FROM PHIEU_NHAP
                WHERE TrangThai='DaXuLy' 
                  AND strftime('%Y', NgayNhap)=@Nam
                GROUP BY Thang

                ORDER BY Thang;
            ";

            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@Nam", nam.ToString())
            };

            return dp.MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        // Thống kê theo danh mục hàng hóa
        public DataTable GetThongKeTheoDanhMuc()
        {
            string sql = @"
                SELECT 
                    hh.DanhMuc, 
                    SUM(cthd.SoLuong) AS TongSoLuong,
                    SUM(cthd.SoLuong * cthd.GiaNiemYet) AS TongDoanhThu
                FROM CHI_TIET_HOA_DON cthd
                JOIN HANG_HOA hh ON cthd.MaHH = hh.MaHH
                GROUP BY hh.DanhMuc
                ORDER BY TongDoanhThu DESC;
            ";

            return dp.MyExecuteQuery(sql, CommandType.Text, null);
        }

        // Tổng doanh thu, tổng chi phí, lợi nhuận
        public DataTable GetTongHopDoanhThuChiPhi(int nam)
        {
            string sql = @"
                SELECT 
                    (SELECT IFNULL(SUM(TongTien), 0)
                     FROM HOA_DON
                     WHERE TrangThai='DaThanhToan' AND strftime('%Y', NgayLapHD)=@Nam) AS TongDoanhThu,
                    (SELECT IFNULL(SUM(TongTien), 0)
                     FROM PHIEU_NHAP
                     WHERE TrangThai='DaXuLy' AND strftime('%Y', NgayNhap)=@Nam) AS TongChiPhi;
            ";

            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@Nam", nam.ToString())
            };

            return dp.MyExecuteQuery(sql, CommandType.Text, parameters);
        }
    }
}
