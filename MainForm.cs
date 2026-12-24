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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

           
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            PatientForm patient = new PatientForm();
            patient.Show();
            this.Hide();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            RecordsForm records = new RecordsForm();
            records.Show();
            this.Hide();
        }

        private void btnPatientDetails_Click(object sender, EventArgs e)
        {
            PatientDetailsForm details = new PatientDetailsForm();
            details.Show();
            this.Hide();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdatePatientForm update = new UpdatePatientForm();
            update.Show();
            this.Hide();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm report = new ReportForm();
            report.Show();
            this.Hide();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            HelpForm help = new HelpForm();
            help.Show();
            this.Hide();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            ChangePasswordForm change = new ChangePasswordForm();
            change.Show();
            this.Hide();
        }

        private void btnPrediction_Click(object sender, EventArgs e)
        {
            PredictionForm prediction = new PredictionForm();
            prediction.Show();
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
    }
}
