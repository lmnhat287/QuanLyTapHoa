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
    public partial class HomeForm : Form
    {
        private int marqueeX;
        public HomeForm()
        {
            InitializeComponent();
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            // Label User
            lblUser.ForeColor = Color.Chocolate;
            lblUser.Text = "Xin chào người dùng "; 

            // Label Time
            lblTime.ForeColor = Color.Blue;
            timer1.Interval = 1000;
            timer1.Tick += TimerTime_Tick;
            timer1.Start();

            // Label Marquee
            lblMarquee.Text = "Chào mừng đến với Phần mềm Quản lý Cửa Hàng Tạp Hóa";
            lblMarquee.ForeColor = Color.DarkRed;
            lblMarquee.AutoSize = false; // Sửa lại thành false
            lblMarquee.Dock = DockStyle.None; // Sửa lại thành None
            lblMarquee.Height = 30; // Đặt chiều cao cố định
            lblMarquee.Width = 600; // Đặt chiều rộng cố định (có thể điều chỉnh)
            lblMarquee.Location = new Point(this.Width, this.ClientSize.Height - lblMarquee.Height);

            marqueeX = this.Width;
            timerMarquee.Interval = 30; // tốc độ chạy
            timerMarquee.Tick += TimerMarquee_Tick;
            timerMarquee.Start();
        }

        private void TimerTime_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
        }

        private void TimerMarquee_Tick(object sender, EventArgs e)
        {
            marqueeX -= 2;
            lblMarquee.Location = new Point(marqueeX, this.ClientSize.Height - lblMarquee.Height);

            if (marqueeX + lblMarquee.Width < 0)
            {
                marqueeX = this.Width;
            }
        }
    }
}
