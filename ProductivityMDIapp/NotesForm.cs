using System;
using System.IO;
using System.Windows.Forms;

namespace ProductivityMDIapp
{
    public class NotesForm : Form
    {
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnClear;

        public NotesForm()
        {
            Text = "Notes";
            Width = 600;
            Height = 500;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            txtNotes = new TextBox { Left = 10, Top = 10, Width = 560, Height = 380, Multiline = true, ScrollBars = ScrollBars.Vertical };
            btnSave = new Button { Left = 10, Top = 400, Width = 120, Text = "Save" };
            btnSave.Click += BtnSave_Click;
            btnClear = new Button { Left = 140, Top = 400, Width = 120, Text = "Clear" };
            btnClear.Click += (s, e) => txtNotes.Clear();

            Controls.Add(txtNotes);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var content = txtNotes.Text.Trim();
                if (string.IsNullOrWhiteSpace(content))
                {
                    MessageBox.Show("Notes cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // For demo, save to a simple file in user temp
                var path = Path.Combine(Path.GetTempPath(), "ProductivityNotes.txt");
                File.WriteAllText(path, content);
                MessageBox.Show($"Notes saved to: {path}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving notes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
