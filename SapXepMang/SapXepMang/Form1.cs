using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace SapXepMang
{
    public partial class Form1 : Form
    {
        int[] arrInt; //mảng ban đầu
        int[] arrTang;//mảng sắp xếp tăng dần
        int[] arrGiam;//mảng sắp xếp giảm dần
        int[] arrDao;//mảng đảo ngược
        int[] arrChanLe;//mảng chẵn lẻ
        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Xóa nội dung textbox trước khi tạo mới.
            txtSoMangChanLe.Text = "";
            txtSoMangDao.Text = "";
            txtSoMangGiam.Text = "";
            txtSoMangTang.Text = "";
            txtSoMangKhoiTao.Text = "";
            try
            {
                //Int32: kiểu dữ liệu số nguyên có dấu 32 bit
                //Lấy số phần tử từ textbox
                int mang = Int32.Parse(txtSoPT.Text);
                //Tạo mảng số nguyên 
                arrInt = new int[mang];
                //Tạo đối tượng Random để sinh số ngẫu nhiên
                Random rand = new Random();
                //Cho giá trị ngẫu nhiên vào mảng
                for (int i = 0; i < mang; i++)
                {
                    arrInt[i] = rand.Next(0, 100);//chỉ nhận giá trị từ 0 đến 100
                }
                //Hiển thị mảng đã tạo vào mảng khởi tạo
                ShowArray(arrInt, txtSoMangKhoiTao);
            } 
            catch (Exception ex) 
            {
                //Nếu có lỗi thì hiện thông báo
                MessageBox.Show(ex.Message);
            }
        }
        
        //Hàm hiển thị phần tử mảng lên textbox
        private void ShowArray(int[] arr, TextBox textbox)
        {
            //Xóa nội dung textbox trước khi hiển thị
            //Empty: thuộc tính trả về một chuỗi rỗng, có nghĩa là không có ký tự nào trong chuỗi.
            textbox.Text = string.Empty;
            
            for(int i = 0; i < arr.Length; i++)
            {
                textbox.Text += arr[i].ToString() + ",";
            }
            //TrimEnd: loại bỏ ký tự cuối cùng nếu nó là dấu phẩy
            textbox.Text = textbox.Text.TrimEnd(',');
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Sort();
            SortSpecial();
        }

        private void Sort()
        {
            //Hàm sắp xếp mảng tăng, giảm, đảo
            arrTang = new int[arrInt.Length];
            arrGiam = new int[arrInt.Length];
            arrDao = new int[arrInt.Length];
            try
            {
                //Sắp xếp mảng tăng
                Array.Copy(arrInt,arrTang,arrInt.Length);
                //Sort: sắp xếp phần tử trong mảng theo thứ tự tăng dần
                Array.Sort(arrTang);
                ShowArray(arrTang, txtSoMangTang);
                //Sắp xếp mảng giảm bằng cách đảo mảng tăng
                Array.Copy(arrTang, arrGiam,arrInt.Length);
                //Reverse: đảo ngược thứ tự phần tử trong mảng
                Array.Reverse(arrGiam);
                ShowArray(arrGiam, txtSoMangGiam);
                //Đảo mảng ban đầu
                Array.Copy(arrInt, arrDao, arrInt.Length);
                Array.Reverse(arrDao);
                ShowArray(arrDao, txtSoMangDao);
            }
            catch(Exception ex) 
            {
                //Show: Nếu có lỗi thì hiện thông báo
                //ex là biến chứa thông tin về lỗi, bao gồm thông điệp lỗi, loại lỗi, và ngăn xếp gọi hàm tại thời điểm lỗi xảy ra.

                //MesageBox: một lớp trong thư viện Windows Forms của .NET Framework,
                //được sử dụng để hiển thị hộp thoại thông báo cho người dùng.
                //Hộp thoại này có thể chứa thông điệp, tiêu đề, và các nút để người dùng tương tác.
                MessageBox.Show(ex.Message);
            }
        }

        private void SortSpecial()
        {
            //Tách chẵn và lẻ
            //ToList: chuyển một tập hợp IEnumerable thành một List<T>.
            var chan = arrInt.Where(x => x % 2 == 0).ToList();
            var le = arrInt.Where(x => x % 2 != 0).ToList();

            //Sắp xếp: chẵn tăng, lẻ giảm
            chan.Sort();                    // tăng dần
            //CompareTo: so sánh hai đối tượng và trả về một giá trị nguyên cho biết mối quan hệ giữa chúng.
            le.Sort((a, b) => b.CompareTo(a)); // giảm dần

            //Ghép lại: chẵn trước, sau đó là lẻ
            //Concat: nối hai chuỗi hoặc hai tập hợp lại với nhau.
            var ketQua = chan.Concat(le).ToArray();

            ShowArray(ketQua, txtSoMangChanLe);



        }
    }
}
