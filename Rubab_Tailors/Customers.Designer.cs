namespace Rubab_Tailors
{
    partial class Customers
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Customers));
            headerPanel = new Panel();
            lblDate = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            lblShopName = new Label();
            panel1 = new Panel();
            button2 = new Button();
            txtSearch = new TextBox();
            label3 = new Label();
            customersTable = new DataGridView();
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
            ((System.ComponentModel.ISupportInitialize)customersTable).BeginInit();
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
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1366, 80);
            headerPanel.TabIndex = 2;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.BackColor = Color.Transparent;
            lblDate.Font = new Font("Impact", 14F);
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(10, 28);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(0, 23);
            lblDate.TabIndex = 16;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(26, 54, 93);
            pictureBox1.Image = Properties.Resources.ChatGPT_Image_Jan_4__2026__07_17_05_PM;
            pictureBox1.Location = new Point(1298, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(62, 64);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Impact", 20F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(345, 34);
            label2.Name = "label2";
            label2.Size = new Size(168, 34);
            label2.TabIndex = 3;
            label2.Text = "03045952882";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Jameel Noori Nastaleeq", 26.25F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(519, 18);
            label1.Name = "label1";
            label1.Size = new Size(338, 59);
            label1.TabIndex = 2;
            label1.Text = "بٹ چوک المدینہ مسجد کوٹلی آزاد کشمیر";
            // 
            // lblShopName
            // 
            lblShopName.AutoSize = true;
            lblShopName.Font = new Font("Jameel Noori Nastaleeq", 30F, FontStyle.Bold);
            lblShopName.ForeColor = Color.White;
            lblShopName.Location = new Point(863, 18);
            lblShopName.Name = "lblShopName";
            lblShopName.Size = new Size(136, 68);
            lblShopName.TabIndex = 1;
            lblShopName.Text = "رباب ٹیلرز";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(1366, 70);
            panel1.TabIndex = 17;
            panel1.Paint += panel1_Paint;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(43, 108, 176);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Jameel Noori Nastaleeq", 15F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(10, 10);
            button2.Name = "button2";
            button2.Size = new Size(180, 48);
            button2.TabIndex = 18;
            button2.Text = "➕   نیا کسٹمر";
            button2.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(240, 244, 255);
            txtSearch.Font = new Font("Jameel Noori Nastaleeq", 20.25F, FontStyle.Bold);
            txtSearch.Location = new Point(458, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍  تلاش کریں...";
            txtSearch.Size = new Size(680, 53);
            txtSearch.TabIndex = 19;
            txtSearch.TextAlign = HorizontalAlignment.Right;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Jameel Noori Nastaleeq", 20.25F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(26, 54, 93);
            label3.Location = new Point(1144, 10);
            label3.Name = "label3";
            label3.Size = new Size(192, 46);
            label3.TabIndex = 20;
            label3.Text = "👥   کسٹمرز کی فہرست";
            // 
            // customersTable
            // 
            dataGridViewCellStyle1.BackColor = Color.AliceBlue;
            customersTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            customersTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            customersTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            customersTable.BackgroundColor = Color.White;
            customersTable.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(26, 54, 93);
            dataGridViewCellStyle2.Font = new Font("Jameel Noori Nastaleeq", 18F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            customersTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            customersTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            customersTable.Columns.AddRange(new DataGridViewColumn[] { colID, colName, colPhone, colSuits, colOrderDate, colDelivery, colLength, colBazo, colTera, colGala, colChaati, colKamar, colShalwar, colPoncha, colPajama, colGaira, colCollar, colSilai, colPocket, colShalwarPocket, colButton, colTotal, colAdvance, colPending, colNotes, colAction });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Jameel Noori Nastaleeq", 20F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(43, 108, 176);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            customersTable.DefaultCellStyle = dataGridViewCellStyle3;
            customersTable.EnableHeadersVisualStyles = false;
            customersTable.GridColor = Color.FromArgb(226, 232, 240);
            customersTable.Location = new Point(0, 150);
            customersTable.Name = "customersTable";
            customersTable.ReadOnly = true;
            customersTable.RightToLeft = RightToLeft.Yes;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Jameel Noori Nastaleeq", 20F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            customersTable.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            customersTable.RowHeadersVisible = false;
            customersTable.RowTemplate.DefaultCellStyle.Font = new Font("Jameel Noori Nastaleeq", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            customersTable.RowTemplate.Height = 46;
            customersTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            customersTable.Size = new Size(1366, 561);
            customersTable.TabIndex = 18;
            customersTable.CellContentClick += customersTable_CellContentClick;
            // 
            // colID
            // 
            colID.HeaderText = "ID";
            colID.MinimumWidth = 40;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "کسٹمر نام";
            colName.MinimumWidth = 80;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.HeaderText = "فون نمبر";
            colPhone.MinimumWidth = 80;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            // 
            // colSuits
            // 
            colSuits.HeaderText = "سوٹ";
            colSuits.MinimumWidth = 40;
            colSuits.Name = "colSuits";
            colSuits.ReadOnly = true;
            // 
            // colOrderDate
            // 
            colOrderDate.HeaderText = "آرڈر تاریخ";
            colOrderDate.MinimumWidth = 70;
            colOrderDate.Name = "colOrderDate";
            colOrderDate.ReadOnly = true;
            // 
            // colDelivery
            // 
            colDelivery.HeaderText = "ڈیلیوری";
            colDelivery.MinimumWidth = 70;
            colDelivery.Name = "colDelivery";
            colDelivery.ReadOnly = true;
            // 
            // colLength
            // 
            colLength.HeaderText = "لمبائی";
            colLength.MinimumWidth = 40;
            colLength.Name = "colLength";
            colLength.ReadOnly = true;
            // 
            // colBazo
            // 
            colBazo.HeaderText = "بازو";
            colBazo.MinimumWidth = 40;
            colBazo.Name = "colBazo";
            colBazo.ReadOnly = true;
            // 
            // colTera
            // 
            colTera.HeaderText = "تیرہ";
            colTera.MinimumWidth = 40;
            colTera.Name = "colTera";
            colTera.ReadOnly = true;
            // 
            // colGala
            // 
            colGala.HeaderText = "گلا";
            colGala.MinimumWidth = 40;
            colGala.Name = "colGala";
            colGala.ReadOnly = true;
            // 
            // colChaati
            // 
            colChaati.HeaderText = "چھاتی";
            colChaati.MinimumWidth = 40;
            colChaati.Name = "colChaati";
            colChaati.ReadOnly = true;
            // 
            // colKamar
            // 
            colKamar.HeaderText = "کمر";
            colKamar.MinimumWidth = 40;
            colKamar.Name = "colKamar";
            colKamar.ReadOnly = true;
            // 
            // colShalwar
            // 
            colShalwar.HeaderText = "شلوار";
            colShalwar.MinimumWidth = 40;
            colShalwar.Name = "colShalwar";
            colShalwar.ReadOnly = true;
            // 
            // colPoncha
            // 
            colPoncha.HeaderText = "پونچہ";
            colPoncha.MinimumWidth = 40;
            colPoncha.Name = "colPoncha";
            colPoncha.ReadOnly = true;
            // 
            // colPajama
            // 
            colPajama.HeaderText = "پاجامہ";
            colPajama.MinimumWidth = 40;
            colPajama.Name = "colPajama";
            colPajama.ReadOnly = true;
            // 
            // colGaira
            // 
            colGaira.HeaderText = "گیرہ";
            colGaira.MinimumWidth = 40;
            colGaira.Name = "colGaira";
            colGaira.ReadOnly = true;
            // 
            // colCollar
            // 
            colCollar.HeaderText = "کالر";
            colCollar.MinimumWidth = 40;
            colCollar.Name = "colCollar";
            colCollar.ReadOnly = true;
            // 
            // colSilai
            // 
            colSilai.HeaderText = "سلائی";
            colSilai.MinimumWidth = 40;
            colSilai.Name = "colSilai";
            colSilai.ReadOnly = true;
            // 
            // colPocket
            // 
            colPocket.HeaderText = "جیب";
            colPocket.MinimumWidth = 40;
            colPocket.Name = "colPocket";
            colPocket.ReadOnly = true;
            // 
            // colShalwarPocket
            // 
            colShalwarPocket.HeaderText = "ش پاکٹ";
            colShalwarPocket.MinimumWidth = 40;
            colShalwarPocket.Name = "colShalwarPocket";
            colShalwarPocket.ReadOnly = true;
            // 
            // colButton
            // 
            colButton.HeaderText = "بٹن";
            colButton.MinimumWidth = 40;
            colButton.Name = "colButton";
            colButton.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "کل رقم";
            colTotal.MinimumWidth = 55;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colAdvance
            // 
            colAdvance.HeaderText = "ادائیگی";
            colAdvance.MinimumWidth = 55;
            colAdvance.Name = "colAdvance";
            colAdvance.ReadOnly = true;
            // 
            // colPending
            // 
            colPending.HeaderText = "بقایا";
            colPending.MinimumWidth = 55;
            colPending.Name = "colPending";
            colPending.ReadOnly = true;
            // 
            // colNotes
            // 
            colNotes.HeaderText = "نوٹ";
            colNotes.MinimumWidth = 60;
            colNotes.Name = "colNotes";
            colNotes.ReadOnly = true;
            // 
            // colAction
            // 
            colAction.HeaderText = "حذف";
            colAction.MinimumWidth = 40;
            colAction.Name = "colAction";
            colAction.ReadOnly = true;
            // 
            // Customers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1366, 749);
            Controls.Add(customersTable);
            Controls.Add(panel1);
            Controls.Add(headerPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Customers";
            Text = "👥   کسٹمرز";
            WindowState = FormWindowState.Maximized;
            Load += Customers_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)customersTable).EndInit();
            ResumeLayout(false);
        }

        private Panel headerPanel;
        private Label lblDate;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private Label lblShopName;
        private Panel panel1;
        private TextBox txtSearch;
        private Label label3;
        private Button button2;
        private DataGridView customersTable;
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