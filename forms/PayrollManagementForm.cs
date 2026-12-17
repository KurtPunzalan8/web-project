
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using AutomatedPayrollSystem.Database;
using System.Data;

namespace AutomatedPayrollSystem.forms
{
    public partial class PayrollManagementForm : Form
    {
        public PayrollManagementForm()
        {
            InitializeComponent();

            dgvPayrollRecords.CellClick += dgvPayrollRecords_CellClick;

            LoadPayrollRecords();
            cmbPayrollStatus.SelectedIndex = 0;

            DateTime today = DateTime.Today;

            DateTime periodStart;
            DateTime periodEnd;

            if (today.Day <= 15)
            {
                periodStart = new DateTime(today.Year, today.Month, 1);
                periodEnd = new DateTime(today.Year, today.Month, 15);
            }
            else
            {
                periodStart = new DateTime(today.Year, today.Month, 16);
                periodEnd = new DateTime(
                    today.Year,
                    today.Month,
                    DateTime.DaysInMonth(today.Year, today.Month));
            }

            txtPayrollPeriod.Text =
                periodStart.ToString("yyyy-MM-dd") +
                " to " +
                periodEnd.ToString("yyyy-MM-dd");
        }

        private void PayrollManagementForm_Load(object sender, EventArgs e)
        {
        }

        private void PayrollManagementForm_Load_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgcPayrollRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvPayrollRecords.Rows[e.RowIndex];

            txtPayrollEmployee.Text = row.Cells["ColEmployee"].Value?.ToString();
        }

        private void dgcPayrollRecords_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void LoadPayrollRecords()
        {
            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT
                    p.payroll_id,
                    CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                    CONCAT(
                        DATE_FORMAT(p.period_start, '%b %d, %Y'),
                        ' - ',
                        DATE_FORMAT(p.period_end, '%b %d, %Y')
                    ) AS payroll_period,
                    p.net_pay,
                    p.payroll_status
                FROM payroll_records p
                INNER JOIN employees e
                    ON p.employee_id = e.employee_id
                ORDER BY p.payroll_id DESC";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            dgvPayrollRecords.DataSource = null;
                            dgvPayrollRecords.AutoGenerateColumns = false;

                            ColEmployee.DataPropertyName = "employee_name";
                            ColPeriod.DataPropertyName = "payroll_period";
                            ColNetSalary.DataPropertyName = "net_pay";
                            ColStatus.DataPropertyName = "payroll_status";

                            dgvPayrollRecords.DataSource = table;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading payroll records: " + ex.Message);
                }
            }
        }


        private void btnCalculateSalary_Click(object sender, EventArgs e)
        {
            // Check employee name
            if (string.IsNullOrWhiteSpace(txtPayrollEmployee.Text))
            {
                MessageBox.Show("Please enter an employee name.");
                txtPayrollEmployee.Focus();
                return;
            }

            // Check payroll period
            string[] dates = txtPayrollPeriod.Text.Split(
                new string[] { " to " },
                StringSplitOptions.None);

            if (dates.Length != 2 ||
                !DateTime.TryParse(dates[0], out DateTime periodStart) ||
                !DateTime.TryParse(dates[1], out DateTime periodEnd))
            {
                MessageBox.Show(
                    "Please enter the payroll period in this format:\n" +
                    "2026-12-01 to 2026-12-15");
                txtPayrollPeriod.Focus();
                return;
            }

            if (periodStart.Date > periodEnd.Date)
            {
                MessageBox.Show("The start date cannot be later than the end date.");
                return;
            }

            // Check allowance
            decimal allowance = 0;

            if (!string.IsNullOrWhiteSpace(txtAllowance.Text) &&
                !decimal.TryParse(txtAllowance.Text, out allowance))
            {
                MessageBox.Show("Please enter a valid allowance amount.");
                txtAllowance.Focus();
                return;
            }

            // Check manual deductions
            decimal deduction = 0;

            if (!string.IsNullOrWhiteSpace(txtDeduction.Text) &&
                !decimal.TryParse(txtDeduction.Text, out deduction))
            {
                MessageBox.Show("Please enter a valid deduction amount.");
                txtDeduction.Focus();
                return;
            }

            if (allowance < 0 || deduction < 0)
            {
                MessageBox.Show("Allowance and deduction cannot be negative.");
                return;
            }

            int employeeID = 0;
            decimal monthlySalary = 0;
            decimal overtimeMultiplier = 0;
            decimal standardHoursPerDay = 0;

            // Retrieve employee salary settings
            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                e.employee_id,
                es.basic_rate,
                es.overtime_multiplier,
                es.standard_hours_per_day
            FROM employees e
            INNER JOIN employee_salaries es
                ON e.employee_id = es.employee_id
            WHERE CONCAT(e.first_name, ' ', e.last_name) = @employeeName
              AND es.pay_basis = 'Monthly'
              AND es.salary_status = 'Active'
            LIMIT 1";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@employeeName", txtPayrollEmployee.Text.Trim());

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            employeeID = Convert.ToInt32(reader["employee_id"]);
                            monthlySalary = Convert.ToDecimal(reader["basic_rate"]);
                            overtimeMultiplier = Convert.ToDecimal(reader["overtime_multiplier"]);
                            standardHoursPerDay = Convert.ToDecimal(reader["standard_hours_per_day"]);
                        }
                        else
                        {
                            MessageBox.Show(
                                "Employee not found or has no active monthly salary record.");
                            txtPayrollEmployee.Focus();
                            return;
                        }
                    }
                }
            }

            if (standardHoursPerDay <= 0 || overtimeMultiplier <= 0)
            {
                MessageBox.Show("Invalid employee salary settings.");
                return;
            }

            decimal semiMonthlySalary = monthlySalary / 2;

            txtBasicSalary.Text = semiMonthlySalary.ToString("N2");

            decimal absentDays = 0;
            decimal overtimeHours = 0;

            // Retrieve attendance and overtime hours
            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                SUM(
                    CASE
                        WHEN attendance_status = 'Absent' THEN 1
                        ELSE 0
                    END
                ) AS absent_days,

                SUM(
                    CASE
                        WHEN attendance_status = 'Present'
                             AND time_in IS NOT NULL
                             AND time_out IS NOT NULL
                        THEN GREATEST(
                            TIME_TO_SEC(TIMEDIFF(time_out, time_in)) / 3600
                            - @standardHours,
                            0
                        )
                        ELSE 0
                    END
                ) AS overtime_hours

            FROM attendance
            WHERE employee_id = @employeeID
              AND attendance_date BETWEEN @periodStart AND @periodEnd
              AND DAYOFWEEK(attendance_date) NOT IN (1, 7)";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employeeID", employeeID);
                    command.Parameters.AddWithValue("@periodStart", periodStart.Date);
                    command.Parameters.AddWithValue("@periodEnd", periodEnd.Date);
                    command.Parameters.AddWithValue("@standardHours", standardHoursPerDay);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            absentDays = reader["absent_days"] == DBNull.Value
                                ? 0
                                : Convert.ToDecimal(reader["absent_days"]);

                            overtimeHours = reader["overtime_hours"] == DBNull.Value
                                ? 0
                                : Convert.ToDecimal(reader["overtime_hours"]);
                        }
                    }
                }
            }

            // Calculate automatic overtime pay
            decimal hourlyRate = monthlySalary / (22 * standardHoursPerDay);

            decimal overtimePay =
                hourlyRate * overtimeMultiplier * overtimeHours;

            // Calculate absence deduction
            decimal dailyRate = monthlySalary / 22;

            decimal absenceDeduction = absentDays * dailyRate;

            // Calculate gross pay and net salary
            decimal grossPay = semiMonthlySalary + overtimePay + allowance;

            decimal totalDeductions = absenceDeduction + deduction;

            decimal netSalary = grossPay - totalDeductions;

            // Display results
            txtOverTime.Text = overtimePay.ToString("N2");
            txtAllowance.Text = allowance.ToString("N2");
            txtDeduction.Text = totalDeductions.ToString("N2");
            txtNetSalary.Text = netSalary.ToString("N2");
        }


        private void btnSaveSalary_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPayrollEmployee.Text) ||
        string.IsNullOrWhiteSpace(txtPayrollPeriod.Text) ||
        string.IsNullOrWhiteSpace(txtBasicSalary.Text) ||
        string.IsNullOrWhiteSpace(txtNetSalary.Text))
            {
                MessageBox.Show("Please calculate the salary first.");
                return;
            }

            string[] dates = txtPayrollPeriod.Text.Split(
                new string[] { " to " },
                StringSplitOptions.None);

            if (dates.Length != 2 ||
                !DateTime.TryParse(dates[0], out DateTime periodStart) ||
                !DateTime.TryParse(dates[1], out DateTime periodEnd))
            {
                MessageBox.Show("Invalid payroll period.");
                return;
            }

            decimal basicPay = decimal.Parse(txtBasicSalary.Text);
            decimal overtimePay = decimal.Parse(txtOverTime.Text);
            decimal allowance = decimal.Parse(txtAllowance.Text);
            decimal totalDeductions = decimal.Parse(txtDeduction.Text);
            decimal netPay = decimal.Parse(txtNetSalary.Text);
            decimal grossPay = basicPay + overtimePay + allowance;

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string employeeQuery = @"
                SELECT employee_id
                FROM employees
                WHERE CONCAT(first_name, ' ', last_name) = @employeeName
                LIMIT 1";

                    int employeeID;

                    using (MySqlCommand employeeCommand =
                           new MySqlCommand(employeeQuery, connection))
                    {
                        employeeCommand.Parameters.AddWithValue(
                            "@employeeName", txtPayrollEmployee.Text.Trim());

                        object result = employeeCommand.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Employee not found.");
                            return;
                        }

                        employeeID = Convert.ToInt32(result);
                    }

                    string duplicateQuery = @"
                SELECT COUNT(*)
                FROM payroll_records
                WHERE employee_id = @employeeID
                  AND period_start = @periodStart
                  AND period_end = @periodEnd";

                    using (MySqlCommand duplicateCommand =
                           new MySqlCommand(duplicateQuery, connection))
                    {
                        duplicateCommand.Parameters.AddWithValue("@employeeID", employeeID);
                        duplicateCommand.Parameters.AddWithValue("@periodStart", periodStart.Date);
                        duplicateCommand.Parameters.AddWithValue("@periodEnd", periodEnd.Date);

                        int count = Convert.ToInt32(duplicateCommand.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show(
                                "Payroll already exists for this employee and period.");
                            return;
                        }
                    }

                    string insertQuery = @"
                INSERT INTO payroll_records
                (employee_id, period_start, period_end,
                 basic_pay, overtime_pay, other_allowances,
                 gross_pay, total_deductions, net_pay, payroll_status)
                VALUES
                (@employeeID, @periodStart, @periodEnd,
                 @basicPay, @overtimePay, @allowance,
                 @grossPay, @totalDeductions, @netPay, 'Draft')";

                    using (MySqlCommand command =
                           new MySqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@employeeID", employeeID);
                        command.Parameters.AddWithValue("@periodStart", periodStart.Date);
                        command.Parameters.AddWithValue("@periodEnd", periodEnd.Date);
                        command.Parameters.AddWithValue("@basicPay", basicPay);
                        command.Parameters.AddWithValue("@overtimePay", overtimePay);
                        command.Parameters.AddWithValue("@allowance", allowance);
                        command.Parameters.AddWithValue("@grossPay", grossPay);
                        command.Parameters.AddWithValue("@totalDeductions", totalDeductions);
                        command.Parameters.AddWithValue("@netPay", netPay);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Payroll saved successfully!");

                    LoadPayrollRecords();
                    ClearPayrollFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving payroll: " + ex.Message);
                }
            }
        }

        private void ClearPayrollFields()
        {
            txtPayrollEmployee.Clear();
            txtBasicSalary.Clear();
            txtOverTime.Clear();
            txtAllowance.Clear();
            txtDeduction.Clear();
            txtNetSalary.Clear();

            DateTime today = DateTime.Today;

            DateTime periodStart;
            DateTime periodEnd;

            if (today.Day <= 15)
            {
                periodStart = new DateTime(today.Year, today.Month, 1);
                periodEnd = new DateTime(today.Year, today.Month, 15);
            }
            else
            {
                periodStart = new DateTime(today.Year, today.Month, 16);
                periodEnd = new DateTime(
                    today.Year,
                    today.Month,
                    DateTime.DaysInMonth(today.Year, today.Month));
            }

            txtPayrollPeriod.Text =
                periodStart.ToString("yyyy-MM-dd") +
                " to " +
                periodEnd.ToString("yyyy-MM-dd");

            cmbPayrollStatus.SelectedIndex = 0;
        }


        private void btnUpdatePayrollStatus_Click(object sender, EventArgs e)
        {
            if (dgvPayrollRecords.CurrentRow == null)
            {
                MessageBox.Show("Please select a payroll record first.");
                return;
            }

            if (cmbPayrollStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a payroll status.");
                return;
            }

            decimal basicPay, overtimePay, allowance, totalDeductions;

            if (!decimal.TryParse(txtBasicSalary.Text, out basicPay) ||
                !decimal.TryParse(txtOverTime.Text, out overtimePay) ||
                !decimal.TryParse(txtAllowance.Text, out allowance) ||
                !decimal.TryParse(txtDeduction.Text, out totalDeductions))
            {
                MessageBox.Show("Please enter valid payroll amounts.");
                return;
            }

            if (basicPay < 0 || overtimePay < 0 ||
                allowance < 0 || totalDeductions < 0)
            {
                MessageBox.Show("Payroll amounts cannot be negative.");
                return;
            }

            int payrollID = Convert.ToInt32(
                dgvPayrollRecords.CurrentRow.Cells["colPayrollID"].Value);

            string status = cmbPayrollStatus.SelectedItem.ToString();

            decimal grossPay = basicPay + overtimePay + allowance;
            decimal netPay = grossPay - totalDeductions;

            txtNetSalary.Text = netPay.ToString("N2");

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                    UPDATE payroll_records
                    SET basic_pay = @basicPay,
                        overtime_pay = @overtimePay,
                        other_allowances = @allowance,
                        gross_pay = @grossPay,
                        total_deductions = @totalDeductions,
                        net_pay = @netPay,
                        payroll_status = @status,
                        payment_date = CASE
                            WHEN @status = 'Paid' THEN CURDATE()
                            ELSE NULL
                        END
                    WHERE payroll_id = @payrollID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@basicPay", basicPay);
                        command.Parameters.AddWithValue("@overtimePay", overtimePay);
                        command.Parameters.AddWithValue("@allowance", allowance);
                        command.Parameters.AddWithValue("@grossPay", grossPay);
                        command.Parameters.AddWithValue("@totalDeductions", totalDeductions);
                        command.Parameters.AddWithValue("@netPay", netPay);
                        command.Parameters.AddWithValue("@status", status);
                        command.Parameters.AddWithValue("@payrollID", payrollID);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Payroll updated successfully!");

                            LoadPayrollRecords();
                        }
                        else
                        {
                            MessageBox.Show("No payroll record was updated.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating payroll: " + ex.Message);
                }
            }
        }

        private void btnSaveSalary_Click_1(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPayrollRecords.CurrentRow == null)
            {
                MessageBox.Show("Please select a payroll record first.");
                return;
            }

            int payrollID = Convert.ToInt32(
                dgvPayrollRecords.CurrentRow.Cells["colPayrollID"].Value);

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this payroll record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                DELETE FROM payroll_records
                WHERE payroll_id = @payrollID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@payrollID", payrollID);

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Payroll record deleted successfully!");
                            LoadPayrollRecords();
                        }
                        else
                        {
                            MessageBox.Show("No payroll record was deleted.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting payroll record: " + ex.Message);
                }
            }
        }

        private void btnViewPayroll_Click(object sender, EventArgs e)
        {
            if (dgvPayrollRecords.CurrentRow == null)
            {
                MessageBox.Show("Please select a payroll record first.");
                return;
            }

            int payrollID = Convert.ToInt32(
                dgvPayrollRecords.CurrentRow.Cells["colPayrollID"].Value);

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT
                    CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                    p.period_start,
                    p.period_end,
                    p.basic_pay,
                    p.overtime_pay,
                    p.other_allowances,
                    p.total_deductions,
                    p.gross_pay,
                    p.net_pay,
                    p.payroll_status
                FROM payroll_records p
                INNER JOIN employees e
                    ON p.employee_id = e.employee_id
                WHERE p.payroll_id = @payrollID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@payrollID", payrollID);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string payslip =
                                    "          EMPLOYEE PAYSLIP\n" +
                                    "================================\n\n" +
                                    "Employee: " + reader["employee_name"] + "\n" +
                                    "Payroll Period: " +
                                    Convert.ToDateTime(reader["period_start"]).ToString("MMM dd, yyyy") +
                                    " - " +
                                    Convert.ToDateTime(reader["period_end"]).ToString("MMM dd, yyyy") +
                                    "\n\n" +
                                    "--------------------------------\n" +
                                    "Basic Salary:       ₱" + Convert.ToDecimal(reader["basic_pay"]).ToString("N2") + "\n" +
                                    "Overtime Pay:       ₱" + Convert.ToDecimal(reader["overtime_pay"]).ToString("N2") + "\n" +
                                    "Allowances:         ₱" + Convert.ToDecimal(reader["other_allowances"]).ToString("N2") + "\n" +
                                    "--------------------------------\n" +
                                    "Gross Pay:          ₱" + Convert.ToDecimal(reader["gross_pay"]).ToString("N2") + "\n" +
                                    "Deductions:         ₱" + Convert.ToDecimal(reader["total_deductions"]).ToString("N2") + "\n" +
                                    "================================\n" +
                                    "NET SALARY:         ₱" + Convert.ToDecimal(reader["net_pay"]).ToString("N2") + "\n" +
                                    "================================\n\n" +
                                    "Payroll Status: " + reader["payroll_status"] + "\n";

                                MessageBox.Show(
                                    payslip,
                                    "Employee Payslip",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Payslip record not found.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error viewing payslip: " + ex.Message);
                }
            }

        }

        private void dgvPayrollRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int payrollID = Convert.ToInt32(
                dgvPayrollRecords.Rows[e.RowIndex].Cells["colPayrollID"].Value
            );

            using (MySqlConnection connection = DBConnection.GetConnection())
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT
                    CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                    p.period_start,
                    p.period_end,
                    p.basic_pay,
                    p.payroll_status
                FROM payroll_records p
                INNER JOIN employees e
                    ON p.employee_id = e.employee_id
                WHERE p.payroll_id = @payrollID";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@payrollID", payrollID);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtPayrollEmployee.Text =
                                    reader["employee_name"].ToString();

                                DateTime startDate =
                                    Convert.ToDateTime(reader["period_start"]);

                                DateTime endDate =
                                    Convert.ToDateTime(reader["period_end"]);

                                txtPayrollPeriod.Text =
                                startDate.ToString("yyyy-MM-dd") + " to " +
                                endDate.ToString("yyyy-MM-dd");

                                txtBasicSalary.Text =
                                    Convert.ToDecimal(reader["basic_pay"]).ToString("N2");

                                cmbPayrollStatus.SelectedItem =
                                    reader["payroll_status"].ToString();

                                // Clear manually entered amounts
                                txtOverTime.Clear();
                                txtAllowance.Clear();
                                txtDeduction.Clear();
                                txtNetSalary.Clear();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading selected payroll: " + ex.Message);
                }
            }
        }
    }

}
