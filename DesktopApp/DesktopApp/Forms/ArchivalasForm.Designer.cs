namespace DesktopApp.Forms
{
    partial class ArchivalasForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArchivalasForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblDiak = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.rbVegzett = new DesktopApp.Vezerlok.KerekRadioButton();
            this.rbElment = new DesktopApp.Vezerlok.KerekRadioButton();
            this.lblFigyelmeztetes = new System.Windows.Forms.Label();
            this.lblFiokInfo = new System.Windows.Forms.Label();
            this.btnArchivalas = new DesktopApp.Vezerlok.KerekGomb();
            this.btnMegse = new DesktopApp.Vezerlok.KerekGomb();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(153, 25);
            this.lblCim.TabIndex = 1;
            this.lblCim.Text = "Diák archiválása";
            // 
            // lblDiak
            // 
            this.lblDiak.AutoSize = true;
            this.lblDiak.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDiak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblDiak.Location = new System.Drawing.Point(24, 56);
            this.lblDiak.Name = "lblDiak";
            this.lblDiak.Size = new System.Drawing.Size(93, 17);
            this.lblDiak.TabIndex = 2;
            this.lblDiak.Text = "Kiss Anna · 9.A";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.label1.Location = new System.Drawing.Point(24, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Archiválás oka";
            // 
            // rbVegzett
            // 
            this.rbVegzett.AutoSize = true;
            this.rbVegzett.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.rbVegzett.CheckedState.BorderThickness = 0;
            this.rbVegzett.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rbVegzett.CheckedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.rbVegzett.CheckedState.InnerOffset = -4;
            this.rbVegzett.Location = new System.Drawing.Point(24, 114);
            this.rbVegzett.Name = "rbVegzett";
            this.rbVegzett.Size = new System.Drawing.Size(63, 19);
            this.rbVegzett.TabIndex = 4;
            this.rbVegzett.Text = "Végzett";
            this.rbVegzett.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rbVegzett.UncheckedState.BorderThickness = 2;
            this.rbVegzett.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rbVegzett.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // rbElment
            // 
            this.rbElment.AutoSize = true;
            this.rbElment.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.rbElment.CheckedState.BorderThickness = 0;
            this.rbElment.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.rbElment.CheckedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.rbElment.CheckedState.InnerOffset = -4;
            this.rbElment.Location = new System.Drawing.Point(24, 140);
            this.rbElment.Name = "rbElment";
            this.rbElment.Size = new System.Drawing.Size(242, 19);
            this.rbElment.TabIndex = 5;
            this.rbElment.Text = "Év közben elment (átiratkozott, kimaradt)";
            this.rbElment.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.rbElment.UncheckedState.BorderThickness = 2;
            this.rbElment.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.rbElment.UncheckedState.InnerColor = System.Drawing.Color.Transparent;
            // 
            // lblFigyelmeztetes
            // 
            this.lblFigyelmeztetes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.lblFigyelmeztetes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblFigyelmeztetes.Location = new System.Drawing.Point(24, 176);
            this.lblFigyelmeztetes.Name = "lblFigyelmeztetes";
            this.lblFigyelmeztetes.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblFigyelmeztetes.Size = new System.Drawing.Size(376, 40);
            this.lblFigyelmeztetes.TabIndex = 6;
            this.lblFigyelmeztetes.Text = "Figyelem: a diáknak 7 000 Ft hátraléka van.";
            this.lblFigyelmeztetes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFigyelmeztetes.Visible = false;
            // 
            // lblFiokInfo
            // 
            this.lblFiokInfo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblFiokInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFiokInfo.Location = new System.Drawing.Point(24, 228);
            this.lblFiokInfo.Name = "lblFiokInfo";
            this.lblFiokInfo.Size = new System.Drawing.Size(376, 20);
            this.lblFiokInfo.TabIndex = 7;
            this.lblFiokInfo.Text = "A diák app fiókja is le lesz tiltva.";
            this.lblFiokInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnArchivalas
            // 
            this.btnArchivalas.BorderRadius = 8;
            this.btnArchivalas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnArchivalas.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnArchivalas.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnArchivalas.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnArchivalas.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnArchivalas.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnArchivalas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnArchivalas.ForeColor = System.Drawing.Color.White;
            this.btnArchivalas.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnArchivalas.Location = new System.Drawing.Point(215, 289);
            this.btnArchivalas.Name = "btnArchivalas";
            this.btnArchivalas.Size = new System.Drawing.Size(110, 36);
            this.btnArchivalas.TabIndex = 13;
            this.btnArchivalas.Text = "Archiválás";
            this.btnArchivalas.Click += new System.EventHandler(this.btnArchivalas_Click);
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
            this.btnMegse.Location = new System.Drawing.Point(97, 289);
            this.btnMegse.Margin = new System.Windows.Forms.Padding(0);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 12;
            this.btnMegse.Text = "Mégse";
            // 
            // ArchivalasForm
            // 
            this.AcceptButton = this.btnArchivalas;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(423, 374);
            this.Controls.Add(this.btnArchivalas);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblFiokInfo);
            this.Controls.Add(this.lblFigyelmeztetes);
            this.Controls.Add(this.rbElment);
            this.Controls.Add(this.rbVegzett);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblDiak);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ArchivalasForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Diák archiválása";
            this.Load += new System.EventHandler(this.ArchivalasForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblDiak;
        private System.Windows.Forms.Label label1;
        private DesktopApp.Vezerlok.KerekRadioButton rbVegzett;
        private DesktopApp.Vezerlok.KerekRadioButton rbElment;
        private System.Windows.Forms.Label lblFigyelmeztetes;
        private System.Windows.Forms.Label lblFiokInfo;
        private DesktopApp.Vezerlok.KerekGomb btnArchivalas;
        private DesktopApp.Vezerlok.KerekGomb btnMegse;
    }
}