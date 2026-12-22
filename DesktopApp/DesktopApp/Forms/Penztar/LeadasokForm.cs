using DesktopApp.DTO;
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

namespace DesktopApp.Forms
{
    public partial class LeadasokForm : Form
    {
        private CultureInfo magyar = new CultureInfo("hu-HU");
        private Leadas kijelolt;

        public LeadasokForm()
        {
            InitializeComponent();
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private int Szamolt()
        {
            string szoveg = txtSzamolt.Text.Replace(" ", "").Replace("\u00A0", "").Replace("Ft", "");
            int osszeg;
            return int.TryParse(szoveg, out osszeg) && osszeg >= 0 ? osszeg : -1;
        }

        private async void LeadasokForm_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtSzamolt, 38);
            Segedek.Mezo(txtIndoklas, 34);
            Segedek.Lekerekit(btnAtvesz, 8);
            Segedek.Lekerekit(btnVisszadob, 8);

            await Betoltes();
        }

        private async Task Betoltes()
        {
            kijelolt = null;
            dgvLeadasok.Rows.Clear();
            ReszletUres();

            try
            {
                List<Leadas> leadasok = await ApiKliens.LeadasokLekerese();
                foreach (Leadas l in leadasok)
                {
                    int i = dgvLeadasok.Rows.Add(l.Osztaly, l.Tanar, Ft(l.Osszeg), l.Leadva);
                    dgvLeadasok.Rows[i].Tag = l;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a leadásokat", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            lblUres.Visible = dgvLeadasok.Rows.Count == 0;
            if (dgvLeadasok.Rows.Count > 0)
            {
                dgvLeadasok.Rows[0].Selected = true;
                await Kivalaszt((Leadas)dgvLeadasok.Rows[0].Tag);
            }
        }

        private void ReszletUres()
        {
            lblReszletCim.Text = "Válassz leadást";
            lblReszletInfo.Text = "A bal oldali listából válaszd ki, melyik leadást számolod.";
            dgvBeszedesek.Rows.Clear();
            lblVart.Text = Ft(0);
            txtSzamolt.Text = "";
            txtIndoklas.Text = "";
            Elteres();
        }

        private async Task Kivalaszt(Leadas l)
        {
            if (l == kijelolt) { return; }
            kijelolt = l;

            lblReszletCim.Text = l.Osztaly + " · " + l.Tanar;
            lblReszletInfo.Text = "Leadva: " + l.Leadva + " · " + l.Diakok + " diák"
                + (string.IsNullOrEmpty(l.Megjegyzes) ? "" : Environment.NewLine + "Megjegyzés: " + l.Megjegyzes);
            lblVart.Text = Ft(l.Osszeg);
            txtSzamolt.Text = "";
            txtIndoklas.Text = "";
            Elteres();
            dgvBeszedesek.Rows.Clear();

            try
            {
                List<LeadasTetel> tetelek = await ApiKliens.LeadasTetelei(l.Id);
                if (kijelolt != l) { return; }
                foreach (LeadasTetel t in tetelek)
                {
                    dgvBeszedesek.Rows.Add(t.Diak, t.Kerelem, Ft(t.Osszeg));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a leadás tételeit", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Elteres()
        {
            int szamolt = Szamolt();
            if (kijelolt == null || txtSzamolt.Text.Trim() == "" || szamolt < 0)
            {
                lblElteres.Text = "Írd be, mennyit számoltál.";
                lblElteres.ForeColor = Color.FromArgb(107, 114, 128);
                return;
            }

            int kulonbseg = szamolt - kijelolt.Osszeg;
            if (kulonbseg == 0)
            {
                lblElteres.Text = "Egyezik a várt összeggel.";
                lblElteres.ForeColor = Color.FromArgb(15, 110, 86);
            }
            else
            {
                lblElteres.Text = "Eltérés: " + (kulonbseg > 0 ? "+" : "−") + Ft(Math.Abs(kulonbseg)) + (kulonbseg > 0 ? " (több)" : " (kevesebb)") + " – add meg az okát.";
                lblElteres.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        private async void dgvLeadasok_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLeadasok.SelectedRows.Count == 0) { return; }
            await Kivalaszt((Leadas)dgvLeadasok.SelectedRows[0].Tag);
        }

        private void txtSzamolt_TextChanged(object sender, EventArgs e)
        {
            Elteres();
        }

        private async void btnAtvesz_Click(object sender, EventArgs e)
        {
            if (kijelolt == null)
            {
                MessageBox.Show("Válassz leadást.", "Átvétel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int szamolt = Szamolt();
            if (txtSzamolt.Text.Trim() == "" || szamolt < 0)
            {
                MessageBox.Show("Írd be a megszámolt összeget.", "Átvétel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSzamolt.Focus();
                return;
            }

            string indoklas = txtIndoklas.Text.Trim();
            bool elteres = szamolt != kijelolt.Osszeg;
            if (elteres && indoklas.Length < 3)
            {
                MessageBox.Show("Eltérésnél add meg az okát.", "Átvétel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIndoklas.Focus();
                return;
            }

            string kerdes = kijelolt.Osztaly + " · " + kijelolt.Tanar + Environment.NewLine
                + "Várt: " + Ft(kijelolt.Osszeg) + ", megszámolt: " + Ft(szamolt) + Environment.NewLine + Environment.NewLine
                + (elteres ? "Az eltéréssel együtt átveszed? " : "Átveszed? ")
                + "Diákonként egy bizonylat készül.";
            if (MessageBox.Show(kerdes, "Leadás átvétele", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            btnAtvesz.Enabled = false;
            try
            {
                string uzenet = await ApiKliens.LeadasAtvetele(kijelolt.Id, new { szamolt = szamolt, indoklas = indoklas });
                MessageBox.Show(uzenet, "Leadás átvéve", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await Betoltes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült átvenni a leadást", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAtvesz.Enabled = true;
            }
        }

        private async void btnVisszadob_Click(object sender, EventArgs e)
        {
            if (kijelolt == null)
            {
                MessageBox.Show("Válassz leadást.", "Visszadobás", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string indoklas = txtIndoklas.Text.Trim();
            if (indoklas.Length < 3)
            {
                MessageBox.Show("Írd be, miért dobod vissza a leadást.", "Visszadobás", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIndoklas.Focus();
                return;
            }

            string kerdes = kijelolt.Osztaly + " · " + kijelolt.Tanar + " · " + Ft(kijelolt.Osszeg) + Environment.NewLine + Environment.NewLine
                + "Visszadobod a leadást? A pénz az osztályfőnöknél marad, és újra leadhatja.";
            if (MessageBox.Show(kerdes, "Leadás visszadobása", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            btnVisszadob.Enabled = false;
            try
            {
                string uzenet = await ApiKliens.LeadasVisszadobasa(kijelolt.Id, new { indoklas = indoklas });
                MessageBox.Show(uzenet, "Leadás visszadobva", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await Betoltes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült visszadobni a leadást", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnVisszadob.Enabled = true;
            }
        }
    }
}
