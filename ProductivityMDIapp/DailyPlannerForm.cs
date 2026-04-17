using System;
using System.Windows.Forms;

namespace ProductivityMDIapp
{
    public class DailyPlannerForm : Form
    {
        private TextBox txtTaskName;
        private ComboBox cmbPriority;
        private Button btnAdd;
        private Button btnClear;
        private ListBox lstTasks;

        public DailyPlannerForm()
        {
            Text = "Daily Planner";
            Width = 420;
            Height = 420;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            txtTaskName = new TextBox { Left = 10, Top = 10, Width = 280 };
            cmbPriority = new ComboBox { Left = 300, Top = 10, Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPriority.Items.AddRange(new[] { "High", "Medium", "Low" });
            cmbPriority.SelectedIndex = 1;

            btnAdd = new Button { Left = 10, Top = 45, Text = "Add Task", Width = 140 };
            btnAdd.Click += BtnAdd_Click;

            btnClear = new Button { Left = 160, Top = 45, Text = "Clear", Width = 140 };
            btnClear.Click += (s, e) => { txtTaskName.Text = string.Empty; cmbPriority.SelectedIndex = 1; };

            lstTasks = new ListBox { Left = 10, Top = 85, Width = 380, Height = 280 };

            Controls.Add(txtTaskName);
            Controls.Add(cmbPriority);
            Controls.Add(btnAdd);
            Controls.Add(btnClear);
            Controls.Add(lstTasks);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var name = txtTaskName.Text.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Task name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var pri = cmbPriority.SelectedItem?.ToString() ?? "Medium";
                lstTasks.Items.Add($"[{pri}] {name}");
                txtTaskName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding task: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
