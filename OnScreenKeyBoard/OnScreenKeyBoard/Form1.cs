using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnScreenKeyBoard
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams param = base.CreateParams;
                param.ExStyle |= 0x08000000;
                return param;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{ENTER}");
        }

        private void cbShift2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btBackspace_Click(object sender, EventArgs e)
        {
            SendKeys.Send(" ");
        }

        private void Alphabet(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (cbCap.Checked == true || cbShift1.Checked == true || cbShift2.Checked == true)
            {
                SendKeys.Send((btn.Text).ToUpper());
                cbShift1.Checked =false; 
                cbShift2.Checked = false;
            }
            else
            {
                SendKeys.Send((btn.Text).ToLower());
            }
        }
    }
}
