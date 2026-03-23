using System;
using System.Data;
using System.Windows.Forms;

namespace InternshipTrackerSystem
{
    public partial class AdminManageUsers : Form
    {
        private AdminStudentManager studentManager;
        private CompanyManager companyManager;
        private SupervisorManager supervisorManager;

        public AdminManageUsers()
        {
            InitializeComponent();

            // Initialize managers
            studentManager = new AdminStudentManager();
            companyManager = new CompanyManager();
            supervisorManager = new SupervisorManager();

            LoadAllTables();
        }

        // Load all tables in DataGridViews
        private void LoadAllTables()
        {
            dgvStudents.DataSource = studentManager.GetAllStudents();
            dgvCompanies.DataSource = companyManager.GetAllCompanies();
            dgvSupervisors.DataSource = supervisorManager.GetAllSupervisors();
        }

        // =================== COMPANIES ===================
        private void btnAddCompany_Click(object sender, EventArgs e)
        {
            string name = AdminPrompt.ShowDialog("Enter Company Name:", "Add Company");
            if (string.IsNullOrWhiteSpace(name)) return;
            string email = AdminPrompt.ShowDialog("Enter Contact Email:", "Add Company");

            companyManager.AddCompany(name, email);
            dgvCompanies.DataSource = companyManager.GetAllCompanies();
        }

        private void btnEditCompany_Click(object sender, EventArgs e)
        {
            if (dgvCompanies.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCompanies.CurrentRow.Cells["CompanyID"].Value);
            string name = AdminPrompt.ShowDialog("Edit Company Name:", "Edit Company", dgvCompanies.CurrentRow.Cells["CompanyName"].Value.ToString());
            string email = AdminPrompt.ShowDialog("Edit Contact Email:", "Edit Company", dgvCompanies.CurrentRow.Cells["ContactEmail"].Value.ToString());

            companyManager.UpdateCompany(id, name, email);
            dgvCompanies.DataSource = companyManager.GetAllCompanies();
        }

        private void btnDeleteCompany_Click(object sender, EventArgs e)
        {
            if (dgvCompanies.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvCompanies.CurrentRow.Cells["CompanyID"].Value);

            companyManager.DeleteCompany(id);
            dgvCompanies.DataSource = companyManager.GetAllCompanies();
        }

        // =================== SUPERVISORS ===================
        private void btnAddSupervisor_Click(object sender, EventArgs e)
        {
            string name = AdminPrompt.ShowDialog("Enter Supervisor Name:", "Add Supervisor");
            if (string.IsNullOrWhiteSpace(name)) return;
            string email = AdminPrompt.ShowDialog("Enter Email:", "Add Supervisor");

            supervisorManager.AddSupervisor(name, email);
            dgvSupervisors.DataSource = supervisorManager.GetAllSupervisors();
        }

        private void btnEditSupervisor_Click(object sender, EventArgs e)
        {
            if (dgvSupervisors.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvSupervisors.CurrentRow.Cells["SupervisorID"].Value);
            string name = AdminPrompt.ShowDialog("Edit Name:", "Edit Supervisor", dgvSupervisors.CurrentRow.Cells["Name"].Value.ToString());
            string email = AdminPrompt.ShowDialog("Edit Email:", "Edit Supervisor", dgvSupervisors.CurrentRow.Cells["Email"].Value.ToString());

            supervisorManager.UpdateSupervisor(id, name, email);
            dgvSupervisors.DataSource = supervisorManager.GetAllSupervisors();
        }

        private void btnDeleteSupervisor_Click(object sender, EventArgs e)
        {
            if (dgvSupervisors.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvSupervisors.CurrentRow.Cells["SupervisorID"].Value);

            supervisorManager.DeleteSupervisor(id);
            dgvSupervisors.DataSource = supervisorManager.GetAllSupervisors();
        }
    }
}
