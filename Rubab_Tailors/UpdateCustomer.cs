using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Rubab_Tailors
{
    public partial class UpdateCustomer : Form
    {
        private CustomerModel _customer = null!;

        public UpdateCustomer(CustomerModel customer)
        {
            _customer = customer;
            InitializeComponent();
        }

        public UpdateCustomer()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;        // yeh add karo
            this.AutoScaleDimensions = new SizeF(96F, 96F); // yeh add karo
        }

        private void UpdateCustomer_Load(object sender, EventArgs e)
        {
            try
            {
                txtID.Text = _customer.Id.ToString();
                txtName.Text = _customer.Name;
                txtPhone.Text = _customer.Phone;
                txtSuits.Text = _customer.Suits.ToString();
                dtOrderDate.Value = DateTime.TryParse(_customer.BookingDate, out DateTime bd) ? bd : DateTime.Now;
                dtDeliveryDate.Value = DateTime.TryParse(_customer.ReturnDate, out DateTime rd) ? rd : DateTime.Now.AddDays(7);
                txtTotal.Text = _customer.Total.ToString();
                txtAdvance.Text = _customer.Received.ToString();
                txtRemaining.Text = _customer.Balance.ToString();
                txtLambai.Text = _customer.Lambai;
                txtBazu.Text = _customer.Bazu;
                txtTera.Text = _customer.Tera;
                txtGala.Text = _customer.Gala;
                txtChati.Text = _customer.Chati;
                txtKamar.Text = _customer.Kamar;
                txtShalwar.Text = _customer.Shalwar;
                txtPoncha.Text = _customer.Poncha;
                txtPajama.Text = _customer.Pajama;
                cmbGaira.Text = _customer.Ghera;
                cmbCollar.Text = _customer.Collar;
                cmbSilai.Text = _customer.Silai;
                cmbFrontPocket.Text = _customer.FrontPocket;
                cmbShalwarPocket.Text = _customer.ShalwarPocket;
                cmbButton.Text = _customer.Button;
                txtNotes.Text = _customer.Note;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnSave_Click_Click(object sender, EventArgs e)
        {

        }
        private void BtnSave_Click_Handler(object sender, EventArgs e)
        {
            try
            {
                CustomerModel c = new CustomerModel
                {
                    Id = _customer.Id,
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

                DatabaseHelper.UpdateCustomer(c);
                MessageBox.Show("کسٹمر کامیابی سے اپڈیٹ ہو گیا! ✅", "کامیاب", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خرابی: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void measPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}