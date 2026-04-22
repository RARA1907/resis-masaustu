using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Data.SqlClient;
namespace RESISFRONT
{
    public partial class frmAdisyonIzleme : Form
    {
        //public static string adisonTutar = 0;
        private bool FormMouseDown = false;

        static SqlConnection MySqlConn = new SqlConnection(baglanti.adres2());


        static SqlCommand MySqlCmd = new SqlCommand("", MySqlConn);
    
       
        public frmAdisyonIzleme()
        {
            InitializeComponent();
        }
        public static string x, y = "";
        public static string bolunenadison;

     
        
         private void tmSure_Tick(object sender, EventArgs e)
        {
            lblSaat.Text = DateTime.Now.ToString("HH:mm:ss");
            if (lblAcilis.Text.Length > 0)
            {
                lblSure.Text = Convert.ToString(Convert.ToDateTime(lblSaat.Text) - Convert.ToDateTime(lblAcilis.Text));
            }
            
        }

        private void frmAdisyonİzleme_MouseEnter(object sender, EventArgs e)
        {
            this.Opacity = 1;
        }

        private void frmAdisyonİzleme_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(this.Controls);
            listUrunler.Columns[1].Width = 261;//213;
            listUrunler.Columns[2].Width = 103;//103;
            listUrunler.Columns[3].Width = 103;
            listUrunler.Columns[7].Width = 103;
        }

        private void frmAdisyonIzleme_Click(object sender, EventArgs e)
        {
            ////x = MousePosition.X.ToString();
            ////y = MousePosition.Y.ToString();
            ////label19.Text = "x=" + x + ",y=" + y;
            ////AnaFormTikla();
        }
        private void AnaFormTikla()
        {
            frmAnaForm frm;
           
        }

        private void frmAdisyonIzleme_MouseDown(object sender, MouseEventArgs e)
        {
            //if (FormMouseDown == true) { return; }
            //FormMouseDown = true;
            //this.Visible = false;
            //WinApi.Mouse.SendDoubleClick();
            //Thread.Sleep(250);
            //this.Visible = true;   
        }

        private void frmAdisyonIzleme_MouseUp(object sender, MouseEventArgs e)
        {
           // FormMouseDown = false;
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Opacity = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listUrunler.SelectedItems.Count > 0)
            {
                MySqlConn.Close();
                MySqlConn.Open();
                MySqlCmd.CommandText = "UPDATE sip_temp_tbl SET sip_temp_tutar='0' WHERE (sip_temp_id=@1)";
                MySqlCmd.Parameters.Clear();
                MySqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = listUrunler.Items[listUrunler.SelectedItems[0].Index].SubItems[0].Text;
                MySqlCmd.ExecuteNonQuery();
                Opacity = 0;
            }
            else
            {
                MessageBox.Show("İkram yapabilmek için ürün seçmelisiniz.", "Dikkat");
            }
        }

    }
}