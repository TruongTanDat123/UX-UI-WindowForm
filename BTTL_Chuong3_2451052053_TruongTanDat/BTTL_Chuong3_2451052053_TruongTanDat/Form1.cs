using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong3_2451052053_TruongTanDat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Sự kiện khi bấm nút trên giao diện, KHÔNG dùng hàm Main
        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            try
            {
                // Giả sử bạn lấy dữ liệu từ các TextBox trên form
                // double tamX = double.Parse(txtTamX.Text); 
                // ... (tương tự cho các thông số khác)

                // Khởi tạo trực tiếp bằng số tĩnh để test thử
                Diem tam = new Diem(0, 0);
                Hinhtron ht = new Hinhtron(tam, 5);

                Diem diemTest = new Diem(3, 4);

                // Tính toán và hiển thị ra MessageBox
                string ketQua = $"Chu vi: {ht.TinhChuVi():0.00}\nDiện tích: {ht.TinhDienTich():0.00}\n";

                if (ht.KiemTraDiemThuocHinhTron(diemTest))
                {
                    ketQua += "Điểm thuộc hình tròn!";
                }
                else
                {
                    ketQua += "Điểm nằm ngoài hình tròn!";
                }

                MessageBox.Show(ketQua, "Kết quả");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
