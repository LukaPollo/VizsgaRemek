using DesktopApp.Services;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class KerelemForm : Form
    {
        public KerelemForm()
        {
            InitializeComponent();
            Segedek.Mezo(txtNev, 36);
            Segedek.Mezo(txtOsszeg, 36);
            Segedek.Lekerekit(btnMentes, 8);
            Segedek.Helyorzo(txtNev, "pl. Gólyatábor 2026");
            Segedek.Helyorzo(txtOsszeg, "pl. 25000");
        }
    }
}
