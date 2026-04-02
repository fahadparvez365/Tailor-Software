using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Rubab_Tailors
{
    public partial class AddCustomer : Form
    {
        public AddCustomer()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
        }

        private void AddCustomer_Load(object sender, EventArgs e)
        {
            var customers = DatabaseHelper.GetAllCustomers();
            int nextId = customers.Count + 1;
            txtID.Text = $"C-{nextId:000}";
            dtOrderDate.Value = DateTime.Now;
            dtDeliveryDate.Value = DateTime.Now.AddDays(7);
        }

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {
            CalcRemaining();
        }

        private void txtAdvance_TextChanged(object sender, EventArgs e)
        {
            CalcRemaining();
        }

        private void txtRemaining_TextChanged(object sender, EventArgs e) { }

        private void CalcRemaining()
        {
            double total = double.TryParse(txtTotal.Text, out double t) ? t : 0;
            double advance = double.TryParse(txtAdvance.Text, out double a) ? a : 0;
            txtRemaining.Text = (total - advance).ToString();
        }

        private void BtnSave_Click_Handler(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("کسٹمر کا نام درج کریں!", "خرابی", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CustomerModel c = new CustomerModel
                {
                    Name = txtName.Text,
                    Phone = txtPhone.Text,
                    BookingDate = dtOrderDate.Value.ToString("yyyy-MM-dd"),
                    ReturnDate = dtDeliveryDate.Value.ToString("yyyy-MM-dd"),
                    Suits = int.TryParse(txtSuits.Text, out int s) ? s : 1,
                    Total = double.TryParse(txtTotal.Text, out double t) ? t : 0,
                    Received = double.TryParse(txtAdvance.Text, out double a) ? a : 0,
                    Balance = double.TryParse(txtRemaining.Text, out double b) ? b : 0,
                    Lambai = txtLambai.Text,
                    Bazu = txtBazu.Text,
                    Tera = txtTera.Text,
                    Gala = txtGala.Text,
                    Chati = txtChati.Text,
                    Kamar = txtKamar.Text,
                    Shalwar = txtShalwar.Text,
                    Poncha = txtPoncha.Text,
                    Pajama = txtPajama.Text,
                    Ghera = cmbGaira.Text,
                    Collar = cmbCollar.Text,
                    Silai = cmbSilai.Text,
                    FrontPocket = cmbFrontPocket.Text,
                    ShalwarPocket = cmbShalwarPocket.Text,
                    Button = cmbButton.Text,
                    Note = txtNotes.Text
                };

                DatabaseHelper.AddCustomer(c);
                MessageBox.Show("کسٹمر کامیابی سے محفوظ ہو گیا! ✅", "کامیاب", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خرابی: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}