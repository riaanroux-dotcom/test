namespace CodePractice
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            string userName = txtMemberName.Text.Trim();

            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("Error : Please enter a value in the field");
                return;
            } else
            {
                lblResult.ForeColor = System.Drawing.Color.Green;
                lblResult.Text = $"Welcome to the Fitness Club, {userName}";
            }
        }
    }
}
