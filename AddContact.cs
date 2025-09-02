namespace Testing
{
    public partial class AddContact : Form
    {
        private static string s_customer;
        public AddContact(string customer)
        {
            s_customer = customer;
            InitializeComponent();
        }

        private void AddContact_Load(object sender, EventArgs e)
        {
            Header.Text = Header.Text + s_customer;
            List<string> homebases = DatabaseConnection.HomeBaseList(s_customer);
            foreach (string homebase in homebases)
            {
                HomeBaseList.Items.Add(homebase);
            }
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
        }

        private void Add_Click(object sender, EventArgs e)
        {

        }
    }
}
