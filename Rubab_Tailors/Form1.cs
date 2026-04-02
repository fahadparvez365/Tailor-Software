using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class Form1 : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Panel mainPanel = null!;
        private Panel gradientPanel = null!;

        public Form1()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
            SetupLoginForm();
        }


        private void SetupLoginForm()
        {
            this.Text = "رباب ٹیلرز - لاگ ان";
            this.Size = new Size(520, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            gradientPanel = new Panel();
            gradientPanel.Size = this.Size;
            gradientPanel.Location = new Point(0, 0);
            gradientPanel.Paint += GradientPanel_Paint;
            this.Controls.Add(gradientPanel);

            Panel topBar = new Panel();
            topBar.Size = new Size(520, 45);
            topBar.Location = new Point(0, 0);
            topBar.BackColor = Color.Transparent;
            gradientPanel.Controls.Add(topBar);

            Button btnClose = new Button();
            btnClose.Text = "✕";
            btnClose.Size = new Size(38, 30);
            btnClose.Location = new Point(8, 7);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.BackColor = Color.FromArgb(220, 53, 69);
            btnClose.ForeColor = Color.White;
            btnClose.Font = new Font("Arial", 11, FontStyle.Bold);
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (object? s, EventArgs e) => Application.Exit();
            topBar.Controls.Add(btnClose);

            Button btnMinimize = new Button();
            btnMinimize.Text = "─";
            btnMinimize.Size = new Size(38, 30);
            btnMinimize.Location = new Point(52, 7);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.BackColor = Color.FromArgb(255, 193, 7);
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Font = new Font("Arial", 11, FontStyle.Bold);
            btnMinimize.Cursor = Cursors.Hand;
            btnMinimize.Click += (object? s, EventArgs e) => this.WindowState = FormWindowState.Minimized;
            topBar.Controls.Add(btnMinimize);

            topBar.MouseDown += (object? s, MouseEventArgs e) => {
                if (e.Button == MouseButtons.Left)
                {
                    topBar.Capture = false;
                    Message m = Message.Create(this.Handle, 0xa1, new IntPtr(2), IntPtr.Zero);
                    this.WndProc(ref m);
                }
            };

            mainPanel = new Panel();
            mainPanel.Size = new Size(440, 640);
            mainPanel.Location = new Point(40, 55);
            mainPanel.BackColor = Color.White;
            mainPanel.Paint += MainPanel_Paint;
            gradientPanel.Controls.Add(mainPanel);

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "رباب ٹیلرز";
            lblTitle.Font = new Font("Jameel Noori Nastaleeq", 52, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(26, 54, 93);
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(420, 135);
            lblTitle.Location = new Point(10, 20);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblTitle);

            // Divider
            Panel divider = new Panel();
            divider.Size = new Size(360, 3);
            divider.Location = new Point(40, 158);
            divider.BackColor = Color.FromArgb(43, 108, 176);
            mainPanel.Controls.Add(divider);

            // Address
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "بٹ چوک المدینہ مسجد کوٹلی آزاد کشمیر";
            lblSubtitle.Font = new Font("Jameel Noori Nastaleeq", 14, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.FromArgb(40, 40, 40);
            lblSubtitle.AutoSize = false;
            lblSubtitle.Size = new Size(420, 55);
            lblSubtitle.Location = new Point(10, 165);
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            mainPanel.Controls.Add(lblSubtitle);

            // Username Label
            Label lblUsername = new Label();
            lblUsername.Text = "صارف نام";
            lblUsername.Font = new Font("Jameel Noori Nastaleeq", 14, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(26, 54, 93);
            lblUsername.AutoSize = false;
            lblUsername.Size = new Size(380, 38);
            lblUsername.Location = new Point(30, 238);
            lblUsername.TextAlign = ContentAlignment.MiddleRight;
            mainPanel.Controls.Add(lblUsername);

            // Username Input
            txtUsername = new TextBox();
            txtUsername.Size = new Size(380, 55);
            txtUsername.Location = new Point(30, 278);
            txtUsername.Font = new Font("Jameel Noori Nastaleeq", 15, FontStyle.Bold);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.BackColor = Color.FromArgb(240, 244, 255);
            txtUsername.RightToLeft = RightToLeft.Yes;
            txtUsername.ForeColor = Color.FromArgb(26, 54, 93);
            mainPanel.Controls.Add(txtUsername);

            // Password Label
            Label lblPassword = new Label();
            lblPassword.Text = "پاس ورڈ";
            lblPassword.Font = new Font("Jameel Noori Nastaleeq", 14, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(26, 54, 93);
            lblPassword.AutoSize = false;
            lblPassword.Size = new Size(380, 38);
            lblPassword.Location = new Point(30, 350);
            lblPassword.TextAlign = ContentAlignment.MiddleRight;
            mainPanel.Controls.Add(lblPassword);

            // Password Input
            txtPassword = new TextBox();
            txtPassword.Size = new Size(380, 55);
            txtPassword.Location = new Point(30, 390);
            txtPassword.Font = new Font("Jameel Noori Nastaleeq", 15);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.BackColor = Color.FromArgb(240, 244, 255);
            txtPassword.PasswordChar = '●';
            txtPassword.RightToLeft = RightToLeft.Yes;
            txtPassword.ForeColor = Color.FromArgb(26, 54, 93);
            mainPanel.Controls.Add(txtPassword);

            // Login Button
            btnLogin = new Button();
            btnLogin.Text = "لاگ ان کریں";
            btnLogin.Size = new Size(380, 70);
            btnLogin.Location = new Point(30, 500);
            btnLogin.Font = new Font("Jameel Noori Nastaleeq", 18, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(26, 54, 93);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += BtnLogin_Click;
            btnLogin.MouseEnter += (object? s, EventArgs e) => btnLogin.BackColor = Color.FromArgb(43, 108, 176);
            btnLogin.MouseLeave += (object? s, EventArgs e) => btnLogin.BackColor = Color.FromArgb(26, 54, 93);
            mainPanel.Controls.Add(btnLogin);
        }

        private void GradientPanel_Paint(object? sender, PaintEventArgs e)
        {
            LinearGradientBrush brush = new LinearGradientBrush(
                gradientPanel.ClientRectangle,
                Color.FromArgb(102, 126, 234),
                Color.FromArgb(118, 75, 162),
                LinearGradientMode.ForwardDiagonal
            );
            e.Graphics.FillRectangle(brush, gradientPanel.ClientRectangle);
        }

        private void MainPanel_Paint(object? sender, PaintEventArgs e)
        {
            GraphicsPath path = new GraphicsPath();
            int radius = 25;
            Rectangle rect = mainPanel.ClientRectangle;
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            mainPanel.Region = new Region(path);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            string savedUser = Settings.GetUsername();
            string savedPass = Settings.GetPassword();

            if (username == savedUser && password == savedPass)
            {
                Dashboard dash = new Dashboard();
                dash.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("غلط صارف نام یا پاس ورڈ!", "خرابی",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Application.Exit();
            base.OnFormClosing(e);
        }
    }
}