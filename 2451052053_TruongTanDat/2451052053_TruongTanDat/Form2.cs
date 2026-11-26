using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace _2451052053_TruongTanDat
{
    public partial class Form2 : Form
    {
        ArrayList arrEmp = new ArrayList();
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btInsert_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtName, "Vui lòng nhập tên");
                txtName.Focus();
                return;
            }
            if (txtAge.Text == "")
            {
                errorProvider1.SetError(txtAge, "Vui lòng nhập tuổi");
                txtName.Focus();
                return;
            }
            Empl empl = new Empl(txtName.Text, Int32.Parse(txtAge.Text), txtAddress.Text);
            arrEmp.Add(empl);
            txtName.Text = "";
            txtAge.Text = "";
            txtAddress.Text = "";
            txtName.Focus();
        }
        private void LoadData()
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Empl file|*.emlp";
            if (dlg.ShowDialog() == DialogResult.Cancel) return;
            arrEmp.Clear();
            FileStream stream = null;
            try
            {
                stream = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read);
                BinaryFormatter bf = new BinaryFormatter();
                while (true)
                {
                    Empl em = (Empl)bf.Deserialize(stream);
                    arrEmp.Add(em);
                }
            }
            catch { }
            finally
            {
                stream.Close();
            }
            AddList();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(tabControl1.SelectedIndex == 1)
            {
                AddList();
            }
        }
        private void AddList()
        {
            listView1.Items.Clear();
            foreach (Empl empl in arrEmp)
            {
                ListViewItem item = new ListViewItem(empl.Name);
                item.SubItems.Add(empl.Age.ToString());
                item.SubItems.Add(empl.Address);
                listView1.Items.Add(item);
            }
        }

        private void txtAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadData();
            tabControl1.SelectedIndex = 1;
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Empl file|*.empl|";
            if (dlg.ShowDialog() == DialogResult.Cancel) return;
            FileStream stream = null;
            try
            {
                stream = new FileStream(dlg.FileName, FileMode.Create, File.Write);
                BinaryFormatter bf = new BinaryFormatter();
                foreach (Empl em in arrEmp)
                {
                    bf.Serialize(stream, em);
                }
            }
            catch { }
            finally
            {
                stream.Close();
            }
        }

    }
}
