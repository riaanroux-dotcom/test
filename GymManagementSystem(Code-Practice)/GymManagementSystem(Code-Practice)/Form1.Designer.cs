namespace GymManagementSystem_Code_Practice_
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
            txtNewMember = new TextBox();
            lstDisplayMembers = new ListBox();
            label1 = new Label();
            btnAddMember = new Button();
            btnDelete = new Button();
            btnSearchQuery = new Button();
            txtSearchName = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtNewMember
            // 
            txtNewMember.Location = new Point(203, 170);
            txtNewMember.Name = "txtNewMember";
            txtNewMember.Size = new Size(190, 23);
            txtNewMember.TabIndex = 0;
            // 
            // lstDisplayMembers
            // 
            lstDisplayMembers.FormattingEnabled = true;
            lstDisplayMembers.Location = new Point(511, 58);
            lstDisplayMembers.Name = "lstDisplayMembers";
            lstDisplayMembers.Size = new Size(268, 214);
            lstDisplayMembers.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(48, 170);
            label1.Name = "label1";
            label1.Size = new Size(149, 25);
            label1.TabIndex = 2;
            label1.Text = "Member Name:";
            // 
            // btnAddMember
            // 
            btnAddMember.Location = new Point(61, 339);
            btnAddMember.Name = "btnAddMember";
            btnAddMember.Size = new Size(161, 23);
            btnAddMember.TabIndex = 3;
            btnAddMember.Text = "Add member";
            btnAddMember.UseVisualStyleBackColor = true;
            btnAddMember.Click += btnAddMember_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(266, 339);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(158, 23);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete button";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearchQuery
            // 
            btnSearchQuery.Location = new Point(511, 339);
            btnSearchQuery.Name = "btnSearchQuery";
            btnSearchQuery.Size = new Size(259, 23);
            btnSearchQuery.TabIndex = 5;
            btnSearchQuery.Text = "Search Query";
            btnSearchQuery.UseVisualStyleBackColor = true;
            btnSearchQuery.Click += btnSearchQuery_Click;
            // 
            // txtSearchName
            // 
            txtSearchName.Location = new Point(199, 75);
            txtSearchName.Name = "txtSearchName";
            txtSearchName.Size = new Size(194, 23);
            txtSearchName.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(102, 83);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 7;
            label2.Text = "Search Name:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(943, 450);
            Controls.Add(label2);
            Controls.Add(txtSearchName);
            Controls.Add(btnSearchQuery);
            Controls.Add(btnDelete);
            Controls.Add(btnAddMember);
            Controls.Add(label1);
            Controls.Add(lstDisplayMembers);
            Controls.Add(txtNewMember);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNewMember;
        private ListBox lstDisplayMembers;
        private Label label1;
        private Button btnAddMember;
        private Button btnDelete;
        private Button btnSearchQuery;
        private TextBox txtSearchName;
        private Label label2;
    }
}
