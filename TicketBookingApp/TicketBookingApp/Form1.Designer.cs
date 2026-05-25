namespace TicketBookingApp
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
            txtAge = new TextBox();
            btnCalculateAge = new Button();
            SuspendLayout();
            // 
            // txtAge
            // 
            txtAge.Location = new Point(437, 70);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(230, 23);
            txtAge.TabIndex = 0;
            // 
            // btnCalculateAge
            // 
            btnCalculateAge.Location = new Point(463, 188);
            btnCalculateAge.Name = "btnCalculateAge";
            btnCalculateAge.Size = new Size(166, 23);
            btnCalculateAge.TabIndex = 1;
            btnCalculateAge.Text = "button1";
            btnCalculateAge.UseVisualStyleBackColor = true;
            btnCalculateAge.Click += btnCalculateAge_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1210, 450);
            Controls.Add(btnCalculateAge);
            Controls.Add(txtAge);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAge;
        private Button btnCalculateAge;
    }
}
