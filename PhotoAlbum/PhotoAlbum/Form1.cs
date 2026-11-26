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
using System.Web;
using System.Linq.Expressions;
namespace PhotoAlbum
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitTree();
        }
        private void InitTree()
        {
            string[] drives = Directory.GetLogicalDrives();
            TreeNode node = null;
            foreach (string drive in drives)
            {
                //duyệt từng phần tử (tên ổ đĩa), thêm vào TreeView
                node=new TreeNode(drive);// tạo node mới với tên ổ đĩa
                treefolder.Nodes.Add(node);//add vài treeview
                node.Nodes.Add("Temp");//add một node tam
            }
        }

        private void treefolder_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;//node được chọn
            node.Nodes.Clear();//xóa các node con (node Temp)
            node.ImageIndex = 1;//chuyển sang icon folder mở
            //load danh sách các thư mục con 
            try
            {
                //duyệt qua các thư mục con 
                foreach(string dir in Directory.GetDirectories(node.FullPath))
                {
                    //thêm các thư mục con vao tập nodes của node hiện tại
                    TreeNode n = node.Nodes.Add(Path.GetFileName(dir));
                    n.Nodes.Add("Temp");
                }
            }
            catch { }
            
        }

        private void treefolder_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            e.Node.ImageIndex = 0;
        }

        private void treefolder_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                picView.Image = null;
                string[] arrFiles = Directory.GetFiles(e.Node.FullPath);
                pnThum.Controls.Clear();//xóa tất cả các phần tử trong FlowPanel
                foreach (string file in arrFiles)
                {
                    if(file.ToLower().EndsWith(".jpg")  ||
                       file.ToLower().EndsWith(".gif")  ||
                       file.ToLower().EndsWith(".png")  ||
                       file.ToLower().EndsWith(".bmp")  ||
                       file.ToLower().EndsWith(".jpeg") ||
                       file.ToLower().EndsWith(".ico"))
                       
                    {
                        //tạo động PictureBox
                        PictureBox pic = new PictureBox();
                        //thiết lập các thuộc tính cho pic
                        pic.SizeMode = PictureBoxSizeMode.StretchImage;
                        pic.Image = Image.FromFile(file);
                        pic.Height =pnThum.Height-10;
                        //chiều rộng bằng 5/4 chiều cao
                        pic.Width=pnThum.Height;
                        //con trỏ chuột hình bàn tay khi đi vào picture
                        pic.Cursor = Cursors.Hand;
                        pnThum.Controls.Add(pic);
                        //tạo hàm sự kiện khi click lên pic
                        pic.Click += new EventHandler(pictureBox_Click);
                    }
                       
                }  
                   
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }  
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pic=(PictureBox)sender;
            picView.Image = pic.Image;
            pic.SizeMode = PictureBoxSizeMode.StretchImage;


        }
    }
}
