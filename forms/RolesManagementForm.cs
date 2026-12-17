using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using AutomatedPayrollSystem.Database;

namespace AutomatedPayrollSystem.forms
{
    public partial class RolesManagementForm : Form
    {
        public RolesManagementForm()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT role_id, role_name FROM roles ORDER BY role_id";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvRoles.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading roles: " + ex.Message);
            }
        }

        private void btnClearRole_Click(object sender, EventArgs e)
        {
            txtRoleName.Clear();
            dgvRoles.ClearSelection();
        }

        private void btnAddRole_Click(object sender, EventArgs e)
        {
            string roleName = txtRoleName.Text.Trim();

            if (string.IsNullOrWhiteSpace(roleName))
            {
                MessageBox.Show("Please enter a role name.");
                return;
            }

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = "INSERT INTO roles (role_name) VALUES (@roleName)";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@roleName", roleName);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Role added successfully!");

                txtRoleName.Clear();
                LoadRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding role: " + ex.Message);
            }
        }

        private void btnUpdateRole_Click(object sender, EventArgs e)
        {
            if (dgvRoles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a role from the table.");
                return;
            }

            int roleId = Convert.ToInt32(
                dgvRoles.SelectedRows[0].Cells["colRoleId"].Value
            );

            string roleName = txtRoleName.Text.Trim();

            if (string.IsNullOrWhiteSpace(roleName))
            {
                MessageBox.Show("Please enter the new role name.");
                return;
            }

            if (roleId == 1 || roleId == 5 || roleId == 6)
            {
                MessageBox.Show("The main system roles cannot be renamed.");
                return;
            }

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = "UPDATE roles SET role_name = @roleName WHERE role_id = @roleId";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@roleName", roleName);
                        command.Parameters.AddWithValue("@roleId", roleId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Role updated successfully!");

                txtRoleName.Clear();
                LoadRoles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating role: " + ex.Message);
            }
        }

        private void dgvRoles_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRoles.SelectedRows.Count > 0)
            {
                txtRoleName.Text = dgvRoles.SelectedRows[0]
                    .Cells["colRoleName"].Value?.ToString() ?? "";
            }
        }
    }
}
