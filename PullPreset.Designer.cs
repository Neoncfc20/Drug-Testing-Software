namespace Testing
{
    partial class PullPreset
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
            PresetList = new ListBox();
            Header = new TextBox();
            BackButton = new Button();
            SuspendLayout();
            // 
            // PresetList
            // 
            PresetList.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            PresetList.FormattingEnabled = true;
            PresetList.ItemHeight = 46;
            PresetList.Location = new Point(14, 157);
            PresetList.Margin = new Padding(3, 4, 3, 4);
            PresetList.Name = "PresetList";
            PresetList.Size = new Size(830, 602);
            PresetList.TabIndex = 0;
            // 
            // Header
            // 
            Header.BackColor = Color.White;
            Header.BorderStyle = BorderStyle.None;
            Header.Enabled = false;
            Header.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            Header.Location = new Point(299, 28);
            Header.Margin = new Padding(3, 4, 3, 4);
            Header.Name = "Header";
            Header.Size = new Size(874, 49);
            Header.TabIndex = 25;
            Header.Text = "Pull Randoms Using Preset for";
            // 
            // BackButton
            // 
            BackButton.BackgroundImageLayout = ImageLayout.Center;
            BackButton.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            BackButton.Location = new Point(14, 37);
            BackButton.Margin = new Padding(3, 4, 3, 4);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(45, 48);
            BackButton.TabIndex = 24;
            BackButton.UseVisualStyleBackColor = true;
            BackButton.Click += BackButton_Click_1;
            // 
            // PullPreset
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1957, 1280);
            Controls.Add(Header);
            Controls.Add(BackButton);
            Controls.Add(PresetList);
            Margin = new Padding(3, 4, 3, 4);
            Name = "PullPreset";
            Text = "PullPreset";
            Load += PullPreset_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox PresetList;
        private TextBox Header;
        private Button BackButton;
    }
}