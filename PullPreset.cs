namespace Testing
{
    public partial class PullPreset : Form
    {
        private static string s_customer;
        public PullPreset(string customer)
        {
            s_customer = customer;
            InitializeComponent();
        }

        private void PullPreset_Load(object sender, EventArgs e)
        {
            UIManagement.BackButtonSetup(BackButton);
            Header.Text = Header.Text + " " + s_customer;
            List<string[]> presets = DatabaseConnection.PresetsList(s_customer);
            string curPreset = "";
            string row = "";
            bool first = true;
            foreach (string[] preset in presets)
            {
                if (curPreset.Equals(preset[0]))
                {
                    row += "," + preset[3];
                    continue;
                }
                else if (!first)
                {
                    row += ")";
                    PresetList.Items.Add(row);
                }
                first = false;
                row = curPreset = preset[0];
                if (preset[1] == "")
                {
                    row += " (" + preset[2] + ": " + preset[3];
                }
                else
                {
                    row += " (" + preset[1] + "%: " + preset[3];
                }
            }
            row += ")";
            if (row.Equals(")"))
            {
                row = "No Presets Created for this Company";
            }
            PresetList.Items.Add(row);
        }

        private void BackButton_Click_1(object sender, EventArgs e)
        {
            CustomerInformation form = new CustomerInformation(s_customer);
            UIManagement.Transition(this, form);
        }
    }
}
