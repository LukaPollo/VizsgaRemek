namespace DesktopApp.Forms
{
    partial class DiakForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DiakForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNev = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtOm = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbOsztaly = new System.Windows.Forms.ComboBox();
            this.lblKod = new System.Windows.Forms.Label();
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
            this.lblCim.Size = new System.Drawing.Size(74, 25);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Új diák";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(24, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Név";
            // 
            // txtNev
            // 
            this.txtNev.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNev.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNev.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNev.ForeColor = System.Drawing.Color.DimGray;
            this.txtNev.Location = new System.Drawing.Point(24, 90);
            this.txtNev.Name = "txtNev";
            this.txtNev.SelectedText = "";
            this.txtNev.Size = new System.Drawing.Size(376, 36);
            this.txtNev.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label2.Location = new System.Drawing.Point(24, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "OM-azonosító";
            // 
            // txtOm
            // 
            this.txtOm.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtOm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtOm.ForeColor = System.Drawing.Color.DimGray;
            this.txtOm.Location = new System.Drawing.Point(24, 156);
            this.txtOm.MaxLength = 11;
            this.txtOm.Name = "txtOm";
            this.txtOm.SelectedText = "";
            this.txtOm.Size = new System.Drawing.Size(376, 36);
            this.txtOm.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label3.Location = new System.Drawing.Point(24, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 15);
            this.label3.TabIndex = 6;
            this.label3.Text = "Osztály";
            // 
            // cmbOsztaly
            // 
            this.cmbOsztaly.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOsztaly.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOsztaly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbOsztaly.ItemHeight = 30;
            this.cmbOsztaly.Location = new System.Drawing.Point(24, 222);
            this.cmbOsztaly.Name = "cmbOsztaly";
            this.cmbOsztaly.Size = new System.Drawing.Size(376, 36);
            this.cmbOsztaly.TabIndex = 7;
            // 
            // lblKod
            // 
            this.lblKod.AutoSize = true;
            this.lblKod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblKod.Location = new System.Drawing.Point(24, 270);
            this.lblKod.Name = "lblKod";
            this.lblKod.Size = new System.Drawing.Size(124, 15);
            this.lblKod.TabIndex = 8;
            this.lblKod.Text = "Belső kód: K7Q2M9XA";
            // 
            // lblHiba
            // 
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 296);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(376, 36);
            this.lblHiba.TabIndex = 9;
            this.lblHiba.Visible = false;
            // 
            // btnMegse
            // 
            this.btnMegse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMegse.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMegse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMegse.BackColor = System.Drawing.Color.White;
            this.btnMegse.FlatAppearance.BorderSize = 1;
            this.btnMegse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMegse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMegse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMegse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMegse.Location = new System.Drawing.Point(98, 340);
            this.btnMegse.Margin = new System.Windows.Forms.Padding(0);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 10;
            this.btnMegse.Text = "Mégse";
            // 
            // btnMentes
            // 
            this.btnMentes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMentes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnMentes.FlatAppearance.BorderSize = 0;
            this.btnMentes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMentes.ForeColor = System.Drawing.Color.White;
            this.btnMentes.Location = new System.Drawing.Point(216, 340);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(110, 36);
            this.btnMentes.TabIndex = 11;
            this.btnMentes.Text = "Mentés";
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
            // 
            // DiakForm
            // 
            this.AcceptButton = this.btnMentes;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(424, 400);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.btnMentes);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblKod);
            this.Controls.Add(this.cmbOsztaly);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtOm);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNev);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DiakForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Új diák";
            this.Load += new System.EventHandler(this.DiakForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNev;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtOm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbOsztaly;
        private System.Windows.Forms.Label lblKod;
        private System.Windows.Forms.Label lblHiba;
        private System.Windows.Forms.Button btnMegse;
        private System.Windows.Forms.Button btnMentes;
    }
}