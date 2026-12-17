namespace AutomatedPayrollSystem.forms
{
    partial class SystemSettingsForm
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
            lblSystemSettingsTitle = new Label();
            btnUserAccounts = new Button();
            btnRoles = new Button();
            pnlSettingsContent = new Panel();
            SuspendLayout();
            // 
            // lblSystemSettingsTitle
            // 
            lblSystemSettingsTitle.AutoSize = true;
            lblSystemSettingsTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSystemSettingsTitle.Location = new Point(352, 40);
            lblSystemSettingsTitle.Name = "lblSystemSettingsTitle";
            lblSystemSettingsTitle.Size = new Size(152, 25);
            lblSystemSettingsTitle.TabIndex = 0;
            lblSystemSettingsTitle.Text = "System Settings";
            // 
            // btnUserAccounts
            // 
            btnUserAccounts.BackColor = Color.Navy;
            btnUserAccounts.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUserAccounts.ForeColor = SystemColors.Control;
            btnUserAccounts.Location = new Point(20, 65);
            btnUserAccounts.Name = "btnUserAccounts";
            btnUserAccounts.Size = new Size(106, 39);
            btnUserAccounts.TabIndex = 1;
            btnUserAccounts.Text = "User Accounts";
            btnUserAccounts.UseVisualStyleBackColor = false;
            btnUserAccounts.Click += btnUserAccounts_Click;
            // 
            // btnRoles
            // 
            btnRoles.BackColor = Color.Navy;
            btnRoles.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRoles.ForeColor = SystemColors.Control;
            btnRoles.Location = new Point(170, 65);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(75, 39);
            btnRoles.TabIndex = 2;
            btnRoles.Text = "Roles";
            btnRoles.UseVisualStyleBackColor = false;
            btnRoles.Click += btnRoles_Click;
            // 
            // pnlSettingsContent
            // 
            pnlSettingsContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlSettingsContent.BorderStyle = BorderStyle.FixedSingle;
            pnlSettingsContent.Location = new Point(20, 110);
            pnlSettingsContent.Name = "pnlSettingsContent";
            pnlSettingsContent.Size = new Size(960, 550);
            pnlSettingsContent.TabIndex = 3;
            // 
            // SystemSettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 641);
            Controls.Add(pnlSettingsContent);
            Controls.Add(btnRoles);
            Controls.Add(btnUserAccounts);
            Controls.Add(lblSystemSettingsTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SystemSettingsForm";
            StartPosition = FormStartPosition.Manual;
            Text = "System Settings";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSystemSettingsTitle;
        private Button btnUserAccounts;
        private Button btnRoles;
        private Panel pnlSettingsContent;
    }
}