namespace DesktopApp.Forms
{
    partial class PenztarPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCim = new System.Windows.Forms.Label();
            this.flpJobbFelso = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNapiZaras = new Guna.UI2.WinForms.Guna2Button();
            this.btnNapiForgalom = new Guna.UI2.WinForms.Guna2Button();
            this.tlpFo = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBefizetes = new Guna.UI2.WinForms.Guna2Panel();
            this.tlpBal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTetelek = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlDiak = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDiakInfo = new System.Windows.Forms.Label();
            this.lblDiakNev = new System.Windows.Forms.Label();
            this.btnDiakMonogram = new Guna.UI2.WinForms.Guna2CircleButton();
            this.btnQr = new Guna.UI2.WinForms.Guna2Button();
            this.txtDiakKereses = new Guna.UI2.WinForms.Guna2TextBox();
            this.lstTalalatok = new System.Windows.Forms.ListBox();
            this.flpJobbFelso.SuspendLayout();
            this.tlpFo.SuspendLayout();
            this.tlpBal.SuspendLayout();
            this.pnlDiak.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.Location = new System.Drawing.Point(20, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(86, 30);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Pénztár";
            // 
            // flpJobbFelso
            // 
            this.flpJobbFelso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpJobbFelso.AutoSize = true;
            this.flpJobbFelso.Controls.Add(this.btnNapiZaras);
            this.flpJobbFelso.Controls.Add(this.btnNapiForgalom);
            this.flpJobbFelso.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpJobbFelso.Location = new System.Drawing.Point(1120, 20);
            this.flpJobbFelso.Name = "flpJobbFelso";
            this.flpJobbFelso.Size = new System.Drawing.Size(276, 34);
            this.flpJobbFelso.TabIndex = 1;
            // 
            // btnNapiZaras
            // 
            this.btnNapiZaras.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnNapiZaras.BorderRadius = 8;
            this.btnNapiZaras.BorderThickness = 1;
            this.btnNapiZaras.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNapiZaras.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNapiZaras.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNapiZaras.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNapiZaras.FillColor = System.Drawing.Color.White;
            this.btnNapiZaras.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNapiZaras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnNapiZaras.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnNapiZaras.Location = new System.Drawing.Point(142, 0);
            this.btnNapiZaras.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btnNapiZaras.Name = "btnNapiZaras";
            this.btnNapiZaras.Size = new System.Drawing.Size(130, 34);
            this.btnNapiZaras.TabIndex = 0;
            this.btnNapiZaras.Text = "Napi zárás";
            // 
            // btnNapiForgalom
            // 
            this.btnNapiForgalom.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnNapiForgalom.BorderRadius = 8;
            this.btnNapiForgalom.BorderThickness = 1;
            this.btnNapiForgalom.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNapiForgalom.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNapiForgalom.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNapiForgalom.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNapiForgalom.FillColor = System.Drawing.Color.White;
            this.btnNapiForgalom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNapiForgalom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnNapiForgalom.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnNapiForgalom.Location = new System.Drawing.Point(4, 0);
            this.btnNapiForgalom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.btnNapiForgalom.Name = "btnNapiForgalom";
            this.btnNapiForgalom.Size = new System.Drawing.Size(130, 34);
            this.btnNapiForgalom.TabIndex = 1;
            this.btnNapiForgalom.Text = "Napi forgalom";
            // 
            // tlpFo
            // 
            this.tlpFo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpFo.ColumnCount = 2;
            this.tlpFo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpFo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpFo.Controls.Add(this.pnlBefizetes, 1, 0);
            this.tlpFo.Controls.Add(this.tlpBal, 0, 0);
            this.tlpFo.Location = new System.Drawing.Point(20, 70);
            this.tlpFo.Name = "tlpFo";
            this.tlpFo.RowCount = 1;
            this.tlpFo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 680F));
            this.tlpFo.Size = new System.Drawing.Size(1376, 680);
            this.tlpFo.TabIndex = 2;
            // 
            // pnlBefizetes
            // 
            this.pnlBefizetes.BackColor = System.Drawing.Color.Transparent;
            this.pnlBefizetes.BorderRadius = 10;
            this.pnlBefizetes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBefizetes.FillColor = System.Drawing.Color.White;
            this.pnlBefizetes.Location = new System.Drawing.Point(806, 0);
            this.pnlBefizetes.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlBefizetes.Name = "pnlBefizetes";
            this.pnlBefizetes.Size = new System.Drawing.Size(570, 680);
            this.pnlBefizetes.TabIndex = 1;
            // 
            // tlpBal
            // 
            this.tlpBal.ColumnCount = 1;
            this.tlpBal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBal.Controls.Add(this.pnlTetelek, 0, 1);
            this.tlpBal.Controls.Add(this.pnlDiak, 0, 0);
            this.tlpBal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBal.Location = new System.Drawing.Point(0, 0);
            this.tlpBal.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.tlpBal.Name = "tlpBal";
            this.tlpBal.RowCount = 2;
            this.tlpBal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpBal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBal.Size = new System.Drawing.Size(790, 680);
            this.tlpBal.TabIndex = 0;
            // 
            // pnlTetelek
            // 
            this.pnlTetelek.BackColor = System.Drawing.Color.Transparent;
            this.pnlTetelek.BorderRadius = 10;
            this.pnlTetelek.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTetelek.FillColor = System.Drawing.Color.White;
            this.pnlTetelek.Location = new System.Drawing.Point(0, 158);
            this.pnlTetelek.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlTetelek.Name = "pnlTetelek";
            this.pnlTetelek.Size = new System.Drawing.Size(790, 522);
            this.pnlTetelek.TabIndex = 1;
            // 
            // pnlDiak
            // 
            this.pnlDiak.BackColor = System.Drawing.Color.Transparent;
            this.pnlDiak.BorderRadius = 10;
            this.pnlDiak.Controls.Add(this.lblDiakInfo);
            this.pnlDiak.Controls.Add(this.lblDiakNev);
            this.pnlDiak.Controls.Add(this.btnDiakMonogram);
            this.pnlDiak.Controls.Add(this.btnQr);
            this.pnlDiak.Controls.Add(this.txtDiakKereses);
            this.pnlDiak.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDiak.FillColor = System.Drawing.Color.White;
            this.pnlDiak.Location = new System.Drawing.Point(0, 0);
            this.pnlDiak.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlDiak.Name = "pnlDiak";
            this.pnlDiak.Size = new System.Drawing.Size(790, 142);
            this.pnlDiak.TabIndex = 0;
            // 
            // lblDiakInfo
            // 
            this.lblDiakInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiakInfo.AutoEllipsis = true;
            this.lblDiakInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDiakInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDiakInfo.Location = new System.Drawing.Point(76, 102);
            this.lblDiakInfo.Name = "lblDiakInfo";
            this.lblDiakInfo.Size = new System.Drawing.Size(700, 20);
            this.lblDiakInfo.TabIndex = 4;
            this.lblDiakInfo.Text = "9.A · belső kód: K7Q2M9XA · ofő: Fekete Gábor";
            // 
            // lblDiakNev
            // 
            this.lblDiakNev.AutoSize = true;
            this.lblDiakNev.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblDiakNev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblDiakNev.Location = new System.Drawing.Point(76, 80);
            this.lblDiakNev.Name = "lblDiakNev";
            this.lblDiakNev.Size = new System.Drawing.Size(90, 20);
            this.lblDiakNev.TabIndex = 3;
            this.lblDiakNev.Text = "Szabó Márk";
            // 
            // btnDiakMonogram
            // 
            this.btnDiakMonogram.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDiakMonogram.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDiakMonogram.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(149)))), ((int)(((byte)(245)))));
            this.btnDiakMonogram.DisabledState.ForeColor = System.Drawing.Color.White;
            this.btnDiakMonogram.Enabled = false;
            this.btnDiakMonogram.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(149)))), ((int)(((byte)(245)))));
            this.btnDiakMonogram.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnDiakMonogram.ForeColor = System.Drawing.Color.White;
            this.btnDiakMonogram.Location = new System.Drawing.Point(15, 67);
            this.btnDiakMonogram.Name = "btnDiakMonogram";
            this.btnDiakMonogram.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnDiakMonogram.Size = new System.Drawing.Size(56, 56);
            this.btnDiakMonogram.TabIndex = 2;
            this.btnDiakMonogram.Text = "SMM";
            // 
            // btnQr
            // 
            this.btnQr.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQr.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnQr.BorderRadius = 8;
            this.btnQr.BorderThickness = 1;
            this.btnQr.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQr.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQr.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQr.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQr.FillColor = System.Drawing.Color.White;
            this.btnQr.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnQr.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.btnQr.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnQr.Location = new System.Drawing.Point(666, 16);
            this.btnQr.Name = "btnQr";
            this.btnQr.Size = new System.Drawing.Size(110, 41);
            this.btnQr.TabIndex = 1;
            this.btnQr.Text = "QR beolvasás";
            // 
            // txtDiakKereses
            // 
            this.txtDiakKereses.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDiakKereses.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.txtDiakKereses.BorderRadius = 8;
            this.txtDiakKereses.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDiakKereses.DefaultText = "";
            this.txtDiakKereses.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDiakKereses.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDiakKereses.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDiakKereses.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDiakKereses.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(111)))), ((int)(((byte)(224)))));
            this.txtDiakKereses.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txtDiakKereses.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDiakKereses.Location = new System.Drawing.Point(16, 16);
            this.txtDiakKereses.Name = "txtDiakKereses";
            this.txtDiakKereses.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtDiakKereses.PlaceholderText = "Keresés: diák neve vagy kódja…";
            this.txtDiakKereses.SelectedText = "";
            this.txtDiakKereses.Size = new System.Drawing.Size(640, 41);
            this.txtDiakKereses.TabIndex = 0;
            this.txtDiakKereses.TextChanged += new System.EventHandler(this.txtDiakKereses_TextChanged);
            this.txtDiakKereses.Enter += new System.EventHandler(this.txtDiakKereses_Enter);
            this.txtDiakKereses.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDiakKereses_KeyDown);
            this.txtDiakKereses.Leave += new System.EventHandler(this.txtDiakKereses_Leave);
            // 
            // lstTalalatok
            // 
            this.lstTalalatok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstTalalatok.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lstTalalatok.FormattingEnabled = true;
            this.lstTalalatok.HorizontalScrollbar = true;
            this.lstTalalatok.IntegralHeight = false;
            this.lstTalalatok.ItemHeight = 17;
            this.lstTalalatok.Location = new System.Drawing.Point(231, 3);
            this.lstTalalatok.Name = "lstTalalatok";
            this.lstTalalatok.Size = new System.Drawing.Size(120, 96);
            this.lstTalalatok.TabIndex = 5;
            this.lstTalalatok.Visible = false;
            this.lstTalalatok.Click += new System.EventHandler(this.lstTalalatok_Click);
            // 
            // PenztarPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lstTalalatok);
            this.Controls.Add(this.tlpFo);
            this.Controls.Add(this.flpJobbFelso);
            this.Controls.Add(this.lblCim);
            this.Name = "PenztarPage";
            this.Size = new System.Drawing.Size(1416, 772);
            this.Load += new System.EventHandler(this.PenztarPage_Load);
            this.flpJobbFelso.ResumeLayout(false);
            this.tlpFo.ResumeLayout(false);
            this.tlpBal.ResumeLayout(false);
            this.pnlDiak.ResumeLayout(false);
            this.pnlDiak.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.FlowLayoutPanel flpJobbFelso;
        private Guna.UI2.WinForms.Guna2Button btnNapiZaras;
        private Guna.UI2.WinForms.Guna2Button btnNapiForgalom;
        private System.Windows.Forms.TableLayoutPanel tlpFo;
        private System.Windows.Forms.TableLayoutPanel tlpBal;
        private Guna.UI2.WinForms.Guna2Panel pnlDiak;
        private Guna.UI2.WinForms.Guna2Panel pnlBefizetes;
        private Guna.UI2.WinForms.Guna2Panel pnlTetelek;
        private Guna.UI2.WinForms.Guna2TextBox txtDiakKereses;
        private Guna.UI2.WinForms.Guna2Button btnQr;
        private Guna.UI2.WinForms.Guna2CircleButton btnDiakMonogram;
        private System.Windows.Forms.Label lblDiakInfo;
        private System.Windows.Forms.Label lblDiakNev;
        private System.Windows.Forms.ListBox lstTalalatok;
    }
}
