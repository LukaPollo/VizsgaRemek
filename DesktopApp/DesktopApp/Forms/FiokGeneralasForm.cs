using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class FiokGeneralasForm : Form
    {
        private const string AppCim = "oktatasipenzugykezelo.hu";

        private Osztaly osztaly;
        private List<Diak> diakok;
        private List<MeghivoSor> kodok = new List<MeghivoSor>();
        private bool nyomtatva = false;
        private int kovetkezoLap = 0;

        public FiokGeneralasForm(Osztaly osztaly, List<Diak> diakok)
        {
            InitializeComponent();
            this.osztaly = osztaly;
            this.diakok = diakok;
        }

        private void FiokGeneralasForm_Load(object sender, EventArgs e)
        {
            Segedek.Lekerekit(btnGeneralas, 8);
            Segedek.LetiltottSzin(btnGeneralas, Color.FromArgb(176, 197, 240));
            Segedek.LetiltottSzin(btnNyomtatas, Color.FromArgb(243, 244, 246));

            lblFigyelmeztetes.Visible = false;
            btnNyomtatas.Enabled = false;

            foreach (Diak d in diakok)
            {
                dgvKodok.Rows.Add(d.Nev, d.Kod, "", "");
            }
            dgvKodok.ClearSelection();

            if (diakok.Count == 0)
            {
                lblInfo.Text = osztaly.Nev + " · Mindenkinek van már app fiókja.";
                btnGeneralas.Enabled = false;
            }
            else
            {
                lblInfo.Text = osztaly.Nev + " · " + diakok.Count + " diáknak még nincs app fiókja.";
            }
        }

        private async void btnGeneralas_Click(object sender, EventArgs e)
        {
            DialogResult valasz = MessageBox.Show(
                diakok.Count + " diáknak generálsz meghívókódot. Ha valamelyiküknek volt már korábbi, fel nem használt kódja, az érvénytelen lesz.\n\nFolytatod?",
                "Kódok generálása", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (valasz != DialogResult.Yes)
            {
                return;
            }

            btnGeneralas.Enabled = false;
            try
            {
                kodok = await ApiKliens.MeghivokGeneralasa(osztaly.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült a kódokat generálni", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnGeneralas.Enabled = true;
                return;
            }

            dgvKodok.Rows.Clear();
            foreach (MeghivoSor m in kodok)
            {
                dgvKodok.Rows.Add(m.Nev, m.Kod, m.Meghivo, m.Ervenyes);
            }
            dgvKodok.ClearSelection();

            lblFigyelmeztetes.Visible = true;
            btnNyomtatas.Enabled = true;
        }

        private void btnNyomtatas_Click(object sender, EventArgs e)
        {
            ((Form)ppdElonezet).WindowState = FormWindowState.Maximized;
            ppdElonezet.ShowDialog(this);
            nyomtatva = true;
        }

        private void pdLapok_BeginPrint(object sender, PrintEventArgs e)
        {
            kovetkezoLap = 0;
        }

        private void pdLapok_PrintPage(object sender, PrintPageEventArgs e)
        {
            Rectangle terulet = e.MarginBounds;
            int szel = terulet.Width / 2;
            int mag = terulet.Height / 5;

            using (Font kicsi = new Font("Segoe UI", 8))
            using (Font nevBetu = new Font("Segoe UI", 13, FontStyle.Bold))
            using (Font kodBetu = new Font("Consolas", 18, FontStyle.Bold))
            using (Pen vagovonal = new Pen(Color.Gray))
            {
                vagovonal.DashStyle = DashStyle.Dash;

                for (int i = 0; i < 10 && kovetkezoLap < kodok.Count; i++)
                {
                    MeghivoSor m = kodok[kovetkezoLap];
                    int x = terulet.Left + (i % 2) * szel;
                    int y = terulet.Top + (i / 2) * mag;

                    e.Graphics.DrawRectangle(vagovonal, x, y, szel, mag);

                    e.Graphics.DrawString(Munkamenet.Intezmeny.ShortName + " · " + osztaly.Nev, kicsi, Brushes.Gray, x + 12, y + 10);
                    e.Graphics.DrawString(m.Nev, nevBetu, Brushes.Black, x + 12, y + 26);
                    e.Graphics.DrawString("Meghívókód:", kicsi, Brushes.Gray, x + 12, y + 60);
                    e.Graphics.DrawString(m.Meghivo, kodBetu, Brushes.Black, x + 12, y + 74);
                    e.Graphics.DrawString("Iskola kódja: " + Munkamenet.Intezmeny.Code + "   ·   Érvényes: " + m.Ervenyes, kicsi, Brushes.Black, x + 12, y + 112);
                    RectangleF szovegHelye = new RectangleF(x + 12, y + 130, szel - 24, mag - 136);
                    e.Graphics.DrawString("Nyisd meg: " + AppCim + ", és válaszd a „Van kódom” gombot.", kicsi, Brushes.Black, szovegHelye);

                    kovetkezoLap++;
                }
            }

            e.HasMorePages = kovetkezoLap < kodok.Count;
        }

        private void FiokGeneralasForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (kodok.Count == 0 || nyomtatva)
            {
                return;
            }

            DialogResult valasz = MessageBox.Show(
                "A kódokat még nem nyomtattad ki. Bezárás után nem lehet őket újra megnézni, csak újakat generálni.\n\nBiztosan bezárod?",
                "Fiókok generálása", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (valasz != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}