

using System.Data.SqlTypes;
using iText.Layout;

namespace Testing
{
    public partial class PullRandom : Form
    {
        private static string s_customer;
        private static List<List<string>> s_employees;
        private static int DOTStatus = 1;
        private static int LockedDOTStatus = -1;
        private static CheckedListBox.CheckedItemCollection s_homebases;
        private static int s_randomNum;
        public PullRandom(string customer)
        {
            s_customer = customer;
            InitializeComponent();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            CustomerInformation form = new CustomerInformation(s_customer);
            UIManagement.Transition(this, form);
        }

        private void PullRandom_Load(object sender, EventArgs e)
        {
            UIManagement.BackButtonSetup(BackButton);
            Header.Text = Header.Text + " " + s_customer;
            List<string> homebases = DatabaseConnection.HomeBaseList(s_customer);
            foreach (string homebase in homebases)
            {
                HomeBaseList.Items.Add(homebase);
            }
        }
        private void randomListAuto_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(EmployeeNumber.Text, out double employeeNum))
            {
                MessageBox.Show("Please select a homebase.");
                return;
            }
            if (!int.TryParse(RandomNumber.Text, out int randomNum)) // Checking for a valid number of employees to pull
            {
                if (!double.TryParse(RandomPercent.Text, out double randomPer))
                { // Checking for a valid percent of employess to pull
                    MessageBox.Show("Please entered a valid number or valid percentage of employees to pull for the random.");
                    return;
                }
                if ((0 > randomPer) || (randomPer > 100))
                {
                    MessageBox.Show("The percentage entered is not in the range of (0 - 100).");
                    return;
                }
                randomNum = (int)Math.Ceiling(employeeNum * (randomPer / 100));
            }

            if (randomNum > employeeNum)
            {
                MessageBox.Show("The number of randoms being pulled is greater than the number of employees.");
                return;
            }
            s_employees = DatabaseConnection.PullRandoms(s_customer, HomeBaseList.CheckedItems, DOTStatus);

            PullTable.Text = "Primary ID            First Name           Last Name          "; // Resetting the pull table

            UpdateTable(s_employees, randomNum);
            s_randomNum = randomNum;
            s_homebases = HomeBaseList.CheckedItems;
            LockedDOTStatus = DOTStatus;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (RandomPercent.Text != "")
            {
                RandomNumber.Text = "";
            }
        }

        private void RandomNumber_TextChanged(object sender, EventArgs e)
        {
            if (RandomNumber.Text != "")
            {
                RandomPercent.Text = "";
            }
        }

        private void UpdateTable(List<List<string>> employees, int num) // Updates the table with the employees pulled for the random
        {
            int count = 0;
            foreach (List<string> employee in employees)
            {
                PullTable.AppendText(Environment.NewLine);
                foreach (string field in employee)
                {
                    PullTable.AppendText(field + new string(' ',20 - field.Length));
                }
                count++;
                if (count == num)
                {
                    return;
                }
            }
        }

        private void HomeBaseList_ItemCheck(object sender, EventArgs e)
        {
            BeginInvoke(new Action(() =>
            {
                EmployeeNumber.Text = DatabaseConnection.EmployeeCount(s_customer, HomeBaseList.CheckedItems, DOTStatus).ToString();
            }));
        }

        private void DOT_Changed(object sender, EventArgs e)
        {
            NonDOT.Checked = false;
            ExcludeDOT.Checked = false;
            DOT.Checked = true;
            DOTStatus = 0;
            EmployeeNumber.Text = DatabaseConnection.EmployeeCount(s_customer, HomeBaseList.CheckedItems, DOTStatus).ToString();
        }

        private void NonDOT_CheckedChanged(object sender, EventArgs e)
        {
            DOT.Checked = false;
            ExcludeDOT.Checked = false;
            NonDOT.Checked = true;
            DOTStatus = 1;
            EmployeeNumber.Text = DatabaseConnection.EmployeeCount(s_customer, HomeBaseList.CheckedItems, DOTStatus).ToString();
        }

        private void ExcludeDOT_CheckedChanged(object sender, EventArgs e)
        {
            NonDOT.Checked = false;
            DOT.Checked = false;
            ExcludeDOT.Checked = true;
            DOTStatus = 2;
            EmployeeNumber.Text = DatabaseConnection.EmployeeCount(s_customer, HomeBaseList.CheckedItems, DOTStatus).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (LockedDOTStatus == -1)
            {
                MessageBox.Show("You need to run a random pull before printing.");
                return;
            }
            DateTime timestamp = DateTime.Now;
            PDFHandling.RandomList(s_customer, s_employees, timestamp, s_randomNum);
            string error;
            string addRecord = "INSERT INTO PullRecords (Company, PullTimestamp) VALUES (" +
                CustomerInformation.CustomerID + ", \'" + timestamp + "\')";
            DatabaseConnection.InternalNoReturnQuery(addRecord, out error);
            int pullID = DatabaseConnection.GetID("SELECT ID FROM PullRecords WHERE PullTimestamp = \'" + timestamp +"\'");
            foreach (string homebase in s_homebases)
            {
                string homebaseQuery = "SELECT ID FROM Homebases WHERE Name = \'" + homebase + "\'";
                int homebaseID = DatabaseConnection.GetID(homebaseQuery);
                string addHomebase = "INSERT INTO PulledHomebases (Homebase, PullID) VALUES (" + 
                    homebaseID + ", " + pullID + ")";
                DatabaseConnection.InternalNoReturnQuery(addHomebase, out error);
            }
            int position = 1;
            foreach (List<string> employee in s_employees)
            {
                string primary = employee[0];
                string addEmployee = "INSERT INTO EmployeesPulled (EmployeeID, PullID, Position) VALUES (\'" +
                    primary + "\', " + pullID + ", " + position.ToString() + ")";
                DatabaseConnection.InternalNoReturnQuery(addEmployee, out error);
                position++;
            }
        }
    }
}
