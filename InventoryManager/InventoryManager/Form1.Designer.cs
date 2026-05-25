namespace InventoryManager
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
            lblStock = new Label();
            label1 = new Label();
            txtAmount = new TextBox();
            btnRestock = new Button();
            btnSell = new Button();
            SuspendLayout();
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStock.Location = new Point(89, 50);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(77, 25);
            lblStock.TabIndex = 0;
            lblStock.Text = "Default";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(89, 124);
            label1.Name = "label1";
            label1.Size = new Size(223, 25);
            label1.TabIndex = 1;
            label1.Text = "Enter amount of Stock :";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(336, 124);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(179, 23);
            txtAmount.TabIndex = 2;
            // 
            // btnRestock
            // 
            btnRestock.Location = new Point(91, 232);
            btnRestock.Name = "btnRestock";
            btnRestock.Size = new Size(108, 23);
            btnRestock.TabIndex = 3;
            btnRestock.Text = "Restock Button";
            btnRestock.UseVisualStyleBackColor = true;
            btnRestock.Click += btnRestock_Click;
            // 
            // btnSell
            // 
            btnSell.Location = new Point(396, 232);
            btnSell.Name = "btnSell";
            btnSell.Size = new Size(75, 23);
            btnSell.TabIndex = 4;
            btnSell.Text = "Sell Stock";
            btnSell.UseVisualStyleBackColor = true;
            btnSell.Click += btnSell_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSell);
            Controls.Add(btnRestock);
            Controls.Add(txtAmount);
            Controls.Add(label1);
            Controls.Add(lblStock);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStock;
        private Label label1;
        private TextBox txtAmount;
        private Button btnRestock;
        private Button btnSell;
    }
}
