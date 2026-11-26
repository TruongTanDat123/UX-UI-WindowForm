using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong2_2451052053_TruongTanDat
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            //Gắn sự kiện cho nút Đóng 
            this.btDong.Click += btDong_Click;
        }

        
        private void btGiai_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txta.Text);
            double b=double.Parse(txtb.Text);
            double c=double.Parse(txtc.Text);
            double delta = b * b - 4 * a * c;
            if(delta < 0)
            {
                lbKetQua.Text = "Phương trình vô nghiệm (delta<0).";
                return;
            }

            //Nếu delta=0 -> nghiệm kép
            if(delta == 0)
            {
                double x = -b / (2 * a);
                lbKetQua.Text = "Phương trình có nghiệm kép: x="+x;
                return;
            }

            //Nếu delta>0 -> hai nghiệm phân biệt
            double sqrt=Math.Sqrt(delta);
            double x1 = (-b + sqrt) / (2 * a);
            double x2= (-b - sqrt) / (2 * a);
            lbKetQua.Text = "Phuong trinh co hai nghiem phan biet: x1 ="+x1+"; x2="+x2;
        }

        private void btDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
