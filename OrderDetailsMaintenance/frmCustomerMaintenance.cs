namespace OrderDetailsMaintenance
{
    public partial class frmCustomerMaintenance : Form
    {
        private Customer? selectedCustomer;

        // Saurav Poudel
        public frmCustomerMaintenance()
        {
            InitializeComponent();
        }

        // Saurav Poudel
        private void btnFind_Click(object sender, EventArgs e)
        {
            string customerId = txtCustomerId.Text.Trim();

            if (customerId == "")
            {
                MessageBox.Show("Please enter a customer ID.", "Entry Error");
                txtCustomerId.Focus();
                return;
            }

            using NorthwindContext context = new NorthwindContext();

            selectedCustomer = context.Customers
                .FirstOrDefault(c => c.CustomerId == customerId);

            if (selectedCustomer == null)
            {
                MessageBox.Show("No customer was found with that ID.", "Customer Not Found");
                ClearCustomerTextBoxes();
                txtCustomerId.Focus();
            }
            else
            {
                DisplayCustomer();
            }
        }

        // Saurav Poudel
        private void DisplayCustomer()
        {
            txtContact.Text = selectedCustomer?.ContactName;
            txtAddress.Text = selectedCustomer?.Address;
            txtCity.Text = selectedCustomer?.City;
            txtCountry.Text = selectedCustomer?.Country;
        }

        // Saurav Poudel
        private void ClearCustomerTextBoxes()
        {
            txtContact.Text = "";
            txtAddress.Text = "";
            txtCity.Text = "";
            txtCountry.Text = "";
        }

        // Saurav Poudel
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Please find a customer before saving.", "Save Error");
                return;
            }

            using NorthwindContext context = new NorthwindContext();

            selectedCustomer.ContactName = txtContact.Text.Trim();
            selectedCustomer.Address = txtAddress.Text.Trim();
            selectedCustomer.City = txtCity.Text.Trim();
            selectedCustomer.Country = txtCountry.Text.Trim();

            context.Customers.Update(selectedCustomer);
            context.SaveChanges();

            MessageBox.Show("Customer information was updated successfully.", "Saved");
        }

        // Saurav Poudel
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}