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
    public partial class MainForm : Form
    {
        private Account currentUser;
        public MainForm()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Show();
            Enabled = false;
            using (LoginForm loginForm = new LoginForm())
            {
                DialogResult result = loginForm.ShowDialog(this);

                if (result == DialogResult.OK)
                {
                    // lấy username từ LoginForm
                    string username = loginForm.LoggedInAccount;
                    currentUser = new Account(username, "");
                    MessageBox.Show($"Xin chào {currentUser.Username}");
                    Enabled = true;
                }
                else if (result == DialogResult.Cancel)
                {
                    Application.Exit();
                    return;
                }
            }
            OpenChildForm(new HomeForm());
        }
        
        private void OpenChildForm(Form childForm)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == childForm.GetType())
                {
                    f.Activate();
                    return;
                }
            }
            childForm.MdiParent = this;
            childForm.WindowState = FormWindowState.Maximized;
            childForm.Show();
        }

        private void menuNhaCC_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SupplierForm());
        }

        private void menuTrangChu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HomeForm());
        }

        private void menuSanPham_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ProductForm());
        }
        private void hoaDonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new OrderForm());
        }

        private void thongkeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new StatisticForm());
        }
        private void thoatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?","Xác nhận thoát", MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void ShowHomeForm(string username)
        {
            HomeForm home = new HomeForm();
            OpenChildForm(new HomeForm());
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            // Xóa thông tin user hiện tại
            currentUser = null;

            // Đóng tất cả child form đang mở (nếu có)
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }

            Enabled = false;

            using (LoginForm loginForm = new LoginForm())
            {
                DialogResult result = loginForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    // lấy username từ LoginForm
                    string username = loginForm.LoggedInAccount;
                    currentUser = new Account(username, "");
                    MessageBox.Show($"Xin chào {currentUser.Username}");
                    Enabled = true;

                    // mở lại trang Home
                    OpenChildForm(new HomeForm());
                }
                else if (result == DialogResult.Cancel)
                {
                    Application.Exit();
                    return;
                }
            }
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ChangePWForm form = new ChangePWForm(currentUser.Username))
            {
                form.ShowDialog();
            }
        }

        private void donNhapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ImportForm());
        }

        private void donXuatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ExportForm());
        }
    }
}
