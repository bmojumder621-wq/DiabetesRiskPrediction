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
    public partial class PredictionForm : Form
    {
        public PredictionForm()
        {
            InitializeComponent();

            
        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientID.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                string.IsNullOrWhiteSpace(txtBMI.Text) ||
                string.IsNullOrWhiteSpace(txtGlucose.Text) ||
                string.IsNullOrWhiteSpace(txtBloodPressure.Text) ||
                (!rdoFamilyYes.Checked && !rdoFamilyNo.Checked))
            {
                MessageBox.Show("Please fill all data.");
                return;
            }

            int patientId = int.Parse(txtPatientID.Text);
            int age = int.Parse(txtAge.Text);
            double bmi = double.Parse(txtBMI.Text);
            double glucose = double.Parse(txtGlucose.Text);

            int score = 0;

            if (age >= 45)
                score++;

            if (bmi >= 25)
                score++;

            if (glucose >= 126)
                score += 2;

            if (rdoFamilyYes.Checked)
                score++;

            string risk;

            if (score >= 3)
                risk = "High Risk";
            else if (score >= 1)
                risk = "Moderate Risk";
            else
                risk = "Low Risk";

            string recommendation;

            if (risk == "High Risk")
                recommendation = "Consult a healthcare professional.";
            else if (risk == "Moderate Risk")
                recommendation = "Maintain a healthy lifestyle and monitor health.";
            else
                recommendation = "Continue healthy habits and regular checkups.";

            lblRiskResult.Text = "Prediction Result: " + risk;

            string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Predictions
                (PatientId, RiskLevel, RiskScore, Recommendation, CreatedAt)
                VALUES
                (@PatientId, @RiskLevel, @RiskScore, @Recommendation, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PatientId", patientId);
                    cmd.Parameters.AddWithValue("@RiskLevel", risk);
                    cmd.Parameters.AddWithValue("@RiskScore", score);
                    cmd.Parameters.AddWithValue("@Recommendation", recommendation);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Prediction Saved Successfully!\nRisk Level: " + risk);

            txtPatientID.Clear();
            txtAge.Clear();
            txtBMI.Clear();
            txtGlucose.Clear();
            txtBloodPressure.Clear();

            rdoFamilyYes.Checked = false;
            rdoFamilyNo.Checked = false;

            lblRiskResult.Text = "Prediction Result: Not Calculated";
        }

        private void btnClearPrediction_Click(object sender, EventArgs e)
        {
            txtPatientID.Clear();
            txtAge.Clear();
            txtBMI.Clear();
            txtGlucose.Clear();
            txtBloodPressure.Clear();

            rdoFamilyYes.Checked = false;
            rdoFamilyNo.Checked = false;

            lblRiskResult.Text = "Prediction Result: Not Calculated";
        }

        private void btnBackPrediction_Click(object sender, EventArgs e)
        {
            MainForm dashboard = new MainForm();
            dashboard.Show();
            this.Close();
        }
    }
}
