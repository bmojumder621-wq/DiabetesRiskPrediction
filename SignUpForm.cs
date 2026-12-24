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
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0;
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            string username = txtSignUpUsername.Text.Trim();
            string email = txtSignUpEmail.Text.Trim();
            string password = txtSignUpPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (username == "" || email == "" || password == "" || confirmPassword == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            string role = cmbRole.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(role))
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";

            byte[] salt = GenerateSalt();
            byte[] passwordHash = HashPassword(password, salt);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Users
                   (Username, Email, PasswordHash, PasswordSalt, Role)
                   VALUES
                   (@Username, @Email, @PasswordHash, @PasswordSalt, @Role)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.Add("@PasswordHash", System.Data.SqlDbType.VarBinary, 32).Value = passwordHash;
                    cmd.Parameters.Add("@PasswordSalt", System.Data.SqlDbType.VarBinary, 16).Value = salt;

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Account Created Successfully!");

                        LoginForm login = new LoginForm();
                        login.Show();
                        this.Close();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2601 || ex.Number == 2627)
                            MessageBox.Show("Username or Email already exists!");
                        else
                            MessageBox.Show("Database Error: " + ex.Message);
                    }
                }
            }
        }

        private byte[] GenerateSalt()
        {
            byte[] salt = new byte[16];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return salt;
        }

        private byte[] HashPassword(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, 100000, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(32);
            }
        }

        private void btnBackLogin_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}
