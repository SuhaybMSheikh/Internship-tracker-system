using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class frmStudentHome : Form
    {
        public frmStudentHome()
        {
            InitializeComponent();
        }

        private void frmStudentHome_Load(object sender, EventArgs e)
        {
        }

        private void btnBrowseOffers_Click(object sender, EventArgs e)
        {
            frmBrowseOffers browse = new frmBrowseOffers();
            browse.ShowDialog();
        }

        private void btnMyApplications_Click(object sender, EventArgs e)
        {
            frmMyApplications f = new frmMyApplications();
            f.Show();
        }

        private void btnUploadLogbook_Click(object sender, EventArgs e)
        {
            var f = new frmUploadLogbook();
            f.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            StudentfrmLogin login = new StudentfrmLogin();
            login.Show();
            this.Close();
        }
    }
}
