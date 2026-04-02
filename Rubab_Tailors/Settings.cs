using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class Settings : Form
    {
        private static string PassFile = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "pass.dat");
        private static string UserFile = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "user.dat");

        public static string GetPassword()
        {
            if (File.Exists(PassFile))
                return File.ReadAllText(PassFile).Trim();
            return "1234";
        }

        public static string GetUsername()
        {
            if (File.Exists(UserFile))
                return File.ReadAllText(UserFile).Trim();
            return "admin";
        }

        public Settings()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "ترتیبات — رباب ٹیلرز";
            this.Size = new Size(480, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(26, 54, 93)
            };
            var lblTitle = new Label
            {
                Text = "ترتیبات",
                Font = new Font("Jameel Noori Nastaleeq", 22f, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.Yes
            };
            header.Controls.Add(lblTitle);
            this.Controls.Add(header);

            // Username label
            var lblUser = new Label
            {
                Text = "صارف نام",
                Font = new Font("Jameel Noori Nastaleeq", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 54, 93),
                Location = new Point(20, 85),
                Size = new Size(430, 36),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes
            };

            // Username textbox
            var txtUser = new TextBox
            {
                Location = new Point(20, 125),
                Size = new Size(430, 48),
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 244, 255),
                TextAlign = HorizontalAlignment.Right,
                Text = GetUsername()
            };

            // Password label
            var lblPass = new Label
            {
                Text = "پاس ورڈ",
                Font = new Font("Jameel Noori Nastaleeq", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(26, 54, 93),
                Location = new Point(20, 190),
                Size = new Size(430, 36),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes
            };

            // Password textbox
            var txtPass = new TextBox
            {
                Location = new Point(20, 230),
                Size = new Size(430, 48),
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(240, 244, 255),
                TextAlign = HorizontalAlignment.Right,
                PasswordChar = '●'
            };

            // Save button
            var btnSave = new Button
            {
                Text = "✔  محفوظ کریں",
                Size = new Size(430, 62),
                Location = new Point(20, 300),
                BackColor = Color.FromArgb(56, 161, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Jameel Noori Nastaleeq", 18f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                string newUser = txtUser.Text.Trim();
                string newPass = txtPass.Text.Trim();

                if (string.IsNullOrEmpty(newUser))
                {
                    MessageBox.Show("صارف نام خالی نہیں ہو سکتا!", "خرابی",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(newPass))
                {
                    MessageBox.Show("پاس ورڈ خالی نہیں ہو سکتا!", "خرابی",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                File.WriteAllText(UserFile, newUser);
                File.WriteAllText(PassFile, newPass);

                MessageBox.Show("کامیابی سے محفوظ ہو گیا! ✅", "کامیاب",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtPass.Text = "";
            };

            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnSave);
        }
    }
}