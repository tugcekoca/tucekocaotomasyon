namespace tucekocaotomasyon
{
    partial class FormMusteriProducts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMusteriProducts));
            this.btn_listele = new System.Windows.Forms.Button();
            this.btn_sil = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.combo_musteri = new System.Windows.Forms.ComboBox();
            this.combo_rezervasyon = new System.Windows.Forms.ComboBox();
            this.btn_form_musteri = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_rezervasyonEkle = new System.Windows.Forms.Button();
            this.txtToplamTutar = new System.Windows.Forms.TextBox();
            this.txtDurum = new System.Windows.Forms.TextBox();
            this.dateTimePickerCikis = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerGiris = new System.Windows.Forms.DateTimePicker();
            this.combo_tur = new System.Windows.Forms.ComboBox();
            this.rd_1 = new System.Windows.Forms.RadioButton();
            this.rd_2 = new System.Windows.Forms.RadioButton();
            this.lbl_1 = new System.Windows.Forms.Label();
            this.lbl_2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_listele
            // 
            this.btn_listele.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_listele.ForeColor = System.Drawing.Color.White;
            this.btn_listele.Location = new System.Drawing.Point(185, 290);
            this.btn_listele.Name = "btn_listele";
            this.btn_listele.Size = new System.Drawing.Size(128, 60);
            this.btn_listele.TabIndex = 0;
            this.btn_listele.Text = "LİSTELE";
            this.btn_listele.UseVisualStyleBackColor = false;
            this.btn_listele.Click += new System.EventHandler(this.btn_listele_Click);
            // 
            // btn_sil
            // 
            this.btn_sil.BackColor = System.Drawing.Color.IndianRed;
            this.btn_sil.ForeColor = System.Drawing.Color.White;
            this.btn_sil.Location = new System.Drawing.Point(17, 290);
            this.btn_sil.Name = "btn_sil";
            this.btn_sil.Size = new System.Drawing.Size(145, 60);
            this.btn_sil.TabIndex = 1;
            this.btn_sil.Text = "SİL";
            this.btn_sil.UseVisualStyleBackColor = false;
            this.btn_sil.Click += new System.EventHandler(this.btn_sil_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(6, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 25);
            this.label1.TabIndex = 3;
            this.label1.Text = "MÜŞTERİ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label2.Location = new System.Drawing.Point(6, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "REZERVASYON";
            // 
            // combo_musteri
            // 
            this.combo_musteri.BackColor = System.Drawing.Color.Ivory;
            this.combo_musteri.FormattingEnabled = true;
            this.combo_musteri.Location = new System.Drawing.Point(173, 41);
            this.combo_musteri.Name = "combo_musteri";
            this.combo_musteri.Size = new System.Drawing.Size(664, 24);
            this.combo_musteri.TabIndex = 5;
            this.combo_musteri.SelectedIndexChanged += new System.EventHandler(this.combo_musteri_SelectedIndexChanged);
            // 
            // combo_rezervasyon
            // 
            this.combo_rezervasyon.BackColor = System.Drawing.Color.Ivory;
            this.combo_rezervasyon.FormattingEnabled = true;
            this.combo_rezervasyon.Location = new System.Drawing.Point(173, 82);
            this.combo_rezervasyon.Name = "combo_rezervasyon";
            this.combo_rezervasyon.Size = new System.Drawing.Size(664, 24);
            this.combo_rezervasyon.TabIndex = 6;
            // 
            // btn_form_musteri
            // 
            this.btn_form_musteri.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_form_musteri.ForeColor = System.Drawing.Color.White;
            this.btn_form_musteri.Location = new System.Drawing.Point(319, 290);
            this.btn_form_musteri.Name = "btn_form_musteri";
            this.btn_form_musteri.Size = new System.Drawing.Size(124, 60);
            this.btn_form_musteri.TabIndex = 7;
            this.btn_form_musteri.Text = "ANA FORM";
            this.btn_form_musteri.UseVisualStyleBackColor = false;
            this.btn_form_musteri.Click += new System.EventHandler(this.btn_form_musteri_Click_1);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Ivory;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1316, 277);
            this.dataGridView1.TabIndex = 8;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.AntiqueWhite;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.combo_musteri);
            this.groupBox1.Controls.Add(this.combo_rezervasyon);
            this.groupBox1.Location = new System.Drawing.Point(485, 295);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(843, 123);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.AntiqueWhite;
            this.groupBox3.Controls.Add(this.dateTimePickerGiris);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.btn_rezervasyonEkle);
            this.groupBox3.Controls.Add(this.txtToplamTutar);
            this.groupBox3.Controls.Add(this.txtDurum);
            this.groupBox3.Controls.Add(this.dateTimePickerCikis);
            this.groupBox3.Controls.Add(this.combo_tur);
            this.groupBox3.Location = new System.Drawing.Point(17, 356);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(462, 282);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "groupBox3";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label8.Location = new System.Drawing.Point(33, 204);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 25);
            this.label8.TabIndex = 20;
            this.label8.Text = "DURUM";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label7.Location = new System.Drawing.Point(33, 170);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(168, 25);
            this.label7.TabIndex = 19;
            this.label7.Text = "TOPLAM TUTAR";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label6.Location = new System.Drawing.Point(33, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 25);
            this.label6.TabIndex = 18;
            this.label6.Text = "ÇIKIŞ TARİHİ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label5.Location = new System.Drawing.Point(30, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 25);
            this.label5.TabIndex = 17;
            this.label5.Text = "GİŞİR TARİHİ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label4.Location = new System.Drawing.Point(30, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 25);
            this.label4.TabIndex = 16;
            this.label4.Text = "ODA TÜRÜ";
            // 
            // btn_rezervasyonEkle
            // 
            this.btn_rezervasyonEkle.BackColor = System.Drawing.Color.SaddleBrown;
            this.btn_rezervasyonEkle.ForeColor = System.Drawing.Color.White;
            this.btn_rezervasyonEkle.Location = new System.Drawing.Point(332, 173);
            this.btn_rezervasyonEkle.Name = "btn_rezervasyonEkle";
            this.btn_rezervasyonEkle.Size = new System.Drawing.Size(124, 53);
            this.btn_rezervasyonEkle.TabIndex = 14;
            this.btn_rezervasyonEkle.Text = "REZERVASYON EKLE";
            this.btn_rezervasyonEkle.UseVisualStyleBackColor = false;
            this.btn_rezervasyonEkle.Click += new System.EventHandler(this.btn_rezervasyonEkle_Click);
            // 
            // txtToplamTutar
            // 
            this.txtToplamTutar.BackColor = System.Drawing.Color.Ivory;
            this.txtToplamTutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtToplamTutar.Location = new System.Drawing.Point(226, 164);
            this.txtToplamTutar.Name = "txtToplamTutar";
            this.txtToplamTutar.Size = new System.Drawing.Size(100, 30);
            this.txtToplamTutar.TabIndex = 13;
            // 
            // txtDurum
            // 
            this.txtDurum.BackColor = System.Drawing.Color.Ivory;
            this.txtDurum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDurum.Location = new System.Drawing.Point(226, 204);
            this.txtDurum.Name = "txtDurum";
            this.txtDurum.Size = new System.Drawing.Size(100, 30);
            this.txtDurum.TabIndex = 12;
            // 
            // dateTimePickerCikis
            // 
            this.dateTimePickerCikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePickerCikis.Location = new System.Drawing.Point(226, 119);
            this.dateTimePickerCikis.Name = "dateTimePickerCikis";
            this.dateTimePickerCikis.Size = new System.Drawing.Size(200, 30);
            this.dateTimePickerCikis.TabIndex = 11;
            this.dateTimePickerCikis.ValueChanged += new System.EventHandler(this.dateTimePickerCikis_ValueChanged);
            // 
            // dateTimePickerGiris
            // 
            this.dateTimePickerGiris.CalendarForeColor = System.Drawing.Color.Black;
            this.dateTimePickerGiris.CalendarMonthBackground = System.Drawing.Color.Ivory;
            this.dateTimePickerGiris.CalendarTitleBackColor = System.Drawing.Color.SaddleBrown;
            this.dateTimePickerGiris.CalendarTitleForeColor = System.Drawing.Color.White;
            this.dateTimePickerGiris.CalendarTrailingForeColor = System.Drawing.Color.Gray;
            this.dateTimePickerGiris.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dateTimePickerGiris.Location = new System.Drawing.Point(226, 84);
            this.dateTimePickerGiris.Name = "dateTimePickerGiris";
            this.dateTimePickerGiris.Size = new System.Drawing.Size(200, 30);
            this.dateTimePickerGiris.TabIndex = 10;
            this.dateTimePickerGiris.ValueChanged += new System.EventHandler(this.dateTimePickerGiris_ValueChanged);
            // 
            // combo_tur
            // 
            this.combo_tur.BackColor = System.Drawing.Color.Ivory;
            this.combo_tur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.combo_tur.FormattingEnabled = true;
            this.combo_tur.Location = new System.Drawing.Point(226, 38);
            this.combo_tur.Name = "combo_tur";
            this.combo_tur.Size = new System.Drawing.Size(121, 33);
            this.combo_tur.TabIndex = 8;
            this.combo_tur.SelectedIndexChanged += new System.EventHandler(this.combo_tur_SelectedIndexChanged);
            // 
            // rd_1
            // 
            this.rd_1.AutoSize = true;
            this.rd_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rd_1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rd_1.Location = new System.Drawing.Point(22, 659);
            this.rd_1.Name = "rd_1";
            this.rd_1.Size = new System.Drawing.Size(170, 33);
            this.rd_1.TabIndex = 0;
            this.rd_1.TabStop = true;
            this.rd_1.Text = "radioButton1";
            this.rd_1.UseVisualStyleBackColor = true;
            this.rd_1.CheckedChanged += new System.EventHandler(this.rd_1_CheckedChanged);
            // 
            // rd_2
            // 
            this.rd_2.AutoSize = true;
            this.rd_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.rd_2.ForeColor = System.Drawing.Color.SaddleBrown;
            this.rd_2.Location = new System.Drawing.Point(22, 705);
            this.rd_2.Name = "rd_2";
            this.rd_2.Size = new System.Drawing.Size(170, 33);
            this.rd_2.TabIndex = 1;
            this.rd_2.TabStop = true;
            this.rd_2.Text = "radioButton2";
            this.rd_2.UseVisualStyleBackColor = true;
            this.rd_2.CheckedChanged += new System.EventHandler(this.rd_2_CheckedChanged);
            // 
            // lbl_1
            // 
            this.lbl_1.AutoSize = true;
            this.lbl_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lbl_1.Location = new System.Drawing.Point(251, 659);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(79, 29);
            this.lbl_1.TabIndex = 2;
            this.lbl_1.Text = "label3";
            // 
            // lbl_2
            // 
            this.lbl_2.AutoSize = true;
            this.lbl_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_2.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lbl_2.Location = new System.Drawing.Point(251, 705);
            this.lbl_2.Name = "lbl_2";
            this.lbl_2.Size = new System.Drawing.Size(79, 29);
            this.lbl_2.TabIndex = 3;
            this.lbl_2.Text = "label9";
            // 
            // FormMusteriProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1340, 748);
            this.Controls.Add(this.lbl_2);
            this.Controls.Add(this.rd_2);
            this.Controls.Add(this.lbl_1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.rd_1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn_form_musteri);
            this.Controls.Add(this.btn_sil);
            this.Controls.Add(this.btn_listele);
            this.Name = "FormMusteriProducts";
            this.Text = "FormMusteriProducts";
            this.Load += new System.EventHandler(this.FormMusteriProducts_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_listele;
        private System.Windows.Forms.Button btn_sil;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox combo_musteri;
        private System.Windows.Forms.ComboBox combo_rezervasyon;
        private System.Windows.Forms.Button btn_form_musteri;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_rezervasyonEkle;
        private System.Windows.Forms.TextBox txtToplamTutar;
        private System.Windows.Forms.TextBox txtDurum;
        private System.Windows.Forms.DateTimePicker dateTimePickerCikis;
        private System.Windows.Forms.DateTimePicker dateTimePickerGiris;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox combo_tur;
        private System.Windows.Forms.Label lbl_2;
        private System.Windows.Forms.Label lbl_1;
        private System.Windows.Forms.RadioButton rd_2;
        private System.Windows.Forms.RadioButton rd_1;
    }
}