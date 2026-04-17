namespace ProductivityMDIapp
{
    partial class MDIProductivityDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButtonDailyPlanner;
        private System.Windows.Forms.ToolStripButton toolStripButtonHabitTracker;
        private System.Windows.Forms.ToolStripButton toolStripButtonNotes;
        private System.Windows.Forms.ToolStripButton toolStripButtonTimer;

        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dailyPlannerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem habitTrackerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem notesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem focusTimerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonDailyPlanner = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonHabitTracker = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonNotes = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonTimer = new System.Windows.Forms.ToolStripButton();

            this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dailyPlannerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.habitTrackerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.notesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.focusTimerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.dashboardToolStripMenuItem,
                this.windowToolStripMenuItem,
                this.helpToolStripMenuItem
            });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1000, 24);

            // dashboardToolStripMenuItem
            this.dashboardToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.dailyPlannerToolStripMenuItem,
                this.habitTrackerToolStripMenuItem,
                this.notesToolStripMenuItem,
                this.focusTimerToolStripMenuItem,
                this.exitToolStripMenuItem
            });
            this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            this.dashboardToolStripMenuItem.Text = "Dashboard";

            // dailyPlanner
            this.dailyPlannerToolStripMenuItem.Name = "dailyPlannerToolStripMenuItem";
            this.dailyPlannerToolStripMenuItem.Text = "Daily Planner";
            this.dailyPlannerToolStripMenuItem.Click += new System.EventHandler(this.dailyPlannerToolStripMenuItem_Click);

            // habitTracker
            this.habitTrackerToolStripMenuItem.Name = "habitTrackerToolStripMenuItem";
            this.habitTrackerToolStripMenuItem.Text = "Habit Tracker";
            this.habitTrackerToolStripMenuItem.Click += new System.EventHandler(this.habitTrackerToolStripMenuItem_Click);

            // notes
            this.notesToolStripMenuItem.Name = "notesToolStripMenuItem";
            this.notesToolStripMenuItem.Text = "Notes";
            this.notesToolStripMenuItem.Click += new System.EventHandler(this.notesToolStripMenuItem_Click);

            // focusTimer
            this.focusTimerToolStripMenuItem.Name = "focusTimerToolStripMenuItem";
            this.focusTimerToolStripMenuItem.Text = "Focus Timer";
            this.focusTimerToolStripMenuItem.Click += new System.EventHandler(this.focusTimerToolStripMenuItem_Click);

            // exit
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);

            // window menu
            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.cascadeToolStripMenuItem,
                this.tileHorizontalToolStripMenuItem,
                this.tileVerticalToolStripMenuItem
            });
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Text = "Window";

            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);

            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);

            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);

            // help menu
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.aboutToolStripMenuItem
            });
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Text = "Help";

            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);

            // toolStrip1
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.toolStripButtonDailyPlanner,
                this.toolStripButtonHabitTracker,
                this.toolStripButtonNotes,
                this.toolStripButtonTimer
            });
            this.toolStrip1.Location = new System.Drawing.Point(0, 24);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1000, 25);

            // toolStrip buttons
            this.toolStripButtonDailyPlanner.Text = "Daily Planner";
            this.toolStripButtonDailyPlanner.Click += new System.EventHandler(this.toolStripButtonDailyPlanner_Click);

            this.toolStripButtonHabitTracker.Text = "Habit Tracker";
            this.toolStripButtonHabitTracker.Click += new System.EventHandler(this.toolStripButtonHabitTracker_Click);

            this.toolStripButtonNotes.Text = "Notes";
            this.toolStripButtonNotes.Click += new System.EventHandler(this.toolStripButtonNotes_Click);

            this.toolStripButtonTimer.Text = "Focus Timer";
            this.toolStripButtonTimer.Click += new System.EventHandler(this.toolStripButtonTimer_Click);

            // MDI form properties
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Text = "Productivity Dashboard";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}

