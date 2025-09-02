namespace Testing
{
    partial class NewCustomer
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
            Address = new TextBox();
            CustomerName = new TextBox();
            Zip = new TextBox();
            City = new TextBox();
            State = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            button1 = new Button();
            Add = new Button();
            Error = new Label();
            label3 = new Label();
            Code = new TextBox();
            SuspendLayout();
            // 
            // Address
            // 
            Address.Location = new Point(132, 229);
            Address.Margin = new Padding(3, 4, 3, 4);
            Address.Name = "Address";
            Address.Size = new Size(114, 27);
            Address.TabIndex = 1;
            // 
            // CustomerName
            // 
            CustomerName.Location = new Point(132, 161);
            CustomerName.Margin = new Padding(3, 4, 3, 4);
            CustomerName.Name = "CustomerName";
            CustomerName.Size = new Size(114, 27);
            CustomerName.TabIndex = 3;
            // 
            // Zip
            // 
            Zip.Location = new Point(132, 436);
            Zip.Margin = new Padding(3, 4, 3, 4);
            Zip.Name = "Zip";
            Zip.Size = new Size(114, 27);
            Zip.TabIndex = 4;
            // 
            // City
            // 
            City.Location = new Point(132, 304);
            City.Margin = new Padding(3, 4, 3, 4);
            City.Name = "City";
            City.Size = new Size(114, 27);
            City.TabIndex = 9;
            // 
            // State
            // 
            State.Location = new Point(132, 368);
            State.Margin = new Padding(3, 4, 3, 4);
            State.Name = "State";
            State.Size = new Size(114, 27);
            State.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 164);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 15;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(67, 9);
            label2.Name = "label2";
            label2.Size = new Size(480, 50);
            label2.TabIndex = 16;
            label2.Text = "Enter Customer Information";
            label2.Click += label2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(14, 371);
            label4.Name = "label4";
            label4.Size = new Size(43, 20);
            label4.TabIndex = 18;
            label4.Text = "State";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 307);
            label5.Name = "label5";
            label5.Size = new Size(34, 20);
            label5.TabIndex = 19;
            label5.Text = "City";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 232);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 20;
            label6.Text = "Address";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 439);
            label7.Name = "label7";
            label7.Size = new Size(70, 20);
            label7.TabIndex = 21;
            label7.Text = "Zip Code";
            // 
            // button1
            // 
            button1.Location = new Point(586, 376);
            button1.Name = "button1";
            button1.Size = new Size(8, 8);
            button1.TabIndex = 22;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // Add
            // 
            Add.BackColor = Color.Blue;
            Add.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            Add.ForeColor = Color.White;
            Add.Location = new Point(371, 481);
            Add.Margin = new Padding(3, 4, 3, 4);
            Add.Name = "Add";
            Add.Size = new Size(125, 58);
            Add.TabIndex = 23;
            Add.Text = "Save";
            Add.UseVisualStyleBackColor = false;
            Add.Click += Add_Click;
            // 
            // Error
            // 
            Error.AutoSize = true;
            Error.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            Error.ForeColor = Color.Red;
            Error.Location = new Point(277, 157);
            Error.Name = "Error";
            Error.Size = new Size(333, 28);
            Error.TabIndex = 24;
            Error.Text = "Customer Name Cannot Be Empty";
            Error.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 508);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 26;
            label3.Text = "Panel Code";
            // 
            // Code
            // 
            Code.Location = new Point(132, 505);
            Code.Margin = new Padding(3, 4, 3, 4);
            Code.Name = "Code";
            Code.Size = new Size(114, 27);
            Code.TabIndex = 25;
            // 
            // NewCustomer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(714, 604);
            Controls.Add(label3);
            Controls.Add(Code);
            Controls.Add(Error);
            Controls.Add(Add);
            Controls.Add(button1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(State);
            Controls.Add(City);
            Controls.Add(Zip);
            Controls.Add(CustomerName);
            Controls.Add(Address);
            Margin = new Padding(3, 4, 3, 4);
            Name = "NewCustomer";
            Text = "NewCustomer";
            Load += NewCustomer_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox Address;
        private TextBox textBox3;
        private TextBox CustomerName;
        private TextBox Zip;
        private TextBox textBox2;
        private TextBox City;
        private TextBox textBox4;
        private TextBox textBox8;
        private TextBox State;
        private TextBox textBox9;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button button1;
        private Button Add;
        private Label Error;
        private Label label3;
        private TextBox Code;
    }
}