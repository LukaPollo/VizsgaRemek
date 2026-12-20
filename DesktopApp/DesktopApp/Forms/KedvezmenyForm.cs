using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class KedvezmenyForm : Form
    {
        private Kotelezettseg kotelezettseg;
        private CultureInfo magyar = new CultureInfo("hu-HU");

        public KedvezmenyForm(Kotelezettseg kotelezettseg)
        {
            InitializeComponent();
            Segedek.Mezo(txtKedvezmeny, 36);
            Segedek.Lekerekit(btnMentes, 8);
            Segedek.Helyorzo(txtKedvezmeny, "pl. 5000");
            txtKedvezmeny.Top += 4;
            this.kotelezettseg = kotelezettseg;
        }

        private void KedvezmenyForm_Load(object sender, EventArgs e)
        {
            Kotelezettseg k = kotelezettseg;
            lblDiak.Text = k.Nev + " · " + k.Osztaly;
            lblInfo.Text = "Eredeti összeg: " + Ft(k.Osszeg) + " · befizetve: " + Ft(k.Befizetve);
            if (k.Ofonel > 0)
            {
                lblInfo.Text += " · ofőnél: " + Ft(k.Ofonel);
            }

            rdoElengedes.Checked = k.Statusz == "waived";
            rdoKedvezmeny.Checked = k.Statusz != "waived";
            txtKedvezmeny.Text = k.Kedvezmeny > 0 ? k.Kedvezmeny.ToString() : "";
            txtIndoklas.Text = k.Indoklas;
            Frissites();
        }

        private string Ft(int osszeg)
        {
            return osszeg.ToString("N0", magyar) + " Ft";
        }

        private int BeirtKedvezmeny()
        {
            int kedvezmeny;
            return int.TryParse(txtKedvezmeny.Text, out kedvezmeny) ? kedvezmeny : 0;
        }

        private void Frissites()
        {
            txtKedvezmeny.Enabled = rdoKedvezmeny.Checked;
            if (rdoElengedes.Checked)
            {
                lblUjOsszeg.Text = "Fizetendő: 0 Ft (elengedve)";
            }
            else
            {
                lblUjOsszeg.Text = "Fizetendő: " + Ft(Math.Max(0, kotelezettseg.Osszeg - BeirtKedvezmeny() - kotelezettseg.Befizetve));
            }
        }

        private void rdoKedvezmeny_CheckedChanged(object sender, EventArgs e)
        {
            Frissites();
        }

        private void txtKedvezmeny_TextChanged(object sender, EventArgs e)
        {
            Frissites();
        }

        private void txtKedvezmeny_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private async void btnMentes_Click(object sender, EventArgs e)
        {
            lblHiba.Visible = false;
            btnMentes.Enabled = false;
            try
            {
                string uzenet = await ApiKliens.KedvezmenyMentese(kotelezettseg.Id, new
                {
                    elengedes = rdoElengedes.Checked,
                    kedvezmeny = BeirtKedvezmeny(),
                    indoklas = txtIndoklas.Text.Trim()
                });
                MessageBox.Show(uzenet, "Kedvezmény", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblHiba.Text = ex.Message;
                lblHiba.Visible = true;
                btnMentes.Enabled = true;
                return;
            }

            DialogResult = DialogResult.OK;
        }
    }
}