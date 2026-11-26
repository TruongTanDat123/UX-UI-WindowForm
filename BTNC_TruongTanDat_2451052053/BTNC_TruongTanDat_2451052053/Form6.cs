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
    public partial class Form6 : Form
    {
        Image anhHien;              // Hình đang hiển thị
        float x, y;                 // Vị trí hình (góc trên trái)
        float dx = 3, dy = 0;       // Chiều di chuyển ban đầu: sang phải
        float tocDo = 3;            // Tốc độ chuyển động
        bool dangChay = false;      // Trạng thái chạy/dừng
        int kichThuocAnh = 100;     // Kích thước hình (pixel)
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Tiêu đề hiển thị MSSV - Họ tên
            this.Text = "12345- Nguyễn Văn A"; // ← Thay thông tin của bạn

            // Căn giữa màn hình
            this.StartPosition = FormStartPosition.CenterScreen;

            // Không cho thay đổi kích thước, không phóng to
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Bật double buffering cho chuyển động mượt
            this.DoubleBuffered = true;

            // Đặt hình ở giữa form ban đầu
            x = this.ClientSize.Width / 2 - kichThuocAnh / 2;
            y = this.ClientSize.Height / 2 - kichThuocAnh / 2;

            // Tải hình mặc định
            try
            {
                anhHien = Image.FromFile(Application.StartupPath + @"\hinh.jpg");
            }
            catch
            {
                // Không có file → tạo hình chữ nhật hồng mặc định
                Bitmap bmp = new Bitmap(kichThuocAnh, kichThuocAnh);
                using (Graphics g = Graphics.FromImage(bmp))
                    g.FillEllipse(Brushes.HotPink, 0, 0, kichThuocAnh - 1, kichThuocAnh - 1);
                anhHien = bmp;
            }

            // Timer điều khiển chuyển động ~50 FPS
            timer1.Interval = 20;
            timer1.Enabled = false;
        }

        private void Form6_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void Form6_Paint(object sender, PaintEventArgs e)
        {
            if (anhHien != null)
                e.Graphics.DrawImage(anhHien, x, y, kichThuocAnh, kichThuocAnh);
        }

        // ============================================================
        // KEYDOWN: Điều khiển bằng bàn phím
        // ============================================================
        private void FrmMain_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                // S: Bật/tắt chuyển động
                case Keys.S:
                    dangChay = !dangChay;
                    timer1.Enabled = dangChay;
                    // Nếu chưa có chiều nào → đặt chiều mặc định sang phải
                    if (dangChay && dx == 0 && dy == 0)
                        dx = tocDo;
                    break;

                // Mũi tên: đổi chiều chuyển động
                case Keys.Left: dx = -tocDo; dy = 0; break;
                case Keys.Right: dx = tocDo; dy = 0; break;
                case Keys.Up: dx = 0; dy = -tocDo; break;
                case Keys.Down: dx = 0; dy = tocDo; break;
            }
        }

        // ============================================================
        // MENU - CHANGE PICTURE: Mở hộp thoại chọn file hình
        // ============================================================
        private void menuChangePicture_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Chọn hình ảnh";
            // Chỉ hiển thị file bitmap, jpg, png
            dlg.Filter = "Bitmap file (*.jpg;*.bmp;*.jpeg;*.png)|*.jpg;*.bmp;*.jpeg;*.png";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    anhHien = Image.FromFile(dlg.FileName);
                    this.Invalidate();
                }
                catch
                {
                    MessageBox.Show("Không thể mở file hình!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void Form6_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (MessageBox.Show("Exit application?", "Warning!",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            x += dx;
            y += dy;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Hình ra khỏi cạnh phải → vào từ cạnh trái
            if (x > w) x = -kichThuocAnh;
            // Hình ra khỏi cạnh trái → vào từ cạnh phải
            if (x + kichThuocAnh < 0) x = w;
            // Hình ra khỏi cạnh dưới → vào từ cạnh trên
            if (y > h) y = -kichThuocAnh;
            // Hình ra khỏi cạnh trên → vào từ cạnh dưới
            if (y + kichThuocAnh < 0) y = h;

            this.Invalidate();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Exit application?", "Warning!",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
