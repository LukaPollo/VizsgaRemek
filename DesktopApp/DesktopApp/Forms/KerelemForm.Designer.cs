namespace DesktopApp.Forms
{
    partial class KerelemForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KerelemForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblNevCimke = new System.Windows.Forms.Label();
            this.txtNev = new System.Windows.Forms.TextBox();
            this.lblOsszegCimke = new System.Windows.Forms.Label();
            this.txtOsszeg = new System.Windows.Forms.TextBox();
            this.lblHataridoCimke = new System.Windows.Forms.Label();
            this.dtpHatarido = new System.Windows.Forms.DateTimePicker();
            this.lblCelcsoportCimke = new System.Windows.Forms.Label();
            this.chkMind = new System.Windows.Forms.CheckBox();
            this.clbOsztalyok = new System.Windows.Forms.CheckedListBox();
            this.chkOfoBeszedhet = new System.Windows.Forms.CheckBox();
            this.lblLeirasCimke = new System.Windows.Forms.Label();
            this.txtLeiras = new System.Windows.Forms.TextBox();
            this.lblHiba = new System.Windows.Forms.Label();
            this.btnMegse = new System.Windows.Forms.Button();
            this.btnMentes = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(173, 25);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Új fizetési kérelem";
            // 
            // lblNevCimke
            // 
            this.lblNevCimke.AutoSize = true;
            this.lblNevCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNevCimke.Location = new System.Drawing.Point(24, 70);
            this.lblNevCimke.Name = "lblNevCimke";
            this.lblNevCimke.Size = new System.Drawing.Size(78, 15);
            this.lblNevCimke.TabIndex = 1;
            this.lblNevCimke.Text = "Kérelem neve";
            // 
            // txtNev
            // 
            this.txtNev.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNev.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtNev.Location = new System.Drawing.Point(24, 90);
            this.txtNev.MaxLength = 160;
            this.txtNev.Name = "txtNev";
            this.txtNev.Size = new System.Drawing.Size(496, 23);
            this.txtNev.TabIndex = 2;
            // 
            // lblOsszegCimke
            // 
            this.lblOsszegCimke.AutoSize = true;
            this.lblOsszegCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblOsszegCimke.Location = new System.Drawing.Point(24, 138);
            this.lblOsszegCimke.Name = "lblOsszegCimke";
            this.lblOsszegCimke.Size = new System.Drawing.Size(127, 15);
            this.lblOsszegCimke.TabIndex = 3;
            this.lblOsszegCimke.Text = "Összeg diákonként (Ft)";
            // 
            // txtOsszeg
            // 
            this.txtOsszeg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOsszeg.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOsszeg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtOsszeg.Location = new System.Drawing.Point(24, 158);
            this.txtOsszeg.MaxLength = 7;
            this.txtOsszeg.Name = "txtOsszeg";
            this.txtOsszeg.Size = new System.Drawing.Size(236, 23);
            this.txtOsszeg.TabIndex = 4;
            this.txtOsszeg.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOsszeg_KeyPress);
            // 
            // lblHataridoCimke
            // 
            this.lblHataridoCimke.AutoSize = true;
            this.lblHataridoCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblHataridoCimke.Location = new System.Drawing.Point(281, 138);
            this.lblHataridoCimke.Name = "lblHataridoCimke";
            this.lblHataridoCimke.Size = new System.Drawing.Size(92, 15);
            this.lblHataridoCimke.TabIndex = 5;
            this.lblHataridoCimke.Text = "Fizetési határidő";
            // 
            // dtpHatarido
            // 
            this.dtpHatarido.CustomFormat = "yyyy. MM. dd.";
            this.dtpHatarido.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpHatarido.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpHatarido.Location = new System.Drawing.Point(284, 156);
            this.dtpHatarido.Name = "dtpHatarido";
            this.dtpHatarido.Size = new System.Drawing.Size(236, 25);
            this.dtpHatarido.TabIndex = 6;
            // 
            // lblCelcsoportCimke
            // 
            this.lblCelcsoportCimke.AutoSize = true;
            this.lblCelcsoportCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCelcsoportCimke.Location = new System.Drawing.Point(24, 206);
            this.lblCelcsoportCimke.Name = "lblCelcsoportCimke";
            this.lblCelcsoportCimke.Size = new System.Drawing.Size(65, 15);
            this.lblCelcsoportCimke.TabIndex = 7;
            this.lblCelcsoportCimke.Text = "Kiknek szól";
            // 
            // chkMind
            // 
            this.chkMind.AutoSize = true;
            this.chkMind.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkMind.Location = new System.Drawing.Point(24, 228);
            this.chkMind.Name = "chkMind";
            this.chkMind.Size = new System.Drawing.Size(106, 19);
            this.chkMind.TabIndex = 8;
            this.chkMind.Text = "Minden osztály";
            this.chkMind.UseVisualStyleBackColor = true;
            this.chkMind.CheckedChanged += new System.EventHandler(this.chkMind_CheckedChanged);
            // 
            // clbOsztalyok
            // 
            this.clbOsztalyok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.clbOsztalyok.CheckOnClick = true;
            this.clbOsztalyok.ColumnWidth = 118;
            this.clbOsztalyok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.clbOsztalyok.FormattingEnabled = true;
            this.clbOsztalyok.Location = new System.Drawing.Point(24, 254);
            this.clbOsztalyok.MultiColumn = true;
            this.clbOsztalyok.Name = "clbOsztalyok";
            this.clbOsztalyok.Size = new System.Drawing.Size(496, 128);
            this.clbOsztalyok.TabIndex = 9;
            this.clbOsztalyok.SelectedIndexChanged += new System.EventHandler(this.clbOsztalyok_SelectedIndexChanged);
            // 
            // chkOfoBeszedhet
            // 
            this.chkOfoBeszedhet.AutoSize = true;
            this.chkOfoBeszedhet.Checked = true;
            this.chkOfoBeszedhet.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOfoBeszedhet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkOfoBeszedhet.Location = new System.Drawing.Point(24, 396);
            this.chkOfoBeszedhet.Name = "chkOfoBeszedhet";
            this.chkOfoBeszedhet.Size = new System.Drawing.Size(249, 19);
            this.chkOfoBeszedhet.TabIndex = 10;
            this.chkOfoBeszedhet.Text = "Az osztályfőnök is beszedheti készpénzben";
            this.chkOfoBeszedhet.UseVisualStyleBackColor = true;
            // 
            // lblLeirasCimke
            // 
            this.lblLeirasCimke.AutoSize = true;
            this.lblLeirasCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLeirasCimke.Location = new System.Drawing.Point(24, 428);
            this.lblLeirasCimke.Name = "lblLeirasCimke";
            this.lblLeirasCimke.Size = new System.Drawing.Size(119, 15);
            this.lblLeirasCimke.TabIndex = 11;
            this.lblLeirasCimke.Text = "Leírás (nem kötelező)";
            // 
            // txtLeiras
            // 
            this.txtLeiras.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLeiras.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLeiras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtLeiras.Location = new System.Drawing.Point(24, 448);
            this.txtLeiras.MaxLength = 1000;
            this.txtLeiras.Multiline = true;
            this.txtLeiras.Name = "txtLeiras";
            this.txtLeiras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLeiras.Size = new System.Drawing.Size(496, 70);
            this.txtLeiras.TabIndex = 12;
            // 
            // lblHiba
            // 
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 524);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(496, 36);
            this.lblHiba.TabIndex = 13;
            this.lblHiba.Visible = false;
            // 
            // btnMegse
            // 
            this.btnMegse.BackColor = System.Drawing.Color.White;
            this.btnMegse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMegse.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMegse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMegse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMegse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMegse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMegse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMegse.Location = new System.Drawing.Point(232, 568);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 14;
            this.btnMegse.Text = "Mégse";
            this.btnMegse.UseVisualStyleBackColor = false;
            // 
            // btnMentes
            // 
            this.btnMentes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnMentes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMentes.FlatAppearance.BorderSize = 0;
            this.btnMentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMentes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMentes.ForeColor = System.Drawing.Color.White;
            this.btnMentes.Location = new System.Drawing.Point(350, 568);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(170, 36);
            this.btnMentes.TabIndex = 15;
            this.btnMentes.Text = "Mentés piszkozatként";
            this.btnMentes.UseVisualStyleBackColor = false;
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
            // 
            // KerelemForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(544, 628);
            this.Controls.Add(this.btnMentes);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.txtLeiras);
            this.Controls.Add(this.lblLeirasCimke);
            this.Controls.Add(this.chkOfoBeszedhet);
            this.Controls.Add(this.clbOsztalyok);
            this.Controls.Add(this.chkMind);
            this.Controls.Add(this.lblCelcsoportCimke);
            this.Controls.Add(this.dtpHatarido);
            this.Controls.Add(this.lblHataridoCimke);
            this.Controls.Add(this.txtOsszeg);
            this.Controls.Add(this.lblOsszegCimke);
            this.Controls.Add(this.txtNev);
            this.Controls.Add(this.lblNevCimke);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KerelemForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Új kérelem";
            this.Load += new System.EventHandler(this.KerelemForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblNevCimke;
        private System.Windows.Forms.TextBox txtNev;
        private System.Windows.Forms.Label lblOsszegCimke;
        private System.Windows.Forms.TextBox txtOsszeg;
        private System.Windows.Forms.Label lblHataridoCimke;
        private System.Windows.Forms.DateTimePicker dtpHatarido;
        private System.Windows.Forms.Label lblCelcsoportCimke;
        private System.Windows.Forms.CheckBox chkMind;
        private System.Windows.Forms.CheckedListBox clbOsztalyok;
        private System.Windows.Forms.CheckBox chkOfoBeszedhet;
        private System.Windows.Forms.Label lblLeirasCimke;
        private System.Windows.Forms.TextBox txtLeiras;
        private System.Windows.Forms.Label lblHiba;
        private System.Windows.Forms.Button btnMegse;
        private System.Windows.Forms.Button btnMentes;
    }
}
