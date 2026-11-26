using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanVien
{
    public partial class FrmDangNhap : Form
    {
        private int _attempts = 0;
        private int MaxAttempts = 5;
        public FrmDangNhap()
        {
            InitializeComponent();

            this.AcceptButton = btDangNhap;
            this.CancelButton = btDong;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate username
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Tên đăng nhập không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            // Check password (hard-coded)
            if (txtMatKhau.Text == "admin")
            {
                FrmMain.Tendangnhap = txtTenDangNhap.Text.Trim();
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            // Wrong password
            _attempts++;
            if (_attempts >= MaxAttempts)
            {
                MessageBox.Show("Bạn đã nhập sai quá số lần cho phép. Ứng dụng sẽ đóng.", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void btDong_Click(object sender, EventArgs e)
        {
           this.DialogResult = DialogResult.Cancel;
           this.Close();
        }
    }
}
