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

namespace QuanLyTapHoa
{
    public partial class ExportDetail : Form
    {
        private bool viewOnly;
        private ExportDetailBL chiTietBL = new ExportDetailBL();
        private ExportBL px = new ExportBL();
        private ProductBL hh = new ProductBL();
        private string maPhieuXuat;
        private string maNCC;
        public ExportDetail(string maPhieuXuat, bool isViewOnly)
        {
            InitializeComponent();
            this.maPhieuXuat = maPhieuXuat;
            this.viewOnly = isViewOnly;
            if (viewOnly)
            {
                SetViewOnlyMode();
            }
            this.maNCC = chiTietBL.GetMaNCC(maPhieuXuat);
        }

        private void ChiTietPhieuXuatForm_Load(object sender, EventArgs e)
        {
            LoadChiTietPhieuXuat();
            CapNhapTongTien();
            LoadHangHoaTheoNCC(maNCC);
        }

        private void LoadChiTietPhieuXuat()
        {
            dgvExportDetail.DataSource = chiTietBL.GetByPhieu(maPhieuXuat);
        }
        private void CapNhapTongTien()
        {
            try
            {
                decimal tongTien = chiTietBL.SumTongTien(maPhieuXuat);
                txtTongTien.Text = tongTien.ToString("N0") + " VNĐ";
                px.SumTongTien(maPhieuXuat);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tổng tiền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadHangHoaTheoNCC(string maNCC)
        {
            dgvHangHoaNCC.DataSource = hh.GetProductsBySupplier(maNCC);
        }
        private void SetViewOnlyMode()
        {
            dgvExportDetail.ReadOnly = true;
            btnLoad.Enabled = false;
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtMaHH.ReadOnly = true;
            txtTenHH.ReadOnly = true;
            numSoLuong.ReadOnly = true;
            txtGiaNhap.ReadOnly = true;
        }

        private void dgvExportDetail_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvExportDetail.Rows[e.RowIndex];
                txtMaHH.Text = row.Cells["MaHH"].Value.ToString();
                txtTenHH.Text = row.Cells["TenHH"].Value.ToString();
                numSoLuong.Text = row.Cells["SoLuong"].Value.ToString();
                txtGiaNhap.Text = row.Cells["GiaNhap"].Value.ToString();
                if (row.Cells["NgayHetHan"].Value == DBNull.Value)
                {
                    dtpNgayHetHan.Value = DateTime.Now;
                }
                else
                {
                    dtpNgayHetHan.Value = Convert.ToDateTime(row.Cells["NgayHetHan"].Value);
                }
            }
        }

        private void dgvHangHoaNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHangHoaNCC.Rows[e.RowIndex];
                txtMaHH.Text = row.Cells["MaHH"].Value.ToString();
                txtTenHH.Text = row.Cells["TenHH"].Value.ToString();
                txtGiaNhap.Text = row.Cells["GiaNhap"].Value.ToString();
                if (row.Cells["NgayHetHan"].Value == DBNull.Value)
                {
                    dtpNgayHetHan.Value = DateTime.Now;
                }
                else
                {
                    dtpNgayHetHan.Value = Convert.ToDateTime(row.Cells["NgayHetHan"].Value);
                }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadChiTietPhieuXuat();
            CapNhapTongTien();
            LoadHangHoaTheoNCC(maNCC);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string maHH = txtMaHH.Text.Trim();
                string tenHH = txtTenHH.Text.Trim();
                int soLuong = int.Parse(numSoLuong.Text.Trim());
                double giaNhap = double.Parse(txtGiaNhap.Text.Trim());
                string ngayHetHan = dtpNgayHetHan.Value.ToString("MM/dd/yyyy");
                chiTietBL.Add(maPhieuXuat, maHH, tenHH, soLuong, giaNhap, ngayHetHan);
                LoadChiTietPhieuXuat();
                CapNhapTongTien();
                MessageBox.Show("Thêm chi tiết phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                string maHH = txtMaHH.Text.Trim();
                int soLuong = int.Parse(numSoLuong.Text.Trim());
                double giaNhap = double.Parse(txtGiaNhap.Text.Trim());
                string ngayHetHan = dtpNgayHetHan.Value.ToString("MM/dd/yyyy");
                chiTietBL.Edit(maPhieuXuat, maHH, soLuong, giaNhap, ngayHetHan);
                LoadChiTietPhieuXuat();
                CapNhapTongTien();
                MessageBox.Show("Sửa chi tiết phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string maHH = txtMaHH.Text.Trim();
                var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa chi tiết này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirmResult == DialogResult.Yes)
                {
                    chiTietBL.Remove(maPhieuXuat, maHH);
                    LoadChiTietPhieuXuat();
                    CapNhapTongTien();
                    MessageBox.Show("Xóa chi tiết phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
