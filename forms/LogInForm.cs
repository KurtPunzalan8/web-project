
using AutomatedPayrollSystem.Database;
using AutomatedPayrollSystem.Services;
using MySql.Data.MySqlClient;
using System;
using System.Security.Policy;
using System.Windows.Forms;

namespace AutomatedPayrollSystem.forms
{
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }
            int roleId = 0;
            int userId = 0;
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT u.user_id, u.password_hash, u.account_status,
                    u.role_id, r.role_name
                 FROM users u
                 INNER JOIN roles r ON u.role_id = r.role_id
                 WHERE u.username = @username
                 LIMIT 1";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Invalid username or password.");
                                return;
                            }

                            string passwordHash = reader["password_hash"]?.ToString() ?? "";
                            string status = reader["account_status"]?.ToString() ?? "";
                            roleId = Convert.ToInt32(reader["role_id"]);
                            userId = Convert.ToInt32(reader["user_id"]);
                            string roleName = reader["role_name"]?.ToString() ?? "";

                            if (status != "Active")
                            {
                                MessageBox.Show("Your account is inactive.");
                                return;
                            }

                            if (!PasswordService.VerifyPassword(password, passwordHash))
                            {
                                MessageBox.Show("Invalid username or password.");
                                return;
                            }
                        }
                    }
                }

                MessageBox.Show("Login successful! Welcome, " + username);

                this.Hide();

                if (roleId == 5) // SUPERADMIN
                {
                    using (Dashboard dashboard = new Dashboard(roleId, userId))
                    {
                        dashboard.ShowDialog();
                    }
                }
                else if (roleId == 1) // ADMIN
                {
                    using (Dashboard dashboard = new Dashboard(roleId, userId))
                    {
                        dashboard.ShowDialog();
                    }
                }
                else if (roleId == 6) // USER
                {
                    using (UserDashboard dashboard = new UserDashboard(userId))
                    {
                        dashboard.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("This role has not been configured yet.");
                }

                this.Show();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }

        // Existing Designer event handlers
        private void pnlLogIn_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void txtusername_TextChanged(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}
