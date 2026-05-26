namespace CityToggle
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            string cityName = txtCityName.Text.Trim(); //String input

            //Check if the input is empty
            if (string.IsNullOrEmpty(cityName))
            {
                MessageBox.Show("Error : Please enter a city in the text box");
                return;
            } else
            {
                lblConfirmation.Text = $"Destination Set to : {cityName}";
            }
        }
    }
}
