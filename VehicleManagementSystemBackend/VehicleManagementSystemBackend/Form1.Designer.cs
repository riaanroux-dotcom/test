namespace VehicleManagementSystemBackend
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
            btnRegister = new Button();
            btnVehicleFound = new Button();
            label1 = new Label();
            txtRegPlate = new TextBox();
            label2 = new Label();
            txtModel = new TextBox();
            lstOutput = new ListBox();
            lblMessage = new Label();
            SuspendLayout();
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(311, 374);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(203, 23);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "Register Vehicle";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnVehicleFound
            // 
            btnVehicleFound.Location = new Point(632, 374);
            btnVehicleFound.Name = "btnVehicleFound";
            btnVehicleFound.Size = new Size(132, 23);
            btnVehicleFound.TabIndex = 1;
            btnVehicleFound.Text = "Find Vehicle";
            btnVehicleFound.UseVisualStyleBackColor = true;
            btnVehicleFound.Click += btnVehicleFound_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(198, 210);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 2;
            label1.Text = "Registration plate: ";
            label1.Click += label1_Click;
            // 
            // txtRegPlate
            // 
            txtRegPlate.Location = new Point(311, 210);
            txtRegPlate.Name = "txtRegPlate";
            txtRegPlate.Size = new Size(198, 23);
            txtRegPlate.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(259, 123);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 4;
            label2.Text = "Model:";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(311, 115);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(198, 23);
            txtModel.TabIndex = 5;
            // 
            // lstOutput
            // 
            lstOutput.FormattingEnabled = true;
            lstOutput.Location = new Point(682, 58);
            lstOutput.Name = "lstOutput";
            lstOutput.Size = new Size(279, 244);
            lstOutput.TabIndex = 6;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMessage.Location = new Point(54, 460);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(120, 47);
            lblMessage.TabIndex = 7;
            lblMessage.Text = "label3";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1251, 556);
            Controls.Add(lblMessage);
            Controls.Add(lstOutput);
            Controls.Add(txtModel);
            Controls.Add(label2);
            Controls.Add(txtRegPlate);
            Controls.Add(label1);
            Controls.Add(btnVehicleFound);
            Controls.Add(btnRegister);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegister;
        private Button btnVehicleFound;
        private Label label1;
        private TextBox txtRegPlate;
        private Label label2;
        private TextBox txtModel;
        private ListBox lstOutput;
        private Label lblMessage;
    }
}
