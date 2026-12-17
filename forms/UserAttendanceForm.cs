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
    public partial class UserAttendanceForm : Form
    {
        private int currentUserId;

        public UserAttendanceForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            LoadMyAttendance();
            LoadAttendanceSummary();
        }

        private void LoadMyAttendance()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = @"
                    SELECT
                        a.attendance_date AS Date,
                        a.time_in AS TimeIn,
                        a.time_out AS TimeOut,
                        TIMESTAMPDIFF(MINUTE, a.time_in, a.time_out) / 60.0 AS `Total Hours`,
                        a.attendance_status AS Status
                    FROM attendance a
                    INNER JOIN employees e ON a.employee_id = e.employee_id
                    WHERE e.user_id = @userId
                    ORDER BY a.attendance_date DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        DataTable dt = new DataTable();

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        dgvMyAttendance.AutoGenerateColumns = false;
                        dgvMyAttendance.DataSource = dt;

                        dgvMyAttendance.Columns["ColAttendanceDate"].DataPropertyName = "Date";
                        dgvMyAttendance.Columns["ColTimeIn"].DataPropertyName = "TimeIn";
                        dgvMyAttendance.Columns["ColTimeOut"].DataPropertyName = "TimeOut";
                        dgvMyAttendance.Columns["ColTotalHours"].DataPropertyName = "Total Hours";
                        dgvMyAttendance.Columns["ColAttendanceStatus"].DataPropertyName = "Status";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance: " + ex.Message);
            }
        }

        private void LoadAttendanceSummary()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = @"
                SELECT
                    SUM(CASE
                        WHEN attendance_status IN ('Present', 'Late')
                        THEN 1
                        WHEN attendance_status = 'Half Day'
                        THEN 0.5
                        ELSE 0
                    END) AS DaysPresent,

                    SUM(CASE
                        WHEN attendance_status = 'Absent'
                        THEN 1
                        ELSE 0
                    END) AS DaysAbsent,

                    COALESCE(
                        SUM(
                            CASE
                                WHEN time_in IS NOT NULL
                                     AND time_out IS NOT NULL
                                THEN TIMESTAMPDIFF(
                                    MINUTE, time_in, time_out
                                ) / 60.0
                                ELSE 0
                            END
                        ), 0
                    ) AS TotalHours

                FROM attendance a
                INNER JOIN employees e
                    ON a.employee_id = e.employee_id
                WHERE e.user_id = @userId";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        conn.Open();

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal present = reader["DaysPresent"] == DBNull.Value
                                    ? 0 : Convert.ToDecimal(reader["DaysPresent"]);

                                decimal absent = reader["DaysAbsent"] == DBNull.Value
                                    ? 0 : Convert.ToDecimal(reader["DaysAbsent"]);

                                decimal hours = Convert.ToDecimal(reader["TotalHours"]);

                                lblDaysPresentSummaryValue.Text = present.ToString("0.##");
                                lblDaysAbsentSummaryValue.Text = absent.ToString("0.##");
                                lblTotalHoursSummaryValue.Text = hours.ToString("N2");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendance summary: " + ex.Message);
            }
        }

        private void lblDaysPresentSummary_Click(object sender, EventArgs e)
        {

        }
    }
}
