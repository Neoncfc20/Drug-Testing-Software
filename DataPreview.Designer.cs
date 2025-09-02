namespace Testing
{
    partial class DataPreview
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
            CancelButton = new Button();
            ImportButton = new Button();
            DataTable = new TableLayoutPanel();
            VerifyLabel = new Label();
            SuspendLayout();
            // 
            // CancelButton
            // 
            CancelButton.BackColor = Color.MediumBlue;
            CancelButton.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            CancelButton.ForeColor = Color.White;
            CancelButton.Location = new Point(499, 96);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(126, 37);
            CancelButton.TabIndex = 14;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = false;
            CancelButton.Click += CancelButton_Click;
            // 
            // ImportButton
            // 
            ImportButton.BackColor = Color.MediumBlue;
            ImportButton.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            ImportButton.ForeColor = Color.White;
            ImportButton.Location = new Point(333, 96);
            ImportButton.Name = "ImportButton";
            ImportButton.Size = new Size(126, 37);
            ImportButton.TabIndex = 13;
            ImportButton.Text = "Import";
            ImportButton.UseVisualStyleBackColor = false;
            ImportButton.Click += ImportButton_Click;
            // 
            // DataTable
            // 
            DataTable.AutoScroll = true;
            DataTable.AutoSize = true;
            DataTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            DataTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            DataTable.ColumnCount = 1;
            DataTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            DataTable.Location = new Point(18, 24);
            DataTable.Name = "DataTable";
            DataTable.Padding = new Padding(0, 0, 0, 20);
            DataTable.RowCount = 1;
            DataTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            DataTable.Size = new Size(199, 52);
            DataTable.TabIndex = 12;
            // 
            // VerifyLabel
            // 
            VerifyLabel.AutoSize = true;
            VerifyLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            VerifyLabel.Location = new Point(18, 102);
            VerifyLabel.Name = "VerifyLabel";
            VerifyLabel.Size = new Size(285, 25);
            VerifyLabel.TabIndex = 15;
            VerifyLabel.Text = "Verify that the data looks correct";
            // 
            // DataPreview
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(VerifyLabel);
            Controls.Add(CancelButton);
            Controls.Add(ImportButton);
            Controls.Add(DataTable);
            Name = "DataPreview";
            Text = "DataPreview";
            Load += DataPreview_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CancelButton;
        private Button ImportButton;
        private TableLayoutPanel DataTable;
        private Label VerifyLabel;
    }
}