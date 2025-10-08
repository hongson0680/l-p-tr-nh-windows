using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LeHongSon_2380601916_TH3
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.ShowColor = true;
            fontDialog.ShowApply = true;
            fontDialog.ShowHelp = true;
            fontDialog.ShowEffects = true;
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog.Font;
                richTextBox1.ForeColor = fontDialog.Color;
            }

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
            toolStripComboBox1.Items.Clear();

            foreach (FontFamily font in FontFamily.Families)
            {
                toolStripComboBox1.Items.Add(font.Name);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;   // trong Form1_Load
            this.KeyDown += Form1_KeyDown;


            foreach (FontFamily font in FontFamily.Families)
            {
                toolStripComboBox1.Items.Add(font.Name);
            }

            for (int size = 8; size <= 72; size += 2)
            {
                toolStripComboBox2.Items.Add(size);
            }
            string defaultFont = "Tahoma";
            float defaultSize = 14;

            richTextBox1.Font = new Font(defaultFont, defaultSize);

            toolStripComboBox1.SelectedItem = defaultFont;
            toolStripComboBox2.SelectedItem = (int)defaultSize;
        }

        private void toolStripComboBox2_Click(object sender, EventArgs e)
        {
            toolStripComboBox2.Items.Clear();
            for(int i = 8; i <= 72; i += 2  )
            {
                toolStripComboBox2.Items.Add(i.ToString());
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont == null) return;

            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle;

            if (currentFont.Bold)
            {
                newStyle = currentFont.Style & ~FontStyle.Bold;
            }
            else
            {
                newStyle = currentFont.Style | FontStyle.Bold;
            }

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }

        private void innghien_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont == null) return;

            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle;

            if (currentFont.Italic)
            {
               
                newStyle = currentFont.Style & ~FontStyle.Italic;
            }
            else
            {
             
                newStyle = currentFont.Style | FontStyle.Italic;
            }

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }

        private void gachchan_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont == null) return;

            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle;

            if (currentFont.Underline)
            {
                
                newStyle = currentFont.Style & ~FontStyle.Underline;
            }
            else
            {
               
                newStyle = currentFont.Style | FontStyle.Underline;
            }

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }

        private void taovanbanmoi_Click(object sender, EventArgs e)
        {

            richTextBox1.Clear();

            string defaultFont = "Tahoma";
            float defaultSize = 14;

            richTextBox1.Font = new Font(defaultFont, defaultSize);
            richTextBox1.ForeColor = Color.Black; 

            toolStripComboBox1.SelectedItem = defaultFont;
            toolStripComboBox2.SelectedItem = (int)defaultSize;
        }

        private void motaptin_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Mở tập tin";
            openFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            openFileDialog.FilterIndex = 1;
            openFileDialog.RestoreDirectory = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog.FileName; // Ghi nhớ đường dẫn file
                try
                {
                    // Kiểm tra phần mở rộng
                    if (Path.GetExtension(currentFilePath).ToLower() == ".rtf")
                    {
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể mở tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void luuvanban_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Title = "Lưu văn bản";
                saveFileDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
                saveFileDialog.DefaultExt = "rtf";
                saveFileDialog.AddExtension = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = saveFileDialog.FileName; // Ghi nhớ đường dẫn file
                    try
                    {
                        richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                        MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể lưu tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                // Văn bản đã có đường dẫn -> lưu đè
                try
                {
                    if (Path.GetExtension(currentFilePath).ToLower() == ".rtf")
                        richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    else
                        richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);

                    MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể lưu tập tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeFont();
        }

        private void toolStripComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeFont();
        }
        private void ChangeFont()
        {
            if (richTextBox1.SelectionFont == null) return;

            string fontName = toolStripComboBox1.SelectedItem?.ToString() ?? richTextBox1.SelectionFont.FontFamily.Name;
            float fontSize;

            if (!float.TryParse(toolStripComboBox2.SelectedItem?.ToString(), out fontSize))
            {
                fontSize = richTextBox1.SelectionFont.Size;
            }

            // Giữ nguyên style hiện tại (Bold, Italic, Underline)
            FontStyle currentStyle = richTextBox1.SelectionFont.Style;

            try
            {
                richTextBox1.SelectionFont = new Font(fontName, fontSize, currentStyle);
            }
            catch
            {
                // Trường hợp font không hỗ trợ style -> fallback
                richTextBox1.SelectionFont = new Font(fontName, fontSize);
            }
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                taovanbanmoi_Click(sender, e); // gọi hàm tạo văn bản mới
                e.SuppressKeyPress = true;     // ngăn không cho phát ra ký tự
            }

        }

        private void Form1_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                taovanbanmoi_Click(sender, e);
                e.SuppressKeyPress = true;
            }

            // Ctrl+S: Lưu văn bản
            if (e.Control && e.KeyCode == Keys.S)
            {
                luuvanban_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?",
                                          "Xác nhận thoát",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit(); // Thoát toàn bộ chương trình
            }
        }
    }
}
