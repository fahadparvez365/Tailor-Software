using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class Customers : Form
    {
        public Customers()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
            this.WindowState = FormWindowState.Maximized;
        }


        private void Customers_Load(object sender, EventArgs e)
        {
            // Delete column style
            customersTable.Columns["colAction"].DefaultCellStyle.BackColor = Color.FromArgb(229, 62, 62);
            customersTable.Columns["colAction"].DefaultCellStyle.ForeColor = Color.White;
            customersTable.Columns["colAction"].DefaultCellStyle.Font = new Font("Jameel Noori Nastaleeq", 20, FontStyle.Bold);
            customersTable.Columns["colAction"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            customersTable.Columns["colAction"].Width = 200;

            customersTable.CellMouseEnter += (s, ev) => {
                if (ev.ColumnIndex == customersTable.Columns["colAction"].Index && ev.RowIndex >= 0)
                    customersTable.Cursor = Cursors.Hand;
                else
                    customersTable.Cursor = Cursors.Default;
            };

            // AlternatingRows ka delete column bhi red rakho
            customersTable.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);


            customersTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 54, 93);
            customersTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            customersTable.DefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
            customersTable.RowTemplate.Height = 55;
            customersTable.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // Column widths
            customersTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            customersTable.Columns[0].Width = 80;   // ID
            customersTable.Columns[1].Width = 250;  // کسٹمر نام
            customersTable.Columns[2].Width = 180;  // فون نمبر
            customersTable.Columns[3].Width = 80;   // سوٹ
            customersTable.Columns[4].Width = 180;  // آرڈر تاریخ
            customersTable.Columns[5].Width = 180;  // ڈیلیوری تاریخ
            customersTable.Columns[6].Width = 120;  // قمیض لمبائی
            customersTable.Columns[7].Width = 100;  // بازو
            customersTable.Columns[8].Width = 100;  // تیرہ
            customersTable.Columns[9].Width = 100;  // گلا
            customersTable.Columns[10].Width = 100; // چھاتی
            customersTable.Columns[11].Width = 100; // کمر
            customersTable.Columns[12].Width = 100; // شلوار
            customersTable.Columns[13].Width = 100; // پونچہ
            customersTable.Columns[14].Width = 100; // پاجامہ
            customersTable.Columns[15].Width = 110; // گیرہ
            customersTable.Columns[16].Width = 120; // کالر/بین
            customersTable.Columns[17].Width = 100; // سلائی
            customersTable.Columns[18].Width = 130; // سامنے جیب
            customersTable.Columns[19].Width = 130; // شلوار پاکٹ
            customersTable.Columns[20].Width = 100; // بٹن
            customersTable.Columns[21].Width = 120; // کل رقم
            customersTable.Columns[22].Width = 120; // ادائیگی
            customersTable.Columns[23].Width = 120; // بقایا
            customersTable.Columns[24].Width = 200; // نوٹ
            customersTable.Columns[25].Width = 200; // کارروائی

            // Database se data load karo
            LoadCustomers();
            // Force delete column red on every row
            customersTable.CellFormatting += (s, ev) => {
                if (ev.ColumnIndex == customersTable.Columns["colAction"].Index && ev.RowIndex >= 0)
                {
                    ev.CellStyle.BackColor = Color.FromArgb(229, 62, 62);
                    ev.CellStyle.ForeColor = Color.White;
                    ev.CellStyle.Font = new Font("Jameel Noori Nastaleeq", 20, FontStyle.Bold);
                }
            };
        }

        private void LoadCustomers()
        {
            customersTable.Rows.Clear();
            var customers = DatabaseHelper.GetAllCustomers();
            foreach (var c in customers)
            {
                customersTable.Rows.Add(
                    c.Id, c.Name, c.Phone, c.Suits,
                    c.BookingDate, c.ReturnDate,
                    c.Lambai, c.Bazu, c.Tera, c.Gala, c.Chati,
                    c.Kamar, c.Shalwar, c.Poncha, c.Pajama,
                    c.Ghera, c.Collar, c.Silai, c.FrontPocket,
                    c.ShalwarPocket, c.Button, c.Total, c.Received, c.Balance,
                    c.Note, "✘"
                );
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();

            customersTable.Rows.Clear();
            var customers = DatabaseHelper.GetAllCustomers();

            foreach (var c in customers)
            {
                if (string.IsNullOrEmpty(search) ||
                    c.Name.ToLower().Contains(search) ||
                    c.Phone.ToLower().Contains(search))
                {
                    customersTable.Rows.Add(
                        c.Id, c.Name, c.Phone, c.Suits,
                        c.BookingDate, c.ReturnDate,
                        c.Lambai, c.Bazu, c.Tera, c.Gala, c.Chati,
                        c.Kamar, c.Shalwar, c.Poncha, c.Pajama,
                        c.Ghera, c.Collar, c.Silai, c.FrontPocket,
                        c.ShalwarPocket, c.Button, c.Total, c.Received, c.Balance,
                        c.Note, "🗑"
                    );
                }
            }
        }

        private void customersTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == customersTable.Columns["colAction"].Index)
            {
                string name = customersTable.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "";
                int id = Convert.ToInt32(customersTable.Rows[e.RowIndex].Cells[0].Value);

                var result = MessageBox.Show(
                    $"کیا آپ '{name}' کو حذف کرنا چاہتے ہیں؟",
                    "حذف کریں",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteCustomer(id);
                    LoadCustomers();
                    MessageBox.Show("کسٹمر حذف ہو گیا! ✅", "کامیاب");
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
