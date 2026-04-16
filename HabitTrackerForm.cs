using System;
using System.Windows.Forms;

namespace ProductivityTracker
{
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void btnAddHabit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHabitName.Text))
                {
                    MessageBox.Show("Habit Name cannot be empty.", "Validation Error");
                    return;
                }
                lstHabits.Items.Add(txtHabitName.Text.Trim());
                txtHabitName.Clear();
                txtHabitName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnMarkDone_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstHabits.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a habit to mark as done.", "Validation Error");
                    return;
                }
                string habit = lstHabits.SelectedItem.ToString();
                lstCompleted.Items.Add("[Done] " + habit);
                lstHabits.Items.RemoveAt(lstHabits.SelectedIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
