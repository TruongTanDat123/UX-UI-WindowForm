using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhepToanPhanSo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btCong_Click(object sender, EventArgs e)
        {
            //phương thức khởi tạo có tham số
            PhanSo p1 = new PhanSo(int.Parse(txtTuSo1.Text),int.Parse(txtMauSo1.Text));

            PhanSo p2 = new PhanSo(int.Parse(txtTuSo2.Text),int.Parse(txtMauSo2.Text));

            PhanSo kq = p1.Cong(p2);

            txtTuSo3.Text= kq.Tuso.ToString();
            txtMauSo3.Text = kq.Mauso.ToString();

        }

        private void btTru_Click(object sender, EventArgs e)
        {
            PhanSo p1= new PhanSo(int.Parse(txtTuSo1.Text), int.Parse(txtMauSo1.Text));

            PhanSo p2 = new PhanSo(int.Parse(txtTuSo2.Text), int.Parse(txtMauSo2.Text));

            PhanSo kq = p1.Tru(p2);

            txtTuSo3.Text = kq.Tuso.ToString();
            txtMauSo3.Text = kq.Mauso.ToString();
        }

        private void btNhan_Click(object sender, EventArgs e)
        {
            PhanSo p1 = new PhanSo(int.Parse(txtTuSo1.Text), int.Parse(txtMauSo1.Text));
            PhanSo p2= new PhanSo(int.Parse(txtTuSo2.Text), int.Parse(txtMauSo2.Text));
            PhanSo kq=p1.Nhan(p2);
            txtTuSo3.Text = kq.Tuso.ToString();
            txtMauSo3.Text = kq.Mauso.ToString();
        }

        private void btChia_Click(object sender, EventArgs e)
        {
            PhanSo p1 = new PhanSo(int.Parse(txtTuSo1.Text), int.Parse(txtMauSo1.Text));
            PhanSo p2 = new PhanSo(int.Parse(txtTuSo2.Text), int.Parse(txtMauSo2.Text));
            PhanSo kq = p1.Chia(p2);
            txtTuSo3.Text = kq.Tuso.ToString();
            txtMauSo3.Text = kq.Mauso.ToString();
        }
    }
}
