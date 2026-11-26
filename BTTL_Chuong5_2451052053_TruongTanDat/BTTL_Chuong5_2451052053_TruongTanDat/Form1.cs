using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong5_2451052053_TruongTanDat
{
    public partial class Form1 : Form
    {
        // Khai báo biến tốc độ bóng (pixel/mỗi lần lặp Timer)
        private int ballSpeedX = 5;
        private int ballSpeedY = 5;

        // Tốc độ di chuyển của thanh đỡ khi dùng bàn phím
        private int paddleSpeed = 20;

        // Trạng thái game
        private bool isPlaying = false;
        public Form1()
        {
            InitializeComponent();

            // Chống giật (flickering) khi bóng di chuyển liên tục
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Thiết lập vị trí ban đầu
            ResetGame();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // 1. Nhấn 'S' để Start / Stop
            if (e.KeyCode == Keys.S)
            {
                isPlaying = !isPlaying; // Đảo trạng thái

                if (isPlaying)
                    tmrGame.Start();
                else
                    tmrGame.Stop();
            }

            // 2. Nhấn Mũi tên Trái / Phải để di chuyển thanh ngang (chỉ khi đang chơi)
            if (isPlaying)
            {
                if (e.KeyCode == Keys.Left && pnlPaddle.Left > 0)
                {
                    pnlPaddle.Left -= paddleSpeed;
                }
                else if (e.KeyCode == Keys.Right && pnlPaddle.Right < this.ClientSize.Width)
                {
                    pnlPaddle.Left += paddleSpeed;
                }
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            // Chỉ cho phép chuột điều khiển khi game đang chạy
            if (isPlaying)
            {
                // Canh giữa thanh ngang theo vị trí chuột (X)
                int newX = e.X - (pnlPaddle.Width / 2);

                // Giới hạn không cho thanh ngang vượt ra ngoài lề trái/phải của Form
                if (newX < 0) newX = 0;
                if (newX + pnlPaddle.Width > this.ClientSize.Width)
                    newX = this.ClientSize.Width - pnlPaddle.Width;

                pnlPaddle.Left = newX;
            }
        }

        private void tmrGame_Tick(object sender, EventArgs e)
        {
            // Cập nhật vị trí bóng
            picBall.Left += ballSpeedX;
            picBall.Top += ballSpeedY;

            // 1. Va chạm với 2 bên tường (Trái / Phải)
            if (picBall.Left <= 0 || picBall.Right >= this.ClientSize.Width)
            {
                ballSpeedX = -ballSpeedX; // Đảo chiều trục X
            }

            // 2. Va chạm với trần nhà (Trên)
            if (picBall.Top <= 0)
            {
                ballSpeedY = -ballSpeedY; // Đảo chiều trục Y (dội xuống)
            }

            // 3. Va chạm với thanh đỡ (Paddle)
            // Sử dụng hàm IntersectsWith để kiểm tra xem 2 khối hình chữ nhật có đè lên nhau không
            if (picBall.Bounds.IntersectsWith(pnlPaddle.Bounds))
            {
                // Ép bóng nảy lên bằng cách lấy giá trị tuyệt đối âm của Y
                // Tránh kẹt bóng bên trong thanh ngang
                ballSpeedY = -Math.Abs(ballSpeedY);
            }

            // 4. Bóng rơi khỏi màn hình (Thua)
            if (picBall.Bottom >= this.ClientSize.Height)
            {
                tmrGame.Stop();
                isPlaying = false;

                MessageBox.Show("Bóng đã rơi! Nhấn OK để chơi lại.", "Game Over");
                ResetGame();
            }
        }
        private void ResetGame()
        {
            // Đưa thanh ngang về giữa dưới cùng
            pnlPaddle.Left = (this.ClientSize.Width - pnlPaddle.Width) / 2;
            pnlPaddle.Top = this.ClientSize.Height - pnlPaddle.Height - 10;

            // Đưa bóng về giữa màn hình
            picBall.Left = (this.ClientSize.Width - picBall.Width) / 2;
            picBall.Top = this.ClientSize.Height / 3;

            // Reset hướng đi của bóng (đi xuống)
            ballSpeedY = Math.Abs(ballSpeedY);
        }
    }
}
