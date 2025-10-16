using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TransferObject;

namespace QuanLyTapHoa
{
    public partial class SupplierForm : Form
    {
        private SupplierBL supplierBL = new SupplierBL();
        public SupplierForm()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNCC.Text) || string.IsNullOrWhiteSpace(txtTenNCC.Text))
                {
                    MessageBox.Show("Mã nhà cung cấp và Tên nhà cung cấp không được để trống.");
                    return;
                }
                if (supplierBL.AddSupplier(txtMaNCC.Text, txtTenNCC.Text, txtDiaChi.Text, txtSDT.Text, txtEmail.Text))
                {
                    MessageBox.Show("Thêm thành công!");
                    LoadSuppliers();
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
                if (string.IsNullOrWhiteSpace(txtMaNCC.Text) || string.IsNullOrWhiteSpace(txtTenNCC.Text))
                {
                    MessageBox.Show("Mã nhà cung cấp và Tên nhà cung cấp không được để trống.");
                    return;
                }
                if (supplierBL.UpdateSupplier(txtMaNCC.Text, txtTenNCC.Text, txtDiaChi.Text, txtSDT.Text, txtEmail.Text))
                {
                    MessageBox.Show("Sửa thành công!");
                    LoadSuppliers();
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
                if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
                {
                    MessageBox.Show("Mã nhà cung cấp không được để trống.");
                    return;
                }
                if (supplierBL.DeleteSupplier(txtMaNCC.Text))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadSuppliers();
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

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
            cbSearchType.Items.AddRange(new string[] { "Mã NCC", "Tên NCC", "SĐT", "Email", "Địa chỉ" });
            cbSearchType.SelectedIndex = 0;
        }
        private void LoadSuppliers(string keyword = null)
        {
            dgvSuppliers.DataSource = supplierBL.GetAllSuppliers();
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaNCC.Text = dgvSuppliers.Rows[e.RowIndex].Cells["MaNCC"].Value.ToString();
                txtTenNCC.Text = dgvSuppliers.Rows[e.RowIndex].Cells["TenNCC"].Value.ToString();
                txtDiaChi.Text = dgvSuppliers.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
                txtSDT.Text = dgvSuppliers.Rows[e.RowIndex].Cells["SDT"].Value.ToString();
                txtEmail.Text = dgvSuppliers.Rows[e.RowIndex].Cells["Email"].Value.ToString();
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string criteria = cbSearchType.SelectedItem.ToString();
            string value = txtSearch.Text.Trim();
            dgvSuppliers.DataSource = supplierBL.Search(criteria, value);
        }

        private void btnViewProducts_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow != null)
            {
                string maNCC = dgvSuppliers.CurrentRow.Cells["MaNCC"].Value.ToString();
                string tenNCC = dgvSuppliers.CurrentRow.Cells["TenNCC"].Value.ToString();

                using (var goodsForm = new GoodsForm(maNCC, tenNCC))
                {
                    goodsForm.ShowDialog(this);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhà cung cấp trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow != null)
            {
                string maNCC = dgvSuppliers.CurrentRow.Cells["MaNCC"].Value.ToString();
                TransactionForm frm = new TransactionForm(maNCC);
                frm.ShowDialog();
            }
        }
    }
}
