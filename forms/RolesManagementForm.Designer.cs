namespace AutomatedPayrollSystem.forms
{
    partial class RolesManagementForm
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
            lblRolesTitle = new Label();
            lblRoleName = new Label();
            txtRoleName = new TextBox();
            btnAddRole = new Button();
            btnUpdateRole = new Button();
            btnClearRole = new Button();
            dgvRoles = new DataGridView();
            ColRoleId = new DataGridViewTextBoxColumn();
            ColRoleName = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            SuspendLayout();
            // 
            // lblRolesTitle
            // 
            lblRolesTitle.Location = new Point(20, 20);
            lblRolesTitle.Name = "lblRolesTitle";
            lblRolesTitle.Size = new Size(300, 35);
            lblRolesTitle.TabIndex = 0;
            lblRolesTitle.Text = "Role Management";
            // 
            // lblRoleName
            // 
            lblRoleName.Location = new Point(20, 80);
            lblRoleName.Name = "lblRoleName";
            lblRoleName.Size = new Size(120, 25);
            lblRoleName.TabIndex = 1;
            lblRoleName.Text = "Role Name";
            // 
            // txtRoleName
            // 
            txtRoleName.Location = new Point(20, 110);
            txtRoleName.Name = "txtRoleName";
            txtRoleName.Size = new Size(350, 23);
            txtRoleName.TabIndex = 2;
            // 
            // btnAddRole
            // 
            btnAddRole.Location = new Point(390, 110);
            btnAddRole.Name = "btnAddRole";
            btnAddRole.Size = new Size(120, 40);
            btnAddRole.TabIndex = 3;
            btnAddRole.Text = "Add Role";
            btnAddRole.UseVisualStyleBackColor = true;
            btnAddRole.Click += btnAddRole_Click;
            // 
            // btnUpdateRole
            // 
            btnUpdateRole.Location = new Point(520, 110);
            btnUpdateRole.Name = "btnUpdateRole";
            btnUpdateRole.Size = new Size(130, 40);
            btnUpdateRole.TabIndex = 4;
            btnUpdateRole.Text = "Update Role";
            btnUpdateRole.UseVisualStyleBackColor = true;
            btnUpdateRole.Click += btnUpdateRole_Click;
            // 
            // btnClearRole
            // 
            btnClearRole.Location = new Point(660, 110);
            btnClearRole.Name = "btnClearRole";
            btnClearRole.Size = new Size(100, 40);
            btnClearRole.TabIndex = 5;
            btnClearRole.Text = "Clear Role";
            btnClearRole.UseVisualStyleBackColor = true;
            btnClearRole.Click += btnClearRole_Click;
            // 
            // dgvRoles
            // 
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoles.Columns.AddRange(new DataGridViewColumn[] { ColRoleId, ColRoleName });
            dgvRoles.Location = new Point(20, 180);
            dgvRoles.MultiSelect = false;
            dgvRoles.Name = "dgvRoles";
            dgvRoles.ReadOnly = true;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.Size = new Size(920, 340);
            dgvRoles.TabIndex = 6;
            dgvRoles.SelectionChanged += dgvRoles_SelectionChanged;
            // 
            // ColRoleId
            // 
            ColRoleId.DataPropertyName = "role_id";
            ColRoleId.HeaderText = "Role ID";
            ColRoleId.Name = "ColRoleId";
            ColRoleId.ReadOnly = true;
            // 
            // ColRoleName
            // 
            ColRoleName.DataPropertyName = "role_name";
            ColRoleName.HeaderText = "Role Name";
            ColRoleName.Name = "ColRoleName";
            ColRoleName.ReadOnly = true;
            // 
            // RolesManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 550);
            Controls.Add(dgvRoles);
            Controls.Add(btnClearRole);
            Controls.Add(btnUpdateRole);
            Controls.Add(btnAddRole);
            Controls.Add(txtRoleName);
            Controls.Add(lblRoleName);
            Controls.Add(lblRolesTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RolesManagementForm";
            StartPosition = FormStartPosition.Manual;
            Text = "Roles Management";
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRolesTitle;
        private Label lblRoleName;
        private TextBox txtRoleName;
        private Button btnAddRole;
        private Button btnUpdateRole;
        private Button btnClearRole;
        private DataGridView dgvRoles;
        private DataGridViewTextBoxColumn ColRoleId;
        private DataGridViewTextBoxColumn ColRoleName;
    }
}