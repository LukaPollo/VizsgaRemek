using DesktopApp.Services;
using System;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class UjJelszoForm : Form
    {
        private string nev;
        private string jelszo;

        public UjJelszoForm(string nev, string jelszo)
        {
            InitializeComponent();
            this.nev = nev;
            this.jelszo = jelszo;
        }

        private void UjJelszoForm_Load(object sender, EventArgs e)
        {
            Segedek.Mezo(txtJelszo, 42);
            Segedek.Lekerekit(btnKesz, 8);

            lblInfo.Text = "Add át a jelszót " + nev + " részére. Első belépéskor meg kell változtatnia.";
            txtJelszo.Text = jelszo;
        }

        private void btnMasolas_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(jelszo);
            btnMasolas.Text = "Másolva";
        }
    }
}