using _CIDshowPlus;

namespace RESISFRONT
{
    partial class frmAnaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAnaForm));
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.tmCallerId = new System.Windows.Forms.Timer(this.components);
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.sqlCom = new System.Data.SqlClient.SqlCommand();
            this.TmRefresh = new System.Windows.Forms.Timer(this.components);
            this.tmScreen = new System.Windows.Forms.Timer(this.components);
            this.printDocument2 = new System.Drawing.Printing.PrintDocument();
            this.sqlconyesil = new System.Data.SqlClient.SqlConnection();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblcihazid = new System.Windows.Forms.Label();
            this.pnladdegis = new System.Windows.Forms.Panel();
            this.btnklavye = new System.Windows.Forms.Button();
            this.btniptal = new System.Windows.Forms.Button();
            this.btnadkaydet = new System.Windows.Forms.Button();
            this.txtyeniad = new System.Windows.Forms.TextBox();
            this.lbladdegis = new System.Windows.Forms.Label();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.txtLog = new System.Windows.Forms.RichTextBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.lblsaat = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblYazici = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnmasaac = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnIade = new System.Windows.Forms.Button();
            this.btnHizliSatis = new System.Windows.Forms.Button();
            this.btnPaket = new System.Windows.Forms.Button();
            this.yemsep = new System.Windows.Forms.Button();
            this.btnHesapAktar = new System.Windows.Forms.Button();
            this.btnHesapKapat = new System.Windows.Forms.Button();
            this.btnnot = new System.Windows.Forms.Button();
            this.btnUrunEkle = new System.Windows.Forms.Button();
            this.btnAdisyon = new System.Windows.Forms.Button();
            this.btnIndirim = new System.Windows.Forms.Button();
            this.btnAdisyonParcala = new System.Windows.Forms.Button();
            this.btnGonder = new System.Windows.Forms.Button();
            this.btnFisBas = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnzraporu = new System.Windows.Forms.Button();
            this.btnKuberDegistir = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.btngider = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblGuncelle = new System.Windows.Forms.Label();
            this.pctLogo = new System.Windows.Forms.PictureBox();
            this.pctLogoResis = new System.Windows.Forms.PictureBox();
            this.lblkulad = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblBolunenAdisyon = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.btnaddegis = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTab = new System.Windows.Forms.Label();
            this.button16 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buton16 = new System.Windows.Forms.Button();
            this.button17 = new System.Windows.Forms.Button();
            this.listGelen = new System.Windows.Forms.ListView();
            this.columnHat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnSaat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnNumara = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.index = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tmryemeksepetikontrol = new System.Windows.Forms.Timer(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.printDocument3 = new System.Drawing.Printing.PrintDocument();
            this.tbkat = new System.Windows.Forms.TabControl();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnKat = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnKatGoster = new System.Windows.Forms.Button();
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.saleTimer = new System.Windows.Forms.Timer(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.pnladdegis.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogoResis)).BeginInit();
            this.panel2.SuspendLayout();
            this.pnKat.SuspendLayout();
            this.SuspendLayout();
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
            // tmCallerId
            // 
            this.tmCallerId.Enabled = true;
            this.tmCallerId.Interval = 1000;
            this.tmCallerId.Tick += new System.EventHandler(this.tmCallerId_Tick);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // sqlCom
            // 
            this.sqlCom.Connection = this.sqlCon;
            // 
            // TmRefresh
            // 
            this.TmRefresh.Interval = 60000;
            this.TmRefresh.Tick += new System.EventHandler(this.TmRefresh_Tick);
            // 
            // tmScreen
            // 
            this.tmScreen.Interval = 50000;
            this.tmScreen.Tick += new System.EventHandler(this.tmScreen_Tick);
            // 
            // printDocument2
            // 
            this.printDocument2.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument2_PrintPage);
            // 
            // sqlconyesil
            // 
            this.sqlconyesil.FireInfoMessageEventOnUserErrors = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblcihazid);
            this.panel1.Controls.Add(this.pnladdegis);
            this.panel1.Controls.Add(this.lstLog);
            this.panel1.Controls.Add(this.txtLog);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.btnaddegis);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblTab);
            this.panel1.Controls.Add(this.button16);
            this.panel1.Controls.Add(this.button6);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.buton16);
            this.panel1.Controls.Add(this.button17);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 587);
            this.panel1.Name = "panel1";
            this.panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panel1.Size = new System.Drawing.Size(1523, 288);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
            // 
            // lblcihazid
            // 
            this.lblcihazid.AutoSize = true;
            this.lblcihazid.Location = new System.Drawing.Point(666, 251);
            this.lblcihazid.Name = "lblcihazid";
            this.lblcihazid.Size = new System.Drawing.Size(0, 13);
            this.lblcihazid.TabIndex = 128;
            // 
            // pnladdegis
            // 
            this.pnladdegis.Controls.Add(this.btnklavye);
            this.pnladdegis.Controls.Add(this.btniptal);
            this.pnladdegis.Controls.Add(this.btnadkaydet);
            this.pnladdegis.Controls.Add(this.txtyeniad);
            this.pnladdegis.Controls.Add(this.lbladdegis);
            this.pnladdegis.Location = new System.Drawing.Point(780, 11);
            this.pnladdegis.Name = "pnladdegis";
            this.pnladdegis.Size = new System.Drawing.Size(439, 226);
            this.pnladdegis.TabIndex = 114;
            this.pnladdegis.Visible = false;
            // 
            // btnklavye
            // 
            this.btnklavye.AccessibleName = "";
            this.btnklavye.BackColor = System.Drawing.Color.Transparent;
            this.btnklavye.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnklavye.FlatAppearance.BorderSize = 0;
            this.btnklavye.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnklavye.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnklavye.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnklavye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnklavye.Location = new System.Drawing.Point(202, 105);
            this.btnklavye.Name = "btnklavye";
            this.btnklavye.Size = new System.Drawing.Size(182, 47);
            this.btnklavye.TabIndex = 116;
            this.btnklavye.Text = "Klavye";
            this.btnklavye.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnklavye.UseVisualStyleBackColor = false;
            this.btnklavye.Click += new System.EventHandler(this.btnklavye_Click);
            // 
            // btniptal
            // 
            this.btniptal.AccessibleName = "�ptal";
            this.btniptal.BackColor = System.Drawing.Color.Transparent;
            this.btniptal.BackgroundImage = global::RESISFRONT.Properties.Resources.yuvarlakkursat;
            this.btniptal.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btniptal.FlatAppearance.BorderSize = 0;
            this.btniptal.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btniptal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btniptal.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btniptal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btniptal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btniptal.Location = new System.Drawing.Point(202, 163);
            this.btniptal.Name = "btniptal";
            this.btniptal.Size = new System.Drawing.Size(182, 45);
            this.btniptal.TabIndex = 115;
            this.btniptal.Text = "İptal";
            this.btniptal.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btniptal.UseVisualStyleBackColor = false;
            this.btniptal.Click += new System.EventHandler(this.btniptal_Click);
            // 
            // btnadkaydet
            // 
            this.btnadkaydet.AccessibleName = "Kaydet";
            this.btnadkaydet.BackColor = System.Drawing.Color.Transparent;
            this.btnadkaydet.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnadkaydet.FlatAppearance.BorderSize = 0;
            this.btnadkaydet.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnadkaydet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnadkaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnadkaydet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnadkaydet.Location = new System.Drawing.Point(35, 162);
            this.btnadkaydet.Name = "btnadkaydet";
            this.btnadkaydet.Size = new System.Drawing.Size(161, 47);
            this.btnadkaydet.TabIndex = 114;
            this.btnadkaydet.Text = "Kaydet";
            this.btnadkaydet.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnadkaydet.UseVisualStyleBackColor = false;
            this.btnadkaydet.Click += new System.EventHandler(this.btnadkaydet_Click);
            // 
            // txtyeniad
            // 
            this.txtyeniad.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtyeniad.Location = new System.Drawing.Point(15, 50);
            this.txtyeniad.Name = "txtyeniad";
            this.txtyeniad.Size = new System.Drawing.Size(400, 35);
            this.txtyeniad.TabIndex = 1;
            // 
            // lbladdegis
            // 
            this.lbladdegis.AutoSize = true;
            this.lbladdegis.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbladdegis.Location = new System.Drawing.Point(16, 19);
            this.lbladdegis.Name = "lbladdegis";
            this.lbladdegis.Size = new System.Drawing.Size(128, 16);
            this.lbladdegis.TabIndex = 0;
            this.lbladdegis.Text = "Masa Adı değiştir";
            // 
            // lstLog
            // 
            this.lstLog.FormattingEnabled = true;
            this.lstLog.Location = new System.Drawing.Point(617, 6);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(326, 43);
            this.lstLog.TabIndex = 127;
            this.lstLog.Visible = false;
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(780, 31);
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(267, 206);
            this.txtLog.TabIndex = 126;
            this.txtLog.Text = "";
            this.txtLog.Visible = false;
            // 
            // panel5
            // 
            this.panel5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.panel5.Controls.Add(this.lblsaat);
            this.panel5.Controls.Add(this.label1);
            this.panel5.Controls.Add(this.lblYazici);
            this.panel5.Location = new System.Drawing.Point(1097, 251);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(400, 35);
            this.panel5.TabIndex = 125;
            // 
            // lblsaat
            // 
            this.lblsaat.AutoSize = true;
            this.lblsaat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblsaat.Location = new System.Drawing.Point(323, 10);
            this.lblsaat.Name = "lblsaat";
            this.lblsaat.Size = new System.Drawing.Size(50, 16);
            this.lblsaat.TabIndex = 124;
            this.lblsaat.Text = "label6";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(9, 12);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label1.Size = new System.Drawing.Size(0, 14);
            this.label1.TabIndex = 102;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblYazici
            // 
            this.lblYazici.AutoSize = true;
            this.lblYazici.Location = new System.Drawing.Point(15, 12);
            this.lblYazici.Name = "lblYazici";
            this.lblYazici.Size = new System.Drawing.Size(0, 13);
            this.lblYazici.TabIndex = 104;
            this.lblYazici.Visible = false;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.tabControl1);
            this.panel4.Location = new System.Drawing.Point(5, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(577, 276);
            this.panel4.TabIndex = 123;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(104, 207);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 13);
            this.label5.TabIndex = 108;
            this.label5.Visible = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Left;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(587, 276);
            this.tabControl1.TabIndex = 121;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.btnmasaac);
            this.tabPage1.Controls.Add(this.btnGuncelle);
            this.tabPage1.Controls.Add(this.btnCikis);
            this.tabPage1.Controls.Add(this.btnIade);
            this.tabPage1.Controls.Add(this.btnHizliSatis);
            this.tabPage1.Controls.Add(this.btnPaket);
            this.tabPage1.Controls.Add(this.yemsep);
            this.tabPage1.Controls.Add(this.btnHesapAktar);
            this.tabPage1.Controls.Add(this.btnHesapKapat);
            this.tabPage1.Controls.Add(this.btnnot);
            this.tabPage1.Controls.Add(this.btnUrunEkle);
            this.tabPage1.Controls.Add(this.btnAdisyon);
            this.tabPage1.Controls.Add(this.btnIndirim);
            this.tabPage1.Controls.Add(this.btnAdisyonParcala);
            this.tabPage1.Controls.Add(this.btnGonder);
            this.tabPage1.Controls.Add(this.btnFisBas);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(579, 243);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "MASA İŞLEMLERİ";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnmasaac
            // 
            this.btnmasaac.AccessibleName = "";
            this.btnmasaac.BackColor = System.Drawing.Color.Transparent;
            this.btnmasaac.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnmasaac.BackgroundImage")));
            this.btnmasaac.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnmasaac.FlatAppearance.BorderSize = 0;
            this.btnmasaac.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnmasaac.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnmasaac.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnmasaac.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnmasaac.ForeColor = System.Drawing.Color.Black;
            this.btnmasaac.Location = new System.Drawing.Point(4, 182);
            this.btnmasaac.Name = "btnmasaac";
            this.btnmasaac.Size = new System.Drawing.Size(140, 60);
            this.btnmasaac.TabIndex = 117;
            this.btnmasaac.Text = "MASA EKLE";
            this.btnmasaac.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnmasaac.UseVisualStyleBackColor = false;
            this.btnmasaac.Visible = false;
            this.btnmasaac.Click += new System.EventHandler(this.btnmasaac_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.AccessibleName = "GUNCELLE";
            this.btnGuncelle.BackColor = System.Drawing.Color.White;
            this.btnGuncelle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnGuncelle.BackgroundImage")));
            this.btnGuncelle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnGuncelle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.Color.Black;
            this.btnGuncelle.Location = new System.Drawing.Point(438, 63);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(140, 60);
            this.btnGuncelle.TabIndex = 5;
            this.btnGuncelle.Text = "GÜNCELLE";
            this.btnGuncelle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click_1);
            this.btnGuncelle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnGuncelle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnCikis
            // 
            this.btnCikis.AccessibleName = "CIKIS";
            this.btnCikis.BackColor = System.Drawing.Color.Transparent;
            this.btnCikis.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCikis.BackgroundImage")));
            this.btnCikis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCikis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.Black;
            this.btnCikis.Location = new System.Drawing.Point(438, 187);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(140, 60);
            this.btnCikis.TabIndex = 1;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.button1_Click);
            this.btnCikis.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnCikis.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnIade
            // 
            this.btnIade.AccessibleName = "IADE";
            this.btnIade.BackColor = System.Drawing.Color.Transparent;
            this.btnIade.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.btnIade.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnIade.FlatAppearance.BorderSize = 0;
            this.btnIade.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnIade.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnIade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIade.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIade.ForeColor = System.Drawing.Color.Black;
            this.btnIade.Location = new System.Drawing.Point(438, -1);
            this.btnIade.Name = "btnIade";
            this.btnIade.Size = new System.Drawing.Size(140, 60);
            this.btnIade.TabIndex = 2;
            this.btnIade.Text = "İADE";
            this.btnIade.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnIade.UseVisualStyleBackColor = false;
            this.btnIade.Click += new System.EventHandler(this.btnIade_Click);
            this.btnIade.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnIade.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnHizliSatis
            // 
            this.btnHizliSatis.AccessibleName = "HIZLI_SATIS";
            this.btnHizliSatis.BackColor = System.Drawing.Color.Transparent;
            this.btnHizliSatis.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.btnHizliSatis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHizliSatis.FlatAppearance.BorderSize = 0;
            this.btnHizliSatis.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnHizliSatis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnHizliSatis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHizliSatis.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHizliSatis.ForeColor = System.Drawing.Color.Black;
            this.btnHizliSatis.Location = new System.Drawing.Point(293, -1);
            this.btnHizliSatis.Name = "btnHizliSatis";
            this.btnHizliSatis.Size = new System.Drawing.Size(140, 60);
            this.btnHizliSatis.TabIndex = 6;
            this.btnHizliSatis.Text = "HIZLI SATIŞ";
            this.btnHizliSatis.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnHizliSatis.UseVisualStyleBackColor = false;
            this.btnHizliSatis.Click += new System.EventHandler(this.button7_Click);
            this.btnHizliSatis.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnHizliSatis.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnPaket
            // 
            this.btnPaket.AccessibleName = "PAKET";
            this.btnPaket.BackColor = System.Drawing.Color.Transparent;
            this.btnPaket.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.btnPaket.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPaket.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnPaket.FlatAppearance.BorderSize = 0;
            this.btnPaket.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnPaket.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnPaket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaket.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPaket.ForeColor = System.Drawing.Color.Black;
            this.btnPaket.Location = new System.Drawing.Point(148, -1);
            this.btnPaket.Name = "btnPaket";
            this.btnPaket.Size = new System.Drawing.Size(140, 60);
            this.btnPaket.TabIndex = 7;
            this.btnPaket.Text = "PAKET";
            this.btnPaket.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPaket.UseVisualStyleBackColor = false;
            this.btnPaket.Click += new System.EventHandler(this.button8_Click);
            this.btnPaket.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnPaket.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // yemsep
            // 
            this.yemsep.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.yemsep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.yemsep.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.yemsep.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.yemsep.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.yemsep.Location = new System.Drawing.Point(293, 187);
            this.yemsep.Name = "yemsep";
            this.yemsep.Size = new System.Drawing.Size(139, 61);
            this.yemsep.TabIndex = 61;
            this.yemsep.Text = "YEMEK SEPETİ";
            this.yemsep.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.yemsep.Click += new System.EventHandler(this.yemsep_Click);
            // 
            // btnHesapAktar
            // 
            this.btnHesapAktar.AccessibleName = "HESAP_AKTAR";
            this.btnHesapAktar.BackColor = System.Drawing.Color.Transparent;
            this.btnHesapAktar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnHesapAktar.BackgroundImage")));
            this.btnHesapAktar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHesapAktar.FlatAppearance.BorderSize = 0;
            this.btnHesapAktar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnHesapAktar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnHesapAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHesapAktar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHesapAktar.ForeColor = System.Drawing.Color.Black;
            this.btnHesapAktar.Location = new System.Drawing.Point(293, 124);
            this.btnHesapAktar.Name = "btnHesapAktar";
            this.btnHesapAktar.Size = new System.Drawing.Size(140, 60);
            this.btnHesapAktar.TabIndex = 8;
            this.btnHesapAktar.Text = "HESAP AKTAR";
            this.btnHesapAktar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnHesapAktar.UseVisualStyleBackColor = false;
            this.btnHesapAktar.Click += new System.EventHandler(this.btnHesapAktar_Click);
            this.btnHesapAktar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnHesapAktar.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnHesapKapat
            // 
            this.btnHesapKapat.AccessibleName = "HESAP_KAPAT";
            this.btnHesapKapat.BackColor = System.Drawing.Color.Transparent;
            this.btnHesapKapat.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnHesapKapat.BackgroundImage")));
            this.btnHesapKapat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHesapKapat.FlatAppearance.BorderSize = 0;
            this.btnHesapKapat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnHesapKapat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnHesapKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHesapKapat.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHesapKapat.ForeColor = System.Drawing.Color.Black;
            this.btnHesapKapat.Location = new System.Drawing.Point(4, 63);
            this.btnHesapKapat.Name = "btnHesapKapat";
            this.btnHesapKapat.Size = new System.Drawing.Size(140, 60);
            this.btnHesapKapat.TabIndex = 9;
            this.btnHesapKapat.Text = "HESAP KAPAT";
            this.btnHesapKapat.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnHesapKapat.UseVisualStyleBackColor = false;
            this.btnHesapKapat.Click += new System.EventHandler(this.btnHesapKapat_Click);
            this.btnHesapKapat.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnHesapKapat.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnnot
            // 
            this.btnnot.AccessibleName = "";
            this.btnnot.BackColor = System.Drawing.Color.Transparent;
            this.btnnot.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnnot.BackgroundImage")));
            this.btnnot.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnnot.FlatAppearance.BorderSize = 0;
            this.btnnot.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnnot.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnnot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnnot.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnnot.ForeColor = System.Drawing.Color.Black;
            this.btnnot.Location = new System.Drawing.Point(148, 187);
            this.btnnot.Name = "btnnot";
            this.btnnot.Size = new System.Drawing.Size(140, 60);
            this.btnnot.TabIndex = 116;
            this.btnnot.Text = "NOT";
            this.btnnot.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnnot.UseVisualStyleBackColor = false;
            this.btnnot.Click += new System.EventHandler(this.btnnot_Click);
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.AccessibleName = "URUN_EKLE";
            this.btnUrunEkle.BackColor = System.Drawing.Color.Transparent;
            this.btnUrunEkle.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnUrunEkle.BackgroundImage")));
            this.btnUrunEkle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnUrunEkle.FlatAppearance.BorderSize = 0;
            this.btnUrunEkle.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnUrunEkle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnUrunEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUrunEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunEkle.ForeColor = System.Drawing.Color.Black;
            this.btnUrunEkle.Location = new System.Drawing.Point(148, 63);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(140, 60);
            this.btnUrunEkle.TabIndex = 10;
            this.btnUrunEkle.Text = "ÜRÜN EKLE";
            this.btnUrunEkle.UseVisualStyleBackColor = false;
            this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);
            this.btnUrunEkle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnUrunEkle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnAdisyon
            // 
            this.btnAdisyon.AccessibleName = "ADISYON";
            this.btnAdisyon.BackColor = System.Drawing.Color.Transparent;
            this.btnAdisyon.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.btnAdisyon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdisyon.FlatAppearance.BorderSize = 0;
            this.btnAdisyon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAdisyon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnAdisyon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdisyon.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdisyon.ForeColor = System.Drawing.Color.Black;
            this.btnAdisyon.Location = new System.Drawing.Point(4, 0);
            this.btnAdisyon.Name = "btnAdisyon";
            this.btnAdisyon.Size = new System.Drawing.Size(140, 60);
            this.btnAdisyon.TabIndex = 11;
            this.btnAdisyon.Text = "ADİSYON";
            this.btnAdisyon.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdisyon.UseVisualStyleBackColor = false;
            this.btnAdisyon.Click += new System.EventHandler(this.btnAdisyon_Click);
            this.btnAdisyon.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnAdisyon.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnIndirim
            // 
            this.btnIndirim.AccessibleName = "INDIRIM";
            this.btnIndirim.BackColor = System.Drawing.Color.Transparent;
            this.btnIndirim.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnIndirim.BackgroundImage")));
            this.btnIndirim.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnIndirim.FlatAppearance.BorderSize = 0;
            this.btnIndirim.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnIndirim.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnIndirim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIndirim.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIndirim.ForeColor = System.Drawing.Color.Black;
            this.btnIndirim.Location = new System.Drawing.Point(4, 124);
            this.btnIndirim.Name = "btnIndirim";
            this.btnIndirim.Size = new System.Drawing.Size(140, 60);
            this.btnIndirim.TabIndex = 12;
            this.btnIndirim.Text = "İNDİRİM";
            this.btnIndirim.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnIndirim.UseVisualStyleBackColor = false;
            this.btnIndirim.Click += new System.EventHandler(this.button13_Click);
            this.btnIndirim.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnIndirim.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnAdisyonParcala
            // 
            this.btnAdisyonParcala.AccessibleName = "";
            this.btnAdisyonParcala.BackColor = System.Drawing.Color.Transparent;
            this.btnAdisyonParcala.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnAdisyonParcala.BackgroundImage")));
            this.btnAdisyonParcala.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdisyonParcala.FlatAppearance.BorderSize = 0;
            this.btnAdisyonParcala.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAdisyonParcala.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnAdisyonParcala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdisyonParcala.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAdisyonParcala.ForeColor = System.Drawing.Color.Black;
            this.btnAdisyonParcala.Location = new System.Drawing.Point(148, 124);
            this.btnAdisyonParcala.Name = "btnAdisyonParcala";
            this.btnAdisyonParcala.Size = new System.Drawing.Size(140, 60);
            this.btnAdisyonParcala.TabIndex = 13;
            this.btnAdisyonParcala.Text = "MASA DETAY";
            this.btnAdisyonParcala.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAdisyonParcala.UseVisualStyleBackColor = false;
            this.btnAdisyonParcala.Click += new System.EventHandler(this.btnAdisyonParcala_Click);
            this.btnAdisyonParcala.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnAdisyonParcala.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnGonder
            // 
            this.btnGonder.AccessibleName = "GONDER";
            this.btnGonder.BackColor = System.Drawing.Color.Transparent;
            this.btnGonder.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnGonder.BackgroundImage")));
            this.btnGonder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGonder.FlatAppearance.BorderSize = 0;
            this.btnGonder.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnGonder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnGonder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGonder.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGonder.ForeColor = System.Drawing.Color.Black;
            this.btnGonder.Location = new System.Drawing.Point(293, 63);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(140, 60);
            this.btnGonder.TabIndex = 3;
            this.btnGonder.Text = "GÖNDER";
            this.btnGonder.UseVisualStyleBackColor = false;
            this.btnGonder.Click += new System.EventHandler(this.button3_Click);
            this.btnGonder.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnGonder.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // btnFisBas
            // 
            this.btnFisBas.AccessibleName = "";
            this.btnFisBas.BackColor = System.Drawing.Color.Transparent;
            this.btnFisBas.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnFisBas.BackgroundImage")));
            this.btnFisBas.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFisBas.FlatAppearance.BorderSize = 0;
            this.btnFisBas.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnFisBas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnFisBas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFisBas.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFisBas.ForeColor = System.Drawing.Color.Black;
            this.btnFisBas.Location = new System.Drawing.Point(438, 124);
            this.btnFisBas.Name = "btnFisBas";
            this.btnFisBas.Size = new System.Drawing.Size(140, 60);
            this.btnFisBas.TabIndex = 4;
            this.btnFisBas.Text = "MASA AD DEĞİŞTİR";
            this.btnFisBas.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnFisBas.UseVisualStyleBackColor = false;
            this.btnFisBas.Click += new System.EventHandler(this.button4_Click);
            this.btnFisBas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button12_MouseDown);
            this.btnFisBas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button12_MouseUp);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnzraporu);
            this.tabPage2.Controls.Add(this.btnKuberDegistir);
            this.tabPage2.Controls.Add(this.button8);
            this.tabPage2.Controls.Add(this.button7);
            this.tabPage2.Controls.Add(this.btngider);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(579, 243);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "DİĞER İŞLEMLER";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnzraporu
            // 
            this.btnzraporu.AccessibleName = "";
            this.btnzraporu.BackColor = System.Drawing.Color.Transparent;
            this.btnzraporu.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.btnzraporu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnzraporu.FlatAppearance.BorderSize = 0;
            this.btnzraporu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnzraporu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnzraporu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnzraporu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnzraporu.ForeColor = System.Drawing.Color.Black;
            this.btnzraporu.Location = new System.Drawing.Point(6, 84);
            this.btnzraporu.Name = "btnzraporu";
            this.btnzraporu.Size = new System.Drawing.Size(140, 60);
            this.btnzraporu.TabIndex = 116;
            this.btnzraporu.Text = "Z RAPORU";
            this.btnzraporu.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnzraporu.UseVisualStyleBackColor = false;
            this.btnzraporu.Click += new System.EventHandler(this.btnzraporu_Click);
            // 
            // btnKuberDegistir
            // 
            this.btnKuberDegistir.AccessibleName = "";
            this.btnKuberDegistir.BackColor = System.Drawing.Color.Transparent;
            this.btnKuberDegistir.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.btnKuberDegistir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnKuberDegistir.FlatAppearance.BorderSize = 0;
            this.btnKuberDegistir.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnKuberDegistir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnKuberDegistir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKuberDegistir.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKuberDegistir.ForeColor = System.Drawing.Color.Black;
            this.btnKuberDegistir.Location = new System.Drawing.Point(152, 84);
            this.btnKuberDegistir.Name = "btnKuberDegistir";
            this.btnKuberDegistir.Size = new System.Drawing.Size(140, 60);
            this.btnKuberDegistir.TabIndex = 117;
            this.btnKuberDegistir.Text = "KUVER DEĞİŞTİR";
            this.btnKuberDegistir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnKuberDegistir.UseVisualStyleBackColor = false;
            this.btnKuberDegistir.Click += new System.EventHandler(this.btnKuberDegistir_Click);
            // 
            // button8
            // 
            this.button8.AccessibleName = "";
            this.button8.BackColor = System.Drawing.Color.Transparent;
            this.button8.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.button8.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button8.FlatAppearance.BorderSize = 0;
            this.button8.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button8.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button8.ForeColor = System.Drawing.Color.Black;
            this.button8.Location = new System.Drawing.Point(298, 7);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(140, 60);
            this.button8.TabIndex = 116;
            this.button8.Text = "YAZAR KASA";
            this.button8.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.button8_Click_1);
            // 
            // button7
            // 
            this.button7.AccessibleName = "";
            this.button7.BackColor = System.Drawing.Color.Transparent;
            this.button7.BackgroundImage = global::RESISFRONT.Properties.Resources.mavi;
            this.button7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button7.FlatAppearance.BorderSize = 0;
            this.button7.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button7.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button7.ForeColor = System.Drawing.Color.Black;
            this.button7.Location = new System.Drawing.Point(152, 7);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(140, 60);
            this.button7.TabIndex = 116;
            this.button7.Text = "ADİSYON AÇ";
            this.button7.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click_1);
            // 
            // btngider
            // 
            this.btngider.AccessibleName = "";
            this.btngider.BackColor = System.Drawing.Color.Transparent;
            this.btngider.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btngider.BackgroundImage")));
            this.btngider.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btngider.FlatAppearance.BorderSize = 0;
            this.btngider.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btngider.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btngider.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btngider.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btngider.ForeColor = System.Drawing.Color.Black;
            this.btngider.Location = new System.Drawing.Point(6, 7);
            this.btngider.Name = "btngider";
            this.btngider.Size = new System.Drawing.Size(140, 60);
            this.btngider.TabIndex = 115;
            this.btngider.Text = "GİDER GİRİŞİ";
            this.btngider.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btngider.UseVisualStyleBackColor = false;
            this.btngider.Click += new System.EventHandler(this.btngider_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.Controls.Add(this.lblGuncelle);
            this.panel3.Controls.Add(this.pctLogo);
            this.panel3.Controls.Add(this.pctLogoResis);
            this.panel3.Controls.Add(this.lblkulad);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.lblBolunenAdisyon);
            this.panel3.Controls.Add(this.button2);
            this.panel3.Location = new System.Drawing.Point(1084, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(435, 246);
            this.panel3.TabIndex = 122;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // lblGuncelle
            // 
            this.lblGuncelle.AutoSize = true;
            this.lblGuncelle.Location = new System.Drawing.Point(104, 207);
            this.lblGuncelle.Name = "lblGuncelle";
            this.lblGuncelle.Size = new System.Drawing.Size(0, 13);
            this.lblGuncelle.TabIndex = 108;
            this.lblGuncelle.Visible = false;
            // 
            // pctLogo
            // 
            this.pctLogo.Image = global::RESISFRONT.Properties.Resources.resis41;
            this.pctLogo.Location = new System.Drawing.Point(3, 6);
            this.pctLogo.Name = "pctLogo";
            this.pctLogo.Size = new System.Drawing.Size(400, 133);
            this.pctLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctLogo.TabIndex = 14;
            this.pctLogo.TabStop = false;
            // 
            // pctLogoResis
            // 
            this.pctLogoResis.Image = global::RESISFRONT.Properties.Resources.resis41;
            this.pctLogoResis.Location = new System.Drawing.Point(156, 147);
            this.pctLogoResis.Name = "pctLogoResis";
            this.pctLogoResis.Size = new System.Drawing.Size(247, 86);
            this.pctLogoResis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pctLogoResis.TabIndex = 21;
            this.pctLogoResis.TabStop = false;
            // 
            // lblkulad
            // 
            this.lblkulad.AutoSize = true;
            this.lblkulad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(232)))), ((int)(((byte)(235)))));
            this.lblkulad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblkulad.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblkulad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblkulad.Location = new System.Drawing.Point(18, 219);
            this.lblkulad.Name = "lblkulad";
            this.lblkulad.Size = new System.Drawing.Size(0, 13);
            this.lblkulad.TabIndex = 117;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 103;
            this.label2.Visible = false;
            // 
            // lblBolunenAdisyon
            // 
            this.lblBolunenAdisyon.AutoSize = true;
            this.lblBolunenAdisyon.Location = new System.Drawing.Point(31, 139);
            this.lblBolunenAdisyon.Name = "lblBolunenAdisyon";
            this.lblBolunenAdisyon.Size = new System.Drawing.Size(0, 13);
            this.lblBolunenAdisyon.TabIndex = 107;
            this.lblBolunenAdisyon.Visible = false;
            // 
            // button2
            // 
            this.button2.AccessibleName = "KULLANICI";
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.BackgroundImage = global::RESISFRONT.Properties.Resources.duragan4;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.button2.Enabled = false;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.button2.Location = new System.Drawing.Point(13, 139);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(15, 10);
            this.button2.TabIndex = 112;
            this.button2.Text = "KULANICI";
            this.button2.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(468, 135);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 120;
            this.textBox2.Visible = false;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(1559, 95);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 23);
            this.button5.TabIndex = 119;
            this.button5.Text = "button4";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Visible = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(1559, 147);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 119;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Visible = false;
            this.button4.Click += new System.EventHandler(this.button4_Click_2);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(444, 178);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 118;
            this.comboBox1.Visible = false;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // btnaddegis
            // 
            this.btnaddegis.AccessibleName = "";
            this.btnaddegis.BackColor = System.Drawing.Color.Transparent;
            this.btnaddegis.BackgroundImage = global::RESISFRONT.Properties.Resources.duragan4;
            this.btnaddegis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnaddegis.FlatAppearance.BorderSize = 0;
            this.btnaddegis.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnaddegis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Linen;
            this.btnaddegis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnaddegis.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnaddegis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnaddegis.Location = new System.Drawing.Point(1543, 35);
            this.btnaddegis.Name = "btnaddegis";
            this.btnaddegis.Size = new System.Drawing.Size(150, 80);
            this.btnaddegis.TabIndex = 113;
            this.btnaddegis.Text = "AD DE���T�R";
            this.btnaddegis.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnaddegis.UseVisualStyleBackColor = false;
            this.btnaddegis.Visible = false;
            this.btnaddegis.Click += new System.EventHandler(this.btnaddegis_Click);
            this.btnaddegis.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnaddegis_MouseDown);
            this.btnaddegis.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnaddegis_MouseUp);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1651, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 111;
            this.label4.Text = "label4";
            this.label4.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1575, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 110;
            this.label3.Text = "label3";
            this.label3.Visible = false;
            // 
            // lblTab
            // 
            this.lblTab.AutoSize = true;
            this.lblTab.ForeColor = System.Drawing.Color.Black;
            this.lblTab.Location = new System.Drawing.Point(543, 136);
            this.lblTab.Name = "lblTab";
            this.lblTab.Size = new System.Drawing.Size(0, 13);
            this.lblTab.TabIndex = 109;
            this.lblTab.Visible = false;
            // 
            // button16
            // 
            this.button16.BackColor = System.Drawing.Color.White;
            this.button16.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            this.button16.FlatAppearance.BorderSize = 2;
            this.button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button16.ForeColor = System.Drawing.Color.Black;
            this.button16.Image = global::RESISFRONT.Properties.Resources._8;
            this.button16.Location = new System.Drawing.Point(1526, 186);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(69, 70);
            this.button16.TabIndex = 18;
            this.button16.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button16.UseVisualStyleBackColor = false;
            this.button16.Visible = false;
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.Transparent;
            this.button6.BackgroundImage = global::RESISFRONT.Properties.Resources.yuvarlaks;
            this.button6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button6.FlatAppearance.BorderSize = 10;
            this.button6.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button6.Location = new System.Drawing.Point(1693, 172);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(79, 77);
            this.button6.TabIndex = 0;
            this.button6.Text = "MASA1";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Visible = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(1601, 229);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(98, 20);
            this.textBox1.TabIndex = 20;
            this.textBox1.Visible = false;
            // 
            // buton16
            // 
            this.buton16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.buton16.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.buton16.ForeColor = System.Drawing.Color.LightGray;
            this.buton16.Image = global::RESISFRONT.Properties.Resources.isik;
            this.buton16.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.buton16.Location = new System.Drawing.Point(1532, 181);
            this.buton16.Name = "buton16";
            this.buton16.Size = new System.Drawing.Size(142, 42);
            this.buton16.TabIndex = 16;
            this.buton16.Text = "�RNEK BUTON";
            this.buton16.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buton16.UseVisualStyleBackColor = false;
            this.buton16.Visible = false;
            this.buton16.Click += new System.EventHandler(this.buton16_Click);
            // 
            // button17
            // 
            this.button17.BackColor = System.Drawing.Color.White;
            this.button17.BackgroundImage = global::RESISFRONT.Properties.Resources.grann;
            this.button17.FlatAppearance.BorderSize = 2;
            this.button17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button17.ForeColor = System.Drawing.Color.Black;
            this.button17.Image = global::RESISFRONT.Properties.Resources._4;
            this.button17.Location = new System.Drawing.Point(1532, 181);
            this.button17.Name = "button17";
            this.button17.Size = new System.Drawing.Size(69, 70);
            this.button17.TabIndex = 19;
            this.button17.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button17.UseVisualStyleBackColor = false;
            this.button17.Visible = false;
            // 
            // listGelen
            // 
            this.listGelen.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHat,
            this.columnSaat,
            this.columnNumara,
            this.index,
            this.columnHeader1});
            this.listGelen.FullRowSelect = true;
            this.listGelen.GridLines = true;
            this.listGelen.HideSelection = false;
            this.listGelen.Location = new System.Drawing.Point(1240, 578);
            this.listGelen.Name = "listGelen";
            this.listGelen.Size = new System.Drawing.Size(239, 141);
            this.listGelen.TabIndex = 5;
            this.listGelen.UseCompatibleStateImageBehavior = false;
            this.listGelen.View = System.Windows.Forms.View.Details;
            // 
            // columnHat
            // 
            this.columnHat.Tag = "HAT_KISALTMA";
            this.columnHat.Text = "H";
            this.columnHat.Width = 25;
            // 
            // columnSaat
            // 
            this.columnSaat.Tag = "SAAT";
            this.columnSaat.Text = "SAAT";
            this.columnSaat.Width = 50;
            // 
            // columnNumara
            // 
            this.columnNumara.Tag = "TELEFON";
            this.columnNumara.Text = "TELEFON";
            this.columnNumara.Width = 85;
            // 
            // index
            // 
            this.index.Text = "index";
            this.index.Width = 0;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Tag = "MUSTERI";
            this.columnHeader1.Text = "M��TER�";
            this.columnHeader1.Width = 75;
            // 
            // tmryemeksepetikontrol
            // 
            this.tmryemeksepetikontrol.Interval = 10000;
            this.tmryemeksepetikontrol.Tick += new System.EventHandler(this.tmryemeksepetikontrol_Tick);
            // 
            // timer1
            // 
            this.timer1.Interval = 10000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // printDocument3
            // 
            this.printDocument3.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument3_PrintPage);
            // 
            // tbkat
            // 
            this.tbkat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbkat.Location = new System.Drawing.Point(0, 0);
            this.tbkat.Name = "tbkat";
            this.tbkat.SelectedIndex = 0;
            this.tbkat.Size = new System.Drawing.Size(1523, 875);
            this.tbkat.TabIndex = 2;
            this.tbkat.SelectedIndexChanged += new System.EventHandler(this.tbkat_SelectedIndexChanged);
            this.tbkat.TabIndexChanged += new System.EventHandler(this.tbkat_TabIndexChanged);
            this.tbkat.MouseEnter += new System.EventHandler(this.tbkat_MouseEnter);
            this.tbkat.MouseMove += new System.Windows.Forms.MouseEventHandler(this.tbkat_MouseMove);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.pnKat);
            this.panel2.Controls.Add(this.tbkat);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1523, 875);
            this.panel2.TabIndex = 6;
            // 
            // pnKat
            // 
            this.pnKat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnKat.ForeColor = System.Drawing.Color.White;
            this.pnKat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnKat.Controls.Add(this.button3);
            this.pnKat.Controls.Add(this.button1);
            this.pnKat.Controls.Add(this.btnKatGoster);
            this.pnKat.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnKat.Location = new System.Drawing.Point(0, 0);
            this.pnKat.Name = "pnKat";
            this.pnKat.Size = new System.Drawing.Size(1523, 52);
            this.pnKat.TabIndex = 3;
            this.pnKat.Paint += new System.Windows.Forms.PaintEventHandler(this.pnKat_Paint);
            this.pnKat.MouseLeave += new System.EventHandler(this.pnKat_MouseLeave);
            this.pnKat.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnKat_MouseMove);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(65)))), ((int)(((byte)(52)))));
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(112)))), ((int)(((byte)(99)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Verdana", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(807, 0);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(52, 52);
            this.button3.TabIndex = 7;
            this.button3.Text = "✕";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(90)))), ((int)(((byte)(115)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Verdana", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(859, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(52, 52);
            this.button1.TabIndex = 6;
            this.button1.Text = "─";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnKatGoster
            // 
            this.btnKatGoster.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnKatGoster.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnKatGoster.FlatAppearance.BorderSize = 0;
            this.btnKatGoster.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.btnKatGoster.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(75)))), ((int)(((byte)(96)))));
            this.btnKatGoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatGoster.Font = new System.Drawing.Font("Verdana", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKatGoster.ForeColor = System.Drawing.Color.White;
            this.btnKatGoster.Location = new System.Drawing.Point(7, 0);
            this.btnKatGoster.Name = "btnKatGoster";
            this.btnKatGoster.Size = new System.Drawing.Size(200, 52);
            this.btnKatGoster.TabIndex = 0;
            this.btnKatGoster.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKatGoster.UseVisualStyleBackColor = false;
            this.btnKatGoster.Click += new System.EventHandler(this.btnKatGoster_Click);
            this.btnKatGoster.MouseLeave += new System.EventHandler(this.btnKatGoster_MouseLeave);
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // saleTimer
            // 
            this.saleTimer.Enabled = true;
            this.saleTimer.Interval = 3000;
            this.saleTimer.Tick += new System.EventHandler(this.saleTimer_Tick);
            // 
            // frmAnaForm
            // 
            this.AccessibleName = "";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1523, 875);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.listGelen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RES�S 2009";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Activated += new System.EventHandler(this.frmAnaForm_Activated);
            this.Deactivate += new System.EventHandler(this.frmAnaForm_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAnaForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmAnaForm_FormClosed);
            this.Load += new System.EventHandler(this.frmAnaForm_Load);
            this.Shown += new System.EventHandler(this.frmAnaForm_Shown);
            this.Leave += new System.EventHandler(this.frmAnaForm_Leave);
            this.MouseHover += new System.EventHandler(this.frmAnaForm_MouseHover);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.frmAnaForm_MouseMove);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnladdegis.ResumeLayout(false);
            this.pnladdegis.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pctLogoResis)).EndInit();
            this.panel2.ResumeLayout(false);
            this.pnKat.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.PictureBox pctLogo;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnIade;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Button btnFisBas;
        private System.Windows.Forms.Button btnHizliSatis;
        private System.Windows.Forms.Button btnPaket;
        private System.Windows.Forms.Button btnHesapAktar;
        private System.Windows.Forms.Button btnHesapKapat;
        private System.Windows.Forms.Button btnUrunEkle;
        private System.Windows.Forms.Button btnAdisyon;
        private System.Windows.Forms.Button btnIndirim;
        private System.Windows.Forms.Button btnAdisyonParcala;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button buton16;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.Button button17;
        private System.Windows.Forms.TextBox textBox1;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Windows.Forms.PictureBox pctLogoResis;
       // private Ax_CIDshowPlus.AxCIDshowPlus callerId;
      // private _CIDshowPlus.CIDshowPlus callerId;
        private System.Windows.Forms.Timer tmCallerId;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Data.SqlClient.SqlCommand sqlCom;
        public System.Windows.Forms.Label label2;
        private System.Windows.Forms.Timer TmRefresh;
        private System.Windows.Forms.Label lblYazici;
        public System.Windows.Forms.Label lblBolunenAdisyon;
        private System.Windows.Forms.Button btnGuncelle;
        public System.Windows.Forms.Label lblGuncelle;
        public System.Windows.Forms.Label lblTab;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Timer tmScreen;
        public System.Windows.Forms.Label label1;
        private System.Drawing.Printing.PrintDocument printDocument2;
        private System.Windows.Forms.Button btnaddegis;
        private System.Windows.Forms.Panel pnladdegis;
        private System.Windows.Forms.TextBox txtyeniad;
        private System.Windows.Forms.Label lbladdegis;
        private System.Windows.Forms.Button btniptal;
        private System.Windows.Forms.Button btnadkaydet;
        private System.Data.SqlClient.SqlConnection sqlconyesil;
        private System.Windows.Forms.Button btngider;
        private System.Windows.Forms.Button btnnot;
        public System.Windows.Forms.ListView listGelen;
        private System.Windows.Forms.ColumnHeader columnHat;
        private System.Windows.Forms.ColumnHeader columnSaat;
        private System.Windows.Forms.ColumnHeader columnNumara;
        private System.Windows.Forms.ColumnHeader index;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.Label lblkulad;
        private System.Windows.Forms.Timer tmryemeksepetikontrol;
        private System.Windows.Forms.Button yemsep;
        private System.Windows.Forms.Timer timer1;
        private System.Drawing.Printing.PrintDocument printDocument3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Panel pnKat;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnKatGoster;
        private System.Windows.Forms.TabControl tbkat;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblsaat;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button btnzraporu;
        private System.Windows.Forms.Button btnKuberDegistir;
        private System.Windows.Forms.Button btnmasaac;
        private System.Windows.Forms.Timer saleTimer;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Label lblcihazid;
        private System.Windows.Forms.Button btnklavye;
    }
}

