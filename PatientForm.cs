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
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();

            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPatientName.Clear();
            txtAge.Clear();
            txtBMI.Clear();
            txtGlucose.Clear();
            txtBloodPressure.Clear();

            rdoMale.Checked = false;
            rdoFemale.Checked = false;

            rdoFamilyYes.Checked = false;
            rdoFamilyNo.Checked = false;

            rdoActiveYes.Checked = false;
            rdoActiveNo.Checked = false;
        }

        private void btnSavePatient_Click(object sender, EventArgs e)
        {
            try
            {
                string gender = "";

                if (rdoMale.Checked)
                    gender = "Male";
                else if (rdoFemale.Checked)
                    gender = "Female";

                string familyHistory = "";

                if (rdoFamilyYes.Checked)
                    familyHistory = "Yes";
                else if (rdoFamilyNo.Checked)
                    familyHistory = "No";

                string physicallyActive = "";

                if (rdoActiveYes.Checked)
                    physicallyActive = "Yes";
                else if (rdoActiveNo.Checked)
                    physicallyActive = "No";

                if (txtPatientName.Text.Trim() == "" ||
                    txtAge.Text.Trim() == "" ||
                    gender == "" ||
                    txtBMI.Text.Trim() == "" ||
                    txtGlucose.Text.Trim() == "" ||
                    txtBloodPressure.Text.Trim() == "" ||
                    familyHistory == "" ||
                    physicallyActive == "")
                {
                    MessageBox.Show("Please fill in all required fields.");
                    return;
                }

                int age;
                decimal bmi, glucose, bloodPressure;

                if (!int.TryParse(txtAge.Text, out age) ||
                    !decimal.TryParse(txtBMI.Text, out bmi) ||
                    !decimal.TryParse(txtGlucose.Text, out glucose) ||
                    !decimal.TryParse(txtBloodPressure.Text, out bloodPressure))
                {
                    MessageBox.Show("Please enter valid numeric values.");
                    return;
                }

                string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Patients
            (Name, Age, Gender, BMI, Glucose, BloodPressure, FamilyHistory, PhysicallyActive)
            VALUES
            (@Name, @Age, @Gender, @BMI, @Glucose, @BloodPressure, @FamilyHistory, @PhysicallyActive)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtPatientName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Age", age);
                        cmd.Parameters.AddWithValue("@Gender", gender);
                        cmd.Parameters.AddWithValue("@BMI", bmi);
                        cmd.Parameters.AddWithValue("@Glucose", glucose);
                        cmd.Parameters.AddWithValue("@BloodPressure", bloodPressure);
                        cmd.Parameters.AddWithValue("@FamilyHistory", familyHistory == "Yes");
                        cmd.Parameters.AddWithValue("@PhysicallyActive", physicallyActive == "Yes");

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Patient Saved Successfully!");

                txtPatientName.Clear();
                txtAge.Clear();
                txtBMI.Clear();
                txtGlucose.Clear();
                txtBloodPressure.Clear();

                rdoMale.Checked = false;
                rdoFemale.Checked = false;
                rdoFamilyYes.Checked = false;
                rdoFamilyNo.Checked = false;
                rdoActiveYes.Checked = false;
                rdoActiveNo.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Patient Save Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm dashboard = new MainForm();
            dashboard.Show();
            this.Close();
        }

        
    }
}
