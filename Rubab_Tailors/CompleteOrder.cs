using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class CompleteOrder : Form
    {
        public CompleteOrder()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
        }

        private void CompleteOrder_Load(object sender, EventArgs e)
        {
            LoadCustomers("");
        }

        private void LoadCustomers(string search)
        {
            lstResults.Rows.Clear();

            var customers = DatabaseHelper.GetAllCustomers();

            foreach (var c in customers)
            {
                bool match = string.IsNullOrEmpty(search) ||
                             c.Name.ToLower().Contains(search) ||
                             c.Phone.Contains(search) ||
                             c.Id.ToString().Contains(search);

                if (match)
                {
                    lstResults.Rows.Add(c.Id, c.Name, c.Phone, "");
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers(txtSearch.Text.Trim().ToLower());
        }
        private void lstResults_SelectionChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in lstResults.Rows)
                row.Cells["colSelect"].Value = "";

            if (lstResults.SelectedRows.Count > 0)
                lstResults.SelectedRows[0].Cells["colSelect"].Value = "✔";
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (lstResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pehle koi customer select karein.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedId = Convert.ToInt32(lstResults.SelectedRows[0].Cells["colId"].Value);

            // Pura customer data lo
            var allCustomers = DatabaseHelper.GetAllCustomers();
            var customer = allCustomers.Find(c => c.Id == selectedId);

            if (customer == null)
            {
                MessageBox.Show("Customer nahi mila.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"کیا آپ '{customer.Name}' کا آرڈر مکمل کرنا چاہتے ہیں؟\nیہ کسٹمر لسٹ سے ہٹا دیا جائے گا۔",
                "تصدیق کریں", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                DatabaseHelper.CompleteOrder(customer);
                MessageBox.Show("Order mukammal ho gaya! ✅", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCustomers(""); // List refresh karo
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}