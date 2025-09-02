namespace Testing
{
    partial class Login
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
            Username = new Label();
            User = new TextBox();
            Pass = new TextBox();
            Password = new Label();
            LoginButton = new Button();
            Error = new Label();
            SuspendLayout();
            // 
            // Username
            // 
            Username.AutoSize = true;
            Username.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            Username.Location = new Point(38, 59);
            Username.Name = "Username";
            Username.Size = new Size(64, 28);
            Username.TabIndex = 0;
            Username.Text = "Email";
            // 
            // User
            // 
            User.Location = new Point(180, 59);
            User.Name = "User";
            User.Size = new Size(237, 27);
            User.TabIndex = 1;
            User.KeyDown += User_KeyDown;
            // 
            // Pass
            // 
            Pass.Location = new Point(180, 115);
            Pass.Name = "Pass";
            Pass.Size = new Size(237, 27);
            Pass.TabIndex = 3;
            Pass.KeyDown += Pass_KeyDown;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            Password.Location = new Point(38, 115);
            Password.Name = "Password";
            Password.Size = new Size(101, 28);
            Password.TabIndex = 2;
            Password.Text = "Password";
            // 
            // LoginButton
            // 
            LoginButton.Anchor = AnchorStyles.None;
            LoginButton.BackColor = Color.MediumBlue;
            LoginButton.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            LoginButton.ForeColor = Color.White;
            LoginButton.Location = new Point(191, 176);
            LoginButton.Margin = new Padding(3, 4, 3, 4);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(146, 49);
            LoginButton.TabIndex = 5;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = false;
            LoginButton.Click += LoginButton_Click;
            // 
            // Error
            // 
            Error.AutoSize = true;
            Error.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            Error.ForeColor = Color.Red;
            Error.Location = new Point(38, 9);
            Error.Name = "Error";
            Error.Size = new Size(300, 28);
            Error.TabIndex = 6;
            Error.Text = "Invalid Username Or Password";
            Error.Visible = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(538, 259);
            Controls.Add(Error);
            Controls.Add(LoginButton);
            Controls.Add(Pass);
            Controls.Add(Password);
            Controls.Add(User);
            Controls.Add(Username);
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Username;
        private TextBox User;
        private TextBox Pass;
        private Label Password;
        private Button LoginButton;
        private Label Error;
    }
}