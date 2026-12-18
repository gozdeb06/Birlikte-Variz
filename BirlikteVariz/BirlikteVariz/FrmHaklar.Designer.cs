namespace BirlikteVariz
{
    partial class FrmHaklar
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlBaslik = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblHakBasligi = new System.Windows.Forms.Label();
            this.lblKategori = new System.Windows.Forms.Label();
            this.lblYasalDayanak = new System.Windows.Forms.Label();
            this.lblKaynakLinki = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtHakBasligi = new System.Windows.Forms.TextBox();
            this.txtYasalDayanak = new System.Windows.Forms.TextBox();
            this.txtKaynakLinki = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.btnHakEkle = new System.Windows.Forms.Button();
            this.btnHakGuncelle = new System.Windows.Forms.Button();
            this.btnHakSil = new System.Windows.Forms.Button();
            this.dgvHaklar = new System.Windows.Forms.DataGridView();
            this.lblKayitliHaklar = new System.Windows.Forms.Label();
            this.pnlBaslik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHaklar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            this.pnlBaslik.Controls.Add(this.lblAltBaslik);
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new System.Drawing.Size(968, 85);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.White;
            this.lblAltBaslik.Location = new System.Drawing.Point(35, 52);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(296, 25);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Haklarını bil, gücünün farkında ol.";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(28, 8);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(420, 54);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Kadın Hakları Yönetimi";
            // 
            // lblHakBasligi
            // 
            this.lblHakBasligi.AutoSize = true;
            this.lblHakBasligi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHakBasligi.Location = new System.Drawing.Point(34, 113);
            this.lblHakBasligi.Name = "lblHakBasligi";
            this.lblHakBasligi.Size = new System.Drawing.Size(100, 23);
            this.lblHakBasligi.TabIndex = 1;
            this.lblHakBasligi.Text = "Hak Başlığı";
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKategori.Location = new System.Drawing.Point(467, 113);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(79, 23);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori";
            // 
            // lblYasalDayanak
            // 
            this.lblYasalDayanak.AutoSize = true;
            this.lblYasalDayanak.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYasalDayanak.Location = new System.Drawing.Point(34, 190);
            this.lblYasalDayanak.Name = "lblYasalDayanak";
            this.lblYasalDayanak.Size = new System.Drawing.Size(122, 23);
            this.lblYasalDayanak.TabIndex = 3;
            this.lblYasalDayanak.Text = "Yasal Dayanak";
            // 
            // lblKaynakLinki
            // 
            this.lblKaynakLinki.AutoSize = true;
            this.lblKaynakLinki.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKaynakLinki.Location = new System.Drawing.Point(466, 190);
            this.lblKaynakLinki.Name = "lblKaynakLinki";
            this.lblKaynakLinki.Size = new System.Drawing.Size(112, 23);
            this.lblKaynakLinki.TabIndex = 4;
            this.lblKaynakLinki.Text = "Kaynak Linki";
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAciklama.Location = new System.Drawing.Point(34, 259);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(84, 23);
            this.lblAciklama.TabIndex = 5;
            this.lblAciklama.Text = "Açıklama";
            // 
            // txtHakBasligi
            // 
            this.txtHakBasligi.Location = new System.Drawing.Point(37, 139);
            this.txtHakBasligi.Name = "txtHakBasligi";
            this.txtHakBasligi.Size = new System.Drawing.Size(390, 30);
            this.txtHakBasligi.TabIndex = 6;
            // 
            // txtYasalDayanak
            // 
            this.txtYasalDayanak.Location = new System.Drawing.Point(37, 216);
            this.txtYasalDayanak.Name = "txtYasalDayanak";
            this.txtYasalDayanak.Size = new System.Drawing.Size(390, 30);
            this.txtYasalDayanak.TabIndex = 8;
            // 
            // txtKaynakLinki
            // 
            this.txtKaynakLinki.Location = new System.Drawing.Point(470, 216);
            this.txtKaynakLinki.Name = "txtKaynakLinki";
            this.txtKaynakLinki.Size = new System.Drawing.Size(448, 30);
            this.txtKaynakLinki.TabIndex = 9;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(40, 285);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(878, 60);
            this.txtAciklama.TabIndex = 10;
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(471, 139);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(447, 31);
            this.cmbKategori.TabIndex = 11;
            // 
            // btnHakEkle
            // 
            this.btnHakEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            this.btnHakEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHakEkle.FlatAppearance.BorderSize = 0;
            this.btnHakEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHakEkle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHakEkle.ForeColor = System.Drawing.Color.White;
            this.btnHakEkle.Location = new System.Drawing.Point(35, 351);
            this.btnHakEkle.Name = "btnHakEkle";
            this.btnHakEkle.Size = new System.Drawing.Size(200, 45);
            this.btnHakEkle.TabIndex = 12;
            this.btnHakEkle.Text = "Hak Ekle";
            this.btnHakEkle.UseVisualStyleBackColor = false;
            this.btnHakEkle.Click += new System.EventHandler(this.btnHakEkle_Click);
            // 
            // btnHakGuncelle
            // 
            this.btnHakGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(180)))), ((int)(((byte)(226)))));
            this.btnHakGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHakGuncelle.FlatAppearance.BorderSize = 0;
            this.btnHakGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHakGuncelle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHakGuncelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            this.btnHakGuncelle.Location = new System.Drawing.Point(425, 351);
            this.btnHakGuncelle.Name = "btnHakGuncelle";
            this.btnHakGuncelle.Size = new System.Drawing.Size(200, 45);
            this.btnHakGuncelle.TabIndex = 13;
            this.btnHakGuncelle.Text = "Hak Güncelle";
            this.btnHakGuncelle.UseVisualStyleBackColor = false;
            this.btnHakGuncelle.Click += new System.EventHandler(this.btnHakGuncelle_Click);
            // 
            // btnHakSil
            // 
            this.btnHakSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(206)))), ((int)(((byte)(221)))));
            this.btnHakSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHakSil.FlatAppearance.BorderSize = 0;
            this.btnHakSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHakSil.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHakSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(60)))), ((int)(((byte)(96)))));
            this.btnHakSil.Location = new System.Drawing.Point(718, 351);
            this.btnHakSil.Name = "btnHakSil";
            this.btnHakSil.Size = new System.Drawing.Size(200, 45);
            this.btnHakSil.TabIndex = 14;
            this.btnHakSil.Text = "Hak Sil";
            this.btnHakSil.UseVisualStyleBackColor = false;
            this.btnHakSil.Click += new System.EventHandler(this.btnHakSil_Click);
            // 
            // dgvHaklar
            // 
            this.dgvHaklar.AllowUserToAddRows = false;
            this.dgvHaklar.AllowUserToDeleteRows = false;
            this.dgvHaklar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHaklar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHaklar.BackgroundColor = System.Drawing.Color.White;
            this.dgvHaklar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHaklar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvHaklar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(180)))), ((int)(((byte)(226)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvHaklar.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvHaklar.EnableHeadersVisualStyles = false;
            this.dgvHaklar.Location = new System.Drawing.Point(35, 440);
            this.dgvHaklar.MultiSelect = false;
            this.dgvHaklar.Name = "dgvHaklar";
            this.dgvHaklar.ReadOnly = true;
            this.dgvHaklar.RowHeadersVisible = false;
            this.dgvHaklar.RowHeadersWidth = 51;
            this.dgvHaklar.RowTemplate.Height = 24;
            this.dgvHaklar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHaklar.Size = new System.Drawing.Size(883, 260);
            this.dgvHaklar.TabIndex = 15;
            this.dgvHaklar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHaklar_CellClick);
            // 
            // lblKayitliHaklar
            // 
            this.lblKayitliHaklar.AutoSize = true;
            this.lblKayitliHaklar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKayitliHaklar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            this.lblKayitliHaklar.Location = new System.Drawing.Point(30, 409);
            this.lblKayitliHaklar.Name = "lblKayitliHaklar";
            this.lblKayitliHaklar.Size = new System.Drawing.Size(207, 28);
            this.lblKayitliHaklar.TabIndex = 16;
            this.lblKayitliHaklar.Text = "Kayıtlı Kadın Hakları";
            // 
            // FrmHaklar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(968, 712);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(984, 752);
            this.Controls.Add(this.lblKayitliHaklar);
            this.Controls.Add(this.dgvHaklar);
            this.Controls.Add(this.btnHakSil);
            this.Controls.Add(this.btnHakGuncelle);
            this.Controls.Add(this.btnHakEkle);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.txtKaynakLinki);
            this.Controls.Add(this.txtYasalDayanak);
            this.Controls.Add(this.txtHakBasligi);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblKaynakLinki);
            this.Controls.Add(this.lblYasalDayanak);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.lblHakBasligi);
            this.Controls.Add(this.pnlBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimizeBox = false;
            this.Name = "FrmHaklar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Birlikte Varız - Kadın Hakları";
            this.Load += new System.EventHandler(this.FrmHaklar_Load);
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHaklar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblHakBasligi;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblYasalDayanak;
        private System.Windows.Forms.Label lblKaynakLinki;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtHakBasligi;
        private System.Windows.Forms.TextBox txtYasalDayanak;
        private System.Windows.Forms.TextBox txtKaynakLinki;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Button btnHakEkle;
        private System.Windows.Forms.Button btnHakGuncelle;
        private System.Windows.Forms.Button btnHakSil;
        private System.Windows.Forms.DataGridView dgvHaklar;
        private System.Windows.Forms.Label lblKayitliHaklar;
    }
}