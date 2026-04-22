namespace RESISFRONT
{
    partial class frmHesapAktar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHesapAktar));
            this.pnForm = new System.Windows.Forms.Panel();
            this.tabForm = new System.Windows.Forms.TabControl();
            this.tabBir = new System.Windows.Forms.TabPage();
            this.pnListe = new System.Windows.Forms.Panel();
            this.pnAlt = new System.Windows.Forms.Panel();
            this.btnKatListe = new System.Windows.Forms.Button();
            this.btnIptal = new System.Windows.Forms.Button();
            this.pnBaslik = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.tabIki = new System.Windows.Forms.TabPage();
            this.btnGeri = new System.Windows.Forms.Button();
            this.btnIptal2 = new System.Windows.Forms.Button();
            this.btnHedefSec = new System.Windows.Forms.Button();
            this.groupAktarimTur = new System.Windows.Forms.GroupBox();
            this.listAktarUrun = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listMasaUrun = new System.Windows.Forms.ListView();
            this.columnID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnAD = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMIKTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTUTAR = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnTIP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnDURUM = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnURUNID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnKATEGORI = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.radioTek = new System.Windows.Forms.RadioButton();
            this.radioTum = new System.Windows.Forms.RadioButton();
            this.lblBaslik2 = new System.Windows.Forms.Label();
            this.sqlCmd = new System.Data.SqlClient.SqlCommand();
            this.sqlCon = new System.Data.SqlClient.SqlConnection();
            this.sqlAdp = new System.Data.SqlClient.SqlDataAdapter();
            this.sqlDeleteCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlInsertCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
            this.pnForm.SuspendLayout();
            this.tabForm.SuspendLayout();
            this.tabBir.SuspendLayout();
            this.pnAlt.SuspendLayout();
            this.pnBaslik.SuspendLayout();
            this.tabIki.SuspendLayout();
            this.groupAktarimTur.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnForm
            // 
            this.pnForm.Controls.Add(this.tabForm);
            this.pnForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnForm.Location = new System.Drawing.Point(0, 0);
            this.pnForm.Name = "pnForm";
            this.pnForm.Size = new System.Drawing.Size(1024, 700);
            this.pnForm.TabIndex = 0;
            // 
            // tabForm
            // 
            this.tabForm.Controls.Add(this.tabBir);
            this.tabForm.Controls.Add(this.tabIki);
            this.tabForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabForm.ItemSize = new System.Drawing.Size(0, 1);
            this.tabForm.Location = new System.Drawing.Point(0, 0);
            this.tabForm.Name = "tabForm";
            this.tabForm.SelectedIndex = 0;
            this.tabForm.Size = new System.Drawing.Size(1024, 700);
            this.tabForm.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabForm.TabIndex = 0;
            // 
            // tabBir
            // 
            this.tabBir.Controls.Add(this.pnListe);
            this.tabBir.Controls.Add(this.pnAlt);
            this.tabBir.Controls.Add(this.pnBaslik);
            this.tabBir.Location = new System.Drawing.Point(4, 22);
            this.tabBir.Name = "tabBir";
            this.tabBir.Padding = new System.Windows.Forms.Padding(3);
            this.tabBir.Size = new System.Drawing.Size(1016, 674);
            this.tabBir.TabIndex = 0;
            this.tabBir.Text = "tabPage1";
            this.tabBir.UseVisualStyleBackColor = true;
            // 
            // pnListe
            // 
            this.pnListe.AutoScroll = true;
            this.pnListe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnListe.Location = new System.Drawing.Point(3, 42);
            this.pnListe.Name = "pnListe";
            this.pnListe.Size = new System.Drawing.Size(1010, 546);
            this.pnListe.TabIndex = 3;
            // 
            // pnAlt
            // 
            this.pnAlt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnAlt.Controls.Add(this.btnKatListe);
            this.pnAlt.Controls.Add(this.btnIptal);
            this.pnAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnAlt.Location = new System.Drawing.Point(3, 419);
            this.pnAlt.Name = "pnAlt";
            this.pnAlt.Size = new System.Drawing.Size(1010, 83);
            this.pnAlt.TabIndex = 2;
            // 
            // btnKatListe
            // 
            this.btnKatListe.AccessibleName = "KAT_LISTESI";
            this.btnKatListe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnKatListe.FlatAppearance.BorderSize = 0;
            this.btnKatListe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKatListe.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKatListe.ForeColor = System.Drawing.Color.White;
            this.btnKatListe.Location = new System.Drawing.Point(379, 5);
            this.btnKatListe.Name = "btnKatListe";
            this.btnKatListe.Size = new System.Drawing.Size(163, 70);
            this.btnKatListe.TabIndex = 34;
            this.btnKatListe.Text = "KAT LİSTESİ";
            this.btnKatListe.UseVisualStyleBackColor = false;
            this.btnKatListe.Visible = false;
            this.btnKatListe.Click += new System.EventHandler(this.btnKatListe_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.AccessibleName = "IPTAL";
            this.btnIptal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnIptal.FlatAppearance.BorderSize = 0;
            this.btnIptal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIptal.ForeColor = System.Drawing.Color.White;
            this.btnIptal.Location = new System.Drawing.Point(561, 5);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(162, 70);
            this.btnIptal.TabIndex = 33;
            this.btnIptal.Text = "İPTAL";
            this.btnIptal.UseVisualStyleBackColor = false;
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            // 
            // pnBaslik
            // 
            this.pnBaslik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnBaslik.Controls.Add(this.lblBaslik);
            this.pnBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnBaslik.Location = new System.Drawing.Point(3, 3);
            this.pnBaslik.Name = "pnBaslik";
            this.pnBaslik.Size = new System.Drawing.Size(1010, 39);
            this.pnBaslik.TabIndex = 1;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.Red;
            this.lblBaslik.Location = new System.Drawing.Point(10, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(990, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabIki
            // 
            this.tabIki.Controls.Add(this.btnGeri);
            this.tabIki.Controls.Add(this.btnIptal2);
            this.tabIki.Controls.Add(this.btnHedefSec);
            this.tabIki.Controls.Add(this.groupAktarimTur);
            this.tabIki.Controls.Add(this.lblBaslik2);
            this.tabIki.Location = new System.Drawing.Point(4, 22);
            this.tabIki.Name = "tabIki";
            this.tabIki.Padding = new System.Windows.Forms.Padding(3);
            this.tabIki.Size = new System.Drawing.Size(1016, 674);
            this.tabIki.TabIndex = 1;
            this.tabIki.Text = "tabPage2";
            this.tabIki.UseVisualStyleBackColor = true;
            // 
            // btnGeri
            // 
            this.btnGeri.AccessibleName = "GERI_DON";
            this.btnGeri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnGeri.FlatAppearance.BorderSize = 0;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(668, 590);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(162, 70);
            this.btnGeri.TabIndex = 36;
            this.btnGeri.Text = "GERİ DÖN";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // btnIptal2
            // 
            this.btnIptal2.AccessibleName = "IPTAL";
            this.btnIptal2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIptal2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnIptal2.FlatAppearance.BorderSize = 0;
            this.btnIptal2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIptal2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnIptal2.ForeColor = System.Drawing.Color.White;
            this.btnIptal2.Location = new System.Drawing.Point(842, 590);
            this.btnIptal2.Name = "btnIptal2";
            this.btnIptal2.Size = new System.Drawing.Size(162, 70);
            this.btnIptal2.TabIndex = 35;
            this.btnIptal2.Text = "İPTAL";
            this.btnIptal2.UseVisualStyleBackColor = false;
            this.btnIptal2.Click += new System.EventHandler(this.btnIptal2_Click);
            // 
            // btnHedefSec
            // 
            this.btnHedefSec.AccessibleName = "HEDEF_MASA";
            this.btnHedefSec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHedefSec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnHedefSec.FlatAppearance.BorderSize = 0;
            this.btnHedefSec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHedefSec.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHedefSec.ForeColor = System.Drawing.Color.White;
            this.btnHedefSec.Location = new System.Drawing.Point(212, 590);
            this.btnHedefSec.Name = "btnHedefSec";
            this.btnHedefSec.Size = new System.Drawing.Size(162, 70);
            this.btnHedefSec.TabIndex = 34;
            this.btnHedefSec.Text = "HEDEF MASA";
            this.btnHedefSec.UseVisualStyleBackColor = false;
            this.btnHedefSec.Click += new System.EventHandler(this.btnHedefSec_Click);
            // 
            // groupAktarimTur
            // 
            this.groupAktarimTur.Controls.Add(this.listAktarUrun);
            this.groupAktarimTur.Controls.Add(this.listMasaUrun);
            this.groupAktarimTur.Controls.Add(this.radioTek);
            this.groupAktarimTur.Controls.Add(this.radioTum);
            this.groupAktarimTur.Location = new System.Drawing.Point(17, 50);
            this.groupAktarimTur.Name = "groupAktarimTur";
            this.groupAktarimTur.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupAktarimTur.Size = new System.Drawing.Size(986, 520);
            this.groupAktarimTur.TabIndex = 2;
            this.groupAktarimTur.TabStop = false;
            // 
            // listAktarUrun
            // 
            this.listAktarUrun.BackColor = System.Drawing.Color.White;
            this.listAktarUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listAktarUrun.CheckBoxes = true;
            this.listAktarUrun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8});
            this.listAktarUrun.Enabled = false;
            this.listAktarUrun.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listAktarUrun.FullRowSelect = true;
            this.listAktarUrun.GridLines = true;
            this.listAktarUrun.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listAktarUrun.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listAktarUrun.Location = new System.Drawing.Point(495, 84);
            this.listAktarUrun.Name = "listAktarUrun";
            this.listAktarUrun.Size = new System.Drawing.Size(470, 420);
            this.listAktarUrun.TabIndex = 30;
            this.listAktarUrun.UseCompatibleStateImageBehavior = false;
            this.listAktarUrun.View = System.Windows.Forms.View.Details;
            this.listAktarUrun.DoubleClick += new System.EventHandler(this.listAktarUrun_DoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "id";
            this.columnHeader1.Width = 0;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Tag = "URUN_ADI";
            this.columnHeader2.Text = "ÜRÜN ADI";
            this.columnHeader2.Width = 130;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Tag = "MIKTAR";
            this.columnHeader3.Text = "MİKTAR";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader3.Width = 90;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Tag = "TUTAR";
            this.columnHeader4.Text = "TUTAR";
            this.columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader4.Width = 80;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Tag = "TIP";
            this.columnHeader5.Text = "TİP";
            this.columnHeader5.Width = 0;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "DURUM";
            this.columnHeader6.Width = 0;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "KOD";
            this.columnHeader7.Width = 0;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "KATEGORI";
            this.columnHeader8.Width = 0;
            // 
            // listMasaUrun
            // 
            this.listMasaUrun.BackColor = System.Drawing.Color.White;
            this.listMasaUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listMasaUrun.CheckBoxes = true;
            this.listMasaUrun.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnAD,
            this.columnMIKTAR,
            this.columnTUTAR,
            this.columnTIP,
            this.columnDURUM,
            this.columnURUNID,
            this.columnKATEGORI});
            this.listMasaUrun.Enabled = false;
            this.listMasaUrun.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.listMasaUrun.FullRowSelect = true;
            this.listMasaUrun.GridLines = true;
            this.listMasaUrun.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listMasaUrun.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listMasaUrun.Location = new System.Drawing.Point(33, 84);
            this.listMasaUrun.Name = "listMasaUrun";
            this.listMasaUrun.Size = new System.Drawing.Size(450, 420);
            this.listMasaUrun.TabIndex = 29;
            this.listMasaUrun.UseCompatibleStateImageBehavior = false;
            this.listMasaUrun.View = System.Windows.Forms.View.Details;
            this.listMasaUrun.DoubleClick += new System.EventHandler(this.listMasaUrun_DoubleClick);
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
            this.columnAD.Width = 130;
            // 
            // columnMIKTAR
            // 
            this.columnMIKTAR.Tag = "MIKTAR";
            this.columnMIKTAR.Text = "MİKTAR";
            this.columnMIKTAR.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnMIKTAR.Width = 90;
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
            this.columnTIP.Tag = "TIP";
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
            // radioTek
            // 
            this.radioTek.AccessibleName = "SECILI_URUNLERIN_HESABINI_AKTAR";
            this.radioTek.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioTek.Location = new System.Drawing.Point(13, 53);
            this.radioTek.Name = "radioTek";
            this.radioTek.Size = new System.Drawing.Size(444, 27);
            this.radioTek.TabIndex = 1;
            this.radioTek.TabStop = true;
            this.radioTek.Text = "SEÇİLİ ÜRÜNLERİN HESABINI AKTAR";
            this.radioTek.UseVisualStyleBackColor = true;
            this.radioTek.CheckedChanged += new System.EventHandler(this.radioTek_CheckedChanged);
            // 
            // radioTum
            // 
            this.radioTum.AccessibleName = "TUM_HESABI_AKTAR";
            this.radioTum.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.radioTum.Location = new System.Drawing.Point(13, 20);
            this.radioTum.Name = "radioTum";
            this.radioTum.Size = new System.Drawing.Size(360, 27);
            this.radioTum.TabIndex = 0;
            this.radioTum.TabStop = true;
            this.radioTum.Text = "TÜM HESABI AKTAR";
            this.radioTum.UseVisualStyleBackColor = true;
            this.radioTum.CheckedChanged += new System.EventHandler(this.radioTum_CheckedChanged);
            // 
            // lblBaslik2
            // 
            this.lblBaslik2.Font = new System.Drawing.Font("Verdana", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik2.ForeColor = System.Drawing.Color.Red;
            this.lblBaslik2.Location = new System.Drawing.Point(13, 10);
            this.lblBaslik2.Name = "lblBaslik2";
            this.lblBaslik2.Size = new System.Drawing.Size(990, 37);
            this.lblBaslik2.TabIndex = 1;
            this.lblBaslik2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sqlCmd
            // 
            this.sqlCmd.Connection = this.sqlCon;
            // 
            // sqlCon
            // 
            this.sqlCon.FireInfoMessageEventOnUserErrors = false;
            // 
            // sqlAdp
            // 
            this.sqlAdp.DeleteCommand = this.sqlDeleteCommand1;
            this.sqlAdp.InsertCommand = this.sqlInsertCommand1;
            this.sqlAdp.SelectCommand = this.sqlCmd;
            this.sqlAdp.UpdateCommand = this.sqlUpdateCommand1;
            // 
            // frmHesapAktar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1024, 700);
            this.Controls.Add(this.pnForm);
            this.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmHesapAktar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HESAP AKTARMA İŞLEMİ";
            this.Load += new System.EventHandler(this.frmHesapAktar_Load);
            this.pnForm.ResumeLayout(false);
            this.tabForm.ResumeLayout(false);
            this.tabBir.ResumeLayout(false);
            this.pnAlt.ResumeLayout(false);
            this.pnBaslik.ResumeLayout(false);
            this.tabIki.ResumeLayout(false);
            this.groupAktarimTur.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnForm;
        private System.Windows.Forms.TabControl tabForm;
        private System.Windows.Forms.TabPage tabBir;
        private System.Windows.Forms.TabPage tabIki;
        private System.Windows.Forms.Panel pnAlt;
        private System.Windows.Forms.Panel pnBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnListe;
        private System.Data.SqlClient.SqlCommand sqlCmd;
        private System.Data.SqlClient.SqlConnection sqlCon;
        private System.Data.SqlClient.SqlDataAdapter sqlAdp;
        private System.Data.SqlClient.SqlCommand sqlDeleteCommand1;
        private System.Data.SqlClient.SqlCommand sqlInsertCommand1;
        private System.Data.SqlClient.SqlCommand sqlUpdateCommand1;
        private System.Windows.Forms.Button btnIptal;
        private System.Windows.Forms.Button btnKatListe;
        private System.Windows.Forms.Label lblBaslik2;
        private System.Windows.Forms.GroupBox groupAktarimTur;
        private System.Windows.Forms.RadioButton radioTek;
        private System.Windows.Forms.RadioButton radioTum;
        private System.Windows.Forms.ListView listAktarUrun;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ListView listMasaUrun;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnAD;
        private System.Windows.Forms.ColumnHeader columnMIKTAR;
        private System.Windows.Forms.ColumnHeader columnTUTAR;
        private System.Windows.Forms.ColumnHeader columnTIP;
        private System.Windows.Forms.ColumnHeader columnDURUM;
        private System.Windows.Forms.ColumnHeader columnURUNID;
        private System.Windows.Forms.ColumnHeader columnKATEGORI;
        private System.Windows.Forms.Button btnIptal2;
        private System.Windows.Forms.Button btnHedefSec;
        private System.Windows.Forms.Button btnGeri;
    }
}