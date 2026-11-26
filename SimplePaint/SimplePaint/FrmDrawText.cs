using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace SimplePaint
{
    public partial class FrmDrawText : Form
    {
        public FrmDrawText()
        {
            InitializeComponent();
        }

        private void FrmDrawText_Paint(object sender, PaintEventArgs e)
        {
            Font f= new Font("Arial",36,FontStyle.Bold);
            StringFormat format= new StringFormat();
            format.Alignment = StringAlignment.Far;
            e.Graphics.DrawString("HELLO", f, Brushes.Green, ClientRectangle, format);
            //TextureBrush là một lớp dùng để tô màu
            TextureBrush tbs = new TextureBrush(Image.FromFile(Application.StartupPath + @"\cho.jpg"));
            format.Alignment= StringAlignment.Near;
            e.Graphics.DrawString("HELLO",f,tbs, ClientRectangle);
        }
    }
}
