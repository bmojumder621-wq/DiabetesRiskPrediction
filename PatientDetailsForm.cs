using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DiabetesRiskPrediction
{
    public partial class PatientDetailsForm : Form
    {
        string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";
        private bool doctorMode = false;

        public PatientDetailsForm() : this(false)
        {
        }

        public PatientDetailsForm(bool isDoctor)
        {
            InitializeComponent();

            doctorMode = isDoctor;

            if (doctorMode)
            {
                btnDelete.Visible = false;
            }

            LoadPatientDetails();
        }

        private void LoadPatientDetails()
        {
           

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT PatientId, Name, Age, Gender, BMI,
                         Glucose, BloodPressure, FamilyHistory,
                         PhysicallyActive
                         FROM Patients";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPatientDetails.DataSource = dt;
                }
            }
        }
        private void btnBackDetails_Click(object sender, EventArgs e)
        {
            if (doctorMode)
            {
                DoctorForm dashboard = new DoctorForm();
                dashboard.Show();
            }
            else
            {
                MainForm dashboard = new MainForm();
                dashboard.Show();
            }

            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (doctorMode)
            {
                MessageBox.Show("Doctors have view-only access.");
                return;
            }
            if (dgvPatientDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int patientId = Convert.ToInt32(
                    dgvPatientDetails.SelectedRows[0].Cells["PatientId"].Value);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Patients WHERE PatientId = @PatientId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PatientId", patientId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Patient deleted successfully!");
                LoadPatientDetails();
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            if (dgvPatientDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a patient record.");
                return;
            }

            DataGridViewRow row = dgvPatientDetails.SelectedRows[0];

            string details =
                "Patient ID: " + row.Cells["PatientId"].Value + "\n" +
                "Patient Name: " + row.Cells["Name"].Value + "\n" +
                "Age: " + row.Cells["Age"].Value + "\n" +
                "Gender: " + row.Cells["Gender"].Value + "\n" +
                "BMI: " + row.Cells["BMI"].Value + "\n" +
                "Glucose: " + row.Cells["Glucose"].Value + "\n" +
                "Blood Pressure: " + row.Cells["BloodPressure"].Value + "\n" +
                "Family History: " + row.Cells["FamilyHistory"].Value + "\n" +
                "Physically Active: " + row.Cells["PhysicallyActive"].Value;

            MessageBox.Show(details, "Patient Details");
        }
    }
}
