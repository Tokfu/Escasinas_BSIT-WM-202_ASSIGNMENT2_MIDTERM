namespace ProductivityTracker
{
    partial class MDIProductivityDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dashboardMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.dailyPlannerMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.habitTrackerMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.notesMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.focusTimerMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.exitMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.windowMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsBtnPlanner = new System.Windows.Forms.ToolStripButton();
            this.tsBtnHabit = new System.Windows.Forms.ToolStripButton();
            this.tsBtnNotes = new System.Windows.Forms.ToolStripButton();
            this.tsBtnTimer = new System.Windows.Forms.ToolStripButton();
            this.tsBtnAbout = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardMenu,
            this.windowMenu,
            this.helpMenu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(11, 4, 0, 4);
            this.menuStrip1.Size = new System.Drawing.Size(2253, 42);
            this.menuStrip1.TabIndex = 0;
            // 
            // dashboardMenu
            // 
            this.dashboardMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dailyPlannerMenu,
            this.habitTrackerMenu,
            this.notesMenu,
            this.focusTimerMenu,
            this.exitMenu});
            this.dashboardMenu.Name = "dashboardMenu";
            this.dashboardMenu.Size = new System.Drawing.Size(132, 34);
            this.dashboardMenu.Text = "Dashboard";
            // 
            // dailyPlannerMenu
            // 
            this.dailyPlannerMenu.Name = "dailyPlannerMenu";
            this.dailyPlannerMenu.Size = new System.Drawing.Size(253, 40);
            this.dailyPlannerMenu.Text = "Daily Planner";
            this.dailyPlannerMenu.Click += new System.EventHandler(this.dailyPlannerMenu_Click);
            // 
            // habitTrackerMenu
            // 
            this.habitTrackerMenu.Name = "habitTrackerMenu";
            this.habitTrackerMenu.Size = new System.Drawing.Size(253, 40);
            this.habitTrackerMenu.Text = "Habit Tracker";
            this.habitTrackerMenu.Click += new System.EventHandler(this.habitTrackerMenu_Click);
            // 
            // notesMenu
            // 
            this.notesMenu.Name = "notesMenu";
            this.notesMenu.Size = new System.Drawing.Size(253, 40);
            this.notesMenu.Text = "Notes";
            this.notesMenu.Click += new System.EventHandler(this.notesMenu_Click);
            // 
            // focusTimerMenu
            // 
            this.focusTimerMenu.Name = "focusTimerMenu";
            this.focusTimerMenu.Size = new System.Drawing.Size(253, 40);
            this.focusTimerMenu.Text = "Focus Timer";
            this.focusTimerMenu.Click += new System.EventHandler(this.focusTimerMenu_Click);
            // 
            // exitMenu
            // 
            this.exitMenu.Name = "exitMenu";
            this.exitMenu.Size = new System.Drawing.Size(253, 40);
            this.exitMenu.Text = "Exit";
            this.exitMenu.Click += new System.EventHandler(this.exitMenu_Click);
            // 
            // windowMenu
            // 
            this.windowMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cascadeMenu,
            this.tileHorizontalMenu,
            this.tileVerticalMenu});
            this.windowMenu.Name = "windowMenu";
            this.windowMenu.Size = new System.Drawing.Size(107, 34);
            this.windowMenu.Text = "Window";
            // 
            // cascadeMenu
            // 
            this.cascadeMenu.Name = "cascadeMenu";
            this.cascadeMenu.Size = new System.Drawing.Size(265, 40);
            this.cascadeMenu.Text = "Cascade";
            this.cascadeMenu.Click += new System.EventHandler(this.cascadeMenu_Click);
            // 
            // tileHorizontalMenu
            // 
            this.tileHorizontalMenu.Name = "tileHorizontalMenu";
            this.tileHorizontalMenu.Size = new System.Drawing.Size(265, 40);
            this.tileHorizontalMenu.Text = "Tile Horizontal";
            this.tileHorizontalMenu.Click += new System.EventHandler(this.tileHorizontalMenu_Click);
            // 
            // tileVerticalMenu
            // 
            this.tileVerticalMenu.Name = "tileVerticalMenu";
            this.tileVerticalMenu.Size = new System.Drawing.Size(265, 40);
            this.tileVerticalMenu.Text = "Tile Vertical";
            this.tileVerticalMenu.Click += new System.EventHandler(this.tileVerticalMenu_Click);
            // 
            // helpMenu
            // 
            this.helpMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutMenu});
            this.helpMenu.Name = "helpMenu";
            this.helpMenu.Size = new System.Drawing.Size(74, 34);
            this.helpMenu.Text = "Help";
            // 
            // aboutMenu
            // 
            this.aboutMenu.Name = "aboutMenu";
            this.aboutMenu.Size = new System.Drawing.Size(188, 40);
            this.aboutMenu.Text = "About";
            this.aboutMenu.Click += new System.EventHandler(this.aboutMenu_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsBtnPlanner,
            this.tsBtnHabit,
            this.tsBtnNotes,
            this.tsBtnTimer,
            this.tsBtnAbout});
            this.toolStrip1.Location = new System.Drawing.Point(0, 42);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.toolStrip1.Size = new System.Drawing.Size(2253, 40);
            this.toolStrip1.TabIndex = 1;
            // 
            // tsBtnPlanner
            // 
            this.tsBtnPlanner.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsBtnPlanner.Name = "tsBtnPlanner";
            this.tsBtnPlanner.Size = new System.Drawing.Size(139, 34);
            this.tsBtnPlanner.Text = "Daily Planner";
            this.tsBtnPlanner.Click += new System.EventHandler(this.dailyPlannerMenu_Click);
            // 
            // tsBtnHabit
            // 
            this.tsBtnHabit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsBtnHabit.Name = "tsBtnHabit";
            this.tsBtnHabit.Size = new System.Drawing.Size(138, 34);
            this.tsBtnHabit.Text = "Habit Tracker";
            this.tsBtnHabit.Click += new System.EventHandler(this.habitTrackerMenu_Click);
            // 
            // tsBtnNotes
            // 
            this.tsBtnNotes.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsBtnNotes.Name = "tsBtnNotes";
            this.tsBtnNotes.Size = new System.Drawing.Size(72, 34);
            this.tsBtnNotes.Text = "Notes";
            this.tsBtnNotes.Click += new System.EventHandler(this.notesMenu_Click);
            // 
            // tsBtnTimer
            // 
            this.tsBtnTimer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsBtnTimer.Name = "tsBtnTimer";
            this.tsBtnTimer.Size = new System.Drawing.Size(128, 34);
            this.tsBtnTimer.Text = "Focus Timer";
            this.tsBtnTimer.Click += new System.EventHandler(this.focusTimerMenu_Click);
            // 
            // tsBtnAbout
            // 
            this.tsBtnAbout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsBtnAbout.Name = "tsBtnAbout";
            this.tsBtnAbout.Size = new System.Drawing.Size(74, 34);
            this.tsBtnAbout.Text = "About";
            this.tsBtnAbout.Click += new System.EventHandler(this.aboutMenu_Click);
            // 
            // MDIProductivityDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2253, 1564);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "MDIProductivityDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Productivity & Habit Tracker MDI System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dashboardMenu;
        private System.Windows.Forms.ToolStripMenuItem dailyPlannerMenu;
        private System.Windows.Forms.ToolStripMenuItem habitTrackerMenu;
        private System.Windows.Forms.ToolStripMenuItem notesMenu;
        private System.Windows.Forms.ToolStripMenuItem focusTimerMenu;
        private System.Windows.Forms.ToolStripMenuItem exitMenu;
        private System.Windows.Forms.ToolStripMenuItem windowMenu;
        private System.Windows.Forms.ToolStripMenuItem cascadeMenu;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalMenu;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalMenu;
        private System.Windows.Forms.ToolStripMenuItem helpMenu;
        private System.Windows.Forms.ToolStripMenuItem aboutMenu;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsBtnPlanner;
        private System.Windows.Forms.ToolStripButton tsBtnHabit;
        private System.Windows.Forms.ToolStripButton tsBtnNotes;
        private System.Windows.Forms.ToolStripButton tsBtnTimer;
        private System.Windows.Forms.ToolStripButton tsBtnAbout;
    }
}
