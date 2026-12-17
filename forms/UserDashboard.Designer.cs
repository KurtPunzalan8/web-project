namespace AutomatedPayrollSystem.forms
{
    partial class UserDashboard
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            pnlUserSideBar = new Panel();
            lblLinedashboard = new Label();
            btnLogout = new Button();
            btnMyPayslip = new Button();
            btnMyAttendance = new Button();
            btnMyProfile = new Button();
            btnDashboard = new Button();
            lblAppTitle = new Label();
            pnlHeader = new Panel();
            lblPageTitle = new Label();
            pnlContent = new Panel();
            pnlDashboardContent = new Panel();
            btnGoToPayslip = new Button();
            btnGoToAttendance = new Button();
            btnGoToProfile = new Button();
            lblQuickLinks = new Label();
            dgvLatestNetPay = new DataGridView();
            ColLatestNetPayLabel = new DataGridViewTextBoxColumn();
            ColLatestNetPayValue = new DataGridViewTextBoxColumn();
            dgvDaysAbsent = new DataGridView();
            ColDaysAbsentLabel = new DataGridViewTextBoxColumn();
            ColDaysAbsentValue = new DataGridViewTextBoxColumn();
            dgvPresentDays = new DataGridView();
            colDaysPresentLabel = new DataGridViewTextBoxColumn();
            colDaysPresentValue = new DataGridViewTextBoxColumn();
            lblDashboardHeading = new Label();
            pnlUserSideBar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlDashboardContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLatestNetPay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDaysAbsent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPresentDays).BeginInit();
            SuspendLayout();
            // 
            // pnlUserSideBar
            // 
            pnlUserSideBar.BackColor = Color.FromArgb(0, 0, 64);
            pnlUserSideBar.Controls.Add(lblLinedashboard);
            pnlUserSideBar.Controls.Add(btnLogout);
            pnlUserSideBar.Controls.Add(btnMyPayslip);
            pnlUserSideBar.Controls.Add(btnMyAttendance);
            pnlUserSideBar.Controls.Add(btnMyProfile);
            pnlUserSideBar.Controls.Add(btnDashboard);
            pnlUserSideBar.Controls.Add(lblAppTitle);
            pnlUserSideBar.Location = new Point(0, 0);
            pnlUserSideBar.Name = "pnlUserSideBar";
            pnlUserSideBar.Size = new Size(200, 750);
            pnlUserSideBar.TabIndex = 0;
            // 
            // lblLinedashboard
            // 
            lblLinedashboard.AutoSize = true;
            lblLinedashboard.ForeColor = SystemColors.ControlLight;
            lblLinedashboard.Location = new Point(12, 360);
            lblLinedashboard.Name = "lblLinedashboard";
            lblLinedashboard.Size = new Size(182, 15);
            lblLinedashboard.TabIndex = 7;
            lblLinedashboard.Text = "___________________________________";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(0, 0, 64);
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ButtonHighlight;
            btnLogout.Location = new Point(20, 650);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(160, 45);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnMyPayslip
            // 
            btnMyPayslip.BackColor = Color.FromArgb(0, 0, 64);
            btnMyPayslip.FlatAppearance.BorderSize = 0;
            btnMyPayslip.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMyPayslip.ForeColor = SystemColors.ButtonHighlight;
            btnMyPayslip.Location = new Point(20, 300);
            btnMyPayslip.Name = "btnMyPayslip";
            btnMyPayslip.Size = new Size(160, 45);
            btnMyPayslip.TabIndex = 4;
            btnMyPayslip.Text = "My Payslip";
            btnMyPayslip.UseVisualStyleBackColor = false;
            // 
            // btnMyAttendance
            // 
            btnMyAttendance.BackColor = Color.FromArgb(0, 0, 64);
            btnMyAttendance.FlatAppearance.BorderSize = 0;
            btnMyAttendance.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMyAttendance.ForeColor = SystemColors.ButtonHighlight;
            btnMyAttendance.Location = new Point(20, 240);
            btnMyAttendance.Name = "btnMyAttendance";
            btnMyAttendance.Size = new Size(160, 45);
            btnMyAttendance.TabIndex = 3;
            btnMyAttendance.Text = "My Attendance";
            btnMyAttendance.UseVisualStyleBackColor = false;
            // 
            // btnMyProfile
            // 
            btnMyProfile.BackColor = Color.FromArgb(0, 0, 64);
            btnMyProfile.FlatAppearance.BorderSize = 0;
            btnMyProfile.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMyProfile.ForeColor = SystemColors.ButtonHighlight;
            btnMyProfile.Location = new Point(20, 180);
            btnMyProfile.Name = "btnMyProfile";
            btnMyProfile.Size = new Size(160, 45);
            btnMyProfile.TabIndex = 2;
            btnMyProfile.Text = "My Profile";
            btnMyProfile.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(0, 0, 64);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = SystemColors.ButtonHighlight;
            btnDashboard.Location = new Point(20, 120);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(160, 45);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // lblAppTitle
            // 
            lblAppTitle.BackColor = Color.Transparent;
            lblAppTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = SystemColors.ButtonHighlight;
            lblAppTitle.Location = new Point(24, 15);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(170, 35);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "Payroll System";
            lblAppTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(0, 0, 64);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Location = new Point(200, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 70);
            pnlHeader.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.ForeColor = SystemColors.ControlLight;
            lblPageTitle.Location = new Point(25, 15);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(226, 24);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Employee Dashboard";
            // 
            // pnlContent
            // 
            pnlContent.BackColor = SystemColors.ControlLightLight;
            pnlContent.Controls.Add(pnlDashboardContent);
            pnlContent.Location = new Point(200, 70);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1000, 680);
            pnlContent.TabIndex = 2;
            // 
            // pnlDashboardContent
            // 
            pnlDashboardContent.Controls.Add(btnGoToPayslip);
            pnlDashboardContent.Controls.Add(btnGoToAttendance);
            pnlDashboardContent.Controls.Add(btnGoToProfile);
            pnlDashboardContent.Controls.Add(lblQuickLinks);
            pnlDashboardContent.Controls.Add(dgvLatestNetPay);
            pnlDashboardContent.Controls.Add(dgvDaysAbsent);
            pnlDashboardContent.Controls.Add(dgvPresentDays);
            pnlDashboardContent.Controls.Add(lblDashboardHeading);
            pnlDashboardContent.Location = new Point(0, 0);
            pnlDashboardContent.Name = "pnlDashboardContent";
            pnlDashboardContent.Size = new Size(1000, 680);
            pnlDashboardContent.TabIndex = 0;
            // 
            // btnGoToPayslip
            // 
            btnGoToPayslip.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGoToPayslip.ForeColor = SystemColors.ActiveCaptionText;
            btnGoToPayslip.Location = new Point(490, 280);
            btnGoToPayslip.Name = "btnGoToPayslip";
            btnGoToPayslip.Size = new Size(220, 55);
            btnGoToPayslip.TabIndex = 7;
            btnGoToPayslip.Text = "My Payslip";
            btnGoToPayslip.UseVisualStyleBackColor = true;
            // 
            // btnGoToAttendance
            // 
            btnGoToAttendance.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGoToAttendance.ForeColor = SystemColors.ActiveCaptionText;
            btnGoToAttendance.Location = new Point(250, 280);
            btnGoToAttendance.Name = "btnGoToAttendance";
            btnGoToAttendance.Size = new Size(220, 55);
            btnGoToAttendance.TabIndex = 6;
            btnGoToAttendance.Text = "My Attendance";
            btnGoToAttendance.UseVisualStyleBackColor = true;
            // 
            // btnGoToProfile
            // 
            btnGoToProfile.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGoToProfile.ForeColor = SystemColors.ActiveCaptionText;
            btnGoToProfile.Location = new Point(10, 280);
            btnGoToProfile.Name = "btnGoToProfile";
            btnGoToProfile.Size = new Size(220, 55);
            btnGoToProfile.TabIndex = 5;
            btnGoToProfile.Text = "My Profile";
            btnGoToProfile.UseVisualStyleBackColor = true;
            // 
            // lblQuickLinks
            // 
            lblQuickLinks.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickLinks.ForeColor = Color.FromArgb(64, 64, 64);
            lblQuickLinks.Location = new Point(10, 230);
            lblQuickLinks.Name = "lblQuickLinks";
            lblQuickLinks.Size = new Size(200, 35);
            lblQuickLinks.TabIndex = 4;
            lblQuickLinks.Text = "Quick Links";
            lblQuickLinks.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvLatestNetPay
            // 
            dgvLatestNetPay.AllowUserToAddRows = false;
            dgvLatestNetPay.AllowUserToDeleteRows = false;
            dgvLatestNetPay.AllowUserToResizeRows = false;
            dgvLatestNetPay.BackgroundColor = Color.Navy;
            dgvLatestNetPay.BorderStyle = BorderStyle.None;
            dgvLatestNetPay.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Navy;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle1.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvLatestNetPay.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvLatestNetPay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLatestNetPay.ColumnHeadersVisible = false;
            dgvLatestNetPay.Columns.AddRange(new DataGridViewColumn[] { ColLatestNetPayLabel, ColLatestNetPayValue });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.Navy;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.ActiveCaptionText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvLatestNetPay.DefaultCellStyle = dataGridViewCellStyle4;
            dgvLatestNetPay.Location = new Point(490, 65);
            dgvLatestNetPay.MultiSelect = false;
            dgvLatestNetPay.Name = "dgvLatestNetPay";
            dgvLatestNetPay.ReadOnly = true;
            dgvLatestNetPay.RowHeadersVisible = false;
            dgvLatestNetPay.RowTemplate.Height = 80;
            dgvLatestNetPay.ScrollBars = ScrollBars.None;
            dgvLatestNetPay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLatestNetPay.Size = new Size(266, 130);
            dgvLatestNetPay.TabIndex = 3;
            dgvLatestNetPay.Tag = "";
            // 
            // ColLatestNetPayLabel
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.Navy;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle2.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            ColLatestNetPayLabel.DefaultCellStyle = dataGridViewCellStyle2;
            ColLatestNetPayLabel.HeaderText = "Latest Net Pay";
            ColLatestNetPayLabel.Name = "ColLatestNetPayLabel";
            ColLatestNetPayLabel.ReadOnly = true;
            ColLatestNetPayLabel.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColLatestNetPayLabel.Width = 120;
            // 
            // ColLatestNetPayValue
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.Navy;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle3.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            ColLatestNetPayValue.DefaultCellStyle = dataGridViewCellStyle3;
            ColLatestNetPayValue.HeaderText = "Value";
            ColLatestNetPayValue.Name = "ColLatestNetPayValue";
            ColLatestNetPayValue.ReadOnly = true;
            ColLatestNetPayValue.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColLatestNetPayValue.Width = 80;
            // 
            // dgvDaysAbsent
            // 
            dgvDaysAbsent.AllowUserToAddRows = false;
            dgvDaysAbsent.AllowUserToDeleteRows = false;
            dgvDaysAbsent.AllowUserToResizeRows = false;
            dgvDaysAbsent.BackgroundColor = Color.Navy;
            dgvDaysAbsent.BorderStyle = BorderStyle.None;
            dgvDaysAbsent.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvDaysAbsent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDaysAbsent.ColumnHeadersVisible = false;
            dgvDaysAbsent.Columns.AddRange(new DataGridViewColumn[] { ColDaysAbsentLabel, ColDaysAbsentValue });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.Navy;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle7.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle7.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvDaysAbsent.DefaultCellStyle = dataGridViewCellStyle7;
            dgvDaysAbsent.Location = new Point(250, 65);
            dgvDaysAbsent.MultiSelect = false;
            dgvDaysAbsent.Name = "dgvDaysAbsent";
            dgvDaysAbsent.ReadOnly = true;
            dgvDaysAbsent.RowHeadersVisible = false;
            dgvDaysAbsent.RowTemplate.Height = 80;
            dgvDaysAbsent.ScrollBars = ScrollBars.None;
            dgvDaysAbsent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDaysAbsent.Size = new Size(220, 130);
            dgvDaysAbsent.TabIndex = 2;
            dgvDaysAbsent.Tag = "";
            // 
            // ColDaysAbsentLabel
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.Navy;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle5.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            ColDaysAbsentLabel.DefaultCellStyle = dataGridViewCellStyle5;
            ColDaysAbsentLabel.HeaderText = "Days Absent";
            ColDaysAbsentLabel.Name = "ColDaysAbsentLabel";
            ColDaysAbsentLabel.ReadOnly = true;
            ColDaysAbsentLabel.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColDaysAbsentLabel.Width = 120;
            // 
            // ColDaysAbsentValue
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.Navy;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle6.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            ColDaysAbsentValue.DefaultCellStyle = dataGridViewCellStyle6;
            ColDaysAbsentValue.HeaderText = "Value";
            ColDaysAbsentValue.Name = "ColDaysAbsentValue";
            ColDaysAbsentValue.ReadOnly = true;
            ColDaysAbsentValue.SortMode = DataGridViewColumnSortMode.NotSortable;
            ColDaysAbsentValue.Width = 80;
            // 
            // dgvPresentDays
            // 
            dgvPresentDays.AllowUserToAddRows = false;
            dgvPresentDays.AllowUserToDeleteRows = false;
            dgvPresentDays.AllowUserToResizeRows = false;
            dgvPresentDays.BackgroundColor = Color.Navy;
            dgvPresentDays.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvPresentDays.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPresentDays.ColumnHeadersVisible = false;
            dgvPresentDays.Columns.AddRange(new DataGridViewColumn[] { colDaysPresentLabel, colDaysPresentValue });
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = Color.Navy;
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle10.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle10.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle10.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
            dgvPresentDays.DefaultCellStyle = dataGridViewCellStyle10;
            dgvPresentDays.GridColor = Color.Navy;
            dgvPresentDays.Location = new Point(10, 65);
            dgvPresentDays.MultiSelect = false;
            dgvPresentDays.Name = "dgvPresentDays";
            dgvPresentDays.ReadOnly = true;
            dgvPresentDays.RowHeadersVisible = false;
            dgvPresentDays.RowTemplate.Height = 80;
            dgvPresentDays.ScrollBars = ScrollBars.None;
            dgvPresentDays.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvPresentDays.Size = new Size(220, 130);
            dgvPresentDays.TabIndex = 1;
            dgvPresentDays.Tag = "";
            // 
            // colDaysPresentLabel
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.Navy;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle8.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            colDaysPresentLabel.DefaultCellStyle = dataGridViewCellStyle8;
            colDaysPresentLabel.HeaderText = "Days Present";
            colDaysPresentLabel.Name = "colDaysPresentLabel";
            colDaysPresentLabel.ReadOnly = true;
            colDaysPresentLabel.SortMode = DataGridViewColumnSortMode.NotSortable;
            colDaysPresentLabel.Width = 120;
            // 
            // colDaysPresentValue
            // 
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = Color.Navy;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle9.SelectionBackColor = Color.DodgerBlue;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.ControlLightLight;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            colDaysPresentValue.DefaultCellStyle = dataGridViewCellStyle9;
            colDaysPresentValue.HeaderText = "Value";
            colDaysPresentValue.Name = "colDaysPresentValue";
            colDaysPresentValue.ReadOnly = true;
            colDaysPresentValue.SortMode = DataGridViewColumnSortMode.NotSortable;
            colDaysPresentValue.Width = 80;
            // 
            // lblDashboardHeading
            // 
            lblDashboardHeading.AutoSize = true;
            lblDashboardHeading.BackColor = SystemColors.ControlLightLight;
            lblDashboardHeading.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardHeading.ForeColor = Color.FromArgb(64, 64, 64);
            lblDashboardHeading.Location = new Point(10, 10);
            lblDashboardHeading.Name = "lblDashboardHeading";
            lblDashboardHeading.Size = new Size(286, 37);
            lblDashboardHeading.TabIndex = 0;
            lblDashboardHeading.Text = "Dashboard Overview";
            lblDashboardHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // UserDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 711);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlUserSideBar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UserDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employee Dashboard";
            pnlUserSideBar.ResumeLayout(false);
            pnlUserSideBar.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlDashboardContent.ResumeLayout(false);
            pnlDashboardContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLatestNetPay).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDaysAbsent).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPresentDays).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUserSideBar;
        private Label lblAppTitle;
        private Button btnDashboard;
        private Button btnMyPayslip;
        private Button btnMyAttendance;
        private Button btnMyProfile;
        private Button btnLogout;
        private Label lblLinedashboard;
        private Panel pnlHeader;
        private Label lblPageTitle;
        private Panel pnlContent;
        private Panel pnlDashboardContent;
        private Label lblDashboardHeading;
        private DataGridView dgvPresentDays;
        private DataGridView dgvDaysAbsent;
        private Label lblQuickLinks;
        private DataGridView dgvLatestNetPay;
        private Button btnGoToProfile;
        private Button btnGoToPayslip;
        private Button btnGoToAttendance;
        private DataGridViewTextBoxColumn colDaysPresentLabel;
        private DataGridViewTextBoxColumn colDaysPresentValue;
        private DataGridViewTextBoxColumn ColLatestNetPayLabel;
        private DataGridViewTextBoxColumn ColLatestNetPayValue;
        private DataGridViewTextBoxColumn ColDaysAbsentLabel;
        private DataGridViewTextBoxColumn ColDaysAbsentValue;
    }
}