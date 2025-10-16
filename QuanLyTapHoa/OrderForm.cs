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
    public partial class OrderForm : Form
    {
        private OrderBL orderBL = new OrderBL();
        public OrderForm()
        {
            InitializeComponent();
        }
        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadOrders();

        }

        private void LoadOrders(string keyword = null)
        {
            dgvOrders.DataSource = orderBL.GetAllHoaDon();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maHD = txtMaHD.Text.Trim();
                string ngayLap = dtpNgayLap.Value.ToString("yyyy-MM-dd");
                string phuongThuc = cboPhuongThuc.SelectedItem.ToString();
                double tongTien = 0; // ban đầu = 0
                string trangThai = "ChuaThanhToan";

                if (orderBL.AddHoaDon(maHD, ngayLap, phuongThuc, tongTien, trangThai))
                {
                    MessageBox.Show("Thêm hóa đơn thành công");
                    LoadOrders();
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
                string maHD = txtMaHD.Text.Trim();
                string phuongThuc = cboPhuongThuc.SelectedItem.ToString();
                double tongTien = 0; // Cập nhật sau khi có chi tiết
                string trangThai = cboTrangThai.SelectedItem.ToString();
                if (orderBL.UpdateHoaDon(maHD, phuongThuc, tongTien, trangThai))
                {
                    MessageBox.Show("Cập nhật hóa đơn thành công");
                    LoadOrders();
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
                string maHD = txtMaHD.Text.Trim();
                if (orderBL.DeleteHoaDon(maHD))
                {
                    MessageBox.Show("Xóa hóa đơn thành công");
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
           
        }

        private void dgvOrder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dgvOrders.Rows[e.RowIndex];
            txtMaHD.Text = row.Cells["MaHD"].Value.ToString();
            if (row.Cells["NgayLapHD"].Value == DBNull.Value)
            {
                dtpNgayLap.Value = DateTime.Now;
            }
            else
            {
                dtpNgayLap.Value = Convert.ToDateTime(row.Cells["NgayLapHD"].Value);
            }

            cboPhuongThuc.SelectedItem = row.Cells["PhuongThucThanhToan"].Value.ToString();
            txtTongTien.Text = row.Cells["TongTien"].Value.ToString();
            cboTrangThai.SelectedItem = row.Cells["TrangThai"].Value.ToString();
        }

        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            try
            {
                string maHD = txtMaHD.Text;
                if (string.IsNullOrEmpty(txtMaHD.Text))
                {
                    MessageBox.Show("Vui lòng chọn hoặc nhập hóa đơn");
                    return;
                }
                OrderDetailForm frm = new OrderDetailForm(maHD);
                frm.ShowDialog();
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
;
        }

    }
}
