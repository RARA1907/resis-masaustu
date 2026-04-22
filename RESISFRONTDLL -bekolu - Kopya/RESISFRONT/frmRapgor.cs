using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace RESISFRONT
{
	/// <summary>
	/// Summary description for frmRapgor.
	/// </summary>
	/// 
	public class frmRapgor : System.Windows.Forms.Form
	{
		public static double toplam=0;
		//private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
		//Frmgrupana frm=new Frmgrupana();
        public Int32 donen;
        private Timer timer1;
        public CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private GroupBox liner;
        private IContainer components;
		

		public frmRapgor()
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRapgor));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.liner = new System.Windows.Forms.GroupBox();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Location = new System.Drawing.Point(-2, 1);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.SelectionFormula = "";
            this.crystalReportViewer1.Size = new System.Drawing.Size(941, 551);
            this.crystalReportViewer1.TabIndex = 9;
            this.crystalReportViewer1.ViewTimeSelectionFormula = "";
            // 
            // liner
            // 
            this.liner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.liner.Location = new System.Drawing.Point(-2, 127);
            this.liner.Name = "liner";
            this.liner.Size = new System.Drawing.Size(200, 3);
            this.liner.TabIndex = 10;
            this.liner.TabStop = false;
            this.liner.Visible = false;
            // 
            // frmRapgor
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(7, 15);
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(936, 550);
            this.Controls.Add(this.liner);
            this.Controls.Add(this.crystalReportViewer1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmRapgor";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapor Hazýrlanýyor";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Closed += new System.EventHandler(this.frmRapgor_Closed);
            this.Load += new System.EventHandler(this.frmRapgor_Load);
            this.ResumeLayout(false);

		}
		#endregion

		private void frmRapgor_Load(object sender, System.EventArgs e)
		{
            //this.Text = Dil.MetinCevir("RAPOR HAZIRLANIRKEN LÜTFEN BEKLEYÝN...");
            //timer1.Start();
            //if (donen==0)
            //{
				
            //    //rptGunlukTahsilat rpt=new rptGunlukTahsilat();
            //    //rpt.Load();
            //    //crystalReportViewer1.ReportSource=rpt;
            //    //this.Text="Günlük Tahsilat Rapor Görüntüsü";
            //}
            //else if (donen==1)
            //{

            //    rptgarsonsatis rpt = new rptgarsonsatis();
            //    rpt.Load();

            //    Kutuphane.RaporKontrolleriCevir(rpt);
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Günlük Garson Tahsilat Rapor Görüntüsü");
            //    if (frmAnaForm.konfeksiyon=="1")
            //    {
            //        this.Text = Dil.MetinCevir("Günlük Görevli Tahsilat Rapor Görüntüsü");
            //        CrystalDecisions.CrystalReports.Engine.TextObject Baslik = ((CrystalDecisions.CrystalReports.Engine.TextObject)rpt.ReportDefinition.Sections[2].ReportObjects["Text10"]);
            //        Baslik.Text = Dil.MetinCevir("GÖREVLÝ TAHSÝLAT RAPORU");
            //        CrystalDecisions.CrystalReports.Engine.TextObject Baslik2 = ((CrystalDecisions.CrystalReports.Engine.TextObject)rpt.ReportDefinition.Sections[2].ReportObjects["Text9"]);
            //        Baslik2.Text = Dil.MetinCevir("ÝÞLEM NO");
            //        CrystalDecisions.CrystalReports.Engine.TextObject Baslik3 = ((CrystalDecisions.CrystalReports.Engine.TextObject)rpt.ReportDefinition.Sections[2].ReportObjects["Text8"]);
            //        Baslik3.Text = Dil.MetinCevir("Ý.TUTAR");
            //    }
                
                
            //}

            //else if (donen == 25)
            //{

            //    rptmasasatis rpt = new rptmasasatis();
            //    rpt.Load();

            //    Kutuphane.RaporKontrolleriCevir(rpt);
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Masa Tahsilat Rapor Görüntüsü");
            //    if (frmAnaForm.konfeksiyon == "1")
            //    {
            //        this.Text = Dil.MetinCevir("Masa Tahsilat Rapor Görüntüsü");
            //        CrystalDecisions.CrystalReports.Engine.TextObject Baslik = ((CrystalDecisions.CrystalReports.Engine.TextObject)rpt.ReportDefinition.Sections[2].ReportObjects["Text10"]);
            //        Baslik.Text = Dil.MetinCevir("MASA TAHSÝLAT RAPORU");
            //        CrystalDecisions.CrystalReports.Engine.TextObject Baslik2 = ((CrystalDecisions.CrystalReports.Engine.TextObject)rpt.ReportDefinition.Sections[2].ReportObjects["Text9"]);
            //        Baslik2.Text = Dil.MetinCevir("ÝÞLEM NO");
            //        CrystalDecisions.CrystalReports.Engine.TextObject Baslik3 = ((CrystalDecisions.CrystalReports.Engine.TextObject)rpt.ReportDefinition.Sections[2].ReportObjects["Text8"]);
            //        Baslik3.Text = Dil.MetinCevir("Ý.TUTAR");
            //    }


            //}

            //else if (donen == 26)
            //{

            //    rprgarsonurun rpt = new rprgarsonurun();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);

            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Garson Ürün Satýþ Raporu"), frm_garson_satilan_urun.tarihi1, frm_garson_satilan_urun.tarihi2));
            //    //rpt.SetParameterValue("toplam", toplam.ToString());
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Garson Ürün Satýþ Rapor Görüntüsü");
            //}

            //else if (donen==2)
            //{

            //    rprgunlukurun rpt = new rprgunlukurun();
            //    //rpr_gunluk_satilan rpt = new rpr_gunluk_satilan();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);

            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Satýlan Ürün Raporu"), frm_satilan_urun.tarihi1, frm_satilan_urun.tarihi2));
            //    rpt.SetParameterValue("toplam", toplam.ToString());
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Günlük Satýlmýþ Ürün Rapor Görüntüsü");
            //}


             if (donen == 88)
            {

                //  rprgunlukurun rpt = new rprgunlukurun();
                rpr_gunluk_satilan rpt = new rpr_gunluk_satilan();
                rpt.Load();
           //     Kutuphane.RaporKontrolleriCevir(rpt);

              rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Satýlan Ürün Raporu"), frm_satilan_urun.tarihi1, frm_satilan_urun.tarihi2));
               // rpt.SetParameterValue("toplam", toplam.ToString());
                crystalReportViewer1.ReportSource = rpt;
                this.Text = Dil.MetinCevir("Günlük Satýlmýþ Ürün Rapor Görüntüsü");
            }

             if (donen == 85)
             {

        
                 rptGunlukTahsilatPos rpt = new rptGunlukTahsilatPos();
                 rpt.Load();
            
                 crystalReportViewer1.ReportSource = rpt;
         
             }
            //else if (donen == 3)
            //{

            //    rprgunlukurun_max rpt = new rprgunlukurun_max();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);

            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Satýlan Ürün Raporu"), frm_satilan_urun_max.tarihi1, frm_satilan_urun_max.tarihi2));
            //    //rpt.SetParameterValue("toplam", toplam.ToString());
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Tarih Aralýðýnda En Çok Satýlmýþ Ürün Raporu");
            //}
            //else if (donen==4)
            //{

            //    dtrkuverrap rpt = new dtrkuverrap();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Günlük Kuver Detay Rapor Görüntüsü");
            //}
            //else if (donen==5)
            //{
            //    dtracikmasa rpt = new dtracikmasa();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Açýk Masa Rapor Görüntüsü");
            //}
            //else if (donen==6) //
            //{
            //    rprgunlukurun_tum rpt = new rprgunlukurun_tum();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);

            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Satýlan Ürün Raporu"), frm_satilan_urun_tum.tarihi1, frm_satilan_urun_tum.tarihi2));

            //    //rpt.SetParameterValue("toplam", toplam.ToString());
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Günlük Tüm Satýlmýþ Ürün Raporu");
            //    //dtriadelog rpt=new dtriadelog();
            //    //rpt.Load();
            //    //crystalReportViewer1.ReportSource=rpt;
            //    //this.Text="Log Ýþlemler Rapor Görüntüsü";
            //}
            //else if (donen==7)
            //{
            //    rptMusteriPaketSiparis rpt = new rptMusteriPaketSiparis();
                
            //    rpt.Load();
                
            //    Kutuphane.RaporKontrolleriCevir(rpt);
            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Müþteri Paket Þipariþleri Raporu"),frmMusteriPaketSiparis.tarihi1, frmMusteriPaketSiparis.tarihi2));
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Müþteri Paket Þipariþleri Raporu");
            ////    dtrgarsonkategori rpt=new dtrgarsonkategori();
            ////    rpt.Load();
            ////rpt.SetParameterValue("tarih",frmgunluktahsilat.tarihi1+" ile " +frmgunluktahsilat.tarihi2 +" Arasý Garson Bazlý Maliyet Raporu " );
            ////    crystalReportViewer1.ReportSource=rpt;

            ////    this.Text="Garson Ýþlemler Rapor Görüntüsü";
            //}
            //else if (donen == 77)
            //{
            //    rptMusteriSezonSiparis rpt = new rptMusteriSezonSiparis();
            //    rpt.Load();

            //    Kutuphane.RaporKontrolleriCevir(rpt);
            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Müþteri Sezon Raporu"), frmMusteriPaketSiparis.tarihi1, frmMusteriPaketSiparis.tarihi2));
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Müþteri Sezon Raporu");
            //}
            //else if (donen==8)
            //{
            //    rptMusteriSatisBilgi rpt = new rptMusteriSatisBilgi();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);
            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Satýlan Ürün Raporu"), frmMusteriSatisBilgi.tarihi1, frmMusteriSatisBilgi.tarihi2));

            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Müþteri Satýþ Bilgi Raporu");
            //}
          
            //else if (donen==9)
            //{

            //    rptGunSonu rpt = new rptGunSonu();
            //    rpt.Load();
            //    crystalReportViewer1.ReportSource=rpt;
                
            //}
            //else if (donen==10)
            //{
            //    rptFaturaUrun rpt = new rptFaturaUrun();
            //    rpt.Load();
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = "FATURA BAZLI ÝÞLEM GÖREN ÜRÜNLER RAPORU.";//rptpaket rpt=new rptpaket();
            //    //rpt.Load();
            //    //rpt.SetParameterValue("baslik",frmgunluktahsilat.tarihi1+" ile " +frmgunluktahsilat.tarihi2 +" Arasýnda Paket Servis Satýþ  Raporu " );
            //    ////rpt.SetParameterValue("garson","Grup Adý" );
            //    //crystalReportViewer1.ReportSource=rpt;

            //    //this.Text="Paket Servis Ýþlemleri Rapor Görüntüsü";
            //}
            //else if (donen==11)
            //{
            //    rptRslyUrun rpt = new rptRslyUrun();
            //    rpt.Load();
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = "ÝRSALÝYE BAZLI ÝÞLEM GÖREN ÜRÜNLER RAPORU.";
            //    //rpt_sarkuteri rpt=new rpt_sarkuteri();
            //    //rpt.Load();
            //    //rpt.SetParameterValue("baslik",frmgunluktahsilat.tarihi1+" ile " +frmgunluktahsilat.tarihi2 +" Arasýnda Hýzlý Satýþ Raporu " );
            //    ////rpt.SetParameterValue("garson","Grup Adý" );
            //    //crystalReportViewer1.ReportSource=rpt;

            //    //this.Text="Paket Servis Ýþlemleri Rapor Görüntüsü";
            //}
            //else if (donen == 12)
            //{
            //    rprgunlukurun_adisyon rpt = new rprgunlukurun_adisyon();
            //    rpt.Load();
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = "ADÝSYON BAZLI GÜNLÜK SATILAN ÜRÜNLER RAPORU.";
            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("Günlük Adisyon Bazlý Satýlmýþ Ürün Raporu")));
            //    //rpt_sarkuteri rpt=new rpt_sarkuteri();
            //    //rpt.Load();
            //    //rpt.SetParameterValue("baslik",frmgunluktahsilat.tarihi1+" ile " +frmgunluktahsilat.tarihi2 +" Arasýnda Hýzlý Satýþ Raporu " );
            //    ////rpt.SetParameterValue("garson","Grup Adý" );
            //    //crystalReportViewer1.ReportSource=rpt;

            //    //this.Text="Paket Servis Ýþlemleri Rapor Görüntüsü";
            //}
            //else if (donen==22)
            //{

            //    rpr_musteri_detay rpt = new rpr_musteri_detay();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);

            //    rpt.SetParameterValue("baslik", string.Format(Dil.MetinCevir("{0} ile {1} Arasýnda Müþteri Satýþ Raporu"), frm_musteri_hesap_detay.tarihi1 ,frm_musteri_hesap_detay.tarihi2));
                
            //    //rpt.SetParameterValue("garson","Grup Adý" );
            //    crystalReportViewer1.ReportSource = rpt;

            //    this.Text = Dil.MetinCevir("Müþteri Ýþlemleri Rapor Görüntüsü");
            //}



            //else if (donen==23)
            //{
				
            //    rpr_plu rpt=new rpr_plu();
            //    rpt.Load();
            //    crystalReportViewer1.ReportSource=rpt;

            //}
            //else if (donen == 24) //
            //{

            //    rprporsiyonlugunlukurun rpt = new rprporsiyonlugunlukurun();
            //    rpt.Load();
            //    Kutuphane.RaporKontrolleriCevir(rpt);

            //    rpt.SetParameterValue("tarih", string.Format(Dil.MetinCevir("{0} - {1} Arasý Satýlan Miktar Bazlý Ürünler"), frmPorsiyonluUrun.tarihi1 ,frmPorsiyonluUrun.tarihi2));
            //    //rpt.SetParameterValue("toplam", toplam.ToString());
            //    crystalReportViewer1.ReportSource = rpt;
            //    this.Text = Dil.MetinCevir("Günlük Satýlmýþ Ürün Rapor Görüntüsü");
            //}

		}

		private void frmRapgor_Closed(object sender, System.EventArgs e)
		{
			
			
		}

		private void crystalReportViewer1_Load(object sender, System.EventArgs e)
		{
				//crystalReportViewer1.

            if ((click % 3) == 0)
            {
                liner.Visible = true;
                liner.Top = MousePosition.Y - this.Top - 20;
                liner.Width = crystalReportViewer1.Width;

            }
            if ((click % 3) == 1)
            {
                liner.Visible = true;

            }
            if ((click % 3) == 2)
            {
                liner.Visible = false;
            }
	
		}

        int click = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
        }

        private void raporGoruntu_Click(object sender, EventArgs e)
        {
            click = click + 1;
        }
	}
}
