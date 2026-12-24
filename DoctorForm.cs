using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiabetesRiskPrediction
{
    public partial class DoctorForm : Form
    {
        public DoctorForm()
        {
            InitializeComponent();
        }

        private void btnViewPatients_Click(object sender, EventArgs e)
        {
            PatientDetailsForm form = new PatientDetailsForm(true);
            form.Show();
            this.Hide();
        }

        private void btnViewRecords_Click(object sender, EventArgs e)
        {
            RecordsForm form = new RecordsForm(true);
            form.Show();
            this.Hide();
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            ReportForm form = new ReportForm(true);
            form.Show();
            this.Hide();
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm form = new ChangePasswordForm(true);
            form.Show();
            this.Hide();
        }
    }
}
