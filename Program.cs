using System;
using System.Windows.Forms;

namespace ProductivityTracker
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MDIProductivityDashboard());
        }
    }
}
