namespace DesktopApp.Forms
{
    partial class UjJelszoForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UjJelszoForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.txtJelszo = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblMegjegyzes = new System.Windows.Forms.Label();
            this.btnMasolas = new Guna.UI2.WinForms.Guna2Button();
            this.btnKesz = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(179, 25);
            this.lblCim.TabIndex = 1;
            this.lblCim.Text = "Új ideiglenes jelszó";
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblInfo.Location = new System.Drawing.Point(24, 56);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(376, 40);
            this.lblInfo.TabIndex = 8;
            this.lblInfo.Text = "Add át a jelszót Kiss Annának. Első belépéskor meg kell változtatnia.";
            // 
            // txtJelszo
            // 
            this.txtJelszo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtJelszo.DefaultText = "kH7-pQ2-xR9";
            this.txtJelszo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtJelszo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtJelszo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtJelszo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtJelszo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtJelszo.Font = new System.Drawing.Font("Consolas", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtJelszo.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtJelszo.Location = new System.Drawing.Point(24, 92);
            this.txtJelszo.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.txtJelszo.Name = "txtJelszo";
            this.txtJelszo.PlaceholderText = "";
            this.txtJelszo.ReadOnly = true;
            this.txtJelszo.SelectedText = "";
            this.txtJelszo.Size = new System.Drawing.Size(376, 42);
            this.txtJelszo.TabIndex = 9;
            this.txtJelszo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblMegjegyzes
            // 
            this.lblMegjegyzes.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblMegjegyzes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMegjegyzes.Location = new System.Drawing.Point(24, 160);
            this.lblMegjegyzes.Name = "lblMegjegyzes";
            this.lblMegjegyzes.Size = new System.Drawing.Size(376, 20);
            this.lblMegjegyzes.TabIndex = 10;
            this.lblMegjegyzes.Text = "A jelszó csak most látható, később nem lehet újra megnézni.";
            // 
            // btnMasolas
            // 
            this.btnMasolas.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMasolas.BorderRadius = 8;
            this.btnMasolas.BorderThickness = 1;
            this.btnMasolas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMasolas.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMasolas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMasolas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMasolas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMasolas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMasolas.FillColor = System.Drawing.Color.White;
            this.btnMasolas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMasolas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMasolas.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMasolas.Location = new System.Drawing.Point(98, 200);
            this.btnMasolas.Margin = new System.Windows.Forms.Padding(0);
            this.btnMasolas.Name = "btnMasolas";
            this.btnMasolas.Size = new System.Drawing.Size(110, 36);
            this.btnMasolas.TabIndex = 13;
            this.btnMasolas.Text = "Másolás";
            this.btnMasolas.Click += new System.EventHandler(this.btnMasolas_Click);
            // 
            // btnKesz
            // 
            this.btnKesz.BorderRadius = 8;
            this.btnKesz.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKesz.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnKesz.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnKesz.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnKesz.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnKesz.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnKesz.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnKesz.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnKesz.ForeColor = System.Drawing.Color.White;
            this.btnKesz.Location = new System.Drawing.Point(216, 200);
            this.btnKesz.Name = "btnKesz";
            this.btnKesz.Size = new System.Drawing.Size(110, 36);
            this.btnKesz.TabIndex = 23;
            this.btnKesz.Text = "Kész";
            // 
            // UjJelszoForm
            // 
            this.AcceptButton = this.btnKesz;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnKesz;
            this.ClientSize = new System.Drawing.Size(424, 260);
            this.Controls.Add(this.btnKesz);
            this.Controls.Add(this.btnMasolas);
            this.Controls.Add(this.lblMegjegyzes);
            this.Controls.Add(this.txtJelszo);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblCim);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UjJelszoForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Új ideiglenes jelszó";
            this.Load += new System.EventHandler(this.UjJelszoForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblInfo;
        private Guna.UI2.WinForms.Guna2TextBox txtJelszo;
        private System.Windows.Forms.Label lblMegjegyzes;
        private Guna.UI2.WinForms.Guna2Button btnMasolas;
        private Guna.UI2.WinForms.Guna2Button btnKesz;
    }
}