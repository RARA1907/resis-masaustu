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
	/// Summary description for frmDegerTanimlama.
	/// </summary>
	public class frmDegerTanimlama : System.Windows.Forms.Form
	{
		public static int arg1,arg2;
		public static DataTable tbl;
		public static bool zorunlu=true;
		public static string secim="";
		public static string caption_ad="";
		private string ozelKodNo;
		public System.Windows.Forms.GroupBox grp;
		public System.Windows.Forms.Panel pnBaskiRenk;

		public static SqlCommand komut;
		public static SqlDataAdapter myadapte;
		
		private System.Windows.Forms.TextBox txtRenk;
		public System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnEkle;
		private System.Windows.Forms.TextBox txtTanimAdi;
		private System.Windows.Forms.Label lblTanimAdi;
		private SqlConnection baglantiVt;
		private SqlCommand komutIslem;
		private SqlDataAdapter adapte;
		private System.Data.DataSet dSet;

	//	public System.Data.DataTable den;
		public System.Data.DataTable Table1;
		private System.Data.DataColumn dataColumn1;
		private System.Data.DataColumn dataColumn2;
		private System.Data.DataColumn dataColumn3;
		private System.Data.DataColumn dataColumn4;
        private Button btnSehirEkle;
        private Button button1;
		private System.ComponentModel.IContainer components=null;

		public frmDegerTanimlama()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();
			
			funcDegerTanimlama (arg1,arg2,tbl,adapte,komutIslem);
			MetinTouchKlavye.FormuBagla(this);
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDegerTanimlama));
            this.grp = new System.Windows.Forms.GroupBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.pnBaskiRenk = new System.Windows.Forms.Panel();
            this.txtRenk = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTanimAdi = new System.Windows.Forms.TextBox();
            this.lblTanimAdi = new System.Windows.Forms.Label();
            this.baglantiVt = new System.Data.SqlClient.SqlConnection();
            this.komutIslem = new System.Data.SqlClient.SqlCommand();
            this.adapte = new System.Data.SqlClient.SqlDataAdapter();
            this.dSet = new System.Data.DataSet();
            this.Table1 = new System.Data.DataTable();
            this.dataColumn1 = new System.Data.DataColumn();
            this.dataColumn2 = new System.Data.DataColumn();
            this.dataColumn3 = new System.Data.DataColumn();
            this.dataColumn4 = new System.Data.DataColumn();
            this.btnSehirEkle = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.grp.SuspendLayout();
            this.pnBaskiRenk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Table1)).BeginInit();
            this.SuspendLayout();
            // 
            // grp
            // 
            this.grp.Controls.Add(this.button1);
            this.grp.Controls.Add(this.btnSehirEkle);
            this.grp.Controls.Add(this.pnBaskiRenk);
            this.grp.Controls.Add(this.txtTanimAdi);
            this.grp.Controls.Add(this.lblTanimAdi);
            this.grp.Font = new System.Drawing.Font("Verdana", 8F);
            this.grp.Location = new System.Drawing.Point(16, 16);
            this.grp.Name = "grp";
            this.grp.Size = new System.Drawing.Size(416, 128);
            this.grp.TabIndex = 1;
            this.grp.TabStop = false;
            // 
            // btnEkle
            // 
            this.btnEkle.AccessibleName = "EKLE";
            this.btnEkle.BackColor = System.Drawing.Color.Gray;
            this.btnEkle.Enabled = false;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Verdana", 8F);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(433, 148);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(10, 10);
            this.btnEkle.TabIndex = 1;
            this.btnEkle.Text = "&EKLE";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Visible = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // pnBaskiRenk
            // 
            this.pnBaskiRenk.Controls.Add(this.txtRenk);
            this.pnBaskiRenk.Controls.Add(this.label1);
            this.pnBaskiRenk.Location = new System.Drawing.Point(296, 77);
            this.pnBaskiRenk.Name = "pnBaskiRenk";
            this.pnBaskiRenk.Size = new System.Drawing.Size(104, 35);
            this.pnBaskiRenk.TabIndex = 3;
            this.pnBaskiRenk.Visible = false;
            // 
            // txtRenk
            // 
            this.txtRenk.Location = new System.Drawing.Point(102, 9);
            this.txtRenk.Name = "txtRenk";
            this.txtRenk.Size = new System.Drawing.Size(150, 20);
            this.txtRenk.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, -16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "Bask� Rengi";
            // 
            // txtTanimAdi
            // 
            this.txtTanimAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTanimAdi.Font = new System.Drawing.Font("Verdana", 8F);
            this.txtTanimAdi.Location = new System.Drawing.Point(56, 48);
            this.txtTanimAdi.MaxLength = 75;
            this.txtTanimAdi.Name = "txtTanimAdi";
            this.txtTanimAdi.Size = new System.Drawing.Size(344, 20);
            this.txtTanimAdi.TabIndex = 0;
            // 
            // lblTanimAdi
            // 
            this.lblTanimAdi.Font = new System.Drawing.Font("Verdana", 8F);
            this.lblTanimAdi.Location = new System.Drawing.Point(8, 16);
            this.lblTanimAdi.Name = "lblTanimAdi";
            this.lblTanimAdi.Size = new System.Drawing.Size(392, 28);
            this.lblTanimAdi.TabIndex = 2;
            // 
            // baglantiVt
            // 
            this.baglantiVt.ConnectionString = "server=localhost";
            this.baglantiVt.FireInfoMessageEventOnUserErrors = false;
            // 
            // komutIslem
            // 
            this.komutIslem.CommandTimeout = 0;
            this.komutIslem.Connection = this.baglantiVt;
            // 
            // adapte
            // 
            this.adapte.SelectCommand = this.komutIslem;
            // 
            // dSet
            // 
            this.dSet.DataSetName = "NewDataSet";
            this.dSet.Locale = new System.Globalization.CultureInfo("en-US");
            this.dSet.Tables.AddRange(new System.Data.DataTable[] {
            this.Table1});
            // 
            // Table1
            // 
            this.Table1.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2,
            this.dataColumn3,
            this.dataColumn4});
            this.Table1.TableName = "Table1";
            // 
            // dataColumn1
            // 
            this.dataColumn1.ColumnName = "tnm_alt_id";
            // 
            // dataColumn2
            // 
            this.dataColumn2.ColumnName = "tnm_alt_tanim_id";
            // 
            // dataColumn3
            // 
            this.dataColumn3.ColumnName = "arg1";
            // 
            // dataColumn4
            // 
            this.dataColumn4.ColumnName = "tnm_alt_durum";
            // 
            // btnSehirEkle
            // 
            this.btnSehirEkle.AccessibleName = "EKLE";
            this.btnSehirEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSehirEkle.Font = new System.Drawing.Font("Arial", 17F, System.Drawing.FontStyle.Bold);
            this.btnSehirEkle.ForeColor = System.Drawing.Color.LightGray;
            this.btnSehirEkle.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnSehirEkle.Location = new System.Drawing.Point(56, 77);
            this.btnSehirEkle.Name = "btnSehirEkle";
            this.btnSehirEkle.Size = new System.Drawing.Size(99, 45);
            this.btnSehirEkle.TabIndex = 52;
            this.btnSehirEkle.Text = "EKLE";
            this.btnSehirEkle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSehirEkle.UseVisualStyleBackColor = false;
            this.btnSehirEkle.Click += new System.EventHandler(this.btnSehirEkle_Click);
            // 
            // button1
            // 
            this.button1.AccessibleName = "KAPAT";
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Arial", 17F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.LightGray;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button1.Location = new System.Drawing.Point(178, 77);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(99, 45);
            this.button1.TabIndex = 53;
            this.button1.Text = "KAPAT";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmDegerTanimlama
            // 
            this.AccessibleName = "DE�ER TANIMLAMA";
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 13);
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(446, 400);
            this.Controls.Add(this.grp);
            this.Controls.Add(this.btnEkle);
            this.Font = new System.Drawing.Font("Verdana", 8F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmDegerTanimlama";
            this.Text = "DE�ER TANIMLAMA";
            this.Load += new System.EventHandler(this.frmDegerTanimlama_Load);
            this.Closing += new System.ComponentModel.CancelEventHandler(this.frmDegerTanimlama_Closing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDegerTanimlama_KeyDown);
            this.grp.ResumeLayout(false);
            this.grp.PerformLayout();
            this.pnBaskiRenk.ResumeLayout(false);
            this.pnBaskiRenk.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Table1)).EndInit();
            this.ResumeLayout(false);

		}
		#endregion

		private void funcDegerTanimlama (int arg1,int arg2, DataTable tbl,SqlDataAdapter myadapte,SqlCommand komut)
		{	
			baglantiVt.ConnectionString=baglanti.adres2();
			txtTanimAdi.Focus();
			baglantiVt.Close();
			baglantiVt.Open();

			komutIslem.CommandText="SELECT tnm_id,tnm_tanim FROM tbl_tanim WHERE tnm_id='"+arg1+"'";
			if (arg2!=0)
			{		
				ozelKodNo =string.Format(Dil.MetinCevir(" -[{0} nolu �zel kod i�in]-"),arg2);
			}
			SqlDataReader reader=komutIslem.ExecuteReader();
			if(reader.Read())
			{
				grp.Text=Dil.MetinCevir(reader["tnm_tanim"].ToString())+Dil.MetinCevir("_Tan�mlama")+ozelKodNo;
                lblTanimAdi.Text = string.Format(Dil.MetinCevir("_{0} giriniz."),Dil.MetinCevir(reader["tnm_tanim"].ToString()));//reader["tnm_tanim"].ToString()+" giriniz :";
			}
			reader.Close();
			baglantiVt.Close();					
	
		}

		private void frmDegerTanimlama_Load(object sender, System.EventArgs e)
        {
            this.CenterToScreen();
            this.Text = Dil.MetinCevir("DE�ER TANIMLAMA");
            Kutuphane.TumKontrolleriCevir(this.Controls);
            baglantiVt.ConnectionString=baglanti.adres2();
            MetinTouchKlavye.Pastelle(this, 1f);
		}
	
		private void yenile_Click(object sender, System.EventArgs e)
		{
			frmDegerTanimlama_Load(sender,e);
		}

		private void btnEkle_Click(object sender, System.EventArgs e)
		{
			
		}

		private void txtTanimAdi_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
		{
			if (e.KeyChar == (Char)13)
			{
				btnEkle.Focus();
			}
		}

		private void frmDegerTanimlama_Closing(object sender, System.ComponentModel.CancelEventArgs e)
		{
//			try
//			{
				tbl.Clear();
				if(zorunlu==false)
				{
					DataRow satir;
					satir=tbl.NewRow();
					tbl.Rows.Add(satir);
				}
//				myadapte.SelectCommand.Connection.Close();
				myadapte.Fill(tbl);
				myadapte.SelectCommand.Connection.Close();
//			}
//			catch
//			{}
		}

		private void frmDegerTanimlama_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
		{
			if (e.KeyCode==Keys.Escape)
			{
                DialogResult sonuc = MessageBox.Show(string.Format(Dil.MetinCevir("{0} kapat�lacak. Onayl�yor musunuz?"), this.Text.ToString()), Dil.MetinCevir("ONAY"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if(sonuc==DialogResult.Yes)
				{
					this.Close();
				}
			}

		}

        private void btnSehirEkle_Click(object sender, EventArgs e)
        {
            if (txtTanimAdi.Text == "")
            {
                MessageBox.Show(Dil.MetinCevir("L�tfen bir de�er giriniz"), "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTanimAdi.Focus();
                return;
            }
            if (pnBaskiRenk.Visible == true && txtRenk.Text == "")
            {
                MessageBox.Show(Dil.MetinCevir("2. arg�man girilmeli."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtRenk.Focus();
                return;
            }
            baglantiVt.Open();
            komutIslem.CommandText = "select * from tbl_tanim_alt where arg1='" + txtTanimAdi.Text + "' and tnm_alt_tanim_id='" + arg1 + "'";
            SqlDataReader myDr = komutIslem.ExecuteReader();
            if (myDr.Read())
            {
                if (myDr["tnm_alt_durum"].ToString() == "1")
                {
                    baglantiVt.Close();
                    MessageBox.Show(Dil.MetinCevir("Bu isimde bir tan�mlama var.L�tfen ba�ka bir isim girin.!"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtTanimAdi.Text = "";
                    txtTanimAdi.Focus();
                }
                else
                {
                    DialogResult sonuc = MessageBox.Show(Dil.MetinCevir("Bu isimde bir tan�mlama pasif durumda.Aktif hale getirmek ister misiniz?"), Dil.MetinCevir("UYARI"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (sonuc == DialogResult.Yes)
                    {
                        baglantiVt.Close();
                        baglantiVt.Open();
                        komutIslem.CommandText = "update tbl_tanim_alt set tnm_alt_durum='1' where arg1='" + txtTanimAdi.Text + "'";
                        komutIslem.ExecuteNonQuery();
                        baglantiVt.Close();

                        MessageBox.Show(Dil.MetinCevir("Tan�mlama aktif hale getirildi"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        txtTanimAdi.Text = "";

                    }
                }
                baglantiVt.Close();
            }

            else
            {
                if (arg1 != 2)
                {
                    try
                    {

                        DialogResult yeniKayit = MessageBox.Show(Dil.MetinCevir("YENI_KAYIT_EKLENECEK_ONAYLIYOR_MUSUNUZ?"), Dil.MetinCevir("ONAY"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                        if (yeniKayit == DialogResult.No)
                        {
                            txtTanimAdi.Focus();
                        }
                        else if (yeniKayit == DialogResult.Yes)
                        {
                            string arg2Deger = arg2.ToString();
                            if (pnBaskiRenk.Visible == true)
                            {
                                arg2Deger = txtRenk.Text;
                            }
                            baglantiVt.Close();
                            baglantiVt.Open();
                            SqlCommand mycom = new SqlCommand("INSERT INTO tbl_tanim_alt(tnm_alt_tanim_id,arg1,arg2) VALUES('" + arg1 + "','" + txtTanimAdi.Text + "','" + arg2Deger + "')", baglantiVt);
                            mycom.ExecuteNonQuery();
                            secim = txtTanimAdi.Text;
                            baglantiVt.Close();
                            this.Close();

                        }
                        else if (yeniKayit == DialogResult.Cancel)
                        {
                            this.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        baglantiVt.Close();
                        MessageBox.Show(Dil.MetinCevir("Veri taban� ba�lant� hatas�" +
                            "\r\nSistem y�neticinizle irtibata ge�iniz"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        MessageBox.Show(ex.ToString());
                    }
                    baglantiVt.Close();
                }
                else
                {
                    if (arg1 == 2)
                    {
                        //komutIslem.CommandText="Select * from tbl_tanim_alt where tnm_alt_tanim_id='2'";
                        //baglantiVt.Close();
                        //baglantiVt.Open();
                        //SqlDataReader oku=komutIslem.ExecuteReader();
                        //int k=0;
                        //while(oku.Read())
                        //{
                        //    k++;
                        //}
                        //baglantiVt.Close();
                        //if(k<1)
                        //{
                        baglantiVt.Close();
                        baglantiVt.Open();
                        komutIslem.CommandText = "insert into tbl_tanim_alt (tnm_alt_tanim_id,arg1) values ('2','" + txtTanimAdi.Text + "')";
                        if (komutIslem.ExecuteNonQuery() > 0)
                        {
                            DialogResult yeniKayit;
                            yeniKayit = MessageBox.Show(Dil.MetinCevir("Kay�t ekleme i�lemi tamamlanm��t�r." +
                                "\r\nYeni kay�t girmek istermisiniz?"),
                                Dil.MetinCevir("ONAY"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            if (yeniKayit == DialogResult.No)
                            {
                                baglantiVt.Close();
                                this.Close();
                            }
                            else
                            {
                                baglantiVt.Close();
                                txtTanimAdi.Text = "";
                                txtTanimAdi.Focus();
                            }
                        }
                        baglantiVt.Close();


                        //}
                        //if (k>0)
                        //{
                        //}
                    }

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

	

	
	}
}
