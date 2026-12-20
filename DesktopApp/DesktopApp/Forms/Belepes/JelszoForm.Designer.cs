namespace DesktopApp.Forms
{
    partial class JelszoForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JelszoForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblAlcim = new System.Windows.Forms.Label();
            this.lblIntezmeny = new System.Windows.Forms.Label();
            this.lblLepes1 = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnKodKuldes = new System.Windows.Forms.Button();
            this.lblVonal = new System.Windows.Forms.Label();
            this.lblLepes2 = new System.Windows.Forms.Label();
            this.lblKod = new System.Windows.Forms.Label();
            this.txtKod = new System.Windows.Forms.TextBox();
            this.lblJelszo = new System.Windows.Forms.Label();
            this.txtJelszo = new System.Windows.Forms.TextBox();
            this.lblJelszo2 = new System.Windows.Forms.Label();
            this.txtJelszo2 = new System.Windows.Forms.TextBox();
            this.lblTipp = new System.Windows.Forms.Label();
            this.chkMutat = new System.Windows.Forms.CheckBox();
            this.lblHiba = new System.Windows.Forms.Label();
            this.btnMentes = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(40, 24);
            this.lblCim.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(460, 34);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Elfelejtett jelszó";
            this.lblCim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAlcim
            // 
            this.lblAlcim.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblAlcim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAlcim.Location = new System.Drawing.Point(40, 60);
            this.lblAlcim.Name = "lblAlcim";
            this.lblAlcim.Size = new System.Drawing.Size(460, 22);
            this.lblAlcim.TabIndex = 1;
            this.lblAlcim.Text = "Kódot küldünk az e-mail címedre";
            this.lblAlcim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIntezmeny
            // 
            this.lblIntezmeny.AutoEllipsis = true;
            this.lblIntezmeny.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.lblIntezmeny.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblIntezmeny.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.lblIntezmeny.Location = new System.Drawing.Point(40, 96);
            this.lblIntezmeny.Name = "lblIntezmeny";
            this.lblIntezmeny.Size = new System.Drawing.Size(460, 40);
            this.lblIntezmeny.TabIndex = 2;
            this.lblIntezmeny.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLepes1
            // 
            this.lblLepes1.AutoSize = true;
            this.lblLepes1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblLepes1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblLepes1.Location = new System.Drawing.Point(40, 152);
            this.lblLepes1.Name = "lblLepes1";
            this.lblLepes1.Size = new System.Drawing.Size(165, 17);
            this.lblLepes1.TabIndex = 3;
            this.lblLepes1.Text = "Add meg az e-mail címed";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblEmail.Location = new System.Drawing.Point(40, 182);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(64, 15);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "E-mail cím";
            // 
            // txtEmail
            // 
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtEmail.Location = new System.Drawing.Point(40, 202);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(320, 45);
            this.txtEmail.TabIndex = 5;
            // 
            // btnKodKuldes
            // 
            this.btnKodKuldes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKodKuldes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKodKuldes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnKodKuldes.FlatAppearance.BorderSize = 0;
            this.btnKodKuldes.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnKodKuldes.ForeColor = System.Drawing.Color.White;
            this.btnKodKuldes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(94)))), ((int)(((byte)(200)))));
            this.btnKodKuldes.Location = new System.Drawing.Point(370, 202);
            this.btnKodKuldes.Name = "btnKodKuldes";
            this.btnKodKuldes.Size = new System.Drawing.Size(130, 45);
            this.btnKodKuldes.TabIndex = 6;
            this.btnKodKuldes.Text = "Kód küldése";
            this.btnKodKuldes.Click += new System.EventHandler(this.btnKodKuldes_Click);
            // 
            // lblVonal
            // 
            this.lblVonal.BackColor = System.Drawing.Color.Silver;
            this.lblVonal.Location = new System.Drawing.Point(40, 262);
            this.lblVonal.Name = "lblVonal";
            this.lblVonal.Size = new System.Drawing.Size(460, 1);
            this.lblVonal.TabIndex = 7;
            // 
            // lblLepes2
            // 
            this.lblLepes2.AutoSize = true;
            this.lblLepes2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblLepes2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblLepes2.Location = new System.Drawing.Point(40, 278);
            this.lblLepes2.Name = "lblLepes2";
            this.lblLepes2.Size = new System.Drawing.Size(209, 17);
            this.lblLepes2.TabIndex = 8;
            this.lblLepes2.Text = "Add meg a kódot és az új jelszót";
            // 
            // lblKod
            // 
            this.lblKod.AutoSize = true;
            this.lblKod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblKod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblKod.Location = new System.Drawing.Point(40, 308);
            this.lblKod.Name = "lblKod";
            this.lblKod.Size = new System.Drawing.Size(132, 15);
            this.lblKod.TabIndex = 9;
            this.lblKod.Text = "Kód (e-mailben kaptad)";
            // 
            // txtKod
            // 
            this.txtKod.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKod.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtKod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtKod.Location = new System.Drawing.Point(40, 328);
            this.txtKod.MaxLength = 6;
            this.txtKod.Name = "txtKod";
            this.txtKod.SelectedText = "";
            this.txtKod.Size = new System.Drawing.Size(460, 45);
            this.txtKod.TabIndex = 10;
            // 
            // lblJelszo
            // 
            this.lblJelszo.AutoSize = true;
            this.lblJelszo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblJelszo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblJelszo.Location = new System.Drawing.Point(40, 380);
            this.lblJelszo.Name = "lblJelszo";
            this.lblJelszo.Size = new System.Drawing.Size(50, 15);
            this.lblJelszo.TabIndex = 11;
            this.lblJelszo.Text = "Új jelszó";
            // 
            // txtJelszo
            // 
            this.txtJelszo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtJelszo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJelszo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtJelszo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtJelszo.Location = new System.Drawing.Point(40, 400);
            this.txtJelszo.MaxLength = 6;
            this.txtJelszo.Name = "txtJelszo";
            this.txtJelszo.SelectedText = "";
            this.txtJelszo.Size = new System.Drawing.Size(460, 45);
            this.txtJelszo.TabIndex = 12;
            this.txtJelszo.UseSystemPasswordChar = true;
            // 
            // lblJelszo2
            // 
            this.lblJelszo2.AutoSize = true;
            this.lblJelszo2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblJelszo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblJelszo2.Location = new System.Drawing.Point(40, 452);
            this.lblJelszo2.Name = "lblJelszo2";
            this.lblJelszo2.Size = new System.Drawing.Size(119, 15);
            this.lblJelszo2.TabIndex = 13;
            this.lblJelszo2.Text = "Új jelszó még egyszer";
            // 
            // txtJelszo2
            // 
            this.txtJelszo2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtJelszo2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJelszo2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtJelszo2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtJelszo2.Location = new System.Drawing.Point(40, 472);
            this.txtJelszo2.MaxLength = 6;
            this.txtJelszo2.Name = "txtJelszo2";
            this.txtJelszo2.SelectedText = "";
            this.txtJelszo2.Size = new System.Drawing.Size(460, 45);
            this.txtJelszo2.TabIndex = 14;
            this.txtJelszo2.UseSystemPasswordChar = true;
            // 
            // lblTipp
            // 
            this.lblTipp.AutoSize = true;
            this.lblTipp.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblTipp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTipp.Location = new System.Drawing.Point(40, 520);
            this.lblTipp.Name = "lblTipp";
            this.lblTipp.Size = new System.Drawing.Size(264, 13);
            this.lblTipp.TabIndex = 15;
            this.lblTipp.Text = "Legalább 8 karakter, betű és szám is legyen benne";
            // 
            // chkMutat
            // 
            this.chkMutat.AutoSize = true;
            this.chkMutat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkMutat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.chkMutat.Location = new System.Drawing.Point(40, 540);
            this.chkMutat.Name = "chkMutat";
            this.chkMutat.Size = new System.Drawing.Size(132, 19);
            this.chkMutat.TabIndex = 16;
            this.chkMutat.Text = "Jelszó megjelenítése";
            this.chkMutat.CheckedChanged += new System.EventHandler(this.chkMutat_CheckedChanged);
            // 
            // lblHiba
            // 
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(40, 566);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(460, 36);
            this.lblHiba.TabIndex = 17;
            // 
            // btnMentes
            // 
            this.btnMentes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMentes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnMentes.FlatAppearance.BorderSize = 0;
            this.btnMentes.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnMentes.ForeColor = System.Drawing.Color.White;
            this.btnMentes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(94)))), ((int)(((byte)(200)))));
            this.btnMentes.Location = new System.Drawing.Point(40, 610);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(460, 44);
            this.btnMentes.TabIndex = 18;
            this.btnMentes.Text = "Jelszó módosítása";
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
            // 
            // JelszoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(540, 681);
            this.Controls.Add(this.btnMentes);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.chkMutat);
            this.Controls.Add(this.lblTipp);
            this.Controls.Add(this.txtJelszo2);
            this.Controls.Add(this.lblJelszo2);
            this.Controls.Add(this.txtJelszo);
            this.Controls.Add(this.lblJelszo);
            this.Controls.Add(this.txtKod);
            this.Controls.Add(this.lblKod);
            this.Controls.Add(this.lblLepes2);
            this.Controls.Add(this.lblVonal);
            this.Controls.Add(this.btnKodKuldes);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblLepes1);
            this.Controls.Add(this.lblIntezmeny);
            this.Controls.Add(this.lblAlcim);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "JelszoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Elfelejtett jelszó";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblAlcim;
        private System.Windows.Forms.Label lblIntezmeny;
        private System.Windows.Forms.Label lblLepes1;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnKodKuldes;
        private System.Windows.Forms.Label lblVonal;
        private System.Windows.Forms.Label lblLepes2;
        private System.Windows.Forms.Label lblKod;
        private System.Windows.Forms.TextBox txtKod;
        private System.Windows.Forms.Label lblJelszo;
        private System.Windows.Forms.TextBox txtJelszo;
        private System.Windows.Forms.Label lblJelszo2;
        private System.Windows.Forms.TextBox txtJelszo2;
        private System.Windows.Forms.Label lblTipp;
        private System.Windows.Forms.CheckBox chkMutat;
        private System.Windows.Forms.Label lblHiba;
        private System.Windows.Forms.Button btnMentes;
    }
}