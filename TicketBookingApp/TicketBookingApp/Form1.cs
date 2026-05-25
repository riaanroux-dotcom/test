namespace TicketBookingApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculateAge_Click(object sender, EventArgs e)
        {
            if(!int.TryParse(txtAge.Text, out int age))
            {
                MessageBox.Show("Error : Please enter a valid age.");
                return;
            }
            else if(age < 1 || age > 120)
            {
                    MessageBox.Show("Error : Please enter a valid age between 1 and 120.");
                    return;

            }  else if (age < 13)
            {
                MessageBox.Show("You are a child, ticket price is $5");
                return;
            } else if (age >= 13 )
            {
                MessageBox.Show("Your ticket price is $10");
                return;
            }
        }
    }
}
