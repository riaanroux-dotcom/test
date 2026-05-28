namespace SectionC___CodeRecap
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
            txtClientName = new TextBox();
            label1 = new Label();
            txtIssueDescription = new TextBox();
            label2 = new Label();
            lstDisplay = new ListBox();
            btnAddTicket = new Button();
            SuspendLayout();
            // 
            // txtClientName
            // 
            txtClientName.Location = new Point(176, 42);
            txtClientName.Name = "txtClientName";
            txtClientName.Size = new Size(229, 23);
            txtClientName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(83, 45);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 1;
            label1.Text = "Client Name:";
            // 
            // txtIssueDescription
            // 
            txtIssueDescription.Location = new Point(176, 90);
            txtIssueDescription.Name = "txtIssueDescription";
            txtIssueDescription.Size = new Size(229, 23);
            txtIssueDescription.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 93);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 3;
            label2.Text = "Issue Description:";
            // 
            // lstDisplay
            // 
            lstDisplay.FormattingEnabled = true;
            lstDisplay.Location = new Point(465, 42);
            lstDisplay.Name = "lstDisplay";
            lstDisplay.Size = new Size(281, 289);
            lstDisplay.TabIndex = 4;
            // 
            // btnAddTicket
            // 
            btnAddTicket.Location = new Point(176, 197);
            btnAddTicket.Name = "btnAddTicket";
            btnAddTicket.Size = new Size(167, 23);
            btnAddTicket.TabIndex = 5;
            btnAddTicket.Text = "Add Ticket";
            btnAddTicket.UseVisualStyleBackColor = true;
            btnAddTicket.Click += btnAddTicket_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAddTicket);
            Controls.Add(lstDisplay);
            Controls.Add(label2);
            Controls.Add(txtIssueDescription);
            Controls.Add(label1);
            Controls.Add(txtClientName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtClientName;
        private Label label1;
        private TextBox txtIssueDescription;
        private Label label2;
        private ListBox lstDisplay;
        private Button btnAddTicket;
    }
}
