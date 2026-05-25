namespace Library2._0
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
            lblBookTitle = new Label();
            lblPagesRead = new Label();
            txtPages = new TextBox();
            btnUpdate = new Button();
            SuspendLayout();
            // 
            // lblBookTitle
            // 
            lblBookTitle.AutoSize = true;
            lblBookTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBookTitle.Location = new Point(60, 23);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(125, 30);
            lblBookTitle.TabIndex = 0;
            lblBookTitle.Text = "Book Title: ";
            // 
            // lblPagesRead
            // 
            lblPagesRead.AutoSize = true;
            lblPagesRead.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPagesRead.Location = new Point(69, 92);
            lblPagesRead.Name = "lblPagesRead";
            lblPagesRead.Size = new Size(65, 25);
            lblPagesRead.TabIndex = 1;
            lblPagesRead.Text = "label2";
            // 
            // txtPages
            // 
            txtPages.Location = new Point(355, 92);
            txtPages.Name = "txtPages";
            txtPages.Size = new Size(236, 23);
            txtPages.TabIndex = 2;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(307, 263);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(199, 23);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update Progress";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnUpdate);
            Controls.Add(txtPages);
            Controls.Add(lblPagesRead);
            Controls.Add(lblBookTitle);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBookTitle;
        private Label lblPagesRead;
        private TextBox txtPages;
        private Button btnUpdate;
    }
}
