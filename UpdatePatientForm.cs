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
    public partial class UpdatePatientForm : Form
    {
        public UpdatePatientForm()
        {
            InitializeComponent();
        }

        private void btnBackUpdate_Click(object sender, EventArgs e)
        {
            MainForm dashboard = new MainForm();
            dashboard.Show();
            this.Close();
        }

        private void btnSearchPatient_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";

            int patientId;

            if (!int.TryParse(txtSearchPatientID.Text, out patientId))
            {
                MessageBox.Show("Please enter a valid Patient ID.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Patients WHERE PatientId = @PatientId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PatientId", patientId);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtUpdateName.Text = reader["Name"].ToString();
                            txtUpdateAge.Text = reader["Age"].ToString();
                            txtUpdateBMI.Text = reader["BMI"].ToString();
                            txtUpdateGlucose.Text = reader["Glucose"].ToString();
                            txtUpdateBloodPressure.Text = reader["BloodPressure"].ToString();
                            string gender = reader["Gender"].ToString();

                            rdoUpdateMale.Checked = (gender == "Male");
                            rdoUpdateFemale.Checked = (gender == "Female");

                            bool familyHistory = Convert.ToBoolean(reader["FamilyHistory"]);

                            rdoUpdateFamilyYes.Checked = familyHistory;
                            rdoUpdateFamilyNo.Checked = !familyHistory;

                            bool physicallyActive = Convert.ToBoolean(reader["PhysicallyActive"]);

                            rdoUpdateActiveYes.Checked = physicallyActive;
                            rdoUpdateActiveNo.Checked = !physicallyActive;
                        }
                        else
                        {
                            MessageBox.Show("Patient Not Found!");
                        }
                    }
                }
            }
        }

        private void btnUpdatePatient_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";

            int patientId;
            int age;
            string gender = "";

            if (rdoUpdateMale.Checked)
                gender = "Male";
            else if (rdoUpdateFemale.Checked)
                gender = "Female";

            string familyHistory = "";

            if (rdoUpdateFamilyYes.Checked)
                familyHistory = "Yes";
            else if (rdoUpdateFamilyNo.Checked)
                familyHistory = "No";

            string physicallyActive = "";

            if (rdoUpdateActiveYes.Checked)
                physicallyActive = "Yes";
            else if (rdoUpdateActiveNo.Checked)
                physicallyActive = "No";
            decimal bmi, glucose, bloodPressure;
            if (txtUpdateName.Text.Trim() == "" ||
                gender == "" ||
                familyHistory == "" ||
                physicallyActive == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            if (!int.TryParse(txtSearchPatientID.Text, out patientId) ||
                !int.TryParse(txtUpdateAge.Text, out age) ||
                !decimal.TryParse(txtUpdateBMI.Text, out bmi) ||
                !decimal.TryParse(txtUpdateGlucose.Text, out glucose) ||
                !decimal.TryParse(txtUpdateBloodPressure.Text, out bloodPressure))
            {
                MessageBox.Show("Please enter valid Patient ID and numeric values.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Patients SET
                     Name = @Name,
                     Age = @Age,
                     Gender = @Gender,
                     BMI = @BMI,
                     Glucose = @Glucose,
                     BloodPressure = @BloodPressure,
                     FamilyHistory = @FamilyHistory,
                     PhysicallyActive = @PhysicallyActive
                     WHERE PatientId = @PatientId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@PatientId", patientId);
                    cmd.Parameters.AddWithValue("@Name", txtUpdateName.Text);
                    cmd.Parameters.AddWithValue("@Age", age);
                    cmd.Parameters.AddWithValue("@BMI", bmi);
                    cmd.Parameters.AddWithValue("@Glucose", glucose);
                    cmd.Parameters.AddWithValue("@BloodPressure", bloodPressure);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@FamilyHistory", familyHistory == "Yes");
                    cmd.Parameters.AddWithValue("@PhysicallyActive", physicallyActive == "Yes");

                    con.Open();

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                        MessageBox.Show("Patient Updated Successfully!");
                    else
                        MessageBox.Show("Patient Not Found!");
                }
            }
        }

        
    }
}
