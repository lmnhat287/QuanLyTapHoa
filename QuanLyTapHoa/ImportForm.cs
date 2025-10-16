using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using BusinessLayer;

namespace QuanLyTapHoa
{
    public partial class ImportForm : Form
    {
        private ImportBL bl = new ImportBL();
        public ImportForm()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            dgvImports.DataSource = bl.GetAll();
            LoadComboBoxNCC();
        }
        private void LoadComboBoxNCC()
        {
            SupplierBL nccBL = new SupplierBL();
            cboNCC.DataSource = nccBL.GetAllSuppliers(); // trả về DataTable hoặc List<NhaCungCap>
            cboNCC.DisplayMember = "TenNCC";
            cboNCC.ValueMember = "MaNCC";
        }

        private void ImportForm_Load(object sender, EventArgs e)
        {
            LoadData();
            cboCriteria.Items.AddRange(new string[] {
                "Mã phiếu nhập",
                "Mã nhà cung cấp",
                "Ngày lập",
                "Trạng thái",
                "Tổng tiền"
            });
            cboCriteria.SelectedIndex = 0;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                bl.Add(txtMaPN.Text, dtpNgayLap.Value,
                       0, cboTrangThai.Text, txtMaNCC.Text);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string trangThaiMoi = cboTrangThai.SelectedItem.ToString();
            string maPhieuNhap = txtMaPN.Text.Trim();
            try
            {
                string trangThaiCu = bl.GetTrangThai(maPhieuNhap);

                if (trangThaiMoi == "DaXuLy" && trangThaiCu == "ChuaXuLy") 
                {
                    DialogResult dr = MessageBox.Show(
                        "Sau khi xử lý, hàng hóa sẽ được cộng vào kho. Tiếp tục?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (dr == DialogResult.Yes)
                    {
                        bl.AdjustTrangThai(maPhieuNhap, trangThaiMoi);
                        bl.Edit(txtMaPN.Text, dtpNgayLap.Value,
                        double.Parse(txtTongTien.Text), cboTrangThai.Text, txtMaNCC.Text);
                        MessageBox.Show("Đã cập nhật trạng thái và tồn kho thành công!");
                    }
                    else
                    {
                        cboTrangThai.SelectedItem = "ChuaXuLy";
                    }
                }
                else if (trangThaiCu == "DaXuLy" && trangThaiMoi == "DaXuLy")
                {
                    MessageBox.Show("Phiếu này đã được xử lý, không thể xử lý lại!", "Thông báo");
                    return;
                }

                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvImports.CurrentRow != null)
            {
                string maPN = dgvImports.CurrentRow.Cells["MaPhieuNhap"].Value.ToString();
                if (txtTongTien.Text != "0")
                {
                    MessageBox.Show("Không thể xóa phiếu nhập đã có hàng hóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                bl.Remove(maPN);
                LoadData();
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvImports.CurrentRow != null)
            {
                string maPhieuNhap = dgvImports.CurrentRow.Cells["MaPhieuNhap"].Value.ToString();
                string trangThaiMoi = cboTrangThai.SelectedItem.ToString();
                if (string.IsNullOrEmpty(maPhieuNhap))
                {
                    MessageBox.Show("Mã phiếu nhập không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (trangThaiMoi == "DaXuLy")
                {
                    // Mở form chi tiết phiếu nhập ở chế độ chỉ xem
                    ImportDetail frm = new ImportDetail(maPhieuNhap, true);
                    frm.ShowDialog();
                }
                else if (trangThaiMoi == "ChuaXuLy")
                {
                    // Mở form chi tiết phiếu nhập
                    ImportDetail frm = new ImportDetail(maPhieuNhap, false);
                    frm.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để xem chi tiết!");
            }
        }

        private void btnReNew(object sender, EventArgs e)
        {
            LoadData();
            txtTimKiem.Clear();

        }

        private void dgvImports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvImports.CurrentRow != null)
            {
                txtMaPN.Text = dgvImports.CurrentRow.Cells["MaPhieuNhap"].Value.ToString();
                txtTongTien.Text = dgvImports.CurrentRow.Cells["TongTien"].Value.ToString();
                cboTrangThai.SelectedItem = dgvImports.CurrentRow.Cells["TrangThai"].Value.ToString();
                txtMaNCC.Text = dgvImports.CurrentRow.Cells["MaNCC"].Value.ToString();
                if (dgvImports.CurrentRow.Cells["NgayNhap"].Value == DBNull.Value)
                {
                    dtpNgayLap.Value = DateTime.Now;
                }
                else
                {
                    dtpNgayLap.Value = Convert.ToDateTime(dgvImports.CurrentRow.Cells["NgayNhap"].Value);
                }
            }
        }
        private void cboNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNCC.SelectedValue != null)
            {
                txtMaNCC.Text = cboNCC.SelectedValue.ToString();
            }
            else
            {
                txtMaNCC.Text = string.Empty;
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            string criteria = cboCriteria.SelectedItem.ToString();

            DateTime? fromDate = null, toDate = null;
            if (criteria == "Ngày lập")
            {
                fromDate = dtpFrom.Value.Date;
                toDate = dtpTo.Value.Date;
            }

            DataTable dt = bl.Search(keyword, criteria, fromDate, toDate);
            dgvImports.DataSource = dt;

            if (dt.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy kết quả phù hợp!");

        }
    }
}
