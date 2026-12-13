using DesktopApp.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp.Forms
{
    public partial class DiakForm : Form
    {
        private List<Osztaly> osztalyok;
        private Diak diak;
        private int alapOsztalyId;

        public DiakForm(List<Osztaly> osztalyok, Diak diak, int alapOsztalyId)
        {
            InitializeComponent();
            this.osztalyok = osztalyok;
            this.diak = diak;
            this.alapOsztalyId = alapOsztalyId;
        }
    }
}
