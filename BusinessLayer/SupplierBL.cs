using DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TransferObject;

namespace BusinessLayer
{
    public class SupplierBL
    {
        private readonly SupplierDL _supplierDL = new SupplierDL();

        public SupplierBL()
        {
            _supplierDL = new DataLayer.SupplierDL();
        }

        public DataTable GetAllSuppliers()
        {
            return _supplierDL.GetAllSuppliers();
        }

        public bool AddSupplier(string maNCC, string tenNCC, string diaChi, string dienThoai,string email)
        {
            if (_supplierDL.Exists(maNCC))
            {
                throw new Exception("Mã nhà cung cấp đã tồn tại!");
            }
            return _supplierDL.AddSupplier(maNCC, tenNCC, diaChi, dienThoai, email) > 0;
        }

        public bool UpdateSupplier(string maNCC, string tenNCC, string diaChi, string dienThoai, string email)
        {
            return _supplierDL.UpdateSupplier(maNCC, tenNCC, diaChi, dienThoai, email) > 0;
        }

        public bool DeleteSupplier(string maNCC)
        {
            return _supplierDL.DeleteSupplier(maNCC) > 0;
        }

        public DataTable Search(string criteria, string value)
        {
            string column;
            switch (criteria)
            {
                case "Mã NCC": column = "MaNCC"; break;
                case "Tên NCC": column = "TenNCC"; break;
                case "SĐT": column = "SDT"; break;
                case "Email": column = "Email"; break;
                case "Địa chỉ": column = "DiaChi"; break;
                default: throw new Exception("Tiêu chí tìm kiếm không hợp lệ");
            }

            return _supplierDL.Search(column, value);
        }

        public DataTable GetGoodsBySupplier(string maNCC)
        {
            return _supplierDL.GetGoodsBySupplier(maNCC);
        }

        public void AddProduct(Product product, string maNCC, string tenNCC)
        {
            int rows = _supplierDL.AddProduct(product.MaHangHoa, product.TenHangHoa, product.DanhMuc, maNCC, tenNCC);
            if (rows <= 0) throw new Exception("Thêm sản phẩm thất bại");
        }

        public void UpdateProduct(Product product, string maNCC)
        {
            int rows = _supplierDL.UpdateProduct(product.MaHangHoa, maNCC, product.TenHangHoa, product.DanhMuc);
            if (rows <= 0) throw new Exception("Cập nhật sản phẩm thất bại");
        }

        public void DeleteProduct(string maHH, string maNCC)
        {
            int rows = _supplierDL.DeleteProduct(maHH, maNCC);
            if (rows <= 0) throw new Exception("Xóa sản phẩm thất bại");
        }
        public List<string> GetCategories()
        {
            return _supplierDL.GetCategories();
        }

        public DataTable GetPhieuNhap(string maNCC)
        {
            return _supplierDL.GetPhieuNhap(maNCC);
        }

        public DataTable GetPhieuXuat(string maNCC)
        {
            return _supplierDL.GetPhieuXuat(maNCC);
        }


    }
}
