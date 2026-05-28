namespace GymFunctionality
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProcessAge_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInput.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a age in the text box");
                return;
            }
            if (string.IsNullOrEmpty(txtInput.Text))
            {
                MessageBox.Show("Age input cannot be blank");
                return;
            }

            if(age >= 18)
            {
                lblResult.Text = "Access granted: Adult tier";
            } else
            {
                lblResult.Text = "Access Denied: Underage";
            }
        }
    }
}
