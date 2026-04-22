namespace RESISFRONT
{
    partial class frmHizliSatis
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHizliSatis));
            this.pnListe = new System.Windows.Forms.Panel();
            this.pnAdet = new System.Windows.Forms.Panel();
            this.txtAdet = new System.Windows.Forms.TextBox();
            this.btnKapat = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.pnKlavye = new System.Windows.Forms.Panel();
            this.btnAdetSil = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btnDecimal = new System.Windows.Forms.Button();
            this.btnYeni = new System.Windows.Forms.Button();
            this.listUrun = new System.Windows.Forms.ListView();
            this.columnID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnAD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnPORSIYON = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMIKTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTUTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTIP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnDURUM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnURUNID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnKATEGORI = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMENU = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnYAZDIR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnExpand = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtBarkod = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbladsyon = new System.Windows.Forms.Label();
            this.txtElAdisyonNo = new System.Windows.Forms.TextBox();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.listTabak = new System.Windows.Forms.ListView();
            this.column_ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_AD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_MIKTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_TUTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_STK_ID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblEuroTutar = new System.Windows.Forms.Label();
            this.lblDolarTutar = new System.Windows.Forms.Label();
            this.lblTutar = new System.Windows.Forms.Label();
            this.txtSatisFiyat = new System.Windows.Forms.TextBox();
            this.pnUst = new System.Windows.Forms.Panel();
            this.pnlurun = new System.Windows.Forms.Panel();
            this.pnBilgi = new System.Windows.Forms.Panel();
            this.label21 = new System.Windows.Forms.Label();
            this.lblTarih = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.lblSaat = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblAdisyonNo = new System.Windows.Forms.Label();
            this.lblGarsonAd = new System.Windows.Forms.Label();
            this.lblAdsTutar = new System.Windows.Forms.Label();
            this.lblIndTutar = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tmSure = new System.Windows.Forms.Timer(this.components);
            this.pnOdemeKaynak = new System.Windows.Forms.Panel();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.cmbCek = new System.Windows.Forms.ComboBox();
            this.btnOdemeIptal = new System.Windows.Forms.Button();
            this.btnOdemeTamam = new System.Windows.Forms.Button();
            this.cmbBanka = new System.Windows.Forms.ComboBox();
            this.lblOdemeBaslik = new System.Windows.Forms.Label();
            this.pnElAdisyon = new System.Windows.Forms.Panel();
            this.btnElAdsNoKapat = new System.Windows.Forms.Button();
            this.txtElAdisyonNoGir = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.btnElAdsNoKaydet = new System.Windows.Forms.Button();
            this.btnASil = new System.Windows.Forms.Button();
            this.btnA0 = new System.Windows.Forms.Button();
            this.btnA9 = new System.Windows.Forms.Button();
            this.btnA8 = new System.Windows.Forms.Button();
            this.btnA7 = new System.Windows.Forms.Button();
            this.btnA6 = new System.Windows.Forms.Button();
            this.btnA5 = new System.Windows.Forms.Button();
            this.btnA4 = new System.Windows.Forms.Button();
            this.btnA3 = new System.Windows.Forms.Button();
            this.btnA2 = new System.Windows.Forms.Button();
            this.btnA1 = new System.Windows.Forms.Button();
            this.label22 = new System.Windows.Forms.Label();
            this.sqlCom = new System.Data.SqlClient.SqlCommand();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.lblMenu = new System.Windows.Forms.Label();
            this.pDocIade = new System.Drawing.Printing.PrintDocument();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.label29 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.printDocument2 = new System.Drawing.Printing.PrintDocument();
            this.btngider = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnHesapKapat = new System.Windows.Forms.Button();
            this.btnOdenmez = new System.Windows.Forms.Button();
            this.btnAcikHesap = new System.Windows.Forms.Button();
            this.btnCek = new System.Windows.Forms.Button();
            this.btnNakit = new System.Windows.Forms.Button();
            this.btnKredi = new System.Windows.Forms.Button();
            this.btnKalemSil = new System.Windows.Forms.Button();
            this.btnOzellik = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnGonder = new System.Windows.Forms.Button();
            this.btnIndirim = new System.Windows.Forms.Button();
            this.btnBirPor = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnMusteriEkrani = new System.Windows.Forms.Button();
            this.btnMusteri = new System.Windows.Forms.Button();
            this.btnIade = new System.Windows.Forms.Button();
            this.btnKategori = new System.Windows.Forms.Button();
            this.btnAdet = new System.Windows.Forms.Button();
            this.btnAdisyon = new System.Windows.Forms.Button();
            this.btnDublePor = new System.Windows.Forms.Button();
            this.btnBirBucukPor = new System.Windows.Forms.Button();
            this.btnYarimPor = new System.Windows.Forms.Button();
            this.btnArti = new System.Windows.Forms.Button();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.pctLogoResis = new System.Windows.Forms.PictureBox();
            this.button4 = new System.Windows.Forms.Button();
            this.pnAdet.SuspendLayout();
            this.pnKlavye.SuspendLayout();
            this.pnUst.SuspendLayout();
            this.pnBilgi.SuspendLayout();
            this.pnOdemeKaynak.SuspendLayout();
            this.pnElAdisyon.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogoResis)).BeginInit();
            this.SuspendLayout();
            // 
            // pnListe
            // 
            this.pnListe.AutoScroll = true;
            this.pnListe.BackColor = System.Drawing.Color.Azure;
            this.pnListe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnListe.Location = new System.Drawing.Point(0, 0);
            this.pnListe.Name = "pnListe";
            this.pnListe.Size = new System.Drawing.Size(504, 364);
            this.pnListe.TabIndex = 0;
            this.pnListe.Paint += new System.Windows.Forms.PaintEventHandler(this.pnListe_Paint);
            // 
            // pnAdet
            // 
            this.pnAdet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.pnAdet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnAdet.Controls.Add(this.txtAdet);
            this.pnAdet.Controls.Add(this.btnKapat);
            this.pnAdet.Controls.Add(this.label2);
            this.pnAdet.Controls.Add(this.pnKlavye);
            this.pnAdet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.pnAdet.Location = new System.Drawing.Point(629, 392);
            this.pnAdet.Name = "pnAdet";
            this.pnAdet.Size = new System.Drawing.Size(600, 430);
            this.pnAdet.TabIndex = 68;
            this.pnAdet.Visible = false;
            // 
            // txtAdet
            // 
            this.txtAdet.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdet.Location = new System.Drawing.Point(20, 156);
            this.txtAdet.Name = "txtAdet";
            this.txtAdet.Size = new System.Drawing.Size(240, 40);
            this.txtAdet.TabIndex = 15;
            this.txtAdet.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "KAPAT";
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(180)))));
            this.btnKapat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(100)))), ((int)(((byte)(155)))));
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(20, 352);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(240, 68);
            this.btnKapat.TabIndex = 14;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // label2
            // 
            this.label2.AccessibleName = "ADET";
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(99)))), ((int)(((byte)(177)))));
            this.label2.Location = new System.Drawing.Point(20, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(240, 46);
            this.label2.TabIndex = 1;
            this.label2.Text = "ADET";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnKlavye (dokunmatik 88x68, frmIadeAdet ile ayni)
            // 
            this.pnKlavye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.pnKlavye.Controls.Add(this.btnDecimal);
            this.pnKlavye.Controls.Add(this.btnAdetSil);
            this.pnKlavye.Controls.Add(this.btn0);
            this.pnKlavye.Controls.Add(this.btn9);
            this.pnKlavye.Controls.Add(this.btn8);
            this.pnKlavye.Controls.Add(this.btn7);
            this.pnKlavye.Controls.Add(this.btn6);
            this.pnKlavye.Controls.Add(this.btn5);
            this.pnKlavye.Controls.Add(this.btn4);
            this.pnKlavye.Controls.Add(this.btn3);
            this.pnKlavye.Controls.Add(this.btn2);
            this.pnKlavye.Controls.Add(this.btn1);
            this.pnKlavye.Location = new System.Drawing.Point(272, 8);
            this.pnKlavye.Name = "pnKlavye";
            this.pnKlavye.Size = new System.Drawing.Size(304, 322);
            this.pnKlavye.TabIndex = 0;
            // 
            // btnDecimal
            // 
            this.btnDecimal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(250)))), ((int)(((byte)(235)))));
            this.btnDecimal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(175)))), ((int)(((byte)(130)))));
            this.btnDecimal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDecimal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDecimal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(60)))), ((int)(((byte)(0)))));
            this.btnDecimal.Location = new System.Drawing.Point(104, 236);
            this.btnDecimal.Name = "btnDecimal";
            this.btnDecimal.Size = new System.Drawing.Size(88, 68);
            this.btnDecimal.TabIndex = 14;
            this.btnDecimal.Text = ".";
            this.btnDecimal.UseVisualStyleBackColor = false;
            this.btnDecimal.Click += new System.EventHandler(this.btnDecimal_Click);
            // 
            // btnAdetSil
            // 
            this.btnAdetSil.AccessibleName = "SIL";
            this.btnAdetSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(228)))), ((int)(((byte)(220)))));
            this.btnAdetSil.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(140)))), ((int)(((byte)(120)))));
            this.btnAdetSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdetSil.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdetSil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(40)))), ((int)(((byte)(30)))));
            this.btnAdetSil.Location = new System.Drawing.Point(200, 236);
            this.btnAdetSil.Name = "btnAdetSil";
            this.btnAdetSil.Size = new System.Drawing.Size(88, 68);
            this.btnAdetSil.TabIndex = 13;
            this.btnAdetSil.Text = "S\u0130L";
            this.btnAdetSil.UseVisualStyleBackColor = false;
            this.btnAdetSil.Click += new System.EventHandler(this.btnAdetSil_Click);
            // 
            // btn0
            // 
            this.btn0.BackColor = System.Drawing.Color.White;
            this.btn0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn0.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn0.Location = new System.Drawing.Point(8, 236);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(88, 68);
            this.btn0.TabIndex = 12;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = false;
            this.btn0.Click += new System.EventHandler(this.btn0_Click);
            // 
            // btn9
            // 
            this.btn9.BackColor = System.Drawing.Color.White;
            this.btn9.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn9.Location = new System.Drawing.Point(200, 160);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(88, 68);
            this.btn9.TabIndex = 11;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = false;
            this.btn9.Click += new System.EventHandler(this.btn9_Click);
            // 
            // btn8
            // 
            this.btn8.BackColor = System.Drawing.Color.White;
            this.btn8.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn8.Location = new System.Drawing.Point(104, 160);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(88, 68);
            this.btn8.TabIndex = 10;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = false;
            this.btn8.Click += new System.EventHandler(this.btn8_Click);
            // 
            // btn7
            // 
            this.btn7.BackColor = System.Drawing.Color.White;
            this.btn7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn7.Location = new System.Drawing.Point(8, 160);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(88, 68);
            this.btn7.TabIndex = 9;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = false;
            this.btn7.Click += new System.EventHandler(this.btn7_Click);
            // 
            // btn6
            // 
            this.btn6.BackColor = System.Drawing.Color.White;
            this.btn6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn6.Location = new System.Drawing.Point(200, 84);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(88, 68);
            this.btn6.TabIndex = 8;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = false;
            this.btn6.Click += new System.EventHandler(this.btn6_Click);
            // 
            // btn5
            // 
            this.btn5.BackColor = System.Drawing.Color.White;
            this.btn5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn5.Location = new System.Drawing.Point(104, 84);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(88, 68);
            this.btn5.TabIndex = 7;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = false;
            this.btn5.Click += new System.EventHandler(this.btn5_Click);
            // 
            // btn4
            // 
            this.btn4.BackColor = System.Drawing.Color.White;
            this.btn4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn4.Location = new System.Drawing.Point(8, 84);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(88, 68);
            this.btn4.TabIndex = 6;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = false;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // btn3
            // 
            this.btn3.BackColor = System.Drawing.Color.White;
            this.btn3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn3.Location = new System.Drawing.Point(200, 8);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(88, 68);
            this.btn3.TabIndex = 4;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = false;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // btn2
            // 
            this.btn2.BackColor = System.Drawing.Color.White;
            this.btn2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn2.Location = new System.Drawing.Point(104, 8);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(88, 68);
            this.btn2.TabIndex = 3;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = false;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // btn1
            // 
            this.btn1.BackColor = System.Drawing.Color.White;
            this.btn1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(180)))), ((int)(((byte)(200)))));
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btn1.Location = new System.Drawing.Point(8, 8);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(88, 68);
            this.btn1.TabIndex = 1;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = false;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // btnYeni
            // 
            this.btnYeni.AccessibleName = "YENI";
            this.btnYeni.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnYeni.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeni.ForeColor = System.Drawing.Color.LightGray;
            this.btnYeni.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnYeni.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnYeni.Location = new System.Drawing.Point(723, 739);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(95, 38);
            this.btnYeni.TabIndex = 37;
            this.btnYeni.Text = "YENİ";
            this.btnYeni.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnYeni.UseVisualStyleBackColor = false;
            this.btnYeni.Visible = false;
            // 
            // listUrun
            // 
            this.listUrun.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listUrun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnAD,
            this.columnPORSIYON,
            this.columnMIKTAR,
            this.columnTUTAR,
            this.columnTIP,
            this.columnDURUM,
            this.columnURUNID,
            this.columnKATEGORI,
            this.columnMENU,
            this.columnYAZDIR,
            this.columnExpand});
            this.listUrun.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listUrun.FullRowSelect = true;
            this.listUrun.GridLines = true;
            this.listUrun.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listUrun.HideSelection = false;
            this.listUrun.Location = new System.Drawing.Point(3, 403);
            this.listUrun.Name = "listUrun";
            this.listUrun.Size = new System.Drawing.Size(628, 389);
            this.listUrun.TabIndex = 28;
            this.listUrun.UseCompatibleStateImageBehavior = false;
            this.listUrun.View = System.Windows.Forms.View.Details;
            this.listUrun.SelectedIndexChanged += new System.EventHandler(this.listUrun_SelectedIndexChanged_1);
            this.listUrun.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listUrun_MouseDown);
            this.listUrun.Click += new System.EventHandler(this.listUrun_Click);
            this.listUrun.DoubleClick += new System.EventHandler(this.listUrun_DoubleClick);
            this.listUrun.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listUrun_KeyDown);
            this.listUrun.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.listUrun_KeyPress);
            // 
            // columnID
            // 
            this.columnID.Text = "id";
            this.columnID.Width = 0;
            // 
            // columnAD
            // 
            this.columnAD.Tag = "URUN_ADI";
            this.columnAD.Text = "ÜRÜN ADI";
            this.columnAD.Width = 313;
            // 
            // columnPORSIYON
            // 
            this.columnPORSIYON.Tag = "PORSIYON_KISALTMA";
            this.columnPORSIYON.Text = "PRS.";
            this.columnPORSIYON.Width = 73;
            // 
            // columnMIKTAR
            // 
            this.columnMIKTAR.Tag = "MIKTAR";
            this.columnMIKTAR.Text = "MİKTAR";
            this.columnMIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnMIKTAR.Width = 97;
            // 
            // columnTUTAR
            // 
            this.columnTUTAR.Tag = "TUTAR";
            this.columnTUTAR.Text = "ÜRÜN";
            this.columnTUTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnTUTAR.Width = 114;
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
            // columnMENU
            // 
            this.columnMENU.Width = 0;
            // 
            // columnYAZDIR
            // 
            this.columnYAZDIR.Width = 0;
            // 
            // columnExpand
            // 
            this.columnExpand.Text = "+";
            this.columnExpand.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnExpand.Width = 28;
            // 
            // txtBarkod
            // 
            this.txtBarkod.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtBarkod.Location = new System.Drawing.Point(634, 427);
            this.txtBarkod.Name = "txtBarkod";
            this.txtBarkod.Size = new System.Drawing.Size(132, 26);
            this.txtBarkod.TabIndex = 64;
            this.txtBarkod.TextChanged += new System.EventHandler(this.txtBarkod_TextChanged);
            this.txtBarkod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarkod_KeyDown);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(460, 374);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 23);
            this.label1.TabIndex = 65;
            this.label1.Text = "ÜRÜN BARKOD";
            // 
            // lbladsyon
            // 
            this.lbladsyon.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbladsyon.Location = new System.Drawing.Point(600, 374);
            this.lbladsyon.Name = "lbladsyon";
            this.lbladsyon.Size = new System.Drawing.Size(137, 23);
            this.lbladsyon.TabIndex = 67;
            this.lbladsyon.Text = "EL ADİSYON NO";
            // 
            // txtElAdisyonNo
            // 
            this.txtElAdisyonNo.BackColor = System.Drawing.Color.White;
            this.txtElAdisyonNo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtElAdisyonNo.Location = new System.Drawing.Point(776, 427);
            this.txtElAdisyonNo.Name = "txtElAdisyonNo";
            this.txtElAdisyonNo.ReadOnly = true;
            this.txtElAdisyonNo.Size = new System.Drawing.Size(129, 26);
            this.txtElAdisyonNo.TabIndex = 66;
            this.txtElAdisyonNo.DoubleClick += new System.EventHandler(this.txtElAdisyonNo_DoubleClick);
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
            // listTabak
            // 
            this.listTabak.BackColor = System.Drawing.Color.WhiteSmoke;
            this.listTabak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listTabak.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_ID,
            this.column_AD,
            this.column_MIKTAR,
            this.column_TUTAR,
            this.column_STK_ID});
            this.listTabak.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listTabak.FullRowSelect = true;
            this.listTabak.GridLines = true;
            this.listTabak.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listTabak.HideSelection = false;
            this.listTabak.Location = new System.Drawing.Point(0, 606);
            this.listTabak.Name = "listTabak";
            this.listTabak.Size = new System.Drawing.Size(456, 105);
            this.listTabak.TabIndex = 69;
            this.listTabak.UseCompatibleStateImageBehavior = false;
            this.listTabak.View = System.Windows.Forms.View.Details;
            this.listTabak.Click += new System.EventHandler(this.listTabak_Click);
            // 
            // column_ID
            // 
            this.column_ID.Text = "id";
            this.column_ID.Width = 0;
            // 
            // column_AD
            // 
            this.column_AD.Text = "ÜRÜN ADI";
            this.column_AD.Width = 200;
            // 
            // column_MIKTAR
            // 
            this.column_MIKTAR.Text = "MİKTAR";
            this.column_MIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.column_MIKTAR.Width = 90;
            // 
            // column_TUTAR
            // 
            this.column_TUTAR.Width = 0;
            // 
            // column_STK_ID
            // 
            this.column_STK_ID.Width = 0;
            // 
            // lblEuroTutar
            // 
            this.lblEuroTutar.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEuroTutar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEuroTutar.Location = new System.Drawing.Point(101, 327);
            this.lblEuroTutar.Name = "lblEuroTutar";
            this.lblEuroTutar.Size = new System.Drawing.Size(94, 28);
            this.lblEuroTutar.TabIndex = 63;
            this.lblEuroTutar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDolarTutar
            // 
            this.lblDolarTutar.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDolarTutar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDolarTutar.Location = new System.Drawing.Point(101, 290);
            this.lblDolarTutar.Name = "lblDolarTutar";
            this.lblDolarTutar.Size = new System.Drawing.Size(94, 30);
            this.lblDolarTutar.TabIndex = 62;
            this.lblDolarTutar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTutar
            // 
            this.lblTutar.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTutar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTutar.Location = new System.Drawing.Point(101, 253);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Size = new System.Drawing.Size(94, 28);
            this.lblTutar.TabIndex = 61;
            this.lblTutar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTutar.TextChanged += new System.EventHandler(this.lblTutar_TextChanged);
            // 
            // txtSatisFiyat
            // 
            this.txtSatisFiyat.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSatisFiyat.Location = new System.Drawing.Point(1054, 671);
            this.txtSatisFiyat.Name = "txtSatisFiyat";
            this.txtSatisFiyat.Size = new System.Drawing.Size(10, 26);
            this.txtSatisFiyat.TabIndex = 70;
            this.txtSatisFiyat.Visible = false;
            this.txtSatisFiyat.Click += new System.EventHandler(this.txtAd_Click);
            // 
            // pnUst
            // 
            this.pnUst.Controls.Add(this.pnlurun);
            this.pnUst.Controls.Add(this.pnBilgi);
            this.pnUst.Controls.Add(this.pnListe);
            this.pnUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnUst.Location = new System.Drawing.Point(0, 32);
            this.pnUst.Name = "pnUst";
            this.pnUst.Size = new System.Drawing.Size(1220, 371);
            this.pnUst.TabIndex = 72;
            // 
            // pnlurun
            // 
            this.pnlurun.AutoScroll = true;
            this.pnlurun.BackColor = System.Drawing.Color.Azure;
            this.pnlurun.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlurun.Location = new System.Drawing.Point(510, -1);
            this.pnlurun.Name = "pnlurun";
            this.pnlurun.Size = new System.Drawing.Size(504, 368);
            this.pnlurun.TabIndex = 72;
            // 
            // pnBilgi
            // 
            this.pnBilgi.AutoScroll = true;
            this.pnBilgi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnBilgi.Controls.Add(this.label21);
            this.pnBilgi.Controls.Add(this.lblTarih);
            this.pnBilgi.Controls.Add(this.label19);
            this.pnBilgi.Controls.Add(this.label18);
            this.pnBilgi.Controls.Add(this.label17);
            this.pnBilgi.Controls.Add(this.label16);
            this.pnBilgi.Controls.Add(this.lblSaat);
            this.pnBilgi.Controls.Add(this.label15);
            this.pnBilgi.Controls.Add(this.lblAdisyonNo);
            this.pnBilgi.Controls.Add(this.lblGarsonAd);
            this.pnBilgi.Controls.Add(this.lblAdsTutar);
            this.pnBilgi.Controls.Add(this.lblIndTutar);
            this.pnBilgi.Controls.Add(this.label14);
            this.pnBilgi.Controls.Add(this.label13);
            this.pnBilgi.Controls.Add(this.label12);
            this.pnBilgi.Controls.Add(this.label11);
            this.pnBilgi.Controls.Add(this.label10);
            this.pnBilgi.Controls.Add(this.label9);
            this.pnBilgi.Controls.Add(this.label8);
            this.pnBilgi.Controls.Add(this.label7);
            this.pnBilgi.Controls.Add(this.label6);
            this.pnBilgi.Controls.Add(this.label5);
            this.pnBilgi.Controls.Add(this.label20);
            this.pnBilgi.Controls.Add(this.label23);
            this.pnBilgi.Controls.Add(this.lblEuroTutar);
            this.pnBilgi.Controls.Add(this.label3);
            this.pnBilgi.Controls.Add(this.lblDolarTutar);
            this.pnBilgi.Controls.Add(this.label4);
            this.pnBilgi.Controls.Add(this.lblTutar);
            this.pnBilgi.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnBilgi.Location = new System.Drawing.Point(1018, 0);
            this.pnBilgi.Name = "pnBilgi";
            this.pnBilgi.Size = new System.Drawing.Size(202, 371);
            this.pnBilgi.TabIndex = 71;
            // 
            // label21
            // 
            this.label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label21.Location = new System.Drawing.Point(2, 35);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(197, 2);
            this.label21.TabIndex = 75;
            // 
            // lblTarih
            // 
            this.lblTarih.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTarih.Location = new System.Drawing.Point(101, 42);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(94, 28);
            this.lblTarih.TabIndex = 74;
            this.lblTarih.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            this.label19.AccessibleName = "TARIH";
            this.label19.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label19.Location = new System.Drawing.Point(0, 47);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(94, 19);
            this.label19.TabIndex = 73;
            this.label19.Text = "TARİH";
            // 
            // label18
            // 
            this.label18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label18.Location = new System.Drawing.Point(2, 72);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(197, 2);
            this.label18.TabIndex = 72;
            // 
            // label17
            // 
            this.label17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label17.Location = new System.Drawing.Point(2, 108);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(197, 2);
            this.label17.TabIndex = 71;
            // 
            // label16
            // 
            this.label16.AccessibleName = "SAAT";
            this.label16.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label16.Location = new System.Drawing.Point(0, 83);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(94, 19);
            this.label16.TabIndex = 70;
            this.label16.Text = "SAAT";
            // 
            // lblSaat
            // 
            this.lblSaat.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSaat.Location = new System.Drawing.Point(101, 78);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(94, 28);
            this.lblSaat.TabIndex = 69;
            this.lblSaat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label15
            // 
            this.label15.AccessibleName = "SATIS_BILGISI";
            this.label15.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label15.ForeColor = System.Drawing.Color.DarkRed;
            this.label15.Location = new System.Drawing.Point(4, 5);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(193, 30);
            this.label15.TabIndex = 68;
            this.label15.Text = "SATIŞ BİLGİSİ";
            this.label15.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblAdisyonNo
            // 
            this.lblAdisyonNo.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAdisyonNo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAdisyonNo.Location = new System.Drawing.Point(101, 115);
            this.lblAdisyonNo.Name = "lblAdisyonNo";
            this.lblAdisyonNo.Size = new System.Drawing.Size(94, 28);
            this.lblAdisyonNo.TabIndex = 67;
            this.lblAdisyonNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGarsonAd
            // 
            this.lblGarsonAd.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblGarsonAd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGarsonAd.Location = new System.Drawing.Point(101, 146);
            this.lblGarsonAd.Name = "lblGarsonAd";
            this.lblGarsonAd.Size = new System.Drawing.Size(94, 28);
            this.lblGarsonAd.TabIndex = 66;
            this.lblGarsonAd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAdsTutar
            // 
            this.lblAdsTutar.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAdsTutar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAdsTutar.Location = new System.Drawing.Point(101, 180);
            this.lblAdsTutar.Name = "lblAdsTutar";
            this.lblAdsTutar.Size = new System.Drawing.Size(94, 28);
            this.lblAdsTutar.TabIndex = 65;
            this.lblAdsTutar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIndTutar
            // 
            this.lblIndTutar.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIndTutar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblIndTutar.Location = new System.Drawing.Point(101, 219);
            this.lblIndTutar.Name = "lblIndTutar";
            this.lblIndTutar.Size = new System.Drawing.Size(94, 28);
            this.lblIndTutar.TabIndex = 64;
            this.lblIndTutar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Location = new System.Drawing.Point(0, 365);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(197, 2);
            this.label14.TabIndex = 48;
            // 
            // label13
            // 
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Location = new System.Drawing.Point(1, 321);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(197, 2);
            this.label13.TabIndex = 47;
            // 
            // label12
            // 
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Location = new System.Drawing.Point(1, 285);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(197, 2);
            this.label12.TabIndex = 46;
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Location = new System.Drawing.Point(1, 248);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(197, 2);
            this.label11.TabIndex = 45;
            // 
            // label10
            // 
            this.label10.AccessibleName = "TUTAR_E";
            this.label10.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(-1, 333);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(83, 19);
            this.label10.TabIndex = 44;
            this.label10.Text = "TUTAR(€)";
            // 
            // label9
            // 
            this.label9.AccessibleName = "TUTAR_$";
            this.label9.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.Location = new System.Drawing.Point(-1, 297);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(86, 19);
            this.label9.TabIndex = 43;
            this.label9.Text = "TUTAR($)";
            // 
            // label8
            // 
            this.label8.AccessibleName = "TUTAR";
            this.label8.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(-1, 262);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 19);
            this.label8.TabIndex = 42;
            this.label8.Text = "TUTAR";
            // 
            // label7
            // 
            this.label7.AccessibleName = "IND_TUTARI";
            this.label7.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(-1, 226);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(126, 13);
            this.label7.TabIndex = 41;
            this.label7.Text = "İND. TUTARI";
            // 
            // label6
            // 
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Location = new System.Drawing.Point(1, 212);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(197, 2);
            this.label6.TabIndex = 40;
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Location = new System.Drawing.Point(1, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(197, 2);
            this.label5.TabIndex = 39;
            // 
            // label20
            // 
            this.label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label20.Location = new System.Drawing.Point(1, 143);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(197, 2);
            this.label20.TabIndex = 38;
            // 
            // label23
            // 
            this.label23.AccessibleName = "ADISYON_NO";
            this.label23.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label23.Location = new System.Drawing.Point(-1, 121);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(126, 13);
            this.label23.TabIndex = 37;
            this.label23.Text = "ADİSYON NO";
            // 
            // label3
            // 
            this.label3.AccessibleName = "ADS_TUTARI";
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(-1, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 13);
            this.label3.TabIndex = 36;
            this.label3.Text = "ADS. TUTARI";
            // 
            // label4
            // 
            this.label4.AccessibleName = "GARSON";
            this.label4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(-1, 153);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 13);
            this.label4.TabIndex = 35;
            this.label4.Text = "GARSON";
            // 
            // tmSure
            // 
            this.tmSure.Enabled = true;
            this.tmSure.Interval = 1000;
            this.tmSure.Tick += new System.EventHandler(this.tmSure_Tick);
            // 
            // pnOdemeKaynak
            // 
            this.pnOdemeKaynak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnOdemeKaynak.Controls.Add(this.cmbMusteri);
            this.pnOdemeKaynak.Controls.Add(this.cmbCek);
            this.pnOdemeKaynak.Controls.Add(this.btnOdemeIptal);
            this.pnOdemeKaynak.Controls.Add(this.btnOdemeTamam);
            this.pnOdemeKaynak.Controls.Add(this.cmbBanka);
            this.pnOdemeKaynak.Controls.Add(this.lblOdemeBaslik);
            this.pnOdemeKaynak.Location = new System.Drawing.Point(1210, 410);
            this.pnOdemeKaynak.Name = "pnOdemeKaynak";
            this.pnOdemeKaynak.Size = new System.Drawing.Size(58, 337);
            this.pnOdemeKaynak.TabIndex = 73;
            this.pnOdemeKaynak.Visible = false;
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbMusteri.FormattingEnabled = true;
            this.cmbMusteri.Location = new System.Drawing.Point(24, 186);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(513, 31);
            this.cmbMusteri.TabIndex = 50;
            this.cmbMusteri.Visible = false;
            this.cmbMusteri.SelectedValueChanged += new System.EventHandler(this.cmbMusteri_SelectedValueChanged);
            // 
            // cmbCek
            // 
            this.cmbCek.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCek.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbCek.FormattingEnabled = true;
            this.cmbCek.Location = new System.Drawing.Point(24, 118);
            this.cmbCek.Name = "cmbCek";
            this.cmbCek.Size = new System.Drawing.Size(513, 31);
            this.cmbCek.TabIndex = 49;
            this.cmbCek.Visible = false;
            this.cmbCek.SelectedValueChanged += new System.EventHandler(this.cmbCek_SelectedValueChanged);
            // 
            // btnOdemeIptal
            // 
            this.btnOdemeIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnOdemeIptal.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOdemeIptal.ForeColor = System.Drawing.Color.LightGray;
            this.btnOdemeIptal.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnOdemeIptal.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnOdemeIptal.Location = new System.Drawing.Point(404, 271);
            this.btnOdemeIptal.Name = "btnOdemeIptal";
            this.btnOdemeIptal.Size = new System.Drawing.Size(133, 55);
            this.btnOdemeIptal.TabIndex = 48;
            this.btnOdemeIptal.Text = "İPTAL";
            this.btnOdemeIptal.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOdemeIptal.UseVisualStyleBackColor = false;
            this.btnOdemeIptal.Click += new System.EventHandler(this.btnOdemeIptal_Click);
            // 
            // btnOdemeTamam
            // 
            this.btnOdemeTamam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnOdemeTamam.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOdemeTamam.ForeColor = System.Drawing.Color.LightGray;
            this.btnOdemeTamam.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnOdemeTamam.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnOdemeTamam.Location = new System.Drawing.Point(254, 271);
            this.btnOdemeTamam.Name = "btnOdemeTamam";
            this.btnOdemeTamam.Size = new System.Drawing.Size(133, 55);
            this.btnOdemeTamam.TabIndex = 47;
            this.btnOdemeTamam.Text = "DEVAM ET";
            this.btnOdemeTamam.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOdemeTamam.UseVisualStyleBackColor = false;
            this.btnOdemeTamam.Click += new System.EventHandler(this.btnOdemeTamam_Click);
            // 
            // cmbBanka
            // 
            this.cmbBanka.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBanka.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbBanka.FormattingEnabled = true;
            this.cmbBanka.Location = new System.Drawing.Point(24, 152);
            this.cmbBanka.Name = "cmbBanka";
            this.cmbBanka.Size = new System.Drawing.Size(513, 31);
            this.cmbBanka.TabIndex = 46;
            this.cmbBanka.Visible = false;
            this.cmbBanka.SelectedValueChanged += new System.EventHandler(this.cmbBanka_SelectedValueChanged);
            // 
            // lblOdemeBaslik
            // 
            this.lblOdemeBaslik.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOdemeBaslik.ForeColor = System.Drawing.Color.DarkRed;
            this.lblOdemeBaslik.Location = new System.Drawing.Point(20, 43);
            this.lblOdemeBaslik.Name = "lblOdemeBaslik";
            this.lblOdemeBaslik.Size = new System.Drawing.Size(517, 53);
            this.lblOdemeBaslik.TabIndex = 0;
            this.lblOdemeBaslik.Text = "label22";
            this.lblOdemeBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnElAdisyon
            // 
            this.pnElAdisyon.Controls.Add(this.btnElAdsNoKapat);
            this.pnElAdisyon.Controls.Add(this.txtElAdisyonNoGir);
            this.pnElAdisyon.Controls.Add(this.label26);
            this.pnElAdisyon.Controls.Add(this.btnElAdsNoKaydet);
            this.pnElAdisyon.Controls.Add(this.btnASil);
            this.pnElAdisyon.Controls.Add(this.btnA0);
            this.pnElAdisyon.Controls.Add(this.btnA9);
            this.pnElAdisyon.Controls.Add(this.btnA8);
            this.pnElAdisyon.Controls.Add(this.btnA7);
            this.pnElAdisyon.Controls.Add(this.btnA6);
            this.pnElAdisyon.Controls.Add(this.btnA5);
            this.pnElAdisyon.Controls.Add(this.btnA4);
            this.pnElAdisyon.Controls.Add(this.btnA3);
            this.pnElAdisyon.Controls.Add(this.btnA2);
            this.pnElAdisyon.Controls.Add(this.btnA1);
            this.pnElAdisyon.Location = new System.Drawing.Point(666, 679);
            this.pnElAdisyon.Name = "pnElAdisyon";
            this.pnElAdisyon.Size = new System.Drawing.Size(409, 21);
            this.pnElAdisyon.TabIndex = 90;
            this.pnElAdisyon.Visible = false;
            // 
            // btnElAdsNoKapat
            // 
            this.btnElAdsNoKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnElAdsNoKapat.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnElAdsNoKapat.ForeColor = System.Drawing.Color.LightGray;
            this.btnElAdsNoKapat.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnElAdsNoKapat.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnElAdsNoKapat.Location = new System.Drawing.Point(352, 270);
            this.btnElAdsNoKapat.Name = "btnElAdsNoKapat";
            this.btnElAdsNoKapat.Size = new System.Drawing.Size(110, 56);
            this.btnElAdsNoKapat.TabIndex = 70;
            this.btnElAdsNoKapat.Text = "KAPAT";
            this.btnElAdsNoKapat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnElAdsNoKapat.UseVisualStyleBackColor = false;
            this.btnElAdsNoKapat.Click += new System.EventHandler(this.btnElAdsNoKapat_Click);
            // 
            // txtElAdisyonNoGir
            // 
            this.txtElAdisyonNoGir.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtElAdisyonNoGir.Location = new System.Drawing.Point(87, 298);
            this.txtElAdisyonNoGir.Name = "txtElAdisyonNoGir";
            this.txtElAdisyonNoGir.Size = new System.Drawing.Size(129, 26);
            this.txtElAdisyonNoGir.TabIndex = 68;
            this.txtElAdisyonNoGir.Click += new System.EventHandler(this.txtAd_Click);
            // 
            // label26
            // 
            this.label26.AccessibleName = "EL_ADISYON_NO";
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label26.Location = new System.Drawing.Point(0, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(122, 16);
            this.label26.TabIndex = 108;
            this.label26.Text = "EL ADİSYON NO";
            // 
            // btnElAdsNoKaydet
            // 
            this.btnElAdsNoKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnElAdsNoKaydet.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnElAdsNoKaydet.ForeColor = System.Drawing.Color.LightGray;
            this.btnElAdsNoKaydet.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnElAdsNoKaydet.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnElAdsNoKaydet.Location = new System.Drawing.Point(233, 270);
            this.btnElAdsNoKaydet.Name = "btnElAdsNoKaydet";
            this.btnElAdsNoKaydet.Size = new System.Drawing.Size(110, 56);
            this.btnElAdsNoKaydet.TabIndex = 38;
            this.btnElAdsNoKaydet.Text = "KAYDET";
            this.btnElAdsNoKaydet.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnElAdsNoKaydet.UseVisualStyleBackColor = false;
            this.btnElAdsNoKaydet.Click += new System.EventHandler(this.btnElAdsNoKaydet_Click);
            // 
            // btnASil
            // 
            this.btnASil.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            this.btnASil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnASil.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnASil.Image = global::RESISFRONT.Properties.Resources.sil;
            this.btnASil.Location = new System.Drawing.Point(284, 184);
            this.btnASil.Name = "btnASil";
            this.btnASil.Size = new System.Drawing.Size(178, 68);
            this.btnASil.TabIndex = 13;
            this.btnASil.Click += new System.EventHandler(this.btnASil_Click);
            // 
            // btnA0
            // 
            this.btnA0.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA0.BackgroundImage")));
            this.btnA0.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA0.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA0.Image = global::RESISFRONT.Properties.Resources._0;
            this.btnA0.Location = new System.Drawing.Point(187, 184);
            this.btnA0.Name = "btnA0";
            this.btnA0.Size = new System.Drawing.Size(79, 68);
            this.btnA0.TabIndex = 12;
            this.btnA0.Click += new System.EventHandler(this.btnA0_Click);
            // 
            // btnA9
            // 
            this.btnA9.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA9.BackgroundImage")));
            this.btnA9.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA9.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA9.Image = global::RESISFRONT.Properties.Resources._9;
            this.btnA9.Location = new System.Drawing.Point(86, 182);
            this.btnA9.Name = "btnA9";
            this.btnA9.Size = new System.Drawing.Size(81, 70);
            this.btnA9.TabIndex = 11;
            this.btnA9.Click += new System.EventHandler(this.btnA9_Click);
            // 
            // btnA8
            // 
            this.btnA8.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA8.BackgroundImage")));
            this.btnA8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA8.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA8.Image = global::RESISFRONT.Properties.Resources._8;
            this.btnA8.Location = new System.Drawing.Point(384, 104);
            this.btnA8.Name = "btnA8";
            this.btnA8.Size = new System.Drawing.Size(80, 68);
            this.btnA8.TabIndex = 10;
            this.btnA8.Click += new System.EventHandler(this.btnA8_Click);
            // 
            // btnA7
            // 
            this.btnA7.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA7.BackgroundImage")));
            this.btnA7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA7.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA7.Image = global::RESISFRONT.Properties.Resources._7;
            this.btnA7.Location = new System.Drawing.Point(286, 104);
            this.btnA7.Name = "btnA7";
            this.btnA7.Size = new System.Drawing.Size(79, 68);
            this.btnA7.TabIndex = 9;
            this.btnA7.Click += new System.EventHandler(this.btnA7_Click);
            // 
            // btnA6
            // 
            this.btnA6.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA6.BackgroundImage")));
            this.btnA6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA6.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA6.Image = global::RESISFRONT.Properties.Resources._6;
            this.btnA6.Location = new System.Drawing.Point(187, 104);
            this.btnA6.Name = "btnA6";
            this.btnA6.Size = new System.Drawing.Size(81, 68);
            this.btnA6.TabIndex = 8;
            this.btnA6.Click += new System.EventHandler(this.btnA6_Click);
            // 
            // btnA5
            // 
            this.btnA5.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA5.BackgroundImage")));
            this.btnA5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA5.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA5.Image = global::RESISFRONT.Properties.Resources._5;
            this.btnA5.Location = new System.Drawing.Point(87, 104);
            this.btnA5.Name = "btnA5";
            this.btnA5.Size = new System.Drawing.Size(80, 68);
            this.btnA5.TabIndex = 7;
            this.btnA5.Click += new System.EventHandler(this.btnA5_Click);
            // 
            // btnA4
            // 
            this.btnA4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA4.BackgroundImage")));
            this.btnA4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA4.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA4.Image = global::RESISFRONT.Properties.Resources._4;
            this.btnA4.Location = new System.Drawing.Point(385, 25);
            this.btnA4.Name = "btnA4";
            this.btnA4.Size = new System.Drawing.Size(79, 68);
            this.btnA4.TabIndex = 6;
            this.btnA4.Click += new System.EventHandler(this.btnA4_Click);
            // 
            // btnA3
            // 
            this.btnA3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA3.BackgroundImage")));
            this.btnA3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA3.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA3.Image = global::RESISFRONT.Properties.Resources._3;
            this.btnA3.Location = new System.Drawing.Point(285, 24);
            this.btnA3.Name = "btnA3";
            this.btnA3.Size = new System.Drawing.Size(80, 69);
            this.btnA3.TabIndex = 4;
            this.btnA3.Click += new System.EventHandler(this.btnA3_Click);
            // 
            // btnA2
            // 
            this.btnA2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnA2.BackgroundImage")));
            this.btnA2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA2.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA2.Image = global::RESISFRONT.Properties.Resources._2;
            this.btnA2.Location = new System.Drawing.Point(187, 24);
            this.btnA2.Name = "btnA2";
            this.btnA2.Size = new System.Drawing.Size(80, 69);
            this.btnA2.TabIndex = 3;
            this.btnA2.Click += new System.EventHandler(this.btnA2_Click);
            // 
            // btnA1
            // 
            this.btnA1.BackColor = System.Drawing.Color.Transparent;
            this.btnA1.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            this.btnA1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnA1.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnA1.Image = global::RESISFRONT.Properties.Resources._1;
            this.btnA1.Location = new System.Drawing.Point(87, 24);
            this.btnA1.Name = "btnA1";
            this.btnA1.Size = new System.Drawing.Size(79, 68);
            this.btnA1.TabIndex = 1;
            this.btnA1.UseVisualStyleBackColor = false;
            this.btnA1.Click += new System.EventHandler(this.btnA1_Click);
            // 
            // label22
            // 
            this.label22.AccessibleName = "EL_ADISYON_NO";
            this.label22.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label22.Location = new System.Drawing.Point(780, 407);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(125, 22);
            this.label22.TabIndex = 69;
            this.label22.Text = "EL ADİSYON NO";
            // 
            // sqlCom
            // 
            this.sqlCom.Connection = this.sqlCon;
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Location = new System.Drawing.Point(1014, 707);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(0, 13);
            this.lblMenu.TabIndex = 98;
            this.lblMenu.Visible = false;
            // 
            // pDocIade
            // 
            this.pDocIade.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.pDocIade_PrintPage);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label29);
            this.panel1.Controls.Add(this.label24);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1220, 32);
            this.panel1.TabIndex = 0;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button2.BackgroundImage")));
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.button2.Location = new System.Drawing.Point(1096, 6);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(118, 20);
            this.button2.TabIndex = 7;
            this.button2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label29.ForeColor = System.Drawing.Color.White;
            this.label29.Location = new System.Drawing.Point(12, 8);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(0, 15);
            this.label29.TabIndex = 9;
            this.label29.Visible = false;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.BackColor = System.Drawing.Color.Transparent;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label24.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label24.Location = new System.Drawing.Point(413, 3);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(139, 25);
            this.label24.TabIndex = 8;
            this.label24.Text = "HIZLI ŞATIŞ";
            // 
            // label25
            // 
            this.label25.AccessibleName = "URUN_BARKOD";
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label25.Location = new System.Drawing.Point(634, 406);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(130, 18);
            this.label25.TabIndex = 107;
            this.label25.Text = "ÜRÜN BARKOD";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label27.Location = new System.Drawing.Point(1024, 434);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(0, 13);
            this.label27.TabIndex = 76;
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label28
            // 
            this.label28.AccessibleName = "";
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label28.Location = new System.Drawing.Point(1017, 403);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(58, 13);
            this.label28.TabIndex = 109;
            this.label28.Text = "SIRA NO";
            // 
            // printDocument2
            // 
            this.printDocument2.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument2_PrintPage);
            // 
            // btngider
            // 
            this.btngider.AccessibleName = "";
            this.btngider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btngider.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btngider.ForeColor = System.Drawing.Color.LightGray;
            this.btngider.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btngider.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btngider.Location = new System.Drawing.Point(917, 586);
            this.btngider.Name = "btngider";
            this.btngider.Size = new System.Drawing.Size(133, 62);
            this.btngider.TabIndex = 113;
            this.btngider.Text = "GİDERLER";
            this.btngider.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btngider.UseVisualStyleBackColor = false;
            this.btngider.Visible = false;
            this.btngider.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.AccessibleName = "";
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button3.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button3.ForeColor = System.Drawing.Color.LightGray;
            this.button3.Image = global::RESISFRONT.Properties.Resources.isik;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button3.Location = new System.Drawing.Point(1092, 401);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(88, 52);
            this.button3.TabIndex = 112;
            this.button3.Text = "KART";
            this.button3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnHesapKapat
            // 
            this.btnHesapKapat.AccessibleName = "HESAP_KAPAT";
            this.btnHesapKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnHesapKapat.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHesapKapat.ForeColor = System.Drawing.Color.LightGray;
            this.btnHesapKapat.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnHesapKapat.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnHesapKapat.Location = new System.Drawing.Point(637, 668);
            this.btnHesapKapat.Name = "btnHesapKapat";
            this.btnHesapKapat.Size = new System.Drawing.Size(133, 60);
            this.btnHesapKapat.TabIndex = 99;
            this.btnHesapKapat.Text = "HESAP KAPAT";
            this.btnHesapKapat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnHesapKapat.UseVisualStyleBackColor = false;
            this.btnHesapKapat.Click += new System.EventHandler(this.btnHesapKapat_Click);
            // 
            // btnOdenmez
            // 
            this.btnOdenmez.AccessibleName = "ODENMEZ";
            this.btnOdenmez.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnOdenmez.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOdenmez.ForeColor = System.Drawing.Color.LightGray;
            this.btnOdenmez.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnOdenmez.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnOdenmez.Location = new System.Drawing.Point(1071, 739);
            this.btnOdenmez.Name = "btnOdenmez";
            this.btnOdenmez.Size = new System.Drawing.Size(133, 54);
            this.btnOdenmez.TabIndex = 39;
            this.btnOdenmez.Text = "ÖDENMEZ";
            this.btnOdenmez.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOdenmez.UseVisualStyleBackColor = false;
            this.btnOdenmez.Visible = false;
            this.btnOdenmez.Click += new System.EventHandler(this.btnOdenmez_Click);
            // 
            // btnAcikHesap
            // 
            this.btnAcikHesap.AccessibleName = "ACIK_HESAP";
            this.btnAcikHesap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAcikHesap.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAcikHesap.ForeColor = System.Drawing.Color.LightGray;
            this.btnAcikHesap.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnAcikHesap.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAcikHesap.Location = new System.Drawing.Point(853, 726);
            this.btnAcikHesap.Name = "btnAcikHesap";
            this.btnAcikHesap.Size = new System.Drawing.Size(133, 54);
            this.btnAcikHesap.TabIndex = 43;
            this.btnAcikHesap.Text = "AÇIK HESAP";
            this.btnAcikHesap.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAcikHesap.UseVisualStyleBackColor = false;
            this.btnAcikHesap.Visible = false;
            this.btnAcikHesap.Click += new System.EventHandler(this.btnAcikHesap_Click);
            // 
            // btnCek
            // 
            this.btnCek.AccessibleName = "YEMEK_CEKI";
            this.btnCek.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCek.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCek.ForeColor = System.Drawing.Color.LightGray;
            this.btnCek.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnCek.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnCek.Location = new System.Drawing.Point(824, 745);
            this.btnCek.Name = "btnCek";
            this.btnCek.Size = new System.Drawing.Size(133, 54);
            this.btnCek.TabIndex = 42;
            this.btnCek.Text = "YEMEK ÇEKİ";
            this.btnCek.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCek.UseVisualStyleBackColor = false;
            this.btnCek.Visible = false;
            this.btnCek.Click += new System.EventHandler(this.btnCek_Click);
            // 
            // btnNakit
            // 
            this.btnNakit.AccessibleName = "NAKIT";
            this.btnNakit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnNakit.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNakit.ForeColor = System.Drawing.Color.LightGray;
            this.btnNakit.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnNakit.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnNakit.Location = new System.Drawing.Point(998, 726);
            this.btnNakit.Name = "btnNakit";
            this.btnNakit.Size = new System.Drawing.Size(133, 54);
            this.btnNakit.TabIndex = 41;
            this.btnNakit.Text = "NAKİT";
            this.btnNakit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNakit.UseVisualStyleBackColor = false;
            this.btnNakit.Visible = false;
            this.btnNakit.Click += new System.EventHandler(this.btnNakit_Click);
            // 
            // btnKredi
            // 
            this.btnKredi.AccessibleName = "KREDI_KARTI";
            this.btnKredi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKredi.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKredi.ForeColor = System.Drawing.Color.LightGray;
            this.btnKredi.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKredi.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKredi.Location = new System.Drawing.Point(899, 745);
            this.btnKredi.Name = "btnKredi";
            this.btnKredi.Size = new System.Drawing.Size(133, 54);
            this.btnKredi.TabIndex = 40;
            this.btnKredi.Text = "KREDİ KARTI";
            this.btnKredi.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKredi.UseVisualStyleBackColor = false;
            this.btnKredi.Visible = false;
            this.btnKredi.Click += new System.EventHandler(this.btnKredi_Click);
            // 
            // btnKalemSil
            // 
            this.btnKalemSil.AccessibleName = "SIL";
            this.btnKalemSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKalemSil.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKalemSil.ForeColor = System.Drawing.Color.LightGray;
            this.btnKalemSil.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKalemSil.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKalemSil.Location = new System.Drawing.Point(637, 598);
            this.btnKalemSil.Name = "btnKalemSil";
            this.btnKalemSil.Size = new System.Drawing.Size(133, 62);
            this.btnKalemSil.TabIndex = 89;
            this.btnKalemSil.Text = "SİL";
            this.btnKalemSil.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKalemSil.UseVisualStyleBackColor = false;
            this.btnKalemSil.Click += new System.EventHandler(this.btnKalemSil_Click);
            // 
            // btnOzellik
            // 
            this.btnOzellik.AccessibleName = "OZELLIK";
            this.btnOzellik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnOzellik.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOzellik.ForeColor = System.Drawing.Color.LightGray;
            this.btnOzellik.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnOzellik.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnOzellik.Location = new System.Drawing.Point(915, 598);
            this.btnOzellik.Name = "btnOzellik";
            this.btnOzellik.Size = new System.Drawing.Size(133, 62);
            this.btnOzellik.TabIndex = 88;
            this.btnOzellik.Text = "ÖZELLİK";
            this.btnOzellik.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOzellik.UseVisualStyleBackColor = false;
            this.btnOzellik.Click += new System.EventHandler(this.btnOzellik_Click);
            // 
            // button1
            // 
            this.button1.AccessibleName = "FIYAT_GOR";
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.LightGray;
            this.button1.Image = global::RESISFRONT.Properties.Resources.isik;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button1.Location = new System.Drawing.Point(916, 400);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(98, 52);
            this.button1.TabIndex = 106;
            this.button1.Text = "FİYAT GÖR";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnGonder
            // 
            this.btnGonder.AccessibleName = "GONDER";
            this.btnGonder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnGonder.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGonder.ForeColor = System.Drawing.Color.LightGray;
            this.btnGonder.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnGonder.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnGonder.Location = new System.Drawing.Point(776, 528);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(133, 62);
            this.btnGonder.TabIndex = 84;
            this.btnGonder.Text = "GÖNDER";
            this.btnGonder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGonder.UseVisualStyleBackColor = false;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // btnIndirim
            // 
            this.btnIndirim.AccessibleName = "INDIRIM";
            this.btnIndirim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIndirim.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirim.ForeColor = System.Drawing.Color.LightGray;
            this.btnIndirim.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnIndirim.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIndirim.Location = new System.Drawing.Point(1054, 528);
            this.btnIndirim.Name = "btnIndirim";
            this.btnIndirim.Size = new System.Drawing.Size(133, 62);
            this.btnIndirim.TabIndex = 71;
            this.btnIndirim.Text = "İNDİRİM";
            this.btnIndirim.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIndirim.UseVisualStyleBackColor = false;
            this.btnIndirim.Click += new System.EventHandler(this.btnIndirim_Click);
            // 
            // btnBirPor
            // 
            this.btnBirPor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnBirPor.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBirPor.ForeColor = System.Drawing.Color.LightGray;
            this.btnBirPor.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnBirPor.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnBirPor.Location = new System.Drawing.Point(1186, 448);
            this.btnBirPor.Name = "btnBirPor";
            this.btnBirPor.Size = new System.Drawing.Size(10, 10);
            this.btnBirPor.TabIndex = 30;
            this.btnBirPor.Text = "BİR PORSİYON";
            this.btnBirPor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBirPor.UseVisualStyleBackColor = false;
            this.btnBirPor.Visible = false;
            this.btnBirPor.Click += new System.EventHandler(this.btnBirPor_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "CIKIS";
            this.btnCikis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCikis.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.LightGray;
            this.btnCikis.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnCikis.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnCikis.Location = new System.Drawing.Point(1054, 668);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(133, 60);
            this.btnCikis.TabIndex = 44;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnMusteriEkrani
            // 
            this.btnMusteriEkrani.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.btnMusteriEkrani.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriEkrani.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriEkrani.ForeColor = System.Drawing.Color.White;
            this.btnMusteriEkrani.Location = new System.Drawing.Point(840, 734);
            this.btnMusteriEkrani.Name = "btnMusteriEkrani";
            this.btnMusteriEkrani.Size = new System.Drawing.Size(160, 48);
            this.btnMusteriEkrani.TabIndex = 200;
            this.btnMusteriEkrani.Text = "🖥️ Müşteri Ekranı Aç";
            this.btnMusteriEkrani.UseVisualStyleBackColor = false;
            this.btnMusteriEkrani.Visible = false;
            this.btnMusteriEkrani.Click += new System.EventHandler(this.btnMusteriEkrani_Click);
            // 
            // btnMusteri
            // 
            this.btnMusteri.AccessibleName = "";
            this.btnMusteri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnMusteri.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteri.ForeColor = System.Drawing.Color.LightGray;
            this.btnMusteri.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnMusteri.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnMusteri.Location = new System.Drawing.Point(915, 668);
            this.btnMusteri.Name = "btnMusteri";
            this.btnMusteri.Size = new System.Drawing.Size(133, 60);
            this.btnMusteri.TabIndex = 108;
            this.btnMusteri.Text = "RAPOR";
            this.btnMusteri.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMusteri.UseVisualStyleBackColor = false;
            this.btnMusteri.Click += new System.EventHandler(this.btnMusteri_Click);
            // 
            // btnIade
            // 
            this.btnIade.AccessibleName = "IADE";
            this.btnIade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnIade.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIade.ForeColor = System.Drawing.Color.LightGray;
            this.btnIade.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnIade.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnIade.Location = new System.Drawing.Point(776, 598);
            this.btnIade.Name = "btnIade";
            this.btnIade.Size = new System.Drawing.Size(133, 62);
            this.btnIade.TabIndex = 38;
            this.btnIade.Text = "İADE";
            this.btnIade.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIade.UseVisualStyleBackColor = false;
            this.btnIade.Click += new System.EventHandler(this.btnIade_Click);
            // 
            // btnKategori
            // 
            this.btnKategori.AccessibleName = "";
            this.btnKategori.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKategori.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKategori.ForeColor = System.Drawing.Color.LightGray;
            this.btnKategori.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKategori.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKategori.Location = new System.Drawing.Point(1054, 598);
            this.btnKategori.Name = "btnKategori";
            this.btnKategori.Size = new System.Drawing.Size(133, 62);
            this.btnKategori.TabIndex = 36;
            this.btnKategori.Text = "İADE";
            this.btnKategori.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKategori.UseVisualStyleBackColor = false;
            this.btnKategori.Visible = false;
            this.btnKategori.Click += new System.EventHandler(this.btnKategori_Click);
            // 
            // btnAdet
            // 
            this.btnAdet.AccessibleName = "ADET";
            this.btnAdet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAdet.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdet.ForeColor = System.Drawing.Color.LightGray;
            this.btnAdet.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnAdet.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAdet.Location = new System.Drawing.Point(637, 528);
            this.btnAdet.Name = "btnAdet";
            this.btnAdet.Size = new System.Drawing.Size(133, 62);
            this.btnAdet.TabIndex = 35;
            this.btnAdet.Text = "ADET";
            this.btnAdet.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdet.UseVisualStyleBackColor = false;
            this.btnAdet.Click += new System.EventHandler(this.btnAdet_Click);
            // 
            // btnAdisyon
            // 
            this.btnAdisyon.AccessibleName = "ADISYON";
            this.btnAdisyon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAdisyon.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdisyon.ForeColor = System.Drawing.Color.LightGray;
            this.btnAdisyon.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnAdisyon.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnAdisyon.Location = new System.Drawing.Point(915, 528);
            this.btnAdisyon.Name = "btnAdisyon";
            this.btnAdisyon.Size = new System.Drawing.Size(133, 62);
            this.btnAdisyon.TabIndex = 33;
            this.btnAdisyon.Text = "ADİSYON";
            this.btnAdisyon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdisyon.UseVisualStyleBackColor = false;
            this.btnAdisyon.Click += new System.EventHandler(this.btnAdisyon_Click);
            // 
            // btnDublePor
            // 
            this.btnDublePor.AccessibleName = "DUBLE_PORSIYON";
            this.btnDublePor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDublePor.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDublePor.ForeColor = System.Drawing.Color.LightGray;
            this.btnDublePor.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnDublePor.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnDublePor.Location = new System.Drawing.Point(915, 458);
            this.btnDublePor.Name = "btnDublePor";
            this.btnDublePor.Size = new System.Drawing.Size(133, 62);
            this.btnDublePor.TabIndex = 32;
            this.btnDublePor.Text = "DUBLE PORSİYON";
            this.btnDublePor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDublePor.UseVisualStyleBackColor = false;
            this.btnDublePor.Click += new System.EventHandler(this.btnDublePor_Click);
            // 
            // btnBirBucukPor
            // 
            this.btnBirBucukPor.AccessibleName = "BIR_BUCUK_PORSIYON";
            this.btnBirBucukPor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnBirBucukPor.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBirBucukPor.ForeColor = System.Drawing.Color.LightGray;
            this.btnBirBucukPor.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnBirBucukPor.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnBirBucukPor.Location = new System.Drawing.Point(776, 458);
            this.btnBirBucukPor.Name = "btnBirBucukPor";
            this.btnBirBucukPor.Size = new System.Drawing.Size(133, 62);
            this.btnBirBucukPor.TabIndex = 31;
            this.btnBirBucukPor.Text = "BİR BUÇUK PORSİYON";
            this.btnBirBucukPor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBirBucukPor.UseVisualStyleBackColor = false;
            this.btnBirBucukPor.Click += new System.EventHandler(this.btnBirBucukPor_Click);
            // 
            // btnYarimPor
            // 
            this.btnYarimPor.AccessibleName = "YARIM_PORSIYON";
            this.btnYarimPor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnYarimPor.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYarimPor.ForeColor = System.Drawing.Color.LightGray;
            this.btnYarimPor.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnYarimPor.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnYarimPor.Location = new System.Drawing.Point(637, 458);
            this.btnYarimPor.Name = "btnYarimPor";
            this.btnYarimPor.Size = new System.Drawing.Size(133, 62);
            this.btnYarimPor.TabIndex = 29;
            this.btnYarimPor.Text = "YARIM PORSİYON";
            this.btnYarimPor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnYarimPor.UseVisualStyleBackColor = false;
            this.btnYarimPor.Click += new System.EventHandler(this.btnYarimPor_Click);
            // 
            // btnArti
            // 
            this.btnArti.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnArti.Font = new System.Drawing.Font("Arial", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnArti.ForeColor = System.Drawing.Color.LightGray;
            this.btnArti.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnArti.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnArti.Location = new System.Drawing.Point(1054, 458);
            this.btnArti.Name = "btnArti";
            this.btnArti.Size = new System.Drawing.Size(133, 62);
            this.btnArti.TabIndex = 34;
            this.btnArti.Text = "+";
            this.btnArti.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnArti.UseVisualStyleBackColor = false;
            this.btnArti.Click += new System.EventHandler(this.btnArti_Click);
            // 
            // pctLogo
            // 
            this.pctLogo.Image = global::RESISFRONT.Properties.Resources.resis8;
            this.pctLogo.Location = new System.Drawing.Point(914, 438);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(270, 139);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogo.TabIndex = 110;
            this.pctLogo.TabStop = false;
            this.pctLogo.Visible = false;
            // 
            // pctLogoResis
            // 
            this.pctLogoResis.Image = global::RESISFRONT.Properties.Resources.resis6;
            this.pctLogoResis.Location = new System.Drawing.Point(915, 398);
            this.pctLogoResis.Name = "pctLogoResis";
            this.pctLogoResis.Size = new System.Drawing.Size(270, 55);
            this.pctLogoResis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pctLogoResis.TabIndex = 111;
            this.pctLogoResis.TabStop = false;
            this.pctLogoResis.Visible = false;
            // 
            // button4
            // 
            this.button4.AccessibleName = "";
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button4.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button4.ForeColor = System.Drawing.Color.LightGray;
            this.button4.Image = global::RESISFRONT.Properties.Resources.isik;
            this.button4.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button4.Location = new System.Drawing.Point(637, 734);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(195, 48);
            this.button4.TabIndex = 114;
            this.button4.Text = "SİPARİŞ HAZIRLAMA";
            this.button4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click_1);
            // 
            // frmHizliSatis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1220, 811);
            this.ControlBox = false;
            this.Controls.Add(this.pnAdet);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.pnOdemeKaynak);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.pnElAdisyon);
            this.Controls.Add(this.btnHesapKapat);
            this.Controls.Add(this.btnOdenmez);
            this.Controls.Add(this.btnAcikHesap);
            this.Controls.Add(this.btnCek);
            this.Controls.Add(this.btnNakit);
            this.Controls.Add(this.btngider);
            this.Controls.Add(this.btnKredi);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.btnKalemSil);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnGonder);
            this.Controls.Add(this.listUrun);
            this.Controls.Add(this.pnUst);
            this.Controls.Add(this.txtSatisFiyat);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnIndirim);
            this.Controls.Add(this.btnBirPor);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.listTabak);
            this.Controls.Add(this.txtElAdisyonNo);
            this.Controls.Add(this.txtBarkod);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbladsyon);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.btnMusteriEkrani);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnMusteri);
            this.Controls.Add(this.btnIade);
            this.Controls.Add(this.btnKategori);
            this.Controls.Add(this.btnAdet);
            this.Controls.Add(this.btnAdisyon);
            this.Controls.Add(this.btnDublePor);
            this.Controls.Add(this.btnBirBucukPor);
            this.Controls.Add(this.btnYarimPor);
            this.Controls.Add(this.btnArti);
            this.Controls.Add(this.pctLogo);
            this.Controls.Add(this.pctLogoResis);
            this.Controls.Add(this.btnOzellik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmHizliSatis";
            this.RightToLeftLayout = true;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HIZLI SATIŞ";
            this.Activated += new System.EventHandler(this.frmHizliSatis_Activated);
            this.Deactivate += new System.EventHandler(this.frmHizliSatis_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmHizliSatis_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmHizliSatis_FormClosed);
            this.Load += new System.EventHandler(this.frmHizliSatis_Load);
            this.LocationChanged += new System.EventHandler(this.frmHizliSatis_LocationChanged);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.frmHizliSatis_MouseMove);
            this.Move += new System.EventHandler(this.frmHizliSatis_Move);
            this.pnAdet.ResumeLayout(false);
            this.pnAdet.PerformLayout();
            this.pnKlavye.ResumeLayout(false);
            this.pnUst.ResumeLayout(false);
            this.pnBilgi.ResumeLayout(false);
            this.pnOdemeKaynak.ResumeLayout(false);
            this.pnElAdisyon.ResumeLayout(false);
            this.pnElAdisyon.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogoResis)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnListe;
        private System.Windows.Forms.ListView listUrun;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnAD;
        private System.Windows.Forms.ColumnHeader columnMIKTAR;
        private System.Windows.Forms.ColumnHeader columnTUTAR;
        private System.Windows.Forms.ColumnHeader columnTIP;
        private System.Windows.Forms.ColumnHeader columnDURUM;
        private System.Windows.Forms.ColumnHeader columnURUNID;
        private System.Windows.Forms.ColumnHeader columnKATEGORI;
        private System.Windows.Forms.Button btnDublePor;
        private System.Windows.Forms.Button btnBirBucukPor;
        private System.Windows.Forms.Button btnBirPor;
        private System.Windows.Forms.Button btnYarimPor;
        private System.Windows.Forms.Button btnAdisyon;
        private System.Windows.Forms.Button btnAdet;
        private System.Windows.Forms.Button btnArti;
        private System.Windows.Forms.Button btnKategori;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnIade;
        private System.Windows.Forms.Button btnOdenmez;
        private System.Windows.Forms.Button btnKredi;
        private System.Windows.Forms.Button btnNakit;
        private System.Windows.Forms.Button btnCek;
        private System.Windows.Forms.Button btnAcikHesap;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnMusteriEkrani;
        private System.Windows.Forms.Label lblEuroTutar;
        private System.Windows.Forms.Label lblDolarTutar;
        private System.Windows.Forms.TextBox txtBarkod;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbladsyon;
        private System.Windows.Forms.TextBox txtElAdisyonNo;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.Panel pnAdet;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnKlavye;
        private System.Windows.Forms.Button btnAdetSil;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btnDecimal;
        private System.Windows.Forms.TextBox txtAdet;
        private System.Windows.Forms.ListView listTabak;
        private System.Windows.Forms.ColumnHeader column_ID;
        private System.Windows.Forms.ColumnHeader column_AD;
        private System.Windows.Forms.ColumnHeader column_MIKTAR;
        private System.Windows.Forms.TextBox txtSatisFiyat;
        private System.Windows.Forms.ColumnHeader column_TUTAR;
        private System.Windows.Forms.ColumnHeader column_STK_ID;
        private System.Windows.Forms.Button btnIndirim;
        private System.Windows.Forms.Panel pnUst;
        private System.Windows.Forms.Panel pnBilgi;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblAdisyonNo;
        private System.Windows.Forms.Label lblGarsonAd;
        private System.Windows.Forms.Label lblAdsTutar;
        private System.Windows.Forms.Label lblIndTutar;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Timer tmSure;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Panel pnOdemeKaynak;
        private System.Windows.Forms.Label lblOdemeBaslik;
        private System.Windows.Forms.Button btnOdemeTamam;
        private System.Windows.Forms.ComboBox cmbBanka;
        private System.Windows.Forms.Button btnOdemeIptal;
        private System.Windows.Forms.ComboBox cmbCek;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Button btnOzellik;
        private System.Windows.Forms.Button btnKalemSil;
        private System.Windows.Forms.Panel pnElAdisyon;
        private System.Windows.Forms.Button btnASil;
        private System.Windows.Forms.Button btnA0;
        private System.Windows.Forms.Button btnA9;
        private System.Windows.Forms.Button btnA8;
        private System.Windows.Forms.Button btnA7;
        private System.Windows.Forms.Button btnA6;
        private System.Windows.Forms.Button btnA5;
        private System.Windows.Forms.Button btnA4;
        private System.Windows.Forms.Button btnA3;
        private System.Windows.Forms.Button btnA2;
        private System.Windows.Forms.Button btnA1;
        private System.Windows.Forms.Button btnElAdsNoKaydet;
        private System.Windows.Forms.TextBox txtElAdisyonNoGir;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Button btnElAdsNoKapat;
        private System.Data.SqlClient.SqlCommand sqlCom;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.ColumnHeader columnMENU;
        private System.Drawing.Printing.PrintDocument pDocIade;
        private System.Windows.Forms.Button btnHesapKapat;
        private System.Windows.Forms.ColumnHeader columnYAZDIR;
        private System.Windows.Forms.ColumnHeader columnExpand;
        private System.Windows.Forms.ColumnHeader columnPORSIYON;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label24;
        public System.Windows.Forms.Label lblTutar;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Button btnMusteri;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.PictureBox pctLogoResis;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Button button3;
        private System.Drawing.Printing.PrintDocument printDocument2;
        private System.Windows.Forms.Panel pnlurun;
        private System.Windows.Forms.Button btngider;
        private System.Windows.Forms.Button button4;
    }
}