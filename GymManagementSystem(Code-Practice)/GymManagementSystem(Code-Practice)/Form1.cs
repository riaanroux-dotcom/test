namespace GymManagementSystem_Code_Practice_
{
    public partial class Form1 : Form
    {
        List<string> memberList = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            string memberName = txtNewMember.Text.Trim();

            if (string.IsNullOrEmpty(memberName))
            {
                MessageBox.Show("Error : Please enter a member name into the text box");
            }

            memberList.Add(memberName);

            lstDisplayMembers.Items.Clear();

            foreach (string member in memberList)
            {
                lstDisplayMembers.Items.Add(member);
            }

            txtNewMember.Clear();
            txtNewMember.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            //If they didnt select anything in the list
            if (lstDisplayMembers.SelectedIndex == -1)
            {
                MessageBox.Show("Please click on a user in the table and delete them");
                return;
            }

            string selectedName = lstDisplayMembers.SelectedItem.ToString();

            memberList.Remove(selectedName);

            lstDisplayMembers.Items.Clear();

            foreach (string member in memberList)
            {
                lstDisplayMembers.Items.Add(member);
            }

            MessageBox.Show($"{selectedName} has been successfully removed");
        }

        private void btnSearchQuery_Click(object sender, EventArgs e)
        {
            string searchQuery = txtSearchName.Text.Trim();

            if (string.IsNullOrEmpty(searchQuery))
            {
                MessageBox.Show("Please enter a search value in the textbox");
                return;
            }

            if (memberList.Contains(searchQuery))
            {
                MessageBox.Show($"Nice, {searchQuery} does exist in the list");
                return;
            }
            else
            {
                MessageBox.Show("No search element was found, please try again");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
    }
}
