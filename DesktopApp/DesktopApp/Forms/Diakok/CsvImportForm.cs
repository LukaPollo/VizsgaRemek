using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class CsvImportForm : Form
    {
        private List<CsvSor> sorok = new List<CsvSor>();

        public CsvImportForm()
        {
            InitializeComponent();
        }

        private void CsvImportForm_Load(object sender, EventArgs e)
        {
            Segedek.Lekerekit(btnImport, 8);
            Segedek.LetiltottSzin(btnImport, Color.FromArgb(176, 197, 240));

            colSor.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colOsztaly.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            lblOsszegzes.Text = "";
            btnImport.Enabled = false;
        }

        private string FajlSzovege(string utvonal)
        {
            byte[] bajtok = File.ReadAllBytes(utvonal);
            try
            {
                return new UTF8Encoding(false, true).GetString(bajtok).TrimStart('\uFEFF');
            }
            catch (DecoderFallbackException)
            {
                return Encoding.GetEncoding(1250).GetString(bajtok);
            }
        }

        private List<CsvSor> FajlBeolvasasa(string utvonal)
        {
            List<CsvSor> eredmeny = new List<CsvSor>();
            string[] sorokSzovege = FajlSzovege(utvonal).Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

            for (int i = 0; i < sorokSzovege.Length; i++)
            {
                string sor = sorokSzovege[i].Trim();
                if (sor == "")
                {
                    continue;
                }

                string kisbetus = sor.ToLower();
                if (i == 0 && (kisbetus.Contains("név") || kisbetus.Contains("nev")))
                {
                    continue;
                }

                string[] reszek = sor.Split(';');
                eredmeny.Add(new CsvSor
                {
                    Sor = i + 1,
                    Nev = reszek[0].Trim(),
                    OmAzonosito = reszek.Length > 1 ? reszek[1].Trim() : "",
                    Osztaly = reszek.Length > 2 ? reszek[2].Trim().ToUpper() : ""
                });
            }

            return eredmeny;
        }

        private async void btnFajl_Click(object sender, EventArgs e)
        {
            if (ofdCsv.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            lblFajl.Text = Path.GetFileName(ofdCsv.FileName);
            btnImport.Enabled = false;
            dgvElonezet.Rows.Clear();

            try
            {
                sorok = FajlBeolvasasa(ofdCsv.FileName);
            }
            catch (Exception)
            {
                MessageBox.Show("A fájlt nem sikerült megnyitni. Lehet, hogy nyitva van az Excelben.", "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (sorok.Count == 0)
            {
                lblOsszegzes.Text = "A fájlban nincs egy diák sem.";
                return;
            }

            lblOsszegzes.Text = "Ellenőrzés…";
            try
            {
                sorok = await ApiKliens.ImportEllenorzes(sorok);
            }
            catch (Exception ex)
            {
                lblOsszegzes.Text = "";
                MessageBox.Show(ex.Message, "Nem sikerült ellenőrizni a fájlt", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ElonezetFrissitese();
        }

        private void ElonezetFrissitese()
        {
            dgvElonezet.Rows.Clear();
            int jo = 0;

            foreach (CsvSor s in sorok)
            {
                dgvElonezet.Rows.Add(s.Sor, s.Nev, s.OmAzonosito, s.Osztaly, s.Eredmeny);
                if (s.Eredmeny == "Felvehető")
                {
                    jo++;
                }
            }

            dgvElonezet.ClearSelection();
            lblOsszegzes.Text = sorok.Count + " sor · " + jo + " felvehető · " + (sorok.Count - jo) + " hibás";
            btnImport.Enabled = jo > 0;
        }

        private void dgvElonezet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colEredmeny.Index || e.Value == null)
            {
                return;
            }

            e.CellStyle.ForeColor = e.Value.ToString() == "Felvehető" ? Color.FromArgb(21, 128, 61) : Color.FromArgb(220, 38, 38);
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            btnImport.Enabled = false;
            btnFajl.Enabled = false;

            try
            {
                string uzenet = await ApiKliens.Importalas(sorok);
                MessageBox.Show(uzenet, "Importálás kész", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült az importálás", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnImport.Enabled = true;
                btnFajl.Enabled = true;
            }
        }

        private void btnMinta_Click(object sender, EventArgs e)
        {
            if (sfdMinta.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string minta = "név;OM-azonosító;osztály\r\n"
                + "Kiss Anna;72814539016;9.A\r\n"
                + "Nagy Bence;72814539117;9.A\r\n"
                + "Tóth Lili;;9.B\r\n";

            File.WriteAllText(sfdMinta.FileName, minta, new UTF8Encoding(true));
            MessageBox.Show("A minta elmentve. Megnyithatod Excelben, és kitöltheted a saját adataiddal.", "Minta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}