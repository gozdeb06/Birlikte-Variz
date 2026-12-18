namespace BirlikteVariz
{
    partial class FrmEtkinlikler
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtEtkinlikAdi = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.txtKatilimLinki = new System.Windows.Forms.TextBox();
            this.txtSehir = new System.Windows.Forms.TextBox();
            this.txtKonum = new System.Windows.Forms.TextBox();
            this.txtDuzenleyen = new System.Windows.Forms.TextBox();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.dtpEtkinlikTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnEtkinlikEkle = new System.Windows.Forms.Button();
            this.btnEtkinlikGuncelle = new System.Windows.Forms.Button();
            this.btnEtkinlikSil = new System.Windows.Forms.Button();
            this.dgvEtkinlikler = new System.Windows.Forms.DataGridView();
            this.lblKayitliEtkinlikler = new System.Windows.Forms.Label();
            this.pnlBaslik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEtkinlikler)).BeginInit();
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
            this.pnlBaslik.Size = new System.Drawing.Size(792, 85);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAltBaslik.ForeColor = System.Drawing.Color.White;
            this.lblAltBaslik.Location = new System.Drawing.Point(34, 51);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(342, 25);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Birlikte öğreniyor, birlikte güçleniyoruz.";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(21, -3);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(355, 54);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Dayanışma Takvimi";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(13, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Etkinlik Adı";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(348, 92);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Kategori";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(13, 151);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Etkinlik Tarihi";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(348, 151);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 23);
            this.label4.TabIndex = 4;
            this.label4.Text = "Şehir";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(13, 210);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 23);
            this.label5.TabIndex = 5;
            this.label5.Text = "Konum";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(348, 210);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 23);
            this.label6.TabIndex = 6;
            this.label6.Text = "Düzenleyen";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(13, 280);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 23);
            this.label7.TabIndex = 7;
            this.label7.Text = "Katılım Linki";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(13, 351);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 23);
            this.label8.TabIndex = 8;
            this.label8.Text = "Açıklama";
            // 
            // txtEtkinlikAdi
            // 
            this.txtEtkinlikAdi.Location = new System.Drawing.Point(12, 118);
            this.txtEtkinlikAdi.Name = "txtEtkinlikAdi";
            this.txtEtkinlikAdi.Size = new System.Drawing.Size(314, 30);
            this.txtEtkinlikAdi.TabIndex = 9;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(17, 377);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(709, 51);
            this.txtAciklama.TabIndex = 10;
            // 
            // txtKatilimLinki
            // 
            this.txtKatilimLinki.Location = new System.Drawing.Point(17, 306);
            this.txtKatilimLinki.Name = "txtKatilimLinki";
            this.txtKatilimLinki.Size = new System.Drawing.Size(709, 30);
            this.txtKatilimLinki.TabIndex = 11;
            // 
            // txtSehir
            // 
            this.txtSehir.Location = new System.Drawing.Point(352, 177);
            this.txtSehir.Name = "txtSehir";
            this.txtSehir.Size = new System.Drawing.Size(374, 30);
            this.txtSehir.TabIndex = 12;
            // 
            // txtKonum
            // 
            this.txtKonum.Location = new System.Drawing.Point(17, 236);
            this.txtKonum.Name = "txtKonum";
            this.txtKonum.Size = new System.Drawing.Size(314, 30);
            this.txtKonum.TabIndex = 13;
            // 
            // txtDuzenleyen
            // 
            this.txtDuzenleyen.Location = new System.Drawing.Point(352, 236);
            this.txtDuzenleyen.Name = "txtDuzenleyen";
            this.txtDuzenleyen.Size = new System.Drawing.Size(374, 30);
            this.txtDuzenleyen.TabIndex = 14;
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(352, 118);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(374, 31);
            this.cmbKategori.TabIndex = 15;
            // 
            // dtpEtkinlikTarihi
            // 
            this.dtpEtkinlikTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpEtkinlikTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEtkinlikTarihi.Location = new System.Drawing.Point(17, 177);
            this.dtpEtkinlikTarihi.Name = "dtpEtkinlikTarihi";
            this.dtpEtkinlikTarihi.Size = new System.Drawing.Size(314, 30);
            this.dtpEtkinlikTarihi.TabIndex = 16;
            // 
            // btnEtkinlikEkle
            // 
            this.btnEtkinlikEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            this.btnEtkinlikEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEtkinlikEkle.FlatAppearance.BorderSize = 0;
            this.btnEtkinlikEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEtkinlikEkle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEtkinlikEkle.ForeColor = System.Drawing.Color.White;
            this.btnEtkinlikEkle.Location = new System.Drawing.Point(17, 434);
            this.btnEtkinlikEkle.Name = "btnEtkinlikEkle";
            this.btnEtkinlikEkle.Size = new System.Drawing.Size(188, 45);
            this.btnEtkinlikEkle.TabIndex = 17;
            this.btnEtkinlikEkle.Text = "Etkinlik Ekle";
            this.btnEtkinlikEkle.UseVisualStyleBackColor = false;
            this.btnEtkinlikEkle.Click += new System.EventHandler(this.btnEtkinlikEkle_Click);
            // 
            // btnEtkinlikGuncelle
            // 
            this.btnEtkinlikGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(180)))), ((int)(((byte)(226)))));
            this.btnEtkinlikGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEtkinlikGuncelle.FlatAppearance.BorderSize = 0;
            this.btnEtkinlikGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEtkinlikGuncelle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEtkinlikGuncelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            this.btnEtkinlikGuncelle.Location = new System.Drawing.Point(296, 434);
            this.btnEtkinlikGuncelle.Name = "btnEtkinlikGuncelle";
            this.btnEtkinlikGuncelle.Size = new System.Drawing.Size(177, 45);
            this.btnEtkinlikGuncelle.TabIndex = 18;
            this.btnEtkinlikGuncelle.Text = "Etkinlik Güncelle";
            this.btnEtkinlikGuncelle.UseVisualStyleBackColor = false;
            this.btnEtkinlikGuncelle.Click += new System.EventHandler(this.btnEtkinlikGuncelle_Click);
            // 
            // btnEtkinlikSil
            // 
            this.btnEtkinlikSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(206)))), ((int)(((byte)(221)))));
            this.btnEtkinlikSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEtkinlikSil.FlatAppearance.BorderSize = 0;
            this.btnEtkinlikSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEtkinlikSil.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEtkinlikSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(60)))), ((int)(((byte)(96)))));
            this.btnEtkinlikSil.Location = new System.Drawing.Point(549, 434);
            this.btnEtkinlikSil.Name = "btnEtkinlikSil";
            this.btnEtkinlikSil.Size = new System.Drawing.Size(177, 45);
            this.btnEtkinlikSil.TabIndex = 19;
            this.btnEtkinlikSil.Text = "Etkinlik Sil";
            this.btnEtkinlikSil.UseVisualStyleBackColor = false;
            this.btnEtkinlikSil.Click += new System.EventHandler(this.btnEtkinlikSil_Click);
            // 
            // dgvEtkinlikler
            // 
            this.dgvEtkinlikler.AllowUserToAddRows = false;
            this.dgvEtkinlikler.AllowUserToDeleteRows = false;
            this.dgvEtkinlikler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEtkinlikler.BackgroundColor = System.Drawing.Color.White;
            this.dgvEtkinlikler.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEtkinlikler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEtkinlikler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(221)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvEtkinlikler.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEtkinlikler.EnableHeadersVisualStyles = false;
            this.dgvEtkinlikler.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(212)))), ((int)(((byte)(231)))));
            this.dgvEtkinlikler.Location = new System.Drawing.Point(17, 523);
            this.dgvEtkinlikler.MultiSelect = false;
            this.dgvEtkinlikler.Name = "dgvEtkinlikler";
            this.dgvEtkinlikler.ReadOnly = true;
            this.dgvEtkinlikler.RowHeadersVisible = false;
            this.dgvEtkinlikler.RowHeadersWidth = 51;
            this.dgvEtkinlikler.RowTemplate.Height = 24;
            this.dgvEtkinlikler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEtkinlikler.Size = new System.Drawing.Size(709, 183);
            this.dgvEtkinlikler.TabIndex = 20;
            this.dgvEtkinlikler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEtkinlikler_CellClick);
            // 
            // lblKayitliEtkinlikler
            // 
            this.lblKayitliEtkinlikler.AutoSize = true;
            this.lblKayitliEtkinlikler.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKayitliEtkinlikler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            this.lblKayitliEtkinlikler.Location = new System.Drawing.Point(12, 492);
            this.lblKayitliEtkinlikler.Name = "lblKayitliEtkinlikler";
            this.lblKayitliEtkinlikler.Size = new System.Drawing.Size(175, 28);
            this.lblKayitliEtkinlikler.TabIndex = 21;
            this.lblKayitliEtkinlikler.Text = "Kayıtlı Etkinlikler";
            // 
            // FrmEtkinlikler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(792, 720);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(808, 760);
            this.Controls.Add(this.lblKayitliEtkinlikler);
            this.Controls.Add(this.dgvEtkinlikler);
            this.Controls.Add(this.btnEtkinlikSil);
            this.Controls.Add(this.btnEtkinlikGuncelle);
            this.Controls.Add(this.btnEtkinlikEkle);
            this.Controls.Add(this.dtpEtkinlikTarihi);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.txtDuzenleyen);
            this.Controls.Add(this.txtKonum);
            this.Controls.Add(this.txtSehir);
            this.Controls.Add(this.txtKatilimLinki);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.txtEtkinlikAdi);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnlBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmEtkinlikler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Birlikte Varız - Etkinlikler";
            this.Load += new System.EventHandler(this.FrmEtkinlikler_Load);
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEtkinlikler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtEtkinlikAdi;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.TextBox txtKatilimLinki;
        private System.Windows.Forms.TextBox txtSehir;
        private System.Windows.Forms.TextBox txtKonum;
        private System.Windows.Forms.TextBox txtDuzenleyen;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.DateTimePicker dtpEtkinlikTarihi;
        private System.Windows.Forms.Button btnEtkinlikEkle;
        private System.Windows.Forms.Button btnEtkinlikGuncelle;
        private System.Windows.Forms.Button btnEtkinlikSil;
        private System.Windows.Forms.DataGridView dgvEtkinlikler;
        private System.Windows.Forms.Label lblKayitliEtkinlikler;
    }
}