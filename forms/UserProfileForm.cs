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
    public partial class UserProfileForm : Form
    {
        private int currentUserId;

        public UserProfileForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            LoadEmployeeProfile();
        }

        private void LoadEmployeeProfile()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = @"
                SELECT
                    e.employee_code,
                    CONCAT(e.first_name, ' ', e.last_name) AS full_name,
                    p.position_name,
                    e.phone,
                    e.address,
                    e.employment_status
                FROM employees e
                LEFT JOIN positions p ON e.position_id = p.position_id
                WHERE e.user_id = @userId
                LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        conn.Open();

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblEmployeeIdValue.Text = reader["employee_code"].ToString();
                                lblFullNameValue.Text = reader["full_name"].ToString();
                                lblPositionValue.Text = reader["position_name"].ToString();
                                lblContactNumberValue.Text = reader["phone"].ToString();
                                lblAddressValue.Text = reader["address"].ToString();
                                lblEmploymentStatusValue.Text = reader["employment_status"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No employee profile is linked to this account.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message);
            }
        }
    }
}
