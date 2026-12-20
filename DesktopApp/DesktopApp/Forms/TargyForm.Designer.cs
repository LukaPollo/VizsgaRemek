namespace DesktopApp.Forms
{
    partial class TargyForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TargyForm));
            this.lblCim = new System.Windows.Forms.Label();
            this.lblNevCimke = new System.Windows.Forms.Label();
            this.txtNev = new System.Windows.Forms.TextBox();
            this.lblKategoriaCimke = new System.Windows.Forms.Label();
            this.txtKategoria = new System.Windows.Forms.TextBox();
            this.lblAlaparCimke = new System.Windows.Forms.Label();
            this.txtAlapar = new System.Windows.Forms.TextBox();
            this.chkVisszaadando = new System.Windows.Forms.CheckBox();
            this.lblKaucioCimke = new System.Windows.Forms.Label();
            this.txtKaucio = new System.Windows.Forms.TextBox();
            this.lblValtozatokCimke = new System.Windows.Forms.Label();
            this.btnMeretsor = new System.Windows.Forms.Button();
            this.dgvValtozatok = new System.Windows.Forms.DataGridView();
            this.colVNev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVAr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnFel = new System.Windows.Forms.Button();
            this.btnLe = new System.Windows.Forms.Button();
            this.btnSorTorles = new System.Windows.Forms.Button();
            this.lblHiba = new System.Windows.Forms.Label();
            this.btnMegse = new System.Windows.Forms.Button();
            this.btnMentes = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvValtozatok)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCim
            // 
            this.lblCim.AutoSize = true;
            this.lblCim.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblCim.Location = new System.Drawing.Point(24, 20);
            this.lblCim.Name = "lblCim";
            this.lblCim.Size = new System.Drawing.Size(83, 25);
            this.lblCim.TabIndex = 0;
            this.lblCim.Text = "Új tárgy";
            // 
            // lblNevCimke
            // 
            this.lblNevCimke.AutoSize = true;
            this.lblNevCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNevCimke.Location = new System.Drawing.Point(24, 70);
            this.lblNevCimke.Name = "lblNevCimke";
            this.lblNevCimke.Size = new System.Drawing.Size(64, 15);
            this.lblNevCimke.TabIndex = 1;
            this.lblNevCimke.Text = "Tárgy neve";
            // 
            // txtNev
            // 
            this.txtNev.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNev.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNev.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtNev.Location = new System.Drawing.Point(24, 90);
            this.txtNev.MaxLength = 120;
            this.txtNev.Name = "txtNev";
            this.txtNev.Size = new System.Drawing.Size(412, 23);
            this.txtNev.TabIndex = 2;
            // 
            // lblKategoriaCimke
            // 
            this.lblKategoriaCimke.AutoSize = true;
            this.lblKategoriaCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblKategoriaCimke.Location = new System.Drawing.Point(24, 138);
            this.lblKategoriaCimke.Name = "lblKategoriaCimke";
            this.lblKategoriaCimke.Size = new System.Drawing.Size(139, 15);
            this.lblKategoriaCimke.TabIndex = 3;
            this.lblKategoriaCimke.Text = "Kategória (nem kötelező)";
            // 
            // txtKategoria
            // 
            this.txtKategoria.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKategoria.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKategoria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtKategoria.Location = new System.Drawing.Point(24, 158);
            this.txtKategoria.MaxLength = 60;
            this.txtKategoria.Name = "txtKategoria";
            this.txtKategoria.Size = new System.Drawing.Size(200, 23);
            this.txtKategoria.TabIndex = 4;
            // 
            // lblAlaparCimke
            // 
            this.lblAlaparCimke.AutoSize = true;
            this.lblAlaparCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAlaparCimke.Location = new System.Drawing.Point(236, 138);
            this.lblAlaparCimke.Name = "lblAlaparCimke";
            this.lblAlaparCimke.Size = new System.Drawing.Size(62, 15);
            this.lblAlaparCimke.TabIndex = 5;
            this.lblAlaparCimke.Text = "Alapár (Ft)";
            // 
            // txtAlapar
            // 
            this.txtAlapar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAlapar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAlapar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtAlapar.Location = new System.Drawing.Point(236, 158);
            this.txtAlapar.MaxLength = 7;
            this.txtAlapar.Name = "txtAlapar";
            this.txtAlapar.Size = new System.Drawing.Size(200, 23);
            this.txtAlapar.TabIndex = 6;
            this.txtAlapar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Szamjegy_KeyPress);
            // 
            // chkVisszaadando
            // 
            this.chkVisszaadando.AutoSize = true;
            this.chkVisszaadando.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.chkVisszaadando.Location = new System.Drawing.Point(24, 208);
            this.chkVisszaadando.Name = "chkVisszaadando";
            this.chkVisszaadando.Size = new System.Drawing.Size(279, 19);
            this.chkVisszaadando.TabIndex = 7;
            this.chkVisszaadando.Text = "Vissza kell adni (kauciós tárgy, pl. szekrénykulcs)";
            this.chkVisszaadando.UseVisualStyleBackColor = true;
            this.chkVisszaadando.CheckedChanged += new System.EventHandler(this.chkVisszaadando_CheckedChanged);
            // 
            // lblKaucioCimke
            // 
            this.lblKaucioCimke.AutoSize = true;
            this.lblKaucioCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblKaucioCimke.Location = new System.Drawing.Point(24, 236);
            this.lblKaucioCimke.Name = "lblKaucioCimke";
            this.lblKaucioCimke.Size = new System.Drawing.Size(64, 15);
            this.lblKaucioCimke.TabIndex = 8;
            this.lblKaucioCimke.Text = "Kaució (Ft)";
            // 
            // txtKaucio
            // 
            this.txtKaucio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKaucio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKaucio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.txtKaucio.Location = new System.Drawing.Point(24, 256);
            this.txtKaucio.MaxLength = 7;
            this.txtKaucio.Name = "txtKaucio";
            this.txtKaucio.Size = new System.Drawing.Size(200, 23);
            this.txtKaucio.TabIndex = 9;
            this.txtKaucio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Szamjegy_KeyPress);
            // 
            // lblValtozatokCimke
            // 
            this.lblValtozatokCimke.AutoSize = true;
            this.lblValtozatokCimke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblValtozatokCimke.Location = new System.Drawing.Point(24, 306);
            this.lblValtozatokCimke.Name = "lblValtozatokCimke";
            this.lblValtozatokCimke.Size = new System.Drawing.Size(263, 15);
            this.lblValtozatokCimke.TabIndex = 10;
            this.lblValtozatokCimke.Text = "Változatok (pl. méretek). Ha nincs, hagyd üresen.";
            // 
            // btnMeretsor
            // 
            this.btnMeretsor.BackColor = System.Drawing.Color.White;
            this.btnMeretsor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMeretsor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnMeretsor.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnMeretsor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMeretsor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMeretsor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMeretsor.Location = new System.Drawing.Point(316, 300);
            this.btnMeretsor.Name = "btnMeretsor";
            this.btnMeretsor.Size = new System.Drawing.Size(120, 28);
            this.btnMeretsor.TabIndex = 11;
            this.btnMeretsor.Text = "XXS–6XL méretsor";
            this.btnMeretsor.UseVisualStyleBackColor = false;
            this.btnMeretsor.Click += new System.EventHandler(this.btnMeretsor_Click);
            // 
            // dgvValtozatok
            // 
            this.dgvValtozatok.AllowUserToDeleteRows = false;
            this.dgvValtozatok.AllowUserToResizeRows = false;
            this.dgvValtozatok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvValtozatok.BackgroundColor = System.Drawing.Color.White;
            this.dgvValtozatok.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvValtozatok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvValtozatok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvValtozatok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvValtozatok.ColumnHeadersHeight = 34;
            this.dgvValtozatok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvValtozatok.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVNev,
            this.colVAr});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvValtozatok.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvValtozatok.EnableHeadersVisualStyles = false;
            this.dgvValtozatok.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvValtozatok.Location = new System.Drawing.Point(24, 336);
            this.dgvValtozatok.MultiSelect = false;
            this.dgvValtozatok.Name = "dgvValtozatok";
            this.dgvValtozatok.RowHeadersVisible = false;
            this.dgvValtozatok.RowTemplate.Height = 30;
            this.dgvValtozatok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvValtozatok.Size = new System.Drawing.Size(412, 170);
            this.dgvValtozatok.TabIndex = 19;
            // 
            // colVNev
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colVNev.DefaultCellStyle = dataGridViewCellStyle2;
            this.colVNev.FillWeight = 60F;
            this.colVNev.HeaderText = "Név";
            this.colVNev.Name = "colVNev";
            this.colVNev.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colVAr
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colVAr.DefaultCellStyle = dataGridViewCellStyle3;
            this.colVAr.FillWeight = 40F;
            this.colVAr.HeaderText = "Árkülönbözet (Ft)";
            this.colVAr.Name = "colVAr";
            this.colVAr.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnFel
            // 
            this.btnFel.BackColor = System.Drawing.Color.White;
            this.btnFel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnFel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnFel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnFel.Location = new System.Drawing.Point(24, 514);
            this.btnFel.Name = "btnFel";
            this.btnFel.Size = new System.Drawing.Size(36, 28);
            this.btnFel.TabIndex = 13;
            this.btnFel.Text = "▲";
            this.btnFel.UseVisualStyleBackColor = false;
            this.btnFel.Click += new System.EventHandler(this.btnFel_Click);
            // 
            // btnLe
            // 
            this.btnLe.BackColor = System.Drawing.Color.White;
            this.btnLe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnLe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnLe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnLe.Location = new System.Drawing.Point(66, 514);
            this.btnLe.Name = "btnLe";
            this.btnLe.Size = new System.Drawing.Size(36, 28);
            this.btnLe.TabIndex = 14;
            this.btnLe.Text = "▼";
            this.btnLe.UseVisualStyleBackColor = false;
            this.btnLe.Click += new System.EventHandler(this.btnLe_Click);
            // 
            // btnSorTorles
            // 
            this.btnSorTorles.BackColor = System.Drawing.Color.White;
            this.btnSorTorles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSorTorles.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(221)))), ((int)(((byte)(229)))));
            this.btnSorTorles.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(244)))), ((int)(((byte)(246)))));
            this.btnSorTorles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSorTorles.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSorTorles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnSorTorles.Location = new System.Drawing.Point(108, 514);
            this.btnSorTorles.Name = "btnSorTorles";
            this.btnSorTorles.Size = new System.Drawing.Size(120, 28);
            this.btnSorTorles.TabIndex = 15;
            this.btnSorTorles.Text = "Sor törlése";
            this.btnSorTorles.UseVisualStyleBackColor = false;
            this.btnSorTorles.Click += new System.EventHandler(this.btnSorTorles_Click);
            // 
            // lblHiba
            // 
            this.lblHiba.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblHiba.Location = new System.Drawing.Point(24, 550);
            this.lblHiba.Name = "lblHiba";
            this.lblHiba.Size = new System.Drawing.Size(412, 36);
            this.lblHiba.TabIndex = 16;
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
            this.btnMegse.Location = new System.Drawing.Point(208, 592);
            this.btnMegse.Name = "btnMegse";
            this.btnMegse.Size = new System.Drawing.Size(110, 36);
            this.btnMegse.TabIndex = 17;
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
            this.btnMentes.Location = new System.Drawing.Point(326, 592);
            this.btnMentes.Name = "btnMentes";
            this.btnMentes.Size = new System.Drawing.Size(110, 36);
            this.btnMentes.TabIndex = 18;
            this.btnMentes.Text = "Mentés";
            this.btnMentes.UseVisualStyleBackColor = false;
            this.btnMentes.Click += new System.EventHandler(this.btnMentes_Click);
            // 
            // TargyForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnMegse;
            this.ClientSize = new System.Drawing.Size(460, 648);
            this.Controls.Add(this.btnMentes);
            this.Controls.Add(this.btnMegse);
            this.Controls.Add(this.lblHiba);
            this.Controls.Add(this.btnSorTorles);
            this.Controls.Add(this.btnLe);
            this.Controls.Add(this.btnFel);
            this.Controls.Add(this.dgvValtozatok);
            this.Controls.Add(this.btnMeretsor);
            this.Controls.Add(this.lblValtozatokCimke);
            this.Controls.Add(this.txtKaucio);
            this.Controls.Add(this.lblKaucioCimke);
            this.Controls.Add(this.chkVisszaadando);
            this.Controls.Add(this.txtAlapar);
            this.Controls.Add(this.lblAlaparCimke);
            this.Controls.Add(this.txtKategoria);
            this.Controls.Add(this.lblKategoriaCimke);
            this.Controls.Add(this.txtNev);
            this.Controls.Add(this.lblNevCimke);
            this.Controls.Add(this.lblCim);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TargyForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tárgy";
            this.Load += new System.EventHandler(this.TargyForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvValtozatok)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCim;
        private System.Windows.Forms.Label lblNevCimke;
        private System.Windows.Forms.TextBox txtNev;
        private System.Windows.Forms.Label lblKategoriaCimke;
        private System.Windows.Forms.TextBox txtKategoria;
        private System.Windows.Forms.Label lblAlaparCimke;
        private System.Windows.Forms.TextBox txtAlapar;
        private System.Windows.Forms.CheckBox chkVisszaadando;
        private System.Windows.Forms.Label lblKaucioCimke;
        private System.Windows.Forms.TextBox txtKaucio;
        private System.Windows.Forms.Label lblValtozatokCimke;
        private System.Windows.Forms.Button btnMeretsor;
        private System.Windows.Forms.DataGridView dgvValtozatok;
        private System.Windows.Forms.Button btnFel;
        private System.Windows.Forms.Button btnLe;
        private System.Windows.Forms.Button btnSorTorles;
        private System.Windows.Forms.Label lblHiba;
        private System.Windows.Forms.Button btnMegse;
        private System.Windows.Forms.Button btnMentes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVNev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVAr;
    }
}
