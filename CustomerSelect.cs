namespace Testing
{
    public partial class CustomerSelect : Form
    {
        public CustomerSelect()
        {
            InitializeComponent();
        }

        // Loads in the list of all the table names and all the customers when the page loads in
        private void Form1_Load(object sender, EventArgs e)
        {
            List<string> customers = DatabaseConnection.CustomerList();
            foreach (string customer in customers)
            {
                CustomerList.Items.Add(customer);
            }
            foreach (string table in DatabaseConstants.importTables)
            {
                TableList.Items.Add(table);
            }

            if (Program.admin)
            {
                Users.Visible = true;
                Users.Enabled = true;
            }
        }

        // Goes to the page to create a new customer
        private void NewCustomer_Click(object sender, EventArgs e)
        {
            NewCustomer form = new NewCustomer("");
            UIManagement.PopUp(form);
        }

        // Sets up to import data based on the selected table
        private void ImportButton_Click(object sender, EventArgs e)
        {
            if (TableList.SelectedIndex == -1)
            {
                ImportDataError.Visible = true;
                SelectCustomerError.Visible = false;
                return;
            }
            ImportDataError.Visible = false;
            string table = TableList.SelectedItem.ToString();

            if (DatabaseConstants.customerDependentTables.Contains(table))
            {
                if (CustomerList.SelectedIndex == -1)
                {
                    SelectCustomerError.Visible = true;
                    return;
                }
                if (table.Equals("Employees"))
                {
                    table = CustomerList.SelectedItem.ToString() + "_" + table;
                }

            }
            SelectCustomerError.Visible = false;

            List<string> columns = DatabaseConnection.TableColumns(table, out List<string> required);
            string[,] data = RandomList.GetAndParseExcel(out string error, out List<string> headers);
            if (data == null)
            {
                return;
            }

            if (error != "")
            {
                MessageBox.Show(error);
                return;
            }

            if (DatabaseConstants.customerDependentTables.Contains(table))
            {
                headers.Add("Company");
                ResizeBidimArrayWithElements<string>(ref data, data.GetLength(0), data.GetLength(1) + 1);

                for (int row = 0; row < data.GetLength(0); row++)
                {
                    data[row, data.GetLength(1) - 1] = CustomerList.SelectedItem.ToString();
                }
            }


            UIManagement.PopUp(new ImportData(columns, headers, required, table, data)); // Creates the popup

        }

        // Goes to a customer's page
        private void button1_Click(object sender, EventArgs e)
        {
            if (CustomerList.SelectedIndex == -1)
            {
                SelectCustomerError.Visible = true;
                return;
            }
            SelectCustomerError.Visible = false;
            CustomerInformation form = new CustomerInformation(CustomerList.SelectedItem.ToString());
            UIManagement.Transition(this, form);
            //UIManagement.window.NewTab(form);
        }

        private void Users_Click(object sender, EventArgs e)
        {
            UIManagement.PopUp(new Users());
        }

        internal static void ResizeBidimArrayWithElements<T>(ref T[,] original, int rows, int cols)
        {

            T[,] newArray = new T[rows, cols];
            int minX = Math.Min(original.GetLength(0), newArray.GetLength(0));
            int minY = Math.Min(original.GetLength(1), newArray.GetLength(1));

            for (int i = 0; i < minX; ++i)
                Array.Copy(original, i * original.GetLength(1), newArray, i * newArray.GetLength(1), minY);

            original = newArray;

        }
    }
}