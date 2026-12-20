namespace DesktopApp.Forms
{
    partial class KedvezmenyForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KedvezmenyForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblDiak = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.rdoKedvezmeny = new System.Windows.Forms.RadioButton();
            this.txtKedvezmeny = new System.Windows.Forms.TextBox();
            this.lblFt = new System.Windows.Forms.Label();
            this.rdoElengedes = new System.Windows.Forms.RadioButton();
            this.lblIndoklasCimke = new System.Windows.Forms.Label();
            this.txtIndoklas = new System.Windows.Forms.TextBox();
            this.lblUjOsszeg = new System.Windows.Forms.Label();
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
            this.lblCim.Size = new System.Drawing.Size(222, 25);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Kedvezmény, elengedés";
            // 
            // lblDiak
            // 
            this.lblDiak.AutoSize = true;
            this.lblDiak.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDiak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblDiak.Location = new System.Drawing.Point(24, 58);
            this.lblDiak.Name = "lblDiak";
            this.lblDiak.Size = new System.Drawing.Size(124, 17);
            this.lblDiak.TabIndex = 1;
            this.lblDiak.Text = "Diák neve · osztály";
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblInfo.Location = new System.Drawing.Point(24, 80);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(187, 15);
            this.lblInfo.TabIndex = 2;
            this.lblInfo.Text = "Eredeti összeg: 0 Ft · befizetve: 0 Ft";
            // 
            // rdoKedvezmeny
            // 
            this.rdoKedvezmeny.AutoSize = true;
            this.rdoKedvezmeny.Checked = true;
            this.rdoKedvezmeny.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rdoKedvezmeny.Location = new System.Drawing.Point(24, 116);
            this.rdoKedvezmeny.Name = "rdoKedvezmeny";
            this.rdoKedvezmeny.Size = new System.Drawing.Size(92, 19);
            this.rdoKedvezmeny.TabIndex = 3;
            this.rdoKedvezmeny.TabStop = true;
            this.rdoKedvezmeny.Text = "Kedvezmény";
            this.rdoKedvezmeny.UseVisualStyleBackColor = true;
            this.rdoKedvezmeny.CheckedChanged += new System.EventHandler(this.rdoKedvezmeny_CheckedChanged);
            // 
            // txtKedvezmeny
            // 
            this.txtKedvezmeny.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKedvezmeny.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKedvezmeny.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtKedvezmeny.Location = new System.Drawing.Point(44, 142);
            this.txtKedvezmeny.MaxLength = 7;
            this.txtKedvezmeny.Name = "txtKedvezmeny";
            this.txtKedvezmeny.Size = new System.Drawing.Size(180, 23);
            this.txtKedvezmeny.TabIndex = 4;
            this.txtKedvezmeny.TextChanged += new System.EventHandler(this.txtKedvezmeny_TextChanged);
            this.txtKedvezmeny.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtKedvezmeny_KeyPress);
            // 
            // lblFt
            // 
            this.lblFt.AutoSize = true;
            this.lblFt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFt.Location = new System.Drawing.Point(232, 151);
            this.lblFt.Name = "lblFt";
            this.lblFt.Size = new System.Drawing.Size(17, 15);
            this.lblFt.TabIndex = 5;
            this.lblFt.Text = "Ft";
            // 
            // rdoElengedes
            // 
            this.rdoElengedes.AutoSize = true;
            this.rdoElengedes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.rdoElengedes.Location = new System.Drawing.Point(24, 190);
            this.rdoElengedes.Name = "rdoElengedes";
            this.rdoElengedes.Size = new System.Drawing.Size(207, 19);
            this.rdoElengedes.TabIndex = 6;
            this.rdoElengedes.Text = "Teljes elengedés (nem kell fizetnie)";
            this.rdoElengedes.UseVisualStyleBackColor = true;
            // 
            // lblIndoklasCimke
            // 
            this.lblIndoklasCimke.AutoSize = true;
            this.lblIndoklasCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblIndoklasCimke.Location = new System.Drawing.Point(24, 226);
            this.lblIndoklasCimke.Name = "lblIndoklasCimke";
            this.lblIndoklasCimke.Size = new System.Drawing.Size(51, 15);
            this.lblIndoklasCimke.TabIndex = 7;
            this.lblIndoklasCimke.Text = "Indoklás";
            // 
            // txtIndoklas
            // 
            this.txtIndoklas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndoklas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIndoklas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtIndoklas.Location = new System.Drawing.Point(24, 246);
            this.txtIndoklas.MaxLength = 255;
            this.txtIndoklas.Multiline = true;
            this.txtIndoklas.Name = "txtIndoklas";
            this.txtIndoklas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtIndoklas.Size = new System.Drawing.Size(392, 60);
            this.txtIndoklas.TabIndex = 8;
            // 
            // lblUjOsszeg
            // 
            this.lblUjOsszeg.AutoSize = true;
            this.lblUjOsszeg.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblUjOsszeg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUjOsszeg.Location = new System.Drawing.Point(24, 318);
            this.lblUjOsszeg.Name = "lblUjOsszeg";
            this.lblUjOsszeg.Size = new System.Drawing.Size(99, 17);
            this.lblUjOsszeg.TabIndex = 9;
            this.lblUjOsszeg.Text = "Fizetendő: 0 Ft";
            // 
            // lblHiba
            // 
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 344);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(392, 36);
            this.lblHiba.TabIndex = 10;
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
            this.btnMegse.Location = new System.Drawing.Point(188, 388);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 11;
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
            this.btnMentes.Location = new System.Drawing.Point(306, 388);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(110, 36);
            this.btnMentes.TabIndex = 12;
            this.btnMentes.Text = "Mentés";
            this.btnMentes.UseVisualStyleBackColor = false;
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
            // 
            // KedvezmenyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(440, 448);
            this.Controls.Add(this.btnMentes);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.lblUjOsszeg);
            this.Controls.Add(this.txtIndoklas);
            this.Controls.Add(this.lblIndoklasCimke);
            this.Controls.Add(this.rdoElengedes);
            this.Controls.Add(this.lblFt);
            this.Controls.Add(this.txtKedvezmeny);
            this.Controls.Add(this.rdoKedvezmeny);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblDiak);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KedvezmenyForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kedvezmény, elengedés";
            this.Load += new System.EventHandler(this.KedvezmenyForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblDiak;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.RadioButton rdoKedvezmeny;
        private System.Windows.Forms.TextBox txtKedvezmeny;
        private System.Windows.Forms.Label lblFt;
        private System.Windows.Forms.RadioButton rdoElengedes;
        private System.Windows.Forms.Label lblIndoklasCimke;
        private System.Windows.Forms.TextBox txtIndoklas;
        private System.Windows.Forms.Label lblUjOsszeg;
        private System.Windows.Forms.Label lblHiba;
        private System.Windows.Forms.Button btnMegse;
        private System.Windows.Forms.Button btnMentes;
    }
}
