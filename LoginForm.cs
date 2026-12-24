using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace DiabetesRiskPrediction
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT PasswordHash, PasswordSalt, Role FROM Users WHERE Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            byte[] storedHash = (byte[])reader["PasswordHash"];
                            byte[] storedSalt = (byte[])reader["PasswordSalt"];
                            string role = reader["Role"].ToString();

                            byte[] enteredHash;

                            using (var pbkdf2 = new Rfc2898DeriveBytes(
                                password, storedSalt, 100000, HashAlgorithmName.SHA256))
                            {
                                enteredHash = pbkdf2.GetBytes(32);
                            }

                            if (FixedTimeEquals(storedHash, enteredHash))
                            {
                                if (role == "Doctor")
                                {
                                    MessageBox.Show("Doctor Login Successful!");

                                    DoctorForm doctor = new DoctorForm();
                                    doctor.Show();
                                    this.Hide();
                                }
                                else if (role == "Patient")
                                {
                                    MessageBox.Show("Patient Login Successful!");

                                    MainForm dashboard = new MainForm();
                                    dashboard.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Invalid User Role!");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid Username or Password!");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password!");
                        }
                    }
                }
            }
        }

        private bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int result = 0;

            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }

            return result == 0;
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            SignUpForm signup = new SignUpForm();
            signup.Show();
            this.Hide();
        }

        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            ForgotPasswordForm forgot = new ForgotPasswordForm();
            forgot.Show();
            this.Hide();
        }
    }
}
