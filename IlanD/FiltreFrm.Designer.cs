namespace IlanD
{
    partial class FiltreFrm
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
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.Dgİlan = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.npBas = new System.Windows.Forms.NumericUpDown();
            this.npSon = new System.Windows.Forms.NumericUpDown();
            this.BasTarih = new System.Windows.Forms.DateTimePicker();
            this.SonTarih = new System.Windows.Forms.DateTimePicker();
            this.cmbİL = new System.Windows.Forms.ComboBox();
            this.cmbİlce = new System.Windows.Forms.ComboBox();
            this.btnListele = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Dgİlan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.npBas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.npSon)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbKategori
            // 
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(100, 12);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(245, 21);
            this.cmbKategori.TabIndex = 0;
            // 
            // Dgİlan
            // 
            this.Dgİlan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Dgİlan.Location = new System.Drawing.Point(359, 12);
            this.Dgİlan.Name = "Dgİlan";
            this.Dgİlan.Size = new System.Drawing.Size(638, 426);
            this.Dgİlan.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Kategori";
            // 
            // npBas
            // 
            this.npBas.Location = new System.Drawing.Point(99, 93);
            this.npBas.Name = "npBas";
            this.npBas.Size = new System.Drawing.Size(120, 20);
            this.npBas.TabIndex = 3;
            // 
            // npSon
            // 
            this.npSon.Location = new System.Drawing.Point(225, 93);
            this.npSon.Name = "npSon";
            this.npSon.Size = new System.Drawing.Size(120, 20);
            this.npSon.TabIndex = 3;
            // 
            // BasTarih
            // 
            this.BasTarih.Location = new System.Drawing.Point(99, 119);
            this.BasTarih.Name = "BasTarih";
            this.BasTarih.Size = new System.Drawing.Size(120, 20);
            this.BasTarih.TabIndex = 4;
            // 
            // SonTarih
            // 
            this.SonTarih.Location = new System.Drawing.Point(225, 120);
            this.SonTarih.Name = "SonTarih";
            this.SonTarih.Size = new System.Drawing.Size(120, 20);
            this.SonTarih.TabIndex = 4;
            // 
            // cmbİL
            // 
            this.cmbİL.FormattingEnabled = true;
            this.cmbİL.Location = new System.Drawing.Point(99, 39);
            this.cmbİL.Name = "cmbİL";
            this.cmbİL.Size = new System.Drawing.Size(246, 21);
            this.cmbİL.TabIndex = 0;
            // 
            // cmbİlce
            // 
            this.cmbİlce.FormattingEnabled = true;
            this.cmbİlce.Location = new System.Drawing.Point(99, 66);
            this.cmbİlce.Name = "cmbİlce";
            this.cmbİlce.Size = new System.Drawing.Size(246, 21);
            this.cmbİlce.TabIndex = 0;
            // 
            // btnListele
            // 
            this.btnListele.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnListele.Location = new System.Drawing.Point(15, 345);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(330, 59);
            this.btnListele.TabIndex = 5;
            this.btnListele.Text = "Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(12, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "İl";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 66);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(23, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "ilce";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 95);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "fiyat aralığı";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Tarih Aralalığı";
            // 
            // FiltreFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 467);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.SonTarih);
            this.Controls.Add(this.BasTarih);
            this.Controls.Add(this.npSon);
            this.Controls.Add(this.npBas);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Dgİlan);
            this.Controls.Add(this.cmbİlce);
            this.Controls.Add(this.cmbİL);
            this.Controls.Add(this.cmbKategori);
            this.Name = "FiltreFrm";
            this.Text = "FiltreFrm";
            this.Load += new System.EventHandler(this.FiltreFrm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Dgİlan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.npBas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.npSon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.DataGridView Dgİlan;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown npBas;
        private System.Windows.Forms.NumericUpDown npSon;
        private System.Windows.Forms.DateTimePicker BasTarih;
        private System.Windows.Forms.DateTimePicker SonTarih;
        private System.Windows.Forms.ComboBox cmbİL;
        private System.Windows.Forms.ComboBox cmbİlce;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}