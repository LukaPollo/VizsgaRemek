using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class RendelesForm : Form
    {
        private Kerelem kerelem;
        private Kotelezettseg kotelezettseg;
        private List<int> arak = new List<int>();
        private CultureInfo magyar = new CultureInfo("hu-HU");
        private bool betoltve;

        public RendelesForm(Kerelem kerelem, Kotelezettseg kotelezettseg)
        {
            InitializeComponent();
            Segedek.Lekerekit(btnMentes, 8);
            this.kerelem = kerelem;
            this.kotelezettseg = kotelezettseg;
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private async void RendelesForm_Load(object sender, EventArgs e)
        {
            lblDiak.Text = kotelezettseg.Nev + " · " + kotelezettseg.Osztaly;
            lblFizetve.Text = "Eddig befizetve: " + Ft(kotelezettseg.Befizetve);
            if (kotelezettseg.Kedvezmeny > 0)
            {
                lblFizetve.Text += " · kedvezmény: " + Ft(kotelezettseg.Kedvezmeny);
            }
            btnMentes.Enabled = false;

            List<KerelemTetel> tetelek;
            List<RendelesSor> meglevo;
            try
            {
                tetelek = await ApiKliens.KerelemTetelei(kerelem.Id);
                meglevo = await ApiKliens.RendelesLekerese(kerelem.Id, kotelezettseg.Id);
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

            foreach (KerelemTetel t in tetelek)
            {
                if (t.Valtozatok.Count == 0)
                {
                    SorHozzaad(t, null, meglevo);
                }
                foreach (Valtozat v in t.Valtozatok)
                {
                    SorHozzaad(t, v, meglevo);
                }
            }
            dgvSorok.ClearSelection();

            betoltve = true;
            Osszesites();
            btnMentes.Enabled = true;
        }

        private void SorHozzaad(KerelemTetel t, Valtozat v, List<RendelesSor> meglevo)
        {
            int valtozatId = v == null ? 0 : v.Id;
            int ar = v == null ? t.Ar : Math.Max(1, t.Ar + v.ArKulonbseg);

            int db = 0;
            foreach (RendelesSor s in meglevo)
            {
                if (s.TermekId == t.TermekId && s.ValtozatId == valtozatId)
                {
                    db = s.Db;
                }
            }

            int sor = dgvSorok.Rows.Add(t.Nev, v == null ? "–" : v.Nev, Ft(ar), t.MaxDb, db);
            dgvSorok.Rows[sor].Tag = new RendelesSor { TermekId = t.TermekId, ValtozatId = valtozatId };
            arak.Add(ar);
        }

        private bool DarabOlvasas(DataGridViewRow sor, out int db)
        {
            string szoveg = Convert.ToString(sor.Cells[colDb.Index].Value).Trim();
            if (szoveg == "")
            {
                db = 0;
                return true;
            }
            return int.TryParse(szoveg, out db) && db >= 0 && db <= 20;
        }

        private void Osszesites()
        {
            int osszeg = 0;
            foreach (DataGridViewRow sor in dgvSorok.Rows)
            {
                int db;
                if (DarabOlvasas(sor, out db))
                {
                    osszeg += db * arak[sor.Index];
                }
            }
            lblOsszesen.Text = "Összesen: " + Ft(osszeg);
        }

        private void dgvSorok_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (betoltve)
            {
                Osszesites();
            }
        }

        private void Hiba(string szoveg)
        {
            lblHiba.Text = szoveg;
            lblHiba.Visible = true;
        }

        private async void btnMentes_Click(object sender, EventArgs e)
        {
            lblHiba.Visible = false;
            dgvSorok.EndEdit();

            List<RendelesSor> sorok = new List<RendelesSor>();
            foreach (DataGridViewRow sor in dgvSorok.Rows)
            {
                int db;
                if (!DarabOlvasas(sor, out db))
                {
                    Hiba("A darabszám 0 és 20 közötti egész szám legyen.");
                    return;
                }

                RendelesSor alap = (RendelesSor)sor.Tag;
                if (db > 0)
                {
                    sorok.Add(new RendelesSor { TermekId = alap.TermekId, ValtozatId = alap.ValtozatId, Db = db });
                }
            }

            btnMentes.Enabled = false;
            try
            {
                await ApiKliens.RendelesMentese(kerelem.Id, kotelezettseg.Id, sorok);
            }
            catch (Exception ex)
            {
                Hiba(ex.Message);
                btnMentes.Enabled = true;
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}
