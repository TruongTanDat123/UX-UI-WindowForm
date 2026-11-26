using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form8_BTNC
{
    public partial class PieChartControl : UserControl
    {
        public List<StockItem> Stocks { get; set; } = new List<StockItem>();
        public PieChartControl()
        {
            InitializeComponent();
            // Chống giật (Flicker) khi vẽ lại đồ thị
            this.DoubleBuffered = true;
        }

        private void PieChartControl_Paint(object sender, PaintEventArgs e)
        {
            if (Stocks == null || Stocks.Count == 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float total = Stocks.Sum(s => s.Price);
            if (total == 0) return;

            // 1. Khung vẽ Pie Chart
            RectangleF pieRect = new RectangleF(20, 20, 300, 300);
            float startAngle = 0;

            // 2. Khung vẽ Legend
            int legendX = 350;
            int legendY = 20;
            Rectangle legendRect = new Rectangle(legendX, legendY, 250, 250);
            g.DrawRectangle(Pens.Black, legendRect);
            g.DrawString("Legend", new Font("Arial", 20, FontStyle.Bold), Brushes.Black, legendX + 10, legendY + 10);

            int currentLegendY = legendY + 60;
            Font fontText = new Font("Arial", 14);
            Font pieFont = new Font("Arial", 9);

            foreach (var stock in Stocks)
            {
                float percent = (stock.Price / total) * 100;
                float sweepAngle = (stock.Price / total) * 360;

                // --- Vẽ Pie Slice ---
                using (Brush brush = new SolidBrush(stock.StockColor))
                {
                    g.FillPie(brush, pieRect.X, pieRect.Y, pieRect.Width, pieRect.Height, startAngle, sweepAngle);
                }
                g.DrawPie(Pens.Black, pieRect.X, pieRect.Y, pieRect.Width, pieRect.Height, startAngle, sweepAngle);

                // --- Vẽ Text phần trăm bên trong Pie ---
                float midAngle = startAngle + sweepAngle / 2;
                // Tính tọa độ điểm để đặt Text (nằm cách tâm một khoảng bán kính * 0.7)
                float r = pieRect.Width / 2;
                float cx = pieRect.X + r;
                float cy = pieRect.Y + r;
                float textR = r * 0.7f;
                float textX = cx + textR * (float)Math.Cos(midAngle * Math.PI / 180);
                float textY = cy + textR * (float)Math.Sin(midAngle * Math.PI / 180);

                // Di chuyển gốc tọa độ và xoay text
                g.TranslateTransform(textX, textY);
                g.RotateTransform(midAngle);
                string pieText = $"{percent:F2}% {stock.Name}";
                SizeF textSize = g.MeasureString(pieText, pieFont);
                g.DrawString(pieText, pieFont, Brushes.Black, -textSize.Width / 2, -textSize.Height / 2);
                g.ResetTransform(); // Trả lại gốc tọa độ mặc định

                // --- Vẽ Legend ---
                Rectangle colorBox = new Rectangle(legendX + 15, currentLegendY, 15, 30);
                using (Brush brush = new SolidBrush(stock.StockColor))
                {
                    g.FillRectangle(brush, colorBox);
                }
                g.DrawRectangle(Pens.Black, colorBox);

                string legendText = $"{stock.Name} - {percent:F2}%";
                g.DrawString(legendText, fontText, Brushes.Black, legendX + 40, currentLegendY + 5);

                currentLegendY += 35;
                startAngle += sweepAngle;
            }
        }
    }
}
