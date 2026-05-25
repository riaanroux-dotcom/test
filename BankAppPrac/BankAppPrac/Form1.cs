namespace BankAppPrac
{
    public partial class Form1 : Form
    {
        Account myAccount = new Account();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if(!int.TryParse(txtAmount.Text, out int amount))
            {
                MessageBox.Show("Please enter a valid amount to deposit");
            } else
            {
                myAccount.Deposit(amount);
                lblBalance.Text = $"Current Balance: {myAccount.Balance}";
                
            }
        }
    }
}
