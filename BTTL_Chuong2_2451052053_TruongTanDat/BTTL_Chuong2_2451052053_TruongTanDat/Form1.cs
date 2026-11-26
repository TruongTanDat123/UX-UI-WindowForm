using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong2_2451052053_TruongTanDat
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btASCII_Click(object sender, EventArgs e)
        {
            string input = txtASCII.Text.Trim();
            if (!int.TryParse(input, out int code) || code < 0 || code > 255)
            {
                MessageBox.Show("Mã ASCII không hợp lệ. Vui lòng nhập số nguyên trong khoảng 0 - 255.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lbASCII.Text = string.Empty;
                return;
            }

            char ch = (char)code;
            lbASCII.Text = ch.ToString();
        }

        private void btKyTu_Click(object sender, EventArgs e)
        {
            string input = txtKyTu.Text;
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập ít nhất một ký tự.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lbKyTu.Text = string.Empty;
                return;
            }

            char ch = input[0];
            int code = (int)ch;
            lbKyTu.Text = code.ToString();
        }
    }
}
