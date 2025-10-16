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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace QuanLyTapHoa
{
    public partial class LoginForm : Form
    {
        private readonly LoginBL _loginBL = new LoginBL();
        public string LoggedInAccount { get; private set; }
        public LoginForm()
        {
            InitializeComponent();
            
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; // thoát ứng dụng
            this.Close();
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (_loginBL.Login(username, password))
            {
                LoggedInAccount = username;
                this.DialogResult = DialogResult.OK; // đăng nhập thành công
                this.Close();
            }
            else
            {
                txtPassword.Clear();
                txtUsername.Focus();
                MessageBox.Show("Sai tài khoản hoặc mật khẩu.");
            }

        }

        private void btnPWreset_Click(object sender, EventArgs e)
        {
            using (var changePWForm = new ChangePWForm())
            {
                changePWForm.ShowDialog(this);
            }
        }
    }
}
