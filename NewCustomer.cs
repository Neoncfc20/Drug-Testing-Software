using System.Data.SqlTypes;

namespace Testing
{
    public partial class NewCustomer : Form
    {
        private static string initialName = "";
        public NewCustomer(string name)
        {
            initialName = name;
            InitializeComponent();
            if (initialName != "")
            {
                List<string> info = DatabaseConnection.GetCustomerInformation(name);
                CustomerName.Text = info[1];
                Address.Text = info[2];
                City.Text = info[3];
                State.Text = info[4];
                Zip.Text = info[6];
                Code.Text = info[7];
                CustomerName.ReadOnly = true;
            }
        }
        private void NewCustomer_Load(object sender, EventArgs e)
        {

        }
        private void Add_Click(object sender, EventArgs e)
        {
            if (CustomerName.Text == "")
            {
                Error.Visible = true; return;
            }
            Error.Visible = false;
            string sql;
            if (DatabaseConnection.CustomerList().Contains(CustomerName.Text))
            {
                sql = "UPDATE Customers SET Address = \'" + Address.Text + "\', City = \'" +
                    City.Text + "\', State = \'" + State.Text + "\', Code = " + Code.Text +
                    ", Zip = " + Zip.Text + "WHERE Name = \'" + CustomerName.Text + "\'";
            }
            else
            {
                sql = "INSERT INTO Customers (Name, Address, City, State, Code, Zip)" +
                    " Values (\'" + CustomerName.Text + "\', \'" + Address.Text + "\', " + City.Text + "\', " +
                    State.Text + "\', " + Code.Text + ", " + Zip.Text + ")";
            }
            DatabaseConnection.InternalNoReturnQuery(sql, out string error);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
