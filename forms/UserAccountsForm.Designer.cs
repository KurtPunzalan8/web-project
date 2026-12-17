namespace AutomatedPayrollSystem.forms
{
    partial class UserAccountsForm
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
            pnlUserDetails = new Panel();
            btnDeactivate = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnSave = new Button();
            chkAccountActive = new CheckBox();
            rbUser = new RadioButton();
            rbAdmin = new RadioButton();
            rbSuperAdmin = new RadioButton();
            lblRole = new Label();
            cmbLinkedEmployees = new ComboBox();
            lblLinkedEmployees = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            pnlUserList = new Panel();
            dgvUserAccounts = new DataGridView();
            ColUsername = new DataGridViewTextBoxColumn();
            ColRole = new DataGridViewTextBoxColumn();
            ColStatus = new DataGridViewTextBoxColumn();
            ColUserId = new DataGridViewTextBoxColumn();
            lblUserListTitle = new Label();
            pnlUserDetails.SuspendLayout();
            pnlUserList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUserAccounts).BeginInit();
            SuspendLayout();
            // 
            // pnlUserDetails
            // 
            pnlUserDetails.Controls.Add(btnDeactivate);
            pnlUserDetails.Controls.Add(btnClear);
            pnlUserDetails.Controls.Add(btnDelete);
            pnlUserDetails.Controls.Add(btnUpdate);
            pnlUserDetails.Controls.Add(btnSave);
            pnlUserDetails.Controls.Add(chkAccountActive);
            pnlUserDetails.Controls.Add(rbUser);
            pnlUserDetails.Controls.Add(rbAdmin);
            pnlUserDetails.Controls.Add(rbSuperAdmin);
            pnlUserDetails.Controls.Add(lblRole);
            pnlUserDetails.Controls.Add(cmbLinkedEmployees);
            pnlUserDetails.Controls.Add(lblLinkedEmployees);
            pnlUserDetails.Controls.Add(txtPassword);
            pnlUserDetails.Controls.Add(lblPassword);
            pnlUserDetails.Controls.Add(txtUsername);
            pnlUserDetails.Controls.Add(lblUsername);
            pnlUserDetails.Dock = DockStyle.Left;
            pnlUserDetails.Location = new Point(0, 0);
            pnlUserDetails.Name = "pnlUserDetails";
            pnlUserDetails.Size = new Size(350, 641);
            pnlUserDetails.TabIndex = 0;
            // 
            // btnDeactivate
            // 
            btnDeactivate.BackColor = Color.Navy;
            btnDeactivate.BackgroundImageLayout = ImageLayout.Stretch;
            btnDeactivate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeactivate.ForeColor = SystemColors.Control;
            btnDeactivate.Location = new Point(91, 425);
            btnDeactivate.Name = "btnDeactivate";
            btnDeactivate.Size = new Size(87, 40);
            btnDeactivate.TabIndex = 15;
            btnDeactivate.Text = "Deactivate";
            btnDeactivate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDeactivate.UseVisualStyleBackColor = false;
            btnDeactivate.Click += btnDeactivate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Navy;
            btnClear.BackgroundImageLayout = ImageLayout.Stretch;
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.Control;
            btnClear.Location = new Point(15, 425);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(70, 40);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Navy;
            btnDelete.BackgroundImageLayout = ImageLayout.Stretch;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.Control;
            btnDelete.Location = new Point(175, 375);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(87, 40);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Navy;
            btnUpdate.BackgroundImageLayout = ImageLayout.Stretch;
            btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = SystemColors.Control;
            btnUpdate.Location = new Point(85, 375);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(80, 40);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "Update";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Navy;
            btnSave.BackgroundImageLayout = ImageLayout.Stretch;
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = SystemColors.Control;
            btnSave.Location = new Point(15, 375);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(65, 40);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // chkAccountActive
            // 
            chkAccountActive.Checked = true;
            chkAccountActive.CheckState = CheckState.Checked;
            chkAccountActive.Location = new Point(20, 325);
            chkAccountActive.Name = "chkAccountActive";
            chkAccountActive.Size = new Size(150, 30);
            chkAccountActive.TabIndex = 10;
            chkAccountActive.Text = "Account Active";
            chkAccountActive.UseVisualStyleBackColor = true;
            // 
            // rbUser
            // 
            rbUser.Location = new Point(230, 285);
            rbUser.Name = "rbUser";
            rbUser.Size = new Size(80, 30);
            rbUser.TabIndex = 9;
            rbUser.TabStop = true;
            rbUser.Text = "User";
            rbUser.UseVisualStyleBackColor = true;
            rbUser.CheckedChanged += rbUser_CheckedChanged;
            // 
            // rbAdmin
            // 
            rbAdmin.Location = new Point(140, 285);
            rbAdmin.Name = "rbAdmin";
            rbAdmin.Size = new Size(80, 30);
            rbAdmin.TabIndex = 8;
            rbAdmin.TabStop = true;
            rbAdmin.Text = "Admin";
            rbAdmin.UseVisualStyleBackColor = true;
            // 
            // rbSuperAdmin
            // 
            rbSuperAdmin.Location = new Point(20, 285);
            rbSuperAdmin.Name = "rbSuperAdmin";
            rbSuperAdmin.Size = new Size(110, 30);
            rbSuperAdmin.TabIndex = 7;
            rbSuperAdmin.TabStop = true;
            rbSuperAdmin.Text = "Super Admin";
            rbSuperAdmin.UseVisualStyleBackColor = true;
            // 
            // lblRole
            // 
            lblRole.Location = new Point(15, 255);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(100, 25);
            lblRole.TabIndex = 6;
            lblRole.Text = "Role";
            // 
            // cmbLinkedEmployees
            // 
            cmbLinkedEmployees.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLinkedEmployees.FormattingEnabled = true;
            cmbLinkedEmployees.Location = new Point(15, 210);
            cmbLinkedEmployees.Name = "cmbLinkedEmployees";
            cmbLinkedEmployees.Size = new Size(310, 23);
            cmbLinkedEmployees.TabIndex = 5;
            cmbLinkedEmployees.SelectedIndexChanged += cmbLinkedEmployees_SelectedIndexChanged;
            // 
            // lblLinkedEmployees
            // 
            lblLinkedEmployees.Location = new Point(15, 180);
            lblLinkedEmployees.Name = "lblLinkedEmployees";
            lblLinkedEmployees.Size = new Size(150, 25);
            lblLinkedEmployees.TabIndex = 4;
            lblLinkedEmployees.Text = "Linked Employees";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(15, 135);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(310, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.Location = new Point(15, 105);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(120, 25);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(15, 50);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(310, 23);
            txtUsername.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.Location = new Point(15, 20);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(120, 25);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username";
            // 
            // pnlUserList
            // 
            pnlUserList.BorderStyle = BorderStyle.FixedSingle;
            pnlUserList.Controls.Add(dgvUserAccounts);
            pnlUserList.Controls.Add(lblUserListTitle);
            pnlUserList.Dock = DockStyle.Top;
            pnlUserList.Location = new Point(350, 0);
            pnlUserList.Name = "pnlUserList";
            pnlUserList.Size = new Size(634, 640);
            pnlUserList.TabIndex = 1;
            // 
            // dgvUserAccounts
            // 
            dgvUserAccounts.AllowUserToAddRows = false;
            dgvUserAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUserAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUserAccounts.Columns.AddRange(new DataGridViewColumn[] { ColUsername, ColRole, ColStatus, ColUserId });
            dgvUserAccounts.Location = new Point(15, 60);
            dgvUserAccounts.MultiSelect = false;
            dgvUserAccounts.Name = "dgvUserAccounts";
            dgvUserAccounts.ReadOnly = true;
            dgvUserAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUserAccounts.Size = new Size(560, 550);
            dgvUserAccounts.TabIndex = 1;
            dgvUserAccounts.CellContentClick += dgvUserAccounts_CellContentClick;
            dgvUserAccounts.SelectionChanged += dgvUserAccounts_SelectionChanged;
            // 
            // ColUsername
            // 
            ColUsername.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColUsername.DataPropertyName = "Username";
            ColUsername.HeaderText = "Username";
            ColUsername.Name = "ColUsername";
            ColUsername.ReadOnly = true;
            ColUsername.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColRole
            // 
            ColRole.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColRole.DataPropertyName = "Role_name";
            ColRole.HeaderText = "Role";
            ColRole.Name = "ColRole";
            ColRole.ReadOnly = true;
            ColRole.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColStatus
            // 
            ColStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColStatus.DataPropertyName = "Account_status";
            ColStatus.HeaderText = "Status";
            ColStatus.Name = "ColStatus";
            ColStatus.ReadOnly = true;
            ColStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // ColUserId
            // 
            ColUserId.DataPropertyName = "user_id";
            ColUserId.HeaderText = "User ID";
            ColUserId.Name = "ColUserId";
            ColUserId.ReadOnly = true;
            ColUserId.Visible = false;
            // 
            // lblUserListTitle
            // 
            lblUserListTitle.Location = new Point(15, 15);
            lblUserListTitle.Name = "lblUserListTitle";
            lblUserListTitle.Size = new Size(250, 30);
            lblUserListTitle.TabIndex = 0;
            lblUserListTitle.Text = "User Accounts";
            // 
            // UserAccountsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 641);
            Controls.Add(pnlUserList);
            Controls.Add(pnlUserDetails);
            FormBorderStyle = FormBorderStyle.None;
            Name = "UserAccountsForm";
            StartPosition = FormStartPosition.Manual;
            Text = "User Accounts";
            pnlUserDetails.ResumeLayout(false);
            pnlUserDetails.PerformLayout();
            pnlUserList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUserAccounts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlUserDetails;
        private Label lblPassword;
        private TextBox txtUsername;
        private Label lblUsername;
        private Label lblLinkedEmployees;
        private TextBox txtPassword;
        private RadioButton rbSuperAdmin;
        private Label lblRole;
        private ComboBox cmbLinkedEmployees;
        private RadioButton rbUser;
        private RadioButton rbAdmin;
        private CheckBox chkAccountActive;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnSave;
        private Panel pnlUserList;
        private Label lblUserListTitle;
        private DataGridView dgvUserAccounts;
        private DataGridViewTextBoxColumn ColUsername;
        private DataGridViewTextBoxColumn ColRole;
        private DataGridViewTextBoxColumn ColStatus;
        private DataGridViewTextBoxColumn ColUserId;
        private Button btnDeactivate;
    }
}