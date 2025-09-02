using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.Formula.Functions;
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
    public partial class ImportData : Form
    {
        private List<string> s_columns = new List<string>();
        private List<string> s_headers = new List<string>();
        private List<string> s_required = new List<string>();
        private string s_table;
        private string[,] s_data;
        public ImportData(List<string> columns, List<string> headers, List<string> required, string table, string[,] data)
        {
            s_columns = columns;
            s_headers = headers;
            s_required = required;
            s_table = table;
            s_data = data;
            InitializeComponent();
        }

        private void ImportData_Load(object sender, EventArgs e)
        {
            foreach (string column in s_columns)
            {
                if (column.Equals("ID")) { continue; }
                MapTable.RowCount++;
                MapTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
                MapTable.Controls.Add(new Label() { Text = column }, 0, MapTable.RowCount - 1);
                ComboBox inputBox = new ComboBox() { Name = column + "Input" };
                foreach (string header in s_headers)
                {
                    inputBox.Items.Add(header);
                }

                if (s_headers.Contains(column))
                {
                    inputBox.SelectedItem = column;
                }

                inputBox.Width = (int)MapTable.ColumnStyles[1].Width;
                MapTable.Controls.Add(inputBox, 1, MapTable.RowCount - 1);
            }

            ImportButton.Top += (MapTable.RowCount - 1) * 30;
            CancelButton.Top += (MapTable.RowCount - 1) * 30;
            this.Size = new Size(800, ImportButton.Top + 150);
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ImportButton_Click(object sender, EventArgs e)
        {
            foreach (string require in s_required)
            {
                ComboBox box = (ComboBox)Controls.Find(require + "Input", true).FirstOrDefault();
                if (box != null)
                {
                    if (box.SelectedIndex == -1)
                    {
                        MessageBox.Show("Select a header for the column: " + require);
                        return;
                    }
                }
            }
            List<int> order = new List<int>();
            foreach (string column in s_columns)
            {
                ComboBox box = (ComboBox)Controls.Find(column + "Input", true).FirstOrDefault();
                if (box != null)
                {
                    order.Add(box.SelectedIndex);
                }
            }
            UIManagement.PopUp(new DataPreview(order, s_columns, s_table, s_data, s_required));
            Close();
         }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
