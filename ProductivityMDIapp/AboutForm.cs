using System;
using System.Windows.Forms;

namespace ProductivityMDIapp
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "About";
            Width = 400;
            Height = 200;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            var lbl = new Label
            {
                Left = 10,
                Top = 10,
                Width = 360,
                Height = 140,
                Text = "Productivity & Habit Tracker MDI System\nDeveloper: Your Name\nVersion: 1.0",
            };

            Controls.Add(lbl);
        }
    }
}
