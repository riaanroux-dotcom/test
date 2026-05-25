namespace LoginApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a Username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            } else if (txtUsername.Text == "admin" && txtPassword.Text == "Admin123")
            {
                MessageBox.Show($"Login successful, welcome {txtUsername.Text}");
            } else
            {
                MessageBox.Show("Invalid username or password");
            }
        }
    }
}
