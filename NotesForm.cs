using System;
using System.Windows.Forms;

namespace ProductivityTracker
{
    public partial class NotesForm : Form
    {
        public NotesForm()
        {
            InitializeComponent();
        }

        private void btnSaveNote_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNotes.Text))
                {
                    MessageBox.Show("Note cannot be empty.", "Validation Error");
                    return;
                }
                string preview = txtNotes.Text.Trim().Length > 50
                    ? txtNotes.Text.Trim().Substring(0, 50) + "..."
                    : txtNotes.Text.Trim();
                lstSavedNotes.Items.Add(preview);
                MessageBox.Show("Note saved.", "Saved");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNotes.Clear();
            txtNotes.Focus();
        }
    }
}
