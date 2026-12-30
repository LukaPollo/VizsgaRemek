using DesktopApp.DTO;
using DesktopApp.Services;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class SztornoForm : Form
    {
        private BizonylatSor bizonylat;

        public string Indoklas { get; private set; }

        public SztornoForm(BizonylatSor b)
        {
            InitializeComponent();
            bizonylat = b;
        }

        private void SztornoForm_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtIndoklas, 36);
            Segedek.Lekerekit(btnSztorno, 8);
            Segedek.Lekerekit(btnMegse, 8);

            lblInfo.Text = bizonylat.Szam + " · " + bizonylat.Datum + Environment.NewLine
                + bizonylat.Diak + " (" + bizonylat.Osztaly + ") · " + bizonylat.Osszeg.ToString("N0", new CultureInfo("hu-HU")) + " Ft";
            txtIndoklas.Focus();
        }

        private void btnSztorno_Click(object sender, EventArgs e)
        {
            string szoveg = txtIndoklas.Text.Trim();
            if (szoveg.Length < 3)
            {
                MessageBox.Show("Írd be, miért sztornózod a bizonylatot.", "Sztornó", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIndoklas.Focus();
                return;
            }

            Indoklas = szoveg;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
