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
    public partial class MeghivoForm : Form
    {
        public MeghivoForm()
        {
            InitializeComponent();
        }

        private void chkMutat_CheckedChanged(object sender, EventArgs e)
        {
            txtJelszo.UseSystemPasswordChar = !chkMutat.Checked;
            txtJelszo2.UseSystemPasswordChar = !chkMutat.Checked;
        }

        private void btnLetrehoz_Click(object sender, EventArgs e)
        {
            lblHiba.Text = "";
            string kod = txtKod.Text.Trim();
            string jelszo = txtJelszo.Text;

            if (kod.Length != 8)
            {
                lblHiba.Text = "A meghívókód 8 karakterből áll.";
                return;
            }
            if (txtNev.Text.Trim() == "")
            {
                lblHiba.Text = "Add meg a neved.";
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

            // ide jön majd a szerverhívás: POST /auth/accept-invite
            MessageBox.Show("A fiókod elkészült. Most már bejelentkezhetsz.",
                "Fiók létrehozása", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}
