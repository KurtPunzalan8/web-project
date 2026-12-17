namespace AutomatedPayrollSystem.forms
{
    partial class UserPayslipForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblPayslipHeading = new Label();
            pnlPayslipContent = new Panel();
            lblNetSalaryValue = new Label();
            lblNetSalaryTitle = new Label();
            lblDeductionValue = new Label();
            lblDeductionsTitle = new Label();
            lblBasicSalaryValue = new Label();
            lblBasicSalaryTitle = new Label();
            lblPayslipDetails = new Label();
            btnViewPayslip = new Button();
            dgvMyPayslips = new DataGridView();
            ColPayrollPeriod = new DataGridViewTextBoxColumn();
            ColPayDate = new DataGridViewTextBoxColumn();
            ColBasicSalary = new DataGridViewTextBoxColumn();
            ColDeductions = new DataGridViewTextBoxColumn();
            ColNetSalary = new DataGridViewTextBoxColumn();
            ColPayslipStatus = new DataGridViewTextBoxColumn();
            lblPayslipHistory = new Label();
            pnlPayslipContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyPayslips).BeginInit();
            SuspendLayout();
            // 
            // lblPayslipHeading
            // 
            lblPayslipHeading.BackColor = Color.Transparent;
            lblPayslipHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayslipHeading.Location = new Point(25, 20);
            lblPayslipHeading.Name = "lblPayslipHeading";
            lblPayslipHeading.Size = new Size(300, 40);
            lblPayslipHeading.TabIndex = 2;
            lblPayslipHeading.Tag = "";
            lblPayslipHeading.Text = "My Payslip";
            lblPayslipHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlPayslipContent
            // 
            pnlPayslipContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPayslipContent.AutoScroll = true;
            pnlPayslipContent.Controls.Add(lblNetSalaryValue);
            pnlPayslipContent.Controls.Add(lblNetSalaryTitle);
            pnlPayslipContent.Controls.Add(lblDeductionValue);
            pnlPayslipContent.Controls.Add(lblDeductionsTitle);
            pnlPayslipContent.Controls.Add(lblBasicSalaryValue);
            pnlPayslipContent.Controls.Add(lblBasicSalaryTitle);
            pnlPayslipContent.Controls.Add(lblPayslipDetails);
            pnlPayslipContent.Controls.Add(btnViewPayslip);
            pnlPayslipContent.Controls.Add(dgvMyPayslips);
            pnlPayslipContent.Controls.Add(lblPayslipHistory);
            pnlPayslipContent.Location = new Point(0, 63);
            pnlPayslipContent.Name = "pnlPayslipContent";
            pnlPayslipContent.Size = new Size(1000, 581);
            pnlPayslipContent.TabIndex = 17;
            // 
            // lblNetSalaryValue
            // 
            lblNetSalaryValue.BackColor = Color.Transparent;
            lblNetSalaryValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNetSalaryValue.Location = new Point(194, 532);
            lblNetSalaryValue.Name = "lblNetSalaryValue";
            lblNetSalaryValue.Size = new Size(150, 25);
            lblNetSalaryValue.TabIndex = 26;
            lblNetSalaryValue.Text = "₱0.00";
            lblNetSalaryValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNetSalaryTitle
            // 
            lblNetSalaryTitle.BackColor = Color.Transparent;
            lblNetSalaryTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNetSalaryTitle.Location = new Point(44, 532);
            lblNetSalaryTitle.Name = "lblNetSalaryTitle";
            lblNetSalaryTitle.Size = new Size(150, 25);
            lblNetSalaryTitle.TabIndex = 25;
            lblNetSalaryTitle.Text = "Net Salary:";
            lblNetSalaryTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDeductionValue
            // 
            lblDeductionValue.BackColor = Color.Transparent;
            lblDeductionValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeductionValue.Location = new Point(519, 497);
            lblDeductionValue.Name = "lblDeductionValue";
            lblDeductionValue.Size = new Size(150, 25);
            lblDeductionValue.TabIndex = 24;
            lblDeductionValue.Text = "₱0.00";
            lblDeductionValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDeductionsTitle
            // 
            lblDeductionsTitle.BackColor = Color.Transparent;
            lblDeductionsTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeductionsTitle.Location = new Point(369, 497);
            lblDeductionsTitle.Name = "lblDeductionsTitle";
            lblDeductionsTitle.Size = new Size(150, 25);
            lblDeductionsTitle.TabIndex = 23;
            lblDeductionsTitle.Text = "Deductions:";
            lblDeductionsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBasicSalaryValue
            // 
            lblBasicSalaryValue.BackColor = Color.Transparent;
            lblBasicSalaryValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBasicSalaryValue.Location = new Point(194, 497);
            lblBasicSalaryValue.Name = "lblBasicSalaryValue";
            lblBasicSalaryValue.Size = new Size(150, 25);
            lblBasicSalaryValue.TabIndex = 22;
            lblBasicSalaryValue.Text = "₱0.00";
            lblBasicSalaryValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBasicSalaryTitle
            // 
            lblBasicSalaryTitle.BackColor = Color.Transparent;
            lblBasicSalaryTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBasicSalaryTitle.Location = new Point(44, 497);
            lblBasicSalaryTitle.Name = "lblBasicSalaryTitle";
            lblBasicSalaryTitle.Size = new Size(150, 25);
            lblBasicSalaryTitle.TabIndex = 21;
            lblBasicSalaryTitle.Text = "Basic Salary:";
            lblBasicSalaryTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPayslipDetails
            // 
            lblPayslipDetails.BackColor = Color.Transparent;
            lblPayslipDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayslipDetails.Location = new Point(44, 452);
            lblPayslipDetails.Name = "lblPayslipDetails";
            lblPayslipDetails.Size = new Size(250, 30);
            lblPayslipDetails.TabIndex = 20;
            lblPayslipDetails.Text = "Payslip Details";
            lblPayslipDetails.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnViewPayslip
            // 
            btnViewPayslip.FlatStyle = FlatStyle.Flat;
            btnViewPayslip.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewPayslip.Location = new Point(44, 387);
            btnViewPayslip.Name = "btnViewPayslip";
            btnViewPayslip.Size = new Size(150, 40);
            btnViewPayslip.TabIndex = 19;
            btnViewPayslip.Text = "View Payslip";
            btnViewPayslip.UseVisualStyleBackColor = true;
            btnViewPayslip.Click += btnViewPayslip_Click;
            // 
            // dgvMyPayslips
            // 
            dgvMyPayslips.AllowUserToAddRows = false;
            dgvMyPayslips.AllowUserToDeleteRows = false;
            dgvMyPayslips.AllowUserToResizeRows = false;
            dgvMyPayslips.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyPayslips.BackgroundColor = SystemColors.ControlLightLight;
            dgvMyPayslips.BorderStyle = BorderStyle.None;
            dgvMyPayslips.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Navy;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvMyPayslips.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvMyPayslips.ColumnHeadersHeight = 40;
            dgvMyPayslips.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMyPayslips.Columns.AddRange(new DataGridViewColumn[] { ColPayrollPeriod, ColPayDate, ColBasicSalary, ColDeductions, ColNetSalary, ColPayslipStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvMyPayslips.DefaultCellStyle = dataGridViewCellStyle2;
            dgvMyPayslips.EnableHeadersVisualStyles = false;
            dgvMyPayslips.GridColor = Color.Gainsboro;
            dgvMyPayslips.Location = new Point(44, 57);
            dgvMyPayslips.MultiSelect = false;
            dgvMyPayslips.Name = "dgvMyPayslips";
            dgvMyPayslips.ReadOnly = true;
            dgvMyPayslips.RowHeadersVisible = false;
            dgvMyPayslips.RowTemplate.Height = 35;
            dgvMyPayslips.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyPayslips.Size = new Size(900, 300);
            dgvMyPayslips.TabIndex = 18;
            dgvMyPayslips.CellContentClick += dgvMyPayslips_CellContentClick;
            // 
            // ColPayrollPeriod
            // 
            ColPayrollPeriod.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColPayrollPeriod.HeaderText = "Payroll Period";
            ColPayrollPeriod.Name = "ColPayrollPeriod";
            ColPayrollPeriod.ReadOnly = true;
            ColPayrollPeriod.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColPayDate
            // 
            ColPayDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColPayDate.HeaderText = "Pay Date";
            ColPayDate.Name = "ColPayDate";
            ColPayDate.ReadOnly = true;
            ColPayDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColBasicSalary
            // 
            ColBasicSalary.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColBasicSalary.HeaderText = "Basic Salary";
            ColBasicSalary.Name = "ColBasicSalary";
            ColBasicSalary.ReadOnly = true;
            ColBasicSalary.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColDeductions
            // 
            ColDeductions.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColDeductions.HeaderText = "Deductions";
            ColDeductions.Name = "ColDeductions";
            ColDeductions.ReadOnly = true;
            ColDeductions.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColNetSalary
            // 
            ColNetSalary.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColNetSalary.HeaderText = "Net Salary";
            ColNetSalary.Name = "ColNetSalary";
            ColNetSalary.ReadOnly = true;
            ColNetSalary.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColPayslipStatus
            // 
            ColPayslipStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColPayslipStatus.HeaderText = "Status";
            ColPayslipStatus.Name = "ColPayslipStatus";
            ColPayslipStatus.ReadOnly = true;
            ColPayslipStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // lblPayslipHistory
            // 
            lblPayslipHistory.BackColor = Color.Transparent;
            lblPayslipHistory.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPayslipHistory.Location = new Point(44, 12);
            lblPayslipHistory.Name = "lblPayslipHistory";
            lblPayslipHistory.Size = new Size(250, 30);
            lblPayslipHistory.TabIndex = 17;
            lblPayslipHistory.Text = "Payslip History";
            lblPayslipHistory.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UserPayslipForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 641);
            Controls.Add(pnlPayslipContent);
            Controls.Add(lblPayslipHeading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UserPayslipForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Payslip";
            Load += UserPayslipForm_Load;
            pnlPayslipContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMyPayslips).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblPayslipHeading;
        private Panel pnlPayslipContent;
        private Label lblNetSalaryValue;
        private Label lblNetSalaryTitle;
        private Label lblDeductionValue;
        private Label lblDeductionsTitle;
        private Label lblBasicSalaryValue;
        private Label lblBasicSalaryTitle;
        private Label lblPayslipDetails;
        private Button btnViewPayslip;
        private DataGridView dgvMyPayslips;
        private DataGridViewTextBoxColumn ColPayrollPeriod;
        private DataGridViewTextBoxColumn ColPayDate;
        private DataGridViewTextBoxColumn ColBasicSalary;
        private DataGridViewTextBoxColumn ColDeductions;
        private DataGridViewTextBoxColumn ColNetSalary;
        private DataGridViewTextBoxColumn ColPayslipStatus;
        private Label lblPayslipHistory;
    }
}