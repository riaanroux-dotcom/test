namespace GradeCalculator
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
            btnCalculateGrade = new Button();
            txtScore = new TextBox();
            lblResult = new Label();
            SuspendLayout();
            // 
            // btnCalculateGrade
            // 
            btnCalculateGrade.Location = new Point(389, 326);
            btnCalculateGrade.Name = "btnCalculateGrade";
            btnCalculateGrade.Size = new Size(212, 23);
            btnCalculateGrade.TabIndex = 0;
            btnCalculateGrade.Text = "Calculate Grade";
            btnCalculateGrade.UseVisualStyleBackColor = true;
            btnCalculateGrade.Click += btnCalculateGrade_Click;
            // 
            // txtScore
            // 
            txtScore.Location = new Point(389, 50);
            txtScore.Name = "txtScore";
            txtScore.Size = new Size(212, 23);
            txtScore.TabIndex = 1;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(145, 151);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(98, 32);
            lblResult.TabIndex = 2;
            lblResult.Text = "Default";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1053, 486);
            Controls.Add(lblResult);
            Controls.Add(txtScore);
            Controls.Add(btnCalculateGrade);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalculateGrade;
        private TextBox txtScore;
        private Label lblResult;
    }
}
