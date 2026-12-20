using DesktopApp.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class MeghivoForm : Form
    {
        public MeghivoForm()
        {
            InitializeComponent();
            Segedek.Mezo(txtKod, 36);
            Segedek.Mezo(txtOm, 36);
            Segedek.Mezo(txtJelszo, 36);
            Segedek.Mezo(txtJelszo2, 36);
            Segedek.Lekerekit(btnLetrehoz, 8);
            Segedek.Helyorzo(txtKod, "pl. 048213");
            Segedek.Helyorzo(txtOm, "pl. 123456");
            Segedek.Helyorzo(txtJelszo, "Legalább 8 karakter");
            Segedek.Helyorzo(txtJelszo2, "Jelszó még egyszer");

        }

        private void chkMutat_CheckedChanged(object sender, EventArgs e)
        {
            txtJelszo.UseSystemPasswordChar = !chkMutat.Checked;
            txtJelszo2.UseSystemPasswordChar = !chkMutat.Checked;
        }

        private async void btnLetrehoz_Click(object sender, EventArgs e)
        {
            lblHiba.Text = "";

            string om = txtOm.Text.Trim();
            string kod = txtKod.Text.Trim();
            string jelszo = txtJelszo.Text;

            if (om.Length != 6 || !om.All(char.IsDigit))
            {
                lblHiba.Text = "Az OM-azonosító 6 számjegyből áll.";
                return;
            }
            if (kod.Length != 6 || !kod.All(char.IsDigit))
            {
                lblHiba.Text = "Az aktiváló kód 6 számjegyből áll.";
                return;
            }
            if (jelszo.Length < 8 || !jelszo.Any(char.IsLetter) || !jelszo.Any(char.IsDigit))
            {
                lblHiba.Text = "A jelszó legalább 8 karakter, és betű és szám is legyen benne.";
                return;
            }
            if (jelszo != txtJelszo2.Text)
            {
                lblHiba.Text = "A két jelszó nem egyezik.";
                return;
            }

            var adatok = new
            {
                omCode = om,
                code = kod,
                password = jelszo
            };

            btnLetrehoz.Enabled = false;

            try
            {
                string uzenet = await ApiKliens.IskolaAktivalas(adatok);
                MessageBox.Show(uzenet, "Iskola aktiválása", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblHiba.Text = ex.Message;
                btnLetrehoz.Enabled = true;
            }
        }
    }
}