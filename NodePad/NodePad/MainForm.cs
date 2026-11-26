using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace NodePad
{
    //Lớp chính của form chính ứng dụng NodePad
    public partial class MainForm : Form
    {
        private string currentFilePath;
        private bool isDirty;
        private readonly PrintDocument printDocument;

        //Contrustor: khởi tạo thành phần giao diện 
        public MainForm()
        {
            InitializeComponent();

            // Wire up menu handlers that weren't wired in designer
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            printToolStripMenuItem.Click += printToolStripMenuItem_Click;
            pToolStripMenuItem.Click += pToolStripMenuItem_Click; // print preview
            undoToolStripMenuItem.Click += undoToolStripMenuItem_Click;
            redoToolStripMenuItem.Click += redoToolStripMenuItem_Click;
            seToolStripMenuItem.Click += seToolStripMenuItem_Click;
            txtMain.TextChanged += txtMain_TextChanged;
            this.FormClosing += MainForm_FormClosing;

            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            UpdateTitle();
            UpdateEditMenuItems();
        }

        //Xử lý khi người dùng click vào menu Fille
        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        //Sự kiện New: xóa nội dung trong RichTextBox
        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PromptSaveIfNeeded())
                return;

            txtMain.Clear();
            currentFilePath = null;
            isDirty = false;
            UpdateTitle();
        }

        private void pToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Print preview
            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = printDocument;
                // On some systems the dialog's size can be small by default
                preview.Width = 800;
                preview.Height = 600;
                preview.ShowDialog(this);
            }
        }

        private void seToolStripMenuItem_Click(object sender, EventArgs e)
        {
            txtMain.SelectAll();
        }

        private void nodePadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Day la NotePad cua 2451052053_TruongTanDat", "NotePad", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PromptSaveIfNeeded())
                return;

            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                ofd.DefaultExt = "txt";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        txtMain.Text = File.ReadAllText(ofd.FileName, Encoding.UTF8);
                        currentFilePath = ofd.FileName;
                        isDirty = false;
                        UpdateTitle();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to open file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveAs();
            }
            else
            {
                SaveToPath(currentFilePath);
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            SaveAs();
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var pd = new PrintDialog())
            {
                pd.Document = printDocument;
                if (pd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        printDocument.Print();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Print failed: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (txtMain.CanUndo)
            {
                txtMain.Undo();
                txtMain.ClearUndo(); // Clear the undo stack after applying to keep state consistent
                isDirty = true;
                UpdateTitle();
            }
            UpdateEditMenuItems();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // RichTextBox doesn't expose a direct Redo method that mirrors CanRedo reliably.
            // Attempt to use SelectedText trick for simple scenarios is not necessary here.
            // If a more advanced undo/redo is needed, consider keeping your own stack.
        }

        private void txtMain_TextChanged(object sender, EventArgs e)
        {
            isDirty = true;
            UpdateTitle();
            UpdateEditMenuItems();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!PromptSaveIfNeeded())
            {
                e.Cancel = true;
            }
        }
        private bool PromptSaveIfNeeded()
        {
            if (!isDirty)
                return true;

            var dr = MessageBox.Show("Do you want to save changes to your document?", "Save Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                return SaveAs(); // SaveAs returns true if saved OK
            }
            else if (dr == DialogResult.No)
            {
                return true;
            }
            else // Cancel
            {
                return false;
            }
        }

        private bool SaveAs()
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                sfd.DefaultExt = "txt";
                if (!string.IsNullOrEmpty(currentFilePath))
                    sfd.FileName = Path.GetFileName(currentFilePath);

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    var path = sfd.FileName;
                    // ensure .txt extension if user omitted it and chose txt filter
                    if (Path.GetExtension(path) == string.Empty && sfd.FilterIndex == 1)
                        path = Path.ChangeExtension(path, ".txt");

                    return SaveToPath(path);
                }
            }

            return false;
        }

        private bool SaveToPath(string path)
        {
            try
            {
                File.WriteAllText(path, txtMain.Text, Encoding.UTF8);
                currentFilePath = path;
                isDirty = false;
                UpdateTitle();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void UpdateTitle()
        {
            var name = string.IsNullOrEmpty(currentFilePath) ? "Untitled" : Path.GetFileName(currentFilePath);
            this.Text = $"NodePad - {name}" + (isDirty ? " *" : string.Empty);
        }

        private void UpdateEditMenuItems()
        {
            undoToolStripMenuItem.Enabled = txtMain.CanUndo;
            redoToolStripMenuItem.Enabled = false; // RichTextBox redo support is limited; keep disabled unless implementing a custom stack
            seToolStripMenuItem.Enabled = !string.IsNullOrEmpty(txtMain.Text);
            saveToolStripMenuItem.Enabled = isDirty;
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Simple printing logic: draw the complete text within margin bounds using the control font
            var text = txtMain.Text;
            var font = txtMain.Font ?? new Font("Times New Roman", 10);
            var brush = Brushes.Black;
            var layoutRect = e.MarginBounds;

            // Use MeasureString to paginate if necessary
            var sf = StringFormat.GenericDefault;
            var printed = 0;
            var textLines = text;

            // Draw as a single chunk; for larger documents you may need to split across pages.
            e.Graphics.MeasureString(textLines, font, layoutRect.Size, sf, out int charsFitted, out int linesFilled);
            e.Graphics.DrawString(textLines.Substring(0, Math.Min(charsFitted, textLines.Length)), font, brush, layoutRect, sf);

            printed += charsFitted;
            e.HasMorePages = printed < textLines.Length;
            if (e.HasMorePages)
            {
                // Remove printed portion for the next page
                txtMain.SelectionStart = printed;
            }
        }
    }
}
