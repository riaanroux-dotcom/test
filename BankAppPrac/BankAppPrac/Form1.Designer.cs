namespace BankAppPrac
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
            lblBalance = new Label();
            txtAmount = new TextBox();
            btnCalculate = new Button();
            SuspendLayout();
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBalance.ForeColor = SystemColors.ActiveCaptionText;
            lblBalance.Location = new Point(280, 30);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(85, 30);
            lblBalance.TabIndex = 0;
            lblBalance.Text = "Default";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(204, 86);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(282, 23);
            txtAmount.TabIndex = 1;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(254, 163);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(189, 23);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Calculate Amount";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalculate);
            Controls.Add(txtAmount);
            Controls.Add(lblBalance);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBalance;
        private TextBox txtAmount;
        private Button btnCalculate;
    }
}
