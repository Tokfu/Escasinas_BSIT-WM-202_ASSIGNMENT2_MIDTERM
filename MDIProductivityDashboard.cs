using System;
using System.Windows.Forms;

namespace ProductivityTracker
{
    public partial class MDIProductivityDashboard : Form
    {
        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == childForm.GetType())
                {
                    f.Activate();
                    return;
                }
            }
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void dailyPlannerMenu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new DailyPlannerForm());
        }

        private void habitTrackerMenu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HabitTrackerForm());
        }

        private void notesMenu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new NotesForm());
        }

        private void focusTimerMenu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FocusTimerForm());
        }

        private void aboutMenu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AboutForm());
        }

        private void exitMenu_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cascadeMenu_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalMenu_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalMenu_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
    }
}
