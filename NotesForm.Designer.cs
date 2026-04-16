namespace ProductivityTracker
{
    partial class NotesForm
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
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSaveNote = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblSaved = new System.Windows.Forms.Label();
            this.lstSavedNotes = new System.Windows.Forms.ListBox();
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
            this.lblTitle.Text = "Notes / Journal";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(22, 83);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(763, 274);
            this.txtNotes.TabIndex = 0;
            // 
            // btnSaveNote
            // 
            this.btnSaveNote.BackColor = System.Drawing.Color.LightGreen;
            this.btnSaveNote.Location = new System.Drawing.Point(22, 378);
            this.btnSaveNote.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnSaveNote.Name = "btnSaveNote";
            this.btnSaveNote.Size = new System.Drawing.Size(183, 52);
            this.btnSaveNote.TabIndex = 1;
            this.btnSaveNote.Text = "Save Note";
            this.btnSaveNote.UseVisualStyleBackColor = false;
            this.btnSaveNote.Click += new System.EventHandler(this.btnSaveNote_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.LightCoral;
            this.btnClear.Location = new System.Drawing.Point(602, 378);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(183, 52);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblSaved
            // 
            this.lblSaved.AutoSize = true;
            this.lblSaved.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblSaved.Location = new System.Drawing.Point(22, 458);
            this.lblSaved.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSaved.Name = "lblSaved";
            this.lblSaved.Size = new System.Drawing.Size(145, 24);
            this.lblSaved.TabIndex = 3;
            this.lblSaved.Text = "Saved Notes:";
            // 
            // lstSavedNotes
            // 
            this.lstSavedNotes.ItemHeight = 24;
            this.lstSavedNotes.Location = new System.Drawing.Point(22, 491);
            this.lstSavedNotes.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.lstSavedNotes.Name = "lstSavedNotes";
            this.lstSavedNotes.Size = new System.Drawing.Size(763, 220);
            this.lstSavedNotes.TabIndex = 3;
            // 
            // NotesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 766);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.btnSaveNote);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.lblSaved);
            this.Controls.Add(this.lstSavedNotes);
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "NotesForm";
            this.Text = "Notes / Journal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSaveNote;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSaved;
        private System.Windows.Forms.ListBox lstSavedNotes;
    }
}
