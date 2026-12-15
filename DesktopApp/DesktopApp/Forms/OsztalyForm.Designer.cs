namespace DesktopApp.Forms
{
    partial class OsztalyForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OsztalyForm));
            this.lblHiba = new System.Windows.Forms.Label();
            this.btnMentes = new DesktopApp.Vezerlok.KerekGomb();
            this.btnMegse = new DesktopApp.Vezerlok.KerekGomb();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNev = new DesktopApp.Vezerlok.KerekTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCim = new System.Windows.Forms.Label();
            this.cmbEvfolyam = new DesktopApp.Vezerlok.KerekComboBox();
            this.cmbOfo = new DesktopApp.Vezerlok.KerekComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbHelyettes = new DesktopApp.Vezerlok.KerekComboBox();
            this.SuspendLayout();
            // 
            // lblHiba
            // 
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 334);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(376, 36);
            this.lblHiba.TabIndex = 20;
            this.lblHiba.Visible = false;
            // 
            // btnMentes
            // 
            this.btnMentes.BorderRadius = 8;
            this.btnMentes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMentes.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMentes.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMentes.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMentes.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMentes.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnMentes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMentes.ForeColor = System.Drawing.Color.White;
            this.btnMentes.Location = new System.Drawing.Point(216, 376);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(110, 36);
            this.btnMentes.TabIndex = 22;
            this.btnMentes.Text = "Mentés";
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
            // 
            // btnMegse
            // 
            this.btnMegse.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMegse.BorderRadius = 8;
            this.btnMegse.BorderThickness = 1;
            this.btnMegse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMegse.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMegse.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMegse.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMegse.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMegse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMegse.FillColor = System.Drawing.Color.White;
            this.btnMegse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMegse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMegse.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMegse.Location = new System.Drawing.Point(98, 376);
            this.btnMegse.Margin = new System.Windows.Forms.Padding(0);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 21;
            this.btnMegse.Text = "Mégse";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label3.Location = new System.Drawing.Point(24, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 15);
            this.label3.TabIndex = 17;
            this.label3.Text = "Osztályfőnök";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label2.Location = new System.Drawing.Point(24, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 15);
            this.label2.TabIndex = 15;
            this.label2.Text = "Évfolyam";
            // 
            // txtNev
            // 
            this.txtNev.BorderRadius = 8;
            this.txtNev.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNev.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNev.DefaultText = "";
            this.txtNev.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNev.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNev.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNev.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNev.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNev.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNev.ForeColor = System.Drawing.Color.DimGray;
            this.txtNev.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNev.Location = new System.Drawing.Point(24, 90);
            this.txtNev.MaxLength = 20;
            this.txtNev.Name = "txtNev";
            this.txtNev.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtNev.PlaceholderText = "pl. 9.A, 11.BH vagy 1/9.E";
            this.txtNev.SelectedText = "";
            this.txtNev.Size = new System.Drawing.Size(376, 36);
            this.txtNev.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(24, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(28, 15);
            this.label1.TabIndex = 13;
            this.label1.Text = "Név";
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(97, 25);
            this.lblCim.TabIndex = 12;
            this.lblCim.Text = "Új osztály";
            // 
            // cmbEvfolyam
            // 
            this.cmbEvfolyam.BackColor = System.Drawing.Color.Transparent;
            this.cmbEvfolyam.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbEvfolyam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEvfolyam.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEvfolyam.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbEvfolyam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbEvfolyam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbEvfolyam.ItemHeight = 30;
            this.cmbEvfolyam.Items.AddRange(new object[] {
            "9",
            "10",
            "11",
            "12",
            "13"});
            this.cmbEvfolyam.Location = new System.Drawing.Point(24, 156);
            this.cmbEvfolyam.Name = "cmbEvfolyam";
            this.cmbEvfolyam.Size = new System.Drawing.Size(376, 36);
            this.cmbEvfolyam.TabIndex = 18;
            // 
            // cmbOfo
            // 
            this.cmbOfo.BackColor = System.Drawing.Color.Transparent;
            this.cmbOfo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbOfo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOfo.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbOfo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbOfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbOfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbOfo.ItemHeight = 30;
            this.cmbOfo.Location = new System.Drawing.Point(24, 222);
            this.cmbOfo.Name = "cmbOfo";
            this.cmbOfo.Size = new System.Drawing.Size(376, 36);
            this.cmbOfo.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label4.Location = new System.Drawing.Point(24, 268);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 15);
            this.label4.TabIndex = 24;
            this.label4.Text = "Helyettes";
            // 
            // cmbHelyettes
            // 
            this.cmbHelyettes.BackColor = System.Drawing.Color.Transparent;
            this.cmbHelyettes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbHelyettes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHelyettes.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbHelyettes.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbHelyettes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHelyettes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbHelyettes.ItemHeight = 30;
            this.cmbHelyettes.Location = new System.Drawing.Point(24, 288);
            this.cmbHelyettes.Name = "cmbHelyettes";
            this.cmbHelyettes.Size = new System.Drawing.Size(376, 36);
            this.cmbHelyettes.TabIndex = 25;
            // 
            // OsztalyForm
            // 
            this.AcceptButton = this.btnMentes;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(424, 436);
            this.Controls.Add(this.cmbHelyettes);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbOfo);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.btnMentes);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.cmbEvfolyam);
            this.Controls.Add(this.label3);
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
            this.Name = "OsztalyForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Új osztály";
            this.Load += new System.EventHandler(this.OsztalyForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHiba;
        private DesktopApp.Vezerlok.KerekGomb btnMentes;
        private DesktopApp.Vezerlok.KerekGomb btnMegse;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private DesktopApp.Vezerlok.KerekTextBox txtNev;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCim;
        private DesktopApp.Vezerlok.KerekComboBox cmbEvfolyam;
        private DesktopApp.Vezerlok.KerekComboBox cmbOfo;
        private System.Windows.Forms.Label label4;
        private DesktopApp.Vezerlok.KerekComboBox cmbHelyettes;
    }
}