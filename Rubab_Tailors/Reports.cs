using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class Reports : Form
    {
        private readonly Color NavyBlue = Color.FromArgb(26, 54, 93);
        private readonly Color LightGray = Color.FromArgb(245, 247, 250);
        private readonly Color White = Color.White;
        private readonly Color Green = Color.FromArgb(56, 161, 105);
        private readonly Color Red = Color.FromArgb(229, 62, 62);
        private readonly Color Orange = Color.FromArgb(237, 137, 54);
        private readonly Color Purple = Color.FromArgb(128, 90, 213);
        private readonly Color Gold = Color.FromArgb(214, 158, 46);

        private Panel _scroll;

        public Reports()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.Text = "رپورٹس — رباب ٹیلرز";
            this.BackColor = LightGray;

            // ── Header ──
            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = NavyBlue
            };
            var lblDate = new Label
            {
                Text = $"📅  {DateTime.Now:dd-MM-yyyy}",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = White,
                AutoSize = true,
                Location = new Point(15, 20)
            };
            var lblTitle = new Label
            {
                Text = "رپورٹس",
                Font = new Font("Jameel Noori Nastaleeq", 24f, FontStyle.Bold),
                ForeColor = White,
                AutoSize = true,
                Location = new Point(1100, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                RightToLeft = RightToLeft.Yes
            };
            topBar.Controls.Add(lblDate);
            topBar.Controls.Add(lblTitle);

            // ── Scroll panel ──
            _scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = LightGray
            };

            // ✅ IMPORTANT: pehle _scroll add karo, phir topBar
            // Isse cards header ke peeche nahi jayenge
            this.Controls.Add(_scroll);
            this.Controls.Add(topBar);

            this.Shown += (s, e) => BuildContent();
        }

        private void BuildContent()
        {
            _scroll.Controls.Clear();
            int y = 20;
            int fullW = _scroll.ClientSize.Width - 40;

            BuildCards(fullW, ref y);
            BuildBarChart(fullW, ref y);
            BuildTables(fullW, ref y);
        }

        // ===========================
        // CARDS
        // ===========================
        private void BuildCards(int fullW, ref int y)
        {
            var customers = DatabaseHelper.GetAllCustomers();
            var orders = DatabaseHelper.GetAllOrders();
            string today = DateTime.Today.ToString("yyyy-MM-dd");

            double totalIncome = customers.Sum(c => c.Total) + orders.Sum(o => o.Total);
            double totalReceived = customers.Sum(c => c.Received) + orders.Sum(o => o.Received);
            double totalBalance = customers.Sum(c => c.Balance) + orders.Sum(o => o.Balance);
            int pendingCount = customers.Count;
            int completedCount = orders.Count;
            int totalCust = pendingCount + completedCount;
            double todayIncome = customers.Where(c => c.BookingDate.StartsWith(today)).Sum(c => c.Total);
            int todayCust = customers.Count(c => c.BookingDate.StartsWith(today));

            var cards = new[]
            {
                ("💰", $"Rs. {totalIncome:N0}",   "کل آمدن",      NavyBlue),
                ("✅", $"Rs. {totalReceived:N0}", "وصول شدہ",     Green),
                ("⏳", $"Rs. {totalBalance:N0}",  "کل بقایا",     Red),
                ("👥", totalCust.ToString(),       "کل کسٹمر",     Purple),
                ("📋", pendingCount.ToString(),    "زیر التواء",   Orange),
                ("🏆", completedCount.ToString(),  "مکمل آرڈرز",   Gold),
                ("📅", $"Rs. {todayIncome:N0}",   "آج کی آمدن",  Color.FromArgb(0, 160, 160)),
                ("👤", todayCust.ToString(),       "آج کے کسٹمر", Color.FromArgb(160, 0, 160)),
            };

            int cols = 4;
            int gap = 15;
            int cardW = (fullW - (gap * (cols - 1))) / cols;
            int cardH = 120;
            int col = 0;

            foreach (var (icon, value, label, color) in cards)
            {
                int cx = 20 + col * (cardW + gap);

                var card = new Panel
                {
                    Location = new Point(cx, y),
                    Size = new Size(cardW, cardH),
                    BackColor = White
                };
                var strip = new Panel
                {
                    Location = new Point(0, 0),
                    Size = new Size(8, cardH),
                    BackColor = color
                };
                var lIcon = new Label
                {
                    Text = icon,
                    Font = new Font("Segoe UI Emoji", 24f),
                    Location = new Point(14, 25),
                    Size = new Size(50, 50),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                var lVal = new Label
                {
                    Text = value,
                    Font = new Font("Arial", 16f, FontStyle.Bold),
                    ForeColor = color,
                    Location = new Point(72, 15),
                    Size = new Size(cardW - 80, 40),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                var lLbl = new Label
                {
                    Text = label,
                    Font = new Font("Jameel Noori Nastaleeq", 20f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(80, 80, 80),
                    Location = new Point(72, 58),
                    Size = new Size(cardW - 80, 50),
                    TextAlign = ContentAlignment.MiddleLeft,
                    RightToLeft = RightToLeft.Yes
                };

                card.Controls.Add(strip);
                card.Controls.Add(lIcon);
                card.Controls.Add(lVal);
                card.Controls.Add(lLbl);
                _scroll.Controls.Add(card);

                col++;
                if (col >= cols) { col = 0; y += cardH + gap; }
            }

            if (col != 0) y += cardH + gap;
            y += 30;
        }

        // ===========================
        // BAR CHART
        // ===========================
        private void BuildBarChart(int fullW, ref int y)
        {
            var customers = DatabaseHelper.GetAllCustomers();
            var orders = DatabaseHelper.GetAllOrders();

            var header = new Label
            {
                Text = "پچھلے 7 دن کی آمدن",
                Font = new Font("Jameel Noori Nastaleeq", 20f, FontStyle.Bold),
                ForeColor = NavyBlue,
                Location = new Point(20, y),
                Size = new Size(fullW, 50),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes
            };
            _scroll.Controls.Add(header);
            y += 55;

            double[] values = new double[7];
            string[] labels = new string[7];
            for (int i = 6; i >= 0; i--)
            {
                var d = DateTime.Today.AddDays(-i);
                string ds = d.ToString("yyyy-MM-dd");
                double inc = customers.Where(c => c.BookingDate.StartsWith(ds)).Sum(c => c.Total)
                           + orders.Where(o => o.OrderDate.StartsWith(ds)).Sum(o => o.Total);
                values[6 - i] = inc;
                labels[6 - i] = d.ToString("dd/MM");
            }

            double maxVal = values.Max() == 0 ? 1 : values.Max();

            int chartH = 320;
            var chartPanel = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(fullW, chartH),
                BackColor = White
            };

            chartPanel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                int pw = chartPanel.Width;
                int ph = chartPanel.Height;
                int pad = 60;
                int barArea = pw - pad * 2;
                int barCount = values.Length;
                int barW = (barArea / barCount) - 15;
                int chartTop = 25;
                int chartBottom = ph - 55;
                int chartHeight = chartBottom - chartTop;

                g.DrawLine(Pens.LightGray, pad, chartTop, pad, chartBottom);
                g.DrawLine(Pens.LightGray, pad, chartBottom, pw - pad, chartBottom);

                for (int i = 1; i <= 5; i++)
                {
                    int lineY = chartBottom - (int)(chartHeight * i / 5.0);
                    g.DrawLine(new Pen(Color.FromArgb(230, 230, 230)), pad, lineY, pw - pad, lineY);
                    double gridVal = maxVal * i / 5.0;
                    g.DrawString($"{gridVal:N0}", new Font("Arial", 9f), Brushes.Gray, 2, lineY - 10);
                }

                for (int i = 0; i < barCount; i++)
                {
                    int barH = (int)(chartHeight * values[i] / maxVal);
                    int bx = pad + i * (barArea / barCount) + 8;
                    int by = chartBottom - barH;

                    var brush = new SolidBrush(NavyBlue);
                    g.FillRectangle(brush, bx, by, barW, barH);

                    if (values[i] > 0)
                        g.DrawString($"{values[i]:N0}", new Font("Arial", 9f, FontStyle.Bold),
                            new SolidBrush(NavyBlue), bx, by - 20);

                    g.DrawString(labels[i], new Font("Arial", 10f, FontStyle.Bold),
                        Brushes.DimGray, bx, chartBottom + 8);
                }
            };

            _scroll.Controls.Add(chartPanel);
            y += chartH + 35;
        }

        // ===========================
        // TABLES
        // ===========================
        private void BuildTables(int fullW, ref int y)
        {
            var customers = DatabaseHelper.GetAllCustomers();
            string today = DateTime.Today.ToString("yyyy-MM-dd");

            var todayCust = customers.Where(c => c.BookingDate.StartsWith(today)).ToList();
            var dueCust = customers.Where(c => c.ReturnDate.StartsWith(today)).ToList();

            AddTableHeader($"👤  آج کے نئے کسٹمر — {todayCust.Count}", NavyBlue, fullW, ref y);
            if (todayCust.Count == 0)
                AddEmptyMsg("آج کوئی نیا کسٹمر نہیں آیا", ref y);
            else
            {
                var g1 = MakeGrid(NavyBlue, fullW, y);
                g1.Columns.Add("ID", "ID");
                g1.Columns.Add("نام", "نام");
                g1.Columns.Add("فون", "فون");
                g1.Columns.Add("واپسی", "واپسی");
                g1.Columns.Add("رقم", "رقم");
                g1.Columns.Add("بقایا", "بقایا");
                foreach (var c in todayCust)
                    g1.Rows.Add(c.Id, c.Name, c.Phone, c.ReturnDate,
                        $"Rs.{c.Total:N0}", $"Rs.{c.Balance:N0}");
                _scroll.Controls.Add(g1);
                y += 250;
            }

            y += 20;

            AddTableHeader($"🚨  آج ڈیلیوری — {dueCust.Count}", Red, fullW, ref y);
            if (dueCust.Count == 0)
                AddEmptyMsg("آج کوئی ڈیلیوری نہیں", ref y);
            else
            {
                var g2 = MakeGrid(Red, fullW, y);
                g2.Columns.Add("ID", "ID");
                g2.Columns.Add("نام", "نام");
                g2.Columns.Add("فون", "فون");
                g2.Columns.Add("رقم", "رقم");
                g2.Columns.Add("بقایا", "بقایا");
                foreach (var c in dueCust)
                    g2.Rows.Add(c.Id, c.Name, c.Phone,
                        $"Rs.{c.Total:N0}", $"Rs.{c.Balance:N0}");
                _scroll.Controls.Add(g2);
                y += 250;
            }

            y += 30;
        }

        private void AddTableHeader(string text, Color color, int fullW, ref int y)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Jameel Noori Nastaleeq", 20f, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(20, y),
                Size = new Size(fullW, 50),
                RightToLeft = RightToLeft.Yes,
                TextAlign = ContentAlignment.MiddleRight
            };
            _scroll.Controls.Add(lbl);
            y += 55;
        }

        private void AddEmptyMsg(string text, ref int y)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Jameel Noori Nastaleeq", 18f),
                ForeColor = Color.Gray,
                Location = new Point(20, y),
                Size = new Size(600, 45),
                RightToLeft = RightToLeft.Yes
            };
            _scroll.Controls.Add(lbl);
            y += 55;
        }

        private DataGridView MakeGrid(Color headerColor, int fullW, int y)
        {
            var grid = new DataGridView
            {
                Location = new Point(20, y),
                Size = new Size(fullW, 220),
                BackgroundColor = White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Jameel Noori Nastaleeq", 16f),
                RightToLeft = RightToLeft.Yes,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(220, 220, 220)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Jameel Noori Nastaleeq", 18f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 50;
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 255);
            grid.RowTemplate.Height = 50;
            return grid;
        }

        private void Reports_Load(object sender, EventArgs e) { }
    }
}