namespace DesktopApp.Forms
{
    partial class SztornoForm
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
            this.lblCim = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.lblFigyelmeztetes = new System.Windows.Forms.Label();
            this.lblIndoklasCim = new System.Windows.Forms.Label();
            this.txtIndoklas = new System.Windows.Forms.TextBox();
            this.btnMegse = new System.Windows.Forms.Button();
            this.btnSztorno = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(22, 20);
            this.lblCim.Size = new System.Drawing.Size(180, 21);
            this.lblCim.Text = "Bizonylat sztornózása";
            this.lblCim.Name = "lblCim";
            this.lblCim.TabIndex = 0;
            // 
            // lblInfo
            // 
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this.lblInfo.Location = new System.Drawing.Point(24, 52);
            this.lblInfo.Size = new System.Drawing.Size(432, 40);
            this.lblInfo.Text = "2026/000042 · Szabó Márk (9.A) · 9 000 Ft";
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.TabIndex = 1;
            // 
            // lblFigyelmeztetes
            // 
            this.lblFigyelmeztetes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFigyelmeztetes.Location = new System.Drawing.Point(24, 96);
            this.lblFigyelmeztetes.Size = new System.Drawing.Size(432, 48);
            this.lblFigyelmeztetes.Text = "A bizonylat nem törlődik, csak sztornózott lesz, és az összege visszakerül a diák hátralékába. Ezt nem lehet visszavonni.";
            this.lblFigyelmeztetes.Name = "lblFigyelmeztetes";
            this.lblFigyelmeztetes.TabIndex = 2;
            // 
            // lblIndoklasCim
            // 
            this.lblIndoklasCim.AutoSize = true;
            this.lblIndoklasCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblIndoklasCim.Location = new System.Drawing.Point(22, 156);
            this.lblIndoklasCim.Size = new System.Drawing.Size(140, 15);
            this.lblIndoklasCim.Text = "A sztornó oka (kötelező)";
            this.lblIndoklasCim.Name = "lblIndoklasCim";
            this.lblIndoklasCim.TabIndex = 3;
            // 
            // txtIndoklas
            // 
            this.txtIndoklas.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtIndoklas.Location = new System.Drawing.Point(24, 176);
            this.txtIndoklas.MaxLength = 255;
            this.txtIndoklas.Size = new System.Drawing.Size(432, 25);
            this.txtIndoklas.Name = "txtIndoklas";
            this.txtIndoklas.TabIndex = 4;
            // 
            // btnMegse
            // 
            this.btnMegse.BackColor = System.Drawing.Color.White;
            this.btnMegse.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMegse.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnMegse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnMegse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMegse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMegse.Location = new System.Drawing.Point(196, 236);
            this.btnMegse.Size = new System.Drawing.Size(120, 36);
            this.btnMegse.Text = "Mégse";
            this.btnMegse.UseVisualStyleBackColor = false;
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.TabIndex = 5;
            // 
            // btnSztorno
            // 
            this.btnSztorno.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnSztorno.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSztorno.FlatAppearance.BorderSize = 0;
            this.btnSztorno.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnSztorno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSztorno.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnSztorno.ForeColor = System.Drawing.Color.White;
            this.btnSztorno.Location = new System.Drawing.Point(326, 236);
            this.btnSztorno.Size = new System.Drawing.Size(130, 36);
            this.btnSztorno.Text = "Sztornózás";
            this.btnSztorno.UseVisualStyleBackColor = false;
            this.btnSztorno.Click += new System.EventHandler(this.btnSztorno_Click);
            this.btnSztorno.Name = "btnSztorno";
            this.btnSztorno.TabIndex = 6;
            // 
            // SztornoForm
            // 
            this.AcceptButton = this.btnSztorno;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(480, 292);
            this.Controls.Add(this.btnSztorno);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.txtIndoklas);
            this.Controls.Add(this.lblIndoklasCim);
            this.Controls.Add(this.lblFigyelmeztetes);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SztornoForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sztornó";
            this.Load += new System.EventHandler(this.SztornoForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblFigyelmeztetes;
        private System.Windows.Forms.Label lblIndoklasCim;
        private System.Windows.Forms.TextBox txtIndoklas;
        private System.Windows.Forms.Button btnMegse;
        private System.Windows.Forms.Button btnSztorno;
    }
}
