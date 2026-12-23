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
    public partial class NapiZarasForm : Form
    {
        private CultureInfo magyar = new CultureInfo("hu-HU");
        private NapiForgalom adat;
        private bool kesz = false;

        public NapiZarasForm()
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

        private int Vart()
        {
            if (adat == null) { return 0; }
            return adat.Zaras != null ? adat.Zaras.Vart : adat.Keszpenz;
        }

        private async void NapiZarasForm_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtSzamolt, 38);
            Segedek.Mezo(txtMegjegyzes, 34);
            Segedek.Lekerekit(btnLezaras, 8);

            dtpNap.MaxDate = DateTime.Today;
            dtpNap.Value = DateTime.Today;
            kesz = true;

            await Betoltes();
        }

        private async void dtpNap_ValueChanged(object sender, EventArgs e)
        {
            if (!kesz) { return; }
            await Betoltes();
        }

        private async Task Betoltes()
        {
            string nap = dtpNap.Value.ToString("yyyy-MM-dd");
            dgvBizonylatok.Rows.Clear();

            try
            {
                NapiForgalom uj = await ApiKliens.NapiForgalomLekerese(nap);
                if (nap != dtpNap.Value.ToString("yyyy-MM-dd")) { return; }
                adat = uj;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült betölteni a napi forgalmat", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foreach (NapiBizonylat b in adat.Bizonylatok)
            {
                int i = dgvBizonylatok.Rows.Add(b.Szam, b.Ido, b.Diak, b.ForrasNev, Ft(b.Keszpenz), Ft(b.Utalas));
                if (b.Sztornozott)
                {
                    DataGridViewRow sor = dgvBizonylatok.Rows[i];
                    sor.DefaultCellStyle.ForeColor = Color.FromArgb(156, 163, 175);
                    sor.Cells[colNSzam.Index].Style.Font = new Font(dgvBizonylatok.Font, FontStyle.Strikeout);
                    sor.Cells[colNForras.Index].Style.ForeColor = Color.FromArgb(185, 28, 28);
                }
            }
            dgvBizonylatok.ClearSelection();
            lblUres.Visible = adat.Bizonylatok.Count == 0;

            lblErtekek.Text = Ft(adat.PenztarKeszpenz) + Environment.NewLine + Ft(adat.PenztarUtalas) + Environment.NewLine + Ft(adat.LeadasKeszpenz);
            lblKeszpenz.Text = Ft(adat.Keszpenz);
            lblDarab.Text = adat.Darab + " bizonylat" + (adat.SztornoDarab > 0 ? " · " + adat.SztornoDarab + " sztornózva" : "")
                + " · összes utalás " + Ft(adat.PenztarUtalas);

            ZarasMegjelenitese();
        }

        private void ZarasMegjelenitese()
        {
            bool lezart = adat.Zaras != null;
            bool ma = dtpNap.Value.Date == DateTime.Today;

            lblVart.Text = Ft(Vart());
            txtSzamolt.Enabled = !lezart;
            txtMegjegyzes.Enabled = !lezart;
            btnLezaras.Visible = !lezart;

            if (lezart)
            {
                txtSzamolt.Text = adat.Zaras.Szamolt.ToString("N0", magyar);
                txtMegjegyzes.Text = adat.Zaras.Megjegyzes ?? "";
                lblZarasAllapot.Text = "Lezárva: " + adat.Zaras.Idopont + " · " + adat.Zaras.Lezarta;
                if (adat.Zaras.Vart != adat.Keszpenz)
                {
                    lblZarasAllapot.Text += Environment.NewLine + "A zárás óta sztornó történt: a bizonylatok szerinti készpénz most " + Ft(adat.Keszpenz) + ".";
                }
                lblZarasAllapot.ForeColor = Color.FromArgb(15, 110, 86);
            }
            else
            {
                txtSzamolt.Text = "";
                txtMegjegyzes.Text = "";
                lblZarasAllapot.Text = ma
                    ? "A lezárás után ma már nem lehet befizetést rögzíteni és leadást átvenni."
                    : "Ez a nap még nincs lezárva.";
                lblZarasAllapot.ForeColor = Color.FromArgb(107, 114, 128);
            }

            Elteres();
        }

        private void Elteres()
        {
            int szamolt = Szamolt();
            if (adat == null || txtSzamolt.Text.Trim() == "" || szamolt < 0)
            {
                lblElteres.Text = "Számold meg a kasszát, és írd be az összeget.";
                lblElteres.ForeColor = Color.FromArgb(107, 114, 128);
                return;
            }

            int kulonbseg = szamolt - Vart();
            if (kulonbseg == 0)
            {
                lblElteres.Text = "Egyezik a várt összeggel.";
                lblElteres.ForeColor = Color.FromArgb(15, 110, 86);
            }
            else
            {
                lblElteres.Text = "Eltérés: " + (kulonbseg > 0 ? "+" : "−") + Ft(Math.Abs(kulonbseg)) + (kulonbseg > 0 ? " (több)" : " (kevesebb)")
                    + (adat.Zaras == null ? " – add meg az okát a megjegyzésben." : "");
                lblElteres.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        private void txtSzamolt_TextChanged(object sender, EventArgs e)
        {
            Elteres();
        }

        private async void btnLezaras_Click(object sender, EventArgs e)
        {
            if (adat == null) { return; }

            int szamolt = Szamolt();
            if (txtSzamolt.Text.Trim() == "" || szamolt < 0)
            {
                MessageBox.Show("Írd be a megszámolt készpénzt.", "Nap lezárása", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSzamolt.Focus();
                return;
            }

            string megjegyzes = txtMegjegyzes.Text.Trim();
            if (szamolt != Vart() && megjegyzes.Length < 3)
            {
                MessageBox.Show("Eltérésnél add meg az okát a megjegyzésben.", "Nap lezárása", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMegjegyzes.Focus();
                return;
            }

            bool ma = dtpNap.Value.Date == DateTime.Today;
            string kerdes = dtpNap.Value.ToString("yyyy. MM. dd.") + Environment.NewLine
                + "Várt készpénz: " + Ft(Vart()) + ", megszámolt: " + Ft(szamolt) + Environment.NewLine + Environment.NewLine
                + "Lezárod a napot?" + (ma ? " Utána ma már nem lehet befizetést rögzíteni." : "") + " A zárás nem vonható vissza.";
            if (MessageBox.Show(kerdes, "Nap lezárása", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            btnLezaras.Enabled = false;
            try
            {
                string uzenet = await ApiKliens.NapLezarasa(new
                {
                    nap = dtpNap.Value.ToString("yyyy-MM-dd"),
                    szamolt = szamolt,
                    megjegyzes = megjegyzes
                });
                MessageBox.Show(uzenet, "Nap lezárva", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await Betoltes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nem sikerült lezárni a napot", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLezaras.Enabled = true;
            }
        }
    }
}
