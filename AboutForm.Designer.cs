namespace ProductivityTracker
{
    partial class AboutForm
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
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblDescText = new System.Windows.Forms.Label();
            this.lblDeveloper = new System.Windows.Forms.Label();
            this.lblDeveloperText = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblVersionText = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(22, 28);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(660, 55);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Productivity and Habit Tracker";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescription.Location = new System.Drawing.Point(22, 120);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(132, 24);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Description:";
            // 
            // lblDescText
            // 
            this.lblDescText.Location = new System.Drawing.Point(22, 157);
            this.lblDescText.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDescText.Name = "lblDescText";
            this.lblDescText.Size = new System.Drawing.Size(660, 111);
            this.lblDescText.TabIndex = 2;
            this.lblDescText.Text = "An MDI-based application to help users manage daily tasks, track habits, write jo" +
    "urnal notes, and use a focus timer for productivity.";
            // 
            // lblDeveloper
            // 
            this.lblDeveloper.AutoSize = true;
            this.lblDeveloper.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblDeveloper.Location = new System.Drawing.Point(22, 292);
            this.lblDeveloper.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeveloper.Name = "lblDeveloper";
            this.lblDeveloper.Size = new System.Drawing.Size(120, 24);
            this.lblDeveloper.TabIndex = 3;
            this.lblDeveloper.Text = "Developer:";
            // 
            // lblDeveloperText
            // 
            this.lblDeveloperText.AutoSize = true;
            this.lblDeveloperText.Location = new System.Drawing.Point(183, 292);
            this.lblDeveloperText.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblDeveloperText.Name = "lblDeveloperText";
            this.lblDeveloperText.Size = new System.Drawing.Size(179, 25);
            this.lblDeveloperText.TabIndex = 4;
            this.lblDeveloperText.Text = "Charles Jemuel A. Escasinas";
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblVersion.Location = new System.Drawing.Point(22, 342);
            this.lblVersion.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(92, 24);
            this.lblVersion.TabIndex = 5;
            this.lblVersion.Text = "Version:";
            // 
            // lblVersionText
            // 
            this.lblVersionText.AutoSize = true;
            this.lblVersionText.Location = new System.Drawing.Point(183, 342);
            this.lblVersionText.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblVersionText.Name = "lblVersionText";
            this.lblVersionText.Size = new System.Drawing.Size(55, 25);
            this.lblVersionText.TabIndex = 6;
            this.lblVersionText.Text = "1.0.0";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(275, 406);
            this.btnClose.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(147, 52);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // AboutForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(706, 489);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblDescText);
            this.Controls.Add(this.lblDeveloper);
            this.Controls.Add(this.lblDeveloperText);
            this.Controls.Add(this.lblVersion);
            this.Controls.Add(this.lblVersionText);
            this.Controls.Add(this.btnClose);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "AboutForm";
            this.Text = "About";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDescText;
        private System.Windows.Forms.Label lblDeveloper;
        private System.Windows.Forms.Label lblDeveloperText;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblVersionText;
        private System.Windows.Forms.Button btnClose;
    }
}
