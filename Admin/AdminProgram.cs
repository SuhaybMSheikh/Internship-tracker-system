using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // Add this using directive

namespace InternshipTrackerSystem
{
    internal static class AdminProgram
    {
        [STAThread]
        static void AdminMain()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AdminLoginForm());
        }
    }
}
