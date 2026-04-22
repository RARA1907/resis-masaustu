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
    public partial class frmIndirim : Form
    {
        public frmIndirim()
        {
            InitializeComponent();
        }

        private void frmIndirim_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(Controls);
            if (frmAnaForm.konfeksiyon=="0")
            {
                frmAnaForm.CallerIdEkranKucult(); 
            }
           

            this.WindowState = FormWindowState.Normal;
            sqlCon.ConnectionString = baglanti.adres;

            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            adisyonBul();
            txtIndirimTutar.Focus();
            txtIndirimTutar.BackColor = Color.Red;

        }

        private void adisyonBul()
        {
            sqlCon.Close();
            sqlCon.Open();
            sqlCmd.CommandText = "select sip_detay_tutar from sip_detay_tbl where sip_detay_adisyon_no='" + frmAnaForm.adisyonNo + "'";
            SqlDataReader mydr = sqlCmd.ExecuteReader();
            if (mydr.Read())
            {
                double tutar = Convert.ToDouble(mydr["sip_detay_tutar"]);
                txtAdisyonTutar.Text = tutar.ToString("#,##0.##");
            }
            sqlCon.Close();
        }

        private void Hesapla()
        {
            Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");

            try
            {
                if (txtAdisyonTutar.Text.Length > 0)
                {
                    Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
                    txtIndirimliTutar.Text = Convert.ToString(((Convert.ToDouble(txtAdisyonTutar.Text) * 100) - (Convert.ToDouble(txtIndirimTutar.Text) * 100)) / 100);
                    frmAnaForm.indirimTutar = txtIndirimTutar.Text;
                }
            }
            catch
            {
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor==Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "1";
                }
                else
                {
                    txtIndirimTutar.Text = "1";
                }
                Hesapla(); 
            }
            if (nmIndirimOran.BackColor==Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "1";
                }
                else
                {
                    nmIndirimOran.Text = "1";
                }
                Hesapla(); 
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "2";
                }
                else
                {
                    txtIndirimTutar.Text = "2";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "2";
                }
                else
                {
                    nmIndirimOran.Text = "2";
                }
                Hesapla();
            }
           
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "3";
                }
                else
                {
                    txtIndirimTutar.Text = "3";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "3";
                }
                else
                {
                    nmIndirimOran.Text = "3";
                }
                Hesapla();
            }
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "4";
                }
                else
                {
                    txtIndirimTutar.Text = "4";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "4";
                }
                else
                {
                    nmIndirimOran.Text = "4";
                }
                Hesapla();
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "5";
                }
                else
                {
                    txtIndirimTutar.Text = "5";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "5";
                }
                else
                {
                    nmIndirimOran.Text = "5";
                }
                Hesapla();
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "6";
                }
                else
                {
                    txtIndirimTutar.Text = "6";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "6";
                }
                else
                {
                    nmIndirimOran.Text = "6";
                }
                Hesapla();
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "7";
                }
                else
                {
                    txtIndirimTutar.Text = "7";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "7";
                }
                else
                {
                    nmIndirimOran.Text = "7";
                }
                Hesapla();
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "8";
                }
                else
                {
                    txtIndirimTutar.Text = "8";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "8";
                }
                else
                {
                    nmIndirimOran.Text = "8";
                }
                Hesapla();
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "9";
                }
                else
                {
                    txtIndirimTutar.Text = "9";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text != "0")
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "9";
                }
                else
                {
                    nmIndirimOran.Text = "9";
                }
                Hesapla();
            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {
           
            
            if (txtIndirimTutar.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text.Length > 0)
                {
                    txtIndirimTutar.Text = txtIndirimTutar.Text + "0";
                    Hesapla();
                }
                else
                {
                    txtIndirimTutar.Text = "";
                }
                Hesapla();
            }
            if (nmIndirimOran.BackColor == Color.Red)
            {
                if (txtIndirimTutar.Text.Length > 0)
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + "0";
                }
                else
                {
                    nmIndirimOran.Text = "";
                }
                Hesapla();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor==Color.Red)
            {
                txtIndirimTutar.Text = "0";
                txtIndirimTutar.Text = "0";
            }
            if (nmIndirimOran.BackColor==Color.Red)
            {
                nmIndirimOran.Text = "";
            }
            
        }

        private void btnOndalık_Click(object sender, EventArgs e)
        {
            if (txtIndirimTutar.BackColor == Color.Red)
            {

                if (txtIndirimTutar.Text.IndexOf(".") == -1)
                {
                    if (txtIndirimTutar.Text.Length > 0)
                    {
                        txtIndirimTutar.Text = txtIndirimTutar.Text + ".";
                    }
                    else
                    {
                        txtIndirimTutar.Text = "0" + ".";
                    }
                }
            }
            if (nmIndirimOran.BackColor==Color.Red)
            {
                if (nmIndirimOran.Text.IndexOf(".") == -1)
            {
                if (nmIndirimOran.Text.Length > 0)
                {
                    nmIndirimOran.Text = nmIndirimOran.Text + ".";
                }
                else
                {
                    nmIndirimOran.Text = "0" + ".";
                }
            }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if(Convert.ToDecimal(txtIndirimliTutar.Text)>0)
            {
            if (frmAnaForm.indirimTutar!= "0")
            {
                double adisyonTutar = 0;
                if (txtAdisyonTutar.Text != "")
                {
                    adisyonTutar = Convert.ToDouble(txtAdisyonTutar.Text);
                }
                double indTutar = 0;
                if (txtIndirimTutar.Text != "")
                {
                    indTutar=Convert.ToDouble(txtIndirimTutar.Text);
                }
                if (indTutar > adisyonTutar)
                {
                    MessageBox.Show(Dil.MetinCevir("INDIRIMLI_TUTAR_ADISYON_TUTARINDAN_FAZLA_OLAMAZ"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    txtIndirimTutar.Focus();
                    return;
                }
                try
                {
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_indirim_tutar='"+frmAnaForm.indirimTutar+"',"+
                        "sip_detay_ind_kllnc_tnm_id='"+frmAnaForm.kullaniciId+"' "+
                        "WHERE sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'";
                    if (sqlCmd.ExecuteNonQuery() < 1)
                    {
                        MessageBox.Show(Dil.MetinCevir("KAYIT İŞLEMİ GERÇEKLEŞMEDİ!"), "HATA : update sip_detay_tbl",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                        sqlCon.Close();
                    }
                    else
                    {	
                        sqlCon.Close();
                        this.Dispose();
                    }
                }
                catch
                {
                    sqlCon.Close();
                }
               
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("INDIRIMLI_TUTAR_ADISYON_TUTARINA_ESIT_OLAMAZ"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtIndirimTutar.Focus();
                return;
            }
            }
            else
            {
                MessageBox.Show(Dil.MetinCevir("İNDİRİMLİ TUTAR O VEYA DAHA KÜÇÜK OLAMAZ."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtIndirimTutar.Focus();
                return;
            }
        }

        private void txtIndirimliTutar_Leave(object sender, EventArgs e)
        {
            //Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");

            //try
            //{
            //    if (txtAdisyonTutar.Text.Length > 0)
            //    {
            //        Application.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            //        txtIndirimTutar.Text = Convert.ToString(((Convert.ToDouble(txtAdisyonTutar.Text) * 100) - (Convert.ToDouble(txtIndirimliTutar.Text) * 100)) / 100);
            //        frmAnaForm.indirimTutar = txtIndirimTutar.Text;                   
            //    }
            //}
            //catch
            //{
            //}
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtIndirimliTutar_TextChanged(object sender, EventArgs e)
        {
            Hesapla();
        }

        private void txtIndirimTutar_TextChanged(object sender, EventArgs e)
        {
            Hesapla();
        }

        private void txtIndirimTutar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() == ",")
                e.Handled = true;
            else
                e.Handled = false;
        }

        private void IndirimTutarHesapla()
        {
            try
            {
                decimal indirimsiztutar = Convert.ToDecimal(txtAdisyonTutar.Text);
                decimal indirimoran = Convert.ToDecimal(nmIndirimOran.Text);
                decimal indirimtutar = Math.Round((indirimsiztutar / 100 * indirimoran), 2);
                decimal sontutar = indirimsiztutar - indirimtutar;
                txtIndirimliTutar.Text = sontutar.ToString();
                txtIndirimTutar.Text = Convert.ToString(indirimsiztutar - sontutar);
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (nmIndirimOran.Text == "" || nmIndirimOran.Text == null)
            {
                nmIndirimOran.Text = "0";
            }
            nmIndirimOran.Text = Convert.ToString(Convert.ToInt32(nmIndirimOran.Text) + 1);
            IndirimTutarHesapla();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (nmIndirimOran.Text == "" || nmIndirimOran.Text == null)
            {
                nmIndirimOran.Text = "0";
            }
            nmIndirimOran.Text = Convert.ToString(Convert.ToInt32(nmIndirimOran.Text) - 1);
            IndirimTutarHesapla();
        }

        private void nmIndirimOran_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void nmIndirimOran_Enter(object sender, EventArgs e)
        {
           
        }
        private bool nonNumberEntered = false;
        private void nmIndirimOran_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void nmIndirimOran_KeyDown_1(object sender, KeyEventArgs e)
        {
            // Initialize the flag to false.
            nonNumberEntered = false;
            // Determine whether the keystroke is a number from the top of the keyboard.
            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {
                // Determine whether the keystroke is a number from the keypad.
                if (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9)
                {
                    // Determine whether the keystroke is a backspace.
                    if (e.KeyCode != Keys.Back)
                    {
                        // A non-numerical keystroke was pressed.
                        // Set the flag to true and evaluate in KeyPress event.
                        nonNumberEntered = true;
                    }
                }
            }
        }

        private void nmIndirimOran_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                e.Handled = true;
            }
        }

        private void nmIndirimOran_TextChanged(object sender, EventArgs e)
        {
            if (nmIndirimOran.Text==""||nmIndirimOran.Text==null)
            {
                nmIndirimOran.Text = "0";
            }
            IndirimTutarHesapla();
        }

        private void nmIndirimOran_Click(object sender, EventArgs e)
        {
            nmIndirimOran.BackColor = Color.Red;
            txtIndirimTutar.BackColor = Color.White;
        }

        private void txtIndirimTutar_Click(object sender, EventArgs e)
        {
            nmIndirimOran.BackColor = Color.White;
            txtIndirimTutar.BackColor = Color.Red;
        }

        private void btniptal_Click(object sender, EventArgs e)
        {
              sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "UPDATE sip_detay_tbl SET sip_detay_indirim_tutar='0',"+
                        "sip_detay_ind_kllnc_tnm_id='0' "+
                        "WHERE sip_detay_adisyon_no='"+frmAnaForm.adisyonNo+"'";
                    if (sqlCmd.ExecuteNonQuery() < 1)
                    {
                        MessageBox.Show(Dil.MetinCevir("İNDİRİM İPTALİNDE HATA OLUŞTUR."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("İNDİRİM TUTARI İPTAL EDİLDİ."), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        this.Dispose();
                    }
        }
    }
}