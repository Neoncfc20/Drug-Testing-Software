namespace Testing
{
    partial class ImportData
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
            MapTable = new TableLayoutPanel();
            label2 = new Label();
            label1 = new Label();
            ImportButton = new Button();
            CancelButton = new Button();
            MapTable.SuspendLayout();
            SuspendLayout();
            // 
            // MapTable
            // 
            MapTable.Anchor = AnchorStyles.Top;
            MapTable.AutoSize = true;
            MapTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            MapTable.ColumnCount = 2;
            MapTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            MapTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            MapTable.Controls.Add(label2, 1, 0);
            MapTable.Controls.Add(label1, 0, 0);
            MapTable.Location = new Point(51, 33);
            MapTable.Name = "MapTable";
            MapTable.RowCount = 1;
            MapTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            MapTable.Size = new Size(463, 32);
            MapTable.TabIndex = 0;
            MapTable.Paint += tableLayoutPanel1_Paint;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(235, 8);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 13;
            label2.Text = "Imported Header";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(4, 8);
            label1.Name = "label1";
            label1.Size = new Size(101, 15);
            label1.TabIndex = 12;
            label1.Text = "Database Column";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
            // 
            // ImportButton
            // 
            ImportButton.Anchor = AnchorStyles.Top;
            ImportButton.BackColor = Color.MediumBlue;
            ImportButton.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            ImportButton.ForeColor = Color.White;
            ImportButton.Location = new Point(123, 83);
            ImportButton.Name = "ImportButton";
            ImportButton.Size = new Size(126, 37);
            ImportButton.TabIndex = 10;
            ImportButton.Text = "Import";
            ImportButton.UseVisualStyleBackColor = false;
            ImportButton.Click += ImportButton_Click;
            // 
            // CancelButton
            // 
            CancelButton.Anchor = AnchorStyles.Top;
            CancelButton.BackColor = Color.MediumBlue;
            CancelButton.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            CancelButton.ForeColor = Color.White;
            CancelButton.Location = new Point(310, 83);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(126, 37);
            CancelButton.TabIndex = 11;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = false;
            CancelButton.Click += CancelButton_Click;
            // 
            // ImportData
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(564, 353);
            Controls.Add(CancelButton);
            Controls.Add(ImportButton);
            Controls.Add(MapTable);
            Name = "ImportData";
            Text = "ImportData";
            Load += ImportData_Load;
            MapTable.ResumeLayout(false);
            MapTable.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel MapTable;
        private Button ImportButton;
        private Button CancelButton;
        private Label label1;
        private Label label2;
    }
}