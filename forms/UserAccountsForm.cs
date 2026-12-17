using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using AutomatedPayrollSystem.Database;
using AutomatedPayrollSystem.Services;

namespace AutomatedPayrollSystem.forms
{
    public partial class UserAccountsForm : Form
    {
        private int currentUserId;

        public UserAccountsForm(int userId)
        {
            InitializeComponent();

            currentUserId = userId;

            dgvUserAccounts.AutoGenerateColumns = false;

            LoadEmployees();
            LoadUserAccounts();
        }

        private void LoadEmployees()
        {
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT employee_id,
                       CONCAT(employee_code, ' - ', first_name, ' ', last_name) AS employee_name
                FROM employees
                WHERE user_id IS NULL
                AND employment_status = 'Active'
                ORDER BY first_name, last_name";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            cmbLinkedEmployees.DataSource = table;
                            cmbLinkedEmployees.DisplayMember = "employee_name";
                            cmbLinkedEmployees.ValueMember = "employee_id";
                            cmbLinkedEmployees.SelectedIndex = -1;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employees: " + ex.Message);
            }
        }

        private void LoadUserAccounts()
        {
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT u.user_id,
                       u.username,
                       r.role_name,
                       u.account_status
                FROM users u
                INNER JOIN roles r ON u.role_id = r.role_id
                ORDER BY u.user_id";

                    using (MySqlDataAdapter adapter =
                           new MySqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvUserAccounts.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user accounts: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            int roleId = 0;

            if (rbSuperAdmin.Checked)
                roleId = 5;
            else if (rbAdmin.Checked)
                roleId = 1;
            else if (rbUser.Checked)
                roleId = 6;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a password.");
                return;
            }

            if (roleId == 0)
            {
                MessageBox.Show("Please select an account role.");
                return;
            }

            if (roleId == 6 && cmbLinkedEmployees.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee for the USER account.");
                return;
            }

            int? employeeId = null;

            if (cmbLinkedEmployees.SelectedIndex != -1)
            {
                employeeId = Convert.ToInt32(cmbLinkedEmployees.SelectedValue);
            }

            string passwordHash = PasswordService.HashPassword(password);

            string accountStatus = chkAccountActive.Checked
                ? "Active"
                : "Inactive";

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        long userId = 0;
                        string query = @"
                    INSERT INTO users
                    (username, password_hash, role_id, account_status)
                    VALUES
                    (@username, @passwordHash, @roleId, @accountStatus)";

                        using (MySqlCommand command = new MySqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@username", username);
                            command.Parameters.AddWithValue("@passwordHash", passwordHash);
                            command.Parameters.AddWithValue("@roleId", roleId);
                            command.Parameters.AddWithValue("@accountStatus", accountStatus);

                            command.ExecuteNonQuery();
                            userId = command.LastInsertedId;
                        }

                        if (employeeId.HasValue)
                        {
                            string employeeQuery = @"
                        UPDATE employees
                        SET user_id = @userId
                        WHERE employee_id = @employeeId
                        AND user_id IS NULL";

                            using (MySqlCommand employeeCommand =
                                   new MySqlCommand(employeeQuery, connection, transaction))
                            {
                                employeeCommand.Parameters.AddWithValue("@userId", userId);
                                employeeCommand.Parameters.AddWithValue("@employeeId", employeeId.Value);

                                if (employeeCommand.ExecuteNonQuery() != 1)
                                {
                                    throw new Exception("The selected employee is already linked to another account.");
                                }
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("User account created successfully!");

                txtUsername.Clear();
                txtPassword.Clear();
                cmbLinkedEmployees.SelectedIndex = -1;
                rbAdmin.Checked = true;
                chkAccountActive.Checked = true;

                LoadEmployees();
                LoadUserAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating user account: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvUserAccounts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account to update.");
                return;
            }

            int userId = Convert.ToInt32(
                dgvUserAccounts.SelectedRows[0].Cells["colUserId"].Value
            );

            string username = txtUsername.Text.Trim();

            int roleId = 0;

            if (rbSuperAdmin.Checked)
                roleId = 5;
            else if (rbAdmin.Checked)
                roleId = 1;
            else if (rbUser.Checked)
                roleId = 6;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            if (roleId == 0)
            {
                MessageBox.Show("Please select a role.");
                return;
            }

            string status = chkAccountActive.Checked ? "Active" : "Inactive";
            string password = txtPassword.Text.Trim();

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                    UPDATE users
                    SET username = @username,
                        role_id = @roleId,
                        account_status = @status,
                        password_hash = COALESCE(@passwordHash, password_hash)
                    WHERE user_id = @userId";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@roleId", roleId);
                        command.Parameters.AddWithValue("@status", status);

                        if (!string.IsNullOrWhiteSpace(password))
                        {
                            command.Parameters.AddWithValue(
                            "@passwordHash",
                            string.IsNullOrWhiteSpace(password)
                                ? (object)DBNull.Value
                                : PasswordService.HashPassword(password)
                        );

                            command.Parameters.AddWithValue("@userId", userId);

                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("User account updated successfully!");

                    LoadUserAccounts();
                    LoadEmployees();
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating account: " + ex.Message);
            }
        }

        private void dgvUserAccounts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUserAccounts.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvUserAccounts.SelectedRows[0];

            txtUsername.Text = row.Cells["colUsername"].Value?.ToString() ?? "";

            string roleName = row.Cells["colRole"].Value?.ToString() ?? "";

            rbSuperAdmin.Checked = roleName == "SUPERADMIN";
            rbAdmin.Checked = roleName == "Administrator";
            rbUser.Checked = roleName == "USER";

            string status = row.Cells["colStatus"].Value?.ToString() ?? "";

            chkAccountActive.Checked = status == "Active";

            txtPassword.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUserAccounts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account to delete.");
                return;
            }

            int userId = Convert.ToInt32(
                dgvUserAccounts.SelectedRows[0].Cells["colUserId"].Value
            );

            string username = txtUsername.Text.Trim();

            if (userId == currentUserId)
            {
                MessageBox.Show("You cannot delete your own logged-in account.");
                return;
            }

            if (rbSuperAdmin.Checked)
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
            SELECT COUNT(*)
            FROM users
            WHERE role_id = 5
            AND account_status = 'Active'";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        int activeSuperAdmins = Convert.ToInt32(command.ExecuteScalar());

                        if (activeSuperAdmins <= 1)
                        {
                            MessageBox.Show("You cannot delete the last active SUPERADMIN account.");
                            return;
                        }
                    }
                }
            }
            if (username.Equals("superadmin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("The main SUPERADMIN account cannot be deleted.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to permanently delete this account?\n\n" +
                "The linked employee record will be preserved, but unlinked.",
                "Confirm Account Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        string unlinkQuery = @"
                    UPDATE employees
                    SET user_id = NULL
                    WHERE user_id = @userId";

                        using (MySqlCommand unlinkCommand =
                               new MySqlCommand(unlinkQuery, connection, transaction))
                        {
                            unlinkCommand.Parameters.AddWithValue("@userId", userId);
                            unlinkCommand.ExecuteNonQuery();
                        }

                        string deleteQuery = @"
                    DELETE FROM users
                    WHERE user_id = @userId
                    AND role_id NOT IN (1, 5)";

                        using (MySqlCommand deleteCommand =
                               new MySqlCommand(deleteQuery, connection, transaction))
                        {
                            deleteCommand.Parameters.AddWithValue("@userId", userId);

                            if (deleteCommand.ExecuteNonQuery() != 1)
                            {
                                throw new Exception(
                                    "This account cannot be deleted. Main administrator accounts are protected."
                                );
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("User account deleted successfully!");

                txtUsername.Clear();
                txtPassword.Clear();
                cmbLinkedEmployees.SelectedIndex = -1;

                LoadEmployees();
                LoadUserAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting account: " + ex.Message);
            }
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (dgvUserAccounts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account first.");
                return;
            }

            int userId = Convert.ToInt32(
                dgvUserAccounts.SelectedRows[0].Cells["colUserId"].Value
            );

            string username = txtUsername.Text.Trim();

            if (userId == currentUserId)
            {
                MessageBox.Show("You cannot deactivate your own logged-in account.");
                return;
            }

            if (rbSuperAdmin.Checked)
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
            SELECT COUNT(*)
            FROM users
            WHERE role_id = 5
            AND account_status = 'Active'";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        int activeSuperAdmins = Convert.ToInt32(command.ExecuteScalar());

                        if (activeSuperAdmins <= 1)
                        {
                            MessageBox.Show("You cannot deactivate the last active SUPERADMIN account.");
                            return;
                        }
                    }
                }
            }

            if (username.Equals("superadmin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("The main SUPERADMIN account cannot be deactivated.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to deactivate this account?",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                UPDATE users
                SET account_status = 'Inactive'
                WHERE user_id = @userId";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Account deactivated successfully!");

                LoadUserAccounts();
                LoadEmployees();
                txtUsername.Clear();
                txtPassword.Clear();
                cmbLinkedEmployees.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deactivating account: " + ex.Message);
            }
        }

        private void cmbLinkedEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void rbUser_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dgvUserAccounts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
