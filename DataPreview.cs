using NPOI.SS.Formula.Functions;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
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
    public partial class DataPreview : Form
    {
        private List<int> s_order = new List<int>();
        private List<string> s_columns = new List<string>();
        private string s_table;
        private string[,] s_data;
        private List<string> s_required;
        private List<string> s_sql = new List<string>();
        private List<string> s_errors = new List<string>();
        private List<int> s_skip = new List<int>();
        private bool s_replace = false;
        private List<string> s_remaining = new List<string>();
        public DataPreview(List<int> order, List<string> columns, string table, string[,] data, List<string> required)
        {
            s_order = order;
            s_columns = columns;
            s_table = table;
            s_data = data;
            s_required = required;
            InitializeComponent();
        }

        private void DataPreview_Load(object sender, EventArgs e)
        {
            if (s_table.Contains("Employees"))
            {
                s_replace = RandomList.FullReplacementPopup();
            }

            WindowState = FormWindowState.Maximized;

            DataTable.MaximumSize = new Size(Screen.FromControl(this).Bounds.Width - 50, Screen.FromControl(this).Bounds.Height - 75);
            Font defaultFont = new Font("Segoe UI", 10);
            SQLColumnList(defaultFont, out StringBuilder sqlColumns);
            SQLValueLists(defaultFont, sqlColumns);
            
            LowerButtons();
        }

        private void ImportButton_Click(object sender, EventArgs e)
        {
            int skipIndex = 0;
            int failed = 0;

            if (s_remaining.Count > 0 || s_replace)
            {
                DatabaseConnection.CleanupEmployees(s_table, s_remaining, s_replace);
            }

            foreach (string sql in s_sql)
            {
                if (!s_skip.Contains(skipIndex))
                {
                    if (!DatabaseConnection.InternalNoReturnQuery(sql, out string error))
                    {
                        s_errors.Add("Error adding row " + (skipIndex + 1).ToString() + ": " + error);
                        failed++;
                    }
                    else
                    {
                        if (s_table.Equals("Customers"))
                        {
                            if (!DatabaseConnection.InternalNoReturnQuery("Create Table " + s_data[skipIndex,s_order.ElementAt(0)] + DatabaseConstants.createEmployees, out error))
                            {
                                s_errors.Add("Error adding new customer table for row " + (skipIndex + 1).ToString() + ": " + error);
                                failed++;
                            }
                        }
                    }
                }
                skipIndex++;
            }

            int successful = skipIndex - failed - s_skip.Count;
            string success = "";
            string errors = "";

            if (successful > 0)
            {
                success = successful.ToString() + " row(s) successfully imported!\n\n";
            }
            if (s_errors.Count > 0)
            {
                errors = ReturnErrors();
            }
            MessageBox.Show(success + errors);

            Close();
        }

        private void LowerButtons()
        {
            int move;
            if (((DataTable.RowCount - 1) * 30) > DataTable.MaximumSize.Height)
            {
                move = DataTable.MaximumSize.Height;
            }
            else
            {
                move = (DataTable.RowCount - 1) * 30;
            }
            ImportButton.Top += move;
            CancelButton.Top += move;
            VerifyLabel.Top += move;
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SQLColumnList(Font defaultFont, out StringBuilder sql)
        {
            sql = new StringBuilder("INSERT INTO " + s_table + " (");
            int orderCount = 0;

            foreach (string column in s_columns)
            {
                if (column.Equals("ID") || s_order.ElementAt(orderCount) == -1) { continue; }
                if (orderCount != 0)
                {
                    DataTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
                    DataTable.ColumnCount++;
                }
                Label label = new Label
                {
                    Name = "Column" + orderCount.ToString(),
                    Text = column,
                    Font = new Font(defaultFont, FontStyle.Bold),
                    AutoSize = true
                };
                DataTable.Controls.Add(label, DataTable.ColumnCount - 1, 0);
                sql.Append(column + ", ");
                orderCount++;
            }
            sql.Remove(sql.Length - 2, 2);
            if (s_table.Contains("Employees"))
            {
                sql.Append(", Active, InactiveDate");
            }
            sql.Append(") VALUES ");
        }

        private void SQLValueLists(Font defaultFont, StringBuilder sqlColumns)
        {
            List<string> inactiveEmployees = DatabaseConnection.GetInactiveEmployees(s_table);
            string tableSearch = s_table;
            if (s_table.Contains("Employees"))
            {
                tableSearch = "Employees";
            }
            List<string> primaryColumns = DatabaseConstants.primaryColumns.GetValueOrDefault(tableSearch);
            List<string[]> primaryKeys = DatabaseConnection.GetPrimaryKeys(s_table, primaryColumns);

            for (int row = 0; row < s_data.GetLength(0); row++)
            {
                StringBuilder sql = new StringBuilder("(");
                int displayColumn = -1;
                DataTable.RowCount++;
                DataTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
                string[] keyCheck = new string[primaryColumns.Count];
                foreach (int column in s_order)
                {
                    if (column == -1) { continue; }
                    displayColumn++;
                    DataTable.Controls.Add(new Label { Text = s_data[row, column], Font = defaultFont, AutoSize = true}, displayColumn, row + 1);
                    Label sqlColumn = (Label)Controls.Find("Column" + displayColumn.ToString(), true).FirstOrDefault();
                    if (s_skip.Contains(row)) { break; }
                    if (sqlColumn != null)
                    {
                        if (DatabaseConnection.FixValue(tableSearch, sqlColumn.Text, s_data[row, column], s_required, out string field, out string error))
                        {
                            if (primaryColumns.Contains(sqlColumn.Text))
                            {
                                int index = primaryColumns.IndexOf(sqlColumn.Text);
                                keyCheck[index] = field.Trim('\'');
                            }
                            sql.Append(field + ", ");
                        }
                        else
                        {
                            s_errors.Add("Error adding row " + (row + 1).ToString() + ": " + error);
                            s_skip.Add(row);
                        }
                    }
                }
                if (s_skip.Contains(row)) { s_sql.Add(""); continue; }
                sql.Remove(sql.Length - 2, 2);
                if (s_table.Contains("Employees"))
                {
                    sql.Append(", 1, NULL");
                }
                sql.Append(")");
                s_sql.Add(sqlColumns.ToString() + sql.ToString());

                foreach (string[] key in primaryKeys)
                {
                    if (Enumerable.SequenceEqual(keyCheck, key))
                    {
                        if (!s_replace && !inactiveEmployees.Contains(key[0]))
                        {
                            s_errors.Add("Error adding row " + (row + 1).ToString() + ": " + "Primary key values match a currently existing row.");
                            s_skip.Add(row);
                        }
                        else
                        {
                            s_remaining.Add(key[0]);
                        }
                    }
                }
            }
        }

        private string ReturnErrors()
        {
            StringBuilder messageBoxString = new StringBuilder("At least one row could not import: \n\n");
            foreach (string error in  s_errors)
            {
                messageBoxString.AppendLine(error);
            }
            return messageBoxString.ToString();
        }
    }
}
