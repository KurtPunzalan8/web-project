namespace AutomatedPayrollSystem.forms
{
    partial class Dashboard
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
            pnlDashboard = new Panel();
            btnSystemSettings = new Button();
            btnLogout = new Button();
            lblLinedashboard = new Label();
            btnPayroll = new Button();
            btnAttendance = new Button();
            btnEmployees = new Button();
            btnDashboard = new Button();
            panel2 = new Panel();
            lblSubTitledashboard = new Label();
            blbTitledashboard = new Label();
            pnlContent = new Panel();
            pnlDashboardContent = new Panel();
            lbldashboard = new Label();
            btnViewPayroll = new Button();
            btnManageAttendance = new Button();
            btnManageEmployees = new Button();
            lblQuickActions = new Label();
            lblTotalPayrollCount = new Label();
            lblTotalPayroll = new Label();
            lblAbsentTodayCount = new Label();
            lblAbesntToday = new Label();
            lblPresentTodayCount = new Label();
            lblPresentToday = new Label();
            lblTotalEmployees = new Label();
            lblEmployees = new Label();
            dgvTotalPayroll = new DataGridView();
            dgvAbsentToday = new DataGridView();
            dgvPresentToday = new DataGridView();
            dgvTotalEmployees = new DataGridView();
            pnlDashboard.SuspendLayout();
            panel2.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlDashboardContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTotalPayroll).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAbsentToday).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPresentToday).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTotalEmployees).BeginInit();
            SuspendLayout();
            // 
            // pnlDashboard
            // 
            pnlDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlDashboard.BackColor = Color.FromArgb(0, 0, 64);
            pnlDashboard.Controls.Add(btnSystemSettings);
            pnlDashboard.Controls.Add(btnLogout);
            pnlDashboard.Controls.Add(lblLinedashboard);
            pnlDashboard.Controls.Add(btnPayroll);
            pnlDashboard.Controls.Add(btnAttendance);
            pnlDashboard.Controls.Add(btnEmployees);
            pnlDashboard.Controls.Add(btnDashboard);
            pnlDashboard.Location = new Point(0, 0);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(200, 750);
            pnlDashboard.TabIndex = 0;
            // 
            // btnSystemSettings
            // 
            btnSystemSettings.BackColor = Color.FromArgb(0, 0, 64);
            btnSystemSettings.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSystemSettings.ForeColor = SystemColors.ButtonHighlight;
            btnSystemSettings.Location = new Point(20, 360);
            btnSystemSettings.Name = "btnSystemSettings";
            btnSystemSettings.Size = new Size(160, 45);
            btnSystemSettings.TabIndex = 6;
            btnSystemSettings.Text = "System Settings";
            btnSystemSettings.UseVisualStyleBackColor = false;
            btnSystemSettings.Visible = false;
            btnSystemSettings.Click += btnSystemSettings_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(0, 0, 64);
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ButtonHighlight;
            btnLogout.Location = new Point(20, 650);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(160, 45);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblLinedashboard
            // 
            lblLinedashboard.AutoSize = true;
            lblLinedashboard.ForeColor = SystemColors.ControlLight;
            lblLinedashboard.Location = new Point(12, 423);
            lblLinedashboard.Name = "lblLinedashboard";
            lblLinedashboard.Size = new Size(182, 15);
            lblLinedashboard.TabIndex = 4;
            lblLinedashboard.Text = "___________________________________";
            // 
            // btnPayroll
            // 
            btnPayroll.BackColor = Color.FromArgb(0, 0, 64);
            btnPayroll.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayroll.ForeColor = SystemColors.ButtonHighlight;
            btnPayroll.Location = new Point(20, 300);
            btnPayroll.Name = "btnPayroll";
            btnPayroll.Size = new Size(160, 45);
            btnPayroll.TabIndex = 3;
            btnPayroll.Text = "Payroll";
            btnPayroll.UseVisualStyleBackColor = false;
            btnPayroll.Click += btnPayroll_Click;
            // 
            // btnAttendance
            // 
            btnAttendance.BackColor = Color.FromArgb(0, 0, 64);
            btnAttendance.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAttendance.ForeColor = SystemColors.ButtonHighlight;
            btnAttendance.Location = new Point(20, 240);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Size = new Size(160, 45);
            btnAttendance.TabIndex = 2;
            btnAttendance.Text = "Attendance";
            btnAttendance.UseVisualStyleBackColor = false;
            btnAttendance.Click += btnAttendance_Click;
            // 
            // btnEmployees
            // 
            btnEmployees.BackColor = Color.FromArgb(0, 0, 64);
            btnEmployees.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployees.ForeColor = SystemColors.ButtonFace;
            btnEmployees.Location = new Point(20, 180);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(160, 45);
            btnEmployees.TabIndex = 1;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = false;
            btnEmployees.Click += btnEmployees_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(0, 0, 64);
            btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = SystemColors.ButtonHighlight;
            btnDashboard.Location = new Point(20, 120);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(160, 45);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.FromArgb(0, 0, 64);
            panel2.Controls.Add(lblSubTitledashboard);
            panel2.Controls.Add(blbTitledashboard);
            panel2.Location = new Point(200, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1000, 70);
            panel2.TabIndex = 1;
            // 
            // lblSubTitledashboard
            // 
            lblSubTitledashboard.AutoSize = true;
            lblSubTitledashboard.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubTitledashboard.ForeColor = SystemColors.ControlLightLight;
            lblSubTitledashboard.Location = new Point(39, 31);
            lblSubTitledashboard.Name = "lblSubTitledashboard";
            lblSubTitledashboard.Size = new Size(227, 16);
            lblSubTitledashboard.TabIndex = 3;
            lblSubTitledashboard.Text = "with Attendance Management System";
            // 
            // blbTitledashboard
            // 
            blbTitledashboard.AutoSize = true;
            blbTitledashboard.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            blbTitledashboard.ForeColor = SystemColors.ControlLight;
            blbTitledashboard.Location = new Point(18, 7);
            blbTitledashboard.Name = "blbTitledashboard";
            blbTitledashboard.Size = new Size(276, 24);
            blbTitledashboard.TabIndex = 2;
            blbTitledashboard.Text = "Automated Payroll System";
            // 
            // pnlContent
            // 
            pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlContent.Controls.Add(pnlDashboardContent);
            pnlContent.Location = new Point(200, 70);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1000, 680);
            pnlContent.TabIndex = 18;
            // 
            // pnlDashboardContent
            // 
            pnlDashboardContent.Controls.Add(lbldashboard);
            pnlDashboardContent.Controls.Add(btnViewPayroll);
            pnlDashboardContent.Controls.Add(btnManageAttendance);
            pnlDashboardContent.Controls.Add(btnManageEmployees);
            pnlDashboardContent.Controls.Add(lblQuickActions);
            pnlDashboardContent.Controls.Add(lblTotalPayrollCount);
            pnlDashboardContent.Controls.Add(lblTotalPayroll);
            pnlDashboardContent.Controls.Add(lblAbsentTodayCount);
            pnlDashboardContent.Controls.Add(lblAbesntToday);
            pnlDashboardContent.Controls.Add(lblPresentTodayCount);
            pnlDashboardContent.Controls.Add(lblPresentToday);
            pnlDashboardContent.Controls.Add(lblTotalEmployees);
            pnlDashboardContent.Controls.Add(lblEmployees);
            pnlDashboardContent.Controls.Add(dgvTotalPayroll);
            pnlDashboardContent.Controls.Add(dgvAbsentToday);
            pnlDashboardContent.Controls.Add(dgvPresentToday);
            pnlDashboardContent.Controls.Add(dgvTotalEmployees);
            pnlDashboardContent.Dock = DockStyle.Fill;
            pnlDashboardContent.Location = new Point(0, 0);
            pnlDashboardContent.Name = "pnlDashboardContent";
            pnlDashboardContent.Size = new Size(1000, 680);
            pnlDashboardContent.TabIndex = 25;
            // 
            // lbldashboard
            // 
            lbldashboard.AutoSize = true;
            lbldashboard.BackColor = SystemColors.ControlLightLight;
            lbldashboard.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbldashboard.ForeColor = Color.FromArgb(64, 64, 64);
            lbldashboard.Location = new Point(30, 20);
            lbldashboard.Name = "lbldashboard";
            lbldashboard.Size = new Size(157, 37);
            lbldashboard.TabIndex = 41;
            lbldashboard.Text = "Dashboard";
            // 
            // btnViewPayroll
            // 
            btnViewPayroll.BackColor = Color.White;
            btnViewPayroll.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewPayroll.ForeColor = SystemColors.ActiveCaptionText;
            btnViewPayroll.Location = new Point(700, 490);
            btnViewPayroll.Name = "btnViewPayroll";
            btnViewPayroll.Size = new Size(173, 84);
            btnViewPayroll.TabIndex = 40;
            btnViewPayroll.Text = "View Payroll Records";
            btnViewPayroll.UseVisualStyleBackColor = false;
            btnViewPayroll.Click += btnViewPayroll_Click;
            // 
            // btnManageAttendance
            // 
            btnManageAttendance.BackColor = Color.White;
            btnManageAttendance.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageAttendance.ForeColor = SystemColors.ActiveCaptionText;
            btnManageAttendance.Location = new Point(400, 490);
            btnManageAttendance.Name = "btnManageAttendance";
            btnManageAttendance.Size = new Size(173, 84);
            btnManageAttendance.TabIndex = 39;
            btnManageAttendance.Text = "Manage Employee Attendance";
            btnManageAttendance.UseVisualStyleBackColor = false;
            btnManageAttendance.Click += btnManageAttendance_Click;
            // 
            // btnManageEmployees
            // 
            btnManageEmployees.BackColor = Color.White;
            btnManageEmployees.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageEmployees.ForeColor = SystemColors.ActiveCaptionText;
            btnManageEmployees.Location = new Point(100, 490);
            btnManageEmployees.Name = "btnManageEmployees";
            btnManageEmployees.Size = new Size(173, 84);
            btnManageEmployees.TabIndex = 38;
            btnManageEmployees.Text = "Manage Employee Records";
            btnManageEmployees.UseVisualStyleBackColor = false;
            btnManageEmployees.Click += btnManageEmployees_Click;
            // 
            // lblQuickActions
            // 
            lblQuickActions.AutoSize = true;
            lblQuickActions.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickActions.ForeColor = Color.FromArgb(64, 64, 64);
            lblQuickActions.Location = new Point(30, 450);
            lblQuickActions.Name = "lblQuickActions";
            lblQuickActions.Size = new Size(172, 32);
            lblQuickActions.TabIndex = 37;
            lblQuickActions.Text = "Quick Actions";
            // 
            // lblTotalPayrollCount
            // 
            lblTotalPayrollCount.AutoSize = true;
            lblTotalPayrollCount.BackColor = SystemColors.ControlLightLight;
            lblTotalPayrollCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPayrollCount.Location = new Point(729, 145);
            lblTotalPayrollCount.Name = "lblTotalPayrollCount";
            lblTotalPayrollCount.Size = new Size(41, 17);
            lblTotalPayrollCount.TabIndex = 29;
            lblTotalPayrollCount.Text = "₱0.00";
            lblTotalPayrollCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalPayroll
            // 
            lblTotalPayroll.AutoSize = true;
            lblTotalPayroll.BackColor = SystemColors.ControlLightLight;
            lblTotalPayroll.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPayroll.Location = new Point(689, 117);
            lblTotalPayroll.Name = "lblTotalPayroll";
            lblTotalPayroll.Size = new Size(122, 17);
            lblTotalPayroll.TabIndex = 30;
            lblTotalPayroll.Text = "Total Payroll (Est.)";
            // 
            // lblAbsentTodayCount
            // 
            lblAbsentTodayCount.AutoSize = true;
            lblAbsentTodayCount.BackColor = SystemColors.ControlLightLight;
            lblAbsentTodayCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAbsentTodayCount.Location = new Point(744, 353);
            lblAbsentTodayCount.Name = "lblAbsentTodayCount";
            lblAbsentTodayCount.Size = new Size(15, 17);
            lblAbsentTodayCount.TabIndex = 31;
            lblAbsentTodayCount.Text = "0";
            lblAbsentTodayCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAbesntToday
            // 
            lblAbesntToday.AutoSize = true;
            lblAbesntToday.BackColor = SystemColors.ControlLightLight;
            lblAbesntToday.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAbesntToday.Location = new Point(710, 330);
            lblAbesntToday.Name = "lblAbesntToday";
            lblAbesntToday.Size = new Size(92, 17);
            lblAbesntToday.TabIndex = 32;
            lblAbesntToday.Text = "Absent Today";
            // 
            // lblPresentTodayCount
            // 
            lblPresentTodayCount.AutoSize = true;
            lblPresentTodayCount.BackColor = SystemColors.ControlLightLight;
            lblPresentTodayCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPresentTodayCount.Location = new Point(234, 353);
            lblPresentTodayCount.Name = "lblPresentTodayCount";
            lblPresentTodayCount.Size = new Size(15, 17);
            lblPresentTodayCount.TabIndex = 33;
            lblPresentTodayCount.Text = "0";
            lblPresentTodayCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPresentToday
            // 
            lblPresentToday.AutoSize = true;
            lblPresentToday.BackColor = SystemColors.ControlLightLight;
            lblPresentToday.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPresentToday.Location = new Point(199, 330);
            lblPresentToday.Name = "lblPresentToday";
            lblPresentToday.Size = new Size(95, 17);
            lblPresentToday.TabIndex = 34;
            lblPresentToday.Text = "Present Today";
            // 
            // lblTotalEmployees
            // 
            lblTotalEmployees.AutoSize = true;
            lblTotalEmployees.BackColor = SystemColors.ControlLightLight;
            lblTotalEmployees.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalEmployees.Location = new Point(234, 145);
            lblTotalEmployees.Name = "lblTotalEmployees";
            lblTotalEmployees.Size = new Size(15, 17);
            lblTotalEmployees.TabIndex = 35;
            lblTotalEmployees.Text = "0";
            lblTotalEmployees.TextAlign = ContentAlignment.MiddleCenter;
            lblTotalEmployees.Click += lblTotalEmployees_Click_1;
            // 
            // lblEmployees
            // 
            lblEmployees.AutoSize = true;
            lblEmployees.BackColor = Color.White;
            lblEmployees.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployees.Location = new Point(185, 117);
            lblEmployees.Name = "lblEmployees";
            lblEmployees.Size = new Size(109, 17);
            lblEmployees.TabIndex = 36;
            lblEmployees.Text = "Total Employees";
            lblEmployees.Click += lblEmployees_Click;
            // 
            // dgvTotalPayroll
            // 
            dgvTotalPayroll.AllowUserToAddRows = false;
            dgvTotalPayroll.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTotalPayroll.BackgroundColor = Color.MediumOrchid;
            dgvTotalPayroll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTotalPayroll.GridColor = SystemColors.MenuHighlight;
            dgvTotalPayroll.Location = new Point(680, 70);
            dgvTotalPayroll.Name = "dgvTotalPayroll";
            dgvTotalPayroll.ReadOnly = true;
            dgvTotalPayroll.RowHeadersVisible = false;
            dgvTotalPayroll.Size = new Size(140, 140);
            dgvTotalPayroll.TabIndex = 28;
            // 
            // dgvAbsentToday
            // 
            dgvAbsentToday.AllowUserToAddRows = false;
            dgvAbsentToday.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAbsentToday.BackgroundColor = Color.OrangeRed;
            dgvAbsentToday.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAbsentToday.Location = new Point(680, 270);
            dgvAbsentToday.Name = "dgvAbsentToday";
            dgvAbsentToday.ReadOnly = true;
            dgvAbsentToday.RowHeadersVisible = false;
            dgvAbsentToday.Size = new Size(140, 140);
            dgvAbsentToday.TabIndex = 27;
            // 
            // dgvPresentToday
            // 
            dgvPresentToday.AllowUserToAddRows = false;
            dgvPresentToday.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPresentToday.BackgroundColor = Color.MediumSeaGreen;
            dgvPresentToday.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPresentToday.Location = new Point(170, 270);
            dgvPresentToday.Name = "dgvPresentToday";
            dgvPresentToday.ReadOnly = true;
            dgvPresentToday.RowHeadersVisible = false;
            dgvPresentToday.Size = new Size(140, 140);
            dgvPresentToday.TabIndex = 26;
            dgvPresentToday.Tag = "";
            // 
            // dgvTotalEmployees
            // 
            dgvTotalEmployees.AllowUserToAddRows = false;
            dgvTotalEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTotalEmployees.BackgroundColor = Color.Navy;
            dgvTotalEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTotalEmployees.Location = new Point(170, 70);
            dgvTotalEmployees.Name = "dgvTotalEmployees";
            dgvTotalEmployees.ReadOnly = true;
            dgvTotalEmployees.RowHeadersVisible = false;
            dgvTotalEmployees.Size = new Size(140, 140);
            dgvTotalEmployees.TabIndex = 25;
            dgvTotalEmployees.CellContentClick += dgvTotalEmployees_CellContentClick;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(1184, 711);
            Controls.Add(pnlContent);
            Controls.Add(panel2);
            Controls.Add(pnlDashboard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(700, 500);
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            Load += Dashboard_Load;
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlDashboardContent.ResumeLayout(false);
            pnlDashboardContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTotalPayroll).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAbsentToday).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPresentToday).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTotalEmployees).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlDashboard;
        private Panel panel2;
        private Button btnDashboard;
        private Button btnEmployees;
        private Button btnPayroll;
        private Button btnAttendance;
        private Button btnLogout;
        private Label lblLinedashboard;
        private Label blbTitledashboard;
        private Label lblSubTitledashboard;
        private Panel pnlContent;
        private Panel pnlDashboardContent;
        private Button btnViewPayroll;
        private Button btnManageAttendance;
        private Button btnManageEmployees;
        private Label lblQuickActions;
        private Label lblTotalPayrollCount;
        private Label lblTotalPayroll;
        private Label lblAbsentTodayCount;
        private Label lblAbesntToday;
        private Label lblPresentTodayCount;
        private Label lblPresentToday;
        private Label lblTotalEmployees;
        private Label lblEmployees;
        private DataGridView dgvTotalPayroll;
        private DataGridView dgvAbsentToday;
        private DataGridView dgvPresentToday;
        private DataGridView dgvTotalEmployees;
        private Label lbldashboard;
        private Button btnSystemSettings;
    }
}