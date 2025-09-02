using MathNet.Numerics.Providers.SparseSolver;
using NPOI.HSSF.Record.Chart;
using NPOI.OpenXmlFormats.Dml;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Tls;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;
using Windows.ApplicationModel.Contacts;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace Testing
{
    internal static class DatabaseConnection
    {
        private static string connectionString = DatabaseConstants.connectionString;

        /// <summary>
		/// Creates all the required base tables when the software is first used.
		/// </summary>
        /// <returns>If the tables were successfully created.</returns>
        internal static bool InitializeTables()
        {
            List<string> tables = new List<string>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT name FROM sys.tables";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tables.Add(reader.GetString(0));
                            }
                        }
                    }

                    if (!tables.Contains("Customers")) // Sees what tables are missing and creates them.
                    {
                        sql = DatabaseConstants.createCustomers;
                        NoReturnQuery(sql, connection);
                    }
                    if (!tables.Contains("Contacts"))
                    {
                        sql = DatabaseConstants.createContacts;
                        NoReturnQuery(sql, connection);
                    }
                    if (!tables.Contains("Homebases"))
                    {
                        sql = DatabaseConstants.createHomebases;
                        NoReturnQuery(sql, connection);
                    }
                    if (!tables.Contains("Presets"))
                    {
                        sql = DatabaseConstants.createPresets;
                        NoReturnQuery(sql, connection);
                    }
                    if (!tables.Contains("HomebasePresets"))
                    {
                        sql = DatabaseConstants.createHP;
                        NoReturnQuery(sql, connection);
                    }
                    if (!tables.Contains("Users"))
                    {
                        sql = DatabaseConstants.createUsers;
                        NoReturnQuery(sql, connection);
                    }
                    if (!tables.Contains("PulledHomebases"))
                    {
                        sql = DatabaseConstants.createPH;
                        NoReturnQuery(sql, connection);
                    }
                    if (!tables.Contains("PullRecords"))
                    {
                        sql = DatabaseConstants.createRecords;
                        NoReturnQuery(sql, connection);
                    }
                    if (!tables.Contains("EmployeesPulled"))
                    {
                        sql = DatabaseConstants.createUsers;
                        NoReturnQuery(sql, connection);
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
                return false;
            }

            return true;
        }

        /// <summary>
		/// Gets all of the customers stored in the database.
		/// </summary>
        /// <returns>A list of customers.</returns>
        internal static List<string> CustomerList()
        {

            List<string> customers = new List<string>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    String sql = "SELECT name FROM Customers";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customers.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return customers;
        }

        /// <summary>
		/// Gets the list of homebases for a company.
		/// </summary>
		/// <param name="customer">The customer having their list of homebases pulled.</param>
        /// <returns>A list of homebases.</returns>
        internal static List<string> HomeBaseList(string customer)
        {
            List<string> customers = new List<string>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    String sql = "SELECT Homebases.Name FROM Customers, Homebases WHERE Customers.Name = \'" + customer +
                        "\' AND Customers.ID = Homebases.Company";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customers.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return customers;
        }

        /// <summary>
		/// Deletes all the employee records in a list to replace them with new records.
		/// </summary>
        /// <param name="table">The employee table being edited.</param>
		/// <param name="employees">The employees having their.</param>
        /// <param name="replace">If the current active records should be set to inactive.</param>
        internal static void CleanupEmployees(string table, List<string> employees, bool replace)
        {
            if (employees.Count > 0)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        StringBuilder sql = new StringBuilder("DELETE FROM " + table + " WHERE");

                        foreach (string employee in employees)
                        {
                            sql.Append(" (PrimaryID = \'" + employee + "\') OR");
                        }
                        sql.Remove(sql.Length - 3, 3);

                        using (SqlCommand command = new SqlCommand(sql.ToString(), connection))
                        {
                            command.ExecuteReader();
                        }
                    }
                }
                catch (SqlException e)
                {
                    Console.WriteLine(e.ToString());
                }
            }

            if (replace)
            {
                SetInactive(table);
            }
        }

        /// <summary>
		/// Sets all of the employee records for a company to inactive.
		/// </summary>
        /// <param name="table">The employee table being edited.</param>
        internal static void SetInactive(string table)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "UPDATE " + table + " SET Active = 0, InactiveDate = CAST( GETDATE() AS Date )";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.ExecuteReader();
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        /// <summary>
        /// Gets all of the inactive employee records for a table.
        /// </summary>
        /// <param name="table">The employee table being looked at.</param>
        internal static List<string> GetInactiveEmployees(string table)
        {
            List<string> inactiveEmployees = new List<string>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT PrimaryID FROM " + table + " WHERE Active = 0";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                inactiveEmployees.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return inactiveEmployees;
        }

        internal static int GetID(string sql)
        {
            int id = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            reader.Read();
                            id = reader.GetInt32(0);
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return id;
        }

        internal static string GetName(string sql)
        {
            string name = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            reader.Read();
                            name = reader.GetString(0);
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return name;
        }

        /// <summary>
		/// Gets the number of employees for a customer at a specific homebase.
		/// </summary>
		/// <param name="customer">The customer having their list pulled.</param>
        /// <param name="homebases">A list of the homebases selected.</param>
        /// <param name="DOTStatus">The DOT Status of employees in the search</param>
        /// <return>Returns the number of employees at a homebase for a specific company</return>
        internal static int EmployeeCount(string customer, CheckedListBox.CheckedItemCollection homebases, int DOTStatus)
        {
            string customerTable = customer + "_Employees";

            String sql = "SELECT COUNT(*) FROM " + customerTable + ", Homebases WHERE (";
            foreach (string homebase in homebases)
            {
                sql += "Homebases.Name = \'" + homebase + "\' OR ";
            }
            sql = sql.Remove(sql.Length - 4);
            sql += ") AND Homebases.ID = " + customerTable + ".Homebase AND " + customerTable + ".Active = 1";
            if (DOTStatus == 0)
            {
                sql += " AND DOT = 1";
            }
            else if (DOTStatus == 2)
            {
                sql += " AND (DOT != 1 OR DOT IS NULL)";
            }
            int count = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                count = reader.GetInt32(0);
                            }
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return count;
        }

        /// <summary>
		/// Pulls the information for a given customer.
		/// </summary>
		/// <param name="name">The customer having their information pulled.</param>
        /// <return>Returns the information for the customer.</return>
        internal static List<string> GetCustomerInformation(string name)
        {
            List<string> info = new List<string>();
            string sql = "SELECT * FROM Customers WHERE Name = \'" + name + "\'";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            reader.Read();
                            info.Add(reader["ID"].ToString());
                            info.Add(reader["Name"].ToString());
                            info.Add(reader["Address"].ToString());
                            info.Add(reader["City"].ToString());
                            info.Add(reader["State"].ToString());
                            info.Add(reader["Country"].ToString());
                            info.Add(reader["Zip"].ToString());
                            info.Add(reader["Code"].ToString());
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return info;
        }

        /// <summary>
		/// Pulls the contacts for a given customer.
		/// </summary>
		/// <param name="id">The id number of the customer having their contacts pulled.</param>
        /// <return>Returns the contacts for the customer.</return>
        internal static List<List<string>> GetContacts(string id)
        {
            List<List<string>> contacts = new List<List<string>>();
            string sql = "SELECT * FROM Contacts WHERE Company = " + id;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                List<string> contact = new List<string>();
                                contact.Add(reader["FName"].ToString());
                                contact.Add(reader["LName"].ToString());
                                contact.Add(reader["Phone"].ToString());
                                contact.Add(reader["Email"].ToString());
                                contacts.Add(contact);
                            }
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return contacts;
        }

        /// <summary>
		/// Pulls employees for a random.
		/// </summary>
		/// <param name="customer">The customer having their list pulled.</param>
        /// <param name="homebases">A list of the homebases selected.</param>
        /// <param name="DOTStatus">The determination for which employees should be pulled.</param>
        /// <return>Returns the employees pulled for the random</return>
        internal static List<List<string>> PullRandoms(string customer, CheckedListBox.CheckedItemCollection homebases, int DOTStatus)
        {

            List<List<string>> employees = new List<List<string>>();

            string customerTable = customer + "_Employees";

            String sql = "SELECT " + customerTable + ".PrimaryID, " + customerTable + ".Fname, " + customerTable +
                ".Lname FROM " + customerTable + ", Homebases WHERE (";
            foreach (string homebase in homebases)
            {
                sql += "Homebases.Name = \'" + homebase + "\' OR ";
            }
            sql = sql.Remove(sql.Length - 4);
            sql += ") AND Homebases.ID = " + customerTable + ".Homebase AND " + customerTable + ".Active = 1 "; 
            if (DOTStatus == 0)
            {
                sql += "AND DOT = 1 ";
            }
            else if (DOTStatus == 2)
            {
                sql += "AND (DOT != 1 OR DOT IS NULL) ";
            }
            sql += "ORDER BY NEWID()";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                List<string> employee = new List<string>();
                                employee.Add(reader["PrimaryID"].ToString());
                                employee.Add(reader["FName"].ToString());
                                employee.Add(reader["LName"].ToString());
                                employees.Add(employee);
                            }
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return employees;
        }

        /// <summary>
        /// Pulls employees for a random.
        /// </summary>
        /// <param name="customer">The customer the presets are associated with.</param>
        /// <return>Returns the presets as well as some descriptions</return>
        internal static List<string[]> PresetsList(string customer)
        {

            List<string[]> presets = new List<string[]>(); ;

            String sql = "SELECT Presets.Name, Presets.Percentage, Presets.Total, Homebases.Name FROM Presets, HomebasePresets, Homebases, Customers WHERE " +
                "Customers.Name = \'" + customer + "\' AND Customers.ID = Homebases.Company AND Homebases.ID = HomebasePresets.Homebase AND HomebasePresets.Preset = Presets.ID";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string[] preset = new string[4];
                                preset[0] = reader.GetString(0);
                                preset[1] = reader.IsDBNull(1) ? string.Empty : reader.GetInt32(1).ToString();
                                preset[2] = reader.IsDBNull(2) ? string.Empty : reader.GetInt32(2).ToString();
                                preset[3] = reader.GetString(3);
                                presets.Add(preset);
                            }
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }
            return presets;
        }

        internal static bool InternalNoReturnQuery(string sql, out string error)
        {
            error = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    NoReturnQuery(sql, connection);
                }
            }
            catch (SqlException e)
            {
                error = e.ToString();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Performs SQL Queries that don't return anything.
        /// </summary>
        /// <param name="sql">The query being executed.</param>
        /// <param name="connection">The connection to the sql server.</param>
        private static void NoReturnQuery(string sql, SqlConnection connection)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                SqlDataReader reader = command.ExecuteReader();
                reader.Close();
            }
        }

        /// <summary>
		/// Returns the columns found in a table.
		/// </summary>
		/// <param name="table">The table being pulled from.</param>
        /// <param name="requiredList">The list of columns that are required.</param>
        /// <return>Returns the list of columns.</return>
        internal static List<string> TableColumns(string table, out List<string> requiredList)
        {
            List<string> columns = new List<string>();
            requiredList = new List<string>();
            string sql = "SELECT Name FROM sys.columns WHERE object_id = OBJECT_ID(\'" + table + "\')";
            string requiredSql = "SELECT Name FROM sys.columns WHERE object_id = OBJECT_ID(\'" + table + "\') and IS_NULLABLE = 0";
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                columns.Add(reader.GetString(0));
                            }
                            reader.Close();
                        }
                    }

                    using (SqlCommand command = new SqlCommand(requiredSql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                requiredList.Add(reader.GetString(0));
                            }
                            reader.Close();
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.ToString());
            }

            if (table.Contains("Employees"))
            {
                columns.Remove("Active");
                columns.Remove("InactiveDate");
            }

            return columns;
        }

        /// <summary>
        /// Converts a readable table value to the necessary value to be stored in the DB.
        /// </summary>
        /// <param name="table">The table being imported to.</param>
        /// <param name="column">The column the data is going into.</param>
        /// <param name="data">The readable data.</param>
        /// <return>The appropriate value to store in the DB.</return>
        internal static bool FixValue(string table, string column, string data, List<string> required, out string field, out string error)
        {
            error = "";
            field = "";
            if (required.Contains(column) && data == "") 
            {
                error = "Column \'" + column + "\' cannot be empty, please give a value to this column.";
                return false;
            }
            if (DatabaseConstants.foreignKeyQueries.ContainsKey(table + "," + column))
            {
                string sql = DatabaseConstants.foreignKeyQueries.GetValueOrDefault(table + "," + column) + "\'" + data + "\'";
                if (ConvertForeignKey(sql, out field)) { return true; }
                if (column.Equals("Company"))
                {
                    error = "Customer \'" + data + "\' does not exist yet. Create this customer before adding this row.";
                }
                return false;
            }
            if (table.Equals("Users"))
            {
                if (column.Equals("Password"))
                {
                    var output = Encoding.UTF8.GetBytes(data);
                    field = "\'" + Convert.ToBase64String(output) + "\'";
                    return true;
                }
                else if (column.Equals("Admin"))
                {
                    return ConvertToBit(column, data, out field, out error);
                }
            }
            if (column.Equals("DOT"))
            {
                return ConvertToBit(column, data, out field, out error);
            }
            field = "\'" + data + "\'";
            return true;
        }

        internal static bool ConvertToBit(string column, string data, out string bit, out string error)
        {
            error = "";
            if (data.Equals("Yes") || data.Equals("True") || data.Equals("1"))
            {
                bit = "1";
                return true;
            }
            if (data.Equals("No") || data.Equals("False") || data.Equals("0") || data.Equals(""))
            {
                bit = "0";
                return true;
            }
            bit = "";
            error = "Invalid input on column " + column;
            return false;
        }

        internal static List<List<string>> GetPreviousPulls(int customer)
        {
            string sql = "SELECT ID, PullTimestamp FROM PullRecords WHERE Company = " + customer;
            List<List<string>> pullInfo = new List<List<string>>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string pullID = reader.GetInt32(0).ToString();
                                List<string> pull = new List<string>
                                {
                                    pullID,
                                    reader.GetDateTime(1).ToString()
                                };
                                string sql2 = "SELECT Homebase FROM PulledHomebases WHERE PullID = " + pullID;
                                using (SqlConnection connection2 = new SqlConnection(connectionString))
                                {
                                    connection2.Open();
                                    using (SqlCommand command2 = new SqlCommand(sql2, connection2))
                                    {
                                        using (SqlDataReader reader2 = command2.ExecuteReader())
                                        {
                                            reader2.Read();
                                            int homebaseID = reader2.GetInt32(0);
                                            string homebaseList = GetName("SELECT Name From Homebases WHERE ID = " + homebaseID);
                                            while (reader2.Read())
                                            {
                                                homebaseID = reader2.GetInt32(0);
                                                homebaseList += ", " + GetName("SELECT Name From Homebases WHERE ID = " + homebaseID);
                                            }
                                            pull.Add(homebaseList);
                                            reader2.Close();
                                        }
                                    }
                                    pullInfo.Add(pull);
                                }
                            }
                            reader.Close();
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                return null;
            }
            return pullInfo;

        }

        internal static bool ConvertForeignKey(string sql, out string id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            reader.Read();
                            id = reader.GetInt32(0).ToString(); ;
                            reader.Close();
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                id = "";
                return false;
            }

            if (id == "")
            {
                return false;
            }

            return true;
        }

        internal static List<string[]> GetPrimaryKeys(string table, List<string> primaryColumns)
        {
            StringBuilder sql = new StringBuilder("SELECT ");

            foreach (string column in primaryColumns)
            {
                sql.Append(column + " ");
            }
            List<string[]> primaryKeys = new List<string[]>();
            sql.Append("FROM " + table);
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql.ToString(), connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string[] entry = new string[primaryColumns.Count];
                            for (int i = 0; i < entry.Length; i++)
                            {
                                try { entry[i] = reader.GetString(i); } catch { entry[i] = reader.GetInt32(i).ToString(); }
                            }
                            primaryKeys.Add(entry);
                        }
                        reader.Close();
                    }
                }
            }
            return primaryKeys;
        }

        internal static string GetPassword(string email, out bool admin)
        {
            string sql = "SELECT Password, Admin FROM Users WHERE Email = \'" + email + "\' AND Active = 1";
            string password = "";
            admin = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            reader.Read();
                            if (reader != null)
                            {
                                password = reader["Password"].ToString();
                                admin = Convert.ToBoolean(reader["Admin"]);
                                reader.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                return "";
            }
            return password;
        }

        internal static Dictionary<string, bool[]> GetUserList()
        {
            string sql = "SELECT Email, Admin, Active FROM Users";
            Dictionary<string, bool[]> users = new Dictionary<string, bool[]>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string email = reader.GetString(0);
                                bool admin = reader.GetBoolean(1);
                                bool active = reader.GetBoolean(2);
                                users[email] = new bool[2] { admin, active };
                            }
                            reader.Close();
                        }
                    }
                }
            }
            catch (SqlException e)
            {
                return null;
            }
            return users;
        }
    }
    
}
