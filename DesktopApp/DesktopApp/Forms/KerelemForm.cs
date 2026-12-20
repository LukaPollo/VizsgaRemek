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
        private List<Termek> termekek = new List<Termek>();
        private List<KerelemTetel> regiTetelek = new List<KerelemTetel>();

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

        private string Tipus()
        {
            return rdoRendelesi.Checked ? "order" : rdoKaucios.Checked ? "deposit" : "payment";
        }

        private async void KerelemForm_Load(object sender, EventArgs e)
        {
            foreach (Osztaly o in osztalyok)
            {
                clbOsztalyok.Items.Add(o);
            }

            dtpHatarido.MinDate = DateTime.Today;
            dtpHatarido.Value = DateTime.Today.AddDays(14);
            ActiveControl = txtNev;

            if (kerelem != null)
            {
                AdatokBetoltese();
            }
            TipusValtas();
            CenterToParent();

            try
            {
                termekek = await ApiKliens.TermekekLekerese();
                if (kerelem != null && kerelem.Tipus != "payment")
                {
                    regiTetelek = await ApiKliens.KerelemTetelei(kerelem.Id);
                }
            }
            catch (Exception ex)
            {
                Hiba(ex.Message);
                return;
            }

            if (IsDisposed)
            {
                return;
            }
            TetelekFeltoltese();
        }

        private void AdatokBetoltese()
        {
            Text = "Kérelem szerkesztése";
            lblCim.Text = "Kérelem szerkesztése";
            btnMentes.Text = "Mentés";

            rdoFizetesi.Checked = kerelem.Tipus == "payment";
            rdoRendelesi.Checked = kerelem.Tipus == "order";
            rdoKaucios.Checked = kerelem.Tipus == "deposit";
            rdoFizetesi.Enabled = false;
            rdoRendelesi.Enabled = false;
            rdoKaucios.Enabled = false;

            txtNev.Text = kerelem.Cim;
            txtOsszeg.Text = kerelem.Osszeg > 0 ? kerelem.Osszeg.ToString() : "";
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
                dgvTetelek.ReadOnly = true;
                dgvTetelek.DefaultCellStyle.BackColor = SystemColors.Control;
                dgvTetelek.BackgroundColor = SystemColors.Control;
            }
        }

        private void TipusValtas()
        {
            bool fizetesi = rdoFizetesi.Checked;
            int szelesseg = fizetesi ? 544 : 924;

            lblOsszegCimke.Visible = fizetesi;
            txtOsszeg.Parent.Visible = fizetesi;
            ClientSize = new Size(szelesseg, ClientSize.Height);
            lblHiba.Width = szelesseg - 48;
            btnMentes.Left = szelesseg - 24 - btnMentes.Width;
            btnMegse.Left = btnMentes.Left - 8 - btnMegse.Width;

            if (rdoKaucios.Checked)
            {
                lblTetelekCimke.Text = "Tárgy: válaszd ki a kaucióval kiadott tárgyat";
                lblTetelekInfo.Text = "Csak visszaadandó tárgy választható. Az ár a kaució.";
            }
            else
            {
                lblTetelekCimke.Text = "Tárgyak: pipáld be, amit a diákok kérhetnek";
                lblTetelekInfo.Text = "Az ár és a max. darab a táblában átírható.";
            }
            if (kerelem != null && kerelem.Allapot == "open")
            {
                lblTetelekInfo.Text = "Megnyitott kérelemnél a tárgyak nem módosíthatók.";
            }
        }

        private void TetelekFeltoltese()
        {
            string tipus = Tipus();
            dgvTetelek.Rows.Clear();

            foreach (Termek t in termekek)
            {
                KerelemTetel regi = null;
                foreach (KerelemTetel r in regiTetelek)
                {
                    if (r.TermekId == t.Id)
                    {
                        regi = r;
                    }
                }

                bool valaszthato = t.Aktiv && (tipus != "deposit" || t.Visszaadando);
                if (!valaszthato && regi == null)
                {
                    continue;
                }

                int ar = regi != null ? regi.Ar : tipus == "deposit" ? t.Kaucio : t.Alapar;
                int max = regi != null ? regi.MaxDb : 1;
                int sor = dgvTetelek.Rows.Add(regi != null, t.Nev, ar, max);
                dgvTetelek.Rows[sor].Tag = t;
                if (tipus == "deposit")
                {
                    dgvTetelek.Rows[sor].Cells[colMaxDb.Index].ReadOnly = true;
                }
            }
            dgvTetelek.ClearSelection();

            lblNincsTargy.Visible = tipus != "payment" && dgvTetelek.Rows.Count == 0;
        }

        private void Tipus_CheckedChanged(object sender, EventArgs e)
        {
            if (!((RadioButton)sender).Checked)
            {
                return;
            }
            TipusValtas();
            TetelekFeltoltese();
        }

        private void dgvTetelek_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvTetelek.IsCurrentCellDirty && dgvTetelek.CurrentCell.ColumnIndex == colValaszt.Index)
            {
                dgvTetelek.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvTetelek_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colValaszt.Index || !rdoKaucios.Checked)
            {
                return;
            }
            if (!Convert.ToBoolean(dgvTetelek.Rows[e.RowIndex].Cells[colValaszt.Index].Value))
            {
                return;
            }

            foreach (DataGridViewRow sor in dgvTetelek.Rows)
            {
                if (sor.Index != e.RowIndex)
                {
                    sor.Cells[colValaszt.Index].Value = false;
                }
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
            dgvTetelek.EndEdit();

            string tipus = Tipus();
            string nev = txtNev.Text.Trim();
            int osszeg = 0;

            if (nev.Length < 3)
            {
                Hiba("Add meg a kérelem nevét (legalább 3 karakter).");
                return;
            }
            if (tipus == "payment" && (!int.TryParse(txtOsszeg.Text, out osszeg) || osszeg < 1 || osszeg > 9999999))
            {
                Hiba("Az összeg 1 és 9 999 999 Ft közötti egész szám legyen.");
                return;
            }

            List<object> tetelek = new List<object>();
            if (tipus != "payment")
            {
                foreach (DataGridViewRow sor in dgvTetelek.Rows)
                {
                    if (!Convert.ToBoolean(sor.Cells[colValaszt.Index].Value))
                    {
                        continue;
                    }

                    Termek t = (Termek)sor.Tag;
                    int ar;
                    int max;
                    if (!int.TryParse(Convert.ToString(sor.Cells[colAr.Index].Value), out ar) || ar < 1 || ar > 9999999)
                    {
                        Hiba("A(z) " + t.Nev + " ára 1 és 9 999 999 Ft közötti egész szám legyen.");
                        return;
                    }
                    if (!int.TryParse(Convert.ToString(sor.Cells[colMaxDb.Index].Value), out max) || max < 1 || max > 20)
                    {
                        Hiba("A(z) " + t.Nev + " darabszáma 1 és 20 között lehet.");
                        return;
                    }
                    tetelek.Add(new { termekId = t.Id, ar = ar, maxDb = max });
                }

                if (tetelek.Count == 0)
                {
                    Hiba(tipus == "deposit" ? "Válaszd ki a kaucióval kiadott tárgyat." : "Válassz ki legalább egy tárgyat.");
                    return;
                }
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

            object adat = new
            {
                tipus = tipus,
                cim = nev,
                osszeg = osszeg,
                hatarido = dtpHatarido.Value.ToString("yyyy-MM-dd"),
                osztalyIdk = osztalyIdk,
                ofoBeszedhet = chkOfoBeszedhet.Checked,
                leiras = txtLeiras.Text.Trim(),
                tetelek = tetelek
            };

            btnMentes.Enabled = false;
            try
            {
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
