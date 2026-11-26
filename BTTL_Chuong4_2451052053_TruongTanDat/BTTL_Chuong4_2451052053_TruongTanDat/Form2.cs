using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong4_2451052053_TruongTanDat
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lấy tên màu từ ComboBox và chuyển thành Color
            // Color.FromName() nhận tên màu dạng string (ví dụ: "Cyan", "Yellow")
            string tenMau = cboColor.SelectedItem.ToString();
            listRight.BackColor = Color.FromName(tenMau);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Cho phép listbox trái chọn nhiều phần tử
            listLeft.SelectionMode = SelectionMode.MultiExtended;

            // Listbox phải chỉ chọn được 1 phần tử
            listRight.SelectionMode = SelectionMode.One;

            // Thêm các màu vào ComboBox
            cboColor.Items.AddRange(new string[]
            {
                "Cyan", "Yellow", "LightGreen", "Pink", "Orange", "White"
            });
            cboColor.SelectedIndex = 0; // Mặc định chọn Cyan

            // Đặt màu nền ban đầu cho listbox phải
            listRight.BackColor = Color.Cyan;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            // Kiểm tra TextBox không được rỗng
            if (txtInput.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập một chuỗi!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm chuỗi vào listbox bên trái
            listLeft.Items.Add(txtInput.Text.Trim());

            // Xóa trắng TextBox sau khi thêm
            txtInput.Text = "";
            txtInput.Focus(); // Đưa con trỏ về TextBox để nhập tiếp
        }

        private void btnMoveRight_Click(object sender, EventArgs e)
        {
            // Kiểm tra có phần tử nào được chọn không
            if (listLeft.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một phần tử!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lưu các phần tử được chọn vào mảng tạm
            // (không thể xóa trực tiếp trong vòng lặp foreach vì sẽ gây lỗi)
            object[] selected = new object[listLeft.SelectedItems.Count];
            listLeft.SelectedItems.CopyTo(selected, 0);

            // Chuyển từng phần tử sang listbox phải rồi xóa khỏi listbox trái
            foreach (object item in selected)
            {
                listRight.Items.Add(item);   // Thêm vào bên phải
                listLeft.Items.Remove(item); // Xóa khỏi bên trái
            }
        }

        private void btnMoveLeft_Click(object sender, EventArgs e)
        {
            // Kiểm tra có phần tử nào được chọn không
            if (listRight.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một phần tử!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lưu phần tử được chọn
            object selected = listRight.SelectedItem;

            // Chuyển sang listbox trái rồi xóa khỏi listbox phải
            listLeft.Items.Add(selected);
            listRight.Items.Remove(selected);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Xóa các phần tử được chọn ở listbox TRÁI
            if (listLeft.SelectedItems.Count > 0)
            {
                object[] selectedLeft = new object[listLeft.SelectedItems.Count];
                listLeft.SelectedItems.CopyTo(selectedLeft, 0);
                foreach (object item in selectedLeft)
                    listLeft.Items.Remove(item);
            }

            // Xóa phần tử được chọn ở listbox PHẢI
            if (listRight.SelectedItem != null)
            {
                listRight.Items.Remove(listRight.SelectedItem);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            listLeft.Items.Clear();  // Xóa hết listbox trái
            listRight.Items.Clear(); // Xóa hết listbox phải
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close(); //Đóng form hiện tại
        }
    }
}
