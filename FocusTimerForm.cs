using System;
using System.Windows.Forms;

namespace ProductivityTracker
{
    public partial class FocusTimerForm : Form
    {
        private int totalSeconds = 0;

        public FocusTimerForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMinutes.Text))
                {
                    MessageBox.Show("Please enter the time in minutes.", "Validation Error");
                    return;
                }
                int minutes;
                if (!int.TryParse(txtMinutes.Text.Trim(), out minutes) || minutes <= 0)
                {
                    MessageBox.Show("Please enter a valid positive number for minutes.", "Validation Error");
                    return;
                }
                totalSeconds = minutes * 60;
                UpdateDisplay();
                timer1.Start();
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                txtMinutes.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            txtMinutes.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (totalSeconds > 0)
                {
                    totalSeconds--;
                    UpdateDisplay();
                }
                else
                {
                    timer1.Stop();
                    lblCountdown.Text = "00:00";
                    btnStart.Enabled = true;
                    btnStop.Enabled = false;
                    txtMinutes.Enabled = true;
                    MessageBox.Show("Focus session complete!", "Timer Done");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdateDisplay()
        {
            int mins = totalSeconds / 60;
            int secs = totalSeconds % 60;
            lblCountdown.Text = mins.ToString("D2") + ":" + secs.ToString("D2");
        }

        private void lblMinutes_Click(object sender, EventArgs e)
        {

        }
    }
}
