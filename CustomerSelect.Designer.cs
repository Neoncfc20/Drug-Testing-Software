namespace Testing
{
    partial class CustomerSelect
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            NewCustomer = new Button();
            ImportButton = new Button();
            TableList = new ComboBox();
            CustomerList = new ComboBox();
            button1 = new Button();
            SelectCustomerError = new Label();
            ImportDataError = new Label();
            label1 = new Label();
            label2 = new Label();
            Users = new Button();
            SuspendLayout();
            // 
            // NewCustomer
            // 
            NewCustomer.Anchor = AnchorStyles.None;
            NewCustomer.BackColor = Color.MediumBlue;
            NewCustomer.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            NewCustomer.Location = new Point(1288, 923);
            NewCustomer.Margin = new Padding(3, 4, 3, 4);
            NewCustomer.Name = "NewCustomer";
            NewCustomer.Size = new Size(186, 113);
            NewCustomer.TabIndex = 3;
            NewCustomer.Text = "Create New Customer";
            NewCustomer.UseVisualStyleBackColor = false;
            NewCustomer.Click += NewCustomer_Click;
            // 
            // ImportButton
            // 
            ImportButton.Anchor = AnchorStyles.None;
            ImportButton.BackColor = Color.MediumBlue;
            ImportButton.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            ImportButton.Location = new Point(298, 927);
            ImportButton.Margin = new Padding(3, 4, 3, 4);
            ImportButton.Name = "ImportButton";
            ImportButton.Size = new Size(146, 49);
            ImportButton.TabIndex = 4;
            ImportButton.Text = "Import Data";
            ImportButton.UseVisualStyleBackColor = false;
            ImportButton.Click += ImportButton_Click;
            // 
            // TableList
            // 
            TableList.Anchor = AnchorStyles.None;
            TableList.FormattingEnabled = true;
            TableList.Location = new Point(56, 941);
            TableList.Margin = new Padding(3, 4, 3, 4);
            TableList.Name = "TableList";
            TableList.Size = new Size(214, 28);
            TableList.TabIndex = 5;
            // 
            // CustomerList
            // 
            CustomerList.Anchor = AnchorStyles.None;
            CustomerList.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            CustomerList.FormattingEnabled = true;
            CustomerList.Location = new Point(512, 548);
            CustomerList.Margin = new Padding(3, 4, 3, 4);
            CustomerList.Name = "CustomerList";
            CustomerList.Size = new Size(626, 39);
            CustomerList.TabIndex = 8;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.MediumBlue;
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location = new Point(1145, 543);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(79, 49);
            button1.TabIndex = 9;
            button1.Text = "Go";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // SelectCustomerError
            // 
            SelectCustomerError.Anchor = AnchorStyles.None;
            SelectCustomerError.AutoSize = true;
            SelectCustomerError.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            SelectCustomerError.ForeColor = Color.Red;
            SelectCustomerError.Location = new Point(512, 596);
            SelectCustomerError.Name = "SelectCustomerError";
            SelectCustomerError.Size = new Size(221, 28);
            SelectCustomerError.TabIndex = 11;
            SelectCustomerError.Text = "Please select a customer";
            SelectCustomerError.Visible = false;
            // 
            // ImportDataError
            // 
            ImportDataError.Anchor = AnchorStyles.None;
            ImportDataError.AutoSize = true;
            ImportDataError.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            ImportDataError.ForeColor = Color.Red;
            ImportDataError.Location = new Point(56, 980);
            ImportDataError.Name = "ImportDataError";
            ImportDataError.Size = new Size(297, 28);
            ImportDataError.TabIndex = 12;
            ImportDataError.Text = "Please select a table to import to";
            ImportDataError.Visible = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(56, 892);
            label1.Name = "label1";
            label1.Size = new Size(261, 28);
            label1.TabIndex = 13;
            label1.Text = "Select a table to import data";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(512, 95);
            label2.Name = "label2";
            label2.Size = new Size(690, 197);
            label2.TabIndex = 14;
            label2.Text = "Please Select a Customer from the List";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // Users
            // 
            Users.Anchor = AnchorStyles.None;
            Users.BackColor = Color.MediumBlue;
            Users.Enabled = false;
            Users.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            Users.Location = new Point(1497, 95);
            Users.Margin = new Padding(3, 4, 3, 4);
            Users.Name = "Users";
            Users.Size = new Size(186, 113);
            Users.TabIndex = 15;
            Users.Text = "Edit / Add Users";
            Users.UseVisualStyleBackColor = false;
            Users.Visible = false;
            Users.Click += Users_Click;
            // 
            // CustomerSelect
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1760, 1127);
            Controls.Add(Users);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(ImportDataError);
            Controls.Add(SelectCustomerError);
            Controls.Add(button1);
            Controls.Add(CustomerList);
            Controls.Add(TableList);
            Controls.Add(ImportButton);
            Controls.Add(NewCustomer);
            ForeColor = Color.Transparent;
            Margin = new Padding(3, 4, 3, 4);
            Name = "CustomerSelect";
            StartPosition = FormStartPosition.Manual;
            Text = "CustomerList";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button NewCustomer;
        private Button ImportButton;
        private ComboBox TableList;
        private ComboBox CustomerList;
        private Label SelectCustomerError;
        private Label ImportDataError;
        private Label label1;
        private Label label2;
        private Button Users;
    }
}