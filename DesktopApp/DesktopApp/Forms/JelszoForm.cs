using System.Drawing;
using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class JelszoForm : Form
    {
        private Intezmeny intezmeny;

        public JelszoForm(Intezmeny intezmeny)
        {
            InitializeComponent();
            Segedek.Mezo(txtEmail, 45);
            Segedek.Mezo(txtKod, 45);
            Segedek.Mezo(txtJelszo, 45);
            Segedek.Mezo(txtJelszo2, 45);
            Segedek.Lekerekit(btnKodKuldes, 8);
            Segedek.Lekerekit(btnMentes, 8);
            Segedek.LetiltottSzin(btnKodKuldes, Color.FromArgb(203, 213, 225));
            Segedek.LetiltottSzin(btnMentes, Color.FromArgb(203, 213, 225));
            Segedek.Helyorzo(txtEmail, "pl. kovacs.eva@iskola.hu");
            Segedek.Helyorzo(txtKod, "pl. 048213");
            Segedek.Helyorzo(txtJelszo, "Legalább 8 karakter");
            Segedek.Helyorzo(txtJelszo2, "Jelszó még egyszer");

            this.intezmeny = intezmeny;
            lblIntezmeny.Text = intezmeny.Name;

            MasodikLepesEngedelyezese(false);
        }

        private void MasodikLepesEngedelyezese(bool be)
        {
            txtKod.Enabled = be;
            txtJelszo.Enabled = be;
            txtJelszo2.Enabled = be;
            chkMutat.Enabled = be;
            btnMentes.Enabled = be;
        }

        private void chkMutat_CheckedChanged(object sender, EventArgs e)
        {
            txtJelszo.UseSystemPasswordChar = !chkMutat.Checked;
            txtJelszo2.UseSystemPasswordChar = !chkMutat.Checked;
        }

        private async void btnKodKuldes_Click(object sender, EventArgs e)
        {
            lblHiba.Text = "";
            string email = txtEmail.Text.Trim();

            string emailMinta = @"^\S+@\S+\.\S+$";
            if (!Regex.IsMatch(email, emailMinta))
            {
                lblHiba.Text = "Érvénytelen e-mail cím.";
                return;
            }

            btnKodKuldes.Enabled = false;
            btnKodKuldes.Text = "Küldés...";

            try
            {
                string uzenet = await ApiKliens.KodKeresJelszohoz(new
                {
                    institutionCode = intezmeny.Code,
                    email = email
                });
                MessageBox.Show(uzenet, "Elfelejtett jelszó", MessageBoxButtons.OK, MessageBoxIcon.Information);

                MasodikLepesEngedelyezese(true);
                btnKodKuldes.Text = "Újraküldés";
                txtKod.Focus();
            }
            catch (Exception ex)
            {
                lblHiba.Text = ex.Message;
                btnKodKuldes.Text = "Kód küldése";
            }
            btnKodKuldes.Enabled = true;
        }

        private async void btnMentes_Click(object sender, EventArgs e)
        {
            lblHiba.Text = "";
            string kod = txtKod.Text.Trim();
            string jelszo = txtJelszo.Text;

            if (kod.Length != 6 || !kod.All(char.IsDigit))
            {
                lblHiba.Text = "A kód 6 számjegyből áll.";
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

            btnMentes.Enabled = false;
            btnMentes.Text = "Mentés...";

            try
            {
                string uzenet = await ApiKliens.JelszoVisszaallitas(new
                {
                    institutionCode = intezmeny.Code,
                    email = txtEmail.Text.Trim(),
                    code = kod,
                    password = jelszo
                });
                MessageBox.Show(uzenet, "Elfelejtett jelszó", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblHiba.Text = ex.Message;
                btnMentes.Enabled = true;
                btnMentes.Text = "Jelszó módosítása";
            }
        }
    }
}