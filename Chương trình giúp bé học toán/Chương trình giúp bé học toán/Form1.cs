using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chương_trình_giúp_bé_học_toán
{
    public partial class Form1 : Form
    {
        Random rand=new Random();
        string[] arrPhepToan = { "+", "-", "*", "/" };
        int vitri;
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {
            Button bt=(Button) sender;
            textBox1.Text += bt.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "") return;
            textBox1.Text=textBox1.Text.Substring(0,textBox1.Text.Length-1);
        }
        private void taoPhepToan()
        {
            int a = rand.Next(10);
            int b = rand.Next(10);
            vitri =rand.Next(4); 
            lb1.Text=a.ToString();
            lb3.Text=b.ToString();
            lb2.Text = arrPhepToan[vitri];

        }

        private void btTiepTuc_Click(object sender, EventArgs e)
        {
            taoPhepToan();
        }

        private void btXem_Click(object sender, EventArgs e)
        {
            int a=int.Parse(lb1.Text);
            int b=int.Parse(lb3.Text);
            int sochon=int.Parse(textBox1.Text);
            int dapan = 0;
            switch (vitri)
            {
                case 0:
                    dapan = a + b;
                    break;
                case 1:
                    dapan = a - b;
                    break;
                case 2:
                    dapan = a * b;
                    break;
                case 3:
                    dapan =a / b;
                    break;
            }
            if (sochon == dapan)
            {
                lbKetQua.Text = "Đúng rồi!";
            }
            else
            {
                lbKetQua.Text = "Sai rồi! Kết quả là " + dapan.ToString();
            }
        }

        private void lb1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btRong_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "") return;
            textBox1.Text = "-";
        }
    }
}
