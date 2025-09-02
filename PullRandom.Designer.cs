namespace Testing
{
    partial class PullRandom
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
            textBox2 = new TextBox();
            Header = new TextBox();
            textBox1 = new TextBox();
            EmployeeNumber = new TextBox();
            textBox3 = new TextBox();
            RandomNumber = new TextBox();
            button1 = new Button();
            randomListAuto = new Button();
            HomeBaseList = new CheckedListBox();
            RandomPercent = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            PullTable = new TextBox();
            DOT = new RadioButton();
            NonDOT = new RadioButton();
            ExcludeDOT = new RadioButton();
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
            BackButton.TabIndex = 9;
            BackButton.UseVisualStyleBackColor = true;
            BackButton.Click += BackButton_Click;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Enabled = false;
            textBox2.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox2.Location = new Point(14, 160);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(203, 36);
            textBox2.TabIndex = 21;
            textBox2.Text = "Home Base";
            // 
            // Header
            // 
            Header.BackColor = Color.White;
            Header.BorderStyle = BorderStyle.None;
            Header.Enabled = false;
            Header.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point);
            Header.Location = new Point(382, 28);
            Header.Margin = new Padding(3, 4, 3, 4);
            Header.Name = "Header";
            Header.Size = new Size(874, 49);
            Header.TabIndex = 23;
            Header.Text = "Pull Randoms for";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Enabled = false;
            textBox1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(14, 465);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(336, 36);
            textBox1.TabIndex = 24;
            textBox1.Text = "Number of Employees";
            // 
            // EmployeeNumber
            // 
            EmployeeNumber.BackColor = Color.White;
            EmployeeNumber.BorderStyle = BorderStyle.None;
            EmployeeNumber.Enabled = false;
            EmployeeNumber.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            EmployeeNumber.Location = new Point(425, 465);
            EmployeeNumber.Margin = new Padding(3, 4, 3, 4);
            EmployeeNumber.Name = "EmployeeNumber";
            EmployeeNumber.Size = new Size(287, 45);
            EmployeeNumber.TabIndex = 25;
            EmployeeNumber.Text = "0";
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Enabled = false;
            textBox3.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox3.Location = new Point(14, 564);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(336, 36);
            textBox3.TabIndex = 26;
            textBox3.Text = "Number of Randoms";
            // 
            // RandomNumber
            // 
            RandomNumber.BackColor = SystemColors.Window;
            RandomNumber.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            RandomNumber.Location = new Point(425, 555);
            RandomNumber.Margin = new Padding(3, 4, 3, 4);
            RandomNumber.Name = "RandomNumber";
            RandomNumber.Size = new Size(420, 43);
            RandomNumber.TabIndex = 27;
            RandomNumber.TextChanged += RandomNumber_TextChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            button1.ForeColor = Color.White;
            button1.Location = new Point(425, 877);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(336, 57);
            button1.TabIndex = 29;
            button1.Text = "Print";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // randomListAuto
            // 
            randomListAuto.BackColor = Color.Blue;
            randomListAuto.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            randomListAuto.ForeColor = Color.White;
            randomListAuto.Location = new Point(14, 877);
            randomListAuto.Margin = new Padding(3, 4, 3, 4);
            randomListAuto.Name = "randomListAuto";
            randomListAuto.Size = new Size(336, 57);
            randomListAuto.TabIndex = 28;
            randomListAuto.Text = "Pull Randoms";
            randomListAuto.UseVisualStyleBackColor = false;
            randomListAuto.Click += randomListAuto_Click;
            // 
            // HomeBaseList
            // 
            HomeBaseList.CheckOnClick = true;
            HomeBaseList.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            HomeBaseList.FormattingEnabled = true;
            HomeBaseList.Location = new Point(425, 160);
            HomeBaseList.Margin = new Padding(3, 4, 3, 4);
            HomeBaseList.Name = "HomeBaseList";
            HomeBaseList.Size = new Size(420, 232);
            HomeBaseList.TabIndex = 30;
            HomeBaseList.ItemCheck += HomeBaseList_ItemCheck;
            // 
            // RandomPercent
            // 
            RandomPercent.BackColor = SystemColors.Window;
            RandomPercent.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            RandomPercent.Location = new Point(425, 745);
            RandomPercent.Margin = new Padding(3, 4, 3, 4);
            RandomPercent.Name = "RandomPercent";
            RandomPercent.Size = new Size(420, 43);
            RandomPercent.TabIndex = 32;
            RandomPercent.TextChanged += textBox4_TextChanged;
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.White;
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Enabled = false;
            textBox5.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox5.Location = new Point(14, 745);
            textBox5.Margin = new Padding(3, 4, 3, 4);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(363, 36);
            textBox5.TabIndex = 31;
            textBox5.Text = "Percentage of Randoms";
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.White;
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Enabled = false;
            textBox6.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            textBox6.Location = new Point(107, 655);
            textBox6.Margin = new Padding(3, 4, 3, 4);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(315, 36);
            textBox6.TabIndex = 33;
            textBox6.Text = "OR";
            // 
            // PullTable
            // 
            PullTable.BackColor = Color.White;
            PullTable.Enabled = false;
            PullTable.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            PullTable.Location = new Point(1026, 160);
            PullTable.Margin = new Padding(3, 4, 3, 4);
            PullTable.Multiline = true;
            PullTable.Name = "PullTable";
            PullTable.ScrollBars = ScrollBars.Both;
            PullTable.Size = new Size(825, 173);
            PullTable.TabIndex = 34;
            PullTable.Text = "Primary ID        First Name              Last Name          ";
            // 
            // DOT
            // 
            DOT.AutoSize = true;
            DOT.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            DOT.Location = new Point(14, 416);
            DOT.Name = "DOT";
            DOT.Size = new Size(93, 42);
            DOT.TabIndex = 35;
            DOT.Text = "DOT";
            DOT.UseVisualStyleBackColor = true;
            DOT.Click += DOT_Changed;
            // 
            // NonDOT
            // 
            NonDOT.AutoSize = true;
            NonDOT.Checked = true;
            NonDOT.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            NonDOT.Location = new Point(202, 416);
            NonDOT.Name = "NonDOT";
            NonDOT.Size = new Size(157, 42);
            NonDOT.TabIndex = 36;
            NonDOT.TabStop = true;
            NonDOT.Text = "Non-DOT";
            NonDOT.UseVisualStyleBackColor = true;
            NonDOT.Click += NonDOT_CheckedChanged;
            // 
            // ExcludeDOT
            // 
            ExcludeDOT.AutoSize = true;
            ExcludeDOT.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            ExcludeDOT.Location = new Point(425, 416);
            ExcludeDOT.Name = "ExcludeDOT";
            ExcludeDOT.Size = new Size(195, 42);
            ExcludeDOT.TabIndex = 37;
            ExcludeDOT.Text = "Exclude DOT";
            ExcludeDOT.UseVisualStyleBackColor = true;
            ExcludeDOT.Click += ExcludeDOT_CheckedChanged;
            // 
            // PullRandom
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1961, 1284);
            Controls.Add(ExcludeDOT);
            Controls.Add(NonDOT);
            Controls.Add(DOT);
            Controls.Add(PullTable);
            Controls.Add(textBox6);
            Controls.Add(RandomPercent);
            Controls.Add(textBox5);
            Controls.Add(HomeBaseList);
            Controls.Add(button1);
            Controls.Add(randomListAuto);
            Controls.Add(RandomNumber);
            Controls.Add(textBox3);
            Controls.Add(EmployeeNumber);
            Controls.Add(textBox1);
            Controls.Add(Header);
            Controls.Add(textBox2);
            Controls.Add(BackButton);
            Margin = new Padding(3, 4, 3, 4);
            Name = "PullRandom";
            Text = "PullRandom";
            Load += PullRandom_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BackButton;
        private TextBox textBox2;
        private TextBox Header;
        private TextBox textBox1;
        private TextBox EmployeeNumber;
        private TextBox textBox3;
        private TextBox RandomNumber;
        private Button button1;
        private Button randomListAuto;
        private CheckedListBox HomeBaseList;
        private TextBox RandomPercent;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox PullTable;
        private RadioButton DOT;
        private RadioButton NonDOT;
        private RadioButton ExcludeDOT;
    }
}