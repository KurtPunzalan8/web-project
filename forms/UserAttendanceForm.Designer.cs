namespace AutomatedPayrollSystem.forms
{
    partial class UserAttendanceForm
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblAttendanceHeading = new Label();
            pnlAttendanceContent = new Panel();
            lblTotalHoursSummary = new Label();
            lblDaysAbsentSummary = new Label();
            lblDaysPresentSummary = new Label();
            lblAttendanceSummary = new Label();
            dgvMyAttendance = new DataGridView();
            ColAttendanceDate = new DataGridViewTextBoxColumn();
            ColTimeIn = new DataGridViewTextBoxColumn();
            ColTimeOut = new DataGridViewTextBoxColumn();
            ColTotalHours = new DataGridViewTextBoxColumn();
            ColAttendanceStatus = new DataGridViewTextBoxColumn();
            btnFilter = new Button();
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            lblFrom = new Label();
            lblDaysPresentSummaryValue = new Label();
            lblDaysAbsentSummaryValue = new Label();
            lblTotalHoursSummaryValue = new Label();
            pnlAttendanceContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyAttendance).BeginInit();
            SuspendLayout();
            // 
            // lblAttendanceHeading
            // 
            lblAttendanceHeading.BackColor = Color.Transparent;
            lblAttendanceHeading.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAttendanceHeading.Location = new Point(20, 20);
            lblAttendanceHeading.Name = "lblAttendanceHeading";
            lblAttendanceHeading.Size = new Size(300, 40);
            lblAttendanceHeading.TabIndex = 1;
            lblAttendanceHeading.Tag = "";
            lblAttendanceHeading.Text = "My Attendance";
            lblAttendanceHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlAttendanceContent
            // 
            pnlAttendanceContent.AutoScroll = true;
            pnlAttendanceContent.Controls.Add(lblTotalHoursSummaryValue);
            pnlAttendanceContent.Controls.Add(lblDaysAbsentSummaryValue);
            pnlAttendanceContent.Controls.Add(lblDaysPresentSummaryValue);
            pnlAttendanceContent.Controls.Add(lblTotalHoursSummary);
            pnlAttendanceContent.Controls.Add(lblDaysAbsentSummary);
            pnlAttendanceContent.Controls.Add(lblDaysPresentSummary);
            pnlAttendanceContent.Controls.Add(lblAttendanceSummary);
            pnlAttendanceContent.Controls.Add(dgvMyAttendance);
            pnlAttendanceContent.Controls.Add(btnFilter);
            pnlAttendanceContent.Controls.Add(dtpTo);
            pnlAttendanceContent.Controls.Add(lblTo);
            pnlAttendanceContent.Controls.Add(dtpFrom);
            pnlAttendanceContent.Controls.Add(lblFrom);
            pnlAttendanceContent.Location = new Point(0, 63);
            pnlAttendanceContent.Name = "pnlAttendanceContent";
            pnlAttendanceContent.Size = new Size(1000, 581);
            pnlAttendanceContent.TabIndex = 2;
            // 
            // lblTotalHoursSummary
            // 
            lblTotalHoursSummary.BackColor = Color.Transparent;
            lblTotalHoursSummary.Font = new Font("Segoe UI", 10F);
            lblTotalHoursSummary.Location = new Point(452, 519);
            lblTotalHoursSummary.Name = "lblTotalHoursSummary";
            lblTotalHoursSummary.Size = new Size(150, 25);
            lblTotalHoursSummary.TabIndex = 21;
            lblTotalHoursSummary.Text = "Total Hours:";
            lblTotalHoursSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDaysAbsentSummary
            // 
            lblDaysAbsentSummary.BackColor = Color.Transparent;
            lblDaysAbsentSummary.Font = new Font("Segoe UI", 10F);
            lblDaysAbsentSummary.Location = new Point(259, 519);
            lblDaysAbsentSummary.Name = "lblDaysAbsentSummary";
            lblDaysAbsentSummary.Size = new Size(150, 25);
            lblDaysAbsentSummary.TabIndex = 20;
            lblDaysAbsentSummary.Text = "Days Absent:";
            lblDaysAbsentSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDaysPresentSummary
            // 
            lblDaysPresentSummary.BackColor = Color.Transparent;
            lblDaysPresentSummary.Font = new Font("Segoe UI", 10F);
            lblDaysPresentSummary.Location = new Point(75, 519);
            lblDaysPresentSummary.Name = "lblDaysPresentSummary";
            lblDaysPresentSummary.Size = new Size(150, 25);
            lblDaysPresentSummary.TabIndex = 19;
            lblDaysPresentSummary.Text = "Days Present: ";
            lblDaysPresentSummary.TextAlign = ContentAlignment.MiddleLeft;
            lblDaysPresentSummary.Click += lblDaysPresentSummary_Click;
            // 
            // lblAttendanceSummary
            // 
            lblAttendanceSummary.BackColor = Color.Transparent;
            lblAttendanceSummary.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAttendanceSummary.Location = new Point(40, 484);
            lblAttendanceSummary.Name = "lblAttendanceSummary";
            lblAttendanceSummary.Size = new Size(200, 25);
            lblAttendanceSummary.TabIndex = 18;
            lblAttendanceSummary.Text = "Attendance Summary";
            lblAttendanceSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvMyAttendance
            // 
            dgvMyAttendance.AllowUserToAddRows = false;
            dgvMyAttendance.AllowUserToDeleteRows = false;
            dgvMyAttendance.AllowUserToResizeRows = false;
            dgvMyAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyAttendance.BackgroundColor = SystemColors.ControlLightLight;
            dgvMyAttendance.BorderStyle = BorderStyle.None;
            dgvMyAttendance.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.Navy;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvMyAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvMyAttendance.ColumnHeadersHeight = 40;
            dgvMyAttendance.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMyAttendance.Columns.AddRange(new DataGridViewColumn[] { ColAttendanceDate, ColTimeIn, ColTimeOut, ColTotalHours, ColAttendanceStatus });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.Desktop;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvMyAttendance.DefaultCellStyle = dataGridViewCellStyle4;
            dgvMyAttendance.EnableHeadersVisualStyles = false;
            dgvMyAttendance.GridColor = Color.Gainsboro;
            dgvMyAttendance.Location = new Point(40, 74);
            dgvMyAttendance.MultiSelect = false;
            dgvMyAttendance.Name = "dgvMyAttendance";
            dgvMyAttendance.ReadOnly = true;
            dgvMyAttendance.RowHeadersVisible = false;
            dgvMyAttendance.RowTemplate.Height = 35;
            dgvMyAttendance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyAttendance.Size = new Size(900, 390);
            dgvMyAttendance.TabIndex = 17;
            // 
            // ColAttendanceDate
            // 
            ColAttendanceDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColAttendanceDate.HeaderText = "Date";
            ColAttendanceDate.Name = "ColAttendanceDate";
            ColAttendanceDate.ReadOnly = true;
            ColAttendanceDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColTimeIn
            // 
            ColTimeIn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColTimeIn.HeaderText = "Time In";
            ColTimeIn.Name = "ColTimeIn";
            ColTimeIn.ReadOnly = true;
            ColTimeIn.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColTimeOut
            // 
            ColTimeOut.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColTimeOut.HeaderText = "Time Out";
            ColTimeOut.Name = "ColTimeOut";
            ColTimeOut.ReadOnly = true;
            ColTimeOut.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColTotalHours
            // 
            ColTotalHours.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColTotalHours.HeaderText = "Total Hours";
            ColTotalHours.Name = "ColTotalHours";
            ColTotalHours.ReadOnly = true;
            ColTotalHours.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColAttendanceStatus
            // 
            ColAttendanceStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColAttendanceStatus.HeaderText = "Status";
            ColAttendanceStatus.Name = "ColAttendanceStatus";
            ColAttendanceStatus.ReadOnly = true;
            ColAttendanceStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnFilter
            // 
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFilter.Location = new Point(565, 12);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(100, 30);
            btnFilter.TabIndex = 16;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(365, 14);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(180, 23);
            dtpTo.TabIndex = 15;
            // 
            // lblTo
            // 
            lblTo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTo.Location = new Point(315, 14);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(40, 25);
            lblTo.TabIndex = 14;
            lblTo.Text = "To";
            lblTo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(105, 14);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(180, 23);
            dtpFrom.TabIndex = 13;
            // 
            // lblFrom
            // 
            lblFrom.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFrom.Location = new Point(40, 14);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(60, 25);
            lblFrom.TabIndex = 12;
            lblFrom.Text = "From";
            lblFrom.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDaysPresentSummaryValue
            // 
            lblDaysPresentSummaryValue.BackColor = Color.Transparent;
            lblDaysPresentSummaryValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDaysPresentSummaryValue.Location = new Point(170, 519);
            lblDaysPresentSummaryValue.Name = "lblDaysPresentSummaryValue";
            lblDaysPresentSummaryValue.Size = new Size(90, 25);
            lblDaysPresentSummaryValue.TabIndex = 23;
            lblDaysPresentSummaryValue.Text = "0";
            lblDaysPresentSummaryValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDaysAbsentSummaryValue
            // 
            lblDaysAbsentSummaryValue.BackColor = Color.Transparent;
            lblDaysAbsentSummaryValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDaysAbsentSummaryValue.Location = new Point(356, 519);
            lblDaysAbsentSummaryValue.Name = "lblDaysAbsentSummaryValue";
            lblDaysAbsentSummaryValue.Size = new Size(90, 25);
            lblDaysAbsentSummaryValue.TabIndex = 24;
            lblDaysAbsentSummaryValue.Text = "0";
            lblDaysAbsentSummaryValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalHoursSummaryValue
            // 
            lblTotalHoursSummaryValue.BackColor = Color.Transparent;
            lblTotalHoursSummaryValue.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalHoursSummaryValue.Location = new Point(553, 519);
            lblTotalHoursSummaryValue.Name = "lblTotalHoursSummaryValue";
            lblTotalHoursSummaryValue.Size = new Size(90, 25);
            lblTotalHoursSummaryValue.TabIndex = 25;
            lblTotalHoursSummaryValue.Text = "0";
            lblTotalHoursSummaryValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UserAttendanceForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 641);
            Controls.Add(pnlAttendanceContent);
            Controls.Add(lblAttendanceHeading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UserAttendanceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Attendance";
            pnlAttendanceContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMyAttendance).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblAttendanceHeading;
        private Panel pnlAttendanceContent;
        private Label lblTotalHoursSummary;
        private Label lblDaysAbsentSummary;
        private Label lblDaysPresentSummary;
        private Label lblAttendanceSummary;
        private DataGridView dgvMyAttendance;
        private DataGridViewTextBoxColumn ColAttendanceDate;
        private DataGridViewTextBoxColumn ColTimeIn;
        private DataGridViewTextBoxColumn ColTimeOut;
        private DataGridViewTextBoxColumn ColTotalHours;
        private DataGridViewTextBoxColumn ColAttendanceStatus;
        private Button btnFilter;
        private DateTimePicker dtpTo;
        private Label lblTo;
        private DateTimePicker dtpFrom;
        private Label lblFrom;
        private Label lblDaysAbsentSummaryValue;
        private Label lblDaysPresentSummaryValue;
        private Label lblTotalHoursSummaryValue;
    }
}