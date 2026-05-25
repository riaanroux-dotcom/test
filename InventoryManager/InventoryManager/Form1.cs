namespace InventoryManager
{
    public partial class Form1 : Form
    {
        int totalStock = 50;
        Product stock = new Product("Biltong", 50);
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAmount.Text, out int amountToAdd))
            {
                MessageBox.Show("Please enter a valid number to add to the stock");
            }
            else if (amountToAdd < 0)
            {
                MessageBox.Show("Please enter an amount higher than 0");
                return;
            }
            else
            {
                totalStock += amountToAdd;
                lblStock.Text = $"Total Stock: {totalStock}";
                lblStock.ForeColor = Color.DarkKhaki;
                return;
            }
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAmount.Text, out int amountToSell))
            {
                MessageBox.Show("Please enter a number to deduct the stock amount");
                return;
            }
            else if (amountToSell < 0)
            {
                MessageBox.Show("Please enter an amount higher than 0");
                return;
            }
            else if (amountToSell > totalStock)
            {
                MessageBox.Show("Not enough stock to sell that amount");
                return;
            }
            else
            {
                totalStock -= amountToSell;
                lblStock.Text = $"Total Stock Left: {totalStock}";
                lblStock.ForeColor = Color.DarkRed;
                return;
            }
        }
    }
}
