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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace QuanLyTapHoa
{
    public partial class ChangePWForm : Form
    {
        private readonly ChangePW_BL _changePW_BL = new ChangePW_BL();
        private string _username;
        public ChangePWForm(string username)
        {
            InitializeComponent();
            _username = username;
            txtUsername.Text = username;
            txtUsername.ReadOnly = true;
        }

        public ChangePWForm()
        {
            InitializeComponent();
            txtUsername.ReadOnly = false; // cho phép nhập
        }


        private void btnChangePW_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string oldPass = txtOldPW.Text.Trim();
            string newPass = txtNewPW.Text.Trim();


            if (_changePW_BL.ChangePassword(username, oldPass, newPass))
            {
                MessageBox.Show("Đổi mật khẩu thành công!");
            }
            else
            {
                MessageBox.Show("Mật khẩu cũ không đúng hoặc đổi mật khẩu thất bại!");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
