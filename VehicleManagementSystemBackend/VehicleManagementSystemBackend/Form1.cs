using System.Runtime.InteropServices;

namespace VehicleManagementSystemBackend
{
    public partial class Form1 : Form
    {
        private Dictionary<string, string> vehicleRegistry = new Dictionary<string, string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string regPlatekey = txtRegPlate.Text.Trim();

            string modelValue = txtModel.Text.Trim();

            if (string.IsNullOrEmpty(regPlatekey) || string.IsNullOrEmpty(modelValue))
            {
                MessageBox.Show("Error : The Reg Plate and Model cannot be empty");
                return;
            }

            if (regPlatekey.Length < 4)
            {
                MessageBox.Show("Error : Reg Plate cannot be less than 4 characters long");
                return;
            }

            if (vehicleRegistry.ContainsKey(regPlatekey))
            {
                MessageBox.Show("Error : A vehicle with this registration plate already exits");
                return;
            }

            vehicleRegistry.Add(regPlatekey, modelValue);

            //Refresh the listbox
            lstOutput.Items.Clear();

            foreach (KeyValuePair<string, string> kvp in vehicleRegistry)
            {
                lstOutput.Items.Add($"{kvp.Key}:{kvp.Value}");
            }

            txtModel.Clear();
            txtRegPlate.Clear();
        }

        private void btnVehicleFound_Click(object sender, EventArgs e)
        {
            string searchKey = txtRegPlate.Text.Trim();

            if (string.IsNullOrEmpty(searchKey))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show("Error : Please enter a plate to search");
                return;
            }

            if (vehicleRegistry.TryGetValue(searchKey, out string foundModel))
            {

                txtModel.Text = foundModel;
                lblMessage.ForeColor = Color.Green;
                lblMessage.Text = "Vehicle records successfully found";
            }
            else
            {
                txtModel.Clear();
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Warning : It is not found, haibo";
            }
        }
    }
}
