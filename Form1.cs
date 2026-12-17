using Org.BouncyCastle.Asn1.Cmp;

namespace AutomatedPayrollSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private async void btnTestConnection_Click(object sender, EventArgs e)
        {
            bool connected = await AutomatedPayrollSystem.Database.DBConnection.TestConnectionAsync();

            if (connected)
            {
                lblstatus.Text = "Connected to MySQL!";
                lblstatus.ForeColor = Color.Green;

                MessageBox.Show("Database connection successful!");
            }
            else
            {
                lblstatus.Text = "Connection failed!";
                lblstatus.ForeColor = Color.Red;

                MessageBox.Show(
                    "Unable to connect. Please check XAMPP, port, database, username and password."
                );
            }
        }

    }
}
