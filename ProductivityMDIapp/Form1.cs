using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProductivityMDIapp
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private Form FindChildByType(Type t)
        {
            return this.MdiChildren.FirstOrDefault(f => f.GetType() == t);
        }

        private void OpenChildForm(Type formType)
        {
            try
            {
                var existing = FindChildByType(formType);
                if (existing != null)
                {
                    existing.BringToFront();
                    existing.Focus();
                    return;
                }

                var child = (Form)Activator.CreateInstance(formType);
                child.MdiParent = this;
                child.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening form: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(DailyPlannerForm));

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(HabitTrackerForm));

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(NotesForm));

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(FocusTimerForm));

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(AboutForm));

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exiting application: " + ex.Message);
            }
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        // ToolStrip shortcuts
        private void toolStripButtonDailyPlanner_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(DailyPlannerForm));

        private void toolStripButtonHabitTracker_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(HabitTrackerForm));

        private void toolStripButtonNotes_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(NotesForm));

        private void toolStripButtonTimer_Click(object sender, EventArgs e)
            => OpenChildForm(typeof(FocusTimerForm));
    }
}
