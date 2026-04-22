using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using RESISFRONT.Helpers;

namespace RESISFRONT
{
    public partial class frmKullaniciGiris : Form
    {
        private string deger;
        public static bool kuverSor = false;
        public frmKullaniciGiris()
        {
            InitializeComponent();

        }

        private void frmKullaniciGiris_Load(object sender, EventArgs e)
        {

            this.WindowState = FormWindowState.Normal;
            sqlCon.ConnectionString = baglanti.adres;

            Kutuphane.TumKontrolleriCevir(Controls);
            label1.Text = Kutuphane.AyarOku("varsayilanDil");

            // Butonlar� modern tasar�ma �evir
            ModernizeButtons();
        }

        private void frmKullaniciGiris_Shown(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Kullan�c� giri� ekran�ndaki t�m butonlar� modern tasar�ma �evir - Pastel renkler ile
        /// </summary>
        private void ModernizeButtons()
        {
            // Pastel renkler tan�mla
            Color pastelMavi = Color.FromArgb(173, 216, 230); // Light Blue
            Color pastelMor = Color.FromArgb(221, 160, 221); // Plum
            Color pastelTuruncu = Color.FromArgb(255, 218, 185); // Peach Puff
            Color pastelYesil = Color.FromArgb(144, 238, 144); // Light Green
            Color pastelKirmizi = Color.FromArgb(255, 182, 193); // Light Pink
            Color pastelSari = Color.FromArgb(255, 250, 205); // Lemon Chiffon
            Color pastelLacivert = Color.FromArgb(176, 196, 222); // Light Steel Blue

            // Numeric tu� tak�m� butonlar� (0-9) - Pastel mavi/mor tonlar�
            ApplyModernButtonStyle(btn1, pastelMavi, "1");
            ApplyModernButtonStyle(btn2, pastelMor, "2");
            ApplyModernButtonStyle(btn3, pastelLacivert, "3");
            ApplyModernButtonStyle(btn4, pastelTuruncu, "4");
            ApplyModernButtonStyle(btn5, pastelYesil, "5");
            ApplyModernButtonStyle(btn6, pastelSari, "6");
            ApplyModernButtonStyle(btn7, pastelMavi, "7");
            ApplyModernButtonStyle(btn8, pastelMor, "8");
            ApplyModernButtonStyle(btn9, pastelLacivert, "9");
            ApplyModernButtonStyle(btn0, pastelTuruncu, "0");
            ApplyModernButtonStyle(btnSil, pastelKirmizi, "SİL"); // Sil butonu

            // Ana butonlar (Giri� ve ��k��) - Daha belirgin pastel renkler
            ApplyModernButtonStyle(btnGiris, Color.FromArgb(135, 206, 235), "GİRİŞ"); // Sky Blue
            ApplyModernButtonStyle(btnCikis, Color.FromArgb(255, 160, 122), "ÇIKIŞ"); // Light Salmon

            // Dil butonlar� (e�er g�r�n�rse)
            if (btnDilSec.Visible)
            {
                ApplyModernButtonStyle(btnDilSec, pastelMavi, btnDilSec.Text);
            }
            if (btnDilDosyaIslem.Visible)
            {
                ApplyModernButtonStyle(btnDilDosyaIslem, pastelMavi, btnDilDosyaIslem.Text);
            }
        }

        /// <summary>
        /// Butonlara modern stil uygula - Yaz�lar� g�r�n�r yap, pastel renkler kullan
        /// </summary>
        private void ApplyModernButtonStyle(Button button, Color backgroundColor, string buttonText = null)
        {
            // Arka plan resmini ve Image'� kald�r - numaralar� Text olarak yazaca��z
            button.BackgroundImage = null;
            button.BackgroundImageLayout = ImageLayout.None;
            button.Image = null; // Image'� kald�r

            // UseVisualStyleBackColor'� false yap - g�lge efektini kald�rmak i�in
            button.UseVisualStyleBackColor = false;

            // Text kullan (numara veya di�er yaz�lar)
            if (buttonText != null)
            {
                button.Text = buttonText;
                // Daha okunakl� font - daha b�y�k ve bold
                button.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
                button.TextAlign = ContentAlignment.MiddleCenter;
            }

            // Flat style - g�lge efektini tamamen kald�r
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button.Cursor = Cursors.Hand;

            // Arka plan rengi - pastel renk (g�lge yok)
            button.BackColor = backgroundColor;

            // Yaz� rengi - daha koyu renk (daha iyi okunabilirlik i�in)
            Color textColor = Color.FromArgb(30, 30, 30); // �ok koyu gri - daha okunakl�
            if (!string.IsNullOrEmpty(button.Text))
            {
                button.ForeColor = textColor;
            }

            // Hover ve click efektleri - yaz� rengi her zaman koyu kalacak
            Color originalBackColor = backgroundColor;
            button.MouseEnter += (s, e) =>
            {
                button.BackColor = this.DarkenPastelColor(backgroundColor, 0.1f);
                button.ForeColor = textColor; // Hover'da da koyu renk
            };
            button.MouseLeave += (s, e) =>
            {
                button.BackColor = originalBackColor;
                button.ForeColor = textColor; // Normal durumda da koyu renk
            };
            button.MouseDown += (s, e) =>
            {
                button.BackColor = this.DarkenPastelColor(backgroundColor, 0.2f);
                button.ForeColor = textColor; // Click'te de koyu renk
            };
            button.MouseUp += (s, e) =>
            {
                button.BackColor = this.DarkenPastelColor(backgroundColor, 0.1f);
                button.ForeColor = textColor; // MouseUp'da da koyu renk
            };
        }

        /// <summary>
        /// Pastel rengi hafif�e koyula�t�r
        /// </summary>
        private Color DarkenPastelColor(Color color, float factor)
        {
            int r = Math.Max(0, (int)(color.R * (1 - factor)));
            int g = Math.Max(0, (int)(color.G * (1 - factor)));
            int b = Math.Max(0, (int)(color.B * (1 - factor)));
            return Color.FromArgb(color.A, r, g, b);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //frmAnaForm.aktifMasaId = "";
            //frmAnaForm.aktifMasaId2 = "";
            frmAnaForm.yetki = "";
            Close();

        }
        private void btn1_Click(object sender, System.EventArgs e)
        {
            deger = "1";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn2_Click(object sender, System.EventArgs e)
        {
            deger = "2";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn3_Click(object sender, System.EventArgs e)
        {
            deger = "3";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn4_Click(object sender, System.EventArgs e)
        {
            deger = "4";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn5_Click(object sender, System.EventArgs e)
        {
            deger = "5";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn6_Click(object sender, System.EventArgs e)
        {
            deger = "6";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn7_Click(object sender, System.EventArgs e)
        {
            deger = "7";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn8_Click(object sender, System.EventArgs e)
        {
            deger = "8";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn9_Click(object sender, System.EventArgs e)
        {
            deger = "9";
            txtKulKod.Text = txtKulKod.Text + deger;
        }

        private void btn0_Click(object sender, System.EventArgs e)
        {
            if (txtKulKod.Text.Length > 0)
            {
                deger = "0";
                txtKulKod.Text = txtKulKod.Text + deger;
            }
            else
                txtKulKod.Text = "";
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtKulKod.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            #region PROGRAM A?ILI?INDA KULLANICI KODUNU SOR!!!
            if (frmAnaForm.kullaniciIslem == "100")//A?ILI?
            {
                #region G?R?LEN KULLANICI KODU GE?ERL? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    frmAnaForm.kullaniciId = kullaniciId;
                    frmAnaForm.aciliskullanici = kullaniciId;
                    this.DialogResult = DialogResult.OK;
                }
                #endregion

            }
            #endregion
            #region ?R?N EKLEME YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "0")//MASA A?MA ??LEM? ?SE
            {
                #region G?R?LEN KULLANICI KODU ???N ?R?N EKLE ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;

                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "7") == true)
                    {
                        //frmAnaForm.kullaniciId = kullaniciId;

                        if (frmAnaForm.cafemi == "0")
                        {
                            frmSiparis.aktifKullaniciId = kullaniciId;

                        }
                        else
                        {
                            frmSiparis2.aktifKullaniciId = kullaniciId;

                        }


                        if (kuverSor == true)
                        {
                            this.Dispose();
                            frmKuverGiris frm = new frmKuverGiris();
                            frm.ShowDialog((Form)(this.Tag));
                        }
                        else
                        {
                            this.Dispose();
                            if (frmAnaForm.cafemi == "0")
                            {
                                frmSiparis.aktifKullaniciId = kullaniciId;
                                frmSiparis frm = new frmSiparis();
                                frm.ShowDialog();
                            }
                            else
                            {
                                frmSiparis2.aktifKullaniciId = kullaniciId;
                                frmSiparis2 frm = new frmSiparis2();
                                frm.ShowDialog();
                            }
                            //this.Visible = false;
                        }


                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }

                }
                #endregion
            }
            #endregion
            #region ?ND?R?M YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "1")//?ND?R?M
            {
                #region G?R?LEN KULLANICI KODU ???N ?ND?R?M ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "11") == true)
                    {
                        frmAnaForm.kullaniciId = kullaniciId;
                        frmIndirim frm = new frmIndirim();
                        frm.ShowDialog();
                        this.Dispose();

                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion

            }







            #endregion
            #region HESAP KAPAT YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "2")//HESAP KAPAT
            {
                #region G?R?LEN KULLANICI KODU ???N HESAP KAPAT ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "6") == true)
                    {
                        frmAnaForm.kullaniciId = kullaniciId;
                        frmHesapKapat frm = new frmHesapKapat();
                        frm.ShowDialog();
                        this.Dispose();

                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion

            }
            #endregion
            #region ?DENMEZ YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "3")//?DENMEZ
            {
                #region G?R?LEN KULLANICI KODU ???N ?DENMEZ ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "15") == true)
                    {
                        //frmHesapKapat frm = new frmHesapKapat();
                        //frm.ShowDialog();
                        frmAnaForm.kullaniciId = kullaniciId;
                        this.DialogResult = DialogResult.OK;
                        this.Dispose();

                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion

            }
            #endregion
            #region ?ADE YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "4")//?ADE
            {
                #region G?R?LEN KULLANICI KODU ???N ?ADE ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "14") == true)
                    {
                        frmIade.kullaniciId = kullaniciId;
                        frmIade frm = new frmIade();
                        frm.ShowDialog();
                        this.Dispose();

                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion

            }
            #endregion
            #region HIZLI SATI? YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "5")//HIZLI SATI?
            {
                #region G?R?LEN KULLANICI KODU ???N HIZLI SATI? ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "5") == true)
                    {
                        frmAnaForm.kullaniciId = kullaniciId;
                        frmHizliSatis frm = new frmHizliSatis();
                        frm.ShowDialog();
                        this.Dispose();

                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion

            }
            #endregion
            #region PAKET YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "6")//PAKET
            {
                #region G?R?LEN KULLANICI KODU ???N PAKET ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "4") == true)
                    {
                        frmAnaForm.kullaniciId = kullaniciId;
                        frmPaket frm = new frmPaket();
                        frmAnaForm.paketForm = frm;
                        frm.ShowDialog();
                        this.Dispose();

                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion

            }
            #endregion
            #region F?? BAS YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "7")//F?? BAS
            {
                #region G?R?LEN KULLANICI KODU ???N F?? BASIM ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "10") == true)
                    {
                        frmAnaForm.kullaniciId = kullaniciId;
                        frmFisBas frm = new frmFisBas();
                        frm.ShowDialog();
                        this.Dispose();

                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion

            }
            #endregion
            #region HESAP AKTAR YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "8")//HESAP AKTAR
            {
                #region G?R?LEN KULLANICI KODU ???N HESAP AKTAR ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "12") == true)
                    {
                        frmAnaForm.kullaniciId = kullaniciId;
                        frmHesapAktar frm = new frmHesapAktar();
                        frm.ShowDialog();
                        this.Dispose();

                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion
            }
            #endregion

            #region ?ND?R?M YETK?S? VAR MI?
            if (frmAnaForm.kullaniciIslem == "22")//rAPORG?RME
            {
                #region G?R?LEN KULLANICI KODU ???N ?ND?R?M ??LEM?NE YETK? VER?LM?? M??
                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                if (kullaniciId == "")
                {
                    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                else
                {
                    if (baglanti.YetkiVarMi(kullaniciId, "11") == true)
                    {
                        Close();
                        this.Dispose();
                        frmAnaForm.kullaniciId = kullaniciId;
                        frmraporgorcs frm = new frmraporgorcs();

                        frm.ShowDialog();


                    }
                    else
                    {
                        MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtKulKod.Focus();
                        return;
                    }
                }

                #endregion

            }


            if (frmAnaForm.kullaniciIslem == "81")
            {

                string kullaniciId = baglanti.KullaniciIdNedir(txtKulKod.Text);
                //if (kullaniciId == "")
                //{
                //    MessageBox.Show(Dil.MetinCevir("GECERSIZ_KULLANICI"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //    txtKulKod.Focus();
                //    return;
                //}
                //else
                //{
                if (baglanti.YetkiVarMi(kullaniciId, "11") == true)
                {
                    frmAnaForm.kullaniciId = kullaniciId;

                    this.Dispose();
                    sqlCon.Close();
                    sqlCon.Open();
                    sqlCmd.CommandText = "UPDATE sip_temp_tbl SET sip_temp_tutar='0' WHERE (sip_temp_id=@1)";
                    sqlCmd.Parameters.Clear();
                    sqlCmd.Parameters.Add("@1", SqlDbType.VarChar).Value = frmAnaForm.urunbazliindirim;
                    sqlCmd.ExecuteNonQuery();




                }
                else
                {
                    MessageBox.Show(Dil.MetinCevir("YETKI_YOK"), Dil.MetinCevir("UYARI"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtKulKod.Focus();
                    return;
                }
                //}



            }




            #endregion


        }

        private void btnDilSec_Click(object sender, EventArgs e)
        {
            frmDilSec frm = new frmDilSec();
            frm.ShowDialog();
        }

        private void btnDilDosyaIslem_Click(object sender, EventArgs e)
        {
            frmDilIslem frm = new frmDilIslem();
            frm.ShowDialog();
        }

    }
}