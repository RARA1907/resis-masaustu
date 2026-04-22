using System;


using System.Windows.Forms;

using System.IO.Ports;
namespace RESISFRONT
{
    public partial class frmGramajGiris : Form
    {

        SerialPort serialPort1 = new SerialPort();
        public frmGramajGiris()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            frmAnaForm.barkodGram = "";
            Close();
        }

        private void sayiButonBas(object sender, EventArgs e)
        {
            txtGramaj.Text = txtGramaj.Text + ((Button)sender).Name.Substring(3, 1);
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            sayiButonBas(sender, e);
        }

        private void btnDecimal_Click(object sender, EventArgs e)
        {
            if (txtGramaj.Text.IndexOf(".") == -1)
            {
                if (txtGramaj.Text.Length > 0)
                {
                    txtGramaj.Text = txtGramaj.Text + ".";
                }
                else
                {
                    txtGramaj.Text = "0.";
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtGramaj.Text = "";
        }

        private void btnAktar_Click(object sender, EventArgs e)
        {
            
            if (txtGramaj.Text == "")
            {
                MessageBox.Show(Dil.MetinCevir("GRAMAJ_BELIRTMELISINIZ"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                txtGramaj.Focus();
            }
            else
            {
                frmAnaForm.barkodGram = txtGramaj.Text;
                
                Close();
            }
            frmAnaForm.anamiktar = txtGramaj.Text;
        }

        private void frmGramajGiris_Load(object sender, EventArgs e)
        {
            Kutuphane.TumKontrolleriCevir(Controls);
            if(frmAnaForm.sirket_terazi_varmi=="1")
            gramajal();
        }
        private void gramajal()
        {
            try
            {
                serialPort1.Close();
                serialPort1.PortName = frmAnaForm.port;
                serialPort1.BaudRate = 9600;
                serialPort1.DataBits = 8;
                serialPort1.StopBits = System.IO.Ports.StopBits.One;
                serialPort1.Parity = System.IO.Ports.Parity.None;
                serialPort1.Handshake = System.IO.Ports.Handshake.None;
                serialPort1.Close();
                serialPort1.Open();
                if (serialPort1.IsOpen)
                {
                    string dd = serialPort1.ReadLine().Substring(1, 7);
                    dd = dd.Trim();
                    dd = Convert.ToString(Convert.ToDouble(dd) * 1000);

                    txtGramaj.Text = dd; //serialPort1.ReadLine().Substring(1, 7);
                    serialPort1.Close();
                }
                serialPort1.Close();
            }
            catch
            {
                serialPort1.Close();
            }
        }
        private void btngramaj_Click(object sender, EventArgs e)
        {
            if(frmAnaForm.sirket_terazi_varmi=="1")
            gramajal();
        }
    }
}