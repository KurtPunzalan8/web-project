
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using AutomatedPayrollSystem.Database;
using System.Data;

namespace AutomatedPayrollSystem.forms
{
    public partial class AttendanceManagementForm : Form
    {
        public AttendanceManagementForm()
        {
            InitializeComponent();
            LoadEmployees();
            LoadAttendanceRecords();
            txtAttendanceDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void LoadEmployees()
        {
            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT employee_id,
                       CONCAT(first_name, ' ', last_name) AS full_name
                FROM employees
                WHERE employment_status = 'Active'
                ORDER BY first_name";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cmbEmployee.DataSource = table;
                    cmbEmployee.DisplayMember = "full_name";
                    cmbEmployee.ValueMember = "employee_id";
                    cmbEmployee.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading employees: " + ex.Message);
                }
            }
        }

        private void LoadAttendanceRecords()
        {
            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT
                    a.attendance_id,
                    a.attendance_date AS Date,
                    CONCAT(e.first_name, ' ', e.last_name) AS EmployeeName,
                    a.attendance_status AS Status,
                    a.time_in AS TimeIn,
                    a.time_out AS TimeOut
                FROM attendance a
                INNER JOIN employees e
                    ON a.employee_id = e.employee_id
                ORDER BY a.attendance_date DESC";

                    MySqlDataAdapter adapter =
                        new MySqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvAttendanceRecords.AutoGenerateColumns = false;

                    ColDate.DataPropertyName = "Date";
                    ColEmployeeName.DataPropertyName = "EmployeeName";
                    ColStatus.DataPropertyName = "Status";
                    ColTimeIn.DataPropertyName = "TimeIn";
                    ColTimeOut.DataPropertyName = "TimeOut";

                    if (!dgvAttendanceRecords.Columns.Contains("colAttendanceID"))
                    {
                        DataGridViewTextBoxColumn idColumn =
                            new DataGridViewTextBoxColumn();

                        idColumn.Name = "colAttendanceID";
                        idColumn.DataPropertyName = "attendance_id";
                        idColumn.Visible = false;

                        dgvAttendanceRecords.Columns.Add(idColumn);
                    }

                    dgvAttendanceRecords.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading attendance records: " + ex.Message);
                }
            }
        }
        private void AttendanceManagementForm_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            if (!DateTime.TryParse(txtAttendanceDate.Text, out DateTime attendanceDate))
            {
                MessageBox.Show("Please enter a valid attendance date.");
                return;
            }

            if (!rbPresent.Checked && !rbAbsent.Checked)
            {
                MessageBox.Show("Please select Present or Absent.");
                return;
            }

            int employeeID = Convert.ToInt32(cmbEmployee.SelectedValue);

            string status = rbPresent.Checked ? "Present" : "Absent";

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string checkQuery = @"
                SELECT COUNT(*)
                FROM attendance
                WHERE employee_id = @employeeID
                AND attendance_date = @attendanceDate";

                    using (MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@employeeID", employeeID);
                        checkCommand.Parameters.AddWithValue("@attendanceDate", attendanceDate.Date);

                        if (Convert.ToInt32(checkCommand.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("An attendance record already exists for this employee on this date. Please use UPDATE instead.");
                            return;
                        }
                    }

                    string insertQuery = @"
                INSERT INTO attendance
                (employee_id, attendance_date, attendance_status)
                VALUES
                (@employeeID, @attendanceDate, @status)";

                    using (MySqlCommand command = new MySqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@employeeID", employeeID);
                        command.Parameters.AddWithValue("@attendanceDate", attendanceDate.Date);
                        command.Parameters.AddWithValue("@status", status);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Attendance saved successfully!");

                    LoadAttendanceRecords();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving attendance: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTimeIn_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            if (!rbPresent.Checked)
            {
                MessageBox.Show("Only employees marked as Present can record TIME IN.");
                return;
            }

            if (!DateTime.TryParse(txtAttendanceDate.Text, out DateTime attendanceDate))
            {
                MessageBox.Show("Please enter a valid attendance date.");
                return;
            }

            int employeeID = Convert.ToInt32(cmbEmployee.SelectedValue);

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string checkQuery = @"
                SELECT COUNT(*)
                FROM attendance
                WHERE employee_id = @employeeID
                AND attendance_date = @attendanceDate";

                    using (MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@employeeID", employeeID);
                        checkCommand.Parameters.AddWithValue("@attendanceDate", attendanceDate.Date);

                        if (Convert.ToInt32(checkCommand.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("An attendance record already exists for this employee on this date.");
                            return;
                        }
                    }

                    string insertQuery = @"
                INSERT INTO attendance
                (employee_id, attendance_date, time_in, attendance_status)
                VALUES
                (@employeeID, @attendanceDate, @timeIn, 'Present')";

                    using (MySqlCommand command = new MySqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@employeeID", employeeID);
                        command.Parameters.AddWithValue("@attendanceDate", attendanceDate.Date);
                        command.Parameters.AddWithValue("@timeIn", DateTime.Now.TimeOfDay);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("TIME IN recorded successfully!");

                    LoadAttendanceRecords();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error recording TIME IN: " + ex.Message);
                }
            }
        }

        private void btnTimeOut_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            if (!DateTime.TryParse(txtAttendanceDate.Text, out DateTime attendanceDate))
            {
                MessageBox.Show("Please enter a valid attendance date.");
                return;
            }

            int employeeID = Convert.ToInt32(cmbEmployee.SelectedValue);

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string checkQuery = @"
                SELECT COUNT(*)
                FROM attendance
                WHERE employee_id = @employeeID
                AND attendance_date = @attendanceDate
                AND time_in IS NOT NULL
                AND time_out IS NULL";

                    using (MySqlCommand checkCommand = new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@employeeID", employeeID);
                        checkCommand.Parameters.AddWithValue("@attendanceDate", attendanceDate.Date);

                        if (Convert.ToInt32(checkCommand.ExecuteScalar()) == 0)
                        {
                            MessageBox.Show("No active TIME IN record found. Please record TIME IN first.");
                            return;
                        }
                    }

                    string updateQuery = @"
                UPDATE attendance
                SET time_out = @timeOut
                WHERE employee_id = @employeeID
                AND attendance_date = @attendanceDate
                AND time_out IS NULL";

                    using (MySqlCommand command = new MySqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@employeeID", employeeID);
                        command.Parameters.AddWithValue("@attendanceDate", attendanceDate.Date);
                        command.Parameters.AddWithValue("@timeOut", DateTime.Now.TimeOfDay);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("TIME OUT recorded successfully!");

                    LoadAttendanceRecords();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error recording TIME OUT: " + ex.Message);
                }
            }
        }


        private void btnAttendanceUpdate_Click(object sender, EventArgs e)
        {
            if (dgvAttendanceRecords.CurrentRow == null)
            {
                MessageBox.Show("Please select an attendance record first.");
                return;
            }

            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            if (!DateTime.TryParse(txtAttendanceDate.Text, out DateTime attendanceDate))
            {
                MessageBox.Show("Please enter a valid attendance date.");
                return;
            }

            if (!rbPresent.Checked && !rbAbsent.Checked)
            {
                MessageBox.Show("Please select Present or Absent.");
                return;
            }

            int attendanceID = Convert.ToInt32(
                dgvAttendanceRecords.CurrentRow.Cells["colAttendanceID"].Value);

            int employeeID = Convert.ToInt32(cmbEmployee.SelectedValue);

            string status = rbPresent.Checked ? "Present" : "Absent";

            TimeSpan? timeIn = null;
            TimeSpan? timeOut = null;

            if (!string.IsNullOrWhiteSpace(txtTimeIn.Text))
            {
                if (!TimeSpan.TryParse(txtTimeIn.Text, out TimeSpan parsedTimeIn))
                {
                    MessageBox.Show("Please enter a valid Time In (HH:mm:ss).");
                    txtTimeIn.Focus();
                    return;
                }

                timeIn = parsedTimeIn;
            }

            if (!string.IsNullOrWhiteSpace(txtTimeOut.Text))
            {
                if (!TimeSpan.TryParse(txtTimeOut.Text, out TimeSpan parsedTimeOut))
                {
                    MessageBox.Show("Please enter a valid Time Out (HH:mm:ss).");
                    txtTimeOut.Focus();
                    return;
                }

                timeOut = parsedTimeOut;
            }

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                UPDATE attendance
                SET employee_id = @employeeID,
                    attendance_date = @attendanceDate,
                    attendance_status = @status,
                    time_in = @timeIn,
                    time_out = @timeOut
                WHERE attendance_id = @attendanceID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@employeeID", employeeID);
                        command.Parameters.AddWithValue("@attendanceDate", attendanceDate.Date);
                        command.Parameters.AddWithValue("@status", status);
                        command.Parameters.AddWithValue("@attendanceID", attendanceID);

                        command.Parameters.AddWithValue("@timeIn",
                            timeIn.HasValue ? (object)timeIn.Value : DBNull.Value);

                        command.Parameters.AddWithValue("@timeOut",
                            timeOut.HasValue ? (object)timeOut.Value : DBNull.Value);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Attendance updated successfully!");

                            txtTimeIn.Enabled = false;
                            txtTimeOut.Enabled = false;

                            LoadAttendanceRecords();
                        }
                        else
                        {
                            MessageBox.Show("No attendance record was updated.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating attendance: " + ex.ToString());
                }
            }
        }


        private void btnAttendance_Clear(object sender, EventArgs e)
        {
            txtAttendanceDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

            cmbEmployee.SelectedIndex = -1;

            rbPresent.Checked = false;
            rbAbsent.Checked = false;

            dgvAttendanceRecords.ClearSelection();

            MessageBox.Show("Fields cleared successfully.");

            txtTimeIn.Clear();
            txtTimeOut.Clear();

            txtTimeIn.Enabled = false;
            txtTimeOut.Enabled = false;
        }

        private void dgvAttendanceRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvAttendanceRecords.Rows[e.RowIndex];

            int attendanceID = Convert.ToInt32(row.Cells["colAttendanceID"].Value);

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT a.attendance_id,
                       a.attendance_date,
                       a.employee_id,
                       a.attendance_status
                FROM attendance a
                WHERE a.attendance_id = @attendanceID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@attendanceID", attendanceID);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtAttendanceDate.Text =
                                    Convert.ToDateTime(reader["attendance_date"]).ToString("yyyy-MM-dd");

                                cmbEmployee.SelectedValue =
                                    Convert.ToInt32(reader["employee_id"]);

                                string status = reader["attendance_status"].ToString();

                                rbPresent.Checked = status == "Present";
                                rbAbsent.Checked = status == "Absent";

                                txtTimeIn.Text = row.Cells["ColTimeIn"].Value == DBNull.Value
     ? ""
     : ((TimeSpan)row.Cells["ColTimeIn"].Value).ToString(@"hh\:mm\:ss");

                                txtTimeOut.Text = row.Cells["ColTimeOut"].Value == DBNull.Value
                                    ? ""
                                    : ((TimeSpan)row.Cells["ColTimeOut"].Value).ToString(@"hh\:mm\:ss");

                                txtTimeIn.Enabled = true;
                                txtTimeOut.Enabled = true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error selecting attendance record: " + ex.Message);
                }
            }
        }

        private void btnAttendanceDelete_Click(object sender, EventArgs e)
        {
            if (dgvAttendanceRecords.CurrentRow == null)
            {
                MessageBox.Show("Please select an attendance record first.");
                return;
            }

            int attendanceID = Convert.ToInt32(
                dgvAttendanceRecords.CurrentRow.Cells["colAttendanceID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this attendance record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    try
                    {
                        connection.Open();

                        string query = @"
                    DELETE FROM attendance
                    WHERE attendance_id = @attendanceID";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@attendanceID", attendanceID);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Attendance record deleted successfully!");

                                LoadAttendanceRecords();

                                txtAttendanceDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                                cmbEmployee.SelectedIndex = -1;
                                rbPresent.Checked = false;
                                rbAbsent.Checked = false;

                                txtTimeIn.Clear();
                                txtTimeOut.Clear();

                                txtTimeIn.Enabled = false;
                                txtTimeOut.Enabled = false;
                            }
                            else
                            {
                                MessageBox.Show("No attendance record was deleted.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting attendance: " + ex.Message);
                    }
                }
            }
        }

        private void pbCalendar_Click(object sender, EventArgs e)
        {

        }
    }
}