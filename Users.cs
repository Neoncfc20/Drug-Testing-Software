using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Testing
{
    public partial class Users : Form
    {
        private List<bool> changed;
        public Users()
        {
            InitializeComponent();
            SetupTable();
        }

        private void NewUser_Click(object sender, EventArgs e)
        {
            string password = Convert.ToBase64String(Encoding.UTF8.GetBytes(Pass.Text));
            string sql = "INSERT INTO USERS (Email, Password, Admin, Active) VALUES " +
                "(\'" + User.Text + "\', \'" + password + "\', \'" + Admin.Checked + "\', " + "\'True\')";
            DatabaseConnection.InternalNoReturnQuery(sql, out string error);
            Table.Rows.Add(User.Text, Admin.Checked, true);
            changed.Add(false);
        }

        private void SetupTable()
        {
            Dictionary<string, bool[]> users = DatabaseConnection.GetUserList();
            foreach (string user in users.Keys)
            {
                bool[] checks = users[user];
                Table.Rows.Add(user, checks[0], checks[1]);
            }
            ResetChanged();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (changed.Contains(true))
            {
                UpdateUsers();
            }
        }

        private void Table_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                changed[e.RowIndex] = true;
            }
        }

        private void Users_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (changed.Contains(true))
            {
                DialogResult dialogResult = MessageBox.Show("There are unsaved changes, would you like to save them?", "Exit", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    UpdateUsers();
                }
            }
        }

        private void UpdateUsers()
        {
            int count = 0;
            foreach (bool row in changed)
            {
                if (row)
                {
                    string email = Table.Rows[count].Cells[0].Value.ToString();
                    bool admin = Convert.ToBoolean(Table.Rows[count].Cells[1].Value);
                    bool active = Convert.ToBoolean(Table.Rows[count].Cells[2].Value);
                    string sql = "UPDATE Users SET Admin = \'" + admin + "\', Active = \'" + active +
                        "\' WHERE Email = \'" + email + "\'";
                    DatabaseConnection.InternalNoReturnQuery(sql, out string error);
                }
                count++;
            }
            ResetChanged();
        }

        private void ResetChanged()
        {
            changed = new List<bool>();
            for (int i = 0; i < Table.Rows.Count; i++)
            {
                changed.Add(false);
            }
        }
    }
}
