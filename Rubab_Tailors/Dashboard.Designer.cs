namespace Rubab_Tailors
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            headerPanel = new Panel();
            button2 = new Button();
            lblDate = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            lblShopName = new Label();
            btnReceipt = new Button();
            button1 = new Button();
            btnReports = new Button();
            btnNewCustomer = new Button();
            btnCompleteOrder = new Button();
            btnCustomers = new Button();
            btnUpdate = new Button();
            panel1 = new Panel();
            button3 = new Button();
            btnReportsbtn = new Button();
            card1 = new Panel();
            label4 = new Label();
            label3 = new Label();
            lblIcon1 = new Label();
            card2 = new Panel();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            card3 = new Panel();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            card4 = new Panel();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            ordersTable = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            mobile = new DataGridViewTextBoxColumn();
            order = new DataGridViewTextBoxColumn();
            delivery = new DataGridViewTextBoxColumn();
            total = new DataGridViewTextBoxColumn();
            pending = new DataGridViewTextBoxColumn();
            btnViewAll = new Label();
            label14 = new Label();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            card1.SuspendLayout();
            card2.SuspendLayout();
            card3.SuspendLayout();
            card4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ordersTable).BeginInit();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            headerPanel.BackColor = Color.FromArgb(26, 54, 93);
            headerPanel.Controls.Add(button2);
            headerPanel.Controls.Add(lblDate);
            headerPanel.Controls.Add(pictureBox1);
            headerPanel.Controls.Add(label2);
            headerPanel.Controls.Add(label1);
            headerPanel.Controls.Add(lblShopName);
            headerPanel.Location = new Point(-28, -2);
            headerPanel.Margin = new Padding(3, 2, 3, 2);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(2215, 94);
            headerPanel.TabIndex = 0;
            headerPanel.Paint += headerPanel_Paint;
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(26, 54, 93);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(26, 54, 93);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Jameel Noori Nastaleeq", 19F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(1247, 30);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(57, 53);
            button2.TabIndex = 11;
            button2.Text = "🔄";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.BackColor = Color.Transparent;
            lblDate.Font = new Font("Impact", 20F);
            lblDate.ForeColor = Color.White;
            lblDate.Location = new Point(58, 36);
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
            label2.Font = new Font("Impact", 24F);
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
            label1.Font = new Font("Jameel Noori Nastaleeq", 24F, FontStyle.Bold);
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
            // btnReceipt
            // 
            btnReceipt.BackColor = Color.White;
            btnReceipt.Cursor = Cursors.Hand;
            btnReceipt.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            btnReceipt.FlatAppearance.BorderSize = 2;
            btnReceipt.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            btnReceipt.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            btnReceipt.FlatStyle = FlatStyle.Flat;
            btnReceipt.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            btnReceipt.ForeColor = Color.FromArgb(45, 55, 72);
            btnReceipt.Location = new Point(3, 365);
            btnReceipt.Margin = new Padding(3, 2, 3, 2);
            btnReceipt.Name = "btnReceipt";
            btnReceipt.Size = new Size(335, 63);
            btnReceipt.TabIndex = 8;
            btnReceipt.Text = "🖨رسید بنائیں";
            btnReceipt.UseVisualStyleBackColor = false;
            btnReceipt.Click += btnSettings_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(45, 55, 72);
            button1.Location = new Point(3, 3);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(335, 57);
            button1.TabIndex = 2;
            button1.Text = "📊ڈیش بورڈ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.White;
            btnReports.Cursor = Cursors.Hand;
            btnReports.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            btnReports.FlatAppearance.BorderSize = 2;
            btnReports.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            btnReports.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            btnReports.ForeColor = Color.FromArgb(45, 55, 72);
            btnReports.Location = new Point(3, 306);
            btnReports.Margin = new Padding(3, 2, 3, 2);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(335, 59);
            btnReports.TabIndex = 7;
            btnReports.Text = "📋مکمل آرڈرز";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnNewCustomer
            // 
            btnNewCustomer.BackColor = Color.White;
            btnNewCustomer.Cursor = Cursors.Hand;
            btnNewCustomer.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            btnNewCustomer.FlatAppearance.BorderSize = 2;
            btnNewCustomer.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            btnNewCustomer.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            btnNewCustomer.FlatStyle = FlatStyle.Flat;
            btnNewCustomer.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            btnNewCustomer.ForeColor = Color.FromArgb(45, 55, 72);
            btnNewCustomer.Location = new Point(3, 60);
            btnNewCustomer.Margin = new Padding(3, 2, 3, 2);
            btnNewCustomer.Name = "btnNewCustomer";
            btnNewCustomer.Size = new Size(335, 63);
            btnNewCustomer.TabIndex = 3;
            btnNewCustomer.Text = "👤نیا کسٹمر";
            btnNewCustomer.UseVisualStyleBackColor = false;
            btnNewCustomer.Click += btnNewCustomer_Click;
            // 
            // btnCompleteOrder
            // 
            btnCompleteOrder.BackColor = Color.White;
            btnCompleteOrder.Cursor = Cursors.Hand;
            btnCompleteOrder.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            btnCompleteOrder.FlatAppearance.BorderSize = 2;
            btnCompleteOrder.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            btnCompleteOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            btnCompleteOrder.FlatStyle = FlatStyle.Flat;
            btnCompleteOrder.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            btnCompleteOrder.ForeColor = Color.FromArgb(45, 55, 72);
            btnCompleteOrder.Location = new Point(3, 247);
            btnCompleteOrder.Margin = new Padding(3, 2, 3, 2);
            btnCompleteOrder.Name = "btnCompleteOrder";
            btnCompleteOrder.Size = new Size(335, 59);
            btnCompleteOrder.TabIndex = 6;
            btnCompleteOrder.Text = "✅آرڈر مکمل کریں";
            btnCompleteOrder.UseVisualStyleBackColor = false;
            btnCompleteOrder.Click += btnReceipt_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = Color.White;
            btnCustomers.Cursor = Cursors.Hand;
            btnCustomers.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            btnCustomers.FlatAppearance.BorderSize = 2;
            btnCustomers.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            btnCustomers.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            btnCustomers.ForeColor = Color.FromArgb(45, 55, 72);
            btnCustomers.Location = new Point(3, 123);
            btnCustomers.Margin = new Padding(3, 2, 3, 2);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(335, 58);
            btnCustomers.TabIndex = 4;
            btnCustomers.Text = "👥کسٹمرز";
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.White;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            btnUpdate.FlatAppearance.BorderSize = 2;
            btnUpdate.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.FromArgb(45, 55, 72);
            btnUpdate.Location = new Point(3, 181);
            btnUpdate.Margin = new Padding(3, 2, 3, 2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(335, 66);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "🔄اپڈیٹ کسٹمر";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(btnReportsbtn);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(btnReceipt);
            panel1.Controls.Add(btnNewCustomer);
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(btnReports);
            panel1.Controls.Add(btnCompleteOrder);
            panel1.Controls.Add(btnCustomers);
            panel1.Location = new Point(1076, 96);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(523, 809);
            panel1.TabIndex = 9;
            panel1.Paint += panel1_Paint;
            // 
            // button3
            // 
            button3.BackColor = Color.White;
            button3.Cursor = Cursors.Hand;
            button3.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            button3.FlatAppearance.BorderSize = 2;
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            button3.ForeColor = Color.FromArgb(45, 55, 72);
            button3.Location = new Point(3, 487);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(324, 66);
            button3.TabIndex = 10;
            button3.Text = "⚙️ترتیبات";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // btnReportsbtn
            // 
            btnReportsbtn.BackColor = Color.White;
            btnReportsbtn.Cursor = Cursors.Hand;
            btnReportsbtn.FlatAppearance.BorderColor = Color.FromArgb(240, 241, 242);
            btnReportsbtn.FlatAppearance.BorderSize = 2;
            btnReportsbtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(235, 248, 255);
            btnReportsbtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 250, 252);
            btnReportsbtn.FlatStyle = FlatStyle.Flat;
            btnReportsbtn.Font = new Font("Jameel Noori Nastaleeq", 23F, FontStyle.Bold);
            btnReportsbtn.ForeColor = Color.FromArgb(45, 55, 72);
            btnReportsbtn.Location = new Point(3, 428);
            btnReportsbtn.Margin = new Padding(3, 2, 3, 2);
            btnReportsbtn.Name = "btnReportsbtn";
            btnReportsbtn.Size = new Size(324, 60);
            btnReportsbtn.TabIndex = 9;
            btnReportsbtn.Text = "📊رپورٹس ";
            btnReportsbtn.UseVisualStyleBackColor = false;
            btnReportsbtn.Click += button2_Click;
            // 
            // card1
            // 
            card1.BackColor = Color.White;
            card1.BorderStyle = BorderStyle.FixedSingle;
            card1.Controls.Add(label4);
            card1.Controls.Add(label3);
            card1.Controls.Add(lblIcon1);
            card1.Location = new Point(822, 134);
            card1.Margin = new Padding(3, 2, 3, 2);
            card1.Name = "card1";
            card1.Size = new Size(241, 79);
            card1.TabIndex = 10;
            card1.Paint += card1_Paint_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Jameel Noori Nastaleeq", 18F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(26, 54, 93);
            label4.Location = new Point(168, 17);
            label4.Name = "label4";
            label4.Size = new Size(72, 41);
            label4.TabIndex = 0;
            label4.Text = "کل گاہک";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Impact", 30F);
            label3.ForeColor = Color.FromArgb(26, 54, 93);
            label3.Location = new Point(84, 18);
            label3.Name = "label3";
            label3.Size = new Size(41, 48);
            label3.TabIndex = 11;
            label3.Text = "0";
            // 
            // lblIcon1
            // 
            lblIcon1.AutoSize = true;
            lblIcon1.BackColor = Color.FromArgb(26, 54, 93);
            lblIcon1.Font = new Font("Segoe UI Emoji", 24F, FontStyle.Bold);
            lblIcon1.ForeColor = Color.White;
            lblIcon1.Location = new Point(18, 20);
            lblIcon1.Name = "lblIcon1";
            lblIcon1.Size = new Size(64, 43);
            lblIcon1.TabIndex = 11;
            lblIcon1.Text = "👥";
            // 
            // card2
            // 
            card2.BackColor = Color.White;
            card2.BorderStyle = BorderStyle.FixedSingle;
            card2.Controls.Add(label5);
            card2.Controls.Add(label6);
            card2.Controls.Add(label7);
            card2.Location = new Point(572, 134);
            card2.Margin = new Padding(3, 2, 3, 2);
            card2.Name = "card2";
            card2.Size = new Size(244, 79);
            card2.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Jameel Noori Nastaleeq", 18F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(26, 54, 93);
            label5.Location = new Point(168, 17);
            label5.Name = "label5";
            label5.Size = new Size(74, 41);
            label5.TabIndex = 0;
            label5.Text = "مکمل شدہ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Impact", 30F);
            label6.ForeColor = Color.FromArgb(26, 54, 93);
            label6.Location = new Point(88, 18);
            label6.Name = "label6";
            label6.Size = new Size(41, 48);
            label6.TabIndex = 11;
            label6.Text = "0";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.FromArgb(56, 161, 105);
            label7.Font = new Font("Segoe UI Emoji", 24F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(18, 20);
            label7.Name = "label7";
            label7.Size = new Size(64, 43);
            label7.TabIndex = 11;
            label7.Text = "✅";
            // 
            // card3
            // 
            card3.BackColor = Color.White;
            card3.BorderStyle = BorderStyle.FixedSingle;
            card3.Controls.Add(label8);
            card3.Controls.Add(label9);
            card3.Controls.Add(label10);
            card3.Location = new Point(314, 134);
            card3.Margin = new Padding(3, 2, 3, 2);
            card3.Name = "card3";
            card3.Size = new Size(252, 79);
            card3.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Jameel Noori Nastaleeq", 18F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(26, 54, 93);
            label8.Location = new Point(183, 17);
            label8.Name = "label8";
            label8.Size = new Size(72, 41);
            label8.TabIndex = 0;
            label8.Text = "زیر التواء";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Impact", 30F);
            label9.ForeColor = Color.FromArgb(26, 54, 93);
            label9.Location = new Point(92, 18);
            label9.Name = "label9";
            label9.Size = new Size(41, 48);
            label9.TabIndex = 11;
            label9.Text = "0";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.FromArgb(229, 62, 62);
            label10.Font = new Font("Segoe UI Emoji", 24F, FontStyle.Bold);
            label10.ForeColor = Color.White;
            label10.Location = new Point(18, 20);
            label10.Name = "label10";
            label10.Size = new Size(64, 43);
            label10.TabIndex = 11;
            label10.Text = "⏳";
            // 
            // card4
            // 
            card4.BackColor = Color.White;
            card4.BorderStyle = BorderStyle.FixedSingle;
            card4.Controls.Add(label11);
            card4.Controls.Add(label12);
            card4.Controls.Add(label13);
            card4.Location = new Point(12, 134);
            card4.Margin = new Padding(3, 2, 3, 2);
            card4.Name = "card4";
            card4.Size = new Size(296, 79);
            card4.TabIndex = 14;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Jameel Noori Nastaleeq", 18F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(26, 54, 93);
            label11.Location = new Point(186, 25);
            label11.Name = "label11";
            label11.Size = new Size(78, 41);
            label11.TabIndex = 0;
            label11.Text = "کل آمدن";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Impact", 25F);
            label12.ForeColor = Color.FromArgb(26, 54, 93);
            label12.Location = new Point(76, 18);
            label12.Name = "label12";
            label12.Size = new Size(36, 42);
            label12.TabIndex = 11;
            label12.Text = "0";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.FromArgb(43, 108, 176);
            label13.Font = new Font("Segoe UI Emoji", 24F, FontStyle.Bold);
            label13.ForeColor = Color.White;
            label13.Location = new Point(6, 20);
            label13.Name = "label13";
            label13.Size = new Size(64, 43);
            label13.TabIndex = 11;
            label13.Text = "💰";
            // 
            // ordersTable
            // 
            ordersTable.AllowUserToAddRows = false;
            ordersTable.AllowUserToResizeColumns = false;
            ordersTable.AllowUserToResizeRows = false;
            ordersTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ordersTable.BackgroundColor = Color.White;
            ordersTable.BorderStyle = BorderStyle.None;
            ordersTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ordersTable.Columns.AddRange(new DataGridViewColumn[] { ID, name, mobile, order, delivery, total, pending });
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Jameel Noori Nastaleeq", 24F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(26, 54, 93);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            ordersTable.DefaultCellStyle = dataGridViewCellStyle1;
            ordersTable.Location = new Point(25, 262);
            ordersTable.Margin = new Padding(3, 2, 3, 2);
            ordersTable.Name = "ordersTable";
            ordersTable.ReadOnly = true;
            ordersTable.RightToLeft = RightToLeft.Yes;
            ordersTable.RowHeadersVisible = false;
            ordersTable.RowHeadersWidth = 51;
            ordersTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ordersTable.Size = new Size(1038, 225);
            ordersTable.TabIndex = 15;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // name
            // 
            name.HeaderText = "کسٹمر نام";
            name.MinimumWidth = 6;
            name.Name = "name";
            name.ReadOnly = true;
            // 
            // mobile
            // 
            mobile.HeaderText = "موبائل نمبر";
            mobile.MinimumWidth = 6;
            mobile.Name = "mobile";
            mobile.ReadOnly = true;
            // 
            // order
            // 
            order.HeaderText = "آرڈر تاریخ";
            order.MinimumWidth = 6;
            order.Name = "order";
            order.ReadOnly = true;
            // 
            // delivery
            // 
            delivery.HeaderText = "ڈیلیوری تاریخ";
            delivery.MinimumWidth = 6;
            delivery.Name = "delivery";
            delivery.ReadOnly = true;
            // 
            // total
            // 
            total.HeaderText = "کل رقم";
            total.MinimumWidth = 6;
            total.Name = "total";
            total.ReadOnly = true;
            // 
            // pending
            // 
            pending.HeaderText = "بقایا";
            pending.MinimumWidth = 6;
            pending.Name = "pending";
            pending.ReadOnly = true;
            // 
            // btnViewAll
            // 
            btnViewAll.AutoSize = true;
            btnViewAll.BackColor = Color.FromArgb(43, 108, 176);
            btnViewAll.Cursor = Cursors.Hand;
            btnViewAll.Font = new Font("Jameel Noori Nastaleeq", 19.8F, FontStyle.Bold);
            btnViewAll.ForeColor = Color.White;
            btnViewAll.Location = new Point(493, 504);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(201, 46);
            btnViewAll.TabIndex = 17;
            btnViewAll.Text = "👥   تمام کسٹمرز دیکھیں";
            btnViewAll.Click += btnViewAll_Click;
            // 
            // label14
            // 
            label14.BackColor = Color.FromArgb(226, 232, 240);
            label14.Font = new Font("Jameel Noori Nastaleeq", 35F, FontStyle.Bold);
            label14.ForeColor = Color.FromArgb(45, 55, 72);
            label14.Location = new Point(-4, 620);
            label14.Name = "label14";
            label14.Size = new Size(1077, 70);
            label14.TabIndex = 18;
            label14.Text = "رباب ٹیلرز © 2026";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1370, 749);
            Controls.Add(label14);
            Controls.Add(btnViewAll);
            Controls.Add(ordersTable);
            Controls.Add(card4);
            Controls.Add(card3);
            Controls.Add(card2);
            Controls.Add(card1);
            Controls.Add(headerPanel);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            Name = "Dashboard";
            Text = "📊   ڈیش بورڈ";
            WindowState = FormWindowState.Maximized;
            Load += Dashboard_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            card1.ResumeLayout(false);
            card1.PerformLayout();
            card2.ResumeLayout(false);
            card2.PerformLayout();
            card3.ResumeLayout(false);
            card3.PerformLayout();
            card4.ResumeLayout(false);
            card4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ordersTable).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel headerPanel;
        private Label label1;
        private Label lblShopName;
        private PictureBox pictureBox1;
        private Label label2;
        private Button button1;
        private Button btnCustomers;
        private Button btnUpdate;
        private Button btnCompleteOrder;
        private Button btnReports;
        private Button btnReceipt;
        private Button btnNewCustomer;
        private Panel panel1;
        private Panel card1;
        private Label lblIcon1;
        private Label label3;
        private Label label4;
        private Panel card2;
        private Label label5;
        private Label label6;
        private Label label7;
        private Panel card3;
        private Label label8;
        private Label label9;
        private Label label10;
        private Panel card4;
        private Label label11;
        private Label label12;
        private Label label13;
        private DataGridView ordersTable;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn mobile;
        private DataGridViewTextBoxColumn order;
        private DataGridViewTextBoxColumn delivery;
        private DataGridViewTextBoxColumn total;
        private DataGridViewTextBoxColumn pending;
        private Label lblDate;
        private Label btnViewAll;
        private Label label14;
        private Button btnReportsbtn;
        private Button button3;
        private Button button2;
    }
}