using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer;
using TransferObject;

namespace QuanLyTapHoa
{
    public partial class ProductForm : Form
    {
        
        ProductBL productBL = new ProductBL();
        public ProductForm()
        {
            InitializeComponent();
            cboSearchBy.Items.AddRange(new string[] { "DanhMuc", "TenHH" });
            cboFilterBy.Items.AddRange(new string[] { "GiaNhap", "GiaNiemYet" });
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts(string keyword = null)
        {
            ProductBL productBL = new ProductBL();
            DataTable dt = productBL.GetAllProducts();
            dgvProduct.DataSource = dt;
        }

        private void LoadSuppliers(string maHH)
        {
            ProductBL productBL = new ProductBL();
            DataTable dt = productBL.GetSuppliersByProduct(maHH);
            dgvSuppliers.DataSource = dt;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHH.Text) || string.IsNullOrWhiteSpace(txtTenHH.Text))
                {
                    MessageBox.Show("Mã hàng hóa và Tên hàng hóa không được để trống.");
                    return;
                }
                if (productBL.AddProduct(new Product(
                    txtMaHH.Text,
                    txtTenHH.Text,
                    txtDanhMuc.Text,
                    decimal.Parse(txtGiaNiemYet.Text),
                    decimal.Parse(txtGiaNhap.Text),
                    dtpNgayHetHan.Value,
                    int.Parse(txtSoLuong.Text)
                )))
                {
                    MessageBox.Show("Thêm thành công!");
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHH.Text) || string.IsNullOrWhiteSpace(txtTenHH.Text))
                {
                    MessageBox.Show("Mã hàng hóa và Tên hàng hóa không được để trống.");
                    return;
                }
                if (productBL.UpdateProduct(new Product(
                    txtMaHH.Text,
                    txtTenHH.Text,
                    txtDanhMuc.Text,
                    decimal.Parse(txtGiaNiemYet.Text),
                    decimal.Parse(txtGiaNhap.Text),
                    dtpNgayHetHan.Value,
                    int.Parse(txtSoLuong.Text)
                )))
                {
                    MessageBox.Show("Sửa thành công!");
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Sửa thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try 
            {
                if (string.IsNullOrWhiteSpace(txtMaHH.Text))
                {
                    MessageBox.Show("Mã hàng hóa không được để trống.");
                    return;
                }
                if (productBL.DeleteProduct(txtMaHH.Text))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnTimDanhMuc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMin.Text) || string.IsNullOrEmpty(txtMax.Text) || cboFilterBy.SelectedItem == null) return;

            decimal min = decimal.Parse(txtMin.Text);
            decimal max = decimal.Parse(txtMax.Text);
            string column = cboFilterBy.SelectedItem.ToString();

            if (column == "GiaNiemYet")
            {
                dgvProduct.DataSource = productBL.SearchByGiaNiemYet(min, max);
            }
            else if (column == "GiaNhap")
            {
                dgvProduct.DataSource = productBL.SearchByGiaNhap(min, max);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string column = cboSearchBy.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(keyword) || string.IsNullOrEmpty(column)) return;

            if (column == "TenHH")
            {
                dgvProduct.DataSource = productBL.SearchByName(keyword);
            }
            else if (column == "DanhMuc")
            {
                dgvProduct.DataSource = productBL.SearchByCategory(keyword);
            }
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProduct.Rows[e.RowIndex];
                txtMaHH.Text = row.Cells["MaHH"].Value.ToString();
                txtTenHH.Text = row.Cells["TenHH"].Value.ToString();
                txtDanhMuc.Text = row.Cells["DanhMuc"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                txtGiaNiemYet.Text = row.Cells["GiaNiemYet"].Value.ToString();
                txtGiaNhap.Text = row.Cells["GiaNhap"].Value.ToString();

                if (row.Cells["NgayHetHan"].Value == DBNull.Value)
                {
                    dtpNgayHetHan.Value = DateTime.Now;
                }
                else
                {
                    dtpNgayHetHan.Value = Convert.ToDateTime(row.Cells["NgayHetHan"].Value);
                }

                // Load suppliers của sản phẩm được chọn
                LoadSuppliers(txtMaHH.Text);
            }
        }

        
    }
}
