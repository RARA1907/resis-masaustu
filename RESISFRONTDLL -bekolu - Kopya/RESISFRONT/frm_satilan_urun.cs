using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
namespace RESISFRONT
{
	/// <summary>
	/// Summary description for frm_satilan_urun.
	/// </summary>
	public class frm_satilan_urun : System.Windows.Forms.Form
	{
		private System.Windows.Forms.Label label4;
		private SqlConnection mycon;
		private System.Windows.Forms.Button btncikis;
		private System.Windows.Forms.TextBox txtkasiyer;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button button1;
        private SqlCommand komut;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DateTimePicker st22;
		private System.Windows.Forms.DateTimePicker dtp2;
		private System.Windows.Forms.DateTimePicker st1;
		private System.Windows.Forms.DateTimePicker dtp1;
		private System.Windows.Forms.Label label5;
		private System.ComponentModel.IContainer components;
		public static string tarihi1,tarihi2;
	    string tar1,tar2;
		private System.Windows.Forms.ComboBox txtodeme;
		private System.Windows.Forms.ComboBox txtkategori;
		string [,] liste_departman;
		string [,] liste_kategori;
        string miktar, kategorisi;
        //static mycoon coon =new mycoon();
        //static string ConnStr =coon.connname;
		private SqlConnection MySqlConn = new SqlConnection();
        private SqlCommand MySqlCmd = new SqlCommand();
        private ComboBox cmbSatisFiyat;
        private Label label6;
        private TextBox txtkatAdi;
        private Label label7;
        private SqlCommand mycomm;
        private DataSet dSet1;
        private DataTable kategori;
        private DataColumn dataColumn1;
        private DataColumn dataColumn2;
        private DataColumn dataColumn3;
        private SqlCommand sqlUpdateCommand1;
        private SqlDataAdapter sqladp;	
		private SqlDataReader MySqlRdr;
        private Label label8;
        private ComboBox cmbTarihSec;
        private Label label9;
        private Label label10;
        private ComboBox cmbKasiyer;
        private Label label11;
        private Label label12;
        private ComboBox cmbOKod1;
        private DataTable oKodTbl1;
        private DataColumn dataColumn4;
        private DataColumn dataColumn5;
        private CheckBox checkBox1;
        private Button button2;
        private Button button3;
        string sonid = "";
		public frm_satilan_urun()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
					{
                        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_satilan_urun));
                        this.label4 = new System.Windows.Forms.Label();
                        this.mycon = new System.Data.SqlClient.SqlConnection();
                        this.btncikis = new System.Windows.Forms.Button();
                        this.txtkasiyer = new System.Windows.Forms.TextBox();
                        this.label2 = new System.Windows.Forms.Label();
                        this.button1 = new System.Windows.Forms.Button();
                        this.label3 = new System.Windows.Forms.Label();
                        this.label1 = new System.Windows.Forms.Label();
                        this.st22 = new System.Windows.Forms.DateTimePicker();
                        this.dtp2 = new System.Windows.Forms.DateTimePicker();
                        this.st1 = new System.Windows.Forms.DateTimePicker();
                        this.dtp1 = new System.Windows.Forms.DateTimePicker();
                        this.label5 = new System.Windows.Forms.Label();
                        this.txtodeme = new System.Windows.Forms.ComboBox();
                        this.txtkategori = new System.Windows.Forms.ComboBox();
                        this.dSet1 = new System.Data.DataSet();
                        this.kategori = new System.Data.DataTable();
                        this.dataColumn1 = new System.Data.DataColumn();
                        this.dataColumn2 = new System.Data.DataColumn();
                        this.dataColumn3 = new System.Data.DataColumn();
                        this.oKodTbl1 = new System.Data.DataTable();
                        this.dataColumn4 = new System.Data.DataColumn();
                        this.dataColumn5 = new System.Data.DataColumn();
                        this.cmbSatisFiyat = new System.Windows.Forms.ComboBox();
                        this.label6 = new System.Windows.Forms.Label();
                        this.txtkatAdi = new System.Windows.Forms.TextBox();
                        this.label7 = new System.Windows.Forms.Label();
                        this.mycomm = new System.Data.SqlClient.SqlCommand();
                        this.sqlUpdateCommand1 = new System.Data.SqlClient.SqlCommand();
                        this.sqladp = new System.Data.SqlClient.SqlDataAdapter();
                        this.label8 = new System.Windows.Forms.Label();
                        this.cmbTarihSec = new System.Windows.Forms.ComboBox();
                        this.label9 = new System.Windows.Forms.Label();
                        this.label10 = new System.Windows.Forms.Label();
                        this.cmbKasiyer = new System.Windows.Forms.ComboBox();
                        this.label11 = new System.Windows.Forms.Label();
                        this.label12 = new System.Windows.Forms.Label();
                        this.cmbOKod1 = new System.Windows.Forms.ComboBox();
                        this.checkBox1 = new System.Windows.Forms.CheckBox();
                        this.button2 = new System.Windows.Forms.Button();
                        this.button3 = new System.Windows.Forms.Button();
                        ((System.ComponentModel.ISupportInitialize)(this.dSet1)).BeginInit();
                        ((System.ComponentModel.ISupportInitialize)(this.kategori)).BeginInit();
                        ((System.ComponentModel.ISupportInitialize)(this.oKodTbl1)).BeginInit();
                        this.SuspendLayout();
                        // 
                        // label4
                        // 
                        this.label4.Location = new System.Drawing.Point(29, 209);
                        this.label4.Name = "label4";
                        this.label4.Size = new System.Drawing.Size(100, 16);
                        this.label4.TabIndex = 55;
                        this.label4.Text = "Ürün Adý";
                        // 
                        // mycon
                        // 
                        this.mycon.ConnectionString = "server=localhost";
                        this.mycon.FireInfoMessageEventOnUserErrors = false;
                        // 
                        // btncikis
                        // 
                        this.btncikis.BackColor = System.Drawing.Color.Gray;
                        this.btncikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                        this.btncikis.ForeColor = System.Drawing.Color.White;
                        this.btncikis.Location = new System.Drawing.Point(323, 351);
                        this.btncikis.Name = "btncikis";
                        this.btncikis.Size = new System.Drawing.Size(108, 37);
                        this.btncikis.TabIndex = 53;
                        this.btncikis.Text = "KAPAT (ESC)";
                        this.btncikis.UseVisualStyleBackColor = false;
                        this.btncikis.Click += new System.EventHandler(this.btncikis_Click);
                        // 
                        // txtkasiyer
                        // 
                        this.txtkasiyer.Location = new System.Drawing.Point(469, 334);
                        this.txtkasiyer.Name = "txtkasiyer";
                        this.txtkasiyer.Size = new System.Drawing.Size(10, 21);
                        this.txtkasiyer.TabIndex = 52;
                        this.txtkasiyer.Visible = false;
                        // 
                        // label2
                        // 
                        this.label2.Location = new System.Drawing.Point(29, 72);
                        this.label2.Name = "label2";
                        this.label2.Size = new System.Drawing.Size(100, 23);
                        this.label2.TabIndex = 51;
                        this.label2.Text = "Kasiyer Kodu";
                        // 
                        // button1
                        // 
                        this.button1.BackColor = System.Drawing.Color.Gray;
                        this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                        this.button1.ForeColor = System.Drawing.Color.White;
                        this.button1.Location = new System.Drawing.Point(32, 328);
                        this.button1.Name = "button1";
                        this.button1.Size = new System.Drawing.Size(116, 37);
                        this.button1.TabIndex = 50;
                        this.button1.Text = "RAPORLA (F1)";
                        this.button1.UseVisualStyleBackColor = false;
                        this.button1.Visible = false;
                        this.button1.Click += new System.EventHandler(this.button1_Click);
                        // 
                        // label3
                        // 
                        this.label3.Location = new System.Drawing.Point(29, 153);
                        this.label3.Name = "label3";
                        this.label3.Size = new System.Drawing.Size(100, 16);
                        this.label3.TabIndex = 49;
                        this.label3.Text = "Kapanýþ Tarihi";
                        // 
                        // label1
                        // 
                        this.label1.Location = new System.Drawing.Point(29, 104);
                        this.label1.Name = "label1";
                        this.label1.Size = new System.Drawing.Size(100, 16);
                        this.label1.TabIndex = 48;
                        this.label1.Text = "Açýlýþ Tarihi";
                        // 
                        // st22
                        // 
                        this.st22.Format = System.Windows.Forms.DateTimePickerFormat.Time;
                        this.st22.Location = new System.Drawing.Point(260, 158);
                        this.st22.Name = "st22";
                        this.st22.ShowUpDown = true;
                        this.st22.Size = new System.Drawing.Size(87, 21);
                        this.st22.TabIndex = 47;
                        // 
                        // dtp2
                        // 
                        this.dtp2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
                        this.dtp2.Location = new System.Drawing.Point(146, 158);
                        this.dtp2.Name = "dtp2";
                        this.dtp2.Size = new System.Drawing.Size(108, 21);
                        this.dtp2.TabIndex = 46;
                        // 
                        // st1
                        // 
                        this.st1.Format = System.Windows.Forms.DateTimePickerFormat.Time;
                        this.st1.Location = new System.Drawing.Point(262, 109);
                        this.st1.Name = "st1";
                        this.st1.ShowUpDown = true;
                        this.st1.Size = new System.Drawing.Size(87, 21);
                        this.st1.TabIndex = 45;
                        // 
                        // dtp1
                        // 
                        this.dtp1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
                        this.dtp1.Location = new System.Drawing.Point(146, 109);
                        this.dtp1.Name = "dtp1";
                        this.dtp1.Size = new System.Drawing.Size(108, 21);
                        this.dtp1.TabIndex = 44;
                        // 
                        // label5
                        // 
                        this.label5.Location = new System.Drawing.Point(29, 234);
                        this.label5.Name = "label5";
                        this.label5.Size = new System.Drawing.Size(100, 16);
                        this.label5.TabIndex = 57;
                        this.label5.Text = "Kategori Adý";
                        // 
                        // txtodeme
                        // 
                        this.txtodeme.Location = new System.Drawing.Point(146, 212);
                        this.txtodeme.Name = "txtodeme";
                        this.txtodeme.Size = new System.Drawing.Size(200, 21);
                        this.txtodeme.TabIndex = 58;
                        // 
                        // txtkategori
                        // 
                        this.txtkategori.DataSource = this.dSet1;
                        this.txtkategori.DisplayMember = "kategori.Kategori_Ad";
                        this.txtkategori.Location = new System.Drawing.Point(146, 239);
                        this.txtkategori.Name = "txtkategori";
                        this.txtkategori.Size = new System.Drawing.Size(199, 21);
                        this.txtkategori.TabIndex = 59;
                        this.txtkategori.ValueMember = "kategori.Kategori_id";
                        this.txtkategori.SelectedIndexChanged += new System.EventHandler(this.txtkategori_SelectedIndexChanged);
                        // 
                        // dSet1
                        // 
                        this.dSet1.DataSetName = "dSet1";
                        this.dSet1.Tables.AddRange(new System.Data.DataTable[] {
            this.kategori,
            this.oKodTbl1});
                        // 
                        // kategori
                        // 
                        this.kategori.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2,
            this.dataColumn3});
                        this.kategori.TableName = "kategori";
                        // 
                        // dataColumn1
                        // 
                        this.dataColumn1.ColumnName = "Kategori_id";
                        // 
                        // dataColumn2
                        // 
                        this.dataColumn2.ColumnName = "Kategori_Ad";
                        // 
                        // dataColumn3
                        // 
                        this.dataColumn3.ColumnName = "Kategori_goster";
                        // 
                        // oKodTbl1
                        // 
                        this.oKodTbl1.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn4,
            this.dataColumn5});
                        this.oKodTbl1.TableName = "oKodTbl1";
                        // 
                        // dataColumn4
                        // 
                        this.dataColumn4.ColumnName = "tnm_alt_id";
                        // 
                        // dataColumn5
                        // 
                        this.dataColumn5.ColumnName = "arg1";
                        // 
                        // cmbSatisFiyat
                        // 
                        this.cmbSatisFiyat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                        this.cmbSatisFiyat.FormattingEnabled = true;
                        this.cmbSatisFiyat.Items.AddRange(new object[] {
            "TÜMÜ",
            "ÞATIÞ FÝYATI 1",
            "ÞATIÞ FÝYATI 2",
            "ÞATIÞ FÝYATI 3"});
                        this.cmbSatisFiyat.Location = new System.Drawing.Point(132, 405);
                        this.cmbSatisFiyat.Name = "cmbSatisFiyat";
                        this.cmbSatisFiyat.Size = new System.Drawing.Size(199, 21);
                        this.cmbSatisFiyat.TabIndex = 60;
                        this.cmbSatisFiyat.Visible = false;
                        // 
                        // label6
                        // 
                        this.label6.Location = new System.Drawing.Point(23, 431);
                        this.label6.Name = "label6";
                        this.label6.Size = new System.Drawing.Size(100, 16);
                        this.label6.TabIndex = 61;
                        this.label6.Text = "Þatýþ Fiyatý";
                        this.label6.Visible = false;
                        // 
                        // txtkatAdi
                        // 
                        this.txtkatAdi.Location = new System.Drawing.Point(173, 432);
                        this.txtkatAdi.Name = "txtkatAdi";
                        this.txtkatAdi.Size = new System.Drawing.Size(182, 21);
                        this.txtkatAdi.TabIndex = 63;
                        // 
                        // label7
                        // 
                        this.label7.AutoSize = true;
                        this.label7.Location = new System.Drawing.Point(29, 170);
                        this.label7.Name = "label7";
                        this.label7.Size = new System.Drawing.Size(0, 13);
                        this.label7.TabIndex = 62;
                        this.label7.Visible = false;
                        // 
                        // mycomm
                        // 
                        this.mycomm.Connection = this.mycon;
                        // 
                        // sqladp
                        // 
                        this.sqladp.DeleteCommand = this.mycomm;
                        this.sqladp.InsertCommand = this.mycomm;
                        this.sqladp.SelectCommand = this.mycomm;
                        this.sqladp.UpdateCommand = this.sqlUpdateCommand1;
                        // 
                        // label8
                        // 
                        this.label8.AutoSize = true;
                        this.label8.Location = new System.Drawing.Point(29, 41);
                        this.label8.Name = "label8";
                        this.label8.Size = new System.Drawing.Size(74, 13);
                        this.label8.TabIndex = 69;
                        this.label8.Text = "Tarih Kriteri";
                        // 
                        // cmbTarihSec
                        // 
                        this.cmbTarihSec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                        this.cmbTarihSec.FormattingEnabled = true;
                        this.cmbTarihSec.Location = new System.Drawing.Point(146, 41);
                        this.cmbTarihSec.Name = "cmbTarihSec";
                        this.cmbTarihSec.Size = new System.Drawing.Size(309, 21);
                        this.cmbTarihSec.TabIndex = 68;
                        this.cmbTarihSec.SelectedIndexChanged += new System.EventHandler(this.cmbTarihSec_SelectedIndexChanged);
                        // 
                        // label9
                        // 
                        this.label9.AutoSize = true;
                        this.label9.Location = new System.Drawing.Point(129, 131);
                        this.label9.Name = "label9";
                        this.label9.Size = new System.Drawing.Size(0, 13);
                        this.label9.TabIndex = 70;
                        // 
                        // label10
                        // 
                        this.label10.AutoSize = true;
                        this.label10.Location = new System.Drawing.Point(29, 266);
                        this.label10.Name = "label10";
                        this.label10.Size = new System.Drawing.Size(0, 13);
                        this.label10.TabIndex = 71;
                        // 
                        // cmbKasiyer
                        // 
                        this.cmbKasiyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                        this.cmbKasiyer.Location = new System.Drawing.Point(146, 74);
                        this.cmbKasiyer.Name = "cmbKasiyer";
                        this.cmbKasiyer.Size = new System.Drawing.Size(309, 21);
                        this.cmbKasiyer.TabIndex = 72;
                        // 
                        // label11
                        // 
                        this.label11.AutoSize = true;
                        this.label11.Location = new System.Drawing.Point(85, 312);
                        this.label11.Name = "label11";
                        this.label11.Size = new System.Drawing.Size(318, 13);
                        this.label11.TabIndex = 85;
                        this.label11.Text = "Tarih Kriterinde Ýþlem Kapanýþ Tarihi Baz Alýnmaktadýr.";
                        this.label11.Visible = false;
                        // 
                        // label12
                        // 
                        this.label12.Location = new System.Drawing.Point(29, 263);
                        this.label12.Name = "label12";
                        this.label12.Size = new System.Drawing.Size(100, 16);
                        this.label12.TabIndex = 86;
                        this.label12.Text = "Özel Kod1";
                        // 
                        // cmbOKod1
                        // 
                        this.cmbOKod1.DataSource = this.dSet1;
                        this.cmbOKod1.DisplayMember = "oKodTbl1.arg1";
                        this.cmbOKod1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                        this.cmbOKod1.Location = new System.Drawing.Point(146, 263);
                        this.cmbOKod1.Name = "cmbOKod1";
                        this.cmbOKod1.Size = new System.Drawing.Size(200, 21);
                        this.cmbOKod1.TabIndex = 87;
                        this.cmbOKod1.ValueMember = "tnm_alt_id";
                        // 
                        // checkBox1
                        // 
                        this.checkBox1.AutoSize = true;
                        this.checkBox1.Location = new System.Drawing.Point(352, 270);
                        this.checkBox1.Name = "checkBox1";
                        this.checkBox1.Size = new System.Drawing.Size(15, 14);
                        this.checkBox1.TabIndex = 88;
                        this.checkBox1.UseVisualStyleBackColor = true;
                        // 
                        // button2
                        // 
                        this.button2.BackColor = System.Drawing.Color.Gray;
                        this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                        this.button2.ForeColor = System.Drawing.Color.White;
                        this.button2.Location = new System.Drawing.Point(186, 351);
                        this.button2.Name = "button2";
                        this.button2.Size = new System.Drawing.Size(131, 37);
                        this.button2.TabIndex = 89;
                        this.button2.Text = "YAZDIR";
                        this.button2.UseVisualStyleBackColor = false;
                        this.button2.Click += new System.EventHandler(this.button2_Click);
                        // 
                        // button3
                        // 
                        this.button3.BackColor = System.Drawing.Color.Gray;
                        this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                        this.button3.ForeColor = System.Drawing.Color.White;
                        this.button3.Location = new System.Drawing.Point(352, 188);
                        this.button3.Name = "button3";
                        this.button3.Size = new System.Drawing.Size(103, 37);
                        this.button3.TabIndex = 90;
                        this.button3.Text = "YAZDIR";
                        this.button3.UseVisualStyleBackColor = false;
                        this.button3.Visible = false;
                        this.button3.Click += new System.EventHandler(this.button3_Click);
                        // 
                        // frm_satilan_urun
                        // 
                        this.AutoScaleBaseSize = new System.Drawing.Size(6, 14);
                        this.BackColor = System.Drawing.Color.LightGray;
                        this.ClientSize = new System.Drawing.Size(467, 400);
                        this.Controls.Add(this.button3);
                        this.Controls.Add(this.button2);
                        this.Controls.Add(this.checkBox1);
                        this.Controls.Add(this.cmbOKod1);
                        this.Controls.Add(this.label12);
                        this.Controls.Add(this.label11);
                        this.Controls.Add(this.cmbKasiyer);
                        this.Controls.Add(this.label10);
                        this.Controls.Add(this.label9);
                        this.Controls.Add(this.label8);
                        this.Controls.Add(this.cmbTarihSec);
                        this.Controls.Add(this.txtkatAdi);
                        this.Controls.Add(this.label7);
                        this.Controls.Add(this.label6);
                        this.Controls.Add(this.cmbSatisFiyat);
                        this.Controls.Add(this.txtkategori);
                        this.Controls.Add(this.txtodeme);
                        this.Controls.Add(this.label5);
                        this.Controls.Add(this.btncikis);
                        this.Controls.Add(this.txtkasiyer);
                        this.Controls.Add(this.label2);
                        this.Controls.Add(this.button1);
                        this.Controls.Add(this.label3);
                        this.Controls.Add(this.label1);
                        this.Controls.Add(this.st22);
                        this.Controls.Add(this.dtp2);
                        this.Controls.Add(this.st1);
                        this.Controls.Add(this.dtp1);
                        this.Controls.Add(this.label4);
                        this.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
                        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
                        this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
                        this.MaximizeBox = false;
                        this.MinimizeBox = false;
                        this.Name = "frm_satilan_urun";
                        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
                        this.Text = "SATILAN ÜRÜN RAPORU";
                        this.Load += new System.EventHandler(this.frm_satilan_urun_Load);
                        ((System.ComponentModel.ISupportInitialize)(this.dSet1)).EndInit();
                        ((System.ComponentModel.ISupportInitialize)(this.kategori)).EndInit();
                        ((System.ComponentModel.ISupportInitialize)(this.oKodTbl1)).EndInit();
                        this.ResumeLayout(false);
                        this.PerformLayout();

		}
		#endregion

		private void frm_satilan_urun_Load(object sender, System.EventArgs e)
		{
            //Kutuphane.TumKontrolleriOtomatikCevir(this.Controls);

            //label7.Text = Sabitler.FIRMA_KAT + " " + Dil.MetinCevir("ADI");
            MySqlConn.ConnectionString = baglanti.adres2();
			this.mycon.ConnectionString = baglanti.adres2();
			urun_yukle();
            KasiyerYukle();
			kategori_yukle();
          
            st1.Text = "00:00:01";
            cmbSatisFiyat.SelectedIndex = 0;
            comboDoldur();
            ozel();
        
            cmbTarihSec.Items.Add(Dil.MetinCevir("Tarihleri Açýlýþ Tarihi Olarak Kullan"));
            cmbTarihSec.Items.Add(Dil.MetinCevir("Tarihleri Kapanýþ Tarihi Olarak Kullan"));
            cmbTarihSec.Text = Dil.MetinCevir("Tarihleri Kapanýþ Tarihi Olarak Kullan");

         
          
		}
		private void tarih()
		{
			tar1=dtp1.Value.ToString("yyyy-MM-dd")+" "+st1.Value.ToString("HH:mm:ss");
			tar2=dtp2.Value.ToString("yyyy-MM-dd")+" "+st22.Value.ToString("HH:mm:ss");
		

		}

        private static string KasiyerId = "";
        private void KasiyerIdBul()
        {
            if (mycon.State == ConnectionState.Open)
            {
                mycon.Close();
            }
            mycon.Open();
            mycomm.CommandText = "select kullanici_id from kullanici " +
                "where kullanici_personel_id='" + cmbKasiyer.SelectedIndex.ToString() + "' ";
            SqlDataReader drkasiyer = mycomm.ExecuteReader();
            if (drkasiyer.Read())
            {
                KasiyerId = "sip_detay_hesap_kapat='"+drkasiyer["kullanici_id"].ToString()+"'";
            }
            else
            {
                KasiyerId = "sip_detay_hesap_kapat like '%'";
            }
        }


		private void KasiyerYukle()
		{
			int i = 0;
			cmbKasiyer.Items.Clear();
			MySqlConn.Close();
			MySqlConn.Open();
            MySqlCmd.Connection = MySqlConn;
            MySqlCmd.CommandText = "SELECT kllnc_tnm_personel_id,kllnc_tnm_kllnc_adi"+
               " from kllnc_tnm_tbl where kllnc_tnm_durum='1'";
			MySqlRdr = MySqlCmd.ExecuteReader();
			while (MySqlRdr.Read()) i++;
			MySqlRdr.Close();

			liste_departman = new string[i,2];
            MySqlCmd.CommandText = "select kllnc_tnm_personel_id,kllnc_tnm_kllnc_adi from kllnc_tnm_tbl where kllnc_tnm_durum='1'";
			MySqlRdr = MySqlCmd.ExecuteReader();
			i = 0;
            cmbKasiyer.Items.Add("");
			while (MySqlRdr.Read())
			{
				liste_departman[i,0] = MySqlRdr[0].ToString();
                liste_departman[i, 1] = MySqlRdr[1].ToString();
                cmbKasiyer.Items.Add(liste_departman[i, 1]);
				i++;
			}
		}

        private void urun_yukle()
        {
            int i = 0;
            txtodeme.Items.Clear();
            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.Connection = MySqlConn;
            MySqlCmd.CommandText = "select stk_krt_id from stk_krt_tbl where  stk_krt_tip='u' and stk_krt_durum='1'";
            MySqlRdr = MySqlCmd.ExecuteReader();
            while (MySqlRdr.Read()) i++;
            MySqlRdr.Close();

            liste_departman = new string[i, 2];
            MySqlCmd.CommandText = "select stk_krt_id,stk_krt_ad from stk_krt_tbl where  stk_krt_tip='u' and stk_krt_durum='1'";
            MySqlRdr = MySqlCmd.ExecuteReader();
            i = 0;
            txtodeme.Items.Add("");
            while (MySqlRdr.Read())
            {
                liste_departman[i, 0] = MySqlRdr[0].ToString();
                liste_departman[i, 1] = MySqlRdr[1].ToString();
                txtodeme.Items.Add(liste_departman[i, 1]);
                i++;
            }
        }

		private void kategori_yukle()
		{
            //////////int i = 0;
            //////////        txtkategori.Items.Clear();
            //////////        MySqlConn.Close();
            //////////        MySqlConn.Open();
            //////////        MySqlCmd.CommandText = "select Kategori_id from kategori";// where  stk_krt_tip='u' and stk_krt_durum='A'";
            //////////        MySqlRdr = MySqlCmd.ExecuteReader();
            //////////        while (MySqlRdr.Read()) i++;
            //////////        MySqlRdr.Close();

            //////////        liste_kategori = new string[i,2];
            //////////        MySqlCmd.CommandText = "select Kategori_id,Kategori_Ad from kategori";// where  stk_krt_tip='u' and stk_krt_durum='A'";
            //////////        MySqlRdr = MySqlCmd.ExecuteReader();
            //////////        i = 0;
            //////////        txtkategori.Items.Add("");
            //////////    while (MySqlRdr.Read())
            //////////    {
            //////////        liste_kategori[i,0] = MySqlRdr[0].ToString();
            //////////        liste_kategori[i,1] = MySqlRdr[1].ToString();
            //////////        txtkategori.Items.Add(liste_kategori[i,1]);
            //////////    i++;
            //////////}
		}

		private void btncikis_Click(object sender, System.EventArgs e)
		{
			Close();
		}
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData & Keys.KeyCode) == Keys.F1)
            {
                button1_Click(null, null);
                return true;
            }

            if ((keyData & Keys.KeyCode) == Keys.Escape)
            {
                btncikis_Click(null, null);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void comboDoldur()
        {
            mycon.Close();
            mycon.Open();
            mycomm.CommandText = "SELECT '' as Kategori_id ,'"+Dil.MetinCevir("TUMU")+"' as Kategori_Ad ,1 as Kategori_goster"+
                " UNION ALL SELECT Kategori_id,Kategori_Ad,Kategori_goster FROM kategori where Kategori_goster=1";
            SqlDataAdapter sqladp1=new SqlDataAdapter(mycomm);
            sqladp1.Fill(kategori);
          
        }
        private void ozel()
        {
            mycon.Close();
            mycon.Open();
            mycomm.CommandText = "SELECT tnm_alt_id,arg1,tnm_alt_durum FROM tbl_tanim_alt where tnm_alt_tanim_id='6' and arg2='1'";
            SqlDataAdapter sqladp1 = new SqlDataAdapter(mycomm);
            sqladp1.Fill(oKodTbl1);
          
        }

        private void UrunBul()
        {
            if (txtkategori.SelectedIndex != 0)
            {
                sonid = "";
                string secilen = txtkategori.SelectedValue.ToString();
                mycon.Close();
                mycon.Open();
                mycomm.CommandText = "SELECT tbl_kategori_urun_kat_id,tbl_kategori_urun_urun_id,tbl_kategori_urun_sira_no FROM tbl_kategori_urun where tbl_kategori_urun_kat_id=" + secilen + "";
                SqlDataAdapter myadpt = new SqlDataAdapter(mycomm);
                DataSet ds2 = new DataSet();
                myadpt.Fill(ds2);
                for (int i = 0; i < ds2.Tables[0].Rows.Count; i++)
                {
                    string idd = ds2.Tables[0].Rows[i]["tbl_kategori_urun_urun_id"].ToString();
                    sonid = "" + sonid + " sip_temp_stk_krt_id= '" + idd + "' or ";
                }

                string clause = sonid;
                clause = clause.Remove(clause.Length - 3, 3);
                kategorisi = " and (" + clause + ")";
            }
            else
            {
                kategorisi = "";
            }


        }
        
		private void button1_Click(object sender, System.EventArgs e)
		{
            UrunBul();
            tarih();
            KasiyerIdBul();
            string detaytarih = "";
            string temptarih = "";
            string ekstratarih = "";
            string menutarih = "";
            string tar3 = "";
            string tar4 = "";
            string saatacilisson = st1.Value.AddHours(+1).ToString("HH:59:59");
            string saatkapanisson = st22.Value.AddHours(+1).ToString("HH:59:59");
            tar3 = dtp1.Value.ToString("yyyy-MM-dd") + " " + saatacilisson;
            tar4 = dtp2.Value.ToString("yyyy-MM-dd") + " " + saatkapanisson;
           
            
            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ ve Kapanýþ Tarihine Göre"))
            {
                detaytarih = "and '" + tar1 + "'<=sip_detay_acilis_tarih and '" + tar2 + "'>=sip_detay_kapanis_tarih";
                temptarih = "and  '" + tar1 + "'<=sip_detay_acilis_tarih and '" + tar2 + "'>=sip_detay_kapanis_tarih";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ Tarihine Göre Saatlik"))
            {
                detaytarih = "and (sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar3 + "')";
                temptarih = "and (sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar3 + "')";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanýþ Tarihine Göre Saatlik"))
            {
                detaytarih = "and (sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar4 + "')";
                temptarih = "and (sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar4 + "')";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ Tarihine Göre Günlük"))
            {
                detaytarih = "and (sip_detay_acilis_tarih between '" + tar1 + "' and GETDATE())";
                temptarih = "and (sip_detay_acilis_tarih between '" + tar1 + "' and GETDATE())";
                
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanýþ Tarihine Göre Günlük"))
            {
                detaytarih = "and (sip_detay_kapanis_tarih between '" + tar1 + "' and GETDATE())";
                temptarih = "and (sip_detay_kapanis_tarih between '" + tar1 + "' and GETDATE())";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Tarihleri Açýlýþ Tarihi Olarak Kullan"))
            {
                detaytarih = "and sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                temptarih = "and sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                ekstratarih = "and sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                menutarih = "and sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar2 + "'";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Tarihleri Kapanýþ Tarihi Olarak Kullan"))
            {
                detaytarih = "and sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                temptarih = "and sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                ekstratarih = "and sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                menutarih = "and sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar2 + "'";
            }
            if(cmbSatisFiyat.SelectedIndex==0)
            {
                tarihi1 = dtp1.Value.ToString("yyyy-MM-dd") + " " + st1.Value.ToString("HH:mm:ss");
                tarihi2 = dtp2.Value.ToString("yyyy-MM-dd") + " " + st22.Value.ToString("HH:mm:ss");
                //.tarihi1=tarihi1;
                //frmgunluktahsilat.tarihi2 =tarihi2;
                string kat = "";
                if (txtkatAdi.Text.Length > 0)
                {
                    kat = " and UPPER(tbl_kat_ad) like '" + txtkatAdi.Text.ToUpper() + "%'";
                }
                else
                {
                    kat = "";
                }
                //string kategorisi="";
                //kategorisi = txtkategori.SelectedValue.ToString();
                //if (txtkategori.SelectedIndex!=0)
                //{
                //    kategorisi = " and tbl_kategori_urun_kat_id="+txtkategori.SelectedValue.ToString()+"";
                //}
                //else
                //{
                //    kategorisi = "";
                //}
                mycon.Close();
                mycon.Open();
                //@1<=acilis_tar and @2>=kapanis_tar

                SqlCommand mycmd = new SqlCommand("select * from printer", mycon);
                ////mycmd.CommandText ="select acilis_tar,kapanis_tar,urun_no,sum(adet),sum(sip_temp_tablo.tutar),"+
                ////    "stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,Masa_Ad"+
                ////                " from sip_detay"+
                ////                " inner join sip_temp_tablo on sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No"+
                ////                " inner join stk_krt_tbl on urun_no=stk_krt_id "+
                ////                " inner join masa on Masa_No=Masa_ID  "+
                ////                //" inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id"+ 
                ////                //" inner join kategori on tbl_kategori_urun_kat_id = Kategori_id"+
                ////                " where sip_detay_hesap_kapa like @3 and  @1<=acilis_tar and @2>=kapanis_tar "+
                ////                "and Masa_durumu='1' and sip_temp_alt_id='0' and stk_krt_ad like @4  group by urun_no";// 







               
                string k1 = "";
               string  kodCumle = "";
                Char karakter = '_';
                k1 = cmbOKod1.SelectedValue.ToString().PadRight(5, karakter);
  
                if (k1 == "_____")
                {
                    k1 = "%";
                }
                else
                {
                    kodCumle = kodCumle + "Özel Kod 1=" + cmbOKod1.Text + " ";

                }
          

                string kosulOzelKod = "";
                kosulOzelKod = kosulOzelKod + " and substring(stk_krt_ozl_kd_id,1,5) like '" + k1 + "'";
     





                string ozel1 = "";
                if (checkBox1.Checked)
                {

                }
                else
                {
                    kosulOzelKod = "";
                }
                mycmd.CommandText = "select sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,sum(sip_temp_miktar*sip_temp_porsiyon_miktar) as miktar,sum(sip_temp_porsiyon_miktar) as sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                    " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad,stk_krt_barkod_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                    " left join tbl_kat_tanim on tbl_kat_id=masa_kat_id"+
                  
                    //" left join tbl_kategori_urun on tbl_kategori_urun_urun_id=sip_temp_stk_krt_id"+
                    " where " + KasiyerId + " " + detaytarih + "" +
                    " and sip_temp_alt_id='0' and stk_krt_ad like @4 " + kat + " "+
                    " " + kategorisi + " "
                    
+ kosulOzelKod +
                    " group by sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,stk_krt_ad," +
                    "stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad,stk_krt_barkod_1";//and masa_durum='1'

                //mycmd.CommandText = "select sip_temp_stk_krt_id,sum(sip_temp_miktar*sip_temp_porsiyon_miktar) as miktar,sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                //   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                //   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                //   " where sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih" +
                //   " and masa_durum='1' and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' " +
                //   "group by sip_temp_stk_krt_id,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";
                ////mycmd.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,(sip_temp_miktar*sip_temp_porsiyon_miktar) as miktar,sip_temp_porsiyon_miktar,(sip_temp_tutar) as tutar," +
                ////   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                ////   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                ////   " where sip_temp_adisyon_no = '25193' and sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih" +
                ////   " and masa_durum='1' and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' " +
                ////   "group by sip_temp_id,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";

                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tar1;
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = tar2;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = txtkasiyer.Text + "%";
                mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = txtodeme.Text + "%";
                //mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value=txtkategori.Text+"%";
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);

                double toplam = 0;
                for (int s = 0; s < ds.Tables[0].Rows.Count; s++)
                {
                    double fiyat = Convert.ToDouble(ds.Tables[0].Rows[s]["tutar"]);
                    toplam = toplam + fiyat;
                }

                //mycmd.Parameters.Clear();
                //mycmd.CommandText="SELECT urun_no,sip_temp_alt_urun_adi as urun,sum(sip_temp_alt_urun_miktar) as miktar "+
                //    "FROM sip_temp_alt,sip_temp_tablo,sip_detay WHERE sip_temp_tablo.id=sip_temp_alt_ust_id "+
                //    "and urun_no='0' and sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No "+
                //    "and sip_detay_hesap_kapa like '"+txtkasiyer.Text+"%' "+
                //    "and  '"+tar1+"'<=acilis_tar and '"+tar2+"'>=kapanis_tar "+
                //    "and Masa_durumu='1' and sip_temp_tablo.sip_temp_alt_id='0' "+
                //    "and sip_temp_alt_urun_adi like '"+txtodeme.Text+"%' "+
                //    "group by sip_temp_alt_urun_id";
                mycmd.CommandText = "SELECT sip_temp_id,sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad as urun," +
                    " sum(sip_temp_alt_miktar) as miktar FROM sip_temp_alt_tbl,sip_temp_tbl,sip_detay_tbl " +
                    " left join masa_tbl on sip_detay_masa_id=masa_id "+
                    " left join tbl_kat_tanim on tbl_kat_id=masa_kat_id WHERE" +
                    " sip_temp_id=sip_temp_alt_ust_id and sip_temp_stk_krt_id='1' and sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " and " + KasiyerId + " " + temptarih + " " +
                    " and sip_detay_masa_durum='1' and sip_temp_tbl.sip_temp_alt_id='0' and sip_temp_alt_stk_krt_ad like '" + txtodeme.Text + "%'"+kat+" " +
                    " group by sip_temp_id,sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad";
                myadpt = new SqlDataAdapter(mycmd);
                DataSet ds2 = new DataSet();
                myadpt.Fill(ds2);


                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    ds.WriteXml("C:/ResisRaporlar/gunlukurun.xml", XmlWriteMode.WriteSchema);
                    ds2.WriteXml("C:/ResisRaporlar/gunlukurun2.xml", XmlWriteMode.WriteSchema);
                    mycon.Close();
                    frmRapgor.toplam = toplam;
                    frmRapgor frm = new frmRapgor();
                    frm.donen = 2;
                    frm.ShowDialog(this);
                    frm.Dispose();

                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                mycon.Close();
            }
            if(cmbSatisFiyat.SelectedIndex==1)
            {
			tarihi1=dtp1.Value.ToString("yyyy-MM-dd")+" "+st1.Value.ToString("HH:mm:ss");
			tarihi2=dtp2.Value.ToString("yyyy-MM-dd")+" "+st22.Value.ToString("HH:mm:ss");
            //.tarihi1=tarihi1;
            //frmgunluktahsilat.tarihi2 =tarihi2;
			tarih();
			
			mycon.Close();
			mycon.Open();
			//@1<=acilis_tar and @2>=kapanis_tar
			
			SqlCommand mycmd=new SqlCommand("select * from printer",mycon);
            ////mycmd.CommandText ="select acilis_tar,kapanis_tar,urun_no,sum(adet),sum(sip_temp_tablo.tutar),"+
            ////    "stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,Masa_Ad"+
            ////                " from sip_detay"+
            ////                " inner join sip_temp_tablo on sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No"+
            ////                " inner join stk_krt_tbl on urun_no=stk_krt_id "+
            ////                " inner join masa on Masa_No=Masa_ID  "+
            ////                //" inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id"+ 
            ////                //" inner join kategori on tbl_kategori_urun_kat_id = Kategori_id"+
            ////                " where sip_detay_hesap_kapa like @3 and  @1<=acilis_tar and @2>=kapanis_tar "+
            ////                "and Masa_durumu='1' and sip_temp_alt_id='0' and stk_krt_ad like @4  group by urun_no";// 

            mycmd.CommandText = "select sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sum(sip_temp_tutar) as tutar," +
                " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad,stk_krt_barkod_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                " where " + KasiyerId + " " + detaytarih + "" +
                " and sip_temp_alt_id='0' and stk_krt_ad like @4 group by sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,stk_krt_ad" +
                ",stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad,stk_krt_barkod_1";//and masa_durum='1'

            //mycmd.CommandText = "select sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
            //   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
            //   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
            //   " where (sip_temp_tutar/sip_temp_miktar*sip_temp_porsiyon_miktar)=stk_krt_satis_fiyat_1 and sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih" +
            //   " and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' "+
            //   "group by sip_temp_stk_krt_id,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";//and masa_durum='1'
            //mycmd.Parameters.Clear();
            //mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value=tar1;
            //mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value=tar2;
            //mycmd.Parameters.Add("@3",SqlDbType.VarChar).Value=txtkasiyer.Text+"%";
            //mycmd.Parameters.Add("@4",SqlDbType.VarChar).Value=txtodeme.Text+"%";
			//mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value=txtkategori.Text+"%";
			SqlDataAdapter myadpt=new SqlDataAdapter(mycmd);
			DataSet ds = new DataSet();
			myadpt.Fill(ds);

			double toplam=0;
			for (int s=0;s<ds.Tables[0].Rows.Count;s++)
			{
                double fiyat = Convert.ToDouble(ds.Tables[0].Rows[s]["tutar"]);
				toplam=toplam+fiyat;
			}

            //mycmd.Parameters.Clear();
            //mycmd.CommandText="SELECT urun_no,sip_temp_alt_urun_adi as urun,sum(sip_temp_alt_urun_miktar) as miktar "+
            //    "FROM sip_temp_alt,sip_temp_tablo,sip_detay WHERE sip_temp_tablo.id=sip_temp_alt_ust_id "+
            //    "and urun_no='0' and sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No "+
            //    "and sip_detay_hesap_kapa like '"+txtkasiyer.Text+"%' "+
            //    "and  '"+tar1+"'<=acilis_tar and '"+tar2+"'>=kapanis_tar "+
            //    "and Masa_durumu='1' and sip_temp_tablo.sip_temp_alt_id='0' "+
            //    "and sip_temp_alt_urun_adi like '"+txtodeme.Text+"%' "+
            //    "group by sip_temp_alt_urun_id";
            mycmd.CommandText = "SELECT sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad as urun," +
                " sum(sip_temp_alt_miktar) as miktar FROM sip_temp_alt_tbl,sip_temp_tbl,sip_detay_tbl WHERE" +
                " sip_temp_id=sip_temp_alt_ust_id and sip_temp_stk_krt_id='1' and sip_temp_adisyon_no=sip_detay_adisyon_no" +
                " and " + KasiyerId + " " + temptarih + " " +
                " and sip_detay_masa_durum='1' and sip_temp_tbl.sip_temp_alt_id='0' and sip_temp_alt_stk_krt_ad like '" + txtodeme.Text + "%' " +
                " group by sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad";
            myadpt = new SqlDataAdapter(mycmd);
            DataSet ds2 = new DataSet();
            myadpt.Fill(ds2);


			DataRowCollection drc = ds.Tables[0].Rows;
			int sayi = drc.Count;
			if(sayi>0)
			{
				ds.WriteXml("C:/ResisRaporlar/gunlukurun.xml",XmlWriteMode.WriteSchema);
				ds2.WriteXml("C:/ResisRaporlar/gunlukurun2.xml",XmlWriteMode.WriteSchema);
				mycon.Close();
				frmRapgor.toplam=toplam;
				frmRapgor frm=new frmRapgor();
				frm.donen=2;
				frm.ShowDialog(this);
				frm.Dispose();
						
			}
			else
			{
                MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
			mycon.Close();
//select odeme_sekli.adisyon_no,odenen_tutar,odenen_tipi,acilis_tar,kapanis_tar  from sip_detay inner join odeme_sekli on odeme_sekli.adisyon_no=sip_detay.adisyon_no where '2005-11-11 12:17:59'<=acilis_tar and '2005-11-14 12:17:59'>=kapanis_tar
            }
            if (cmbSatisFiyat.SelectedIndex == 2)
            {
                tarihi1 = dtp1.Value.ToString("yyyy-MM-dd") + " " + st1.Value.ToString("HH:mm:ss");
                tarihi2 = dtp2.Value.ToString("yyyy-MM-dd") + " " + st22.Value.ToString("HH:mm:ss");
                //.tarihi1=tarihi1;
                //frmgunluktahsilat.tarihi2 =tarihi2;
                tarih();

                mycon.Close();
                mycon.Open();
                //@1<=acilis_tar and @2>=kapanis_tar

                SqlCommand mycmd = new SqlCommand("select * from printer", mycon);
                ////mycmd.CommandText ="select acilis_tar,kapanis_tar,urun_no,sum(adet),sum(sip_temp_tablo.tutar),"+
                ////    "stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,Masa_Ad"+
                ////                " from sip_detay"+
                ////                " inner join sip_temp_tablo on sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No"+
                ////                " inner join stk_krt_tbl on urun_no=stk_krt_id "+
                ////                " inner join masa on Masa_No=Masa_ID  "+
                ////                //" inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id"+ 
                ////                //" inner join kategori on tbl_kategori_urun_kat_id = Kategori_id"+
                ////                " where sip_detay_hesap_kapa like @3 and  @1<=acilis_tar and @2>=kapanis_tar "+
                ////                "and Masa_durumu='1' and sip_temp_alt_id='0' and stk_krt_ad like @4  group by urun_no";// 

                //mycmd.CommandText = "select sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sum(sip_temp_tutar) as tutar,"+
                //    " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no"+
                //    " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  "+
                //    " where sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih"+
                //    " and masa_durum='1' and sip_temp_alt_id='0' and stk_krt_ad like @4 group by sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,stk_krt_ad"+
                //    ",stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad";

                mycmd.CommandText = "select sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                   " where (sip_temp_tutar/sip_temp_miktar*sip_temp_porsiyon_miktar)=stk_krt_satis_fiyat_2 and " + KasiyerId + " " + detaytarih + "" +
                   " and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' " +
                   "group by sip_temp_stk_krt_id,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";//and masa_durum='1'
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tar1;
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = tar2;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = txtkasiyer.Text + "%";
                mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = txtodeme.Text + "%";
                //mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value=txtkategori.Text+"%";
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);

                double toplam = 0;
                for (int s = 0; s < ds.Tables[0].Rows.Count; s++)
                {
                    double fiyat = Convert.ToDouble(ds.Tables[0].Rows[s]["tutar"]);
                    toplam = toplam + fiyat;
                }

                //mycmd.Parameters.Clear();
                //mycmd.CommandText="SELECT urun_no,sip_temp_alt_urun_adi as urun,sum(sip_temp_alt_urun_miktar) as miktar "+
                //    "FROM sip_temp_alt,sip_temp_tablo,sip_detay WHERE sip_temp_tablo.id=sip_temp_alt_ust_id "+
                //    "and urun_no='0' and sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No "+
                //    "and sip_detay_hesap_kapa like '"+txtkasiyer.Text+"%' "+
                //    "and  '"+tar1+"'<=acilis_tar and '"+tar2+"'>=kapanis_tar "+
                //    "and Masa_durumu='1' and sip_temp_tablo.sip_temp_alt_id='0' "+
                //    "and sip_temp_alt_urun_adi like '"+txtodeme.Text+"%' "+
                //    "group by sip_temp_alt_urun_id";
                mycmd.CommandText = "SELECT sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad as urun," +
                    " sum(sip_temp_alt_miktar) as miktar FROM sip_temp_alt_tbl,sip_temp_tbl,sip_detay_tbl WHERE" +
                    " sip_temp_id=sip_temp_alt_ust_id and sip_temp_stk_krt_id='1' and sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " and " + KasiyerId + " " + temptarih + " " +
                    " and sip_detay_masa_durum='1' and sip_temp_tbl.sip_temp_alt_id='0' and sip_temp_alt_stk_krt_ad like '" + txtodeme.Text + "%' " +
                    " group by sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad";
                myadpt = new SqlDataAdapter(mycmd);
                DataSet ds2 = new DataSet();
                myadpt.Fill(ds2);


                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    ds.WriteXml("C:/ResisRaporlar/gunlukurun.xml", XmlWriteMode.WriteSchema);
                    ds2.WriteXml("C:/ResisRaporlar/gunlukurun2.xml", XmlWriteMode.WriteSchema);
                    mycon.Close();
                    frmRapgor.toplam = toplam;
                    frmRapgor frm = new frmRapgor();
                    frm.donen = 2;
                    frm.ShowDialog(this);
                    frm.Dispose();

                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                mycon.Close();
                //select odeme_sekli.adisyon_no,odenen_tutar,odenen_tipi,acilis_tar,kapanis_tar  from sip_detay inner join odeme_sekli on odeme_sekli.adisyon_no=sip_detay.adisyon_no where '2005-11-11 12:17:59'<=acilis_tar and '2005-11-14 12:17:59'>=kapanis_tar
            }
            if (cmbSatisFiyat.SelectedIndex == 3)
            {
                tarihi1 = dtp1.Value.ToString("yyyy-MM-dd") + " " + st1.Value.ToString("HH:mm:ss");
                tarihi2 = dtp2.Value.ToString("yyyy-MM-dd") + " " + st22.Value.ToString("HH:mm:ss");
                //.tarihi1=tarihi1;
                //frmgunluktahsilat.tarihi2 =tarihi2;
                tarih();

                mycon.Close();
                mycon.Open();
                //@1<=acilis_tar and @2>=kapanis_tar

                SqlCommand mycmd = new SqlCommand("select * from printer", mycon);
                ////mycmd.CommandText ="select acilis_tar,kapanis_tar,urun_no,sum(adet),sum(sip_temp_tablo.tutar),"+
                ////    "stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,Masa_Ad"+
                ////                " from sip_detay"+
                ////                " inner join sip_temp_tablo on sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No"+
                ////                " inner join stk_krt_tbl on urun_no=stk_krt_id "+
                ////                " inner join masa on Masa_No=Masa_ID  "+
                ////                //" inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id"+ 
                ////                //" inner join kategori on tbl_kategori_urun_kat_id = Kategori_id"+
                ////                " where sip_detay_hesap_kapa like @3 and  @1<=acilis_tar and @2>=kapanis_tar "+
                ////                "and Masa_durumu='1' and sip_temp_alt_id='0' and stk_krt_ad like @4  group by urun_no";// 

                //mycmd.CommandText = "select sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sum(sip_temp_tutar) as tutar,"+
                //    " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no"+
                //    " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  "+
                //    " where sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih"+
                //    " and masa_durum='1' and sip_temp_alt_id='0' and stk_krt_ad like @4 group by sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,stk_krt_ad"+
                //    ",stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad";

                mycmd.CommandText = "select sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                   " where (sip_temp_tutar/sip_temp_miktar*sip_temp_porsiyon_miktar)=stk_krt_satis_fiyat_3 and " + KasiyerId + " " + temptarih + "" +
                   " and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' " +
                   "group by sip_temp_stk_krt_id,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";//and masa_durum='1'
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tar1;
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = tar2;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = txtkasiyer.Text + "%";
                mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = txtodeme.Text + "%";
                //mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value=txtkategori.Text+"%";
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);

                double toplam = 0;
                for (int s = 0; s < ds.Tables[0].Rows.Count; s++)
                {
                    double fiyat = Convert.ToDouble(ds.Tables[0].Rows[s]["tutar"]);
                    toplam = toplam + fiyat;
                }

                //mycmd.Parameters.Clear();
                //mycmd.CommandText="SELECT urun_no,sip_temp_alt_urun_adi as urun,sum(sip_temp_alt_urun_miktar) as miktar "+
                //    "FROM sip_temp_alt,sip_temp_tablo,sip_detay WHERE sip_temp_tablo.id=sip_temp_alt_ust_id "+
                //    "and urun_no='0' and sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No "+
                //    "and sip_detay_hesap_kapa like '"+txtkasiyer.Text+"%' "+
                //    "and  '"+tar1+"'<=acilis_tar and '"+tar2+"'>=kapanis_tar "+
                //    "and Masa_durumu='1' and sip_temp_tablo.sip_temp_alt_id='0' "+
                //    "and sip_temp_alt_urun_adi like '"+txtodeme.Text+"%' "+
                //    "group by sip_temp_alt_urun_id";
                mycmd.CommandText = "SELECT sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad as urun," +
                    " sum(sip_temp_alt_miktar) as miktar FROM sip_temp_alt_tbl,sip_temp_tbl,sip_detay_tbl WHERE" +
                    " sip_temp_id=sip_temp_alt_ust_id and sip_temp_stk_krt_id='1' and sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " and " + KasiyerId + " " + temptarih + "" +
                    " and sip_detay_masa_durum='1' and sip_temp_tbl.sip_temp_alt_id='0' and sip_temp_alt_stk_krt_ad like '" + txtodeme.Text + "%' " +
                    " group by sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad";
                myadpt = new SqlDataAdapter(mycmd);
                DataSet ds2 = new DataSet();
                myadpt.Fill(ds2);


                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    ds.WriteXml("C:/ResisRaporlar/gunlukurun.xml", XmlWriteMode.WriteSchema);
                    ds2.WriteXml("C:/ResisRaporlar/gunlukurun2.xml", XmlWriteMode.WriteSchema);
                    mycon.Close();
                    frmRapgor.toplam = toplam;
                    frmRapgor frm = new frmRapgor();
                    frm.donen = 2;
                    frm.ShowDialog(this);
                    frm.Dispose();

                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                mycon.Close();
                //select odeme_sekli.adisyon_no,odenen_tutar,odenen_tipi,acilis_tar,kapanis_tar  from sip_detay inner join odeme_sekli on odeme_sekli.adisyon_no=sip_detay.adisyon_no where '2005-11-11 12:17:59'<=acilis_tar and '2005-11-14 12:17:59'>=kapanis_tar
            }

		}

        private void txtkategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            //////string id = txtkategori.SelectedIndex.ToString();
            //////MessageBox.Show("id"+id);
        }

        private void cmbTarihSec_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ ve Kapanýþ Tarihine Göre"))
            {
                if (st1.Enabled == false)
                {
                    st1.Enabled = true;
                }
                if (st22.Enabled == false)
                {
                    st22.Enabled = true;
                }
                if (dtp1.Enabled == false)
                {
                    dtp1.Enabled = true;
                }
                if (dtp2.Enabled == false)
                {
                    dtp2.Enabled = true;
                }
                label9.Text = "";
                label10.Text = "";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ Tarihine Göre Saatlik"))
            {
                if (st1.Enabled == false)
                {
                    st1.Enabled = true;
                }
                if (st22.Enabled == true)
                {
                    st22.Enabled = false;
                }
                if (dtp1.Enabled == false)
                {
                    dtp1.Enabled = true;
                }
                if (dtp2.Enabled == true)
                {
                    dtp2.Enabled = false;
                }
                label9.Text = Dil.MetinCevir("ile Ayný Saat Sonuna Kadar Açýlan Tüm Hesaplar.");
                label10.Text = "";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanýþ Tarihine Göre Saatlik"))
            {
                if (st1.Enabled == true)
                {
                    st1.Enabled = false;
                }
                if (st22.Enabled == false)
                {
                    st22.Enabled = true;
                }
                if (dtp1.Enabled == true)
                {
                    dtp1.Enabled = false;
                }
                if (dtp2.Enabled == false)
                {
                    dtp2.Enabled = true;
                }
                label9.Text = "";
                label10.Text = Dil.MetinCevir("ile Ayný Saat Sonu Arasý Kapatýlan Tüm Hesaplar.");
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ Tarihine Göre Günlük"))
            {
                if (st1.Enabled == false)
                {
                    st1.Enabled = true;
                }
                if (st22.Enabled == true)
                {
                    st22.Enabled = false;
                }
                if (dtp1.Enabled == false)
                {
                    dtp1.Enabled = true;
                }
                if (dtp2.Enabled == true)
                {
                    dtp2.Enabled = false;
                }
                label9.Text = Dil.MetinCevir("'den itibaren Açýlan Tüm Hesaplar.");
                label10.Text = "";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanýþ Tarihine Göre Günlük"))
            {
                if (st1.Enabled == true)
                {
                    st1.Enabled = false;
                }
                if (st22.Enabled == false)
                {
                    st22.Enabled = true;
                }
                if (dtp1.Enabled == true)
                {
                    dtp1.Enabled = false;
                }
                if (dtp2.Enabled == false)
                {
                    dtp2.Enabled = true;
                }
                label9.Text = "";
                label10.Text = Dil.MetinCevir("'den itibaren Kapatýlan Tüm Hesaplar.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UrunBul();
            tarih();
            KasiyerIdBul();
            string detaytarih = "";
            string temptarih = "";
            string ekstratarih = "";
            string menutarih = "";
            string tar3 = "";
            string tar4 = "";
            string saatacilisson = st1.Value.AddHours(+1).ToString("HH:59:59");
            string saatkapanisson = st22.Value.AddHours(+1).ToString("HH:59:59");
            tar3 = dtp1.Value.ToString("yyyy-MM-dd") + " " + saatacilisson;
            tar4 = dtp2.Value.ToString("yyyy-MM-dd") + " " + saatkapanisson;


            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ ve Kapanýþ Tarihine Göre"))
            {
                detaytarih = "and '" + tar1 + "'<=sip_detay_acilis_tarih and '" + tar2 + "'>=sip_detay_kapanis_tarih";
                temptarih = "and  '" + tar1 + "'<=sip_detay_acilis_tarih and '" + tar2 + "'>=sip_detay_kapanis_tarih";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ Tarihine Göre Saatlik"))
            {
                detaytarih = "and (sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar3 + "')";
                temptarih = "and (sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar3 + "')";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanýþ Tarihine Göre Saatlik"))
            {
                detaytarih = "and (sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar4 + "')";
                temptarih = "and (sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar4 + "')";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Açýlýþ Tarihine Göre Günlük"))
            {
                detaytarih = "and (sip_detay_acilis_tarih between '" + tar1 + "' and GETDATE())";
                temptarih = "and (sip_detay_acilis_tarih between '" + tar1 + "' and GETDATE())";

            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Kapanýþ Tarihine Göre Günlük"))
            {
                detaytarih = "and (sip_detay_kapanis_tarih between '" + tar1 + "' and GETDATE())";
                temptarih = "and (sip_detay_kapanis_tarih between '" + tar1 + "' and GETDATE())";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Tarihleri Açýlýþ Tarihi Olarak Kullan"))
            {
                detaytarih = "and sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                temptarih = "and sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                ekstratarih = "and sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                menutarih = "and sip_detay_acilis_tarih between '" + tar1 + "' and '" + tar2 + "'";
            }
            if (cmbTarihSec.Text == Dil.MetinCevir("Tarihleri Kapanýþ Tarihi Olarak Kullan"))
            {
                detaytarih = "and sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                temptarih = "and sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                ekstratarih = "and sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar2 + "'";
                menutarih = "and sip_detay_kapanis_tarih between '" + tar1 + "' and '" + tar2 + "'";
            }
            if (cmbSatisFiyat.SelectedIndex == 0)
            {
                tarihi1 = dtp1.Value.ToString("yyyy-MM-dd") + " " + st1.Value.ToString("HH:mm:ss");
                tarihi2 = dtp2.Value.ToString("yyyy-MM-dd") + " " + st22.Value.ToString("HH:mm:ss");
                //.tarihi1=tarihi1;
                //frmgunluktahsilat.tarihi2 =tarihi2;
                string kat = "";
                if (txtkatAdi.Text.Length > 0)
                {
                    kat = " and UPPER(tbl_kat_ad) like '" + txtkatAdi.Text.ToUpper() + "%'";
                }
                else
                {
                    kat = "";
                }
                //string kategorisi="";
                //kategorisi = txtkategori.SelectedValue.ToString();
                //if (txtkategori.SelectedIndex!=0)
                //{
                //    kategorisi = " and tbl_kategori_urun_kat_id="+txtkategori.SelectedValue.ToString()+"";
                //}
                //else
                //{
                //    kategorisi = "";
                //}
                mycon.Close();
                mycon.Open();
                //@1<=acilis_tar and @2>=kapanis_tar

                SqlCommand mycmd = new SqlCommand("select * from printer", mycon);
                ////mycmd.CommandText ="select acilis_tar,kapanis_tar,urun_no,sum(adet),sum(sip_temp_tablo.tutar),"+
                ////    "stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,Masa_Ad"+
                ////                " from sip_detay"+
                ////                " inner join sip_temp_tablo on sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No"+
                ////                " inner join stk_krt_tbl on urun_no=stk_krt_id "+
                ////                " inner join masa on Masa_No=Masa_ID  "+
                ////                //" inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id"+ 
                ////                //" inner join kategori on tbl_kategori_urun_kat_id = Kategori_id"+
                ////                " where sip_detay_hesap_kapa like @3 and  @1<=acilis_tar and @2>=kapanis_tar "+
                ////                "and Masa_durumu='1' and sip_temp_alt_id='0' and stk_krt_ad like @4  group by urun_no";// 








                string k1 = "";
                string kodCumle = "";
                Char karakter = '_';
                k1 = cmbOKod1.SelectedValue.ToString().PadRight(5, karakter);

                if (k1 == "_____")
                {
                    k1 = "%";
                }
                else
                {
                    kodCumle = kodCumle + "Özel Kod 1=" + cmbOKod1.Text + " ";

                }


                string kosulOzelKod = "";
                kosulOzelKod = kosulOzelKod + " and substring(stk_krt_ozl_kd_id,1,5) like '" + k1 + "'";






                string ozel1 = "";
                if (checkBox1.Checked)
                {

                }
                else
                {
                    kosulOzelKod = "";
                }
                mycmd.CommandText = "select sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,sum(sip_temp_miktar*sip_temp_porsiyon_miktar) as miktar,sum(sip_temp_porsiyon_miktar) as sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                    " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad,stk_krt_barkod_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                    " left join tbl_kat_tanim on tbl_kat_id=masa_kat_id" +

                    //" left join tbl_kategori_urun on tbl_kategori_urun_urun_id=sip_temp_stk_krt_id"+
                    " where " + KasiyerId + " " + detaytarih + "" +
                    " and sip_temp_alt_id='0' and stk_krt_ad like @4 " + kat + " " +
                    " " + kategorisi + " "

+ kosulOzelKod +
                    " group by sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,stk_krt_ad," +
                    "stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad,stk_krt_barkod_1";//and masa_durum='1'

                //mycmd.CommandText = "select sip_temp_stk_krt_id,sum(sip_temp_miktar*sip_temp_porsiyon_miktar) as miktar,sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                //   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                //   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                //   " where sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih" +
                //   " and masa_durum='1' and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' " +
                //   "group by sip_temp_stk_krt_id,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";
                ////mycmd.CommandText = "select sip_temp_id,sip_temp_stk_krt_id,(sip_temp_miktar*sip_temp_porsiyon_miktar) as miktar,sip_temp_porsiyon_miktar,(sip_temp_tutar) as tutar," +
                ////   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                ////   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                ////   " where sip_temp_adisyon_no = '25193' and sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih" +
                ////   " and masa_durum='1' and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' " +
                ////   "group by sip_temp_id,sip_temp_stk_krt_id,sip_temp_miktar,sip_temp_tutar,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";

                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tar1;
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = tar2;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = txtkasiyer.Text + "%";
                mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = txtodeme.Text + "%";
                //mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value=txtkategori.Text+"%";
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);

                double toplam = 0;
                for (int s = 0; s < ds.Tables[0].Rows.Count; s++)
                {
                    double fiyat = Convert.ToDouble(ds.Tables[0].Rows[s]["tutar"]);
                    toplam = toplam + fiyat;
                }

                //mycmd.Parameters.Clear();
                //mycmd.CommandText="SELECT urun_no,sip_temp_alt_urun_adi as urun,sum(sip_temp_alt_urun_miktar) as miktar "+
                //    "FROM sip_temp_alt,sip_temp_tablo,sip_detay WHERE sip_temp_tablo.id=sip_temp_alt_ust_id "+
                //    "and urun_no='0' and sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No "+
                //    "and sip_detay_hesap_kapa like '"+txtkasiyer.Text+"%' "+
                //    "and  '"+tar1+"'<=acilis_tar and '"+tar2+"'>=kapanis_tar "+
                //    "and Masa_durumu='1' and sip_temp_tablo.sip_temp_alt_id='0' "+
                //    "and sip_temp_alt_urun_adi like '"+txtodeme.Text+"%' "+
                //    "group by sip_temp_alt_urun_id";
                mycmd.CommandText = "SELECT sip_temp_id,sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad as urun," +
                    " sum(sip_temp_alt_miktar) as miktar FROM sip_temp_alt_tbl,sip_temp_tbl,sip_detay_tbl " +
                    " left join masa_tbl on sip_detay_masa_id=masa_id " +
                    " left join tbl_kat_tanim on tbl_kat_id=masa_kat_id WHERE" +
                    " sip_temp_id=sip_temp_alt_ust_id and sip_temp_stk_krt_id='1' and sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " and " + KasiyerId + " " + temptarih + " " +
                    " and sip_detay_masa_durum='1' and sip_temp_tbl.sip_temp_alt_id='0' and sip_temp_alt_stk_krt_ad like '" + txtodeme.Text + "%'" + kat + " " +
                    " group by sip_temp_id,sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad";
                myadpt = new SqlDataAdapter(mycmd);
                DataSet ds2 = new DataSet();
                myadpt.Fill(ds2);


                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    ds.WriteXml("C:/ResisRaporlar/gunlukurun.xml", XmlWriteMode.WriteSchema);
                    ds2.WriteXml("C:/ResisRaporlar/gunlukurun2.xml", XmlWriteMode.WriteSchema);
                    mycon.Close();
                    frmRapgor.toplam = toplam;
                    frmRapgor frm = new frmRapgor();
                    frm.donen = 88;
                    frm.ShowDialog(this);
                    frm.Dispose();

                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                mycon.Close();
            }
            if (cmbSatisFiyat.SelectedIndex == 1)
            {
                tarihi1 = dtp1.Value.ToString("yyyy-MM-dd") + " " + st1.Value.ToString("HH:mm:ss");
                tarihi2 = dtp2.Value.ToString("yyyy-MM-dd") + " " + st22.Value.ToString("HH:mm:ss");
                //.tarihi1=tarihi1;
                //frmgunluktahsilat.tarihi2 =tarihi2;
                tarih();

                mycon.Close();
                mycon.Open();
                //@1<=acilis_tar and @2>=kapanis_tar

                SqlCommand mycmd = new SqlCommand("select * from printer", mycon);
                ////mycmd.CommandText ="select acilis_tar,kapanis_tar,urun_no,sum(adet),sum(sip_temp_tablo.tutar),"+
                ////    "stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,Masa_Ad"+
                ////                " from sip_detay"+
                ////                " inner join sip_temp_tablo on sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No"+
                ////                " inner join stk_krt_tbl on urun_no=stk_krt_id "+
                ////                " inner join masa on Masa_No=Masa_ID  "+
                ////                //" inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id"+ 
                ////                //" inner join kategori on tbl_kategori_urun_kat_id = Kategori_id"+
                ////                " where sip_detay_hesap_kapa like @3 and  @1<=acilis_tar and @2>=kapanis_tar "+
                ////                "and Masa_durumu='1' and sip_temp_alt_id='0' and stk_krt_ad like @4  group by urun_no";// 

                mycmd.CommandText = "select sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sum(sip_temp_tutar) as tutar," +
                    " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                    " where " + KasiyerId + " " + detaytarih + "" +
                    " and sip_temp_alt_id='0' and stk_krt_ad like @4 group by sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,stk_krt_ad" +
                    ",stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad";//and masa_durum='1'

                //mycmd.CommandText = "select sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                //   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                //   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                //   " where (sip_temp_tutar/sip_temp_miktar*sip_temp_porsiyon_miktar)=stk_krt_satis_fiyat_1 and sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih" +
                //   " and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' "+
                //   "group by sip_temp_stk_krt_id,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";//and masa_durum='1'
                //mycmd.Parameters.Clear();
                //mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value=tar1;
                //mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value=tar2;
                //mycmd.Parameters.Add("@3",SqlDbType.VarChar).Value=txtkasiyer.Text+"%";
                //mycmd.Parameters.Add("@4",SqlDbType.VarChar).Value=txtodeme.Text+"%";
                //mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value=txtkategori.Text+"%";
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);

                double toplam = 0;
                for (int s = 0; s < ds.Tables[0].Rows.Count; s++)
                {
                    double fiyat = Convert.ToDouble(ds.Tables[0].Rows[s]["tutar"]);
                    toplam = toplam + fiyat;
                }

                //mycmd.Parameters.Clear();
                //mycmd.CommandText="SELECT urun_no,sip_temp_alt_urun_adi as urun,sum(sip_temp_alt_urun_miktar) as miktar "+
                //    "FROM sip_temp_alt,sip_temp_tablo,sip_detay WHERE sip_temp_tablo.id=sip_temp_alt_ust_id "+
                //    "and urun_no='0' and sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No "+
                //    "and sip_detay_hesap_kapa like '"+txtkasiyer.Text+"%' "+
                //    "and  '"+tar1+"'<=acilis_tar and '"+tar2+"'>=kapanis_tar "+
                //    "and Masa_durumu='1' and sip_temp_tablo.sip_temp_alt_id='0' "+
                //    "and sip_temp_alt_urun_adi like '"+txtodeme.Text+"%' "+
                //    "group by sip_temp_alt_urun_id";
                mycmd.CommandText = "SELECT sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad as urun," +
                    " sum(sip_temp_alt_miktar) as miktar FROM sip_temp_alt_tbl,sip_temp_tbl,sip_detay_tbl WHERE" +
                    " sip_temp_id=sip_temp_alt_ust_id and sip_temp_stk_krt_id='1' and sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " and " + KasiyerId + " " + temptarih + " " +
                    " and sip_detay_masa_durum='1' and sip_temp_tbl.sip_temp_alt_id='0' and sip_temp_alt_stk_krt_ad like '" + txtodeme.Text + "%' " +
                    " group by sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad";
                myadpt = new SqlDataAdapter(mycmd);
                DataSet ds2 = new DataSet();
                myadpt.Fill(ds2);


                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    ds.WriteXml("C:/ResisRaporlar/gunlukurun.xml", XmlWriteMode.WriteSchema);
                    ds2.WriteXml("C:/ResisRaporlar/gunlukurun2.xml", XmlWriteMode.WriteSchema);
                    mycon.Close();
                    frmRapgor.toplam = toplam;
                    frmRapgor frm = new frmRapgor();
                    frm.donen =88;
                    frm.ShowDialog(this);
                    frm.Dispose();

                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                mycon.Close();
                //select odeme_sekli.adisyon_no,odenen_tutar,odenen_tipi,acilis_tar,kapanis_tar  from sip_detay inner join odeme_sekli on odeme_sekli.adisyon_no=sip_detay.adisyon_no where '2005-11-11 12:17:59'<=acilis_tar and '2005-11-14 12:17:59'>=kapanis_tar
            }
            if (cmbSatisFiyat.SelectedIndex == 2)
            {
                tarihi1 = dtp1.Value.ToString("yyyy-MM-dd") + " " + st1.Value.ToString("HH:mm:ss");
                tarihi2 = dtp2.Value.ToString("yyyy-MM-dd") + " " + st22.Value.ToString("HH:mm:ss");
                //.tarihi1=tarihi1;
                //frmgunluktahsilat.tarihi2 =tarihi2;
                tarih();

                mycon.Close();
                mycon.Open();
                //@1<=acilis_tar and @2>=kapanis_tar

                SqlCommand mycmd = new SqlCommand("select * from printer", mycon);
                ////mycmd.CommandText ="select acilis_tar,kapanis_tar,urun_no,sum(adet),sum(sip_temp_tablo.tutar),"+
                ////    "stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,Masa_Ad"+
                ////                " from sip_detay"+
                ////                " inner join sip_temp_tablo on sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No"+
                ////                " inner join stk_krt_tbl on urun_no=stk_krt_id "+
                ////                " inner join masa on Masa_No=Masa_ID  "+
                ////                //" inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id"+ 
                ////                //" inner join kategori on tbl_kategori_urun_kat_id = Kategori_id"+
                ////                " where sip_detay_hesap_kapa like @3 and  @1<=acilis_tar and @2>=kapanis_tar "+
                ////                "and Masa_durumu='1' and sip_temp_alt_id='0' and stk_krt_ad like @4  group by urun_no";// 

                //mycmd.CommandText = "select sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sum(sip_temp_tutar) as tutar,"+
                //    " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no"+
                //    " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  "+
                //    " where sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih"+
                //    " and masa_durum='1' and sip_temp_alt_id='0' and stk_krt_ad like @4 group by sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,stk_krt_ad"+
                //    ",stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad";

                mycmd.CommandText = "select sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                   " where (sip_temp_tutar/sip_temp_miktar*sip_temp_porsiyon_miktar)=stk_krt_satis_fiyat_2 and " + KasiyerId + " " + detaytarih + "" +
                   " and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' " +
                   "group by sip_temp_stk_krt_id,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";//and masa_durum='1'
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tar1;
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = tar2;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = txtkasiyer.Text + "%";
                mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = txtodeme.Text + "%";
                //mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value=txtkategori.Text+"%";
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);

                double toplam = 0;
                for (int s = 0; s < ds.Tables[0].Rows.Count; s++)
                {
                    double fiyat = Convert.ToDouble(ds.Tables[0].Rows[s]["tutar"]);
                    toplam = toplam + fiyat;
                }

                //mycmd.Parameters.Clear();
                //mycmd.CommandText="SELECT urun_no,sip_temp_alt_urun_adi as urun,sum(sip_temp_alt_urun_miktar) as miktar "+
                //    "FROM sip_temp_alt,sip_temp_tablo,sip_detay WHERE sip_temp_tablo.id=sip_temp_alt_ust_id "+
                //    "and urun_no='0' and sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No "+
                //    "and sip_detay_hesap_kapa like '"+txtkasiyer.Text+"%' "+
                //    "and  '"+tar1+"'<=acilis_tar and '"+tar2+"'>=kapanis_tar "+
                //    "and Masa_durumu='1' and sip_temp_tablo.sip_temp_alt_id='0' "+
                //    "and sip_temp_alt_urun_adi like '"+txtodeme.Text+"%' "+
                //    "group by sip_temp_alt_urun_id";
                mycmd.CommandText = "SELECT sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad as urun," +
                    " sum(sip_temp_alt_miktar) as miktar FROM sip_temp_alt_tbl,sip_temp_tbl,sip_detay_tbl WHERE" +
                    " sip_temp_id=sip_temp_alt_ust_id and sip_temp_stk_krt_id='1' and sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " and " + KasiyerId + " " + temptarih + " " +
                    " and sip_detay_masa_durum='1' and sip_temp_tbl.sip_temp_alt_id='0' and sip_temp_alt_stk_krt_ad like '" + txtodeme.Text + "%' " +
                    " group by sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad";
                myadpt = new SqlDataAdapter(mycmd);
                DataSet ds2 = new DataSet();
                myadpt.Fill(ds2);


                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    ds.WriteXml("C:/ResisRaporlar/gunlukurun.xml", XmlWriteMode.WriteSchema);
                    ds2.WriteXml("C:/ResisRaporlar/gunlukurun2.xml", XmlWriteMode.WriteSchema);
                    mycon.Close();
                    frmRapgor.toplam = toplam;
                    frmRapgor frm = new frmRapgor();
                    frm.donen = 88;
                    frm.ShowDialog(this);
                    frm.Dispose();

                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                mycon.Close();
                //select odeme_sekli.adisyon_no,odenen_tutar,odenen_tipi,acilis_tar,kapanis_tar  from sip_detay inner join odeme_sekli on odeme_sekli.adisyon_no=sip_detay.adisyon_no where '2005-11-11 12:17:59'<=acilis_tar and '2005-11-14 12:17:59'>=kapanis_tar
            }
            if (cmbSatisFiyat.SelectedIndex == 3)
            {
                tarihi1 = dtp1.Value.ToString("yyyy-MM-dd") + " " + st1.Value.ToString("HH:mm:ss");
                tarihi2 = dtp2.Value.ToString("yyyy-MM-dd") + " " + st22.Value.ToString("HH:mm:ss");
                //.tarihi1=tarihi1;
                //frmgunluktahsilat.tarihi2 =tarihi2;
                tarih();

                mycon.Close();
                mycon.Open();
                //@1<=acilis_tar and @2>=kapanis_tar

                SqlCommand mycmd = new SqlCommand("select * from printer", mycon);
                ////mycmd.CommandText ="select acilis_tar,kapanis_tar,urun_no,sum(adet),sum(sip_temp_tablo.tutar),"+
                ////    "stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,Masa_Ad"+
                ////                " from sip_detay"+
                ////                " inner join sip_temp_tablo on sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No"+
                ////                " inner join stk_krt_tbl on urun_no=stk_krt_id "+
                ////                " inner join masa on Masa_No=Masa_ID  "+
                ////                //" inner join tbl_kategori_urun on tbl_kategori_urun_urun_id=stk_krt_id"+ 
                ////                //" inner join kategori on tbl_kategori_urun_kat_id = Kategori_id"+
                ////                " where sip_detay_hesap_kapa like @3 and  @1<=acilis_tar and @2>=kapanis_tar "+
                ////                "and Masa_durumu='1' and sip_temp_alt_id='0' and stk_krt_ad like @4  group by urun_no";// 

                //mycmd.CommandText = "select sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sum(sip_temp_tutar) as tutar,"+
                //    " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no"+
                //    " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  "+
                //    " where sip_detay_hesap_kapat like @3 and @1<=sip_detay_acilis_tarih and @2>=sip_detay_kapanis_tarih"+
                //    " and masa_durum='1' and sip_temp_alt_id='0' and stk_krt_ad like @4 group by sip_detay_acilis_tarih,sip_detay_kapanis_tarih,sip_temp_stk_krt_id,stk_krt_ad"+
                //    ",stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,masa_ad";

                mycmd.CommandText = "select sip_temp_stk_krt_id,sum(sip_temp_miktar) as miktar,sip_temp_porsiyon_miktar,sum(sip_temp_tutar) as tutar," +
                   " stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1 from sip_detay_tbl inner join sip_temp_tbl on sip_temp_adisyon_no=sip_detay_adisyon_no" +
                   " inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id inner join masa_tbl on sip_detay_masa_id=masa_id  " +
                   " where (sip_temp_tutar/sip_temp_miktar*sip_temp_porsiyon_miktar)=stk_krt_satis_fiyat_3 and " + KasiyerId + " " + temptarih + "" +
                   " and sip_temp_alt_id='0' and stk_krt_ad like @4 and sip_detay_masa_durum='1' " +
                   "group by sip_temp_stk_krt_id,stk_krt_ad,stk_krt_girdi_fiyat,stk_krt_satis_fiyat_1,sip_temp_porsiyon_miktar";//and masa_durum='1'
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = tar1;
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = tar2;
                mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = txtkasiyer.Text + "%";
                mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = txtodeme.Text + "%";
                //mycmd.Parameters.Add("@5",SqlDbType.VarChar).Value=txtkategori.Text+"%";
                SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
                DataSet ds = new DataSet();
                myadpt.Fill(ds);

                double toplam = 0;
                for (int s = 0; s < ds.Tables[0].Rows.Count; s++)
                {
                    double fiyat = Convert.ToDouble(ds.Tables[0].Rows[s]["tutar"]);
                    toplam = toplam + fiyat;
                }

                //mycmd.Parameters.Clear();
                //mycmd.CommandText="SELECT urun_no,sip_temp_alt_urun_adi as urun,sum(sip_temp_alt_urun_miktar) as miktar "+
                //    "FROM sip_temp_alt,sip_temp_tablo,sip_detay WHERE sip_temp_tablo.id=sip_temp_alt_ust_id "+
                //    "and urun_no='0' and sip_temp_tablo.Adisyon_No=sip_detay.Adisyon_No "+
                //    "and sip_detay_hesap_kapa like '"+txtkasiyer.Text+"%' "+
                //    "and  '"+tar1+"'<=acilis_tar and '"+tar2+"'>=kapanis_tar "+
                //    "and Masa_durumu='1' and sip_temp_tablo.sip_temp_alt_id='0' "+
                //    "and sip_temp_alt_urun_adi like '"+txtodeme.Text+"%' "+
                //    "group by sip_temp_alt_urun_id";
                mycmd.CommandText = "SELECT sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad as urun," +
                    " sum(sip_temp_alt_miktar) as miktar FROM sip_temp_alt_tbl,sip_temp_tbl,sip_detay_tbl WHERE" +
                    " sip_temp_id=sip_temp_alt_ust_id and sip_temp_stk_krt_id='1' and sip_temp_adisyon_no=sip_detay_adisyon_no" +
                    " and " + KasiyerId + " " + temptarih + "" +
                    " and sip_detay_masa_durum='1' and sip_temp_tbl.sip_temp_alt_id='0' and sip_temp_alt_stk_krt_ad like '" + txtodeme.Text + "%' " +
                    " group by sip_temp_alt_stk_krt_id,sip_temp_alt_stk_krt_ad";
                myadpt = new SqlDataAdapter(mycmd);
                DataSet ds2 = new DataSet();
                myadpt.Fill(ds2);


                DataRowCollection drc = ds.Tables[0].Rows;
                int sayi = drc.Count;
                if (sayi > 0)
                {
                    ds.WriteXml("C:/ResisRaporlar/gunlukurun.xml", XmlWriteMode.WriteSchema);
                    ds2.WriteXml("C:/ResisRaporlar/gunlukurun2.xml", XmlWriteMode.WriteSchema);
                    mycon.Close();
                    frmRapgor.toplam = toplam;
                    frmRapgor frm = new frmRapgor();
                    frm.donen = 88;
                    frm.ShowDialog(this);
                    frm.Dispose();

                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("ARANILAN_KOSULLARDA_KAYIT_BULUNAMADI."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                mycon.Close();
                //select odeme_sekli.adisyon_no,odenen_tutar,odenen_tipi,acilis_tar,kapanis_tar  from sip_detay inner join odeme_sekli on odeme_sekli.adisyon_no=sip_detay.adisyon_no where '2005-11-11 12:17:59'<=acilis_tar and '2005-11-14 12:17:59'>=kapanis_tar
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            MySqlConn.Close();
            MySqlConn.Open();
            MySqlCmd.CommandText = "select stk_krt_id,eski_id from  stk_krt_tbl";
            SqlDataAdapter myadpt = new SqlDataAdapter(MySqlCmd);
                DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;

            int sayi = drc.Count;
            int i = 0;
            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {
                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "UPDATE rct_tbl SET rct_kimdenim_id='" + dr["stk_krt_id"].ToString() + "' WHERE rct_kimdenim_id='"+ dr["eski_id"].ToString()+"'";

                    if (MySqlCmd.ExecuteNonQuery() < 1)
                    {
                        MySqlConn.Close();
                    }
                    
                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "UPDATE rct_tbl SET rct_kimim_id='" + dr["stk_krt_id"].ToString() + "' WHERE rct_kimim_id='" + dr["eski_id"].ToString() + "'";

                    if (MySqlCmd.ExecuteNonQuery() < 1)
                    {
                        MySqlConn.Close();
                    }
                    
                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "UPDATE stk_depo_tbl SET stk_depo_stk_krt_id='" + dr["stk_krt_id"].ToString() + "' WHERE stk_depo_stk_krt_id='" + dr["eski_id"].ToString() + "'";

                    if (MySqlCmd.ExecuteNonQuery() < 1)
                    {
                        MySqlConn.Close();
                    }

                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "UPDATE tbl_kategori_urun SET tbl_kategori_urun_urun_id='" + dr["stk_krt_id"].ToString() + "' WHERE tbl_kategori_urun_urun_id='" + dr["eski_id"].ToString() + "'";

                    if (MySqlCmd.ExecuteNonQuery() < 1)
                    {
                        MySqlConn.Close();
                    }

                    MySqlConn.Close();
                    MySqlConn.Open();
                    MySqlCmd.CommandText = "UPDATE stk_depo_miktar_tbl SET stk_depo_miktar_stk_krt_id='" + dr["stk_krt_id"].ToString() + "' WHERE stk_depo_miktar_stk_krt_id='" + dr["eski_id"].ToString() + "'";

                    if (MySqlCmd.ExecuteNonQuery() < 1)
                    {
                        MySqlConn.Close();
                    }
                }
                MessageBox.Show("bitti");



            }
        }
    }
}