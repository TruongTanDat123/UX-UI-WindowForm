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
    public partial class UpdateForm : Form
    {
        public double NewPrice { get; private set; }

        public UpdateForm(string stockName, double currentPrice)
        {
            InitializeComponent();
            txtName.Text = stockName;
            txtPrice.Text = currentPrice.ToString();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtPrice.Text, out double price) && price > 0)
            {
                NewPrice = price;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập giá trị số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
