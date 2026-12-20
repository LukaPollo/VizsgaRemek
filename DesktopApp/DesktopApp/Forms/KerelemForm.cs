using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class KerelemForm : Form
    {
        private List<Osztaly> osztalyok;
        private Kerelem kerelem;
        public KerelemForm(List<Osztaly> osztalyok, Kerelem kerelem)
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
            this.kerelem = kerelem;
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

            if (kerelem == null)
            {
                return;
            }

            Text = "Kérelem szerkesztése";
            lblCim.Text = "Kérelem szerkesztése";
            btnMentes.Text = "Mentés";
            txtNev.Text = kerelem.Cim;
            txtOsszeg.Text = kerelem.Osszeg.ToString();
            txtLeiras.Text = kerelem.Leiras;
            chkOfoBeszedhet.Checked = kerelem.OfoBeszedhet;

            if (kerelem.Hatarido != null)
            {
                DateTime hatarido = DateTime.ParseExact(kerelem.Hatarido, "yyyy. MM. dd.", CultureInfo.InvariantCulture);
                dtpHatarido.MinDate = hatarido < DateTime.Today ? hatarido : DateTime.Today;
                dtpHatarido.Value = hatarido;
            }

            string[] idk = (kerelem.OsztalyIdk ?? "").Split(',');
            for (int i = 0; i < clbOsztalyok.Items.Count; i++)
            {
                Osztaly o = (Osztaly)clbOsztalyok.Items[i];
                clbOsztalyok.SetItemChecked(i, Array.IndexOf(idk, o.Id.ToString()) >= 0);
            }

            if (kerelem.Allapot == "open")
            {
                txtOsszeg.Enabled = false;
                chkMind.Enabled = false;
                clbOsztalyok.Enabled = false;
                clbOsztalyok.BackColor = SystemColors.Control;
                chkMind.Text = "Minden osztály (megnyitott kérelemnél nem módosítható)";
            }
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
                object adat = new
                {
                    cim = nev,
                    osszeg = osszeg,
                    hatarido = dtpHatarido.Value.ToString("yyyy-MM-dd"),
                    osztalyIdk = osztalyIdk,
                    ofoBeszedhet = chkOfoBeszedhet.Checked,
                    leiras = txtLeiras.Text.Trim()
                };

                if (kerelem == null)
                {
                    await ApiKliens.KerelemFelvetele(adat);
                }
                else
                {
                    await ApiKliens.KerelemModositasa(kerelem.Id, adat);
                }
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