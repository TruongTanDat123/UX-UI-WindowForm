using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTNC_TruongTanDat_2451052053
{
    public partial class FrmWelcome : Form
    {
        int demNguoc = 10; // Số đếm bắt đầu từ 10
        public FrmWelcome()
        {
            InitializeComponent();
        }

        private void FrmWelcome_Load(object sender, EventArgs e)
        {
            // Căn giữa màn hình
            this.StartPosition = FormStartPosition.CenterScreen;

            // Không có thanh tiêu đề, không viền (full custom)
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(600, 200);

            // Bật double buffering để vẽ mượt
            this.DoubleBuffered = true;

            // Timer đếm ngược mỗi 1 giây
            timer1.Interval = 1000;
            timer1.Enabled = true;
        }

        private void FrmWelcome_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // --- Vẽ nền gradient: đỏ → vàng → cam (trái sang phải) ---
            LinearGradientBrush brushNen = new LinearGradientBrush(
                new Point(0, 0),
                new Point(w, h),
                Color.Red,    // Màu bắt đầu (góc trái trên)
                Color.Yellow  // Màu kết thúc (góc phải dưới)
            );
            g.FillRectangle(brushNen, 0, 0, w, h);
            brushNen.Dispose();

            // --- Vẽ chữ MSSV - Họ tên (font lớn, đậm, nghiêng, màu xanh lá) ---
            Font fontChu = new Font("Arial", 36, FontStyle.Bold | FontStyle.Italic);
            string chuHiTen = "2451052053_TruongTanDat"; // ← Thay MSSV và họ tên của bạn

            // Đo kích thước chuỗi để căn giữa
            SizeF kichThuocChu = g.MeasureString(chuHiTen, fontChu);
            float posX = (w - kichThuocChu.Width) / 2;
            float posY = (h - kichThuocChu.Height) / 2 - 20;

            // Vẽ chữ với màu xanh lá + viền vàng để nổi bật trên nền
            g.DrawString(chuHiTen, fontChu, Brushes.LimeGreen, posX, posY);
            fontChu.Dispose();

            // --- Vẽ số đếm ngược (nhỏ hơn, màu tím, bên dưới chữ họ tên) ---
            Font fontDem = new Font("Arial", 18, FontStyle.Bold);
            string chuDem = demNguoc.ToString();
            SizeF kichThuocDem = g.MeasureString(chuDem, fontDem);
            g.DrawString(chuDem, fontDem, Brushes.Purple,
                (w - kichThuocDem.Width) / 2,
                posY + kichThuocChu.Height + 5);
            fontDem.Dispose();
        }
    

        private void timer1_Tick(object sender, EventArgs e)
        {
            demNguoc--;
            this.Invalidate(); // Vẽ lại để cập nhật số đếm

            if (demNguoc <= 0)
            {
                timer1.Stop();

                // Mở form chính rồi đóng form Welcome
                Form6 Form6 = new Form6();
                Form6.Show();
                this.Close();
            }
        }
    }
}
