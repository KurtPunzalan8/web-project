namespace AutomatedPayrollSystem.forms
{
    partial class LogInForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogInForm));
            pnlLogIn = new Panel();
            panel3 = new Panel();
            pb2 = new PictureBox();
            txtPassword = new TextBox();
            panel2 = new Panel();
            pb1 = new PictureBox();
            txtUsername = new TextBox();
            lbPleaseLogin = new Label();
            btnLogIn = new Button();
            lblWelcome = new Label();
            pnlAutomated = new Panel();
            pb3 = new PictureBox();
            lblQuote = new Label();
            lblLine = new Label();
            lblSubTitle = new Label();
            lblTitle = new Label();
            pnlLogIn.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb1).BeginInit();
            pnlAutomated.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb3).BeginInit();
            SuspendLayout();
            // 
            // pnlLogIn
            // 
            pnlLogIn.Controls.Add(panel3);
            pnlLogIn.Controls.Add(panel2);
            pnlLogIn.Controls.Add(lbPleaseLogin);
            pnlLogIn.Controls.Add(btnLogIn);
            pnlLogIn.Controls.Add(lblWelcome);
            pnlLogIn.Location = new Point(422, 1);
            pnlLogIn.Name = "pnlLogIn";
            pnlLogIn.Size = new Size(460, 507);
            pnlLogIn.TabIndex = 0;
            pnlLogIn.Paint += pnlLogIn_Paint;
            // 
            // panel3
            // 
            panel3.Controls.Add(pb2);
            panel3.Controls.Add(txtPassword);
            panel3.Location = new Point(107, 252);
            panel3.Name = "panel3";
            panel3.Size = new Size(255, 47);
            panel3.TabIndex = 8;
            // 
            // pb2
            // 
            pb2.BackgroundImage = (Image)resources.GetObject("pb2.BackgroundImage");
            pb2.BackgroundImageLayout = ImageLayout.Stretch;
            pb2.ErrorImage = (Image)resources.GetObject("pb2.ErrorImage");
            pb2.InitialImage = Properties.Resources.d9d912f8_15c2_4f0a_a369_2aa2be49c48e;
            pb2.Location = new Point(3, 3);
            pb2.Name = "pb2";
            pb2.Size = new Size(45, 41);
            pb2.TabIndex = 1;
            pb2.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(54, 12);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(189, 23);
            txtPassword.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(pb1);
            panel2.Controls.Add(txtUsername);
            panel2.Location = new Point(107, 175);
            panel2.Name = "panel2";
            panel2.Size = new Size(255, 47);
            panel2.TabIndex = 7;
            // 
            // pb1
            // 
            pb1.BackgroundImage = (Image)resources.GetObject("pb1.BackgroundImage");
            pb1.BackgroundImageLayout = ImageLayout.Stretch;
            pb1.ErrorImage = Properties.Resources.fd19b31c_a758_4c93_8743_71ad869e012f;
            pb1.InitialImage = Properties.Resources.fd19b31c_a758_4c93_8743_71ad869e012f;
            pb1.Location = new Point(3, 3);
            pb1.Name = "pb1";
            pb1.Size = new Size(45, 41);
            pb1.TabIndex = 1;
            pb1.TabStop = false;
            pb1.Click += pictureBox1_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(54, 12);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(189, 23);
            txtUsername.TabIndex = 0;
            txtUsername.TextChanged += txtusername_TextChanged;
            // 
            // lbPleaseLogin
            // 
            lbPleaseLogin.AutoSize = true;
            lbPleaseLogin.FlatStyle = FlatStyle.System;
            lbPleaseLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbPleaseLogin.Location = new Point(172, 125);
            lbPleaseLogin.Name = "lbPleaseLogin";
            lbPleaseLogin.Size = new Size(130, 15);
            lbPleaseLogin.TabIndex = 6;
            lbPleaseLogin.Text = "Please Login to Access";
            // 
            // btnLogIn
            // 
            btnLogIn.BackColor = Color.Navy;
            btnLogIn.FlatStyle = FlatStyle.Flat;
            btnLogIn.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogIn.ForeColor = SystemColors.ControlLight;
            btnLogIn.Location = new Point(67, 320);
            btnLogIn.Name = "btnLogIn";
            btnLogIn.Size = new Size(340, 45);
            btnLogIn.TabIndex = 5;
            btnLogIn.Text = "Log In";
            btnLogIn.UseVisualStyleBackColor = false;
            btnLogIn.Click += btnLogIn_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(48, 73);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(380, 52);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "WELCOME BACK!";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Click += lblTitle_Click;
            // 
            // pnlAutomated
            // 
            pnlAutomated.BackColor = Color.FromArgb(0, 0, 64);
            pnlAutomated.Controls.Add(pb3);
            pnlAutomated.Controls.Add(lblQuote);
            pnlAutomated.Controls.Add(lblLine);
            pnlAutomated.Controls.Add(lblSubTitle);
            pnlAutomated.Controls.Add(lblTitle);
            pnlAutomated.Location = new Point(-3, 1);
            pnlAutomated.Name = "pnlAutomated";
            pnlAutomated.Size = new Size(419, 517);
            pnlAutomated.TabIndex = 1;
            pnlAutomated.Paint += panel1_Paint;
            // 
            // pb3
            // 
            pb3.BackgroundImage = (Image)resources.GetObject("pb3.BackgroundImage");
            pb3.BackgroundImageLayout = ImageLayout.Stretch;
            pb3.Location = new Point(96, 57);
            pb3.Name = "pb3";
            pb3.Size = new Size(223, 151);
            pb3.TabIndex = 4;
            pb3.TabStop = false;
            // 
            // lblQuote
            // 
            lblQuote.AutoSize = true;
            lblQuote.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblQuote.ForeColor = SystemColors.ControlLight;
            lblQuote.Location = new Point(133, 320);
            lblQuote.Name = "lblQuote";
            lblQuote.Size = new Size(161, 17);
            lblQuote.TabIndex = 3;
            lblQuote.Text = "\"Manage, Track, and Pay\"";
            // 
            // lblLine
            // 
            lblLine.AutoSize = true;
            lblLine.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLine.ForeColor = SystemColors.ActiveCaption;
            lblLine.Location = new Point(106, 285);
            lblLine.Name = "lblLine";
            lblLine.Size = new Size(213, 21);
            lblLine.TabIndex = 2;
            lblLine.Text = "_____________________________";
            lblLine.Click += label4_Click;
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubTitle.ForeColor = SystemColors.ControlLightLight;
            lblSubTitle.Location = new Point(79, 252);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(273, 21);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "with Attendance Management System";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.ControlLightLight;
            lblTitle.Location = new Point(29, 211);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(369, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "AUTOMATED PAYROLL SYSTEM";
            lblTitle.Click += label2_Click;
            // 
            // LogInForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 511);
            Controls.Add(pnlAutomated);
            Controls.Add(pnlLogIn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "LogInForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Automated Payroll System -LogIn";
            pnlLogIn.ResumeLayout(false);
            pnlLogIn.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb1).EndInit();
            pnlAutomated.ResumeLayout(false);
            pnlAutomated.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogIn;
        private Label lblWelcome;
        private Button btnLogIn;
        private Panel pnlAutomated;
        private Label lbPleaseLogin;
        private Label lblTitle;
        private Label lblLine;
        private Label lblSubTitle;
        private Label lblQuote;
        private Panel panel3;
        private Panel panel2;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private PictureBox pb1;
        private PictureBox pb2;
        private PictureBox pb3;
    }
}