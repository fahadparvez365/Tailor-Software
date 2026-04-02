using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class PrintReceipt : Form
    {
        private string _selectedSource = "";
        private int _selectedId = -1;

        public PrintReceipt()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
        }

        private void PrintReceipt_Load(object sender, EventArgs e)
        {
            LoadAll("");
        }

        private void LoadAll(string search)
        {
            lstResults.Rows.Clear();

            var customers = DatabaseHelper.GetAllCustomers();
            foreach (var c in customers)
            {
                bool match = string.IsNullOrEmpty(search) ||
                             c.Name.ToLower().Contains(search) ||
                             c.Phone.Contains(search);
                if (match)
                {
                    lstResults.Rows.Add(c.Id, c.Name, c.Phone, "");
                    lstResults.Rows[lstResults.Rows.Count - 1].Tag = "pending";
                }
            }

            var orders = DatabaseHelper.GetAllOrders();
            foreach (var o in orders)
            {
                bool match = string.IsNullOrEmpty(search) ||
                             o.CustomerName.ToLower().Contains(search) ||
                             o.Phone.Contains(search);
                if (match)
                {
                    lstResults.Rows.Add(o.Id, o.CustomerName, o.Phone, "");
                    lstResults.Rows[lstResults.Rows.Count - 1].Tag = "completed";
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadAll(txtSearch.Text.Trim().ToLower());
        }

        private void lstResults_SelectionChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in lstResults.Rows)
                row.Cells["colSelect"].Value = "";

            if (lstResults.SelectedRows.Count > 0)
            {
                var selectedRow = lstResults.SelectedRows[0];
                selectedRow.Cells["colSelect"].Value = "✔";
                _selectedId = Convert.ToInt32(selectedRow.Cells["colId"].Value);
                _selectedSource = selectedRow.Tag?.ToString() ?? "";
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_selectedId == -1 || string.IsNullOrEmpty(_selectedSource))
            {
                MessageBox.Show("پہلے کوئی کسٹمر منتخب کریں۔", "خبردار",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = "", phone = "", booking = "", wapsi = "";
            int suits = 0;
            double total = 0, received = 0, balance = 0;
            string lambai = "", bazu = "", tera = "", gala = "", chati = "", kamar = "";
            string shalwar = "", poncha = "", pajama = "";
            string ghera = "", collar = "", silai = "", frontPocket = "", shalwarPocket = "", button = "";

            if (_selectedSource == "pending")
            {
                var customers = DatabaseHelper.GetAllCustomers();
                var c = customers.Find(x => x.Id == _selectedId);
                if (c == null) return;
                name = c.Name; phone = c.Phone;
                booking = c.BookingDate; wapsi = c.ReturnDate;
                suits = c.Suits; total = c.Total;
                received = c.Received; balance = c.Balance;
                lambai = c.Lambai; bazu = c.Bazu; tera = c.Tera;
                gala = c.Gala; chati = c.Chati; kamar = c.Kamar;
                shalwar = c.Shalwar; poncha = c.Poncha; pajama = c.Pajama;
                ghera = c.Ghera; collar = c.Collar; silai = c.Silai;
                frontPocket = c.FrontPocket; shalwarPocket = c.ShalwarPocket; button = c.Button;
            }
            else
            {
                var orders = DatabaseHelper.GetAllOrders();
                var o = orders.Find(x => x.Id == _selectedId);
                if (o == null) return;
                name = o.CustomerName; phone = o.Phone;
                booking = o.OrderDate; wapsi = o.DeliveryDate;
                suits = o.Suits; total = o.Total;
                received = o.Received; balance = o.Balance;
                lambai = o.Lambai; bazu = o.Bazu; tera = o.Tera;
                gala = o.Gala; chati = o.Chati; kamar = o.Kamar;
                shalwar = o.Shalwar; poncha = o.Poncha; pajama = o.Pajama;
                ghera = o.Ghera; collar = o.Collar; silai = o.Silai;
                frontPocket = o.FrontPocket; shalwarPocket = o.ShalwarPocket; button = o.Button;
            }

            // ReceiptPreview window kholo
            var preview = new ReceiptPreview(
                _selectedId, name, phone, booking, wapsi,
                suits, total, received, balance,
                lambai, bazu, tera, gala, chati, kamar,
                shalwar, poncha, pajama,
                ghera, collar, silai, frontPocket, shalwarPocket, button
            );
            preview.ShowDialog();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}