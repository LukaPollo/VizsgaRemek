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

namespace DesktopApp.Pages
{
    public partial class KerelmekPage : UserControl
    {
        private Panel kijeloltKerelem;
        private Button aktivFul;

        public KerelmekPage()
        {
            InitializeComponent();
        }
        private void KerelemHozzaad(string nev, string info, int szazalek)
        {
            int szel = flpKerelmek.ClientSize.Width - 25;   // görgetősávnak hely

            Panel kartya = new Panel();
            kartya.Size = new Size(szel, 74);
            kartya.BackColor = Color.White;
            kartya.Margin = new Padding(0, 0, 0, 6);
            kartya.Cursor = Cursors.Hand;
            Segedek.Lekerekit(kartya, 8);

            Label lblNev = new Label();
            lblNev.Text = nev;
            lblNev.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblNev.ForeColor = Color.FromArgb(17, 24, 39);
            lblNev.BackColor = Color.Transparent;
            lblNev.AutoSize = false;
            lblNev.AutoEllipsis = true;
            lblNev.Location = new Point(10, 8);
            lblNev.Size = new Size(szel - 20, 22);

            Label lblInfo = new Label();
            lblInfo.Text = info;
            lblInfo.Font = new Font("Segoe UI", 8.5f);
            lblInfo.ForeColor = Color.FromArgb(107, 114, 128);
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
            toltes.Size = new Size(sav.Width * szazalek / 100, 8);
            sav.Controls.Add(toltes);

            Label lblSzazalek = new Label();
            lblSzazalek.Text = szazalek + "%";
            lblSzazalek.Font = new Font("Segoe UI", 8f);
            lblSzazalek.ForeColor = Color.FromArgb(107, 114, 128);
            lblSzazalek.BackColor = Color.Transparent;
            lblSzazalek.AutoSize = true;
            lblSzazalek.Location = new Point(szel - 44, 51);

            kartya.Controls.Add(lblNev);
            kartya.Controls.Add(lblInfo);
            kartya.Controls.Add(sav);
            kartya.Controls.Add(lblSzazalek);

            // kattintás a kártyára vagy bármelyik részére
            kartya.Click += (s, e) => KerelemKivalaszt(kartya);
            foreach (Control c in kartya.Controls)
            {
                c.Click += (s, e) => KerelemKivalaszt(kartya);
            }

            toltes.Click += (s, e) => KerelemKivalaszt(kartya);
            flpKerelmek.Controls.Add(kartya);
        }

        private void KerelemKivalaszt(Panel kartya)
        {
            if (kijeloltKerelem != null)
            {
                kijeloltKerelem.BackColor = Color.White;
            }
            kartya.BackColor = Color.FromArgb(238, 242, 251);
            kijeloltKerelem = kartya;
        }
        private void KerelmekPage_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtKereses, 36);
            Segedek.Lista(cmbAllapot);
            Segedek.Lista(cmbDiakAllapot);
            Segedek.Lista(cmbOsztaly);
            Segedek.Lekerekit(pnlLista, 10);
            Segedek.Lekerekit(pnlReszletek, 10);
            Segedek.Lekerekit(btnUjKerelem, 8);
            Segedek.Helyorzo(txtKereses, "Keresés: kérelem, osztály…");

            KerelemHozzaad("Iskolapóló és nyakkendő", "Rendelési · 9. évf. · dec. 15.", 71);
            KerelemHozzaad("Gólyatábor 2026", "Fizetési · 9. évf. · dec. 20.", 65);
            KerelemHozzaad("Színházjegy – 10. évf.", "Fizetési · 10. évf. · jan. 10.", 10);
            KerelemHozzaad("Szekrénykulcs 2026/27", "Kauciós · minden évf. · szept. 30.", 94);
            KerelemHozzaad("Szalagavató – 12. évf.", "Piszkozat · 12. évf.", 0);
            KerelemHozzaad("Osztálykirándulás – Eger", "Fizetési · 10.B · márc. 5.", 48);
            KerelemHozzaad("Tornaruha 2026", "Rendelési · 9. évf. · jan. 15.", 33);
            KerelemHozzaad("Ballagási tarisznya", "Rendelési · 12. évf. · ápr. 10.", 22);
            KerelemHozzaad("Erdei iskola – Mátra", "Fizetési · 9.C · máj. 2.", 57);
            KerelemHozzaad("Laborköpeny", "Rendelési · 11. évf. · jan. 20.", 80);
            KerelemHozzaad("Múzeumpedagógiai foglalkozás", "Fizetési · 11.A · dec. 18.", 100);
            KerelemHozzaad("Tankönyvcsomag pótrendelés", "Rendelési · minden évf. · jan. 8.", 41);
            KerelemHozzaad("Uszodabérlet – 2. félév", "Fizetési · 9–10. évf. · febr. 1.", 15);
            KerelemHozzaad("Iskolai pulóver", "Rendelési · minden évf. · dec. 22.", 67);
            KerelemHozzaad("Bécsi adventi kirándulás", "Fizetési · 11–12. évf. · dec. 6.", 89);
            KerelemHozzaad("Szekrénykulcs pótlás", "Kauciós · egyéni · folyamatos", 50);
            KerelemHozzaad("Szalagtűző bál – vacsora", "Piszkozat · 12. évf.", 0);
            KerelemKivalaszt((Panel)flpKerelmek.Controls[0]);

            cmbAllapot.SelectedIndex = 0;
            cmbDiakAllapot.SelectedIndex = 0;
            cmbOsztaly.SelectedIndex = 0;

            colAllapot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colFizetendo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBefizetve.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colOfonel.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            DiakokBetoltese();

            foreach (DataGridViewColumn oszlop in dgvRendelesek.Columns)
            {
                oszlop.SortMode = DataGridViewColumnSortMode.NotSortable;
                if (oszlop != colROsztaly)
                {
                    oszlop.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            RendelesekBetoltese();

            foreach (DataGridViewColumn oszlop in dgvTargyak.Columns)
            {
                oszlop.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            colTMuvelet.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            TargyakBetoltese();

            FulValt(btnFulDiakok, pnlFulDiakok);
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

        private void DiakokBetoltese()
        {
            dgvDiakok.Rows.Clear();
            dgvDiakok.Rows.Add("Kiss Anna", "M ×2, nyakkendő", "11 500 Ft", "0 Ft", "11 500 Ft", "Ofőnél");
            dgvDiakok.Rows.Add("Nagy Bence", "L, nyakkendő", "7 000 Ft", "7 000 Ft", "–", "Fizetett");
            dgvDiakok.Rows.Add("Tóth Lili", "S", "4 500 Ft", "0 Ft", "–", "Nem fizetett");
            dgvDiakok.Rows.Add("Szabó Márk", "XL ×3", "13 500 Ft", "6 000 Ft", "–", "Részben");
            dgvDiakok.Rows.Add("Horváth Dóra", "M, nyakkendő", "7 000 Ft", "7 000 Ft", "–", "Fizetett");
            dgvDiakok.Rows.Add("Varga Levente", "L", "4 500 Ft", "0 Ft", "4 500 Ft", "Ofőnél");
            dgvDiakok.Rows.Add("Kovács Zsófia", "S, nyakkendő", "7 000 Ft", "0 Ft", "–", "Nem fizetett");
            dgvDiakok.Rows.Add("Molnár Ádám", "M ×2", "9 000 Ft", "9 000 Ft", "–", "Fizetett");
            dgvDiakok.ClearSelection();
        }

        private void dgvDiakok_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colAllapot.Index || e.Value == null) { return; }

            Color szin;
            switch (e.Value.ToString())
            {
                case "Fizetett": szin = Color.FromArgb(21, 128, 61); break; // zöld
                case "Részben": szin = Color.FromArgb(217, 119, 6); break; // narancs
                case "Ofőnél": szin = Color.FromArgb(124, 58, 237); break; // lila
                case "Nem fizetett": szin = Color.FromArgb(220, 38, 38); break; // piros
                default: szin = Color.FromArgb(55, 65, 81); break;
            }

            e.CellStyle.ForeColor = szin;
            e.CellStyle.SelectionForeColor = szin;
            e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        private void RendelesekBetoltese()
        {
            string[] osztalyok = { "1/9.E", "9.A", "9.B", "9.C", "9.D" };
            //            XXS XS   S   M   L  XL XXL XXXL Nyakk.
            int[,] db =
            {
        { 0, 1, 12,  7,  3, 4, 0, 0,  5 },
        { 1, 2, 18, 25, 14, 3, 0, 0, 14 },
        { 0, 0,  5, 23, 15, 7, 0, 0, 15 },
        { 0, 3,  8, 21, 28, 2, 2, 0, 21 },
        { 2, 4, 30, 12,  4, 0, 0, 0, 18 }
    };
            int oszlopDb = 9;

            dgvRendelesek.Rows.Clear();
            int[] osszes = new int[oszlopDb];

            for (int i = 0; i < osztalyok.Length; i++)
            {
                object[] sor = new object[oszlopDb + 1];
                sor[0] = osztalyok[i];
                for (int j = 0; j < oszlopDb; j++)
                {
                    sor[j + 1] = db[i, j];
                    osszes[j] += db[i, j];
                }
                dgvRendelesek.Rows.Add(sor);
            }

            object[] osszSor = new object[oszlopDb + 1];
            osszSor[0] = "Összesen";
            for (int j = 0; j < oszlopDb; j++)
            {
                osszSor[j + 1] = osszes[j];
            }
            int index = dgvRendelesek.Rows.Add(osszSor);

            DataGridViewRow r = dgvRendelesek.Rows[index];
            r.DefaultCellStyle.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
            r.DefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            r.DefaultCellStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);

            dgvRendelesek.ClearSelection();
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

        private void TargyakBetoltese()
        {
            dgvTargyak.Rows.Clear();
            dgvTargyak.Rows.Add("9.A", "59 / 59", "igen, megerősítve", "31 / 31", "29 / 31", "Részletek");
            dgvTargyak.Rows.Add("9.B", "50 / 52", "hiány: 2 L póló", "20 / 30", "18 / 30", "Részletek");
            dgvTargyak.Rows.Add("9.C", "61 / 61", "nem", "–", "–", "Átadás ofőnek");
            dgvTargyak.ClearSelection();
        }

        private void dgvTargyak_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colTAtadva.Index || e.Value == null) { return; }

            string szoveg = e.Value.ToString();
            if (szoveg.StartsWith("hiány"))
            {
                e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);      // narancs
                e.CellStyle.SelectionForeColor = Color.FromArgb(217, 119, 6);
            }
            else if (szoveg == "nem")
            {
                e.CellStyle.ForeColor = Color.FromArgb(156, 163, 175);    // szürke
                e.CellStyle.SelectionForeColor = Color.FromArgb(156, 163, 175);
            }
        }

        private void dgvTargyak_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // csak a gomb oszlopra, és nem a fejlécre
            if (e.RowIndex < 0 || e.ColumnIndex != colTMuvelet.Index) { return; }

            string osztaly = dgvTargyak.Rows[e.RowIndex].Cells[colTOsztaly.Index].Value.ToString();
            string muvelet = dgvTargyak.Rows[e.RowIndex].Cells[colTMuvelet.Index].Value.ToString();
            MessageBox.Show(osztaly + ": " + muvelet);
        }

        private void dgvTargyak_SelectionChanged(object sender, EventArgs e)
        {
            dgvTargyak.ClearSelection();
        }
    }
}
