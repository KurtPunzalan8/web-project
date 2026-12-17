namespace AutomatedPayrollSystem.forms
{
    partial class AttendanceManagementForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AttendanceManagementForm));
            rbPresent = new RadioButton();
            rbAbsent = new RadioButton();
            lblAttendanceData = new Label();
            lblEmployee = new Label();
            lblStatus = new Label();
            txtAttendanceDate = new TextBox();
            btnAttendanceSave = new Button();
            btnAttendanceUpdate = new Button();
            btnAttendanceClear = new Button();
            pnlAttendance = new Panel();
            dgvAttendanceRecords = new DataGridView();
            ColDate = new DataGridViewTextBoxColumn();
            ColEmployeeName = new DataGridViewTextBoxColumn();
            ColStatus = new DataGridViewTextBoxColumn();
            ColTimeIn = new DataGridViewTextBoxColumn();
            ColTimeOut = new DataGridViewTextBoxColumn();
            pbCalendar = new PictureBox();
            lblAttendanceRecords = new Label();
            cmbEmployee = new ComboBox();
            btnTimeIn = new Button();
            btnTimeOut = new Button();
            lblTimeIn = new Label();
            lblTimeOut = new Label();
            txtTimeIn = new TextBox();
            txtTimeOut = new TextBox();
            btnAttendanceDelete = new Button();
            pnlAttendance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttendanceRecords).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbCalendar).BeginInit();
            SuspendLayout();
            // 
            // rbPresent
            // 
            rbPresent.Location = new Point(145, 110);
            rbPresent.Name = "rbPresent";
            rbPresent.Size = new Size(100, 30);
            rbPresent.TabIndex = 0;
            rbPresent.TabStop = true;
            rbPresent.Text = "Present";
            rbPresent.UseVisualStyleBackColor = true;
            // 
            // rbAbsent
            // 
            rbAbsent.Location = new Point(250, 110);
            rbAbsent.Name = "rbAbsent";
            rbAbsent.Size = new Size(100, 30);
            rbAbsent.TabIndex = 2;
            rbAbsent.TabStop = true;
            rbAbsent.Text = "Absent";
            rbAbsent.UseVisualStyleBackColor = true;
            rbAbsent.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // lblAttendanceData
            // 
            lblAttendanceData.Location = new Point(30, 55);
            lblAttendanceData.Name = "lblAttendanceData";
            lblAttendanceData.Size = new Size(110, 30);
            lblAttendanceData.TabIndex = 3;
            lblAttendanceData.Text = "Attendance Date:";
            lblAttendanceData.TextAlign = ContentAlignment.MiddleLeft;
            lblAttendanceData.Click += label1_Click;
            // 
            // lblEmployee
            // 
            lblEmployee.Location = new Point(360, 55);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(90, 30);
            lblEmployee.TabIndex = 4;
            lblEmployee.Text = "Employee:";
            lblEmployee.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(30, 110);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(110, 30);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Status:";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAttendanceDate
            // 
            txtAttendanceDate.Location = new Point(145, 55);
            txtAttendanceDate.Name = "txtAttendanceDate";
            txtAttendanceDate.Size = new Size(180, 23);
            txtAttendanceDate.TabIndex = 6;
            // 
            // btnAttendanceSave
            // 
            btnAttendanceSave.BackColor = Color.Navy;
            btnAttendanceSave.BackgroundImageLayout = ImageLayout.Stretch;
            btnAttendanceSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAttendanceSave.ForeColor = SystemColors.Control;
            btnAttendanceSave.Location = new Point(30, 165);
            btnAttendanceSave.Name = "btnAttendanceSave";
            btnAttendanceSave.Size = new Size(130, 40);
            btnAttendanceSave.TabIndex = 8;
            btnAttendanceSave.Text = "Save";
            btnAttendanceSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAttendanceSave.UseVisualStyleBackColor = false;
            btnAttendanceSave.Click += btnSave_Click;
            // 
            // btnAttendanceUpdate
            // 
            btnAttendanceUpdate.BackColor = Color.Navy;
            btnAttendanceUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAttendanceUpdate.ForeColor = SystemColors.Control;
            btnAttendanceUpdate.Location = new Point(175, 165);
            btnAttendanceUpdate.Name = "btnAttendanceUpdate";
            btnAttendanceUpdate.Size = new Size(130, 40);
            btnAttendanceUpdate.TabIndex = 9;
            btnAttendanceUpdate.Text = "Update";
            btnAttendanceUpdate.UseVisualStyleBackColor = false;
            btnAttendanceUpdate.Click += btnAttendanceUpdate_Click;
            // 
            // btnAttendanceClear
            // 
            btnAttendanceClear.BackColor = Color.Silver;
            btnAttendanceClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAttendanceClear.Location = new Point(320, 165);
            btnAttendanceClear.Name = "btnAttendanceClear";
            btnAttendanceClear.Size = new Size(130, 40);
            btnAttendanceClear.TabIndex = 10;
            btnAttendanceClear.Text = "Clear";
            btnAttendanceClear.UseVisualStyleBackColor = false;
            btnAttendanceClear.Click += btnAttendance_Clear;
            // 
            // pnlAttendance
            // 
            pnlAttendance.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlAttendance.Controls.Add(dgvAttendanceRecords);
            pnlAttendance.Controls.Add(pbCalendar);
            pnlAttendance.Controls.Add(lblAttendanceRecords);
            pnlAttendance.Location = new Point(20, 230);
            pnlAttendance.Name = "pnlAttendance";
            pnlAttendance.Size = new Size(960, 420);
            pnlAttendance.TabIndex = 11;
            // 
            // dgvAttendanceRecords
            // 
            dgvAttendanceRecords.AllowUserToAddRows = false;
            dgvAttendanceRecords.AllowUserToDeleteRows = false;
            dgvAttendanceRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAttendanceRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendanceRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAttendanceRecords.Columns.AddRange(new DataGridViewColumn[] { ColDate, ColEmployeeName, ColStatus, ColTimeIn, ColTimeOut });
            dgvAttendanceRecords.EnableHeadersVisualStyles = false;
            dgvAttendanceRecords.Location = new Point(20, 55);
            dgvAttendanceRecords.MultiSelect = false;
            dgvAttendanceRecords.Name = "dgvAttendanceRecords";
            dgvAttendanceRecords.ReadOnly = true;
            dgvAttendanceRecords.RowHeadersVisible = false;
            dgvAttendanceRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendanceRecords.Size = new Size(910, 340);
            dgvAttendanceRecords.TabIndex = 0;
            dgvAttendanceRecords.CellClick += dgvAttendanceRecords_CellClick;
            dgvAttendanceRecords.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // ColDate
            // 
            ColDate.HeaderText = "Date";
            ColDate.MinimumWidth = 7;
            ColDate.Name = "ColDate";
            ColDate.ReadOnly = true;
            // 
            // ColEmployeeName
            // 
            ColEmployeeName.HeaderText = "Employee Name";
            ColEmployeeName.Name = "ColEmployeeName";
            ColEmployeeName.ReadOnly = true;
            // 
            // ColStatus
            // 
            ColStatus.HeaderText = "Status";
            ColStatus.Name = "ColStatus";
            ColStatus.ReadOnly = true;
            // 
            // ColTimeIn
            // 
            ColTimeIn.HeaderText = "Time In";
            ColTimeIn.Name = "ColTimeIn";
            ColTimeIn.ReadOnly = true;
            // 
            // ColTimeOut
            // 
            ColTimeOut.HeaderText = "Time Out";
            ColTimeOut.Name = "ColTimeOut";
            ColTimeOut.ReadOnly = true;
            // 
            // pbCalendar
            // 
            pbCalendar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pbCalendar.BackgroundImage = (Image)resources.GetObject("pbCalendar.BackgroundImage");
            pbCalendar.BackgroundImageLayout = ImageLayout.Stretch;
            pbCalendar.Image = (Image)resources.GetObject("pbCalendar.Image");
            pbCalendar.Location = new Point(850, 10);
            pbCalendar.Name = "pbCalendar";
            pbCalendar.Size = new Size(80, 30);
            pbCalendar.SizeMode = PictureBoxSizeMode.Zoom;
            pbCalendar.TabIndex = 2;
            pbCalendar.TabStop = false;
            pbCalendar.Click += pbCalendar_Click;
            // 
            // lblAttendanceRecords
            // 
            lblAttendanceRecords.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAttendanceRecords.Location = new Point(20, 10);
            lblAttendanceRecords.Name = "lblAttendanceRecords";
            lblAttendanceRecords.Size = new Size(300, 30);
            lblAttendanceRecords.TabIndex = 0;
            lblAttendanceRecords.Text = "Attendance Records";
            lblAttendanceRecords.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbEmployee
            // 
            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployee.FormattingEnabled = true;
            cmbEmployee.Location = new Point(455, 55);
            cmbEmployee.Name = "cmbEmployee";
            cmbEmployee.Size = new Size(220, 23);
            cmbEmployee.TabIndex = 12;
            // 
            // btnTimeIn
            // 
            btnTimeIn.BackColor = Color.Navy;
            btnTimeIn.BackgroundImageLayout = ImageLayout.Stretch;
            btnTimeIn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimeIn.ForeColor = SystemColors.Control;
            btnTimeIn.Location = new Point(620, 165);
            btnTimeIn.Name = "btnTimeIn";
            btnTimeIn.Size = new Size(150, 40);
            btnTimeIn.TabIndex = 13;
            btnTimeIn.Text = "Time In";
            btnTimeIn.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimeIn.UseVisualStyleBackColor = false;
            btnTimeIn.Click += btnTimeIn_Click;
            // 
            // btnTimeOut
            // 
            btnTimeOut.BackColor = Color.Navy;
            btnTimeOut.BackgroundImageLayout = ImageLayout.Stretch;
            btnTimeOut.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimeOut.ForeColor = SystemColors.Control;
            btnTimeOut.Location = new Point(790, 165);
            btnTimeOut.Name = "btnTimeOut";
            btnTimeOut.Size = new Size(150, 40);
            btnTimeOut.TabIndex = 14;
            btnTimeOut.Text = "Time Out";
            btnTimeOut.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimeOut.UseVisualStyleBackColor = false;
            btnTimeOut.Click += btnTimeOut_Click;
            // 
            // lblTimeIn
            // 
            lblTimeIn.Location = new Point(620, 120);
            lblTimeIn.Name = "lblTimeIn";
            lblTimeIn.Size = new Size(70, 30);
            lblTimeIn.TabIndex = 15;
            lblTimeIn.Text = "Time In";
            lblTimeIn.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTimeOut
            // 
            lblTimeOut.Location = new Point(810, 120);
            lblTimeOut.Name = "lblTimeOut";
            lblTimeOut.Size = new Size(80, 30);
            lblTimeOut.TabIndex = 16;
            lblTimeOut.Text = "Time Out";
            lblTimeOut.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTimeIn
            // 
            txtTimeIn.Enabled = false;
            txtTimeIn.Location = new Point(690, 120);
            txtTimeIn.Name = "txtTimeIn";
            txtTimeIn.Size = new Size(110, 23);
            txtTimeIn.TabIndex = 17;
            // 
            // txtTimeOut
            // 
            txtTimeOut.Enabled = false;
            txtTimeOut.Location = new Point(890, 120);
            txtTimeOut.Name = "txtTimeOut";
            txtTimeOut.Size = new Size(90, 23);
            txtTimeOut.TabIndex = 18;
            // 
            // btnAttendanceDelete
            // 
            btnAttendanceDelete.BackColor = Color.Navy;
            btnAttendanceDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAttendanceDelete.ForeColor = SystemColors.Control;
            btnAttendanceDelete.Location = new Point(465, 165);
            btnAttendanceDelete.Name = "btnAttendanceDelete";
            btnAttendanceDelete.Size = new Size(130, 40);
            btnAttendanceDelete.TabIndex = 19;
            btnAttendanceDelete.Text = "Delete";
            btnAttendanceDelete.UseVisualStyleBackColor = false;
            btnAttendanceDelete.Click += btnAttendanceDelete_Click;
            // 
            // AttendanceManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 680);
            Controls.Add(btnAttendanceDelete);
            Controls.Add(txtTimeOut);
            Controls.Add(txtTimeIn);
            Controls.Add(lblTimeOut);
            Controls.Add(lblTimeIn);
            Controls.Add(btnTimeOut);
            Controls.Add(btnTimeIn);
            Controls.Add(cmbEmployee);
            Controls.Add(pnlAttendance);
            Controls.Add(btnAttendanceClear);
            Controls.Add(btnAttendanceUpdate);
            Controls.Add(btnAttendanceSave);
            Controls.Add(txtAttendanceDate);
            Controls.Add(lblStatus);
            Controls.Add(lblEmployee);
            Controls.Add(lblAttendanceData);
            Controls.Add(rbAbsent);
            Controls.Add(rbPresent);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AttendanceManagementForm";
            StartPosition = FormStartPosition.Manual;
            Text = "AttendanceManagement";
            Load += AttendanceManagementForm_Load;
            pnlAttendance.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAttendanceRecords).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbCalendar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbPresent;
        private RadioButton rbAbsent;
        private Label lblAttendanceData;
        private Label lblEmployee;
        private Label lblStatus;
        private TextBox txtAttendanceDate;
        private Button btnAttendanceSave;
        private Button btnAttendanceUpdate;
        private Button btnAttendanceClear;
        private Panel pnlAttendance;
        private Label lblAttendanceRecords;
        private PictureBox pbCalendar;
        private DataGridView dgvAttendanceRecords;
        private ComboBox cmbEmployee;
        private Button btnTimeIn;
        private Button btnTimeOut;
        private DataGridViewTextBoxColumn ColDate;
        private DataGridViewTextBoxColumn ColEmployeeName;
        private DataGridViewTextBoxColumn ColStatus;
        private DataGridViewTextBoxColumn ColTimeIn;
        private DataGridViewTextBoxColumn ColTimeOut;
        private Label lblTimeIn;
        private Label lblTimeOut;
        private TextBox txtTimeIn;
        private TextBox txtTimeOut;
        private Button btnAttendanceDelete;
    }
}