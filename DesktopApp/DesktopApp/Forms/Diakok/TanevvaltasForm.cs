using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class TanevvaltasForm : Form
    {
        private List<Osztaly> osztalyok;
        private List<Diak> diakok;
        private List<string> uj9Nevek = new List<string>();
        private List<OsztalyLeptetes> leptetesek = new List<OsztalyLeptetes>();
        private List<string> uj9 = new List<string>();
        private string ujTanev = "";
        private int lepes = 1;

        public TanevvaltasForm(List<Osztaly> osztalyok, List<Diak> diakok)
        {
            InitializeComponent();
            this.osztalyok = osztalyok;
            this.diakok = diakok;
        }

        private async void TanevvaltasForm_Load(object sender, EventArgs e)
        {
            Segedek.Lekerekit(btnTovabb, 8);
            Segedek.LetiltottSzin(btnTovabb, Color.FromArgb(176, 197, 240));
            Segedek.LetiltottSzin(btnVissza, Color.FromArgb(243, 244, 246));

            colUjNev.HeaderCell.Style.ForeColor = Color.FromArgb(61, 111, 224);
            lblFigyelmeztetes.Visible = false;
            btnTovabb.Enabled = false;
            LepesMutatasa();

            string tanev;
            try
            {
                tanev = await ApiKliens.AktivTanev();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Tanévváltás", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
            if (IsDisposed)
            {
                return;
            }

            int kezdo = int.Parse(tanev.Substring(0, 4));
            ujTanev = (kezdo + 1) + "/" + (kezdo + 2).ToString().Substring(2);
            lblTanevek.Text = tanev + " → " + ujTanev;

            foreach (Osztaly o in osztalyok)
            {
                bool vegzos = Vegzos(o);
                int i = dgvLeptetes.Rows.Add(o.Nev, o.Letszam, vegzos ? "–" : KovetkezoNev(o), vegzos, string.IsNullOrEmpty(o.Ofo) ? "–" : o.Ofo);
                dgvLeptetes.Rows[i].Tag = o;
                SorBeallitasa(dgvLeptetes.Rows[i], vegzos);
            }
            dgvLeptetes.ClearSelection();

            uj9Nevek = osztalyok.FindAll(o => o.Evfolyam == 9).ConvertAll(o => o.Nev);
            if (uj9Nevek.Count == 0)
            {
                chkUj9.Text = "Új 9. évfolyamos osztályok létrehozása (idén nincs 9. évfolyam)";
                chkUj9.Checked = false;
                chkUj9.Enabled = false;
            }
            else
            {
                chkUj9.Text = "Új 9. évfolyamos osztályok létrehozása: " + string.Join(", ", uj9Nevek);
            }

            btnTovabb.Enabled = true;
        }

        private string Betujel(string nev)
        {
            return nev.Substring(nev.IndexOf('.') + 1);
        }

        private bool Vegzos(Osztaly o)
        {
            if (o.Evfolyam == 13)
            {
                return true;
            }
            return o.Evfolyam == 12 && !osztalyok.Exists(x => x.Evfolyam == 13 && Betujel(x.Nev) == Betujel(o.Nev));
        }

        private string KovetkezoNev(Osztaly o)
        {
            if (o.Nev.Contains("/"))
            {
                return o.Nev.Substring(o.Nev.IndexOf('/') + 1);
            }
            return (o.Evfolyam + 1) + "." + Betujel(o.Nev);
        }

        private void SorBeallitasa(DataGridViewRow sor, bool vegzos)
        {
            sor.Cells[colUjNev.Index].ReadOnly = vegzos;
            sor.Cells[colUjNev.Index].Style.ForeColor = vegzos ? Color.FromArgb(156, 163, 175) : Color.FromArgb(31, 41, 55);
        }

        private void dgvLeptetes_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvLeptetes.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvLeptetes.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvLeptetes_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colVegzos.Index)
            {
                return;
            }

            DataGridViewRow sor = dgvLeptetes.Rows[e.RowIndex];
            if (sor.Tag == null)
            {
                return;
            }

            bool vegzos = Convert.ToBoolean(sor.Cells[colVegzos.Index].Value);
            sor.Cells[colUjNev.Index].Value = vegzos ? "–" : KovetkezoNev((Osztaly)sor.Tag);
            SorBeallitasa(sor, vegzos);
        }

        private void LepesMutatasa()
        {
            pnlOsztalyok.Visible = lepes == 1;
            pnlOsszegzes.Visible = lepes == 2;
            lblLepes.Text = lepes == 1 ? "1. lépés / 2 · Osztályok" : "2. lépés / 2 · Összegzés";
            btnVissza.Enabled = lepes == 2;
            btnTovabb.Text = lepes == 1 ? "Tovább ›" : "Tanévváltás indítása";
        }

        private string Ellenorzes()
        {
            List<string> nevek = new List<string>();

            foreach (DataGridViewRow sor in dgvLeptetes.Rows)
            {
                if (Convert.ToBoolean(sor.Cells[colVegzos.Index].Value))
                {
                    continue;
                }

                string nev = Convert.ToString(sor.Cells[colUjNev.Index].Value).Trim().ToUpper();
                Match m = Regex.Match(nev, @"^(\d{1,2}/)?(\d{1,2})\.([A-Z]{1,3})$");
                if (!m.Success)
                {
                    return "Hibás osztálynév: " + (nev == "" ? "(üres)" : nev) + "\n\nHelyes formátum pl. 10.A, 11.BH vagy 1/9.E.";
                }

                int evfolyam = int.Parse(m.Groups[2].Value);
                if (evfolyam < 9 || evfolyam > 13)
                {
                    return "Hibás évfolyam: " + nev + "\n\nAz évfolyam 9 és 13 között lehet.";
                }
                if (nevek.Contains(nev))
                {
                    return "Két osztály is ezt a nevet kapná: " + nev;
                }

                nevek.Add(nev);
                sor.Cells[colUjNev.Index].Value = nev;
            }

            return null;
        }

        private void AdatokOsszegyujtese()
        {
            leptetesek.Clear();
            List<string> ujNevek = new List<string>();

            foreach (DataGridViewRow sor in dgvLeptetes.Rows)
            {
                Osztaly o = (Osztaly)sor.Tag;
                bool vegzos = Convert.ToBoolean(sor.Cells[colVegzos.Index].Value);
                string nev = vegzos ? "" : Convert.ToString(sor.Cells[colUjNev.Index].Value);

                leptetesek.Add(new OsztalyLeptetes { Id = o.Id, UjNev = nev, Vegzos = vegzos });
                if (!vegzos)
                {
                    ujNevek.Add(nev);
                }
            }

            uj9 = chkUj9.Checked ? uj9Nevek.FindAll(n => !ujNevek.Contains(n)) : new List<string>();
        }

        private void OsszegzesKeszitese()
        {
            int lepo = leptetesek.FindAll(l => !l.Vegzos).Count;
            List<int> vegzosIdk = leptetesek.FindAll(l => l.Vegzos).ConvertAll(l => l.Id);
            List<Diak> vegzosDiakok = diakok.FindAll(d => d.Aktiv && vegzosIdk.Contains(d.OsztalyId));

            string szoveg = "Az új tanév: " + ujTanev + "\n\n";
            szoveg += "•  " + lepo + " osztály lép egy évfolyammal feljebb.\n";
            szoveg += "•  " + vegzosIdk.Count + " végzős osztály " + vegzosDiakok.Count + " diákja archiválódik, és letiltódik az app fiókjuk.\n";
            if (uj9.Count > 0)
            {
                szoveg += "•  Új 9. évfolyamos osztályok: " + string.Join(", ", uj9) + "\n";
            }
            szoveg += chkOfok.Checked ? "•  Az ofők és a helyettesek átkerülnek az új osztályokba." : "•  Az új osztályoknak nem lesz ofője. Utólag a jobb klikkes Osztály szerkesztése… menüben adhatod meg.";
            lblOsszegzes.Text = szoveg;

            List<Diak> tartozok = vegzosDiakok.FindAll(d => d.Hatralek > 0);
            lblFigyelmeztetes.Visible = tartozok.Count > 0;
            if (tartozok.Count == 0)
            {
                return;
            }

            CultureInfo magyar = new CultureInfo("hu-HU");
            string figyelmeztetes = "A végzős diákok közül " + tartozok.Count + "-nek van tartozása:\n";
            for (int i = 0; i < tartozok.Count && i < 4; i++)
            {
                figyelmeztetes += tartozok[i].Nev + " (" + tartozok[i].Osztaly + ") – " + tartozok[i].Hatralek.ToString("N0", magyar) + " Ft\n";
            }
            if (tartozok.Count > 4)
            {
                figyelmeztetes += "… és még " + (tartozok.Count - 4) + " diák\n";
            }
            figyelmeztetes += "Archiválás után is be tudják fizetni a Pénztárban.";
            lblFigyelmeztetes.Text = figyelmeztetes;
        }

        private async void btnTovabb_Click(object sender, EventArgs e)
        {
            if (lepes == 1)
            {
                dgvLeptetes.EndEdit();
                string hiba = Ellenorzes();
                if (hiba != null)
                {
                    MessageBox.Show(hiba, "Tanévváltás", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AdatokOsszegyujtese();
                OsszegzesKeszitese();
                lepes = 2;
                LepesMutatasa();
                return;
            }

            DialogResult valasz = MessageBox.Show("Biztosan elindítod a tanévváltást? Ezt nem lehet visszavonni.", "Tanévváltás", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            btnTovabb.Enabled = false;
            btnVissza.Enabled = false;
            btnMegse.Enabled = false;

            try
            {
                await ApiKliens.TanevValtas(leptetesek, uj9, chkOfok.Checked);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült a tanévváltás", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnTovabb.Enabled = true;
                btnVissza.Enabled = true;
                btnMegse.Enabled = true;
                return;
            }

            MessageBox.Show("A tanévváltás kész. Az aktív tanév: " + ujTanev + ".", "Tanévváltás", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        private void btnVissza_Click(object sender, EventArgs e)
        {
            lepes = 1;
            LepesMutatasa();
        }
    }
}