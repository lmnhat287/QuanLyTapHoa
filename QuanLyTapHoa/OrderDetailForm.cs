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
    public partial class OrderDetailForm : Form
    {
        private OrderDetailBL orderDetailBL = new OrderDetailBL();
        private string currentMaHD;
        public OrderDetailForm(string maHD)
        {
            InitializeComponent();
            currentMaHD = maHD;
        }
        private void OrderDetailForm_Load(object sender, EventArgs e)
        {
            LoadOrderDetails();
            lblMaHD.Text = "Chi tiết hóa đơn: " + currentMaHD;
        }

        private void LoadOrderDetails()
        {
            dgvOrderDetail.DataSource = orderDetailBL.GetChiTietByHoaDon(currentMaHD);
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maHH = txtMaHH.Text.Trim();
                string tenHH = txtTenHH.Text.Trim();
                int soLuong = Convert.ToInt32(txtSoLuong.Text);
                double giaNiemYet = Convert.ToDouble(txtGiaNiemYet.Text);

                if (orderDetailBL.AddChiTiet(maHH, currentMaHD, tenHH, soLuong, giaNiemYet))
                {
                    MessageBox.Show("Thêm chi tiết thành công");
                    LoadOrderDetails();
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
                string maHH = txtMaHH.Text.Trim();
                int soLuong = Convert.ToInt32(txtSoLuong.Text);
                double giaNiemYet = Convert.ToDouble(txtGiaNiemYet.Text);

                if (orderDetailBL.UpdateChiTiet(maHH, currentMaHD, soLuong, giaNiemYet))
                {
                    MessageBox.Show("Cập nhật chi tiết thành công");
                    LoadOrderDetails();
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
                string maHH = txtMaHH.Text.Trim();
                if (orderDetailBL.DeleteChiTiet(maHH, currentMaHD))
                {
                    MessageBox.Show("Xóa chi tiết thành công");
                    LoadOrderDetails();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvOrderDetail_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrderDetail.Rows[e.RowIndex];
                txtMaHH.Text = row.Cells["MaHH"].Value.ToString();
                txtTenHH.Text = row.Cells["TenHH"].Value.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                txtGiaNiemYet.Text = row.Cells["GiaNiemYet"].Value.ToString();
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadOrderDetails();
        }

        private void txtMaHH_Leave(object sender, EventArgs e)
        {
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
