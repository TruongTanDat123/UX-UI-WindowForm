using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong6_2451052053_TruongTanDat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Lấy danh sách tất cả các ổ đĩa trên máy tính và đưa vào ComboBox
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                if (drive.IsReady) // Chỉ lấy các ổ đĩa đang sẵn sàng (tránh lỗi ổ CD/USB trống)
                {
                    cboDrives.Items.Add(drive.Name);
                }
            }

            if (cboDrives.Items.Count > 0)
                cboDrives.SelectedIndex = 0; // Chọn sẵn ổ đĩa đầu tiên
        }

        private void cboDrives_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDrive = cboDrives.SelectedItem.ToString();
            LoadDirectory(selectedDrive);
        }
        private void LoadDirectory(string path)
        {
            try
            {
                lvwFiles.Items.Clear(); // Xóa dữ liệu cũ
                lblPath.Text = path;    // Cập nhật nhãn đường dẫn

                DirectoryInfo dirInfo = new DirectoryInfo(path);

                // 1. Lấy danh sách các thư mục con
                DirectoryInfo[] directories = dirInfo.GetDirectories();
                foreach (DirectoryInfo dir in directories)
                {
                    // Tránh các thư mục hệ thống bị ẩn gây lỗi truy cập (Access Denied)
                    if ((dir.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden ||
                        (dir.Attributes & FileAttributes.System) == FileAttributes.System)
                        continue;

                    ListViewItem item = new ListViewItem(dir.Name);
                    item.ImageIndex = 0; // Lấy hình Folder (index 0 trong ImageList)
                    item.SubItems.Add(""); // Thư mục thường không hiện Size ở dạng lưới
                    item.SubItems.Add(dir.LastAccessTime.ToString("MM/dd/yyyy h:mm:ss tt"));

                    // Lưu đường dẫn đầy đủ vào Tag để xài cho sự kiện DoubleClick
                    item.Tag = dir.FullName;

                    lvwFiles.Items.Add(item);
                }

                // 2. Lấy danh sách các tập tin (Files)
                FileInfo[] files = dirInfo.GetFiles();
                foreach (FileInfo file in files)
                {
                    if ((file.Attributes & FileAttributes.Hidden) == FileAttributes.Hidden ||
                        (file.Attributes & FileAttributes.System) == FileAttributes.System)
                        continue;

                    ListViewItem item = new ListViewItem(file.Name);
                    item.ImageIndex = 1; // Lấy hình File (index 1 trong ImageList)

                    // Tính dung lượng file (chuyển sang KB)
                    long fileSizeKB = file.Length / 1024;
                    item.SubItems.Add(fileSizeKB + " KB");
                    item.SubItems.Add(file.LastAccessTime.ToString("MM/dd/yyyy h:mm:ss tt"));

                    item.Tag = file.FullName;

                    lvwFiles.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Bạn không có quyền truy cập vào thư mục này!", "Lỗi bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lvwFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvwFiles.SelectedItems.Count > 0)
            {
                // Lấy đường dẫn đã cất trong thuộc tính Tag
                string path = lvwFiles.SelectedItems[0].Tag.ToString();

                if (Directory.Exists(path))
                {
                    // Nếu nó là thư mục -> Mở thư mục đó ra trên ListView
                    LoadDirectory(path);
                }
                else if (File.Exists(path))
                {
                    // Nếu nó là File -> Gọi hệ điều hành mở file bằng ứng dụng mặc định
                    try
                    {
                        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể mở file này. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void rdoLargeIcon_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoLargeIcon.Checked) lvwFiles.View = View.LargeIcon;
        }

        private void rdoSmallIcon_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoSmallIcon.Checked) lvwFiles.View = View.SmallIcon;
        }

        private void rdoList_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoList.Checked) lvwFiles.View = View.List;
        }

        private void rdoDetails_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoDetails.Checked) lvwFiles.View = View.Details;
        }

        private void rdoTile_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTile.Checked) lvwFiles.View = View.Tile;
        }
    }
}
