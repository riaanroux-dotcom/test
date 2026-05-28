namespace CodePractice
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
            txtMemberName = new TextBox();
            label1 = new Label();
            btnProcess = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // txtMemberName
            // 
            txtMemberName.Location = new Point(328, 149);
            txtMemberName.Name = "txtMemberName";
            txtMemberName.Size = new Size(255, 23);
            txtMemberName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(258, 155);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 1;
            label1.Text = "User name:";
            // 
            // btnProcess
            // 
            btnProcess.Location = new Point(328, 264);
            btnProcess.Name = "btnProcess";
            btnProcess.Size = new Size(154, 23);
            btnProcess.TabIndex = 2;
            btnProcess.Text = "Process Result";
            btnProcess.UseVisualStyleBackColor = true;
            btnProcess.Click += btnProcess_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(355, 48);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(45, 15);
            lblResult.TabIndex = 3;
            lblResult.Text = "Default";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnProcess);
            Controls.Add(label1);
            Controls.Add(txtMemberName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMemberName;
        private Label label1;
        private Button btnProcess;
        private Label lblResult;
    }
}
