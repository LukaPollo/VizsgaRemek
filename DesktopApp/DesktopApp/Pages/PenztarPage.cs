using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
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

            lblFizetendo.Text = Ft(osszeg);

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
            lblVisszajaro.Text = Ft(0);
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

            this.MouseDown += (s, ev) => lstTalalatok.Visible = false;
            KattintasFigyelese(this);

            await DiakokBetoltese();
            txtDiakKereses.Focus();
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

        private void txtDiakKereses_KeyDown(object sender, KeyEventArgs e)
        {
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
            txtDiakKereses.Focus();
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
