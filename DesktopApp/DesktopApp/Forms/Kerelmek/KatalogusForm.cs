using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class KatalogusForm : Form
    {
        private List<Termek> termekek = new List<Termek>();
        private CultureInfo magyar = new CultureInfo("hu-HU");

        public KatalogusForm()
        {
            InitializeComponent();
            Segedek.Mezo(txtKereses, 36);
            chkKivezetettek.Top = txtKereses.Parent.Top + (txtKereses.Parent.Height - chkKivezetettek.Height) / 2;
            txtKereses.Top += 4;
            Segedek.Lekerekit(btnUjTargy, 8);
            Segedek.Helyorzo(txtKereses, "Keresés: név, kategória…");
        }

        private async void KatalogusForm_Load(object sender, EventArgs e)
        {
            await TermekekBetoltese();
        }

        private async Task TermekekBetoltese()
        {
            try
            {
                termekek = await ApiKliens.TermekekLekerese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a tárgyakat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (IsDisposed)
            {
                return;
            }
            ListaFrissitese();
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private void ListaFrissitese()
        {
            string keres = txtKereses.Text.Trim().ToLower();

            dgvTermekek.Rows.Clear();
            foreach (Termek t in termekek)
            {
                if (!t.Aktiv && !chkKivezetettek.Checked)
                {
                    continue;
                }
                if (keres != "" && !t.Nev.ToLower().Contains(keres) && !t.Kategoria.ToLower().Contains(keres))
                {
                    continue;
                }

                string kategoria = t.Kategoria == "" ? "–" : t.Kategoria;
                string kaucio = t.Visszaadando ? Ft(t.Kaucio) : "–";
                int sor = dgvTermekek.Rows.Add(t.Nev, kategoria, Ft(t.Alapar), t.ValtozatokSzoveg, kaucio, t.Aktiv ? "Aktív" : "Kivezetve");
                dgvTermekek.Rows[sor].Tag = t;
            }
            dgvTermekek.ClearSelection();

            lblUres.Text = termekek.Count == 0 ? "Még nincs tárgy a katalógusban." : "Nincs a keresésnek megfelelő tárgy.";
            lblUres.Visible = dgvTermekek.Rows.Count == 0;
        }

        private void txtKereses_TextChanged(object sender, EventArgs e)
        {
            ListaFrissitese();
        }

        private void chkKivezetettek_CheckedChanged(object sender, EventArgs e)
        {
            ListaFrissitese();
        }

        private Termek KijeloltTermek()
        {
            return dgvTermekek.SelectedRows.Count > 0 ? (Termek)dgvTermekek.SelectedRows[0].Tag : null;
        }

        private async void TermekSzerkesztese(Termek termek)
        {
            using (TargyForm form = new TargyForm(termek))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await TermekekBetoltese();
                }
            }
        }

        private void btnUjTargy_Click(object sender, EventArgs e)
        {
            TermekSzerkesztese(null);
        }

        private void dgvTermekek_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                TermekSzerkesztese(KijeloltTermek());
            }
        }

        private void dgvTermekek_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.Button != MouseButtons.Right)
            {
                return;
            }

            dgvTermekek.ClearSelection();
            dgvTermekek.Rows[e.RowIndex].Selected = true;
            Termek t = KijeloltTermek();

            tsmiKivezetes.Visible = t.Aktiv;
            tsmiVisszaallitas.Visible = !t.Aktiv;
            cmsTermek.Show(Cursor.Position);
        }

        private void tsmiSzerkesztes_Click(object sender, EventArgs e)
        {
            Termek t = KijeloltTermek();
            if (t != null)
            {
                TermekSzerkesztese(t);
            }
        }

        private async void Aktivalas(bool aktiv)
        {
            Termek t = KijeloltTermek();
            if (t == null)
            {
                return;
            }

            try
            {
                string uzenet = await ApiKliens.TermekAktivalasa(t.Id, aktiv);
                MessageBox.Show(uzenet, "Tárgykatalógus", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült menteni", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await TermekekBetoltese();
        }

        private void tsmiKivezetes_Click(object sender, EventArgs e)
        {
            Aktivalas(false);
        }

        private void tsmiVisszaallitas_Click(object sender, EventArgs e)
        {
            Aktivalas(true);
        }

        private void dgvTermekek_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != colAllapot.Index || e.Value == null)
            {
                return;
            }

            Color szin = e.Value.ToString() == "Aktív" ? Color.FromArgb(21, 128, 61) : Color.FromArgb(156, 163, 175);
            e.CellStyle.ForeColor = szin;
            e.CellStyle.SelectionForeColor = szin;
            e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }
    }
}
