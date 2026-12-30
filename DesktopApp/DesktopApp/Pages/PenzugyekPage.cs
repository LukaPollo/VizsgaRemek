using DesktopApp.DTO;
using DesktopApp.Forms;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp.Pages
{
    public partial class PenzugyekPage : UserControl
    {
        private CultureInfo magyar = new CultureInfo("hu-HU");
        private Button aktivFul;
        private bool kesz = false;

        private List<BizonylatSor> bizonylatok = new List<BizonylatSor>();
        private List<LeadasElozmeny> leadasok = new List<LeadasElozmeny>();
        private List<ZarasSor> zarasok = new List<ZarasSor>();

        private Color zold = Color.FromArgb(15, 110, 86);
        private Color piros = Color.FromArgb(185, 28, 28);
        private Color szurke = Color.FromArgb(156, 163, 175);

        public PenzugyekPage()
        {
            InitializeComponent();
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private string Elojeles(int osszeg)
        {
            return (osszeg > 0 ? "+" : osszeg < 0 ? "−" : "") + Ft(Math.Abs(osszeg));
        }

        private string Tol()
        {
            return dtpTol.Value.ToString("yyyy-MM-dd");
        }

        private string Ig()
        {
            return dtpIg.Value.ToString("yyyy-MM-dd");
        }

        private async void PenzugyekPage_Load(object sender, EventArgs e)
        {
            Segedek.Lekerekit(pnlTartalom, 10);
            Segedek.Lekerekit(btnLetoltes, 8);
            Segedek.Lekerekit(btnSztorno, 8);
            Segedek.Mezo(txtKereses, 36);
            Segedek.Lista(cmbForras);
            Segedek.Helyorzo(txtKereses, "Név, bizonylatszám vagy diákkód…");

            cmbForras.SelectedIndex = 0;
            dtpIg.MaxDate = DateTime.Today;
            dtpTol.MaxDate = DateTime.Today;
            dtpIg.Value = DateTime.Today;
            dtpTol.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            kesz = true;

            await FulValt(btnFulBizonylatok);
        }

        private async Task FulValt(Button ful)
        {
            if (aktivFul != null)
            {
                aktivFul.ForeColor = Color.FromArgb(107, 114, 128);
                aktivFul.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            }
            ful.ForeColor = Color.FromArgb(61, 111, 224);
            ful.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
            aktivFul = ful;

            bool bizonylat = ful == btnFulBizonylatok;
            pnlSzuro.Visible = bizonylat;
            lblTipp.Visible = bizonylat;
            dgvBizonylatok.Visible = bizonylat;
            dgvLeadasok.Visible = ful == btnFulLeadasok;
            dgvZarasok.Visible = ful == btnFulZarasok;
            lblUres.Top = bizonylat ? 170 : 118;

            await Betoltes();
        }

        private async Task Betoltes()
        {
            lblOsszesito.Text = "Betöltés…";
            lblUres.Visible = false;

            try
            {
                if (aktivFul == btnFulBizonylatok)
                {
                    bizonylatok = await ApiKliens.BizonylatokLekerese(Tol(), Ig());
                    BizonylatokMegjelenitese();
                }
                else if (aktivFul == btnFulLeadasok)
                {
                    leadasok = await ApiKliens.LeadasElozmenyLekerese(Tol(), Ig());
                    LeadasokMegjelenitese();
                }
                else
                {
                    zarasok = await ApiKliens.ZarasokLekerese(Tol(), Ig());
                    ZarasokMegjelenitese();
                }
            }
            catch (Exception ex)
            {
                lblOsszesito.Text = "";
                MessageBox.Show(ex.Message, "Nem sikerült betölteni az adatokat", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BizonylatokMegjelenitese()
        {
            string keres = txtKereses.Text.Trim().ToLower();
            int forras = cmbForras.SelectedIndex;
            int db = 0;
            int keszpenz = 0;
            int utalas = 0;

            dgvBizonylatok.Rows.Clear();
            foreach (BizonylatSor b in bizonylatok)
            {
                if (b.Sztornozott && !chkSztornozott.Checked) { continue; }
                if (forras == 1 && b.Forras != "desk") { continue; }
                if (forras == 2 && b.Forras != "handover") { continue; }
                if (keres != "" && !b.Diak.ToLower().Contains(keres) && !b.Szam.ToLower().Contains(keres) && !b.Kod.ToLower().Contains(keres)) { continue; }

                string megjegyzes = b.Sztornozott ? "Sztornó: " + b.SztornoOka : b.Megjegyzes ?? "";
                int i = dgvBizonylatok.Rows.Add(b.Szam, b.Datum, b.Diak, b.Osztaly, b.ForrasNev, Ft(b.Keszpenz), Ft(b.Utalas), Ft(b.Osszeg), megjegyzes);
                DataGridViewRow sor = dgvBizonylatok.Rows[i];
                sor.Tag = b;

                if (b.Sztornozott)
                {
                    sor.DefaultCellStyle.ForeColor = szurke;
                    sor.DefaultCellStyle.SelectionForeColor = szurke;
                    sor.Cells[colBSzam.Index].Style.Font = new Font(dgvBizonylatok.Font, FontStyle.Strikeout);
                    sor.Cells[colBForras.Index].Style.ForeColor = piros;
                }
                else
                {
                    db++;
                    keszpenz += b.Keszpenz;
                    utalas += b.Utalas;
                }
            }
            dgvBizonylatok.ClearSelection();

            lblUres.Visible = dgvBizonylatok.Rows.Count == 0;
            lblOsszesito.Text = db + " bizonylat · készpénz " + Ft(keszpenz) + " · utalás " + Ft(utalas) + " · összesen " + Ft(keszpenz + utalas);
            GombokFrissitese();
        }

        private void LeadasokMegjelenitese()
        {
            int atvett = 0;
            int elteres = 0;

            dgvLeadasok.Rows.Clear();
            foreach (LeadasElozmeny l in leadasok)
            {
                string szamolt = l.Szamolt == null ? "–" : Ft(l.Szamolt.Value);
                string ok = string.Join(" · ", new[] { l.Ok, l.Atvette }.Where(s => !string.IsNullOrEmpty(s)));
                int i = dgvLeadasok.Rows.Add(l.Leadva, l.Osztaly, l.Tanar, Ft(l.Vart), szamolt, l.AllapotNev, ok == "" ? "–" : ok);

                Color szin = l.Allapot == "accepted" ? zold : l.Allapot == "accepted_with_difference" ? Color.FromArgb(133, 79, 11) : l.Allapot == "rejected" ? piros : Color.FromArgb(12, 68, 124);
                dgvLeadasok.Rows[i].Cells[colLAllapot.Index].Style.ForeColor = szin;
                dgvLeadasok.Rows[i].Cells[colLAllapot.Index].Style.SelectionForeColor = szin;

                if (l.Allapot == "accepted" || l.Allapot == "accepted_with_difference")
                {
                    atvett += l.Szamolt ?? 0;
                    elteres += (l.Szamolt ?? 0) - l.Vart;
                }
            }
            dgvLeadasok.ClearSelection();

            lblUres.Visible = dgvLeadasok.Rows.Count == 0;
            lblOsszesito.Text = leadasok.Count + " leadás · átvett készpénz " + Ft(atvett) + " · eltérés összesen " + Elojeles(elteres);
        }

        private void ZarasokMegjelenitese()
        {
            int elteres = 0;

            dgvZarasok.Rows.Clear();
            foreach (ZarasSor z in zarasok)
            {
                int i = dgvZarasok.Rows.Add(z.Nap, Ft(z.Vart), Ft(z.Szamolt), Elojeles(z.Elteres), string.IsNullOrEmpty(z.Megjegyzes) ? "–" : z.Megjegyzes, z.Lezarta + " " + z.Ido);

                Color szin = z.Elteres == 0 ? zold : piros;
                dgvZarasok.Rows[i].Cells[colZElteres.Index].Style.ForeColor = szin;
                dgvZarasok.Rows[i].Cells[colZElteres.Index].Style.SelectionForeColor = szin;
                elteres += z.Elteres;
            }
            dgvZarasok.ClearSelection();

            lblUres.Visible = dgvZarasok.Rows.Count == 0;
            lblOsszesito.Text = zarasok.Count + " lezárt nap · összes eltérés " + Elojeles(elteres);
        }

        private List<BizonylatSor> Kijeloltek()
        {
            return dgvBizonylatok.SelectedRows.Cast<DataGridViewRow>()
                .OrderBy(s => s.Index)
                .Select(s => (BizonylatSor)s.Tag)
                .ToList();
        }

        private void GombokFrissitese()
        {
            int db = dgvBizonylatok.SelectedRows.Count;
            btnLetoltes.Text = db > 1 ? "Kijelöltek letöltése (" + db + ")" : "Kijelöltek letöltése (PDF)";
        }

        private async Task Letoltes(List<BizonylatSor> lista)
        {
            if (lista.Count == 0)
            {
                MessageBox.Show("Jelölj ki legalább egy bizonylatot a táblázatban.", "Letöltés", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Bizonylat> teljes = new List<Bizonylat>();
            btnLetoltes.Enabled = false;
            try
            {
                foreach (BizonylatSor s in lista)
                {
                    teljes.Add(await ApiKliens.BizonylatLekerese(s.Id));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a bizonylatot", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                btnLetoltes.Enabled = true;
            }

            string nev = teljes.Count == 1 ? BizonylatNyomtato.FajlNev(teljes[0].Szam) : "Bizonylatok_" + Tol() + "_" + Ig() + ".pdf";
            try
            {
                BizonylatNyomtato.Letoltes(teljes, nev, this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült menteni a PDF-et", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnFulBizonylatok_Click(object sender, EventArgs e)
        {
            await FulValt(btnFulBizonylatok);
        }

        private async void btnFulLeadasok_Click(object sender, EventArgs e)
        {
            await FulValt(btnFulLeadasok);
        }

        private async void btnFulZarasok_Click(object sender, EventArgs e)
        {
            await FulValt(btnFulZarasok);
        }

        private async void Datum_ValueChanged(object sender, EventArgs e)
        {
            if (!kesz) { return; }

            if (dtpTol.Value.Date > dtpIg.Value.Date)
            {
                kesz = false;
                if (sender == dtpTol)
                {
                    dtpIg.Value = dtpTol.Value;
                }
                else
                {
                    dtpTol.Value = dtpIg.Value;
                }
                kesz = true;
            }

            await Betoltes();
        }

        private void Szuro_Changed(object sender, EventArgs e)
        {
            if (!kesz) { return; }
            BizonylatokMegjelenitese();
        }

        private void dgvBizonylatok_SelectionChanged(object sender, EventArgs e)
        {
            GombokFrissitese();
        }

        private async void dgvBizonylatok_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) { return; }
            await Letoltes(new List<BizonylatSor> { (BizonylatSor)dgvBizonylatok.Rows[e.RowIndex].Tag });
        }

        private async void btnLetoltes_Click(object sender, EventArgs e)
        {
            await Letoltes(Kijeloltek());
        }

        private async void btnSztorno_Click(object sender, EventArgs e)
        {
            List<BizonylatSor> lista = Kijeloltek();
            if (lista.Count != 1)
            {
                MessageBox.Show("Egyszerre egy bizonylatot lehet sztornózni. Jelölj ki pontosan egyet.", "Sztornó", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            BizonylatSor b = lista[0];
            if (b.Sztornozott)
            {
                MessageBox.Show("Ez a bizonylat már sztornózva van.", "Sztornó", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SztornoForm ablak = new SztornoForm(b))
            {
                if (ablak.ShowDialog(this) != DialogResult.OK) { return; }

                try
                {
                    string uzenet = await ApiKliens.BizonylatSztornozasa(b.Id, ablak.Indoklas);
                    MessageBox.Show(uzenet, "Sztornó", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Nem sikerült sztornózni", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            await Betoltes();
        }
    }
}
