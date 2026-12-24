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
    public partial class ReportForm : Form
    {
        private bool doctorMode = false;

        public ReportForm() : this(false)
        {
        }

        public ReportForm(bool isDoctor)
        {
            InitializeComponent();

            doctorMode = isDoctor;

            LoadReports();
        }

        private void LoadReports()
        {
            string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT
                         Patients.PatientId,
                         Patients.Name,
                         Patients.Age,
                         Patients.Gender,
                         Predictions.RiskLevel,
                         Predictions.RiskScore,
                         Predictions.Recommendation,
                         Predictions.CreatedAt
                         FROM Patients
                         INNER JOIN Predictions
                         ON Patients.PatientId = Predictions.PatientId
                         ORDER BY Predictions.CreatedAt DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvReports.DataSource = dt;
                }
            }
        }

        private void btnBackReport_Click(object sender, EventArgs e)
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
    }
}
