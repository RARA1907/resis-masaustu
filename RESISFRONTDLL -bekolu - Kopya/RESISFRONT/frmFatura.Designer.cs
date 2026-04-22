namespace RESISFRONT
{
    partial class frmFatura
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFatura));
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnYazdir = new System.Windows.Forms.Button();
            this.lblMusteriId = new System.Windows.Forms.Label();
            this.btnMusteriSec = new System.Windows.Forms.Button();
            this.txtMusteriAd = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtAdres3 = new System.Windows.Forms.TextBox();
            this.txtAdres2 = new System.Windows.Forms.TextBox();
            this.txtVNo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtVDaire = new System.Windows.Forms.TextBox();
            this.txtSehir = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtAdres1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.listMasaUrun = new System.Windows.Forms.ListView();
            this.columnID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnKOD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnAD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMIKTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnBIRIM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnFIYAT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTUTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTIP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnDURUM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnURUNID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnKATEGORI = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnKDV = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnBIRIMID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnFYTBRMID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnFYTBRM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnKDVDURUM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.dataSet1 = new System.Data.DataSet();
            this.ftr_sahip_tbl = new System.Data.DataTable();
            this.dataColumn1 = new System.Data.DataColumn();
            this.dataColumn2 = new System.Data.DataColumn();
            this.kdv_tbl = new System.Data.DataTable();
            this.dataColumn3 = new System.Data.DataColumn();
            this.dataColumn4 = new System.Data.DataColumn();
            this.dataColumn5 = new System.Data.DataColumn();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.dtpSaat = new System.Windows.Forms.DateTimePicker();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.pDoc = new System.Drawing.Printing.PrintDocument();
            this.gerekli = new System.Data.DataView();
            this.fatura_alt = new System.Data.DataTable();
            this.dataColumn93 = new System.Data.DataColumn();
            this.dataColumn94 = new System.Data.DataColumn();
            this.dataColumn95 = new System.Data.DataColumn();
            this.dataColumn96 = new System.Data.DataColumn();
            this.dataColumn97 = new System.Data.DataColumn();
            this.dataColumn98 = new System.Data.DataColumn();
            this.dataColumn99 = new System.Data.DataColumn();
            this.dataSet2 = new System.Data.DataSet();
            this.fatura_ust = new System.Data.DataTable();
            this.dataColumn100 = new System.Data.DataColumn();
            this.dataColumn101 = new System.Data.DataColumn();
            this.dataColumn102 = new System.Data.DataColumn();
            this.dataColumn103 = new System.Data.DataColumn();
            this.dataColumn104 = new System.Data.DataColumn();
            this.dataColumn105 = new System.Data.DataColumn();
            this.dataColumn106 = new System.Data.DataColumn();
            this.dataColumn107 = new System.Data.DataColumn();
            this.dataColumn136 = new System.Data.DataColumn();
            this.dataColumn142 = new System.Data.DataColumn();
            this.dataColumn143 = new System.Data.DataColumn();
            this.dataColumn144 = new System.Data.DataColumn();
            this.dataColumn145 = new System.Data.DataColumn();
            this.dsetCikti = new System.Data.DataSet();
            this.tblUst = new System.Data.DataTable();
            this.dataColumn52 = new System.Data.DataColumn();
            this.dataColumn57 = new System.Data.DataColumn();
            this.dataColumn58 = new System.Data.DataColumn();
            this.dataColumn59 = new System.Data.DataColumn();
            this.dataColumn60 = new System.Data.DataColumn();
            this.dataColumn61 = new System.Data.DataColumn();
            this.dataColumn62 = new System.Data.DataColumn();
            this.dataColumn63 = new System.Data.DataColumn();
            this.dataColumn64 = new System.Data.DataColumn();
            this.dataColumn65 = new System.Data.DataColumn();
            this.dataColumn66 = new System.Data.DataColumn();
            this.dataColumn67 = new System.Data.DataColumn();
            this.dataColumn72 = new System.Data.DataColumn();
            this.dataColumn73 = new System.Data.DataColumn();
            this.dataColumn74 = new System.Data.DataColumn();
            this.dataColumn75 = new System.Data.DataColumn();
            this.dataColumn76 = new System.Data.DataColumn();
            this.dataColumn77 = new System.Data.DataColumn();
            this.dataColumn78 = new System.Data.DataColumn();
            this.dataColumn79 = new System.Data.DataColumn();
            this.dataColumn137 = new System.Data.DataColumn();
            this.dataColumn138 = new System.Data.DataColumn();
            this.dataColumn139 = new System.Data.DataColumn();
            this.dataColumn140 = new System.Data.DataColumn();
            this.dataColumn141 = new System.Data.DataColumn();
            this.tblAlt = new System.Data.DataTable();
            this.dataColumn68 = new System.Data.DataColumn();
            this.dataColumn69 = new System.Data.DataColumn();
            this.dataColumn70 = new System.Data.DataColumn();
            this.dataColumn71 = new System.Data.DataColumn();
            this.dataColumn80 = new System.Data.DataColumn();
            this.dataColumn81 = new System.Data.DataColumn();
            this.dataColumn82 = new System.Data.DataColumn();
            this.dataColumn83 = new System.Data.DataColumn();
            this.dataColumn85 = new System.Data.DataColumn();
            this.dataColumn86 = new System.Data.DataColumn();
            this.tblKur = new System.Data.DataTable();
            this.KurAd = new System.Data.DataColumn();
            this.dataColumn84 = new System.Data.DataColumn();
            this.pDialog = new System.Windows.Forms.PrintDialog();
            this.label9 = new System.Windows.Forms.Label();
            this.txtFaturaNo = new System.Windows.Forms.TextBox();
            this.cbofaturabaslik = new System.Windows.Forms.ComboBox();
            this.txtfaturatutar = new KompLibGulsah.ParaText();
            this.lstfatura = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnekle = new System.Windows.Forms.Button();
            this.btncikar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ftr_sahip_tbl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kdv_tbl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gerekli)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fatura_alt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fatura_ust)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsetCikti)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblUst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblAlt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblKur)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "CIKIS";
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCikis.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.LightGray;
            this.btnCikis.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnCikis.Location = new System.Drawing.Point(507, 547);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(127, 51);
            this.btnCikis.TabIndex = 31;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnYazdir
            // 
            this.btnYazdir.AccessibleName = "KAYDET_VE_YAZDIR";
            this.btnYazdir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnYazdir.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYazdir.ForeColor = System.Drawing.Color.LightGray;
            this.btnYazdir.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnYazdir.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnYazdir.Location = new System.Drawing.Point(301, 547);
            this.btnYazdir.Name = "btnYazdir";
            this.btnYazdir.Size = new System.Drawing.Size(189, 51);
            this.btnYazdir.TabIndex = 32;
            this.btnYazdir.Text = "KAYDET VE YAZDIR";
            this.btnYazdir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnYazdir.UseVisualStyleBackColor = false;
            this.btnYazdir.Click += new System.EventHandler(this.btnYazdir_Click);
            // 
            // lblMusteriId
            // 
            this.lblMusteriId.AutoSize = true;
            this.lblMusteriId.Location = new System.Drawing.Point(466, 18);
            this.lblMusteriId.Name = "lblMusteriId";
            this.lblMusteriId.Size = new System.Drawing.Size(0, 16);
            this.lblMusteriId.TabIndex = 61;
            this.lblMusteriId.Visible = false;
            // 
            // btnMusteriSec
            // 
            this.btnMusteriSec.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            this.btnMusteriSec.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMusteriSec.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriSec.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMusteriSec.Location = new System.Drawing.Point(551, 17);
            this.btnMusteriSec.Name = "btnMusteriSec";
            this.btnMusteriSec.Size = new System.Drawing.Size(48, 30);
            this.btnMusteriSec.TabIndex = 60;
            this.btnMusteriSec.Text = "?+";
            this.btnMusteriSec.Click += new System.EventHandler(this.btnMusteriSec_Click);
            // 
            // txtMusteriAd
            // 
            this.txtMusteriAd.BackColor = System.Drawing.Color.White;
            this.txtMusteriAd.Location = new System.Drawing.Point(102, 21);
            this.txtMusteriAd.Name = "txtMusteriAd";
            this.txtMusteriAd.ReadOnly = true;
            this.txtMusteriAd.Size = new System.Drawing.Size(445, 23);
            this.txtMusteriAd.TabIndex = 59;
            // 
            // label1
            // 
            this.label1.AccessibleName = "MUSTERI";
            this.label1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(19, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 23);
            this.label1.TabIndex = 62;
            this.label1.Text = "MÜŞTERİ";
            // 
            // groupBox1
            // 
            this.groupBox1.AccessibleName = "MUSTERI_SECINIZ";
            this.groupBox1.Controls.Add(this.txtAdres3);
            this.groupBox1.Controls.Add(this.txtAdres2);
            this.groupBox1.Controls.Add(this.txtVNo);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtVDaire);
            this.groupBox1.Controls.Add(this.txtSehir);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtAdres1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtMusteriAd);
            this.groupBox1.Controls.Add(this.btnMusteriSec);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lblMusteriId);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(14, 81);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(621, 180);
            this.groupBox1.TabIndex = 63;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "MÜŞTERİ SEÇİNİZ";
            // 
            // txtAdres3
            // 
            this.txtAdres3.BackColor = System.Drawing.Color.White;
            this.txtAdres3.Location = new System.Drawing.Point(102, 94);
            this.txtAdres3.Name = "txtAdres3";
            this.txtAdres3.ReadOnly = true;
            this.txtAdres3.Size = new System.Drawing.Size(497, 23);
            this.txtAdres3.TabIndex = 72;
            // 
            // txtAdres2
            // 
            this.txtAdres2.BackColor = System.Drawing.Color.White;
            this.txtAdres2.Location = new System.Drawing.Point(102, 71);
            this.txtAdres2.Name = "txtAdres2";
            this.txtAdres2.ReadOnly = true;
            this.txtAdres2.Size = new System.Drawing.Size(497, 23);
            this.txtAdres2.TabIndex = 71;
            // 
            // txtVNo
            // 
            this.txtVNo.BackColor = System.Drawing.Color.White;
            this.txtVNo.Location = new System.Drawing.Point(416, 147);
            this.txtVNo.Name = "txtVNo";
            this.txtVNo.ReadOnly = true;
            this.txtVNo.Size = new System.Drawing.Size(183, 23);
            this.txtVNo.TabIndex = 70;
            // 
            // label7
            // 
            this.label7.AccessibleName = "VERGI_NUMARASI";
            this.label7.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(325, 144);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 32);
            this.label7.TabIndex = 69;
            this.label7.Text = "VERGİ NUMARASI";
            // 
            // txtVDaire
            // 
            this.txtVDaire.BackColor = System.Drawing.Color.White;
            this.txtVDaire.Location = new System.Drawing.Point(102, 147);
            this.txtVDaire.Name = "txtVDaire";
            this.txtVDaire.ReadOnly = true;
            this.txtVDaire.Size = new System.Drawing.Size(217, 23);
            this.txtVDaire.TabIndex = 68;
            // 
            // txtSehir
            // 
            this.txtSehir.BackColor = System.Drawing.Color.White;
            this.txtSehir.Location = new System.Drawing.Point(102, 121);
            this.txtSehir.Name = "txtSehir";
            this.txtSehir.ReadOnly = true;
            this.txtSehir.Size = new System.Drawing.Size(497, 23);
            this.txtSehir.TabIndex = 67;
            // 
            // label6
            // 
            this.label6.AccessibleName = "VERGI_DAIRESI";
            this.label6.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(19, 141);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 34);
            this.label6.TabIndex = 66;
            this.label6.Text = "VERGİ DAİRESİ";
            // 
            // label5
            // 
            this.label5.AccessibleName = "SEHIR";
            this.label5.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(19, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 23);
            this.label5.TabIndex = 65;
            this.label5.Text = "ŞEHİR";
            // 
            // txtAdres1
            // 
            this.txtAdres1.BackColor = System.Drawing.Color.White;
            this.txtAdres1.Location = new System.Drawing.Point(102, 48);
            this.txtAdres1.Name = "txtAdres1";
            this.txtAdres1.ReadOnly = true;
            this.txtAdres1.Size = new System.Drawing.Size(497, 23);
            this.txtAdres1.TabIndex = 64;
            // 
            // label4
            // 
            this.label4.AccessibleName = "ADRES";
            this.label4.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(19, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(79, 23);
            this.label4.TabIndex = 63;
            this.label4.Text = "ADRES";
            // 
            // groupBox2
            // 
            this.groupBox2.AccessibleName = "URUNLER";
            this.groupBox2.Controls.Add(this.listMasaUrun);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(14, 267);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(620, 212);
            this.groupBox2.TabIndex = 64;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ÜRÜNLER";
            // 
            // listMasaUrun
            // 
            this.listMasaUrun.BackColor = System.Drawing.Color.White;
            this.listMasaUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMasaUrun.CheckBoxes = true;
            this.listMasaUrun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnKOD,
            this.columnAD,
            this.columnMIKTAR,
            this.columnBIRIM,
            this.columnFIYAT,
            this.columnTUTAR,
            this.columnTIP,
            this.columnDURUM,
            this.columnURUNID,
            this.columnKATEGORI,
            this.columnKDV,
            this.columnBIRIMID,
            this.columnFYTBRMID,
            this.columnFYTBRM,
            this.columnKDVDURUM});
            this.listMasaUrun.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listMasaUrun.FullRowSelect = true;
            this.listMasaUrun.GridLines = true;
            this.listMasaUrun.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMasaUrun.HideSelection = false;
            this.listMasaUrun.Location = new System.Drawing.Point(22, 22);
            this.listMasaUrun.Name = "listMasaUrun";
            this.listMasaUrun.Size = new System.Drawing.Size(577, 176);
            this.listMasaUrun.TabIndex = 29;
            this.listMasaUrun.UseCompatibleStateImageBehavior = false;
            this.listMasaUrun.View = System.Windows.Forms.View.Details;
            // 
            // columnID
            // 
            this.columnID.Text = "id";
            this.columnID.Width = 0;
            // 
            // columnKOD
            // 
            this.columnKOD.Tag = "URUN_KODU";
            this.columnKOD.Text = "ÜRÜN KODU";
            this.columnKOD.Width = 100;
            // 
            // columnAD
            // 
            this.columnAD.Tag = "URUN_ADI";
            this.columnAD.Text = "ÜRÜN ADI";
            this.columnAD.Width = 150;
            // 
            // columnMIKTAR
            // 
            this.columnMIKTAR.Tag = "MIKTAR";
            this.columnMIKTAR.Text = "MİKTAR";
            this.columnMIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnMIKTAR.Width = 70;
            // 
            // columnBIRIM
            // 
            this.columnBIRIM.Tag = "BIRIM";
            this.columnBIRIM.Text = "BİRİM";
            this.columnBIRIM.Width = 80;
            // 
            // columnFIYAT
            // 
            this.columnFIYAT.Tag = "FIYAT";
            this.columnFIYAT.Text = "FİYAT";
            this.columnFIYAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnFIYAT.Width = 70;
            // 
            // columnTUTAR
            // 
            this.columnTUTAR.Tag = "TUTAR";
            this.columnTUTAR.Text = "TUTAR";
            this.columnTUTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnTUTAR.Width = 80;
            // 
            // columnTIP
            // 
            this.columnTIP.Text = "TİP";
            this.columnTIP.Width = 0;
            // 
            // columnDURUM
            // 
            this.columnDURUM.Text = "DURUM";
            this.columnDURUM.Width = 0;
            // 
            // columnURUNID
            // 
            this.columnURUNID.Text = "KOD";
            this.columnURUNID.Width = 0;
            // 
            // columnKATEGORI
            // 
            this.columnKATEGORI.Text = "KATEGORI";
            this.columnKATEGORI.Width = 0;
            // 
            // columnKDV
            // 
            this.columnKDV.Text = "KDV";
            this.columnKDV.Width = 0;
            // 
            // columnBIRIMID
            // 
            this.columnBIRIMID.Width = 0;
            // 
            // columnFYTBRMID
            // 
            this.columnFYTBRMID.Width = 0;
            // 
            // columnFYTBRM
            // 
            this.columnFYTBRM.Width = 0;
            // 
            // columnKDVDURUM
            // 
            this.columnKDVDURUM.Width = 0;
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "NewDataSet";
            this.dataSet1.Tables.AddRange(new System.Data.DataTable[] {
            this.ftr_sahip_tbl,
            this.kdv_tbl});
            // 
            // ftr_sahip_tbl
            // 
            this.ftr_sahip_tbl.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2});
            this.ftr_sahip_tbl.TableName = "ftr_sahip_tbl";
            // 
            // dataColumn1
            // 
            this.dataColumn1.ColumnName = "ftr_harf";
            // 
            // dataColumn2
            // 
            this.dataColumn2.ColumnName = "ftr_no";
            // 
            // kdv_tbl
            // 
            this.kdv_tbl.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn3,
            this.dataColumn4,
            this.dataColumn5});
            this.kdv_tbl.TableName = "kdv_tbl";
            // 
            // dataColumn3
            // 
            this.dataColumn3.ColumnName = "kdv_oran";
            // 
            // dataColumn4
            // 
            this.dataColumn4.ColumnName = "kdv_tutar";
            // 
            // dataColumn5
            // 
            this.dataColumn5.ColumnName = "grup_kdv";
            // 
            // sqlCon
            // 
            this.sqlCon.FireInfoMessageEventOnUserErrors = false;
            // 
            // sqlCmd
            // 
            this.sqlCmd.Connection = this.sqlCon;
            // 
            // sqlAdp
            // 
            this.sqlAdp.DeleteCommand = this.sqlDeleteCommand1;
            this.sqlAdp.InsertCommand = this.sqlInsertCommand1;
            this.sqlAdp.SelectCommand = this.sqlCmd;
            this.sqlAdp.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // label2
            // 
            this.label2.AccessibleName = "TARIH";
            this.label2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(35, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 23);
            this.label2.TabIndex = 65;
            this.label2.Text = "TARİH";
            // 
            // label3
            // 
            this.label3.AccessibleName = "SAAT";
            this.label3.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(386, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 23);
            this.label3.TabIndex = 66;
            this.label3.Text = "SAAT";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpTarih.Location = new System.Drawing.Point(116, 7);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(254, 22);
            this.dtpTarih.TabIndex = 67;
            // 
            // dtpSaat
            // 
            this.dtpSaat.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpSaat.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpSaat.Location = new System.Drawing.Point(442, 7);
            this.dtpSaat.Name = "dtpSaat";
            this.dtpSaat.ShowUpDown = true;
            this.dtpSaat.Size = new System.Drawing.Size(101, 22);
            this.dtpSaat.TabIndex = 68;
            // 
            // txtAciklama
            // 
            this.txtAciklama.BackColor = System.Drawing.Color.White;
            this.txtAciklama.Location = new System.Drawing.Point(123, 495);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(901, 37);
            this.txtAciklama.TabIndex = 70;
            // 
            // label8
            // 
            this.label8.AccessibleName = "ACIKLAMA";
            this.label8.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(7, 495);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 23);
            this.label8.TabIndex = 69;
            this.label8.Text = "AÇIKLAMA";
            // 
            // pDoc
            // 
            this.pDoc.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.pDoc_PrintPage);
            // 
            // gerekli
            // 
            this.gerekli.Table = this.fatura_alt;
            // 
            // fatura_alt
            // 
            this.fatura_alt.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn93,
            this.dataColumn94,
            this.dataColumn95,
            this.dataColumn96,
            this.dataColumn97,
            this.dataColumn98,
            this.dataColumn99});
            this.fatura_alt.TableName = "fatura_alt";
            // 
            // dataColumn93
            // 
            this.dataColumn93.ColumnName = "alt_id";
            // 
            // dataColumn94
            // 
            this.dataColumn94.ColumnName = "ust_id";
            // 
            // dataColumn95
            // 
            this.dataColumn95.ColumnName = "alan_adi";
            // 
            // dataColumn96
            // 
            this.dataColumn96.ColumnName = "x";
            // 
            // dataColumn97
            // 
            this.dataColumn97.ColumnName = "y";
            // 
            // dataColumn98
            // 
            this.dataColumn98.ColumnName = "w";
            // 
            // dataColumn99
            // 
            this.dataColumn99.ColumnName = "h";
            // 
            // dataSet2
            // 
            this.dataSet2.DataSetName = "NewDataSet";
            this.dataSet2.Locale = new System.Globalization.CultureInfo("tr-TR");
            this.dataSet2.Tables.AddRange(new System.Data.DataTable[] {
            this.fatura_ust,
            this.fatura_alt});
            // 
            // fatura_ust
            // 
            this.fatura_ust.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn100,
            this.dataColumn101,
            this.dataColumn102,
            this.dataColumn103,
            this.dataColumn104,
            this.dataColumn105,
            this.dataColumn106,
            this.dataColumn107,
            this.dataColumn136,
            this.dataColumn142,
            this.dataColumn143,
            this.dataColumn144,
            this.dataColumn145});
            this.fatura_ust.TableName = "fatura_ust";
            // 
            // dataColumn100
            // 
            this.dataColumn100.ColumnName = "id";
            // 
            // dataColumn101
            // 
            this.dataColumn101.ColumnName = "tasarim_adi";
            // 
            // dataColumn102
            // 
            this.dataColumn102.ColumnName = "kullanici_id";
            // 
            // dataColumn103
            // 
            this.dataColumn103.ColumnName = "resim_adresi";
            // 
            // dataColumn104
            // 
            this.dataColumn104.ColumnName = "faturaw";
            // 
            // dataColumn105
            // 
            this.dataColumn105.ColumnName = "faturah";
            // 
            // dataColumn106
            // 
            this.dataColumn106.ColumnName = "yazitipi";
            // 
            // dataColumn107
            // 
            this.dataColumn107.ColumnName = "boyutu";
            // 
            // dataColumn136
            // 
            this.dataColumn136.ColumnName = "kagitadi";
            // 
            // dataColumn142
            // 
            this.dataColumn142.ColumnName = "dikOtele";
            // 
            // dataColumn143
            // 
            this.dataColumn143.ColumnName = "yatOtele";
            // 
            // dataColumn144
            // 
            this.dataColumn144.ColumnName = "haneF";
            // 
            // dataColumn145
            // 
            this.dataColumn145.ColumnName = "haneM";
            // 
            // dsetCikti
            // 
            this.dsetCikti.DataSetName = "NewDataSet";
            this.dsetCikti.Locale = new System.Globalization.CultureInfo("tr-TR");
            this.dsetCikti.Tables.AddRange(new System.Data.DataTable[] {
            this.tblUst,
            this.tblAlt,
            this.tblKur});
            // 
            // tblUst
            // 
            this.tblUst.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn52,
            this.dataColumn57,
            this.dataColumn58,
            this.dataColumn59,
            this.dataColumn60,
            this.dataColumn61,
            this.dataColumn62,
            this.dataColumn63,
            this.dataColumn64,
            this.dataColumn65,
            this.dataColumn66,
            this.dataColumn67,
            this.dataColumn72,
            this.dataColumn73,
            this.dataColumn74,
            this.dataColumn75,
            this.dataColumn76,
            this.dataColumn77,
            this.dataColumn78,
            this.dataColumn79,
            this.dataColumn137,
            this.dataColumn138,
            this.dataColumn139,
            this.dataColumn140,
            this.dataColumn141});
            this.tblUst.TableName = "tblUst";
            // 
            // dataColumn52
            // 
            this.dataColumn52.ColumnName = "Unvan";
            this.dataColumn52.DefaultValue = "";
            // 
            // dataColumn57
            // 
            this.dataColumn57.ColumnName = "Ta1";
            this.dataColumn57.DefaultValue = "";
            // 
            // dataColumn58
            // 
            this.dataColumn58.ColumnName = "Ta2";
            this.dataColumn58.DefaultValue = "";
            // 
            // dataColumn59
            // 
            this.dataColumn59.ColumnName = "Ta3";
            this.dataColumn59.DefaultValue = "";
            // 
            // dataColumn60
            // 
            this.dataColumn60.ColumnName = "TSehir";
            this.dataColumn60.DefaultValue = "";
            // 
            // dataColumn61
            // 
            this.dataColumn61.ColumnName = "Vd";
            this.dataColumn61.DefaultValue = "";
            // 
            // dataColumn62
            // 
            this.dataColumn62.ColumnName = "Vno";
            this.dataColumn62.DefaultValue = "";
            // 
            // dataColumn63
            // 
            this.dataColumn63.ColumnName = "Dtarih";
            // 
            // dataColumn64
            // 
            this.dataColumn64.ColumnName = "Starih";
            // 
            // dataColumn65
            // 
            this.dataColumn65.ColumnName = "MHarf";
            this.dataColumn65.DefaultValue = "";
            // 
            // dataColumn66
            // 
            this.dataColumn66.ColumnName = "MNo";
            this.dataColumn66.DefaultValue = "";
            // 
            // dataColumn67
            // 
            this.dataColumn67.ColumnName = "EvrakNo";
            this.dataColumn67.DefaultValue = "";
            // 
            // dataColumn72
            // 
            this.dataColumn72.ColumnName = "IrsMHNo";
            this.dataColumn72.DefaultValue = "";
            // 
            // dataColumn73
            // 
            this.dataColumn73.ColumnName = "AraTop";
            this.dataColumn73.DefaultValue = "";
            // 
            // dataColumn74
            // 
            this.dataColumn74.ColumnName = "GenelIskYuzde";
            // 
            // dataColumn75
            // 
            this.dataColumn75.ColumnName = "GenelIskTut";
            this.dataColumn75.DefaultValue = "";
            // 
            // dataColumn76
            // 
            this.dataColumn76.ColumnName = "KdvYuzde";
            this.dataColumn76.DefaultValue = "";
            // 
            // dataColumn77
            // 
            this.dataColumn77.ColumnName = "KdvTut";
            this.dataColumn77.DefaultValue = "";
            // 
            // dataColumn78
            // 
            this.dataColumn78.ColumnName = "GenelTop";
            this.dataColumn78.DefaultValue = "";
            // 
            // dataColumn79
            // 
            this.dataColumn79.ColumnName = "Yaziyla";
            this.dataColumn79.DefaultValue = "";
            // 
            // dataColumn137
            // 
            this.dataColumn137.ColumnName = "faturaSaat";
            // 
            // dataColumn138
            // 
            this.dataColumn138.ColumnName = "irsTarih";
            // 
            // dataColumn139
            // 
            this.dataColumn139.ColumnName = "urunBitis";
            // 
            // dataColumn140
            // 
            this.dataColumn140.ColumnName = "aciklama";
            // 
            // dataColumn141
            // 
            this.dataColumn141.ColumnName = "vadeTarih";
            // 
            // tblAlt
            // 
            this.tblAlt.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn68,
            this.dataColumn69,
            this.dataColumn70,
            this.dataColumn71,
            this.dataColumn80,
            this.dataColumn81,
            this.dataColumn82,
            this.dataColumn83,
            this.dataColumn85,
            this.dataColumn86});
            this.tblAlt.TableName = "tblAlt";
            // 
            // dataColumn68
            // 
            this.dataColumn68.ColumnName = "Kod";
            this.dataColumn68.DefaultValue = "";
            // 
            // dataColumn69
            // 
            this.dataColumn69.ColumnName = "Ad";
            this.dataColumn69.DefaultValue = "";
            // 
            // dataColumn70
            // 
            this.dataColumn70.ColumnName = "Miktar";
            this.dataColumn70.DefaultValue = "";
            // 
            // dataColumn71
            // 
            this.dataColumn71.ColumnName = "Birim";
            this.dataColumn71.DefaultValue = "";
            // 
            // dataColumn80
            // 
            this.dataColumn80.ColumnName = "Kdv";
            this.dataColumn80.DefaultValue = "";
            // 
            // dataColumn81
            // 
            this.dataColumn81.ColumnName = "Fiyat";
            this.dataColumn81.DefaultValue = "";
            // 
            // dataColumn82
            // 
            this.dataColumn82.ColumnName = "Tutar";
            this.dataColumn82.DefaultValue = "";
            // 
            // dataColumn83
            // 
            this.dataColumn83.ColumnName = "I1";
            this.dataColumn83.DefaultValue = "";
            // 
            // dataColumn85
            // 
            this.dataColumn85.ColumnName = "I2";
            this.dataColumn85.DefaultValue = "";
            // 
            // dataColumn86
            // 
            this.dataColumn86.ColumnName = "I3";
            this.dataColumn86.DefaultValue = "";
            // 
            // tblKur
            // 
            this.tblKur.Columns.AddRange(new System.Data.DataColumn[] {
            this.KurAd,
            this.dataColumn84});
            this.tblKur.TableName = "tblKur";
            // 
            // KurAd
            // 
            this.KurAd.ColumnName = "KurAd";
            this.KurAd.DefaultValue = "";
            // 
            // dataColumn84
            // 
            this.dataColumn84.ColumnName = "KurTut";
            this.dataColumn84.DefaultValue = "";
            // 
            // pDialog
            // 
            this.pDialog.Document = this.pDoc;
            this.pDialog.UseEXDialog = true;
            // 
            // label9
            // 
            this.label9.AccessibleName = "FATURA NO";
            this.label9.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.Location = new System.Drawing.Point(145, 44);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(219, 23);
            this.label9.TabIndex = 71;
            this.label9.Text = "FATURA NO";
            // 
            // txtFaturaNo
            // 
            this.txtFaturaNo.BackColor = System.Drawing.Color.White;
            this.txtFaturaNo.Location = new System.Drawing.Point(236, 43);
            this.txtFaturaNo.Name = "txtFaturaNo";
            this.txtFaturaNo.Size = new System.Drawing.Size(217, 21);
            this.txtFaturaNo.TabIndex = 72;
            this.txtFaturaNo.TextChanged += new System.EventHandler(this.txtFaturaNo_TextChanged);
            // 
            // cbofaturabaslik
            // 
            this.cbofaturabaslik.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cbofaturabaslik.FormattingEnabled = true;
            this.cbofaturabaslik.Location = new System.Drawing.Point(765, 108);
            this.cbofaturabaslik.Name = "cbofaturabaslik";
            this.cbofaturabaslik.Size = new System.Drawing.Size(259, 33);
            this.cbofaturabaslik.TabIndex = 73;
            this.cbofaturabaslik.SelectedIndexChanged += new System.EventHandler(this.cbofaturabaslik_SelectedIndexChanged);
            // 
            // txtfaturatutar
            // 
            this.txtfaturatutar.ArkaRenk = System.Drawing.Color.White;
            this.txtfaturatutar.Cercevesi = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtfaturatutar.DecimalSay = 2;
            this.txtfaturatutar.Deger = "0";
            this.txtfaturatutar.Fontu = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtfaturatutar.Location = new System.Drawing.Point(765, 154);
            this.txtfaturatutar.MaxLength = 32767;
            this.txtfaturatutar.Name = "txtfaturatutar";
            this.txtfaturatutar.ReadOnly = false;
            this.txtfaturatutar.Size = new System.Drawing.Size(136, 21);
            this.txtfaturatutar.TabIndex = 74;
            this.txtfaturatutar.YazıRenk = System.Drawing.SystemColors.WindowText;
            // 
            // lstfatura
            // 
            this.lstfatura.BackColor = System.Drawing.Color.White;
            this.lstfatura.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstfatura.CheckBoxes = true;
            this.lstfatura.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.lstfatura.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstfatura.FullRowSelect = true;
            this.lstfatura.GridLines = true;
            this.lstfatura.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lstfatura.HideSelection = false;
            this.lstfatura.Location = new System.Drawing.Point(640, 289);
            this.lstfatura.Name = "lstfatura";
            this.lstfatura.Size = new System.Drawing.Size(384, 176);
            this.lstfatura.TabIndex = 75;
            this.lstfatura.UseCompatibleStateImageBehavior = false;
            this.lstfatura.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "id";
            this.columnHeader1.Width = 0;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Tag = "URUN_KODU";
            this.columnHeader2.Text = "Fatura Başlık";
            this.columnHeader2.Width = 227;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Tag = "URUN_ADI";
            this.columnHeader3.Text = "Fatura Tutar";
            this.columnHeader3.Width = 150;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "stkid";
            this.columnHeader4.Width = 0;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "kdvoran";
            this.columnHeader5.Width = 0;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "birimid";
            this.columnHeader6.Width = 0;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "faturabirimid";
            this.columnHeader7.Width = 0;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "depoid";
            this.columnHeader8.Width = 0;
            // 
            // label10
            // 
            this.label10.AccessibleName = "";
            this.label10.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(641, 108);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(110, 23);
            this.label10.TabIndex = 76;
            this.label10.Text = "Fatura Başlık";
            // 
            // label11
            // 
            this.label11.AccessibleName = "";
            this.label11.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.Location = new System.Drawing.Point(641, 155);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(110, 23);
            this.label11.TabIndex = 77;
            this.label11.Text = "Fatura Tutar";
            // 
            // btnekle
            // 
            this.btnekle.AccessibleName = "";
            this.btnekle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnekle.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnekle.ForeColor = System.Drawing.Color.LightGray;
            this.btnekle.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnekle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnekle.Location = new System.Drawing.Point(767, 200);
            this.btnekle.Name = "btnekle";
            this.btnekle.Size = new System.Drawing.Size(120, 51);
            this.btnekle.TabIndex = 78;
            this.btnekle.Text = "Ekle";
            this.btnekle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnekle.UseVisualStyleBackColor = false;
            this.btnekle.Click += new System.EventHandler(this.btnekle_Click);
            // 
            // btncikar
            // 
            this.btncikar.AccessibleName = "";
            this.btncikar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btncikar.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btncikar.ForeColor = System.Drawing.Color.LightGray;
            this.btncikar.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btncikar.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btncikar.Location = new System.Drawing.Point(890, 200);
            this.btncikar.Name = "btncikar";
            this.btncikar.Size = new System.Drawing.Size(120, 51);
            this.btncikar.TabIndex = 79;
            this.btncikar.Text = "Çıkar";
            this.btncikar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btncikar.UseVisualStyleBackColor = false;
            this.btncikar.Click += new System.EventHandler(this.btncikar_Click);
            // 
            // frmFatura
            // 
            this.AccessibleName = "FATURA";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1038, 610);
            this.Controls.Add(this.btncikar);
            this.Controls.Add(this.btnekle);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lstfatura);
            this.Controls.Add(this.txtfaturatutar);
            this.Controls.Add(this.cbofaturabaslik);
            this.Controls.Add(this.txtFaturaNo);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtpSaat);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnYazdir);
            this.Controls.Add(this.btnCikis);
            this.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmFatura";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FATURA";
            this.Load += new System.EventHandler(this.frmFatura_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ftr_sahip_tbl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kdv_tbl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gerekli)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fatura_alt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fatura_ust)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsetCikti)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblUst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblAlt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblKur)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnYazdir;
        private System.Windows.Forms.Label lblMusteriId;
        private System.Windows.Forms.Button btnMusteriSec;
        private System.Windows.Forms.TextBox txtMusteriAd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.DateTimePicker dtpSaat;
        private System.Windows.Forms.TextBox txtVNo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtVDaire;
        private System.Windows.Forms.TextBox txtSehir;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtAdres1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAciklama;
        private System.Windows.Forms.Label label8;
        private System.Drawing.Printing.PrintDocument pDoc;
        private System.Data.DataView gerekli;
        private System.Data.DataTable fatura_alt;
        private System.Data.DataColumn dataColumn93;
        private System.Data.DataColumn dataColumn94;
        private System.Data.DataColumn dataColumn95;
        private System.Data.DataColumn dataColumn96;
        private System.Data.DataColumn dataColumn97;
        private System.Data.DataColumn dataColumn98;
        private System.Data.DataColumn dataColumn99;
        private System.Data.DataSet dataSet2;
        private System.Data.DataTable fatura_ust;
        private System.Data.DataColumn dataColumn100;
        private System.Data.DataColumn dataColumn101;
        private System.Data.DataColumn dataColumn102;
        private System.Data.DataColumn dataColumn103;
        private System.Data.DataColumn dataColumn104;
        private System.Data.DataColumn dataColumn105;
        private System.Data.DataColumn dataColumn106;
        private System.Data.DataColumn dataColumn107;
        private System.Data.DataColumn dataColumn136;
        private System.Data.DataColumn dataColumn142;
        private System.Data.DataColumn dataColumn143;
        private System.Data.DataColumn dataColumn144;
        private System.Data.DataColumn dataColumn145;
        private System.Data.DataSet dataSet1;
        private System.Data.DataTable ftr_sahip_tbl;
        private System.Data.DataColumn dataColumn1;
        private System.Data.DataColumn dataColumn2;
        private System.Data.DataSet dsetCikti;
        private System.Data.DataTable tblUst;
        private System.Data.DataColumn dataColumn52;
        private System.Data.DataColumn dataColumn57;
        private System.Data.DataColumn dataColumn58;
        private System.Data.DataColumn dataColumn59;
        private System.Data.DataColumn dataColumn60;
        private System.Data.DataColumn dataColumn61;
        private System.Data.DataColumn dataColumn62;
        private System.Data.DataColumn dataColumn63;
        private System.Data.DataColumn dataColumn64;
        private System.Data.DataColumn dataColumn65;
        private System.Data.DataColumn dataColumn66;
        private System.Data.DataColumn dataColumn67;
        private System.Data.DataColumn dataColumn72;
        private System.Data.DataColumn dataColumn73;
        private System.Data.DataColumn dataColumn74;
        private System.Data.DataColumn dataColumn75;
        private System.Data.DataColumn dataColumn76;
        private System.Data.DataColumn dataColumn77;
        private System.Data.DataColumn dataColumn78;
        private System.Data.DataColumn dataColumn79;
        private System.Data.DataColumn dataColumn137;
        private System.Data.DataColumn dataColumn138;
        private System.Data.DataColumn dataColumn139;
        private System.Data.DataColumn dataColumn140;
        private System.Data.DataColumn dataColumn141;
        private System.Data.DataTable tblAlt;
        private System.Data.DataColumn dataColumn68;
        private System.Data.DataColumn dataColumn69;
        private System.Data.DataColumn dataColumn70;
        private System.Data.DataColumn dataColumn71;
        private System.Data.DataColumn dataColumn80;
        private System.Data.DataColumn dataColumn81;
        private System.Data.DataColumn dataColumn82;
        private System.Data.DataColumn dataColumn83;
        private System.Data.DataColumn dataColumn85;
        private System.Data.DataColumn dataColumn86;
        private System.Data.DataTable tblKur;
        private System.Data.DataColumn KurAd;
        private System.Data.DataColumn dataColumn84;
        private System.Windows.Forms.TextBox txtAdres3;
        private System.Windows.Forms.TextBox txtAdres2;
        private System.Data.DataTable kdv_tbl;
        private System.Data.DataColumn dataColumn3;
        private System.Data.DataColumn dataColumn4;
        private System.Data.DataColumn dataColumn5;
        private System.Windows.Forms.PrintDialog pDialog;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtFaturaNo;
        private System.Windows.Forms.ListView listMasaUrun;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnKOD;
        private System.Windows.Forms.ColumnHeader columnAD;
        private System.Windows.Forms.ColumnHeader columnMIKTAR;
        private System.Windows.Forms.ColumnHeader columnBIRIM;
        private System.Windows.Forms.ColumnHeader columnFIYAT;
        private System.Windows.Forms.ColumnHeader columnTUTAR;
        private System.Windows.Forms.ColumnHeader columnTIP;
        private System.Windows.Forms.ColumnHeader columnDURUM;
        private System.Windows.Forms.ColumnHeader columnURUNID;
        private System.Windows.Forms.ColumnHeader columnKATEGORI;
        private System.Windows.Forms.ColumnHeader columnKDV;
        private System.Windows.Forms.ColumnHeader columnBIRIMID;
        private System.Windows.Forms.ColumnHeader columnFYTBRMID;
        private System.Windows.Forms.ColumnHeader columnFYTBRM;
        private System.Windows.Forms.ColumnHeader columnKDVDURUM;
        private System.Windows.Forms.ComboBox cbofaturabaslik;
        private KompLibGulsah.ParaText txtfaturatutar;
        private System.Windows.Forms.ListView lstfatura;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnekle;
        private System.Windows.Forms.Button btncikar;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
    }
}