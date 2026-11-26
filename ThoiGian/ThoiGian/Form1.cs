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


namespace ThoiGian
{
    public partial class Form1 : Form
    {
        private Timer timer;
        private PictureBox pbHours, pbMinutes, pbSeconds;
        private Label lblDate;
        private DateTime lastUpdateDate = DateTime.MinValue;
        private Button btnClose;
        public Form1()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(10, 10, 15);
            this.Size = new Size(960, 520);
            this.Text = "Đồng hồ vòng tròn";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true; // giảm giật khi vẽ
            int spacing = 260;
            int top = 120;

            pbHours = CreateRing(80, top);
            pbMinutes = CreateRing(80 + spacing, top);
            pbSeconds = CreateRing(80 + spacing * 2, top);

            this.Controls.Add(pbHours);
            this.Controls.Add(pbMinutes);
            this.Controls.Add(pbSeconds);

            timer = new Timer { Interval = 200 }; // mượt hơn, 200ms
            timer.Tick += (s, e) =>
            {
                pbHours.Invalidate();
                pbMinutes.Invalidate();
                pbSeconds.Invalidate();
            };
            timer.Start();

            // Cập nhật ngay lần đầu
            this.Invalidate();

            lblDate = new Label
            {
                AutoSize = true,
                ForeColor = Color.FromArgb(170, 170, 190),
                Font = new Font("Segoe UI", 20),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblDate);

            UpdateDateLabel();
            CreateCloseButton();
        }

        private void CreateCloseButton()
        {
            btnClose = new Button
            {
                Size = new Size(36, 36),
                Location = new Point(this.ClientSize.Width - 50, 12),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(180, 180, 180),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),    
                Text = "×",
                Cursor = Cursors.Hand
            };

            // Xóa viền mặc định
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 0, 0); // đỏ nhạt khi hover
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(120, 0, 0);

            // Làm hình tròn
            btnClose.Region = new Region(new Rectangle(0, 0, 36, 36));
            btnClose.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    path.AddEllipse(0, 0, 35, 35);
                    btnClose.Region = new Region(path);
                }
            };

            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(btnClose);
            btnClose.BringToFront();
        }
        private void UpdateDateLabel()
        {
            DateTime now = DateTime.Now;

            string dayOfWeek = now.ToString("dddd");                    // Thursday
            string monthDayYear = now.ToString("MMMM dd, yyyy");        // February 09, 2026

            lblDate.Text = dayOfWeek + "\n" + monthDayYear;

            // Căn giữa chính xác hơn sau khi có text
            lblDate.Left = (this.ClientSize.Width - lblDate.Width) / 2;
        }

        
        private PictureBox CreateRing(int x, int y)
        {
            return new PictureBox
            {
                Location = new Point(x, y),
                Size = new Size(240, 240),
                BackColor = Color.Transparent
            };
        }

        private void DrawRing(PaintEventArgs e, float progress, Color baseColor, int value, string unit)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            int cx = 120, cy = 120;
            int radiusOuter = 110;
            int thickness = 18;

            // Vòng nền mờ
            using (var pen = new Pen(Color.FromArgb(35, 35, 45), thickness))
            {
                g.DrawArc(pen, cx - radiusOuter, cy - radiusOuter, radiusOuter * 2, radiusOuter * 2, -90, 360);
            }

            // Gradient cho phần tiến trình
            using (var path = new GraphicsPath())
            {
                path.AddArc(cx - radiusOuter, cy - radiusOuter, radiusOuter * 2, radiusOuter * 2, -90, progress);
                using (var brush = new PathGradientBrush(path)
                {
                    CenterColor = Color.FromArgb(220, baseColor),
                    SurroundColors = new[] { Color.FromArgb(60, baseColor) }
                })
                {
                    g.FillPath(brush, path);
                }
            }

            // Vẽ nét ngoài glow nhẹ
            using (var penGlow = new Pen(Color.FromArgb(90, baseColor), thickness + 4))
            {
                penGlow.StartCap = LineCap.Round;
                penGlow.EndCap = LineCap.Round;
                g.DrawArc(penGlow, cx - radiusOuter, cy - radiusOuter, radiusOuter * 2, radiusOuter * 2, -90, progress);
            }

            // Dot sáng ở đầu vòng (quả cầu nhỏ)
            float angleRad = (progress - 90) * (float)Math.PI / 180f;
            int dotX = cx + (int)(Math.Cos(angleRad) * radiusOuter);
            int dotY = cy + (int)(Math.Sin(angleRad) * radiusOuter);
            using (var glowBrush = new SolidBrush(Color.FromArgb(180, baseColor)))
            using (var coreBrush = new SolidBrush(baseColor))
            {
                g.FillEllipse(glowBrush, dotX - 14, dotY - 14, 28, 28);
                g.FillEllipse(coreBrush, dotX - 8, dotY - 8, 16, 16);
            }

            // Số lớn ở giữa
            string text = value.ToString("00");
            using (var font = new Font("Segoe UI Variable", 68, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(230, 230, 240)))
            {
                SizeF size = g.MeasureString(text, font);
                g.DrawString(text, font, brush, cx - size.Width / 2, cy - size.Height / 2 - 8);
            }

            // Unit nhỏ bên dưới
            using (var fontUnit = new Font("Segoe UI", 14))
            using (var brushUnit = new SolidBrush(Color.FromArgb(140, 140, 160)))
            {
                g.DrawString(unit.ToUpper(), fontUnit, brushUnit, cx - g.MeasureString(unit, fontUnit).Width / 2, cy + 70);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            DateTime now = DateTime.Now;

            // Vẽ từng vòng trong Paint của từng PictureBox
            if (pbHours != null && pbHours.ClientRectangle.Contains(pbHours.PointToClient(Cursor.Position)))
                pbHours.Invalidate();

            // Thực tế ta vẽ trong sự kiện Paint của PictureBox
        }

        private void PbHours_Paint(object sender, PaintEventArgs e)
        {
            DrawRing(e, DateTime.Now.Hour / 24f * 360f, Color.FromArgb(0, 180, 255), DateTime.Now.Hour, "hours");
        }

        private void PbMinutes_Paint(object sender, PaintEventArgs e)
        {
            DrawRing(e, DateTime.Now.Minute / 60f * 360f, Color.FromArgb(0, 220, 140), DateTime.Now.Minute, "minutes");
        }

        private void PbSeconds_Paint(object sender, PaintEventArgs e)
        {
            DrawRing(e, DateTime.Now.Second / 60f * 360f + DateTime.Now.Millisecond / 1000f * 6f,
                     Color.FromArgb(255, 90, 130), DateTime.Now.Second, "seconds");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            pbHours.Paint += PbHours_Paint;
            pbMinutes.Paint += PbMinutes_Paint;
            pbSeconds.Paint += PbSeconds_Paint;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer?.Stop();
            timer?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
