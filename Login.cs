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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            LoginHelper();
        }

        private void LoginHelper()
        {
            string password = DatabaseConnection.GetPassword(User.Text, out bool admin);
            string hashed = Convert.ToBase64String(Encoding.UTF8.GetBytes(Pass.Text));
            if (hashed == password && password != "")
            {
                Program.approved = true;
                Program.admin = admin;
                Close();
            }
            else
            {
                Error.Visible = true;
            }
        }

        private void Pass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoginHelper();
            }
            else if (e.KeyCode == Keys.Up)
            {
                User.Select();
            }
        }

        private void User_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoginHelper();
            }
            else if (e.KeyCode == Keys.Down)
            {
                Pass.Select();
            }
        }
    }
}
