using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BTNC_TruongTanDat_2451052053
{
    public partial class Form1 : Form
    {
        // Nút đầu tiên được người chơi chọn (chưa khớp)
        private Button firstClicked = null;
        // Nút thứ hai được người chơi chọn (chưa khớp)
        private Button secondClicked = null;
        // Timer dùng để chờ rồi ẩn lại hai ô khi không khớp
        private Timer revealTimer;
        // Dùng để hoán vị ngẫu nhiên vị trí ảnh
        private Random rand = new Random();
        // Đếm số ô đã khớp (mỗi lần khớp tăng 2)
        private int matchesFound = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        // Thiết lập trò chơi: gán đôi ảnh cho 16 nút, xáo trộn, và thiết lập timer
        private void InitializeGame()
        {
            // Danh sách 16 nút trên form
            var buttons = new List<Button>
            {
                button1, button2, button3, button4,
                button5, button6, button7, button8,
                button9, button10, button11, button12,
                button13, button14, button15, button16
            };

            int buttonCount = buttons.Count;
            int pairsNeeded = buttonCount / 2;

            // Kiểm tra số ảnh trong imageList1 có đủ cho số cặp hay không
            if (imageList1.Images.Count < pairsNeeded)
            {
                MessageBox.Show("Không đủ ảnh trong ImageList. Cần ít nhất " + pairsNeeded + " ảnh khác nhau.", "Lỗi cấu hình", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            // Tạo danh sách chỉ số ảnh (mỗi ảnh xuất hiện hai lần), chỉ dùng đúng số cặp cần thiết
            var icons = new List<int>();
            for (int i = 0; i < pairsNeeded; i++)
            {
                icons.Add(i);
                icons.Add(i);
            }

            // Xáo danh sách ảnh bằng thuật toán Fisher-Yates
            for (int i = icons.Count - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                int tmp = icons[i];
                icons[i] = icons[j];
                icons[j] = tmp;
            }

            // Gán ảnh (thực tế chỉ lưu chỉ số ảnh vào Tag) và đặt giao diện ban đầu rỗng
            for (int i = 0; i < buttons.Count; i++)
            {
                var btn = buttons[i];
                btn.Tag = icons[i]; // lưu chỉ số ảnh vào Tag để so sánh sau này
                btn.BackgroundImage = null; // ban đầu không hiển thị ảnh
                btn.Enabled = true; // bật lại nút (trong trường hợp restart)

                // Đăng ký sự kiện Click cho nút (loại bỏ trước để tránh trùng)
                btn.Click -= button1_Click;
                btn.Click += button1_Click;
            }

            // Tạo timer dùng để ẩn hai ô khi không khớp
            revealTimer = new Timer();
            revealTimer.Interval = 700; // 700 ms trước khi ẩn lại
            revealTimer.Tick += RevealTimer_Tick;

            matchesFound = 0;
            firstClicked = null;
            secondClicked = null;

            // Đảm bảo giao diện được vẽ lại
            this.Refresh();
        }

        // Xử lý khi người dùng click vào bất kỳ ô nào
        private void button1_Click(object sender, EventArgs e)
        {
            if (!(sender is Button clickedButton))
                return;

            // Nếu timer đang chạy (đang chờ ẩn hai ô) thì bỏ qua click
            if (revealTimer != null && revealTimer.Enabled)
                return;

            // Nếu ô đã bị vô hiệu hoá (đã khớp trước đó) thì bỏ qua
            if (!clickedButton.Enabled)
                return;

            // Nếu người dùng click cùng một ô hai lần thì bỏ qua
            if (firstClicked == clickedButton)
                return;

            // Hiện ảnh của ô được click (lấy chỉ số từ Tag)
            int imageIndex = (int)clickedButton.Tag;
            clickedButton.BackgroundImage = imageList1.Images[imageIndex];
            clickedButton.BackgroundImageLayout = ImageLayout.Stretch;

            // Nếu chưa có ô đầu tiên thì lưu nó và đợi ô thứ hai
            if (firstClicked == null)
            {
                firstClicked = clickedButton;
                return;
            }

            // Đây là ô thứ hai người chơi chọn
            secondClicked = clickedButton;

            // So sánh hai Tag (chỉ số ảnh)
            if ((int)firstClicked.Tag == (int)secondClicked.Tag)
            {
                // Nếu giống nhau: giữ mở hai ô và vô hiệu hoá để không thể click nữa
                firstClicked.Enabled = false;
                secondClicked.Enabled = false;

                matchesFound += 2; // tăng số ô đã khớp

                // Reset lựa chọn để tiếp tục
                firstClicked = null;
                secondClicked = null;

                // Nếu tất cả các ô đã mở (khớp hết), kết thúc chương trình
                // Dùng matchesFound == tổng số nút để đảm bảo chính xác
                if (matchesFound == 16 || matchesFound == GetTotalButtonCount())
                {
                    MessageBox.Show("Tất cả các hình đã được mở. Chương trình sẽ kết thúc.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Application.Exit();
                }
            }
            else
            {
                // Nếu khác nhau: bắt đầu timer để chờ rồi ẩn lại hai ô
                if (revealTimer != null)
                    revealTimer.Start();
            }
        }

        // Xử lý khi timer kết thúc: ẩn hai ô không khớp
        private void RevealTimer_Tick(object sender, EventArgs e)
        {
            if (revealTimer != null)
                revealTimer.Stop();

            if (firstClicked != null)
                firstClicked.BackgroundImage = null;
            if (secondClicked != null)
                secondClicked.BackgroundImage = null;

            // Reset lựa chọn để tiếp tục chơi
            firstClicked = null;
            secondClicked = null;
        }

        // Lấy tổng số Button trong layout (dùng khi kiểm tra kết thúc)
        private int GetTotalButtonCount()
        {
            return 16; // cố định theo form hiện tại; nếu thay đổi layout, cập nhật lại
        }
    }
}