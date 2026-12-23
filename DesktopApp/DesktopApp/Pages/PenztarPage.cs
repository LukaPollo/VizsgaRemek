using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DesktopApp.DTO;


namespace DesktopApp.Forms
{
    public partial class PenztarPage : UserControl
    {
        private List<Diak> diakok = new List<Diak>();
        private CultureInfo magyar = new CultureInfo("hu-HU");

        private Diak kivalasztottDiak;
        private bool betoltes = false;
        private string mod = "cash";
        private int fizetendo = 0;
        private List<string> hianyzoAdatok = new List<string>();
        private bool maLezarva = false;
        private bool diakokBetoltve = false;
        private int varakozoDiakId = 0;

        public PenztarPage()
        {
            InitializeComponent();
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private async Task DiakokBetoltese()
        {
            try
            {
                List<Osztaly> osztalyok = await ApiKliens.OsztalyokLekerese();
                List<Diak> mind = await ApiKliens.DiakokLekerese();

                diakok = mind.Where(d => d.Aktiv).ToList();
                foreach (Diak d in diakok)
                {
                    Osztaly o = osztalyok.FirstOrDefault(x => x.Id == d.OsztalyId);
                    d.Ofo = o != null && !string.IsNullOrEmpty(o.Ofo) ? o.Ofo : "–";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a diákokat", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string Szam(string szoveg)
        {
            return szoveg.Replace(" ", "").Replace("\u00A0", "").Replace("\u202F", "").Replace("Ft", "");
        }

        private bool Jelolt(DataGridViewRow sor)
        {
            return Equals(sor.Cells[colTJelol.Index].Value, true);
        }

        private int MostFizet(DataGridViewRow sor)
        {
            object ertek = sor.Cells[colTMostFizet.Index].Value;
            int osszeg;
            return ertek != null && int.TryParse(Szam(ertek.ToString()), out osszeg) ? osszeg : 0;
        }

        private async Task TetelekBetoltese(Diak d)
        {
            dgvTetelek.Rows.Clear();
            Osszesites();
            lblTetelekInfo.Text = "Tételek betöltése…";

            try
            {
                List<NyitottTetel> lista = await ApiKliens.NyitottTetelekLekerese(d.Id);
                if (kivalasztottDiak != d) { return; }

                betoltes = true;
                foreach (NyitottTetel t in lista)
                {
                    string reszlet = t.TipusNev;
                    if (t.Befizetve > 0) { reszlet += " · " + Ft(t.Befizetve) + " befizetve"; }
                    if (t.Ofonel > 0) { reszlet += " · ebből ofőnél " + Ft(t.Ofonel); }

                    string hatarido = t.Hatarido == null ? "–" : t.Lejart ? t.Hatarido + Environment.NewLine + "lejárt" : t.Hatarido;

                    int i = dgvTetelek.Rows.Add(true, t.Cim + Environment.NewLine + reszlet, hatarido, Ft(t.Hatralek), t.Hatralek.ToString("N0", magyar));
                    dgvTetelek.Rows[i].Tag = t;
                    if (t.Lejart)
                    {
                        dgvTetelek.Rows[i].Cells[colTHatarido.Index].Style.ForeColor = Color.FromArgb(185, 28, 28);
                    }
                }
                betoltes = false;
            }
            catch (Exception ex)
            {
                betoltes = false;
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a tételeket", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            dgvTetelek.ClearSelection();
            Osszesites();
        }

        private void Osszesites()
        {
            int db = 0;
            int osszeg = 0;
            foreach (DataGridViewRow sor in dgvTetelek.Rows)
            {
                if (Jelolt(sor))
                {
                    db++;
                    osszeg += MostFizet(sor);
                }
            }

            fizetendo = osszeg;
            lblFizetendo.Text = Ft(osszeg);
            Szamolas();

            int sorok = dgvTetelek.Rows.Count;
            lnkOsszes.Visible = sorok > 0;
            lnkOsszes.Text = sorok > 0 && db == sorok ? "Kijelölés törlése" : "Összes kijelölése";

            if (kivalasztottDiak == null)
            {
                lblTetelekInfo.Text = "Válassz diákot, és itt látod a fizethető tételeit.";
            }
            else if (sorok == 0)
            {
                lblTetelekInfo.Text = "Ennek a diáknak nincs fizethető tétele.";
            }
            else
            {
                lblTetelekInfo.Text = db + " tétel kijelölve · a „Most fizet” átírható, ha csak egy részét fizeti ki";
            }
        }

        private async Task LeadasokSzama()
        {
            int db = 0;
            try
            {
                List<Leadas> leadasok = await ApiKliens.LeadasokLekerese();
                db = leadasok.Count;
            }
            catch (Exception)
            {
                db = 0;
            }

            btnLeadasok.Text = db > 0 ? "Leadások (" + db + ")" : "Leadások";
            btnLeadasok.ForeColor = db > 0 ? Color.FromArgb(185, 28, 28) : Color.FromArgb(31, 41, 55);
            btnLeadasok.FlatAppearance.BorderColor = db > 0 ? Color.FromArgb(185, 28, 28) : Color.FromArgb(217, 221, 229);
            btnLeadasok.Font = new Font(btnLeadasok.Font, db > 0 ? FontStyle.Bold : FontStyle.Regular);
        }

        private async Task AdatokEllenorzese()
        {
            try
            {
                PenztarAllapot allapot = await ApiKliens.PenztarAllapotLekerese();
                hianyzoAdatok = allapot.Hianyzik;
                maLezarva = allapot.MaLezarva;
            }
            catch (Exception)
            {
                hianyzoAdatok = new List<string>();
                maLezarva = false;
            }

            if (maLezarva)
            {
                lblKovetkezo.Text = "A mai pénztári nap le van zárva, ma már nem rögzíthető befizetés.";
                lblKovetkezo.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else if (hianyzoAdatok.Count > 0)
            {
                lblKovetkezo.Text = "Nem rögzíthető befizetés – hiányzik: " + string.Join(", ", hianyzoAdatok);
                lblKovetkezo.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else
            {
                lblKovetkezo.Text = "A bizonylatszámot a rögzítéskor kapja.";
                lblKovetkezo.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private async Task BizonylatNyomtatasa(int id)
        {
            try
            {
                Bizonylat b = await ApiKliens.BizonylatLekerese(id);
                BizonylatNyomtato.Elonezet(b, this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a bizonylatot", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int Beolvas(TextBox txt)
        {
            int osszeg;
            return int.TryParse(Szam(txt.Text), out osszeg) && osszeg > 0 ? osszeg : 0;
        }

        private int Utalas()
        {
            return mod == "transfer" ? fizetendo : mod == "mixed" ? Beolvas(txtUtalas) : 0;
        }

        private void ModGomb(Button gomb, bool kivalasztva)
        {
            gomb.BackColor = kivalasztva ? Color.FromArgb(61, 111, 224) : Color.White;
            gomb.ForeColor = kivalasztva ? Color.White : Color.FromArgb(31, 41, 55);
            gomb.FlatAppearance.BorderColor = kivalasztva ? Color.FromArgb(61, 111, 224) : Color.FromArgb(209, 213, 219);
        }

        private void ModValtas(string uj)
        {
            mod = uj;
            ModGomb(btnKeszpenz, mod == "cash");
            ModGomb(btnUtalas, mod == "transfer");
            ModGomb(btnVegyes, mod == "mixed");

            pnlUtalasSor.Visible = mod == "mixed";
            pnlKeszpenzSor.Visible = mod != "transfer";
            flpMezok.PerformLayout();
            Szamolas();
        }

        private void Szamolas()
        {
            int keszpenz = fizetendo - Utalas();
            int kapott = Beolvas(txtKapott);

            lblKapottCim.Text = "Kapott készpénz (Ft) – ebből fizetendő: " + Ft(Math.Max(keszpenz, 0));

            if (kapott == 0)
            {
                lblVisszajaro.Text = Ft(0);
                lblVisszajaro.ForeColor = Color.FromArgb(107, 114, 128);
            }
            else if (kapott < keszpenz)
            {
                lblVisszajaro.Text = "Még " + Ft(keszpenz - kapott) + " hiányzik";
                lblVisszajaro.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else
            {
                lblVisszajaro.Text = Ft(kapott - keszpenz);
                lblVisszajaro.ForeColor = Color.FromArgb(15, 110, 86);
            }
        }

        private void UrlapTorlese()
        {
            txtKapott.Text = "";
            txtUtalas.Text = "";
            txtMegjegyzes.Text = "";
            ModValtas("cash");
        }

        private async void DiakBetoltese(Diak d)
        {
            kivalasztottDiak = d;

            btnDiakMonogram.Text = d.Monogram();
            btnDiakMonogram.Visible = true;
            lblDiakNev.Text = d.Nev;
            lblDiakInfo.Text = d.Osztaly + " · belső kód: " + d.Kod + " · ofő: " + d.Ofo;

            lstTalalatok.Visible = false;
            txtDiakKereses.Text = "";

            lblHatralekCim.Visible = true;
            lblHatralek.Visible = true;
            lblHatralek.Text = d.Hatralek > 0 ? Ft(d.Hatralek) : "Nincs tartozás";
            lblHatralek.ForeColor = d.Hatralek > 0 ? Color.FromArgb(185, 28, 28) : Color.FromArgb(15, 110, 86);

            await TetelekBetoltese(d);
        }

        private void NincsDiak()
        {
            kivalasztottDiak = null;
            btnDiakMonogram.Visible = false;
            lblDiakNev.Text = "Nincs kiválasztott diák";
            lblDiakInfo.Text = "Keress rá névvel, kóddal vagy osztállyal, vagy olvasd be a QR-kódját.";

            lblHatralekCim.Visible = false;
            lblHatralek.Visible = false;

            dgvTetelek.Rows.Clear();
            Osszesites();
        }

        private void ListaElhelyezese()
        {
            Point hely = this.PointToClient(txtDiakKereses.Parent.PointToScreen(txtDiakKereses.Location));

            lstTalalatok.Location = new Point(hely.X, hely.Y + txtDiakKereses.Height + 4);
            lstTalalatok.Width = txtDiakKereses.Width;
            lstTalalatok.Height = Math.Min(lstTalalatok.Items.Count, 8) * lstTalalatok.ItemHeight + 6;
            lstTalalatok.BringToFront();
        }

        private async void PenztarPage_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtDiakKereses, 41);
            Segedek.Mezo(txtUtalas, 41);
            Segedek.Mezo(txtKapott, 41);
            Segedek.Mezo(txtMegjegyzes, 36);
            Segedek.Lekerekit(pnlBefizetes, 10);
            Segedek.Lekerekit(pnlTetelek, 10);
            Segedek.Lekerekit(pnlDiak, 10);
            Segedek.Lekerekit(pnlOsszeg, 8);
            Segedek.Kor(btnDiakMonogram);
            Segedek.Helyorzo(txtDiakKereses, "Keresés: diák neve, kódja vagy osztálya…");
            colTKerelem.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colTHatarido.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            NincsDiak();
            ModValtas("cash");

            this.MouseDown += (s, ev) => lstTalalatok.Visible = false;
            KattintasFigyelese(this);

            await DiakokBetoltese();
            await LeadasokSzama();
            await AdatokEllenorzese();
            diakokBetoltve = true;
            txtDiakKereses.Focus();

            if (varakozoDiakId > 0)
            {
                DiakMegnyitasa(varakozoDiakId);
                varakozoDiakId = 0;
            }
        }

        private void txtDiakKereses_TextChanged(object sender, EventArgs e)
        {
            string keres = txtDiakKereses.Text.Trim().ToLower();

            lstTalalatok.BeginUpdate();
            lstTalalatok.Items.Clear();
            if (keres.Length >= 2)
            {
                foreach (Diak d in diakok)
                {
                    if (d.Nev.ToLower().Contains(keres) || d.Kod.ToLower().Contains(keres) || d.Osztaly.ToLower() == keres)
                    {
                        lstTalalatok.Items.Add(d);
                    }
                }
            }
            lstTalalatok.EndUpdate();

            if (lstTalalatok.Items.Count > 0)
            {
                lstTalalatok.SelectedIndex = 0;
                ListaElhelyezese();
                lstTalalatok.Visible = true;
            }
            else
            {
                lstTalalatok.Visible = false;
            }
        }

        public void DiakMegnyitasa(int diakId)
        {
            if (!diakokBetoltve)
            {
                varakozoDiakId = diakId;
                return;
            }

            Diak d = diakok.FirstOrDefault(x => x.Id == diakId);
            if (d == null)
            {
                MessageBox.Show("Ez a diák nem található az aktív diákok között.", "Pénztár", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DiakBetoltese(d);
        }

        private string QrSzoveg(string szoveg)
        {
            string tisztitott = szoveg.Trim().ToLower().Replace('ö', '0');
            return Regex.IsMatch(tisztitott, "^[0-9a-f]{32}$") ? tisztitott : null;
        }

        private async void QrBeolvasas(string token)
        {
            lstTalalatok.Visible = false;
            txtDiakKereses.Text = "";

            try
            {
                int diakId = await ApiKliens.DiakQrAlapjan(token);
                DiakMegnyitasa(diakId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "QR-kód", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiakKereses.Focus();
            }
        }

        private void txtDiakKereses_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string qr = QrSzoveg(txtDiakKereses.Text);
                if (qr != null)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    QrBeolvasas(qr);
                    return;
                }
            }

            if (!lstTalalatok.Visible) { return; }

            if (e.KeyCode == Keys.Down && lstTalalatok.SelectedIndex < lstTalalatok.Items.Count - 1)
            {
                lstTalalatok.SelectedIndex++;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && lstTalalatok.SelectedIndex > 0)
            {
                lstTalalatok.SelectedIndex--;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                DiakBetoltese((Diak)lstTalalatok.SelectedItem);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                lstTalalatok.Visible = false;
            }
        }

        private void lstTalalatok_Click(object sender, EventArgs e)
        {
            if (lstTalalatok.SelectedItem != null)
            {
                DiakBetoltese((Diak)lstTalalatok.SelectedItem);
            }
        }

        private void KattintasFigyelese(Control szulo)
        {
            foreach (Control c in szulo.Controls)
            {
                if (c == txtDiakKereses || c == lstTalalatok) { continue; }

                c.MouseDown += (s, e) => lstTalalatok.Visible = false;
                KattintasFigyelese(c);
            }
        }

        private void txtDiakKereses_Leave(object sender, EventArgs e)
        {
            BeginInvoke((Action)(() =>
            {
                if (!lstTalalatok.Focused)
                {
                    lstTalalatok.Visible = false;
                }
            }));
        }

        private void txtDiakKereses_Enter(object sender, EventArgs e)
        {
            if (lstTalalatok.Items.Count > 0)
            {
                ListaElhelyezese();
                lstTalalatok.Visible = true;
            }
        }

        private void btnQr_Click(object sender, EventArgs e)
        {
            txtDiakKereses.Text = "";
            txtDiakKereses.Focus();
            if (kivalasztottDiak == null)
            {
                lblDiakInfo.Text = "Olvasd be a diák QR-kódját a kézi olvasóval: a kód a keresőbe kerül, és a diák magától betöltődik.";
            }
        }

        private void dgvTetelek_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvTetelek.IsCurrentCellDirty && dgvTetelek.CurrentCell.ColumnIndex == colTJelol.Index)
            {
                dgvTetelek.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvTetelek_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (betoltes || e.RowIndex < 0) { return; }

            DataGridViewRow sor = dgvTetelek.Rows[e.RowIndex];
            if (e.ColumnIndex == colTJelol.Index)
            {
                NyitottTetel t = (NyitottTetel)sor.Tag;
                betoltes = true;
                sor.Cells[colTMostFizet.Index].Value = Jelolt(sor) ? t.Hatralek.ToString("N0", magyar) : "";
                betoltes = false;
            }
            Osszesites();
        }

        private void dgvTetelek_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (betoltes || e.ColumnIndex != colTMostFizet.Index) { return; }

            DataGridViewRow sor = dgvTetelek.Rows[e.RowIndex];
            NyitottTetel t = (NyitottTetel)sor.Tag;
            string szoveg = Szam(e.FormattedValue.ToString());
            int osszeg;

            if (szoveg != "" && (!int.TryParse(szoveg, out osszeg) || osszeg < 1 || osszeg > t.Hatralek))
            {
                sor.ErrorText = "1 és " + Ft(t.Hatralek) + " között adhatsz meg összeget.";
                e.Cancel = true;
            }
        }

        private void dgvTetelek_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow sor = dgvTetelek.Rows[e.RowIndex];
            sor.ErrorText = "";
            if (e.ColumnIndex != colTMostFizet.Index) { return; }

            int osszeg = MostFizet(sor);
            betoltes = true;
            sor.Cells[colTMostFizet.Index].Value = osszeg > 0 ? osszeg.ToString("N0", magyar) : "";
            sor.Cells[colTJelol.Index].Value = osszeg > 0;
            betoltes = false;
            Osszesites();
        }

        private async void btnLeadasok_Click(object sender, EventArgs e)
        {
            using (LeadasokForm ablak = new LeadasokForm())
            {
                ablak.ShowDialog(this);
            }

            await LeadasokSzama();
            if (kivalasztottDiak != null)
            {
                DiakBetoltese(kivalasztottDiak);
            }
        }

        private async void btnNapiZaras_Click(object sender, EventArgs e)
        {
            using (NapiZarasForm ablak = new NapiZarasForm())
            {
                ablak.ShowDialog(this);
            }

            await AdatokEllenorzese();
        }

        private void btnKeszpenz_Click(object sender, EventArgs e)
        {
            ModValtas("cash");
        }

        private void btnUtalas_Click(object sender, EventArgs e)
        {
            ModValtas("transfer");
        }

        private void btnVegyes_Click(object sender, EventArgs e)
        {
            ModValtas("mixed");
            txtUtalas.Focus();
        }

        private void Penzmezo_TextChanged(object sender, EventArgs e)
        {
            Szamolas();
        }

        private async void btnRogzites_Click(object sender, EventArgs e)
        {
            if (maLezarva)
            {
                MessageBox.Show("A mai pénztári nap már le van zárva, ma már nem rögzíthető befizetés.", "Lezárt nap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (hianyzoAdatok.Count > 0)
            {
                MessageBox.Show("Nem állítható ki bizonylat, mert hiányoznak az iskola adatai: " + string.Join(", ", hianyzoAdatok) + "." + Environment.NewLine + Environment.NewLine
                    + "Amíg ezek nincsenek megadva, a pénztár nem rögzít befizetést.", "Hiányzó iskolai adatok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (kivalasztottDiak == null)
            {
                MessageBox.Show("Előbb válassz diákot.", "Befizetés", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dgvTetelek.IsCurrentCellInEditMode && !dgvTetelek.EndEdit())
            {
                return;
            }
            if (fizetendo == 0)
            {
                MessageBox.Show("Jelölj ki legalább egy tételt.", "Befizetés", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int utalas = Utalas();
            int keszpenz = fizetendo - utalas;
            int kapott = Beolvas(txtKapott);

            if (mod == "mixed" && (utalas == 0 || utalas >= fizetendo))
            {
                MessageBox.Show("Vegyes fizetésnél az utalás 1 Ft és " + Ft(fizetendo - 1) + " között lehet.", "Befizetés", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUtalas.Focus();
                return;
            }
            if (keszpenz > 0 && kapott > 0 && kapott < keszpenz)
            {
                MessageBox.Show("A kapott készpénz kevesebb, mint a fizetendő (" + Ft(keszpenz) + ").", "Befizetés", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKapott.Focus();
                return;
            }

            string modNev = mod == "cash" ? "készpénz" : mod == "transfer" ? "utalás" : "vegyes (" + Ft(keszpenz) + " készpénz, " + Ft(utalas) + " utalás)";
            string kerdes = kivalasztottDiak.Nev + " (" + kivalasztottDiak.Osztaly + ")" + Environment.NewLine
                + "Összeg: " + Ft(fizetendo) + Environment.NewLine
                + "Fizetési mód: " + modNev + Environment.NewLine + Environment.NewLine
                + "Rögzíted a befizetést?";
            if (MessageBox.Show(kerdes, "Befizetés rögzítése", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var tetelek = dgvTetelek.Rows.Cast<DataGridViewRow>()
                .Where(s => Jelolt(s) && MostFizet(s) > 0)
                .Select(s => new { kotelezettsegId = ((NyitottTetel)s.Tag).Id, osszeg = MostFizet(s) })
                .ToList();

            Diak d = kivalasztottDiak;
            int visszajaro = kapott > keszpenz ? kapott - keszpenz : 0;
            btnRogzites.Enabled = false;
            btnRogzites.Text = "Rögzítés…";

            try
            {
                RogzitettBizonylat b = await ApiKliens.BefizetesRogzitese(new
                {
                    diakId = d.Id,
                    tetelek = tetelek,
                    keszpenz = keszpenz,
                    utalas = utalas,
                    megjegyzes = txtMegjegyzes.Text.Trim()
                });

                lblKovetkezo.Text = "Utolsó bizonylat: " + b.Szam + " · " + d.Nev + " · " + Ft(b.Osszeg);
                string uzenet = "Bizonylatszám: " + b.Szam + Environment.NewLine + "Összeg: " + Ft(b.Osszeg);
                if (visszajaro > 0)
                {
                    uzenet += Environment.NewLine + "Visszajáró: " + Ft(visszajaro);
                }
                uzenet += Environment.NewLine + Environment.NewLine + "Nyomtatod a bizonylatot?";
                if (MessageBox.Show(uzenet, "Befizetés rögzítve", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    await BizonylatNyomtatasa(b.Id);
                }

                d.Hatralek = Math.Max(d.Hatralek - b.Osszeg, 0);
                UrlapTorlese();
                DiakBetoltese(d);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült rögzíteni a befizetést", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRogzites.Enabled = true;
                btnRogzites.Text = "Befizetés rögzítése és bizonylat";
            }
        }

        private void lnkOsszes_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            bool mind = dgvTetelek.Rows.Cast<DataGridViewRow>().All(s => Jelolt(s));
            foreach (DataGridViewRow sor in dgvTetelek.Rows)
            {
                sor.Cells[colTJelol.Index].Value = !mind;
            }
        }
    }
}
