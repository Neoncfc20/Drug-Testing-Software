namespace Testing
{
    partial class BaseWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BaseWindow));
            TabBar = new ToolStrip();
            HomeTab = new ToolStripButton();
            TabBar.SuspendLayout();
            SuspendLayout();
            // 
            // TabBar
            // 
            TabBar.ImageScalingSize = new Size(20, 20);
            TabBar.Items.AddRange(new ToolStripItem[] { HomeTab });
            TabBar.Location = new Point(0, 0);
            TabBar.Name = "TabBar";
            TabBar.Size = new Size(1387, 27);
            TabBar.TabIndex = 1;
            // 
            // HomeTab
            // 
            HomeTab.DisplayStyle = ToolStripItemDisplayStyle.Image;
            HomeTab.Image = (Image)resources.GetObject("HomeTab.Image");
            HomeTab.ImageTransparentColor = Color.Magenta;
            HomeTab.Name = "HomeTab";
            HomeTab.Size = new Size(29, 24);
            HomeTab.Text = "Home";
            HomeTab.Click += Tabs_Click;
            // 
            // BaseWindow
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1387, 869);
            Controls.Add(TabBar);
            Margin = new Padding(3, 4, 3, 4);
            Name = "BaseWindow";
            Text = "BaseWindow";
            WindowState = FormWindowState.Maximized;
            Load += BaseWindow_Load;
            TabBar.ResumeLayout(false);
            TabBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Home;
        private ToolStrip TabBar;
        private ToolStripButton HomeTab;
        private ToolStripButton toolStripButton2;
    }
}