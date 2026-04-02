using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("dd/MM/yyyy");
            // Cards ke corners round karo
            Panel[] cards = { card1, card2, card3, card4 };
            foreach (Panel card in cards)
            {
                card.Paint += (s, ev) =>
                {
                    Panel c = (Panel)s!;
                    System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
                    int r = 15;
                    Rectangle rect = c.ClientRectangle;
                    path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                    path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                    path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                    path.CloseAllFigures();
                    c.Region = new Region(path);
                    using Pen pen = new Pen(Color.FromArgb(226, 232, 240), 2);
                    ev.Graphics.DrawPath(pen, path);
                };
            }

            // Table header styling
            ordersTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 54, 93);
            ordersTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            ordersTable.ColumnHeadersDefaultCellStyle.Font = new Font("Jameel Noori Nastaleeq", 18, FontStyle.Bold);
            ordersTable.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ordersTable.ColumnHeadersHeight = 48;
            ordersTable.EnableHeadersVisualStyles = false;
            ordersTable.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            ordersTable.RowTemplate.Height = 46;
            ordersTable.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 252);
            ordersTable.GridColor = Color.FromArgb(226, 232, 240);

            lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                // Cards data
                double totalIncome = DatabaseHelper.GetTotalIncome();
                int pendingCustomers = DatabaseHelper.GetCustomerCountByStatus("pending");
                int totalCustomers = DatabaseHelper.GetAllCustomers().Count;
                int completedOrders = DatabaseHelper.GetOrdersCount();

                label12.Text = totalIncome.ToString("N0");  // کل آمدن
                label9.Text = pendingCustomers.ToString();  // زیر التواء
                label3.Text = totalCustomers.ToString();    // کل گاہک
                label6.Text = completedOrders.ToString();   // مکمل شدہ

                // ✅ Sirf 7 values — Designer mein 7 columns hain
                // ID | نام | موبائل | آرڈر تاریخ | ڈیلیوری تاریخ | کل رقم | بقایا
                ordersTable.Rows.Clear();
                var customers = DatabaseHelper.GetAllCustomers();

                int count = 0;
                foreach (var c in customers)
                {
                    if (count >= 5) break;

                    ordersTable.Rows.Add(
                        c.Id,
                        c.Name,
                        c.Phone,
                        c.BookingDate,
                        c.ReturnDate,
                        c.Total,
                        c.Balance
                    );

                    count++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── BUTTON EVENTS ───────────────────────────────────────────────

        private void button1_Click(object sender, EventArgs e) { }

        private void btnNewCustomer_Click(object sender, EventArgs e)
        {
            new AddCustomer().Show();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            new Customers().Show();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SearchCustomer search = new SearchCustomer();
            if (search.ShowDialog() == DialogResult.OK && search.SelectedCustomer != null)
            {
                UpdateCustomer update = new UpdateCustomer(search.SelectedCustomer);
                update.Show();
            }
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            new CompleteOrder().Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new CompletedOrders().Show();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            new PrintReceipt().Show();
        }

        private void card1_Paint(object sender, PaintEventArgs e) { }
        private void card1_Paint_1(object sender, PaintEventArgs e) { }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Application.Exit();
            base.OnFormClosing(e);
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            new Customers().Show();
        }

        private void label6_Click(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            new Reports().Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new Settings().Show();
        }

        // Refresh button
        private void button2_Click_1(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }
    }
}