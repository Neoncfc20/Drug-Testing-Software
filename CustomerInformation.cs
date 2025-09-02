using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using Testing;

namespace Testing
{
    public partial class CustomerInformation : Form
    {
        internal static int CustomerID;
        private string s_customer;

        public CustomerInformation(string customer)
        {
            s_customer = customer;
            string customerQuery = "SELECT ID FROM Customers WHERE Name = \'" + s_customer + "\'";
            CustomerID = DatabaseConnection.GetID(customerQuery);
            InitializeComponent();
        }

        private void CustomerInformation_Load(object sender, EventArgs e)
        {
            CustomerName.Text = s_customer;
            UIManagement.BackButtonSetup(BackButton);
            List<string> info = DatabaseConnection.GetCustomerInformation(s_customer);
            Address.Text = info[2] + " " + info[3] + ", " + info[4] + " " + info[6];
            List<List<string>> contacts = DatabaseConnection.GetContacts(info[0]);
            foreach (List<string> contact in contacts)
            {
                Label Contact1 = new Label();
                Contact1.Text = contact[0] + " " + contact[1] + "\n" + contact[2] + "\n" + contact[3];
                Contact1.Location = new Point(111, 270);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CustomerSelect form = new CustomerSelect();
            UIManagement.Transition(this, form);
        }

        private void pullRandom_Click(object sender, EventArgs e)
        {
            PullRandom form = new PullRandom(s_customer);
            UIManagement.Transition(this, form);
        }

        private void pullPreset_Click(object sender, EventArgs e)
        {
            PullPreset form = new PullPreset(s_customer);
            UIManagement.Transition(this, form);
        }

        private void randomListManual_Click(object sender, EventArgs e)
        {

        }

        private void SetRandomListExcel(object sender, EventArgs e)
        {
            string table = s_customer + "_Employees";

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
                CustomerSelect.ResizeBidimArrayWithElements<string>(ref data, data.GetLength(0), data.GetLength(1) + 1);

                for (int row = 0; row < data.GetLength(0); row++)
                {
                    data[row, data.GetLength(1) - 1] = s_customer;
                }
            }

            UIManagement.PopUp(new ImportData(columns, headers, required, table, data)); // Creates the popup
        }

        private void AddContact_Click(object sender, EventArgs e)
        {
            UIManagement.PopUp(new AddContact(s_customer));
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Pulls form = new Pulls(s_customer);
            UIManagement.Transition(this, form);
        }
    }
}
