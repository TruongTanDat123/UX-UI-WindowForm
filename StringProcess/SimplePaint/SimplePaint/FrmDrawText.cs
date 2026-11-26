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
            Font f = new Font("Arial", 36, FontStyle.Bold);
            StringFormat format=new StringFormat();
            format.Alignment = StringAlignment.Far; 
            e.Graphics.DrawString("HELLO", f, Brushes.Green, ClientRectangle, format);
            format.LineAlignment = StringAlignment.Far;
            TextureBrush tbr = new TextureBrush(Image.FromFile(Application.StartupPath + @"\hoa.jbg"));
            e.Graphics.DrawString("HELLO", f, tbr, ClientRectangle);
        }
    }
}
