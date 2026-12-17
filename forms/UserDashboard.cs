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
    public partial class UserDashboard : Form
    {
        private int currentUserId;

        public UserDashboard(int userId)
        {
            InitializeComponent();

            btnLogout.Click += btnLogout_Click;

            currentUserId = userId;

            LoadDashboardSummary();
            LoadLatestNetPay();

            // Sidebar navigation
            btnDashboard.Click += btnDashboard_Click;
            btnMyProfile.Click += btnMyProfile_Click;
            btnMyAttendance.Click += btnMyAttendance_Click;
            btnMyPayslip.Click += btnMyPayslips_Click;


            // Dashboard quick links
            btnGoToProfile.Click += btnMyProfile_Click;
            btnGoToAttendance.Click += btnMyAttendance_Click;
            btnGoToPayslip.Click += btnMyPayslips_Click;
        }

        private void LoadDashboardSummary()
        {
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    SUM(CASE
                        WHEN a.attendance_status IN ('Present', 'Late')
                        THEN 1 ELSE 0
                    END) AS present_days,

                    SUM(CASE
                        WHEN a.attendance_status = 'Absent'
                        THEN 1 ELSE 0
                    END) AS absent_days

                FROM employees e
                LEFT JOIN attendance a
                    ON e.employee_id = a.employee_id
                WHERE e.user_id = @userId";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", currentUserId);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int presentDays = reader["present_days"] == DBNull.Value
                                    ? 0 : Convert.ToInt32(reader["present_days"]);

                                int absentDays = reader["absent_days"] == DBNull.Value
                                    ? 0 : Convert.ToInt32(reader["absent_days"]);

                                dgvPresentDays.Rows.Clear();
                                dgvDaysAbsent.Rows.Clear();

                                dgvPresentDays.Rows.Add("Days Present", presentDays);
                                dgvDaysAbsent.Rows.Add("Days Absent", absentDays);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard summary: " + ex.Message);
            }
        }

        private void LoadLatestNetPay()
        {
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT pr.net_pay
                FROM payroll_records pr
                INNER JOIN employees e
                    ON pr.employee_id = e.employee_id
                WHERE e.user_id = @userId
                ORDER BY pr.period_end DESC, pr.payroll_id DESC
                LIMIT 1";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", currentUserId);

                        object result = command.ExecuteScalar();

                        decimal netPay = result == null || result == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(result);

                        dgvLatestNetPay.Rows.Clear();
                        dgvLatestNetPay.Rows.Add("Latest Net Pay", "₱" + netPay.ToString("N2"));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading latest net pay: " + ex.Message);
            }
        }

        private void OpenChildForm(Form childForm)
        {
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            HighlightButton(btnDashboard);

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(pnlDashboardContent);
            pnlDashboardContent.Visible = true;
        }

        private void btnMyProfile_Click(object sender, EventArgs e)
        {
            HighlightButton(btnMyProfile);
            OpenChildForm(new UserProfileForm(currentUserId));
        }

        private void btnMyAttendance_Click(object sender, EventArgs e)
        {
            HighlightButton(btnMyAttendance);
            OpenChildForm(new UserAttendanceForm(currentUserId));
        }

        private void btnMyPayslips_Click(object sender, EventArgs e)
        {
            HighlightButton(btnMyPayslip);
            OpenChildForm(new UserPayslipForm(currentUserId));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            HighlightButton(btnLogout);

            DialogResult result = MessageBox.Show(
       "Are you sure you want to log out?",
       "Confirm Logout",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question
   );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void HighlightButton(Button selectedButton)
        {

            btnDashboard.BackColor = Color.FromArgb(0, 0, 64);
            btnMyProfile.BackColor = Color.FromArgb(0, 0, 64);
            btnMyAttendance.BackColor = Color.FromArgb(0, 0, 64);
            btnMyPayslip.BackColor = Color.FromArgb(0, 0, 64);
            btnLogout.BackColor = Color.FromArgb(0, 0, 64);

            selectedButton.BackColor = Color.FromArgb(0, 120, 215);
        }
    }
}