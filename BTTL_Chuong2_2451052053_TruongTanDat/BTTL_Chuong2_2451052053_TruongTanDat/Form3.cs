using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong2_2451052053_TruongTanDat
{
    public partial class Form3 : Form
    {
        //Biến lưu điểm 
        private int score;
        Random rand = new Random();
        public Form3()
        {
            InitializeComponent();

            //hiện thi ban đầu (ba số = 0, điểm = 0)
            score = 0;
            lb1.Text = "0";
            lb2.Text = "0"; 
            lb3.Text = "0";
            lbKetQua.Text = score.ToString();
        }

        private void btPlay_Click(object sender, EventArgs e)
        {
            int so1 = rand.Next(1, 3);
            int so2 = rand.Next(1, 3);
            int so3 = rand.Next(1, 3);
            lb1.Text = so1.ToString();
            lb2.Text = so2.ToString();
            lb3.Text = so3.ToString();
            //Nếu cả ba bằng nhau công 100, ngược lại trừ 10
            if (so1 == so2 && so2 == so3)
            {
                score += 100;
            }
            else
            {
                score -= 10;
            }
            //Cập nhật điểm lên giao diện
            lbKetQua.Text = score.ToString();
        }
        private void btExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
