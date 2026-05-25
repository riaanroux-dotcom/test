namespace Library2._0
{
    public partial class Form1 : Form
    {
        Book myBook = new Book("Harry Potter"); //Instance of the book class
      
        public Form1()
        {
            InitializeComponent();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(!int.TryParse(txtPages.Text, out int pagesToRead))
            {
                MessageBox.Show("Invalid input format, please enter a number");
                return;
            } else
            {
                if(pagesToRead < 0)
                {
                    MessageBox.Show("Please enter a number greater than 0");
                    return;
                } else
                {
                    myBook.Read(pagesToRead); //20
                    //lblPagesRead.Text = $"Pages read: {myBook.PagesRead}";
                    MessageBox.Show($"Pages to Read: {myBook.PagesRead}");
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblBookTitle.Text = myBook.Title; //Harry potter will be displayed on the label when the form loads

        }
    }
}
