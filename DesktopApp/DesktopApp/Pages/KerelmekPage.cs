using DesktopApp.DTO;
using DesktopApp.Forms;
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

namespace DesktopApp.Pages
{
    public partial class KerelmekPage : UserControl
    {
        private List<Kerelem> kerelmek = new List<Kerelem>();
        private Panel kijeloltKartya;
        private string[] allapotok = { "", "draft", "open", "closed", "cancelled" };
        private CultureInfo magyar = new CultureInfo("hu-HU");
        private Button aktivFul;
        private List<Kotelezettseg> kotelezettsegek = new List<Kotelezettseg>();
        private string[] diakAllapotok = { "", "open", "with_teacher", "partial", "paid", "waived", "late" };
        private bool betoltes;

        public KerelmekPage()
        {
            InitializeComponent();
        }

        private void KartyaHozzaad(Kerelem k)
        {
            int szel = flpKerelmek.ClientSize.Width - 25;

            Panel kartya = new Panel();
            kartya.Size = new Size(szel, 74);
            kartya.BackColor = Color.White;
            kartya.Margin = new Padding(0, 0, 0, 6);
            kartya.Cursor = Cursors.Hand;
            kartya.Tag = k;
            Segedek.Lekerekit(kartya, 8);

            Label lblNev = new Label();
            lblNev.Text = k.Cim;
            lblNev.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblNev.ForeColor = Color.FromArgb(17, 24, 39);
            lblNev.BackColor = Color.Transparent;
            lblNev.AutoSize = false;
            lblNev.AutoEllipsis = true;
            lblNev.Location = new Point(10, 8);
            lblNev.Size = new Size(szel - 20, 22);

            Label lblInfo = new Label();
            lblInfo.Text = KartyaInfo(k);
            lblInfo.Font = new Font("Segoe UI", 8.5f);
            lblInfo.ForeColor = k.Lejart ? Color.FromArgb(220, 38, 38) : Color.FromArgb(107, 114, 128);
            lblInfo.BackColor = Color.Transparent;
            lblInfo.AutoSize = false;
            lblInfo.AutoEllipsis = true;
            lblInfo.Location = new Point(10, 30);
            lblInfo.Size = new Size(szel - 20, 18);

            Panel sav = new Panel();
            sav.BackColor = Color.FromArgb(229, 231, 235);
            sav.Location = new Point(10, 56);
            sav.Size = new Size(szel - 60, 8);

            Panel toltes = new Panel();
            toltes.BackColor = Color.FromArgb(61, 111, 224);
            toltes.Size = new Size(sav.Width * k.Szazalek / 100, 8);
            sav.Controls.Add(toltes);

            Label lblSzazalek = new Label();
            lblSzazalek.Text = k.Szazalek + "%";
            lblSzazalek.Font = new Font("Segoe UI", 8f);
            lblSzazalek.ForeColor = Color.FromArgb(107, 114, 128);
            lblSzazalek.BackColor = Color.Transparent;
            lblSzazalek.AutoSize = true;
            lblSzazalek.Location = new Point(szel - 44, 51);

            kartya.Controls.Add(lblNev);
            kartya.Controls.Add(lblInfo);
            kartya.Controls.Add(sav);
            kartya.Controls.Add(lblSzazalek);

            MouseEventHandler kattintas = (s, e) =>
            {
                Kivalaszt(kartya);
                if (e.Button == MouseButtons.Right)
                {
                    if (k.Allapot != "cancelled")
                    {
                        MenuFrissitese(k);
                        cmsKerelem.Show(Cursor.Position);
                    }
                }
            };
            kartya.MouseDown += kattintas;
            toltes.MouseDown += kattintas;
            foreach (Control c in kartya.Controls)
            {
                c.MouseDown += kattintas;
            }
            EventHandler dupla = (s, e) => KerelemSzerkesztese(k);
            kartya.DoubleClick += dupla;
            foreach (Control c in kartya.Controls)
            {
                c.DoubleClick += dupla;
            }
            toltes.DoubleClick += dupla;

            flpKerelmek.Controls.Add(kartya);
        }

        private string KartyaInfo(Kerelem k)
        {
            string elso = k.Allapot == "open" ? k.TipusNev : k.AllapotNev;
            string info = elso + " · " + (k.Osztalyok ?? "nincs osztály");
            return k.Hatarido != null ? info + " · " + k.Hatarido : info;
        }

        private Kerelem KijeloltKerelem()
        {
            return kijeloltKartya != null ? (Kerelem)kijeloltKartya.Tag : null;
        }

        private void Kivalaszt(Panel kartya)
        {
            if (kartya != null && kartya == kijeloltKartya)
            {
                return;
            }
            if (kijeloltKartya != null)
            {
                kijeloltKartya.BackColor = Color.White;
            }
            kijeloltKartya = kartya;
            if (kartya != null)
            {
                kartya.BackColor = Color.FromArgb(238, 242, 251);
            }
            ReszletekFrissitese();
        }

        private async void ReszletekFrissitese()
        {
            Kerelem k = KijeloltKerelem();
            lblNincsKijelolve.Visible = k == null;
            if (k == null)
            {
                return;
            }

            string info = k.TipusNev + " · " + k.AllapotNev;
            if (k.Osszeg > 0)
            {
                info += " · " + k.Osszeg.ToString("N0", magyar) + " Ft / fő";
            }
            if (k.Hatarido != null)
            {
                info += " · határidő: " + k.Hatarido + (k.Lejart ? " (lejárt)" : "");
            }
            if (k.Tetelek != null)
            {
                info += " · " + k.Tetelek;
            }
            info += " · " + (k.Osztalyok ?? "nincs osztály");

            lblReszletCim.Text = k.Cim;
            lblReszletInfo.Text = info;
            btnFulRendelesek.Visible = k.Tipus != "payment";
            btnFulTargyak.Visible = k.Tipus != "payment";
            FulValt(btnFulDiakok, pnlFulDiakok);
            colRendeles.Visible = k.Tipus != "payment";
            await KotelezettsegekBetoltese(k.Id);
            if (k.Tipus != "payment")
            {
                await RendelesekBetoltese(k);
                await TargyakBetoltese(k);
            }
        }

        private void MenuFrissitese(Kerelem k)
        {
            bool aktiv = k.Allapot == "draft" || k.Allapot == "open";
            tsmiSzerkesztes.Visible = aktiv;
            tsmiMegnyitas.Visible = k.Allapot == "draft";
            tsmiLezaras.Visible = k.Allapot == "open";
            tsmiVisszavonas.Visible = aktiv;
            tssKerelem.Visible = aktiv;
            tsmiUjranyitas.Visible = k.Allapot == "closed";
            tsmiKerelemTorles.Visible = k.Allapot == "draft";
        }

        private async void KerelmekPage_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtKereses, 36);
            Segedek.Lista(cmbAllapot);
            Segedek.Lista(cmbDiakAllapot);
            Segedek.Lista(cmbOsztaly);
            Segedek.Lekerekit(pnlLista, 10);
            Segedek.Lekerekit(pnlReszletek, 10);
            Segedek.Lekerekit(btnUjKerelem, 8);
            Segedek.Helyorzo(txtKereses, "Keresés: kérelem, osztály…");

            cmbAllapot.SelectedIndex = 0;
            cmbDiakAllapot.SelectedIndex = 0;
            cmbOsztaly.SelectedIndex = 0;

            colAllapot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colFizetendo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colKeszpenz.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colUtalas.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn oszlop in dgvRendelesek.Columns)
            {
                oszlop.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (oszlop != colROsztaly)
                {
                    oszlop.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            foreach (DataGridViewColumn oszlop in dgvTargyak.Columns)
            {
                oszlop.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            colTMuvelet.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            FulValt(btnFulDiakok, pnlFulDiakok);
            await KerelmekBetoltese();
        }

        private void FulValt(Button ful, Panel tartalom)
        {
            if (aktivFul != null)
            {
                aktivFul.ForeColor = Color.FromArgb(107, 114, 128);
                aktivFul.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            }

            ful.ForeColor = Color.FromArgb(61, 111, 224);
            ful.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
            aktivFul = ful;

            pnlFulDiakok.Visible = (tartalom == pnlFulDiakok);
            pnlFulRendelesek.Visible = (tartalom == pnlFulRendelesek);
            pnlFulTargyak.Visible = (tartalom == pnlFulTargyak);
        }

        private void btnFulDiakok_Click(object sender, EventArgs e)
        {
            FulValt(btnFulDiakok, pnlFulDiakok);
        }

        private void btnFulRendelesek_Click(object sender, EventArgs e)
        {
            FulValt(btnFulRendelesek, pnlFulRendelesek);
        }

        private void btnFulTargyak_Click(object sender, EventArgs e)
        {
            FulValt(btnFulTargyak, pnlFulTargyak);
        }

        private async Task KotelezettsegekBetoltese(int kerelemId)
        {
            betoltes = true;
            kotelezettsegek = new List<Kotelezettseg>();
            OsztalySzuroFeltoltese();
            DiakTablaFrissitese();
            lblDiakDarab.Text = "Betöltés…";

            List<Kotelezettseg> lista;
            try
            {
                lista = await ApiKliens.KotelezettsegekLekerese(kerelemId);
            }
            catch (Exception ex)
            {
                betoltes = false;
                lblDiakDarab.Text = "";
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a diákokat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (IsDisposed || KijeloltKerelem() == null || KijeloltKerelem().Id != kerelemId)
            {
                return;
            }

            betoltes = false;
            kotelezettsegek = lista;
            OsztalySzuroFeltoltese();
            DiakTablaFrissitese();
        }

        private void OsztalySzuroFeltoltese()
        {
            cmbOsztaly.Items.Clear();
            cmbOsztaly.Items.Add("Minden osztály");
            foreach (Kotelezettseg o in kotelezettsegek)
            {
                if (!cmbOsztaly.Items.Contains(o.Osztaly))
                {
                    cmbOsztaly.Items.Add(o.Osztaly);
                }
            }
            cmbOsztaly.SelectedIndex = 0;
        }

        private void DiakTablaFrissitese()
        {
            string osztaly = cmbOsztaly.SelectedIndex > 0 ? cmbOsztaly.SelectedItem.ToString() : "";
            string allapot = diakAllapotok[Math.Max(0, cmbDiakAllapot.SelectedIndex)];
            int fizetendo = 0;
            int befizetve = 0;
            int visszajarDb = 0;
            int visszajar = 0;
            int kesesben = 0;

            dgvDiakok.Rows.Clear();
            foreach (Kotelezettseg o in kotelezettsegek)
            {
                if (osztaly != "" && o.Osztaly != osztaly)
                {
                    continue;
                }
                if (allapot == "late" ? DiakAllapotNev(o) != "Késésben" : allapot != "" && o.Statusz != allapot)
                {
                    continue;
                }

                string nev = osztaly == "" ? o.Nev + " (" + o.Osztaly + ")" : o.Nev;
                string keszpenz = o.Keszpenz > 0 ? Ft(o.Keszpenz) : "–";
                string utalas = o.Utalas > 0 ? Ft(o.Utalas) : "–";
                string fizetendoSzoveg = o.Statusz == "cancelled" || o.Osszeg == 0 ? "–" : o.Kedvezmeny > 0 ? Ft(o.Fizetendo) + " (−" + Ft(o.Kedvezmeny) + ")" : Ft(o.Fizetendo);
                if (o.Indoklas != null)
                {
                    fizetendoSzoveg += "  ⓘ";
                }
                int sor = dgvDiakok.Rows.Add(nev, o.Rendeles ?? "–", fizetendoSzoveg, keszpenz, utalas, DiakAllapotNev(o));
                dgvDiakok.Rows[sor].Tag = o;

                if (o.Indoklas != null)
                {
                    string sugo = o.Statusz == "waived" ? "Elengedve: " + o.Indoklas : "Kedvezmény " + Ft(o.Kedvezmeny) + ": " + o.Indoklas;
                    dgvDiakok.Rows[sor].Cells[colFizetendo.Index].ToolTipText = sugo;
                    dgvDiakok.Rows[sor].Cells[colAllapot.Index].ToolTipText = sugo;
                }
                if (o.Ofonel > 0)
                {
                    dgvDiakok.Rows[sor].Cells[colAllapot.Index].ToolTipText = "Ebből még az ofőnél van, nem adta le: " + Ft(o.Ofonel);
                }

                fizetendo += o.Fizetendo;
                befizetve += o.Befizetve;
                if (o.Visszajar > 0)
                {
                    visszajarDb++;
                    visszajar += o.Visszajar;
                }
                if (DiakAllapotNev(o) == "Késésben")
                {
                    kesesben++;
                }
            }
            dgvDiakok.ClearSelection();

            Kerelem k = KijeloltKerelem();
            bool piszkozat = k != null && k.Allapot == "draft";

            cmbOsztaly.Enabled = !piszkozat;
            cmbDiakAllapot.Enabled = !piszkozat;

            if (piszkozat)
            {
                lblDiakUres.Text = "Ez a kérelem még piszkozat.\nA diákok a megnyitás után jelennek meg.";
            }
            else
            {
                lblDiakUres.Text = "Nincs a szűrésnek megfelelő diák.";
            }
            lblDiakUres.Visible = dgvDiakok.Rows.Count == 0 && !betoltes;

            if (piszkozat)
            {
                lblDiakDarab.Text = "";
            }
            else if (k != null && k.Allapot == "cancelled")
            {
                lblDiakDarab.Text = dgvDiakok.Rows.Count + " / " + kotelezettsegek.Count + " diák · visszajár: " + visszajarDb + " diák, " + Ft(visszajar);
            }
            else
            {
                lblDiakDarab.Text = dgvDiakok.Rows.Count + " / " + kotelezettsegek.Count + " diák · befizetve " + Ft(befizetve) + " / " + Ft(fizetendo);
                if (kesesben > 0)
                {
                    lblDiakDarab.Text += " · késésben: " + kesesben + " diák";
                }
            }
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private void cmbOsztaly_SelectedIndexChanged(object sender, EventArgs e)
        {
            DiakTablaFrissitese();
        }

        private void cmbDiakAllapot_SelectedIndexChanged(object sender, EventArgs e)
        {
            DiakTablaFrissitese();
        }

        private void dgvDiakok_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colAllapot.Index || e.Value == null) { return; }

            Color szin;
            switch (e.Value.ToString())
            {
                case "Fizetett": szin = Color.FromArgb(21, 128, 61); break;
                case "Részben fizetett": szin = Color.FromArgb(217, 119, 6); break;
                case "Ofőnél": szin = Color.FromArgb(124, 58, 237); break;
                case "Nyitott": szin = Color.FromArgb(220, 38, 38); break;
                case "Visszajár": szin = Color.FromArgb(217, 119, 6); break;
                case "Visszaadva": szin = Color.FromArgb(21, 128, 61); break;
                case "Visszahozva": szin = Color.FromArgb(21, 128, 61); break;
                case "Elveszett": szin = Color.FromArgb(220, 38, 38); break;
                case "Késésben": szin = Color.FromArgb(185, 28, 28); break;
                default: szin = Color.FromArgb(156, 163, 175); break;
            }

            e.CellStyle.ForeColor = szin;
            e.CellStyle.SelectionForeColor = szin;
            e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        private void OszlopHozzaad(string cim)
        {
            DataGridViewTextBoxColumn oszlop = new DataGridViewTextBoxColumn();
            oszlop.HeaderText = cim;
            oszlop.SortMode = DataGridViewColumnSortMode.NotSortable;
            oszlop.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            oszlop.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvRendelesek.Columns.Add(oszlop);
        }

        private async Task RendelesekBetoltese(Kerelem k)
        {
            dgvRendelesek.Rows.Clear();
            lblRendelesInfo.Text = "Betöltés…";

            List<KerelemTetel> tetelek;
            List<RendelesOsszesito> sorok;
            try
            {
                tetelek = await ApiKliens.KerelemTetelei(k.Id);
                sorok = await ApiKliens.RendelesOsszesitoLekerese(k.Id);
            }
            catch (Exception ex)
            {
                lblRendelesInfo.Text = ex.Message;
                return;
            }

            if (IsDisposed || KijeloltKerelem() == null || KijeloltKerelem().Id != k.Id)
            {
                return;
            }

            while (dgvRendelesek.Columns.Count > 1)
            {
                dgvRendelesek.Columns.RemoveAt(1);
            }

            List<string> kulcsok = new List<string>();
            foreach (KerelemTetel t in tetelek)
            {
                if (t.Valtozatok.Count == 0)
                {
                    OszlopHozzaad(t.Nev);
                    kulcsok.Add(t.TermekId + "-0");
                }
                foreach (Valtozat v in t.Valtozatok)
                {
                    OszlopHozzaad(t.Nev + " " + v.Nev);
                    kulcsok.Add(t.TermekId + "-" + v.Id);
                }
            }

            List<string> osztalyok = new List<string>();
            foreach (RendelesOsszesito s in sorok)
            {
                if (!osztalyok.Contains(s.Osztaly))
                {
                    osztalyok.Add(s.Osztaly);
                }
            }

            int[] osszes = new int[kulcsok.Count];
            int mindosszesen = 0;
            foreach (string osztaly in osztalyok)
            {
                object[] sor = new object[kulcsok.Count + 1];
                sor[0] = osztaly;
                for (int j = 0; j < kulcsok.Count; j++)
                {
                    int db = 0;
                    foreach (RendelesOsszesito s in sorok)
                    {
                        if (s.Osztaly == osztaly && s.Kulcs == kulcsok[j])
                        {
                            db += s.Db;
                        }
                    }
                    sor[j + 1] = db;
                    osszes[j] += db;
                    mindosszesen += db;
                }
                dgvRendelesek.Rows.Add(sor);
            }

            if (osztalyok.Count > 0)
            {
                object[] osszSor = new object[kulcsok.Count + 1];
                osszSor[0] = "Összesen";
                for (int j = 0; j < kulcsok.Count; j++)
                {
                    osszSor[j + 1] = osszes[j];
                }
                int index = dgvRendelesek.Rows.Add(osszSor);

                DataGridViewRow r = dgvRendelesek.Rows[index];
                r.DefaultCellStyle.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
                r.DefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
                r.DefaultCellStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            }
            dgvRendelesek.ClearSelection();

            lblRendelesInfo.Text = osztalyok.Count == 0 ? "Még senki nem rendelt." : "Összesen " + mindosszesen + " darab rendelés " + osztalyok.Count + " osztályból.";
        }

        private void dgvRendelesek_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value is int && (int)e.Value == 0)
            {
                e.Value = "–";
                e.CellStyle.ForeColor = Color.FromArgb(200, 204, 212);
                e.FormattingApplied = true;
            }
        }

        private async Task TargyakBetoltese(Kerelem k)
        {
            dgvTargyak.Rows.Clear();
            lblTargyInfo.Text = "Betöltés…";
            btnBeerkezett.Enabled = false;

            List<TargyHaladas> lista;
            try
            {
                lista = await ApiKliens.TargyHaladasLekerese(k.Id);
            }
            catch (Exception ex)
            {
                lblTargyInfo.Text = ex.Message;
                return;
            }

            if (IsDisposed || KijeloltKerelem() == null || KijeloltKerelem().Id != k.Id)
            {
                return;
            }

            int rendelve = 0;
            int beerkezett = 0;
            foreach (TargyHaladas t in lista)
            {
                string muvelet = t.Atadhato > 0 ? "Átadás ofőnek" : "";
                int sor = dgvTargyak.Rows.Add(t.Osztaly, t.Beerkezett + " / " + t.Rendelve, t.Atadva + " / " + t.Rendelve, t.Atveve + " / " + t.Rendelve, t.Kiosztva + " / " + t.Rendelve, t.Alairva + " / " + t.Rendelve, muvelet);
                dgvTargyak.Rows[sor].Tag = t;
                rendelve += t.Rendelve;
                beerkezett += t.Beerkezett;
            }
            dgvTargyak.ClearSelection();

            btnBeerkezett.Enabled = (k.Allapot == "open" || k.Allapot == "closed") && beerkezett < rendelve;
            lblTargyInfo.Text = rendelve == 0 ? "Még nincs rendelt tárgy." : "Beérkezett: " + beerkezett + " / " + rendelve + " darab. A kiosztást és az aláírást az osztályfőnök és a diák rögzíti.";
        }

        private void dgvTargyak_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.ColumnIndex == colTOsztaly.Index || e.ColumnIndex == colTMuvelet.Index)
            {
                return;
            }

            string[] reszek = e.Value.ToString().Split('/');
            if (reszek.Length != 2)
            {
                return;
            }

            string kesz = reszek[0].Trim();
            string osszes = reszek[1].Trim();
            if (kesz == osszes && kesz != "0")
            {
                e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                e.CellStyle.SelectionForeColor = Color.FromArgb(21, 128, 61);
            }
            else if (kesz == "0")
            {
                e.CellStyle.ForeColor = Color.FromArgb(156, 163, 175);
                e.CellStyle.SelectionForeColor = Color.FromArgb(156, 163, 175);
            }
        }

        private async void dgvTargyak_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colTMuvelet.Index)
            {
                return;
            }

            Kerelem k = KijeloltKerelem();
            TargyHaladas t = (TargyHaladas)dgvTargyak.Rows[e.RowIndex].Tag;
            if (k == null || t.Atadhato == 0)
            {
                return;
            }

            DialogResult valasz = MessageBox.Show(
                "A(z) " + t.Osztaly + " osztály beérkezett tárgyait (" + t.Atadhato + " db) átadod az osztályfőnöknek. Akkor kerülnek hozzá, ha a webes felületén megerősíti az átvételt.\n\nÁtadod?",
                "Átadás ofőnek", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            await AllapotValtas(ApiKliens.AtadasOfonek(k.Id, t.OsztalyId), "Nem sikerült az átadás");
        }

        private async void btnBeerkezett_Click(object sender, EventArgs e)
        {
            Kerelem k = KijeloltKerelem();
            if (k == null)
            {
                return;
            }

            DialogResult valasz = MessageBox.Show(
                "Minden eddig rendelt, még be nem érkezett tárgy beérkezettként lesz rögzítve. Ezután ezeknek a diákoknak a rendelése már nem módosítható.\n\nRögzíted?",
                "Tárgyak beérkezése", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            await AllapotValtas(ApiKliens.TargyakBeerkeztek(k.Id), "Nem sikerült rögzíteni");
        }

        private void dgvTargyak_SelectionChanged(object sender, EventArgs e)
        {
            dgvTargyak.ClearSelection();
        }

        private bool IlliSzuresre(Kerelem k)
        {
            string allapot = allapotok[Math.Max(0, cmbAllapot.SelectedIndex)];
            if (allapot != "" && k.Allapot != allapot)
            {
                return false;
            }

            string keres = txtKereses.Text.Trim().ToLower();
            return keres == "" || k.Cim.ToLower().Contains(keres) || (k.Osztalyok ?? "").ToLower().Contains(keres);
        }

        private void ListaFrissitese()
        {
            Kerelem regi = KijeloltKerelem();
            kijeloltKartya = null;

            flpKerelmek.SuspendLayout();
            while (flpKerelmek.Controls.Count > 0)
            {
                flpKerelmek.Controls[0].Dispose();
            }
            foreach (Kerelem k in kerelmek)
            {
                if (IlliSzuresre(k))
                {
                    KartyaHozzaad(k);
                }
            }
            flpKerelmek.ResumeLayout();

            lblUresLista.Text = kerelmek.Count == 0 ? "Még nincs kérelem." : "Nincs a szűrésnek megfelelő kérelem.";
            lblUresLista.Visible = flpKerelmek.Controls.Count == 0;

            foreach (Control c in flpKerelmek.Controls)
            {
                if (regi != null && ((Kerelem)c.Tag).Id == regi.Id)
                {
                    kijeloltKartya = (Panel)c;
                    kijeloltKartya.BackColor = Color.FromArgb(238, 242, 251);
                }
            }
            ReszletekFrissitese();
        }

        private async Task KerelmekBetoltese()
        {
            try
            {
                kerelmek = await ApiKliens.KerelmekLekerese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a kérelmeket", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (IsDisposed)
            {
                return;
            }
            ListaFrissitese();
        }

        private void txtKereses_TextChanged(object sender, EventArgs e)
        {
            ListaFrissitese();
        }

        private void cmbAllapot_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListaFrissitese();
        }

        private async void btnUjKerelem_Click(object sender, EventArgs e)
        {
            List<Osztaly> osztalyok;
            try
            {
                osztalyok = await ApiKliens.OsztalyokLekerese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni az osztályokat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (osztalyok.Count == 0)
            {
                MessageBox.Show("Az aktív tanévben még nincs osztály. Előbb vegyél fel osztályokat a Diákok oldalon.", "Új kérelem", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (KerelemForm form = new KerelemForm(osztalyok, null))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await KerelmekBetoltese();
                }
            }
        }

        private async void tsmiMegnyitas_Click(object sender, EventArgs e)
        {
            Kerelem k = KijeloltKerelem();
            if (k == null)
            {
                return;
            }

            string szoveg = k.Tipus == "payment"
                ? "Megnyitás után a(z) „" + k.Cim + "” kérelem a kiválasztott osztályok (" + k.Osztalyok + ") minden aktív diákjánál "
                    + k.Osszeg.ToString("N0", magyar) + " Ft-os kötelezettséget hoz létre, és megjelenik a diákoknak és az ofőknek.\n\n"
                    + "Az összeget és az osztályokat utána már nem lehet módosítani.\n\nMegnyitod?"
                : "Megnyitás után a(z) „" + k.Cim + "” kérelem a kiválasztott osztályok (" + k.Osztalyok + ") minden aktív diákjánál megjelenik, "
                    + "és rendelhetnek belőle. A fizetendő összeg a rendelésükből számolódik.\n\n"
                    + "A tárgyakat és az osztályokat utána már nem lehet módosítani.\n\nMegnyitod?";
            DialogResult valasz = MessageBox.Show(szoveg,
                "Kérelem megnyitása", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string uzenet = await ApiKliens.KerelemMegnyitasa(k.Id);
                MessageBox.Show(uzenet, "Kérelem megnyitása", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült megnyitni", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await KerelmekBetoltese();
        }

        private async void KerelemSzerkesztese(Kerelem k)
        {
            if (k.Allapot != "draft" && k.Allapot != "open")
            {
                return;
            }

            List<Osztaly> osztalyok;
            try
            {
                osztalyok = await ApiKliens.OsztalyokLekerese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni az osztályokat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (KerelemForm form = new KerelemForm(osztalyok, k))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await KerelmekBetoltese();
                }
            }
        }

        private void tsmiSzerkesztes_Click(object sender, EventArgs e)
        {
            Kerelem k = KijeloltKerelem();
            if (k != null)
            {
                KerelemSzerkesztese(k);
            }
        }

        private async void tsmiLezaras_Click(object sender, EventArgs e)
        {
            Kerelem k = KijeloltKerelem();
            if (k == null)
            {
                return;
            }

            string szoveg = k.Tipus == "payment"
                ? "A(z) „" + k.Cim + "” kérelem lezárása után új befizetés nem érkezhet rá. A meglévő tartozások megmaradnak.\n\nLezárod?"
                : "A(z) „" + k.Cim + "” kérelem lezárása után új rendelést nem lehet leadni. A meglévő rendelések és tartozások megmaradnak, a tárgyak útja folytatható.\n\nLezárod?";
            DialogResult valasz = MessageBox.Show(szoveg,
                "Kérelem lezárása", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            await AllapotValtas(ApiKliens.KerelemLezarasa(k.Id), "Nem sikerült lezárni");
        }

        private async void tsmiVisszavonas_Click(object sender, EventArgs e)
        {
            Kerelem k = KijeloltKerelem();
            if (k == null)
            {
                return;
            }

            DialogResult valasz = MessageBox.Show(
                "A(z) „" + k.Cim + "” kérelem visszavonása után a diákoknak nem kell fizetniük. Akik már fizettek, azoknak vissza kell adni a pénzt.\n\nEzt nem lehet visszacsinálni. Visszavonod?",
                "Kérelem visszavonása", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            await AllapotValtas(ApiKliens.KerelemVisszavonasa(k.Id), "Nem sikerült visszavonni");
        }

        private async void tsmiKerelemTorles_Click(object sender, EventArgs e)
        {
            Kerelem k = KijeloltKerelem();
            if (k == null)
            {
                return;
            }

            DialogResult valasz = MessageBox.Show(
                "A(z) „" + k.Cim + "” piszkozat végleg törlődik. Ezt nem lehet visszavonni.\n\nTörlöd?",
                "Piszkozat törlése", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            await AllapotValtas(ApiKliens.KerelemTorlese(k.Id), "Nem sikerült törölni");
        }

        private async void tsmiUjranyitas_Click(object sender, EventArgs e)
        {
            Kerelem k = KijeloltKerelem();
            if (k != null)
            {
                await AllapotValtas(ApiKliens.KerelemUjranyitasa(k.Id), "Nem sikerült újranyitni");
            }
        }

        private async Task AllapotValtas(Task<string> keres, string hibaCim)
        {
            try
            {
                string uzenet = await keres;
                MessageBox.Show(uzenet, "Kérelmek", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, hibaCim, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await KerelmekBetoltese();
        }

        private Kotelezettseg KijeloltKotelezettseg()
        {
            return dgvDiakok.SelectedRows.Count > 0 ? (Kotelezettseg)dgvDiakok.SelectedRows[0].Tag : null;
        }

        private bool KedvezmenyAdhato(Kotelezettseg o)
        {
            Kerelem k = KijeloltKerelem();
            return k != null && (k.Allapot == "open" || k.Allapot == "closed") && o.Statusz != "cancelled" && o.Osszeg > 0;
        }

        private void dgvDiakok_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.Button != MouseButtons.Right)
            {
                return;
            }

            dgvDiakok.ClearSelection();
            dgvDiakok.Rows[e.RowIndex].Selected = true;
            Kotelezettseg o = KijeloltKotelezettseg();
            bool rendeles = RendelesRogzitheto(o);
            bool kedvezmeny = KedvezmenyAdhato(o);
            bool visszaadva = o.Visszajar > 0;
            bool visszavetel = Visszaveheto(o);

            tsmiRendeles.Visible = rendeles;
            tsmiKedvezmeny.Visible = kedvezmeny;
            tsmiVisszaadva.Visible = visszaadva;
            tsmiVisszavetel.Visible = visszavetel;
            tsmiElveszett.Visible = visszavetel;
            if (rendeles || kedvezmeny || visszaadva || visszavetel)
            {
                cmsDiak.Show(Cursor.Position);
            }
        }

        private void dgvDiakok_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (RendelesRogzitheto(KijeloltKotelezettseg()))
            {
                RendelesMegnyitasa();
            }
            else
            {
                KedvezmenyMegnyitasa();
            }
        }

        private void tsmiKedvezmeny_Click(object sender, EventArgs e)
        {
            KedvezmenyMegnyitasa();
        }

        private async void KedvezmenyMegnyitasa()
        {
            Kotelezettseg o = KijeloltKotelezettseg();
            if (o == null || !KedvezmenyAdhato(o))
            {
                return;
            }

            using (KedvezmenyForm form = new KedvezmenyForm(o))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await KerelmekBetoltese();
                }
            }
        }

        private async void tsmiVisszaadva_Click(object sender, EventArgs e)
        {
            Kotelezettseg o = KijeloltKotelezettseg();
            if (o == null)
            {
                return;
            }

            DialogResult valasz = MessageBox.Show(
                o.Nev + " visszakapta a(z) " + Ft(o.Visszajar) + "-ot?",
                "Pénz visszaadva", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            await AllapotValtas(ApiKliens.VisszafizetesRogzitese(o.Id), "Nem sikerült rögzíteni");
        }

        private string DiakAllapotNev(Kotelezettseg o)
        {
            Kerelem k = KijeloltKerelem();
            if (k != null && k.Tipus != "payment" && o.Rendeles == null && o.Statusz == "open")
            {
                return k.Tipus == "deposit" ? "Nem igényelt" : "Nem rendelt";
            }
            if (o.TargyAllapot != null && o.TargyAllapot.Contains("lost"))
            {
                return "Elveszett";
            }
            if (o.TargyAllapot != null && o.TargyAllapot.Contains("returned"))
            {
                return "Visszahozva";
            }
            if (k != null && k.Lejart && (o.Statusz == "open" || o.Statusz == "partial"))
            {
                return "Késésben";
            }
            return o.StatuszNev;
        }

        private bool RendelesRogzitheto(Kotelezettseg o)
        {
            Kerelem k = KijeloltKerelem();
            bool haladt = o.TargyAllapot != null && o.TargyAllapot != "ordered";
            return k != null && k.Tipus != "payment" && k.Allapot == "open" && o.Statusz != "waived" && o.Statusz != "cancelled" && !haladt;
        }

        private bool Visszaveheto(Kotelezettseg o)
        {
            Kerelem k = KijeloltKerelem();
            if (k == null || k.Tipus != "deposit" || o.TargyAllapot == null)
            {
                return false;
            }
            return o.TargyAllapot.Contains("handed_out") || o.TargyAllapot.Contains("signed");
        }

        private void btnKatalogus_Click(object sender, EventArgs e)
        {
            using (KatalogusForm form = new KatalogusForm())
            {
                form.ShowDialog(this);
            }
        }

        private void tsmiRendeles_Click(object sender, EventArgs e)
        {
            RendelesMegnyitasa();
        }

        private async void RendelesMegnyitasa()
        {
            Kerelem k = KijeloltKerelem();
            Kotelezettseg o = KijeloltKotelezettseg();
            if (k == null || o == null || !RendelesRogzitheto(o))
            {
                return;
            }

            using (RendelesForm form = new RendelesForm(k, o))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await KerelmekBetoltese();
                }
            }
        }

        private async void Visszavetel(bool elveszett)
        {
            Kotelezettseg o = KijeloltKotelezettseg();
            if (o == null)
            {
                return;
            }

            string kerdes = elveszett
                ? o.Nev + " elvesztette a tárgyat? A kaució (" + Ft(o.Befizetve) + ") az iskolánál marad."
                : o.Nev + " visszahozta a tárgyat, és visszakapta a kauciót (" + Ft(o.Befizetve) + ")?";
            DialogResult valasz = MessageBox.Show(kerdes, elveszett ? "Elveszett tárgy" : "Visszavétel",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            await AllapotValtas(ApiKliens.Visszavetel(o.Id, elveszett), "Nem sikerült rögzíteni");
        }

        private void tsmiVisszavetel_Click(object sender, EventArgs e)
        {
            Visszavetel(false);
        }

        private void tsmiElveszett_Click(object sender, EventArgs e)
        {
            Visszavetel(true);
        }
    }
}
