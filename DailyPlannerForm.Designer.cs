namespace ProductivityTracker
{
    partial class DailyPlannerForm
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
            this.lblTaskName = new System.Windows.Forms.Label();
            this.txtTaskName = new System.Windows.Forms.TextBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cboPriority = new System.Windows.Forms.ComboBox();
            this.btnAddTask = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblTaskList = new System.Windows.Forms.Label();
            this.lstTasks = new System.Windows.Forms.ListBox();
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
            this.lblTitle.Text = "Daily Planner";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTaskName
            // 
            this.lblTaskName.AutoSize = true;
            this.lblTaskName.Location = new System.Drawing.Point(22, 92);
            this.lblTaskName.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTaskName.Name = "lblTaskName";
            this.lblTaskName.Size = new System.Drawing.Size(119, 25);
            this.lblTaskName.TabIndex = 1;
            this.lblTaskName.Text = "Task Name:";
            // 
            // txtTaskName
            // 
            this.txtTaskName.Location = new System.Drawing.Point(183, 87);
            this.txtTaskName.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtTaskName.Name = "txtTaskName";
            this.txtTaskName.Size = new System.Drawing.Size(324, 29);
            this.txtTaskName.TabIndex = 0;
            // 
            // lblPriority
            // 
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(22, 148);
            this.lblPriority.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(77, 25);
            this.lblPriority.TabIndex = 2;
            this.lblPriority.Text = "Priority:";
            // 
            // cboPriority
            // 
            this.cboPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPriority.Items.AddRange(new object[] {
            "High",
            "Medium",
            "Low"});
            this.cboPriority.Location = new System.Drawing.Point(183, 142);
            this.cboPriority.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.cboPriority.Name = "cboPriority";
            this.cboPriority.Size = new System.Drawing.Size(228, 32);
            this.cboPriority.TabIndex = 1;
            // 
            // btnAddTask
            // 
            this.btnAddTask.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddTask.Location = new System.Drawing.Point(407, 203);
            this.btnAddTask.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnAddTask.Name = "btnAddTask";
            this.btnAddTask.Size = new System.Drawing.Size(183, 52);
            this.btnAddTask.TabIndex = 2;
            this.btnAddTask.Text = "Add Task";
            this.btnAddTask.UseVisualStyleBackColor = false;
            this.btnAddTask.Click += new System.EventHandler(this.btnAddTask_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.LightCoral;
            this.btnClear.Location = new System.Drawing.Point(602, 203);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(183, 52);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblTaskList
            // 
            this.lblTaskList.AutoSize = true;
            this.lblTaskList.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblTaskList.Location = new System.Drawing.Point(22, 281);
            this.lblTaskList.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTaskList.Name = "lblTaskList";
            this.lblTaskList.Size = new System.Drawing.Size(107, 24);
            this.lblTaskList.TabIndex = 4;
            this.lblTaskList.Text = "Task List:";
            // 
            // lstTasks
            // 
            this.lstTasks.ItemHeight = 24;
            this.lstTasks.Location = new System.Drawing.Point(22, 318);
            this.lstTasks.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lstTasks.Name = "lstTasks";
            this.lstTasks.Size = new System.Drawing.Size(763, 364);
            this.lstTasks.TabIndex = 4;
            // 
            // DailyPlannerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 720);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblTaskName);
            this.Controls.Add(this.txtTaskName);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.cboPriority);
            this.Controls.Add(this.btnAddTask);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblTaskList);
            this.Controls.Add(this.lstTasks);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "DailyPlannerForm";
            this.Text = "Daily Planner";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTaskName;
        private System.Windows.Forms.TextBox txtTaskName;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cboPriority;
        private System.Windows.Forms.Button btnAddTask;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblTaskList;
        private System.Windows.Forms.ListBox lstTasks;
    }
}
