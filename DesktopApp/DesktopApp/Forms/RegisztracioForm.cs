using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class RegisztracioForm : Form
    {
        public RegisztracioForm()
        {
            InitializeComponent();
            Segedek.Mezo(txtOm, 41);
            Segedek.Mezo(txtRovidNev, 41);
            Segedek.Mezo(txtIskolaNev, 41);
            Segedek.Mezo(txtCim, 41);
            Segedek.Mezo(txtHivatalosEmail, 41);
            Segedek.Mezo(txtKapcsNev, 41);
            Segedek.Mezo(txtBeosztas, 41);
            Segedek.Mezo(txtKapcsEmail, 41);
            Segedek.Mezo(txtTelefon, 41);
            Segedek.Lekerekit(btnKuldes, 8);
            Segedek.Helyorzo(txtOm, "pl. 203058");
            Segedek.Helyorzo(txtRovidNev, "pl. BGSZC LKT");
            Segedek.Helyorzo(txtIskolaNev, "pl. Budapesti Műszaki Technikum");
            Segedek.Helyorzo(txtCim, "pl. 1139 Budapest, Fő utca 1.");
            Segedek.Helyorzo(txtHivatalosEmail, "pl. titkarsag@iskola.hu");
            Segedek.Helyorzo(txtKapcsNev, "pl. Kovács Éva");
            Segedek.Helyorzo(txtBeosztas, "pl. gazdasági vezető");
            Segedek.Helyorzo(txtKapcsEmail, "pl. kovacs.eva@iskola.hu");
            Segedek.Helyorzo(txtTelefon, "pl. +36 30 123 4567");

        }

        private async void btnKuldes_Click(object sender, EventArgs e)
        {
            lblHiba.Text = "";

            if (txtOm.Text.Trim() == "" || txtRovidNev.Text.Trim() == "" ||
                txtIskolaNev.Text.Trim() == "" || txtCim.Text.Trim() == "" ||
                txtHivatalosEmail.Text.Trim() == "" || txtKapcsNev.Text.Trim() == "" ||
                txtBeosztas.Text.Trim() == "" || txtKapcsEmail.Text.Trim() == "")
            {
                lblHiba.Text = "Kérjük, tölts ki minden kötelező mezőt.";
                return;
            }

            string om = txtOm.Text.Trim();
            if (om.Length != 6 || !om.All(char.IsDigit))
            {
                lblHiba.Text = "Az OM-azonosító 6 számjegyből áll.";
                return;
            }

            string emailMinta = @"^\S+@\S+\.\S+$";
            if (!Regex.IsMatch(txtHivatalosEmail.Text.Trim(), emailMinta))
            {
                lblHiba.Text = "Az iskola hivatalos e-mail címe érvénytelen.";
                return;
            }

            if (!Regex.IsMatch(txtKapcsEmail.Text.Trim(), emailMinta))
            {
                lblHiba.Text = "A kapcsolattartó e-mail címe érvénytelen.";
                return;
            }

            if (!chkFeltetelek.Checked)
            {
                lblHiba.Text = "A regisztrációhoz el kell fogadni a feltételeket.";
                return;
            }

            var adatok = new
            {
                omCode = txtOm.Text.Trim(),
                name = txtIskolaNev.Text.Trim(),
                shortName = txtRovidNev.Text.Trim(),
                address = txtCim.Text.Trim(),
                officialEmail = txtHivatalosEmail.Text.Trim(),
                contactName = txtKapcsNev.Text.Trim(),
                contactPosition = txtBeosztas.Text.Trim(),
                contactEmail = txtKapcsEmail.Text.Trim(),
                contactPhone = txtTelefon.Text.Trim(),
                termsAccepted = chkFeltetelek.Checked
            };

            btnKuldes.Enabled = false;

            try
            {
                string uzenet = await ApiKliens.IskolaRegisztracio(adatok);
                MessageBox.Show(uzenet, "Iskola regisztrálása", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex) 
            {
                lblHiba.Text = ex.Message;
                btnKuldes.Enabled = true;
            } 
        }
    }
}
