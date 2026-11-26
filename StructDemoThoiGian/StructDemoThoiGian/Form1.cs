using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StructDemoThoiGian
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        struct ThoiGian
        {
            int gio, phut, giay;

            public ThoiGian(int g, int p, int gi)
            {
                gio = g;
                phut = p;
                giay = gi;
            }

            public int Gio
            {
                get { return gio; }
                set { gio = value; }
            }

            public int Phut
            {
                get { return phut; }
                set { phut = value; }
            }

            public int Giay
            {
                get { return giay; }
                set { giay = value; }
            }
            
            public string HienThiThoiGian()
            {
                Chuanhoa();
                return String.Format("{0:0} : {1:00} : {2:00}", gio, phut, giay);
            }

            public void Chuanhoa() 
            {
                int t = giay / 60;
                giay = giay >= 60 ? giay % 60 : giay;
                phut += t;
                t = phut / 60;
                phut = phut >= 60 ? phut % 60 : phut;
                gio += t;
                gio = gio >= 24 ? gio % 24 : gio;

            }
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ThoiGian t = new ThoiGian(int.Parse(tb1.Text),int.Parse(tb2.Text),int.Parse(tb3.Text));
            lbThoiGian.Text = t.HienThiThoiGian();
        }
    }
}
