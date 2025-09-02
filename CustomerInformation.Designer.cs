namespace Testing
{
    partial class CustomerInformation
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
            BackButton = new Button();
            randomListAuto = new Button();
            randomListManual = new Button();
            pullRandom = new Button();
            pullPreset = new Button();
            Address = new Label();
            CustomerName = new Label();
            AddContact = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // BackButton
            // 
            BackButton.BackgroundImageLayout = ImageLayout.Center;
            BackButton.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            BackButton.Location = new Point(14, 37);
            BackButton.Margin = new Padding(3, 4, 3, 4);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(45, 48);
            BackButton.TabIndex = 1;
            BackButton.UseVisualStyleBackColor = true;
            BackButton.Click += button1_Click;
            // 
            // randomListAuto
            // 
            randomListAuto.BackColor = Color.Blue;
            randomListAuto.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            randomListAuto.ForeColor = Color.White;
            randomListAuto.Location = new Point(968, 26);
            randomListAuto.Margin = new Padding(3, 4, 3, 4);
            randomListAuto.Name = "randomListAuto";
            randomListAuto.Size = new Size(305, 69);
            randomListAuto.TabIndex = 2;
            randomListAuto.Text = "Set Random List (Excel)";
            randomListAuto.UseVisualStyleBackColor = false;
            randomListAuto.Click += SetRandomListExcel;
            // 
            // randomListManual
            // 
            randomListManual.BackColor = Color.Blue;
            randomListManual.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            randomListManual.ForeColor = Color.White;
            randomListManual.Location = new Point(612, 26);
            randomListManual.Margin = new Padding(3, 4, 3, 4);
            randomListManual.Name = "randomListManual";
            randomListManual.Size = new Size(305, 69);
            randomListManual.TabIndex = 3;
            randomListManual.Text = "Set Random List (Manual)";
            randomListManual.UseVisualStyleBackColor = false;
            randomListManual.Click += randomListManual_Click;
            // 
            // pullRandom
            // 
            pullRandom.BackColor = Color.Blue;
            pullRandom.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            pullRandom.ForeColor = Color.White;
            pullRandom.Location = new Point(612, 136);
            pullRandom.Margin = new Padding(3, 4, 3, 4);
            pullRandom.Name = "pullRandom";
            pullRandom.Size = new Size(305, 69);
            pullRandom.TabIndex = 4;
            pullRandom.Text = "Pull Randoms (Manual)";
            pullRandom.UseVisualStyleBackColor = false;
            pullRandom.Click += pullRandom_Click;
            // 
            // pullPreset
            // 
            pullPreset.BackColor = Color.Blue;
            pullPreset.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            pullPreset.ForeColor = Color.White;
            pullPreset.Location = new Point(968, 136);
            pullPreset.Margin = new Padding(3, 4, 3, 4);
            pullPreset.Name = "pullPreset";
            pullPreset.Size = new Size(305, 69);
            pullPreset.TabIndex = 5;
            pullPreset.Text = "Pull Randoms (Preset)";
            pullPreset.UseVisualStyleBackColor = false;
            pullPreset.Click += pullPreset_Click;
            // 
            // Address
            // 
            Address.AutoSize = true;
            Address.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Address.Location = new Point(111, 124);
            Address.Name = "Address";
            Address.Size = new Size(82, 28);
            Address.TabIndex = 6;
            Address.Text = "Address";
            // 
            // CustomerName
            // 
            CustomerName.AutoSize = true;
            CustomerName.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            CustomerName.Location = new Point(111, 37);
            CustomerName.Name = "CustomerName";
            CustomerName.Size = new Size(254, 46);
            CustomerName.TabIndex = 7;
            CustomerName.Text = "CustomerName";
            // 
            // AddContact
            // 
            AddContact.BackColor = Color.Blue;
            AddContact.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            AddContact.ForeColor = Color.White;
            AddContact.Location = new Point(111, 184);
            AddContact.Margin = new Padding(3, 4, 3, 4);
            AddContact.Name = "AddContact";
            AddContact.Size = new Size(172, 69);
            AddContact.TabIndex = 8;
            AddContact.Text = "Add Contact";
            AddContact.UseVisualStyleBackColor = false;
            AddContact.Click += AddContact_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1328, 26);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(305, 69);
            button1.TabIndex = 9;
            button1.Text = "Previous Pulls";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // CustomerInformation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1953, 1281);
            Controls.Add(button1);
            Controls.Add(AddContact);
            Controls.Add(CustomerName);
            Controls.Add(Address);
            Controls.Add(pullPreset);
            Controls.Add(pullRandom);
            Controls.Add(randomListManual);
            Controls.Add(randomListAuto);
            Controls.Add(BackButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CustomerInformation";
            StartPosition = FormStartPosition.Manual;
            Text = "CustomerInformation";
            Load += CustomerInformation_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button BackButton;
        private Button randomListAuto;
        private Button randomListManual;
        private Button pullRandom;
        private Button pullPreset;
        private Label Address;
        private Label CustomerName;
        private Button AddContact;
        private Button button1;
    }
}