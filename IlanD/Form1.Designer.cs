namespace IlanD
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbkat = new System.Windows.Forms.ComboBox();
            this.cmil = new System.Windows.Forms.ComboBox();
            this.cmbilce = new System.Windows.Forms.ComboBox();
            this.txtbaslik = new System.Windows.Forms.TextBox();
            this.npyil = new System.Windows.Forms.NumericUpDown();
            this.npfiyat = new System.Windows.Forms.NumericUpDown();
            this.dttarih = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dgilan = new System.Windows.Forms.DataGridView();
            this.btnkaydet = new System.Windows.Forms.Button();
            this.btnsil = new System.Windows.Forms.Button();
            this.btnguncelle = new System.Windows.Forms.Button();
            this.btnara = new System.Windows.Forms.Button();
            this.btnFiltre = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.npyil)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.npfiyat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgilan)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbkat
            // 
            this.cmbkat.FormattingEnabled = true;
            this.cmbkat.Location = new System.Drawing.Point(133, 26);
            this.cmbkat.Name = "cmbkat";
            this.cmbkat.Size = new System.Drawing.Size(296, 21);
            this.cmbkat.TabIndex = 0;
            // 
            // cmil
            // 
            this.cmil.FormattingEnabled = true;
            this.cmil.Location = new System.Drawing.Point(133, 54);
            this.cmil.Name = "cmil";
            this.cmil.Size = new System.Drawing.Size(296, 21);
            this.cmil.TabIndex = 1;
            this.cmil.SelectedIndexChanged += new System.EventHandler(this.cmil_SelectedIndexChanged);
            // 
            // cmbilce
            // 
            this.cmbilce.FormattingEnabled = true;
            this.cmbilce.Location = new System.Drawing.Point(133, 82);
            this.cmbilce.Name = "cmbilce";
            this.cmbilce.Size = new System.Drawing.Size(296, 21);
            this.cmbilce.TabIndex = 2;
            // 
            // txtbaslik
            // 
            this.txtbaslik.Location = new System.Drawing.Point(133, 110);
            this.txtbaslik.Name = "txtbaslik";
            this.txtbaslik.Size = new System.Drawing.Size(296, 20);
            this.txtbaslik.TabIndex = 3;
            // 
            // npyil
            // 
            this.npyil.Location = new System.Drawing.Point(133, 137);
            this.npyil.Maximum = new decimal(new int[] {
            276447231,
            23283,
            0,
            0});
            this.npyil.Name = "npyil";
            this.npyil.Size = new System.Drawing.Size(296, 20);
            this.npyil.TabIndex = 4;
            // 
            // npfiyat
            // 
            this.npfiyat.Location = new System.Drawing.Point(133, 164);
            this.npfiyat.Maximum = new decimal(new int[] {
            1241513983,
            370409800,
            542101,
            0});
            this.npfiyat.Name = "npfiyat";
            this.npfiyat.Size = new System.Drawing.Size(296, 20);
            this.npfiyat.TabIndex = 5;
            // 
            // dttarih
            // 
            this.dttarih.Location = new System.Drawing.Point(133, 191);
            this.dttarih.Name = "dttarih";
            this.dttarih.Size = new System.Drawing.Size(296, 20);
            this.dttarih.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Kategori";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(12, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "İl";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 90);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(24, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "İlçe";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 117);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Başlık";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 139);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(18, 13);
            this.label5.TabIndex = 7;
            this.label5.Text = "Yıl";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 166);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 13);
            this.label6.TabIndex = 7;
            this.label6.Text = "Fiyat";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 197);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 13);
            this.label7.TabIndex = 7;
            this.label7.Text = "Tarih";
            // 
            // dgilan
            // 
            this.dgilan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgilan.Location = new System.Drawing.Point(12, 235);
            this.dgilan.Name = "dgilan";
            this.dgilan.Size = new System.Drawing.Size(513, 203);
            this.dgilan.TabIndex = 8;
            // 
            // btnkaydet
            // 
            this.btnkaydet.Location = new System.Drawing.Point(450, 26);
            this.btnkaydet.Name = "btnkaydet";
            this.btnkaydet.Size = new System.Drawing.Size(75, 23);
            this.btnkaydet.TabIndex = 9;
            this.btnkaydet.Text = "Kaydet";
            this.btnkaydet.UseVisualStyleBackColor = true;
            this.btnkaydet.Click += new System.EventHandler(this.btnkaydet_Click);
            // 
            // btnsil
            // 
            this.btnsil.Location = new System.Drawing.Point(450, 55);
            this.btnsil.Name = "btnsil";
            this.btnsil.Size = new System.Drawing.Size(75, 23);
            this.btnsil.TabIndex = 9;
            this.btnsil.Text = "Sil";
            this.btnsil.UseVisualStyleBackColor = true;
            // 
            // btnguncelle
            // 
            this.btnguncelle.Location = new System.Drawing.Point(450, 85);
            this.btnguncelle.Name = "btnguncelle";
            this.btnguncelle.Size = new System.Drawing.Size(75, 23);
            this.btnguncelle.TabIndex = 9;
            this.btnguncelle.Text = "Güncelle";
            this.btnguncelle.UseVisualStyleBackColor = true;
            // 
            // btnara
            // 
            this.btnara.Location = new System.Drawing.Point(450, 117);
            this.btnara.Name = "btnara";
            this.btnara.Size = new System.Drawing.Size(75, 23);
            this.btnara.TabIndex = 9;
            this.btnara.Text = "Ara";
            this.btnara.UseVisualStyleBackColor = true;
            // 
            // btnFiltre
            // 
            this.btnFiltre.Location = new System.Drawing.Point(450, 146);
            this.btnFiltre.Name = "btnFiltre";
            this.btnFiltre.Size = new System.Drawing.Size(75, 23);
            this.btnFiltre.TabIndex = 10;
            this.btnFiltre.Text = "Filtre Form";
            this.btnFiltre.UseVisualStyleBackColor = true;
            this.btnFiltre.Click += new System.EventHandler(this.btnFiltre_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(536, 450);
            this.Controls.Add(this.btnFiltre);
            this.Controls.Add(this.btnara);
            this.Controls.Add(this.btnguncelle);
            this.Controls.Add(this.btnsil);
            this.Controls.Add(this.btnkaydet);
            this.Controls.Add(this.dgilan);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dttarih);
            this.Controls.Add(this.npfiyat);
            this.Controls.Add(this.npyil);
            this.Controls.Add(this.txtbaslik);
            this.Controls.Add(this.cmbilce);
            this.Controls.Add(this.cmil);
            this.Controls.Add(this.cmbkat);
            this.Name = "Form1";
            this.Text = "İlan Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.npyil)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.npfiyat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgilan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbkat;
        private System.Windows.Forms.ComboBox cmil;
        private System.Windows.Forms.ComboBox cmbilce;
        private System.Windows.Forms.TextBox txtbaslik;
        private System.Windows.Forms.NumericUpDown npyil;
        private System.Windows.Forms.NumericUpDown npfiyat;
        private System.Windows.Forms.DateTimePicker dttarih;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dgilan;
        private System.Windows.Forms.Button btnkaydet;
        private System.Windows.Forms.Button btnsil;
        private System.Windows.Forms.Button btnguncelle;
        private System.Windows.Forms.Button btnara;
        private System.Windows.Forms.Button btnFiltre;
    }
}

