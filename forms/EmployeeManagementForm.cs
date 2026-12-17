using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using AutomatedPayrollSystem.Database;
using System.Linq;
namespace AutomatedPayrollSystem.forms
{
    public partial class EmployeeManagementForm : Form
    {
        private int currentRoleId;

        public EmployeeManagementForm(int roleId)
        {
            InitializeComponent();

            currentRoleId = roleId;

            LoadEmployees();
            LoadPositions();

            btnDelete.Visible = (currentRoleId == 5);

        }

        private void EmployeeManagementForm_Load(object sender, EventArgs e)
        {

        }


        private void LoadEmployees()
        {
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    e.employee_id,
                    CONCAT(e.first_name, ' ', e.last_name) AS full_name,
                    COALESCE(p.position_name, 'Not Assigned') AS position_name,
                    e.employment_status
                FROM employees e
                LEFT JOIN positions p
                    ON e.position_id = p.position_id
                ORDER BY e.employee_id ASC";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        dgvEmployees.DataSource = null;
                        dgvEmployees.Rows.Clear();

                        while (reader.Read())
                        {
                            dgvEmployees.Rows.Add(
                                reader["employee_id"],
                                reader["full_name"],
                                reader["position_name"],
                                reader["employment_status"]
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load employee records: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void LoadPositions()
        {
            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT position_id, position_name
                FROM positions
                ORDER BY position_name ASC";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable positionsTable = new DataTable();
                        positionsTable.Load(reader);

                        cmbPosition.DataSource = positionsTable;
                        cmbPosition.DisplayMember = "position_name";
                        cmbPosition.ValueMember = "position_id";
                        cmbPosition.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load positions: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmployeeID.Clear();
            txtFullName.Clear();
            txtContactNo.Clear();
            txtAddress.Clear();
            txtSearchEmployee.Clear();

            cmbPosition.SelectedIndex = -1;

            LoadEmployees();

            dgvEmployees.ClearSelection();
        }




        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string contactNo = txtContactNo.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter the employee's full name.");
                txtFullName.Focus();
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(contactNo, @"^09\d{9}$"))
            {
                MessageBox.Show(
                    "Please enter a valid Philippine mobile number (11 digits starting with 09)."
                );
                txtContactNo.Focus();
                return;
            }

            int lastSpace = fullName.LastIndexOf(' ');

            if (lastSpace <= 0 || lastSpace == fullName.Length - 1)
            {
                MessageBox.Show("Please enter both first name and last name.");
                txtFullName.Focus();
                return;
            }

            string firstName = fullName.Substring(0, lastSpace).Trim();
            string lastName = fullName.Substring(lastSpace + 1).Trim();

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string checkQuery = @"
                        SELECT COUNT(*)
                        FROM employees
                        WHERE LOWER(CONCAT(first_name, ' ', last_name))
                        = LOWER(@fullName)";

                            using (MySqlCommand checkCommand =
                                new MySqlCommand(checkQuery, connection, transaction))
                            {
                                checkCommand.Parameters.AddWithValue("@fullName", fullName);

                                int existingEmployee = Convert.ToInt32(
                                    checkCommand.ExecuteScalar()
                                );

                                if (existingEmployee > 0)
                                {
                                    transaction.Rollback();

                                    MessageBox.Show(
                                        "An employee with this full name already exists.",
                                        "Duplicate Employee",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning
                                    );

                                    txtFullName.Focus();
                                    return;
                                }
                            }

                            string employeeCode = "EMP" +
                                DateTime.Now.ToString("yyyyMMddHHmmssfff");

                            string employeeQuery = @"
                        INSERT INTO employees
                        (employee_code, first_name, last_name, phone,
                         address, position_id, employment_status)
                        VALUES
                        (@employee_code, @first_name, @last_name, @phone,
                         @address, @position_id, 'Active')";

                            long employeeID;

                            using (MySqlCommand command =
                                new MySqlCommand(employeeQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@employee_code", employeeCode);
                                command.Parameters.AddWithValue("@first_name", firstName);
                                command.Parameters.AddWithValue("@last_name", lastName);
                                command.Parameters.AddWithValue("@phone", contactNo);
                                command.Parameters.AddWithValue("@address", address);

                                object positionID = cmbPosition.SelectedValue;

                                if (cmbPosition.SelectedIndex == -1 ||
                                    positionID == null ||
                                    positionID == DBNull.Value)
                                {
                                    command.Parameters.AddWithValue(
                                        "@position_id", DBNull.Value);
                                }
                                else
                                {
                                    command.Parameters.AddWithValue(
                                        "@position_id", positionID);
                                }

                                command.ExecuteNonQuery();
                                employeeID = command.LastInsertedId;
                            }

                            string salaryQuery = @"
                        INSERT INTO employee_salaries
                        (
                            employee_id,
                            pay_basis,
                            basic_rate,
                            overtime_multiplier,
                            standard_hours_per_day,
                            effective_date,
                            end_date,
                            salary_status
                        )
                        VALUES
                        (
                            @employeeID,
                            'Monthly',
                            19693.00,
                            1.25,
                            8.00,
                            CURDATE(),
                            NULL,
                            'Active'
                        )";

                            using (MySqlCommand salaryCommand =
                                new MySqlCommand(salaryQuery, connection, transaction))
                            {
                                salaryCommand.Parameters.AddWithValue(
                                    "@employeeID", employeeID);

                                salaryCommand.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Employee and default salary record saved successfully!"
                );

                LoadEmployees();

                txtEmployeeID.Clear();
                txtFullName.Clear();
                cmbPosition.SelectedIndex = -1;
                txtContactNo.Clear();
                txtAddress.Clear();

                txtFullName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save employee: " + ex.Message,
                    "Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter the employee's full name.");
                txtFullName.Focus();
                return;
            }

            string[] nameParts = txtFullName.Text.Trim().Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries
            );

            if (nameParts.Length < 2)
            {
                MessageBox.Show("Please enter both first name and last name.");
                return;
            }

            string firstName = nameParts[0];
            string lastName = string.Join(" ", nameParts.Skip(1));

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();


                    string checkQuery = @"
    SELECT COUNT(*)
    FROM employees
    WHERE LOWER(CONCAT(first_name, ' ', last_name)) = LOWER(@fullName)
      AND employee_id <> @employeeID";

                    using (MySqlCommand checkCommand =
                        new MySqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@fullName", txtFullName.Text.Trim());
                        checkCommand.Parameters.AddWithValue(
                            "@employeeID",
                            Convert.ToInt32(txtEmployeeID.Text)
                        );

                        int existingEmployee = Convert.ToInt32(
                            checkCommand.ExecuteScalar()
                        );

                        if (existingEmployee > 0)
                        {
                            MessageBox.Show(
                                "Another employee already uses this full name.",
                                "Duplicate Employee",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            txtFullName.Focus();
                            return;
                        }
                    }


                    string query = @"
                UPDATE employees
                SET first_name = @firstName,
                    last_name = @lastName,
                    phone = @phone,
                    address = @address,
                    position_id = @positionID
                WHERE employee_id = @employeeID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@firstName", firstName);
                        command.Parameters.AddWithValue("@lastName", lastName);
                        command.Parameters.AddWithValue("@phone", txtContactNo.Text.Trim());
                        command.Parameters.AddWithValue("@address", txtAddress.Text.Trim());

                        if (cmbPosition.SelectedIndex == -1)
                            command.Parameters.AddWithValue("@positionID", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@positionID", cmbPosition.SelectedValue);

                        command.Parameters.AddWithValue(
                            "@employeeID",
                            Convert.ToInt32(txtEmployeeID.Text)
                        );

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Employee information updated successfully!");

                            LoadEmployees();

                            txtEmployeeID.Clear();
                            txtFullName.Clear();
                            cmbPosition.SelectedIndex = -1;
                            txtContactNo.Clear();
                            txtAddress.Clear();

                            txtFullName.Focus();
                        }
                        else
                        {
                            MessageBox.Show("No changes were made.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update employee: " + ex.Message);
            }
        }



        private void dgvEmployeeMAnagement(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

            txtEmployeeID.Text = row.Cells["colEmployeeID"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["colName"].Value?.ToString() ?? "";

            txtContactNo.Clear();
            txtAddress.Clear();
            cmbPosition.SelectedIndex = -1;

        }


        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int employeeID = Convert.ToInt32(
                dgvEmployees.Rows[e.RowIndex].Cells["colEmployeeID"].Value
            );

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    first_name,
                    last_name,
                    phone,
                    address,
                    position_id
                FROM employees
                WHERE employee_id = @employeeID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@employeeID", employeeID);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtEmployeeID.Text = employeeID.ToString();

                                txtFullName.Text =
                                    reader["first_name"].ToString() + " " +
                                    reader["last_name"].ToString();

                                txtContactNo.Text = reader["phone"]?.ToString() ?? "";
                                txtAddress.Text = reader["address"]?.ToString() ?? "";

                                if (reader["position_id"] == DBNull.Value)
                                {
                                    cmbPosition.SelectedIndex = -1;
                                }
                                else
                                {
                                    cmbPosition.SelectedValue = reader["position_id"];
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load employee details: " + ex.Message);
            }
        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "\"Are you sure you want to deactivate this employee?\"?",
                "\"Confirm Deactivation\"",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                    UPDATE employees
                    SET employment_status = 'Inactive'
                    WHERE employee_id = @employeeID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@employeeID",
                            Convert.ToInt32(txtEmployeeID.Text)
                        );

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Employee deactivated successfully!");

                            LoadEmployees();
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("Employee was not found.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "\"Unable to deactivate employee: \" + ex.Message " + ex.Message +
                    "\n\nIf this employee has attendance or payroll records, deletion may be restricted."
                );
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchEmployee.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter an Employee ID or Name to search.");
                txtSearchEmployee.Focus();
                return;
            }

            try
            {
                using (MySqlConnection connection = DBConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    employee_id AS ID,
                    CONCAT(first_name, ' ', last_name) AS Name,
                    COALESCE(p.position_name, 'Not Assigned') AS Position,
                    employment_status AS Status
                FROM employees e
                LEFT JOIN positions p ON e.position_id = p.position_id
                WHERE CAST(e.employee_id AS CHAR) LIKE @search
                   OR CONCAT(e.first_name, ' ', e.last_name) LIKE @search
                   OR e.employee_code LIKE @search";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", "%" + searchText + "%");

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            dgvEmployees.DataSource = table;
                        }
                    }
                }

                if (dgvEmployees.Rows.Count == 0)
                {
                    MessageBox.Show("No matching employee found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }



        private void ClearFields()
        {
            txtEmployeeID.Clear();
            txtFullName.Clear();
            txtContactNo.Clear();
            txtAddress.Clear();
            txtSearchEmployee.Clear();

            cmbPosition.SelectedIndex = -1;

            LoadEmployees();
            dgvEmployees.ClearSelection();
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Add Employee button clicked!");

            ClearFields();
            txtFullName.Focus();
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentRoleId != 5)
            {
                MessageBox.Show("Only SuperAdmin can delete employees.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            using (MySqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                string query = "SELECT employment_status, user_id FROM employees WHERE employee_id = @id";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtEmployeeID.Text);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Employee not found.");
                            return;
                        }

                        string status = reader["employment_status"].ToString();
                        object userResult = reader["user_id"];

                        if (status != "Inactive")
                        {
                            MessageBox.Show("Only inactive employees can be deleted.");
                            return;
                        }

                        if (userResult != DBNull.Value)
                        {
                            MessageBox.Show("This employee still has a linked user account. Please remove the account link first.");
                            return;
                        }
                    }
                }

                string checkHistory = @"
            SELECT
            (SELECT COUNT(*) FROM attendance WHERE employee_id = @id) +
            (SELECT COUNT(*) FROM payroll_records WHERE employee_id = @id)";

                using (MySqlCommand historyCmd = new MySqlCommand(checkHistory, conn))
                {
                    historyCmd.Parameters.AddWithValue("@id", txtEmployeeID.Text);

                    int historyCount = Convert.ToInt32(historyCmd.ExecuteScalar());

                    if (historyCount > 0)
                    {
                        MessageBox.Show("This employee has attendance or payroll records. Deletion is not allowed to protect historical records.");
                        return;
                    }
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to permanently delete this inactive employee?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                using (MySqlCommand salaryCmd = new MySqlCommand(
                    "DELETE FROM employee_salaries WHERE employee_id = @id", conn))
                {
                    salaryCmd.Parameters.AddWithValue("@id", txtEmployeeID.Text);
                    salaryCmd.ExecuteNonQuery();
                }

                using (MySqlCommand deleteCmd = new MySqlCommand(
                    "DELETE FROM employees WHERE employee_id = @id AND employment_status = 'Inactive'", conn))
                {
                    deleteCmd.Parameters.AddWithValue("@id", txtEmployeeID.Text);

                    int affectedRows = deleteCmd.ExecuteNonQuery();

                    if (affectedRows > 0)
                    {
                        MessageBox.Show("Inactive employee successfully deleted.");
                        LoadEmployees();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Employee could not be deleted.");
                    }
                }
            }
        }

        private void btnActivate_Click(object sender, EventArgs e)
        {
            if (currentRoleId != 1 && currentRoleId != 5)
            {
                MessageBox.Show("Only Admin and SuperAdmin can activate employees.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmployeeID.Text))
            {
                MessageBox.Show("Please select an employee first.");
                return;
            }

            using (MySqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();

                string query = @"
            UPDATE employees
            SET employment_status = 'Active'
            WHERE employee_id = @id
            AND employment_status = 'Inactive'";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", txtEmployeeID.Text);

                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Employee successfully activated!");
                        LoadEmployees();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Employee is already active or was not found.");
                    }
                }
            }
        }
    }
}
