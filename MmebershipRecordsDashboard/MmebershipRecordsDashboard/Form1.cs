namespace MmebershipRecordsDashboard
{
    public partial class Form1 : Form
    {
        List<Member> clubMembers = new List<Member>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtInputName.Text.Trim();
            string type = txtInputType.Text.Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(type))
            {
                MessageBox.Show("Please enter the name and type in the 2 fields");
                return;
            }

            bool found = false;

            foreach (Member member in clubMembers)
            {
                if (member.FullName.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"{member.FullName} was Found as a duplicate");
                    found = true;
                    break;
                }
            }

            Member newMember = new Member(name, type);
            clubMembers.Add(newMember);

            if (found != true)
            {
                lstDisplay.Items.Clear();
                UpdateListBoxDisplay();
            }

        }

        private void UpdateListBoxDisplay()
        {
            lstDisplay.Items.Clear();

            foreach (Member m in clubMembers)
            {
                lstDisplay.Items.Add($"Member : {m.FullName}, Membership Type : {m.MemberShipType}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (lstDisplay.SelectedIndex == -1)
            {
                MessageBox.Show("Nothing was highlighted, please click on an item then remove it");
                return;
            }

            int targetIndex = lstDisplay.SelectedIndex;

            clubMembers.RemoveAt(targetIndex);

            UpdateListBoxDisplay();
            MessageBox.Show("Member was removed!!");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string SearchQuery = txtInputName.Text.Trim();

            if (string.IsNullOrEmpty(SearchQuery))
            {
                MessageBox.Show("Please enter a name in the textbox to search");
                return;
            }

            bool found = false;
            foreach (Member m in clubMembers)
            {
                if (m.FullName.Equals(SearchQuery, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"Member Found : {m.FullName} || MembershipType : {m.MemberShipType}");
                    found = true;
                    break;

                }
            }

            if (!found) {
                MessageBox.Show("No mathcing member record found");
            
            }
        }
    }
}
