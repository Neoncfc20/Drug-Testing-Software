using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Testing
{
    public partial class Pulls : Form
    {
        string s_customer;
        public Pulls(string customer)
        {
            s_customer = customer;
            InitializeComponent();
            UIManagement.BackButtonSetup(BackButton);
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            CustomerInformation form = new CustomerInformation(s_customer);
            UIManagement.Transition(this, form);
        }

        private void Pulls_Load(object sender, EventArgs e)
        {
            List<List<string>> pulls = DatabaseConnection.GetPreviousPulls(CustomerInformation.CustomerID);
            foreach (List<string> pull in pulls)
            {
                Table.Rows.Add(pull[0], pull[1], pull[2]);
            }
        }
    }
}
