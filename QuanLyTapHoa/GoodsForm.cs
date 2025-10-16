using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TransferObject;

namespace QuanLyTapHoa
{
    public partial class GoodsForm : Form
    {
        private string maNCC;
        private string tenNCC;
        private SupplierBL supplierBL = new SupplierBL();
        public GoodsForm(string maNCC, string tenNCC)
        {
            InitializeComponent();
            this.maNCC = maNCC;
            this.tenNCC = tenNCC;
            LoadCategories();
            cboDanhMuc.SelectedIndexChanged += CboDanhMuc_SelectedIndexChanged;

        }

        private void CboDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDanhMuc.SelectedItem != null)
            {
                txtDanhMuc.Text = cboDanhMuc.SelectedItem.ToString();
            }
        }

        private void LoadCategories()
        {
            var categories = supplierBL.GetCategories();
            cboDanhMuc.DataSource = categories;
        }

        private void GoodsForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }
        private void LoadProducts()
        {
            dgvProducts.DataSource = supplierBL.GetGoodsBySupplier(maNCC);
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try 
            { 
                   if (string.IsNullOrWhiteSpace(txtMaHH.Text) || string.IsNullOrWhiteSpace(txtTenHH.Text) || string.IsNullOrWhiteSpace(txtDanhMuc.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin");
                    return;
                }
                var existingProducts = supplierBL.GetGoodsBySupplier(maNCC);
                if (existingProducts.AsEnumerable().Any(row => row.Field<string>("MaHH") == txtMaHH.Text))
                {
                    MessageBox.Show("Mã hàng hóa đã tồn tại");
                    return;
                }
                var p = new Product(
                txtMaHH.Text, txtTenHH.Text, txtDanhMuc.Text,
                0, 0, DateTime.Now, 0
            );
                supplierBL.AddProduct(p, maNCC, tenNCC);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try { 
                if (string.IsNullOrWhiteSpace(txtMaHH.Text) || string.IsNullOrWhiteSpace(txtTenHH.Text) || string.IsNullOrWhiteSpace(txtDanhMuc.Text))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin");
                    return;
                }
                var p = new Product(
                    txtMaHH.Text, txtTenHH.Text, txtDanhMuc.Text,
                    0, 0, DateTime.Now, 0
                );
                supplierBL.UpdateProduct(p, maNCC);
                LoadProducts();
                }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try {
                if (string.IsNullOrWhiteSpace(txtMaHH.Text))
                {
                    MessageBox.Show("Vui lòng chọn hàng hóa để xóa");
                    return;
                }
                supplierBL.DeleteProduct(txtMaHH.Text, maNCC);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            LoadProducts();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaHH.Text = dgvProducts.Rows[e.RowIndex].Cells["MaHH"].Value.ToString();
                txtTenHH.Text = dgvProducts.Rows[e.RowIndex].Cells["TenHH"].Value.ToString();
                txtDanhMuc.Text = dgvProducts.Rows[e.RowIndex].Cells["DanhMuc"].Value.ToString();
                cboDanhMuc.Text = dgvProducts.Rows[e.RowIndex].Cells["DanhMuc"].Value.ToString();
            }
        }
        private void cboDanhMuc_TextChanged(object sender, EventArgs e)
        {
            txtDanhMuc.Text = cboDanhMuc.Text;
        }

    }
}
