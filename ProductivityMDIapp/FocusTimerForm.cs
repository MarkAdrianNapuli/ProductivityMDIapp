using System;
using System.Windows.Forms;

namespace ProductivityMDIapp
{
    public class FocusTimerForm : Form
    {
        private TextBox txtMinutes;
        private Label lblCountdown;
        private Button btnStart;
        private Button btnStop;
        private Timer timer;
        private int remainingSeconds;

        public FocusTimerForm()
        {
            Text = "Focus Timer";
            Width = 320;
            Height = 200;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            txtMinutes = new TextBox { Left = 10, Top = 10, Width = 100 };
            lblCountdown = new Label { Left = 130, Top = 10, Width = 160, Text = "00:00:00" };
            btnStart = new Button { Left = 10, Top = 40, Width = 100, Text = "Start" };
            btnStart.Click += BtnStart_Click;
            btnStop = new Button { Left = 120, Top = 40, Width = 100, Text = "Stop" };
            btnStop.Click += BtnStop_Click;

            timer = new Timer { Interval = 1000 };
            timer.Tick += Timer_Tick;

            Controls.Add(txtMinutes);
            Controls.Add(lblCountdown);
            Controls.Add(btnStart);
            Controls.Add(btnStop);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (timer.Enabled)
                    return;

                if (!int.TryParse(txtMinutes.Text.Trim(), out var minutes))
                {
                    MessageBox.Show("Please enter a valid number of minutes.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (minutes <= 0)
                {
                    MessageBox.Show("Minutes must be greater than zero.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                remainingSeconds = minutes * 60;
                UpdateCountdownLabel();
                timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting timer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            try
            {
                timer.Stop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error stopping timer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                if (remainingSeconds <= 0)
                {
                    timer.Stop();
                    MessageBox.Show("Time's up!", "Focus Timer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                remainingSeconds--;
                UpdateCountdownLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Timer error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                timer.Stop();
            }
        }

        private void UpdateCountdownLabel()
        {
            var ts = TimeSpan.FromSeconds(remainingSeconds);
            lblCountdown.Text = ts.ToString();
        }
    }
}
