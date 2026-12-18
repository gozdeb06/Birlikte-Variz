namespace BirlikteVariz
{
    partial class FrmKuruluslar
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
            this.lblKurulusAdi = new System.Windows.Forms.Label();
            this.lblKategori = new System.Windows.Forms.Label();
            this.lblSehir = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblAdres = new System.Windows.Forms.Label();
            this.lblWebSitesi = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtKurulusAdi = new System.Windows.Forms.TextBox();
            this.txtSehir = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.txtWebSitesi = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.btnKurulusEkle = new System.Windows.Forms.Button();
            this.btnKurulusGuncelle = new System.Windows.Forms.Button();
            this.btnKurulusSil = new System.Windows.Forms.Button();
            this.lblKayitliKuruluslar = new System.Windows.Forms.Label();
            this.dgvKuruluslar = new System.Windows.Forms.DataGridView();
            this.pnlBaslik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKuruluslar)).BeginInit();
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
            this.pnlBaslik.Size = new System.Drawing.Size(993, 85);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.White;
            this.lblAltBaslik.Location = new System.Drawing.Point(30, 55);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(314, 25);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Yalnız değilsin, dayanışma güç verir.";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(26, 1);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(342, 54);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Destek Kuruluşları";
            this.lblBaslik.Click += new System.EventHandler(this.lblBaslik_Click);
            // 
            // lblKurulusAdi
            // 
            this.lblKurulusAdi.AutoSize = true;
            this.lblKurulusAdi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKurulusAdi.Location = new System.Drawing.Point(35, 102);
            this.lblKurulusAdi.Name = "lblKurulusAdi";
            this.lblKurulusAdi.Size = new System.Drawing.Size(103, 23);
            this.lblKurulusAdi.TabIndex = 1;
            this.lblKurulusAdi.Text = "Kuruluş Adı";
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKategori.Location = new System.Drawing.Point(444, 102);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(79, 23);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori";
            // 
            // lblSehir
            // 
            this.lblSehir.AutoSize = true;
            this.lblSehir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSehir.Location = new System.Drawing.Point(35, 161);
            this.lblSehir.Name = "lblSehir";
            this.lblSehir.Size = new System.Drawing.Size(51, 23);
            this.lblSehir.TabIndex = 3;
            this.lblSehir.Text = "Şehir";
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTelefon.Location = new System.Drawing.Point(444, 161);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(68, 23);
            this.lblTelefon.TabIndex = 4;
            this.lblTelefon.Text = "Telefon";
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAdres.Location = new System.Drawing.Point(35, 220);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(56, 23);
            this.lblAdres.TabIndex = 5;
            this.lblAdres.Text = "Adres";
            // 
            // lblWebSitesi
            // 
            this.lblWebSitesi.AutoSize = true;
            this.lblWebSitesi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblWebSitesi.Location = new System.Drawing.Point(444, 220);
            this.lblWebSitesi.Name = "lblWebSitesi";
            this.lblWebSitesi.Size = new System.Drawing.Size(95, 23);
            this.lblWebSitesi.TabIndex = 6;
            this.lblWebSitesi.Text = "Web Sitesi";
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAciklama.Location = new System.Drawing.Point(31, 291);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(84, 23);
            this.lblAciklama.TabIndex = 7;
            this.lblAciklama.Text = "Açıklama";
            // 
            // txtKurulusAdi
            // 
            this.txtKurulusAdi.Location = new System.Drawing.Point(35, 128);
            this.txtKurulusAdi.Name = "txtKurulusAdi";
            this.txtKurulusAdi.Size = new System.Drawing.Size(390, 30);
            this.txtKurulusAdi.TabIndex = 8;
            // 
            // txtSehir
            // 
            this.txtSehir.Location = new System.Drawing.Point(35, 187);
            this.txtSehir.Name = "txtSehir";
            this.txtSehir.Size = new System.Drawing.Size(390, 30);
            this.txtSehir.TabIndex = 9;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(448, 187);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(390, 30);
            this.txtTelefon.TabIndex = 10;
            this.txtTelefon.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtAdres
            // 
            this.txtAdres.Location = new System.Drawing.Point(35, 248);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(390, 30);
            this.txtAdres.TabIndex = 11;
            // 
            // txtWebSitesi
            // 
            this.txtWebSitesi.Location = new System.Drawing.Point(448, 248);
            this.txtWebSitesi.Name = "txtWebSitesi";
            this.txtWebSitesi.Size = new System.Drawing.Size(390, 30);
            this.txtWebSitesi.TabIndex = 12;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(35, 317);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(803, 60);
            this.txtAciklama.TabIndex = 13;
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(448, 127);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(390, 31);
            this.cmbKategori.TabIndex = 14;
            // 
            // btnKurulusEkle
            // 
            this.btnKurulusEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            this.btnKurulusEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKurulusEkle.FlatAppearance.BorderSize = 0;
            this.btnKurulusEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKurulusEkle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKurulusEkle.ForeColor = System.Drawing.Color.White;
            this.btnKurulusEkle.Location = new System.Drawing.Point(35, 383);
            this.btnKurulusEkle.Name = "btnKurulusEkle";
            this.btnKurulusEkle.Size = new System.Drawing.Size(200, 45);
            this.btnKurulusEkle.TabIndex = 15;
            this.btnKurulusEkle.Text = "Kuruluş Ekle";
            this.btnKurulusEkle.UseVisualStyleBackColor = false;
            this.btnKurulusEkle.Click += new System.EventHandler(this.btnKurulusEkle_Click);
            // 
            // btnKurulusGuncelle
            // 
            this.btnKurulusGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(180)))), ((int)(((byte)(226)))));
            this.btnKurulusGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKurulusGuncelle.FlatAppearance.BorderSize = 0;
            this.btnKurulusGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKurulusGuncelle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKurulusGuncelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            this.btnKurulusGuncelle.Location = new System.Drawing.Point(339, 383);
            this.btnKurulusGuncelle.Name = "btnKurulusGuncelle";
            this.btnKurulusGuncelle.Size = new System.Drawing.Size(200, 45);
            this.btnKurulusGuncelle.TabIndex = 16;
            this.btnKurulusGuncelle.Text = "Kuruluş Güncelle";
            this.btnKurulusGuncelle.UseVisualStyleBackColor = false;
            this.btnKurulusGuncelle.Click += new System.EventHandler(this.btnKurulusGuncelle_Click);
            // 
            // btnKurulusSil
            // 
            this.btnKurulusSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(206)))), ((int)(((byte)(221)))));
            this.btnKurulusSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKurulusSil.FlatAppearance.BorderSize = 0;
            this.btnKurulusSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKurulusSil.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKurulusSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(60)))), ((int)(((byte)(96)))));
            this.btnKurulusSil.Location = new System.Drawing.Point(638, 383);
            this.btnKurulusSil.Name = "btnKurulusSil";
            this.btnKurulusSil.Size = new System.Drawing.Size(200, 45);
            this.btnKurulusSil.TabIndex = 17;
            this.btnKurulusSil.Text = "Kuruluş Sil";
            this.btnKurulusSil.UseVisualStyleBackColor = false;
            this.btnKurulusSil.Click += new System.EventHandler(this.btnKurulusSil_Click);
            // 
            // lblKayitliKuruluslar
            // 
            this.lblKayitliKuruluslar.AutoSize = true;
            this.lblKayitliKuruluslar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKayitliKuruluslar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            this.lblKayitliKuruluslar.Location = new System.Drawing.Point(30, 447);
            this.lblKayitliKuruluslar.Name = "lblKayitliKuruluslar";
            this.lblKayitliKuruluslar.Size = new System.Drawing.Size(253, 28);
            this.lblKayitliKuruluslar.TabIndex = 18;
            this.lblKayitliKuruluslar.Text = "Kayıtlı Destek Kuruluşları";
            // 
            // dgvKuruluslar
            // 
            this.dgvKuruluslar.AllowUserToAddRows = false;
            this.dgvKuruluslar.AllowUserToDeleteRows = false;
            this.dgvKuruluslar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKuruluslar.BackgroundColor = System.Drawing.Color.White;
            this.dgvKuruluslar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKuruluslar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvKuruluslar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(180)))), ((int)(((byte)(226)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvKuruluslar.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvKuruluslar.EnableHeadersVisualStyles = false;
            this.dgvKuruluslar.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(212)))), ((int)(((byte)(231)))));
            this.dgvKuruluslar.Location = new System.Drawing.Point(35, 478);
            this.dgvKuruluslar.MultiSelect = false;
            this.dgvKuruluslar.Name = "dgvKuruluslar";
            this.dgvKuruluslar.ReadOnly = true;
            this.dgvKuruluslar.RowHeadersVisible = false;
            this.dgvKuruluslar.RowHeadersWidth = 51;
            this.dgvKuruluslar.RowTemplate.Height = 24;
            this.dgvKuruluslar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKuruluslar.Size = new System.Drawing.Size(799, 206);
            this.dgvKuruluslar.TabIndex = 19;
            this.dgvKuruluslar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKuruluslar_CellClick);
            // 
            // FrmKuruluslar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(993, 712);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximumSize = new System.Drawing.Size(1009, 752);
            this.Controls.Add(this.dgvKuruluslar);
            this.Controls.Add(this.lblKayitliKuruluslar);
            this.Controls.Add(this.btnKurulusSil);
            this.Controls.Add(this.btnKurulusGuncelle);
            this.Controls.Add(this.btnKurulusEkle);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.txtWebSitesi);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.txtSehir);
            this.Controls.Add(this.txtKurulusAdi);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblWebSitesi);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.lblSehir);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.lblKurulusAdi);
            this.Controls.Add(this.pnlBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "FrmKuruluslar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Birlikte Varız - Destek Kuruluşları";
            this.Load += new System.EventHandler(this.FrmKuruluslar_Load);
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKuruluslar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKurulusAdi;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblSehir;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.Label lblWebSitesi;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtKurulusAdi;
        private System.Windows.Forms.TextBox txtSehir;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.TextBox txtWebSitesi;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Button btnKurulusEkle;
        private System.Windows.Forms.Button btnKurulusGuncelle;
        private System.Windows.Forms.Button btnKurulusSil;
        private System.Windows.Forms.Label lblKayitliKuruluslar;
        private System.Windows.Forms.DataGridView dgvKuruluslar;
    }
}