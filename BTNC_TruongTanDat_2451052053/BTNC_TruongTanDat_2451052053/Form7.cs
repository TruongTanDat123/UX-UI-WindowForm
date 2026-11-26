using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTNC_TruongTanDat_2451052053
{
    public partial class Form7 : Form    {
        private Random rnd = new Random();

        private double thoiGianChay = 0;
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            // Trạng thái ban đầu khi mới mở Form
            btChay.Enabled = false;
            btChuanBi.Enabled = true;
            lbKetQua.Text = "";
        }

        private void btChuanBi_Click(object sender, EventArgs e)
        {
            // 1. Vô hiệu hóa nút Chuẩn bị, kích hoạt nút Chạy
            btChuanBi.Enabled = false;
            btChay.Enabled = true;

            // 2. Đưa các hình về vạch xuất phát (sát lề trái = 0)
            pbRua.Left = 0;
            pbTho.Left = 0;
            pbCho.Left = 0;

            // 3. Reset thời gian và nhãn kết quả
            thoiGianChay = 0;
            lbThoiGianRua.Text = "00";
            lbThoiGianTho.Text = "00";
            lbThoiGianCho.Text = "00";
            lbKetQua.Text = "";
        }

        private void btChay_Click(object sender, EventArgs e)
        {
            // Vô hiệu hóa nút Chạy khi đang đua để tránh bấm đè
            btChay.Enabled = false;

            // Bắt đầu đồng hồ đếm giờ và cho thú chạy
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Tăng thời gian (Interval là 100ms = 0.1s)
            thoiGianChay += 0.1;

            // Di chuyển thú sang phải với khoảng cách ngẫu nhiên từ 2 đến 15 pixel
            pbRua.Left += rnd.Next(2, 16);
            pbTho.Left += rnd.Next(2, 16);
            pbCho.Left += rnd.Next(2, 16);

            // Xác định vạch đích dựa vào chiều rộng của Panel chứa thú
            int vachDich = pbRua.Parent.Width;

            bool daCoNguoiThang = false;
            string tenNguoiThang = "";

            // Kiểm tra xem có thú nào chạm/vượt vạch đích (cạnh phải của hình >= vạch đích)
            if (pbCho.Right >= vachDich)
            {
                daCoNguoiThang = true;
                tenNguoiThang = "Chó";
            }
            else if (pbTho.Right >= vachDich)
            {
                daCoNguoiThang = true;
                tenNguoiThang = "Thỏ";
            }
            else if (pbRua.Right >= vachDich)
            {
                daCoNguoiThang = true;
                tenNguoiThang = "Rùa";
            }

            // Nếu có thú chạm đích -> Kết thúc vòng lặp đua
            if (daCoNguoiThang)
            {
                // 1. Dừng bộ đếm thời gian
                timer1.Stop();

                // 2. Hiển thị thông báo người thắng cuộc
                lbKetQua.Text = tenNguoiThang + " thắng!";
                lbKetQua.ForeColor = Color.Red;

                // 3. Tính toán và hiển thị thời gian dự kiến
                double tgCho = (double)vachDich / pbCho.Right * thoiGianChay;
                double tgTho = (double)vachDich / pbTho.Right * thoiGianChay;
                double tgRua = (double)vachDich / pbRua.Right * thoiGianChay;

                lbThoiGianCho.Text = tgCho.ToString("0.0");
                lbThoiGianTho.Text = tgTho.ToString("0.0");
                lbThoiGianRua.Text = tgRua.ToString("0.0");

                // 4. Kích hoạt lại nút Chuẩn bị
                btChuanBi.Enabled = true;
            }
        }
    }
}
