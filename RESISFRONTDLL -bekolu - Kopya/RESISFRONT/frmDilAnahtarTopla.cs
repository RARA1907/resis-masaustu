using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RESISFRONT
{
    public partial class frmDilAnahtarTopla : Form
    {
        public frmDilAnahtarTopla()
        {
            InitializeComponent();
        }

        void ListeYukle()
        {

            //listBox1.Items.Clear();

            //FormCollection FC = Application.OpenForms;
            //for (int i = 0; i < FC.Count; i++)
            //{
            //    listBox1.Items.Add(FC[i].Name + " - " + FC[i].Text);
            //}
        }

        private void frmDilAnahtarTopla_Load(object sender, EventArgs e)
        {
            ListeYukle();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ListeYukle();
        }

        private void btnBul_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            try
            {
                string typeName = "RESISFRONT." + listBox1.SelectedItems[0].ToString().Replace(".Designer.cs","");

                System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();
                Form frm = (Form)asm.CreateInstance(typeName);
                TumKontrolleriCevir(frm.Controls);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        /// <summary>
        /// Form üzerindeki tüm nesnelerin dil dönüþümlerini yapar
        /// </summary>
        /// <param name="controls"></param>
        public void TumKontrolleriCevir(System.Windows.Forms.Control.ControlCollection controls)
        {
            if (controls.Owner.GetType().BaseType.Name == "Form") // Nesne Formsa
                textBox1.Text += string.Format("{0}\r\n", controls.Owner.AccessibleName);


            foreach (Control control in controls)
            {
                if (control.Controls.Count > 0)
                    TumKontrolleriCevir(control.Controls);


                if (control.AccessibleName != "" && control.AccessibleName != null)
                {
                    if (control.GetType().Name != "ComboBox" && control.GetType().Name != "TextBox" && control.GetType().Name != "NumericUpDown" && control.GetType().Name != "DateTimePicker")
                    {
                        // ComboBox ise çevrim yapýlmamalý, aksi taktirde .text olarak döndürdüðü için combo item'ý seçtirmek ister.
                        textBox1.Text += string.Format("{0}\r\n", control.AccessibleName);
                    }
                }
                else
                {

                    if (control.GetType().Name == "DataGridView")
                    {
                        for (int i = 0; i < (control as DataGridView).ColumnCount; i++)
                        {
                            if ((control as DataGridView).Columns[i].ToolTipText != null)
                            {
                                textBox1.Text += string.Format("{0}\r\n", (control as DataGridView).Columns[i].ToolTipText);
                            }
                        }
                    }
                    else if (control.GetType().Name == "StatusStrip")
                    {
                        for (int i = 0; i < (control as StatusStrip).Items.Count; i++)
                        {
                            if ((control as StatusStrip).Items[i].AccessibleName != null)
                            {
                                textBox1.Text += string.Format("{0}\r\n", (control as StatusStrip).Items[i].AccessibleName);
                            }
                        }
                    }
                    else if (control.GetType().Name == "ListView")
                    {
                        for (int i = 0; i < (control as ListView).Columns.Count; i++)
                        {
                            if ((control as ListView).Columns[i].Tag != null)
                            {
                                textBox1.Text += string.Format("{0}\r\n", (control as ListView).Columns[i].Tag.ToString());
                            }
                        }
                    }
                }
            }
        }
    }
}