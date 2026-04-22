using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace RESISFRONT
{
	/// <summary>
	/// Summary description for frmadisyonbas.
	/// </summary>
	public class frmadisyonbas : System.Windows.Forms.Form
	{
		private System.Windows.Forms.Button cmdcikis;
		private System.Windows.Forms.Button cmdekle;
		private System.Windows.Forms.Button cmdcikar;
		private System.Data.SqlClient.SqlConnection mycon;
		private System.ComponentModel.IContainer components;
		private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
		private System.Drawing.Printing.PrintDocument printDocument1;
		private string garsonadi,masaadi,kuver,diptoplambasilmis,ustbasilmis;
		private int sira,ydeger, artir;
		private string ptoplam,pindirim,pmasa,pgarson,pkuver,podenmis;
		private string x1,x2,y1,y2;

        StreamWriter SW;
	
		private string stokad,bosluk,adet,tutar,deger1,deger2,deger3,deger4,deger5,deger6,deger7,deger8,deger9;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Label txtWritten;
		private System.Windows.Forms.ListView listView1;
		private System.Windows.Forms.ColumnHeader columnHeader1;
		private System.Windows.Forms.ColumnHeader columnHeader2;
		private System.Windows.Forms.ColumnHeader columnHeader3;
		private System.Windows.Forms.ColumnHeader columnHeader4;
		private System.Drawing.Printing.PrintDocument printDocument2;
		private System.Windows.Forms.Button cmdhepsi;
        private Button btnEklenen;
        private Button btnDipToplam;
        private Button btnTumu;
        private Button btnKapat;
        private BackgroundWorker backgroundWorker1;
        private System.Drawing.Printing.PrintDocument printDocument3;
        private System.Windows.Forms.Button button1;

		public frmadisyonbas()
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmadisyonbas));
            this.cmdcikis = new System.Windows.Forms.Button();
            this.cmdekle = new System.Windows.Forms.Button();
            this.cmdcikar = new System.Windows.Forms.Button();
            this.mycon = new System.Data.SqlClient.SqlConnection();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.txtWritten = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.printDocument2 = new System.Drawing.Printing.PrintDocument();
            this.cmdhepsi = new System.Windows.Forms.Button();
            this.btnEklenen = new System.Windows.Forms.Button();
            this.btnDipToplam = new System.Windows.Forms.Button();
            this.btnTumu = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.printDocument3 = new System.Drawing.Printing.PrintDocument();
            this.SuspendLayout();
            // 
            // cmdcikis
            // 
            this.cmdcikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdcikis.Image = ((System.Drawing.Image)(resources.GetObject("cmdcikis.Image")));
            this.cmdcikis.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdcikis.Location = new System.Drawing.Point(800, 144);
            this.cmdcikis.Name = "cmdcikis";
            this.cmdcikis.Size = new System.Drawing.Size(264, 40);
            this.cmdcikis.TabIndex = 5;
            this.cmdcikis.Text = "Çýkýþ";
            this.cmdcikis.Click += new System.EventHandler(this.cmdcikis_Click);
            // 
            // cmdekle
            // 
            this.cmdekle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdekle.Image = ((System.Drawing.Image)(resources.GetObject("cmdekle.Image")));
            this.cmdekle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdekle.Location = new System.Drawing.Point(800, 48);
            this.cmdekle.Name = "cmdekle";
            this.cmdekle.Size = new System.Drawing.Size(264, 40);
            this.cmdekle.TabIndex = 4;
            this.cmdekle.Text = "Dip Toplam  Bas";
            this.cmdekle.Click += new System.EventHandler(this.cmdekle_Click);
            // 
            // cmdcikar
            // 
            this.cmdcikar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdcikar.Image = ((System.Drawing.Image)(resources.GetObject("cmdcikar.Image")));
            this.cmdcikar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdcikar.Location = new System.Drawing.Point(800, 8);
            this.cmdcikar.Name = "cmdcikar";
            this.cmdcikar.Size = new System.Drawing.Size(264, 36);
            this.cmdcikar.TabIndex = 3;
            this.cmdcikar.Text = "Eklenen Ürün Bas";
            this.cmdcikar.Click += new System.EventHandler(this.cmdcikar_Click);
            // 
            // mycon
            // 
            this.mycon.ConnectionString = "server=localhost";
            this.mycon.FireInfoMessageEventOnUserErrors = false;
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Text = "Baský önizleme";
            this.printPreviewDialog1.Visible = false;
            this.printPreviewDialog1.Load += new System.EventHandler(this.printPreviewDialog1_Load);
            // 
            // printDocument1
            // 
            this.printDocument1.EndPrint += new System.Drawing.Printing.PrintEventHandler(this.printDocument1_EndPrint);
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(608, 362);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(92, 40);
            this.button1.TabIndex = 6;
            this.button1.Text = "button1";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(488, 366);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(92, 40);
            this.button2.TabIndex = 7;
            this.button2.Text = "button2";
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtWritten
            // 
            this.txtWritten.Location = new System.Drawing.Point(704, 378);
            this.txtWritten.Name = "txtWritten";
            this.txtWritten.Size = new System.Drawing.Size(40, 20);
            this.txtWritten.TabIndex = 31;
            this.txtWritten.Text = "0";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(376, 12);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(368, 236);
            this.listView1.TabIndex = 32;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Width = 83;
            // 
            // printDocument2
            // 
            this.printDocument2.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument2_PrintPage);
            // 
            // cmdhepsi
            // 
            this.cmdhepsi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdhepsi.Image = ((System.Drawing.Image)(resources.GetObject("cmdhepsi.Image")));
            this.cmdhepsi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmdhepsi.Location = new System.Drawing.Point(800, 96);
            this.cmdhepsi.Name = "cmdhepsi";
            this.cmdhepsi.Size = new System.Drawing.Size(264, 40);
            this.cmdhepsi.TabIndex = 33;
            this.cmdhepsi.Text = "Tümünü Yazdýr";
            this.cmdhepsi.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnEklenen
            // 
            this.btnEklenen.AccessibleName = "EKLENEN_URUN_BAS";
            this.btnEklenen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEklenen.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEklenen.ForeColor = System.Drawing.Color.LightGray;
            this.btnEklenen.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnEklenen.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnEklenen.Location = new System.Drawing.Point(11, 19);
            this.btnEklenen.Name = "btnEklenen";
            this.btnEklenen.Size = new System.Drawing.Size(300, 64);
            this.btnEklenen.TabIndex = 107;
            this.btnEklenen.Text = "EKLENEN ÜRÜN BAS";
            this.btnEklenen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEklenen.UseVisualStyleBackColor = false;
            this.btnEklenen.Click += new System.EventHandler(this.btnEklenen_Click);
            // 
            // btnDipToplam
            // 
            this.btnDipToplam.AccessibleName = "DIP_TOPLAM_BAS";
            this.btnDipToplam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDipToplam.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDipToplam.ForeColor = System.Drawing.Color.LightGray;
            this.btnDipToplam.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnDipToplam.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnDipToplam.Location = new System.Drawing.Point(12, 110);
            this.btnDipToplam.Name = "btnDipToplam";
            this.btnDipToplam.Size = new System.Drawing.Size(300, 64);
            this.btnDipToplam.TabIndex = 108;
            this.btnDipToplam.Text = "DÝP TOPLAM BAS";
            this.btnDipToplam.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDipToplam.UseVisualStyleBackColor = false;
            this.btnDipToplam.Click += new System.EventHandler(this.btnDipToplam_Click);
            // 
            // btnTumu
            // 
            this.btnTumu.AccessibleName = "TUMUNU_BAS";
            this.btnTumu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnTumu.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnTumu.ForeColor = System.Drawing.Color.LightGray;
            this.btnTumu.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnTumu.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnTumu.Location = new System.Drawing.Point(11, 202);
            this.btnTumu.Name = "btnTumu";
            this.btnTumu.Size = new System.Drawing.Size(300, 64);
            this.btnTumu.TabIndex = 109;
            this.btnTumu.Text = "TÜMÜNÜ BAS";
            this.btnTumu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTumu.UseVisualStyleBackColor = false;
            this.btnTumu.Click += new System.EventHandler(this.btnTumu_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.AccessibleName = "KAPAT";
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnKapat.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKapat.ForeColor = System.Drawing.Color.LightGray;
            this.btnKapat.Image = global::RESISFRONT.Properties.Resources.isik;
            this.btnKapat.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnKapat.Location = new System.Drawing.Point(12, 299);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(300, 64);
            this.btnKapat.TabIndex = 110;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // printDocument3
            // 
            this.printDocument3.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument3_PrintPage);
            // 
            // frmadisyonbas
            // 
            this.AccessibleName = "RESMI_ADISYON_BASIMI";
            this.AutoScaleBaseSize = new System.Drawing.Size(10, 22);
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(331, 398);
            this.ControlBox = false;
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnTumu);
            this.Controls.Add(this.btnDipToplam);
            this.Controls.Add(this.btnEklenen);
            this.Controls.Add(this.cmdhepsi);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.txtWritten);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmdcikis);
            this.Controls.Add(this.cmdekle);
            this.Controls.Add(this.cmdcikar);
            this.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmadisyonbas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RESMÝ ADÝSYON BASIMI";
            this.Load += new System.EventHandler(this.frmadisyonbas_Load);
            this.ResumeLayout(false);

		}
        #endregion

        private void printDocument3_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //Font font=new Font("Printer 13cpi",7);
            Brush siyah;
            Font font = new Font("System", 9);
            siyah = Brushes.Black;
            printDocument2.DefaultPageSettings.Margins.Bottom = 0;
            printDocument2.DefaultPageSettings.Margins.Left = 0;
            printDocument2.DefaultPageSettings.Margins.Right = 0;
            printDocument2.DefaultPageSettings.Margins.Top = 0;





            int y = 0;

            e.Graphics.DrawString("123456789012345678901234567890123456789012", font, siyah, 0, 0);

            e.Graphics.DrawString("aaaa23456789012345678901234567890123456789012345678901234567890", font, siyah, 50, 10);
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void ybul()
		{
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd=new SqlCommand("SELECT * FROM adisyon_temp_tbl where adisyon_temp_adisyon_no=@1 order by adisyon_temp_id desc",mycon);
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value=frmAnaForm.adisyonNo;
			SqlDataReader mydr = mycmd.ExecuteReader();
			if(mydr.Read())
			{
				ydeger=Convert.ToInt32(mydr.GetString(9).ToString());
			}
			else
			{
			}

		}
		
        private void kayitet()
		{
			
			mycon.Close();
			mycon.Open();
			//SqlCommand mycmd = new SqlCommand ("select Adisyon_no,Adet,Tutar,stk_krt_ad,id from sip_temp_tablo inner join stk_krt_tbl on Urun_no=stk_krt_id  where adisyon_No=@1 and ozellik=@2  ",mycon);
            SqlCommand mycmd =new SqlCommand();
            mycmd.Connection=mycon;
            mycmd.CommandText="select sip_temp_id as id,sip_temp_adisyon_no as Adisyon_no,(sip_temp_miktar*sip_temp_porsiyon_miktar) as Adet,"+
            "sip_temp_tutar as Tutar,sip_temp_stk_krt_id,stk_krt_ad,(sip_temp_stk_krt_id) as id from sip_temp_tbl "+
            "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id  where sip_temp_adisyon_no=@1 and sip_temp_ozellik=@2";
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value ="0";
			SqlDataAdapter myadpt=new SqlDataAdapter(mycmd);
			DataSet ds = new DataSet();
			myadpt.Fill(ds);
			DataRowCollection drc = ds.Tables[0].Rows;
			int sayi = drc.Count;
			if(sayi>0)
			{
				
				ustbasilmis="BASILMAMIS";
				string ad,tutari;
				ybul();
				foreach(DataRow dr in drc)
				{
					ydeger=ydeger+13;
					if (ydeger==457)
						ydeger=ydeger+106;
					
					#region bosluk
					//										#region ikinci
					//									
					//											if (dr["stk_krt_ad"].ToString().Length>20)
					//											{
					//												bosluk="";
					//
					//												ad=dr["stk_krt_ad"].ToString().Substring(0,20);
					//											}
					//											else
					//											{
					//												bosluk="";
					//												for (int i=1;i<=20-dr["stk_krt_ad"].ToString().Length;i++)
					//												{
					//													bosluk=bosluk+"X";
					//												}
					//												ad=dr["stk_krt_ad"].ToString()+bosluk;
					//											}
					//											if (dr["Adet"].ToString().Length>4)
					//											{
					//												bosluk="";
					//												adeti=dr["Adet"].ToString().Substring(0,4);
					//											}
					//											else
					//											{
					//												bosluk="";
					//												for (int i=1;i<=4-dr["Adet"].ToString().Length; i++)
					//												{
					//													bosluk=bosluk+"X";
					//												}
					//												adeti=dr["Adet"].ToString()+bosluk;
					//											}
					//					
					//											if (dr["Tutar"].ToString().Length>6)
					//											{
					//												bosluk="";
					//												tutari=dr["Tutar"].ToString().Substring(0,6);
					//											}
					//											else
					//											{
					//												bosluk="";
					//												for (int i=1;i<=6-dr["Tutar"].ToString().Length; i++)
					//												{
					//													bosluk=bosluk+"X";
					//												}
					//												tutari=dr["Tutar"].ToString()+bosluk;
					//											}
					//										
					//										#endregion
					#endregion

					ad=dr["stk_krt_ad"].ToString().Replace("ü","u");
					ad=dr["stk_krt_ad"].ToString().Replace("Ü","U");
					ad=ad.Replace("ö","o");
					ad=ad.Replace("Ö","O");
					ad=ad.Replace("Ý","I");
					ad=ad.Replace("ý","i");
					ad=ad.Replace("Ð","G");
					ad=ad.Replace("ð","g");
					ad=ad.Replace("Þ","S");
					ad=ad.Replace("þ","s");
					ad=ad.Replace("Ç","C");
					ad=ad.Replace("ç","c");
					
					mycon.Close();
					mycon.Open();
					SqlCommand mycmd1 = new SqlCommand();
                    mycmd1.Connection=mycon;
                    string sayisi=Convert.ToDecimal(dr["Adet"].ToString()).ToString("#,##");
                    string tutarit = Convert.ToDecimal(dr["Tutar"].ToString()).ToString("#,##");
                    ////mycmd.CommandText="INSERT INTO adisyon_temp_tbl (adisyon_temp_adi, adisyon_temp_ozellik, adisyon_temp_adet, adisyon_temp_tutar,"+
                    ////    "adisyon_temp_adisyon_no, adisyon_temp_urun_id,"+
                    ////    "adisyon_temp_yazdirildi, adisyon_temp_y_eksen,adisyon_temp_x_eksen) VALUES (@1,@2,@3,@4,@5,@6,@7,@8,@9)";					
                    mycmd1.CommandText = "INSERT INTO adisyon_temp_tbl (adisyon_temp_adi, adisyon_temp_ozellik, adisyon_temp_adet, adisyon_temp_tutar," +
                        "adisyon_temp_adisyon_no, adisyon_temp_urun_id," +
                        "adisyon_temp_yazdirildi, adisyon_temp_y_eksen,adisyon_temp_x_eksen) VALUES (@1,@2,@3,@4,@5,@6,@7,@8,@9)";
					mycmd1.Parameters.Clear();
					mycmd1.Parameters.Add("@1",SqlDbType.VarChar).Value =ad;//dr["stk_krt_ad"].ToString();
					mycmd1.Parameters.Add("@2",SqlDbType.VarChar).Value ="";
					mycmd1.Parameters.Add("@3",SqlDbType.VarChar).Value =sayisi;
					mycmd1.Parameters.Add("@4",SqlDbType.VarChar).Value =tutarit;
					mycmd1.Parameters.Add("@5",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
					mycmd1.Parameters.Add("@6",SqlDbType.VarChar).Value =dr["sip_temp_stk_krt_id"].ToString();
					mycmd1.Parameters.Add("@7",SqlDbType.VarChar).Value ="0";
					mycmd1.Parameters.Add("@8",SqlDbType.VarChar).Value ="0";
                    mycmd1.Parameters.Add("@9", SqlDbType.VarChar).Value = ydeger.ToString() ;
                   // mycmd1.ExecuteNonQuery();
					if(mycmd1.ExecuteNonQuery()<1)
					{
                        frmHataMesaji frm = new frmHataMesaji();
                        frm.lblsatir1.Text = "HATA..!";
                        frm.lblsatir2.Text = "KAYIT ÝÞLEMÝ GERÇEKLEÞMEDÝ.";
                        frm.ShowDialog();
						//MessageBox.Show(Dil.MetinCevir("Kayýt iþlemi gerçekleþmedi!"),"HATA");
						mycon.Close();
					}
					else
					{	
						


						mycon.Close();
						mycon.Open();
						SqlCommand mycmd2 = new SqlCommand();
                        mycmd2.Connection = mycon;
                        mycmd2.CommandText = "select * from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1";
                        //("select * from ozellik_ekle inner join stk_krt_tbl on ozellik_ekle_urun_id=stk_krt_id  where ozellik_ekle_urunsirano=@1",mycon);
						mycmd2.Parameters.Clear();
						mycmd2.Parameters.Add("@1",SqlDbType.VarChar).Value =dr["id"].ToString();
						
						SqlDataAdapter myadpt2=new SqlDataAdapter(mycmd2);
						DataSet ds2 = new DataSet();
						myadpt2.Fill(ds2);
						DataRowCollection drc2 = ds2.Tables[0].Rows;
						int sayi2 = drc2.Count;
						if(sayi2>0)
						{
							#region urun ozellik kayýt ediliyo
							foreach(DataRow dr2 in drc2)
							{
								ydeger=ydeger+13;
								mycon.Close();
								mycon.Open();
								SqlCommand mycmd3 = new SqlCommand ("INSERT INTO adisyon_temp_tablo (Adi1, ozellik, adet, tutar, adisyon_no, urun_id, yazdirildi, yekseni1,xekseni) VALUES (@1,@2,@3,@4,@5,@6,@7,@8,@9)",mycon);					
								mycmd3.Parameters.Clear();
								mycmd3.Parameters.Add("@1",SqlDbType.VarChar).Value =dr2["stk_krt_ad"].ToString();
								mycmd3.Parameters.Add("@2",SqlDbType.VarChar).Value ="";
								mycmd3.Parameters.Add("@3",SqlDbType.VarChar).Value =dr2["ozellik_ekle_urun_miktar"].ToString();
								mycmd3.Parameters.Add("@4",SqlDbType.VarChar).Value =dr2["ozellik_ekle_urun_tutar"].ToString();
								mycmd3.Parameters.Add("@5",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
								mycmd3.Parameters.Add("@6",SqlDbType.VarChar).Value ="";
								mycmd3.Parameters.Add("@7",SqlDbType.VarChar).Value ="0";
								mycmd3.Parameters.Add("@8",SqlDbType.VarChar).Value ="10";
								mycmd3.Parameters.Add("@9",SqlDbType.VarChar).Value =Convert.ToString(ydeger);
								if(mycmd3.ExecuteNonQuery()<1)
								{
									frmHataMesaji frm=new frmHataMesaji();
                                    frm.lblsatir1.Text = "HATA..!";
                                    frm.lblsatir2.Text = "KAYIT ÝÞLEMÝ GERÇEKLEÞMEDÝ.";
                                    frm.ShowDialog();
            
									mycon.Close();
								}
								else
								{	


									//urunekle();			
								}
								
							}
							#endregion
						}
							
					}
					

				}
			}
			else
			{
				ustbasilmis="BASILMIS";
			}
		}
		
        private void Kayitetdiger()
		{
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd = new SqlCommand();
            mycmd.Connection=mycon;
            if (deger2 == null)
            {
                deger2 = " ";
            }
            if (deger3 == null)
            {
                deger3 = " ";
            }
            if (deger4 == null)
            {
                deger4 = " ";
            }
            if (deger6 == null)
            {
                deger6 = " ";
            }
            mycmd.CommandText="INSERT INTO adisyon_temp_tbl (adisyon_temp_adi, adisyon_temp_ozellik, adisyon_temp_adet, adisyon_temp_tutar," +
                        "adisyon_temp_adisyon_no, adisyon_temp_urun_id," +
                        "adisyon_temp_yazdirildi, adisyon_temp_y_eksen,adisyon_temp_x_eksen) VALUES "+
                        "(@1,@2,@3,@4,@5,@6,@7,@8,@9)";
            ////("INSERT INTO adisyon_temp_tablo (Adi1, ozellik, adet, tutar, adisyon_no, urun_id, yazdirildi, yekseni1,xekseni) VALUES (@1,@2,@3,@4,@5,@6,@7,@8,@9)",mycon);					
			mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = deger1;
            mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = deger2;
            mycmd.Parameters.Add("@3", SqlDbType.VarChar).Value = deger3;
            mycmd.Parameters.Add("@4", SqlDbType.VarChar).Value = deger4;
            mycmd.Parameters.Add("@5", SqlDbType.VarChar).Value = deger5;
            mycmd.Parameters.Add("@6", SqlDbType.VarChar).Value = deger6;
            mycmd.Parameters.Add("@7", SqlDbType.VarChar).Value = deger7;
            mycmd.Parameters.Add("@8", SqlDbType.VarChar).Value = deger8;
            mycmd.Parameters.Add("@9", SqlDbType.VarChar).Value = deger9;
            string cumle = mycmd.CommandText.ToString();
            mycmd.ExecuteNonQuery();
			if(mycmd.ExecuteNonQuery()<1)
			{
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = "HATA..!";
                frm.lblsatir2.Text = "KAYIT ÝÞLEMÝ GERÇEKLEÞMEDÝ.";
                frm.ShowDialog();
				mycon.Close();
			}
			else
			{	
						mycon.Close();
			}
		}
	
        private void tekrar()
		{
			kulbul1();
			kayitet();
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd = new SqlCommand();
            mycmd.Connection=mycon;
            mycmd.CommandText="select * from sip_detay_tbl where sip_detay_adisyon_no=@1 and sip_detay_alt_adisyon=@2";
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value ="0";
			SqlDataReader mydr=mycmd.ExecuteReader();
			if (mydr.Read())
			{
				diptoplambasilmis="BASILMAMIS";
			}
			else
			{
				diptoplambasilmis="BASILMIS";
			}
			if (diptoplambasilmis=="BASILMAMIS")
			{

                printDocument1.PrinterSettings.PrinterName = frmAnaForm.ads2;
                printDocument1.Print();
                 
                
			}
			else
			{
                frmHataMesaji frm = new frmHataMesaji();
                frm.lblsatir1.Text = "DÝKKAT..!";
                frm.lblsatir2.Text = "DÝP TOPLAM BAÞILMIÞ OLUP YENÝ EKLENEN ÜRÜN BASAMAZSINIZ.";
                frm.ShowDialog();
				//MessageBox.Show("Dip toplam basýlmýþ .Yeni eklenen ürün basamazsýnýz.",Dil.MetinCevir("DIKKAT"));
			}
		}
		
		private void cmdcikar_Click(object sender, System.EventArgs e)
		{
			
		}
	
		private void sirabul()
		{
			#region sirabul
			mycon.Close();
			mycon.Open();
            SqlCommand mycmd = new SqlCommand();
            mycmd.Connection = mycon;
            mycmd.CommandText="select * from sip_temp_tbl inner join stk_krt_tbl on sip_temp_st_krt_id=stk_krt_id" +
                " where sip_temp_adisyon_no=@1 and sip_temp_ozellik=@2";	
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value ="1";
			SqlDataReader mydr = mycmd.ExecuteReader();
			if(mydr.Read())
			{
				sira=Convert.ToInt32(mydr.GetString(9).ToString());
				mycon.Close();
			}
			else
			{
				sira=1;
				mycon.Close();
			}
			#endregion
		}
	
        private void sirala()
		{
			#region sýrala
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd = new SqlCommand ();
            mycmd.Connection=mycon;
            mycmd.CommandText="select * from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id"+
                " where sip_temp_adisyon_no=@1 and sip_temp_ozellik=@2";	
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value ="0";
			SqlDataAdapter myadpt=new SqlDataAdapter(mycmd);
			DataSet ds = new DataSet();
			myadpt.Fill(ds);
			DataRowCollection drc = ds.Tables[0].Rows;
			int sayi = drc.Count;
			if(sayi>0)
			{
				foreach(DataRow dr in drc)
				{

					mycon.Close();
					mycon.Open();
					SqlCommand mycmd1 =new SqlCommand();
                    mycmd1.Connection=mycon;
                    mycmd1.CommandText="UPDATE sip_temp_tbl SET sip_temp_sira=@2 where sip_temp_adisyon_no=@1 and "+
                        "sip_temp_id= @3 ";
					mycmd1.Parameters.Clear();
					mycmd1.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
					mycmd1.Parameters.Add("@2",SqlDbType.VarChar).Value =Convert.ToString(sira);
					mycmd1.Parameters.Add("@3",SqlDbType.VarChar).Value =dr["sip_temp_id"].ToString();
					if(mycmd1.ExecuteNonQuery()<1)
					{
						mycon.Close();
					}
					else
					{
						mycon.Close();
					}
					sira=sira+1;
				}
			}
			#endregion
		}
	
		private void xmlbul()
		{
			#region xml bul fuzuli
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd=new SqlCommand();
            mycmd.Connection=mycon;
            mycmd.CommandText="select * from sip_temp_tbl inner join stk_krt_tbl on stk_krt_id=sip_temp_stk_krt_id "+
				" left join tbl_ozellik_ekle on tbl_ozellik_ekle_urun_sira_no=sip_temp_id where sip_temp_adisyon_no=@2";
			
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value=frmAnaForm.adisyonNo;
			SqlDataAdapter myadpt=new SqlDataAdapter(mycmd);
			DataSet ds = new DataSet();
			myadpt.Fill(ds);
			DataRowCollection drc = ds.Tables[0].Rows;
			int sayi = drc.Count;
			if(sayi>0)
			{
			
								
			}
			else
			{
					frmHataMesaji frm=new frmHataMesaji();
                                    frm.lblsatir1.Text = "KAYIT YOK..!";
                                    frm.lblsatir2.Text = "ARANILAN DEÐERLERDE KAYIT BULUNAMAMIÞTIR.";
                                    frm.ShowDialog();
                //MessageBox.Show("Aranýlan deðerlerde kayýt bulunamamýþtýr.","Kayýt Yok");
			}
			mycon.Close();
			#endregion
		}
	
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
		{
		
			
			try
			{
			//	Application.CurrentCulture=new System.Globalization.CultureInfo("en-US");

				//e.HasMorePages=false;
				
				Font font=new Font("Printer 4.5cpi",9);
				Brush siyah;
				//Font font=new Font("System",9);
				siyah=Brushes.Black;
				printDocument1.DefaultPageSettings.Margins.Bottom=0;
				printDocument1.DefaultPageSettings.Margins.Left=0;
				printDocument1.DefaultPageSettings.Margins.Right=0;
				printDocument1.DefaultPageSettings.Margins.Top=0;

				mycon.Close();
				mycon.Open();
                SqlCommand mycmd = new SqlCommand();
                mycmd.Connection=mycon;
                mycmd.CommandText = "select * from adisyon_temp_tbl where adisyon_temp_adisyon_no=@1 and adisyon_temp_yazdirildi=@2 ";
				mycmd.Parameters.Clear();
				mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
				mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value ="0";
				SqlDataAdapter myadpt=new SqlDataAdapter(mycmd);
				DataSet ds = new DataSet();
				myadpt.Fill(ds);
				DataRowCollection drc = ds.Tables[0].Rows;
				int sayi = drc.Count;
				if(sayi>0)
				{		
					int y=0;
					foreach(DataRow dr in drc)
					{	
						string ad,adeti,tutari;
						#region bosluk
						//					#region ikinci
						//					if(dr["ozellik"].ToString().Length>0)
						//					{
						//						ad=dr["Adi1"].ToString();
						//						adeti=dr["adet"].ToString();
						//						tutari=dr["adet"].ToString();
						//
						//					}
						//					else
						//					{
						//						if (dr["Adi1"].ToString().Length>=20)
						//						{
						//							bosluk="";
						//							ad=dr["Adi1"].ToString().Substring(0,20);
						//						}
						//						else
						//						{
						//							bosluk="";
						//							for (int i=1;i<=20-dr["Adi1"].ToString().Length;i++)
						//							{
						//								bosluk=bosluk+"0";
						//							}
						//							ad=dr["Adi1"].ToString()+bosluk;
						//						}
						//						if (dr["adet"].ToString().Length>=4)
						//						{
						//							bosluk="";
						//							adeti=dr["adet"].ToString().Substring(0,4);
						//						}
						//						else
						//						{
						//							bosluk="";
						//							for (int i=1;i<=4-dr["adet"].ToString().Length; i++)
						//							{
						//								bosluk=bosluk+"0";
						//							}
						//							adeti=dr["adet"].ToString()+bosluk;
						//						}
						//
						//						if (dr["tutar"].ToString().Length>=6)
						//						{
						//							bosluk="";
						//							tutari=dr["adet"].ToString().Substring(0,6);
						//						}
						//						else
						//						{
						//							bosluk="";
						//							for (int i=1;i<=6-dr["tutar"].ToString().Length; i++)
						//							{
						//								bosluk=bosluk+"0";
						//							}
						//							tutari=bosluk+dr["tutar"].ToString();
						//						}
						//					}
						//					#endregion
						#endregion

                        ad = dr["adisyon_temp_adi"].ToString();
                        adeti = dr["adisyon_temp_adet"].ToString();
                        tutari = dr["adisyon_temp_tutar"].ToString();
						int x;
                        x = Convert.ToInt32(dr["adisyon_temp_y_eksen"].ToString());
						if(x==0)
						{
							x=0;
						}
						else
						{
                            x = Convert.ToInt32(dr["adisyon_temp_y_eksen"].ToString());
						}

						if (ad.Length>20)
							ad=ad.Substring(0,20);
						string sontut="";
					//	Application.CurrentCulture=new System.Globalization.CultureInfo("en-US");
                        string kontrol=dr["adisyon_temp_tutar"].ToString();
                        if (kontrol != "" && kontrol != " ")

                            sontut = Convert.ToDecimal(dr["adisyon_temp_tutar"].ToString()).ToString("#,##0.00");
						else
							sontut="";
                        e.Graphics.DrawString(ad, font, siyah, x, Convert.ToInt32(dr["adisyon_temp_x_eksen"].ToString()));//Convert.ToInt32(dr["yekseni1"].ToString()),Convert.ToInt32(dr["xekseni"].ToString()));
                        e.Graphics.DrawString(dr["adisyon_temp_adet"].ToString(), font, siyah, Convert.ToInt32(x2), Convert.ToInt32(dr["adisyon_temp_x_eksen"].ToString()));
                        e.Graphics.DrawString(sontut, font, siyah, Convert.ToInt32(y2), Convert.ToInt32(dr["adisyon_temp_x_eksen"].ToString()));
                        string kontrolid = dr["adisyon_temp_urun_id"].ToString();
                        if (kontrolid!="0")
                        {
                            
                        }
                       siptempguncelle(kontrolid);


                            guncelle(dr["adisyon_temp_urun_id"].ToString());
                            if (Convert.ToInt32(dr["adisyon_temp_x_eksen"].ToString()) == 457)
                            MessageBox.Show(Dil.MetinCevir("BIRDEN_FAZLA_KAGIT_KOYUNUZ"),Dil.MetinCevir("DIKKAT"));
							artir=artir+1;
						
					
					}
					
					
					
				}
			
			
			}
			catch//(Exception ex)
			{
               // MessageBox.Show("Error on:" + ex);
			}
			
		}
	
        private void diger()
		{
			 printDocument1_PrintPage(null, null);
		}
		
        private void siptempguncelle(string urunid)
		{
			#region siptempguncelle
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd7 = new SqlCommand ();
            mycmd7.Connection=mycon;
            mycmd7.CommandText="UPDATE sip_temp_tbl SET sip_temp_ozellik= @1 WHERE sip_temp_stk_krt_id=@2";
            //" and sip_temp_adisyon_no='"+frmAnaForm.adisyonNo+"'";					
			mycmd7.Parameters.Clear();
			mycmd7.Parameters.Add("@1",SqlDbType.VarChar).Value ="1";
			mycmd7.Parameters.Add("@2",SqlDbType.VarChar).Value =urunid;
			if(mycmd7.ExecuteNonQuery()<1)
			{
			}
			else
			{
				mycon.Close();
			}
			#endregion

		}
		
        private void guncelle(string urunidisi)
		{
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd1 =new SqlCommand();
            mycmd1.Connection=mycon;
            mycmd1.CommandText = "UPDATE adisyon_temp_tbl SET adisyon_temp_yazdirildi= @1 "+
                "WHERE adisyon_temp_urun_id=@2 and adisyon_temp_adisyon_no='"+frmAnaForm.adisyonNo+"'";
			mycmd1.Parameters.Clear();
			mycmd1.Parameters.Add("@1",SqlDbType.VarChar).Value ="1";
			mycmd1.Parameters.Add("@2",SqlDbType.VarChar).Value =urunidisi;
			if(mycmd1.ExecuteNonQuery()<1)
			{
				mycon.Close();
			}
			else
			{
				mycon.Close();
			}
			
		}

		private void frmadisyonbas_Load(object sender, System.EventArgs e)
		{
            Kutuphane.TumKontrolleriCevir(this.Controls);
            ////mycoon coon =new mycoon();
            mycon.ConnectionString = baglanti.adres2();
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd=new SqlCommand("select * from tbl_printer_gonder",mycon);
			SqlDataReader mysqlrdr=mycmd.ExecuteReader();
			if(mysqlrdr.Read())
			{
                x1 = mysqlrdr["tbl_printer_gonder_baslik_x"].ToString();
                x2 = mysqlrdr["tbl_printer_gonder_baslik_y"].ToString();
                y1 = mysqlrdr["tbl_printer_gonder_masa_x"].ToString();
                y2 = mysqlrdr["tbl_printer_gonder_masa_y"].ToString();
			}
			else
			{
				x1="160";
				x2="170";
				y1="200";
				y2="205";
			}
				
			
			kulbul();


		}
		
        private void kulbul()
		{
			#region kullanýcý bulunuyor
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd = new SqlCommand();
            mycmd.Connection = mycon;
            mycmd.CommandText = "select kullanici_ad,masa_ad,sip_detay_kuver_adet from sip_detay_tbl inner join masa_tbl" +
            " on sip_detay_masa_id=masa_id inner join kullanici on sip_detay_garson_id=kullanici_id where sip_detay_adisyon_no=@1";
            
            //"select Kullanici_isim,Masa_Ad,Kuver_adet from sip_detay inner join masa  on Masa_ID=Masa_No inner join kullanici on Garson_No=Kullanici_Id where Adisyon_No=@1",mycon);	
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			SqlDataReader mydr = mycmd.ExecuteReader();
			if(mydr.Read())
			{
				
				garsonadi=mydr.GetString(0).ToString();
				masaadi=mydr.GetString(1).ToString();
				kuver=mydr.GetString(2).ToString();
				mycon.Close();
			}
			else
			{
				sira=1;
				mycon.Close();
			}
			#endregion

		}
		
        private void kulbul1()//kullanýcý,adisyon vb. statik üst bilgiler
		{
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd1 = new SqlCommand ();
            mycmd1.Connection=mycon;
            mycmd1.CommandText = "select * from adisyon_temp_tbl where adisyon_temp_ozellik =@1";
            // and
			mycmd1.Parameters.Clear();
			mycmd1.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			SqlDataReader mydr1 = mycmd1.ExecuteReader();
			if(mydr1.Read())
			{
				mycon.Close();
			}
			else
			{
				#region kullanýcý bulunuyor
				
				deger1="ADISYON :   " +frmAnaForm.adisyonNo;
				deger2=frmAnaForm.adisyonNo;
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="50";
				deger9="0";
				Kayitetdiger();
	
					deger1=DateTime.Now.ToString("dd-MM-yyyy");
					deger2=frmAnaForm.adisyonNo;
					deger5=frmAnaForm.adisyonNo;
					deger7="0";
					//deger8="185";
                    deger8 = "50";
					deger9="13";
					Kayitetdiger();
				deger1="GARSON :   "+garsonadi;
				deger2=frmAnaForm.adisyonNo;
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="50";
				deger9="26";
				Kayitetdiger();

					deger1=DateTime.Now.ToString("HH:mm:ss");
					deger2=frmAnaForm.adisyonNo;
					deger5=frmAnaForm.adisyonNo;
					deger7="0";
					//deger8="185";
                    deger8 = "50";
					deger9="41";
					Kayitetdiger();

					
				
					deger1="MASA :     "+masaadi;
					deger2=frmAnaForm.adisyonNo;
					deger5=frmAnaForm.adisyonNo;
					deger7="0";
					deger8="50";
					deger9="52";
					Kayitetdiger();

					deger1="KUVER :    "+kuver;
					deger2=frmAnaForm.adisyonNo;
					deger5=frmAnaForm.adisyonNo;
					deger7="0";
					deger8="50";
					deger9="65";
					Kayitetdiger();

				deger1="URUN ADI";
				deger2=frmAnaForm.adisyonNo;
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="0";
				deger9="83";
				Kayitetdiger();

				deger1="ADET";
				deger2=frmAnaForm.adisyonNo;
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="150";
				deger9="83";
				Kayitetdiger();

				deger1="TUTAR";
				deger2=frmAnaForm.adisyonNo;
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="200";
				deger9="83";
				Kayitetdiger();

				deger1="=================================";
				deger2=frmAnaForm.adisyonNo;
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="0";
				deger9="93";
				Kayitetdiger();
			#endregion
			}
		}

		private void cmdcikis_Click(object sender, System.EventArgs e)
		{
			
		}
		
		private void button2_Click(object sender, System.EventArgs e)
		{
			listView1.Items.Clear();
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd = new SqlCommand ();
            mycmd.Connection=mycon;
            mycmd.CommandText="select * from adisyon_temp_tbl where sip_temp_adisyon_no=@1 and sip_temp_yazdirildi=@2 ";
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value ="0";
			SqlDataAdapter myadpt=new SqlDataAdapter(mycmd);
			DataSet ds = new DataSet();
			myadpt.Fill(ds);
			DataRowCollection drc = ds.Tables[0].Rows;
			int sayi = drc.Count;
			if(sayi>0)
			{		
				
				foreach(DataRow dr in drc)
				
				{	

					ListViewItem lvi = new ListViewItem(new string[]{

																		dr["adisyon_temp_id"].ToString(),
																		dr["adisyon_temp_adi"].ToString(),
																		dr["adisyon_temp_adet"].ToString(),
																		dr["adisyon_temp_tutar"].ToString(),
																	},-1);

					listView1.Items.Add(lvi);
					
				}
			}

			

		}

		private void diptoplam()
		{
			double odenmis,indirim,adisyontutar;
			
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd = new SqlCommand ();
            mycmd.Connection=mycon;
            mycmd.CommandText="select * from sip_detay_tbl where sip_detay_adisyon_no=@1 and sip_detay_alt_adisyon=@2";
			mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			mycmd.Parameters.Add("@2",SqlDbType.VarChar).Value ="0";
			SqlDataReader mydr=mycmd.ExecuteReader();
			if (mydr.Read())
			{
				
				

				diptoplambasilmis="BASILMAMIS";
				adisyontutar=Convert.ToDouble(mydr["sip_detay_tutar"].ToString());
				indirim=Convert.ToDouble(mydr["sip_detay_indirim_tutar"].ToString());
				ybul();
				if ((ydeger + 120) >=500)
				{
                    ////MessageBox.Show("Dip toplam ikinci sayfaya yazýlacak lütfen ikinci kaðýt koyunuz",Dil.MetinCevir("DIKKAT"));
                    frmHataMesaji frm=new frmHataMesaji();
                    frm.lblsatir1.Text = Dil.MetinCevir("DIKKAT");
                    frm.lblsatir2.Text = Dil.MetinCevir("DIP_TOPLAM_IKINCI_SAYFAYA_YAZDIRILACAKTIR_LUTFEN_KAGIT_KOYDUGUNUZA_EMIN_OLUNUZ");
                    frm.ShowDialog();
            		ydeger = ydeger - 500 ;
					if  (ydeger <= 0)
						ydeger = 106;
				}
				deger1="=================================";
				deger4="";
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="40";
				
				deger9=Convert.ToString(ydeger+13);
				Kayitetdiger();

				if ( adisyontutar>0)
				{
				
					deger1=Dil.MetinCevir("ADISYON_TOPLAM:");
					deger4=Convert.ToString(adisyontutar);
					deger5=frmAnaForm.adisyonNo;
					deger7="0";
					deger8="40";
					ybul();
					deger9=Convert.ToString(ydeger+13);
					Kayitetdiger();
				}
				if (indirim!=0)
				{
					deger1=Dil.MetinCevir("INDIRIM_TOPLAM:");
					deger4=Convert.ToString(indirim);
					deger5=frmAnaForm.adisyonNo;
					deger7="0";
					deger8="40";
					ybul();
					deger9=Convert.ToString(ydeger+20);
					Kayitetdiger();
				}
				mycon.Close();
				mycon.Open();
                SqlCommand mycmd1 = new SqlCommand();
                mycmd1.Connection = mycon;
                mycmd1.CommandText="SELECT sum(odeme_tutar) FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no";
				mycmd1.Parameters.Clear();
				mycmd1.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
				
				SqlDataReader mydr1=mycmd1.ExecuteReader();
				if (mydr1.Read())
				{

					deger1=Dil.MetinCevir("ODENMIS_TOPLAM:");
					deger4= mydr1.GetString(0).ToString();
					deger5=frmAnaForm.adisyonNo;
					deger7="0";
					deger8="40";
					ybul();
					deger9=Convert.ToString(ydeger+20);
					odenmis=Convert.ToDouble(deger4);
					Kayitetdiger();
					
				}
				else
				{
					odenmis=0;
				}

				deger1="=================================";
				deger4="";//Convert.ToString(adisyontutar);
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="40";
				ybul();
				deger9=Convert.ToString(ydeger+13);
				Kayitetdiger();

				deger1=Dil.MetinCevir("ODENECEK_TOPLAM:");
				deger4= Convert.ToString(adisyontutar-(indirim+odenmis));
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="40";
				ybul();
				deger9=Convert.ToString(ydeger+20);
				Kayitetdiger();
				deger1=Dil.MetinCevir("AFIYET_OLSUN:");
				deger4= "";//Convert.ToString(adisyontutar-(indirim+odenmis));
				deger5=frmAnaForm.adisyonNo;
				deger7="0";
				deger8="40";
				ybul();
				deger9=Convert.ToString(ydeger+20);
				Kayitetdiger();

			}
			else
			{
				diptoplambasilmis="BASILMIS";
			}
			
		}

		private void cmdekle_Click(object sender, System.EventArgs e)
		{
			
		}

        public static string dondur(string donen)
        {
            string degerdenem = donen;
            int a = donen.Length;
            if (a < 42)
            {
                a = 42 - a;
                for (int i = 0; i <= a-1; i++)
                {
                    degerdenem = degerdenem + " ";
                }
            }
            if (a>42)
            {
                degerdenem = degerdenem.Substring(0, 41);
            }
            if (a == 42)
            {
                degerdenem = degerdenem;
            }
            return degerdenem;

        }

        public static string sayisaldondur(string ad)
        {

            if (ad.Length > 25)
                ad = ad.Substring(0, 25);
            if (ad.Length <= 25)
            {
                int dd = 25 - ad.Length;
                for (int i = 0; i < dd; i++)
                {
                    ad = ad + " ";
                }
            }
            return (ad);
        }

private void printDocument2_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
		{
			//Font font=new Font("Printer 13cpi",7);
			Brush siyah;
			Font font=new Font("System",9);
			siyah=Brushes.Black;
			printDocument2.DefaultPageSettings.Margins.Bottom=0;
			printDocument2.DefaultPageSettings.Margins.Left=0;
			printDocument2.DefaultPageSettings.Margins.Right=0;
			printDocument2.DefaultPageSettings.Margins.Top=0;
			
			mycon.Close();
			mycon.Open();
            SqlCommand mycmd3 = new SqlCommand();
            mycmd3.Connection = mycon;
            mycmd3.CommandText="SELECT sum(odeme_tutar) FROM odeme_tbl where odeme_adisyon_no=@1 group by odeme_adisyon_no"; mycmd3.Parameters.Clear();
			mycmd3.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
            SqlDataAdapter myadpt3 = new SqlDataAdapter(mycmd3);
            DataSet ds3 = new DataSet();
            myadpt3.Fill(ds3);
            DataRowCollection drc3 = ds3.Tables[0].Rows;
            int sayi3 = drc3.Count;
            //SqlDataReader mydr3=mycmd3.ExecuteReader();
			if (sayi3>0)
			{
                foreach (DataRow dr3 in drc3)
                {
                    podenmis = Convert.ToString(dr3[0].ToString());
                }
               // podenmis =mydr3.GetString(0).ToString();
					
			}
			else
			{
				podenmis="0";
			}
			
			
			
			
			
			
			mycon.Close();
			mycon.Open();
            SqlCommand mycmd1 = new SqlCommand();
            mycmd1.Connection = mycon;
            mycmd1.CommandText="select * from sip_detay_tbl inner join kullanici on kullanici_id=sip_detay_garson_id " +
                   " inner join masa_tbl on sip_detay_masa_id=masa_id where sip_detay_adisyon_no=@1";
			mycmd1.Parameters.Clear();
			mycmd1.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			SqlDataAdapter myadpt1=new SqlDataAdapter(mycmd1);
			DataSet ds1 = new DataSet();
			myadpt1.Fill(ds1);
			DataRowCollection drc1 = ds1.Tables[0].Rows;
			int sayi1 = drc1.Count;
			if(sayi1>0)
			{		
			
				foreach(DataRow dr1 in drc1)
				{	
					pkuver=dr1["sip_detay_kuver_adet"].ToString();
					pgarson=dr1["kullanici_ad"].ToString();
					pmasa=dr1["masa_ad"].ToString();
					ptoplam=dr1["sip_detay_tutar"].ToString();
					pindirim=dr1["sip_detay_indirim_tutar"].ToString();
				}
			}

            int y=0;
            



            //	e.Graphics.DrawString(Dil.MetinCevir("ADISYON_NO_") + frmAnaForm.adisyonNo ,font,siyah,50,y);
            e.Graphics.DrawString(dondur(Dil.MetinCevir("ADISYON_NO_") + frmAnaForm.adisyonNo), font, siyah, 0, 0);
            e.Graphics.DrawString(dondur("Tarih:" +DateTime.Now.ToString("dd-MM-yyyy")),font,siyah,0,y+13);
            e.Graphics.DrawString(dondur("Saat:"+DateTime.Now.ToString("HH:mm:ss")), font, siyah, 0, y + 26);
            e.Graphics.DrawString(dondur(Dil.MetinCevir("GARSON_ADI_")+pgarson),font,siyah,0,39);
		
			e.Graphics.DrawString(dondur(Dil.MetinCevir("MASA_NO_")+pmasa),font,siyah,0,y+52);
			e.Graphics.DrawString(dondur(Dil.MetinCevir("KUVER_ADET_")+pkuver),font,siyah,0,y+65);
			e.Graphics.DrawString(dondur(Dil.MetinCevir("URUN_ADI_") +"                "+ Dil.MetinCevir("ADET_")+"  "+ Dil.MetinCevir("TUTAR_")), font,siyah,0,y+80);
			//e.Graphics.DrawString(Dil.MetinCevir("ADET_"),font,siyah,Convert.ToInt32(x1),y+80);
			//e.Graphics.DrawString(Dil.MetinCevir("TUTAR_"),font,siyah,Convert.ToInt32(y1),y+80);
			e.Graphics.DrawString(dondur("------------------------------------------"),font,siyah,0,y+90);

			
			mycon.Close();
			mycon.Open();
			SqlCommand mycmd = new SqlCommand ();
            mycmd.Connection=mycon;
            //mycmd.CommandText= "select stk_krt_ad,sip_temp_tutar,(sip_temp_miktar*sip_temp_porsiyon_miktar) as Adet from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id" +
            //    " where sip_temp_adisyon_no=@1 and sip_temp_ozellik!='1'";
            mycmd.CommandText = "select stk_krt_ad,sum(sip_temp_tutar) as sip_temp_tutar,sum((sip_temp_miktar*sip_temp_porsiyon_miktar)) as Adet  from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id = stk_krt_id   where sip_temp_adisyon_no = @1 and sip_temp_ozellik!= '1' group by stk_krt_ad";


            mycmd.Parameters.Clear();
			mycmd.Parameters.Add("@1",SqlDbType.VarChar).Value =frmAnaForm.adisyonNo;
			SqlDataAdapter myadpt=new SqlDataAdapter(mycmd);
			DataSet ds = new DataSet();
			myadpt.Fill(ds);
			DataRowCollection drc = ds.Tables[0].Rows;
			int sayi = drc.Count;
			if(sayi>0)
			{		
				 y=100;
				foreach(DataRow dr in drc)
				{
					#region tüm ürünler bastýrýlýyo
					string ad;
					ad=dr["stk_krt_ad"].ToString().Replace("ü","u");
					ad=dr["stk_krt_ad"].ToString().Replace("Ü","U");
					ad=ad.Replace("ö","o");
					ad=ad.Replace("Ö","O");
					ad=ad.Replace("Ý","I");
					ad=ad.Replace("ý","i");
					ad=ad.Replace("Ð","G");
					ad=ad.Replace("ð","g");
					ad=ad.Replace("Þ","S");
					ad=ad.Replace("þ","s");
					ad=ad.Replace("Ç","C");
					ad=ad.Replace("ç","c");
					if (ad.Length>25)
						ad=ad.Substring(0,25);
					if(ad.Length<=25)
                    {
                        int dd = 25 - ad.Length;
                        for(int i=0;i<dd;i++)
                        {
                            ad = ad + " ";
                        }
                    }
                       
                   string adedidi = Convert.ToString(Convert.ToDecimal(dr["Adet"].ToString()).ToString("#,##"));
					e.Graphics.DrawString(dondur(ad +"   "+ adedidi +"    "+ Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00"))) ,font,siyah,0,y);

					y=y+13;

					//mycon.Close();
					//mycon.Open();
					//SqlCommand mycmd2 = new SqlCommand ("select * from tbl_ozellik_ekle inner join stk_krt_tbl on tbl_ozellik_ekle_urun_id=stk_krt_id where tbl_ozellik_ekle_urun_sira_no=@1",mycon);
					//mycmd2.Parameters.Clear();
					//mycmd2.Parameters.Add("@1",SqlDbType.VarChar).Value =dr["sip_temp_id"].ToString();
						
					//SqlDataAdapter myadpt2=new SqlDataAdapter(mycmd2);
					//DataSet ds2 = new DataSet();
					//myadpt2.Fill(ds2);
					//DataRowCollection drc2 = ds2.Tables[0].Rows;
					//int sayi2 = drc2.Count;
     //               if (sayi2 > 0)
     //               {
     //                   #region urun ozellik kayýt ediliyo
     //                   foreach (DataRow dr2 in drc2)
     //                   {

     //                       ad = dr2["stk_krt_ad"].ToString().Replace("ü", "u");
     //                       ad = dr2["stk_krt_ad"].ToString().Replace("Ü", "U");
     //                       ad = ad.Replace("ö", "o");
     //                       ad = ad.Replace("Ö", "O");
     //                       ad = ad.Replace("Ý", "I");
     //                       ad = ad.Replace("ý", "i");
     //                       ad = ad.Replace("Ð", "G");
     //                       ad = ad.Replace("ð", "g");
     //                       ad = ad.Replace("Þ", "S");
     //                       ad = ad.Replace("þ", "s");
     //                       ad = ad.Replace("Ç", "C");
     //                       ad = ad.Replace("ç", "c");
     //                       if (ad.Length > 25)
     //                           ad = ad.Substring(0, 25);
     //                       else
     //                           ad = ad;
     //                       e.Graphics.DrawString(ad, font, siyah, 20, y);
     //                       e.Graphics.DrawString(dr2["tbl_ozellik_ekle_urun_miktar"].ToString(), font, siyah, 150, y);
     //                       e.Graphics.DrawString(dr2["tbl_ozellik_ekle_urun_tutar"].ToString(), font, siyah, 170, y);
     //                       y = y + 13;

     //                   }
     //                   #endregion
     //               }

                    #endregion

                }
            }
	
			e.Graphics.DrawString(dondur("------------------------------------------"),font,siyah,0,y);
			y=y+13;
            if (ptoplam != "")
            {
                ptoplam = Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"));

                e.Graphics.DrawString(dondur(Dil.MetinCevir("ADISYON_TUTARI_") + " " + Convert.ToString(Convert.ToDecimal(ptoplam).ToString("#,##0.00"))), font, siyah, 0, y);
            }
			//
			//e.Graphics.DrawString(ptoplam ,font,siyah,130,y);
			if (pindirim!="0")
			{
				y=y+13;
                if (pindirim != "")
                    pindirim = Convert.ToString(Convert.ToDecimal(pindirim).ToString("#,##0.00"));
                e.Graphics.DrawString(dondur(Dil.MetinCevir("INDIRIM_TUTARI_")+" "+pindirim),font,siyah,0,y);
				
			//	e.Graphics.DrawString(pindirim,font,siyah,130,y);
			}
			if (podenmis!="0")
			{
				y=y+13;
                if (podenmis != "")
                    podenmis = Convert.ToString(Convert.ToDecimal(podenmis).ToString("#,##0.00"));
                e.Graphics.DrawString(dondur(Dil.MetinCevir("ODENMIS_TUTAR_")+" "+ podenmis), font,siyah,0,y);
				
				//e.Graphics.DrawString(podenmis,font,siyah,130,y);
			}
			string podenecek;
			podenecek=Convert.ToString(Convert.ToDecimal(ptoplam)-(Convert.ToDecimal(podenmis)+Convert.ToDecimal(pindirim)));
			y=y+13;
            if (podenecek != "")
            {
                podenecek = Convert.ToString(Convert.ToDecimal(podenecek).ToString("#,##0.00"));
                e.Graphics.DrawString(dondur(Dil.MetinCevir("ODENECEK_TUTAR_") + " " + podenecek), font, siyah, 0, y);
            }
			//e.Graphics.DrawString(podenecek,font,siyah,130,y);
			y=y+13;
			e.Graphics.DrawString(dondur("========================================== "),font,siyah,0,y);
			y=y+13;

			e.Graphics.DrawString(Dil.MetinCevir("AFIYET_OLSUN"),font,siyah,20,y);





		}

		private void printDocument1_EndPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
		{
		
			artir=1;
			//tekrar();
		}

		private void button3_Click(object sender, System.EventArgs e)
		{
			
		}

        private void btnEklenen_Click(object sender, EventArgs e)
        {
            //sirabul();
            //sirala();
            //////if (MessageBox.Show(this, "Adisyona eklenen ürünler yazdýralacak kaðýt hazýrmý.", Dil.MetinCevir("DIKKAT"), MessageBoxButtons.YesNo) == DialogResult.Yes)
            //////{
            frmHataMesaji frm = new frmHataMesaji();
            frm.lblsatir1.Text = Dil.MetinCevir("DIKKAT");
            frm.lblsatir2.Text = Dil.MetinCevir("ADISYONA_EKLENEN_URUNLERIN_YAZDIRILACAGI_KAGITIN_HAZIR_OLDUGUNA_EMIN_MISINIZ?");
            frm.ShowDialog();
            if (frmAnaForm.sonuc == "1")
            {
                tekrar();
                frmAnaForm.sonuc = "2";
            }
        }

        private void btnDipToplam_Click(object sender, EventArgs e)
        {
            ////if (MessageBox.Show(this, "Adisyon dip toplamý yazdýralacak kaðýt hazýrmý.", Dil.MetinCevir("DIKKAT"), MessageBoxButtons.YesNo) == DialogResult.Yes)
            ////{
            frmHataMesaji frm = new frmHataMesaji();
            frm.lblsatir1.Text = Dil.MetinCevir("DIKKAT");
            frm.lblsatir2.Text = Dil.MetinCevir("ADISYON_DIP_TOPLAMI_YAZDIRILACAK_KAGITIN_HAZIR_OLDUGUNA_EMIN_MISINIZ?");
            frm.ShowDialog();
            if (frmAnaForm.sonuc == "1")
            {
                diptoplam();
                //			if (diptoplambasilmis=="BASILMIS")
                //			{
                printDocument1.PrinterSettings.PrinterName = frmAnaForm.ads2;//"ADS1";
                printDocument1.Print();
                
               
                mycon.Close();
                mycon.Open();
                SqlCommand mycmd = new SqlCommand();
                mycmd.Connection=mycon;
                mycmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@2 WHERE sip_detay_adisyon_no=@1";
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                if (mycmd.ExecuteNonQuery() < 1)
                {
                    mycon.Close();
                }
                else
                {
                    mycon.Close();
                }

                //			}
                //			else
                //			{
                //				MessageBox.Show("Dip topla");
                //
                //			}
            }
        }

        private void btnTumu_Click(object sender, EventArgs e)
        {
            frmHataMesaji frm=new frmHataMesaji();
            frm.lblsatir1.Text = Dil.MetinCevir("DIKKAT");
            frm.lblsatir2.Text = Dil.MetinCevir("ADISYON_YAZDIRILACAK_KAGITIN_HAZIR_OLDUGUNA_EMIN_MISINIZ?");
            frm.ShowDialog();
            if (frmAnaForm.sonuc=="1")
            {
                printDocument2.PrinterSettings.PrinterName = frmAnaForm.ads2;//"ADS1";
                //printDocument2.PrinterSettings.PrinterName= "SPR3";
                printDocument2.Print();
                              
                mycon.Close();
                mycon.Open();
                SqlCommand mycmd = new SqlCommand();
                mycmd.Connection = mycon;
                mycmd.CommandText="UPDATE sip_detay_tbl SET sip_detay_alt_adisyon=@2 WHERE sip_detay_adisyon_no=@1";
                mycmd.Parameters.Clear();
                mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
                mycmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
                if (mycmd.ExecuteNonQuery() < 1)
                {
                    mycon.Close();
                }
                else
                {
                    mycon.Close();
                }
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            

            Close();
        }

    }
}
