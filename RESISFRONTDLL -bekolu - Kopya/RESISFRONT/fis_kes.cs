using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Collections.Generic;
using System.IO.Ports;
using System.Threading;
using System.Text;
using System.Data;
namespace RESISFRONT
{

    public class fis_kes
    {
        //static mycoon coon = new mycoon();
        //static string ConnStr = coon.connname;
        static SqlConnection sqlCon = new SqlConnection();
        static SqlCommand sqlCmd = new SqlCommand("", sqlCon);
        static SqlDataReader sqlRdr;
        string port="";
        string baund="";
        string databit="";
        string sleep1="";
        string sleep2="";
        
        public static void fiskes(string adisyonNo)
        {
            sqlCon.Close();
            sqlCon.ConnectionString = baglanti.adres2();
            string port = "";
            int baund = 0;
            int databit = 0;
            int sleep1 = 0;
            int sleep2 = 0;
            sqlCon.Close();
            sqlCon.Open();
            SqlCommand sqlCom = new SqlCommand();
            sqlCom.Connection = sqlCon;
            sqlCom.CommandText = "SELECT [ayar_id],[port_adi],[port_baund],[databit],[sleep1],[sleep2] " +
                " FROM [tbl_yazarkasa_settings]";
            SqlDataReader dr2 = sqlCom.ExecuteReader();
            if (dr2.Read())
            {
                port = dr2["port_adi"].ToString();
                baund = Convert.ToInt32(dr2["port_baund"]);
                databit = Convert.ToInt32(dr2["databit"]);
                sleep1 = Convert.ToInt32(dr2["sleep1"]);
                sleep2 = Convert.ToInt32(dr2["sleep2"]);
                sqlCon.Close();
            }

            //sqlCon.ConnectionString = baglanti.adres2();
            //sqlCon.Close();
            //sqlCon.Open();

            //try
            //{
            Application.DoEvents();
            sqlCon.Close();
            sqlCon.ConnectionString = baglanti.adres2();
            sqlCon.Open();
            sqlCmd.CommandText = "select yazar_kasa_fis_bas from yazar_kasa_tbl";
            sqlRdr = sqlCmd.ExecuteReader();
            if (sqlRdr.Read())
            {
                string fisbas = sqlRdr["yazar_kasa_fis_bas"].ToString();
                if (sqlRdr["yazar_kasa_fis_bas"].ToString() == "1")
                {
                    //yazar_kasa_fis_bas='1' ÝSE YAZAR KASAYA GÖNDERÝM YAPILIR
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "select odeme_id from odeme_tbl where odeme_adisyon_no='" + frmAnaForm.adisyonNo + "' " +
                        "and odeme_tip='2'";//ÖDEME TÝPÝ KREDÝ ÝSE MUTLAKA BAS
                    sqlRdr = sqlCmd.ExecuteReader();
                    if (sqlRdr.Read())
                    {
                        #region seriporttan yazarkasaya gönder
                        SerialPort serialPort1 = new SerialPort();
                        sqlCon.Close();
                        sqlCon.Open();
                        sqlCmd.CommandText = "select sip_temp_tutar,stk_krt_plu_tanim from sip_temp_tbl " +
                            "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                            "where sip_temp_adisyon_no='" + adisyonNo + "' order by sip_temp_id ";
                        SqlDataAdapter myadpt = new SqlDataAdapter(sqlCmd);
                        DataSet ds = new DataSet();
                        myadpt.Fill(ds);
                        DataRowCollection drc = ds.Tables[0].Rows;
                        int sayi = drc.Count;
                        if (sayi > 0)
                        {

                            foreach (DataRow dr in drc)
                            {
                                string durum2 = "0";
                                string tutar1 = Convert.ToString((Convert.ToDouble(dr["sip_temp_tutar"].ToString()) * 100));
                                string plutanim = dr["stk_krt_plu_tanim"].ToString();
                                if (dr["stk_krt_plu_tanim"].ToString().Length > 0)
                                {
                                    serialPort1.Close();
                                    serialPort1.PortName = port;
                                    serialPort1.BaudRate = baund;
                                    serialPort1.DataBits = databit;
                                    serialPort1.StopBits = System.IO.Ports.StopBits.One;
                                    serialPort1.Parity = System.IO.Ports.Parity.None;
                                    serialPort1.Handshake = System.IO.Ports.Handshake.None;
                                    serialPort1.Close();
                                    serialPort1.Open();
                                    if (serialPort1.IsOpen)
                                    {
                               
                                        // throw new Exception();
                                        byte[] plu = Encoding.ASCII.GetBytes(dr["stk_krt_plu_tanim"].ToString() + "\n\r");
                                        serialPort1.Write(plu, 0, plu.Length);
                                        if (durum2 == "1")
                                        {
                                            System.Threading.Thread.Sleep(200);
                                        }
                                        else
                                        {
                                            System.Threading.Thread.Sleep(sleep1);
                                        }
                                        //System.Threading.Thread.Sleep(sleep1);
                                        int tutar = Convert.ToInt32(Convert.ToInt32(Convert.ToDecimal(dr["sip_temp_tutar"].ToString()) * 100));
                                        byte[] plu1 = Encoding.ASCII.GetBytes(tutar + "\n\r");
                                        serialPort1.Write(plu1, 0, plu1.Length);
                                        if (durum2 == "1")
                                        {
                                            System.Threading.Thread.Sleep(500);
                                        }
                                        else
                                        {
                                            System.Threading.Thread.Sleep(sleep2);
                                        }
                                        //System.Threading.Thread.Sleep(400);
                                    }
                                }
                            }
                            if (serialPort1.IsOpen)
                                serialPort1.Close();
                        }
                        #endregion

                    }
                    #region old
                    //////////        sqlRdr = sqlCmd.ExecuteReader();
                    //////////        while (sqlRdr.Read())
                    //////////        {
                    //////////            string tutar1 = Convert.ToString((Convert.ToDouble(sqlRdr["sip_temp_tutar"].ToString()) * 100));
                    //////////            string plutanim = sqlRdr["stk_krt_plu_tanim"].ToString();
                    //////////            if (sqlRdr["stk_krt_plu_tanim"].ToString().Length > 0)
                    //////////            {
                    //////////                serialPort1.Close();
                    //////////                serialPort1.PortName = "COM1";
                    //////////                serialPort1.BaudRate = 9600;
                    //////////                serialPort1.DataBits = 8;
                    //////////                serialPort1.StopBits = System.IO.Ports.StopBits.One;
                    //////////                serialPort1.Parity = System.IO.Ports.Parity.None;
                    //////////                serialPort1.Handshake = System.IO.Ports.Handshake.None;
                    //////////                serialPort1.Close();
                    //////////                //serialPort1.Open();
                    //////////                if (serialPort1.IsOpen)
                    //////////                {
                    //////////                    throw new Exception();
                    //////////                    byte[] plu = Encoding.ASCII.GetBytes(sqlRdr["stk_krt_plu_tanim"].ToString() + "\n\r");
                    //////////                    serialPort1.Write(plu, 0, plu.Length);
                    //////////                    System.Threading.Thread.Sleep(100);
                    //////////                    int tutar = Convert.ToInt32(Convert.ToDouble(sqlRdr["Tutar"].ToString()) * 100);
                    //////////                    byte[] plu1 = Encoding.ASCII.GetBytes("5" + "\n\r");
                    //////////                    serialPort1.Write(plu1, 0, plu1.Length);
                    //////////                    System.Threading.Thread.Sleep(200);
                    //////////                }
                    //////////            }
                    //////////        }

            //////////        if (serialPort1.IsOpen)
                    //////////        {
                    //////////            serialPort1.Close();
                    //////////        }
                    //////////    }
                    //////////        #endregion
                    //////////}
                    # endregion
                    else
                    {
                        if (MessageBox.Show(Dil.MetinCevir("YAZAR KASADAN FÝÞ KESÝLSÝN MÝ?"), Dil.MetinCevir("ONAY"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            #region seriporttan yazarkasaya gönder
                            SerialPort serialPort1 = new SerialPort();
                            sqlCon.Close();
                            sqlCon.Open();
                            sqlCmd.CommandText = "select sip_temp_tutar,stk_krt_plu_tanim from sip_temp_tbl " +
                                "inner join stk_krt_tbl on sip_temp_stk_krt_id=stk_krt_id " +
                                "where sip_temp_adisyon_no='" + adisyonNo + "' ";
                            sqlRdr = sqlCmd.ExecuteReader();
                            while (sqlRdr.Read())
                            {
                                string durum = "0";
                                string tutar1 = Convert.ToString((Convert.ToDouble(sqlRdr["sip_temp_tutar"].ToString()) * 100));
                                if (sqlRdr["stk_krt_plu_tanim"].ToString().Length > 0)
                                {
                                    serialPort1.Close();
                                    serialPort1.PortName = port;//.Replace('"',' ');
                                    serialPort1.BaudRate = baund;
                                    serialPort1.DataBits = databit;
                                    serialPort1.StopBits = System.IO.Ports.StopBits.One;
                                    serialPort1.Parity = System.IO.Ports.Parity.None;
                                    serialPort1.Handshake = System.IO.Ports.Handshake.None;
                                    serialPort1.Close();
                                    serialPort1.Open();
                                    if (serialPort1.IsOpen)
                                    {
                                        //throw new Exception();
                                        byte[] plu = Encoding.ASCII.GetBytes(sqlRdr["stk_krt_plu_tanim"].ToString() + "\n\r");
                                        serialPort1.Write(plu, 0, plu.Length);
                                        if (durum == "1")
                                        {
                                            System.Threading.Thread.Sleep(200);
                                        }
                                        else
                                        {
                                            System.Threading.Thread.Sleep(sleep1);
                                        }
                                        string tutar = Convert.ToString(Convert.ToInt32(Convert.ToDouble(sqlRdr["sip_temp_tutar"].ToString()) * 100));
                                        byte[] plu1 = Encoding.ASCII.GetBytes(tutar + "\n\r");
                                        serialPort1.Write(plu1, 0, plu1.Length);
                                        if (durum == "1")
                                        {
                                            System.Threading.Thread.Sleep(500);
                                        }
                                        else
                                        {
                                            System.Threading.Thread.Sleep(sleep2);
                                        }
                                        
                                    }
                                    durum = "0";
                                }
                            }
                            if (serialPort1.IsOpen)
                                serialPort1.Close();

                            #endregion
                        }
                    }
                }
            }
            //}
            //catch
            //{
            //}
        }

        private static void bilgiGetir()
        {
            
        }
    }
}


