using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;
using TransferObject;

namespace DataLayer
{
    public class ProductDL : DataProvider
    {

        public int AddProduct(Product product)
        {
            string sql = @"INSERT INTO HANG_HOA (MaHH, TenHH, DanhMuc, SoLuong, GiaNiemYet, GiaNhap, NgayHetHan) 
                           VALUES (@MaHH, @TenHH, @DanhMuc, @SoLuong, @GiaNiemYet, @GiaNhap, @NgayHetHan)";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@MaHH", product.MaHangHoa),
                new SqliteParameter("@TenHH", product.TenHangHoa),
                new SqliteParameter("@DanhMuc", product.DanhMuc),
                new SqliteParameter("@SoLuong", product.SoLuong),
                new SqliteParameter("@GiaNiemYet", product.GiaNiemYet),
                new SqliteParameter("@GiaNhap", product.GiaNhap),
                new SqliteParameter("@NgayHetHan", product.NgayHetHan.ToString("MM/dd/yyyy"))
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        // Cập nhật sản phẩm
        public int UpdateProduct(Product product)
        {
            string sql = @"UPDATE HANG_HOA
                           SET TenHH = @TenHH, DanhMuc = @DanhMuc, SoLuong = @SoLuong,
                               GiaNiemYet = @GiaNiemYet, GiaNhap = @GiaNhap, NgayHetHan = @NgayHetHan
                           WHERE MaHH = @MaHH";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@MaHH", product.MaHangHoa),
                new SqliteParameter("@TenHH", product.TenHangHoa),
                new SqliteParameter("@DanhMuc", product.DanhMuc),
                new SqliteParameter("@SoLuong", product.SoLuong),
                new SqliteParameter("@GiaNiemYet", product.GiaNiemYet),
                new SqliteParameter("@GiaNhap", product.GiaNhap),
                new SqliteParameter("@NgayHetHan", product.NgayHetHan.ToString("MM/dd/yyyy"))
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        // Xóa sản phẩm
        public int DeleteProduct(string maHH)
        {
            string sql = "DELETE FROM HANG_HOA WHERE MaHH = @MaHH";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@MaHH", maHH)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        // Lấy danh sách tất cả sản phẩm
        public DataTable GetAllProducts()
        {
            string sql = "SELECT * FROM HANG_HOA";
            return MyExecuteQuery(sql, CommandType.Text, null);
        }

        public DataTable GetProductById(string maHH)
        {
            string sql = "SELECT * FROM HANG_HOA WHERE MaHH = @MaHH";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@MaHH", maHH)
            };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        public DataTable GetProductsBySupplier(string maNCC)
        {
            string sql = @"SELECT hh.MaHH, hh.TenHH, hh.DanhMuc,hh.SoLuong, hh.GiaNhap, hh.NgayHetHan
                           FROM HANG_HOA hh
                           JOIN SAN_PHAM sp ON hh.MaHH = sp.MaHH
                           WHERE sp.MaNCC = @MaNCC";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@MaNCC", maNCC)
            };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        // Tìm kiếm theo tên
        public DataTable SearchByName(string keyword)
        {
            string sql = "SELECT * FROM HANG_HOA WHERE TenHH LIKE @keyword";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@keyword", "%" + keyword + "%")
            };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        // Tìm kiếm theo danh mục
        public DataTable SearchByCategory(string danhMuc)
        {
            string sql = "SELECT * FROM HANG_HOA WHERE DanhMuc LIKE @keyword";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@keyword", "%" + danhMuc + "%")
            };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        // Tìm kiếm theo khoảng giá niêm yết
        public DataTable SearchByGiaNiemYet(decimal min, decimal max)
        {
            string sql = "SELECT * FROM HANG_HOA WHERE GiaNiemYet BETWEEN @min AND @max";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@min", min),
                new SqliteParameter("@max", max)
            };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        // Tìm kiếm theo khoảng giá nhập
        public DataTable SearchByGiaNhap(decimal min, decimal max)
        {
            string sql = "SELECT * FROM HANG_HOA WHERE GiaNhap BETWEEN @min AND @max";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@min", min),
                new SqliteParameter("@max", max)
            };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        // Kiểm tra sản phẩm thuộc nhà cung cấp nào (dựa vào SAN_PHAM)
        public DataTable GetSuppliersByProduct(string maHH)
        {
            string sql = @"SELECT ncc.MaNCC, ncc.TenNCC, sp.DanhMuc
                           FROM NHA_CUNG_CAP ncc
                           JOIN SAN_PHAM sp ON ncc.MaNCC = sp.MaNCC
                           WHERE sp.MaHH = @MaHH";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@MaHH", maHH)
            };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        public void ImportSoLuong(string maHH, int soLuongNhap, DateTime ngayHetHanMoi)
        {
            // Lấy dữ liệu hiện tại
            string sqlSelect = "SELECT SoLuong, NgayHetHan FROM HANG_HOA WHERE MaHH = @maHH";
            var prmsSelect = new List<SqliteParameter> { new SqliteParameter("@maHH", maHH) };
            DataTable dt = MyExecuteQuery(sqlSelect, CommandType.Text, prmsSelect);
            if (dt.Rows.Count == 0) return;

            int soLuongCu = Convert.ToInt32(dt.Rows[0]["SoLuong"]);
            DateTime ngayHetHanCu = Convert.ToDateTime(dt.Rows[0]["NgayHetHan"]);

            // Tính tồn mới
            int soLuongMoi = soLuongCu + soLuongNhap;
            DateTime ngayHetHanCapNhat = (ngayHetHanMoi > ngayHetHanCu) ? ngayHetHanMoi : ngayHetHanCu;

            string sqlUpdate = "UPDATE HANG_HOA SET SoLuong = @sl, NgayHetHan = @nhh WHERE MaHH = @maHH";
            var prmsUpdate = new List<SqliteParameter>
            {
                new SqliteParameter("@sl", soLuongMoi),
                new SqliteParameter("@nhh", ngayHetHanCapNhat.ToString("MM/dd/yyyy")),
                new SqliteParameter("@maHH", maHH)
            };
            MyExecuteNonQuery(sqlUpdate, CommandType.Text, prmsUpdate);
        }

        public void ExportSoLuong(string maHH, int soLuongXuat)
        {
            // Lấy dữ liệu hiện tại
            string sqlSelect = "SELECT SoLuong FROM HANG_HOA WHERE MaHH = @maHH";
            var prmsSelect = new List<SqliteParameter> { new SqliteParameter("@maHH", maHH) };
            DataTable dt = MyExecuteQuery(sqlSelect, CommandType.Text, prmsSelect);
            if (dt.Rows.Count == 0) return;
            int soLuongCu = Convert.ToInt32(dt.Rows[0]["SoLuong"]);
            int soLuongMoi = soLuongCu - soLuongXuat;
            if (soLuongMoi < 0) soLuongMoi = 0; // Không để số lượng âm
            string sqlUpdate = "UPDATE HANG_HOA SET SoLuong = @sl WHERE MaHH = @maHH";
            var prmsUpdate = new List<SqliteParameter>
            {
                new SqliteParameter("@sl", soLuongMoi),
                new SqliteParameter("@maHH", maHH)
            };
            MyExecuteNonQuery(sqlUpdate, CommandType.Text, prmsUpdate);
        }

    }
}
