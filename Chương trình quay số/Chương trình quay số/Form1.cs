using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chương_trình_quay_số
{
    public partial class Form1 : Form
    {
        Random rand = new Random();
        int diem = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int so1 = rand.Next(1, 7);
            int so2 = rand.Next(1, 7);
            int so3 = rand.Next(1, 7);
            label1.Text = so1.ToString();
            label2.Text = so2.ToString();
            label3.Text = so3.ToString();
            if (radioButton1.Checked)
            {
                if ((so1 + so2 + so3) <= 10)
                    diem += 10;
                else
                    diem -= 10;
            }
            else
            {
                if ((so1 + so2 + so3) <= 10)
                    diem -= 100;
                else
                    diem += 100;
            }
            labelDiem.Text= diem.ToString();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
