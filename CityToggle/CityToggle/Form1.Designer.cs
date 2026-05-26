namespace CityToggle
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
            txtCityName = new TextBox();
            lblConfirmation = new Label();
            btnProcess = new Button();
            SuspendLayout();
            // 
            // txtCityName
            // 
            txtCityName.Location = new Point(385, 145);
            txtCityName.Name = "txtCityName";
            txtCityName.Size = new Size(219, 23);
            txtCityName.TabIndex = 0;
            // 
            // lblConfirmation
            // 
            lblConfirmation.AutoSize = true;
            lblConfirmation.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmation.Location = new Point(294, 52);
            lblConfirmation.Name = "lblConfirmation";
            lblConfirmation.Size = new Size(82, 25);
            lblConfirmation.TabIndex = 1;
            lblConfirmation.Text = "Default:";
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(278, 275);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(185, 23);
            btnProcess.TabIndex = 2;
            btnProcess.Text = "Show the city";
            btnProcess.UseVisualStyleBackColor = true;
            btnProcess.Click += btnProcess_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnProcess);
            Controls.Add(lblConfirmation);
            Controls.Add(txtCityName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCityName;
        private Label lblConfirmation;
        private Button btnProcess;
    }
}
