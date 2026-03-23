using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Helpers
{
    public partial class HRErrorForm : Form
    {
        public HRErrorForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            HRLoginForm login = new HRLoginForm();
            login.Show();
        }

        private void HRErrorForm_Load(object sender, EventArgs e)
        {
        }
    }
}