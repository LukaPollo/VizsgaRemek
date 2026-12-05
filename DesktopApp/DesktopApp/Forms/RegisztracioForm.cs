using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class RegisztracioForm : Form
    {
        public RegisztracioForm()
        {
            InitializeComponent();
        }

        async private void btnKuldes_Click(object sender, EventArgs e)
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

            if (!txtHivatalosEmail.Text.Contains("@") || !txtKapcsEmail.Text.Contains("@"))
            {
                lblHiba.Text = "Érvénytelen e-mail cím.";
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
            }
            btnKuldes.Enabled = true;
        }
    }
}
