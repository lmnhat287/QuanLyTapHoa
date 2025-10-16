using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer;

namespace QuanLyTapHoa
{
    public partial class ImportDetail : Form
    {
        private ImportDetailBL chiTietBL = new ImportDetailBL();
        private ImportBL pn = new ImportBL();
        private ProductBL hh = new ProductBL();
        private string maPhieuNhap;
        private string maNCC;
        private bool viewOnly;
        public ImportDetail(string maPhieuNhap, bool isViewOnly)
        {
            InitializeComponent();
            this.maPhieuNhap = maPhieuNhap;
            this.viewOnly = isViewOnly;
            if (viewOnly)
            {
                SetViewOnlyMode();
            }
            this.maNCC = chiTietBL.GetMaNCC(maPhieuNhap);
        }

        private void ImportDetailForm_Load(object sender, EventArgs e)
        {
            LoadChiTietPhieuNhap();
            CapNhapTongTien();
            LoadHangHoaTheoNCC(maNCC);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadChiTietPhieuNhap();
            CapNhapTongTien();
            LoadHangHoaTheoNCC(maNCC);
        }
        private void CapNhapTongTien()
        {
            try
            {
                decimal tongTien = chiTietBL.SumTongTien(maPhieuNhap);
                txtTongTien.Text = tongTien.ToString("N0") + " VNĐ";
                pn.SumTongTien(maPhieuNhap);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tổng tiền: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetViewOnlyMode()
        {
            dgvImportDetail.ReadOnly = true;
            btnLoad.Enabled = false;
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtMaHH.ReadOnly = true;
            txtTenHH.ReadOnly = true;
            numSoLuong.ReadOnly = true;
            txtGiaNhap.ReadOnly = true;
        }

        private void LoadChiTietPhieuNhap()
        {
            dgvImportDetail.DataSource = chiTietBL.GetByPhieu(maPhieuNhap);
        }

        private void LoadHangHoaTheoNCC(string maNCC)
        {
            dgvHangHoaNCC.DataSource = hh.GetProductsBySupplier(maNCC);
        }

        private void dgvImportDetail_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvImportDetail.Rows[e.RowIndex];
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
            }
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
                chiTietBL.Add(maPhieuNhap, maHH, tenHH, soLuong, giaNhap, ngayHetHan);
                LoadChiTietPhieuNhap();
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
                chiTietBL.Edit(maPhieuNhap, maHH, soLuong, giaNhap, ngayHetHan);
                LoadChiTietPhieuNhap();
                CapNhapTongTien();
                MessageBox.Show("Cập nhật chi tiết phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    chiTietBL.Remove(maPhieuNhap, maHH);
                    LoadChiTietPhieuNhap();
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
