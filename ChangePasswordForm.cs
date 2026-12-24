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
    public partial class ChangePasswordForm : Form
    {
        private bool doctorMode = false;

        public ChangePasswordForm() : this(false)
        {
        }

        public ChangePasswordForm(bool isDoctor)
        {
            InitializeComponent();

            doctorMode = isDoctor;
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string username = txtChangeUsername.Text.Trim();
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtChangeNewPassword.Text;
            string confirmPassword = txtConfirmChangePassword.Text;

            if (username == "" || currentPassword == "" ||
                newPassword == "" || confirmPassword == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (newPassword.Length < 8)
            {
                MessageBox.Show("New password must be at least 8 characters.");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New passwords do not match!");
                return;
            }

            if (currentPassword == newPassword)
            {
                MessageBox.Show("New password must be different from current password.");
                return;
            }

            string connectionString = @"Data Source=DESKTOP-DF0E776\SQLEXPRESS;Initial Catalog=DiabetesRiskDB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT PasswordHash, PasswordSalt FROM Users WHERE Username = @Username";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("User not found!");
                            return;
                        }

                        byte[] storedHash = (byte[])reader["PasswordHash"];
                        byte[] storedSalt = (byte[])reader["PasswordSalt"];

                        byte[] enteredHash = HashPassword(currentPassword, storedSalt);

                        if (!FixedTimeEquals(storedHash, enteredHash))
                        {
                            MessageBox.Show("Current password is incorrect!");
                            return;
                        }
                    }
                }

                byte[] newSalt = GenerateSalt();
                byte[] newHash = HashPassword(newPassword, newSalt);

                string updateQuery = @"UPDATE Users
                           SET PasswordHash = @PasswordHash,
                               PasswordSalt = @PasswordSalt
                           WHERE Username = @Username";

                using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                {
                    updateCmd.Parameters.AddWithValue("@Username", username);
                    updateCmd.Parameters.Add("@PasswordHash", System.Data.SqlDbType.VarBinary, 32).Value = newHash;
                    updateCmd.Parameters.Add("@PasswordSalt", System.Data.SqlDbType.VarBinary, 16).Value = newSalt;

                    int result = updateCmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Password Changed Successfully!");

                        LoginForm login = new LoginForm();
                        login.Show();
                        this.Close();
                    }
                }
            }
        }

        private void btnBackChange_Click(object sender, EventArgs e)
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
    }
}
