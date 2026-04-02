namespace Rubab_Tailors
{
    partial class SearchCustomer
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchCustomer));
            panel1 = new Panel();
            label1 = new Label();
            txtSearch = new TextBox();
            btnSelect = new Button();
            lstResults = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            button3 = new Button();
            label2 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lstResults).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(26, 54, 93);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.RightToLeft = RightToLeft.Yes;
            panel1.Size = new Size(811, 52);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(362, 7);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(191, 46);
            label1.TabIndex = 1;
            label1.Text = "🔍   کسٹمر تلاش کریں";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(37, 84);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(576, 52);
            txtSearch.TabIndex = 1;
            txtSearch.TextAlign = HorizontalAlignment.Right;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSelect
            // 
            btnSelect.BackColor = Color.FromArgb(56, 161, 105);
            btnSelect.Cursor = Cursors.Hand;
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.FlatStyle = FlatStyle.Flat;
            btnSelect.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSelect.ForeColor = Color.White;
            btnSelect.Location = new Point(405, 414);
            btnSelect.Margin = new Padding(3, 2, 3, 2);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(290, 61);
            btnSelect.TabIndex = 2;
            btnSelect.Text = "✔   اپڈیٹ کریں";
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += btnSelect_Click_1;
            // 
            // lstResults
            // 
            lstResults.AllowUserToAddRows = false;
            lstResults.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.AliceBlue;
            lstResults.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            lstResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            lstResults.BackgroundColor = Color.White;
            lstResults.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(26, 54, 93);
            dataGridViewCellStyle2.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(5, 8, 5, 8);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            lstResults.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            lstResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            lstResults.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colPhone });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(43, 108, 176);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            lstResults.DefaultCellStyle = dataGridViewCellStyle3;
            lstResults.EnableHeadersVisualStyles = false;
            lstResults.Location = new Point(30, 153);
            lstResults.Margin = new Padding(3, 2, 3, 2);
            lstResults.Name = "lstResults";
            lstResults.ReadOnly = true;
            lstResults.RightToLeft = RightToLeft.Yes;
            lstResults.RowHeadersVisible = false;
            lstResults.RowHeadersWidth = 51;
            lstResults.RowTemplate.Height = 60;
            lstResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lstResults.Size = new Size(752, 239);
            lstResults.TabIndex = 3;
            // 
            // colId
            // 
            colId.FillWeight = 85.82888F;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colName.FillWeight = 128.342239F;
            colName.HeaderText = "کسٹمر نام";
            colName.MinimumWidth = 250;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.FillWeight = 85.82888F;
            colPhone.HeaderText = "فون نمبر";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(229, 62, 62);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Jameel Noori Nastaleeq", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(58, 414);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(221, 57);
            button3.TabIndex = 10;
            button3.Text = "✕   منسوخ کریں";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(26, 54, 93);
            label2.Location = new Point(635, 86);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(124, 46);
            label2.TabIndex = 2;
            label2.Text = "کسٹمر کا نام لکھیں";
            // 
            // SearchCustomer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(811, 511);
            Controls.Add(label2);
            Controls.Add(button3);
            Controls.Add(lstResults);
            Controls.Add(btnSelect);
            Controls.Add(txtSearch);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MinimizeBox = false;
            Name = "SearchCustomer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "کسٹمر تلاش کریں";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lstResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox txtSearch;
        private Button btnSelect;
        private DataGridView lstResults;
        private Button button3;
        private Label label2;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPhone;
    }
}