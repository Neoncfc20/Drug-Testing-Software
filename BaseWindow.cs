using System.Windows.Forms.Design;

namespace Testing
{
    public partial class BaseWindow : Form
    {
        private Form s_form;
        public BaseWindow()
        {
            InitializeComponent();
        }

        private void BaseWindow_Load(object sender, EventArgs e)
        {
            UIManagement.SetBase(this);
            UIManagement.ShowFormInContainerControl(new CustomerSelect());
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            // Code
        }

        private void Tabs_Click(object sender, EventArgs e)
        {
            if (s_form == null)
            {
                s_form = new CustomerSelect();
            }
            UIManagement.PopUp(s_form);
        }

        internal void NewTab(Form newScreen)
        {
            int tabs = TabBar.Items.Count;
            TabBar.Items.Insert(tabs, new ToolStripButton());
            TabBar.Items[tabs].Text = newScreen.Text;
            s_form = newScreen;
            TabBar.Items[tabs].Click += Tabs_Click;
            s_form = null;
        }
    }
}
