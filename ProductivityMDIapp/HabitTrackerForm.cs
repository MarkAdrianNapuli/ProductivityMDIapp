using System;
using System.Windows.Forms;

namespace ProductivityMDIapp
{
    public class HabitTrackerForm : Form
    {
        private TextBox txtHabitName;
        private Button btnAdd;
        private Button btnMarkDone;
        private ListBox lstHabits;

        public HabitTrackerForm()
        {
            Text = "Habit Tracker";
            Width = 380;
            Height = 420;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            txtHabitName = new TextBox { Left = 10, Top = 10, Width = 240 };
            btnAdd = new Button { Left = 260, Top = 8, Width = 100, Text = "Add Habit" };
            btnAdd.Click += BtnAdd_Click;

            lstHabits = new ListBox { Left = 10, Top = 45, Width = 350, Height = 300 };

            btnMarkDone = new Button { Left = 10, Top = 355, Width = 120, Text = "Mark as Done" };
            btnMarkDone.Click += BtnMarkDone_Click;

            Controls.Add(txtHabitName);
            Controls.Add(btnAdd);
            Controls.Add(lstHabits);
            Controls.Add(btnMarkDone);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var name = txtHabitName.Text.Trim();
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Habit name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                lstHabits.Items.Add(name);
                txtHabitName.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding habit: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMarkDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstHabits.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a habit to mark as done.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var idx = lstHabits.SelectedIndex;
                var item = lstHabits.Items[idx].ToString();
                lstHabits.Items[idx] = item + " \u2713"; // checkmark
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error marking habit: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
