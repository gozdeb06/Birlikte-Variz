namespace BirlikteVariz
{
    partial class FrmOlaylar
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlBaslik = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.txtSehir = new System.Windows.Forms.TextBox();
            this.txtKaynakLinki = new System.Windows.Forms.TextBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.dtpOlayTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblOlayTarihi = new System.Windows.Forms.Label();
            this.btnOlayEkle = new System.Windows.Forms.Button();
            this.btnOlayGuncelle = new System.Windows.Forms.Button();
            this.btnOlaySil = new System.Windows.Forms.Button();
            this.dgvOlaylar = new System.Windows.Forms.DataGridView();
            this.lblKayitliOlaylar = new System.Windows.Forms.Label();
            this.pnlBaslik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOlaylar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBaslik
            // 
            this.pnlBaslik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            this.pnlBaslik.Controls.Add(this.label1);
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new System.Drawing.Size(882, 85);
            this.pnlBaslik.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Location = new System.Drawing.Point(21, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(248, 50);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Olay Yönetimi";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(30, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(367, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Toplumsal farkındalık için olay kayıtlarını yönet";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Olay Başlığı";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 171);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Şehir";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 245);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "Kaynak Linki";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 316);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 23);
            this.label5.TabIndex = 4;
            this.label5.Text = "Açıklama";
            // 
            // txtBaslik
            // 
            this.txtBaslik.BackColor = System.Drawing.Color.White;
            this.txtBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtBaslik.Location = new System.Drawing.Point(30, 126);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(340, 32);
            this.txtBaslik.TabIndex = 5;
            // 
            // txtSehir
            // 
            this.txtSehir.BackColor = System.Drawing.Color.White;
            this.txtSehir.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSehir.Location = new System.Drawing.Point(30, 197);
            this.txtSehir.Name = "txtSehir";
            this.txtSehir.Size = new System.Drawing.Size(340, 32);
            this.txtSehir.TabIndex = 6;
            // 
            // txtKaynakLinki
            // 
            this.txtKaynakLinki.BackColor = System.Drawing.Color.White;
            this.txtKaynakLinki.Location = new System.Drawing.Point(30, 271);
            this.txtKaynakLinki.Name = "txtKaynakLinki";
            this.txtKaynakLinki.Size = new System.Drawing.Size(740, 30);
            this.txtKaynakLinki.TabIndex = 7;
            // 
            // txtAciklama
            // 
            this.txtAciklama.BackColor = System.Drawing.Color.White;
            this.txtAciklama.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAciklama.Location = new System.Drawing.Point(30, 342);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(740, 65);
            this.txtAciklama.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(430, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(74, 23);
            this.label6.TabIndex = 9;
            this.label6.Text = "Kategori";
            // 
            // cmbKategori
            // 
            this.cmbKategori.BackColor = System.Drawing.Color.White;
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(434, 126);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(340, 33);
            this.cmbKategori.TabIndex = 10;
            // 
            // dtpOlayTarihi
            // 
            this.dtpOlayTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOlayTarihi.Location = new System.Drawing.Point(434, 199);
            this.dtpOlayTarihi.Name = "dtpOlayTarihi";
            this.dtpOlayTarihi.Size = new System.Drawing.Size(340, 30);
            this.dtpOlayTarihi.TabIndex = 11;
            // 
            // lblOlayTarihi
            // 
            this.lblOlayTarihi.AutoSize = true;
            this.lblOlayTarihi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOlayTarihi.Location = new System.Drawing.Point(429, 169);
            this.lblOlayTarihi.Name = "lblOlayTarihi";
            this.lblOlayTarihi.Size = new System.Drawing.Size(101, 25);
            this.lblOlayTarihi.TabIndex = 12;
            this.lblOlayTarihi.Text = "Olay Tarihi";
            this.lblOlayTarihi.Click += new System.EventHandler(this.dtpOlayTarihi_Click);
            // 
            // btnOlayEkle
            // 
            this.btnOlayEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            this.btnOlayEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOlayEkle.FlatAppearance.BorderSize = 0;
            this.btnOlayEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOlayEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOlayEkle.ForeColor = System.Drawing.Color.White;
            this.btnOlayEkle.Location = new System.Drawing.Point(30, 424);
            this.btnOlayEkle.Name = "btnOlayEkle";
            this.btnOlayEkle.Size = new System.Drawing.Size(200, 45);
            this.btnOlayEkle.TabIndex = 13;
            this.btnOlayEkle.Text = "Olay Ekle";
            this.btnOlayEkle.UseVisualStyleBackColor = false;
            this.btnOlayEkle.Click += new System.EventHandler(this.btnOlayEkle_Click);
            // 
            // btnOlayGuncelle
            // 
            this.btnOlayGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(180)))), ((int)(((byte)(226)))));
            this.btnOlayGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOlayGuncelle.FlatAppearance.BorderSize = 0;
            this.btnOlayGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOlayGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOlayGuncelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            this.btnOlayGuncelle.Location = new System.Drawing.Point(282, 424);
            this.btnOlayGuncelle.Name = "btnOlayGuncelle";
            this.btnOlayGuncelle.Size = new System.Drawing.Size(200, 45);
            this.btnOlayGuncelle.TabIndex = 14;
            this.btnOlayGuncelle.Text = "Olay Güncelle";
            this.btnOlayGuncelle.UseVisualStyleBackColor = false;
            this.btnOlayGuncelle.Click += new System.EventHandler(this.btnOlayGuncelle_Click);
            // 
            // btnOlaySil
            // 
            this.btnOlaySil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(206)))), ((int)(((byte)(221)))));
            this.btnOlaySil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOlaySil.FlatAppearance.BorderSize = 0;
            this.btnOlaySil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOlaySil.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOlaySil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(60)))), ((int)(((byte)(96)))));
            this.btnOlaySil.Location = new System.Drawing.Point(521, 424);
            this.btnOlaySil.Name = "btnOlaySil";
            this.btnOlaySil.Size = new System.Drawing.Size(200, 45);
            this.btnOlaySil.TabIndex = 15;
            this.btnOlaySil.Text = "Olay Sil";
            this.btnOlaySil.UseVisualStyleBackColor = false;
            this.btnOlaySil.Click += new System.EventHandler(this.btnOlaySil_Click);
            // 
            // dgvOlaylar
            // 
            this.dgvOlaylar.AllowUserToAddRows = false;
            this.dgvOlaylar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOlaylar.BackgroundColor = System.Drawing.Color.White;
            this.dgvOlaylar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOlaylar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvOlaylar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(180)))), ((int)(((byte)(226)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(52)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOlaylar.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvOlaylar.EnableHeadersVisualStyles = false;
            this.dgvOlaylar.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(220)))), ((int)(((byte)(240)))));
            this.dgvOlaylar.Location = new System.Drawing.Point(30, 527);
            this.dgvOlaylar.MultiSelect = false;
            this.dgvOlaylar.Name = "dgvOlaylar";
            this.dgvOlaylar.ReadOnly = true;
            this.dgvOlaylar.RowHeadersVisible = false;
            this.dgvOlaylar.RowHeadersWidth = 51;
            this.dgvOlaylar.RowTemplate.Height = 24;
            this.dgvOlaylar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOlaylar.Size = new System.Drawing.Size(780, 180);
            this.dgvOlaylar.TabIndex = 16;
            this.dgvOlaylar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOlaylar_CellClick);
            // 
            // lblKayitliOlaylar
            // 
            this.lblKayitliOlaylar.AutoSize = true;
            this.lblKayitliOlaylar.BackColor = System.Drawing.Color.Transparent;
            this.lblKayitliOlaylar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKayitliOlaylar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(84)))), ((int)(((byte)(163)))));
            this.lblKayitliOlaylar.Location = new System.Drawing.Point(30, 490);
            this.lblKayitliOlaylar.Name = "lblKayitliOlaylar";
            this.lblKayitliOlaylar.Size = new System.Drawing.Size(147, 28);
            this.lblKayitliOlaylar.TabIndex = 17;
            this.lblKayitliOlaylar.Text = "Kayıtlı Olaylar";
            // 
            // FrmOlaylar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(882, 754);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(898, 794);
            this.Controls.Add(this.lblKayitliOlaylar);
            this.Controls.Add(this.dgvOlaylar);
            this.Controls.Add(this.btnOlaySil);
            this.Controls.Add(this.btnOlayGuncelle);
            this.Controls.Add(this.btnOlayEkle);
            this.Controls.Add(this.lblOlayTarihi);
            this.Controls.Add(this.dtpOlayTarihi);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.txtKaynakLinki);
            this.Controls.Add(this.txtSehir);
            this.Controls.Add(this.txtBaslik);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pnlBaslik);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmOlaylar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Birlikte Varız - Olay Yönetimi";
            this.Load += new System.EventHandler(this.FrmOlaylar_Load);
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOlaylar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBaslik;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.TextBox txtSehir;
        private System.Windows.Forms.TextBox txtKaynakLinki;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.DateTimePicker dtpOlayTarihi;
        private System.Windows.Forms.Label lblOlayTarihi;
        private System.Windows.Forms.Button btnOlayEkle;
        private System.Windows.Forms.Button btnOlayGuncelle;
        private System.Windows.Forms.Button btnOlaySil;
        private System.Windows.Forms.DataGridView dgvOlaylar;
        private System.Windows.Forms.Label lblKayitliOlaylar;
    }
}