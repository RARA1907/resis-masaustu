using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace RESISFRONT
{
    public partial class frmDilIslem : Form
    {
        /// <summary>
        /// Dil iþlem dosyasý
        /// </summary>
        public frmDilIslem()
        {
            InitializeComponent();
        }

        private void btnGozat_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.SelectedPath = Path.GetDirectoryName(Application.ExecutablePath) + "\\Dil\\";

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtDizin.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void frmDilIslem_Load(object sender, EventArgs e)
        {
            txtDizin.Text = Path.GetDirectoryName(Application.ExecutablePath) + "\\Dil\\";
            KalipYukle();
            CeviriYukle();
        }

        ListView lvKelimeKalip = new ListView();
        private void KalipYukle()
        {
           StreamReader re = File.OpenText(Path.GetDirectoryName(Application.ExecutablePath) + "\\Dil\\kalip.txt");
            while (!re.EndOfStream)
	        {
                lvKelimeKalip.Items.Add(re.ReadLine()); 
	        }
            re.Close();
        }

        private void SabitMetinleriYukle()
        {
            try
            {
                for (int i = 0; i < lvKelimeKalip.Items.Count; i++)
                {
                    bool ekle = true;
                    for (int j = 0; j < gridCevir.Rows.Count; j++)
                    {
                        if (gridCevir["colAlan", j].Value.ToString() == lvKelimeKalip.Items[i].Text)
                        {
                            ekle = false;
                            break;
                        }
                    }

                    if (ekle)
                    {
                        DataRow dr;
                        dr = tblCevir.NewRow();
                        dr[0] = lvKelimeKalip.Items[i].Text ;
                        tblCevir.Rows.Add(dr);

                        gridCevir.Rows[gridCevir.Rows.Count - 1].Cells["colAlan"].Style.BackColor = Color.PaleVioletRed;
                    }
                }
            }
            catch
            {

            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtDizin_TextChanged(object sender, EventArgs e)
        {
            DosyalariYukle();
        }

        private void DosyalariYukle()
        {
            try
            {
                DirectoryInfo dir = new DirectoryInfo(txtDizin.Text);
                tblDiller.Clear();

                cmbYardimciDil.Items.Clear();
                cmbYardimciDil.Items.Add("<Seçiniz>");

                foreach (FileInfo nextFile in dir.GetFiles("*" + Sabitler.DIL_DOSYA_UZANTI))
                {
                    DataRow dr; ;
                    dr = tblDiller.NewRow();
                    dr[0] = nextFile.FullName;
                    dr[1] = nextFile.Name.Remove(nextFile.Name.LastIndexOf('.'));
                    tblDiller.Rows.Add(dr);

                    cmbYardimciDil.Items.Add(nextFile.Name.Remove(nextFile.Name.LastIndexOf('.')));
                }
                cmbYardimciDil.SelectedIndex = 0;
            }
            catch(Exception ee)
            {
                Kutuphane.hataVer(ee.ToString());
            }
        }

        private void CeviriYukle()
        {
            tblCevir.Clear();
            lblCellDegisti.Text = "0";

            try
            {
                dsetCevir.ReadXml(gridDosya[0, gridDosya.CurrentRow.Index].Value.ToString(), System.Data.XmlReadMode.ReadSchema);
            }
            catch
            { }

            SabitMetinleriYukle();
        }

        private void YardimciCeviriYukle()
        {
            if (cmbYardimciDil.Text != "" && cmbYardimciDil.SelectedIndex > 0)
            {
                tblCevirYardimci.Clear();

                try
                {
                    dsetCevirYardimci.ReadXml(Sabitler.DIL_DOSYA_DIZIN + cmbYardimciDil.Text + Sabitler.DIL_DOSYA_UZANTI);

                    for (int i = 0; i < tblCevir.Rows.Count; i++)
                    {
                        for (int j = 0; j < tblCevirYardimci.Rows.Count; j++)
                        {
                            if (tblCevir.Rows[i][0].ToString() == tblCevirYardimci.Rows[j][0].ToString())
                            {
                                tblCevir.Rows[i][1] = tblCevirYardimci.Rows[j][1].ToString();
                                break;
                            }
                        }
                    }

                }
                catch
                { }
            }
            else
            {
                for (int i = 0; i < tblCevir.Rows.Count; i++)
                {
                    tblCevir.Rows[i][1] = "";
                }
            }
        }


        private void gridDosya_CurrentCellChanged(object sender, EventArgs e)
        {
            lblSeciliDilAd.Text = "";
            if (gridDosya.CurrentRow != null)
            {
                if (gridDosya.CurrentRow.Index >= 0)
                {
                    if (gridDosya.CurrentRow.Index.ToString() != lblSeciliSatirNo.Text)
                    {
                        if (lblCellDegisti.Text == "1")
                        {
                            if (MessageBox.Show(Dil.MetinCevir("Deðiþiklikleri kaydetmek istiyor musunuz?"), Dil.MetinCevir("UYARI"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                btnKaydet_Click(sender, e);
                            }
                        }
                       
                        CeviriYukle();
                    }
                    lblSeciliDilAd.Text = Dil.MetinCevir("Düzenlenen Dil: ") + gridDosya["colDilAd", gridDosya.CurrentRow.Index].Value.ToString();
                }
                lblSeciliSatirNo.Text = gridDosya.CurrentRow.Index.ToString();

                if (gridDosya.CurrentRow.IsNewRow)
                    gridCevir.Enabled = false;
                else
                    gridCevir.Enabled = true;
            
            }


        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string dilAd = "";
            string dosyaAdres = "";

            try
            {
                if (gridDosya[colDilAd.Index, Convert.ToInt32(lblSeciliSatirNo.Text)].Value.ToString() == "")
                {
                    MessageBox.Show(Dil.MetinCevir("Dosya adý boþ býrakýlamaz"));
                    return;
                }

               // if (gridDosya[colDosyaAd.Index, Convert.ToInt32(lblSeciliSatirNo.Text)].Value.ToString() == "")
                //{
                    dilAd = gridDosya[colDilAd.Index, Convert.ToInt32(lblSeciliSatirNo.Text)].Value.ToString();

                //}

                    dosyaAdres = txtDizin.Text + ((txtDizin.Text.Length - 1 > txtDizin.Text.LastIndexOf("\\")) ? "\\" : "") + dilAd + Sabitler.DIL_DOSYA_UZANTI;
                dsetCevir.WriteXml(dosyaAdres);
                
                MessageBox.Show(Dil.MetinCevir("Deðiþiklikler kaydedildi."), Dil.MetinCevir("BILGI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblCellDegisti.Text = "0";

                txtDizin_TextChanged(sender, e);
                CeviriYukle();
            }
            catch(Exception ee)
            {
                Kutuphane.hataVer(ee.ToString());
            }
        }

        private void gridCevir_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                lblCellDegisti.Text = "1";
            }
            
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (gridDosya.CurrentRow != null)
            {
                if (gridDosya.CurrentRow.Index >= 0)
                {
                    //lblSeciliDilAd.Text = gridDosya["colDilAd", gridDosya.CurrentRow.Index].Value.ToString();
                    //lblSeciliSatirNo.Text = gridDosya.CurrentRow.Index.ToString();

                    if (MessageBox.Show(gridDosya["colDilAd", gridDosya.CurrentRow.Index].Value.ToString()+" Dil dosyasýný silmek istediðinize emin misiniz?","Uyarý", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (gridDosya["colDosyaAd", gridDosya.CurrentRow.Index].Value.ToString() == "")
                        {
                            gridDosya.Rows.Remove(gridDosya.CurrentRow);
                        }
                        else
                        {
                            try
                            {
                                File.Delete(gridDosya["colDosyaAd", gridDosya.CurrentRow.Index].Value.ToString());
                                DosyalariYukle();
                                //Kutuphane.bilgiVer("")
                            }
                            catch (Exception ee)
                            {
                                Kutuphane.hataVer(ee.ToString());
                            }
                        }
                    }
                }
            }
        }

        private void cmbYardimciDil_SelectedIndexChanged(object sender, EventArgs e)
        {
            YardimciCeviriYukle();
        }

        private void btnFormAnahtar_Click(object sender, EventArgs e)
        {
            frmDilAnahtarTopla frm = new frmDilAnahtarTopla();
            frm.Show();
        }

    }
}