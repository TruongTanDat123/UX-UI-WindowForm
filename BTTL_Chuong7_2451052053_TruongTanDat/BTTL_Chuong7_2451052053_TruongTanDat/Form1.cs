using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong7_2451052053_TruongTanDat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panelGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Xóa background cũ mỗi khi vẽ lại
            g.Clear(panelGraph.BackColor);

            // 1. Lấy dữ liệu từ các Textbox và lưu vào mảng
            int[] sales_20_Dat = new int[5];
            int.TryParse(txtMonday.Text, out sales_20_Dat[0]);
            int.TryParse(txtTuesday.Text, out sales_20_Dat[1]);
            int.TryParse(txtWednesday.Text, out sales_20_Dat[2]);
            int.TryParse(txtThursday.Text, out sales_20_Dat[3]);
            int.TryParse(txtFriday.Text, out sales_20_Dat[4]);

            // 2. Tìm giá trị lớn nhất để chia tỷ lệ chiều cao biểu đồ cho linh hoạt
            int maxSale_48_Dat = 0;
            foreach (int sale in sales_20_Dat)
            {
                if (sale > maxSale_48_Dat)
                    maxSale_48_Dat = sale;
            }

            // Tránh lỗi chia cho 0 trong trường hợp chưa nhập dữ liệu
            if (maxSale_48_Dat == 0) maxSale_48_Dat = 1;

            // 3. Khởi tạo các thông số kích thước khung vẽ
            int panelHeight = panelGraph.Height;
            int panelWidth = panelGraph.Width;
            int bottomMargin = 20;

            // Chiều cao tối đa của cột (trừ hao lề trên và dưới)
            int maxBarHeight = panelHeight - bottomMargin - 20;
            int barWidth = 45; // Độ rộng của mỗi cột

            // Tính toán khoảng cách (padding) chia đều giữa các cột
            int spacing = (panelWidth - 40 - (5 * barWidth)) / 4;

            // 4. Vẽ đường kẻ ngang (Base line) làm gốc
            int baselineY = panelHeight - bottomMargin;
            g.DrawLine(Pens.Black, 10, baselineY, panelWidth - 10, baselineY);

            // 5. Khai báo mảng màu giống với hình mẫu (Đỏ, Xanh lá, Xanh dương, Vàng, Cyan)
            Brush[] colors_20_Dat = { Brushes.Red, Brushes.Green, Brushes.Blue, Brushes.Yellow, Brushes.Cyan };

            // 6. Xử lý vòng lặp để vẽ 5 cột
            for (int i = 0; i < 5; i++)
            {
                // Tính toán chiều cao tương đối của cột hiện tại so với giá trị lớn nhất
                int barHeight = (int)((double)sales_20_Dat[i] / maxSale_48_Dat * maxBarHeight);

                // Xác định toạ độ X, Y để bắt đầu vẽ khối chữ nhật (vẽ từ góc trên bên trái của cột)
                int x = 20 + i * (barWidth + spacing);
                int y = baselineY - barHeight;

                // Tô màu vẽ khối chữ nhật (cột)
                g.FillRectangle(colors_20_Dat[i], x, y, barWidth, barHeight);
            }
        }

        private void panelGraph_Click(object sender, EventArgs e)
        {// Yêu cầu panelGraph vẽ lại toàn bộ nội dung
            panelGraph.Invalidate();

        }
    }
}
