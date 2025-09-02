namespace Testing
{
    partial class Pulls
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
            Table = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Timestamp = new DataGridViewTextBoxColumn();
            Homebases = new DataGridViewTextBoxColumn();
            Print = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)Table).BeginInit();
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
            BackButton.TabIndex = 2;
            BackButton.UseVisualStyleBackColor = true;
            BackButton.Click += BackButton_Click;
            // 
            // Table
            // 
            Table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Table.Columns.AddRange(new DataGridViewColumn[] { ID, Timestamp, Homebases, Print });
            Table.Location = new Point(108, 37);
            Table.Name = "Table";
            Table.RowHeadersWidth = 51;
            Table.RowTemplate.Height = 29;
            Table.Size = new Size(1278, 500);
            Table.TabIndex = 3;
            // 
            // ID
            // 
            ID.HeaderText = "Pull ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            ID.Width = 125;
            // 
            // Timestamp
            // 
            Timestamp.HeaderText = "Timestamp";
            Timestamp.MinimumWidth = 6;
            Timestamp.Name = "Timestamp";
            Timestamp.ReadOnly = true;
            Timestamp.Width = 200;
            // 
            // Homebases
            // 
            Homebases.HeaderText = "Homebases";
            Homebases.MinimumWidth = 6;
            Homebases.Name = "Homebases";
            Homebases.ReadOnly = true;
            Homebases.Width = 800;
            // 
            // Print
            // 
            Print.HeaderText = "Print";
            Print.MinimumWidth = 6;
            Print.Name = "Print";
            Print.Width = 125;
            // 
            // Pulls
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1416, 582);
            Controls.Add(Table);
            Controls.Add(BackButton);
            Name = "Pulls";
            Text = "Pulls";
            Load += Pulls_Load;
            ((System.ComponentModel.ISupportInitialize)Table).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button BackButton;
        private DataGridView Table;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Timestamp;
        private DataGridViewTextBoxColumn Homebases;
        private DataGridViewButtonColumn Print;
    }
}