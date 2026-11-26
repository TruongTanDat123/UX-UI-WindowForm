using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace MoveObject
{
    public partial class Form1 : Form
    {
        int count = 0;
        Point pOld;//biến lưu vị trí nhấn chuột
        Random rand = new Random();
        string[] arrFiles;
        int imgWidth = 90;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Directory.GetFiles

            //Application.StartupPath 
            arrFiles = Directory.GetFiles(Application.StartupPath + @"\logopicture");
            AddPicture();
        }
        private void AddPicture()
        {
            count++;
            //Tạo img với đường link đến folder ảnh, các file ảnh trong folder sẽ tạo thành mảng random 
            Image img = Image.FromFile(arrFiles[rand.Next(arrFiles.Length)]);
            //Tạo pictureBox
            PictureBox pic = new PictureBox();
            pic.Name=count.ToString();
            //Gán ảnh vào pictureBox
            pic.Image = img;
            //Tạo ảnh mặc định về phía góc trên bên trái
            pic.Location = new Point(0, 0);
            //kích thước của ảnh 90px x 90px
            pic.Width= pic.Height=imgWidth;
            //Chế độ hiện thị kéo giãn ảnh cho vừa khung pictureBox
            pic.SizeMode=PictureBoxSizeMode.StretchImage;
            pic.MouseDown += Pic_MouseDown;
            pic.MouseUp += Pic_MouseUp;
            pic.MouseMove += Pic_MouseMove;
            //Đưa ảnh vào Form1.cs
            this.Controls.Add(pic);
            //Sắp xếp lại pnBound
            this.Controls.SetChildIndex(PnBound, this.Controls.Count-1);
        }

        private void Pic_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                //sender cập nhật tham số sự kiện
                PictureBox pic = (PictureBox)sender;
                //
                int dx = e.X - pOld.X;
                int dy = e.Y - pOld.Y;
                pic.Left += dx;
                pic.Top += dy;
            }
        }

        private void Pic_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox pic= (PictureBox)sender; 
            if(PnBound.Bounds.Contains(pic.Bounds))//pictureBox nằm trong pnbound
            {
                PnBound.Controls.Add(pic);
                AddPicture();
            }
        }

        private void Pic_MouseDown(object sender, MouseEventArgs e)
        {
            pOld = e.Location;
        }

        private void From1_KeyDown(object sender, KeyEventArgs e)
        {
            Control[] arrControl = this.Controls.Find(count.ToString(), false);
            PictureBox pic=(PictureBox)arrControl[0];
            switch (e.KeyCode)
            {
                case Keys.Left:
                    if ((pic.Left-10) > 0) pic.Left-=10;
                    break;
                case Keys.Right:
                    if ((pic.Right+10) < ClientRectangle.Width) pic.Left+=10;
                    break;
                case Keys.Up:
                    if((pic.Top-10)>0) pic.Top-=10;
                    break;
                case Keys.Down:
                    if((pic.Bottom +10) < ClientRectangle.Height) pic.Top+=10;  
                    break;
            }
            if(PnBound.Bounds.Contains(pic.Bounds))
            {
                PnBound.Controls.Add(pic);
                AddPicture();
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            //e là tham số sự kiện, chứa thông tin về vị trí chuột khi nhấn
            pOld = e.Location;
        }
        
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                
                PnBound.Left += (e.X - pOld.X);
                PnBound.Top +=(e.Y-pOld.Y);
            }
        }
    }
}
