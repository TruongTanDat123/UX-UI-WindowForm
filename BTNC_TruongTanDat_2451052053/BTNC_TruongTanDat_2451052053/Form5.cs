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
    public partial class Form5 : Form
    {
        Image anhBong;          // Hình ảnh đang hiển thị
        float x, y;             // Vị trí hiện tại của hình (tọa độ góc trên trái)
        float dx = -5, dy = 0;  // Chiều và tốc độ di chuyển (dx âm = sang trái)
        float tocDo = 5;        // Tốc độ chuyển động (tăng/giảm bằng PageUp/Down)
        bool dangChay = false;  // Trạng thái chạy/dừng (ban đầu dừng, nhấn S để chạy)
        int kichThuocAnh = 80;  // Kích thước hình (pixel)

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // Phóng to đầy màn hình, không cho thay đổi kích thước
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Bật double buffering để hình di chuyển mượt, không nhấp nháy
            this.DoubleBuffered = true;

            // Đặt hình ở giữa form ban đầu
            x = this.ClientSize.Width / 2 - kichThuocAnh / 2;
            y = this.ClientSize.Height / 2 - kichThuocAnh / 2;

            // Tải hình bóng mặc định từ thư mục chạy
            try
            {
                anhBong = Image.FromFile(Application.StartupPath + @"\bong.jpg");
            }
            catch
            {
                // Nếu không có file → tạo hình tròn xanh lá mặc định
                Bitmap bmp = new Bitmap(kichThuocAnh, kichThuocAnh);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.Transparent);
                    g.FillEllipse(Brushes.Green, 0, 0, kichThuocAnh - 1, kichThuocAnh - 1);
                }
                anhBong = bmp;
            }

            // Timer điều khiển chuyển động - 20ms = ~50 FPS
            timer1.Interval = 20;
            timer1.Enabled = false; // Chưa chạy ngay, đợi nhấn S
        }

        private void Form5_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // --- Vẽ chữ hướng dẫn phía trên ---
            Font fontChu = new Font("Arial", 18, FontStyle.Bold);
            string chuTren = "Nhấn phím S để chạy/dừng";
            SizeF kichThuocChu = g.MeasureString(chuTren, fontChu);
            // Vẽ chữ màu tím, căn giữa ngang, cách trên 30px
            g.DrawString(chuTren, fontChu, Brushes.Purple,
                (w - kichThuocChu.Width) / 2, 30);

            // --- Vẽ chữ hướng dẫn phía dưới ---
            string chuDuoi = "Nhấn các phím mũi tên để đổi chiều chuyển động";
            SizeF kichThuocDuoi = g.MeasureString(chuDuoi, fontChu);
            // Vẽ chữ màu cam, cách dưới 50px
            g.DrawString(chuDuoi, fontChu, Brushes.OrangeRed,
                (w - kichThuocDuoi.Width) / 2, h - 60);

            // --- Vẽ hình bóng tại vị trí (x, y) ---
            if (anhBong != null)
                g.DrawImage(anhBong, x, y, kichThuocAnh, kichThuocAnh);
        }

        private void Form5_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                // S: Bật/tắt chuyển động
                case Keys.S:
                    dangChay = !dangChay;
                    timer1.Enabled = dangChay;
                    // Khi bắt đầu chạy lần đầu, giữ nguyên chiều ban đầu (sang trái)
                    if (dangChay && dx == 0 && dy == 0)
                        dx = -tocDo;
                    break;

                // Mũi tên TRÁI: di chuyển sang trái
                case Keys.Left:
                    dx = -tocDo; dy = 0;
                    break;

                // Mũi tên PHẢI: di chuyển sang phải
                case Keys.Right:
                    dx = tocDo; dy = 0;
                    break;

                // Mũi tên LÊN: di chuyển lên trên
                case Keys.Up:
                    dx = 0; dy = -tocDo;
                    break;

                // Mũi tên XUỐNG: di chuyển xuống dưới
                case Keys.Down:
                    dx = 0; dy = tocDo;
                    break;

                // PageUp: Tăng tốc độ (tối đa 30)
                case Keys.PageUp:
                    tocDo = Math.Min(tocDo + 2, 30);
                    CapNhatChieuTocDo(); // Cập nhật dx/dy theo tốc độ mới
                    break;

                // PageDown: Giảm tốc độ (tối thiểu 1)
                case Keys.PageDown:
                    tocDo = Math.Max(tocDo - 2, 1);
                    CapNhatChieuTocDo();
                    break;
            }
        }
        private void CapNhatChieuTocDo()
        {
            if (dx != 0) dx = dx > 0 ? tocDo : -tocDo;
            if (dy != 0) dy = dy > 0 ? tocDo : -tocDo;
        }

        private void Form5_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Chỉ hỏi khi người dùng tự đóng (không phải do Application.Exit)
            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true; // Hủy đóng form
                }
            }
        }

        private void menuChangeImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Chọn hình ảnh";
            // Chỉ cho phép chọn file hình ảnh
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.ico|" +
                         "JPEG (*.jpg)|*.jpg;*.jpeg|" +
                         "PNG (*.png)|*.png|" +
                         "BMP (*.bmp)|*.bmp|" +
                         "Tất cả file (*.*)|*.*";
            dlg.FilterIndex = 1; // Mặc định hiển thị filter đầu tiên

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    anhBong = Image.FromFile(dlg.FileName);
                    this.Invalidate(); // Vẽ lại form với hình mới
                }
                catch
                {
                    MessageBox.Show("Không thể mở file hình này!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Cập nhật vị trí
            x += dx;
            y += dy;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Khi hình ra khỏi cạnh phải → xuất hiện từ cạnh trái
            if (x > w) x = -kichThuocAnh;
            // Khi hình ra khỏi cạnh trái → xuất hiện từ cạnh phải
            if (x + kichThuocAnh < 0) x = w;
            // Khi hình ra khỏi cạnh dưới → xuất hiện từ cạnh trên
            if (y > h) y = -kichThuocAnh;
            // Khi hình ra khỏi cạnh trên → xuất hiện từ cạnh dưới
            if (y + kichThuocAnh < 0) y = h;

            // Vẽ lại form
            this.Invalidate();
        }

        private void menuChangeBackgroudColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            dlg.Color = this.BackColor; // Hiển thị màu hiện tại

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                this.BackColor = dlg.Color; // Áp dụng màu nền mới
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
