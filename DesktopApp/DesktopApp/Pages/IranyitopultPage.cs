using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DesktopApp.Pages
{
    public partial class IranyitopultPage : UserControl
    {
        private CultureInfo magyar = new CultureInfo("hu-HU");

        public IranyitopultPage()
        {
            InitializeComponent();
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private string RovidDatum(DateTime nap)
        {
            return nap.ToString("MMM d.", magyar);
        }

        private async void IranyitopultPage_Load(object sender, EventArgs e)
        {
            Segedek.Lekerekit(pnlHataridok, 8);
            Segedek.Lekerekit(pnlDiagram, 8);
            Segedek.Lekerekit(pnlEsemenyek, 8);
            Segedek.Lekerekit(guna2Panel1, 8);
            Segedek.Lekerekit(guna2Panel2, 8);
            Segedek.Lekerekit(guna2Panel4, 8);
            Segedek.Lekerekit(guna2Panel5, 8);
            Segedek.Lekerekit(guna2Panel6, 8);

            KontextusBeallit(Munkamenet.Intezmeny.ShortName + " · " + Munkamenet.Tanev);
            colFizetett.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            lblKiadasAlso.AutoEllipsis = true;
            DiagramBeallit();

            await Betoltes();
        }

        private void KontextusBeallit(string szoveg)
        {
            btnKontextus.Text = szoveg;
            btnKontextus.Width = TextRenderer.MeasureText(szoveg, btnKontextus.Font).Width + 24;
        }

        private async Task Betoltes()
        {
            btnFrissites.Enabled = false;
            btnFrissites.Text = "Betöltés…";

            IranyitopultAdatok adat;
            try
            {
                adat = await ApiKliens.IranyitopultLekerese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni az irányítópultot", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                btnFrissites.Enabled = true;
                btnFrissites.Text = "Frissítés";
            }

            if (IsDisposed) { return; }

            KartyakKitoltese(adat);
            EsemenyekKitoltese(adat.Esemenyek);
            HataridokKitoltese(adat.Hataridok);
            DiagramKitoltese(adat.Napok);
        }

        private void KartyakKitoltese(IranyitopultAdatok adat)
        {
            lblMaiErtek.Text = Ft(adat.MaiOsszeg);
            lblMaiAlso.Text = adat.MaiDb + " bizonylat";

            lblKerelemErtek.Text = adat.NyitottKerelmek.ToString();
            lblKerelemAlso.Text = adat.HamarosanLejar > 0 ? adat.HamarosanLejar + " lejár 7 napon belül" : "a héten nem jár le egy sem";

            lblHatralekErtek.Text = Ft(adat.Hatralek);
            lblHatralekAlso.Text = adat.HatralekDiakok + " diák";

            lblKasszaErtek.Text = Ft(adat.Kassza);
            lblKasszaAlso.Text = adat.MaLezarva && adat.Kassza == 0 ? "a mai nap lezárva" : "készpénz a le nem zárt napokból";

            lblKiadasErtek.Text = adat.KiadasDb + " db";
            lblKiadasAlso.Text = adat.KiadasDb > 0 ? string.Join(", ", adat.KiadasTargyak.Select(t => t.ToLower())) : "minden tárgy kiosztva";
        }

        private void EsemenyekKitoltese(List<Esemeny> esemenyek)
        {
            dgvEsemenyek.Rows.Clear();
            foreach (Esemeny e in esemenyek)
            {
                DateTime ido = DateTime.ParseExact(e.Idopont, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                string idoSzoveg = ido.Date == DateTime.Today ? ido.ToString("HH:mm") : RovidDatum(ido) + " " + ido.ToString("HH:mm");
                dgvEsemenyek.Rows.Add(idoSzoveg, EsemenySzoveg(e));
            }

            if (esemenyek.Count == 0)
            {
                dgvEsemenyek.Rows.Add("", "Az elmúlt 7 napban nem történt semmi.");
            }
            dgvEsemenyek.ClearSelection();
        }

        private string EsemenySzoveg(Esemeny e)
        {
            string osszeg = e.Osszeg == null ? "" : Ft(e.Osszeg.Value);

            switch (e.Tipus)
            {
                case "bizonylat": return "Bizonylat " + e.Cim + " – " + e.Extra + ", " + osszeg;
                case "sztorno": return "Sztornó: " + e.Cim + " – " + e.Extra + ", " + osszeg;
                case "beszedes": return e.Extra + " (ofő) beszedett " + osszeg + "-ot – " + e.Cim;
                case "leadas": return "Leadás érkezett: " + e.Cim + ", " + e.Extra + ", " + osszeg;
                case "atvetel": return "Leadás átvéve: " + e.Cim + ", " + osszeg;
                case "visszadobas": return "Leadás visszadobva: " + e.Cim + " – " + e.Extra;
                case "zaras": return "Napi zárás: " + e.Cim + ", " + osszeg + " a kasszában";
                case "kerelem": return "Kérelem megnyitva: " + e.Cim;
                case "kerelem_letrehozva": return "Kérelem létrehozva (piszkozat): " + e.Cim;
                case "kerelem_lezarva": return "Kérelem lezárva: " + e.Cim;
                case "kerelem_visszavonva": return "Kérelem visszavonva: " + e.Cim;
                case "rendeles": return e.Osszeg + " diák leadta a rendelést: " + e.Cim;
                case "visszafizetes": return "Visszafizetve: " + e.Cim + " – " + e.Extra + ", " + osszeg;
                case "beszedes_vissza": return e.Extra + " (ofő) visszavonta a beszedést: " + e.Cim + ", " + osszeg;
                case "diak": return e.Osszeg == 1 ? "Új diák: " + e.Cim : e.Osszeg + " új diák felvéve";
                case "fiok": return (e.Extra == "teacher" ? "Tanár" : "Diák") + " aktiválta a fiókját: " + e.Cim;
                default: return e.Cim;
            }
        }

        private void HataridokKitoltese(List<HataridoSor> hataridok)
        {
            dgvHataridok.Rows.Clear();
            foreach (HataridoSor h in hataridok)
            {
                DateTime nap = DateTime.ParseExact(h.Hatarido, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                dgvHataridok.Rows.Add(h.Cim, RovidDatum(nap), h.Fizetett + " / " + h.Osszes);
            }

            if (hataridok.Count == 0)
            {
                dgvHataridok.Rows.Add("Nincs közelgő határidő.", "", "");
            }
            dgvHataridok.ClearSelection();
        }

        private void DiagramBeallit()
        {
            chartBefizetesek.Legends.Clear();

            ChartArea terulet = chartBefizetesek.ChartAreas[0];
            terulet.BackColor = Color.White;
            terulet.AxisX.MajorGrid.Enabled = false;
            terulet.AxisY.MajorGrid.LineColor = Color.FromArgb(237, 240, 244);
            terulet.AxisX.LineColor = Color.FromArgb(217, 221, 229);
            terulet.AxisY.LineWidth = 0;
            terulet.AxisX.MajorTickMark.Enabled = false;
            terulet.AxisY.MajorTickMark.Enabled = false;
            terulet.AxisX.Interval = 1;
            terulet.AxisX.LabelStyle.ForeColor = Color.FromArgb(91, 100, 117);
            terulet.AxisY.LabelStyle.ForeColor = Color.FromArgb(91, 100, 117);
            terulet.AxisY.Title = "ezer Ft";
            terulet.AxisY.TitleForeColor = Color.FromArgb(91, 100, 117);

            Series sor = chartBefizetesek.Series[0];
            sor.ChartType = SeriesChartType.Column;
            sor.Color = Color.FromArgb(61, 111, 224);
            sor["PointWidth"] = "0.5";
        }

        private void DiagramKitoltese(List<NapiBefizetes> napok)
        {
            Series sor = chartBefizetesek.Series[0];
            sor.Points.Clear();

            for (int i = 6; i >= 0; i--)
            {
                DateTime nap = DateTime.Today.AddDays(-i);
                NapiBefizetes adat = napok.FirstOrDefault(n => n.Nap == nap.ToString("yyyy-MM-dd"));
                double ezer = adat == null ? 0 : Math.Round(adat.Osszeg / 1000.0, 1);
                string felirat = i == 6 || nap.Day == 1 ? RovidDatum(nap) : nap.Day.ToString();

                int pont = sor.Points.AddXY(felirat, ezer);
                sor.Points[pont].ToolTip = RovidDatum(nap) + ": " + Ft(adat == null ? 0 : adat.Osszeg);
            }
        }

        private async void btnFrissites_Click(object sender, EventArgs e)
        {
            await Betoltes();
        }
    }
}
