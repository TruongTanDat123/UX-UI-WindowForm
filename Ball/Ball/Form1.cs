using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ball
{
    public partial class Ball : Form
    {
        int dx = 5; //độ dời theo phương ngang
        int dy = 7; //độ dời theo phương dọc
        public Ball()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //Nếu quả bóng đụng hai biên ngang thì đổi chiều
            //ClientRectangle là hình chữ nhật bao quanh Form, có các thuộc tính Left, Top, Right, Bottom
            //Width là chiều rộng của hình chữ nhật, Height là chiều cao của hình chữ nhật
            if (pictureBox1.Left < 0 || pictureBox1.Right > ClientRectangle.Width)
                dx = -dx;
            //Nếu quả bóng đụng hai trên và dưới thì đời chiều
            if (pictureBox1.Top < 0 || pictureBox1.Bottom > ClientRectangle.Height)
                dy = -dy;
            pictureBox1.Left += dx;
            pictureBox1.Top += dy;
        }
    }
}
