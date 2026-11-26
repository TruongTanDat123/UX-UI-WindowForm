using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong2_2451052053_TruongTanDat
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            // Hiển thị khởi tạo (có thể để trống hoặc "0")
            txtKetQua.Text = string.Empty;
        }

        // Xử lý nhập ký tự: nối ký tự của nút vào textbox
        private void ButtonInput_Click(object sender, EventArgs e)
        {
            var b = sender as Button;
            if (b == null) return;
            txtKetQua.Text += b.Text;
        }
        //DEL: xóa toàn bộ biểu thức
        private void btDelete_Click(object sender, EventArgs e)
        {
            txtKetQua.Text = string.Empty;
        }
        //R: xóa lùi 1 ký tự
        private void btR_Click(object sender, EventArgs e)
        {
            var s=txtKetQua.Text;
            //
            if (!string.IsNullOrEmpty(s))
            {
                //
                txtKetQua.Text = s.Substring(0, s.Length - 1);
            }
        }

        private void btBang_Click(object sender, EventArgs e)
        {
            // Lấy biểu thức, bỏ khoảng trắng
            string expr = (txtKetQua.Text ?? string.Empty).Replace(" ", "");

            // 1. SỬA LỖI: Bấm dấu "=" nhiều lần. Nếu trong chuỗi đã có dấu "=" rồi thì bỏ qua không tính nữa.
            if (expr.Contains("=")) return;

            // Nếu rỗng -> thông báo
            if (string.IsNullOrEmpty(expr))
            {
                txtKetQua.Text = "Biểu thức không hợp lệ";
                return;
            }

            // Tìm toán tử giữa hai toán hạng; bắt đầu từ i=1 để cho phép số âm ở đầu
            int opIndex = -1;
            char op = '\0';
            for (int i = 1; i < expr.Length; i++)
            {
                char c = expr[i];
                if (c == '+' || c == '*' || c == '/')
                {
                    opIndex = i;
                    op = c;
                    break;
                }
                if (c == '-')
                {
                    // '-' tại vị trí >0 coi là toán tử trừ (không phải dấu âm của số trái)
                    opIndex = i;
                    op = '-';
                    break;
                }
            }

            if (opIndex == -1)
            {
                // Nếu không tìm thấy toán tử (ví dụ người dùng chỉ gõ "5" rồi bấm "=") thì không làm gì cả
                return;
            }

            string leftText = expr.Substring(0, opIndex);
            string rightText = expr.Substring(opIndex + 1);

            if (string.IsNullOrEmpty(leftText) || string.IsNullOrEmpty(rightText))
            {
                txtKetQua.Text = "Biểu thức không hợp lệ";
                return;
            }

            // 2. SỬA LỖI: Dùng TryParse thay vì Parse để bắt lỗi khi chuỗi không phải là số hợp lệ
            double left, right;
            bool isLeftValid = double.TryParse(leftText, NumberStyles.Any, CultureInfo.CurrentCulture, out left);
            bool isRightValid = double.TryParse(rightText, NumberStyles.Any, CultureInfo.CurrentCulture, out right);

            if (!isLeftValid || !isRightValid)
            {
                txtKetQua.Text = "Lỗi: Sai định dạng số";
                return;
            }

            double res = 0;

            // Tính toán theo toán tử
            switch (op)
            {
                case '+':
                    res = left + right;
                    break;
                case '-':
                    res = left - right;
                    break;
                case '*':
                    res = left * right;
                    break;
                case '/':
                    // 3. THÊM: Bắt lỗi chia cho 0 cho an toàn
                    if (right == 0)
                    {
                        txtKetQua.Text = "Lỗi: Không thể chia cho 0";
                        return;
                    }
                    res = left / right;
                    break;
            }

            // Hiển thị kết quả
            txtKetQua.Text = $"{leftText}{op}{rightText}={FormatDouble(res)}";
        }
        // Hiển thị gọn: nếu là số nguyên thì bỏ .0
        private string FormatDouble(double d)
        {
            if (Math.Abs(d - Math.Round(d)) < 1e-12)
                return ((long)Math.Round(d)).ToString();
            return d.ToString("G6", CultureInfo.CurrentCulture);
        }
    }
}
