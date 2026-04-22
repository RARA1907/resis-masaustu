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
    public partial class frmhazir : Form
    {

     
        public frmhazir()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmhazir_Load(object sender, EventArgs e)
        {

            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCon.ConnectionString = baglanti.adres2();
            liste();

        }
        private void liste()
        {

            listMasaUrun.Items.Clear();
            sqlCon.Close();
            sqlCon.Open();
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            sqlCmd.CommandText = "select * from sip_detay_tbl where sip_detay_hazir='0' ";

            // SqlDataReader dr = sqlCmd.ExecuteReader();



            SqlDataAdapter myadpt = new SqlDataAdapter(sqlCmd);
            DataSet ds = new DataSet();
            myadpt.Fill(ds);
            DataRowCollection drc = ds.Tables[0].Rows;
            int sayi = drc.Count;

            //   if (sayi > 0)
            // {
            foreach (DataRow dr in drc)
            {


                ListViewItem lvi = new ListViewItem(new string[]{


                                                                        dr["sip_detay_id"].ToString(),
                                                                        dr["sip_detay_adisyon_no"].ToString()



                    }, -1);
                listMasaUrun.Items.Add(lvi);
                int renk = listMasaUrun.Items.Count - 1;
                if (renk % 2 == 0)
                {
                    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.Turquoise;

                }
                else
                {

                    listMasaUrun.Items[renk].BackColor = System.Drawing.Color.White;

                }




            }
            sqlCon.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listMasaUrun.SelectedItems.Count > 0)
            {
                sqlCon.Close();
                sqlCon.Open();
                sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_hazir=@2 WHERE (sip_detay_adisyon_no=@1)";
                sqlCmd.Parameters.Clear();
                sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = listMasaUrun.SelectedItems[0].SubItems[1].Text;
                sqlCmd.Parameters.Add("@2", SqlDbType.VarChar).Value = "1";
     
                if (sqlCmd.ExecuteNonQuery() < 1)
                {
                    liste();
                    
            
                }
                else
                {

                }
            }
            else
            {
                MessageBox.Show("Önce adisyon seçiniz.", "Dikkat");
            }
        }
    }
}
