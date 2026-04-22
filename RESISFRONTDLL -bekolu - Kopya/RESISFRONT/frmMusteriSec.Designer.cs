namespace RESISFRONT
{
    partial class frmMusteriSec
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMusteriSec));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAdi = new System.Windows.Forms.TextBox();
            this.txtTelefon2 = new System.Windows.Forms.TextBox();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSehirEkle = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbSehir = new System.Windows.Forms.ComboBox();
            this.dset = new System.Data.DataSet();
            this.cr_krt_tbl = new System.Data.DataTable();
            this.dataColumn1 = new System.Data.DataColumn();
            this.dataColumn2 = new System.Data.DataColumn();
            this.dataColumn3 = new System.Data.DataColumn();
            this.dataColumn4 = new System.Data.DataColumn();
            this.dataColumn5 = new System.Data.DataColumn();
            this.dataColumn6 = new System.Data.DataColumn();
            this.dataColumn7 = new System.Data.DataColumn();
            this.dataColumn8 = new System.Data.DataColumn();
            this.dataColumn9 = new System.Data.DataColumn();
            this.dataColumn10 = new System.Data.DataColumn();
            this.dataColumn13 = new System.Data.DataColumn();
            this.sehirTbl = new System.Data.DataTable();
            this.dataColumn11 = new System.Data.DataColumn();
            this.dataColumn12 = new System.Data.DataColumn();
            this.txtKartNoGir = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtVergiNo = new System.Windows.Forms.TextBox();
            this.txtVergiAd = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnAdisyon = new System.Windows.Forms.Button();
            this.lblStIskonto = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtAdres3 = new System.Windows.Forms.TextBox();
            this.txtAdres2 = new System.Windows.Forms.TextBox();
            this.btnVazgec = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.lblTnmId = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtKartNo = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvMusteri = new System.Windows.Forms.DataGridView();
            this.txtAraTel = new System.Windows.Forms.TextBox();
            this.txtAraAd = new System.Windows.Forms.TextBox();
            this.btnAktar = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlCom = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.printDocument3 = new System.Drawing.Printing.PrintDocument();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printDocument2 = new System.Drawing.Printing.PrintDocument();
            this.lblEuro = new System.Windows.Forms.Label();
            this.lblDolar = new System.Windows.Forms.Label();
            this.adapte = new System.Data.SqlClient.SqlDataAdapter();
            this.btnKlavye = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.cbotur = new System.Windows.Forms.ComboBox();
            this.dataColumn14 = new System.Data.DataColumn();
            this.crkrtidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.crkrtunvanDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.crkrttelefonno1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.crkrtfaturaadres1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cr_krt_faturaadres2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cr_krt_faturaadres3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cr_krt_adisyon_iskonto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cr_krt_faturavergidaire = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cr_krt_faturavergino = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cr_krt_kart_no = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cr_krt_fatura_shr_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cr_krt_tur = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cr_krt_tbl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sehirTbl)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteri)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AccessibleName = "AD";
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(25, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "AD";
            // 
            // label2
            // 
            this.label2.AccessibleName = "ADRES_1";
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "ADRES 1***";
            // 
            // label3
            // 
            this.label3.AccessibleName = "TELEFON";
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "TELEFON";
            // 
            // txtAdi
            // 
            this.txtAdi.Location = new System.Drawing.Point(154, 58);
            this.txtAdi.Name = "txtAdi";
            this.txtAdi.Size = new System.Drawing.Size(251, 21);
            this.txtAdi.TabIndex = 1;
            this.txtAdi.TextChanged += new System.EventHandler(this.txtAdi_TextChanged);
            // 
            // txtTelefon2
            // 
            this.txtTelefon2.Location = new System.Drawing.Point(1, 318);
            this.txtTelefon2.Name = "txtTelefon2";
            this.txtTelefon2.Size = new System.Drawing.Size(10, 21);
            this.txtTelefon2.TabIndex = 4;
            this.txtTelefon2.Visible = false;
            // 
            // txtAdres
            // 
            this.txtAdres.Location = new System.Drawing.Point(154, 113);
            this.txtAdres.Multiline = true;
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(251, 20);
            this.txtAdres.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleName = "YENI_MUSTERI";
            this.groupBox1.Controls.Add(this.cbotur);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.btnSehirEkle);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.cmbSehir);
            this.groupBox1.Controls.Add(this.txtKartNoGir);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtVergiNo);
            this.groupBox1.Controls.Add(this.txtVergiAd);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.btnAdisyon);
            this.groupBox1.Controls.Add(this.lblStIskonto);
            this.groupBox1.Controls.Add(this.txtTelefon);
            this.groupBox1.Controls.Add(this.txtAdres3);
            this.groupBox1.Controls.Add(this.txtAdres2);
            this.groupBox1.Controls.Add(this.btnVazgec);
            this.groupBox1.Controls.Add(this.btnKaydet);
            this.groupBox1.Controls.Add(this.txtAdres);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtTelefon2);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtAdi);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(425, 433);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "YENÝ MÜÞTERÝ";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btnSehirEkle
            // 
            this.btnSehirEkle.AccessibleName = "";
            this.btnSehirEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSehirEkle.Font = new System.Drawing.Font("Arial", 19F, System.Drawing.FontStyle.Bold);
            this.btnSehirEkle.ForeColor = System.Drawing.Color.LightGray;
            this.btnSehirEkle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnSehirEkle.Location = new System.Drawing.Point(93, 244);
            this.btnSehirEkle.Name = "btnSehirEkle";
            this.btnSehirEkle.Size = new System.Drawing.Size(61, 45);
            this.btnSehirEkle.TabIndex = 51;
            this.btnSehirEkle.Text = "+";
            this.btnSehirEkle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSehirEkle.UseVisualStyleBackColor = false;
            this.btnSehirEkle.Click += new System.EventHandler(this.btnSehirEkle_Click);
            // 
            // label13
            // 
            this.label13.AccessibleName = "SEHIR";
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(20, 257);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(46, 13);
            this.label13.TabIndex = 50;
            this.label13.Text = "ÞEHÝR";
            // 
            // cmbSehir
            // 
            this.cmbSehir.DataSource = this.dset;
            this.cmbSehir.DisplayMember = "sehirTbl.arg1";
            this.cmbSehir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSehir.Font = new System.Drawing.Font("Verdana", 22F, System.Drawing.FontStyle.Bold);
            this.cmbSehir.FormattingEnabled = true;
            this.cmbSehir.Location = new System.Drawing.Point(153, 245);
            this.cmbSehir.Name = "cmbSehir";
            this.cmbSehir.Size = new System.Drawing.Size(252, 43);
            this.cmbSehir.TabIndex = 9;
            this.cmbSehir.ValueMember = "sehirTbl.tnm_alt_id";
            // 
            // dset
            // 
            this.dset.DataSetName = "NewDataSet";
            this.dset.Tables.AddRange(new System.Data.DataTable[] {
            this.cr_krt_tbl,
            this.sehirTbl});
            // 
            // cr_krt_tbl
            // 
            this.cr_krt_tbl.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2,
            this.dataColumn3,
            this.dataColumn4,
            this.dataColumn5,
            this.dataColumn6,
            this.dataColumn7,
            this.dataColumn8,
            this.dataColumn9,
            this.dataColumn10,
            this.dataColumn13,
            this.dataColumn14});
            this.cr_krt_tbl.TableName = "cr_krt_tbl";
            // 
            // dataColumn1
            // 
            this.dataColumn1.ColumnName = "cr_krt_id";
            // 
            // dataColumn2
            // 
            this.dataColumn2.Caption = "cr_krt_unvan";
            this.dataColumn2.ColumnName = "cr_krt_unvan";
            // 
            // dataColumn3
            // 
            this.dataColumn3.ColumnName = "cr_krt_faturaadres1";
            // 
            // dataColumn4
            // 
            this.dataColumn4.ColumnName = "cr_krt_telefonno1";
            // 
            // dataColumn5
            // 
            this.dataColumn5.ColumnName = "cr_krt_faturaadres2";
            // 
            // dataColumn6
            // 
            this.dataColumn6.ColumnName = "cr_krt_faturaadres3";
            // 
            // dataColumn7
            // 
            this.dataColumn7.ColumnName = "cr_krt_adisyon_iskonto";
            // 
            // dataColumn8
            // 
            this.dataColumn8.ColumnName = "cr_krt_faturavergidaire";
            // 
            // dataColumn9
            // 
            this.dataColumn9.ColumnName = "cr_krt_faturavergino";
            // 
            // dataColumn10
            // 
            this.dataColumn10.ColumnName = "cr_krt_kart_no";
            // 
            // dataColumn13
            // 
            this.dataColumn13.ColumnName = "cr_krt_fatura_shr_id";
            // 
            // sehirTbl
            // 
            this.sehirTbl.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn11,
            this.dataColumn12});
            this.sehirTbl.TableName = "sehirTbl";
            // 
            // dataColumn11
            // 
            this.dataColumn11.ColumnName = "tnm_alt_id";
            // 
            // dataColumn12
            // 
            this.dataColumn12.ColumnName = "arg1";
            // 
            // txtKartNoGir
            // 
            this.txtKartNoGir.Location = new System.Drawing.Point(154, 28);
            this.txtKartNoGir.Name = "txtKartNoGir";
            this.txtKartNoGir.Size = new System.Drawing.Size(251, 21);
            this.txtKartNoGir.TabIndex = 0;
            // 
            // label11
            // 
            this.label11.AccessibleName = "VERGI_NUMARASI";
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(19, 221);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(118, 13);
            this.label11.TabIndex = 48;
            this.label11.Text = "VERGÝ NUMARASI";
            // 
            // label12
            // 
            this.label12.AccessibleName = "KART_NUMARASI";
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(20, 32);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(112, 13);
            this.label12.TabIndex = 40;
            this.label12.Text = "KART NUMARASI";
            // 
            // label10
            // 
            this.label10.AccessibleName = "VERGI_DAIRESI";
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(19, 197);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(104, 13);
            this.label10.TabIndex = 47;
            this.label10.Text = "VERGÝ DAÝRESÝ";
            // 
            // label9
            // 
            this.label9.AccessibleName = "ADRES_3";
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(20, 173);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(61, 13);
            this.label9.TabIndex = 46;
            this.label9.Text = "ADRES 3";
            // 
            // label8
            // 
            this.label8.AccessibleName = "ADRES_2";
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 147);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 13);
            this.label8.TabIndex = 45;
            this.label8.Text = "ADRES 2";
            // 
            // txtVergiNo
            // 
            this.txtVergiNo.Location = new System.Drawing.Point(154, 219);
            this.txtVergiNo.Multiline = true;
            this.txtVergiNo.Name = "txtVergiNo";
            this.txtVergiNo.Size = new System.Drawing.Size(251, 20);
            this.txtVergiNo.TabIndex = 8;
            // 
            // txtVergiAd
            // 
            this.txtVergiAd.Location = new System.Drawing.Point(154, 192);
            this.txtVergiAd.Multiline = true;
            this.txtVergiAd.Name = "txtVergiAd";
            this.txtVergiAd.Size = new System.Drawing.Size(251, 21);
            this.txtVergiAd.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AccessibleName = "ISKONTO_%:";
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(303, 90);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(79, 13);
            this.label7.TabIndex = 42;
            this.label7.Text = "Ýskonto %:";
            // 
            // btnAdisyon
            // 
            this.btnAdisyon.AccessibleName = "ADISYON";
            this.btnAdisyon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAdisyon.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdisyon.ForeColor = System.Drawing.Color.LightGray;
            this.btnAdisyon.Image = ((System.Drawing.Image)(resources.GetObject("btnAdisyon.Image")));
            this.btnAdisyon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAdisyon.Location = new System.Drawing.Point(16, 374);
            this.btnAdisyon.Name = "btnAdisyon";
            this.btnAdisyon.Size = new System.Drawing.Size(136, 37);
            this.btnAdisyon.TabIndex = 14;
            this.btnAdisyon.Text = "ADÝSYON";
            this.btnAdisyon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdisyon.UseVisualStyleBackColor = false;
            this.btnAdisyon.Click += new System.EventHandler(this.btnAdisyon_Click);
            // 
            // lblStIskonto
            // 
            this.lblStIskonto.AutoSize = true;
            this.lblStIskonto.Location = new System.Drawing.Point(394, 90);
            this.lblStIskonto.Name = "lblStIskonto";
            this.lblStIskonto.Size = new System.Drawing.Size(0, 13);
            this.lblStIskonto.TabIndex = 3;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(154, 84);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(143, 21);
            this.txtTelefon.TabIndex = 2;
            // 
            // txtAdres3
            // 
            this.txtAdres3.Location = new System.Drawing.Point(154, 166);
            this.txtAdres3.Multiline = true;
            this.txtAdres3.Name = "txtAdres3";
            this.txtAdres3.Size = new System.Drawing.Size(251, 20);
            this.txtAdres3.TabIndex = 6;
            // 
            // txtAdres2
            // 
            this.txtAdres2.Location = new System.Drawing.Point(154, 139);
            this.txtAdres2.Multiline = true;
            this.txtAdres2.Name = "txtAdres2";
            this.txtAdres2.Size = new System.Drawing.Size(251, 21);
            this.txtAdres2.TabIndex = 5;
            // 
            // btnVazgec
            // 
            this.btnVazgec.AccessibleName = "TEMIZLE";
            this.btnVazgec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnVazgec.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnVazgec.ForeColor = System.Drawing.Color.LightGray;
            this.btnVazgec.Image = ((System.Drawing.Image)(resources.GetObject("btnVazgec.Image")));
            this.btnVazgec.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnVazgec.Location = new System.Drawing.Point(282, 374);
            this.btnVazgec.Name = "btnVazgec";
            this.btnVazgec.Size = new System.Drawing.Size(137, 37);
            this.btnVazgec.TabIndex = 12;
            this.btnVazgec.Text = "TEMÝZLE";
            this.btnVazgec.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnVazgec.UseVisualStyleBackColor = false;
            this.btnVazgec.Click += new System.EventHandler(this.btnVazgec_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.AccessibleName = "KAYDET";
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKaydet.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.ForeColor = System.Drawing.Color.LightGray;
            this.btnKaydet.Image = ((System.Drawing.Image)(resources.GetObject("btnKaydet.Image")));
            this.btnKaydet.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKaydet.Location = new System.Drawing.Point(158, 375);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(118, 37);
            this.btnKaydet.TabIndex = 13;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // lblTnmId
            // 
            this.lblTnmId.AutoSize = true;
            this.lblTnmId.Location = new System.Drawing.Point(78, 398);
            this.lblTnmId.Name = "lblTnmId";
            this.lblTnmId.Size = new System.Drawing.Size(0, 13);
            this.lblTnmId.TabIndex = 8;
            this.lblTnmId.Visible = false;
            // 
            // label6
            // 
            this.label6.AccessibleName = "KART_NUMARASI";
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 13);
            this.label6.TabIndex = 38;
            this.label6.Text = "KART NUMARASI";
            // 
            // txtKartNo
            // 
            this.txtKartNo.Location = new System.Drawing.Point(166, 24);
            this.txtKartNo.Name = "txtKartNo";
            this.txtKartNo.Size = new System.Drawing.Size(251, 21);
            this.txtKartNo.TabIndex = 0;
            this.txtKartNo.TextChanged += new System.EventHandler(this.txtKartNo_TextChanged);
            this.txtKartNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtKartNo_KeyDown);
            // 
            // groupBox2
            // 
            this.groupBox2.AccessibleName = "MUSTERI_ARAMA";
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.dgvMusteri);
            this.groupBox2.Controls.Add(this.txtAraTel);
            this.groupBox2.Controls.Add(this.txtAraAd);
            this.groupBox2.Controls.Add(this.txtKartNo);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox2.Location = new System.Drawing.Point(452, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(425, 339);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "MÜÞTERÝ ARAMA";
            // 
            // label5
            // 
            this.label5.AccessibleName = "ADA_GORE";
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 58);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "ADA GÖRE";
            // 
            // label4
            // 
            this.label4.AccessibleName = "TELEFONA_GORE";
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(223, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "TELEFONA GÖRE";
            // 
            // dgvMusteri
            // 
            this.dgvMusteri.AllowUserToAddRows = false;
            this.dgvMusteri.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray;
            this.dgvMusteri.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMusteri.AutoGenerateColumns = false;
            this.dgvMusteri.BackgroundColor = System.Drawing.Color.White;
            this.dgvMusteri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMusteri.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.crkrtidDataGridViewTextBoxColumn,
            this.crkrtunvanDataGridViewTextBoxColumn,
            this.crkrttelefonno1DataGridViewTextBoxColumn,
            this.crkrtfaturaadres1DataGridViewTextBoxColumn,
            this.cr_krt_faturaadres2,
            this.cr_krt_faturaadres3,
            this.cr_krt_adisyon_iskonto,
            this.cr_krt_faturavergidaire,
            this.cr_krt_faturavergino,
            this.cr_krt_kart_no,
            this.cr_krt_fatura_shr_id,
            this.cr_krt_tur});
            this.dgvMusteri.DataMember = "cr_krt_tbl";
            this.dgvMusteri.DataSource = this.dset;
            this.dgvMusteri.Location = new System.Drawing.Point(6, 105);
            this.dgvMusteri.Name = "dgvMusteri";
            this.dgvMusteri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteri.Size = new System.Drawing.Size(413, 228);
            this.dgvMusteri.TabIndex = 3;
            this.dgvMusteri.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMusteri_CellContentClick);
            this.dgvMusteri.SelectionChanged += new System.EventHandler(this.dgvMusteri_SelectionChanged);
            this.dgvMusteri.Click += new System.EventHandler(this.dgvMusteri_Click);
            // 
            // txtAraTel
            // 
            this.txtAraTel.Location = new System.Drawing.Point(226, 78);
            this.txtAraTel.Name = "txtAraTel";
            this.txtAraTel.Size = new System.Drawing.Size(191, 21);
            this.txtAraTel.TabIndex = 2;
            this.txtAraTel.TextChanged += new System.EventHandler(this.txtAraTel_TextChanged);
            // 
            // txtAraAd
            // 
            this.txtAraAd.Location = new System.Drawing.Point(4, 78);
            this.txtAraAd.Name = "txtAraAd";
            this.txtAraAd.Size = new System.Drawing.Size(216, 21);
            this.txtAraAd.TabIndex = 1;
            this.txtAraAd.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // btnAktar
            // 
            this.btnAktar.AccessibleName = "AKTAR";
            this.btnAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAktar.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAktar.ForeColor = System.Drawing.Color.LightGray;
            this.btnAktar.Image = ((System.Drawing.Image)(resources.GetObject("btnAktar.Image")));
            this.btnAktar.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAktar.Location = new System.Drawing.Point(744, 352);
            this.btnAktar.Name = "btnAktar";
            this.btnAktar.Size = new System.Drawing.Size(133, 40);
            this.btnAktar.TabIndex = 0;
            this.btnAktar.Text = "AKTAR";
            this.btnAktar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAktar.UseVisualStyleBackColor = false;
            this.btnAktar.Click += new System.EventHandler(this.btnAktar_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "KAPAT";
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKapat.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat.ForeColor = System.Drawing.Color.LightGray;
            this.btnKapat.Image = ((System.Drawing.Image)(resources.GetObject("btnKapat.Image")));
            this.btnKapat.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKapat.Location = new System.Drawing.Point(743, 398);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(133, 40);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // sqlCon
            // 
            this.sqlCon.FireInfoMessageEventOnUserErrors = false;
            // 
            // sqlAdp
            // 
            this.sqlAdp.DeleteCommand = this.sqlCom;
            this.sqlAdp.InsertCommand = this.sqlCom;
            this.sqlAdp.SelectCommand = this.sqlCom;
            this.sqlAdp.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // sqlCom
            // 
            this.sqlCom.Connection = this.sqlCon;
            // 
            // printDocument3
            // 
            this.printDocument3.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument3_PrintPage);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printDocument2
            // 
            this.printDocument2.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument2_PrintPage);
            // 
            // lblEuro
            // 
            this.lblEuro.AutoSize = true;
            this.lblEuro.Location = new System.Drawing.Point(473, 307);
            this.lblEuro.Name = "lblEuro";
            this.lblEuro.Size = new System.Drawing.Size(0, 13);
            this.lblEuro.TabIndex = 11;
            this.lblEuro.Visible = false;
            // 
            // lblDolar
            // 
            this.lblDolar.AutoSize = true;
            this.lblDolar.Location = new System.Drawing.Point(538, 307);
            this.lblDolar.Name = "lblDolar";
            this.lblDolar.Size = new System.Drawing.Size(0, 13);
            this.lblDolar.TabIndex = 12;
            this.lblDolar.Visible = false;
            // 
            // adapte
            // 
            this.adapte.DeleteCommand = this.sqlCom;
            this.adapte.InsertCommand = this.sqlCom;
            this.adapte.SelectCommand = this.sqlCom;
            this.adapte.UpdateCommand = this.sqlCom;
            // 
            // btnKlavye
            // 
            this.btnKlavye.AccessibleName = "KLAVYE";
            this.btnKlavye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKlavye.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnKlavye.ForeColor = System.Drawing.Color.LightGray;
            this.btnKlavye.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKlavye.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKlavye.Location = new System.Drawing.Point(457, 398);
            this.btnKlavye.Name = "btnKlavye";
            this.btnKlavye.Size = new System.Drawing.Size(126, 40);
            this.btnKlavye.TabIndex = 2;
            this.btnKlavye.Text = "KLAVYE";
            this.btnKlavye.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKlavye.UseVisualStyleBackColor = false;
            this.btnKlavye.Click += new System.EventHandler(this.btnKlavye_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.AccessibleName = "GUNCELLE";
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnGuncelle.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.LightGray;
            this.btnGuncelle.Image = ((System.Drawing.Image)(resources.GetObject("btnGuncelle.Image")));
            this.btnGuncelle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnGuncelle.Location = new System.Drawing.Point(598, 398);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(125, 40);
            this.btnGuncelle.TabIndex = 1;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // label14
            // 
            this.label14.AccessibleName = "SEHIR";
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(20, 318);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(59, 13);
            this.label14.TabIndex = 52;
            this.label14.Text = "Cari Tür";
            // 
            // cbotur
            // 
            this.cbotur.DisplayMember = "ODA";
            this.cbotur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbotur.Font = new System.Drawing.Font("Verdana", 22F, System.Drawing.FontStyle.Bold);
            this.cbotur.FormattingEnabled = true;
            this.cbotur.Items.AddRange(new object[] {
            "MÜÞTERÝ",
            "ODA"});
            this.cbotur.Location = new System.Drawing.Point(153, 300);
            this.cbotur.Name = "cbotur";
            this.cbotur.Size = new System.Drawing.Size(252, 43);
            this.cbotur.TabIndex = 53;
            // 
            // dataColumn14
            // 
            this.dataColumn14.ColumnName = "cr_krt_tur";
            // 
            // crkrtidDataGridViewTextBoxColumn
            // 
            this.crkrtidDataGridViewTextBoxColumn.DataPropertyName = "cr_krt_id";
            this.crkrtidDataGridViewTextBoxColumn.HeaderText = "cr_krt_id";
            this.crkrtidDataGridViewTextBoxColumn.Name = "crkrtidDataGridViewTextBoxColumn";
            this.crkrtidDataGridViewTextBoxColumn.Visible = false;
            // 
            // crkrtunvanDataGridViewTextBoxColumn
            // 
            this.crkrtunvanDataGridViewTextBoxColumn.DataPropertyName = "cr_krt_unvan";
            this.crkrtunvanDataGridViewTextBoxColumn.HeaderText = "AD";
            this.crkrtunvanDataGridViewTextBoxColumn.Name = "crkrtunvanDataGridViewTextBoxColumn";
            this.crkrtunvanDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.crkrtunvanDataGridViewTextBoxColumn.ToolTipText = "AD";
            this.crkrtunvanDataGridViewTextBoxColumn.Width = 120;
            // 
            // crkrttelefonno1DataGridViewTextBoxColumn
            // 
            this.crkrttelefonno1DataGridViewTextBoxColumn.DataPropertyName = "cr_krt_telefonno1";
            this.crkrttelefonno1DataGridViewTextBoxColumn.HeaderText = "TELEFON";
            this.crkrttelefonno1DataGridViewTextBoxColumn.Name = "crkrttelefonno1DataGridViewTextBoxColumn";
            this.crkrttelefonno1DataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.crkrttelefonno1DataGridViewTextBoxColumn.ToolTipText = "TELEFON";
            // 
            // crkrtfaturaadres1DataGridViewTextBoxColumn
            // 
            this.crkrtfaturaadres1DataGridViewTextBoxColumn.DataPropertyName = "cr_krt_faturaadres1";
            this.crkrtfaturaadres1DataGridViewTextBoxColumn.HeaderText = "ADRES";
            this.crkrtfaturaadres1DataGridViewTextBoxColumn.Name = "crkrtfaturaadres1DataGridViewTextBoxColumn";
            this.crkrtfaturaadres1DataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.crkrtfaturaadres1DataGridViewTextBoxColumn.ToolTipText = "ADRES";
            this.crkrtfaturaadres1DataGridViewTextBoxColumn.Width = 120;
            // 
            // cr_krt_faturaadres2
            // 
            this.cr_krt_faturaadres2.DataPropertyName = "cr_krt_faturaadres2";
            this.cr_krt_faturaadres2.HeaderText = "cr_krt_faturaadres2";
            this.cr_krt_faturaadres2.Name = "cr_krt_faturaadres2";
            this.cr_krt_faturaadres2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cr_krt_faturaadres2.Visible = false;
            // 
            // cr_krt_faturaadres3
            // 
            this.cr_krt_faturaadres3.DataPropertyName = "cr_krt_faturaadres3";
            this.cr_krt_faturaadres3.HeaderText = "cr_krt_faturaadres3";
            this.cr_krt_faturaadres3.Name = "cr_krt_faturaadres3";
            this.cr_krt_faturaadres3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cr_krt_faturaadres3.Visible = false;
            // 
            // cr_krt_adisyon_iskonto
            // 
            this.cr_krt_adisyon_iskonto.DataPropertyName = "cr_krt_adisyon_iskonto";
            this.cr_krt_adisyon_iskonto.HeaderText = "ÝSKONTO";
            this.cr_krt_adisyon_iskonto.Name = "cr_krt_adisyon_iskonto";
            this.cr_krt_adisyon_iskonto.ToolTipText = "ISKONTO";
            this.cr_krt_adisyon_iskonto.Visible = false;
            // 
            // cr_krt_faturavergidaire
            // 
            this.cr_krt_faturavergidaire.DataPropertyName = "cr_krt_faturavergidaire";
            this.cr_krt_faturavergidaire.HeaderText = "cr_krt_faturavergidaire";
            this.cr_krt_faturavergidaire.Name = "cr_krt_faturavergidaire";
            this.cr_krt_faturavergidaire.Visible = false;
            // 
            // cr_krt_faturavergino
            // 
            this.cr_krt_faturavergino.DataPropertyName = "cr_krt_faturavergino";
            this.cr_krt_faturavergino.HeaderText = "cr_krt_faturavergino";
            this.cr_krt_faturavergino.Name = "cr_krt_faturavergino";
            this.cr_krt_faturavergino.Visible = false;
            // 
            // cr_krt_kart_no
            // 
            this.cr_krt_kart_no.DataPropertyName = "cr_krt_kart_no";
            this.cr_krt_kart_no.HeaderText = "cr_krt_kart_no";
            this.cr_krt_kart_no.Name = "cr_krt_kart_no";
            this.cr_krt_kart_no.Visible = false;
            // 
            // cr_krt_fatura_shr_id
            // 
            this.cr_krt_fatura_shr_id.DataPropertyName = "cr_krt_fatura_shr_id";
            this.cr_krt_fatura_shr_id.HeaderText = "cr_krt_fatura_shr_id";
            this.cr_krt_fatura_shr_id.Name = "cr_krt_fatura_shr_id";
            this.cr_krt_fatura_shr_id.Visible = false;
            // 
            // cr_krt_tur
            // 
            this.cr_krt_tur.DataPropertyName = "cr_krt_tur";
            this.cr_krt_tur.HeaderText = "cr_krt_tur";
            this.cr_krt_tur.Name = "cr_krt_tur";
            this.cr_krt_tur.Visible = false;
            // 
            // frmMusteriSec
            // 
            this.AccessibleName = "MUSTERI_SECIM_EKRANI";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(888, 457);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.btnKlavye);
            this.Controls.Add(this.lblDolar);
            this.Controls.Add(this.lblEuro);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnAktar);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTnmId);
            this.Font = new System.Drawing.Font("Verdana", 8F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMusteriSec";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MÜÞTERÝ SEÇÝM EKRANI";
            this.Load += new System.EventHandler(this.frmMusteriSec_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cr_krt_tbl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sehirTbl)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteri)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAdi;
        private System.Windows.Forms.TextBox txtTelefon2;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtAraTel;
        private System.Windows.Forms.TextBox txtAraAd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvMusteri;
        private System.Windows.Forms.Button btnVazgec;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnKapat;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlCom;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.Label lblTnmId;
        private System.Data.DataSet dset;
        private System.Data.DataTable cr_krt_tbl;
        private System.Data.DataColumn dataColumn1;
        private System.Data.DataColumn dataColumn2;
        private System.Data.DataColumn dataColumn3;
        private System.Data.DataColumn dataColumn4;
        private System.Windows.Forms.TextBox txtAdres3;
        private System.Windows.Forms.TextBox txtAdres2;
        private System.Data.DataColumn dataColumn5;
        private System.Data.DataColumn dataColumn6;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtKartNo;
        private System.Windows.Forms.Label lblStIskonto;
        private System.Drawing.Printing.PrintDocument printDocument3;
        private System.Data.DataColumn dataColumn7;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtVergiNo;
        private System.Windows.Forms.TextBox txtVergiAd;
        private System.Data.DataColumn dataColumn8;
        private System.Data.DataColumn dataColumn9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Drawing.Printing.PrintDocument printDocument2;
        private System.Windows.Forms.TextBox txtKartNoGir;
        private System.Windows.Forms.Label label12;
        private System.Data.DataColumn dataColumn10;
        public System.Windows.Forms.Button btnAdisyon;
        private System.Windows.Forms.Label lblEuro;
        private System.Windows.Forms.Label lblDolar;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmbSehir;
        private System.Data.DataTable sehirTbl;
        private System.Data.DataColumn dataColumn11;
        private System.Data.DataColumn dataColumn12;
        private System.Data.SqlClient.SqlDataAdapter adapte;
        private System.Data.DataColumn dataColumn13;
        public System.Windows.Forms.Button btnAktar;
        private System.Windows.Forms.Button btnKlavye;
        private System.Windows.Forms.Button btnSehirEkle;
        public System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.ComboBox cbotur;
        private System.Windows.Forms.Label label14;
        private System.Data.DataColumn dataColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn crkrtidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn crkrtunvanDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn crkrttelefonno1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn crkrtfaturaadres1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cr_krt_faturaadres2;
        private System.Windows.Forms.DataGridViewTextBoxColumn cr_krt_faturaadres3;
        private System.Windows.Forms.DataGridViewTextBoxColumn cr_krt_adisyon_iskonto;
        private System.Windows.Forms.DataGridViewTextBoxColumn cr_krt_faturavergidaire;
        private System.Windows.Forms.DataGridViewTextBoxColumn cr_krt_faturavergino;
        private System.Windows.Forms.DataGridViewTextBoxColumn cr_krt_kart_no;
        private System.Windows.Forms.DataGridViewTextBoxColumn cr_krt_fatura_shr_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cr_krt_tur;
    }
}