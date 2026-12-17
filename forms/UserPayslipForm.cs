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
    public partial class UserPayslipForm : Form
    {
        private int currentUserId;

        public UserPayslipForm(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            LoadMyPayslips();
            dgvMyPayslips.SelectionChanged += dgvMyPayslips_SelectionChanged;
            UpdatePayslipSummaryFromSelectedRow();
        }

        private void LoadMyPayslips()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = @"
                SELECT
                    payroll_id AS PayrollID,
                    CONCAT(
                        DATE_FORMAT(period_start, '%Y-%m-%d'),
                        ' - ',
                        DATE_FORMAT(period_end, '%Y-%m-%d')
                    ) AS PayrollPeriod,
                    payment_date AS PayDate,
                    basic_pay AS BasicSalary,
                    total_deductions AS Deductions,
                    net_pay AS NetSalary,
                    payroll_status AS PayslipStatus
                FROM payroll_records
                WHERE employee_id = (
                    SELECT employee_id
                    FROM employees
                    WHERE user_id = @userId
                    LIMIT 1
                )
                ORDER BY period_start DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        DataTable dt = new DataTable();

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                            MessageBox.Show("Payroll records found: " + dt.Rows.Count);
                        }

                        dgvMyPayslips.AutoGenerateColumns = false;

                        dgvMyPayslips.Columns[0].DataPropertyName = "PayrollPeriod";
                        dgvMyPayslips.Columns[1].DataPropertyName = "PayDate";
                        dgvMyPayslips.Columns[2].DataPropertyName = "BasicSalary";
                        dgvMyPayslips.Columns[3].DataPropertyName = "Deductions";
                        dgvMyPayslips.Columns[4].DataPropertyName = "NetSalary";
                        dgvMyPayslips.Columns[5].DataPropertyName = "PayslipStatus";

                        dgvMyPayslips.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payslips: " + ex.Message);
            }
        }

        private void LoadPayslipSummary()
        {
            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = @"
                SELECT
                    pr.basic_pay,
                    pr.total_deductions,
                    pr.net_pay
                FROM payroll_records pr
                INNER JOIN employees e
                    ON pr.employee_id = e.employee_id
                WHERE e.user_id = @userId
                ORDER BY pr.period_end DESC, pr.payroll_id DESC
                LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        conn.Open();

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblBasicSalaryValue.Text =
                                    "₱" + Convert.ToDecimal(reader["basic_pay"]).ToString("N2");

                                lblDeductionValue.Text =
                                    "₱" + Convert.ToDecimal(reader["total_deductions"]).ToString("N2");

                                lblNetSalaryValue.Text =
                                    "₱" + Convert.ToDecimal(reader["net_pay"]).ToString("N2");
                            }
                            else
                            {
                                lblBasicSalaryValue.Text = "₱0.00";
                                lblDeductionValue.Text = "₱0.00";
                                lblNetSalaryValue.Text = "₱0.00";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading payslip summary: " + ex.Message);
            }
        }

        private void dgvMyPayslips_SelectionChanged(object sender, EventArgs e)
        {
            UpdatePayslipSummaryFromSelectedRow();
        }

        private void UpdatePayslipSummaryFromSelectedRow()
        {
            if (dgvMyPayslips.CurrentRow == null)
                return;

            DataRowView selectedRow =
                dgvMyPayslips.CurrentRow.DataBoundItem as DataRowView;

            if (selectedRow == null)
                return;

            lblBasicSalaryValue.Text =
                "₱" + Convert.ToDecimal(selectedRow["BasicSalary"]).ToString("N2");

            lblDeductionValue.Text =
                "₱" + Convert.ToDecimal(selectedRow["Deductions"]).ToString("N2");

            lblNetSalaryValue.Text =
                "₱" + Convert.ToDecimal(selectedRow["NetSalary"]).ToString("N2");
        }
        private void UserPayslipForm_Load(object sender, EventArgs e)
        {

        }

        private void btnViewPayslip_Click(object sender, EventArgs e)
        {
            if (dgvMyPayslips.CurrentRow == null)
            {
                MessageBox.Show("Please select a payroll record first.");
                return;
            }

            DataRowView selectedRow =
                dgvMyPayslips.CurrentRow.DataBoundItem as DataRowView;

            if (selectedRow == null)
            {
                MessageBox.Show("Unable to retrieve the selected payroll record.");
                return;
            }

            int payrollId = Convert.ToInt32(selectedRow["PayrollID"]);

            try
            {
                using (MySqlConnection conn = DBConnection.GetConnection())
                {
                    string query = @"
            SELECT
                CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                pr.period_start,
                pr.period_end,
                pr.basic_pay,
                pr.overtime_pay,
                pr.other_allowances,
                pr.gross_pay,
                pr.total_deductions,
                pr.net_pay,
                pr.payroll_status
            FROM payroll_records pr
            INNER JOIN employees e ON pr.employee_id = e.employee_id
            WHERE pr.payroll_id = @payrollId
            AND e.user_id = @userId
            LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@payrollId", payrollId);
                        cmd.Parameters.AddWithValue("@userId", currentUserId);

                        conn.Open();

                        using (MySqlDataReader reader = cmd.ExecuteReader())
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
                                    MessageBoxIcon.Information
                                );
                            }
                            else
                            {
                                MessageBox.Show("Payslip record not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error viewing payslip: " + ex.Message);
            }
        }

        private void dgvMyPayslips_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}