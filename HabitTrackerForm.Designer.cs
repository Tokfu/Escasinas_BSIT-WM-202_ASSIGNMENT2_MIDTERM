namespace ProductivityTracker
{
    partial class HabitTrackerForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHabitName = new System.Windows.Forms.Label();
            this.txtHabitName = new System.Windows.Forms.TextBox();
            this.btnAddHabit = new System.Windows.Forms.Button();
            this.btnMarkDone = new System.Windows.Forms.Button();
            this.lblHabits = new System.Windows.Forms.Label();
            this.lstHabits = new System.Windows.Forms.ListBox();
            this.lblCompleted = new System.Windows.Forms.Label();
            this.lstCompleted = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(22, 18);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(770, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Habit Tracker";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHabitName
            // 
            this.lblHabitName.AutoSize = true;
            this.lblHabitName.Location = new System.Drawing.Point(23, 119);
            this.lblHabitName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHabitName.Name = "lblHabitName";
            this.lblHabitName.Size = new System.Drawing.Size(120, 25);
            this.lblHabitName.TabIndex = 1;
            this.lblHabitName.Text = "Habit Name:";
            // 
            // txtHabitName
            // 
            this.txtHabitName.Location = new System.Drawing.Point(155, 115);
            this.txtHabitName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtHabitName.Name = "txtHabitName";
            this.txtHabitName.Size = new System.Drawing.Size(423, 29);
            this.txtHabitName.TabIndex = 0;
            // 
            // btnAddHabit
            // 
            this.btnAddHabit.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddHabit.Location = new System.Drawing.Point(395, 184);
            this.btnAddHabit.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnAddHabit.Name = "btnAddHabit";
            this.btnAddHabit.Size = new System.Drawing.Size(183, 52);
            this.btnAddHabit.TabIndex = 1;
            this.btnAddHabit.Text = "Add Habit";
            this.btnAddHabit.UseVisualStyleBackColor = false;
            this.btnAddHabit.Click += new System.EventHandler(this.btnAddHabit_Click);
            // 
            // btnMarkDone
            // 
            this.btnMarkDone.BackColor = System.Drawing.Color.LightBlue;
            this.btnMarkDone.Location = new System.Drawing.Point(590, 184);
            this.btnMarkDone.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnMarkDone.Name = "btnMarkDone";
            this.btnMarkDone.Size = new System.Drawing.Size(202, 52);
            this.btnMarkDone.TabIndex = 2;
            this.btnMarkDone.Text = "Mark as Done";
            this.btnMarkDone.UseVisualStyleBackColor = false;
            this.btnMarkDone.Click += new System.EventHandler(this.btnMarkDone_Click);
            // 
            // lblHabits
            // 
            this.lblHabits.AutoSize = true;
            this.lblHabits.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblHabits.Location = new System.Drawing.Point(22, 225);
            this.lblHabits.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblHabits.Name = "lblHabits";
            this.lblHabits.Size = new System.Drawing.Size(80, 24);
            this.lblHabits.TabIndex = 3;
            this.lblHabits.Text = "Habits:";
            // 
            // lstHabits
            // 
            this.lstHabits.ItemHeight = 24;
            this.lstHabits.Location = new System.Drawing.Point(22, 258);
            this.lstHabits.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lstHabits.Name = "lstHabits";
            this.lstHabits.Size = new System.Drawing.Size(763, 220);
            this.lstHabits.TabIndex = 3;
            // 
            // lblCompleted
            // 
            this.lblCompleted.AutoSize = true;
            this.lblCompleted.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblCompleted.Location = new System.Drawing.Point(22, 510);
            this.lblCompleted.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblCompleted.Name = "lblCompleted";
            this.lblCompleted.Size = new System.Drawing.Size(195, 24);
            this.lblCompleted.TabIndex = 4;
            this.lblCompleted.Text = "Completed Habits:";
            // 
            // lstCompleted
            // 
            this.lstCompleted.ItemHeight = 24;
            this.lstCompleted.Location = new System.Drawing.Point(22, 543);
            this.lstCompleted.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lstCompleted.Name = "lstCompleted";
            this.lstCompleted.Size = new System.Drawing.Size(763, 196);
            this.lstCompleted.TabIndex = 4;
            // 
            // HabitTrackerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 794);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHabitName);
            this.Controls.Add(this.txtHabitName);
            this.Controls.Add(this.btnAddHabit);
            this.Controls.Add(this.btnMarkDone);
            this.Controls.Add(this.lblHabits);
            this.Controls.Add(this.lstHabits);
            this.Controls.Add(this.lblCompleted);
            this.Controls.Add(this.lstCompleted);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "HabitTrackerForm";
            this.Text = "Habit Tracker";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHabitName;
        private System.Windows.Forms.TextBox txtHabitName;
        private System.Windows.Forms.Button btnAddHabit;
        private System.Windows.Forms.Button btnMarkDone;
        private System.Windows.Forms.Label lblHabits;
        private System.Windows.Forms.ListBox lstHabits;
        private System.Windows.Forms.Label lblCompleted;
        private System.Windows.Forms.ListBox lstCompleted;
    }
}
