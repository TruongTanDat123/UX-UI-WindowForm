using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class FrmMain : Form
    {
        public static string Tendangnhap="";
        public FrmMain()
        {
            using (var f2 = new FrmDangNhap())
            {
                var result = f2.ShowDialog();
                if (result != DialogResult.OK || string.IsNullOrWhiteSpace(Tendangnhap))
                {
                    Environment.Exit(0);
                    return;
                }
            }
            FrmDangNhap f=new FrmDangNhap();
            f.ShowDialog();
            InitializeComponent();
            dtNgaySinh.Format = DateTimePickerFormat.Custom;
            dtNgaySinh.CustomFormat = "MM/dd/yyyy";
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Fade out effect
            for (double o = 1.0; o > 0.0; o -= 0.05)
            {
                this.Opacity = o;
                Application.DoEvents();
                Thread.Sleep(20);
            }
            this.Opacity = 0;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btThem_Click(object sender, EventArgs e)
        {
            // Thêm nhân viên vào ListView
            if (txtHoTen.Text == "") return;
            // Tạo một ListViewItem mới với tên nhân viên
            ListViewItem item = new ListViewItem(txtHoTen.Text);
            // Thêm ngày sinh và giới tính vào subitems
            item.SubItems.Add(dtNgaySinh.Text);
            // Thêm giới tính vào subitems và đặt hình ảnh tương ứng
            item.SubItems.Add(rdNam.Checked ? "Nam" : "Nữ");
            // Đặt hình ảnh tương ứng với giới tính
            item.ImageIndex = rdNam.Checked ? 0 : 1;
            // Thêm item vào ListView
            listNhanVien.Items.Add(item);
            // Xóa nội dung của TextBox và đặt lại focus
            txtHoTen.Text = "";
            txtHoTen.Focus();
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in listNhanVien.SelectedItems)
            {
                listNhanVien.Items.Remove(item);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }
    }
}
