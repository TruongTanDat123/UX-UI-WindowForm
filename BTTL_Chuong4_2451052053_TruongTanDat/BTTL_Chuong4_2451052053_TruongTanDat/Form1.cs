using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace BTTL_Chuong4_2451052053_TruongTanDat
{
    public partial class Form1 : Form
    {
        string path;// đường dẫn đến thư mục hình
        int diem = 0;// điểm ban đầu = 0
        Random random = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbName.Text = lbName.Text.Substring(1) + lbName.Text.Substring(0, 1);
        }

        private void btDong_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có muốn thoát?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btPlay_Click(object sender, EventArgs e)
        {
            int a=random.Next(1,7);
            int b=random.Next(1,7);
            int c=random.Next(1,7);
            picSo1.Image = Image.FromFile(path + a + ".png");
            picSo2.Image = Image.FromFile(path + b + ".png");
            picSo3.Image = Image.FromFile(path + c + ".png");
            diem = a + b + c;
            lbResult.Text = diem.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            path = Application.StartupPath + @"\Xucxac\";

            picSo1.Image = Image.FromFile(path + "6.png");
            picSo2.Image = Image.FromFile(path + "6.png");
            picSo3.Image = Image.FromFile(path + "6.png");

            // Hiển thị điểm ban đầu = 0
            lbResult.Text = diem.ToString();
        }

    }
}
