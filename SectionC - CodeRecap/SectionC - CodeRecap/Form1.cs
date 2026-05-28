namespace SectionC___CodeRecap
{
    public partial class Form1 : Form
    {
        List<Ticket> activeTickets = new List<Ticket>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddTicket_Click(object sender, EventArgs e)
        {
            string name = txtClientName.Text.Trim();
            string issue = txtIssueDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(issue))
            {
                MessageBox.Show("Please enter values in both of the textbox fields");
                return;
            }

            foreach (Ticket t in activeTickets)
            {
                if (t.ClientName.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("The client already exists");
                    return;
                }
            }

            Ticket ticket = new Ticket(name, issue);
            activeTickets.Add(ticket);

            UpdateUI();

            txtClientName.Clear();
            txtIssueDescription.Clear();
            txtClientName.Focus();
        }

        private void UpdateUI()
        {
            lstDisplay.Items.Clear();

            foreach (Ticket t in activeTickets)
            {
                lstDisplay.Items.Add($"Client Name : {t.ClientName}  || Issue : {t.IssueDiscription}");
            }
        }
    }
}
