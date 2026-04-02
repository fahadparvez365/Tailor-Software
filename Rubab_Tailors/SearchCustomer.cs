using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class SearchCustomer : Form
    {
        public CustomerModel? SelectedCustomer { get; private set; }

        public SearchCustomer()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
        }

        private void SearchCustomer_Load(object sender, EventArgs e)
        {
            // Header colors
            lstResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 54, 93);
            lstResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            lstResults.ColumnHeadersDefaultCellStyle.Font = new Font("Jameel Noori Nastaleeq", 20, FontStyle.Bold);
            lstResults.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            lstResults.EnableHeadersVisualStyles = false;
            lstResults.ColumnHeadersHeight = 45;

            // Row colors
            lstResults.DefaultCellStyle.Font = new Font("Jameel Noori Nastaleeq", 18, FontStyle.Bold);
            lstResults.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            lstResults.DefaultCellStyle.SelectionBackColor = Color.FromArgb(43, 108, 176);
            lstResults.DefaultCellStyle.SelectionForeColor = Color.White;
            lstResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            lstResults.RowTemplate.Height = 50;
            lstResults.GridColor = Color.FromArgb(226, 232, 240);

            LoadCustomers("");
        }

        private void LoadCustomers(string search)
        {
            lstResults.Rows.Clear();
            var customers = DatabaseHelper.GetAllCustomers();
            foreach (var c in customers)
            {
                if (string.IsNullOrEmpty(search) ||
                    c.Name.ToLower().Contains(search) ||
                    c.Phone.Contains(search) ||
                    c.Id.ToString().Contains(search))
                {
                    lstResults.Rows.Add(c.Id, c.Name, c.Phone);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers(txtSearch.Text.Trim().ToLower());
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (lstResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("پہلے کسٹمر select کریں!", "خرابی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(lstResults.SelectedRows[0].Cells[0].Value);
            var customers = DatabaseHelper.GetAllCustomers();
            SelectedCustomer = customers.Find(c => c.Id == id);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnSelect_Click_1(object sender, EventArgs e)
        {
            if (lstResults.SelectedRows.Count == 0)
            {
                MessageBox.Show("پہلے کسٹمر select کریں!", "خرابی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(lstResults.SelectedRows[0].Cells[0].Value);
            var customers = DatabaseHelper.GetAllCustomers();
            SelectedCustomer = customers.Find(c => c.Id == id);

            UpdateCustomer update = new UpdateCustomer(SelectedCustomer!);
            update.ShowDialog();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}