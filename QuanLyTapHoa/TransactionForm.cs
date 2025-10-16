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
using BusinessLayer;

namespace QuanLyTapHoa
{
    public partial class TransactionForm : Form
    {
        private string MaNCC;
        private SupplierBL supplierBL = new SupplierBL();
        public TransactionForm(string maNCC)
        {
            InitializeComponent();
            MaNCC = maNCC;
        }
        private void TransactionHistoryForm_Load(object sender, EventArgs e)
        {
            dgvPhieuNhap.DataSource = supplierBL.GetPhieuNhap(MaNCC);
            dgvPhieuXuat.DataSource = supplierBL.GetPhieuXuat(MaNCC);
        }
        private void dgvPhieuNhap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maPhieuNhap = dgvPhieuNhap.Rows[e.RowIndex].Cells["MaPhieuNhap"].Value.ToString();
                ImportDetail importDetailForm = new ImportDetail(maPhieuNhap,true);
                importDetailForm.ShowDialog();
            }
        }

        private void dgvPhieuXuat_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maPhieuXuat = dgvPhieuXuat.Rows[e.RowIndex].Cells["MaPhieuXuat"].Value.ToString();
                ExportDetail exportDetailForm = new ExportDetail(maPhieuXuat, true);
                exportDetailForm.ShowDialog();
            }
        }
    }
}
