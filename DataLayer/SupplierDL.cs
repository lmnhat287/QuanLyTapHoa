using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Net.Http.Headers;
using System.Text;
using TransferObject;


namespace DataLayer
{
    public class SupplierDL: DataProvider
    {
        private readonly DataProvider db;
        public SupplierDL()
        {
            db = new DataProvider();
        }
        public DataTable GetAllSuppliers()
        {
            string sql = "SELECT * FROM NHA_CUNG_CAP";
            return MyExecuteQuery(sql, CommandType.Text, null);
        }

        public int AddSupplier(string maNCC,string tenNCC, string diaChi, string dienThoai,string email)
        {
            string sql = "INSERT INTO NHA_CUNG_CAP (MaNCC,TenNCC, DiaChi, SDT,Email) VALUES (@MaNCC,@TenNCC, @DiaChi, @SDT, @Email)";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@MaNCC", maNCC),
                new SqliteParameter("@TenNCC", tenNCC),
                new SqliteParameter("@DiaChi", diaChi),
                new SqliteParameter("@SDT", dienThoai),
                new SqliteParameter("@Email", email)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public int UpdateSupplier(string maNCC, string tenNCC, string diaChi, string dienThoai, string email)
        {
            string sql = "UPDATE NHA_CUNG_CAP SET TenNCC=@TenNCC, DiaChi=@DiaChi, SDT=@SDT, Email=@Email WHERE MaNCC=@MaNCC";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@TenNCC", tenNCC),
                new SqliteParameter("@DiaChi", diaChi),
                new SqliteParameter("@SDT", dienThoai),
                new SqliteParameter("@Email", email),
                new SqliteParameter("@MaNCC", maNCC)

            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public int DeleteSupplier(string maNCC)
        {
            string sql = "DELETE FROM NHA_CUNG_CAP WHERE MaNCC=@MaNCC";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@MaNCC", maNCC)
            };
            return MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public DataTable Search(string column, string value)
        {
            string sql = $"SELECT * FROM NHA_CUNG_CAP WHERE {column} LIKE @value";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@value", "%" + value + "%")
        };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        public DataTable GetGoodsBySupplier(string maNCC)
        {
            string sql = @"SELECT MaHH, TenHH, DanhMuc 
                           FROM SAN_PHAM 
                           WHERE MaNCC = @maNCC";
            var parameters = new List<SqliteParameter>
            {
                new SqliteParameter("@maNCC", maNCC)
            };
            return db.MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        public bool Exists(string maNCC)
        {
            string sql = "SELECT COUNT(*) FROM NHA_CUNG_CAP WHERE MaNCC = @MaNCC";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaNCC", maNCC)
        };
            object result = db.MyExecuteScalar(sql, CommandType.Text, parameters);
            return Convert.ToInt32(result) > 0;
        }

        public bool ExistsProduct(string maNCC, string maHH)
        {
            string checkSql = "SELECT COUNT(*) FROM HANG_HOA WHERE MaHH = @MaHH";
            var checkParams = new List<SqliteParameter> { new SqliteParameter("@MaHH", maHH) };

            object exists = MyExecuteScalar(checkSql, CommandType.Text, checkParams);

            return Convert.ToInt32(exists) > 0;
        }

        // Thêm sản phẩm (đồng thời insert vào HANG_HOA nếu chưa có)
        public int AddProduct(string maHH, string tenHH, string danhMuc,
                              string maNCC, string tenNCC)
        {
            // B1: Kiểm tra HANG_HOA
            string checkSql = "SELECT COUNT(*) FROM HANG_HOA WHERE MaHH=@MaHH";
            var checkParams = new List<SqliteParameter> { new SqliteParameter("@MaHH", maHH) };
            object exists = db.MyExecuteScalar(checkSql, CommandType.Text, checkParams);

            if (Convert.ToInt32(exists) == 0)
            {
                string insertHH = @"INSERT INTO HANG_HOA(MaHH, TenHH, DanhMuc, SoLuong, GiaNiemYet, GiaNhap, NgayHetHan)
                                VALUES(@MaHH,@TenHH,@DanhMuc,0,0,0,@NgayHetHan)";
                var hhParams = new List<SqliteParameter>
            {
                new SqliteParameter("@MaHH", maHH),
                new SqliteParameter("@TenHH", tenHH),
                new SqliteParameter("@DanhMuc", danhMuc),
                new SqliteParameter("@NgayHetHan", DateTime.Now.ToString("yyyy-MM-dd"))
            };
                db.MyExecuteNonQuery(insertHH, CommandType.Text, hhParams);
            }

            // B2: Thêm vào SAN_PHAM
            string insertSP = @"INSERT INTO SAN_PHAM(MaHH, MaNCC, TenHH, TenNCC, DanhMuc)
                            VALUES(@MaHH, @MaNCC, @TenHH, @TenNCC, @DanhMuc)";
            var spParams = new List<SqliteParameter>
        {
            new SqliteParameter("@MaHH", maHH),
            new SqliteParameter("@MaNCC", maNCC),
            new SqliteParameter("@TenHH", tenHH),
            new SqliteParameter("@TenNCC", tenNCC),
            new SqliteParameter("@DanhMuc", danhMuc)
        };

            return db.MyExecuteNonQuery(insertSP, CommandType.Text, spParams);
        }

        public int UpdateProduct(string maHH, string maNCC, string tenHH, string danhMuc)
        {
            string sql = @"UPDATE SAN_PHAM 
                       SET TenHH=@TenHH, DanhMuc=@DanhMuc
                       WHERE MaHH=@MaHH AND MaNCC=@MaNCC";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@TenHH", tenHH),
            new SqliteParameter("@DanhMuc", danhMuc),
            new SqliteParameter("@MaHH", maHH),
            new SqliteParameter("@MaNCC", maNCC)
        };
            return db.MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }

        public int DeleteProduct(string maHH, string maNCC)
        {
            // Kiểm tra ràng buộc
            string[] tables = { "CHI_TIET_HOA_DON", "CHI_TIET_PHIEU_NHAP", "CHI_TIET_PHIEU_XUAT" };
            foreach (string table in tables)
            {
                string checkSql = $"SELECT COUNT(*) FROM {table} WHERE MaHH=@MaHH";
                var checkParams = new List<SqliteParameter> { new SqliteParameter("@MaHH", maHH) };
                object exists = db.MyExecuteScalar(checkSql, CommandType.Text, checkParams);

                if (Convert.ToInt32(exists) > 0)
                {
                    throw new Exception($"Không thể xóa sản phẩm vì tồn tại trong {table}");
                }
            }

            string sql = "DELETE FROM SAN_PHAM WHERE MaHH=@MaHH AND MaNCC=@MaNCC";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaHH", maHH),
            new SqliteParameter("@MaNCC", maNCC)
        };

            return db.MyExecuteNonQuery(sql, CommandType.Text, parameters);
        }
        public List<string> GetCategories()
        {
            List<string> categories = new List<string>();
            string sql = "SELECT DISTINCT DanhMuc FROM HANG_HOA WHERE DanhMuc IS NOT NULL";

            DataTable dt = MyExecuteQuery(sql, CommandType.Text, null);

            foreach (DataRow row in dt.Rows)
            {
                categories.Add(row["DanhMuc"].ToString());
            }

            return categories;
        }

        public DataTable GetPhieuNhap(string maNCC)
        {
            string sql = @"SELECT MaPhieuNhap, NgayNhap, TongTien, TrangThai 
                       FROM PHIEU_NHAP WHERE MaNCC=@MaNCC";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaNCC", maNCC)
        };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }

        public DataTable GetPhieuXuat(string maNCC)
        {
            string sql = @"SELECT MaPhieuXuat, NgayXuat, TongTien, TrangThai
                       FROM PHIEU_XUAT WHERE MaNCC=@MaNCC";
            var parameters = new List<SqliteParameter>
        {
            new SqliteParameter("@MaNCC", maNCC)
        };
            return MyExecuteQuery(sql, CommandType.Text, parameters);
        }
    }
}
