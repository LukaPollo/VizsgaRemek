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

namespace DesktopApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void pnlLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "1234")
            {
                MainForm mainForm = new MainForm();
                mainForm.FormClosed += (s, args) => Close();
                this.Hide();
                mainForm.Show();
            } else
            {
                MessageBox.Show("Hibás felhasználónév vagy jelszó!", "HIBA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
