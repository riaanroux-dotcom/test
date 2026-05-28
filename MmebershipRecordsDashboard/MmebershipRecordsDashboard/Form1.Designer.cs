namespace MmebershipRecordsDashboard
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
            txtInputName = new TextBox();
            label1 = new Label();
            lstDisplay = new ListBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            txtInputType = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtInputName
            // 
            txtInputName.Location = new Point(182, 55);
            txtInputName.Name = "txtInputName";
            txtInputName.Size = new Size(256, 23);
            txtInputName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(103, 63);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 1;
            label1.Text = "Input Name:";
            // 
            // lstDisplay
            // 
            lstDisplay.FormattingEnabled = true;
            lstDisplay.Location = new Point(476, 151);
            lstDisplay.Name = "lstDisplay";
            lstDisplay.Size = new Size(293, 214);
            lstDisplay.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(35, 197);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add user";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(159, 197);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete User";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(303, 197);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search User";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtInputType
            // 
            txtInputType.Location = new Point(187, 108);
            txtInputType.Name = "txtInputType";
            txtInputType.Size = new Size(251, 23);
            txtInputType.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(103, 116);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 7;
            label2.Text = "Input Type";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(txtInputType);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(lstDisplay);
            Controls.Add(label1);
            Controls.Add(txtInputName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInputName;
        private Label label1;
        private ListBox lstDisplay;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnSearch;
        private TextBox txtInputType;
        private Label label2;
    }
}
