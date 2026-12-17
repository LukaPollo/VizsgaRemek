using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace DesktopApp
{
    public partial class IranyitopultPage : UserControl
    {
        public IranyitopultPage()
        {
            InitializeComponent();
        }

        // PÉLDA ADATOK

        private void IranyitopultPage_Load(object sender, EventArgs e)
        {
            Segedek.Lekerekit(pnlHataridok, 8);
            Segedek.Lekerekit(pnlDiagram, 8);
            Segedek.Lekerekit(pnlEsemenyek, 8);
            Segedek.Lekerekit(guna2Panel1, 8);
            Segedek.Lekerekit(guna2Panel2, 8);
            Segedek.Lekerekit(guna2Panel4, 8);
            Segedek.Lekerekit(guna2Panel5, 8);
            Segedek.Lekerekit(guna2Panel6, 8);

            KontextusBeallit("BGSZC LKT · 2026/27");
            dgvEsemenyek.Rows.Add("10:42", "9.A ofője beszedett 11 500 Ft-ot – Kiss Anna");
            dgvEsemenyek.Rows.Add("10:31", "Leadás érkezett: 9.C, 4 diák, 37 500 Ft");
            dgvEsemenyek.Rows.Add("10:05", "Bizonylat 2026/000418 – Szabó Márk, 6 000 Ft (kp)");
            dgvEsemenyek.Rows.Add("09:48", "27 diák leadta a rendelést: Iskolapóló és nyakkendő");
            dgvEsemenyek.Rows.Add("09:12", "Aláírta az átvételt: Nagy Bence (nyakkendő)");
            dgvEsemenyek.Rows.Add("08:55", "Banki import: 40 tétel, 36 automatikus javaslat");
            dgvEsemenyek.ClearSelection();

            dgvHataridok.Rows.Add("Iskolapóló és nyakkendő", "dec. 15.", "96 / 136");
            dgvHataridok.Rows.Add("Gólyatábor 2026", "dec. 20.", "71 / 110");
            dgvHataridok.Rows.Add("Színházjegy – 10. évf.", "jan. 10.", "12 / 118");
            dgvHataridok.ClearSelection();

            // a "Fizetett" fejléc felirata is legyen jobbra igazítva, mint alatta a számok
            colFizetett.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            DiagramBeallit();
        }
        private void KontextusBeallit(string szoveg)
        {
            btnKontextus.Text = szoveg;

            int szovegszelesseg = TextRenderer.MeasureText(szoveg, btnKontextus.Font).Width;
            btnKontextus.Width = szovegszelesseg + 24;
        }

        private void DiagramBeallit()
        {
            chartBefizetesek.Legends.Clear();   // nem kell jelmagyarázat

            // a diagram területe: rácsvonalak, tengelyek
            ChartArea terulet = chartBefizetesek.ChartAreas[0];
            terulet.BackColor = Color.White;
            terulet.AxisX.MajorGrid.Enabled = false;                               // függőleges rácsvonal nem kell
            terulet.AxisY.MajorGrid.LineColor = Color.FromArgb(237, 240, 244);    // halvány vízszintes vonalak
            terulet.AxisX.LineColor = Color.FromArgb(217, 221, 229);
            terulet.AxisY.LineWidth = 0;                                           // a bal oldali függőleges tengely ne látszódjon
            terulet.AxisX.MajorTickMark.Enabled = false;
            terulet.AxisY.MajorTickMark.Enabled = false;
            terulet.AxisX.Interval = 1;                                            // minden nap neve látszódjon
            terulet.AxisX.LabelStyle.ForeColor = Color.FromArgb(91, 100, 117);
            terulet.AxisY.LabelStyle.ForeColor = Color.FromArgb(91, 100, 117);
            terulet.AxisY.Title = "ezer Ft";
            terulet.AxisY.TitleForeColor = Color.FromArgb(91, 100, 117);

            // az adatsor: kék oszlopok
            Series sor = chartBefizetesek.Series[0];
            sor.ChartType = SeriesChartType.Column;
            sor.Color = Color.FromArgb(61, 111, 224);
            sor["PointWidth"] = "0.5";   // az oszlopok szélessége (0–1)

            // mintaadat: nap, összeg ezer forintban
            sor.Points.Clear();
            sor.Points.AddXY("nov. 25", 62);
            sor.Points.AddXY("26", 88);
            sor.Points.AddXY("27", 40);
            sor.Points.AddXY("28", 120);
            sor.Points.AddXY("29", 96);
            sor.Points.AddXY("30", 30);
            sor.Points.AddXY("dec. 1", 142);
        }
    }
}
