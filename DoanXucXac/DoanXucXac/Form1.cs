using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoanXucXac
{
    public partial class Form1 : Form
    {
        string pathImg;//đường dẫn đến thư mục Xucxac
        int nChoose;//số người đoán đúng
        int nCount;//số lần quay
        int nWin;//số lần đoán đúng
        int nLose;//số lần đoán sai
        Random rand=new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void Init()
        {
            //application.startupPath trả về đường dẫn đến thư mục chứa file .exe của chương trình

            pathImg = Application.StartupPath + @"\Xucxac\";
            nChoose = 1;
            nCount = nWin = nLose = 0;
            
            picChoose.Image=Image.FromFile(pathImg+"1.bmp");
            picResult.Image = null;
            lbCount.Text = lbWin.Text = lbLose.Text = " ";
            listResult.Items.Clear();
        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lbCount_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void picChoose_Click(object sender, EventArgs e)
        {

        }

        private void bt1_Click(object sender, EventArgs e)
        {
            //sender là đối tượng nào gọi đến sự kiện này, ở đây là button nào
            Button bt = (Button)sender; 
            nChoose=int.Parse(bt.Text);
            
            picChoose.Image = Image.FromFile(pathImg+nChoose.ToString()+".bmp");
        }

        private void Play()
        {
            int n = rand.Next(1, 7);
            picResult.Image = Image.FromFile(pathImg + n.ToString() + ".bmp");
            nCount++;
            string kq;
            if (n == nChoose)
            {
                nWin++;
                kq = "Thắng";
            }
            else
            {
                nLose++;
                kq = "Thua";
            }
            //Cập nhật thống kê
            lbCount.Text = String.Format("Lần đoán: {0}", nCount); ;
            lbWin.Text = String.Format("Lần thắng: {0} ({1:0.00})", nWin, (double)nWin * 100 / nCount);
            lbLose.Text = String.Format("Lần thua: {0} ({1:0.00})", nLose, (double)nLose * 100 / nCount);
            listResult.Items.Add(String.Format("{0}. {1} (Đoán {1} ra {2})",nCount, kq, nChoose, n));
        }
        private void btPlay_Click(object sender, EventArgs e)
        {
            Play();
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter: Play(); break;
                case Keys.Escape: Init(); break;

            }
            return false;
        }

        private void listResult_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
