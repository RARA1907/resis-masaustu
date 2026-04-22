using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace RESISFRONT
{
	/// <summary>
	/// Summary description for frmSirketGider.
	/// </summary>
	public class frmSirketGider : System.Windows.Forms.Form
	{
		private System.Windows.Forms.TabPage tabArama;
		private System.Windows.Forms.TabPage tabSirketGider;
		private System.Windows.Forms.DateTimePicker DateTimePicker1;
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.DataGrid dataGrid1;
		public System.Windows.Forms.ComboBox comboBox1;
		private System.Windows.Forms.Button button1;
		private SqlCommand mySqlCommand1;
		private SqlDataAdapter mySqlDataAdapter1;
		private SqlConnection baglantiMuhasebe;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.DateTimePicker DateTimePicker2;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.DateTimePicker DateTimePicker3;
		private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboBox2;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.ComboBox comboBox3;
        private KompLibGulsah.ParaText paraText1;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.TextBox textBox4;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.ComboBox comboBox4;
		private System.Windows.Forms.ComboBox comboBox5;
        private System.Windows.Forms.Label label12;
		private System.Windows.Forms.ComboBox comboBox6;
		private System.Windows.Forms.Button button5;
		private System.Data.DataSet dataSet1;
		private System.Windows.Forms.Button button6;
		private System.Data.DataTable kasa_hrkt_tbl;
		private System.Data.DataTable kasa;
		private System.Data.DataTable ozelkod;
		private System.Data.DataColumn dataColumn1;
		private System.Data.DataColumn dataColumn2;
		private System.Data.DataColumn dataColumn3;
		private System.Data.DataColumn dataColumn4;
		private System.Data.DataColumn dataColumn7;
		private System.Data.DataColumn dataColumn9;
		private System.Data.DataColumn dataColumn10;
		private System.Data.DataColumn dataColumn11;
		private System.Data.DataColumn dataColumn12;
		private System.Data.DataTable tutar;
		private System.Data.DataColumn dataColumn13;
		private System.Data.DataColumn dataColumn14;
		private System.Data.DataColumn dataColumn15;
		private System.Data.DataTable kasa2;
		private System.Data.DataColumn dataColumn16;
		private System.Data.DataColumn dataColumn17;
		private System.Windows.Forms.DataGridTableStyle dataGridTableStyle1;
		private System.Windows.Forms.DataGridTextBoxColumn dataGridTextBoxColumn1;
		private System.Windows.Forms.DataGridTextBoxColumn dataGridTextBoxColumn2;
		private System.Windows.Forms.DataGridTextBoxColumn dataGridTextBoxColumn4;
		private System.Windows.Forms.DataGridTextBoxColumn dataGridTextBoxColumn5;
		private System.Windows.Forms.DataGridTextBoxColumn dataGridTextBoxColumn6;
		private System.Data.DataColumn dataColumn8;
		private System.Data.DataColumn dataColumn18;
		private System.Windows.Forms.DateTimePicker DateTimePicker4;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TabControl sayfalarim;
		private System.Windows.Forms.Panel panel1;
		private System.Data.DataColumn dataColumn5;
		private System.ComponentModel.IContainer components;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Button btnGeriDon;
        private Button btnSil;
        private Button btnGoruntule;
        private Button btnDuzenle;
        private Button btnYeni;
        private Button button11;
        private Button button10;
        private Button button7;
        private Button button8;
        private Button button9;
        private ComboBox cmbAyrinti;
        private DataTable ayrinti;
        private DataColumn dataColumn6;
        private DataColumn dataColumn19;
        private DataColumn dataColumn20;
        private DataColumn dataColumn21;
		public static string kasa_id;

		public frmSirketGider()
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
            this.sayfalarim = new System.Windows.Forms.TabControl();
            this.tabArama = new System.Windows.Forms.TabPage();
            this.button9 = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGoruntule = new System.Windows.Forms.Button();
            this.btnDuzenle = new System.Windows.Forms.Button();
            this.btnYeni = new System.Windows.Forms.Button();
            this.DateTimePicker4 = new System.Windows.Forms.DateTimePicker();
            this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dataGrid1 = new System.Windows.Forms.DataGrid();
            this.kasa_hrkt_tbl = new System.Data.DataTable();
            this.dataColumn1 = new System.Data.DataColumn();
            this.dataColumn2 = new System.Data.DataColumn();
            this.dataColumn3 = new System.Data.DataColumn();
            this.dataColumn4 = new System.Data.DataColumn();
            this.dataColumn8 = new System.Data.DataColumn();
            this.dataColumn18 = new System.Data.DataColumn();
            this.dataGridTableStyle1 = new System.Windows.Forms.DataGridTableStyle();
            this.dataGridTextBoxColumn1 = new System.Windows.Forms.DataGridTextBoxColumn();
            this.dataGridTextBoxColumn2 = new System.Windows.Forms.DataGridTextBoxColumn();
            this.dataGridTextBoxColumn4 = new System.Windows.Forms.DataGridTextBoxColumn();
            this.dataGridTextBoxColumn5 = new System.Windows.Forms.DataGridTextBoxColumn();
            this.dataGridTextBoxColumn6 = new System.Windows.Forms.DataGridTextBoxColumn();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabSirketGider = new System.Windows.Forms.TabPage();
            this.cmbAyrinti = new System.Windows.Forms.ComboBox();
            this.button5 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.comboBox5 = new System.Windows.Forms.ComboBox();
            this.kasa = new System.Data.DataTable();
            this.dataColumn7 = new System.Data.DataColumn();
            this.dataColumn9 = new System.Data.DataColumn();
            this.dataColumn5 = new System.Data.DataColumn();
            this.label12 = new System.Windows.Forms.Label();
            this.comboBox4 = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.paraText1 = new KompLibGulsah.ParaText();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.tutar = new System.Data.DataTable();
            this.dataColumn13 = new System.Data.DataColumn();
            this.dataColumn14 = new System.Data.DataColumn();
            this.dataColumn15 = new System.Data.DataColumn();
            this.label8 = new System.Windows.Forms.Label();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.ozelkod = new System.Data.DataTable();
            this.dataColumn10 = new System.Data.DataColumn();
            this.dataColumn11 = new System.Data.DataColumn();
            this.dataColumn12 = new System.Data.DataColumn();
            this.dataColumn21 = new System.Data.DataColumn();
            this.label7 = new System.Windows.Forms.Label();
            this.DateTimePicker3 = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.comboBox6 = new System.Windows.Forms.ComboBox();
            this.kasa2 = new System.Data.DataTable();
            this.dataColumn16 = new System.Data.DataColumn();
            this.dataColumn17 = new System.Data.DataColumn();
            this.mySqlCommand1 = new System.Data.SqlClient.SqlCommand();
            this.baglantiMuhasebe = new System.Data.SqlClient.SqlConnection();
            this.mySqlDataAdapter1 = new System.Data.SqlClient.SqlDataAdapter();
            this.dataSet1 = new System.Data.DataSet();
            this.ayrinti = new System.Data.DataTable();
            this.dataColumn6 = new System.Data.DataColumn();
            this.dataColumn19 = new System.Data.DataColumn();
            this.dataColumn20 = new System.Data.DataColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.sayfalarim.SuspendLayout();
            this.tabArama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kasa_hrkt_tbl)).BeginInit();
            this.tabSirketGider.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kasa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tutar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ozelkod)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kasa2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ayrinti)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // sayfalarim
            // 
            this.sayfalarim.Controls.Add(this.tabArama);
            this.sayfalarim.Controls.Add(this.tabSirketGider);
            this.sayfalarim.Location = new System.Drawing.Point(-3, -25);
            this.sayfalarim.Name = "sayfalarim";
            this.sayfalarim.SelectedIndex = 0;
            this.sayfalarim.Size = new System.Drawing.Size(671, 432);
            this.sayfalarim.TabIndex = 0;
            this.sayfalarim.TabStop = false;
            this.sayfalarim.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabArama
            // 
            this.tabArama.Controls.Add(this.button9);
            this.tabArama.Controls.Add(this.btnSil);
            this.tabArama.Controls.Add(this.btnGoruntule);
            this.tabArama.Controls.Add(this.btnDuzenle);
            this.tabArama.Controls.Add(this.btnYeni);
            this.tabArama.Controls.Add(this.DateTimePicker4);
            this.tabArama.Controls.Add(this.DateTimePicker1);
            this.tabArama.Controls.Add(this.textBox2);
            this.tabArama.Controls.Add(this.label1);
            this.tabArama.Controls.Add(this.button6);
            this.tabArama.Controls.Add(this.button1);
            this.tabArama.Controls.Add(this.comboBox1);
            this.tabArama.Controls.Add(this.dataGrid1);
            this.tabArama.Controls.Add(this.label3);
            this.tabArama.Controls.Add(this.label2);
            this.tabArama.Location = new System.Drawing.Point(4, 27);
            this.tabArama.Name = "tabArama";
            this.tabArama.Size = new System.Drawing.Size(663, 401);
            this.tabArama.TabIndex = 0;
            this.tabArama.Text = "Arama";
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.Gray;
            this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button9.ForeColor = System.Drawing.Color.White;
            this.button9.Location = new System.Drawing.Point(522, 335);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(138, 61);
            this.button9.TabIndex = 31;
            this.button9.Text = "KAPAT (ESC)";
            this.button9.UseVisualStyleBackColor = false;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Gray;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(141, 330);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(106, 66);
            this.btnSil.TabIndex = 30;
            this.btnSil.Text = "SÝL (F4)";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnGoruntule
            // 
            this.btnGoruntule.BackColor = System.Drawing.Color.Gray;
            this.btnGoruntule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoruntule.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGoruntule.ForeColor = System.Drawing.Color.White;
            this.btnGoruntule.Location = new System.Drawing.Point(390, 335);
            this.btnGoruntule.Name = "btnGoruntule";
            this.btnGoruntule.Size = new System.Drawing.Size(132, 61);
            this.btnGoruntule.TabIndex = 29;
            this.btnGoruntule.Text = "GÖRÜNTÜLE(F3)";
            this.btnGoruntule.UseVisualStyleBackColor = false;
            this.btnGoruntule.Click += new System.EventHandler(this.btnGoruntule_Click);
            // 
            // btnDuzenle
            // 
            this.btnDuzenle.BackColor = System.Drawing.Color.Gray;
            this.btnDuzenle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuzenle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDuzenle.ForeColor = System.Drawing.Color.White;
            this.btnDuzenle.Location = new System.Drawing.Point(253, 331);
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.Size = new System.Drawing.Size(131, 65);
            this.btnDuzenle.TabIndex = 28;
            this.btnDuzenle.Text = "DÜZENLE (F2)";
            this.btnDuzenle.UseVisualStyleBackColor = false;
            this.btnDuzenle.Click += new System.EventHandler(this.btnDuzenle_Click);
            // 
            // btnYeni
            // 
            this.btnYeni.BackColor = System.Drawing.Color.Gray;
            this.btnYeni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeni.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeni.ForeColor = System.Drawing.Color.White;
            this.btnYeni.Location = new System.Drawing.Point(2, 330);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(133, 66);
            this.btnYeni.TabIndex = 27;
            this.btnYeni.Text = "YENÝ (F1)";
            this.btnYeni.UseVisualStyleBackColor = false;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            // 
            // DateTimePicker4
            // 
            this.DateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateTimePicker4.Location = new System.Drawing.Point(487, 9);
            this.DateTimePicker4.Name = "DateTimePicker4";
            this.DateTimePicker4.Size = new System.Drawing.Size(144, 27);
            this.DateTimePicker4.TabIndex = 4;
            this.DateTimePicker4.ValueChanged += new System.EventHandler(this.DateTimePicker4_ValueChanged);
            // 
            // DateTimePicker1
            // 
            this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateTimePicker1.Location = new System.Drawing.Point(320, 6);
            this.DateTimePicker1.Name = "DateTimePicker1";
            this.DateTimePicker1.Size = new System.Drawing.Size(144, 27);
            this.DateTimePicker1.TabIndex = 3;
            this.DateTimePicker1.ValueChanged += new System.EventHandler(this.DateTimePicker1_ValueChanged);
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Location = new System.Drawing.Point(110, 6);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(128, 27);
            this.textBox2.TabIndex = 2;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(351, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "ile";
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(454, 276);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(10, 23);
            this.button6.TabIndex = 9;
            this.button6.TabStop = false;
            this.button6.Text = "button6";
            this.button6.Visible = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(24, 331);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(111, 50);
            this.button1.TabIndex = 1;
            this.button1.Text = "Uygula";
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.comboBox1.Items.AddRange(new object[] {
            "Yeni",
            "Düzenle",
            "Görüntüle",
            "Sil"});
            this.comboBox1.Location = new System.Drawing.Point(24, 338);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(111, 28);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.Visible = false;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dataGrid1
            // 
            this.dataGrid1.DataMember = "";
            this.dataGrid1.DataSource = this.kasa_hrkt_tbl;
            this.dataGrid1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.dataGrid1.Location = new System.Drawing.Point(3, 42);
            this.dataGrid1.Name = "dataGrid1";
            this.dataGrid1.ReadOnly = true;
            this.dataGrid1.Size = new System.Drawing.Size(651, 287);
            this.dataGrid1.TabIndex = 6;
            this.dataGrid1.TableStyles.AddRange(new System.Windows.Forms.DataGridTableStyle[] {
            this.dataGridTableStyle1});
            this.dataGrid1.TabStop = false;
            // 
            // kasa_hrkt_tbl
            // 
            this.kasa_hrkt_tbl.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn1,
            this.dataColumn2,
            this.dataColumn3,
            this.dataColumn4,
            this.dataColumn8,
            this.dataColumn18});
            this.kasa_hrkt_tbl.TableName = "kasa_hrkt_tbl";
            // 
            // dataColumn1
            // 
            this.dataColumn1.ColumnName = "kasa_hrkt_id";
            // 
            // dataColumn2
            // 
            this.dataColumn2.ColumnName = "kasa_hrkt_tarih";
            // 
            // dataColumn3
            // 
            this.dataColumn3.ColumnName = "kasa_hrkt_islem_turu";
            // 
            // dataColumn4
            // 
            this.dataColumn4.ColumnName = "kasa_hrkt_tutar";
            // 
            // dataColumn8
            // 
            this.dataColumn8.ColumnName = "kasa_tnm_adi";
            // 
            // dataColumn18
            // 
            this.dataColumn18.ColumnName = "arg1";
            // 
            // dataGridTableStyle1
            // 
            this.dataGridTableStyle1.DataGrid = this.dataGrid1;
            this.dataGridTableStyle1.GridColumnStyles.AddRange(new System.Windows.Forms.DataGridColumnStyle[] {
            this.dataGridTextBoxColumn1,
            this.dataGridTextBoxColumn2,
            this.dataGridTextBoxColumn4,
            this.dataGridTextBoxColumn5,
            this.dataGridTextBoxColumn6});
            this.dataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText;
            this.dataGridTableStyle1.MappingName = "kasa_hrkt_tbl";
            // 
            // dataGridTextBoxColumn1
            // 
            this.dataGridTextBoxColumn1.Format = "";
            this.dataGridTextBoxColumn1.FormatInfo = null;
            this.dataGridTextBoxColumn1.MappingName = "kasa_hrkt_id";
            this.dataGridTextBoxColumn1.Width = 0;
            // 
            // dataGridTextBoxColumn2
            // 
            this.dataGridTextBoxColumn2.Format = "";
            this.dataGridTextBoxColumn2.FormatInfo = null;
            this.dataGridTextBoxColumn2.HeaderText = "Tarih";
            this.dataGridTextBoxColumn2.MappingName = "kasa_hrkt_tarih";
            this.dataGridTextBoxColumn2.Width = 120;
            // 
            // dataGridTextBoxColumn4
            // 
            this.dataGridTextBoxColumn4.Format = "";
            this.dataGridTextBoxColumn4.FormatInfo = null;
            this.dataGridTextBoxColumn4.HeaderText = "Kasa Adý";
            this.dataGridTextBoxColumn4.MappingName = "kasa_tnm_adi";
            this.dataGridTextBoxColumn4.Width = 170;
            // 
            // dataGridTextBoxColumn5
            // 
            this.dataGridTextBoxColumn5.Format = "#,##0.######";
            this.dataGridTextBoxColumn5.FormatInfo = null;
            this.dataGridTextBoxColumn5.HeaderText = "Tutar";
            this.dataGridTextBoxColumn5.MappingName = "kasa_hrkt_tutar";
            this.dataGridTextBoxColumn5.Width = 130;
            // 
            // dataGridTextBoxColumn6
            // 
            this.dataGridTextBoxColumn6.Format = "";
            this.dataGridTextBoxColumn6.FormatInfo = null;
            this.dataGridTextBoxColumn6.HeaderText = "Fiyat Birimi";
            this.dataGridTextBoxColumn6.MappingName = "arg1";
            this.dataGridTextBoxColumn6.Width = 120;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(244, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 24);
            this.label3.TabIndex = 5;
            this.label3.Text = "Tarih";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(11, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 24);
            this.label2.TabIndex = 4;
            this.label2.Text = "Kasa Adý";
            // 
            // tabSirketGider
            // 
            this.tabSirketGider.Controls.Add(this.cmbAyrinti);
            this.tabSirketGider.Controls.Add(this.button5);
            this.tabSirketGider.Controls.Add(this.button11);
            this.tabSirketGider.Controls.Add(this.button10);
            this.tabSirketGider.Controls.Add(this.button7);
            this.tabSirketGider.Controls.Add(this.button8);
            this.tabSirketGider.Controls.Add(this.comboBox5);
            this.tabSirketGider.Controls.Add(this.label12);
            this.tabSirketGider.Controls.Add(this.comboBox4);
            this.tabSirketGider.Controls.Add(this.label11);
            this.tabSirketGider.Controls.Add(this.textBox4);
            this.tabSirketGider.Controls.Add(this.label10);
            this.tabSirketGider.Controls.Add(this.paraText1);
            this.tabSirketGider.Controls.Add(this.comboBox3);
            this.tabSirketGider.Controls.Add(this.label8);
            this.tabSirketGider.Controls.Add(this.comboBox2);
            this.tabSirketGider.Controls.Add(this.label7);
            this.tabSirketGider.Controls.Add(this.DateTimePicker3);
            this.tabSirketGider.Controls.Add(this.label5);
            this.tabSirketGider.Controls.Add(this.DateTimePicker2);
            this.tabSirketGider.Controls.Add(this.label4);
            this.tabSirketGider.Controls.Add(this.btnGeriDon);
            this.tabSirketGider.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabSirketGider.Location = new System.Drawing.Point(4, 27);
            this.tabSirketGider.Name = "tabSirketGider";
            this.tabSirketGider.Size = new System.Drawing.Size(663, 401);
            this.tabSirketGider.TabIndex = 1;
            this.tabSirketGider.Text = "Þirket Giderleri";
            this.tabSirketGider.Click += new System.EventHandler(this.tabSirketGider_Click);
            // 
            // cmbAyrinti
            // 
            this.cmbAyrinti.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmbAyrinti.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAyrinti.FormattingEnabled = true;
            this.cmbAyrinti.Location = new System.Drawing.Point(383, 72);
            this.cmbAyrinti.Name = "cmbAyrinti";
            this.cmbAyrinti.Size = new System.Drawing.Size(233, 26);
            this.cmbAyrinti.TabIndex = 248;
            this.cmbAyrinti.Visible = false;
            // 
            // button5
            // 
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Location = new System.Drawing.Point(438, 355);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(10, 10);
            this.button5.TabIndex = 12;
            this.button5.Text = "Uygula";
            this.button5.Visible = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button11
            // 
            this.button11.BackColor = System.Drawing.Color.Gray;
            this.button11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button11.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button11.ForeColor = System.Drawing.Color.White;
            this.button11.Location = new System.Drawing.Point(226, 300);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(222, 65);
            this.button11.TabIndex = 181;
            this.button11.Text = "LÝSTEYE DÖN (F2)";
            this.button11.UseVisualStyleBackColor = false;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // button10
            // 
            this.button10.BackColor = System.Drawing.Color.Gray;
            this.button10.Enabled = false;
            this.button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button10.Font = new System.Drawing.Font("Verdana", 8F);
            this.button10.ForeColor = System.Drawing.Color.White;
            this.button10.Location = new System.Drawing.Point(454, 355);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(10, 10);
            this.button10.TabIndex = 180;
            this.button10.Text = "SÝL (F3)";
            this.button10.UseVisualStyleBackColor = false;
            this.button10.Visible = false;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.Gray;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button7.ForeColor = System.Drawing.Color.White;
            this.button7.Location = new System.Drawing.Point(454, 300);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(200, 65);
            this.button7.TabIndex = 178;
            this.button7.Text = "KAPAT (ESC)";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.Gray;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button8.ForeColor = System.Drawing.Color.White;
            this.button8.Location = new System.Drawing.Point(9, 300);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(205, 65);
            this.button8.TabIndex = 177;
            this.button8.Text = "KAYDET (F1)";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // comboBox5
            // 
            this.comboBox5.DataSource = this.kasa;
            this.comboBox5.DisplayMember = "kasa_tnm_adi";
            this.comboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox5.Location = new System.Drawing.Point(383, 104);
            this.comboBox5.Name = "comboBox5";
            this.comboBox5.Size = new System.Drawing.Size(194, 26);
            this.comboBox5.TabIndex = 5;
            this.comboBox5.ValueMember = "kasa_tnm_id";
            this.comboBox5.SelectedIndexChanged += new System.EventHandler(this.comboBox5_SelectedIndexChanged);
            // 
            // kasa
            // 
            this.kasa.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn7,
            this.dataColumn9,
            this.dataColumn5});
            this.kasa.TableName = "kasa";
            // 
            // dataColumn7
            // 
            this.dataColumn7.ColumnName = "kasa_tnm_id";
            // 
            // dataColumn9
            // 
            this.dataColumn9.ColumnName = "kasa_tnm_adi";
            // 
            // dataColumn5
            // 
            this.dataColumn5.ColumnName = "kasa_tnm_kodu";
            // 
            // label12
            // 
            this.label12.Location = new System.Drawing.Point(311, 104);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(80, 24);
            this.label12.TabIndex = 19;
            this.label12.Text = "Kasa Adý";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // comboBox4
            // 
            this.comboBox4.DataSource = this.kasa;
            this.comboBox4.DisplayMember = "kasa_tnm_kodu";
            this.comboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox4.Location = new System.Drawing.Point(120, 104);
            this.comboBox4.Name = "comboBox4";
            this.comboBox4.Size = new System.Drawing.Size(185, 26);
            this.comboBox4.TabIndex = 4;
            this.comboBox4.ValueMember = "kasa_tnm_id";
            this.comboBox4.SelectedIndexChanged += new System.EventHandler(this.comboBox4_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.Location = new System.Drawing.Point(16, 104);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(96, 24);
            this.label11.TabIndex = 16;
            this.label11.Text = "Kasa Kodu";
            // 
            // textBox4
            // 
            this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox4.Location = new System.Drawing.Point(118, 168);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(498, 126);
            this.textBox4.TabIndex = 10;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(16, 168);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 32);
            this.label10.TabIndex = 14;
            this.label10.Text = "Açýklama";
            // 
            // paraText1
            // 
            this.paraText1.ArkaRenk = System.Drawing.Color.White;
            this.paraText1.Cercevesi = System.Windows.Forms.BorderStyle.FixedSingle;
            this.paraText1.DecimalSay = 2;
            this.paraText1.Deger = "0";
            this.paraText1.Fontu = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.paraText1.Location = new System.Drawing.Point(120, 136);
            this.paraText1.MaxLength = 32767;
            this.paraText1.Name = "paraText1";
            this.paraText1.ReadOnly = false;
            this.paraText1.Size = new System.Drawing.Size(160, 21);
            this.paraText1.TabIndex = 7;
            this.paraText1.YazýRenk = System.Drawing.SystemColors.WindowText;
            // 
            // comboBox3
            // 
            this.comboBox3.DataSource = this.tutar;
            this.comboBox3.DisplayMember = "arg1";
            this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox3.Location = new System.Drawing.Point(298, 136);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(105, 26);
            this.comboBox3.TabIndex = 8;
            this.comboBox3.ValueMember = "tnm_alt_id";
            // 
            // tutar
            // 
            this.tutar.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn13,
            this.dataColumn14,
            this.dataColumn15});
            this.tutar.TableName = "tutar";
            // 
            // dataColumn13
            // 
            this.dataColumn13.ColumnName = "tnm_alt_id";
            // 
            // dataColumn14
            // 
            this.dataColumn14.ColumnName = "arg1";
            // 
            // dataColumn15
            // 
            this.dataColumn15.ColumnName = "tnm_alt_tanim_id";
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(16, 136);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 24);
            this.label8.TabIndex = 9;
            this.label8.Text = "Tutar";
            // 
            // comboBox2
            // 
            this.comboBox2.DataSource = this.ozelkod;
            this.comboBox2.DisplayMember = "arg1";
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.Location = new System.Drawing.Point(120, 72);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(257, 26);
            this.comboBox2.TabIndex = 2;
            this.comboBox2.ValueMember = "tnm_alt_id";
            this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // ozelkod
            // 
            this.ozelkod.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn10,
            this.dataColumn11,
            this.dataColumn12,
            this.dataColumn21});
            this.ozelkod.TableName = "ozelkod";
            // 
            // dataColumn10
            // 
            this.dataColumn10.ColumnName = "tnm_alt_id";
            // 
            // dataColumn11
            // 
            this.dataColumn11.ColumnName = "tnm_alt_tanim_id";
            // 
            // dataColumn12
            // 
            this.dataColumn12.ColumnName = "arg1";
            // 
            // dataColumn21
            // 
            this.dataColumn21.ColumnName = "tnm_alt_durum";
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(16, 72);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 24);
            this.label7.TabIndex = 6;
            this.label7.Text = "Özel Kod";
            // 
            // DateTimePicker3
            // 
            this.DateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.DateTimePicker3.Location = new System.Drawing.Point(120, 40);
            this.DateTimePicker3.Name = "DateTimePicker3";
            this.DateTimePicker3.Size = new System.Drawing.Size(144, 27);
            this.DateTimePicker3.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(16, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 24);
            this.label5.TabIndex = 3;
            this.label5.Text = "Saat";
            // 
            // DateTimePicker2
            // 
            this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DateTimePicker2.Location = new System.Drawing.Point(120, 8);
            this.DateTimePicker2.Name = "DateTimePicker2";
            this.DateTimePicker2.Size = new System.Drawing.Size(144, 27);
            this.DateTimePicker2.TabIndex = 0;
            this.DateTimePicker2.Value = new System.DateTime(2005, 2, 2, 0, 0, 0, 0);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(16, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 24);
            this.label4.TabIndex = 0;
            this.label4.Text = "Tarih";
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeriDon.Location = new System.Drawing.Point(226, 190);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(10, 24);
            this.btnGeriDon.TabIndex = 21;
            this.btnGeriDon.Text = "Geri Dön";
            this.btnGeriDon.Visible = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.comboBox6);
            this.panel2.Location = new System.Drawing.Point(455, 324);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(10, 10);
            this.panel2.TabIndex = 20;
            this.panel2.Visible = false;
            // 
            // comboBox6
            // 
            this.comboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox6.Items.AddRange(new object[] {
            "Yeni olarak Ekle",
            "Düzenlemeyi Kaydet",
            "Sil",
            "Listeye Dön"});
            this.comboBox6.Location = new System.Drawing.Point(8, 8);
            this.comboBox6.Name = "comboBox6";
            this.comboBox6.Size = new System.Drawing.Size(192, 26);
            this.comboBox6.TabIndex = 11;
            // 
            // kasa2
            // 
            this.kasa2.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn16,
            this.dataColumn17});
            this.kasa2.TableName = "kasa2";
            // 
            // dataColumn16
            // 
            this.dataColumn16.ColumnName = "kasa_tnm_id";
            // 
            // dataColumn17
            // 
            this.dataColumn17.ColumnName = "kasa_tnm_kodu";
            // 
            // mySqlCommand1
            // 
            this.mySqlCommand1.CommandTimeout = 0;
            this.mySqlCommand1.Connection = this.baglantiMuhasebe;
            // 
            // baglantiMuhasebe
            // 
            this.baglantiMuhasebe.ConnectionString = "server=localhost";
            this.baglantiMuhasebe.FireInfoMessageEventOnUserErrors = false;
            // 
            // mySqlDataAdapter1
            // 
            this.mySqlDataAdapter1.SelectCommand = this.mySqlCommand1;
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "NewDataSet";
            this.dataSet1.Locale = new System.Globalization.CultureInfo("tr-TR");
            this.dataSet1.Tables.AddRange(new System.Data.DataTable[] {
            this.kasa_hrkt_tbl,
            this.kasa,
            this.ozelkod,
            this.tutar,
            this.kasa2,
            this.ayrinti});
            // 
            // ayrinti
            // 
            this.ayrinti.Columns.AddRange(new System.Data.DataColumn[] {
            this.dataColumn6,
            this.dataColumn19,
            this.dataColumn20});
            this.ayrinti.TableName = "ayrinti";
            // 
            // dataColumn6
            // 
            this.dataColumn6.ColumnName = "tnm_alt_id";
            // 
            // dataColumn19
            // 
            this.dataColumn19.ColumnName = "tnm_alt_tnm_id";
            // 
            // dataColumn20
            // 
            this.dataColumn20.ColumnName = "arg1";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.sayfalarim);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(671, 410);
            this.panel1.TabIndex = 1;
            // 
            // frmSirketGider
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(9, 20);
            this.ClientSize = new System.Drawing.Size(671, 410);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSirketGider";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Þirket Giderleri";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSirketGider_FormClosing);
            this.Load += new System.EventHandler(this.frmSirketGider_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSirketGider_KeyDown);
            this.sayfalarim.ResumeLayout(false);
            this.tabArama.ResumeLayout(false);
            this.tabArama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kasa_hrkt_tbl)).EndInit();
            this.tabSirketGider.ResumeLayout(false);
            this.tabSirketGider.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kasa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tutar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ozelkod)).EndInit();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kasa2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ayrinti)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

		}
		#endregion

		private void frmSirketGider_Load(object sender, System.EventArgs e)
		{
			frmSirketGider frm=new frmSirketGider();
            //////////////////////////////////baglanti.cozunurluk(this,frm.ClientSize);ilkay(this,frm.ClientSize);ilkay
			frm.Dispose();
          //  Kutuphane.TumKontrolleriOtomatikCevir(this.Controls);
			baglantiMuhasebe.ConnectionString=baglanti.adres2();

			baglanti.ViewYukle(comboBox4);
			baglanti.ViewYukle(comboBox5);
			baglanti.ViewYukle(comboBox2);
			baglanti.ViewYukle(comboBox3);
			

			comboBox1.Text="Yeni";
			comboBox6.SelectedIndex=0;

			baglantiMuhasebe.Open();
			mySqlCommand1.CommandText="select * from kasa_hrkt_tbl,tbl_tanim_alt,kasa_tnm_tbl where tnm_alt_id=kasa_hrkt_fyt_brm_id and kasa_hrkt_kasa_tanim_id=kasa_tnm_id and kasa_hrkt_islem_turu='Þirket Gideri' order by kasa_hrkt_id desc";
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			kasa_hrkt_tbl.Clear();
			mySqlDataAdapter1.Fill(kasa_hrkt_tbl);
			baglantiMuhasebe.Close();

			baglantiMuhasebe.Open();
			mySqlCommand1.CommandText="Select * from tbl_tanim_alt where tnm_alt_tanim_id='11'";
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			mySqlDataAdapter1.Fill(tutar);

			DataRow satir;				
			satir=ozelkod.NewRow();
//			satir[0]="";
//			satir[1]="";
			ozelkod.Rows.Add(satir);

			mySqlCommand1.CommandText="Select * from tbl_tanim_alt where tnm_alt_tanim_id='32' and tnm_alt_durum='1'";
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			mySqlDataAdapter1.Fill(ozelkod);

			

		  /* mySqlCommand1.CommandText="Select * from kasa_hrkt_tbl";
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			mySqlDataAdapter1.Fill(kasa_hrkt_tbl);
			*/
			mySqlCommand1.CommandText="Select * from kasa_tnm_tbl";
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			mySqlDataAdapter1.Fill(kasa);

            mySqlCommand1.CommandText = "SELECT * FROM tbl_tanim_alt where tnm_alt_tanim_id='30'";
            mySqlDataAdapter1.SelectCommand = mySqlCommand1;
            //ozelKod.Clear();
            mySqlDataAdapter1.Fill(ayrinti);
            cmbAyrinti.DataSource = ayrinti;
            cmbAyrinti.DisplayMember = "arg1";
            cmbAyrinti.ValueMember = "tnm_alt_id";

//			mySqlCommand1.CommandText="Select * from kasa_tnm_tbl";
//			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
//			mySqlDataAdapter1.Fill(kasa);
			baglantiMuhasebe.Close();
		
		}

		private void button1_Click(object sender, System.EventArgs e)
		{
			if (comboBox1.Text=="Yeni")
			{
				panel2.Visible=false;
				btnGeriDon.Visible=false;
				DateTimePicker3.Enabled=true;
				DateTimePicker2.Enabled=true;
				comboBox2.Enabled=true;
				comboBox3.Enabled=true;
				comboBox4.Enabled=true;
				comboBox5.Enabled=true;
				textBox4.ReadOnly=false;
			
				textBox4.Text="";
				paraText1.ReadOnly=false;
				paraText1.Deger="0";
				DateTimePicker2.Value=DateTime.Now;
				DateTimePicker3.Value=DateTime.Now;

				baglanti.Filitre(comboBox4,"kasa_tnm_durum='1' or IsNull(kasa_tnm_id,'null')='null'");
				baglanti.Filitre(comboBox5,"kasa_tnm_durum='1' or IsNull(kasa_tnm_id,'null')='null'");
				baglanti.Filitre(comboBox2,"tnm_alt_durum='1' or IsNull(tnm_alt_id,'null')='null'");
				baglanti.Filitre(comboBox3,"tnm_alt_durum='1'");

				sayfalarim.SelectedTab=tabSirketGider;
			}
			if (comboBox1.Text=="Düzenle")
			{
				if(kasa_hrkt_tbl.Rows.Count>0)
				{
                    panel2.Visible = false;
					btnGeriDon.Visible=false;
					DateTimePicker3.Enabled=true;
					DateTimePicker2.Enabled=true;
					comboBox2.Enabled=true;
					comboBox3.Enabled=true;
					comboBox4.Enabled=true;
					comboBox5.Enabled=true;
					paraText1.ReadOnly=false;
					textBox4.ReadOnly=false;
					paraText1.Deger="0";
					textBox4.Text="";
               
                    
					sayfalarim.SelectedTab=tabSirketGider;
                    baglantiMuhasebe.Close();
					baglantiMuhasebe.Open();
					mySqlCommand1.CommandText="Select * from kasa_hrkt_tbl where kasa_hrkt_id='"+dataGrid1[dataGrid1.CurrentRowIndex,0].ToString()+"'";
					SqlDataReader myDr=mySqlCommand1.ExecuteReader();
					while (myDr.Read())
					{
                        //////string saat = myDr["kasa_hrkt_saat"].ToString();
                        DateTimePicker2.Value = Convert.ToDateTime(myDr["kasa_hrkt_tarih"].ToString());
                        DateTimePicker3.Text = myDr["kasa_hrkt_saat"].ToString();
						baglanti.Filitre(comboBox4,"kasa_tnm_durum='1' or kasa_tnm_id='"+myDr["kasa_hrkt_kasa_tanim_id"].ToString()+"' or IsNull(kasa_tnm_id,'null')='null'");
						baglanti.Filitre(comboBox5,"kasa_tnm_durum='1' or kasa_tnm_id='"+myDr["kasa_hrkt_kasa_tanim_id"].ToString()+"' or IsNull(kasa_tnm_id,'null')='null'");
						comboBox4.SelectedValue=myDr["kasa_hrkt_kasa_tanim_id"].ToString();
						baglanti.Filitre(comboBox3,"tnm_alt_durum='1' or tnm_alt_id='"+myDr["kasa_hrkt_fyt_brm_id"].ToString()+"'");
						comboBox3.SelectedValue=myDr["kasa_hrkt_fyt_brm_id"].ToString();
						
						baglanti.Filitre(comboBox2,"tnm_alt_durum='1' or tnm_alt_id='"+myDr["kasa_hrkt_islem_turu_id"].ToString()+"' or IsNull(tnm_alt_id,'null')='null'");

						if(myDr["kasa_hrkt_islem_turu_id"].ToString()=="0")
						{
							comboBox2.Text="";
						}
						else
						{
							comboBox2.SelectedValue=myDr["kasa_hrkt_islem_turu_id"].ToString();
						}
						textBox4.Text=myDr["kasa_hrkt_aciklama"].ToString();
                        paraText1.Deger = Convert.ToDouble(myDr["kasa_hrkt_tutar"]).ToString("###0.#####");
						comboBox5.SelectedValue=myDr["kasa_hrkt_kasa_tanim_id"].ToString();
					
					}
					baglantiMuhasebe.Close();
				}		
				else {MessageBox.Show(Dil.MetinCevir("SECILEN_KAYIT_YOKTUR."));}
			}
				
			if (comboBox1.Text=="Görüntüle")
			{
				if(kasa_hrkt_tbl.Rows.Count>0)
				{
					panel2.Visible=false;
					btnGeriDon.Visible=true;
					DateTimePicker3.Enabled=true;
					DateTimePicker2.Enabled=true;
					comboBox2.Enabled=true;
					comboBox3.Enabled=true;
					comboBox4.Enabled=true;
					comboBox5.Enabled=true;
					paraText1.ReadOnly=false;
					textBox4.ReadOnly=false;
					paraText1.Deger="0";
					textBox4.Text="";
					
                    cmbAyrinti.Enabled = false;
					sayfalarim.SelectedTab=tabSirketGider;
                    baglantiMuhasebe.Close();
                    baglantiMuhasebe.Open();
			
					mySqlCommand1.CommandText="Select * from kasa_hrkt_tbl where kasa_hrkt_id='"+dataGrid1[dataGrid1.CurrentRowIndex,0].ToString()+"'";
				
					SqlDataReader myDr=mySqlCommand1.ExecuteReader();
					while (myDr.Read())
					{
					
						DateTimePicker2.Value=Convert.ToDateTime(myDr["kasa_hrkt_tarih"].ToString());
						DateTimePicker3.Text=myDr["kasa_hrkt_saat"].ToString();
						baglanti.Filitre(comboBox4,"kasa_tnm_durum='1' or kasa_tnm_id='"+myDr["kasa_hrkt_kasa_tanim_id"].ToString()+"' or IsNull(kasa_tnm_id,'null')='null'");
						baglanti.Filitre(comboBox5,"kasa_tnm_durum='1' or kasa_tnm_id='"+myDr["kasa_hrkt_kasa_tanim_id"].ToString()+"' or IsNull(kasa_tnm_id,'null')='null'");
						comboBox4.SelectedValue=myDr["kasa_hrkt_kasa_tanim_id"].ToString();
						baglanti.Filitre(comboBox3,"tnm_alt_durum='1' or tnm_alt_id='"+myDr["kasa_hrkt_fyt_brm_id"].ToString()+"'");
						comboBox3.SelectedValue=myDr["kasa_hrkt_fyt_brm_id"].ToString();
						baglanti.Filitre(comboBox2,"tnm_alt_durum='1' or tnm_alt_id='"+myDr["kasa_hrkt_islem_turu_id"].ToString()+"' or IsNull(tnm_alt_id,'null')='null'");
						if(myDr["kasa_hrkt_islem_turu_id"].ToString()=="0")
						{
							comboBox2.Text="";
						}
						else
						{
							comboBox2.SelectedValue=myDr["kasa_hrkt_islem_turu_id"].ToString();
						}
						textBox4.Text=myDr["kasa_hrkt_aciklama"].ToString();
						paraText1.Deger=Convert.ToDouble(myDr["kasa_hrkt_tutar"]).ToString("###0.#####");
						comboBox5.SelectedValue=myDr["kasa_hrkt_kasa_tanim_id"].ToString();
					
					}
					baglantiMuhasebe.Close();
						
					DateTimePicker3.Enabled=false;
					DateTimePicker2.Enabled=false;
					comboBox2.Enabled=false;
					comboBox3.Enabled=false;
					comboBox4.Enabled=false;
					comboBox5.Enabled=false;
					paraText1.ReadOnly=true;
					textBox4.ReadOnly=true;
					
				}
				else {MessageBox.Show(Dil.MetinCevir("SECILEN_KAYIT_YOKTUR."));}
			
			}		
			if (comboBox1.Text=="Sil")
			{
				if(kasa_hrkt_tbl.Rows.Count>0)
				{
					DialogResult sonuc=MessageBox.Show(Dil.MetinCevir("Þirket giderini silmek istiyor musunuz?"),Dil.MetinCevir("UYARI"),MessageBoxButtons.YesNo,MessageBoxIcon.Question);
					if(sonuc==DialogResult.Yes)
					{
						baglantiMuhasebe.Open();
						mySqlCommand1.CommandText="DELETE from kasa_hrkt_tbl where kasa_hrkt_id='"+dataGrid1[dataGrid1.CurrentRowIndex,0].ToString()+"'";
						mySqlCommand1.ExecuteNonQuery();
						baglantiMuhasebe.Close();
						button6_Click(sender,e);
						MessageBox.Show(Dil.MetinCevir("SILME_ISLEMI_BASARILIDIR."),Dil.MetinCevir("BILGI"),MessageBoxButtons.OK,MessageBoxIcon.Information);
					}
					
				}
				else {MessageBox.Show(Dil.MetinCevir("SECILEN_KAYIT_YOKTUR."));}
				
			}	
			
		}	
		private void tabControl1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
		
		}

		private void textBox2_TextChanged(object sender, System.EventArgs e)
		{
		 button6_Click(sender,e);
		}

		private void button6_Click(object sender, System.EventArgs e)
		{
			baglantiMuhasebe.Open();
			mySqlCommand1.CommandText="select * from kasa_hrkt_tbl,tbl_tanim_alt,kasa_tnm_tbl where tnm_alt_id=kasa_hrkt_fyt_brm_id and kasa_hrkt_islem_turu='Þirket Gideri' and kasa_hrkt_tarih>='"+DateTimePicker1.Value.ToString("yyyy-MM-dd")+"' and kasa_hrkt_tarih<='"+DateTimePicker4.Value.ToString("yyyy-MM-dd")+"'and kasa_hrkt_kasa_tanim_id=kasa_tnm_id and kasa_tnm_adi like '"+textBox2.Text+"%' order by kasa_hrkt_id desc";
			baglantiMuhasebe.Close();
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			kasa_hrkt_tbl.Clear();
			mySqlDataAdapter1.Fill(kasa_hrkt_tbl);
		
		}
		
		private void button5_Click(object sender, System.EventArgs e)
		{
			if (comboBox6.SelectedIndex==0)
			{
				if(paraText1.Text=="" || paraText1.Text=="0")
				{
					MessageBox.Show(Dil.MetinCevir("Tutar girmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
					paraText1.Focus();
					return;
				}
				if(comboBox4.Text=="")
				{
					MessageBox.Show(Dil.MetinCevir("Kasa seçmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
					comboBox4.Focus();
					return;
				}
				if(comboBox3.Text=="")
				{
					MessageBox.Show(Dil.MetinCevir("Fiyat birimi seçmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
					comboBox3.Focus();
					return;
				}
				baglantiMuhasebe.Open();
				mySqlCommand1.CommandText="INSERT INTO kasa_hrkt_tbl(kasa_hrkt_kasa_tanim_id,kasa_hrkt_tarih,kasa_hrkt_saat,kasa_hrkt_tutar,kasa_hrkt_fyt_brm_id,kasa_hrkt_aciklama,kasa_hrkt_islem_turu,kasa_hrkt_islem_turu_id,kasa_hrkt_cari_id,kasa_hrkt_durum,kasa_hrkt_ayrinti_id) VALUES(@1,@2,@3,@4,@5,@6,@7,@8,@9,@10,@11)";
				mySqlCommand1.Parameters.Clear();
				mySqlCommand1.Parameters.Add("@1",SqlDbType.VarChar).Value=comboBox4.SelectedValue.ToString();
				mySqlCommand1.Parameters.Add("@2",SqlDbType.DateTime).Value=DateTimePicker2.Value.ToString("yyyy-MM-dd");
				mySqlCommand1.Parameters.Add("@3",SqlDbType.VarChar).Value=DateTimePicker3.Value.ToString("HH:mm:ss");
				mySqlCommand1.Parameters.Add("@4",SqlDbType.VarChar).Value=paraText1.Deger.Replace(",","");
				mySqlCommand1.Parameters.Add("@5",SqlDbType.VarChar).Value=comboBox3.SelectedValue.ToString();
				mySqlCommand1.Parameters.Add("@6",SqlDbType.VarChar).Value=textBox4.Text;
				mySqlCommand1.Parameters.Add("@7",SqlDbType.VarChar).Value="Þirket Gideri";
				if(comboBox2.Text!="")
				{
					mySqlCommand1.Parameters.Add("@8",SqlDbType.VarChar).Value=comboBox2.SelectedValue.ToString();
				}
				else
				{
					mySqlCommand1.Parameters.Add("@8",SqlDbType.VarChar).Value="0";
				}
				mySqlCommand1.Parameters.Add("@9",SqlDbType.VarChar).Value="0";
				mySqlCommand1.Parameters.Add("@10",SqlDbType.VarChar).Value="A";
                if (cmbAyrinti.Visible == true)
                {
                    mySqlCommand1.Parameters.Add("@11", SqlDbType.VarChar).Value = cmbAyrinti.SelectedValue;
                }
                else
                {
                    mySqlCommand1.Parameters.Add("@11", SqlDbType.VarChar).Value = "0";
                }
				mySqlCommand1.ExecuteNonQuery();
				baglantiMuhasebe.Close();
				MessageBox.Show(Dil.MetinCevir("Yeni kayýt yapýldý"),Dil.MetinCevir("BILGI"),MessageBoxButtons.OK,MessageBoxIcon.Information);
				
				sayfalarim.SelectedTab=tabArama;
				button6_Click(sender,e);
			}
			if (comboBox6.SelectedIndex==1)
			{
				if(paraText1.Text=="" || paraText1.Text=="0")
				{
					MessageBox.Show(Dil.MetinCevir("Tutar girmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
					paraText1.Focus();
					return;
				}
				if(comboBox4.Text=="")
				{
					MessageBox.Show(Dil.MetinCevir("Kasa seçmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
					comboBox4.Focus();
					return;
				}
				if(comboBox3.Text=="")
				{
					MessageBox.Show(Dil.MetinCevir("Fiyat birimi seçmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
					comboBox3.Focus();
					return;
				}
				baglantiMuhasebe.Open();
                mySqlCommand1.CommandText = "UPDATE kasa_hrkt_tbl SET  kasa_hrkt_kasa_tanim_id=@1, kasa_hrkt_tarih=@2, kasa_hrkt_saat=@3,kasa_hrkt_tutar=@4,kasa_hrkt_fyt_brm_id=@5,kasa_hrkt_aciklama=@6,kasa_hrkt_islem_turu_id=@7,kasa_hrkt_ayrinti_id=@8 where kasa_hrkt_id='" + dataGrid1[dataGrid1.CurrentRowIndex, 0].ToString() + "'";
				mySqlCommand1.Parameters.Clear();
				mySqlCommand1.Parameters.Add("@1",SqlDbType.VarChar).Value=comboBox4.SelectedValue.ToString();
				mySqlCommand1.Parameters.Add("@2",SqlDbType.DateTime).Value=DateTimePicker2.Value.ToString("yyyy-MM-dd");
				mySqlCommand1.Parameters.Add("@3",SqlDbType.VarChar).Value=DateTimePicker3.Value.ToString("HH:mm:ss");
				mySqlCommand1.Parameters.Add("@4",SqlDbType.VarChar).Value=paraText1.Deger.Replace(",","");
				mySqlCommand1.Parameters.Add("@5",SqlDbType.VarChar).Value=comboBox3.SelectedValue.ToString();
				mySqlCommand1.Parameters.Add("@6",SqlDbType.VarChar).Value=textBox4.Text;
				if(comboBox2.Text!="")
				{
					mySqlCommand1.Parameters.Add("@7",SqlDbType.VarChar).Value=comboBox2.SelectedValue.ToString();
				}
				else
				{
					mySqlCommand1.Parameters.Add("@7",SqlDbType.VarChar).Value="0";
				}
                if (cmbAyrinti.Visible == true)
                {
                    mySqlCommand1.Parameters.Add("@8", SqlDbType.VarChar).Value = cmbAyrinti.SelectedValue;
                }
                else
                {
                    mySqlCommand1.Parameters.Add("@8", SqlDbType.VarChar).Value = "0";
                }
				mySqlCommand1.ExecuteNonQuery();
				baglantiMuhasebe.Close();
				MessageBox.Show(Dil.MetinCevir("DUZENLEME_KAYDEDILDI."),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Information);
				sayfalarim.SelectedTab=tabArama;
				button6_Click(sender,e);
					
			}
			if (comboBox6.SelectedIndex==2)
			{
				DialogResult a;
				a=MessageBox.Show(Dil.MetinCevir("Þirket giderini silmek ister misiniz?"),Dil.MetinCevir("UYARI"),MessageBoxButtons.YesNo,MessageBoxIcon.Question);
				if (a==DialogResult.Yes)
				{
					try
					{
						baglantiMuhasebe.Open();
						mySqlCommand1.CommandText="DELETE from kasa_hrkt_tbl where kasa_hrkt_id='"+dataGrid1[dataGrid1.CurrentRowIndex,0].ToString()+"'";
						mySqlCommand1.ExecuteNonQuery();
						baglantiMuhasebe.Close();
                        MessageBox.Show(Dil.MetinCevir("SILME_ISLEMI_BASARILIDIR."),Dil.MetinCevir("BILGI"), MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					catch{}
					sayfalarim.SelectedTab=tabArama;
					button6_Click(sender,e);
				}		
			}			
			if (comboBox6.SelectedIndex==3)
			{
				if(comboBox1.Text=="Yeni")
				{
					DialogResult sonuc=MessageBox.Show(Dil.MetinCevir("Düzenlemeyi Kaydetmek Ýstiyor musunuz?"),Dil.MetinCevir("UYARI"),MessageBoxButtons.YesNo,MessageBoxIcon.Question);
					if(sonuc==DialogResult.Yes)
					{
						if(paraText1.Text=="" || paraText1.Text=="0")
						{
							MessageBox.Show(Dil.MetinCevir("Tutar girmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
							paraText1.Focus();
							return;
						}
						if(comboBox4.Text=="")
						{
							MessageBox.Show(Dil.MetinCevir("Kasa seçmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
							comboBox4.Focus();
							return;
						}
						if(comboBox3.Text=="")
						{
							MessageBox.Show(Dil.MetinCevir("Fiyat birimi seçmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
							comboBox3.Focus();
							return;
						}
						comboBox6.Text="Yeni Olarak Ekle";
						button5_Click(sender,e);
					}
				}
				else if(comboBox1.Text=="Düzenle")
				{
					DialogResult sonuc=MessageBox.Show(Dil.MetinCevir("DUZENLEMEYI_KAYDETMEK_ISTER_MISINIZ?"),Dil.MetinCevir("UYARI"),MessageBoxButtons.YesNo,MessageBoxIcon.Question);
					if(sonuc==DialogResult.Yes)
					{
						if(paraText1.Text=="" || paraText1.Text=="0")
						{
							MessageBox.Show(Dil.MetinCevir("Tutar girmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
							paraText1.Focus();
							return;
						}
						if(comboBox4.Text=="")
						{
							MessageBox.Show(Dil.MetinCevir("Kasa seçmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
							comboBox4.Focus();
							return;
						}
						if(comboBox3.Text=="")
						{
							MessageBox.Show(Dil.MetinCevir("Fiyat birimi seçmelisiniz"),Dil.MetinCevir("UYARI"),MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
							comboBox3.Focus();
							return;
						}
						comboBox6.Text="Düzenlemeyi Kaydet";
						button5_Click(sender,e);
					}
				}
				sayfalarim.SelectedTab=tabArama;
	
			}
		}

		private void comboBox1_SelectedIndexChanged(object sender, System.EventArgs e)
		{
		
		}

		private void button2_Click(object sender, System.EventArgs e)
		{
			baglantiMuhasebe.Close();
			frmDegerTanimlama.arg1 = 32;//Convert.ToInt32(textBox1.Text);
			//frmDegerTanimlama.arg2 = 0;//Convert.ToInt32(textBox2.Text);
			frmDegerTanimlama.tbl = ozelkod;//Convert.ToInt32(textBox2.Text);
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			frmDegerTanimlama.myadapte = mySqlDataAdapter1;//Convert.ToInt32(textBox2.Text);
			frmDegerTanimlama.zorunlu=false;
			mySqlCommand1.Parameters.Clear();
			mySqlCommand1.CommandText="SELECT * FROM tbl_tanim_alt where tnm_alt_tanim_id='32' and tnm_alt_durum='1'";
			frmDegerTanimlama.komut = mySqlCommand1;//Convert.ToInt32(textBox2.Text);

			frmDegerTanimlama gr = new frmDegerTanimlama();
			
			gr.ShowDialog();
			comboBox2.Text=frmDegerTanimlama.secim;
		}

		private void button4_Click(object sender, System.EventArgs e)
		{
		
			
			
			baglantiMuhasebe.Close();
			baglantiMuhasebe.Open();
			mySqlCommand1.CommandText="select * from kasa_tnm_tbl";
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			kasa.Clear();
			mySqlDataAdapter1.Fill(kasa);
			baglantiMuhasebe.Close();

			try
			{
				comboBox4.SelectedIndex=-1;
				comboBox5.SelectedIndex=-1;
				//MessageBox.Show(cmbCariKod.SelectedIndex.ToString());
				comboBox4.SelectedValue=kasa_id;
				comboBox5.SelectedValue=kasa_id;
				//MessageBox.Show(cmbCariKod.SelectedIndex.ToString());

			}
			catch
			{}
			
		}

		private void button3_Click(object sender, System.EventArgs e)
		{
			baglantiMuhasebe.Close();
			frmDegerTanimlama.arg1 = 11;//Convert.ToInt32(textBox1.Text);
			frmDegerTanimlama.arg2 = 0;//Convert.ToInt32(textBox2.Text);
			frmDegerTanimlama.tbl = tutar;//Convert.ToInt32(textBox2.Text);
			mySqlDataAdapter1.SelectCommand=mySqlCommand1;
			frmDegerTanimlama.myadapte = mySqlDataAdapter1;//Convert.ToInt32(textBox2.Text);
			frmDegerTanimlama.zorunlu=true;
			mySqlCommand1.Parameters.Clear();
			mySqlCommand1.CommandText="SELECT * FROM tbl_tanim_alt where tnm_alt_tanim_id='11'";
			frmDegerTanimlama.komut = mySqlCommand1;//Convert.ToInt32(textBox2.Text);

			frmDegerTanimlama gr = new frmDegerTanimlama();
			
			gr.ShowDialog();
			comboBox3.Text=frmDegerTanimlama.secim;
		}

		private void frmSirketGider_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
		{
			//////////////baglanti.enter(sender,e,this);ilkay
		}

		private void DateTimePicker1_ValueChanged(object sender, System.EventArgs e)
		{
			button6_Click(sender,e);
		}

		private void DateTimePicker4_ValueChanged(object sender, System.EventArgs e)
		{
			button6_Click(sender,e);
		}

		private void btnGeriDon_Click(object sender, System.EventArgs e)
		{
			sayfalarim.SelectedTab=tabArama;
		}

		private void comboBox4_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			comboBox5.SelectedValue=comboBox4.SelectedValue;
		}

		private void comboBox5_SelectedIndexChanged(object sender, System.EventArgs e)
		{
			comboBox4.SelectedValue=comboBox5.SelectedValue;
		}
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            #region arama tab için
            if ((keyData & Keys.KeyCode) == Keys.F1 && sayfalarim.SelectedTab == tabArama && btnYeni.Enabled == true)
            {
                btnYeni_Click(null, null);
                return true;
            }
            if ((keyData & Keys.KeyCode) == Keys.F2 && sayfalarim.SelectedTab == tabArama && btnDuzenle.Enabled == true)
            {
                btnDuzenle_Click(null, null);
                return true;
            }
            if ((keyData & Keys.KeyCode) == Keys.F3 && sayfalarim.SelectedTab == tabArama && btnGoruntule.Enabled == true)
            {
                btnGoruntule_Click(null, null);
                return true;
            }
            if ((keyData & Keys.KeyCode) == Keys.F4 && sayfalarim.SelectedTab == tabArama && btnSil.Enabled == true)
            {
                btnSil_Click(null, null);
                return true;
            }
            if ((keyData & Keys.KeyCode) == Keys.Escape && sayfalarim.SelectedTab == tabArama&& button9.Enabled==true)
            {
                button9_Click(null, null);
                return true;
            }
            //if ((keyData & Keys.KeyCode) == Keys.F6 && tabStoklar.SelectedTab == tabStokListe && btnAktar2.Visible == true)
            //{
            //    btnAktar2_Click(null, null);
            //    return true;
            //}
            //if ((keyData & Keys.KeyCode) == Keys.Escape && sayfalarim.SelectedTab == tabArama)
            //{
            //    button3_Click(null, null);
            //    return true;
            //}
            #endregion
            #region taným tab için

            if ((keyData & Keys.KeyCode) == Keys.F1 && sayfalarim.SelectedTab == tabSirketGider && button8.Enabled == true)
            {
                button8_Click(null, null);
                return true;
            }
            if ((keyData & Keys.KeyCode) == Keys.F2 && sayfalarim.SelectedTab == tabSirketGider && button11.Enabled == true)
            {
                button11_Click(null, null);
                return true;
            }
            if ((keyData & Keys.KeyCode) == Keys.Escape && sayfalarim.SelectedTab == tabSirketGider && button7.Enabled == true)
            {
                button7_Click(null, null);
                return true;
            }
            ////if ((keyData & Keys.KeyCode) == Keys.F6 && sayfalarim.SelectedTab == tabSirketGider && button11.Enabled == true)
            ////{
            ////    button11_Click(null, null);
            ////    return true;
            ////}
            ////if ((keyData & Keys.KeyCode) == Keys.F5 && sayfalarim.SelectedTab == tabSirketGider)
            ////{
            ////    //btnSuz_Click(null, null);
            ////    //return true;
            ////}
            #endregion
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void btnYeni_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "Yeni";
            button1_Click(sender, e);
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "Düzenle";
            button1_Click(sender, e);
        }

        private void btnGoruntule_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "Görüntüle";
            button1_Click(sender, e);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "Sil";
            button1_Click(sender, e);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            button5_Click(sender, e);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            comboBox6.Text = "Sil";
            button5_Click(sender, e);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            comboBox6.Text = "Listeye Dön";
            button5_Click(sender, e);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSirketGider_FormClosing(object sender, FormClosingEventArgs e)
        {
           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.Text.ToString() == Dil.MetinCevir("Kredi Kartý Ödemesi"))
            {
                try
                {
                    cmbAyrinti.Enabled = true;
                    cmbAyrinti.Visible = true;
                    ayrinti.Clear();
                    SqlConnection sqlconn = new SqlConnection();
                    sqlconn.ConnectionString = baglanti.adres2();
                    sqlconn.Open();
                    SqlCommand mycomm = new SqlCommand();
                    mycomm.Connection = sqlconn;
                    mycomm.CommandText = "SELECT * FROM tbl_tanim_alt where tnm_alt_tanim_id='29'";
                    SqlDataAdapter myadp3 = new SqlDataAdapter();
                    myadp3.SelectCommand = mycomm;
                    myadp3.Fill(ayrinti);
                    cmbAyrinti.DataSource = ayrinti;
                    cmbAyrinti.DisplayMember = "arg1";
                    cmbAyrinti.ValueMember = "tnm_alt_id";
                    sqlconn.Close();
                }
                catch { }
            }

            if (comboBox2.Text.ToString() == Dil.MetinCevir("Yemek Çeki Ödemesi"))
            {
                try
                {
                    cmbAyrinti.Enabled = true;
                    cmbAyrinti.Visible = true;
                    ayrinti.Clear();
                    SqlConnection sqlconn = new SqlConnection();
                    sqlconn.ConnectionString = baglanti.adres2();
                    sqlconn.Open();
                    SqlCommand mycomm = new SqlCommand();
                    mycomm.Connection = sqlconn;
                    mycomm.CommandText = "SELECT * FROM tbl_tanim_alt where tnm_alt_tanim_id='30'";
                    SqlDataAdapter myadp2 = new SqlDataAdapter();
                    myadp2.SelectCommand = mycomm;
                    //ozelKod.Clear();
                    myadp2.Fill(ayrinti);
                    cmbAyrinti.DataSource = ayrinti;
                    cmbAyrinti.DisplayMember = "arg1";
                    cmbAyrinti.ValueMember = "tnm_alt_id";
                    sqlconn.Close();
                }
                catch { }
            }
            if (comboBox2.Text.ToString() != Dil.MetinCevir("Kredi Kartý Ödemesi") && comboBox2.Text.ToString() != "Yemek Çeki Ödemesi")
            {
                cmbAyrinti.Enabled = false;
                cmbAyrinti.Visible = false;
            }
        

        }

        private void button4_Click_1(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void tabSirketGider_Click(object sender, EventArgs e)
        {

        }
	}
}
