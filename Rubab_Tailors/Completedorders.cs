using System;
using System.Drawing;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class CompletedOrders : Form
    {
        public CompletedOrders()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
            this.WindowState = FormWindowState.Maximized;
        }

        private void CompletedOrders_Load(object sender, EventArgs e)
        {
            ordersTable.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 54, 93);
            ordersTable.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            ordersTable.DefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
            ordersTable.RowTemplate.Height = 55;

            ordersTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            ordersTable.Columns[0].Width = 80;
            ordersTable.Columns[1].Width = 250;
            ordersTable.Columns[2].Width = 180;
            ordersTable.Columns[3].Width = 80;
            ordersTable.Columns[4].Width = 180;
            ordersTable.Columns[5].Width = 180;
            ordersTable.Columns[6].Width = 120;
            ordersTable.Columns[7].Width = 100;
            ordersTable.Columns[8].Width = 100;
            ordersTable.Columns[9].Width = 100;
            ordersTable.Columns[10].Width = 100;
            ordersTable.Columns[11].Width = 100;
            ordersTable.Columns[12].Width = 100;
            ordersTable.Columns[13].Width = 100;
            ordersTable.Columns[14].Width = 100;
            ordersTable.Columns[15].Width = 110;
            ordersTable.Columns[16].Width = 120;
            ordersTable.Columns[17].Width = 100;
            ordersTable.Columns[18].Width = 130;
            ordersTable.Columns[19].Width = 130;
            ordersTable.Columns[20].Width = 100;
            ordersTable.Columns[21].Width = 120;
            ordersTable.Columns[22].Width = 120;
            ordersTable.Columns[23].Width = 120;
            ordersTable.Columns[24].Width = 200;
            ordersTable.Columns[25].Width = 200;

            // Delete column red karo
            ordersTable.Columns["colAction"].DefaultCellStyle.BackColor = Color.FromArgb(229, 62, 62);
            ordersTable.Columns["colAction"].DefaultCellStyle.ForeColor = Color.White;
            ordersTable.Columns["colAction"].DefaultCellStyle.Font = new Font("Jameel Noori Nastaleeq", 20, FontStyle.Bold);
            ordersTable.Columns["colAction"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Delete column par cursor hand
            ordersTable.CellMouseEnter += (s, ev) => {
                if (ev.ColumnIndex == ordersTable.Columns["colAction"].Index && ev.RowIndex >= 0)
                    ordersTable.Cursor = Cursors.Hand;
                else
                    ordersTable.Cursor = Cursors.Default;
            };

            // Alternating rows mein bhi delete red rakho
            ordersTable.CellFormatting += (s, ev) => {
                if (ev.ColumnIndex == ordersTable.Columns["colAction"].Index && ev.RowIndex >= 0)
                {
                    ev.CellStyle.BackColor = Color.FromArgb(229, 62, 62);
                    ev.CellStyle.ForeColor = Color.White;
                }
            };

            LoadOrders();
        }

        private void LoadOrders()
        {
            ordersTable.Rows.Clear();
            var orders = DatabaseHelper.GetAllOrders();
            foreach (var o in orders)
            {
                ordersTable.Rows.Add(
                    o.Id, o.CustomerName, o.Phone, o.Suits,
                    o.OrderDate, o.DeliveryDate,
                    o.Lambai, o.Bazu, o.Tera, o.Gala, o.Chati,
                    o.Kamar, o.Shalwar, o.Poncha, o.Pajama,
                    o.Ghera, o.Collar, o.Silai, o.FrontPocket,
                    o.ShalwarPocket, o.Button, o.Total, o.Received, o.Balance,
                    o.Notes, "✘"
                );
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();
            ordersTable.Rows.Clear();
            var orders = DatabaseHelper.GetAllOrders();

            foreach (var o in orders)
            {
                if (string.IsNullOrEmpty(search) ||
                    o.CustomerName.ToLower().Contains(search) ||
                    o.Phone.ToLower().Contains(search))
                {
                    ordersTable.Rows.Add(
                        o.Id, o.CustomerName, o.Phone, o.Suits,
                        o.OrderDate, o.DeliveryDate,
                        o.Lambai, o.Bazu, o.Tera, o.Gala, o.Chati,
                        o.Kamar, o.Shalwar, o.Poncha, o.Pajama,
                        o.Ghera, o.Collar, o.Silai, o.FrontPocket,
                        o.ShalwarPocket, o.Button, o.Total, o.Received, o.Balance,
                        o.Notes, "✘"
                    );
                }
            }
        }

        private void ordersTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == ordersTable.Columns["colAction"].Index)
            {
                string name = ordersTable.Rows[e.RowIndex].Cells["colName"].Value?.ToString() ?? "";
                int id = Convert.ToInt32(ordersTable.Rows[e.RowIndex].Cells["colID"].Value);

                var result = MessageBox.Show(
                    $"کیا آپ '{name}' کا آرڈر حذف کرنا چاہتے ہیں؟",
                    "حذف کریں",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteOrder(id);
                    LoadOrders();
                    MessageBox.Show("آرڈر حذف ہو گیا! ✅", "کامیاب");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}