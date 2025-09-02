namespace Testing
{
    partial class ConnectionString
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
            label2 = new Label();
            String = new TextBox();
            Error = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(64, 18);
            label2.Name = "label2";
            label2.Size = new Size(655, 38);
            label2.TabIndex = 1;
            label2.Text = "Please enter the connection string for the database.";
            // 
            // String
            // 
            String.BackColor = SystemColors.Control;
            String.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            String.Location = new Point(64, 126);
            String.Name = "String";
            String.Size = new Size(655, 43);
            String.TabIndex = 2;
            String.KeyDown += String_KeyDown;
            // 
            // Error
            // 
            Error.AutoSize = true;
            Error.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Error.ForeColor = Color.Red;
            Error.Location = new Point(64, 172);
            Error.Name = "Error";
            Error.Size = new Size(369, 28);
            Error.TabIndex = 3;
            Error.Text = "Invalid connection string please try again";
            Error.Visible = false;
            // 
            // ConnectionString
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 279);
            Controls.Add(Error);
            Controls.Add(String);
            Controls.Add(label2);
            Name = "ConnectionString";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox String;
        private Label Error;
    }
}