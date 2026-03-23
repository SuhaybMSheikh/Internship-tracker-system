using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem.Helpers
{
    public partial class HRPostInternshipForm : Form
    {
        public HRPostInternshipForm()
        {
            InitializeComponent();
        }

        private void btnPostInternship_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string description = txtDescription.Text.Trim();
            DateTime deadline = dtpDeadline.Value.Date;
            int slots = (int)numSlots.Value;

            if (string.IsNullOrEmpty(title))
            {
                MessageBox.Show("Please enter the internship title.", "Missing Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (HRInternshipPostingManager.PostInternship(title, description, deadline, slots))
            {
                MessageBox.Show("Internship posted successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void HRPostInternshipForm_Load(object sender, EventArgs e) { }
    }
}
