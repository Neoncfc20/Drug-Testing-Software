namespace Testing
{
    partial class AddContact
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
            Header = new TextBox();
            FName = new TextBox();
            FNamePrompt = new TextBox();
            textBox2 = new TextBox();
            Email = new TextBox();
            textBox4 = new TextBox();
            Phone = new TextBox();
            textBox6 = new TextBox();
            LName = new TextBox();
            textBox8 = new TextBox();
            HomeBaseList = new ListBox();
            Add = new Button();
            SuspendLayout();
            // 
            // Header
            // 
            Header.BackColor = Color.White;
            Header.BorderStyle = BorderStyle.None;
            Header.Enabled = false;
            Header.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            Header.Location = new Point(18, 13);
            Header.Margin = new Padding(3, 4, 3, 4);
            Header.Name = "Header";
            Header.Size = new Size(669, 36);
            Header.TabIndex = 9;
            Header.Text = "Enter New Contact for ";
            // 
            // FName
            // 
            FName.BackColor = SystemColors.Window;
            FName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            FName.Location = new Point(254, 69);
            FName.Margin = new Padding(3, 4, 3, 4);
            FName.Name = "FName";
            FName.Size = new Size(420, 30);
            FName.TabIndex = 11;
            // 
            // FNamePrompt
            // 
            FNamePrompt.BorderStyle = BorderStyle.None;
            FNamePrompt.Enabled = false;
            FNamePrompt.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            FNamePrompt.Location = new Point(22, 69);
            FNamePrompt.Margin = new Padding(3, 4, 3, 4);
            FNamePrompt.Name = "FNamePrompt";
            FNamePrompt.Size = new Size(157, 23);
            FNamePrompt.TabIndex = 10;
            FNamePrompt.Text = "First Name";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Enabled = false;
            textBox2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox2.Location = new Point(22, 289);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(157, 23);
            textBox2.TabIndex = 12;
            textBox2.Text = "Home Base";
            // 
            // Email
            // 
            Email.BackColor = SystemColors.Window;
            Email.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            Email.Location = new Point(254, 236);
            Email.Margin = new Padding(3, 4, 3, 4);
            Email.Name = "Email";
            Email.Size = new Size(420, 30);
            Email.TabIndex = 15;
            // 
            // textBox4
            // 
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Enabled = false;
            textBox4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox4.Location = new Point(22, 236);
            textBox4.Margin = new Padding(3, 4, 3, 4);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(157, 23);
            textBox4.TabIndex = 14;
            textBox4.Text = "Email";
            // 
            // Phone
            // 
            Phone.BackColor = SystemColors.Window;
            Phone.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            Phone.Location = new Point(254, 178);
            Phone.Margin = new Padding(3, 4, 3, 4);
            Phone.Name = "Phone";
            Phone.Size = new Size(420, 30);
            Phone.TabIndex = 17;
            // 
            // textBox6
            // 
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Enabled = false;
            textBox6.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox6.Location = new Point(22, 178);
            textBox6.Margin = new Padding(3, 4, 3, 4);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(157, 23);
            textBox6.TabIndex = 16;
            textBox6.Text = "Phone #";
            // 
            // LName
            // 
            LName.BackColor = SystemColors.Window;
            LName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            LName.Location = new Point(254, 124);
            LName.Margin = new Padding(3, 4, 3, 4);
            LName.Name = "LName";
            LName.Size = new Size(420, 30);
            LName.TabIndex = 19;
            LName.TextChanged += textBox7_TextChanged;
            // 
            // textBox8
            // 
            textBox8.BorderStyle = BorderStyle.None;
            textBox8.Enabled = false;
            textBox8.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox8.Location = new Point(22, 127);
            textBox8.Margin = new Padding(3, 4, 3, 4);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(157, 23);
            textBox8.TabIndex = 18;
            textBox8.Text = "Last Name";
            textBox8.TextChanged += textBox8_TextChanged;
            // 
            // HomeBaseList
            // 
            HomeBaseList.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            HomeBaseList.FormattingEnabled = true;
            HomeBaseList.ItemHeight = 23;
            HomeBaseList.Location = new Point(254, 309);
            HomeBaseList.Margin = new Padding(3, 4, 3, 4);
            HomeBaseList.Name = "HomeBaseList";
            HomeBaseList.Size = new Size(420, 234);
            HomeBaseList.TabIndex = 20;
            // 
            // Add
            // 
            Add.BackColor = Color.Blue;
            Add.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            Add.ForeColor = Color.White;
            Add.Location = new Point(22, 464);
            Add.Margin = new Padding(3, 4, 3, 4);
            Add.Name = "Add";
            Add.Size = new Size(125, 58);
            Add.TabIndex = 24;
            Add.Text = "Save";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // AddContact
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(699, 578);
            Controls.Add(Add);
            Controls.Add(HomeBaseList);
            Controls.Add(LName);
            Controls.Add(textBox8);
            Controls.Add(Phone);
            Controls.Add(textBox6);
            Controls.Add(Email);
            Controls.Add(textBox4);
            Controls.Add(textBox2);
            Controls.Add(FName);
            Controls.Add(FNamePrompt);
            Controls.Add(Header);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AddContact";
            Text = "AddContact";
            Load += AddContact_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Header;
        private TextBox FName;
        private TextBox FNamePrompt;
        private TextBox textBox2;
        private TextBox Email;
        private TextBox textBox4;
        private TextBox Phone;
        private TextBox textBox6;
        private TextBox LName;
        private TextBox textBox8;
        private ListBox HomeBaseList;
        private Button Add;
    }
}