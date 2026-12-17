namespace AutomatedPayrollSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnTestConnection = new Button();
            lblstatus = new Label();
            SuspendLayout();
            // 
            // btnTestConnection
            // 
            btnTestConnection.BackColor = SystemColors.ActiveCaptionText;
            btnTestConnection.Font = new Font("Times New Roman", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnTestConnection.ForeColor = SystemColors.MenuHighlight;
            btnTestConnection.Location = new Point(264, 119);
            btnTestConnection.Name = "btnTestConnection";
            btnTestConnection.Size = new Size(187, 121);
            btnTestConnection.TabIndex = 0;
            btnTestConnection.Text = "Test Database Connection";
            btnTestConnection.UseVisualStyleBackColor = false;
            btnTestConnection.Click += btnTestConnection_Click;
            // 
            // lblstatus
            // 
            lblstatus.AutoSize = true;
            lblstatus.Location = new Point(311, 68);
            lblstatus.Name = "lblstatus";
            lblstatus.Size = new Size(107, 15);
            lblstatus.TabIndex = 1;
            lblstatus.Text = "Not Connected Yet";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblstatus);
            Controls.Add(btnTestConnection);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTestConnection;
        private Label lblstatus;
    }
}
