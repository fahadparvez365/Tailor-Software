namespace Rubab_Tailors
{
    partial class CompletedOrders
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompletedOrders));
            headerPanel = new Panel();
            lblDate = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            lblShopName = new Label();
            panel1 = new Panel();
            button3 = new Button();
            txtSearch = new TextBox();
            label3 = new Label();
            ordersTable = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colSuits = new DataGridViewTextBoxColumn();
            colOrderDate = new DataGridViewTextBoxColumn();
            colDelivery = new DataGridViewTextBoxColumn();
            colLength = new DataGridViewTextBoxColumn();
            colBazo = new DataGridViewTextBoxColumn();
            colTera = new DataGridViewTextBoxColumn();
            colGala = new DataGridViewTextBoxColumn();
            colChaati = new DataGridViewTextBoxColumn();
            colKamar = new DataGridViewTextBoxColumn();
            colShalwar = new DataGridViewTextBoxColumn();
            colPoncha = new DataGridViewTextBoxColumn();
            colPajama = new DataGridViewTextBoxColumn();
            colGaira = new DataGridViewTextBoxColumn();
            colCollar = new DataGridViewTextBoxColumn();
            colSilai = new DataGridViewTextBoxColumn();
            colPocket = new DataGridViewTextBoxColumn();
            colShalwarPocket = new DataGridViewTextBoxColumn();
            colButton = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colAdvance = new DataGridViewTextBoxColumn();
            colPending = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            colAction = new DataGridViewTextBoxColumn();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ordersTable).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(26, 54, 93);
            headerPanel.Controls.Add(lblDate);
            headerPanel.Controls.Add(pictureBox1);
            headerPanel.Controls.Add(label2);
            headerPanel.Controls.Add(label1);
            headerPanel.Controls.Add(lblShopName);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(3, 2, 3, 2);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1199, 94);
            headerPanel.TabIndex = 2;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.BackColor = Color.Transparent;
            lblDate.Font = new Font("Impact", 20F);
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(52, 45);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(0, 34);
            lblDate.TabIndex = 16;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(26, 54, 93);
            pictureBox1.Image = Properties.Resources.ChatGPT_Image_Jan_4__2026__07_17_05_PM;
            pictureBox1.Location = new Point(1550, 18);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(79, 67);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(388, 44);
            label2.Name = "label2";
            label2.Size = new Size(200, 39);
            label2.TabIndex = 3;
            label2.Text = "03045952882";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Jameel Noori Nastaleeq", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(606, 33);
            label1.Name = "label1";
            label1.Size = new Size(313, 54);
            label1.TabIndex = 2;
            label1.Text = "بٹ چوک المدینہ مسجد کوٹلی آزاد کشمیر";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblShopName
            // 
            lblShopName.AutoSize = true;
            lblShopName.Font = new Font("Jameel Noori Nastaleeq", 50F, FontStyle.Bold);
            lblShopName.ForeColor = Color.White;
            lblShopName.Location = new Point(925, -8);
            lblShopName.Name = "lblShopName";
            lblShopName.Size = new Size(227, 113);
            lblShopName.TabIndex = 1;
            lblShopName.Text = "رباب ٹیلرز";
            lblShopName.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 94);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1199, 94);
            panel1.TabIndex = 17;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(229, 62, 62);
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Jameel Noori Nastaleeq", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.Location = new Point(25, 24);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(172, 47);
            button3.TabIndex = 18;
            button3.Text = "✕   بند کریں";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(240, 244, 255);
            txtSearch.Font = new Font("Jameel Noori Nastaleeq", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(626, 23);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍  تلاش کریں...";
            txtSearch.Size = new Size(747, 52);
            txtSearch.TabIndex = 18;
            txtSearch.TextAlign = HorizontalAlignment.Right;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Jameel Noori Nastaleeq", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(34, 139, 34);
            label3.Location = new Point(1377, 20);
            label3.Name = "label3";
            label3.Size = new Size(184, 54);
            label3.TabIndex = 18;
            label3.Text = "✅   مکمل آرڈرز";
            // 
            // ordersTable
            // 
            ordersTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 255, 240);
            ordersTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            ordersTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ordersTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ordersTable.BackgroundColor = Color.White;
            ordersTable.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(26, 54, 93);
            dataGridViewCellStyle2.Font = new Font("Jameel Noori Nastaleeq", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            ordersTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            ordersTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ordersTable.Columns.AddRange(new DataGridViewColumn[] { colID, colName, colPhone, colSuits, colOrderDate, colDelivery, colLength, colBazo, colTera, colGala, colChaati, colKamar, colShalwar, colPoncha, colPajama, colGaira, colCollar, colSilai, colPocket, colShalwarPocket, colButton, colTotal, colAdvance, colPending, colNotes, colAction });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Jameel Noori Nastaleeq", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(43, 108, 176);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            ordersTable.DefaultCellStyle = dataGridViewCellStyle3;
            ordersTable.EnableHeadersVisualStyles = false;
            ordersTable.GridColor = Color.FromArgb(226, 232, 240);
            ordersTable.Location = new Point(0, 187);
            ordersTable.Margin = new Padding(3, 2, 3, 2);
            ordersTable.Name = "ordersTable";
            ordersTable.ReadOnly = true;
            ordersTable.RightToLeft = RightToLeft.Yes;
            ordersTable.RowHeadersVisible = false;
            ordersTable.RowTemplate.Height = 70;
            ordersTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersTable.Size = new Size(1684, 604);
            ordersTable.TabIndex = 18;
            ordersTable.CellContentClick += ordersTable_CellContentClick;
            // 
            // colID
            // 
            colID.HeaderText = "ID";
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "کسٹمر نام";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.HeaderText = "فون نمبر";
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colSuits
            // 
            colSuits.HeaderText = "سوٹ";
            colSuits.Name = "colSuits";
            colSuits.ReadOnly = true;
            // 
            // colOrderDate
            // 
            colOrderDate.HeaderText = "آرڈر تاریخ";
            colOrderDate.Name = "colOrderDate";
            colOrderDate.ReadOnly = true;
            // 
            // colDelivery
            // 
            colDelivery.HeaderText = "ڈیلیوری تاریخ";
            colDelivery.Name = "colDelivery";
            colDelivery.ReadOnly = true;
            // 
            // colLength
            // 
            colLength.HeaderText = "قمیض لمبائی";
            colLength.Name = "colLength";
            colLength.ReadOnly = true;
            // 
            // colBazo
            // 
            colBazo.HeaderText = "بازو";
            colBazo.Name = "colBazo";
            colBazo.ReadOnly = true;
            // 
            // colTera
            // 
            colTera.HeaderText = "تیرہ";
            colTera.Name = "colTera";
            colTera.ReadOnly = true;
            // 
            // colGala
            // 
            colGala.HeaderText = "گلا";
            colGala.Name = "colGala";
            colGala.ReadOnly = true;
            // 
            // colChaati
            // 
            colChaati.HeaderText = "چھاتی";
            colChaati.Name = "colChaati";
            colChaati.ReadOnly = true;
            // 
            // colKamar
            // 
            colKamar.HeaderText = "کمر";
            colKamar.Name = "colKamar";
            colKamar.ReadOnly = true;
            // 
            // colShalwar
            // 
            colShalwar.HeaderText = "شلوار";
            colShalwar.Name = "colShalwar";
            colShalwar.ReadOnly = true;
            // 
            // colPoncha
            // 
            colPoncha.HeaderText = "پونچہ";
            colPoncha.Name = "colPoncha";
            colPoncha.ReadOnly = true;
            // 
            // colPajama
            // 
            colPajama.HeaderText = "پاجامہ";
            colPajama.Name = "colPajama";
            colPajama.ReadOnly = true;
            // 
            // colGaira
            // 
            colGaira.HeaderText = "گیرہ";
            colGaira.Name = "colGaira";
            colGaira.ReadOnly = true;
            // 
            // colCollar
            // 
            colCollar.HeaderText = "کالر/بین";
            colCollar.Name = "colCollar";
            colCollar.ReadOnly = true;
            // 
            // colSilai
            // 
            colSilai.HeaderText = "سلائی";
            colSilai.Name = "colSilai";
            colSilai.ReadOnly = true;
            // 
            // colPocket
            // 
            colPocket.HeaderText = "سامنے جیب";
            colPocket.Name = "colPocket";
            colPocket.ReadOnly = true;
            // 
            // colShalwarPocket
            // 
            colShalwarPocket.HeaderText = "شلوار پاکٹ";
            colShalwarPocket.Name = "colShalwarPocket";
            colShalwarPocket.ReadOnly = true;
            // 
            // colButton
            // 
            colButton.HeaderText = "بٹن";
            colButton.Name = "colButton";
            colButton.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "کل رقم";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colAdvance
            // 
            colAdvance.HeaderText = "ادائیگی";
            colAdvance.Name = "colAdvance";
            colAdvance.ReadOnly = true;
            // 
            // colPending
            // 
            colPending.HeaderText = "بقایا";
            colPending.Name = "colPending";
            colPending.ReadOnly = true;
            // 
            // colNotes
            // 
            colNotes.HeaderText = "نوٹ";
            colNotes.Name = "colNotes";
            colNotes.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.HeaderText = "حذف";
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // CompletedOrders
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1199, 562);
            Controls.Add(ordersTable);
            Controls.Add(panel1);
            Controls.Add(headerPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "CompletedOrders";
            Text = "✅   مکمل آرڈرز";
            WindowState = FormWindowState.Minimized;
            Load += CompletedOrders_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ordersTable).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private Label lblDate;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private Label lblShopName;
        private Panel panel1;
        private TextBox txtSearch;
        private Label label3;
        private Button button3;
        private DataGridView ordersTable;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colSuits;
        private DataGridViewTextBoxColumn colOrderDate;
        private DataGridViewTextBoxColumn colDelivery;
        private DataGridViewTextBoxColumn colLength;
        private DataGridViewTextBoxColumn colBazo;
        private DataGridViewTextBoxColumn colTera;
        private DataGridViewTextBoxColumn colGala;
        private DataGridViewTextBoxColumn colChaati;
        private DataGridViewTextBoxColumn colKamar;
        private DataGridViewTextBoxColumn colShalwar;
        private DataGridViewTextBoxColumn colPoncha;
        private DataGridViewTextBoxColumn colPajama;
        private DataGridViewTextBoxColumn colGaira;
        private DataGridViewTextBoxColumn colCollar;
        private DataGridViewTextBoxColumn colSilai;
        private DataGridViewTextBoxColumn colPocket;
        private DataGridViewTextBoxColumn colShalwarPocket;
        private DataGridViewTextBoxColumn colButton;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colAdvance;
        private DataGridViewTextBoxColumn colPending;
        private DataGridViewTextBoxColumn colNotes;
        private DataGridViewTextBoxColumn colAction;
    }
}