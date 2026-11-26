using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTNC_TruongTanDat_2451052053
{
    public partial class Form2 : Form
    {
        // Khai báo đường dẫn tới thư mục Images trong project (nằm cùng thư mục với file .exe)
        private string imageFolderPath = Path.Combine(Application.StartupPath, "Images");
        public Form2()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Kiểm tra nếu thư mục Images chưa có thì tạo mới
            if (!Directory.Exists(imageFolderPath))
            {
                Directory.CreateDirectory(imageFolderPath);
            }

            LoadImageList();
        }

        // Hàm đọc tất cả file trong thư mục Images và đưa tên vào ListBox
        private void LoadImageList()
        {
            lstImages.Items.Clear();
            string[] files = Directory.GetFiles(imageFolderPath);
            foreach (string file in files)
            {
                // Chỉ lấy tên file và phần mở rộng (ví dụ: ball.bmp)
                lstImages.Items.Add(Path.GetFileName(file));
            }

            // Chọn mặc định item đầu tiên nếu danh sách không rỗng
            if (lstImages.Items.Count > 0)
            {
                lstImages.SelectedIndex = 0;
            }
        }

        private void lstImages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstImages.SelectedIndex == -1) return;

            string selectedFileName = lstImages.SelectedItem.ToString();
            string fullPath = Path.Combine(imageFolderPath, selectedFileName);

            if (File.Exists(fullPath))
            {
                // MẸO QUAN TRỌNG: Load ảnh thông qua FileStream hoặc copy sang Bitmap mới 
                // để không bị lỗi "File đang được sử dụng" (File in use) khi bấm nút Remove.
                if (picViewer.Image != null)
                {
                    picViewer.Image.Dispose(); // Giải phóng ảnh cũ khỏi bộ nhớ
                }

                using (var bmpTemp = new Bitmap(fullPath))
                {
                    picViewer.Image = new Bitmap(bmpTemp);
                }
            }
        }

        private void chkPlay_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPlay.Checked)
            {
                // Bắt đầu trình chiếu, vô hiệu hóa nút Add và Remove theo yêu cầu
                tmrPlay.Start();
                btnAdd.Enabled = false;
                btnRemove.Enabled = false;
            }
            else
            {
                // Dừng trình chiếu, bật lại nút Add và Remove
                tmrPlay.Stop();
                btnAdd.Enabled = true;
                btnRemove.Enabled = true;
            }
        }

        private void tmrPlay_Tick(object sender, EventArgs e)
        {
            if (lstImages.Items.Count == 0) return;

            // Chuyển sang ảnh tiếp theo
            int nextIndex = lstImages.SelectedIndex + 1;

            // Nếu đã đến cuối danh sách thì quay lại ảnh đầu tiên
            if (nextIndex >= lstImages.Items.Count)
            {
                nextIndex = 0;
            }
            lstImages.SelectedIndex = nextIndex;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Lọc chỉ cho phép chọn file hình ảnh
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                ofd.Title = "Chọn hình ảnh để thêm";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string sourceFilePath = ofd.FileName;
                    string fileName = Path.GetFileName(sourceFilePath);
                    string destFilePath = Path.Combine(imageFolderPath, fileName);

                    try
                    {
                        // Copy file vào thư mục Images của project (Ghi đè nếu đã tồn tại)
                        File.Copy(sourceFilePath, destFilePath, true);

                        // Cập nhật lại danh sách ListBox và chọn file vừa thêm
                        LoadImageList();
                        lstImages.SelectedItem = fileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thêm file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstImages.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn một hình để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedFileName = lstImages.SelectedItem.ToString();
            string fullPath = Path.Combine(imageFolderPath, selectedFileName);

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa ảnh '{selectedFileName}' không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // Phải giải phóng ảnh trong PictureBox trước khi xóa file vật lý
                    if (picViewer.Image != null)
                    {
                        picViewer.Image.Dispose();
                        picViewer.Image = null;
                    }

                    // Xóa file vật lý
                    File.Delete(fullPath);

                    // Tải lại danh sách
                    LoadImageList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa file. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
