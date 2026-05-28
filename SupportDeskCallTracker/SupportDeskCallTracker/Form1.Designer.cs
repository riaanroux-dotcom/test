namespace SupportDeskCallTracker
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
            label2 = new Label();
            txtTicketRef = new TextBox();
            label3 = new Label();
            txtDuration = new TextBox();
            btnSaveCall = new Button();
            btnSearchCall = new Button();
            btnDeleteCall = new Button();
            SuspendLayout();
            // 
            // txtClientName
            // 
            txtClientName.Location = new Point(277, 60);
            txtClientName.Name = "txtClientName";
            txtClientName.Size = new Size(233, 23);
            txtClientName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(195, 63);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 1;
            label1.Text = "Client Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(195, 111);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 2;
            label2.Text = "Ticket Reference:";
            // 
            // txtTicketRef
            // 
            txtTicketRef.Location = new Point(298, 103);
            txtTicketRef.Name = "txtTicketRef";
            txtTicketRef.Size = new Size(212, 23);
            txtTicketRef.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(194, 153);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 4;
            label3.Text = "Duration:";
            // 
            // txtDuration
            // 
            txtDuration.Location = new Point(268, 152);
            txtDuration.Name = "txtDuration";
            txtDuration.Size = new Size(242, 23);
            txtDuration.TabIndex = 5;
            // 
            // btnSaveCall
            // 
            btnSaveCall.Location = new Point(196, 268);
            btnSaveCall.Name = "btnSaveCall";
            btnSaveCall.Size = new Size(75, 35);
            btnSaveCall.TabIndex = 6;
            btnSaveCall.Text = "Save Call";
            btnSaveCall.UseVisualStyleBackColor = true;
            btnSaveCall.Click += btnSaveCall_Click;
            // 
            // btnSearchCall
            // 
            btnSearchCall.Location = new Point(317, 270);
            btnSearchCall.Name = "btnSearchCall";
            btnSearchCall.Size = new Size(98, 33);
            btnSearchCall.TabIndex = 7;
            btnSearchCall.Text = "Search Call";
            btnSearchCall.UseVisualStyleBackColor = true;
            // 
            // btnDeleteCall
            // 
            btnDeleteCall.Location = new Point(479, 268);
            btnDeleteCall.Name = "btnDeleteCall";
            btnDeleteCall.Size = new Size(91, 35);
            btnDeleteCall.TabIndex = 8;
            btnDeleteCall.Text = "DeleteCall";
            btnDeleteCall.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1092, 536);
            Controls.Add(btnDeleteCall);
            Controls.Add(btnSearchCall);
            Controls.Add(btnSaveCall);
            Controls.Add(txtDuration);
            Controls.Add(label3);
            Controls.Add(txtTicketRef);
            Controls.Add(label2);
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
        private Label label2;
        private TextBox txtTicketRef;
        private Label label3;
        private TextBox txtDuration;
        private Button btnSaveCall;
        private Button btnSearchCall;
        private Button btnDeleteCall;
    }
}
