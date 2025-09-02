using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Testing
{
    public partial class ConnectionString : Form
    {
        private static RegistryKey s_key; 
        public ConnectionString(RegistryKey key)
        {
            InitializeComponent();
            s_key = key;
        }

        private void String_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                
                TextBox input = sender as TextBox;
                string connection = input.Text.Replace("\\\\", "\\");
                try
                {
                    using (SqlConnection connectionTest = new SqlConnection(connection))
                    {
                        connectionTest.Open();
                    }
                }
                catch { Error.Visible = true; return; }
               
                DatabaseConstants.connectionString = connection;
                s_key.SetValue("ConnectionString", connection);
                Close();
            }
        }
    }
}
