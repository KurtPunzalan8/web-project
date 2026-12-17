namespace AutomatedPayrollSystem.forms
{
    partial class PayrollManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPayrollEmployee = new TextBox();
            txtPayrollPeriod = new TextBox();
            lblPayrollEmployee = new Label();
            lblPayrollPeriod = new Label();
            btnCalculateSalary = new Button();
            pnlPayrollInfo = new Panel();
            pnlSalaryDetails = new Panel();
            btnViewPayslip = new Button();
            btnDelete = new Button();
            btnSaveSalary = new Button();
            cmbPayrollStatus = new ComboBox();
            btnUpdatePayrollStatus = new Button();
            txtOverTime = new TextBox();
            lblOverTime = new Label();
            lblSalaryDetails = new Label();
            dgvPayrollRecords = new DataGridView();
            ColEmployee = new DataGridViewTextBoxColumn();
            ColPayrollId = new DataGridViewTextBoxColumn();
            ColPeriod = new DataGridViewTextBoxColumn();
            ColNetSalary = new DataGridViewTextBoxColumn();
            ColStatus = new DataGridViewTextBoxColumn();
            txtNetSalary = new TextBox();
            txtDeduction = new TextBox();
            txtAllowance = new TextBox();
            lblPayrollRecords = new Label();
            txtBasicSalary = new TextBox();
            lblDeduction = new Label();
            lblNetSalary = new Label();
            lblAllowance = new Label();
            lblBasicSalary = new Label();
            pnlPayrollInfo.SuspendLayout();
            pnlSalaryDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayrollRecords).BeginInit();
            SuspendLayout();
            // 
            // txtPayrollEmployee
            // 
            txtPayrollEmployee.Location = new Point(159, 23);
            txtPayrollEmployee.Name = "txtPayrollEmployee";
            txtPayrollEmployee.Size = new Size(357, 20);
            txtPayrollEmployee.TabIndex = 0;
            // 
            // txtPayrollPeriod
            // 
            txtPayrollPeriod.Location = new Point(159, 75);
            txtPayrollPeriod.Name = "txtPayrollPeriod";
            txtPayrollPeriod.PlaceholderText = "YYYY-MM-DD to YYYY-MM-DD";
            txtPayrollPeriod.Size = new Size(357, 20);
            txtPayrollPeriod.TabIndex = 1;
            // 
            // lblPayrollEmployee
            // 
            lblPayrollEmployee.AutoSize = true;
            lblPayrollEmployee.Location = new Point(38, 26);
            lblPayrollEmployee.Name = "lblPayrollEmployee";
            lblPayrollEmployee.Size = new Size(56, 13);
            lblPayrollEmployee.TabIndex = 2;
            lblPayrollEmployee.Text = "Employee:";
            // 
            // lblPayrollPeriod
            // 
            lblPayrollPeriod.AutoSize = true;
            lblPayrollPeriod.Location = new Point(38, 83);
            lblPayrollPeriod.Name = "lblPayrollPeriod";
            lblPayrollPeriod.Size = new Size(74, 13);
            lblPayrollPeriod.TabIndex = 3;
            lblPayrollPeriod.Text = "Payroll Period:";
            // 
            // btnCalculateSalary
            // 
            btnCalculateSalary.BackColor = Color.Navy;
            btnCalculateSalary.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculateSalary.ForeColor = SystemColors.ControlLight;
            btnCalculateSalary.Location = new Point(631, 31);
            btnCalculateSalary.Name = "btnCalculateSalary";
            btnCalculateSalary.Size = new Size(109, 55);
            btnCalculateSalary.TabIndex = 4;
            btnCalculateSalary.Text = "Calculate  Salary";
            btnCalculateSalary.UseVisualStyleBackColor = false;
            btnCalculateSalary.Click += btnCalculateSalary_Click;
            // 
            // pnlPayrollInfo
            // 
            pnlPayrollInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlPayrollInfo.Controls.Add(btnCalculateSalary);
            pnlPayrollInfo.Controls.Add(lblPayrollPeriod);
            pnlPayrollInfo.Controls.Add(lblPayrollEmployee);
            pnlPayrollInfo.Controls.Add(txtPayrollPeriod);
            pnlPayrollInfo.Controls.Add(txtPayrollEmployee);
            pnlPayrollInfo.Font = new Font("Microsoft Sans Serif", 8.25F);
            pnlPayrollInfo.Location = new Point(0, -1);
            pnlPayrollInfo.Name = "pnlPayrollInfo";
            pnlPayrollInfo.Size = new Size(981, 131);
            pnlPayrollInfo.TabIndex = 0;
            // 
            // pnlSalaryDetails
            // 
            pnlSalaryDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlSalaryDetails.Controls.Add(btnViewPayslip);
            pnlSalaryDetails.Controls.Add(btnDelete);
            pnlSalaryDetails.Controls.Add(btnSaveSalary);
            pnlSalaryDetails.Controls.Add(cmbPayrollStatus);
            pnlSalaryDetails.Controls.Add(btnUpdatePayrollStatus);
            pnlSalaryDetails.Controls.Add(txtOverTime);
            pnlSalaryDetails.Controls.Add(lblOverTime);
            pnlSalaryDetails.Controls.Add(lblSalaryDetails);
            pnlSalaryDetails.Controls.Add(dgvPayrollRecords);
            pnlSalaryDetails.Controls.Add(txtNetSalary);
            pnlSalaryDetails.Controls.Add(txtDeduction);
            pnlSalaryDetails.Controls.Add(txtAllowance);
            pnlSalaryDetails.Controls.Add(lblPayrollRecords);
            pnlSalaryDetails.Controls.Add(txtBasicSalary);
            pnlSalaryDetails.Controls.Add(lblDeduction);
            pnlSalaryDetails.Controls.Add(lblNetSalary);
            pnlSalaryDetails.Controls.Add(lblAllowance);
            pnlSalaryDetails.Controls.Add(lblBasicSalary);
            pnlSalaryDetails.Location = new Point(0, 126);
            pnlSalaryDetails.Name = "pnlSalaryDetails";
            pnlSalaryDetails.Size = new Size(984, 515);
            pnlSalaryDetails.TabIndex = 1;
            // 
            // btnViewPayslip
            // 
            btnViewPayslip.BackColor = Color.Navy;
            btnViewPayslip.FlatStyle = FlatStyle.Flat;
            btnViewPayslip.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewPayslip.ForeColor = SystemColors.ControlLight;
            btnViewPayslip.Location = new Point(190, 450);
            btnViewPayslip.Name = "btnViewPayslip";
            btnViewPayslip.Size = new Size(150, 40);
            btnViewPayslip.TabIndex = 36;
            btnViewPayslip.Text = "View Payslip";
            btnViewPayslip.UseVisualStyleBackColor = false;
            btnViewPayslip.Click += btnViewPayroll_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Navy;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ControlLight;
            btnDelete.Location = new Point(20, 450);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(150, 40);
            btnDelete.TabIndex = 35;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSaveSalary
            // 
            btnSaveSalary.BackColor = Color.Navy;
            btnSaveSalary.FlatStyle = FlatStyle.Flat;
            btnSaveSalary.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveSalary.ForeColor = SystemColors.ControlLight;
            btnSaveSalary.Location = new Point(20, 330);
            btnSaveSalary.Name = "btnSaveSalary";
            btnSaveSalary.Size = new Size(109, 55);
            btnSaveSalary.TabIndex = 19;
            btnSaveSalary.Text = "Save";
            btnSaveSalary.UseVisualStyleBackColor = false;
            btnSaveSalary.Click += btnSaveSalary_Click;
            // 
            // cmbPayrollStatus
            // 
            cmbPayrollStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayrollStatus.FormattingEnabled = true;
            cmbPayrollStatus.Items.AddRange(new object[] { "Draft", "", "Approved", "", "Paid" });
            cmbPayrollStatus.Location = new Point(180, 395);
            cmbPayrollStatus.Name = "cmbPayrollStatus";
            cmbPayrollStatus.Size = new Size(191, 23);
            cmbPayrollStatus.TabIndex = 34;
            // 
            // btnUpdatePayrollStatus
            // 
            btnUpdatePayrollStatus.BackColor = Color.Navy;
            btnUpdatePayrollStatus.FlatStyle = FlatStyle.Flat;
            btnUpdatePayrollStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdatePayrollStatus.ForeColor = SystemColors.ControlLight;
            btnUpdatePayrollStatus.Location = new Point(20, 390);
            btnUpdatePayrollStatus.Name = "btnUpdatePayrollStatus";
            btnUpdatePayrollStatus.Size = new Size(150, 40);
            btnUpdatePayrollStatus.TabIndex = 21;
            btnUpdatePayrollStatus.Text = "Update Status";
            btnUpdatePayrollStatus.UseVisualStyleBackColor = false;
            btnUpdatePayrollStatus.Click += btnUpdatePayrollStatus_Click;
            // 
            // txtOverTime
            // 
            txtOverTime.BackColor = SystemColors.Control;
            txtOverTime.Location = new Point(140, 155);
            txtOverTime.Name = "txtOverTime";
            txtOverTime.Size = new Size(190, 23);
            txtOverTime.TabIndex = 33;
            // 
            // lblOverTime
            // 
            lblOverTime.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblOverTime.Location = new Point(20, 155);
            lblOverTime.Name = "lblOverTime";
            lblOverTime.Size = new Size(110, 30);
            lblOverTime.TabIndex = 32;
            lblOverTime.Text = "Over Time:";
            lblOverTime.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSalaryDetails
            // 
            lblSalaryDetails.Font = new Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSalaryDetails.Location = new Point(20, 15);
            lblSalaryDetails.Name = "lblSalaryDetails";
            lblSalaryDetails.RightToLeft = RightToLeft.No;
            lblSalaryDetails.Size = new Size(300, 20);
            lblSalaryDetails.TabIndex = 20;
            lblSalaryDetails.Text = "Salary Details";
            // 
            // dgvPayrollRecords
            // 
            dgvPayrollRecords.AllowUserToAddRows = false;
            dgvPayrollRecords.AllowUserToDeleteRows = false;
            dgvPayrollRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPayrollRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPayrollRecords.BorderStyle = BorderStyle.Fixed3D;
            dgvPayrollRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayrollRecords.Columns.AddRange(new DataGridViewColumn[] { ColEmployee, ColPayrollId, ColPeriod, ColNetSalary, ColStatus });
            dgvPayrollRecords.Location = new Point(390, 55);
            dgvPayrollRecords.MultiSelect = false;
            dgvPayrollRecords.Name = "dgvPayrollRecords";
            dgvPayrollRecords.ReadOnly = true;
            dgvPayrollRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayrollRecords.Size = new Size(570, 400);
            dgvPayrollRecords.TabIndex = 23;
            dgvPayrollRecords.CellClick += dgvPayrollRecords_CellClick;
            // 
            // ColEmployee
            // 
            ColEmployee.FillWeight = 120F;
            ColEmployee.HeaderText = "Employee";
            ColEmployee.Name = "ColEmployee";
            ColEmployee.ReadOnly = true;
            // 
            // ColPayrollId
            // 
            ColPayrollId.DataPropertyName = "Payroll_id";
            ColPayrollId.FillWeight = 50F;
            ColPayrollId.HeaderText = "Payroll ID";
            ColPayrollId.Name = "ColPayrollId";
            ColPayrollId.ReadOnly = true;
            ColPayrollId.Visible = false;
            // 
            // ColPeriod
            // 
            ColPeriod.FillWeight = 160F;
            ColPeriod.HeaderText = "Period";
            ColPeriod.Name = "ColPeriod";
            ColPeriod.ReadOnly = true;
            // 
            // ColNetSalary
            // 
            ColNetSalary.FillWeight = 110F;
            ColNetSalary.HeaderText = "Net Salary";
            ColNetSalary.Name = "ColNetSalary";
            ColNetSalary.ReadOnly = true;
            // 
            // ColStatus
            // 
            ColStatus.FillWeight = 90F;
            ColStatus.HeaderText = "Status";
            ColStatus.Name = "ColStatus";
            ColStatus.ReadOnly = true;
            // 
            // txtNetSalary
            // 
            txtNetSalary.BackColor = SystemColors.Control;
            txtNetSalary.Location = new Point(140, 260);
            txtNetSalary.Name = "txtNetSalary";
            txtNetSalary.Size = new Size(190, 23);
            txtNetSalary.TabIndex = 31;
            // 
            // txtDeduction
            // 
            txtDeduction.BackColor = SystemColors.Control;
            txtDeduction.Location = new Point(140, 200);
            txtDeduction.Name = "txtDeduction";
            txtDeduction.Size = new Size(190, 23);
            txtDeduction.TabIndex = 30;
            // 
            // txtAllowance
            // 
            txtAllowance.Location = new Point(140, 110);
            txtAllowance.Name = "txtAllowance";
            txtAllowance.Size = new Size(190, 23);
            txtAllowance.TabIndex = 29;
            // 
            // lblPayrollRecords
            // 
            lblPayrollRecords.Font = new Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayrollRecords.Location = new Point(319, 15);
            lblPayrollRecords.Name = "lblPayrollRecords";
            lblPayrollRecords.Size = new Size(300, 30);
            lblPayrollRecords.TabIndex = 22;
            lblPayrollRecords.Text = "Payroll Records";
            // 
            // txtBasicSalary
            // 
            txtBasicSalary.Location = new Point(140, 65);
            txtBasicSalary.Name = "txtBasicSalary";
            txtBasicSalary.ReadOnly = true;
            txtBasicSalary.Size = new Size(190, 23);
            txtBasicSalary.TabIndex = 28;
            // 
            // lblDeduction
            // 
            lblDeduction.Location = new Point(20, 200);
            lblDeduction.Name = "lblDeduction";
            lblDeduction.Size = new Size(110, 30);
            lblDeduction.TabIndex = 26;
            lblDeduction.Text = "Deduction:";
            lblDeduction.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNetSalary
            // 
            lblNetSalary.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblNetSalary.Location = new Point(20, 260);
            lblNetSalary.Name = "lblNetSalary";
            lblNetSalary.Size = new Size(110, 30);
            lblNetSalary.TabIndex = 27;
            lblNetSalary.Text = "Net Salary:";
            lblNetSalary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAllowance
            // 
            lblAllowance.Location = new Point(20, 110);
            lblAllowance.Name = "lblAllowance";
            lblAllowance.Size = new Size(110, 30);
            lblAllowance.TabIndex = 25;
            lblAllowance.Text = "Allowance:";
            lblAllowance.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBasicSalary
            // 
            lblBasicSalary.Location = new Point(20, 65);
            lblBasicSalary.Name = "lblBasicSalary";
            lblBasicSalary.Size = new Size(110, 30);
            lblBasicSalary.TabIndex = 24;
            lblBasicSalary.Text = "Basic Salary:";
            lblBasicSalary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // PayrollManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(984, 641);
            Controls.Add(pnlSalaryDetails);
            Controls.Add(pnlPayrollInfo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "PayrollManagementForm";
            StartPosition = FormStartPosition.Manual;
            Text = "Payroll Management";
            Load += PayrollManagementForm_Load_1;
            pnlPayrollInfo.ResumeLayout(false);
            pnlPayrollInfo.PerformLayout();
            pnlSalaryDetails.ResumeLayout(false);
            pnlSalaryDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayrollRecords).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtPayrollEmployee;
        private TextBox txtPayrollPeriod;
        private Label lblPayrollEmployee;
        private Label lblPayrollPeriod;
        private Button btnCalculateSalary;
        private Panel pnlPayrollInfo;
        private Panel pnlSalaryDetails;
        private Button btnSaveSalary;
        private ComboBox cmbPayrollStatus;
        private Button btnUpdatePayrollStatus;
        private TextBox txtOverTime;
        private Label lblOverTime;
        private Label lblSalaryDetails;
        private DataGridView dgvPayrollRecords;
        private TextBox txtNetSalary;
        private TextBox txtDeduction;
        private TextBox txtAllowance;
        private Label lblPayrollRecords;
        private TextBox txtBasicSalary;
        private Label lblDeduction;
        private Label lblNetSalary;
        private Label lblAllowance;
        private Label lblBasicSalary;
        private DataGridViewTextBoxColumn ColEmployee;
        private DataGridViewTextBoxColumn ColPayrollId;
        private DataGridViewTextBoxColumn ColPeriod;
        private DataGridViewTextBoxColumn ColNetSalary;
        private DataGridViewTextBoxColumn ColStatus;
        private Button btnDelete;
        private Button btnViewPayslip;
    }
}