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

namespace QuanLyTapHoa
{
    public partial class ExportForm : Form
    {
        private BusinessLayer.ExportBL bl = new ExportBL();
        public ExportForm()
        {
            InitializeComponent();
        }

        private void ExportForm_Load(object sender, EventArgs e)
        {
            LoadData();
            cboCriteria.Items.AddRange(new string[] {
                "Mã phiếu xuất",
                "Mã nhà cung cấp",
                "Ngày lập",
                "Trạng thái",
                "Tổng tiền"
            });
            cboCriteria.SelectedIndex = 0;
        }

        private void LoadData()
        {
            dgvExports.DataSource = bl.GetAll();
            LoadComboBoxNCC();
        }

        private void LoadComboBoxNCC()
        {
            SupplierBL nccBL = new SupplierBL();
            cboNCC.DataSource = nccBL.GetAllSuppliers(); // trả về DataTable hoặc List<NhaCungCap>
            cboNCC.DisplayMember = "TenNCC";
            cboNCC.ValueMember = "MaNCC";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                bl.Add(txtMaPX.Text, dtpNgayLap.Value,
                       0, cboTrangThai.Text, txtMaNCC.Text);
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string trangThaiMoi = cboTrangThai.SelectedItem.ToString();
            string maPhieuXuat = txtMaPX.Text.Trim();
            try
            {
                string trangThaiCu = bl.GetTrangThai(maPhieuXuat);

                if (trangThaiMoi == "DaXuLy" && trangThaiCu == "ChuaXuLy")
                {
                    DialogResult dr = MessageBox.Show(
                        "Sau khi xử lý, hàng hóa sẽ được xuất ra khỏi kho. Tiếp tục?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (dr == DialogResult.Yes)
                    {
                        bl.AdjustTrangThai(maPhieuXuat, trangThaiMoi);
                        bl.Edit(txtMaPX.Text, dtpNgayLap.Value,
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
            if (dgvExports.CurrentRow != null)
            {
                string maPN = dgvExports.CurrentRow.Cells["MaPhieuXuat"].Value.ToString();
                if (txtTongTien.Text != "0")
                {
                    MessageBox.Show("Không thể xóa phiếu xuất đã có hàng hóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                bl.Remove(maPN);
                LoadData();
            }
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvExports.CurrentRow != null)
            {
                string maPhieuNhap = dgvExports.CurrentRow.Cells["MaPhieuXuat"].Value.ToString();
                string trangThaiMoi = cboTrangThai.SelectedItem.ToString();
                if (string.IsNullOrEmpty(maPhieuNhap))
                {
                    MessageBox.Show("Mã phiếu xuất không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (trangThaiMoi == "DaXuLy")
                {
                    // Mở form chi tiết phiếu nhập ở chế độ chỉ xem
                    ExportDetail frm = new ExportDetail(maPhieuNhap, true);
                    frm.ShowDialog();
                }
                else if (trangThaiMoi == "ChuaXuLy")
                {
                    // Mở form chi tiết phiếu nhập
                    ExportDetail frm = new ExportDetail(maPhieuNhap, false);
                    frm.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một phiếu xuất để xem chi tiết!");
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
        private void btnReNew(object sender, EventArgs e)
        {
            LoadData();
            txtTimKiem.Clear();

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
            dgvExports.DataSource = dt;

            if (dt.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy kết quả phù hợp!");

        }

        private void dgvExports_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvExports.CurrentRow != null)
            {
                txtMaPX.Text = dgvExports.CurrentRow.Cells["MaPhieuXuat"].Value.ToString();
                txtTongTien.Text = dgvExports.CurrentRow.Cells["TongTien"].Value.ToString();
                cboTrangThai.SelectedItem = dgvExports.CurrentRow.Cells["TrangThai"].Value.ToString();
                txtMaNCC.Text = dgvExports.CurrentRow.Cells["MaNCC"].Value.ToString();
                if (dgvExports.CurrentRow.Cells["NgayXuat"].Value == DBNull.Value)
                {
                    dtpNgayLap.Value = DateTime.Now;
                }
                else
                {
                    dtpNgayLap.Value = Convert.ToDateTime(dgvExports.CurrentRow.Cells["NgayXuat"].Value);
                }
            }
        }
    }
}
