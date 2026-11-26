using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StringProcess
{
    public partial class Form1 : Form
    {
        string strText = "Khoa Công Nghệ Thông Tin, Trường Đại Học Mở TPHCM";
        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            lbTieuDe.Text = "   Chương trình minh họa xử lý chuỗi    ";
            txtS1.Text = strText;
        }

        private void lbC3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Replace: thay chuỗi trong txtS1 bằng chuỗi trong txtS3
            txtS1.Text = txtS1.Text.Replace(txtS2.Text, txtS3.Text);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void lbTieuDe_Click(object sender, EventArgs e)
        {

        }

        private void txtS1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btChen_Click(object sender, EventArgs e)
        {
            //lấy vị trí chèn từ txtViTriChen
            int pos = int.Parse(txtViTriChen.Text);
            //nếu pos<0 hoặc pos> độ dài chuỗi txtS1 thì không chèn
            if (pos < 0||pos>txtS1.Text.Length) return;
            //chèn chuỗi trong txtS2 vào txtS1 tại vị trí pos
            txtS1.Text= txtS1.Text.Insert(pos, txtS2.Text);
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            //if(string.IsNullOrEmpty(txtS2.Text)) return;
            //txtS1.Text= txtS1.Text.Replace(txtS2.Text, "");
            int pos=txtS1.Text.IndexOf(txtS2.Text);
            //trong khi tìm thấy s2 trong s1 thì xóa s2
            while(pos>=0)
            {
                txtS1.Text= txtS1.Text.Remove(pos, txtS2.Text.Length);
                pos= txtS1.Text.IndexOf(txtS2.Text);
            }
        }

        private void btLayChuoiCon_Click(object sender, EventArgs e)
        {
            //lấy vị trí và số ký tự từ txtChonViTri và txtSoKyTu
            int pos =int.Parse(txtChonViTri.Text);
            int numchar = int.Parse(txtSoKyTu.Text);
            //lấy chuỗi con từ txtS1, bắt đầu từ vị trí pos, có độ dài numchar
            //gán chuỗi con vào txtS2
            txtS2.Text=txtS1.Text.Substring(pos, numchar);
        }

        private void btKhoiPhuc_Click(object sender, EventArgs e)
        {
            //gán lại chuỗi ban đầu cho txtS1
            txtS1.Text = strText;
        }

        private void btDaoTu_Click(object sender, EventArgs e)
        {
            //Tạo mảng ký tự token gồm khoảng trắng và tab
            char[] token = {' ', '\t'};
            //tách từ trong s1 vào mảng arr theo các ký tự trong mảng token
            string[] arr=txtS1.Text.Split(token, StringSplitOptions.RemoveEmptyEntries);
            //đảo mảng
            Array.Reverse(arr);
            //nối mảng arr thành chuỗi, các từ cách nhau bởi dấu cách
            txtS1.Text=string.Join(" ", arr);   
        }

        private void btChuanHoa_Click(object sender, EventArgs e)
        {
            //Tạo mảng ký tự token gồm khoảng trắng và tab
            char[] token = { ' ', '\t' };
            //tách từ trong s1 vào mảng arr theo các ký tự trong mảng token
            //StringSplitOptions.RemoveEmptyEntries: bỏ qua các phần tử rỗng
            string[] arr= txtS1.Text.Split(token, StringSplitOptions.RemoveEmptyEntries);
            //duyệt mảng arr
            for (int i=0;i<arr.Length;i++)
            {
                //viết hoa chữ cái đầu, các chữ cái còn lại viết thường
                if (arr[i].Length>0)
                {
                    //ToUpper: viết hoa
                    //Substring: lấy chuỗi con
                    //ToLower: viết thường
                    arr[i]= char.ToUpper(arr[i][0]) + arr[i].Substring(1).ToLower();
                }
            }
            //nối mảng arr thành chuỗi, các từ cách nhau bởi dấu cách
            //gán chuỗi vào txtS1
            //string.Join: nối mảng thành chuỗi
            //các phần tử trong mảng cách nhau bởi dấu cách
            txtS1.Text= string.Join(" ", arr);
        }
    }
}
