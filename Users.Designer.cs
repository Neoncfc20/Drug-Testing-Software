namespace Testing
{
    partial class Users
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
            Table = new DataGridView();
            NewUser = new Button();
            Pass = new TextBox();
            Password = new Label();
            User = new TextBox();
            Username = new Label();
            Admin = new CheckBox();
            label1 = new Label();
            Update = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            Email = new DataGridViewTextBoxColumn();
            AdminColumn = new DataGridViewCheckBoxColumn();
            Active = new DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)Table).BeginInit();
            SuspendLayout();
            // 
            // Table
            // 
            Table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Table.Columns.AddRange(new DataGridViewColumn[] { Email, AdminColumn, Active });
            Table.Location = new Point(22, 30);
            Table.Name = "Table";
            Table.RowHeadersWidth = 51;
            Table.RowTemplate.Height = 29;
            Table.Size = new Size(501, 188);
            Table.TabIndex = 0;
            Table.CellValueChanged += Table_CellValueChanged;
            // 
            // NewUser
            // 
            NewUser.Anchor = AnchorStyles.None;
            NewUser.BackColor = Color.MediumBlue;
            NewUser.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            NewUser.ForeColor = Color.White;
            NewUser.Location = new Point(708, 200);
            NewUser.Margin = new Padding(3, 4, 3, 4);
            NewUser.Name = "NewUser";
            NewUser.Size = new Size(197, 49);
            NewUser.TabIndex = 6;
            NewUser.Text = "Add New User";
            NewUser.UseVisualStyleBackColor = false;
            NewUser.Click += NewUser_Click;
            // 
            // Pass
            // 
            Pass.Location = new Point(689, 84);
            Pass.Name = "Pass";
            Pass.Size = new Size(237, 27);
            Pass.TabIndex = 10;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            Password.Location = new Point(547, 84);
            Password.Name = "Password";
            Password.Size = new Size(101, 28);
            Password.TabIndex = 9;
            Password.Text = "Password";
            // 
            // User
            // 
            User.Location = new Point(689, 28);
            User.Name = "User";
            User.Size = new Size(237, 27);
            User.TabIndex = 8;
            // 
            // Username
            // 
            Username.AutoSize = true;
            Username.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            Username.Location = new Point(547, 28);
            Username.Name = "Username";
            Username.Size = new Size(64, 28);
            Username.TabIndex = 7;
            Username.Text = "Email";
            // 
            // Admin
            // 
            Admin.AutoSize = true;
            Admin.Location = new Point(645, 149);
            Admin.Name = "Admin";
            Admin.Size = new Size(18, 17);
            Admin.TabIndex = 11;
            Admin.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(547, 139);
            label1.Name = "label1";
            label1.Size = new Size(74, 28);
            label1.TabIndex = 12;
            label1.Text = "Admin";
            // 
            // Update
            // 
            Update.Anchor = AnchorStyles.None;
            Update.BackColor = Color.MediumBlue;
            Update.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            Update.ForeColor = Color.White;
            Update.Location = new Point(708, 285);
            Update.Margin = new Padding(3, 4, 3, 4);
            Update.Name = "Update";
            Update.Size = new Size(197, 49);
            Update.TabIndex = 13;
            Update.Text = "Update Users";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // Email
            // 
            Email.FillWeight = 200F;
            Email.Frozen = true;
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            Email.ReadOnly = true;
            Email.Width = 250;
            // 
            // AdminColumn
            // 
            AdminColumn.FillWeight = 40F;
            AdminColumn.Frozen = true;
            AdminColumn.HeaderText = "Admin";
            AdminColumn.MinimumWidth = 6;
            AdminColumn.Name = "AdminColumn";
            // 
            // Active
            // 
            Active.Frozen = true;
            Active.HeaderText = "Active";
            Active.MinimumWidth = 6;
            Active.Name = "Active";
            // 
            // Users
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(979, 450);
            Controls.Add(Update);
            Controls.Add(label1);
            Controls.Add(Admin);
            Controls.Add(Pass);
            Controls.Add(Password);
            Controls.Add(User);
            Controls.Add(Username);
            Controls.Add(NewUser);
            Controls.Add(Table);
            Name = "Users";
            Text = "Users";
            FormClosing += Users_FormClosing;
            ((System.ComponentModel.ISupportInitialize)Table).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Table;
        private Button NewUser;
        private TextBox Pass;
        private Label Password;
        private TextBox User;
        private Label Username;
        private CheckBox Admin;
        private Label label1;
        private Button Update;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewCheckBoxColumn AdminColumn;
        private DataGridViewCheckBoxColumn Active;
    }
}