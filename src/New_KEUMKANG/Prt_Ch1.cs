using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class Prt_Ch1 : PRT_Class
	{
		private Chukwon chukwon = new Chukwon();

		private Chukwonmun1 chukwonmun1 = new Chukwonmun1();

		private YGF1 ygf1 = new YGF1();

		private Main main = new Main();

		private DBControls dbc = new DBControls();

		public static string CHWcheck1 = "1";

		public static string CHWcheck2_Yg_Ck = "1";

		public static string CHWcheck3_Yg_Hnum = "0";

		public static string CHWcheck4_Dpy = "1";

		public static string CHWcheck5_Hs_Ck = "1";

		public static string CHWcheck6_Hs_Hnum = "0";

		public static string CHWcheck7_Hs_Hclass = "1";

		public static string CHWcheck8_Yg_Form = "1";

		public static string CHWcheck9_Yg_Dp_Ck1 = "1";

		public static string CHWcheck9_Yg_Dp_Ck2 = "1";

		public static string CHWcheck3_Yg_Htitle = "";

		public static string CHWcheck10_Bt_Form = "1";

		public static string CHWcheck10_Bt_Dan = "1";

		public static string CHWcheck10_Bt_Lb = "1";

		public static string CHWcheck10_Bt_Lb_Start = "1";

		public static string CHWcheck11_Pj_Sel = "1";

		public static string CHWcheck12_Yesujae_Hghj = "1";

		public static string YG_GIWONMOON = "";

		public static string CHW_GIDOMOON = "";

		public static string CHW_BTMESSAGE = "";

		public static string HBSNCD1 = "1";

		public static string CHWcheck_Bgck = "1";

		public static string CHWcheck_DongChamck = "1";

		public static string CHWcheck3_Yg_Hclass = "001";

		public static string SANAME = "";

		public static string SENAME = "";

		public static string HTITLE = "";

		public static string CHWcheck10_Bt_Lb_Start2 = "1";

		public static string CHWcheck14_SJYP = "1";

		private string qry2 = "";

		private string CHWcheck_ygyy = "";

		private string CHWcheck_hsyy = "";

		private int chwidx1;

		private int chwidx2;

		private int chwidx3;

		private int chwidx4;

		private int chwidx5;

		private int chwidx6;

		private int chwidx7;

		private int chwidx8;

		private int chwidx9_ck1;

		private int chwidx9_ck2;

		private int chwidx10_ck1;

		private int chwidx10_ck2;

		private int chwidx10_ck3;

		private int chwidx10_ck4;

		private int hbsncdidx1;

		private int chwcheck_bgck = 1;

		private int chwcheck_dongchamck = 1;

		private int chwidx10_ck4_2;

		private int chwidx14_sjyp;

		private string hclass = "";

		private string Hnum1 = "";

		private string YGHnum1 = "";

		public static int formclsd1 = 1;

		private IContainer components;

		private RadioButton radioButton1;

		private Label label1;

		private RadioButton radioButton2;

		private RadioButton radioButton3;

		private RadioButton radioButton4;

		private RadioButton radioButton5;

		private RadioButton radioButton6;

		private RadioButton radioButton7;

		private RadioButton radioButton8;

		private Button button1;

		private Button button2;

		private Panel panel1;

		private ComboBox comboBox2;

		private ComboBox comboBox1;

		private RadioButton radioButton10;

		private RadioButton radioButton9;

		private Label label2;

		private ComboBox comboBox3;

		private RadioButton radioButton11;

		private RadioButton radioButton12;

		private RadioButton radioButton13;

		private Panel panel2;

		private RadioButton radioButton14;

		private Label label3;

		private RadioButton radioButton17;

		private RadioButton radioButton16;

		private RadioButton radioButton15;

		private ComboBox comboBox6;

		private ComboBox comboBox5;

		private ComboBox comboBox4;

		private RadioButton radioButton19;

		private RadioButton radioButton18;

		private Label label4;

		private ComboBox comboBox7;

		private Panel panel3;

		private RadioButton radioButton20;

		private Panel panel4;

		private Label label5;

		private RadioButton radioButton21;

		private RadioButton radioButton23;

		private RadioButton radioButton22;

		private RadioButton radioButton29;

		private RadioButton radioButton28;

		private RadioButton radioButton27;

		private RadioButton radioButton26;

		private RadioButton radioButton25;

		private RadioButton radioButton24;

		private Panel panel5;

		private RadioButton radioButton31;

		private RadioButton radioButton30;

		private ComboBox comboBox10;

		private ComboBox comboBox9;

		private ComboBox comboBox8;

		private Panel panel6;

		private TextBox textBox1;

		private Label label6;

		private TextBox textBox2;

		private RadioButton radioButton32;

		private Label label8;

		private RadioButton radioButton34;

		private RadioButton radioButton33;

		private Panel panel7;

		private RadioButton radioButton36;

		private RadioButton radioButton35;

		private Label label9;

		private Panel panel8;

		private TextBox textBox3;

		private CheckBox checkBox3;

		private Panel panel9;

		private Label label10;

		private Label label11;

		private Panel panel10;

		private RadioButton radioButton39;

		private RadioButton radioButton38;

		private RadioButton radioButton37;

		private Panel panel11;

		private RadioButton outpLct2_18;

		private RadioButton outpLct2_16;

		private RadioButton outpLct2_14;

		private RadioButton outpLct2_17;

		private RadioButton outpLct2_15;

		private RadioButton outpLct2_13;

		private RadioButton outpLct2_12;

		private RadioButton outpLct2_10;

		private RadioButton outpLct2_8;

		private RadioButton outpLct2_11;

		private RadioButton outpLct2_9;

		private RadioButton outpLct2_7;

		private RadioButton outpLct2_6;

		private RadioButton outpLct2_4;

		private RadioButton outpLct2_2;

		private RadioButton outpLct2_5;

		private RadioButton outpLct2_3;

		private RadioButton outpLct2_1;

		private RadioButton radioButton58;

		private RadioButton radioButton59;

		private Panel panel12;

		private RadioButton radioButton60;

		private RadioButton radioButton61;

		private Label label12;

		private Button button71;

		private Button button6;

		private CheckBox checkBox4;

		private Panel panel13;

		private ComboBox comboBox11;

		private ComboBox comboBox12;

		private ComboBox comboBox13;

		private ComboBox comboBox14;

		private RadioButton radioButton63;

		private RadioButton radioButton64;

		private Label label13;

		private CheckBox checkBox5;

		private CheckBox checkBox6;

		private Panel panel14;

		private Label label14;

		private RadioButton radioButton68;

		private RadioButton radioButton66;

		private RadioButton radioButton67;

		private ComboBox comboBox15;

		private ComboBox comboBox16;

		private RadioButton radioButton69;

		private Panel panel15;

		private TextBox textBox4;

		private Label label7;

		private Panel panel16;

		private RadioButton radioButton71;

		private RadioButton radioButton70;

		private Panel panel17;

		private Label label16;

		private TextBox textBox5;

		private Label label17;

		private RadioButton radioButton72;

		private RadioButton radioButton73;

		private RadioButton radioButton74;

		private RadioButton radioButton75;

		private Label label15;

		private Panel panel18;

		private RadioButton rb_DPG1;

		private Panel panel19;

		private Label label18;

		private TextBox textBox6;

		private Label label19;

		private TextBox textBox7;

		private Label label21;

		private TextBox textBox8;

		private Label label20;

		private CheckBox checkBox1;

		private RadioButton radioButton76;

		private RadioButton radioButton77;

		private Panel panel32;

		private RadioButton outpLct3_27;

		private RadioButton outpLct3_26;

		private RadioButton outpLct3_25;

		private RadioButton outpLct3_24;

		private RadioButton outpLct3_23;

		private RadioButton outpLct3_22;

		private RadioButton outpLct3_21;

		private RadioButton outpLct3_20;

		private RadioButton outpLct3_19;

		private RadioButton outpLct3_18;

		private RadioButton outpLct3_17;

		private RadioButton outpLct3_16;

		private RadioButton outpLct3_15;

		private RadioButton outpLct3_14;

		private RadioButton outpLct3_13;

		private RadioButton outpLct3_12;

		private RadioButton outpLct3_11;

		private RadioButton outpLct3_10;

		private RadioButton outpLct3_9;

		private RadioButton outpLct3_8;

		private RadioButton outpLct3_7;

		private RadioButton outpLct3_6;

		private RadioButton outpLct3_5;

		private RadioButton outpLct3_4;

		private RadioButton outpLct3_3;

		private RadioButton outpLct3_2;

		private RadioButton outpLct3_1;

		private TextBox textBox9;

		private RadioButton rb_SJYP1;

		private ComboBox cbo_SJYP1;

		public Prt_Ch1()
		{
			InitializeComponent();
		}

		public Prt_Ch1(Chukwon _chukwon)
		{
			InitializeComponent();
			chukwon = _chukwon;
		}

		public Prt_Ch1(Chukwonmun1 _chukwonmun1)
		{
			InitializeComponent();
			chukwonmun1 = _chukwonmun1;
		}

		public Prt_Ch1(YGF1 _ygf1)
		{
			InitializeComponent();
			ygf1 = _ygf1;
		}

		public Prt_Ch1(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private bool NextFocus(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Return)
			{
				SelectNextControl((Control)sender, forward: true, tabStopOnly: true, nested: true, wrap: true);
				return true;
			}
			return false;
		}

		private void Prt_Ch1_Load(object sender, EventArgs e)
		{
			formclsd1 = 1;
			panel1.Location = new Point(260, 49);
			panel2.Location = new Point(260, 253);
			panel4.Location = new Point(260, 309);
			panel7.Location = new Point(260, 362);
			panel8.Location = new Point(260, 609);
			panel9.Location = new Point(499, 362);
			panel12.Location = new Point(260, 496);
			rb_DPG1.Location = new Point(31, 649);
			rb_SJYP1.Location = new Point(31, 679);
			cbo_SJYP1.Location = new Point(129, 678);
			panel32.Location = new Point(126, 46);
			comboBox1.Items.Clear();
			for (int i = 2006; i <= 2050; i++)
			{
				comboBox1.Items.Add(i.ToString());
			}
			comboBox1.Text = DateTime.Now.ToString("yyyy");
			comboBox2.Items.Clear();
			comboBox2.Items.AddRange(dbc.h_titles(hclass, comboBox1.Text));
			comboBox3.Items.Clear();
			comboBox3.Items.AddRange(dbc.h_nums(hclass, comboBox1.Text));
			if (comboBox2.Items.Count > 0)
			{
				comboBox2.SelectedIndex = 0;
			}
			comboBox5.Items.Clear();
			for (int j = 2006; j <= 2050; j++)
			{
				comboBox5.Items.Add(j.ToString());
			}
			comboBox5.Text = DateTime.Now.ToString("yyyy");
			comboBox4.Items.Clear();
			comboBox4.Items.AddRange(dbc.Hname());
			comboBox4.SelectedIndex = 0;
			comboBox14.Items.Clear();
			for (int k = 2006; k <= 2050; k++)
			{
				comboBox14.Items.Add(k.ToString());
			}
			comboBox14.Text = DateTime.Now.ToString("yyyy");
			comboBox13.Items.Clear();
			comboBox13.Items.AddRange(dbc.Hname());
			comboBox13.SelectedIndex = 0;
			try
			{
				comboBox6.Items.Clear();
				comboBox6.Items.AddRange(dbc.hyy_title(comboBox4.Text, comboBox5.Text));
				comboBox7.Items.Clear();
				comboBox7.Items.AddRange(dbc.h_nums(comboBox4.Text, comboBox5.Text));
				comboBox6.SelectedIndex = 0;
			}
			catch (Exception)
			{
				comboBox6.Text = "";
				comboBox7.Text = "";
			}
			try
			{
				comboBox12.Items.Clear();
				comboBox12.Items.AddRange(dbc.hyy_title(comboBox13.Text, comboBox14.Text));
				comboBox11.Items.Clear();
				comboBox11.Items.AddRange(dbc.h_nums(comboBox13.Text, comboBox14.Text));
				comboBox12.SelectedIndex = 0;
			}
			catch (Exception)
			{
				comboBox12.Text = "";
				comboBox11.Text = "";
			}
			comboBox8.Items.Clear();
			for (int l = 2006; l <= 2050; l++)
			{
				comboBox8.Items.Add(l.ToString());
			}
			comboBox8.Text = DateTime.Now.ToString("yyyy");
			comboBox9.Items.Clear();
			comboBox9.Items.AddRange(dbc.h_titles(hclass, comboBox8.Text));
			comboBox10.Items.Clear();
			comboBox10.Items.AddRange(dbc.h_nums(hclass, comboBox8.Text));
			if (comboBox9.Items.Count > 0)
			{
				comboBox9.SelectedIndex = 0;
			}
			qry2 = "";
			qry2 = "select chwcheck1, chwcheck2_yg_ck, chwcheck3_yg_hnum, CHWcheck_ygyy, chwcheck4_dpy , chwcheck5_hs_ck, chwcheck6_hs_hnum, CHWcheck_hsyy, chwcheck7_hs_hclass, chwcheck8_yg_form, chwcheck9_yg_dp_ck1, chwcheck9_yg_dp_ck2, chwcheck10_bt_form, chwcheck10_bt_dan, chwcheck10_bt_lb, chwcheck10_bt_lb_start, hbsncd1, chwcheck11_pj_sel, chwcheck_bgck, chwcheck_dongchamck, chwcheck3_yg_hclass, chwcheck12_yesujae_hghj, chwcheck10_bt_lb_start2, chwcheck14_sjyp from psetting";
			MySqlDataReader data = dbc.GetData(qry2);
			while (data.Read())
			{
				chwidx1 = Convert.ToInt32(data[0].ToString());
				chwidx2 = Convert.ToInt32(data[1].ToString());
				chwidx3 = Convert.ToInt32(data[2].ToString());
				chwidx4 = Convert.ToInt32(data[4].ToString());
				chwidx5 = Convert.ToInt32(data[5].ToString());
				chwidx6 = Convert.ToInt32(data[6].ToString());
				chwidx7 = Convert.ToInt32(data[8].ToString());
				chwidx8 = Convert.ToInt32(data[9].ToString());
				chwidx9_ck1 = Convert.ToInt32(data[10].ToString());
				chwidx9_ck2 = Convert.ToInt32(data[11].ToString());
				chwidx10_ck1 = Convert.ToInt32(data[12].ToString());
				chwidx10_ck2 = Convert.ToInt32(data[13].ToString());
				chwidx10_ck3 = Convert.ToInt32(data[14].ToString());
				chwidx10_ck4 = Convert.ToInt32(data[15].ToString());
				hbsncdidx1 = Convert.ToInt32(data[16].ToString());
				chwcheck_bgck = Convert.ToInt32(data[18].ToString());
				chwcheck_dongchamck = Convert.ToInt32(data[19].ToString());
				CHWcheck_ygyy = data[3].ToString();
				CHWcheck_hsyy = data[7].ToString();
				CHWcheck3_Yg_Hclass = data[20].ToString();
				CHWcheck12_Yesujae_Hghj = data[21].ToString();
				chwidx10_ck4_2 = Convert.ToInt32(data[22].ToString());
				chwidx14_sjyp = Convert.ToInt32(data[23].ToString());
			}
			data.Close();
			switch (chwidx1)
			{
			case 1:
				radioButton1.Checked = true;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 2:
				radioButton1.Checked = false;
				radioButton2.Checked = true;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 3:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = true;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 4:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = true;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 5:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = true;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 6:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = true;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 7:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = true;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 8:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = true;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 9:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = true;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 10:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = true;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 11:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = true;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 12:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = true;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 13:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = true;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 14:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = true;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 15:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = true;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 16:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = true;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 17:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = true;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				break;
			case 18:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = true;
				radioButton59.Checked = false;
				break;
			case 19:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = true;
				break;
			case 20:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				radioButton69.Checked = true;
				break;
			case 21:
				radioButton1.Checked = false;
				radioButton2.Checked = false;
				radioButton3.Checked = false;
				radioButton4.Checked = false;
				radioButton75.Checked = false;
				radioButton74.Checked = false;
				radioButton73.Checked = false;
				radioButton72.Checked = false;
				radioButton5.Checked = false;
				radioButton6.Checked = false;
				radioButton7.Checked = false;
				radioButton8.Checked = false;
				radioButton11.Checked = false;
				radioButton12.Checked = false;
				radioButton13.Checked = false;
				radioButton20.Checked = false;
				radioButton32.Checked = false;
				radioButton58.Checked = false;
				radioButton59.Checked = false;
				radioButton69.Checked = false;
				rb_DPG1.Checked = true;
				break;
			case 22:
				rb_SJYP1.Checked = true;
				break;
			}
			switch (chwidx2)
			{
			case 1:
				radioButton9.Checked = true;
				radioButton10.Checked = false;
				radioButton30.Checked = true;
				radioButton31.Checked = false;
				switch (CHWcheck3_Yg_Hclass)
				{
				case "001":
					comboBox15.SelectedIndex = 0;
					comboBox16.SelectedIndex = 0;
					break;
				case "003":
					comboBox15.SelectedIndex = 1;
					comboBox16.SelectedIndex = 1;
					break;
				case "004":
					comboBox15.SelectedIndex = 2;
					comboBox16.SelectedIndex = 2;
					break;
				}
				comboBox1.Text = CHWcheck_ygyy;
				comboBox3.Text = chwidx3.ToString();
				comboBox2.SelectedIndex = comboBox3.SelectedIndex;
				comboBox8.Text = CHWcheck_ygyy;
				comboBox10.Text = chwidx3.ToString();
				comboBox9.SelectedIndex = comboBox10.SelectedIndex;
				comboBox1.Visible = false;
				comboBox8.Visible = false;
				break;
			case 2:
				radioButton9.Checked = false;
				radioButton10.Checked = true;
				radioButton30.Checked = false;
				radioButton31.Checked = true;
				switch (CHWcheck3_Yg_Hclass)
				{
				case "001":
					comboBox15.SelectedIndex = 0;
					comboBox16.SelectedIndex = 0;
					break;
				case "003":
					comboBox15.SelectedIndex = 1;
					comboBox16.SelectedIndex = 1;
					break;
				case "004":
					comboBox15.SelectedIndex = 2;
					comboBox16.SelectedIndex = 2;
					break;
				}
				comboBox1.Text = CHWcheck_ygyy;
				comboBox3.Text = chwidx3.ToString();
				comboBox2.SelectedIndex = comboBox3.SelectedIndex;
				comboBox8.Text = CHWcheck_ygyy;
				comboBox10.Text = chwidx3.ToString();
				comboBox9.SelectedIndex = comboBox10.SelectedIndex;
				break;
			}
			switch (chwidx4)
			{
			case 1:
				radioButton14.Checked = true;
				radioButton15.Checked = false;
				radioButton16.Checked = false;
				radioButton17.Checked = false;
				break;
			case 2:
				radioButton14.Checked = false;
				radioButton15.Checked = true;
				radioButton16.Checked = false;
				radioButton17.Checked = false;
				break;
			case 3:
				radioButton14.Checked = false;
				radioButton15.Checked = false;
				radioButton16.Checked = true;
				radioButton17.Checked = false;
				break;
			case 4:
				radioButton14.Checked = false;
				radioButton15.Checked = false;
				radioButton16.Checked = false;
				radioButton17.Checked = true;
				break;
			}
			switch (chwidx5)
			{
			case 1:
				radioButton18.Checked = true;
				radioButton19.Checked = false;
				radioButton64.Checked = true;
				radioButton63.Checked = false;
				break;
			case 2:
				radioButton18.Checked = false;
				radioButton19.Checked = true;
				comboBox5.Text = CHWcheck_hsyy;
				comboBox7.Text = chwidx6.ToString();
				comboBox6.SelectedIndex = comboBox7.SelectedIndex;
				radioButton64.Checked = false;
				radioButton63.Checked = true;
				comboBox14.Text = CHWcheck_hsyy;
				comboBox11.Text = chwidx6.ToString();
				comboBox12.SelectedIndex = comboBox11.SelectedIndex;
				break;
			}
			switch (chwidx7)
			{
			case 1:
				comboBox4.SelectedIndex = 0;
				comboBox13.SelectedIndex = 0;
				break;
			case 2:
				comboBox4.SelectedIndex = 1;
				comboBox13.SelectedIndex = 1;
				break;
			case 3:
				comboBox4.SelectedIndex = 2;
				comboBox13.SelectedIndex = 2;
				break;
			case 4:
				comboBox4.SelectedIndex = 3;
				comboBox13.SelectedIndex = 3;
				break;
			case 5:
				comboBox4.SelectedIndex = 4;
				comboBox13.SelectedIndex = 4;
				break;
			}
			switch (chwidx8)
			{
			case 1:
				radioButton21.Checked = true;
				radioButton22.Checked = false;
				radioButton23.Checked = false;
				radioButton24.Checked = false;
				radioButton25.Checked = false;
				radioButton26.Checked = false;
				radioButton27.Checked = false;
				radioButton28.Checked = false;
				radioButton29.Checked = false;
				radioButton76.Checked = false;
				break;
			case 2:
				radioButton21.Checked = false;
				radioButton22.Checked = true;
				radioButton23.Checked = false;
				radioButton24.Checked = false;
				radioButton25.Checked = false;
				radioButton26.Checked = false;
				radioButton27.Checked = false;
				radioButton28.Checked = false;
				radioButton29.Checked = false;
				radioButton76.Checked = false;
				break;
			case 3:
				radioButton21.Checked = false;
				radioButton22.Checked = false;
				radioButton23.Checked = true;
				radioButton24.Checked = false;
				radioButton25.Checked = false;
				radioButton26.Checked = false;
				radioButton27.Checked = false;
				radioButton28.Checked = false;
				radioButton29.Checked = false;
				radioButton76.Checked = false;
				break;
			case 4:
				radioButton21.Checked = false;
				radioButton22.Checked = false;
				radioButton23.Checked = false;
				radioButton24.Checked = false;
				radioButton25.Checked = true;
				radioButton26.Checked = false;
				radioButton27.Checked = false;
				radioButton28.Checked = false;
				radioButton29.Checked = false;
				radioButton76.Checked = false;
				break;
			case 5:
				radioButton21.Checked = false;
				radioButton22.Checked = false;
				radioButton23.Checked = false;
				radioButton24.Checked = false;
				radioButton25.Checked = false;
				radioButton26.Checked = true;
				radioButton27.Checked = false;
				radioButton28.Checked = false;
				radioButton29.Checked = false;
				radioButton76.Checked = false;
				break;
			case 6:
				radioButton21.Checked = false;
				radioButton22.Checked = false;
				radioButton23.Checked = false;
				radioButton24.Checked = false;
				radioButton25.Checked = false;
				radioButton26.Checked = false;
				radioButton27.Checked = true;
				radioButton28.Checked = false;
				radioButton29.Checked = false;
				radioButton76.Checked = false;
				break;
			case 7:
				radioButton21.Checked = false;
				radioButton22.Checked = false;
				radioButton23.Checked = false;
				radioButton24.Checked = false;
				radioButton25.Checked = false;
				radioButton26.Checked = false;
				radioButton27.Checked = false;
				radioButton28.Checked = true;
				radioButton29.Checked = false;
				radioButton76.Checked = false;
				break;
			case 8:
				radioButton21.Checked = false;
				radioButton22.Checked = false;
				radioButton23.Checked = false;
				radioButton24.Checked = false;
				radioButton25.Checked = false;
				radioButton26.Checked = false;
				radioButton27.Checked = false;
				radioButton28.Checked = false;
				radioButton29.Checked = true;
				radioButton76.Checked = false;
				break;
			case 9:
				radioButton21.Checked = false;
				radioButton22.Checked = false;
				radioButton23.Checked = false;
				radioButton24.Checked = false;
				radioButton25.Checked = false;
				radioButton26.Checked = false;
				radioButton27.Checked = false;
				radioButton28.Checked = false;
				radioButton29.Checked = false;
				radioButton76.Checked = true;
				break;
			}
			switch (chwidx9_ck1)
			{
			case 1:
				radioButton68.Checked = false;
				break;
			case 2:
				radioButton68.Checked = true;
				break;
			}
			switch (chwidx9_ck2)
			{
			case 1:
				radioButton66.Checked = false;
				break;
			case 2:
				radioButton66.Checked = true;
				break;
			}
			switch (chwidx10_ck1)
			{
			case 1:
				radioButton34.Checked = true;
				break;
			case 2:
				radioButton33.Checked = true;
				break;
			case 3:
				radioButton35.Checked = true;
				break;
			case 4:
				radioButton36.Checked = true;
				break;
			}
			switch (chwidx10_ck2)
			{
			case 1:
				checkBox3.Checked = false;
				break;
			case 2:
				checkBox3.Checked = true;
				break;
			}
			switch (chwidx10_ck3)
			{
			case 1:
				radioButton37.Checked = true;
				panel32.Visible = false;
				panel11.Visible = true;
				break;
			case 2:
				radioButton38.Checked = true;
				panel32.Visible = false;
				panel11.Visible = true;
				break;
			case 3:
				radioButton39.Checked = true;
				panel32.Visible = false;
				panel11.Visible = true;
				break;
			case 4:
				radioButton77.Checked = true;
				panel11.Visible = false;
				panel32.Visible = true;
				break;
			}
			switch (chwidx10_ck4)
			{
			case 1:
				outpLct2_1.Checked = true;
				break;
			case 2:
				outpLct2_2.Checked = true;
				break;
			case 3:
				outpLct2_3.Checked = true;
				break;
			case 4:
				outpLct2_4.Checked = true;
				break;
			case 5:
				outpLct2_5.Checked = true;
				break;
			case 6:
				outpLct2_6.Checked = true;
				break;
			case 7:
				outpLct2_7.Checked = true;
				break;
			case 8:
				outpLct2_8.Checked = true;
				break;
			case 9:
				outpLct2_9.Checked = true;
				break;
			case 10:
				outpLct2_10.Checked = true;
				break;
			case 11:
				outpLct2_11.Checked = true;
				break;
			case 12:
				outpLct2_12.Checked = true;
				break;
			case 13:
				outpLct2_13.Checked = true;
				break;
			case 14:
				outpLct2_14.Checked = true;
				break;
			case 15:
				outpLct2_15.Checked = true;
				break;
			case 16:
				outpLct2_16.Checked = true;
				break;
			case 17:
				outpLct2_17.Checked = true;
				break;
			case 18:
				outpLct2_18.Checked = true;
				break;
			}
			switch (chwidx10_ck4_2)
			{
			case 1:
				outpLct3_1.Checked = true;
				break;
			case 2:
				outpLct3_2.Checked = true;
				break;
			case 3:
				outpLct3_3.Checked = true;
				break;
			case 4:
				outpLct3_4.Checked = true;
				break;
			case 5:
				outpLct3_5.Checked = true;
				break;
			case 6:
				outpLct3_6.Checked = true;
				break;
			case 7:
				outpLct3_7.Checked = true;
				break;
			case 8:
				outpLct3_8.Checked = true;
				break;
			case 9:
				outpLct3_9.Checked = true;
				break;
			case 10:
				outpLct3_10.Checked = true;
				break;
			case 11:
				outpLct3_11.Checked = true;
				break;
			case 12:
				outpLct3_12.Checked = true;
				break;
			case 13:
				outpLct3_13.Checked = true;
				break;
			case 14:
				outpLct3_14.Checked = true;
				break;
			case 15:
				outpLct3_15.Checked = true;
				break;
			case 16:
				outpLct3_16.Checked = true;
				break;
			case 17:
				outpLct3_17.Checked = true;
				break;
			case 18:
				outpLct3_18.Checked = true;
				break;
			case 19:
				outpLct3_19.Checked = true;
				break;
			case 20:
				outpLct3_20.Checked = true;
				break;
			case 21:
				outpLct3_21.Checked = true;
				break;
			case 22:
				outpLct3_22.Checked = true;
				break;
			case 23:
				outpLct3_23.Checked = true;
				break;
			case 24:
				outpLct3_24.Checked = true;
				break;
			case 25:
				outpLct3_25.Checked = true;
				break;
			case 26:
				outpLct3_26.Checked = true;
				break;
			case 27:
				outpLct3_27.Checked = true;
				break;
			}
			switch (hbsncdidx1)
			{
			case 1:
				radioButton61.Checked = true;
				break;
			case 2:
				radioButton60.Checked = true;
				break;
			}
			if (chwcheck_bgck == 1)
			{
				checkBox4.Checked = false;
			}
			else
			{
				checkBox4.Checked = true;
			}
			if (chwcheck_dongchamck == 1)
			{
				checkBox5.Checked = false;
				checkBox6.Checked = false;
			}
			else
			{
				checkBox5.Checked = true;
				checkBox6.Checked = true;
			}
			if (CHWcheck12_Yesujae_Hghj == "1")
			{
				radioButton70.Checked = true;
			}
			else
			{
				radioButton71.Checked = true;
			}
			if (radioButton70.Checked)
			{
				qry2 = "";
				qry2 = "select saname, sename from sdj_tb";
				data = dbc.GetData(qry2);
				while (data.Read())
				{
					textBox4.Text = data[0].ToString();
					textBox5.Text = data[1].ToString();
				}
				data.Close();
			}
			else
			{
				qry2 = "";
				qry2 = "select sahname, sehname from sdj_tb";
				data = dbc.GetData(qry2);
				while (data.Read())
				{
					textBox4.Text = data[0].ToString();
					textBox5.Text = data[1].ToString();
				}
				data.Close();
			}
			qry2 = "";
			qry2 = "select nalja_save from psetting";
			if (dbc.GetDataValue(qry2) == "1")
			{
				textBox6.Text = Main.SYJ_yy1;
				textBox7.Text = Main.SYJ_mm1;
				textBox8.Text = Main.SYJ_dd1;
				textBox9.Text = Main.SYJ_yun1;
				checkBox1.Checked = true;
			}
			else
			{
				textBox6.Text = (Convert.ToInt32(DateTime.Now.ToString("yyyy")) + 544).ToString();
				textBox7.Text = DateTime.Now.ToString("MM");
				textBox8.Text = DateTime.Now.ToString("dd");
				textBox9.Text = "";
				checkBox1.Checked = false;
			}
			switch (chwidx14_sjyp)
			{
			case 1:
				cbo_SJYP1.SelectedIndex = 0;
				break;
			case 2:
				cbo_SJYP1.SelectedIndex = 1;
				break;
			case 3:
				cbo_SJYP1.SelectedIndex = 2;
				break;
			}
		}

		private void Prt_Ch1_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (radioButton1.Checked)
			{
				CHWcheck1 = "1";
			}
			else if (radioButton2.Checked)
			{
				CHWcheck1 = "2";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton3.Checked)
			{
				CHWcheck1 = "3";
			}
			else if (radioButton4.Checked)
			{
				CHWcheck1 = "4";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton75.Checked)
			{
				CHWcheck1 = "5";
			}
			else if (radioButton74.Checked)
			{
				CHWcheck1 = "6";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton73.Checked)
			{
				CHWcheck1 = "7";
			}
			else if (radioButton72.Checked)
			{
				CHWcheck1 = "8";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton5.Checked)
			{
				CHWcheck1 = "9";
			}
			else if (radioButton6.Checked)
			{
				CHWcheck1 = "10";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton7.Checked)
			{
				CHWcheck1 = "11";
			}
			if (radioButton9.Checked)
			{
				CHWcheck2_Yg_Ck = "1";
			}
			else if (radioButton10.Checked)
			{
				CHWcheck2_Yg_Ck = "2";
			}
			if (radioButton11.Checked)
			{
				CHWcheck1 = "12";
			}
			else if (radioButton12.Checked)
			{
				CHWcheck1 = "13";
			}
			else if (radioButton13.Checked)
			{
				CHWcheck1 = "14";
			}
			if (radioButton14.Checked)
			{
				CHWcheck4_Dpy = "1";
			}
			else if (radioButton15.Checked)
			{
				CHWcheck4_Dpy = "2";
			}
			else if (radioButton16.Checked)
			{
				CHWcheck4_Dpy = "3";
			}
			else if (radioButton17.Checked)
			{
				CHWcheck4_Dpy = "4";
			}
			if (radioButton18.Checked)
			{
				CHWcheck5_Hs_Ck = "1";
			}
			else if (radioButton19.Checked)
			{
				CHWcheck5_Hs_Ck = "2";
				CHWcheck6_Hs_Hnum = comboBox7.Text;
				switch (comboBox4.SelectedIndex)
				{
				case 0:
					CHWcheck7_Hs_Hclass = "1";
					break;
				case 1:
					CHWcheck7_Hs_Hclass = "2";
					break;
				case 2:
					CHWcheck7_Hs_Hclass = "3";
					break;
				case 3:
					CHWcheck7_Hs_Hclass = "4";
					break;
				case 4:
					CHWcheck7_Hs_Hclass = "5";
					break;
				}
			}
			if (radioButton20.Checked)
			{
				CHWcheck1 = "15";
				if (radioButton30.Checked)
				{
					CHWcheck2_Yg_Ck = "1";
				}
				else if (radioButton31.Checked)
				{
					CHWcheck2_Yg_Ck = "2";
					CHWcheck3_Yg_Hnum = comboBox10.Text;
				}
			}
			if (radioButton21.Checked)
			{
				CHWcheck8_Yg_Form = "1";
			}
			else if (radioButton22.Checked)
			{
				CHWcheck8_Yg_Form = "2";
			}
			else if (radioButton23.Checked)
			{
				CHWcheck8_Yg_Form = "3";
			}
			else if (radioButton25.Checked)
			{
				CHWcheck8_Yg_Form = "4";
			}
			else if (radioButton26.Checked)
			{
				CHWcheck8_Yg_Form = "5";
			}
			else if (radioButton27.Checked)
			{
				CHWcheck8_Yg_Form = "6";
			}
			else if (radioButton28.Checked)
			{
				CHWcheck8_Yg_Form = "7";
			}
			else if (radioButton29.Checked)
			{
				CHWcheck8_Yg_Form = "8";
			}
			else if (radioButton76.Checked)
			{
				CHWcheck8_Yg_Form = "9";
			}
			if (radioButton68.Checked)
			{
				CHWcheck9_Yg_Dp_Ck1 = "2";
			}
			else
			{
				CHWcheck9_Yg_Dp_Ck1 = "1";
			}
			if (radioButton66.Checked)
			{
				CHWcheck9_Yg_Dp_Ck2 = "2";
			}
			else
			{
				CHWcheck9_Yg_Dp_Ck2 = "1";
			}
			if (radioButton32.Checked)
			{
				CHWcheck1 = "16";
			}
			if (radioButton34.Checked)
			{
				CHWcheck10_Bt_Form = "1";
			}
			else if (radioButton33.Checked)
			{
				CHWcheck10_Bt_Form = "2";
			}
			else if (radioButton35.Checked)
			{
				CHWcheck10_Bt_Form = "3";
			}
			else if (radioButton36.Checked)
			{
				CHWcheck10_Bt_Form = "4";
			}
			if (checkBox3.Checked)
			{
				CHWcheck10_Bt_Dan = "2";
			}
			else
			{
				CHWcheck10_Bt_Dan = "1";
			}
			if (radioButton37.Checked)
			{
				CHWcheck10_Bt_Lb = "1";
			}
			else if (radioButton38.Checked)
			{
				CHWcheck10_Bt_Lb = "2";
			}
			else if (radioButton39.Checked)
			{
				CHWcheck10_Bt_Lb = "3";
			}
			else if (radioButton77.Checked)
			{
				CHWcheck10_Bt_Lb = "4";
			}
			if (outpLct2_1.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "1";
			}
			else if (outpLct2_2.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "2";
			}
			else if (outpLct2_3.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "3";
			}
			else if (outpLct2_4.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "4";
			}
			else if (outpLct2_5.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "5";
			}
			else if (outpLct2_6.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "6";
			}
			else if (outpLct2_7.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "7";
			}
			else if (outpLct2_8.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "8";
			}
			else if (outpLct2_9.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "9";
			}
			else if (outpLct2_10.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "10";
			}
			else if (outpLct2_11.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "11";
			}
			else if (outpLct2_12.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "12";
			}
			else if (outpLct2_13.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "13";
			}
			else if (outpLct2_14.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "14";
			}
			else if (outpLct2_15.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "15";
			}
			else if (outpLct2_16.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "16";
			}
			else if (outpLct2_17.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "17";
			}
			else if (outpLct2_18.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "18";
			}
			if (outpLct3_1.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "1";
			}
			else if (outpLct3_2.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "2";
			}
			else if (outpLct3_3.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "3";
			}
			else if (outpLct3_4.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "4";
			}
			else if (outpLct3_5.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "5";
			}
			else if (outpLct3_6.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "6";
			}
			else if (outpLct3_7.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "7";
			}
			else if (outpLct3_8.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "8";
			}
			else if (outpLct3_9.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "9";
			}
			else if (outpLct3_10.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "10";
			}
			else if (outpLct3_11.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "11";
			}
			else if (outpLct3_12.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "12";
			}
			else if (outpLct3_13.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "13";
			}
			else if (outpLct3_14.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "14";
			}
			else if (outpLct3_15.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "15";
			}
			else if (outpLct3_16.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "16";
			}
			else if (outpLct3_17.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "17";
			}
			else if (outpLct3_18.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "18";
			}
			else if (outpLct3_19.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "19";
			}
			else if (outpLct3_20.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "20";
			}
			else if (outpLct3_21.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "21";
			}
			else if (outpLct3_22.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "22";
			}
			else if (outpLct3_23.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "23";
			}
			else if (outpLct3_24.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "24";
			}
			else if (outpLct3_25.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "25";
			}
			else if (outpLct3_26.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "26";
			}
			else if (outpLct3_27.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "27";
			}
			if (radioButton8.Checked)
			{
				CHWcheck1 = "17";
			}
			if (radioButton58.Checked)
			{
				CHWcheck1 = "18";
			}
			if (radioButton59.Checked)
			{
				CHWcheck1 = "19";
			}
			if (radioButton69.Checked)
			{
				CHWcheck1 = "20";
			}
			if (rb_DPG1.Checked)
			{
				CHWcheck1 = "21";
			}
			if (radioButton61.Checked)
			{
				HBSNCD1 = "1";
			}
			else
			{
				HBSNCD1 = "2";
			}
			if (CHWcheck3_Yg_Hnum == "")
			{
				CHWcheck3_Yg_Hnum = "0";
			}
			if (CHWcheck6_Hs_Hnum == "")
			{
				CHWcheck6_Hs_Hnum = "0";
			}
			if (checkBox4.Checked)
			{
				CHWcheck_Bgck = "2";
			}
			else
			{
				CHWcheck_Bgck = "1";
			}
			if (checkBox5.Checked)
			{
				CHWcheck_DongChamck = "2";
			}
			else
			{
				CHWcheck_DongChamck = "1";
			}
			if (radioButton70.Checked)
			{
				CHWcheck12_Yesujae_Hghj = "1";
			}
			else
			{
				CHWcheck12_Yesujae_Hghj = "2";
			}
			if (rb_SJYP1.Checked)
			{
				CHWcheck1 = "22";
			}
			switch (cbo_SJYP1.SelectedIndex)
			{
			case 0:
				CHWcheck14_SJYP = "1";
				break;
			case 1:
				CHWcheck14_SJYP = "2";
				break;
			case 2:
				CHWcheck14_SJYP = "3";
				break;
			}
			YGHnum1 = comboBox3.Text;
			Hnum1 = comboBox7.Text;
			if (YGHnum1 == "")
			{
				YGHnum1 = "0";
			}
			if (Hnum1 == "")
			{
				Hnum1 = "0";
			}
			CHWcheck3_Yg_Hnum = YGHnum1;
			CHWcheck6_Hs_Hnum = Hnum1;
			HTITLE = comboBox6.Text;
			qry2 = "";
			qry2 = "update psetting set chwcheck1 = '" + CHWcheck1 + "', chwcheck2_yg_ck = '" + CHWcheck2_Yg_Ck + "', chwcheck3_yg_hnum = '" + YGHnum1 + "', chwcheck3_yg_htitle = '" + comboBox2.Text + "', CHWcheck_ygyy = '" + comboBox1.Text + "', chwcheck4_dpy = '" + CHWcheck4_Dpy + "', chwcheck5_hs_ck = '" + CHWcheck5_Hs_Ck + "', chwcheck6_hs_hnum = '" + Hnum1 + "', CHWcheck_hsyy = '" + comboBox5.Text + "', chwcheck7_hs_hclass = '" + CHWcheck7_Hs_Hclass + "', chwcheck8_yg_form = '" + CHWcheck8_Yg_Form + "', chwcheck9_yg_dp_ck1 = '" + CHWcheck9_Yg_Dp_Ck1 + "', chwcheck9_yg_dp_ck2 = '" + CHWcheck9_Yg_Dp_Ck2 + "', chwcheck10_bt_form = '" + CHWcheck10_Bt_Form + "', chwcheck10_bt_dan = '" + CHWcheck10_Bt_Dan + "', chwcheck10_bt_lb = '" + CHWcheck10_Bt_Lb + "', chwcheck10_bt_lb_start = '" + CHWcheck10_Bt_Lb_Start + "', hbsncd1 = '" + HBSNCD1 + "', chwcheck_bgck = '" + CHWcheck_Bgck + "', chwcheck_dongchamck = '" + CHWcheck_DongChamck + "', chwcheck3_yg_hclass = '" + CHWcheck3_Yg_Hclass + "', chwcheck12_yesujae_hghj = '" + CHWcheck12_Yesujae_Hghj + "', chwcheck10_bt_lb_start2 = '" + CHWcheck10_Bt_Lb_Start2 + "', chwcheck14_sjyp = '" + CHWcheck14_SJYP + "'";
			dbc.DataUpdate(qry2);
			if (Chukwonmun1.frmChild9)
			{
				chukwonmun1.comboBox2.SelectedIndex = Convert.ToInt32(CHWcheck1) - 1;
				Chukwonmun1.frmChild9 = false;
			}
			if (YGF1.frmChild9)
			{
				ygf1.comboBox2.SelectedIndex = Convert.ToInt32(CHWcheck1) - 1;
				YGF1.frmChild9 = false;
			}
			if (Main.frmChild1)
			{
				main.main_chukwonmun_comboBox1.SelectedIndex = Convert.ToInt32(CHWcheck1) - 1;
				Main.frmChild1 = false;
			}
			YG_GIWONMOON = textBox1.Text;
			CHW_GIDOMOON = textBox2.Text;
			CHW_BTMESSAGE = textBox3.Text;
			SANAME = textBox4.Text;
			SENAME = textBox5.Text;
			if (radioButton70.Checked)
			{
				qry2 = "";
				qry2 = "update sdj_tb set saname = '" + SANAME + "', sename = '" + SENAME + "'";
				dbc.DataUpdate(qry2);
			}
			else
			{
				qry2 = "";
				qry2 = "update sdj_tb set sahname = '" + SANAME + "', sehname = '" + SENAME + "'";
				dbc.DataUpdate(qry2);
			}
			if (checkBox1.Checked)
			{
				Main.SYJ_yy1 = Strings.Trim(textBox6.Text);
				Main.SYJ_mm1 = Strings.Trim(textBox7.Text).PadLeft(2, '0');
				Main.SYJ_dd1 = Strings.Trim(textBox8.Text).PadLeft(2, '0');
				Main.SYJ_yun1 = textBox9.Text;
			}
			else
			{
				Main.SYJ_yy1 = (Convert.ToInt32(DateTime.Now.ToString("yyyy")) + 544).ToString();
				Main.SYJ_mm1 = DateTime.Now.ToString("MM");
				Main.SYJ_dd1 = DateTime.Now.ToString("dd");
				Main.SYJ_yun1 = "";
			}
			if (CHW_BTMESSAGE != "")
			{
				CHW_BTMESSAGE = "[" + CHW_BTMESSAGE + "]";
			}
			CHW_GIDOMOON = "";
		}

		private void radioButton59_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton59.Checked)
			{
				panel13.Location = new Point(260, 310);
				panel13.Visible = true;
				panel12.Visible = true;
			}
			else
			{
				panel13.Visible = false;
				panel12.Visible = false;
			}
		}

		private void button71_Click(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				CHWcheck1 = "1";
			}
			else if (radioButton2.Checked)
			{
				CHWcheck1 = "2";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton3.Checked)
			{
				CHWcheck1 = "3";
			}
			else if (radioButton4.Checked)
			{
				CHWcheck1 = "4";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton75.Checked)
			{
				CHWcheck1 = "5";
			}
			else if (radioButton74.Checked)
			{
				CHWcheck1 = "6";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton73.Checked)
			{
				CHWcheck1 = "7";
			}
			else if (radioButton72.Checked)
			{
				CHWcheck1 = "8";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton5.Checked)
			{
				CHWcheck1 = "9";
			}
			else if (radioButton6.Checked)
			{
				CHWcheck1 = "10";
				CHWcheck3_Yg_Hnum = comboBox3.Text;
			}
			else if (radioButton7.Checked)
			{
				CHWcheck1 = "11";
			}
			if (radioButton9.Checked)
			{
				CHWcheck2_Yg_Ck = "1";
			}
			else if (radioButton10.Checked)
			{
				CHWcheck2_Yg_Ck = "2";
			}
			if (radioButton11.Checked)
			{
				CHWcheck1 = "12";
			}
			else if (radioButton12.Checked)
			{
				CHWcheck1 = "13";
			}
			else if (radioButton13.Checked)
			{
				CHWcheck1 = "14";
			}
			if (radioButton14.Checked)
			{
				CHWcheck4_Dpy = "1";
			}
			else if (radioButton15.Checked)
			{
				CHWcheck4_Dpy = "2";
			}
			else if (radioButton16.Checked)
			{
				CHWcheck4_Dpy = "3";
			}
			else if (radioButton17.Checked)
			{
				CHWcheck4_Dpy = "4";
			}
			if (radioButton18.Checked)
			{
				CHWcheck5_Hs_Ck = "1";
			}
			else if (radioButton19.Checked)
			{
				CHWcheck5_Hs_Ck = "2";
				CHWcheck6_Hs_Hnum = comboBox7.Text;
				switch (comboBox4.SelectedIndex)
				{
				case 0:
					CHWcheck7_Hs_Hclass = "1";
					break;
				case 1:
					CHWcheck7_Hs_Hclass = "2";
					break;
				case 2:
					CHWcheck7_Hs_Hclass = "3";
					break;
				case 3:
					CHWcheck7_Hs_Hclass = "4";
					break;
				case 4:
					CHWcheck7_Hs_Hclass = "5";
					break;
				}
			}
			if (radioButton20.Checked)
			{
				CHWcheck1 = "15";
				if (radioButton30.Checked)
				{
					CHWcheck2_Yg_Ck = "1";
				}
				else if (radioButton31.Checked)
				{
					CHWcheck2_Yg_Ck = "2";
					CHWcheck3_Yg_Hnum = comboBox10.Text;
				}
			}
			if (radioButton21.Checked)
			{
				CHWcheck8_Yg_Form = "1";
			}
			else if (radioButton22.Checked)
			{
				CHWcheck8_Yg_Form = "2";
			}
			else if (radioButton23.Checked)
			{
				CHWcheck8_Yg_Form = "3";
			}
			else if (radioButton25.Checked)
			{
				CHWcheck8_Yg_Form = "4";
			}
			else if (radioButton26.Checked)
			{
				CHWcheck8_Yg_Form = "5";
			}
			else if (radioButton27.Checked)
			{
				CHWcheck8_Yg_Form = "6";
			}
			else if (radioButton28.Checked)
			{
				CHWcheck8_Yg_Form = "7";
			}
			else if (radioButton29.Checked)
			{
				CHWcheck8_Yg_Form = "8";
			}
			else if (radioButton76.Checked)
			{
				CHWcheck8_Yg_Form = "9";
			}
			if (radioButton68.Checked)
			{
				CHWcheck9_Yg_Dp_Ck1 = "2";
			}
			else
			{
				CHWcheck9_Yg_Dp_Ck1 = "1";
			}
			if (radioButton66.Checked)
			{
				CHWcheck9_Yg_Dp_Ck2 = "2";
			}
			else
			{
				CHWcheck9_Yg_Dp_Ck2 = "1";
			}
			if (radioButton32.Checked)
			{
				CHWcheck1 = "16";
			}
			if (radioButton34.Checked)
			{
				CHWcheck10_Bt_Form = "1";
			}
			else if (radioButton33.Checked)
			{
				CHWcheck10_Bt_Form = "2";
			}
			else if (radioButton35.Checked)
			{
				CHWcheck10_Bt_Form = "3";
			}
			else if (radioButton36.Checked)
			{
				CHWcheck10_Bt_Form = "4";
			}
			if (checkBox3.Checked)
			{
				CHWcheck10_Bt_Dan = "2";
			}
			else
			{
				CHWcheck10_Bt_Dan = "1";
			}
			if (radioButton37.Checked)
			{
				CHWcheck10_Bt_Lb = "1";
			}
			else if (radioButton38.Checked)
			{
				CHWcheck10_Bt_Lb = "2";
			}
			else if (radioButton39.Checked)
			{
				CHWcheck10_Bt_Lb = "3";
			}
			else if (radioButton77.Checked)
			{
				CHWcheck10_Bt_Lb = "4";
			}
			if (outpLct2_1.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "1";
			}
			else if (outpLct2_2.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "2";
			}
			else if (outpLct2_3.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "3";
			}
			else if (outpLct2_4.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "4";
			}
			else if (outpLct2_5.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "5";
			}
			else if (outpLct2_6.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "6";
			}
			else if (outpLct2_7.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "7";
			}
			else if (outpLct2_8.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "8";
			}
			else if (outpLct2_9.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "9";
			}
			else if (outpLct2_10.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "10";
			}
			else if (outpLct2_11.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "11";
			}
			else if (outpLct2_12.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "12";
			}
			else if (outpLct2_13.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "13";
			}
			else if (outpLct2_14.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "14";
			}
			else if (outpLct2_15.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "15";
			}
			else if (outpLct2_16.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "16";
			}
			else if (outpLct2_17.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "17";
			}
			else if (outpLct2_18.Checked)
			{
				CHWcheck10_Bt_Lb_Start = "18";
			}
			if (outpLct3_1.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "1";
			}
			else if (outpLct3_2.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "2";
			}
			else if (outpLct3_3.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "3";
			}
			else if (outpLct3_4.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "4";
			}
			else if (outpLct3_5.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "5";
			}
			else if (outpLct3_6.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "6";
			}
			else if (outpLct3_7.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "7";
			}
			else if (outpLct3_8.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "8";
			}
			else if (outpLct3_9.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "9";
			}
			else if (outpLct3_10.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "10";
			}
			else if (outpLct3_11.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "11";
			}
			else if (outpLct3_12.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "12";
			}
			else if (outpLct3_13.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "13";
			}
			else if (outpLct3_14.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "14";
			}
			else if (outpLct3_15.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "15";
			}
			else if (outpLct3_16.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "16";
			}
			else if (outpLct3_17.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "17";
			}
			else if (outpLct3_18.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "18";
			}
			else if (outpLct3_19.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "19";
			}
			else if (outpLct3_20.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "20";
			}
			else if (outpLct3_21.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "21";
			}
			else if (outpLct3_22.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "22";
			}
			else if (outpLct3_23.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "23";
			}
			else if (outpLct3_24.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "24";
			}
			else if (outpLct3_25.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "25";
			}
			else if (outpLct3_26.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "26";
			}
			else if (outpLct3_27.Checked)
			{
				CHWcheck10_Bt_Lb_Start2 = "27";
			}
			if (radioButton8.Checked)
			{
				CHWcheck1 = "17";
			}
			if (radioButton58.Checked)
			{
				CHWcheck1 = "18";
			}
			if (radioButton59.Checked)
			{
				CHWcheck1 = "19";
			}
			if (radioButton69.Checked)
			{
				CHWcheck1 = "20";
			}
			if (rb_DPG1.Checked)
			{
				CHWcheck1 = "21";
			}
			if (radioButton61.Checked)
			{
				HBSNCD1 = "1";
			}
			else
			{
				HBSNCD1 = "2";
			}
			if (CHWcheck3_Yg_Hnum == "")
			{
				CHWcheck3_Yg_Hnum = "0";
			}
			if (CHWcheck6_Hs_Hnum == "")
			{
				CHWcheck6_Hs_Hnum = "0";
			}
			if (checkBox4.Checked)
			{
				CHWcheck_Bgck = "2";
			}
			else
			{
				CHWcheck_Bgck = "1";
			}
			if (checkBox5.Checked)
			{
				CHWcheck_DongChamck = "2";
			}
			else
			{
				CHWcheck_DongChamck = "1";
			}
			if (radioButton70.Checked)
			{
				CHWcheck12_Yesujae_Hghj = "1";
			}
			else
			{
				CHWcheck12_Yesujae_Hghj = "2";
			}
			if (rb_SJYP1.Checked)
			{
				CHWcheck1 = "22";
			}
			switch (cbo_SJYP1.SelectedIndex)
			{
			case 0:
				CHWcheck14_SJYP = "1";
				break;
			case 1:
				CHWcheck14_SJYP = "2";
				break;
			case 2:
				CHWcheck14_SJYP = "3";
				break;
			}
			YGHnum1 = comboBox3.Text;
			Hnum1 = comboBox7.Text;
			if (YGHnum1 == "")
			{
				YGHnum1 = "0";
			}
			if (Hnum1 == "")
			{
				Hnum1 = "0";
			}
			CHWcheck3_Yg_Hnum = YGHnum1;
			CHWcheck6_Hs_Hnum = Hnum1;
			HTITLE = comboBox6.Text;
			qry2 = "";
			qry2 = "update psetting set chwcheck1 = '" + CHWcheck1 + "', chwcheck2_yg_ck = '" + CHWcheck2_Yg_Ck + "', chwcheck3_yg_hnum = '" + YGHnum1 + "', chwcheck3_yg_htitle = '" + comboBox2.Text + "', CHWcheck_ygyy = '" + comboBox1.Text + "', chwcheck4_dpy = '" + CHWcheck4_Dpy + "', chwcheck5_hs_ck = '" + CHWcheck5_Hs_Ck + "', chwcheck6_hs_hnum = '" + Hnum1 + "', CHWcheck_hsyy = '" + comboBox5.Text + "', chwcheck7_hs_hclass = '" + CHWcheck7_Hs_Hclass + "', chwcheck8_yg_form = '" + CHWcheck8_Yg_Form + "', chwcheck9_yg_dp_ck1 = '" + CHWcheck9_Yg_Dp_Ck1 + "', chwcheck9_yg_dp_ck2 = '" + CHWcheck9_Yg_Dp_Ck2 + "', chwcheck10_bt_form = '" + CHWcheck10_Bt_Form + "', chwcheck10_bt_dan = '" + CHWcheck10_Bt_Dan + "', chwcheck10_bt_lb = '" + CHWcheck10_Bt_Lb + "', chwcheck10_bt_lb_start = '" + CHWcheck10_Bt_Lb_Start + "', hbsncd1 = '" + HBSNCD1 + "', chwcheck_bgck = '" + CHWcheck_Bgck + "', chwcheck_dongchamck = '" + CHWcheck_DongChamck + "', chwcheck3_yg_hclass = '" + CHWcheck3_Yg_Hclass + "', chwcheck12_yesujae_hghj = '" + CHWcheck12_Yesujae_Hghj + "', chwcheck10_bt_lb_start2 = '" + CHWcheck10_Bt_Lb_Start2 + "', chwcheck14_sjyp = '" + CHWcheck14_SJYP + "'";
			dbc.DataUpdate(qry2);
			YG_GIWONMOON = textBox1.Text;
			CHW_GIDOMOON = textBox2.Text;
			CHW_BTMESSAGE = textBox3.Text;
			SANAME = textBox4.Text;
			SENAME = textBox5.Text;
			if (radioButton70.Checked)
			{
				qry2 = "";
				qry2 = "update sdj_tb set saname = '" + SANAME + "', sename = '" + SENAME + "'";
				dbc.DataUpdate(qry2);
			}
			else
			{
				qry2 = "";
				qry2 = "update sdj_tb set sahname = '" + SANAME + "', sehname = '" + SENAME + "'";
				dbc.DataUpdate(qry2);
			}
			Main.SYJ_yy1 = Strings.Trim(textBox6.Text);
			Main.SYJ_mm1 = Strings.Trim(textBox7.Text).PadLeft(2, '0');
			Main.SYJ_dd1 = Strings.Trim(textBox8.Text).PadLeft(2, '0');
			Main.SYJ_yun1 = textBox9.Text;
			Main.SYJ_prv1 = "1";
			if (CHW_BTMESSAGE != "")
			{
				CHW_BTMESSAGE = "[" + CHW_BTMESSAGE + "]";
			}
			if (Chukwonmun1.frmChild9)
			{
				chukwonmun1.comboBox2.SelectedIndex = Convert.ToInt32(CHWcheck1) - 1;
				chukwonmun1.button8.PerformClick();
			}
			if (YGF1.frmChild9)
			{
				ygf1.comboBox2.SelectedIndex = Convert.ToInt32(CHWcheck1) - 1;
				ygf1.button9.PerformClick();
			}
			if (Main.frmChild1)
			{
				main.main_chukwonmun_comboBox1.SelectedIndex = Convert.ToInt32(CHWcheck1) - 1;
				main.main_chukwonmun_button6.PerformClick();
			}
		}

		private void button6_Click(object sender, EventArgs e)
		{
			formclsd1 = 2;
			Pj_Sel1 pj_Sel = new Pj_Sel1();
			if (!Pj_Sel1.frmpjsel1)
			{
				pj_Sel.TopLevel = true;
				pj_Sel.Owner = Application.OpenForms["Main"];
				pj_Sel.ShowInTaskbar = false;
				pj_Sel.Show();
				Pj_Sel1.frmpjsel1 = true;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Pj_Sel1")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void radioButton63_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton63.Checked)
			{
				radioButton19.Checked = true;
			}
			else
			{
				radioButton18.Checked = true;
			}
		}

		private void comboBox13_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void comboBox14_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void comboBox12_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void checkBox5_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void checkBox6_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton3.Checked)
			{
				panel14.Location = new Point(260, 109);
				panel14.Visible = true;
			}
			else
			{
				panel14.Visible = false;
			}
		}

		private void radioButton5_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton5.Checked)
			{
				panel14.Location = new Point(260, 289);
				panel14.Visible = true;
			}
			else
			{
				panel14.Visible = false;
			}
		}

		private void comboBox15_SelectedIndexChanged(object sender, EventArgs e)
		{
			hclass = "";
			switch (comboBox15.SelectedIndex)
			{
			case 0:
				hclass = "일반";
				CHWcheck3_Yg_Hclass = "001";
				comboBox1.Visible = false;
				comboBox2.Items.Clear();
				comboBox2.Items.AddRange(dbc.h_titles(hclass, comboBox1.Text));
				comboBox3.Items.Clear();
				comboBox3.Items.AddRange(dbc.h_nums(hclass, comboBox1.Text));
				if (comboBox2.Items.Count > 0)
				{
					comboBox2.SelectedIndex = 0;
					break;
				}
				comboBox2.Text = "";
				comboBox3.Text = "";
				break;
			case 1:
				hclass = "연등";
				CHWcheck3_Yg_Hclass = "003";
				comboBox1.Visible = true;
				comboBox2.Items.Clear();
				comboBox2.Items.AddRange(dbc.h_titles(hclass, comboBox1.Text));
				comboBox3.Items.Clear();
				comboBox3.Items.AddRange(dbc.h_nums(hclass, comboBox1.Text));
				if (comboBox2.Items.Count > 0)
				{
					comboBox2.SelectedIndex = 0;
					break;
				}
				comboBox2.Text = "";
				comboBox3.Text = "";
				break;
			case 2:
				hclass = "영가";
				CHWcheck3_Yg_Hclass = "004";
				comboBox1.Visible = true;
				comboBox2.Items.Clear();
				comboBox2.Items.AddRange(dbc.h_titles(hclass, comboBox1.Text));
				comboBox3.Items.Clear();
				comboBox3.Items.AddRange(dbc.h_nums(hclass, comboBox1.Text));
				if (comboBox2.Items.Count > 0)
				{
					comboBox2.SelectedIndex = 0;
					break;
				}
				comboBox2.Text = "";
				comboBox3.Text = "";
				break;
			}
			try
			{
				comboBox16.SelectedIndex = comboBox15.SelectedIndex;
			}
			catch
			{
			}
		}

		private void comboBox16_SelectedIndexChanged(object sender, EventArgs e)
		{
			hclass = "";
			switch (comboBox16.SelectedIndex)
			{
			case 0:
				hclass = "일반";
				CHWcheck3_Yg_Hclass = "001";
				comboBox8.Visible = false;
				comboBox9.Items.Clear();
				comboBox9.Items.AddRange(dbc.h_titles(hclass, comboBox8.Text));
				comboBox10.Items.Clear();
				comboBox10.Items.AddRange(dbc.h_nums(hclass, comboBox8.Text));
				if (comboBox9.Items.Count > 0)
				{
					comboBox9.SelectedIndex = 0;
					break;
				}
				comboBox9.Text = "";
				comboBox10.Text = "";
				break;
			case 1:
				hclass = "연등";
				CHWcheck3_Yg_Hclass = "003";
				comboBox8.Visible = true;
				comboBox9.Items.Clear();
				comboBox9.Items.AddRange(dbc.h_titles(hclass, comboBox8.Text));
				comboBox10.Items.Clear();
				comboBox10.Items.AddRange(dbc.h_nums(hclass, comboBox8.Text));
				if (comboBox9.Items.Count > 0)
				{
					comboBox9.SelectedIndex = 0;
					break;
				}
				comboBox9.Text = "";
				comboBox10.Text = "";
				break;
			case 2:
				hclass = "영가";
				CHWcheck3_Yg_Hclass = "004";
				comboBox8.Visible = true;
				comboBox9.Items.Clear();
				comboBox9.Items.AddRange(dbc.h_titles(hclass, comboBox8.Text));
				comboBox10.Items.Clear();
				comboBox10.Items.AddRange(dbc.h_nums(hclass, comboBox8.Text));
				if (comboBox9.Items.Count > 0)
				{
					comboBox9.SelectedIndex = 0;
					break;
				}
				comboBox9.Text = "";
				comboBox10.Text = "";
				break;
			}
			try
			{
				comboBox15.SelectedIndex = comboBox16.SelectedIndex;
			}
			catch
			{
			}
		}

		private void radioButton69_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton69.Checked)
			{
				panel13.Location = new Point(260, 406);
				panel15.Location = new Point(260, 592);
				panel17.Location = new Point(260, 653);
				panel19.Location = new Point(260, 714);
				panel13.Visible = true;
				panel15.Visible = true;
				panel16.Visible = true;
				panel17.Visible = true;
				panel19.Visible = true;
				rb_DPG1.Location = new Point(31, 680);
				rb_SJYP1.Location = new Point(31, 710);
				cbo_SJYP1.Location = new Point(129, 709);
			}
			else
			{
				panel13.Visible = false;
				panel15.Visible = false;
				panel16.Visible = false;
				panel17.Visible = false;
				panel19.Visible = false;
				rb_DPG1.Location = new Point(31, 649);
				rb_SJYP1.Location = new Point(31, 679);
				cbo_SJYP1.Location = new Point(129, 678);
			}
		}

		private void radioButton70_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton70.Checked)
			{
				qry2 = "";
				qry2 = "select saname, sename from sdj_tb";
				MySqlDataReader data = dbc.GetData(qry2);
				while (data.Read())
				{
					textBox4.Text = data[0].ToString();
					textBox5.Text = data[1].ToString();
				}
				data.Close();
				label18.Text = "불기";
				label19.Text = "년";
				label20.Text = "월";
				label21.Text = "일";
			}
		}

		private void radioButton71_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton71.Checked)
			{
				qry2 = "";
				qry2 = "select sahname, sehname from sdj_tb";
				MySqlDataReader data = dbc.GetData(qry2);
				while (data.Read())
				{
					textBox4.Text = data[0].ToString();
					textBox5.Text = data[1].ToString();
				}
				data.Close();
				label18.Text = "佛紀";
				label19.Text = "年";
				label20.Text = "月";
				label21.Text = "日";
			}
		}

		private void radioButton7_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton7.Checked)
			{
				panel13.Location = new Point(260, 289);
				panel13.Visible = true;
			}
			else
			{
				panel13.Visible = false;
			}
		}

		private void radioButton58_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton58.Checked)
			{
				panel13.Location = new Point(260, 482);
				panel13.Visible = true;
			}
			else
			{
				panel13.Visible = false;
			}
		}

		private void Prt_Ch1_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
		}

		private void Prt_Ch1_Deactivate(object sender, EventArgs e)
		{
		}

		private void radioButton74_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton74.Checked)
			{
				panel1.Visible = true;
				panel1.Location = new Point(260, 199);
			}
			else
			{
				panel1.Visible = false;
			}
		}

		private void radioButton73_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton73.Checked)
			{
				panel14.Location = new Point(260, 229);
				panel14.Visible = true;
			}
			else
			{
				panel14.Visible = false;
			}
		}

		private void radioButton72_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton72.Checked)
			{
				panel1.Visible = true;
				panel1.Location = new Point(260, 199);
				panel14.Location = new Point(260, 371);
				panel14.Visible = true;
			}
			else
			{
				panel1.Visible = false;
				panel14.Visible = false;
			}
		}

		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
			if (checkBox1.Checked)
			{
				Main.SYJ_yy1 = Strings.Trim(textBox6.Text);
				Main.SYJ_mm1 = Strings.Trim(textBox7.Text).PadLeft(2, '0');
				Main.SYJ_dd1 = Strings.Trim(textBox8.Text).PadLeft(2, '0');
				Main.SYJ_yun1 = textBox9.Text;
				qry2 = "";
				qry2 = "update psetting set nalja_save = '1'";
				dbc.DataUpdate(qry2);
			}
			else
			{
				qry2 = "";
				qry2 = "update psetting set nalja_save = '0'";
				dbc.DataUpdate(qry2);
			}
		}

		private void textBox6_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox7_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox8_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void radioButton37_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton37.Checked)
			{
				panel32.Visible = false;
				panel11.Visible = true;
			}
			else
			{
				panel11.Visible = false;
				panel32.Visible = true;
			}
		}

		private void radioButton38_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton38.Checked)
			{
				panel32.Visible = false;
				panel11.Visible = true;
			}
			else
			{
				panel11.Visible = false;
				panel32.Visible = true;
			}
		}

		private void radioButton39_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton39.Checked)
			{
				panel32.Visible = false;
				panel11.Visible = true;
			}
			else
			{
				panel11.Visible = false;
				panel32.Visible = true;
			}
		}

		private void radioButton77_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton77.Checked)
			{
				panel11.Visible = false;
				panel32.Visible = true;
			}
			else
			{
				panel32.Visible = false;
				panel11.Visible = true;
			}
		}

		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton2.Checked)
			{
				panel1.Visible = true;
				panel1.Location = new Point(260, 49);
			}
			else
			{
				panel1.Visible = false;
			}
		}

		private void radioButton4_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton4.Checked)
			{
				panel1.Visible = true;
				panel1.Location = new Point(260, 49);
				panel14.Location = new Point(260, 221);
				panel14.Visible = true;
			}
			else
			{
				panel1.Visible = false;
				panel14.Visible = false;
			}
		}

		private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				comboBox9.Items.Clear();
				comboBox9.Items.AddRange(dbc.hyy_title(hclass, comboBox8.Text));
				comboBox10.Items.Clear();
				comboBox10.Items.AddRange(dbc.h_nums(hclass, comboBox8.Text));
				comboBox9.SelectedIndex = 0;
			}
			catch (Exception)
			{
				comboBox9.Text = "";
				comboBox10.Text = "";
			}
			try
			{
				comboBox1.SelectedIndex = comboBox8.SelectedIndex;
			}
			catch
			{
			}
		}

		private void radioButton33_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton33.Checked)
			{
				checkBox3.Location = new Point(158, 76);
				checkBox3.Text = "2단";
				checkBox3.Visible = true;
			}
		}

		private void radioButton34_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton34.Checked)
			{
				checkBox3.Location = new Point(158, 46);
				checkBox3.Text = "2단";
				checkBox3.Visible = true;
			}
		}

		private void radioButton35_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton35.Checked)
			{
				checkBox3.Visible = false;
			}
		}

		private void radioButton32_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton32.Checked)
			{
				if (radioButton36.Checked)
				{
					panel7.Visible = true;
					panel8.Visible = false;
					panel9.Visible = true;
					checkBox3.Visible = false;
				}
				else
				{
					panel7.Visible = true;
					panel8.Visible = true;
					panel9.Visible = false;
				}
			}
			else
			{
				panel7.Visible = false;
				panel8.Visible = false;
				panel9.Visible = false;
			}
		}

		private void radioButton36_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton32.Checked)
			{
				if (radioButton36.Checked)
				{
					panel9.Visible = true;
					panel8.Visible = false;
					checkBox3.Visible = false;
				}
				else
				{
					panel9.Visible = false;
					panel8.Visible = true;
				}
			}
		}

		private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
		{
			comboBox10.SelectedIndex = comboBox9.SelectedIndex;
			try
			{
				comboBox2.SelectedIndex = comboBox9.SelectedIndex;
			}
			catch
			{
			}
		}

		private void radioButton27_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton27.Checked)
			{
				radioButton66.Location = new Point(3, 3);
				radioButton67.Location = new Point(68, 3);
				radioButton68.Location = new Point(133, 3);
				panel6.Visible = true;
			}
			else
			{
				panel6.Visible = false;
			}
		}

		private void radioButton28_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton28.Checked)
			{
				radioButton66.Location = new Point(3, 33);
				radioButton67.Location = new Point(68, 33);
				radioButton68.Location = new Point(133, 33);
				panel6.Visible = true;
			}
			else
			{
				panel6.Visible = false;
			}
		}

		private void radioButton29_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton29.Checked)
			{
				radioButton66.Location = new Point(3, 63);
				radioButton67.Location = new Point(68, 63);
				radioButton68.Location = new Point(133, 63);
				panel6.Visible = true;
			}
			else
			{
				panel6.Visible = false;
			}
		}

		private void radioButton20_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton20.Checked)
			{
				panel4.Visible = true;
				panel18.Location = new Point(260, 635);
				panel18.Visible = true;
			}
			else
			{
				panel4.Visible = false;
				panel18.Visible = false;
			}
		}

		private void radioButton31_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton31.Checked)
			{
				radioButton10.Checked = true;
			}
			else
			{
				radioButton9.Checked = true;
			}
		}

		private void radioButton6_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton6.Checked)
			{
				panel1.Visible = true;
				panel1.Location = new Point(260, 289);
			}
			else
			{
				panel1.Visible = false;
			}
		}

		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void radioButton8_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void radioButton19_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton19.Checked)
			{
				radioButton63.Checked = true;
			}
			else
			{
				radioButton64.Checked = true;
			}
		}

		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void radioButton10_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton10.Checked)
			{
				radioButton31.Checked = true;
			}
			else
			{
				radioButton30.Checked = true;
			}
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				comboBox2.Items.Clear();
				comboBox2.Items.AddRange(dbc.hyy_title(hclass, comboBox1.Text));
				comboBox3.Items.Clear();
				comboBox3.Items.AddRange(dbc.h_nums(hclass, comboBox1.Text));
				comboBox2.SelectedIndex = 0;
			}
			catch (Exception)
			{
				comboBox2.Text = "";
				comboBox3.Text = "";
			}
			try
			{
				comboBox8.SelectedIndex = comboBox1.SelectedIndex;
			}
			catch
			{
			}
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			comboBox3.SelectedIndex = comboBox2.SelectedIndex;
			try
			{
				comboBox9.SelectedIndex = comboBox2.SelectedIndex;
			}
			catch
			{
			}
		}

		private void radioButton11_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton11.Checked)
			{
				panel2.Visible = true;
			}
			else
			{
				panel2.Visible = false;
			}
		}

		private void radioButton12_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton12.Checked)
			{
				panel2.Visible = true;
			}
			else
			{
				panel2.Visible = false;
			}
		}

		private void radioButton13_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton13.Checked)
			{
				panel2.Visible = true;
			}
			else
			{
				panel2.Visible = false;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.Prt_Ch1));
			this.panel17 = new System.Windows.Forms.Panel();
			this.label16 = new System.Windows.Forms.Label();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.label17 = new System.Windows.Forms.Label();
			this.panel16 = new System.Windows.Forms.Panel();
			this.radioButton71 = new System.Windows.Forms.RadioButton();
			this.radioButton70 = new System.Windows.Forms.RadioButton();
			this.panel15 = new System.Windows.Forms.Panel();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.radioButton69 = new System.Windows.Forms.RadioButton();
			this.panel13 = new System.Windows.Forms.Panel();
			this.checkBox6 = new System.Windows.Forms.CheckBox();
			this.comboBox11 = new System.Windows.Forms.ComboBox();
			this.comboBox12 = new System.Windows.Forms.ComboBox();
			this.comboBox13 = new System.Windows.Forms.ComboBox();
			this.comboBox14 = new System.Windows.Forms.ComboBox();
			this.radioButton63 = new System.Windows.Forms.RadioButton();
			this.radioButton64 = new System.Windows.Forms.RadioButton();
			this.label13 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.comboBox15 = new System.Windows.Forms.ComboBox();
			this.comboBox3 = new System.Windows.Forms.ComboBox();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.radioButton10 = new System.Windows.Forms.RadioButton();
			this.radioButton9 = new System.Windows.Forms.RadioButton();
			this.label2 = new System.Windows.Forms.Label();
			this.panel2 = new System.Windows.Forms.Panel();
			this.panel3 = new System.Windows.Forms.Panel();
			this.checkBox5 = new System.Windows.Forms.CheckBox();
			this.radioButton18 = new System.Windows.Forms.RadioButton();
			this.comboBox7 = new System.Windows.Forms.ComboBox();
			this.radioButton19 = new System.Windows.Forms.RadioButton();
			this.comboBox6 = new System.Windows.Forms.ComboBox();
			this.comboBox4 = new System.Windows.Forms.ComboBox();
			this.comboBox5 = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.radioButton17 = new System.Windows.Forms.RadioButton();
			this.radioButton16 = new System.Windows.Forms.RadioButton();
			this.radioButton15 = new System.Windows.Forms.RadioButton();
			this.radioButton14 = new System.Windows.Forms.RadioButton();
			this.label3 = new System.Windows.Forms.Label();
			this.panel14 = new System.Windows.Forms.Panel();
			this.label14 = new System.Windows.Forms.Label();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.panel4 = new System.Windows.Forms.Panel();
			this.radioButton76 = new System.Windows.Forms.RadioButton();
			this.panel6 = new System.Windows.Forms.Panel();
			this.radioButton68 = new System.Windows.Forms.RadioButton();
			this.radioButton66 = new System.Windows.Forms.RadioButton();
			this.radioButton67 = new System.Windows.Forms.RadioButton();
			this.label5 = new System.Windows.Forms.Label();
			this.panel5 = new System.Windows.Forms.Panel();
			this.radioButton31 = new System.Windows.Forms.RadioButton();
			this.radioButton30 = new System.Windows.Forms.RadioButton();
			this.label15 = new System.Windows.Forms.Label();
			this.comboBox16 = new System.Windows.Forms.ComboBox();
			this.comboBox10 = new System.Windows.Forms.ComboBox();
			this.comboBox9 = new System.Windows.Forms.ComboBox();
			this.comboBox8 = new System.Windows.Forms.ComboBox();
			this.radioButton24 = new System.Windows.Forms.RadioButton();
			this.radioButton29 = new System.Windows.Forms.RadioButton();
			this.radioButton28 = new System.Windows.Forms.RadioButton();
			this.radioButton27 = new System.Windows.Forms.RadioButton();
			this.radioButton26 = new System.Windows.Forms.RadioButton();
			this.radioButton25 = new System.Windows.Forms.RadioButton();
			this.radioButton23 = new System.Windows.Forms.RadioButton();
			this.radioButton22 = new System.Windows.Forms.RadioButton();
			this.radioButton21 = new System.Windows.Forms.RadioButton();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.checkBox4 = new System.Windows.Forms.CheckBox();
			this.button6 = new System.Windows.Forms.Button();
			this.button71 = new System.Windows.Forms.Button();
			this.panel7 = new System.Windows.Forms.Panel();
			this.checkBox3 = new System.Windows.Forms.CheckBox();
			this.radioButton36 = new System.Windows.Forms.RadioButton();
			this.radioButton35 = new System.Windows.Forms.RadioButton();
			this.radioButton33 = new System.Windows.Forms.RadioButton();
			this.radioButton34 = new System.Windows.Forms.RadioButton();
			this.label8 = new System.Windows.Forms.Label();
			this.panel12 = new System.Windows.Forms.Panel();
			this.radioButton60 = new System.Windows.Forms.RadioButton();
			this.radioButton61 = new System.Windows.Forms.RadioButton();
			this.label12 = new System.Windows.Forms.Label();
			this.radioButton59 = new System.Windows.Forms.RadioButton();
			this.radioButton58 = new System.Windows.Forms.RadioButton();
			this.panel9 = new System.Windows.Forms.Panel();
			this.panel32 = new System.Windows.Forms.Panel();
			this.outpLct3_27 = new System.Windows.Forms.RadioButton();
			this.outpLct3_26 = new System.Windows.Forms.RadioButton();
			this.outpLct3_25 = new System.Windows.Forms.RadioButton();
			this.outpLct3_24 = new System.Windows.Forms.RadioButton();
			this.outpLct3_23 = new System.Windows.Forms.RadioButton();
			this.outpLct3_22 = new System.Windows.Forms.RadioButton();
			this.outpLct3_21 = new System.Windows.Forms.RadioButton();
			this.outpLct3_20 = new System.Windows.Forms.RadioButton();
			this.outpLct3_19 = new System.Windows.Forms.RadioButton();
			this.outpLct3_18 = new System.Windows.Forms.RadioButton();
			this.outpLct3_17 = new System.Windows.Forms.RadioButton();
			this.outpLct3_16 = new System.Windows.Forms.RadioButton();
			this.outpLct3_15 = new System.Windows.Forms.RadioButton();
			this.outpLct3_14 = new System.Windows.Forms.RadioButton();
			this.outpLct3_13 = new System.Windows.Forms.RadioButton();
			this.outpLct3_12 = new System.Windows.Forms.RadioButton();
			this.outpLct3_11 = new System.Windows.Forms.RadioButton();
			this.outpLct3_10 = new System.Windows.Forms.RadioButton();
			this.outpLct3_9 = new System.Windows.Forms.RadioButton();
			this.outpLct3_8 = new System.Windows.Forms.RadioButton();
			this.outpLct3_7 = new System.Windows.Forms.RadioButton();
			this.outpLct3_6 = new System.Windows.Forms.RadioButton();
			this.outpLct3_5 = new System.Windows.Forms.RadioButton();
			this.outpLct3_4 = new System.Windows.Forms.RadioButton();
			this.outpLct3_3 = new System.Windows.Forms.RadioButton();
			this.outpLct3_2 = new System.Windows.Forms.RadioButton();
			this.outpLct3_1 = new System.Windows.Forms.RadioButton();
			this.panel11 = new System.Windows.Forms.Panel();
			this.outpLct2_18 = new System.Windows.Forms.RadioButton();
			this.outpLct2_16 = new System.Windows.Forms.RadioButton();
			this.outpLct2_14 = new System.Windows.Forms.RadioButton();
			this.outpLct2_17 = new System.Windows.Forms.RadioButton();
			this.outpLct2_15 = new System.Windows.Forms.RadioButton();
			this.outpLct2_13 = new System.Windows.Forms.RadioButton();
			this.outpLct2_12 = new System.Windows.Forms.RadioButton();
			this.outpLct2_10 = new System.Windows.Forms.RadioButton();
			this.outpLct2_8 = new System.Windows.Forms.RadioButton();
			this.outpLct2_11 = new System.Windows.Forms.RadioButton();
			this.outpLct2_9 = new System.Windows.Forms.RadioButton();
			this.outpLct2_7 = new System.Windows.Forms.RadioButton();
			this.outpLct2_6 = new System.Windows.Forms.RadioButton();
			this.outpLct2_4 = new System.Windows.Forms.RadioButton();
			this.outpLct2_2 = new System.Windows.Forms.RadioButton();
			this.outpLct2_5 = new System.Windows.Forms.RadioButton();
			this.outpLct2_3 = new System.Windows.Forms.RadioButton();
			this.outpLct2_1 = new System.Windows.Forms.RadioButton();
			this.panel10 = new System.Windows.Forms.Panel();
			this.radioButton77 = new System.Windows.Forms.RadioButton();
			this.radioButton39 = new System.Windows.Forms.RadioButton();
			this.radioButton38 = new System.Windows.Forms.RadioButton();
			this.radioButton37 = new System.Windows.Forms.RadioButton();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.panel8 = new System.Windows.Forms.Panel();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			this.radioButton32 = new System.Windows.Forms.RadioButton();
			this.radioButton20 = new System.Windows.Forms.RadioButton();
			this.radioButton13 = new System.Windows.Forms.RadioButton();
			this.radioButton12 = new System.Windows.Forms.RadioButton();
			this.radioButton11 = new System.Windows.Forms.RadioButton();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.radioButton8 = new System.Windows.Forms.RadioButton();
			this.radioButton7 = new System.Windows.Forms.RadioButton();
			this.radioButton6 = new System.Windows.Forms.RadioButton();
			this.radioButton5 = new System.Windows.Forms.RadioButton();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.label1 = new System.Windows.Forms.Label();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.radioButton72 = new System.Windows.Forms.RadioButton();
			this.radioButton73 = new System.Windows.Forms.RadioButton();
			this.radioButton74 = new System.Windows.Forms.RadioButton();
			this.radioButton75 = new System.Windows.Forms.RadioButton();
			this.panel18 = new System.Windows.Forms.Panel();
			this.rb_DPG1 = new System.Windows.Forms.RadioButton();
			this.panel19 = new System.Windows.Forms.Panel();
			this.textBox9 = new System.Windows.Forms.TextBox();
			this.checkBox1 = new System.Windows.Forms.CheckBox();
			this.label21 = new System.Windows.Forms.Label();
			this.textBox8 = new System.Windows.Forms.TextBox();
			this.label20 = new System.Windows.Forms.Label();
			this.textBox7 = new System.Windows.Forms.TextBox();
			this.label19 = new System.Windows.Forms.Label();
			this.textBox6 = new System.Windows.Forms.TextBox();
			this.label18 = new System.Windows.Forms.Label();
			this.rb_SJYP1 = new System.Windows.Forms.RadioButton();
			this.cbo_SJYP1 = new System.Windows.Forms.ComboBox();
			this.panel17.SuspendLayout();
			this.panel16.SuspendLayout();
			this.panel15.SuspendLayout();
			this.panel13.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel14.SuspendLayout();
			this.panel4.SuspendLayout();
			this.panel6.SuspendLayout();
			this.panel5.SuspendLayout();
			this.panel7.SuspendLayout();
			this.panel12.SuspendLayout();
			this.panel9.SuspendLayout();
			this.panel32.SuspendLayout();
			this.panel11.SuspendLayout();
			this.panel10.SuspendLayout();
			this.panel8.SuspendLayout();
			this.panel18.SuspendLayout();
			this.panel19.SuspendLayout();
			base.SuspendLayout();
			this.panel17.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel17.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel17.Controls.Add(this.label16);
			this.panel17.Controls.Add(this.textBox5);
			this.panel17.Controls.Add(this.label17);
			this.panel17.Location = new System.Drawing.Point(260, 535);
			this.panel17.Name = "panel17";
			this.panel17.Size = new System.Drawing.Size(415, 55);
			this.panel17.TabIndex = 37;
			this.panel17.Visible = false;
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label16.Location = new System.Drawing.Point(277, 9);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(30, 25);
			this.label16.TabIndex = 2;
			this.label16.Text = "인";
			this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox5.Location = new System.Drawing.Point(98, 12);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(177, 29);
			this.textBox5.TabIndex = 1;
			this.label17.AutoSize = true;
			this.label17.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label17.Location = new System.Drawing.Point(12, 9);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(84, 25);
			this.label17.TabIndex = 0;
			this.label17.Text = "병법사문";
			this.panel16.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel16.BackColor = System.Drawing.Color.Transparent;
			this.panel16.Controls.Add(this.radioButton71);
			this.panel16.Controls.Add(this.radioButton70);
			this.panel16.Location = new System.Drawing.Point(43, 646);
			this.panel16.Name = "panel16";
			this.panel16.Size = new System.Drawing.Size(146, 32);
			this.panel16.TabIndex = 21;
			this.panel16.Visible = false;
			this.radioButton71.AutoSize = true;
			this.radioButton71.BackColor = System.Drawing.Color.Transparent;
			this.radioButton71.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton71.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton71.Location = new System.Drawing.Point(76, 3);
			this.radioButton71.Name = "radioButton71";
			this.radioButton71.Size = new System.Drawing.Size(60, 25);
			this.radioButton71.TabIndex = 1;
			this.radioButton71.Text = "한자";
			this.radioButton71.UseVisualStyleBackColor = false;
			this.radioButton71.CheckedChanged += new System.EventHandler(this.radioButton71_CheckedChanged);
			this.radioButton70.AutoSize = true;
			this.radioButton70.BackColor = System.Drawing.Color.Transparent;
			this.radioButton70.Checked = true;
			this.radioButton70.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton70.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton70.Location = new System.Drawing.Point(10, 3);
			this.radioButton70.Name = "radioButton70";
			this.radioButton70.Size = new System.Drawing.Size(60, 25);
			this.radioButton70.TabIndex = 0;
			this.radioButton70.TabStop = true;
			this.radioButton70.Text = "한글";
			this.radioButton70.UseVisualStyleBackColor = false;
			this.radioButton70.CheckedChanged += new System.EventHandler(this.radioButton70_CheckedChanged);
			this.panel15.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel15.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel15.Controls.Add(this.textBox4);
			this.panel15.Controls.Add(this.label7);
			this.panel15.Location = new System.Drawing.Point(260, 474);
			this.panel15.Name = "panel15";
			this.panel15.Size = new System.Drawing.Size(415, 55);
			this.panel15.TabIndex = 36;
			this.panel15.Visible = false;
			this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox4.Location = new System.Drawing.Point(92, 12);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(177, 29);
			this.textBox4.TabIndex = 1;
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label7.Location = new System.Drawing.Point(12, 9);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(78, 25);
			this.label7.TabIndex = 0;
			this.label7.Text = "사 찰 명";
			this.radioButton69.AutoSize = true;
			this.radioButton69.BackColor = System.Drawing.Color.Transparent;
			this.radioButton69.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton69.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton69.Location = new System.Drawing.Point(31, 619);
			this.radioButton69.Name = "radioButton69";
			this.radioButton69.Size = new System.Drawing.Size(108, 25);
			this.radioButton69.TabIndex = 20;
			this.radioButton69.Text = "생전예수재";
			this.radioButton69.UseVisualStyleBackColor = false;
			this.radioButton69.CheckedChanged += new System.EventHandler(this.radioButton69_CheckedChanged);
			this.panel13.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel13.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel13.Controls.Add(this.checkBox6);
			this.panel13.Controls.Add(this.comboBox11);
			this.panel13.Controls.Add(this.comboBox12);
			this.panel13.Controls.Add(this.comboBox13);
			this.panel13.Controls.Add(this.comboBox14);
			this.panel13.Controls.Add(this.radioButton63);
			this.panel13.Controls.Add(this.radioButton64);
			this.panel13.Controls.Add(this.label13);
			this.panel13.Location = new System.Drawing.Point(660, 316);
			this.panel13.Name = "panel13";
			this.panel13.Size = new System.Drawing.Size(260, 180);
			this.panel13.TabIndex = 28;
			this.panel13.Visible = false;
			this.checkBox6.AutoSize = true;
			this.checkBox6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.checkBox6.Location = new System.Drawing.Point(123, 71);
			this.checkBox6.Name = "checkBox6";
			this.checkBox6.Size = new System.Drawing.Size(109, 25);
			this.checkBox6.TabIndex = 3;
			this.checkBox6.Text = "동참회원만";
			this.checkBox6.UseVisualStyleBackColor = true;
			this.checkBox6.Visible = false;
			this.checkBox6.CheckedChanged += new System.EventHandler(this.checkBox6_CheckedChanged);
			this.comboBox11.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox11.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox11.Font = new System.Drawing.Font("맑은 고딕", 11f);
			this.comboBox11.FormattingEnabled = true;
			this.comboBox11.Location = new System.Drawing.Point(170, 43);
			this.comboBox11.Name = "comboBox11";
			this.comboBox11.Size = new System.Drawing.Size(62, 28);
			this.comboBox11.TabIndex = 4;
			this.comboBox11.Visible = false;
			this.comboBox12.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox12.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox12.Font = new System.Drawing.Font("맑은 고딕", 11f);
			this.comboBox12.FormattingEnabled = true;
			this.comboBox12.Location = new System.Drawing.Point(40, 135);
			this.comboBox12.Name = "comboBox12";
			this.comboBox12.Size = new System.Drawing.Size(192, 28);
			this.comboBox12.TabIndex = 7;
			this.comboBox12.Visible = false;
			this.comboBox12.SelectedIndexChanged += new System.EventHandler(this.comboBox12_SelectedIndexChanged);
			this.comboBox13.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox13.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox13.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox13.Font = new System.Drawing.Font("맑은 고딕", 11f);
			this.comboBox13.FormattingEnabled = true;
			this.comboBox13.Location = new System.Drawing.Point(40, 101);
			this.comboBox13.Name = "comboBox13";
			this.comboBox13.Size = new System.Drawing.Size(100, 28);
			this.comboBox13.TabIndex = 5;
			this.comboBox13.Visible = false;
			this.comboBox13.SelectedIndexChanged += new System.EventHandler(this.comboBox13_SelectedIndexChanged);
			this.comboBox14.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox14.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox14.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox14.Font = new System.Drawing.Font("맑은 고딕", 11f);
			this.comboBox14.FormattingEnabled = true;
			this.comboBox14.Location = new System.Drawing.Point(146, 101);
			this.comboBox14.Name = "comboBox14";
			this.comboBox14.Size = new System.Drawing.Size(86, 28);
			this.comboBox14.TabIndex = 6;
			this.comboBox14.Visible = false;
			this.comboBox14.SelectedIndexChanged += new System.EventHandler(this.comboBox14_SelectedIndexChanged);
			this.radioButton63.AutoSize = true;
			this.radioButton63.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton63.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton63.Location = new System.Drawing.Point(45, 76);
			this.radioButton63.Name = "radioButton63";
			this.radioButton63.Size = new System.Drawing.Size(60, 25);
			this.radioButton63.TabIndex = 2;
			this.radioButton63.Text = "선택";
			this.radioButton63.UseVisualStyleBackColor = true;
			this.radioButton63.CheckedChanged += new System.EventHandler(this.radioButton63_CheckedChanged);
			this.radioButton64.AutoSize = true;
			this.radioButton64.Checked = true;
			this.radioButton64.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton64.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton64.Location = new System.Drawing.Point(45, 46);
			this.radioButton64.Name = "radioButton64";
			this.radioButton64.Size = new System.Drawing.Size(92, 25);
			this.radioButton64.TabIndex = 1;
			this.radioButton64.TabStop = true;
			this.radioButton64.Text = "선택없이";
			this.radioButton64.UseVisualStyleBackColor = true;
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label13.Location = new System.Drawing.Point(12, 12);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(114, 25);
			this.label13.TabIndex = 0;
			this.label13.Text = "▶ 가족 선택";
			this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.comboBox15);
			this.panel1.Controls.Add(this.comboBox3);
			this.panel1.Controls.Add(this.comboBox2);
			this.panel1.Controls.Add(this.comboBox1);
			this.panel1.Controls.Add(this.radioButton10);
			this.panel1.Controls.Add(this.radioButton9);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Location = new System.Drawing.Point(660, 49);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(260, 166);
			this.panel1.TabIndex = 26;
			this.panel1.Visible = false;
			this.comboBox15.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox15.FormattingEnabled = true;
			this.comboBox15.Items.AddRange(new object[3] { "일반", "연등", "영가" });
			this.comboBox15.Location = new System.Drawing.Point(95, 68);
			this.comboBox15.Name = "comboBox15";
			this.comboBox15.Size = new System.Drawing.Size(60, 23);
			this.comboBox15.TabIndex = 3;
			this.comboBox15.Visible = false;
			this.comboBox15.SelectedIndexChanged += new System.EventHandler(this.comboBox15_SelectedIndexChanged);
			this.comboBox3.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Location = new System.Drawing.Point(95, 126);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new System.Drawing.Size(60, 23);
			this.comboBox3.TabIndex = 6;
			this.comboBox3.Visible = false;
			this.comboBox2.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new System.Drawing.Point(95, 97);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(154, 23);
			this.comboBox2.TabIndex = 5;
			this.comboBox2.Visible = false;
			this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
			this.comboBox1.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(161, 68);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(60, 23);
			this.comboBox1.TabIndex = 4;
			this.comboBox1.Visible = false;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.radioButton10.AutoSize = true;
			this.radioButton10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton10.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton10.Location = new System.Drawing.Point(45, 76);
			this.radioButton10.Name = "radioButton10";
			this.radioButton10.Size = new System.Drawing.Size(60, 25);
			this.radioButton10.TabIndex = 2;
			this.radioButton10.Text = "선택";
			this.radioButton10.UseVisualStyleBackColor = true;
			this.radioButton10.CheckedChanged += new System.EventHandler(this.radioButton10_CheckedChanged);
			this.radioButton9.AutoSize = true;
			this.radioButton9.Checked = true;
			this.radioButton9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton9.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton9.Location = new System.Drawing.Point(45, 46);
			this.radioButton9.Name = "radioButton9";
			this.radioButton9.Size = new System.Drawing.Size(92, 25);
			this.radioButton9.TabIndex = 1;
			this.radioButton9.TabStop = true;
			this.radioButton9.Text = "선택없이";
			this.radioButton9.UseVisualStyleBackColor = true;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(12, 12);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(114, 25);
			this.label2.TabIndex = 0;
			this.label2.Text = "▶ 영가 선택";
			this.panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel2.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.panel3);
			this.panel2.Controls.Add(this.label4);
			this.panel2.Controls.Add(this.radioButton17);
			this.panel2.Controls.Add(this.radioButton16);
			this.panel2.Controls.Add(this.radioButton15);
			this.panel2.Controls.Add(this.radioButton14);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Location = new System.Drawing.Point(260, 49);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(260, 339);
			this.panel2.TabIndex = 29;
			this.panel2.Visible = false;
			this.panel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel3.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel3.Controls.Add(this.checkBox5);
			this.panel3.Controls.Add(this.radioButton18);
			this.panel3.Controls.Add(this.comboBox7);
			this.panel3.Controls.Add(this.radioButton19);
			this.panel3.Controls.Add(this.comboBox6);
			this.panel3.Controls.Add(this.comboBox4);
			this.panel3.Controls.Add(this.comboBox5);
			this.panel3.Location = new System.Drawing.Point(-1, 193);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(260, 145);
			this.panel3.TabIndex = 6;
			this.checkBox5.AutoSize = true;
			this.checkBox5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.checkBox5.Location = new System.Drawing.Point(106, 35);
			this.checkBox5.Name = "checkBox5";
			this.checkBox5.Size = new System.Drawing.Size(109, 25);
			this.checkBox5.TabIndex = 2;
			this.checkBox5.Text = "동참회원만";
			this.checkBox5.UseVisualStyleBackColor = true;
			this.checkBox5.Visible = false;
			this.checkBox5.CheckedChanged += new System.EventHandler(this.checkBox5_CheckedChanged);
			this.radioButton18.AutoSize = true;
			this.radioButton18.Checked = true;
			this.radioButton18.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton18.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton18.Location = new System.Drawing.Point(45, 7);
			this.radioButton18.Name = "radioButton18";
			this.radioButton18.Size = new System.Drawing.Size(92, 25);
			this.radioButton18.TabIndex = 0;
			this.radioButton18.TabStop = true;
			this.radioButton18.Text = "선택없이";
			this.radioButton18.UseVisualStyleBackColor = true;
			this.comboBox7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox7.Font = new System.Drawing.Font("맑은 고딕", 11f);
			this.comboBox7.FormattingEnabled = true;
			this.comboBox7.Location = new System.Drawing.Point(175, 8);
			this.comboBox7.Name = "comboBox7";
			this.comboBox7.Size = new System.Drawing.Size(62, 28);
			this.comboBox7.TabIndex = 3;
			this.comboBox7.Visible = false;
			this.radioButton19.AutoSize = true;
			this.radioButton19.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton19.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton19.Location = new System.Drawing.Point(45, 37);
			this.radioButton19.Name = "radioButton19";
			this.radioButton19.Size = new System.Drawing.Size(60, 25);
			this.radioButton19.TabIndex = 1;
			this.radioButton19.Text = "선택";
			this.radioButton19.UseVisualStyleBackColor = true;
			this.radioButton19.CheckedChanged += new System.EventHandler(this.radioButton19_CheckedChanged);
			this.comboBox6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox6.Font = new System.Drawing.Font("맑은 고딕", 11f);
			this.comboBox6.FormattingEnabled = true;
			this.comboBox6.Location = new System.Drawing.Point(45, 99);
			this.comboBox6.Name = "comboBox6";
			this.comboBox6.Size = new System.Drawing.Size(192, 28);
			this.comboBox6.TabIndex = 6;
			this.comboBox6.Visible = false;
			this.comboBox6.SelectedIndexChanged += new System.EventHandler(this.comboBox6_SelectedIndexChanged);
			this.comboBox4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox4.Font = new System.Drawing.Font("맑은 고딕", 11f);
			this.comboBox4.FormattingEnabled = true;
			this.comboBox4.Location = new System.Drawing.Point(45, 65);
			this.comboBox4.Name = "comboBox4";
			this.comboBox4.Size = new System.Drawing.Size(100, 28);
			this.comboBox4.TabIndex = 4;
			this.comboBox4.Visible = false;
			this.comboBox4.SelectedIndexChanged += new System.EventHandler(this.comboBox4_SelectedIndexChanged);
			this.comboBox5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox5.Font = new System.Drawing.Font("맑은 고딕", 11f);
			this.comboBox5.FormattingEnabled = true;
			this.comboBox5.Location = new System.Drawing.Point(151, 65);
			this.comboBox5.Name = "comboBox5";
			this.comboBox5.Size = new System.Drawing.Size(86, 28);
			this.comboBox5.TabIndex = 5;
			this.comboBox5.Visible = false;
			this.comboBox5.SelectedIndexChanged += new System.EventHandler(this.comboBox5_SelectedIndexChanged);
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(10, 166);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(114, 25);
			this.label4.TabIndex = 5;
			this.label4.Text = "▶ 가족 선택";
			this.radioButton17.AutoSize = true;
			this.radioButton17.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton17.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton17.Location = new System.Drawing.Point(45, 136);
			this.radioButton17.Name = "radioButton17";
			this.radioButton17.Size = new System.Drawing.Size(92, 25);
			this.radioButton17.TabIndex = 4;
			this.radioButton17.Text = "사업등표";
			this.radioButton17.UseVisualStyleBackColor = true;
			this.radioButton16.AutoSize = true;
			this.radioButton16.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton16.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton16.Location = new System.Drawing.Point(45, 106);
			this.radioButton16.Name = "radioButton16";
			this.radioButton16.Size = new System.Drawing.Size(92, 25);
			this.radioButton16.TabIndex = 3;
			this.radioButton16.Text = "차량등표";
			this.radioButton16.UseVisualStyleBackColor = true;
			this.radioButton15.AutoSize = true;
			this.radioButton15.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton15.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton15.Location = new System.Drawing.Point(45, 76);
			this.radioButton15.Name = "radioButton15";
			this.radioButton15.Size = new System.Drawing.Size(92, 25);
			this.radioButton15.TabIndex = 2;
			this.radioButton15.Text = "개인등표";
			this.radioButton15.UseVisualStyleBackColor = true;
			this.radioButton14.AutoSize = true;
			this.radioButton14.Checked = true;
			this.radioButton14.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton14.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton14.Location = new System.Drawing.Point(45, 46);
			this.radioButton14.Name = "radioButton14";
			this.radioButton14.Size = new System.Drawing.Size(92, 25);
			this.radioButton14.TabIndex = 1;
			this.radioButton14.TabStop = true;
			this.radioButton14.Text = "가족등표";
			this.radioButton14.UseVisualStyleBackColor = true;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(12, 12);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(114, 25);
			this.label3.TabIndex = 0;
			this.label3.Text = "▶ 선별 선택";
			this.panel14.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel14.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel14.Controls.Add(this.label14);
			this.panel14.Controls.Add(this.textBox2);
			this.panel14.Location = new System.Drawing.Point(660, 221);
			this.panel14.Name = "panel14";
			this.panel14.Size = new System.Drawing.Size(509, 89);
			this.panel14.TabIndex = 27;
			this.panel14.Visible = false;
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label14.Location = new System.Drawing.Point(12, 12);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(90, 25);
			this.label14.TabIndex = 0;
			this.label14.Text = "▶ 기원문";
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox2.Location = new System.Drawing.Point(45, 46);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(450, 29);
			this.textBox2.TabIndex = 1;
			this.panel4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel4.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel4.Controls.Add(this.radioButton76);
			this.panel4.Controls.Add(this.panel6);
			this.panel4.Controls.Add(this.label5);
			this.panel4.Controls.Add(this.panel5);
			this.panel4.Controls.Add(this.radioButton29);
			this.panel4.Controls.Add(this.radioButton28);
			this.panel4.Controls.Add(this.radioButton27);
			this.panel4.Controls.Add(this.radioButton26);
			this.panel4.Controls.Add(this.radioButton25);
			this.panel4.Controls.Add(this.radioButton23);
			this.panel4.Controls.Add(this.radioButton22);
			this.panel4.Controls.Add(this.radioButton21);
			this.panel4.Location = new System.Drawing.Point(619, 309);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(509, 320);
			this.panel4.TabIndex = 30;
			this.panel4.Visible = false;
			this.radioButton76.AutoSize = true;
			this.radioButton76.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton76.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton76.Location = new System.Drawing.Point(44, 286);
			this.radioButton76.Name = "radioButton76";
			this.radioButton76.Size = new System.Drawing.Size(114, 25);
			this.radioButton76.TabIndex = 11;
			this.radioButton76.Text = "복위별 위패";
			this.radioButton76.UseVisualStyleBackColor = true;
			this.panel6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel6.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel6.Controls.Add(this.radioButton68);
			this.panel6.Controls.Add(this.radioButton66);
			this.panel6.Controls.Add(this.radioButton67);
			this.panel6.Location = new System.Drawing.Point(203, 193);
			this.panel6.Name = "panel6";
			this.panel6.Size = new System.Drawing.Size(196, 91);
			this.panel6.TabIndex = 10;
			this.panel6.Visible = false;
			this.radioButton68.AutoSize = true;
			this.radioButton68.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton68.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton68.Location = new System.Drawing.Point(133, 63);
			this.radioButton68.Name = "radioButton68";
			this.radioButton68.Size = new System.Drawing.Size(60, 25);
			this.radioButton68.TabIndex = 2;
			this.radioButton68.Text = "개인";
			this.radioButton68.UseVisualStyleBackColor = true;
			this.radioButton66.AutoSize = true;
			this.radioButton66.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton66.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton66.Location = new System.Drawing.Point(3, 63);
			this.radioButton66.Name = "radioButton66";
			this.radioButton66.Size = new System.Drawing.Size(60, 25);
			this.radioButton66.TabIndex = 0;
			this.radioButton66.Text = "가로";
			this.radioButton66.UseVisualStyleBackColor = true;
			this.radioButton67.AutoSize = true;
			this.radioButton67.Checked = true;
			this.radioButton67.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton67.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton67.Location = new System.Drawing.Point(68, 63);
			this.radioButton67.Name = "radioButton67";
			this.radioButton67.Size = new System.Drawing.Size(60, 25);
			this.radioButton67.TabIndex = 1;
			this.radioButton67.TabStop = true;
			this.radioButton67.Text = "세로";
			this.radioButton67.UseVisualStyleBackColor = true;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(12, 12);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(250, 25);
			this.label5.TabIndex = 0;
			this.label5.Text = "▶ 영가 위패, 축원, 등표 인쇄";
			this.panel5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel5.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel5.Controls.Add(this.radioButton31);
			this.panel5.Controls.Add(this.radioButton30);
			this.panel5.Controls.Add(this.label15);
			this.panel5.Controls.Add(this.comboBox16);
			this.panel5.Controls.Add(this.comboBox10);
			this.panel5.Controls.Add(this.comboBox9);
			this.panel5.Controls.Add(this.comboBox8);
			this.panel5.Controls.Add(this.radioButton24);
			this.panel5.Location = new System.Drawing.Point(264, -1);
			this.panel5.Name = "panel5";
			this.panel5.Size = new System.Drawing.Size(244, 285);
			this.panel5.TabIndex = 9;
			this.radioButton31.AutoSize = true;
			this.radioButton31.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton31.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton31.Location = new System.Drawing.Point(55, 77);
			this.radioButton31.Name = "radioButton31";
			this.radioButton31.Size = new System.Drawing.Size(60, 25);
			this.radioButton31.TabIndex = 2;
			this.radioButton31.Text = "선택";
			this.radioButton31.UseVisualStyleBackColor = true;
			this.radioButton31.CheckedChanged += new System.EventHandler(this.radioButton31_CheckedChanged);
			this.radioButton30.AutoSize = true;
			this.radioButton30.Checked = true;
			this.radioButton30.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton30.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton30.Location = new System.Drawing.Point(55, 47);
			this.radioButton30.Name = "radioButton30";
			this.radioButton30.Size = new System.Drawing.Size(92, 25);
			this.radioButton30.TabIndex = 1;
			this.radioButton30.TabStop = true;
			this.radioButton30.Text = "선택없이";
			this.radioButton30.UseVisualStyleBackColor = true;
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label15.Location = new System.Drawing.Point(13, 13);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(114, 25);
			this.label15.TabIndex = 0;
			this.label15.Text = "▶ 영가 선택";
			this.comboBox16.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox16.FormattingEnabled = true;
			this.comboBox16.Items.AddRange(new object[3] { "일반", "연등", "영가" });
			this.comboBox16.Location = new System.Drawing.Point(55, 105);
			this.comboBox16.Name = "comboBox16";
			this.comboBox16.Size = new System.Drawing.Size(60, 23);
			this.comboBox16.TabIndex = 4;
			this.comboBox16.Visible = false;
			this.comboBox16.SelectedIndexChanged += new System.EventHandler(this.comboBox16_SelectedIndexChanged);
			this.comboBox10.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox10.FormattingEnabled = true;
			this.comboBox10.Location = new System.Drawing.Point(55, 162);
			this.comboBox10.Name = "comboBox10";
			this.comboBox10.Size = new System.Drawing.Size(60, 23);
			this.comboBox10.TabIndex = 7;
			this.comboBox10.Visible = false;
			this.comboBox9.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox9.FormattingEnabled = true;
			this.comboBox9.Location = new System.Drawing.Point(55, 133);
			this.comboBox9.Name = "comboBox9";
			this.comboBox9.Size = new System.Drawing.Size(154, 23);
			this.comboBox9.TabIndex = 6;
			this.comboBox9.Visible = false;
			this.comboBox9.SelectedIndexChanged += new System.EventHandler(this.comboBox9_SelectedIndexChanged);
			this.comboBox8.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox8.FormattingEnabled = true;
			this.comboBox8.Location = new System.Drawing.Point(121, 105);
			this.comboBox8.Name = "comboBox8";
			this.comboBox8.Size = new System.Drawing.Size(60, 23);
			this.comboBox8.TabIndex = 5;
			this.comboBox8.Visible = false;
			this.comboBox8.SelectedIndexChanged += new System.EventHandler(this.comboBox8_SelectedIndexChanged);
			this.radioButton24.AutoSize = true;
			this.radioButton24.Location = new System.Drawing.Point(133, 13);
			this.radioButton24.Name = "radioButton24";
			this.radioButton24.Size = new System.Drawing.Size(102, 23);
			this.radioButton24.TabIndex = 3;
			this.radioButton24.Text = "복위별 위패";
			this.radioButton24.UseVisualStyleBackColor = true;
			this.radioButton24.Visible = false;
			this.radioButton29.AutoSize = true;
			this.radioButton29.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton29.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton29.Location = new System.Drawing.Point(45, 256);
			this.radioButton29.Name = "radioButton29";
			this.radioButton29.Size = new System.Drawing.Size(152, 25);
			this.radioButton29.TabIndex = 8;
			this.radioButton29.Text = "영가 양면등표 小";
			this.radioButton29.UseVisualStyleBackColor = true;
			this.radioButton29.CheckedChanged += new System.EventHandler(this.radioButton29_CheckedChanged);
			this.radioButton28.AutoSize = true;
			this.radioButton28.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton28.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton28.Location = new System.Drawing.Point(45, 226);
			this.radioButton28.Name = "radioButton28";
			this.radioButton28.Size = new System.Drawing.Size(152, 25);
			this.radioButton28.TabIndex = 7;
			this.radioButton28.Text = "영가 양면등표 中";
			this.radioButton28.UseVisualStyleBackColor = true;
			this.radioButton28.CheckedChanged += new System.EventHandler(this.radioButton28_CheckedChanged);
			this.radioButton27.AutoSize = true;
			this.radioButton27.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton27.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton27.Location = new System.Drawing.Point(45, 196);
			this.radioButton27.Name = "radioButton27";
			this.radioButton27.Size = new System.Drawing.Size(152, 25);
			this.radioButton27.TabIndex = 6;
			this.radioButton27.Text = "영가 양면등표 大";
			this.radioButton27.UseVisualStyleBackColor = true;
			this.radioButton27.CheckedChanged += new System.EventHandler(this.radioButton27_CheckedChanged);
			this.radioButton26.AutoSize = true;
			this.radioButton26.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton26.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton26.Location = new System.Drawing.Point(45, 166);
			this.radioButton26.Name = "radioButton26";
			this.radioButton26.Size = new System.Drawing.Size(123, 25);
			this.radioButton26.TabIndex = 5;
			this.radioButton26.Text = "영가 B천혼문";
			this.radioButton26.UseVisualStyleBackColor = true;
			this.radioButton25.AutoSize = true;
			this.radioButton25.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton25.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton25.Location = new System.Drawing.Point(45, 136);
			this.radioButton25.Name = "radioButton25";
			this.radioButton25.Size = new System.Drawing.Size(125, 25);
			this.radioButton25.TabIndex = 4;
			this.radioButton25.Text = "영가 A천혼문";
			this.radioButton25.UseVisualStyleBackColor = true;
			this.radioButton23.AutoSize = true;
			this.radioButton23.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton23.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton23.Location = new System.Drawing.Point(45, 106);
			this.radioButton23.Name = "radioButton23";
			this.radioButton23.Size = new System.Drawing.Size(82, 25);
			this.radioButton23.TabIndex = 3;
			this.radioButton23.Text = "위패 小";
			this.radioButton23.UseVisualStyleBackColor = true;
			this.radioButton22.AutoSize = true;
			this.radioButton22.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton22.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton22.Location = new System.Drawing.Point(45, 76);
			this.radioButton22.Name = "radioButton22";
			this.radioButton22.Size = new System.Drawing.Size(82, 25);
			this.radioButton22.TabIndex = 2;
			this.radioButton22.Text = "위패 中";
			this.radioButton22.UseVisualStyleBackColor = true;
			this.radioButton21.AutoSize = true;
			this.radioButton21.Checked = true;
			this.radioButton21.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton21.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton21.Location = new System.Drawing.Point(45, 46);
			this.radioButton21.Name = "radioButton21";
			this.radioButton21.Size = new System.Drawing.Size(82, 25);
			this.radioButton21.TabIndex = 1;
			this.radioButton21.TabStop = true;
			this.radioButton21.Text = "위패 大";
			this.radioButton21.UseVisualStyleBackColor = true;
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox1.Location = new System.Drawing.Point(45, 46);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(450, 29);
			this.textBox1.TabIndex = 1;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(12, 12);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(90, 25);
			this.label6.TabIndex = 0;
			this.label6.Text = "▶ 기도문";
			this.checkBox4.AutoSize = true;
			this.checkBox4.BackColor = System.Drawing.Color.Transparent;
			this.checkBox4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.checkBox4.Location = new System.Drawing.Point(31, 755);
			this.checkBox4.Name = "checkBox4";
			this.checkBox4.Size = new System.Drawing.Size(229, 25);
			this.checkBox4.TabIndex = 23;
			this.checkBox4.Text = "분가 처리된 가족 모두 인쇄";
			this.checkBox4.UseVisualStyleBackColor = false;
			this.button6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button6.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.FlatAppearance.BorderSize = 0;
			this.button6.ForeColor = System.Drawing.Color.Black;
			this.button6.Location = new System.Drawing.Point(130, 528);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(80, 31);
			this.button6.TabIndex = 24;
			this.button6.Text = "편지설정";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.button71.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button71.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button71.FlatAppearance.BorderSize = 0;
			this.button71.ForeColor = System.Drawing.Color.Black;
			this.button71.Location = new System.Drawing.Point(786, 774);
			this.button71.Name = "button71";
			this.button71.Size = new System.Drawing.Size(100, 36);
			this.button71.TabIndex = 98;
			this.button71.Text = "미리보기";
			this.button71.UseVisualStyleBackColor = false;
			this.button71.Click += new System.EventHandler(this.button71_Click);
			this.panel7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel7.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel7.Controls.Add(this.checkBox3);
			this.panel7.Controls.Add(this.radioButton36);
			this.panel7.Controls.Add(this.radioButton35);
			this.panel7.Controls.Add(this.radioButton33);
			this.panel7.Controls.Add(this.radioButton34);
			this.panel7.Controls.Add(this.label8);
			this.panel7.Location = new System.Drawing.Point(619, 379);
			this.panel7.Name = "panel7";
			this.panel7.Size = new System.Drawing.Size(233, 241);
			this.panel7.TabIndex = 32;
			this.panel7.Visible = false;
			this.checkBox3.AutoSize = true;
			this.checkBox3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.checkBox3.Location = new System.Drawing.Point(158, 46);
			this.checkBox3.Name = "checkBox3";
			this.checkBox3.Size = new System.Drawing.Size(54, 25);
			this.checkBox3.TabIndex = 5;
			this.checkBox3.Text = "2단";
			this.checkBox3.UseVisualStyleBackColor = true;
			this.radioButton36.AutoSize = true;
			this.radioButton36.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton36.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton36.Location = new System.Drawing.Point(45, 136);
			this.radioButton36.Name = "radioButton36";
			this.radioButton36.Size = new System.Drawing.Size(172, 25);
			this.radioButton36.TabIndex = 4;
			this.radioButton36.Text = "A4용지 스티카 라벨";
			this.radioButton36.UseVisualStyleBackColor = true;
			this.radioButton36.CheckedChanged += new System.EventHandler(this.radioButton36_CheckedChanged);
			this.radioButton35.AutoSize = true;
			this.radioButton35.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton35.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton35.Location = new System.Drawing.Point(45, 106);
			this.radioButton35.Name = "radioButton35";
			this.radioButton35.Size = new System.Drawing.Size(60, 25);
			this.radioButton35.TabIndex = 3;
			this.radioButton35.Text = "엽서";
			this.radioButton35.UseVisualStyleBackColor = true;
			this.radioButton35.CheckedChanged += new System.EventHandler(this.radioButton35_CheckedChanged);
			this.radioButton33.AutoSize = true;
			this.radioButton33.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton33.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton33.Location = new System.Drawing.Point(45, 76);
			this.radioButton33.Name = "radioButton33";
			this.radioButton33.Size = new System.Drawing.Size(108, 25);
			this.radioButton33.TabIndex = 2;
			this.radioButton33.Text = "받는사람만";
			this.radioButton33.UseVisualStyleBackColor = true;
			this.radioButton33.CheckedChanged += new System.EventHandler(this.radioButton33_CheckedChanged);
			this.radioButton34.AutoSize = true;
			this.radioButton34.Checked = true;
			this.radioButton34.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton34.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton34.Location = new System.Drawing.Point(45, 46);
			this.radioButton34.Name = "radioButton34";
			this.radioButton34.Size = new System.Drawing.Size(76, 25);
			this.radioButton34.TabIndex = 1;
			this.radioButton34.TabStop = true;
			this.radioButton34.Text = "백봉투";
			this.radioButton34.UseVisualStyleBackColor = true;
			this.radioButton34.CheckedChanged += new System.EventHandler(this.radioButton34_CheckedChanged);
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label8.Location = new System.Drawing.Point(12, 12);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(150, 25);
			this.label8.TabIndex = 0;
			this.label8.Text = "▶ 우편 양식선택";
			this.panel12.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel12.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel12.Controls.Add(this.radioButton60);
			this.panel12.Controls.Add(this.radioButton61);
			this.panel12.Controls.Add(this.label12);
			this.panel12.Location = new System.Drawing.Point(541, 127);
			this.panel12.Name = "panel12";
			this.panel12.Size = new System.Drawing.Size(260, 166);
			this.panel12.TabIndex = 35;
			this.panel12.Visible = false;
			this.radioButton60.AutoSize = true;
			this.radioButton60.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton60.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton60.Location = new System.Drawing.Point(45, 76);
			this.radioButton60.Name = "radioButton60";
			this.radioButton60.Size = new System.Drawing.Size(155, 25);
			this.radioButton60.TabIndex = 2;
			this.radioButton60.Text = "3년단위 수납카드";
			this.radioButton60.UseVisualStyleBackColor = true;
			this.radioButton61.AutoSize = true;
			this.radioButton61.Checked = true;
			this.radioButton61.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton61.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton61.Location = new System.Drawing.Point(45, 46);
			this.radioButton61.Name = "radioButton61";
			this.radioButton61.Size = new System.Drawing.Size(155, 25);
			this.radioButton61.TabIndex = 1;
			this.radioButton61.TabStop = true;
			this.radioButton61.Text = "1년단위 수납카드";
			this.radioButton61.UseVisualStyleBackColor = true;
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label12.Location = new System.Drawing.Point(12, 12);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(186, 25);
			this.label12.TabIndex = 0;
			this.label12.Text = "▶ 회비수납카드 인쇄";
			this.radioButton59.AutoSize = true;
			this.radioButton59.BackColor = System.Drawing.Color.Transparent;
			this.radioButton59.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton59.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton59.Location = new System.Drawing.Point(31, 589);
			this.radioButton59.Name = "radioButton59";
			this.radioButton59.Size = new System.Drawing.Size(162, 25);
			this.radioButton59.TabIndex = 19;
			this.radioButton59.Text = "회비수납카드 인쇄";
			this.radioButton59.UseVisualStyleBackColor = false;
			this.radioButton59.CheckedChanged += new System.EventHandler(this.radioButton59_CheckedChanged);
			this.radioButton58.AutoSize = true;
			this.radioButton58.BackColor = System.Drawing.Color.Transparent;
			this.radioButton58.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton58.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton58.Location = new System.Drawing.Point(31, 559);
			this.radioButton58.Name = "radioButton58";
			this.radioButton58.Size = new System.Drawing.Size(76, 25);
			this.radioButton58.TabIndex = 18;
			this.radioButton58.Text = "인등표";
			this.radioButton58.UseVisualStyleBackColor = false;
			this.radioButton58.CheckedChanged += new System.EventHandler(this.radioButton58_CheckedChanged);
			this.panel9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel9.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel9.Controls.Add(this.panel32);
			this.panel9.Controls.Add(this.panel11);
			this.panel9.Controls.Add(this.panel10);
			this.panel9.Controls.Add(this.label11);
			this.panel9.Controls.Add(this.label10);
			this.panel9.Location = new System.Drawing.Point(858, 379);
			this.panel9.Name = "panel9";
			this.panel9.Size = new System.Drawing.Size(259, 241);
			this.panel9.TabIndex = 34;
			this.panel9.Visible = false;
			this.panel32.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel32.Controls.Add(this.outpLct3_27);
			this.panel32.Controls.Add(this.outpLct3_26);
			this.panel32.Controls.Add(this.outpLct3_25);
			this.panel32.Controls.Add(this.outpLct3_24);
			this.panel32.Controls.Add(this.outpLct3_23);
			this.panel32.Controls.Add(this.outpLct3_22);
			this.panel32.Controls.Add(this.outpLct3_21);
			this.panel32.Controls.Add(this.outpLct3_20);
			this.panel32.Controls.Add(this.outpLct3_19);
			this.panel32.Controls.Add(this.outpLct3_18);
			this.panel32.Controls.Add(this.outpLct3_17);
			this.panel32.Controls.Add(this.outpLct3_16);
			this.panel32.Controls.Add(this.outpLct3_15);
			this.panel32.Controls.Add(this.outpLct3_14);
			this.panel32.Controls.Add(this.outpLct3_13);
			this.panel32.Controls.Add(this.outpLct3_12);
			this.panel32.Controls.Add(this.outpLct3_11);
			this.panel32.Controls.Add(this.outpLct3_10);
			this.panel32.Controls.Add(this.outpLct3_9);
			this.panel32.Controls.Add(this.outpLct3_8);
			this.panel32.Controls.Add(this.outpLct3_7);
			this.panel32.Controls.Add(this.outpLct3_6);
			this.panel32.Controls.Add(this.outpLct3_5);
			this.panel32.Controls.Add(this.outpLct3_4);
			this.panel32.Controls.Add(this.outpLct3_3);
			this.panel32.Controls.Add(this.outpLct3_2);
			this.panel32.Controls.Add(this.outpLct3_1);
			this.panel32.Location = new System.Drawing.Point(202, 173);
			this.panel32.Name = "panel32";
			this.panel32.Size = new System.Drawing.Size(80, 179);
			this.panel32.TabIndex = 4;
			this.outpLct3_27.AutoSize = true;
			this.outpLct3_27.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_27.Location = new System.Drawing.Point(54, 154);
			this.outpLct3_27.Name = "outpLct3_27";
			this.outpLct3_27.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_27.TabIndex = 26;
			this.outpLct3_27.UseVisualStyleBackColor = true;
			this.outpLct3_26.AutoSize = true;
			this.outpLct3_26.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_26.Location = new System.Drawing.Point(32, 154);
			this.outpLct3_26.Name = "outpLct3_26";
			this.outpLct3_26.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_26.TabIndex = 25;
			this.outpLct3_26.UseVisualStyleBackColor = true;
			this.outpLct3_25.AutoSize = true;
			this.outpLct3_25.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_25.Location = new System.Drawing.Point(10, 154);
			this.outpLct3_25.Name = "outpLct3_25";
			this.outpLct3_25.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_25.TabIndex = 24;
			this.outpLct3_25.UseVisualStyleBackColor = true;
			this.outpLct3_24.AutoSize = true;
			this.outpLct3_24.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_24.Location = new System.Drawing.Point(54, 136);
			this.outpLct3_24.Name = "outpLct3_24";
			this.outpLct3_24.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_24.TabIndex = 23;
			this.outpLct3_24.UseVisualStyleBackColor = true;
			this.outpLct3_23.AutoSize = true;
			this.outpLct3_23.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_23.Location = new System.Drawing.Point(32, 136);
			this.outpLct3_23.Name = "outpLct3_23";
			this.outpLct3_23.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_23.TabIndex = 22;
			this.outpLct3_23.UseVisualStyleBackColor = true;
			this.outpLct3_22.AutoSize = true;
			this.outpLct3_22.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_22.Location = new System.Drawing.Point(10, 136);
			this.outpLct3_22.Name = "outpLct3_22";
			this.outpLct3_22.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_22.TabIndex = 21;
			this.outpLct3_22.UseVisualStyleBackColor = true;
			this.outpLct3_21.AutoSize = true;
			this.outpLct3_21.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_21.Location = new System.Drawing.Point(54, 118);
			this.outpLct3_21.Name = "outpLct3_21";
			this.outpLct3_21.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_21.TabIndex = 20;
			this.outpLct3_21.UseVisualStyleBackColor = true;
			this.outpLct3_20.AutoSize = true;
			this.outpLct3_20.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_20.Location = new System.Drawing.Point(32, 118);
			this.outpLct3_20.Name = "outpLct3_20";
			this.outpLct3_20.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_20.TabIndex = 19;
			this.outpLct3_20.UseVisualStyleBackColor = true;
			this.outpLct3_19.AutoSize = true;
			this.outpLct3_19.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_19.Location = new System.Drawing.Point(10, 118);
			this.outpLct3_19.Name = "outpLct3_19";
			this.outpLct3_19.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_19.TabIndex = 18;
			this.outpLct3_19.UseVisualStyleBackColor = true;
			this.outpLct3_18.AutoSize = true;
			this.outpLct3_18.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_18.Location = new System.Drawing.Point(54, 100);
			this.outpLct3_18.Name = "outpLct3_18";
			this.outpLct3_18.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_18.TabIndex = 17;
			this.outpLct3_18.UseVisualStyleBackColor = true;
			this.outpLct3_17.AutoSize = true;
			this.outpLct3_17.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_17.Location = new System.Drawing.Point(32, 100);
			this.outpLct3_17.Name = "outpLct3_17";
			this.outpLct3_17.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_17.TabIndex = 16;
			this.outpLct3_17.UseVisualStyleBackColor = true;
			this.outpLct3_16.AutoSize = true;
			this.outpLct3_16.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_16.Location = new System.Drawing.Point(10, 100);
			this.outpLct3_16.Name = "outpLct3_16";
			this.outpLct3_16.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_16.TabIndex = 15;
			this.outpLct3_16.UseVisualStyleBackColor = true;
			this.outpLct3_15.AutoSize = true;
			this.outpLct3_15.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_15.Location = new System.Drawing.Point(54, 82);
			this.outpLct3_15.Name = "outpLct3_15";
			this.outpLct3_15.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_15.TabIndex = 14;
			this.outpLct3_15.UseVisualStyleBackColor = true;
			this.outpLct3_14.AutoSize = true;
			this.outpLct3_14.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_14.Location = new System.Drawing.Point(32, 82);
			this.outpLct3_14.Name = "outpLct3_14";
			this.outpLct3_14.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_14.TabIndex = 13;
			this.outpLct3_14.UseVisualStyleBackColor = true;
			this.outpLct3_13.AutoSize = true;
			this.outpLct3_13.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_13.Location = new System.Drawing.Point(10, 82);
			this.outpLct3_13.Name = "outpLct3_13";
			this.outpLct3_13.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_13.TabIndex = 12;
			this.outpLct3_13.UseVisualStyleBackColor = true;
			this.outpLct3_12.AutoSize = true;
			this.outpLct3_12.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_12.Location = new System.Drawing.Point(54, 64);
			this.outpLct3_12.Name = "outpLct3_12";
			this.outpLct3_12.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_12.TabIndex = 11;
			this.outpLct3_12.UseVisualStyleBackColor = true;
			this.outpLct3_11.AutoSize = true;
			this.outpLct3_11.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_11.Location = new System.Drawing.Point(32, 64);
			this.outpLct3_11.Name = "outpLct3_11";
			this.outpLct3_11.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_11.TabIndex = 10;
			this.outpLct3_11.UseVisualStyleBackColor = true;
			this.outpLct3_10.AutoSize = true;
			this.outpLct3_10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_10.Location = new System.Drawing.Point(10, 64);
			this.outpLct3_10.Name = "outpLct3_10";
			this.outpLct3_10.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_10.TabIndex = 9;
			this.outpLct3_10.UseVisualStyleBackColor = true;
			this.outpLct3_9.AutoSize = true;
			this.outpLct3_9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_9.Location = new System.Drawing.Point(54, 46);
			this.outpLct3_9.Name = "outpLct3_9";
			this.outpLct3_9.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_9.TabIndex = 8;
			this.outpLct3_9.UseVisualStyleBackColor = true;
			this.outpLct3_8.AutoSize = true;
			this.outpLct3_8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_8.Location = new System.Drawing.Point(32, 46);
			this.outpLct3_8.Name = "outpLct3_8";
			this.outpLct3_8.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_8.TabIndex = 7;
			this.outpLct3_8.UseVisualStyleBackColor = true;
			this.outpLct3_7.AutoSize = true;
			this.outpLct3_7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_7.Location = new System.Drawing.Point(10, 46);
			this.outpLct3_7.Name = "outpLct3_7";
			this.outpLct3_7.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_7.TabIndex = 6;
			this.outpLct3_7.UseVisualStyleBackColor = true;
			this.outpLct3_6.AutoSize = true;
			this.outpLct3_6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_6.Location = new System.Drawing.Point(54, 28);
			this.outpLct3_6.Name = "outpLct3_6";
			this.outpLct3_6.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_6.TabIndex = 5;
			this.outpLct3_6.UseVisualStyleBackColor = true;
			this.outpLct3_5.AutoSize = true;
			this.outpLct3_5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_5.Location = new System.Drawing.Point(32, 28);
			this.outpLct3_5.Name = "outpLct3_5";
			this.outpLct3_5.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_5.TabIndex = 4;
			this.outpLct3_5.UseVisualStyleBackColor = true;
			this.outpLct3_4.AutoSize = true;
			this.outpLct3_4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_4.Location = new System.Drawing.Point(10, 28);
			this.outpLct3_4.Name = "outpLct3_4";
			this.outpLct3_4.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_4.TabIndex = 3;
			this.outpLct3_4.UseVisualStyleBackColor = true;
			this.outpLct3_3.AutoSize = true;
			this.outpLct3_3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_3.Location = new System.Drawing.Point(54, 10);
			this.outpLct3_3.Name = "outpLct3_3";
			this.outpLct3_3.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_3.TabIndex = 2;
			this.outpLct3_3.UseVisualStyleBackColor = true;
			this.outpLct3_2.AutoSize = true;
			this.outpLct3_2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_2.Location = new System.Drawing.Point(32, 10);
			this.outpLct3_2.Name = "outpLct3_2";
			this.outpLct3_2.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_2.TabIndex = 1;
			this.outpLct3_2.UseVisualStyleBackColor = true;
			this.outpLct3_1.AutoSize = true;
			this.outpLct3_1.Checked = true;
			this.outpLct3_1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct3_1.Location = new System.Drawing.Point(10, 10);
			this.outpLct3_1.Name = "outpLct3_1";
			this.outpLct3_1.Size = new System.Drawing.Size(14, 13);
			this.outpLct3_1.TabIndex = 0;
			this.outpLct3_1.TabStop = true;
			this.outpLct3_1.UseVisualStyleBackColor = true;
			this.panel11.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel11.Controls.Add(this.outpLct2_18);
			this.panel11.Controls.Add(this.outpLct2_16);
			this.panel11.Controls.Add(this.outpLct2_14);
			this.panel11.Controls.Add(this.outpLct2_17);
			this.panel11.Controls.Add(this.outpLct2_15);
			this.panel11.Controls.Add(this.outpLct2_13);
			this.panel11.Controls.Add(this.outpLct2_12);
			this.panel11.Controls.Add(this.outpLct2_10);
			this.panel11.Controls.Add(this.outpLct2_8);
			this.panel11.Controls.Add(this.outpLct2_11);
			this.panel11.Controls.Add(this.outpLct2_9);
			this.panel11.Controls.Add(this.outpLct2_7);
			this.panel11.Controls.Add(this.outpLct2_6);
			this.panel11.Controls.Add(this.outpLct2_4);
			this.panel11.Controls.Add(this.outpLct2_2);
			this.panel11.Controls.Add(this.outpLct2_5);
			this.panel11.Controls.Add(this.outpLct2_3);
			this.panel11.Controls.Add(this.outpLct2_1);
			this.panel11.Location = new System.Drawing.Point(132, 46);
			this.panel11.Name = "panel11";
			this.panel11.Size = new System.Drawing.Size(68, 177);
			this.panel11.TabIndex = 3;
			this.outpLct2_18.AutoSize = true;
			this.outpLct2_18.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_18.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_18.Location = new System.Drawing.Point(37, 154);
			this.outpLct2_18.Name = "outpLct2_18";
			this.outpLct2_18.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_18.TabIndex = 17;
			this.outpLct2_18.UseVisualStyleBackColor = true;
			this.outpLct2_16.AutoSize = true;
			this.outpLct2_16.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_16.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_16.Location = new System.Drawing.Point(37, 136);
			this.outpLct2_16.Name = "outpLct2_16";
			this.outpLct2_16.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_16.TabIndex = 15;
			this.outpLct2_16.UseVisualStyleBackColor = true;
			this.outpLct2_14.AutoSize = true;
			this.outpLct2_14.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_14.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_14.Location = new System.Drawing.Point(37, 118);
			this.outpLct2_14.Name = "outpLct2_14";
			this.outpLct2_14.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_14.TabIndex = 13;
			this.outpLct2_14.UseVisualStyleBackColor = true;
			this.outpLct2_17.AutoSize = true;
			this.outpLct2_17.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_17.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_17.Location = new System.Drawing.Point(17, 154);
			this.outpLct2_17.Name = "outpLct2_17";
			this.outpLct2_17.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_17.TabIndex = 16;
			this.outpLct2_17.UseVisualStyleBackColor = true;
			this.outpLct2_15.AutoSize = true;
			this.outpLct2_15.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_15.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_15.Location = new System.Drawing.Point(17, 136);
			this.outpLct2_15.Name = "outpLct2_15";
			this.outpLct2_15.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_15.TabIndex = 14;
			this.outpLct2_15.UseVisualStyleBackColor = true;
			this.outpLct2_13.AutoSize = true;
			this.outpLct2_13.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_13.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_13.Location = new System.Drawing.Point(17, 118);
			this.outpLct2_13.Name = "outpLct2_13";
			this.outpLct2_13.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_13.TabIndex = 12;
			this.outpLct2_13.UseVisualStyleBackColor = true;
			this.outpLct2_12.AutoSize = true;
			this.outpLct2_12.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_12.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_12.Location = new System.Drawing.Point(37, 100);
			this.outpLct2_12.Name = "outpLct2_12";
			this.outpLct2_12.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_12.TabIndex = 11;
			this.outpLct2_12.UseVisualStyleBackColor = true;
			this.outpLct2_10.AutoSize = true;
			this.outpLct2_10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_10.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_10.Location = new System.Drawing.Point(37, 82);
			this.outpLct2_10.Name = "outpLct2_10";
			this.outpLct2_10.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_10.TabIndex = 9;
			this.outpLct2_10.UseVisualStyleBackColor = true;
			this.outpLct2_8.AutoSize = true;
			this.outpLct2_8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_8.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_8.Location = new System.Drawing.Point(37, 64);
			this.outpLct2_8.Name = "outpLct2_8";
			this.outpLct2_8.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_8.TabIndex = 7;
			this.outpLct2_8.UseVisualStyleBackColor = true;
			this.outpLct2_11.AutoSize = true;
			this.outpLct2_11.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_11.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_11.Location = new System.Drawing.Point(17, 100);
			this.outpLct2_11.Name = "outpLct2_11";
			this.outpLct2_11.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_11.TabIndex = 10;
			this.outpLct2_11.UseVisualStyleBackColor = true;
			this.outpLct2_9.AutoSize = true;
			this.outpLct2_9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_9.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_9.Location = new System.Drawing.Point(17, 82);
			this.outpLct2_9.Name = "outpLct2_9";
			this.outpLct2_9.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_9.TabIndex = 8;
			this.outpLct2_9.UseVisualStyleBackColor = true;
			this.outpLct2_7.AutoSize = true;
			this.outpLct2_7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_7.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_7.Location = new System.Drawing.Point(17, 64);
			this.outpLct2_7.Name = "outpLct2_7";
			this.outpLct2_7.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_7.TabIndex = 6;
			this.outpLct2_7.UseVisualStyleBackColor = true;
			this.outpLct2_6.AutoSize = true;
			this.outpLct2_6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_6.Location = new System.Drawing.Point(37, 46);
			this.outpLct2_6.Name = "outpLct2_6";
			this.outpLct2_6.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_6.TabIndex = 5;
			this.outpLct2_6.UseVisualStyleBackColor = true;
			this.outpLct2_4.AutoSize = true;
			this.outpLct2_4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_4.Location = new System.Drawing.Point(37, 28);
			this.outpLct2_4.Name = "outpLct2_4";
			this.outpLct2_4.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_4.TabIndex = 3;
			this.outpLct2_4.UseVisualStyleBackColor = true;
			this.outpLct2_2.AutoSize = true;
			this.outpLct2_2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_2.Location = new System.Drawing.Point(37, 10);
			this.outpLct2_2.Name = "outpLct2_2";
			this.outpLct2_2.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_2.TabIndex = 1;
			this.outpLct2_2.UseVisualStyleBackColor = true;
			this.outpLct2_5.AutoSize = true;
			this.outpLct2_5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_5.Location = new System.Drawing.Point(17, 46);
			this.outpLct2_5.Name = "outpLct2_5";
			this.outpLct2_5.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_5.TabIndex = 4;
			this.outpLct2_5.UseVisualStyleBackColor = true;
			this.outpLct2_3.AutoSize = true;
			this.outpLct2_3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_3.Location = new System.Drawing.Point(17, 28);
			this.outpLct2_3.Name = "outpLct2_3";
			this.outpLct2_3.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_3.TabIndex = 2;
			this.outpLct2_3.UseVisualStyleBackColor = true;
			this.outpLct2_1.AutoSize = true;
			this.outpLct2_1.Checked = true;
			this.outpLct2_1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.outpLct2_1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.outpLct2_1.Location = new System.Drawing.Point(17, 10);
			this.outpLct2_1.Name = "outpLct2_1";
			this.outpLct2_1.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_1.TabIndex = 0;
			this.outpLct2_1.TabStop = true;
			this.outpLct2_1.UseVisualStyleBackColor = true;
			this.panel10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel10.Controls.Add(this.radioButton77);
			this.panel10.Controls.Add(this.radioButton39);
			this.panel10.Controls.Add(this.radioButton38);
			this.panel10.Controls.Add(this.radioButton37);
			this.panel10.Location = new System.Drawing.Point(45, 46);
			this.panel10.Name = "panel10";
			this.panel10.Size = new System.Drawing.Size(68, 121);
			this.panel10.TabIndex = 1;
			this.radioButton77.AutoSize = true;
			this.radioButton77.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton77.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton77.Location = new System.Drawing.Point(3, 93);
			this.radioButton77.Name = "radioButton77";
			this.radioButton77.Size = new System.Drawing.Size(62, 25);
			this.radioButton77.TabIndex = 3;
			this.radioButton77.Text = "21매";
			this.radioButton77.UseVisualStyleBackColor = true;
			this.radioButton77.CheckedChanged += new System.EventHandler(this.radioButton77_CheckedChanged);
			this.radioButton39.AutoSize = true;
			this.radioButton39.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton39.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton39.Location = new System.Drawing.Point(3, 63);
			this.radioButton39.Name = "radioButton39";
			this.radioButton39.Size = new System.Drawing.Size(62, 25);
			this.radioButton39.TabIndex = 2;
			this.radioButton39.Text = "18매";
			this.radioButton39.UseVisualStyleBackColor = true;
			this.radioButton39.CheckedChanged += new System.EventHandler(this.radioButton39_CheckedChanged);
			this.radioButton38.AutoSize = true;
			this.radioButton38.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton38.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton38.Location = new System.Drawing.Point(3, 33);
			this.radioButton38.Name = "radioButton38";
			this.radioButton38.Size = new System.Drawing.Size(62, 25);
			this.radioButton38.TabIndex = 1;
			this.radioButton38.Text = "16매";
			this.radioButton38.UseVisualStyleBackColor = true;
			this.radioButton38.CheckedChanged += new System.EventHandler(this.radioButton38_CheckedChanged);
			this.radioButton37.AutoSize = true;
			this.radioButton37.Checked = true;
			this.radioButton37.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton37.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton37.Location = new System.Drawing.Point(3, 3);
			this.radioButton37.Name = "radioButton37";
			this.radioButton37.Size = new System.Drawing.Size(62, 25);
			this.radioButton37.TabIndex = 0;
			this.radioButton37.TabStop = true;
			this.radioButton37.Text = "14매";
			this.radioButton37.UseVisualStyleBackColor = true;
			this.radioButton37.CheckedChanged += new System.EventHandler(this.radioButton37_CheckedChanged);
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label11.Location = new System.Drawing.Point(125, 12);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(84, 25);
			this.label11.TabIndex = 2;
			this.label11.Text = "출력위치";
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(12, 12);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(108, 25);
			this.label10.TabIndex = 0;
			this.label10.Text = "▶ 라벨매수";
			this.panel8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel8.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel8.Controls.Add(this.textBox3);
			this.panel8.Controls.Add(this.label9);
			this.panel8.Location = new System.Drawing.Point(619, 626);
			this.panel8.Name = "panel8";
			this.panel8.Size = new System.Drawing.Size(509, 89);
			this.panel8.TabIndex = 33;
			this.panel8.Visible = false;
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox3.Location = new System.Drawing.Point(45, 46);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(450, 29);
			this.textBox3.TabIndex = 1;
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label9.Location = new System.Drawing.Point(12, 12);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(306, 25);
			this.label9.TabIndex = 0;
			this.label9.Text = "▶ 우편봉투에 간단한 안내문구 넣기";
			this.radioButton32.AutoSize = true;
			this.radioButton32.BackColor = System.Drawing.Color.Transparent;
			this.radioButton32.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton32.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton32.Location = new System.Drawing.Point(31, 499);
			this.radioButton32.Name = "radioButton32";
			this.radioButton32.Size = new System.Drawing.Size(214, 25);
			this.radioButton32.TabIndex = 16;
			this.radioButton32.Text = "우편봉투, 엽서, 라벨 인쇄";
			this.radioButton32.UseVisualStyleBackColor = false;
			this.radioButton32.CheckedChanged += new System.EventHandler(this.radioButton32_CheckedChanged);
			this.radioButton20.AutoSize = true;
			this.radioButton20.BackColor = System.Drawing.Color.Transparent;
			this.radioButton20.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton20.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton20.Location = new System.Drawing.Point(31, 469);
			this.radioButton20.Name = "radioButton20";
			this.radioButton20.Size = new System.Drawing.Size(220, 25);
			this.radioButton20.TabIndex = 15;
			this.radioButton20.Text = "영가 위패, 축원, 등표 인쇄";
			this.radioButton20.UseVisualStyleBackColor = false;
			this.radioButton20.CheckedChanged += new System.EventHandler(this.radioButton20_CheckedChanged);
			this.radioButton13.AutoSize = true;
			this.radioButton13.BackColor = System.Drawing.Color.Transparent;
			this.radioButton13.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton13.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton13.Location = new System.Drawing.Point(31, 439);
			this.radioButton13.Name = "radioButton13";
			this.radioButton13.Size = new System.Drawing.Size(120, 25);
			this.radioButton13.TabIndex = 14;
			this.radioButton13.Text = "양면 등표 小";
			this.radioButton13.UseVisualStyleBackColor = false;
			this.radioButton13.CheckedChanged += new System.EventHandler(this.radioButton13_CheckedChanged);
			this.radioButton12.AutoSize = true;
			this.radioButton12.BackColor = System.Drawing.Color.Transparent;
			this.radioButton12.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton12.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton12.Location = new System.Drawing.Point(31, 409);
			this.radioButton12.Name = "radioButton12";
			this.radioButton12.Size = new System.Drawing.Size(120, 25);
			this.radioButton12.TabIndex = 13;
			this.radioButton12.Text = "양면 등표 中";
			this.radioButton12.UseVisualStyleBackColor = false;
			this.radioButton12.CheckedChanged += new System.EventHandler(this.radioButton12_CheckedChanged);
			this.radioButton11.AutoSize = true;
			this.radioButton11.BackColor = System.Drawing.Color.Transparent;
			this.radioButton11.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton11.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton11.Location = new System.Drawing.Point(31, 379);
			this.radioButton11.Name = "radioButton11";
			this.radioButton11.Size = new System.Drawing.Size(120, 25);
			this.radioButton11.TabIndex = 12;
			this.radioButton11.Text = "양면 등표 大";
			this.radioButton11.UseVisualStyleBackColor = false;
			this.radioButton11.CheckedChanged += new System.EventHandler(this.radioButton11_CheckedChanged);
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.FlatAppearance.BorderSize = 0;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(892, 774);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 36);
			this.button2.TabIndex = 10;
			this.button2.Text = "종 료";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderSize = 0;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(660, 774);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(120, 36);
			this.button1.TabIndex = 9;
			this.button1.Text = "우편봉투 규격";
			this.button1.UseVisualStyleBackColor = false;
			this.radioButton8.AutoSize = true;
			this.radioButton8.BackColor = System.Drawing.Color.Transparent;
			this.radioButton8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton8.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton8.Location = new System.Drawing.Point(31, 529);
			this.radioButton8.Name = "radioButton8";
			this.radioButton8.Size = new System.Drawing.Size(98, 25);
			this.radioButton8.TabIndex = 17;
			this.radioButton8.Text = "편지 인쇄";
			this.radioButton8.UseVisualStyleBackColor = false;
			this.radioButton8.CheckedChanged += new System.EventHandler(this.radioButton8_CheckedChanged);
			this.radioButton7.AutoSize = true;
			this.radioButton7.BackColor = System.Drawing.Color.Transparent;
			this.radioButton7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton7.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton7.Location = new System.Drawing.Point(31, 349);
			this.radioButton7.Name = "radioButton7";
			this.radioButton7.Size = new System.Drawing.Size(130, 25);
			this.radioButton7.TabIndex = 11;
			this.radioButton7.Text = "가로 분가축원";
			this.radioButton7.UseVisualStyleBackColor = false;
			this.radioButton7.CheckedChanged += new System.EventHandler(this.radioButton7_CheckedChanged);
			this.radioButton6.AutoSize = true;
			this.radioButton6.BackColor = System.Drawing.Color.Transparent;
			this.radioButton6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton6.Location = new System.Drawing.Point(31, 319);
			this.radioButton6.Name = "radioButton6";
			this.radioButton6.Size = new System.Drawing.Size(205, 25);
			this.radioButton6.TabIndex = 10;
			this.radioButton6.Text = "가로 小축원 (생축+영가)";
			this.radioButton6.UseVisualStyleBackColor = false;
			this.radioButton6.CheckedChanged += new System.EventHandler(this.radioButton6_CheckedChanged);
			this.radioButton5.AutoSize = true;
			this.radioButton5.BackColor = System.Drawing.Color.Transparent;
			this.radioButton5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton5.Location = new System.Drawing.Point(31, 289);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new System.Drawing.Size(178, 25);
			this.radioButton5.TabIndex = 9;
			this.radioButton5.Text = "가로 小축원 (생축만)";
			this.radioButton5.UseVisualStyleBackColor = false;
			this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton5_CheckedChanged);
			this.radioButton4.AutoSize = true;
			this.radioButton4.BackColor = System.Drawing.Color.Transparent;
			this.radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton4.Location = new System.Drawing.Point(31, 139);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(198, 25);
			this.radioButton4.TabIndex = 4;
			this.radioButton4.Text = "가로 B축원 (생축+망축)";
			this.radioButton4.UseVisualStyleBackColor = false;
			this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
			this.radioButton3.AutoSize = true;
			this.radioButton3.BackColor = System.Drawing.Color.Transparent;
			this.radioButton3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton3.Location = new System.Drawing.Point(31, 109);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(171, 25);
			this.radioButton3.TabIndex = 3;
			this.radioButton3.Text = "가로 B축원 (생축만)";
			this.radioButton3.UseVisualStyleBackColor = false;
			this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
			this.radioButton2.AutoSize = true;
			this.radioButton2.BackColor = System.Drawing.Color.Transparent;
			this.radioButton2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton2.Location = new System.Drawing.Point(31, 79);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(200, 25);
			this.radioButton2.TabIndex = 2;
			this.radioButton2.Text = "가로 A축원 (생축+망축)";
			this.radioButton2.UseVisualStyleBackColor = false;
			this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(12, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(108, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "▶ 양식설정";
			this.radioButton1.AutoSize = true;
			this.radioButton1.BackColor = System.Drawing.Color.Transparent;
			this.radioButton1.Checked = true;
			this.radioButton1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton1.Location = new System.Drawing.Point(31, 49);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(173, 25);
			this.radioButton1.TabIndex = 1;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "가로 A축원 (생축만)";
			this.radioButton1.UseVisualStyleBackColor = false;
			this.radioButton72.AutoSize = true;
			this.radioButton72.BackColor = System.Drawing.Color.Transparent;
			this.radioButton72.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton72.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton72.Location = new System.Drawing.Point(31, 259);
			this.radioButton72.Name = "radioButton72";
			this.radioButton72.Size = new System.Drawing.Size(198, 25);
			this.radioButton72.TabIndex = 8;
			this.radioButton72.Text = "세로 B축원 (생축+망축)";
			this.radioButton72.UseVisualStyleBackColor = false;
			this.radioButton72.CheckedChanged += new System.EventHandler(this.radioButton72_CheckedChanged);
			this.radioButton73.AutoSize = true;
			this.radioButton73.BackColor = System.Drawing.Color.Transparent;
			this.radioButton73.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton73.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton73.Location = new System.Drawing.Point(31, 229);
			this.radioButton73.Name = "radioButton73";
			this.radioButton73.Size = new System.Drawing.Size(171, 25);
			this.radioButton73.TabIndex = 7;
			this.radioButton73.Text = "세로 B축원 (생축만)";
			this.radioButton73.UseVisualStyleBackColor = false;
			this.radioButton73.CheckedChanged += new System.EventHandler(this.radioButton73_CheckedChanged);
			this.radioButton74.AutoSize = true;
			this.radioButton74.BackColor = System.Drawing.Color.Transparent;
			this.radioButton74.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton74.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton74.Location = new System.Drawing.Point(31, 199);
			this.radioButton74.Name = "radioButton74";
			this.radioButton74.Size = new System.Drawing.Size(200, 25);
			this.radioButton74.TabIndex = 6;
			this.radioButton74.Text = "세로 A축원 (생축+망축)";
			this.radioButton74.UseVisualStyleBackColor = false;
			this.radioButton74.CheckedChanged += new System.EventHandler(this.radioButton74_CheckedChanged);
			this.radioButton75.AutoSize = true;
			this.radioButton75.BackColor = System.Drawing.Color.Transparent;
			this.radioButton75.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton75.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.radioButton75.Location = new System.Drawing.Point(31, 169);
			this.radioButton75.Name = "radioButton75";
			this.radioButton75.Size = new System.Drawing.Size(173, 25);
			this.radioButton75.TabIndex = 5;
			this.radioButton75.Text = "세로 A축원 (생축만)";
			this.radioButton75.UseVisualStyleBackColor = false;
			this.panel18.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel18.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel18.Controls.Add(this.label6);
			this.panel18.Controls.Add(this.textBox1);
			this.panel18.Location = new System.Drawing.Point(260, 635);
			this.panel18.Name = "panel18";
			this.panel18.Size = new System.Drawing.Size(509, 89);
			this.panel18.TabIndex = 31;
			this.panel18.Visible = false;
			this.rb_DPG1.AutoSize = true;
			this.rb_DPG1.BackColor = System.Drawing.Color.Transparent;
			this.rb_DPG1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.rb_DPG1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.rb_DPG1.Location = new System.Drawing.Point(31, 680);
			this.rb_DPG1.Name = "rb_DPG1";
			this.rb_DPG1.Size = new System.Drawing.Size(92, 25);
			this.rb_DPG1.TabIndex = 22;
			this.rb_DPG1.TabStop = true;
			this.rb_DPG1.Text = "가로등표";
			this.rb_DPG1.UseVisualStyleBackColor = false;
			this.panel19.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel19.Controls.Add(this.textBox9);
			this.panel19.Controls.Add(this.checkBox1);
			this.panel19.Controls.Add(this.label21);
			this.panel19.Controls.Add(this.textBox8);
			this.panel19.Controls.Add(this.label20);
			this.panel19.Controls.Add(this.textBox7);
			this.panel19.Controls.Add(this.label19);
			this.panel19.Controls.Add(this.textBox6);
			this.panel19.Controls.Add(this.label18);
			this.panel19.Location = new System.Drawing.Point(260, 714);
			this.panel19.Name = "panel19";
			this.panel19.Size = new System.Drawing.Size(415, 55);
			this.panel19.TabIndex = 100;
			this.panel19.Visible = false;
			this.textBox9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox9.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox9.Location = new System.Drawing.Point(153, 12);
			this.textBox9.MaxLength = 2;
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new System.Drawing.Size(45, 29);
			this.textBox9.TabIndex = 3;
			this.checkBox1.AutoSize = true;
			this.checkBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.checkBox1.Location = new System.Drawing.Point(344, 12);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new System.Drawing.Size(67, 29);
			this.checkBox1.TabIndex = 8;
			this.checkBox1.Text = "저장";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
			this.label21.AutoSize = true;
			this.label21.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label21.Location = new System.Drawing.Point(308, 9);
			this.label21.Name = "label21";
			this.label21.Size = new System.Drawing.Size(30, 25);
			this.label21.TabIndex = 7;
			this.label21.Text = "일";
			this.textBox8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox8.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox8.Location = new System.Drawing.Point(274, 12);
			this.textBox8.MaxLength = 2;
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new System.Drawing.Size(28, 29);
			this.textBox8.TabIndex = 6;
			this.textBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox8.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox8_KeyDown);
			this.label20.AutoSize = true;
			this.label20.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label20.Location = new System.Drawing.Point(238, 9);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(30, 25);
			this.label20.TabIndex = 5;
			this.label20.Text = "월";
			this.textBox7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox7.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox7.Location = new System.Drawing.Point(204, 12);
			this.textBox7.MaxLength = 2;
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new System.Drawing.Size(28, 29);
			this.textBox7.TabIndex = 4;
			this.textBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox7.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox7_KeyDown);
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label19.Location = new System.Drawing.Point(117, 9);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(30, 25);
			this.label19.TabIndex = 2;
			this.label19.Text = "년";
			this.textBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox6.Location = new System.Drawing.Point(66, 12);
			this.textBox6.MaxLength = 4;
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new System.Drawing.Size(45, 29);
			this.textBox6.TabIndex = 1;
			this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox6.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox6_KeyDown);
			this.label18.AutoSize = true;
			this.label18.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label18.Location = new System.Drawing.Point(12, 9);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(48, 25);
			this.label18.TabIndex = 0;
			this.label18.Text = "불기";
			this.rb_SJYP1.AutoSize = true;
			this.rb_SJYP1.BackColor = System.Drawing.Color.Transparent;
			this.rb_SJYP1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.rb_SJYP1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.rb_SJYP1.Location = new System.Drawing.Point(31, 710);
			this.rb_SJYP1.Name = "rb_SJYP1";
			this.rb_SJYP1.Size = new System.Drawing.Size(92, 25);
			this.rb_SJYP1.TabIndex = 101;
			this.rb_SJYP1.TabStop = true;
			this.rb_SJYP1.Text = "생전위패";
			this.rb_SJYP1.UseVisualStyleBackColor = false;
			this.cbo_SJYP1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.cbo_SJYP1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbo_SJYP1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.cbo_SJYP1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.cbo_SJYP1.FormattingEnabled = true;
			this.cbo_SJYP1.Items.AddRange(new object[3] { "위패 大", "위패 中", "위패 小" });
			this.cbo_SJYP1.Location = new System.Drawing.Point(129, 709);
			this.cbo_SJYP1.Name = "cbo_SJYP1";
			this.cbo_SJYP1.Size = new System.Drawing.Size(85, 29);
			this.cbo_SJYP1.TabIndex = 102;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(984, 822);
			base.Controls.Add(this.cbo_SJYP1);
			base.Controls.Add(this.rb_SJYP1);
			base.Controls.Add(this.panel19);
			base.Controls.Add(this.rb_DPG1);
			base.Controls.Add(this.panel7);
			base.Controls.Add(this.panel9);
			base.Controls.Add(this.panel8);
			base.Controls.Add(this.panel18);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.panel14);
			base.Controls.Add(this.radioButton72);
			base.Controls.Add(this.radioButton73);
			base.Controls.Add(this.radioButton74);
			base.Controls.Add(this.radioButton75);
			base.Controls.Add(this.panel17);
			base.Controls.Add(this.panel16);
			base.Controls.Add(this.panel15);
			base.Controls.Add(this.radioButton69);
			base.Controls.Add(this.panel13);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.checkBox4);
			base.Controls.Add(this.button6);
			base.Controls.Add(this.button71);
			base.Controls.Add(this.panel12);
			base.Controls.Add(this.radioButton59);
			base.Controls.Add(this.radioButton58);
			base.Controls.Add(this.radioButton32);
			base.Controls.Add(this.radioButton20);
			base.Controls.Add(this.radioButton13);
			base.Controls.Add(this.radioButton12);
			base.Controls.Add(this.radioButton11);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.radioButton8);
			base.Controls.Add(this.radioButton7);
			base.Controls.Add(this.radioButton6);
			base.Controls.Add(this.radioButton5);
			base.Controls.Add(this.radioButton4);
			base.Controls.Add(this.radioButton3);
			base.Controls.Add(this.radioButton2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.radioButton1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.Name = "Prt_Ch1";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "양식지정";
			base.Deactivate += new System.EventHandler(this.Prt_Ch1_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Prt_Ch1_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Prt_Ch1_FormClosed);
			base.Load += new System.EventHandler(this.Prt_Ch1_Load);
			this.panel17.ResumeLayout(false);
			this.panel17.PerformLayout();
			this.panel16.ResumeLayout(false);
			this.panel16.PerformLayout();
			this.panel15.ResumeLayout(false);
			this.panel15.PerformLayout();
			this.panel13.ResumeLayout(false);
			this.panel13.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel14.ResumeLayout(false);
			this.panel14.PerformLayout();
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			this.panel6.ResumeLayout(false);
			this.panel6.PerformLayout();
			this.panel5.ResumeLayout(false);
			this.panel5.PerformLayout();
			this.panel7.ResumeLayout(false);
			this.panel7.PerformLayout();
			this.panel12.ResumeLayout(false);
			this.panel12.PerformLayout();
			this.panel9.ResumeLayout(false);
			this.panel9.PerformLayout();
			this.panel32.ResumeLayout(false);
			this.panel32.PerformLayout();
			this.panel11.ResumeLayout(false);
			this.panel11.PerformLayout();
			this.panel10.ResumeLayout(false);
			this.panel10.PerformLayout();
			this.panel8.ResumeLayout(false);
			this.panel8.PerformLayout();
			this.panel18.ResumeLayout(false);
			this.panel18.PerformLayout();
			this.panel19.ResumeLayout(false);
			this.panel19.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
