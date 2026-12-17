namespace AutomatedPayrollSystem.forms
{
    partial class EmployeeManagementForm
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
            pnlSidebar = new Panel();
            cmbPosition = new ComboBox();
            btnSearch = new Button();
            txtSearchEmployee = new TextBox();
            lblSearchEmployee = new Label();
            btnDelete = new Button();
            btnDeactivate = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            txtAddress = new TextBox();
            lblAddress = new Label();
            txtContactNo = new TextBox();
            lblContactNo = new Label();
            lblPosition = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            txtEmployeeID = new TextBox();
            lblEmployeeID = new Label();
            lblEmployeeRecords = new Label();
            btnAddEmployee = new Button();
            dgvEmployees = new DataGridView();
            ColEmployeeID = new DataGridViewTextBoxColumn();
            ColName = new DataGridViewTextBoxColumn();
            ColPosition = new DataGridViewTextBoxColumn();
            ColStatus = new DataGridViewTextBoxColumn();
            btnActivate = new Button();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSidebar.BackColor = Color.FromArgb(45, 45, 48);
            pnlSidebar.Controls.Add(btnActivate);
            pnlSidebar.Controls.Add(cmbPosition);
            pnlSidebar.Controls.Add(btnSearch);
            pnlSidebar.Controls.Add(txtSearchEmployee);
            pnlSidebar.Controls.Add(lblSearchEmployee);
            pnlSidebar.Controls.Add(btnDelete);
            pnlSidebar.Controls.Add(btnDeactivate);
            pnlSidebar.Controls.Add(btnUpdate);
            pnlSidebar.Controls.Add(btnSave);
            pnlSidebar.Controls.Add(txtAddress);
            pnlSidebar.Controls.Add(lblAddress);
            pnlSidebar.Controls.Add(txtContactNo);
            pnlSidebar.Controls.Add(lblContactNo);
            pnlSidebar.Controls.Add(lblPosition);
            pnlSidebar.Controls.Add(txtFullName);
            pnlSidebar.Controls.Add(lblFullName);
            pnlSidebar.Controls.Add(txtEmployeeID);
            pnlSidebar.Controls.Add(lblEmployeeID);
            pnlSidebar.Controls.Add(lblEmployeeRecords);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(350, 719);
            pnlSidebar.TabIndex = 0;
            // 
            // cmbPosition
            // 
            cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPosition.FormattingEnabled = true;
            cmbPosition.Location = new Point(90, 209);
            cmbPosition.Name = "cmbPosition";
            cmbPosition.Size = new Size(208, 23);
            cmbPosition.TabIndex = 18;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Navy;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(198, 567);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(81, 30);
            btnSearch.TabIndex = 17;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearchEmployee
            // 
            txtSearchEmployee.Location = new Point(12, 567);
            txtSearchEmployee.Multiline = true;
            txtSearchEmployee.Name = "txtSearchEmployee";
            txtSearchEmployee.Size = new Size(175, 30);
            txtSearchEmployee.TabIndex = 16;
            // 
            // lblSearchEmployee
            // 
            lblSearchEmployee.AutoSize = true;
            lblSearchEmployee.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSearchEmployee.ForeColor = Color.White;
            lblSearchEmployee.Location = new Point(15, 547);
            lblSearchEmployee.Name = "lblSearchEmployee";
            lblSearchEmployee.Size = new Size(125, 17);
            lblSearchEmployee.TabIndex = 15;
            lblSearchEmployee.Text = "SEARCH EMPLOYEE:";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Silver;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.Black;
            btnDelete.Location = new Point(228, 423);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(93, 40);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnDeactivate
            // 
            btnDeactivate.BackColor = Color.Navy;
            btnDeactivate.FlatStyle = FlatStyle.Flat;
            btnDeactivate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeactivate.ForeColor = Color.White;
            btnDeactivate.Location = new Point(15, 487);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(125, 40);
            btnDeactivate.TabIndex = 13;
            btnDeactivate.Text = "DEACTIVATE";
            btnDeactivate.UseVisualStyleBackColor = false;
            btnDeactivate.Click += btnDeactivate_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Navy;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(129, 423);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(93, 40);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Navy;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(15, 423);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 40);
            btnSave.TabIndex = 11;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(90, 349);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(208, 23);
            txtAddress.TabIndex = 10;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.ForeColor = Color.White;
            lblAddress.Location = new Point(15, 350);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(59, 17);
            lblAddress.TabIndex = 9;
            lblAddress.Text = "Address:";
            // 
            // txtContactNo
            // 
            txtContactNo.Location = new Point(90, 279);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(208, 23);
            txtContactNo.TabIndex = 8;
            // 
            // lblContactNo
            // 
            lblContactNo.AutoSize = true;
            lblContactNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactNo.ForeColor = Color.White;
            lblContactNo.Location = new Point(12, 280);
            lblContactNo.Name = "lblContactNo";
            lblContactNo.Size = new Size(77, 17);
            lblContactNo.TabIndex = 7;
            lblContactNo.Text = "Contact No:";
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPosition.ForeColor = Color.White;
            lblPosition.Location = new Point(15, 210);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(57, 17);
            lblPosition.TabIndex = 5;
            lblPosition.Text = "Position:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(90, 139);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(208, 23);
            txtFullName.TabIndex = 4;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFullName.ForeColor = Color.White;
            lblFullName.Location = new Point(15, 140);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(69, 17);
            lblFullName.TabIndex = 3;
            lblFullName.Text = "Full Name:";
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.BackColor = Color.Gainsboro;
            txtEmployeeID.Location = new Point(90, 69);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.ReadOnly = true;
            txtEmployeeID.Size = new Size(208, 23);
            txtEmployeeID.TabIndex = 2;
            // 
            // lblEmployeeID
            // 
            lblEmployeeID.AutoSize = true;
            lblEmployeeID.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmployeeID.ForeColor = Color.White;
            lblEmployeeID.Location = new Point(5, 70);
            lblEmployeeID.Name = "lblEmployeeID";
            lblEmployeeID.Size = new Size(84, 17);
            lblEmployeeID.TabIndex = 1;
            lblEmployeeID.Text = "Employee ID:";
            // 
            // lblEmployeeRecords
            // 
            lblEmployeeRecords.BackColor = Color.Transparent;
            lblEmployeeRecords.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmployeeRecords.ForeColor = Color.White;
            lblEmployeeRecords.Location = new Point(15, 15);
            lblEmployeeRecords.Name = "lblEmployeeRecords";
            lblEmployeeRecords.Size = new Size(264, 45);
            lblEmployeeRecords.TabIndex = 0;
            lblEmployeeRecords.Text = "Employee Records";
            lblEmployeeRecords.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAddEmployee
            // 
            btnAddEmployee.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddEmployee.BackColor = SystemColors.Highlight;
            btnAddEmployee.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddEmployee.ForeColor = Color.White;
            btnAddEmployee.Location = new Point(836, 20);
            btnAddEmployee.Name = "btnAddEmployee";
            btnAddEmployee.Size = new Size(150, 40);
            btnAddEmployee.TabIndex = 1;
            btnAddEmployee.Text = "+ ADD EMPLOYEE";
            btnAddEmployee.UseVisualStyleBackColor = false;
            btnAddEmployee.Click += btnAddEmployee_Click;
            // 
            // dgvEmployees
            // 
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Columns.AddRange(new DataGridViewColumn[] { ColEmployeeID, ColName, ColPosition, ColStatus });
            dgvEmployees.Location = new Point(356, 70);
            dgvEmployees.MultiSelect = false;
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.Size = new Size(630, 580);
            dgvEmployees.TabIndex = 2;
            dgvEmployees.CellClick += dgvEmployees_CellClick;
            dgvEmployees.CellContentClick += dgvEmployees_CellContentClick;
            // 
            // ColEmployeeID
            // 
            ColEmployeeID.FillWeight = 37.7676468F;
            ColEmployeeID.HeaderText = "ID";
            ColEmployeeID.Name = "ColEmployeeID";
            ColEmployeeID.ReadOnly = true;
            // 
            // ColName
            // 
            ColName.FillWeight = 85.87421F;
            ColName.HeaderText = "Name";
            ColName.Name = "ColName";
            ColName.ReadOnly = true;
            // 
            // ColPosition
            // 
            ColPosition.FillWeight = 44.58195F;
            ColPosition.HeaderText = "Position";
            ColPosition.Name = "ColPosition";
            ColPosition.ReadOnly = true;
            // 
            // ColStatus
            // 
            ColStatus.FillWeight = 20.1670876F;
            ColStatus.HeaderText = "Status";
            ColStatus.MinimumWidth = 60;
            ColStatus.Name = "ColStatus";
            ColStatus.ReadOnly = true;
            // 
            // btnActivate
            // 
            btnActivate.BackColor = Color.Navy;
            btnActivate.FlatStyle = FlatStyle.Flat;
            btnActivate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnActivate.ForeColor = Color.White;
            btnActivate.Location = new Point(154, 487);
            btnActivate.Name = "btnActivate";
            btnActivate.Size = new Size(125, 40);
            btnActivate.TabIndex = 19;
            btnActivate.Text = "ACTIVATE";
            btnActivate.UseVisualStyleBackColor = false;
            btnActivate.Click += btnActivate_Click;
            // 
            // EmployeeManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 680);
            Controls.Add(dgvEmployees);
            Controls.Add(btnAddEmployee);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimumSize = new Size(100, 100);
            Name = "EmployeeManagementForm";
            StartPosition = FormStartPosition.Manual;
            Text = "EmployeeManagement";
            Load += EmployeeManagementForm_Load;
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblEmployeeID;
        private Label lblEmployeeRecords;
        private TextBox txtEmployeeID;
        private TextBox txtFullName;
        private Label lblFullName;
        private Label lblPosition;
        private Button btnSave;
        private TextBox txtAddress;
        private Label lblAddress;
        private TextBox txtContactNo;
        private Label lblContactNo;
        private Label lblSearchEmployee;
        private Button btnDelete;
        private Button btnDeactivate;
        private Button btnUpdate;
        private TextBox txtSearchEmployee;
        private Button btnSearch;
        private Button btnAddEmployee;
        private DataGridView dgvEmployees;
        private ComboBox cmbPosition;
        private DataGridViewTextBoxColumn ColEmployeeID;
        private DataGridViewTextBoxColumn ColName;
        private DataGridViewTextBoxColumn ColPosition;
        private DataGridViewTextBoxColumn ColStatus;
        private Button btnActivate;
    }
}