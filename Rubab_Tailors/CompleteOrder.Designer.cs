namespace Rubab_Tailors
{
    partial class CompleteOrder
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompleteOrder));
            panel1 = new Panel();
            label1 = new Label();
            lstResults = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colSelect = new DataGridViewTextBoxColumn();
            btnComplete = new Button();
            txtSearch = new TextBox();
            label2 = new Label();
            button3 = new Button();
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
            panel1.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(362, 7);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(140, 46);
            label1.TabIndex = 1;
            label1.Text = "آرڈر کو مکمل کریں";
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
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(26, 54, 93);
            dataGridViewCellStyle2.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(5, 8, 5, 8);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            lstResults.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            lstResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            lstResults.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colPhone, colSelect });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(43, 108, 176);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            lstResults.DefaultCellStyle = dataGridViewCellStyle4;
            lstResults.EnableHeadersVisualStyles = false;
            lstResults.Location = new Point(30, 171);
            lstResults.Margin = new Padding(3, 2, 3, 2);
            lstResults.Name = "lstResults";
            lstResults.ReadOnly = true;
            lstResults.RightToLeft = RightToLeft.Yes;
            lstResults.RowHeadersVisible = false;
            lstResults.RowHeadersWidth = 51;
            lstResults.RowTemplate.Height = 60;
            lstResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            lstResults.Size = new Size(752, 239);
            lstResults.TabIndex = 15;
            lstResults.SelectionChanged += lstResults_SelectionChanged;
            // 
            // colId
            // 
            colId.FillWeight = 60F;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colName.FillWeight = 180F;
            colName.HeaderText = "کسٹمر نام";
            colName.MinimumWidth = 250;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.HeaderText = "فون نمبر";
            colPhone.MinimumWidth = 6;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colSelect
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new Font("Segoe UI Emoji", 16F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(56, 161, 105);
            dataGridViewCellStyle3.SelectionForeColor = Color.LimeGreen;
            colSelect.DefaultCellStyle = dataGridViewCellStyle3;
            colSelect.FillWeight = 50F;
            colSelect.HeaderText = "✔";
            colSelect.MinimumWidth = 60;
            colSelect.Name = "colSelect";
            colSelect.ReadOnly = true;
            // 
            // btnComplete
            // 
            btnComplete.BackColor = Color.FromArgb(56, 161, 105);
            btnComplete.Cursor = Cursors.Hand;
            btnComplete.FlatAppearance.BorderSize = 0;
            btnComplete.FlatStyle = FlatStyle.Flat;
            btnComplete.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnComplete.ForeColor = Color.White;
            btnComplete.Location = new Point(405, 432);
            btnComplete.Margin = new Padding(3, 2, 3, 2);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(290, 61);
            btnComplete.TabIndex = 13;
            btnComplete.Text = "✅   مکمل کریں";
            btnComplete.UseVisualStyleBackColor = false;
            btnComplete.Click += btnComplete_Click;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(37, 102);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(576, 52);
            txtSearch.TabIndex = 12;
            txtSearch.TextAlign = HorizontalAlignment.Right;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(26, 54, 93);
            label2.Location = new Point(635, 104);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.Yes;
            label2.Size = new Size(124, 46);
            label2.TabIndex = 14;
            label2.Text = "کسٹمر کا نام لکھیں";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(229, 62, 62);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Jameel Noori Nastaleeq", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(58, 432);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(221, 57);
            button3.TabIndex = 16;
            button3.Text = "✕   منسوخ کریں";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // CompleteOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(811, 511);
            Controls.Add(panel1);
            Controls.Add(lstResults);
            Controls.Add(btnComplete);
            Controls.Add(txtSearch);
            Controls.Add(label2);
            Controls.Add(button3);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "CompleteOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "✅   آرڈر مکمل کریں";
            Load += CompleteOrder_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)lstResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private DataGridView lstResults;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colSelect;
        private Button btnComplete;
        private TextBox txtSearch;
        private Label label2;
        private Button button3;
    }
}