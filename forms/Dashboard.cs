
using AutomatedPayrollSystem.Database;
using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AutomatedPayrollSystem.forms
{
    public partial class Dashboard : Form
    {
        private int currentRoleId;
        private int currentUserId;

        public Dashboard(int roleId, int userId)
        {
            InitializeComponent();

            currentRoleId = roleId;
            currentUserId = userId;

            btnSystemSettings.Visible = (currentRoleId == 5);

            HighlightButton(btnDashboard);
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
        }


        private void LoadDashboardData()
        {
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    // TOTAL EMPLOYEES
                    string query = "SELECT COUNT(*) FROM employees";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        int totalEmployees = Convert.ToInt32(command.ExecuteScalar());
                        lblTotalEmployees.Text = totalEmployees.ToString();
                    }

                    // PRESENT TODAY
                    string presentQuery = @"
                SELECT COUNT(*)
                FROM attendance
                WHERE attendance_date = CURDATE()
                AND attendance_status = 'Present'";

                    using (MySqlCommand presentCommand = new MySqlCommand(presentQuery, connection))
                    {
                        int presentToday = Convert.ToInt32(presentCommand.ExecuteScalar());
                        lblPresentTodayCount.Text = presentToday.ToString();

                        // ABSENT TODAY
                        string absentQuery = @"
                SELECT COUNT(*)
                FROM attendance
                WHERE attendance_date = CURDATE()
                AND attendance_status = 'Absent'";

                        using (MySqlCommand absentCommand = new MySqlCommand(absentQuery, connection))
                        {
                            int absentToday = Convert.ToInt32(absentCommand.ExecuteScalar());
                            lblAbsentTodayCount.Text = absentToday.ToString();


                            // TOTAL PAYROLL (ESTIMATED)
                            string payrollQuery = @"
                SELECT COALESCE(SUM(net_pay), 0)
                FROM payroll_records";

                            using (MySqlCommand payrollCommand = new MySqlCommand(payrollQuery, connection))
                            {
                                decimal totalPayroll = Convert.ToDecimal(payrollCommand.ExecuteScalar());

                                lblTotalPayrollCount.Text = "₱" + totalPayroll.ToString("N2");
                            }

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard Error: " + ex.Message);
            }
        }


        private void lblPresentTodayCount_Click(object sender, EventArgs e)
        {
        }

        private void btnManageEmployees_Click(object sender, EventArgs e)
        {
            HighlightButton(btnEmployees);
            OpenChildForm(new EmployeeManagementForm(currentRoleId));
        }

        private void btnManageAttendance_Click(object sender, EventArgs e)
        {
            HighlightButton(btnAttendance);
            OpenChildForm(new AttendanceManagementForm());
        }

        private void btnViewPayroll_Click(object sender, EventArgs e)
        {
            HighlightButton(btnPayroll);
            OpenChildForm(new PayrollManagementForm());
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            HighlightButton(btnEmployees);

            OpenChildForm(new EmployeeManagementForm(currentRoleId));

        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            HighlightButton(btnAttendance);

            OpenChildForm(new AttendanceManagementForm());
        }

        private void btnPayroll_Click(object sender, EventArgs e)
        {
            HighlightButton(btnPayroll);

            OpenChildForm(new PayrollManagementForm());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            HighlightButton(btnDashboard);
            // Remove opened child forms
            for (int i = pnlContent.Controls.Count - 1; i >= 0; i--)
            {
                Control control = pnlContent.Controls[i];

                if (control is Form)
                {
                    pnlContent.Controls.Remove(control);
                    control.Dispose();
                }
            }

            // Show Dashboard content again
            pnlDashboardContent.Visible = true;
            pnlDashboardContent.BringToFront();
            LoadDashboardData();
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
            // Reset sidebar button colors
            btnDashboard.BackColor = Color.FromArgb(0, 0, 64);
            btnEmployees.BackColor = Color.FromArgb(0, 0, 64);
            btnAttendance.BackColor = Color.FromArgb(0, 0, 64);
            btnPayroll.BackColor = Color.FromArgb(0, 0, 64);

            // Highlight selected button
            selectedButton.BackColor = Color.FromArgb(0, 120, 215);
        }



        private void OpenChildForm(Form childForm)
        {
            foreach (Control control in pnlContent.Controls)
            {
                if (control is Form)
                {
                    control.Dispose();
                }
            }

            pnlDashboardContent.Visible = false;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void lblTotalEmployees_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnSystemSettings_Click(object sender, EventArgs e)
        {
            HighlightButton(btnSystemSettings);
            OpenChildForm(new SystemSettingsForm(currentUserId));
        }

        private void lblTotalEmployees_Click_1(object sender, EventArgs e)
        {

        }

        private void lblEmployees_Click(object sender, EventArgs e)
        {

        }

        private void dgvTotalEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}