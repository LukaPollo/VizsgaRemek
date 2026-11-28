using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesktopApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            Icon = new Icon(Path.Combine(Application.StartupPath, "Assets", "desktop.ico"));
            Text = "Oktatási Pénzügykezelő - Asztali";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 650);
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
