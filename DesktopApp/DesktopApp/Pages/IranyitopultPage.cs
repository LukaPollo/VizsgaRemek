using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp
{
    public partial class IranyitopultPage : UserControl
    {
        public IranyitopultPage()
        {
            InitializeComponent();
        }

        private void IranyitopultPage_Load(object sender, EventArgs e)
        {
            KontextusBeallit("BGSZC LKT · 2026/27");
        }
        private void KontextusBeallit(string szoveg)
        {
            btnKontextus.Text = szoveg;

            int szovegszelesseg = TextRenderer.MeasureText(szoveg, btnKontextus.Font).Width;
            btnKontextus.Width = szovegszelesseg + 24;
        }
    }
}
