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
    public partial class RecordsForm : Form
    {
        string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";
        private bool doctorMode = false;

        public RecordsForm() : this(false)
        {
        }

        public RecordsForm(bool isDoctor)
        {
            InitializeComponent();

            doctorMode = isDoctor;

            if (doctorMode)
            {
                btnDeletePrediction.Visible = false;
            }

            LoadRecords();
        }

        private void LoadRecords()
        {
            

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT 
                         Predictions.PredictionId,
                         Patients.PatientId,
                         Patients.Name,
                         Predictions.RiskLevel,
                         Predictions.RiskScore,
                         Predictions.Recommendation,
                         Predictions.CreatedAt
                         FROM Predictions
                         INNER JOIN Patients
                         ON Predictions.PatientId = Patients.PatientId
                         ORDER BY Predictions.CreatedAt DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvRecords.DataSource = dt;
                }
            }
        }
        private void btnBackRecords_Click(object sender, EventArgs e)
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

        private void btnDeletePrediction_Click(object sender, EventArgs e)
        {
            if (doctorMode)
            {
                MessageBox.Show("Doctors have view-only access.");
                return;
            }
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a prediction record.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this prediction?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                int predictionId = Convert.ToInt32(
                    dgvRecords.SelectedRows[0].Cells["PredictionId"].Value);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Predictions WHERE PredictionId = @PredictionId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@PredictionId", predictionId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Prediction deleted successfully!");
                LoadRecords();
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a prediction record.");
                return;
            }

            DataGridViewRow row = dgvRecords.SelectedRows[0];

            string details =
                "Prediction ID: " + row.Cells["PredictionId"].Value + "\n" +
                "Patient ID: " + row.Cells["PatientId"].Value + "\n" +
                "Patient Name: " + row.Cells["Name"].Value + "\n" +
                "Risk Level: " + row.Cells["RiskLevel"].Value + "\n" +
                "Risk Score: " + row.Cells["RiskScore"].Value + "\n" +
                "Recommendation: " + row.Cells["Recommendation"].Value + "\n" +
                "Created At: " + row.Cells["CreatedAt"].Value;

            MessageBox.Show(details, "Prediction Details");
        }
    }
}
