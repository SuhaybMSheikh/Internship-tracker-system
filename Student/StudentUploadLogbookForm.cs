using System;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class frmUploadLogbook : Form
    {
        private string selectedFilePath = "";
        private readonly Helpers.StudentGetMyOffers offersFetcher = new Helpers.StudentGetMyOffers();
        private readonly Helpers.StudentUploadLogbook uploader = new Helpers.StudentUploadLogbook();

        public frmUploadLogbook()
        {
            InitializeComponent();
        }

        private void frmUploadLogbook_Load(object sender, EventArgs e)
        {
            var dt = offersFetcher.GetMyOffers();
            cmbMyOffers.DataSource = dt;
            cmbMyOffers.DisplayMember = "DisplayText";
            cmbMyOffers.ValueMember = "InternshipID";
        }

        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Document Files|*.pdf;*.docx";
                ofd.Title = "Select your logbook file";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = ofd.FileName;
                    txtSelectedFile.Text = selectedFilePath;
                }
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            if (cmbMyOffers.SelectedValue == null)
            {
                MessageBox.Show("Please choose an internship.");
                return;
            }
            if (string.IsNullOrWhiteSpace(selectedFilePath))
            {
                MessageBox.Show("Please select a file to upload.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtWeek.Text))
            {
                MessageBox.Show("Please enter the week number.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtNotes.Text))
            {
                MessageBox.Show("Please enter your notes.");
                return;
            }

            int internshipId = Convert.ToInt32(cmbMyOffers.SelectedValue);
            int weekNumber = Convert.ToInt32(txtWeek.Text.Trim());
            string notes = txtNotes.Text.Trim();

            if (uploader.UploadLogbook(internshipId, weekNumber, notes, selectedFilePath))
            {
                MessageBox.Show("Logbook uploaded successfully!");
                txtSelectedFile.Clear();
                txtWeek.Clear();
                txtNotes.Clear();
                selectedFilePath = "";
            }
        }

        private void btnBackFromUpload_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
