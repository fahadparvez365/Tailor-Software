using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class ReceiptPreview : Form
    {
        private string _name, _phone, _booking, _wapsi;
        private int _suits, _id;
        private double _total, _received, _balance;
        private string _lambai, _bazu, _tera, _gala, _chati, _kamar;
        private string _shalwar, _poncha, _pajama;
        private string _ghera, _collar, _silai, _frontPocket, _shalwarPocket, _button;

        public ReceiptPreview(
            int id, string name, string phone, string booking, string wapsi,
            int suits, double total, double received, double balance,
            string lambai, string bazu, string tera, string gala, string chati, string kamar,
            string shalwar, string poncha, string pajama,
            string ghera, string collar, string silai, string frontPocket,
            string shalwarPocket, string button)
        {
            _id = id; _name = name; _phone = phone;
            _booking = booking; _wapsi = wapsi; _suits = suits;
            _total = total; _received = received; _balance = balance;
            _lambai = lambai; _bazu = bazu; _tera = tera; _gala = gala;
            _chati = chati; _kamar = kamar; _shalwar = shalwar;
            _poncha = poncha; _pajama = pajama; _ghera = ghera;
            _collar = collar; _silai = silai; _frontPocket = frontPocket;
            _shalwarPocket = shalwarPocket; _button = button;

            InitializeComponent();
            BuildUI();
        }

        private Panel _paper;
        private int _py = 0;
        private const int PW = 460;

        private void BuildUI()
        {
            this.Text = "رسید پریویو — رباب ٹیلرز";
            this.Size = new Size(520, 700);
            this.MinimumSize = new Size(520, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(15, 40, 80);
            this.FormBorderStyle = FormBorderStyle.Sizable;

            // ── Main layout: receipt upar, buttons neeche fixed ──
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                BackColor = Color.FromArgb(15, 40, 80),
                Padding = new Padding(10, 10, 10, 10)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // receipt scroll
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 148F)); // buttons fixed

            // ── Receipt scroll area ──
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(15, 40, 80)
            };

            _paper = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(PW, 3000),
                BackColor = Color.White
            };

            _py = 15;
            BuildReceipt();
            _paper.Size = new Size(PW, _py + 30);

            scroll.Controls.Add(_paper);
            mainLayout.Controls.Add(scroll, 0, 0);

            // ── Buttons panel — fixed neeche ──
            var btnPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 40, 80),
                Padding = new Padding(0, 8, 0, 0)
            };

            var btnPrint = new Button
            {
                Text = "🖨  پرنٹ کریں",
                Size = new Size(228, 60),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(26, 54, 93),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Jameel Noori Nastaleeq", 17f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;

            var btnSave = new Button
            {
                Text = "💾  محفوظ کریں",
                Size = new Size(228, 60),
                Location = new Point(234, 0),
                BackColor = Color.FromArgb(56, 161, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Jameel Noori Nastaleeq", 17f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            var btnWhatsApp = new Button
            {
                Text = "📲  واٹس ایپ بھیجیں",
                Size = new Size(228, 60),
                Location = new Point(0, 68),
                BackColor = Color.FromArgb(37, 211, 102),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Jameel Noori Nastaleeq", 17f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnWhatsApp.FlatAppearance.BorderSize = 0;
            btnWhatsApp.Click += BtnWhatsApp_Click;

            var btnClose = new Button
            {
                Text = "✕  بند کریں",
                Size = new Size(228, 60),
                Location = new Point(234, 68),
                BackColor = Color.FromArgb(229, 62, 62),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Jameel Noori Nastaleeq", 17f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            btnPanel.Controls.Add(btnPrint);
            btnPanel.Controls.Add(btnSave);
            btnPanel.Controls.Add(btnWhatsApp);
            btnPanel.Controls.Add(btnClose);

            mainLayout.Controls.Add(btnPanel, 0, 1);
            this.Controls.Add(mainLayout);
        }

        private void BuildReceipt()
        {
            Add(_paper, "رباب ٹیلرز", 26f, FontStyle.Bold, Color.Black, ContentAlignment.MiddleCenter, PW, ref _py, 70);
            Add(_paper, "بٹ چوک، المدینہ مسجد، کوٹلی آزاد کشمیر", 13f, FontStyle.Regular, Color.Gray, ContentAlignment.MiddleCenter, PW, ref _py, 28);
            Add(_paper, "03045952882", 13f, FontStyle.Regular, Color.Gray, ContentAlignment.MiddleCenter, PW, ref _py, 30);

            HLine(Color.FromArgb(26, 54, 93), 3); _py += 5;
            SideBySide($"# {_id:D4}", DateTime.Now.ToString("dd/MM/yyyy"),
                new Font("Arial", 12f, FontStyle.Bold), Color.Gray); _py += 8;
            HLine(Color.FromArgb(200, 200, 200), 1); _py += 10;

            SecHeader("کسٹمر معلومات");
            Row("نام", _name);
            Row("فون نمبر", _phone);
            Row("آرڈر تاریخ", _booking);
            Row("ڈیلیوری تاریخ", _wapsi);
            Row("سوٹ", _suits.ToString());
            _py += 8;

            SecHeader("ناپ — انچ میں");
            Row("قمیض لمبائی", _lambai);
            Row("بازو", _bazu);
            Row("تیرہ", _tera);
            Row("گلا", _gala);
            Row("چھاتی", _chati);
            Row("کمر", _kamar);
            Row("شلوار", _shalwar);
            Row("پونچہ", _poncha);
            Row("پاجامہ", _pajama);
            _py += 8;

            SecHeader("اسٹائل");
            Row("گیرہ", _ghera);
            Row("کالر / بین", _collar);
            Row("سلائی", _silai);
            Row("سامنے جیب", _frontPocket);
            Row("شلوار پاکٹ", _shalwarPocket);
            Row("بٹن", _button);
            _py += 8;

            SecHeader("ادائیگی");
            PayRow("کل رقم", $"Rs. {_total:N0}", Color.FromArgb(26, 54, 93), true);
            PayRow("ادا شدہ", $"Rs. {_received:N0}", Color.Black, false);
            PayRow("بقایا", _balance > 0 ? $"Rs. {_balance:N0}" : "Rs. 0  ✓",
                _balance > 0 ? Color.FromArgb(200, 40, 40) : Color.FromArgb(0, 140, 0), true);
            _py += 12;

            HLine(Color.FromArgb(26, 54, 93), 3); _py += 8;
            string stText = _balance <= 0 ? "✅  مکمل — شکریہ!" : "⏳  بقایا رقم ادا کریں";
            Color stColor = _balance <= 0 ? Color.FromArgb(0, 140, 0) : Color.FromArgb(200, 40, 40);
            Add(_paper, stText, 20f, FontStyle.Bold, stColor, ContentAlignment.MiddleCenter, PW, ref _py, 46);
            HLine(Color.FromArgb(26, 54, 93), 3); _py += 12;

            Add(_paper, "شکریہ! دوبارہ تشریف لائیں 🙏", 13f, FontStyle.Regular, Color.Gray, ContentAlignment.MiddleCenter, PW, ref _py, 30);
            Add(_paper, "رباب ٹیلرز — 03045952882", 13f, FontStyle.Regular, Color.Gray, ContentAlignment.MiddleCenter, PW, ref _py, 35);
        }

        private void Add(Panel p, string text, float fs, FontStyle style, Color color,
            ContentAlignment align, int pw, ref int y, int h)
        {
            var l = new Label
            {
                Text = text,
                Font = new Font("Jameel Noori Nastaleeq", fs, style),
                ForeColor = color,
                TextAlign = align,
                Location = new Point(0, y),
                Size = new Size(pw, h),
                RightToLeft = RightToLeft.Yes
            };
            p.Controls.Add(l);
            y += h;
        }

        private void HLine(Color color, int height)
        {
            var line = new Panel
            {
                Location = new Point(15, _py),
                Size = new Size(PW - 30, height),
                BackColor = color
            };
            _paper.Controls.Add(line);
            _py += height;
        }

        private void SecHeader(string title)
        {
            var sec = new Panel
            {
                Location = new Point(15, _py),
                Size = new Size(PW - 30, 42),
                BackColor = Color.FromArgb(26, 54, 93)
            };
            var lbl = new Label
            {
                Text = title,
                Font = new Font("Jameel Noori Nastaleeq", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes
            };
            sec.Controls.Add(lbl);
            _paper.Controls.Add(sec);
            _py += 50;
        }

        private void Row(string label, string value)
        {
            int rowH = 44;
            int pad = 15;
            int innerW = PW - (pad * 2);
            int halfW = innerW / 2;

            var lLabel = new Label
            {
                Text = label + " :",
                Font = new Font("Jameel Noori Nastaleeq", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 60, 60),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(pad + halfW, _py),
                Size = new Size(halfW, rowH),
                RightToLeft = RightToLeft.Yes
            };

            var lVal = new Label
            {
                Text = value,
                Font = new Font("Jameel Noori Nastaleeq", 16f, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(pad, _py),
                Size = new Size(halfW, rowH)
            };

            var div = new Panel
            {
                Location = new Point(pad, _py + rowH),
                Size = new Size(innerW, 1),
                BackColor = Color.FromArgb(220, 220, 220)
            };

            _paper.Controls.Add(lLabel);
            _paper.Controls.Add(lVal);
            _paper.Controls.Add(div);
            _py += rowH + 2;
        }

        private void PayRow(string label, string value, Color valColor, bool bold)
        {
            int rowH = 46;
            int pad = 15;
            int innerW = PW - (pad * 2);
            int halfW = innerW / 2;

            var bg = new Panel
            {
                Location = new Point(pad, _py),
                Size = new Size(innerW, rowH),
                BackColor = bold ? Color.FromArgb(235, 242, 255) : Color.White
            };

            var lLabel = new Label
            {
                Text = label + " :",
                Font = new Font("Jameel Noori Nastaleeq", 15f, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(halfW, 0),
                Size = new Size(halfW, rowH),
                RightToLeft = RightToLeft.Yes
            };

            var lVal = new Label
            {
                Text = value,
                Font = new Font("Arial", bold ? 17f : 15f, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = valColor,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(0, 0),
                Size = new Size(halfW, rowH)
            };

            bg.Controls.Add(lLabel);
            bg.Controls.Add(lVal);
            _paper.Controls.Add(bg);

            var div = new Panel
            {
                Location = new Point(pad, _py + rowH),
                Size = new Size(innerW, 1),
                BackColor = Color.FromArgb(200, 200, 200)
            };
            _paper.Controls.Add(div);
            _py += rowH + 3;
        }

        private void SideBySide(string left, string right, Font f, Color color)
        {
            int pad = 15;
            int innerW = PW - (pad * 2);

            var lLeft = new Label
            {
                Text = left,
                Font = f,
                ForeColor = color,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(pad, _py),
                Size = new Size(innerW / 2, 26)
            };
            var lRight = new Label
            {
                Text = right,
                Font = f,
                ForeColor = color,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(pad + innerW / 2, _py),
                Size = new Size(innerW / 2, 26)
            };
            _paper.Controls.Add(lLeft);
            _paper.Controls.Add(lRight);
            _py += 28;
        }

        private string SaveReceiptToTemp()
        {
            int w = _paper.Width;
            int h = _paper.Height;
            var bmp = new Bitmap(w, h);
            _paper.DrawToBitmap(bmp, new Rectangle(0, 0, w, h));
            string path = Path.Combine(
                Path.GetTempPath(),
                $"Receipt_{_name}_{DateTime.Now:ddMMyyyy_HHmmss}.png");
            bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            return path;
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            var printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Custom", 220, 1800);
            printDoc.DefaultPageSettings.Margins = new Margins(5, 5, 5, 5);
            printDoc.PrintPage += (s, ev) =>
            {
                DrawForPrint(ev.Graphics, 210);
                ev.HasMorePages = false;
            };
            var pd = new PrintDialog { Document = printDoc };
            if (pd.ShowDialog() == DialogResult.OK)
            {
                printDoc.Print();
                MessageBox.Show("رسید پرنٹ ہو گئی! ✅", "کامیاب",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Title = "رسید محفوظ کریں",
                Filter = "PNG Image|*.png|JPEG Image|*.jpg",
                FileName = $"Receipt_{_name}_{DateTime.Now:ddMMyyyy}"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                int w = _paper.Width;
                int h = _paper.Height;
                var bmp = new Bitmap(w, h);
                _paper.DrawToBitmap(bmp, new Rectangle(0, 0, w, h));
                if (sfd.FileName.EndsWith(".jpg"))
                    bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                else
                    bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                MessageBox.Show("رسید محفوظ ہو گئی! ✅", "کامیاب",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnWhatsApp_Click(object sender, EventArgs e)
        {
            string imagePath = SaveReceiptToTemp();
            string phone = _phone.Trim().Replace(" ", "").Replace("-", "");
            if (phone.StartsWith("0"))
                phone = "92" + phone.Substring(1);

            string message = Uri.EscapeDataString(
                $"*رباب ٹیلرز*\n" +
                $"بٹ چوک، المدینہ مسجد، کوٹلی آزاد کشمیر\n" +
                $"📞 03045952882\n\n" +
                $"━━━━━━━━━━━━━━━\n" +
                $"🧾 *رسید نمبر:* #{_id:D4}\n" +
                $"📅 *تاریخ:* {DateTime.Now:dd/MM/yyyy}\n" +
                $"━━━━━━━━━━━━━━━\n\n" +
                $"👤 *کسٹمر معلومات*\n" +
                $"نام: {_name}\nفون: {_phone}\n" +
                $"آرڈر تاریخ: {_booking}\nڈیلیوری تاریخ: {_wapsi}\n" +
                $"سوٹ: {_suits}\n\n" +
                $"━━━━━━━━━━━━━━━\n" +
                $"📐 *ناپ (انچ میں)*\n" +
                $"قمیض لمبائی: {_lambai} | بازو: {_bazu}\n" +
                $"تیرہ: {_tera} | گلا: {_gala}\n" +
                $"چھاتی: {_chati} | کمر: {_kamar}\n" +
                $"شلوار: {_shalwar} | پونچہ: {_poncha}\n" +
                $"پاجامہ: {_pajama}\n\n" +
                $"━━━━━━━━━━━━━━━\n" +
                $"✂️ *اسٹائل*\n" +
                $"گیرہ: {_ghera} | کالر: {_collar}\n" +
                $"سلائی: {_silai} | بٹن: {_button}\n" +
                $"سامنے جیب: {_frontPocket} | شلوار پاکٹ: {_shalwarPocket}\n\n" +
                $"━━━━━━━━━━━━━━━\n" +
                $"💰 *حساب*\n" +
                $"کل رقم: *Rs. {_total:N0}*\n" +
                $"ادا شدہ: Rs. {_received:N0}\n" +
                $"بقایا: *Rs. {_balance:N0}*\n\n" +
                $"━━━━━━━━━━━━━━━\n" +
                (_balance <= 0 ? "✅ *مکمل ادائیگی — شکریہ!*" : "⏳ *بقایا رقم جلد ادا کریں*") + "\n\n" +
                $"شکریہ! دوبارہ تشریف لائیں 🙏");

            Clipboard.SetText(imagePath);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = $"https://wa.me/{phone}?text={message}",
                UseShellExecute = true
            });

            MessageBox.Show(
                $"واٹس ایپ کھل رہا ہے۔\n\nرسید کی تصویر یہاں محفوظ ہے:\n{imagePath}\n\n" +
                $"تصویر کا راستہ کلپ بورڈ میں کاپی ہو گیا ہے۔",
                "واٹس ایپ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DrawForPrint(Graphics g, int pw)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Font fT = new Font("Jameel Noori Nastaleeq", 13f, FontStyle.Bold);
            Font fA = new Font("Jameel Noori Nastaleeq", 8f);
            Font fS = new Font("Jameel Noori Nastaleeq", 9f, FontStyle.Bold);
            Font fL = new Font("Jameel Noori Nastaleeq", 8f, FontStyle.Bold);
            Font fV = new Font("Jameel Noori Nastaleeq", 9f, FontStyle.Bold);
            Font fM = new Font("Arial", 9f, FontStyle.Bold);
            Font fSt = new Font("Jameel Noori Nastaleeq", 10f, FontStyle.Bold);
            Brush bK = Brushes.Black;
            Brush bG = new SolidBrush(Color.FromArgb(110, 110, 110));
            Brush bW = Brushes.White;
            Brush bN = new SolidBrush(Color.FromArgb(26, 54, 93));
            Brush bR = new SolidBrush(Color.FromArgb(200, 40, 40));
            Brush bGr = new SolidBrush(Color.FromArgb(0, 140, 0));
            int x = 5, y = 5, w = pw - 10;
            StringFormat sfC = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat sfR = new StringFormat { Alignment = StringAlignment.Far };
            StringFormat sfL = new StringFormat { Alignment = StringAlignment.Near };

            g.DrawString("رباب ٹیلرز", fT, bK, new RectangleF(x, y, w, 22), sfC); y += 22;
            g.DrawString("بٹ چوک، المدینہ مسجد، کوٹلی", fA, bG, new RectangleF(x, y, w, 14), sfC); y += 13;
            g.DrawString("03045952882", fA, bG, new RectangleF(x, y, w, 14), sfC); y += 14;
            g.FillRectangle(bN, x, y, w, 2); y += 6;
            g.DrawString($"#{_id:D4}", new Font("Arial", 10f, FontStyle.Bold), bG, x, y);
            g.DrawString(DateTime.Now.ToString("dd/MM/yy"), new Font("Arial", 10f, FontStyle.Bold), bG,
                new RectangleF(x, y, w, 16), sfR); y += 20;
            g.DrawLine(new Pen(Color.FromArgb(200, 200, 200), 0.5f), x, y, x + w, y); y += 5;

            void PS(string t)
            {
                g.FillRectangle(bN, x, y, w, 18);
                g.DrawString(t, fS, bW, new RectangleF(x, y + 1, w, 16), sfC);
                y += 22;
            }
            void PR(string lbl, string val)
            {
                int hw = w / 2;
                g.DrawString(lbl + " :", fL, bG, new RectangleF(x + hw, y, hw, 16), sfR);
                g.DrawString(val, fV, bK, new RectangleF(x, y, hw, 16), sfL);
                y += 16;
                g.DrawLine(new Pen(Color.FromArgb(220, 220, 220), 0.5f), x, y, x + w, y);
                y += 3;
            }

            PS("کسٹمر معلومات");
            PR("نام", _name); PR("فون", _phone);
            PR("آرڈر تاریخ", _booking); PR("ڈیلیوری", _wapsi);
            PR("سوٹ", _suits.ToString()); y += 4;

            PS("ناپ — انچ");
            PR("قمیض لمبائی", _lambai); PR("بازو", _bazu);
            PR("تیرہ", _tera); PR("گلا", _gala);
            PR("چھاتی", _chati); PR("کمر", _kamar);
            PR("شلوار", _shalwar); PR("پونچہ", _poncha);
            PR("پاجامہ", _pajama); y += 4;

            PS("اسٹائل");
            PR("گیرہ", _ghera); PR("کالر", _collar);
            PR("سلائی", _silai); PR("سامنے جیب", _frontPocket);
            PR("شلوار پاکٹ", _shalwarPocket); PR("بٹن", _button); y += 4;

            PS("ادائیگی");
            int hw2 = w / 2;
            g.DrawString("کل رقم :", fL, bG, new RectangleF(x + hw2, y, hw2, 16), sfR);
            g.DrawString($"Rs.{_total:N0}", fM, bK, new RectangleF(x, y, hw2, 16), sfL); y += 18;
            g.DrawString("ادا شدہ :", fL, bG, new RectangleF(x + hw2, y, hw2, 16), sfR);
            g.DrawString($"Rs.{_received:N0}", fM, bK, new RectangleF(x, y, hw2, 16), sfL); y += 18;
            Brush bBal = _balance > 0 ? bR : bGr;
            g.DrawString("بقایا :", fL, bG, new RectangleF(x + hw2, y, hw2, 16), sfR);
            g.DrawString(_balance > 0 ? $"Rs.{_balance:N0}" : "Rs.0 ✓", fM, bBal,
                new RectangleF(x, y, hw2, 16), sfL); y += 22;

            g.FillRectangle(bN, x, y, w, 2); y += 5;
            string st = _balance <= 0 ? "مکمل ✅" : "بقایا ادا کریں ⏳";
            Brush sb = _balance <= 0 ? bGr : bR;
            g.DrawString(st, fSt, sb, new RectangleF(x, y, w, 18), sfC); y += 20;
            g.FillRectangle(bN, x, y, w, 2); y += 6;
            g.DrawString("شکریہ! دوبارہ تشریف لائیں", fA, bG, new RectangleF(x, y, w, 14), sfC);
        }

        private void ReceiptPreview_Load(object sender, EventArgs e) { }
    }
}