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

        private void btnKuldes_Click(object sender, EventArgs e)
        {
            lblHiba.Text = "";

            // kötelező mezők
            if (txtOm.Text.Trim() == "" || txtRovidNev.Text.Trim() == "" ||
                txtIskolaNev.Text.Trim() == "" || txtCim.Text.Trim() == "" ||
                txtHivatalosEmail.Text.Trim() == "" || txtKapcsNev.Text.Trim() == "" ||
                txtBeosztas.Text.Trim() == "" || txtKapcsEmail.Text.Trim() == "")
            {
                lblHiba.Text = "Kérjük, tölts ki minden mezőt (a telefon nem kötelező).";
                return;
            }

            // OM-azonosító: 6 számjegy
            string om = txtOm.Text.Trim();
            if (om.Length != 6 || !om.All(char.IsDigit))
            {
                lblHiba.Text = "Az OM-azonosító 6 számjegyből áll.";
                return;
            }

            // e-mail címek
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

            // ide jön majd a szerverhívás: POST /registrations
            MessageBox.Show(
                "A jelentkezést elküldtük.\n\n" +
                "1. Erősítsd meg az e-mail címedet a kapott linkkel.\n" +
                "2. Az iskola hivatalos címére is megy egy jóváhagyó levél.\n" +
                "3. Jóváhagyás után e-mailben kapod meg a meghívókódot.",
                "Iskola regisztrálása", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Close();
        }
    }
}
