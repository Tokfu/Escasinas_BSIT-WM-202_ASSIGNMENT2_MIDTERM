using System;
using System.Windows.Forms;

namespace ProductivityTracker
{
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
            cboPriority.SelectedIndex = 0;
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTaskName.Text))
                {
                    MessageBox.Show("Task Name cannot be empty.", "Validation Error");
                    return;
                }
                string task = "[" + cboPriority.SelectedItem.ToString() + "] " + txtTaskName.Text.Trim();
                lstTasks.Items.Add(task);
                txtTaskName.Clear();
                txtTaskName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTaskName.Clear();
            lstTasks.Items.Clear();
            cboPriority.SelectedIndex = 0;
        }
    }
}
