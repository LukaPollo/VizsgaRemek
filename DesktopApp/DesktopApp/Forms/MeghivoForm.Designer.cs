namespace DesktopApp.Forms
{
    partial class MeghivoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MeghivoForm));
            this.lblMeghivoCim = new System.Windows.Forms.Label();
            this.lblMeghivoAlcim = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtKod = new DesktopApp.Vezerlok.KerekTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtOm = new DesktopApp.Vezerlok.KerekTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtJelszo = new DesktopApp.Vezerlok.KerekTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtJelszo2 = new DesktopApp.Vezerlok.KerekTextBox();
            this.lblJelszoTipp = new System.Windows.Forms.Label();
            this.lblHiba = new System.Windows.Forms.Label();
            this.btnLetrehoz = new DesktopApp.Vezerlok.KerekGomb();
            this.chkMutat = new DesktopApp.Vezerlok.KerekCheckBox();
            this.SuspendLayout();
            // 
            // lblMeghivoCim
            // 
            this.lblMeghivoCim.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblMeghivoCim.Location = new System.Drawing.Point(24, 20);
            this.lblMeghivoCim.Name = "lblMeghivoCim";
            this.lblMeghivoCim.Size = new System.Drawing.Size(476, 36);
            this.lblMeghivoCim.TabIndex = 0;
            this.lblMeghivoCim.Text = "Iskola aktiválása";
            this.lblMeghivoCim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMeghivoAlcim
            // 
            this.lblMeghivoAlcim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMeghivoAlcim.Location = new System.Drawing.Point(24, 56);
            this.lblMeghivoAlcim.Name = "lblMeghivoAlcim";
            this.lblMeghivoAlcim.Size = new System.Drawing.Size(476, 20);
            this.lblMeghivoAlcim.TabIndex = 25;
            this.lblMeghivoAlcim.Text = "Az aktiváló kódot az iskola hivatalos e-mail címére küldtük.";
            this.lblMeghivoAlcim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label2.Location = new System.Drawing.Point(24, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 15);
            this.label2.TabIndex = 26;
            this.label2.Text = "Meghívókód";
            // 
            // txtKod
            // 
            this.txtKod.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtKod.BorderRadius = 8;
            this.txtKod.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtKod.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtKod.DefaultText = "";
            this.txtKod.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtKod.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtKod.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKod.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtKod.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtKod.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtKod.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtKod.Location = new System.Drawing.Point(24, 118);
            this.txtKod.MaxLength = 8;
            this.txtKod.Name = "txtKod";
            this.txtKod.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtKod.PlaceholderText = "pl. 048213";
            this.txtKod.SelectedText = "";
            this.txtKod.Size = new System.Drawing.Size(476, 36);
            this.txtKod.TabIndex = 27;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label1.Location = new System.Drawing.Point(24, 164);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 28;
            this.label1.Text = "OM-azonosító";
            // 
            // txtOm
            // 
            this.txtOm.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtOm.BorderRadius = 8;
            this.txtOm.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOm.DefaultText = "";
            this.txtOm.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtOm.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtOm.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtOm.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtOm.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtOm.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtOm.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtOm.Location = new System.Drawing.Point(24, 182);
            this.txtOm.MaxLength = 6;
            this.txtOm.Name = "txtOm";
            this.txtOm.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtOm.PlaceholderText = "pl. 123456";
            this.txtOm.SelectedText = "";
            this.txtOm.Size = new System.Drawing.Size(476, 36);
            this.txtOm.TabIndex = 29;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label3.Location = new System.Drawing.Point(24, 228);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 15);
            this.label3.TabIndex = 30;
            this.label3.Text = "Jelszó";
            // 
            // txtJelszo
            // 
            this.txtJelszo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtJelszo.BorderRadius = 8;
            this.txtJelszo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtJelszo.DefaultText = "";
            this.txtJelszo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtJelszo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtJelszo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtJelszo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtJelszo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtJelszo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtJelszo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtJelszo.Location = new System.Drawing.Point(24, 246);
            this.txtJelszo.Name = "txtJelszo";
            this.txtJelszo.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtJelszo.PlaceholderText = "Legalább 8 karakter";
            this.txtJelszo.SelectedText = "";
            this.txtJelszo.Size = new System.Drawing.Size(476, 36);
            this.txtJelszo.TabIndex = 31;
            this.txtJelszo.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.label4.Location = new System.Drawing.Point(24, 292);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 15);
            this.label4.TabIndex = 32;
            this.label4.Text = "Jelszó újra";
            // 
            // txtJelszo2
            // 
            this.txtJelszo2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtJelszo2.BorderRadius = 8;
            this.txtJelszo2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtJelszo2.DefaultText = "";
            this.txtJelszo2.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtJelszo2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtJelszo2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtJelszo2.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtJelszo2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtJelszo2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtJelszo2.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtJelszo2.Location = new System.Drawing.Point(24, 310);
            this.txtJelszo2.Name = "txtJelszo2";
            this.txtJelszo2.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtJelszo2.PlaceholderText = "\tJelszó még egyszer";
            this.txtJelszo2.SelectedText = "";
            this.txtJelszo2.Size = new System.Drawing.Size(476, 36);
            this.txtJelszo2.TabIndex = 33;
            this.txtJelszo2.UseSystemPasswordChar = true;
            // 
            // lblJelszoTipp
            // 
            this.lblJelszoTipp.AutoSize = true;
            this.lblJelszoTipp.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblJelszoTipp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblJelszoTipp.Location = new System.Drawing.Point(24, 352);
            this.lblJelszoTipp.Name = "lblJelszoTipp";
            this.lblJelszoTipp.Size = new System.Drawing.Size(264, 13);
            this.lblJelszoTipp.TabIndex = 34;
            this.lblJelszoTipp.Text = "Legalább 8 karakter, betű és szám is legyen benne";
            // 
            // lblHiba
            // 
            this.lblHiba.AutoSize = true;
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 404);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(0, 15);
            this.lblHiba.TabIndex = 36;
            // 
            // btnLetrehoz
            // 
            this.btnLetrehoz.BorderRadius = 8;
            this.btnLetrehoz.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLetrehoz.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLetrehoz.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLetrehoz.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLetrehoz.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnLetrehoz.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnLetrehoz.ForeColor = System.Drawing.Color.White;
            this.btnLetrehoz.Location = new System.Drawing.Point(24, 430);
            this.btnLetrehoz.Name = "btnLetrehoz";
            this.btnLetrehoz.Size = new System.Drawing.Size(476, 44);
            this.btnLetrehoz.TabIndex = 37;
            this.btnLetrehoz.Text = "Aktiválás";
            this.btnLetrehoz.Click += new System.EventHandler(this.btnLetrehoz_Click);
            // 
            // chkMutat
            // 
            this.chkMutat.AutoSize = true;
            this.chkMutat.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.chkMutat.CheckedState.BorderRadius = 3;
            this.chkMutat.CheckedState.BorderThickness = 0;
            this.chkMutat.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.chkMutat.Location = new System.Drawing.Point(24, 376);
            this.chkMutat.Name = "chkMutat";
            this.chkMutat.Size = new System.Drawing.Size(132, 19);
            this.chkMutat.TabIndex = 38;
            this.chkMutat.Text = "Jelszó megjelenítése";
            this.chkMutat.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.chkMutat.UncheckedState.BorderRadius = 3;
            this.chkMutat.UncheckedState.BorderThickness = 1;
            this.chkMutat.UncheckedState.FillColor = System.Drawing.Color.White;
            this.chkMutat.CheckedChanged += new System.EventHandler(this.chkMutat_CheckedChanged);
            // 
            // MeghivoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(524, 501);
            this.Controls.Add(this.chkMutat);
            this.Controls.Add(this.btnLetrehoz);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.lblJelszoTipp);
            this.Controls.Add(this.txtJelszo2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtJelszo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtOm);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtKod);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblMeghivoAlcim);
            this.Controls.Add(this.lblMeghivoCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MeghivoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Iskola aktiválása";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMeghivoCim;
        private System.Windows.Forms.Label lblMeghivoAlcim;
        private System.Windows.Forms.Label label2;
        private DesktopApp.Vezerlok.KerekTextBox txtKod;
        private System.Windows.Forms.Label label1;
        private DesktopApp.Vezerlok.KerekTextBox txtOm;
        private System.Windows.Forms.Label label3;
        private DesktopApp.Vezerlok.KerekTextBox txtJelszo;
        private System.Windows.Forms.Label label4;
        private DesktopApp.Vezerlok.KerekTextBox txtJelszo2;
        private System.Windows.Forms.Label lblJelszoTipp;
        private System.Windows.Forms.Label lblHiba;
        private DesktopApp.Vezerlok.KerekGomb btnLetrehoz;
        private DesktopApp.Vezerlok.KerekCheckBox chkMutat;
    }
}