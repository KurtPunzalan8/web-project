using System;
using System.Windows.Forms;

namespace AutomatedPayrollSystem.forms
{
    public partial class SystemSettingsForm : Form
    {
        private int currentUserId;

        public SystemSettingsForm(int userId)
        {
            InitializeComponent();

            currentUserId = userId;
        }

        private void btnUserAccounts_Click(object sender, EventArgs e)
        {
            pnlSettingsContent.Controls.Clear();

            UserAccountsForm form = new UserAccountsForm(currentUserId);

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlSettingsContent.Controls.Add(form);
            form.Show();
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            pnlSettingsContent.Controls.Clear();

            RolesManagementForm form = new RolesManagementForm();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlSettingsContent.Controls.Add(form);
            form.Show();
        }
    }
}