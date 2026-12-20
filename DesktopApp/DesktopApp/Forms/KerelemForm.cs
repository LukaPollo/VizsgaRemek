using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class KerelemForm : Form
    {
        private List<Osztaly> osztalyok;

        public KerelemForm(List<Osztaly> osztalyok)
        {
            InitializeComponent();
            Segedek.Mezo(txtNev, 36);
            Segedek.Mezo(txtOsszeg, 36);
            txtNev.Top += 4;
            txtOsszeg.Top += 4;
            Segedek.Lekerekit(btnMentes, 8);
            Segedek.Helyorzo(txtNev, "pl. Gólyatábor 2026");
            Segedek.Helyorzo(txtOsszeg, "pl. 25000");
            this.osztalyok = osztalyok;
        }

        private void KerelemForm_Load(object sender, EventArgs e)
        {
            foreach (Osztaly o in osztalyok)
            {
                clbOsztalyok.Items.Add(o);
            }

            dtpHatarido.MinDate = DateTime.Today;
            dtpHatarido.Value = DateTime.Today.AddDays(14);
            this.ActiveControl = txtNev;
        }

        private void chkMind_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < clbOsztalyok.Items.Count; i++)
            {
                clbOsztalyok.SetItemChecked(i, chkMind.Checked);
            }
        }

        private void txtOsszeg_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void Hiba(string szoveg)
        {
            lblHiba.Text = szoveg;
            lblHiba.Visible = true;
        }

        private async void btnMentes_Click(object sender, EventArgs e)
        {
            lblHiba.Visible = false;

            string nev = txtNev.Text.Trim();
            int osszeg;

            if (nev.Length < 3)
            {
                Hiba("Add meg a kérelem nevét (legalább 3 karakter).");
                return;
            }
            if (!int.TryParse(txtOsszeg.Text, out osszeg) || osszeg < 1 || osszeg > 9999999)
            {
                Hiba("Az összeg 1 és 9 999 999 Ft közötti egész szám legyen.");
                return;
            }
            if (clbOsztalyok.CheckedItems.Count == 0)
            {
                Hiba("Válassz ki legalább egy osztályt.");
                return;
            }

            List<int> osztalyIdk = new List<int>();
            foreach (Osztaly o in clbOsztalyok.CheckedItems)
            {
                osztalyIdk.Add(o.Id);
            }

            btnMentes.Enabled = false;
            try
            {
                await ApiKliens.KerelemFelvetele(new
                {
                    cim = nev,
                    osszeg = osszeg,
                    hatarido = dtpHatarido.Value.ToString("yyyy-MM-dd"),
                    osztalyIdk = osztalyIdk,
                    ofoBeszedhet = chkOfoBeszedhet.Checked,
                    leiras = txtLeiras.Text.Trim()
                });
            }
            catch (Exception ex)
            {
                Hiba(ex.Message);
                btnMentes.Enabled = true;
                return;
            }

            DialogResult = DialogResult.OK;
        }
        private void clbOsztalyok_SelectedIndexChanged(object sender, EventArgs e)
        {
            clbOsztalyok.ClearSelected();
        }
    }
}