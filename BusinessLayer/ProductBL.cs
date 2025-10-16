using DataLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using TransferObject;

namespace BusinessLayer
{
    public class ProductBL
    {
        private ProductDL productDL = new ProductDL();

        public bool AddProduct(Product p) => productDL.AddProduct(p) > 0;
        public bool UpdateProduct(Product p) => productDL.UpdateProduct(p) > 0;
        public bool DeleteProduct(string maHH) => productDL.DeleteProduct(maHH) > 0;

        public DataTable GetAllProducts() => productDL.GetAllProducts();
        public DataTable GetProductsById(string MaHH) => productDL.GetProductById(MaHH);
        public DataTable GetProductsBySupplier(string maNCC) => productDL.GetProductsBySupplier(maNCC);
        public DataTable SearchByName(string name) => productDL.SearchByName(name);
        public DataTable SearchByCategory(string category) => productDL.SearchByCategory(category);
        public DataTable SearchByGiaNiemYet(decimal min, decimal max) => productDL.SearchByGiaNiemYet(min, max);
        public DataTable SearchByGiaNhap(decimal min, decimal max) => productDL.SearchByGiaNhap(min, max);
        public DataTable GetSuppliersByProduct(string maHH) => productDL.GetSuppliersByProduct(maHH);
    }
}
