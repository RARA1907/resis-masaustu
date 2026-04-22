using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RESISFRONT
{
    public partial class frmadisyoparcala : Form
    {
        double geneltutar = 0;
        bool ustSecildi = false;
        bool altSecildi = false;
        public frmadisyoparcala()
        {
            InitializeComponent();
        }

        private void frmadisyoparcala_Load(object sender, EventArgs e)
        {
            anadoldur();
        }
        private void anadoldur()
        {

            if (sqlCon.ConnectionString == "")
            {
                sqlCon.ConnectionString = baglanti.adres2();
            }
            lstmasa.Items.Clear();
            listMasaUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand mycmd = new SqlCommand("select sip_temp_id,stk_krt_ad,sip_temp_miktar,sip_temp_tutar,sip_temp_tip,sip_temp_durum,sip_temp_stk_krt_id,sip_temp_bolunen_adisyon,sip_temp_bolunen,stk_krt_satis_tur  from sip_temp_tbl inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id where sip_temp_adisyon_no=@1 and sip_temp_alt_tip='0' and sip_temp_alt_adisyon='0' and sip_temp_bolunen_adisyon='0' order by sip_temp_id desc", sqlCon);
            mycmd.Parameters.Clear();
            mycmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.adisyonNo;
            SqlDataAdapter myadpt = new SqlDataAdapter(mycmd);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;

            if (sayi > 0)
            {
                foreach (DataRow dr in drc)
                {

                    if ((Convert.ToDouble(dr["sip_temp_miktar"].ToString()) - Convert.ToDouble(dr["sip_temp_bolunen"].ToString())) > 0)
                    {
                        double kalan = (Convert.ToDouble(dr["sip_temp_miktar"].ToString()) - Convert.ToDouble(dr["sip_temp_bolunen"].ToString()));

                        double tutargoster = (Convert.ToDouble(dr["sip_temp_tutar"].ToString()) / Convert.ToDouble(dr["sip_temp_miktar"].ToString())) * kalan;






                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
                                                                        kalan.ToString(),
																		//Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		//Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(tutargoster.ToString("#,##0.00")),
																		dr["sip_temp_tip"].ToString(),
																		dr["sip_temp_durum"].ToString(),
																		dr["sip_temp_stk_krt_id"].ToString(),
                                                                        dr["sip_temp_bolunen_adisyon"].ToString(),
                                                                         dr["stk_krt_satis_tur"].ToString(),
						
					}, -1);
                        lstmasa.Items.Add(lvi);



                        if (Convert.ToDouble(dr["sip_temp_miktar"].ToString()) > 1 &&  Convert.ToDouble(dr["sip_temp_bolunen"].ToString())>0)
                        {
                            double tutargoster1 = (Convert.ToDouble(dr["sip_temp_tutar"].ToString()) / Convert.ToDouble(dr["sip_temp_miktar"].ToString())) * Convert.ToDouble(dr["sip_temp_bolunen"].ToString());
                            ListViewItem lvi1 = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
                                                                       dr["sip_temp_bolunen"].ToString(),
																		//Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		//Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(tutargoster1.ToString("#,##0.00")),
																		dr["sip_temp_tip"].ToString(),
																		dr["sip_temp_durum"].ToString(),
																		dr["sip_temp_stk_krt_id"].ToString(),
                                                                        dr["sip_temp_bolunen_adisyon"].ToString(),
                                                                         dr["stk_krt_satis_tur"].ToString(),
						
					                    }, -1);
                                                listMasaUrun.Items.Add(lvi1);

                                            }
                    }

                    else
                    {
                        double tutargoster = (Convert.ToDouble(dr["sip_temp_tutar"].ToString()) / Convert.ToDouble(dr["sip_temp_miktar"].ToString())) * Convert.ToDouble(dr["sip_temp_bolunen"].ToString());
                        ListViewItem lvi = new ListViewItem(new string[]{

																		dr["sip_temp_id"].ToString(),
																		dr["stk_krt_ad"].ToString(),
                                                                       dr["sip_temp_bolunen"].ToString(),
																		//Convert.ToDouble(dr["sip_temp_miktar"]).ToString("#,##0.##"),
																		//Convert.ToString(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()).ToString("#,##0.00")),
                                                                        Convert.ToString(tutargoster.ToString("#,##0.00")),
																		dr["sip_temp_tip"].ToString(),
																		dr["sip_temp_durum"].ToString(),
																		dr["sip_temp_stk_krt_id"].ToString(),
                                                                        dr["sip_temp_bolunen_adisyon"].ToString(),
                                                                         dr["stk_krt_satis_tur"].ToString(),
						
					}, -1);
                        listMasaUrun.Items.Add(lvi);
                    }

                }


            }
            sqlCon.Close();
        }
        
        private void btnAktar2_Click(object sender, EventArgs e)
        {
            aktarim();
        }
        private void aktarim()
        {
            
            string secilen_id = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text;
                string secilen_stk_id = lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[6].Text;
        
                //TabakDoldur(secilen_id);
              
                if (lstmasa.SelectedItems.Count > 0 && secilen_stk_id != "1")
                {
                //    if (lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[2].Text == "1")
                //    {
                //        ListViewItem lvi = new ListViewItem(new string[]{

                //                                                    lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text,
                //                                                    lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[1].Text,
                //                                                    lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[2].Text,
                //                                                    lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[3].Text,
                //                                                    lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[4].Text,
                //                                                    lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[5].Text,
                //                                                    lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[6].Text,
                                                                      
						
                //}, -1);
                //        listAdisyon.Items.Add(lvi);
                   
                //        geneltutar = geneltutar + Convert.ToDouble(lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[3].Text);
                //        frmAnaForm.giden=1;
                //        lstmasa.Items[lstmasa.SelectedItems[0].Index].Remove();
                       
                //    }

                //    else
                //    {

                    

                        frmAnaForm.gelen = Convert.ToInt32(lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[2].Text);
                        //frmadet frm = new frmadet();

                        //frm.ShowDialog();
                        if (lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[8].Text == "1")
                            frmAnaForm.giden = frmAnaForm.gelen;
                        else
                            frmAnaForm.giden = 1;

                        double tutar =( Convert.ToDouble(lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[3].Text) / Convert.ToDouble(frmAnaForm.gelen))*frmAnaForm.giden;



                            ListViewItem lvi = new ListViewItem(new string[]{

																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[0].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[1].Text,
																	frmAnaForm.giden.ToString(),
																	  tutar.ToString(),
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[4].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[5].Text,
																	lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[6].Text,
                                                                      
						
				}, -1);
                            listAdisyon.Items.Add(lvi);

                            lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[3].Text = Convert.ToString ((Convert.ToDouble(lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[3].Text) / frmAnaForm.gelen) * (frmAnaForm.gelen - frmAnaForm.giden));
                            lstmasa.Items[lstmasa.SelectedItems[0].Index].SubItems[2].Text = Convert.ToString(frmAnaForm.gelen - frmAnaForm.giden);
                            geneltutar = geneltutar + tutar;
                            if ((frmAnaForm.gelen - frmAnaForm.giden) == 0)
                            {
                                lstmasa.Items[lstmasa.SelectedItems[0].Index].Remove();
                            }

                    //}

                    txttutar.Text = Convert.ToString(geneltutar);
                    txttutar.Text = Convert.ToDouble(txttutar.Text).ToString("#,##0.00");
                    //lstmasa.Items[lstmasa.SelectedItems[0].Index].Remove();
                   
                   
                   // anadoldur();
                }
                else
                {
                  
                }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Seçilen ürünlerin sip_temp_id'lerini ve fatura tiplerini kaydet
            string parcaliUrunIdleri = "";
            string parcaliUrunBilgileri = ""; // Format: sip_temp_id|tutar|fatura_tip;...
            
            for (int i = 0; i <= listAdisyon.Items.Count-1; i++)
            {
                if (parcaliUrunIdleri != "")
                    parcaliUrunIdleri += ",";
                parcaliUrunIdleri += listAdisyon.Items[i].SubItems[0].Text;
                
                // Ürün bilgilerini kaydet: sip_temp_id|tutar|fatura_tip
                if (parcaliUrunBilgileri != "")
                    parcaliUrunBilgileri += ";";
                string sipTempId = listAdisyon.Items[i].SubItems[0].Text;
                string tutar = listAdisyon.Items[i].SubItems[3].Text.Replace(",", ".");
                
                // Fatura tipini al
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "SELECT stk_krt_fatura_tip FROM stk_krt_tbl " +
                    "INNER JOIN sip_temp_tbl ON sip_temp_stk_krt_id = stk_krt_id " +
                    "WHERE sip_temp_id = @sipTempId";
                sqlCom.Parameters.Clear();
                sqlCom.Parameters.Add("@sipTempId", SqlDbType.VarChar).Value = sipTempId;
                object faturaTipObj = sqlCom.ExecuteScalar();
                string faturaTip = faturaTipObj != null ? faturaTipObj.ToString() : "YEMEK BEDELİ";
                sqlCon.Close();
                
                parcaliUrunBilgileri += sipTempId + "|" + tutar + "|" + faturaTip;
                
                sqlCon.Close();
                sqlCon.Open();
                sqlCom.CommandText = "update sip_temp_tbl set sip_temp_bolunen=sip_temp_bolunen+" + listAdisyon.Items[i].SubItems[2].Text + " where  sip_temp_id='" + listAdisyon.Items[i].SubItems[0].Text + "'";
                sqlCom.Parameters.Clear();
                sqlCom.ExecuteNonQuery();
                sqlCon.Close();
            }
            frmAnaForm.hesapaktartutar = geneltutar;
            frmAnaForm.parcaliOdemeUrunIdleri = parcaliUrunIdleri;
            frmAnaForm.parcaliOdemeUrunBilgileri = parcaliUrunBilgileri;
            Close();
        }

        private void btnKapat2_Click(object sender, EventArgs e)
        {
            geneltutar = 0;
            frmAnaForm.hesapaktartutar = 0;
            frmAnaForm.parcaliOdemeUrunIdleri = "";
            frmAnaForm.parcaliOdemeUrunBilgileri = "";
            Close();
        }

        private void btnGeriAl2_Click(object sender, EventArgs e)
        {
            geriaktarim();
        }

        private void geriaktarim()
        {
            string secilen_id = listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[0].Text;
            string secilen_stk_id = listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[6].Text;

            //TabakDoldur(secilen_id);

            if ( listAdisyon.SelectedItems.Count > 0 && secilen_stk_id != "1")
            {
                  ListViewItem lvi = new ListViewItem(new string[]{

																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[0].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[1].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[2].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[3].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[4].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[5].Text,
																	listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[6].Text,
                                                                      
						
				}, -1);
                    lstmasa.Items.Add(lvi);

                    geneltutar = geneltutar - Convert.ToDouble(listAdisyon.Items[listAdisyon.SelectedItems[0].Index].SubItems[3].Text);
                    frmAnaForm.giden = 1;
                    listAdisyon.Items[listAdisyon.SelectedItems[0].Index].Remove();

               

                txttutar.Text = Convert.ToString(geneltutar);
                txttutar.Text = Convert.ToDouble(txttutar.Text).ToString("#,##0.00");
                //lstmasa.Items[lstmasa.SelectedItems[0].Index].Remove();


                // anadoldur();
            }
            else
            {

            }
        }

        private void lstmasa_Click(object sender, EventArgs e)
        {
            aktarim();
        }

        private void listAdisyon_Click(object sender, EventArgs e)
        {
            geriaktarim();
        }

        private void lstmasa_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems[0].BackColor == Color.White)
            {
                listMasaUrun.SelectedItems[0].BackColor = System.Drawing.Color.Red;
            }
            else if (listMasaUrun.SelectedItems[0].BackColor == Color.Red)
            {
                listMasaUrun.SelectedItems[0].BackColor = System.Drawing.Color.White;
            }
            ustSecildi = false;
            for (int s = 0; s < listMasaUrun.Items.Count; s++)
            {
                if (listMasaUrun.Items[s].BackColor == System.Drawing.Color.Red)
                {
                    ustSecildi = true;
                }
            }
            btngerial.Focus();
        }

        private void btngerial_Click(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems.Count > 0)
            {
            }
            else
            {
                MessageBox.Show("Öncelikli olarak ürün seçmelisiniz.", "Dikkat");
            }
        }


    }
}
