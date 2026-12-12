using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class Prt_Ch2 : FormClass
	{
		private Main main = new Main();

		private Chukwon chukwon = new Chukwon();

		private DBControls dbc = new DBControls();

		public static DataSet ds;

		private DataTable dt;

		private MySqlDataReader dr;

		private MySqlDataReader dr2;

		private MySqlDataReader dr3;

		public static string JCHSDPcheck1 = "1";

		public static string JCHSDPcheck1_1 = "1";

		public static string JCHSDPcheck2_Yg_Ck = "1";

		public static string JCHSDPcheck2_Yg_Hnum = "0";

		public static string JCHSDPcheck2_Yg_Htitle = "";

		public static string JCHSDPcheck2_Ygyy = "";

		public static string JCHSDPcheck3_Dpy1 = "1";

		public static string JCHSDPcheck3_Dpy2 = "1";

		public static string JCHSDPcheck4_Hs_Ck = "1";

		public static string JCHSDPcheck5_Hs_Hclass = "1";

		public static string JCHSDPcheck6_Hs_Hnum = "0";

		public static string JCHSDPcheck7_Hsyy = "";

		public static string JCHSDPcheck8_Yg_Form = "1";

		public static string JCHSDPcheck9_Yg_Dp_Ck1 = "1";

		public static string JCHSDPcheck9_Yg_Dp_Ck2 = "1";

		public static string JCHSDPcheck10_Bt_Form = "1";

		public static string JCHSDPcheck10_Bt_Dan = "1";

		public static string JCHSDPcheck10_Bt_Lb = "1";

		public static string JCHSDPcheck10_Bt_Lb_Start = "1";

		public static string JCHSDPcheck11_Hbsncd2 = "1";

		public static string JCHSDPcheck12_List_Ch = "1";

		public static string JCHSDPcheck13_Pj_Sel1 = "1";

		public static string JCHSDPcheck_DongChamck = "1";

		public static string JCHSDPcheck2_Yg_Hclass = "001";

		public static string YG_GIWONMOON = "";

		public static string CHW_GIDOMOON = "";

		public static string CHW_BTMESSAGE = "";

		public static bool frmJchsdp1 = false;

		public static string List1_Ch = "";

		public static int jchidx13 = 0;

		public static int sortidx = 1;

		private string qry2 = "";

		private string qry3 = "";

		private string mang_sel = "";

		private string mangend_sel = "";

		private string yg_juso = "";

		private string yg_bunji = "";

		private string yg_phone1 = "";

		private string yg_office = "";

		private string yg_hwoaju = "";

		private string yg_zcode = "";

		private string yg_addbm = "";

		private string yg_daeju = "";

		private string yg_mcode = "";

		private string OrderBy = "";

		private string Where = "";

		private string Where2 = "";

		private int jchidx1;

		private int jchidx1_1;

		private int jchidx2;

		private int jchidx3;

		private int jchidx4;

		private int jchidx5;

		private int jchidx6;

		private int jchidx7;

		private int jchidx8;

		private int jchidx9;

		private int jchidx9_1;

		private int jchidx9_2;

		private int jchidx10_1;

		private int jchidx10_2;

		private int jchidx10_3;

		private int jchidx10_4;

		private int jchidx11;

		private int jchidx12;

		private int jchsdpcheck_dongchamck = 1;

		private string hclass = "";

		private IContainer components;

		private Button button1;

		private Button button2;

		private Button button3;

		private Button button4;

		private Panel panel1;

		private Label label1;

		private RadioButton radioButton3;

		private RadioButton radioButton2;

		private RadioButton radioButton1;

		private RadioButton radioButton4;

		private RadioButton radioButton7;

		private RadioButton radioButton6;

		private RadioButton radioButton5;

		private Panel panel2;

		private RadioButton radioButton9;

		private RadioButton radioButton8;

		private RadioButton radioButton10;

		private RadioButton radioButton11;

		private RadioButton radioButton12;

		private RadioButton radioButton13;

		private RadioButton radioButton14;

		private Panel panel3;

		private ComboBox comboBox3;

		private ComboBox comboBox2;

		private ComboBox comboBox1;

		private RadioButton radioButton15;

		private RadioButton radioButton16;

		private Label label2;

		private DataGridView dataGridView20;

		private TextBox textBox2;

		private Label label7;

		private Panel panel4;

		private RadioButton radioButton19;

		private RadioButton radioButton18;

		private RadioButton radioButton17;

		private Panel panel5;

		private Panel panel6;

		private RadioButton radioButton20;

		private ComboBox comboBox7;

		private RadioButton radioButton21;

		private ComboBox comboBox6;

		private ComboBox comboBox4;

		private ComboBox comboBox5;

		private Label label4;

		private RadioButton radioButton22;

		private RadioButton radioButton23;

		private RadioButton radioButton24;

		private RadioButton radioButton25;

		private Label label3;

		private Panel panel7;

		private RadioButton radioButton26;

		private RadioButton radioButton28;

		private RadioButton radioButton27;

		private RadioButton radioButton33;

		private RadioButton radioButton32;

		private RadioButton radioButton31;

		private RadioButton radioButton30;

		private RadioButton radioButton29;

		private Panel panel8;

		private RadioButton radioButton34;

		private RadioButton radioButton35;

		private Label label5;

		private TextBox textBox1;

		private Label label6;

		private ComboBox comboBox10;

		private ComboBox comboBox9;

		private ComboBox comboBox8;

		private Panel panel9;

		private RadioButton radioButton36;

		private RadioButton radioButton39;

		private RadioButton radioButton38;

		private RadioButton radioButton37;

		private CheckBox checkBox3;

		private Panel panel10;

		private Panel panel11;

		private RadioButton radioButton52;

		private RadioButton radioButton53;

		private RadioButton radioButton54;

		private RadioButton radioButton55;

		private RadioButton radioButton56;

		private RadioButton radioButton57;

		private RadioButton radioButton46;

		private RadioButton radioButton47;

		private RadioButton radioButton48;

		private RadioButton radioButton49;

		private RadioButton radioButton50;

		private RadioButton radioButton51;

		private RadioButton radioButton45;

		private RadioButton radioButton44;

		private RadioButton radioButton43;

		private RadioButton radioButton40;

		private RadioButton radioButton41;

		private RadioButton radioButton42;

		private Panel panel12;

		private RadioButton radioButton58;

		private RadioButton radioButton59;

		private RadioButton radioButton60;

		private Label label11;

		private Label label10;

		private Panel panel13;

		private TextBox textBox3;

		private Label label9;

		private Panel panel14;

		private RadioButton radioButton63;

		private RadioButton radioButton62;

		private RadioButton radioButton61;

		private Panel panel15;

		private RadioButton radioButton64;

		private RadioButton radioButton65;

		private Label label12;

		private Panel panel16;

		private Label label8;

		private Panel panel17;

		private RadioButton radioButton67;

		private RadioButton radioButton66;

		private Panel panel18;

		private RadioButton radioButton73;

		private RadioButton radioButton72;

		private RadioButton radioButton71;

		private RadioButton radioButton70;

		private RadioButton radioButton69;

		private RadioButton radioButton68;

		private Panel panel20;

		private Panel panel19;

		private RadioButton radioButton76;

		private RadioButton radioButton75;

		private RadioButton radioButton74;

		private RadioButton radioButton79;

		private RadioButton radioButton78;

		private RadioButton radioButton77;

		private Panel panel22;

		private Label label14;

		private NumericUpDown numericUpDown2;

		private NumericUpDown numericUpDown1;

		private Label label16;

		private Label label15;

		private Panel panel23;

		private Label label19;

		private Label label17;

		private TextBox textBox5;

		private Panel panel24;

		private NumericUpDown numericUpDown3;

		private NumericUpDown numericUpDown4;

		private Label label18;

		private Label label20;

		private Label label21;

		private RadioButton radioButton83;

		private RadioButton radioButton84;

		private RadioButton radioButton85;

		private RadioButton radioButton86;

		private Panel panel25;

		private Label label22;

		private Label label23;

		private RadioButton radioButton87;

		private RadioButton radioButton88;

		private RadioButton radioButton89;

		private ComboBox comboBox11;

		private Button button6;

		private Panel panel26;

		private Panel panel27;

		private RadioButton radioButton91;

		private RadioButton radioButton90;

		private Panel panel28;

		private Label label24;

		private TextBox textBox6;

		private Label label25;

		private Panel panel29;

		private RadioButton radioButton92;

		private RadioButton radioButton93;

		private RadioButton radioButton94;

		private RadioButton radioButton95;

		private TextBox textBox9;

		private TextBox textBox8;

		private TextBox textBox7;

		private Label label29;

		private Label label27;

		private Label label26;

		private Label label28;

		private Panel panel30;

		private ComboBox comboBox12;

		private RadioButton radioButton96;

		private RadioButton radioButton97;

		private RadioButton radioButton98;

		private Label label30;

		private Label label31;

		private TextBox textBox10;

		private Button button7;

		private Panel panel31;

		private TextBox textBox11;

		private Label label32;

		private DataGridView dataGridView7;

		private Button button8;

		private Button button5;

		private CheckBox checkBox6;

		private Panel panel21;

		private RadioButton radioButton80;

		private RadioButton radioButton81;

		private RadioButton radioButton82;

		private Label label13;

		private ComboBox comboBox15;

		private ComboBox comboBox16;

		public Prt_Ch2()
		{
			InitializeComponent();
		}

		public Prt_Ch2(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		public void JCHSDP1()
		{
			if (radioButton1.Checked)
			{
				JCHSDPcheck1 = "1";
			}
			else if (radioButton2.Checked)
			{
				JCHSDPcheck1 = "2";
			}
			else if (radioButton3.Checked)
			{
				JCHSDPcheck1 = "3";
				if (radioButton35.Checked)
				{
					JCHSDPcheck2_Yg_Ck = "1";
					radioButton16.Checked = true;
				}
				else if (radioButton34.Checked)
				{
					JCHSDPcheck2_Yg_Ck = "2";
					JCHSDPcheck2_Yg_Hnum = comboBox10.Text;
					radioButton15.Checked = true;
				}
			}
			else if (radioButton4.Checked)
			{
				JCHSDPcheck1 = "4";
			}
			else if (radioButton5.Checked)
			{
				JCHSDPcheck1 = "5";
			}
			else if (radioButton6.Checked)
			{
				JCHSDPcheck1 = "6";
			}
			else if (radioButton7.Checked)
			{
				JCHSDPcheck1 = "7";
			}
			if (radioButton8.Checked)
			{
				JCHSDPcheck1_1 = "1";
			}
			else if (radioButton9.Checked)
			{
				JCHSDPcheck1_1 = "2";
			}
			else if (radioButton11.Checked)
			{
				JCHSDPcheck1_1 = "3";
			}
			else if (radioButton10.Checked)
			{
				JCHSDPcheck1_1 = "4";
			}
			else if (radioButton13.Checked)
			{
				JCHSDPcheck1_1 = "5";
			}
			else if (radioButton12.Checked)
			{
				JCHSDPcheck1_1 = "6";
			}
			else if (radioButton14.Checked)
			{
				JCHSDPcheck1_1 = "7";
			}
			if (radioButton16.Checked)
			{
				JCHSDPcheck2_Yg_Ck = "1";
			}
			else
			{
				JCHSDPcheck2_Yg_Ck = "2";
				JCHSDPcheck2_Yg_Hnum = comboBox3.Text;
			}
			if (radioButton17.Checked)
			{
				JCHSDPcheck3_Dpy1 = "1";
			}
			else if (radioButton18.Checked)
			{
				JCHSDPcheck3_Dpy1 = "2";
			}
			else if (radioButton19.Checked)
			{
				JCHSDPcheck3_Dpy1 = "3";
			}
			if (radioButton25.Checked)
			{
				JCHSDPcheck3_Dpy2 = "1";
			}
			else if (radioButton24.Checked)
			{
				JCHSDPcheck3_Dpy2 = "2";
			}
			else if (radioButton23.Checked)
			{
				JCHSDPcheck3_Dpy2 = "3";
			}
			else if (radioButton22.Checked)
			{
				JCHSDPcheck3_Dpy2 = "4";
			}
			if (radioButton20.Checked)
			{
				JCHSDPcheck4_Hs_Ck = "1";
			}
			else
			{
				JCHSDPcheck4_Hs_Ck = "2";
				JCHSDPcheck6_Hs_Hnum = comboBox7.Text;
				switch (comboBox4.SelectedIndex)
				{
				case 0:
					JCHSDPcheck5_Hs_Hclass = "1";
					break;
				case 1:
					JCHSDPcheck5_Hs_Hclass = "2";
					break;
				case 2:
					JCHSDPcheck5_Hs_Hclass = "3";
					break;
				case 3:
					JCHSDPcheck5_Hs_Hclass = "4";
					break;
				case 4:
					JCHSDPcheck5_Hs_Hclass = "5";
					break;
				}
			}
			if (radioButton26.Checked)
			{
				JCHSDPcheck8_Yg_Form = "1";
			}
			else if (radioButton27.Checked)
			{
				JCHSDPcheck8_Yg_Form = "2";
			}
			else if (radioButton28.Checked)
			{
				JCHSDPcheck8_Yg_Form = "3";
			}
			else if (radioButton29.Checked)
			{
				JCHSDPcheck8_Yg_Form = "4";
			}
			else if (radioButton30.Checked)
			{
				JCHSDPcheck8_Yg_Form = "5";
			}
			else if (radioButton31.Checked)
			{
				JCHSDPcheck8_Yg_Form = "6";
			}
			else if (radioButton32.Checked)
			{
				JCHSDPcheck8_Yg_Form = "7";
			}
			else if (radioButton33.Checked)
			{
				JCHSDPcheck8_Yg_Form = "8";
			}
			if (radioButton82.Checked)
			{
				JCHSDPcheck9_Yg_Dp_Ck1 = "2";
			}
			else
			{
				JCHSDPcheck9_Yg_Dp_Ck1 = "1";
			}
			if (radioButton80.Checked)
			{
				JCHSDPcheck9_Yg_Dp_Ck2 = "2";
			}
			else
			{
				JCHSDPcheck9_Yg_Dp_Ck2 = "1";
			}
			if (radioButton36.Checked)
			{
				JCHSDPcheck10_Bt_Form = "1";
			}
			else if (radioButton37.Checked)
			{
				JCHSDPcheck10_Bt_Form = "2";
			}
			else if (radioButton38.Checked)
			{
				JCHSDPcheck10_Bt_Form = "3";
			}
			else if (radioButton39.Checked)
			{
				JCHSDPcheck10_Bt_Form = "4";
			}
			if (checkBox3.Checked)
			{
				JCHSDPcheck10_Bt_Dan = "2";
			}
			else
			{
				JCHSDPcheck10_Bt_Dan = "1";
			}
			if (radioButton60.Checked)
			{
				JCHSDPcheck10_Bt_Lb = "1";
			}
			else if (radioButton59.Checked)
			{
				JCHSDPcheck10_Bt_Lb = "2";
			}
			else if (radioButton58.Checked)
			{
				JCHSDPcheck10_Bt_Lb = "3";
			}
			if (radioButton42.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "1";
			}
			else if (radioButton43.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "2";
			}
			else if (radioButton41.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "3";
			}
			else if (radioButton44.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "4";
			}
			else if (radioButton40.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "5";
			}
			else if (radioButton45.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "6";
			}
			else if (radioButton51.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "7";
			}
			else if (radioButton48.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "8";
			}
			else if (radioButton50.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "9";
			}
			else if (radioButton47.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "10";
			}
			else if (radioButton49.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "11";
			}
			else if (radioButton46.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "12";
			}
			else if (radioButton57.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "13";
			}
			else if (radioButton54.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "14";
			}
			else if (radioButton56.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "15";
			}
			else if (radioButton53.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "16";
			}
			else if (radioButton55.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "17";
			}
			else if (radioButton52.Checked)
			{
				JCHSDPcheck10_Bt_Lb_Start = "18";
			}
			if (radioButton61.Checked)
			{
				JCHSDPcheck12_List_Ch = "1";
			}
			else if (radioButton62.Checked)
			{
				JCHSDPcheck12_List_Ch = "2";
			}
			else if (radioButton63.Checked)
			{
				JCHSDPcheck12_List_Ch = "3";
			}
			if (radioButton65.Checked)
			{
				JCHSDPcheck11_Hbsncd2 = "1";
			}
			else if (radioButton64.Checked)
			{
				JCHSDPcheck11_Hbsncd2 = "2";
			}
			JCHSDPcheck7_Hsyy = comboBox5.Text;
			if (JCHSDPcheck2_Yg_Hnum == "")
			{
				JCHSDPcheck2_Yg_Hnum = "0";
			}
			if (JCHSDPcheck6_Hs_Hnum == "")
			{
				JCHSDPcheck6_Hs_Hnum = "0";
			}
			if (checkBox6.Checked)
			{
				JCHSDPcheck_DongChamck = "2";
			}
			else
			{
				JCHSDPcheck_DongChamck = "1";
			}
			if (comboBox3.Text == "")
			{
				comboBox3.Text = "0";
			}
			qry2 = "";
			qry2 = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update psetting set jchsdpcheck1 = " + JCHSDPcheck1 + ", jchsdpcheck1_1 = " + JCHSDPcheck1_1, ", jchsdpcheck2_yg_ck = ", JCHSDPcheck2_Yg_Ck, ", jchsdpcheck2_yg_hnum = ", comboBox3.Text), ", jchsdpcheck2_yg_htitle = '", JCHSDPcheck2_Yg_Htitle, "', jchsdpcheck2_ygyy = ", JCHSDPcheck2_Ygyy), ", jchsdpcheck3_dpy1 = ", JCHSDPcheck3_Dpy1, ", jchsdpcheck3_dpy2 = ", JCHSDPcheck3_Dpy2), ", jchsdpcheck4_hs_ck = ", JCHSDPcheck4_Hs_Ck, ", jchsdpcheck5_hs_hclass = ", JCHSDPcheck5_Hs_Hclass), ", jchsdpcheck6_hs_hnum = ", JCHSDPcheck6_Hs_Hnum, ", jchsdpcheck7_hsyy = ", JCHSDPcheck7_Hsyy), ", jchsdpcheck8_yg_form = ", JCHSDPcheck8_Yg_Form, ", jchsdpcheck9_yg_dp_ck1 = ", JCHSDPcheck9_Yg_Dp_Ck1), ", jchsdpcheck9_yg_dp_ck2 = ", JCHSDPcheck9_Yg_Dp_Ck2, ", jchsdpcheck10_bt_form = ", JCHSDPcheck10_Bt_Form), ", jchsdpcheck10_bt_dan = ", JCHSDPcheck10_Bt_Dan, ", jchsdpcheck10_bt_lb = ", JCHSDPcheck10_Bt_Lb), ", jchsdpcheck10_bt_lb_start = ", JCHSDPcheck10_Bt_Lb_Start, ", jchsdpcheck12_list_ch = ", JCHSDPcheck12_List_Ch), ", jchsdpcheck11_hbsncd2 = ", JCHSDPcheck11_Hbsncd2, ", jchsdpcheck_dongchamck = ", JCHSDPcheck_DongChamck), ", jchsdpcheck2_yg_hclass = '", JCHSDPcheck2_Yg_Hclass, "'");
			dbc.DataUpdate(qry2);
			YG_GIWONMOON = textBox2.Text;
			CHW_GIDOMOON = textBox1.Text;
			CHW_BTMESSAGE = textBox3.Text;
		}

		private void Prt_Ch2_Load(object sender, EventArgs e)
		{
			panel2.Location = new Point(253, 12);
			panel2.Size = new Size(199, 696);
			panel3.Location = new Point(458, 12);
			panel3.Size = new Size(260, 166);
			panel4.Location = new Point(253, 12);
			panel4.Size = new Size(199, 696);
			panel5.Location = new Point(458, 12);
			panel5.Size = new Size(260, 305);
			panel7.Location = new Point(253, 12);
			panel7.Size = new Size(199, 696);
			panel8.Location = new Point(458, 12);
			panel8.Size = new Size(260, 166);
			panel9.Location = new Point(253, 12);
			panel9.Size = new Size(199, 696);
			panel10.Location = new Point(458, 12);
			panel10.Size = new Size(175, 241);
			panel14.Location = new Point(253, 12);
			panel14.Size = new Size(199, 696);
			panel15.Location = new Point(253, 12);
			panel15.Size = new Size(260, 166);
			textBox10.Location = new Point(170, 72);
			comboBox12.Location = new Point(170, 72);
			if (radioButton68.Checked)
			{
				if (radioButton68.Checked)
				{
					if (radioButton67.Checked)
					{
						panel30.Visible = true;
						panel30.Location = new Point(10, 390);
					}
				}
				else
				{
					panel30.Visible = false;
				}
			}
			comboBox11.SelectedIndex = 0;
			comboBox12.SelectedIndex = 0;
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
			comboBox8.Items.Clear();
			for (int j = 2006; j <= 2050; j++)
			{
				comboBox8.Items.Add(j.ToString());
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
			comboBox5.Items.Clear();
			for (int k = 2006; k <= 2050; k++)
			{
				comboBox5.Items.Add(k.ToString());
			}
			comboBox5.Text = DateTime.Now.ToString("yyyy");
			comboBox4.Items.Clear();
			comboBox4.Items.AddRange(dbc.Hname());
			comboBox4.SelectedIndex = 0;
			qry2 = "";
			qry2 = "select mang_sel, mangend_sel from yg_set";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				mang_sel = dr[0].ToString();
				mangend_sel = dr[1].ToString();
			}
			dr.Close();
			qry2 = "";
			qry2 = "select jchsdpcheck1, jchsdpcheck1_1, jchsdpcheck2_yg_ck, jchsdpcheck2_yg_hnum, jchsdpcheck2_yg_htitle, jchsdpcheck2_ygyy, jchsdpcheck3_dpy1, jchsdpcheck3_dpy2, jchsdpcheck4_hs_ck, jchsdpcheck5_hs_hclass, jchsdpcheck6_hs_hnum, jchsdpcheck7_hsyy, jchsdpcheck8_yg_form, jchsdpcheck9_yg_dp_ck1, jchsdpcheck9_yg_dp_ck2, jchsdpcheck10_bt_form, jchsdpcheck10_bt_dan, jchsdpcheck10_bt_lb, jchsdpcheck10_bt_lb_start, jchsdpcheck11_hbsncd2, jchsdpcheck12_list_ch, jchsdpcheck13_pj_sel1, jchsdpcheck_dongchamck, jchsdpcheck2_yg_hclass from psetting";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				jchidx1 = Convert.ToInt32(dr[0].ToString());
				jchidx1_1 = Convert.ToInt32(dr[1].ToString());
				jchidx2 = Convert.ToInt32(dr[2].ToString());
				jchidx3 = Convert.ToInt32(dr[3].ToString());
				jchidx4 = Convert.ToInt32(dr[6].ToString());
				jchidx5 = Convert.ToInt32(dr[7].ToString());
				jchidx6 = Convert.ToInt32(dr[8].ToString());
				jchidx7 = Convert.ToInt32(dr[9].ToString());
				jchidx8 = Convert.ToInt32(dr[10].ToString());
				jchidx9 = Convert.ToInt32(dr[12].ToString());
				jchidx9_1 = Convert.ToInt32(dr[13].ToString());
				jchidx9_2 = Convert.ToInt32(dr[14].ToString());
				jchidx10_1 = Convert.ToInt32(dr[15].ToString());
				jchidx10_2 = Convert.ToInt32(dr[16].ToString());
				jchidx10_3 = Convert.ToInt32(dr[17].ToString());
				jchidx10_4 = Convert.ToInt32(dr[18].ToString());
				jchidx11 = Convert.ToInt32(dr[19].ToString());
				jchidx12 = Convert.ToInt32(dr[20].ToString());
				jchidx13 = Convert.ToInt32(dr[21].ToString());
				jchsdpcheck_dongchamck = Convert.ToInt32(dr[22].ToString());
				JCHSDPcheck2_Yg_Hclass = dr[23].ToString();
				JCHSDPcheck2_Ygyy = dr[5].ToString();
				JCHSDPcheck7_Hsyy = dr[11].ToString();
			}
			dr.Close();
			switch (jchidx1)
			{
			case 1:
				radioButton1.Checked = true;
				panel2.Visible = true;
				panel26.Location = new Point(10, 306);
				panel26.Visible = true;
				break;
			case 2:
				radioButton2.Checked = true;
				break;
			case 3:
				radioButton3.Checked = true;
				break;
			case 4:
				radioButton4.Checked = true;
				break;
			case 5:
				radioButton5.Checked = true;
				break;
			case 6:
				radioButton6.Checked = true;
				break;
			case 7:
				radioButton7.Checked = true;
				break;
			}
			switch (jchidx1_1)
			{
			case 1:
				radioButton8.Checked = true;
				break;
			case 2:
				radioButton9.Checked = true;
				break;
			case 3:
				radioButton11.Checked = true;
				break;
			case 4:
				radioButton10.Checked = true;
				break;
			case 5:
				radioButton13.Checked = true;
				break;
			case 6:
				radioButton12.Checked = true;
				break;
			case 7:
				radioButton14.Checked = true;
				break;
			}
			switch (jchidx2)
			{
			case 1:
				radioButton16.Checked = true;
				radioButton15.Checked = false;
				radioButton35.Checked = true;
				radioButton34.Checked = false;
				switch (JCHSDPcheck2_Yg_Hclass)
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
				comboBox1.Text = JCHSDPcheck2_Ygyy;
				comboBox3.Text = jchidx3.ToString();
				comboBox2.SelectedIndex = comboBox3.SelectedIndex;
				comboBox8.Text = JCHSDPcheck2_Ygyy;
				comboBox10.Text = jchidx3.ToString();
				comboBox9.SelectedIndex = comboBox10.SelectedIndex;
				comboBox1.Visible = false;
				comboBox8.Visible = false;
				break;
			case 2:
				radioButton16.Checked = false;
				radioButton15.Checked = true;
				radioButton35.Checked = false;
				radioButton34.Checked = true;
				switch (JCHSDPcheck2_Yg_Hclass)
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
				comboBox1.Text = JCHSDPcheck2_Ygyy;
				comboBox3.Text = jchidx3.ToString();
				comboBox2.SelectedIndex = comboBox3.SelectedIndex;
				comboBox8.Text = JCHSDPcheck2_Ygyy;
				comboBox10.Text = jchidx3.ToString();
				comboBox9.SelectedIndex = comboBox10.SelectedIndex;
				break;
			}
			switch (jchidx4)
			{
			case 1:
				radioButton17.Checked = true;
				break;
			case 2:
				radioButton18.Checked = true;
				break;
			case 3:
				radioButton19.Checked = true;
				break;
			}
			switch (jchidx5)
			{
			case 1:
				radioButton25.Checked = true;
				break;
			case 2:
				radioButton24.Checked = true;
				break;
			case 3:
				radioButton23.Checked = true;
				break;
			case 4:
				radioButton22.Checked = true;
				break;
			}
			switch (jchidx6)
			{
			case 1:
				radioButton20.Checked = true;
				break;
			case 2:
				radioButton21.Checked = true;
				comboBox5.Text = JCHSDPcheck7_Hsyy;
				comboBox7.Text = jchidx8.ToString();
				comboBox6.SelectedIndex = comboBox7.SelectedIndex;
				break;
			}
			switch (jchidx7)
			{
			case 1:
				comboBox4.SelectedIndex = 0;
				break;
			case 2:
				comboBox4.SelectedIndex = 1;
				break;
			case 3:
				comboBox4.SelectedIndex = 2;
				break;
			case 4:
				comboBox4.SelectedIndex = 3;
				break;
			case 5:
				comboBox4.SelectedIndex = 4;
				break;
			}
			switch (jchidx9)
			{
			case 1:
				radioButton26.Checked = true;
				break;
			case 2:
				radioButton27.Checked = true;
				break;
			case 3:
				radioButton28.Checked = true;
				break;
			case 4:
				radioButton29.Checked = true;
				break;
			case 5:
				radioButton30.Checked = true;
				break;
			case 6:
				radioButton31.Checked = true;
				break;
			case 7:
				radioButton32.Checked = true;
				break;
			case 8:
				radioButton33.Checked = true;
				break;
			}
			switch (jchidx9_1)
			{
			case 1:
				radioButton82.Checked = false;
				break;
			case 2:
				radioButton82.Checked = true;
				break;
			}
			switch (jchidx9_2)
			{
			case 1:
				radioButton80.Checked = false;
				break;
			case 2:
				radioButton80.Checked = true;
				break;
			}
			switch (jchidx10_1)
			{
			case 1:
				radioButton36.Checked = true;
				checkBox3.Location = new Point(111, 10);
				if (radioButton4.Checked)
				{
					panel13.Location = new Point(10, 306);
					panel13.Visible = true;
				}
				else
				{
					panel13.Visible = false;
				}
				break;
			case 2:
				radioButton37.Checked = true;
				checkBox3.Location = new Point(111, 44);
				if (radioButton4.Checked)
				{
					panel13.Location = new Point(10, 306);
					panel13.Visible = true;
				}
				else
				{
					panel13.Visible = false;
				}
				break;
			case 3:
				radioButton38.Checked = true;
				if (radioButton4.Checked)
				{
					panel13.Location = new Point(10, 306);
					panel13.Visible = true;
				}
				else
				{
					panel13.Visible = false;
				}
				break;
			case 4:
				radioButton39.Checked = true;
				panel13.Visible = false;
				break;
			}
			switch (jchidx10_2)
			{
			case 1:
				checkBox3.Checked = false;
				break;
			case 2:
				checkBox3.Checked = true;
				break;
			}
			switch (jchidx10_3)
			{
			case 1:
				radioButton60.Checked = true;
				break;
			case 2:
				radioButton59.Checked = true;
				break;
			case 3:
				radioButton58.Checked = true;
				break;
			}
			switch (jchidx10_4)
			{
			case 1:
				radioButton42.Checked = true;
				break;
			case 2:
				radioButton43.Checked = true;
				break;
			case 3:
				radioButton41.Checked = true;
				break;
			case 4:
				radioButton44.Checked = true;
				break;
			case 5:
				radioButton40.Checked = true;
				break;
			case 6:
				radioButton45.Checked = true;
				break;
			case 7:
				radioButton51.Checked = true;
				break;
			case 8:
				radioButton48.Checked = true;
				break;
			case 9:
				radioButton50.Checked = true;
				break;
			case 10:
				radioButton47.Checked = true;
				break;
			case 11:
				radioButton49.Checked = true;
				break;
			case 12:
				radioButton46.Checked = true;
				break;
			case 13:
				radioButton57.Checked = true;
				break;
			case 14:
				radioButton54.Checked = true;
				break;
			case 15:
				radioButton56.Checked = true;
				break;
			case 16:
				radioButton53.Checked = true;
				break;
			case 17:
				radioButton55.Checked = true;
				break;
			case 18:
				radioButton52.Checked = true;
				break;
			}
			switch (jchidx11)
			{
			case 1:
				radioButton65.Checked = true;
				break;
			case 2:
				radioButton64.Checked = true;
				break;
			}
			switch (jchidx12)
			{
			case 1:
				radioButton61.Checked = true;
				break;
			case 2:
				radioButton62.Checked = true;
				break;
			case 3:
				radioButton63.Checked = true;
				break;
			}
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
			if (jchsdpcheck_dongchamck == 1)
			{
				checkBox6.Checked = false;
			}
			else
			{
				checkBox6.Checked = true;
			}
		}

		private void radioButton90_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton90.Checked)
			{
				if (radioButton67.Checked)
				{
					panel28.Visible = true;
					panel28.Location = new Point(10, 390);
				}
			}
			else
			{
				panel28.Visible = false;
			}
		}

		private void radioButton29_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton29.Checked)
			{
				if (radioButton3.Checked)
				{
					radioButton91.Visible = true;
				}
			}
			else
			{
				radioButton91.Visible = false;
			}
		}

		private void radioButton30_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton30.Checked)
			{
				if (radioButton3.Checked)
				{
					radioButton91.Visible = true;
				}
			}
			else
			{
				radioButton91.Visible = false;
			}
		}

		private void radioButton31_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton31.Checked)
			{
				radioButton91.Visible = false;
			}
		}

		private void radioButton32_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton32.Checked)
			{
				radioButton91.Visible = false;
			}
		}

		private void radioButton33_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton33.Checked)
			{
				radioButton91.Visible = false;
			}
		}

		private void radioButton98_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton98.Checked)
			{
				textBox10.Visible = false;
				comboBox12.Visible = true;
				button7.Visible = false;
			}
			else
			{
				textBox10.Visible = true;
				comboBox12.Visible = false;
				button7.Visible = true;
			}
		}

		private void radioButton97_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton97.Checked)
			{
				textBox10.Visible = true;
				comboBox12.Visible = false;
				button7.Visible = true;
				textBox10.Select();
			}
			else
			{
				textBox10.Visible = false;
				comboBox12.Visible = true;
				button7.Visible = false;
			}
		}

		private void radioButton96_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton96.Checked)
			{
				textBox10.Visible = true;
				comboBox12.Visible = false;
				button7.Visible = true;
				textBox10.Select();
			}
			else
			{
				textBox10.Visible = false;
				comboBox12.Visible = true;
				button7.Visible = false;
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			panel31.Visible = true;
			panel31.Location = new Point(450, 115);
			panel31.BringToFront();
			dataGridView7.DataSource = "";
			if (radioButton97.Checked)
			{
				qry2 = "";
				qry2 = "select distinct(sido) as '시도', sigungu as '구,군' from jibun order by sigungu";
			}
			else if (radioButton96.Checked)
			{
				qry2 = "";
				qry2 = "select distinct(sido) as '시도', sigungu as '구,군', eupmyeon as '동,면,읍' from jibun order by eupmyeon";
			}
			dataGridView7.DataSource = dbc.GetDataAll(qry2);
			dataGridView7.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView7.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView7.ColumnHeadersHeight = 30;
			dataGridView7.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView7.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView7.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			if (textBox10.Text == "")
			{
				if (radioButton97.Checked)
				{
					dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[0].Width = 50;
					dataGridView7.Columns[1].Width = 270;
					if (dataGridView7.RowCount > 0)
					{
						dataGridView7.Rows[0].Cells[1].Selected = true;
					}
				}
				else if (radioButton96.Checked)
				{
					dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[0].Width = 50;
					dataGridView7.Columns[1].Width = 135;
					dataGridView7.Columns[2].Width = 135;
					if (dataGridView7.RowCount > 0)
					{
						dataGridView7.Rows[0].Cells[2].Selected = true;
					}
				}
			}
			else if (radioButton97.Checked)
			{
				dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[0].Width = 50;
				dataGridView7.Columns[1].Width = 270;
				if (dataGridView7.RowCount <= 0)
				{
					return;
				}
				for (int i = 0; i < dataGridView7.RowCount; i++)
				{
					if (dataGridView7.Rows[i].Cells[1].FormattedValue.ToString().Contains(textBox10.Text))
					{
						dataGridView7.Rows[i].Cells[1].Selected = true;
					}
				}
			}
			else
			{
				if (!radioButton96.Checked)
				{
					return;
				}
				dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[0].Width = 50;
				dataGridView7.Columns[1].Width = 135;
				dataGridView7.Columns[2].Width = 135;
				if (dataGridView7.RowCount <= 0)
				{
					return;
				}
				for (int j = 0; j < dataGridView7.RowCount; j++)
				{
					if (dataGridView7.Rows[j].Cells[2].FormattedValue.ToString().Contains(textBox10.Text))
					{
						dataGridView7.Rows[j].Cells[2].Selected = true;
					}
				}
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			panel31.Visible = false;
		}

		private void textBox10_KeyDown(object sender, KeyEventArgs e)
		{
			if (textBox10.Text != "" && e.KeyCode == Keys.Return)
			{
				button7.PerformClick();
			}
		}

		private void textBox11_KeyDown(object sender, KeyEventArgs e)
		{
			if (!(textBox11.Text != "") || e.KeyCode != Keys.Return)
			{
				return;
			}
			dataGridView7.DataSource = "";
			if (radioButton97.Checked)
			{
				qry2 = "";
				qry2 = "select distinct(sido) as '시도', sigungu as '구,군' from jibun order by sigungu";
			}
			else if (radioButton96.Checked)
			{
				qry2 = "";
				qry2 = "select distinct(sido) as '시도', sigungu as '구,군', eupmyeon as '동,면,읍' from jibun order by eupmyeon";
			}
			dataGridView7.DataSource = dbc.GetDataAll(qry2);
			dataGridView7.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView7.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView7.ColumnHeadersHeight = 30;
			dataGridView7.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView7.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView7.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			if (textBox11.Text == "")
			{
				if (radioButton97.Checked)
				{
					dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[0].Width = 50;
					dataGridView7.Columns[1].Width = 270;
					if (dataGridView7.RowCount > 0)
					{
						dataGridView7.Rows[0].Cells[1].Selected = true;
					}
				}
				else if (radioButton96.Checked)
				{
					dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[0].Width = 50;
					dataGridView7.Columns[1].Width = 135;
					dataGridView7.Columns[2].Width = 135;
					if (dataGridView7.RowCount > 0)
					{
						dataGridView7.Rows[0].Cells[2].Selected = true;
					}
				}
			}
			else if (radioButton97.Checked)
			{
				dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[0].Width = 50;
				dataGridView7.Columns[1].Width = 270;
				if (dataGridView7.RowCount <= 0)
				{
					return;
				}
				for (int i = 0; i < dataGridView7.RowCount; i++)
				{
					if (dataGridView7.Rows[i].Cells[1].FormattedValue.ToString().Contains(textBox11.Text))
					{
						dataGridView7.Rows[i].Cells[1].Selected = true;
					}
				}
			}
			else
			{
				if (!radioButton96.Checked)
				{
					return;
				}
				dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[0].Width = 50;
				dataGridView7.Columns[1].Width = 135;
				dataGridView7.Columns[2].Width = 135;
				if (dataGridView7.RowCount <= 0)
				{
					return;
				}
				for (int j = 0; j < dataGridView7.RowCount; j++)
				{
					if (dataGridView7.Rows[j].Cells[2].FormattedValue.ToString().Contains(textBox11.Text))
					{
						dataGridView7.Rows[j].Cells[2].Selected = true;
					}
				}
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			string text = "";
			text = ((!radioButton97.Checked) ? dataGridView7.CurrentRow.Cells[2].FormattedValue.ToString() : dataGridView7.CurrentRow.Cells[1].FormattedValue.ToString());
			textBox10.Text = text;
			panel31.Visible = false;
		}

		private void dataGridView7_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			string text = "";
			if (radioButton97.Checked)
			{
				text = dataGridView7.CurrentRow.Cells[1].FormattedValue.ToString();
			}
			else if (radioButton96.Checked)
			{
				text = dataGridView7.CurrentRow.Cells[2].FormattedValue.ToString();
			}
			textBox10.Text = text;
			panel31.Visible = false;
		}

		private void radioButton91_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton91.Checked)
			{
				if (radioButton67.Checked)
				{
					panel29.Visible = true;
					panel29.Location = new Point(10, 390);
				}
			}
			else
			{
				panel29.Visible = false;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			JCHSDP1();
			chukwon.ygRcode();
			ds = new DataSet();
			if (radioButton68.Checked)
			{
				sortidx = 1;
			}
			else if (radioButton69.Checked)
			{
				sortidx = 2;
			}
			else if (radioButton70.Checked)
			{
				sortidx = 3;
			}
			else if (radioButton71.Checked)
			{
				if (radioButton86.Checked)
				{
					sortidx = 4;
				}
				else if (radioButton85.Checked)
				{
					sortidx = 2;
				}
				else if (radioButton84.Checked)
				{
					sortidx = 5;
				}
				else if (radioButton83.Checked)
				{
					sortidx = 6;
				}
			}
			else if (radioButton72.Checked)
			{
				if (radioButton89.Checked)
				{
					sortidx = 4;
				}
				else if (radioButton88.Checked)
				{
					sortidx = 2;
				}
				else if (radioButton87.Checked)
				{
					sortidx = 5;
				}
			}
			else if (radioButton73.Checked)
			{
				sortidx = 7;
			}
			else if (radioButton90.Checked)
			{
				sortidx = 8;
			}
			else if (radioButton91.Checked)
			{
				if (radioButton95.Checked)
				{
					sortidx = 4;
				}
				else if (radioButton94.Checked)
				{
					sortidx = 2;
				}
				else if (radioButton93.Checked)
				{
					sortidx = 3;
				}
				else if (radioButton92.Checked)
				{
					sortidx = 9;
				}
			}
			switch (JCHSDPcheck1)
			{
			case "1":
				switch (JCHSDPcheck1_1)
				{
				case "1":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("office", typeof(string));
					dt.Columns.Add("hwoaju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("famiry", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("bigo", typeof(string));
					dt.Columns.Add("nalja", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select sin1.mcode, concat('☏ ', sin1.ddd, ')', sin1.phone1), sin1.office, sin1.hwoaju, sin1.zcode, if(sin1.addbm = '1', 'X', ''), sin1.juso, sin1.bunji, sin2.famiry, if(sin2.yy = '', '', concat(sin2.yy, '생')), if(sin2.mm = '', '', concat(lpad(sin2.mm, 2, '0'), '.')), if(sin2.dd = '', '', lpad(sin2.dd, 2, '0')), if(sin2.ox = '.', concat(sin2.ox, sin2.irum), concat(' ', sin2.irum)), concat(sin2.pm, sin2.stime, if(sin2.nai = 0, '', concat(sin2.nai, '년 ', if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), '세')), ' ', sin2.birum), sin2.handphone, sin2.bigo, sin1.nalja, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							DateTime dateTime7 = default;
							dateTime7 = Convert.ToDateTime(dr[16].ToString());
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString() + dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dateTime7.ToString("yyyy-MM-dd"), dr[17].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\ChukwonA1.xml");
						Pre_Ch2 pre_Ch61 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch61.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm in Application.OpenForms)
							{
								if (openForm.Name == "Pre_Ch2")
								{
									openForm.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "2":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("office", typeof(string));
					dt.Columns.Add("hwoaju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("famiry", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("bigo", typeof(string));
					dt.Columns.Add("nalja", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("gt_field", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "SET @CNT = 0";
						qry3 = "";
						qry3 = "insert into chwpretb (mcode, prt_key, phone1, office, hwoaju, zcode, addbm, juso, bunji, famiry, yy, mmdd, irum, nai, handphone, bigo, nalja, daeju) select sin1.mcode, sin3.mcode2, concat('☏ ', sin1.ddd, ')', sin1.phone1), sin1.office, sin1.hwoaju, sin1.zcode, if(sin1.addbm = '1', 'X', ''), sin1.juso, sin1.bunji, sin2.famiry, if(sin2.yy = '', '', concat(sin2.yy, '생')), concat(if(sin2.mm = '', '', concat(lpad(sin2.mm, 2, '0'), '.')), if(sin2.dd = '', '', lpad(sin2.dd, 2, '0'))), if(sin2.ox = '.', concat(sin2.ox, sin2.irum), concat(' ', sin2.irum)), concat(sin2.pm, sin2.stime, if(sin2.nai = 0, '', concat(sin2.nai, '년 ', if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), '세')), ' ', sin2.birum), sin2.handphone, sin2.bigo, sin1.nalja, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select rcode, concat(mcode, ' 1 ', @CNT:= @CNT + 1) as mcode2 from sindo2 order by mcode, fno) sin3 on sin2.rcode = sin3.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
						dbc.DataUpdate2(qry2, qry3);
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry3 = "";
							qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 order by yg.mcode, yg.ycnt";
							dbc.DataUpdate(qry3);
							qry2 = "";
							qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "insert into chwpretb (mcode, prt_key, birum, juso, bunji, daeju) select yg.mcode, concat(yg.mcode, ' 2 1'), yg.birum, sin1.juso, sin1.bunji, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 group by yg.mcode";
							dbc.DataUpdate(qry2);
						}
						else
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join yghs yhs on yg.mcode = yhs.mcode where yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode";
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry3 = "";
								qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode join yghs yhs on yg.mcode = yhs.mcode " + Where + Where2 + "and yg.chck = 1 and yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode order by yhs.mcode, yhs.ycnt";
								dbc.DataUpdate(qry3);
								qry2 = "";
								qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "insert into chwpretb (mcode, prt_key, birum, juso, bunji, daeju) select yg.mcode, concat(yg.mcode, ' 2 1'), yg.birum, sin1.juso, sin1.bunji, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 group by yg.mcode";
								dbc.DataUpdate(qry2);
							}
						}
						qry2 = "";
						qry2 = "select * from chwpretb order by mcode, mid(prt_key, 13, 1) * 1, mid(prt_key, 15, length(prt_key)) * 1, gt_field";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							string text11 = "";
							if (dr[16].ToString() != "")
							{
								DateTime dateTime8 = default;
								text11 = Convert.ToDateTime(dr[16].ToString()).ToString("yyyy-MM-dd");
							}
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), text11, dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[30].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\ChukwonA2.xml");
						Pre_Ch2 pre_Ch62 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch62.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm2 in Application.OpenForms)
							{
								if (openForm2.Name == "Pre_Ch2")
								{
									openForm2.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "3":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("office", typeof(string));
					dt.Columns.Add("hwoaju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("famiry", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("bigo", typeof(string));
					dt.Columns.Add("nalja", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select sin1.mcode, concat('☏ ', sin1.ddd, ')', sin1.phone1), sin1.office, sin1.hwoaju, sin1.zcode, if(sin1.addbm = '1', 'X', ''), sin1.juso, sin1.bunji, sin2.famiry, if(sin2.yy = '', '', concat(sin2.yy, '생')), if(sin2.mm = '', '', concat(lpad(sin2.mm, 2, '0'), '.')), if(sin2.dd = '', '', lpad(sin2.dd, 2, '0')), if(sin2.ox = '.', concat(sin2.ox, sin2.irum), concat(' ', sin2.irum)), concat(sin2.pm, sin2.stime, if(sin2.nai = 0, '', concat(sin2.nai, '년 ', if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), '세')), ' ', sin2.birum), sin2.handphone, sin2.bigo, sin1.nalja, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
						dr2 = dbc.GetData(qry2);
						while (dr2.Read())
						{
							DateTime dateTime4 = default;
							dateTime4 = Convert.ToDateTime(dr2[16].ToString());
							dt.Rows.Add(dr2[0].ToString(), dr2[1].ToString(), dr2[2].ToString(), dr2[3].ToString(), dr2[4].ToString(), dr2[5].ToString(), dr2[6].ToString(), dr2[7].ToString(), dr2[8].ToString(), dr2[9].ToString(), dr2[10].ToString() + dr2[11].ToString(), dr2[12].ToString(), dr2[13].ToString(), dr2[14].ToString(), dr2[15].ToString(), dateTime4.ToString("yyyy-MM-dd"), dr2[17].ToString());
						}
						dr2.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\ChukwonB1.xml");
						Pre_Ch2 pre_Ch58 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch58.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm3 in Application.OpenForms)
							{
								if (openForm3.Name == "Pre_Ch2")
								{
									openForm3.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "4":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("office", typeof(string));
					dt.Columns.Add("hwoaju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("famiry", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("bigo", typeof(string));
					dt.Columns.Add("nalja", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("gt_field", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("rpt_head", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "SET @CNT = 0";
						qry3 = "";
						qry3 = "insert into chwpretb (mcode, prt_key, phone1, office, hwoaju, zcode, addbm, juso, bunji, famiry, yy, mmdd, irum, nai, handphone, bigo, nalja, daeju) select sin1.mcode, sin3.mcode2, concat('☏ ', sin1.ddd, ')', sin1.phone1), sin1.office, sin1.hwoaju, sin1.zcode, if(sin1.addbm = '1', 'X', ''), sin1.juso, sin1.bunji, sin2.famiry, if(sin2.yy = '', '', concat(sin2.yy, '생')), concat(if(sin2.mm = '', '', concat(lpad(sin2.mm, 2, '0'), '.')), if(sin2.dd = '', '', lpad(sin2.dd, 2, '0'))), if(sin2.ox = '.', concat(sin2.ox, sin2.irum), concat(' ', sin2.irum)), concat(sin2.pm, sin2.stime, if(sin2.nai = 0, '', concat(sin2.nai, '년 ', if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), '세')), ' ', sin2.birum), sin2.handphone, sin2.bigo, sin1.nalja, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select rcode, concat(mcode, ' 1 ', @CNT:= @CNT + 1) as mcode2 from sindo2 order by mcode, fno) sin3 on sin2.rcode = sin3.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
						dbc.DataUpdate2(qry2, qry3);
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry3 = "";
							qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 order by yg.mcode, yg.ycnt";
							dbc.DataUpdate(qry3);
							qry2 = "";
							qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "insert into chwpretb (mcode, prt_key, birum, juso, bunji, daeju) select yg.mcode, concat(yg.mcode, ' 2 1'), yg.birum, sin1.juso, sin1.bunji, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 group by yg.mcode";
							dbc.DataUpdate(qry2);
						}
						else
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join yghs yhs on yg.mcode = yhs.mcode where yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode";
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry3 = "";
								qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode join yghs yhs on yg.mcode = yhs.mcode " + Where + Where2 + "and yg.chck = 1 and yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode order by yhs.mcode, yhs.ycnt";
								dbc.DataUpdate(qry3);
								qry2 = "";
								qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "insert into chwpretb (mcode, prt_key, birum, juso, bunji, daeju) select yg.mcode, concat(yg.mcode, ' 2 1'), yg.birum, sin1.juso, sin1.bunji, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 group by yg.mcode";
								dbc.DataUpdate(qry2);
							}
						}
						qry2 = "";
						qry2 = "select * from chwpretb order by mcode, mid(prt_key, 13, 1) * 1, mid(prt_key, 15, length(prt_key)) * 1, gt_field";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							string text10 = "";
							if (dr[16].ToString() != "")
							{
								DateTime dateTime6 = default;
								text10 = Convert.ToDateTime(dr[16].ToString()).ToString("yyyy-MM-dd");
							}
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), text10, dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\ChukwonB2.xml");
						Pre_Ch2 pre_Ch60 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch60.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm4 in Application.OpenForms)
							{
								if (openForm4.Name == "Pre_Ch2")
								{
									openForm4.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "5":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("office", typeof(string));
					dt.Columns.Add("hwoaju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("famiry", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("bigo", typeof(string));
					dt.Columns.Add("nalja", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select sin1.mcode, concat('☏ ', sin1.ddd, ')', sin1.phone1), sin1.office, sin1.hwoaju, sin1.zcode, if(sin1.addbm = '1', 'X', ''), sin1.juso, sin1.bunji, sin2.famiry, if(sin2.yy = '', '', concat(sin2.yy, '생')), if(sin2.mm = '', '', concat(lpad(sin2.mm, 2, '0'), '.')), if(sin2.dd = '', '', lpad(sin2.dd, 2, '0')), if(sin2.ox = '.', concat(sin2.ox, sin2.irum), concat(' ', sin2.irum)), concat(sin2.pm, sin2.stime, if(sin2.nai = 0, '', concat(sin2.nai, '년 ', if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), '세')), ' ', sin2.birum), sin2.handphone, sin2.bigo, sin1.nalja, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
						dr2 = dbc.GetData(qry2);
						while (dr2.Read())
						{
							DateTime dateTime5 = default;
							dateTime5 = Convert.ToDateTime(dr2[16].ToString());
							dt.Rows.Add(dr2[0].ToString(), dr2[1].ToString(), dr2[2].ToString(), dr2[3].ToString(), dr2[4].ToString(), dr2[5].ToString(), dr2[6].ToString(), dr2[7].ToString(), dr2[8].ToString(), dr2[9].ToString(), dr2[10].ToString() + dr2[11].ToString(), dr2[12].ToString(), dr2[13].ToString(), dr2[14].ToString(), dr2[15].ToString(), dateTime5.ToString("yyyy-MM-dd"), dr2[17].ToString());
						}
						dr2.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\ChukwonC1.xml");
						Pre_Ch2 pre_Ch59 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch59.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm5 in Application.OpenForms)
							{
								if (openForm5.Name == "Pre_Ch2")
								{
									openForm5.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "6":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("office", typeof(string));
					dt.Columns.Add("hwoaju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("famiry", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("bigo", typeof(string));
					dt.Columns.Add("nalja", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("gt_field", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "SET @CNT = 0";
						qry3 = "";
						qry3 = "insert into chwpretb (mcode, prt_key, phone1, office, hwoaju, zcode, addbm, juso, bunji, famiry, yy, mmdd, irum, nai, handphone, bigo, nalja, daeju) select sin1.mcode, sin3.mcode2, concat('☏ ', sin1.ddd, ')', sin1.phone1), sin1.office, sin1.hwoaju, sin1.zcode, if(sin1.addbm = '1', 'X', ''), sin1.juso, sin1.bunji, sin2.famiry, if(sin2.yy = '', '', concat(sin2.yy, '생')), concat(if(sin2.mm = '', '', concat(lpad(sin2.mm, 2, '0'), '.')), if(sin2.dd = '', '', lpad(sin2.dd, 2, '0'))), if(sin2.ox = '.', concat(sin2.ox, sin2.irum), concat(' ', sin2.irum)), concat(sin2.pm, sin2.stime, if(sin2.nai = 0, '', concat(sin2.nai, '년 ', if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), '세')), ' ', sin2.birum), sin2.handphone, sin2.bigo, sin1.nalja, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select rcode, concat(mcode, ' 1 ', @CNT:= @CNT + 1) as mcode2 from sindo2 order by mcode, fno) sin3 on sin2.rcode = sin3.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
						dbc.DataUpdate2(qry2, qry3);
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry3 = "";
							qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 order by yg.mcode, yg.ycnt";
							dbc.DataUpdate(qry3);
							qry2 = "";
							qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "insert into chwpretb (mcode, prt_key, birum, juso, bunji, daeju) select yg.mcode, concat(yg.mcode, ' 2 1'), yg.birum, sin1.juso, sin1.bunji, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 group by yg.mcode";
							dbc.DataUpdate(qry2);
						}
						else
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join yghs yhs on yg.mcode = yhs.mcode where yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode";
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry3 = "";
								qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode join yghs yhs on yg.mcode = yhs.mcode " + Where + Where2 + "and yg.chck = 1 and yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode order by yhs.mcode, yhs.ycnt";
								dbc.DataUpdate(qry3);
								qry2 = "";
								qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "insert into chwpretb (mcode, prt_key, birum, juso, bunji, daeju) select yg.mcode, concat(yg.mcode, ' 2 1'), yg.birum, sin1.juso, sin1.bunji, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 group by yg.mcode";
								dbc.DataUpdate(qry2);
							}
						}
						qry2 = "";
						qry2 = "select * from chwpretb order by mcode, mid(prt_key, 13, 1) * 1, mid(prt_key, 15, length(prt_key)) * 1, gt_field";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							string text9 = "";
							if (dr[16].ToString() != "")
							{
								DateTime dateTime3 = default;
								text9 = Convert.ToDateTime(dr[16].ToString()).ToString("yyyy-MM-dd");
							}
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), text9, dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[30].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\ChukwonC2.xml");
						Pre_Ch2 pre_Ch57 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch57.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm6 in Application.OpenForms)
							{
								if (openForm6.Name == "Pre_Ch2")
								{
									openForm6.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				}
				break;
			case "2":
				dt = new DataTable();
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("mcode_s", typeof(string));
				dt.Columns.Add("gubun", typeof(string));
				dt.Columns.Add("rcode", typeof(string));
				dt.Columns.Add("daeju", typeof(string));
				dt.Columns.Add("daeju_yy", typeof(string));
				dt.Columns.Add("zcode", typeof(string));
				dt.Columns.Add("addbm", typeof(string));
				dt.Columns.Add("juso", typeof(string));
				dt.Columns.Add("bunji", typeof(string));
				dt.Columns.Add("hwoaju", typeof(string));
				dt.Columns.Add("ox", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("famiry", typeof(string));
				dt.Columns.Add("yy", typeof(string));
				dt.Columns.Add("mm", typeof(string));
				dt.Columns.Add("dd", typeof(string));
				dt.Columns.Add("pm", typeof(string));
				dt.Columns.Add("nai", typeof(string));
				dt.Columns.Add("fno", typeof(string));
				dt.Columns.Add("s_date", typeof(string));
				dt.Columns.Add("e_date", typeof(string));
				dt.Columns.Add("hcode", typeof(string));
				dt.Columns.Add("gido", typeof(string));
				dt.Columns.Add("keum", typeof(string));
				dt.Columns.Add("ch1", typeof(string));
				dt.Columns.Add("ch2", typeof(string));
				dt.Columns.Add("ch3", typeof(string));
				dt.Columns.Add("ch4", typeof(string));
				dt.Columns.Add("ch5", typeof(string));
				dt.Columns.Add("ch6", typeof(string));
				dt.Columns.Add("ch7", typeof(string));
				dt.Columns.Add("ch8", typeof(string));
				dt.Columns.Add("ch9", typeof(string));
				dt.Columns.Add("ch10", typeof(string));
				dt.Columns.Add("chano", typeof(string));
				switch (JCHSDPcheck3_Dpy1)
				{
				case "1":
					switch (JCHSDPcheck3_Dpy2)
					{
					case "1":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.gubun != 0 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 and C.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 and C.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 and C.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 and C.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and C.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and C.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(C.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and C.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 C join sindo2 sin2 on C.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from sindo2 group by mcode, gno1) A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select * from sindo2 where dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from sindo2 where dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from sindo2 where dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from sindo2 where dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from sindo2 where dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from sindo2 where dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from sindo2 where dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from sindo2 where dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from sindo2 where dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from sindo2 where dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "and A.chck = 1 order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy1.xml");
								Pre_Ch2 pre_Ch49 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch49.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm7 in Application.OpenForms)
									{
										if (openForm7.Name == "Pre_Ch2")
										{
											openForm7.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 and C.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 and C.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 and C.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 and C.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and C.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and C.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(C.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and C.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 C on C.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,s_date,e_date,hcode,gido,keum,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, D.s_date, D.e_date, D.hcode, D.gido, D.keum, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from sindo2 group by mcode, gno1) A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select HS1.hcode, HS1.mcode, HS1.s_date, HS1.e_date, HS1.gido, HS1.keum from (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, S1.fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1) HS1 join (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, min(S1.fno) min_fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1 group by S2.hnum, S2.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode) D on B.mcode = D.mcode join (select * from sindo2 where dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from sindo2 where dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from sindo2 where dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from sindo2 where dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from sindo2 where dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from sindo2 where dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from sindo2 where dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from sindo2 where dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from sindo2 where dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from sindo2 where dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,s_date,e_date,hcode,gido,keum,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, D.s_date, D.e_date, D.hcode, D.gido, D.keum, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from haengsa group by mcode, gno1 having hnum = " + JCHSDPcheck6_Hs_Hnum + ") A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select HS1.hcode, HS1.mcode, HS1.s_date, HS1.e_date, HS1.gido, HS1.keum from (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, S1.fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1) HS1 join (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, min(S1.fno) min_fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1 group by S2.hnum, S2.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode) D on B.mcode = D.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy1.xml");
							Pre_Ch2 pre_Ch50 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch50.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm8 in Application.OpenForms)
								{
									if (openForm8.Name == "Pre_Ch2")
									{
										openForm8.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "2":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy1_G1.xml");
								Pre_Ch2 pre_Ch51 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch51.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm9 in Application.OpenForms)
									{
										if (openForm9.Name == "Pre_Ch2")
										{
											openForm9.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy1_G1.xml");
							Pre_Ch2 pre_Ch52 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch52.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm10 in Application.OpenForms)
								{
									if (openForm10.Name == "Pre_Ch2")
									{
										openForm10.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "3":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.chano != '' " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy1_C1.xml");
								Pre_Ch2 pre_Ch47 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch47.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm11 in Application.OpenForms)
									{
										if (openForm11.Name == "Pre_Ch2")
										{
											openForm11.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + "and sin2.chano != '' " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy1_C1.xml");
							Pre_Ch2 pre_Ch48 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch48.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm12 in Application.OpenForms)
								{
									if (openForm12.Name == "Pre_Ch2")
									{
										openForm12.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "4":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy1_T1.xml");
								Pre_Ch2 pre_Ch45 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch45.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm13 in Application.OpenForms)
									{
										if (openForm13.Name == "Pre_Ch2")
										{
											openForm13.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy1_T1.xml");
							Pre_Ch2 pre_Ch46 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch46.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm14 in Application.OpenForms)
								{
									if (openForm14.Name == "Pre_Ch2")
									{
										openForm14.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					break;
				case "2":
					switch (JCHSDPcheck3_Dpy2)
					{
					case "1":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.gubun != 0 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 and C.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 and C.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 and C.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 and C.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and C.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and C.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(C.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and C.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 C join sindo2 sin2 on C.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from sindo2 group by mcode, gno1) A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select * from sindo2 where dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from sindo2 where dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from sindo2 where dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from sindo2 where dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from sindo2 where dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from sindo2 where dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from sindo2 where dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from sindo2 where dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from sindo2 where dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from sindo2 where dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "and A.chck = 1 order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy2.xml");
								Pre_Ch2 pre_Ch41 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch41.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm15 in Application.OpenForms)
									{
										if (openForm15.Name == "Pre_Ch2")
										{
											openForm15.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 and C.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 and C.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 and C.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 and C.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and C.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and C.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(C.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and C.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 C on C.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,s_date,e_date,hcode,gido,keum,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, D.s_date, D.e_date, D.hcode, D.gido, D.keum, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from sindo2 group by mcode, gno1) A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select HS1.hcode, HS1.mcode, HS1.s_date, HS1.e_date, HS1.gido, HS1.keum from (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, S1.fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1) HS1 join (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, min(S1.fno) min_fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1 group by S2.hnum, S2.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode) D on B.mcode = D.mcode join (select * from sindo2 where dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from sindo2 where dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from sindo2 where dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from sindo2 where dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from sindo2 where dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from sindo2 where dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from sindo2 where dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from sindo2 where dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from sindo2 where dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from sindo2 where dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,s_date,e_date,hcode,gido,keum,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, D.s_date, D.e_date, D.hcode, D.gido, D.keum, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from haengsa group by mcode, gno1 having hnum = " + JCHSDPcheck6_Hs_Hnum + ") A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select HS1.hcode, HS1.mcode, HS1.s_date, HS1.e_date, HS1.gido, HS1.keum from (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, S1.fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1) HS1 join (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, min(S1.fno) min_fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1 group by S2.hnum, S2.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode) D on B.mcode = D.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy2.xml");
							Pre_Ch2 pre_Ch42 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch42.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm16 in Application.OpenForms)
								{
									if (openForm16.Name == "Pre_Ch2")
									{
										openForm16.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "2":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy2_G1.xml");
								Pre_Ch2 pre_Ch43 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch43.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm17 in Application.OpenForms)
									{
										if (openForm17.Name == "Pre_Ch2")
										{
											openForm17.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy2_G1.xml");
							Pre_Ch2 pre_Ch44 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch44.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm18 in Application.OpenForms)
								{
									if (openForm18.Name == "Pre_Ch2")
									{
										openForm18.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "3":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.chano != '' " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy2_C1.xml");
								Pre_Ch2 pre_Ch39 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch39.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm19 in Application.OpenForms)
									{
										if (openForm19.Name == "Pre_Ch2")
										{
											openForm19.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + "and sin2.chano != '' " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy2_C1.xml");
							Pre_Ch2 pre_Ch40 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch40.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm20 in Application.OpenForms)
								{
									if (openForm20.Name == "Pre_Ch2")
									{
										openForm20.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "4":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy2_T1.xml");
								Pre_Ch2 pre_Ch37 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch37.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm21 in Application.OpenForms)
									{
										if (openForm21.Name == "Pre_Ch2")
										{
											openForm21.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy2_T1.xml");
							Pre_Ch2 pre_Ch38 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch38.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm22 in Application.OpenForms)
								{
									if (openForm22.Name == "Pre_Ch2")
									{
										openForm22.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					break;
				case "3":
					switch (JCHSDPcheck3_Dpy2)
					{
					case "1":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.gubun != 0 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 and C.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 and C.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where C.gubun = 1 and C.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where C.gubun = 2 and C.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where C.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and C.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and C.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(C.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and C.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 C join sindo2 sin2 on C.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from sindo2 group by mcode, gno1) A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select * from sindo2 where dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from sindo2 where dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from sindo2 where dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from sindo2 where dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from sindo2 where dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from sindo2 where dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from sindo2 where dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from sindo2 where dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from sindo2 where dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from sindo2 where dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "and A.chck = 1 order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy3.xml");
								Pre_Ch2 pre_Ch33 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch33.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm23 in Application.OpenForms)
									{
										if (openForm23.Name == "Pre_Ch2")
										{
											openForm23.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 and C.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 and C.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where C.gubun = 1 and C.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where C.gubun = 2 and C.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where C.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and C.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and C.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(C.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and C.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 C on C.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,s_date,e_date,hcode,gido,keum,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, D.s_date, D.e_date, D.hcode, D.gido, D.keum, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from sindo2 group by mcode, gno1) A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select HS1.hcode, HS1.mcode, HS1.s_date, HS1.e_date, HS1.gido, HS1.keum from (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, S1.fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1) HS1 join (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, min(S1.fno) min_fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1 group by S2.hnum, S2.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode) D on B.mcode = D.mcode join (select * from sindo2 where dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from sindo2 where dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from sindo2 where dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from sindo2 where dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from sindo2 where dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from sindo2 where dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from sindo2 where dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from sindo2 where dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from sindo2 where dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from sindo2 where dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(mcode,mcode_s,gubun,rcode,daeju,daeju_yy,zcode,addbm,juso,bunji,hwoaju,ox,irum,famiry,yy,mm,dd,pm,nai,fno,s_date,e_date,hcode,gido,keum,ch1,ch2,ch3,ch4,ch5,ch6,ch7,ch8,ch9,ch10) select A.mcode, A.gno1, A.gubun, B.rcode, if((select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select D1.irum from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select irum from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), if((select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode) is null, (select if(D1.yy='','',concat(D1.yy, '생')) from sindo2 D1 join (select mcode, min(fno) min_fno from sindo2 where chck = 1 group by mcode) D2 on D1.fno = D2.min_fno and D1.mcode = D2.mcode where D1.mcode = A.mcode), (select if(yy='','',concat(yy, '생')) from sindo2 where ox = '.' and chck = 1 and mcode = A.mcode)), C.zcode, C.addbm, C.juso, C.bunji, C.hwoaju, B.ox, B.irum, B.famiry, B.yy, B.mm, B.dd, B.pm, B.nai, B.fno, D.s_date, D.e_date, D.hcode, D.gido, D.keum, concat(if(F1.yy='','\u3000\u3000\u3000',concat(F1.yy, '생')), ' ', if(F1.ox='.',F1.ox,' '),F1.irum), concat(if(F2.yy='','\u3000\u3000\u3000',concat(F2.yy, '생')), ' ', if(F2.ox='.',F2.ox,' '),F2.irum), concat(if(F3.yy='','\u3000\u3000\u3000',concat(F3.yy, '생')), ' ', if(F3.ox='.',F3.ox,' '),F3.irum), concat(if(F4.yy='','\u3000\u3000\u3000',concat(F4.yy, '생')), ' ', if(F4.ox='.',F4.ox,' '),F4.irum), concat(if(F5.yy='','\u3000\u3000\u3000',concat(F5.yy, '생')), ' ', if(F5.ox='.',F5.ox,' '),F5.irum), concat(if(F6.yy='','\u3000\u3000\u3000',concat(F6.yy, '생')), ' ', if(F6.ox='.',F6.ox,' '),F6.irum), concat(if(F7.yy='','\u3000\u3000\u3000',concat(F7.yy, '생')), ' ', if(F7.ox='.',F7.ox,' '),F7.irum), concat(if(F8.yy='','\u3000\u3000\u3000',concat(F8.yy, '생')), ' ', if(F8.ox='.',F8.ox,' '),F8.irum), concat(if(F9.yy='','\u3000\u3000\u3000',concat(F9.yy, '생')), ' ', if(F9.ox='.',F9.ox,' '),F9.irum), concat(if(F10.yy='','\u3000\u3000\u3000',concat(F10.yy, '생')), ' ', if(F10.ox='.',F10.ox,' '),F10.irum) from (select * from haengsa group by mcode, gno1 having hnum = " + JCHSDPcheck6_Hs_Hnum + ") A join (select * from sindo2 where ox = '.') B on A.mcode = B.mcode join sindo1 C on A.mcode = C.mcode join (select HS1.hcode, HS1.mcode, HS1.s_date, HS1.e_date, HS1.gido, HS1.keum from (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, S1.fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1) HS1 join (select S2.hcode, S2.mcode, S2.s_date, S2.e_date, S2.gido, S2.keum, min(S1.fno) min_fno from sindo2 S1 join haengsa S2 on S1.rcode = S2.rcode where S2.hnum = " + JCHSDPcheck6_Hs_Hnum + " and S1.chck = 1 group by S2.hnum, S2.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode) D on B.mcode = D.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 1) F1 on A.mcode = F1.mcode and A.gno1 = F1.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 2) F2 on A.mcode = F2.mcode and A.gno1 = F2.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 3) F3 on A.mcode = F3.mcode and A.gno1 = F3.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 4) F4 on A.mcode = F4.mcode and A.gno1 = F4.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 5) F5 on A.mcode = F5.mcode and A.gno1 = F5.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 6) F6 on A.mcode = F6.mcode and A.gno1 = F6.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 7) F7 on A.mcode = F7.mcode and A.gno1 = F7.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 8) F8 on A.mcode = F8.mcode and A.gno1 = F8.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 9) F9 on A.mcode = F9.mcode and A.gno1 = F9.gno1 left join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and dpno = 10) F10 on A.mcode = F10.mcode and A.gno1 = F10.gno1 " + Where + Where2 + "order by A.mcode, A.fno";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy3.xml");
							Pre_Ch2 pre_Ch34 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch34.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm24 in Application.OpenForms)
								{
									if (openForm24.Name == "Pre_Ch2")
									{
										openForm24.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "2":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy3_G1.xml");
								Pre_Ch2 pre_Ch35 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch35.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm25 in Application.OpenForms)
									{
										if (openForm25.Name == "Pre_Ch2")
										{
											openForm25.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy3_G1.xml");
							Pre_Ch2 pre_Ch36 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch36.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm26 in Application.OpenForms)
								{
									if (openForm26.Name == "Pre_Ch2")
									{
										openForm26.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "3":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.chano != '' " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy3_C1.xml");
								Pre_Ch2 pre_Ch31 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch31.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm27 in Application.OpenForms)
									{
										if (openForm27.Name == "Pre_Ch2")
										{
											openForm27.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + "and sin2.chano != '' " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "and sin2.chano != '' order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy3_C1.xml");
							Pre_Ch2 pre_Ch32 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch32.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm28 in Application.OpenForms)
								{
									if (openForm28.Name == "Pre_Ch2")
									{
										openForm28.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "4":
						if (JCHSDPcheck4_Hs_Ck == "1")
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
								}
							}
							if (radioButton67.Checked)
							{
								if (radioButton68.Checked)
								{
									if (radioButton98.Checked)
									{
										Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
									}
									else
									{
										Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
									}
								}
								else if (radioButton69.Checked)
								{
									Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								}
								else if (radioButton70.Checked)
								{
									Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
								}
							}
							else
							{
								Where2 = "";
							}
							qry2 = "";
							qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
								qry2 = "";
								qry2 = "select * from sdp_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Dpy3_T1.xml");
								Pre_Ch2 pre_Ch29 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch29.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm29 in Application.OpenForms)
									{
										if (openForm29.Name == "Pre_Ch2")
										{
											openForm29.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo2 sin2 join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + Where + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							if (JCHSDPcheck_DongChamck == "1")
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " group by mcode) hs on sin2.mcode = hs.mcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							else
							{
								qry2 = "";
								qry2 = "insert into sdp_tb(gubun, daeju, zcode, addbm, juso, bunji, rcode, ox, irum, famiry, yy, mm, dd, pm, nai, fno, chano, gido, hcode, mcode, mcode_s, daeju_yy) select sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.rcode, sin2.ox, sin2.irum, sin2.famiry, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin2.nai, sin2.fno, sin2.chano, if((select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.gido from (select A.gido, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.gido, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select gido from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), if((select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode) is null, (select HS1.hcode from (select A.hcode, A.mcode, B.fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1) HS1 join (select A.hcode, A.mcode, min(B.fno) min_fno from haengsa A join sindo2 B on A.rcode = B.rcode where A.hnum = " + JCHSDPcheck6_Hs_Hnum + " and B.chck = 1 group by A.mcode) HS2 on HS1.fno = HS2.min_fno and HS1.mcode = HS2.mcode where HS1.mcode = sin2.mcode), (select hcode from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + " and rcode = sin2.rcode)), sin1.mcode, sin2.rcode, concat(if(sin2.yy='','\u3000\u3000\u3000',concat(sin2.yy, '생'))) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on sin2.rcode = hs.rcode " + Where + Where2 + "order by sin2.mcode, sin2.fno";
								dr2 = dbc.GetData(qry2);
							}
							qry2 = "";
							qry2 = "select * from sdp_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString(), dr[33].ToString(), dr[34].ToString(), dr[35].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Dpy3_T1.xml");
							Pre_Ch2 pre_Ch30 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch30.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm30 in Application.OpenForms)
								{
									if (openForm30.Name == "Pre_Ch2")
									{
										openForm30.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					break;
				}
				break;
			case "3":
				switch (JCHSDPcheck8_Yg_Form)
				{
				case "1":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("mcode_s", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ygtit", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("yg1", typeof(string));
					dt.Columns.Add("yg2", typeof(string));
					dt.Columns.Add("yg3", typeof(string));
					dt.Columns.Add("yg4", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.gubun != 0 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton90.Checked)
						{
							Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
						}
						else if (radioButton91.Checked)
						{
							Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (JCHSDPcheck2_Yg_Ck == "1")
					{
						qry2 = "";
						qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno1) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where ypno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno1 = yg1.gno1 left join (select * from youngga where ypno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno1 = yg2.gno1 left join(select * from youngga where ypno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno1 = yg3.gno1 left join(select * from youngga where ypno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno1 = yg4.gno1 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg01.xml");
							Pre_Ch2 pre_Ch18 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch18.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm31 in Application.OpenForms)
								{
									if (openForm31.Name == "Pre_Ch2")
									{
										openForm31.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					qry2 = "";
					qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno1) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno1 = yg1.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno1 = yg2.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno1 = yg3.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno1 = yg4.gno1 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = "select * from yg_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Yg01.xml");
						Pre_Ch2 pre_Ch19 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch19.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm32 in Application.OpenForms)
							{
								if (openForm32.Name == "Pre_Ch2")
								{
									openForm32.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "2":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("mcode_s", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ygtit", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("yg1", typeof(string));
					dt.Columns.Add("yg2", typeof(string));
					dt.Columns.Add("yg3", typeof(string));
					dt.Columns.Add("yg4", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.gubun != 0 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton90.Checked)
						{
							Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
						}
						else if (radioButton91.Checked)
						{
							Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (JCHSDPcheck2_Yg_Ck == "1")
					{
						qry2 = "";
						qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno1) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where ypno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno1 = yg1.gno1 left join (select * from youngga where ypno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno1 = yg2.gno1 left join(select * from youngga where ypno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno1 = yg3.gno1 left join(select * from youngga where ypno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno1 = yg4.gno1 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg02.xml");
							Pre_Ch2 pre_Ch16 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch16.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm33 in Application.OpenForms)
								{
									if (openForm33.Name == "Pre_Ch2")
									{
										openForm33.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					qry2 = "";
					qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno1) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno1 = yg1.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno1 = yg2.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno1 = yg3.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno1 = yg4.gno1 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = "select * from yg_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Yg02.xml");
						Pre_Ch2 pre_Ch17 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch17.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm34 in Application.OpenForms)
							{
								if (openForm34.Name == "Pre_Ch2")
								{
									openForm34.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "3":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("mcode_s", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ygtit", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("yg1", typeof(string));
					dt.Columns.Add("yg2", typeof(string));
					dt.Columns.Add("yg3", typeof(string));
					dt.Columns.Add("yg4", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.gubun != 0 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton90.Checked)
						{
							Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
						}
						else if (radioButton91.Checked)
						{
							Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (JCHSDPcheck2_Yg_Ck == "1")
					{
						qry2 = "";
						qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno1) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where ypno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno1 = yg1.gno1 left join (select * from youngga where ypno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno1 = yg2.gno1 left join(select * from youngga where ypno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno1 = yg3.gno1 left join(select * from youngga where ypno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno1 = yg4.gno1 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg03.xml");
							Pre_Ch2 pre_Ch27 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch27.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm35 in Application.OpenForms)
								{
									if (openForm35.Name == "Pre_Ch2")
									{
										openForm35.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					qry2 = "";
					qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno1) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno1 = yg1.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno1 = yg2.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno1 = yg3.gno1 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and ypno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno1 = yg4.gno1 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = "select * from yg_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Yg03.xml");
						Pre_Ch2 pre_Ch28 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch28.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm36 in Application.OpenForms)
							{
								if (openForm36.Name == "Pre_Ch2")
								{
									openForm36.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "4":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("office", typeof(string));
					dt.Columns.Add("hwoaju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("famiry", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("bigo", typeof(string));
					dt.Columns.Add("nalja", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("gt_field", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("rpt_head", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("jsmm", typeof(string));
					dt.Columns.Add("jsdd", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.gubun != 0 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton90.Checked)
						{
							Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
						}
						else if (radioButton91.Checked)
						{
							Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
						}
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry3 = "";
							qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 order by yg.mcode, yg.ycnt";
							dbc.DataUpdate(qry3);
							qry2 = "";
							qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
							dbc.DataUpdate(qry2);
						}
						else
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join yghs yhs on yg.mcode = yhs.mcode where yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode";
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry3 = "";
								qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office, hcode) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt, yhs.hcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode join yghs yhs on yg.mcode = yhs.mcode " + Where + Where2 + "and yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode order by yhs.mcode, yhs.ycnt";
								dbc.DataUpdate(qry3);
								qry2 = "";
								qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
								dbc.DataUpdate(qry2);
							}
						}
						qry2 = "";
						qry2 = "select * from chwpretb order by mid(prt_key, 13, 1) * 1, mid(prt_key, 15, length(prt_key)) * 1, gt_field";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							string text5 = "";
							if (dr[16].ToString() != "")
							{
								DateTime dateTime2 = default;
								text5 = Convert.ToDateTime(dr[16].ToString()).ToString("yyyy-MM-dd");
							}
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), text5, dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Yg04.xml");
						Pre_Ch2 pre_Ch26 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch26.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm37 in Application.OpenForms)
							{
								if (openForm37.Name == "Pre_Ch2")
								{
									openForm37.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "5":
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("office", typeof(string));
					dt.Columns.Add("hwoaju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("famiry", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("bigo", typeof(string));
					dt.Columns.Add("nalja", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("gt_field", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("rpt_head", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("jsmm", typeof(string));
					dt.Columns.Add("jsdd", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.gubun != 0 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton90.Checked)
						{
							Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
						}
						else if (radioButton91.Checked)
						{
							Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
						}
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry3 = "";
							qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office, phone1, hwoaju, zcode, addbm) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt, concat('☏ ', sin1.ddd, ')', sin1.phone1), sin1.hwoaju, sin1.zcode, if(sin1.addbm = '1', 'X', '') from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 order by yg.mcode, yg.ycnt";
							dbc.DataUpdate(qry3);
							qry2 = "";
							qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office, phone1, hwoaju, zcode, addbm) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office, phone1, hwoaju, zcode, addbm from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
							dbc.DataUpdate(qry2);
						}
						else
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join yghs yhs on yg.mcode = yhs.mcode where yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode";
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry3 = "";
								qry3 = "insert into chwpretb (rpt_head, mcode, prt_key, ycnt, mang, bgwoan, bon, sex, yirum, mangend, birum, end, ygwoan, juso, bunji, daeju, office, hcode, phone1, hwoaju, zcode, addbm) select distinct(yg.rcode), yg.mcode, concat(yg.mcode, ' 2 ', cast(yg.rcode as int) + 1), yg.ycnt, '" + mang_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, '" + mangend_sel + "', yg.birum, yg.end, yg.ygwoan, sin1.juso, sin1.bunji, sin1.daeju, yg.bgcnt, yhs.hcode, concat('☏ ', sin1.ddd, ')', sin1.phone1), sin1.hwoaju, sin1.zcode, if(sin1.addbm = '1', 'X', '') from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode join youngga yg on sin1.mcode = yg.mcode join yghs yhs on yg.mcode = yhs.mcode " + Where + Where2 + "and yhs.hnum = " + JCHSDPcheck2_Yg_Hnum + " and yg.rcode = yhs.rcode order by yhs.mcode, yhs.ycnt";
								dbc.DataUpdate(qry3);
								qry2 = "";
								qry2 = "insert into chwpretb (mcode, prt_key, birum, gt_field, juso, bunji, daeju, office, hcode, phone1, hwoaju, zcode, addbm) select mcode, concat(left(prt_key, 14), cast(mid(prt_key, 15, length(prt_key)) as int) - 1), birum, concat(ygwoan, ' ', birum, ' ', end), juso, bunji, daeju, office, hcode, phone1, hwoaju, zcode, addbm from chwpretb where mid(prt_key, 13, 1) = '2' group by mcode, office";
								dbc.DataUpdate(qry2);
							}
						}
						qry2 = "";
						qry2 = "select * from chwpretb order by mid(prt_key, 13, 1) * 1, mid(prt_key, 15, length(prt_key)) * 1, gt_field";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							string text4 = "";
							if (dr[16].ToString() != "")
							{
								DateTime dateTime = default;
								text4 = Convert.ToDateTime(dr[16].ToString()).ToString("yyyy-MM-dd");
							}
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), text4, dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), dr[31].ToString(), dr[32].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Yg04.xml");
						Pre_Ch2 pre_Ch9 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch9.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm38 in Application.OpenForms)
							{
								if (openForm38.Name == "Pre_Ch2")
								{
									openForm38.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "6":
				{
					string jCHSDPcheck11_Hbsncd = JCHSDPcheck9_Yg_Dp_Ck1;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (!(jCHSDPcheck11_Hbsncd == "2"))
						{
							break;
						}
						dt = new DataTable();
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("mcode_s", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ygtit", typeof(string));
						dt.Columns.Add("ycnt", typeof(string));
						dt.Columns.Add("mang", typeof(string));
						dt.Columns.Add("mangend", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("bon", typeof(string));
						dt.Columns.Add("sex", typeof(string));
						dt.Columns.Add("yirum", typeof(string));
						dt.Columns.Add("ygwoan", typeof(string));
						dt.Columns.Add("birum", typeof(string));
						dt.Columns.Add("end", typeof(string));
						dt.Columns.Add("yg1", typeof(string));
						dt.Columns.Add("yg2", typeof(string));
						dt.Columns.Add("yg3", typeof(string));
						dt.Columns.Add("yg4", typeof(string));
						dt.Columns.Add("hcode", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton90.Checked)
							{
								Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
							}
							else if (radioButton91.Checked)
							{
								Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "SET @CNT = 0";
								qry3 = "";
								qry3 = "insert into yg_tb(mcode, mcode_s, rcode, gubun, daeju, prt_key, zcode, addbm, juso, bunji, ygtit, ycnt, mang, mangend, bgwoan, bon, sex, yirum, ygwoan, birum, end, yg1) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, concat(yg.mcode, ' 2 ', @CNT:= @CNT + 1), sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "', '" + mangend_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg.bgwoan) when 15 then yg.bgwoan when 12 then concat(yg.bgwoan, '\u3000') when 9 then concat(yg.bgwoan, '\u3000\u3000') when 6 then concat(yg.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.bon) when 6 then yg.bon when 3 then concat(yg.bon, '\u3000') else '\u3000\u3000' end, case length(yg.sex) when 6 then yg.sex when 3 then concat(yg.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg.yirum) when 15 then yg.yirum when 12 then concat(yg.yirum, '\u3000') when 9 then concat(yg.yirum, '\u3000\u3000') when 6 then concat(yg.yirum, '\u3000\u3000\u3000') when 3 then concat(yg.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.mangend) when 6 then yg.mangend when 3 then concat(yg.mangend, '\u3000') else '\u3000\u3000' end) as yg1 from sindo1 sin1 join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 order by yg.mcode, yg.ycnt";
								dbc.DataUpdate2(qry2, qry3);
								qry2 = "";
								qry2 = "select * from yg_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Yg06_GS1.xml");
								Pre_Ch2 pre_Ch10 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch10.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm39 in Application.OpenForms)
									{
										if (openForm39.Name == "Pre_Ch2")
										{
											openForm39.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						qry2 = "";
						qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "SET @CNT = 0";
							qry3 = "";
							qry3 = "insert into yg_tb(mcode, mcode_s, rcode, gubun, daeju, prt_key, zcode, addbm, juso, bunji, ygtit, ycnt, mang, mangend, bgwoan, bon, sex, yirum, ygwoan, birum, end, yg1, hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, concat(yg.mcode, ' 2 ', @CNT:= @CNT + 1), sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "', '" + mangend_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg.bgwoan) when 15 then yg.bgwoan when 12 then concat(yg.bgwoan, '\u3000') when 9 then concat(yg.bgwoan, '\u3000\u3000') when 6 then concat(yg.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.bon) when 6 then yg.bon when 3 then concat(yg.bon, '\u3000') else '\u3000\u3000' end, case length(yg.sex) when 6 then yg.sex when 3 then concat(yg.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg.yirum) when 15 then yg.yirum when 12 then concat(yg.yirum, '\u3000') when 9 then concat(yg.yirum, '\u3000\u3000') when 6 then concat(yg.yirum, '\u3000\u3000\u3000') when 3 then concat(yg.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.mangend) when 6 then yg.mangend when 3 then concat(yg.mangend, '\u3000') else '\u3000\u3000' end) as yg1, yg.hcode from sindo1 sin1 join yghs yg on sin1.mcode = yg.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum + " order by yg.mcode, yg.ycnt";
							dbc.DataUpdate2(qry2, qry3);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg06_GS1.xml");
							Pre_Ch2 pre_Ch11 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch11.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm40 in Application.OpenForms)
								{
									if (openForm40.Name == "Pre_Ch2")
									{
										openForm40.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					jCHSDPcheck11_Hbsncd = JCHSDPcheck9_Yg_Dp_Ck2;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (!(jCHSDPcheck11_Hbsncd == "2"))
						{
							break;
						}
						dt = new DataTable();
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("mcode_s", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ygtit", typeof(string));
						dt.Columns.Add("ycnt", typeof(string));
						dt.Columns.Add("mang", typeof(string));
						dt.Columns.Add("mangend", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("bon", typeof(string));
						dt.Columns.Add("sex", typeof(string));
						dt.Columns.Add("yirum", typeof(string));
						dt.Columns.Add("ygwoan", typeof(string));
						dt.Columns.Add("birum", typeof(string));
						dt.Columns.Add("end", typeof(string));
						dt.Columns.Add("yg1", typeof(string));
						dt.Columns.Add("yg2", typeof(string));
						dt.Columns.Add("yg3", typeof(string));
						dt.Columns.Add("yg4", typeof(string));
						dt.Columns.Add("hcode", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton90.Checked)
							{
								Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
							}
							else if (radioButton91.Checked)
							{
								Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from youngga where dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join(select * from youngga where dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join(select * from youngga where dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "select * from yg_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Yg06.xml");
								Pre_Ch2 pre_Ch12 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch12.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm41 in Application.OpenForms)
									{
										if (openForm41.Name == "Pre_Ch2")
										{
											openForm41.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						qry2 = "";
						qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg06.xml");
							Pre_Ch2 pre_Ch13 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch13.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm42 in Application.OpenForms)
								{
									if (openForm42.Name == "Pre_Ch2")
									{
										openForm42.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("mcode_s", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ygtit", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("yg1", typeof(string));
					dt.Columns.Add("yg2", typeof(string));
					dt.Columns.Add("yg3", typeof(string));
					dt.Columns.Add("yg4", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.gubun != 0 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton90.Checked)
						{
							Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
						}
						else if (radioButton91.Checked)
						{
							Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (JCHSDPcheck2_Yg_Ck == "1")
					{
						qry2 = "";
						qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from youngga where dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join(select * from youngga where dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join(select * from youngga where dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg06_S1.xml");
							Pre_Ch2 pre_Ch14 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch14.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm43 in Application.OpenForms)
								{
									if (openForm43.Name == "Pre_Ch2")
									{
										openForm43.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					qry2 = "";
					qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = "select * from yg_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Yg06_S1.xml");
						Pre_Ch2 pre_Ch15 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch15.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm44 in Application.OpenForms)
							{
								if (openForm44.Name == "Pre_Ch2")
								{
									openForm44.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				}
				case "7":
				{
					string jCHSDPcheck11_Hbsncd = JCHSDPcheck9_Yg_Dp_Ck1;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (!(jCHSDPcheck11_Hbsncd == "2"))
						{
							break;
						}
						dt = new DataTable();
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("mcode_s", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ygtit", typeof(string));
						dt.Columns.Add("ycnt", typeof(string));
						dt.Columns.Add("mang", typeof(string));
						dt.Columns.Add("mangend", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("bon", typeof(string));
						dt.Columns.Add("sex", typeof(string));
						dt.Columns.Add("yirum", typeof(string));
						dt.Columns.Add("ygwoan", typeof(string));
						dt.Columns.Add("birum", typeof(string));
						dt.Columns.Add("end", typeof(string));
						dt.Columns.Add("yg1", typeof(string));
						dt.Columns.Add("yg2", typeof(string));
						dt.Columns.Add("yg3", typeof(string));
						dt.Columns.Add("yg4", typeof(string));
						dt.Columns.Add("hcode", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton90.Checked)
							{
								Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
							}
							else if (radioButton91.Checked)
							{
								Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "SET @CNT = 0";
								qry3 = "";
								qry3 = "insert into yg_tb(mcode, mcode_s, rcode, gubun, daeju, prt_key, zcode, addbm, juso, bunji, ygtit, ycnt, mang, mangend, bgwoan, bon, sex, yirum, ygwoan, birum, end, yg1) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, concat(yg.mcode, ' 2 ', @CNT:= @CNT + 1), sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "', '" + mangend_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg.bgwoan) when 15 then yg.bgwoan when 12 then concat(yg.bgwoan, '\u3000') when 9 then concat(yg.bgwoan, '\u3000\u3000') when 6 then concat(yg.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.bon) when 6 then yg.bon when 3 then concat(yg.bon, '\u3000') else '\u3000\u3000' end, case length(yg.sex) when 6 then yg.sex when 3 then concat(yg.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg.yirum) when 15 then yg.yirum when 12 then concat(yg.yirum, '\u3000') when 9 then concat(yg.yirum, '\u3000\u3000') when 6 then concat(yg.yirum, '\u3000\u3000\u3000') when 3 then concat(yg.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.mangend) when 6 then yg.mangend when 3 then concat(yg.mangend, '\u3000') else '\u3000\u3000' end) as yg1 from sindo1 sin1 join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 order by yg.mcode, yg.ycnt";
								dbc.DataUpdate2(qry2, qry3);
								qry2 = "";
								qry2 = "select * from yg_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Yg07_GS1.xml");
								Pre_Ch2 pre_Ch20 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch20.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm45 in Application.OpenForms)
									{
										if (openForm45.Name == "Pre_Ch2")
										{
											openForm45.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						qry2 = "";
						qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "SET @CNT = 0";
							qry3 = "";
							qry3 = "insert into yg_tb(mcode, mcode_s, rcode, gubun, daeju, prt_key, zcode, addbm, juso, bunji, ygtit, ycnt, mang, mangend, bgwoan, bon, sex, yirum, ygwoan, birum, end, yg1, hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, concat(yg.mcode, ' 2 ', @CNT:= @CNT + 1), sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "', '" + mangend_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg.bgwoan) when 15 then yg.bgwoan when 12 then concat(yg.bgwoan, '\u3000') when 9 then concat(yg.bgwoan, '\u3000\u3000') when 6 then concat(yg.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.bon) when 6 then yg.bon when 3 then concat(yg.bon, '\u3000') else '\u3000\u3000' end, case length(yg.sex) when 6 then yg.sex when 3 then concat(yg.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg.yirum) when 15 then yg.yirum when 12 then concat(yg.yirum, '\u3000') when 9 then concat(yg.yirum, '\u3000\u3000') when 6 then concat(yg.yirum, '\u3000\u3000\u3000') when 3 then concat(yg.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.mangend) when 6 then yg.mangend when 3 then concat(yg.mangend, '\u3000') else '\u3000\u3000' end) as yg1, yg.hcode from sindo1 sin1 join yghs yg on sin1.mcode = yg.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum + " order by yg.mcode, yg.ycnt";
							dbc.DataUpdate2(qry2, qry3);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg07_GS1.xml");
							Pre_Ch2 pre_Ch21 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch21.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm46 in Application.OpenForms)
								{
									if (openForm46.Name == "Pre_Ch2")
									{
										openForm46.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					jCHSDPcheck11_Hbsncd = JCHSDPcheck9_Yg_Dp_Ck2;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (!(jCHSDPcheck11_Hbsncd == "2"))
						{
							break;
						}
						dt = new DataTable();
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("mcode_s", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ygtit", typeof(string));
						dt.Columns.Add("ycnt", typeof(string));
						dt.Columns.Add("mang", typeof(string));
						dt.Columns.Add("mangend", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("bon", typeof(string));
						dt.Columns.Add("sex", typeof(string));
						dt.Columns.Add("yirum", typeof(string));
						dt.Columns.Add("ygwoan", typeof(string));
						dt.Columns.Add("birum", typeof(string));
						dt.Columns.Add("end", typeof(string));
						dt.Columns.Add("yg1", typeof(string));
						dt.Columns.Add("yg2", typeof(string));
						dt.Columns.Add("yg3", typeof(string));
						dt.Columns.Add("yg4", typeof(string));
						dt.Columns.Add("hcode", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton90.Checked)
							{
								Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
							}
							else if (radioButton91.Checked)
							{
								Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from youngga where dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join(select * from youngga where dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join(select * from youngga where dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "select * from yg_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Yg07.xml");
								Pre_Ch2 pre_Ch22 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch22.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm47 in Application.OpenForms)
									{
										if (openForm47.Name == "Pre_Ch2")
										{
											openForm47.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						qry2 = "";
						qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg07.xml");
							Pre_Ch2 pre_Ch23 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch23.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm48 in Application.OpenForms)
								{
									if (openForm48.Name == "Pre_Ch2")
									{
										openForm48.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("mcode_s", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ygtit", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("yg1", typeof(string));
					dt.Columns.Add("yg2", typeof(string));
					dt.Columns.Add("yg3", typeof(string));
					dt.Columns.Add("yg4", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.gubun != 0 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton90.Checked)
						{
							Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
						}
						else if (radioButton91.Checked)
						{
							Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (JCHSDPcheck2_Yg_Ck == "1")
					{
						qry2 = "";
						qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from youngga where dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join(select * from youngga where dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join(select * from youngga where dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg07_S1.xml");
							Pre_Ch2 pre_Ch24 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch24.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm49 in Application.OpenForms)
								{
									if (openForm49.Name == "Pre_Ch2")
									{
										openForm49.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					qry2 = "";
					qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = "select * from yg_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Yg07_S1.xml");
						Pre_Ch2 pre_Ch25 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch25.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm50 in Application.OpenForms)
							{
								if (openForm50.Name == "Pre_Ch2")
								{
									openForm50.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				}
				case "8":
				{
					string jCHSDPcheck11_Hbsncd = JCHSDPcheck9_Yg_Dp_Ck1;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (!(jCHSDPcheck11_Hbsncd == "2"))
						{
							break;
						}
						dt = new DataTable();
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("mcode_s", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ygtit", typeof(string));
						dt.Columns.Add("ycnt", typeof(string));
						dt.Columns.Add("mang", typeof(string));
						dt.Columns.Add("mangend", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("bon", typeof(string));
						dt.Columns.Add("sex", typeof(string));
						dt.Columns.Add("yirum", typeof(string));
						dt.Columns.Add("ygwoan", typeof(string));
						dt.Columns.Add("birum", typeof(string));
						dt.Columns.Add("end", typeof(string));
						dt.Columns.Add("yg1", typeof(string));
						dt.Columns.Add("yg2", typeof(string));
						dt.Columns.Add("yg3", typeof(string));
						dt.Columns.Add("yg4", typeof(string));
						dt.Columns.Add("hcode", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton90.Checked)
							{
								Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
							}
							else if (radioButton91.Checked)
							{
								Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "SET @CNT = 0";
								qry3 = "";
								qry3 = "insert into yg_tb(mcode, mcode_s, rcode, gubun, daeju, prt_key, zcode, addbm, juso, bunji, ygtit, ycnt, mang, mangend, bgwoan, bon, sex, yirum, ygwoan, birum, end, yg1) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, concat(yg.mcode, ' 2 ', @CNT:= @CNT + 1), sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "', '" + mangend_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg.bgwoan) when 15 then yg.bgwoan when 12 then concat(yg.bgwoan, '\u3000') when 9 then concat(yg.bgwoan, '\u3000\u3000') when 6 then concat(yg.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.bon) when 6 then yg.bon when 3 then concat(yg.bon, '\u3000') else '\u3000\u3000' end, case length(yg.sex) when 6 then yg.sex when 3 then concat(yg.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg.yirum) when 15 then yg.yirum when 12 then concat(yg.yirum, '\u3000') when 9 then concat(yg.yirum, '\u3000\u3000') when 6 then concat(yg.yirum, '\u3000\u3000\u3000') when 3 then concat(yg.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.mangend) when 6 then yg.mangend when 3 then concat(yg.mangend, '\u3000') else '\u3000\u3000' end) as yg1 from sindo1 sin1 join youngga yg on sin1.mcode = yg.mcode " + Where + Where2 + "and yg.chck = 1 order by yg.mcode, yg.ycnt";
								dbc.DataUpdate2(qry2, qry3);
								qry2 = "";
								qry2 = "select * from yg_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Yg08_GS1.xml");
								Pre_Ch2 pre_Ch3 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch3.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm51 in Application.OpenForms)
									{
										if (openForm51.Name == "Pre_Ch2")
										{
											openForm51.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						qry2 = "";
						qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "SET @CNT = 0";
							qry3 = "";
							qry3 = "insert into yg_tb(mcode, mcode_s, rcode, gubun, daeju, prt_key, zcode, addbm, juso, bunji, ygtit, ycnt, mang, mangend, bgwoan, bon, sex, yirum, ygwoan, birum, end, yg1, hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, concat(yg.mcode, ' 2 ', @CNT:= @CNT + 1), sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "', '" + mangend_sel + "', yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg.bgwoan) when 15 then yg.bgwoan when 12 then concat(yg.bgwoan, '\u3000') when 9 then concat(yg.bgwoan, '\u3000\u3000') when 6 then concat(yg.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.bon) when 6 then yg.bon when 3 then concat(yg.bon, '\u3000') else '\u3000\u3000' end, case length(yg.sex) when 6 then yg.sex when 3 then concat(yg.sex, '\u3000') else '\u3000\u3000' end, ' ', case length(yg.yirum) when 15 then yg.yirum when 12 then concat(yg.yirum, '\u3000') when 9 then concat(yg.yirum, '\u3000\u3000') when 6 then concat(yg.yirum, '\u3000\u3000\u3000') when 3 then concat(yg.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg.mangend) when 6 then yg.mangend when 3 then concat(yg.mangend, '\u3000') else '\u3000\u3000' end) as yg1, yg.hcode from sindo1 sin1 join yghs yg on sin1.mcode = yg.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum + " order by yg.mcode, yg.ycnt";
							dbc.DataUpdate2(qry2, qry3);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg08_GS1.xml");
							Pre_Ch2 pre_Ch4 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch4.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm52 in Application.OpenForms)
								{
									if (openForm52.Name == "Pre_Ch2")
									{
										openForm52.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					jCHSDPcheck11_Hbsncd = JCHSDPcheck9_Yg_Dp_Ck2;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (!(jCHSDPcheck11_Hbsncd == "2"))
						{
							break;
						}
						dt = new DataTable();
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("mcode_s", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ygtit", typeof(string));
						dt.Columns.Add("ycnt", typeof(string));
						dt.Columns.Add("mang", typeof(string));
						dt.Columns.Add("mangend", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("bon", typeof(string));
						dt.Columns.Add("sex", typeof(string));
						dt.Columns.Add("yirum", typeof(string));
						dt.Columns.Add("ygwoan", typeof(string));
						dt.Columns.Add("birum", typeof(string));
						dt.Columns.Add("end", typeof(string));
						dt.Columns.Add("yg1", typeof(string));
						dt.Columns.Add("yg2", typeof(string));
						dt.Columns.Add("yg3", typeof(string));
						dt.Columns.Add("yg4", typeof(string));
						dt.Columns.Add("hcode", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.gubun != 0 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton90.Checked)
							{
								Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
							}
							else if (radioButton91.Checked)
							{
								Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (JCHSDPcheck2_Yg_Ck == "1")
						{
							qry2 = "";
							qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
							if (dbc.TBCOUNT(qry2) > 0)
							{
								qry2 = "";
								qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from youngga where dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join(select * from youngga where dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join(select * from youngga where dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
								dbc.DataUpdate(qry2);
								qry2 = "";
								qry2 = "select * from yg_tb";
								dr = dbc.GetData(qry2);
								while (dr.Read())
								{
									dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
								}
								dr.Close();
								ds.Tables.Add(dt);
								ds.WriteXmlSchema("xml\\Yg08.xml");
								Pre_Ch2 pre_Ch5 = new Pre_Ch2();
								if (!frmJchsdp1)
								{
									pre_Ch5.Show();
									frmJchsdp1 = true;
								}
								{
									foreach (Form openForm53 in Application.OpenForms)
									{
										if (openForm53.Name == "Pre_Ch2")
										{
											openForm53.Activate();
											break;
										}
									}
									break;
								}
							}
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
							break;
						}
						qry2 = "";
						qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg08.xml");
							Pre_Ch2 pre_Ch6 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch6.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm54 in Application.OpenForms)
								{
									if (openForm54.Name == "Pre_Ch2")
									{
										openForm54.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					dt = new DataTable();
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("mcode_s", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ygtit", typeof(string));
					dt.Columns.Add("ycnt", typeof(string));
					dt.Columns.Add("mang", typeof(string));
					dt.Columns.Add("mangend", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("bon", typeof(string));
					dt.Columns.Add("sex", typeof(string));
					dt.Columns.Add("yirum", typeof(string));
					dt.Columns.Add("ygwoan", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("end", typeof(string));
					dt.Columns.Add("yg1", typeof(string));
					dt.Columns.Add("yg2", typeof(string));
					dt.Columns.Add("yg3", typeof(string));
					dt.Columns.Add("yg4", typeof(string));
					dt.Columns.Add("hcode", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.gubun != 0 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton90.Checked)
						{
							Where2 = "and yg.birum like '" + textBox6.Text + "%' ";
						}
						else if (radioButton91.Checked)
						{
							Where2 = "and yg.mm = '" + textBox7.Text + "' and yg.dd*1 between '" + textBox8.Text + "' and '" + textBox9.Text + "' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (JCHSDPcheck2_Yg_Ck == "1")
					{
						qry2 = "";
						qry2 = "select count(*) from youngga yg join sindo1 sin1 on yg.mcode = sin1.mcode join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and yg.chck = 1 " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, '' as hcode from(select * from youngga group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join(select * from youngga where dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from youngga where dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join(select * from youngga where dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join(select * from youngga where dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + "and yg.chck = 1 " + Where2 + "order by yg.mcode, yg.ycnt ";
							dbc.DataUpdate(qry2);
							qry2 = "";
							qry2 = "select * from yg_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Yg08_S1.xml");
							Pre_Ch2 pre_Ch7 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch7.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm55 in Application.OpenForms)
								{
									if (openForm55.Name == "Pre_Ch2")
									{
										openForm55.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					qry2 = "";
					qry2 = ("select count(*) from yghs yg join sindo1 sin1 on yg.mcode = sin1.mcode " + Where + Where2 + "and hnum = " + JCHSDPcheck2_Yg_Hnum) ?? "";
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "insert into yg_tb(mcode,mcode_s,rcode,gubun,daeju,prt_key,zcode,addbm,juso,bunji,ygtit,ycnt,mang,mangend,bgwoan,bon,sex,yirum,ygwoan,birum,end,yg1,yg2,yg3,yg4,hcode) select yg.mcode, yg.mcode, yg.rcode, sin1.gubun, sin1.daeju, sin1.mcode, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, concat(case length(yg.ygwoan) when 12 then yg.ygwoan when 9 then concat(yg.ygwoan, '\u3000') when 6 then concat(yg.ygwoan, '\u3000\u3000') when 3 then concat(yg.ygwoan, '\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000' end, ' ', case length(yg.birum) when 15 then yg.birum when 12 then concat(yg.birum, '\u3000') when 9 then concat(yg.birum, '\u3000\u3000') when 6 then concat(yg.birum, '\u3000\u3000\u3000') when 3 then concat(yg.birum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', yg.end) as ygtit, yg.ycnt, '" + mang_sel + "' as mang, '" + mangend_sel + "' as mangend, yg.bgwoan, yg.bon, yg.sex, yg.yirum, yg.ygwoan, yg.birum, yg.end, concat(case length(yg1.bgwoan) when 15 then yg1.bgwoan when 12 then concat(yg1.bgwoan, '\u3000') when 9 then concat(yg1.bgwoan, '\u3000\u3000') when 6 then concat(yg1.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg1.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.sex) when 6 then yg1.sex when 3 then concat(yg1.sex, '\u3000') else '\u3000\u3000' end, case length(yg1.bon) when 6 then yg1.bon when 3 then concat(yg1.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg1.yirum) when 15 then yg1.yirum when 12 then concat(yg1.yirum, '\u3000') when 9 then concat(yg1.yirum, '\u3000\u3000') when 6 then concat(yg1.yirum, '\u3000\u3000\u3000') when 3 then concat(yg1.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg1.mangend) when 6 then yg1.mangend when 3 then concat(yg1.mangend, '\u3000') else '\u3000\u3000' end) as ygs1, concat(case length(yg2.bgwoan) when 15 then yg2.bgwoan when 12 then concat(yg2.bgwoan, '\u3000') when 9 then concat(yg2.bgwoan, '\u3000\u3000') when 6 then concat(yg2.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg2.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.sex) when 6 then yg2.sex when 3 then concat(yg2.sex, '\u3000') else '\u3000\u3000' end, case length(yg2.bon) when 6 then yg2.bon when 3 then concat(yg2.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg2.yirum) when 15 then yg2.yirum when 12 then concat(yg2.yirum, '\u3000') when 9 then concat(yg2.yirum, '\u3000\u3000') when 6 then concat(yg2.yirum, '\u3000\u3000\u3000') when 3 then concat(yg2.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg2.mangend) when 6 then yg2.mangend when 3 then concat(yg2.mangend, '\u3000') else '\u3000\u3000' end) as ygs2, concat(case length(yg3.bgwoan) when 15 then yg3.bgwoan when 12 then concat(yg3.bgwoan, '\u3000') when 9 then concat(yg3.bgwoan, '\u3000\u3000') when 6 then concat(yg3.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg3.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.sex) when 6 then yg3.sex when 3 then concat(yg3.sex, '\u3000') else '\u3000\u3000' end, case length(yg3.bon) when 6 then yg3.bon when 3 then concat(yg3.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg3.yirum) when 15 then yg3.yirum when 12 then concat(yg3.yirum, '\u3000') when 9 then concat(yg3.yirum, '\u3000\u3000') when 6 then concat(yg3.yirum, '\u3000\u3000\u3000') when 3 then concat(yg3.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg3.mangend) when 6 then yg3.mangend when 3 then concat(yg3.mangend, '\u3000') else '\u3000\u3000' end) as ygs3, concat(case length(yg4.bgwoan) when 15 then yg4.bgwoan when 12 then concat(yg4.bgwoan, '\u3000') when 9 then concat(yg4.bgwoan, '\u3000\u3000') when 6 then concat(yg4.bgwoan, '\u3000\u3000\u3000') when 3 then concat(yg4.bgwoan, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.sex) when 6 then yg4.sex when 3 then concat(yg4.sex, '\u3000') else '\u3000\u3000' end, case length(yg4.bon) when 6 then yg4.bon when 3 then concat(yg4.bon, '\u3000') else '\u3000\u3000' end, ' ', case length(yg4.yirum) when 15 then yg4.yirum when 12 then concat(yg4.yirum, '\u3000') when 9 then concat(yg4.yirum, '\u3000\u3000') when 6 then concat(yg4.yirum, '\u3000\u3000\u3000') when 3 then concat(yg4.yirum, '\u3000\u3000\u3000\u3000') else '\u3000\u3000\u3000\u3000\u3000' end, ' ', case length(yg4.mangend) when 6 then yg4.mangend when 3 then concat(yg4.mangend, '\u3000') else '\u3000\u3000' end) as ygs4, yg.hcode from (select * from yghs group by mcode, gno2) yg join sindo1 sin1 on yg.mcode = sin1.mcode join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 1) yg1 on yg.mcode = yg1.mcode and yg.gno2 = yg1.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 2) yg2 on yg.mcode = yg2.mcode and yg.gno2 = yg2.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 3) yg3 on yg.mcode = yg3.mcode and yg.gno2 = yg3.gno2 left join (select * from yghs where hnum = " + JCHSDPcheck2_Yg_Hnum + " and dpno = 4) yg4 on yg.mcode = yg4.mcode and yg.gno2 = yg4.gno2 " + Where + Where2 + "order by yg.mcode, yg.ycnt ";
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = "select * from yg_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Yg08_S1.xml");
						Pre_Ch2 pre_Ch8 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch8.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm56 in Application.OpenForms)
							{
								if (openForm56.Name == "Pre_Ch2")
								{
									openForm56.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				}
				}
				break;
			case "4":
				switch (JCHSDPcheck10_Bt_Form)
				{
				case "1":
				{
					string jCHSDPcheck11_Hbsncd = JCHSDPcheck10_Bt_Dan;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (!(jCHSDPcheck11_Hbsncd == "2"))
						{
							break;
						}
						dt = new DataTable();
						dt.Columns.Add("grouping", typeof(string));
						dt.Columns.Add("jul_id1", typeof(string));
						dt.Columns.Add("jul_id2", typeof(string));
						dt.Columns.Add("jul_irum", typeof(string));
						dt.Columns.Add("jul_phone1", typeof(string));
						dt.Columns.Add("juji", typeof(string));
						dt.Columns.Add("jul_juso", typeof(string));
						dt.Columns.Add("bt_end", typeof(string));
						dt.Columns.Add("center1", typeof(string));
						dt.Columns.Add("center2", typeof(string));
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("gt_code", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ox", typeof(string));
						dt.Columns.Add("irum", typeof(string));
						dt.Columns.Add("irum_1", typeof(string));
						dt.Columns.Add("yy", typeof(string));
						dt.Columns.Add("mm", typeof(string));
						dt.Columns.Add("dd", typeof(string));
						dt.Columns.Add("mmdd", typeof(string));
						dt.Columns.Add("pm", typeof(string));
						dt.Columns.Add("nai", typeof(string));
						dt.Columns.Add("message1", typeof(string));
						dt.Columns.Add("e_date", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("r_group", typeof(string));
						dt.Columns.Add("p_date", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (radioButton71.Checked)
						{
							Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, 0) between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
						}
						else if (radioButton72.Checked)
						{
							Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text48 = "";
							string text49 = "";
							string text50 = "";
							string text51 = "";
							string text52 = "";
							string text53 = "";
							string text54 = "";
							string text55 = "";
							string text56 = "";
							while (dr.Read())
							{
								text48 = dr[0].ToString();
								text49 = dr[1].ToString();
								text50 = dr[2].ToString();
								text51 = dr[3].ToString();
								text52 = dr[4].ToString();
								text53 = dr[5].ToString();
								text54 = dr[6].ToString();
								text55 = dr[7].ToString();
								text56 = dr[8].ToString();
							}
							dr.Close();
							qry2 = "";
							qry2 = "insert into bt_tb(jul_id1, jul_id2, jul_irum, jul_phone1, juji, jul_juso, bt_end, center1, center2, mcode, rcode, gubun, daeju, zcode, addbm, juso, bunji, ox, irum, yy, mm, dd, pm, message1) select '" + text48 + "', '" + text49 + "', '" + text50 + "', '" + text51 + "', '" + text52 + "', '" + text53 + "', '" + text54 + "', '" + text55 + "', '" + text56 + "', sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.mcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
							dr = dbc.GetData(qry2);
							qry2 = "";
							qry2 = "select * from bt_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt045_1_02.xml");
							Pre_Ch2 pre_Ch67 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch67.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm57 in Application.OpenForms)
								{
									if (openForm57.Name == "Pre_Ch2")
									{
										openForm57.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					dt = new DataTable();
					dt.Columns.Add("grouping", typeof(string));
					dt.Columns.Add("jul_id1", typeof(string));
					dt.Columns.Add("jul_id2", typeof(string));
					dt.Columns.Add("jul_irum", typeof(string));
					dt.Columns.Add("jul_phone1", typeof(string));
					dt.Columns.Add("juji", typeof(string));
					dt.Columns.Add("jul_juso", typeof(string));
					dt.Columns.Add("bt_end", typeof(string));
					dt.Columns.Add("center1", typeof(string));
					dt.Columns.Add("center2", typeof(string));
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("gt_code", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ox", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("irum_1", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mm", typeof(string));
					dt.Columns.Add("dd", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("pm", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("message1", typeof(string));
					dt.Columns.Add("e_date", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("r_group", typeof(string));
					dt.Columns.Add("p_date", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (radioButton71.Checked)
					{
						Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, 0) between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
					}
					else if (radioButton72.Checked)
					{
						Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select * from prtaddsn";
						dr = dbc.GetData(qry2);
						string text57 = "";
						string text58 = "";
						string text59 = "";
						string text60 = "";
						string text61 = "";
						string text62 = "";
						string text63 = "";
						string text64 = "";
						string text65 = "";
						while (dr.Read())
						{
							text57 = dr[0].ToString();
							text58 = dr[1].ToString();
							text59 = dr[2].ToString();
							text60 = dr[3].ToString();
							text61 = dr[4].ToString();
							text62 = dr[5].ToString();
							text63 = dr[6].ToString();
							text64 = dr[7].ToString();
							text65 = dr[8].ToString();
						}
						dr.Close();
						qry2 = "";
						qry2 = "insert into bt_tb(jul_id1, jul_id2, jul_irum, jul_phone1, juji, jul_juso, bt_end, center1, center2, mcode, rcode, gubun, daeju, zcode, addbm, juso, bunji, ox, irum, yy, mm, dd, pm, message1) select '" + text57 + "', '" + text58 + "', '" + text59 + "', '" + text60 + "', '" + text61 + "', '" + text62 + "', '" + text63 + "', '" + text64 + "', '" + text65 + "', sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.mcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
						dr = dbc.GetData(qry2);
						qry2 = "";
						qry2 = "select * from bt_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Bt045_1_01.xml");
						Pre_Ch2 pre_Ch68 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch68.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm58 in Application.OpenForms)
							{
								if (openForm58.Name == "Pre_Ch2")
								{
									openForm58.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				}
				case "2":
				{
					string jCHSDPcheck11_Hbsncd = JCHSDPcheck10_Bt_Dan;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (!(jCHSDPcheck11_Hbsncd == "2"))
						{
							break;
						}
						dt = new DataTable();
						dt.Columns.Add("grouping", typeof(string));
						dt.Columns.Add("jul_id1", typeof(string));
						dt.Columns.Add("jul_id2", typeof(string));
						dt.Columns.Add("jul_irum", typeof(string));
						dt.Columns.Add("jul_phone1", typeof(string));
						dt.Columns.Add("juji", typeof(string));
						dt.Columns.Add("jul_juso", typeof(string));
						dt.Columns.Add("bt_end", typeof(string));
						dt.Columns.Add("center1", typeof(string));
						dt.Columns.Add("center2", typeof(string));
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("gt_code", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ox", typeof(string));
						dt.Columns.Add("irum", typeof(string));
						dt.Columns.Add("irum_1", typeof(string));
						dt.Columns.Add("yy", typeof(string));
						dt.Columns.Add("mm", typeof(string));
						dt.Columns.Add("dd", typeof(string));
						dt.Columns.Add("mmdd", typeof(string));
						dt.Columns.Add("pm", typeof(string));
						dt.Columns.Add("nai", typeof(string));
						dt.Columns.Add("message1", typeof(string));
						dt.Columns.Add("e_date", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("r_group", typeof(string));
						dt.Columns.Add("p_date", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (radioButton71.Checked)
						{
							Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, 0) between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
						}
						else if (radioButton72.Checked)
						{
							Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text66 = "";
							string text67 = "";
							string text68 = "";
							string text69 = "";
							string text70 = "";
							string text71 = "";
							string text72 = "";
							string text73 = "";
							string text74 = "";
							while (dr.Read())
							{
								text66 = dr[0].ToString();
								text67 = dr[1].ToString();
								text68 = dr[2].ToString();
								text69 = dr[3].ToString();
								text70 = dr[4].ToString();
								text71 = dr[5].ToString();
								text72 = dr[6].ToString();
								text73 = dr[7].ToString();
								text74 = dr[8].ToString();
							}
							dr.Close();
							qry2 = "";
							qry2 = "insert into bt_tb(jul_id1, jul_id2, jul_irum, jul_phone1, juji, jul_juso, bt_end, center1, center2, mcode, rcode, gubun, daeju, zcode, addbm, juso, bunji, ox, irum, yy, mm, dd, pm, message1) select '" + text66 + "', '" + text67 + "', '" + text68 + "', '" + text69 + "', '" + text70 + "', '" + text71 + "', '" + text72 + "', '" + text73 + "', '" + text74 + "', sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.mcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
							dr = dbc.GetData(qry2);
							qry2 = "";
							qry2 = "select * from bt_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt045_3_02.xml");
							Pre_Ch2 pre_Ch69 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch69.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm59 in Application.OpenForms)
								{
									if (openForm59.Name == "Pre_Ch2")
									{
										openForm59.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					dt = new DataTable();
					dt.Columns.Add("grouping", typeof(string));
					dt.Columns.Add("jul_id1", typeof(string));
					dt.Columns.Add("jul_id2", typeof(string));
					dt.Columns.Add("jul_irum", typeof(string));
					dt.Columns.Add("jul_phone1", typeof(string));
					dt.Columns.Add("juji", typeof(string));
					dt.Columns.Add("jul_juso", typeof(string));
					dt.Columns.Add("bt_end", typeof(string));
					dt.Columns.Add("center1", typeof(string));
					dt.Columns.Add("center2", typeof(string));
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("gt_code", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ox", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("irum_1", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mm", typeof(string));
					dt.Columns.Add("dd", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("pm", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("message1", typeof(string));
					dt.Columns.Add("e_date", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("r_group", typeof(string));
					dt.Columns.Add("p_date", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (radioButton71.Checked)
					{
						Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, 0) between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
					}
					else if (radioButton72.Checked)
					{
						Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select * from prtaddsn";
						dr = dbc.GetData(qry2);
						string text75 = "";
						string text76 = "";
						string text77 = "";
						string text78 = "";
						string text79 = "";
						string text80 = "";
						string text81 = "";
						string text82 = "";
						string text83 = "";
						while (dr.Read())
						{
							text75 = dr[0].ToString();
							text76 = dr[1].ToString();
							text77 = dr[2].ToString();
							text78 = dr[3].ToString();
							text79 = dr[4].ToString();
							text80 = dr[5].ToString();
							text81 = dr[6].ToString();
							text82 = dr[7].ToString();
							text83 = dr[8].ToString();
						}
						dr.Close();
						qry2 = "";
						qry2 = "insert into bt_tb(jul_id1, jul_id2, jul_irum, jul_phone1, juji, jul_juso, bt_end, center1, center2, mcode, rcode, gubun, daeju, zcode, addbm, juso, bunji, ox, irum, yy, mm, dd, pm, message1) select '" + text75 + "', '" + text76 + "', '" + text77 + "', '" + text78 + "', '" + text79 + "', '" + text80 + "', '" + text81 + "', '" + text82 + "', '" + text83 + "', sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.mcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
						dr = dbc.GetData(qry2);
						qry2 = "";
						qry2 = "select * from bt_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Bt045_3_01.xml");
						Pre_Ch2 pre_Ch70 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch70.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm60 in Application.OpenForms)
							{
								if (openForm60.Name == "Pre_Ch2")
								{
									openForm60.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				}
				case "3":
					dt = new DataTable();
					dt.Columns.Add("grouping", typeof(string));
					dt.Columns.Add("jul_id1", typeof(string));
					dt.Columns.Add("jul_id2", typeof(string));
					dt.Columns.Add("jul_irum", typeof(string));
					dt.Columns.Add("jul_phone1", typeof(string));
					dt.Columns.Add("juji", typeof(string));
					dt.Columns.Add("jul_juso", typeof(string));
					dt.Columns.Add("bt_end", typeof(string));
					dt.Columns.Add("center1", typeof(string));
					dt.Columns.Add("center2", typeof(string));
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("rcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("gt_code", typeof(string));
					dt.Columns.Add("prt_key", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("ox", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("irum_1", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("mm", typeof(string));
					dt.Columns.Add("dd", typeof(string));
					dt.Columns.Add("mmdd", typeof(string));
					dt.Columns.Add("pm", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("message1", typeof(string));
					dt.Columns.Add("e_date", typeof(string));
					dt.Columns.Add("bgwoan", typeof(string));
					dt.Columns.Add("r_group", typeof(string));
					dt.Columns.Add("p_date", typeof(string));
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (radioButton71.Checked)
					{
						Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, 0) between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
					}
					else if (radioButton72.Checked)
					{
						Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select * from prtaddsn";
						dr = dbc.GetData(qry2);
						string text39 = "";
						string text40 = "";
						string text41 = "";
						string text42 = "";
						string text43 = "";
						string text44 = "";
						string text45 = "";
						string text46 = "";
						string text47 = "";
						while (dr.Read())
						{
							text39 = dr[0].ToString();
							text40 = dr[1].ToString();
							text41 = dr[2].ToString();
							text42 = dr[3].ToString();
							text43 = dr[4].ToString();
							text44 = dr[5].ToString();
							text45 = dr[6].ToString();
							text46 = dr[7].ToString();
							text47 = dr[8].ToString();
						}
						dr.Close();
						qry2 = "";
						qry2 = "insert into bt_tb(jul_id1, jul_id2, jul_irum, jul_phone1, juji, jul_juso, bt_end, center1, center2, mcode, rcode, gubun, daeju, zcode, addbm, juso, bunji, ox, irum, yy, mm, dd, pm, message1) select '" + text39 + "', '" + text40 + "', '" + text41 + "', '" + text42 + "', '" + text43 + "', '" + text44 + "', '" + text45 + "', '" + text46 + "', '" + text47 + "', sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.mcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
						dr = dbc.GetData(qry2);
						qry2 = "";
						qry2 = "select * from bt_tb";
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Bt040_1_02.xml");
						Pre_Ch2 pre_Ch66 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch66.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm61 in Application.OpenForms)
							{
								if (openForm61.Name == "Pre_Ch2")
								{
									openForm61.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "4":
					switch (JCHSDPcheck10_Bt_Lb)
					{
					case "1":
						dt = new DataTable();
						dt.Columns.Add("grouping", typeof(string));
						dt.Columns.Add("jul_id1", typeof(string));
						dt.Columns.Add("jul_id2", typeof(string));
						dt.Columns.Add("jul_irum", typeof(string));
						dt.Columns.Add("jul_phone1", typeof(string));
						dt.Columns.Add("juji", typeof(string));
						dt.Columns.Add("jul_juso", typeof(string));
						dt.Columns.Add("bt_end", typeof(string));
						dt.Columns.Add("center1", typeof(string));
						dt.Columns.Add("center2", typeof(string));
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("gt_code", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ox", typeof(string));
						dt.Columns.Add("irum", typeof(string));
						dt.Columns.Add("irum_1", typeof(string));
						dt.Columns.Add("yy", typeof(string));
						dt.Columns.Add("mm", typeof(string));
						dt.Columns.Add("dd", typeof(string));
						dt.Columns.Add("mmdd", typeof(string));
						dt.Columns.Add("pm", typeof(string));
						dt.Columns.Add("nai", typeof(string));
						dt.Columns.Add("message1", typeof(string));
						dt.Columns.Add("e_date", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("r_group", typeof(string));
						dt.Columns.Add("p_date", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (radioButton71.Checked)
						{
							Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, 0) between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
						}
						else if (radioButton72.Checked)
						{
							Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text30 = "";
							string text31 = "";
							string text32 = "";
							string text33 = "";
							string text34 = "";
							string text35 = "";
							string text36 = "";
							string text37 = "";
							string text38 = "";
							while (dr.Read())
							{
								text30 = dr[0].ToString();
								text31 = dr[1].ToString();
								text32 = dr[2].ToString();
								text33 = dr[3].ToString();
								text34 = dr[4].ToString();
								text35 = dr[5].ToString();
								text36 = dr[6].ToString();
								text37 = dr[7].ToString();
								text38 = dr[8].ToString();
							}
							dr.Close();
							for (int k = 0; k < Convert.ToInt32(JCHSDPcheck10_Bt_Lb_Start) - 1; k++)
							{
								qry2 = "";
								qry2 = "insert into bt_tb (grouping) values('')";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "insert into bt_tb(jul_id1, jul_id2, jul_irum, jul_phone1, juji, jul_juso, bt_end, center1, center2, mcode, rcode, gubun, daeju, zcode, addbm, juso, bunji, ox, irum, yy, mm, dd, pm, message1) select '" + text30 + "', '" + text31 + "', '" + text32 + "', '" + text33 + "', '" + text34 + "', '" + text35 + "', '" + text36 + "', '" + text37 + "', '" + text38 + "', sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.mcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
							dr = dbc.GetData(qry2);
							qry2 = "";
							qry2 = "select * from bt_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt_lba4_14.xml");
							Pre_Ch2 pre_Ch65 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch65.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm62 in Application.OpenForms)
								{
									if (openForm62.Name == "Pre_Ch2")
									{
										openForm62.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "2":
						dt = new DataTable();
						dt.Columns.Add("grouping", typeof(string));
						dt.Columns.Add("jul_id1", typeof(string));
						dt.Columns.Add("jul_id2", typeof(string));
						dt.Columns.Add("jul_irum", typeof(string));
						dt.Columns.Add("jul_phone1", typeof(string));
						dt.Columns.Add("juji", typeof(string));
						dt.Columns.Add("jul_juso", typeof(string));
						dt.Columns.Add("bt_end", typeof(string));
						dt.Columns.Add("center1", typeof(string));
						dt.Columns.Add("center2", typeof(string));
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("gt_code", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ox", typeof(string));
						dt.Columns.Add("irum", typeof(string));
						dt.Columns.Add("irum_1", typeof(string));
						dt.Columns.Add("yy", typeof(string));
						dt.Columns.Add("mm", typeof(string));
						dt.Columns.Add("dd", typeof(string));
						dt.Columns.Add("mmdd", typeof(string));
						dt.Columns.Add("pm", typeof(string));
						dt.Columns.Add("nai", typeof(string));
						dt.Columns.Add("message1", typeof(string));
						dt.Columns.Add("e_date", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("r_group", typeof(string));
						dt.Columns.Add("p_date", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (radioButton71.Checked)
						{
							Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, 0) between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
						}
						else if (radioButton72.Checked)
						{
							Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text21 = "";
							string text22 = "";
							string text23 = "";
							string text24 = "";
							string text25 = "";
							string text26 = "";
							string text27 = "";
							string text28 = "";
							string text29 = "";
							while (dr.Read())
							{
								text21 = dr[0].ToString();
								text22 = dr[1].ToString();
								text23 = dr[2].ToString();
								text24 = dr[3].ToString();
								text25 = dr[4].ToString();
								text26 = dr[5].ToString();
								text27 = dr[6].ToString();
								text28 = dr[7].ToString();
								text29 = dr[8].ToString();
							}
							dr.Close();
							for (int j = 0; j < Convert.ToInt32(JCHSDPcheck10_Bt_Lb_Start) - 1; j++)
							{
								qry2 = "";
								qry2 = "insert into bt_tb (grouping) values('')";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "insert into bt_tb(jul_id1, jul_id2, jul_irum, jul_phone1, juji, jul_juso, bt_end, center1, center2, mcode, rcode, gubun, daeju, zcode, addbm, juso, bunji, ox, irum, yy, mm, dd, pm, message1) select '" + text21 + "', '" + text22 + "', '" + text23 + "', '" + text24 + "', '" + text25 + "', '" + text26 + "', '" + text27 + "', '" + text28 + "', '" + text29 + "', sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.mcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
							dr = dbc.GetData(qry2);
							qry2 = "";
							qry2 = "select * from bt_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt_lba4_16.xml");
							Pre_Ch2 pre_Ch64 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch64.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm63 in Application.OpenForms)
								{
									if (openForm63.Name == "Pre_Ch2")
									{
										openForm63.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					case "3":
						dt = new DataTable();
						dt.Columns.Add("grouping", typeof(string));
						dt.Columns.Add("jul_id1", typeof(string));
						dt.Columns.Add("jul_id2", typeof(string));
						dt.Columns.Add("jul_irum", typeof(string));
						dt.Columns.Add("jul_phone1", typeof(string));
						dt.Columns.Add("juji", typeof(string));
						dt.Columns.Add("jul_juso", typeof(string));
						dt.Columns.Add("bt_end", typeof(string));
						dt.Columns.Add("center1", typeof(string));
						dt.Columns.Add("center2", typeof(string));
						dt.Columns.Add("mcode", typeof(string));
						dt.Columns.Add("rcode", typeof(string));
						dt.Columns.Add("gubun", typeof(string));
						dt.Columns.Add("gt_code", typeof(string));
						dt.Columns.Add("prt_key", typeof(string));
						dt.Columns.Add("daeju", typeof(string));
						dt.Columns.Add("zcode", typeof(string));
						dt.Columns.Add("addbm", typeof(string));
						dt.Columns.Add("juso", typeof(string));
						dt.Columns.Add("bunji", typeof(string));
						dt.Columns.Add("ox", typeof(string));
						dt.Columns.Add("irum", typeof(string));
						dt.Columns.Add("irum_1", typeof(string));
						dt.Columns.Add("yy", typeof(string));
						dt.Columns.Add("mm", typeof(string));
						dt.Columns.Add("dd", typeof(string));
						dt.Columns.Add("mmdd", typeof(string));
						dt.Columns.Add("pm", typeof(string));
						dt.Columns.Add("nai", typeof(string));
						dt.Columns.Add("message1", typeof(string));
						dt.Columns.Add("e_date", typeof(string));
						dt.Columns.Add("bgwoan", typeof(string));
						dt.Columns.Add("r_group", typeof(string));
						dt.Columns.Add("p_date", typeof(string));
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
							}
						}
						if (radioButton67.Checked)
						{
							if (radioButton68.Checked)
							{
								if (radioButton98.Checked)
								{
									Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
								}
								else
								{
									Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
								}
							}
							else if (radioButton69.Checked)
							{
								Where2 = "and cast(mid(sin1.mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							}
							else if (radioButton70.Checked)
							{
								Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
							}
						}
						else
						{
							Where2 = "";
						}
						if (radioButton71.Checked)
						{
							Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, 0) between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
						}
						else if (radioButton72.Checked)
						{
							Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text12 = "";
							string text13 = "";
							string text14 = "";
							string text15 = "";
							string text16 = "";
							string text17 = "";
							string text18 = "";
							string text19 = "";
							string text20 = "";
							while (dr.Read())
							{
								text12 = dr[0].ToString();
								text13 = dr[1].ToString();
								text14 = dr[2].ToString();
								text15 = dr[3].ToString();
								text16 = dr[4].ToString();
								text17 = dr[5].ToString();
								text18 = dr[6].ToString();
								text19 = dr[7].ToString();
								text20 = dr[8].ToString();
							}
							dr.Close();
							for (int i = 0; i < Convert.ToInt32(JCHSDPcheck10_Bt_Lb_Start) - 1; i++)
							{
								qry2 = "";
								qry2 = "insert into bt_tb (grouping) values('')";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "insert into bt_tb(jul_id1, jul_id2, jul_irum, jul_phone1, juji, jul_juso, bt_end, center1, center2, mcode, rcode, gubun, daeju, zcode, addbm, juso, bunji, ox, irum, yy, mm, dd, pm, message1) select '" + text12 + "', '" + text13 + "', '" + text14 + "', '" + text15 + "', '" + text16 + "', '" + text17 + "', '" + text18 + "', '" + text19 + "', '" + text20 + "', sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.mcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
							dr = dbc.GetData(qry2);
							qry2 = "";
							qry2 = "select * from bt_tb";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt_lba4_18.xml");
							Pre_Ch2 pre_Ch63 = new Pre_Ch2();
							if (!frmJchsdp1)
							{
								pre_Ch63.Show();
								frmJchsdp1 = true;
							}
							{
								foreach (Form openForm64 in Application.OpenForms)
								{
									if (openForm64.Name == "Pre_Ch2")
									{
										openForm64.Activate();
										break;
									}
								}
								break;
							}
						}
						MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						break;
					}
					break;
				}
				break;
			case "5":
				dt = new DataTable();
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("ox", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("dm_ism", typeof(string));
				dt.Columns.Add("letter", typeof(string));
				dt.Columns.Add("daeju", typeof(string));
				dt.Columns.Add("nai", typeof(string));
				dt.Columns.Add("rcode", typeof(string));
				if (radioButton74.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 ";
					}
				}
				else if (radioButton75.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
					}
				}
				else if (radioButton76.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
					}
				}
				if (radioButton67.Checked)
				{
					if (radioButton68.Checked)
					{
						if (radioButton98.Checked)
						{
							Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
						}
						else
						{
							Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
						}
					}
					else if (radioButton69.Checked)
					{
						Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
					}
					else if (radioButton70.Checked)
					{
						Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
					}
				}
				else
				{
					Where2 = "";
				}
				if (radioButton71.Checked)
				{
					Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, '') between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
				}
				else if (radioButton72.Checked)
				{
					Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
				}
				else
				{
					Where2 = "";
				}
				qry2 = "";
				qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
				if (dbc.TBCOUNT(qry2) > 0)
				{
					string text6 = "";
					string text7 = "";
					qry2 = "";
					qry2 = ("select dm_ism, letter from pdm_let where dblet = " + jchidx13) ?? "";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						text6 = dr[0].ToString();
						text7 = dr[1].ToString();
					}
					dr.Close();
					qry2 = "";
					qry2 = "select sin1.mcode, sin2.ox, sin2.irum, sin1.daeju, sin2.nai, sin2.rcode from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), text6, text7, dr[3].ToString(), dr[4].ToString(), dr[5].ToString());
					}
					dr.Close();
					ds.Tables.Add(dt);
					ds.WriteXmlSchema("xml\\Pj_Ch.xml");
					Pre_Ch2 pre_Ch53 = new Pre_Ch2();
					if (!frmJchsdp1)
					{
						pre_Ch53.Show();
						frmJchsdp1 = true;
					}
					{
						foreach (Form openForm65 in Application.OpenForms)
						{
							if (openForm65.Name == "Pre_Ch2")
							{
								openForm65.Activate();
								break;
							}
						}
						break;
					}
				}
				MessageBox.Show("출력할 수 있는 자료가 없습니다.");
				break;
			case "6":
			{
				dt = new DataTable();
				dt.Columns.Add("rpt_head", typeof(string));
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("ddd", typeof(string));
				dt.Columns.Add("phone1", typeof(string));
				dt.Columns.Add("juso", typeof(string));
				dt.Columns.Add("bunji", typeof(string));
				dt.Columns.Add("zcode", typeof(string));
				dt.Columns.Add("handphone", typeof(string));
				dt.Columns.Add("yy", typeof(string));
				dt.Columns.Add("nai", typeof(string));
				dt.Columns.Add("birum", typeof(string));
				dt.Columns.Add("daeju", typeof(string));
				string text8 = "";
				if (radioButton68.Checked)
				{
					text8 = "지역순";
					List1_Ch = "1";
				}
				else if (radioButton69.Checked)
				{
					text8 = "축원번호순";
					List1_Ch = "1";
				}
				else if (radioButton70.Checked)
				{
					text8 = "성(性)씨별";
					List1_Ch = "1";
				}
				else if (radioButton71.Checked)
				{
					text8 = "나이별";
					List1_Ch = "2";
				}
				else if (radioButton72.Checked)
				{
					text8 = "삼재신도[" + comboBox11.Text + "]";
					List1_Ch = "2";
				}
				else if (radioButton73.Checked)
				{
					text8 = "불명있는신도만";
					List1_Ch = "3";
				}
				if (radioButton74.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 ";
					}
				}
				else if (radioButton75.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
					}
				}
				else if (radioButton76.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
					}
				}
				if (radioButton67.Checked)
				{
					if (radioButton68.Checked)
					{
						if (radioButton98.Checked)
						{
							Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
						}
						else
						{
							Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
						}
					}
					else if (radioButton69.Checked)
					{
						Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
					}
					else if (radioButton70.Checked)
					{
						Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
					}
				}
				else
				{
					Where2 = "";
				}
				if (radioButton71.Checked)
				{
					Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, '') between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
				}
				else if (radioButton72.Checked)
				{
					Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
				}
				else if (radioButton73.Checked)
				{
					Where2 = "and sin2.birum != ''";
				}
				else
				{
					Where2 = "";
				}
				switch (JCHSDPcheck12_List_Ch)
				{
				case "1":
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select sin1.mcode, sin1.daeju, sin1.ddd, sin1.phone1, sin1.juso, sin1.bunji, sin1.zcode, sin1.handphone, sin2.yy, if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), sin2.birum, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(text8, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\List1_Ch1.xml");
						Pre_Ch2 pre_Ch55 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch55.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm66 in Application.OpenForms)
							{
								if (openForm66.Name == "Pre_Ch2")
								{
									openForm66.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "2":
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select sin1.mcode, sin1.daeju, sin1.ddd, sin1.phone1, sin1.juso, sin1.bunji, sin1.zcode, sin1.handphone, sin2.yy, if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), sin2.birum, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(text8, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\List2_Ch1.xml");
						Pre_Ch2 pre_Ch56 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch56.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm67 in Application.OpenForms)
							{
								if (openForm67.Name == "Pre_Ch2")
								{
									openForm67.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				case "3":
					dt = new DataTable();
					dt.Columns.Add("rpt_head", typeof(string));
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("ddd", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("zcode", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("yy", typeof(string));
					dt.Columns.Add("nai", typeof(string));
					dt.Columns.Add("birum", typeof(string));
					dt.Columns.Add("dong", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin1.zcode != '' " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select sin1.mcode, sin1.daeju, sin1.ddd, sin1.phone1, sin1.juso, sin1.bunji, sin1.zcode, sin1.handphone, sin2.yy, if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, ''), sin2.birum, sin1.dong, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' and sin1.zcode != '' " + Where2;
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(text8, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\List5_Ch1.xml");
						Pre_Ch2 pre_Ch54 = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch54.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm68 in Application.OpenForms)
							{
								if (openForm68.Name == "Pre_Ch2")
								{
									openForm68.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				}
				break;
			}
			case "7":
			{
				string text = "";
				string text2 = "";
				string text3 = "";
				string jCHSDPcheck11_Hbsncd = JCHSDPcheck11_Hbsncd2;
				if (!(jCHSDPcheck11_Hbsncd == "1"))
				{
					if (!(jCHSDPcheck11_Hbsncd == "2"))
					{
						break;
					}
					dt = new DataTable();
					dt.Columns.Add("memo_f", typeof(string));
					dt.Columns.Add("mcode", typeof(string));
					dt.Columns.Add("gubun", typeof(string));
					dt.Columns.Add("irum", typeof(string));
					dt.Columns.Add("phone1", typeof(string));
					dt.Columns.Add("handphone", typeof(string));
					dt.Columns.Add("addbm", typeof(string));
					dt.Columns.Add("juso", typeof(string));
					dt.Columns.Add("bunji", typeof(string));
					dt.Columns.Add("keum", typeof(int));
					dt.Columns.Add("yyyy1", typeof(string));
					dt.Columns.Add("yyyy2", typeof(string));
					dt.Columns.Add("yyyy3", typeof(string));
					dt.Columns.Add("daeju", typeof(string));
					text = Strings.Left(DateTime.Now.ToString(), 4);
					text2 = (Convert.ToInt32(text) + 1).ToString();
					text3 = (Convert.ToInt32(text2) + 1).ToString();
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
						}
					}
					if (radioButton67.Checked)
					{
						if (radioButton68.Checked)
						{
							if (radioButton98.Checked)
							{
								Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
							}
							else
							{
								Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
							}
						}
						else if (radioButton69.Checked)
						{
							Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
						else if (radioButton70.Checked)
						{
							Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
						}
					}
					else
					{
						Where2 = "";
					}
					if (radioButton71.Checked)
					{
						Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, '') between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
					}
					else if (radioButton72.Checked)
					{
						Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
					}
					else
					{
						Where2 = "";
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' " + Where2;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "select sin2.irum, sin1.mcode, sin1.gubun, sin1.phone1, if (sin2.handphone = '', sin1.handphone, sin2.handphone) , if(sin1.addbm = '0', '', 'X'), sin1.juso, sin1.bunji, 0, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' " + Where2;
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[0].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), text + "년", text2 + "년", text3 + "년", dr[9].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Snp3.xml");
						Pre_Ch2 pre_Ch = new Pre_Ch2();
						if (!frmJchsdp1)
						{
							pre_Ch.Show();
							frmJchsdp1 = true;
						}
						{
							foreach (Form openForm69 in Application.OpenForms)
							{
								if (openForm69.Name == "Pre_Ch2")
								{
									openForm69.Activate();
									break;
								}
							}
							break;
						}
					}
					MessageBox.Show("출력할 수 있는 자료가 없습니다.");
					break;
				}
				dt = new DataTable();
				dt.Columns.Add("memo_f", typeof(string));
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("gubun", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("phone1", typeof(string));
				dt.Columns.Add("handphone", typeof(string));
				dt.Columns.Add("addbm", typeof(string));
				dt.Columns.Add("juso", typeof(string));
				dt.Columns.Add("bunji", typeof(string));
				dt.Columns.Add("keum", typeof(int));
				dt.Columns.Add("yyyy1", typeof(string));
				dt.Columns.Add("yyyy2", typeof(string));
				dt.Columns.Add("yyyy3", typeof(string));
				dt.Columns.Add("daeju", typeof(string));
				text = Strings.Left(DateTime.Now.ToString(), 4);
				text2 = (Convert.ToInt32(text) + 1).ToString();
				text3 = (Convert.ToInt32(text2) + 1).ToString();
				if (radioButton74.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 ";
					}
				}
				else if (radioButton75.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 0 ";
					}
				}
				else if (radioButton76.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 1 ";
					}
				}
				if (radioButton67.Checked)
				{
					if (radioButton68.Checked)
					{
						if (radioButton98.Checked)
						{
							Where2 = "and sin1.juso like '" + comboBox12.Text + "%' ";
						}
						else
						{
							Where2 = "and sin1.juso like '%" + textBox10.Text + "%' ";
						}
					}
					else if (radioButton69.Checked)
					{
						Where2 = "and mid(sin1.mcode,3,6) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
					}
					else if (radioButton70.Checked)
					{
						Where2 = "and sin1.daeju like '" + textBox5.Text + "%' ";
					}
				}
				else
				{
					Where2 = "";
				}
				if (radioButton71.Checked)
				{
					Where2 = "and if(cast(sin2.nai as int) > 1000, (year(curdate())-cast(sin2.nai as int))+1, '') between " + numericUpDown4.Value + " and " + numericUpDown3.Value + " ";
				}
				else if (radioButton72.Checked)
				{
					Where2 = "and right(sin2.yy, 1) in ('" + Strings.Left(comboBox11.Text, 1) + "', '" + Strings.Mid(comboBox11.Text, 3, 1) + "', '" + Strings.Right(comboBox11.Text, 1) + "') ";
				}
				else
				{
					Where2 = "";
				}
				qry2 = "";
				qry2 = "select count(*) from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' " + Where2;
				if (dbc.TBCOUNT(qry2) > 0)
				{
					qry2 = "select sin2.irum, sin1.mcode, sin1.gubun, sin1.phone1, if (sin2.handphone = '', sin1.handphone, sin2.handphone) , if(sin1.addbm = '0', '', 'X'), sin1.juso, sin1.bunji, 0, sin1.daeju from sindo1 sin1 join sindo2 sin2 on sin1.mcode = sin2.mcode " + Where + "and sin2.ox = '.' " + Where2;
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[0].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), text + "년", text2 + "년", text3 + "년", dr[9].ToString());
					}
					dr.Close();
					ds.Tables.Add(dt);
					ds.WriteXmlSchema("xml\\Snp1.xml");
					Pre_Ch2 pre_Ch2 = new Pre_Ch2();
					if (!frmJchsdp1)
					{
						pre_Ch2.Show();
						frmJchsdp1 = true;
					}
					{
						foreach (Form openForm70 in Application.OpenForms)
						{
							if (openForm70.Name == "Pre_Ch2")
							{
								openForm70.Activate();
								break;
							}
						}
						break;
					}
				}
				MessageBox.Show("출력할 수 있는 자료가 없습니다.");
				break;
			}
			}
		}

		private void radioButton71_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton71.Checked)
			{
				panel24.Visible = true;
				panel24.Location = new Point(10, 390);
				numericUpDown3.Value = 99m;
			}
			else
			{
				panel24.Visible = false;
			}
		}

		private void radioButton72_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton72.Checked)
			{
				panel25.Visible = true;
				panel25.Location = new Point(10, 390);
			}
			else
			{
				panel25.Visible = false;
			}
		}

		private void radioButton67_CheckedChanged(object sender, EventArgs e)
		{
			if (!radioButton67.Checked)
			{
				return;
			}
			if (radioButton68.Checked)
			{
				panel30.Visible = true;
				panel30.Location = new Point(10, 390);
				if (radioButton98.Checked)
				{
					textBox10.Visible = false;
					comboBox12.Visible = true;
					button7.Visible = false;
				}
				else
				{
					textBox10.Visible = true;
					comboBox12.Visible = false;
					button7.Visible = true;
				}
			}
			else if (radioButton69.Checked)
			{
				panel22.Visible = true;
				panel22.Location = new Point(10, 390);
			}
			else if (radioButton70.Checked)
			{
				panel23.Visible = true;
				panel23.Location = new Point(10, 390);
			}
			else if (radioButton71.Checked)
			{
				panel24.Visible = true;
				panel24.Location = new Point(10, 390);
			}
			else if (radioButton72.Checked)
			{
				panel25.Visible = true;
				panel25.Location = new Point(10, 390);
			}
			else if (radioButton90.Checked)
			{
				panel28.Visible = true;
				panel28.Location = new Point(10, 390);
			}
			else if (radioButton91.Checked)
			{
				panel29.Visible = true;
				panel29.Location = new Point(10, 390);
			}
		}

		private void comboBox15_SelectedIndexChanged(object sender, EventArgs e)
		{
			hclass = "";
			switch (comboBox15.SelectedIndex)
			{
			case 0:
				hclass = "일반";
				JCHSDPcheck2_Yg_Hclass = "001";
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
				JCHSDPcheck2_Yg_Hclass = "003";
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
				JCHSDPcheck2_Yg_Hclass = "004";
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
				JCHSDPcheck2_Yg_Hclass = "001";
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
				JCHSDPcheck2_Yg_Hclass = "003";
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
				JCHSDPcheck2_Yg_Hclass = "004";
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

		private void radioButton66_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton66.Checked)
			{
				if (radioButton68.Checked)
				{
					panel30.Visible = false;
					panel30.Location = new Point(10, 390);
				}
				else if (radioButton69.Checked)
				{
					panel22.Visible = false;
					panel22.Location = new Point(10, 390);
				}
				else if (radioButton70.Checked)
				{
					panel23.Visible = false;
					panel23.Location = new Point(10, 390);
				}
				else if (radioButton90.Checked)
				{
					panel28.Visible = false;
					panel28.Location = new Point(10, 390);
				}
				else if (radioButton91.Checked)
				{
					panel29.Visible = false;
					panel29.Location = new Point(10, 390);
				}
			}
		}

		private void radioButton38_CheckedChanged(object sender, EventArgs e)
		{
			panel13.Location = new Point(10, 306);
			panel13.Visible = true;
		}

		private void panel16_Paint(object sender, PaintEventArgs e)
		{
		}

		private void radioButton61_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void radioButton62_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void button6_Click(object sender, EventArgs e)
		{
			Pj_Sel1 pj_Sel = new Pj_Sel1();
			if (!Pj_Sel1.frmpjsel1)
			{
				pj_Sel.Show();
				pj_Sel.Left = main.Left;
				pj_Sel.Top = main.Top;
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

		private void radioButton5_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton5.Checked)
			{
				radioButton69.Checked = true;
				radioButton71.Visible = true;
				radioButton72.Visible = true;
				radioButton73.Visible = false;
			}
		}

		private void radioButton73_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void radioButton70_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton70.Checked)
			{
				if (radioButton67.Checked)
				{
					panel23.Visible = true;
					panel23.Location = new Point(10, 390);
				}
			}
			else
			{
				panel23.Visible = false;
			}
		}

		private void radioButton69_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton69.Checked)
			{
				if (radioButton67.Checked)
				{
					panel22.Visible = true;
					panel22.Location = new Point(10, 390);
				}
			}
			else
			{
				panel22.Visible = false;
			}
		}

		private void radioButton68_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton68.Checked)
			{
				if (radioButton67.Checked)
				{
					panel30.Visible = true;
					panel30.Location = new Point(10, 390);
					if (radioButton98.Checked)
					{
						textBox10.Visible = false;
						comboBox12.Visible = true;
						button7.Visible = false;
					}
					else
					{
						textBox10.Visible = true;
						comboBox12.Visible = false;
						button7.Visible = true;
					}
				}
			}
			else
			{
				panel30.Visible = false;
			}
		}

		private void radioButton7_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton7.Checked)
			{
				panel15.Visible = true;
				radioButton69.Checked = true;
				radioButton71.Visible = false;
				radioButton72.Visible = false;
				radioButton73.Visible = false;
			}
			else
			{
				panel15.Visible = false;
			}
		}

		private void radioButton6_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton6.Checked)
			{
				panel14.Visible = true;
				radioButton69.Checked = true;
				radioButton71.Visible = true;
				radioButton72.Visible = true;
				radioButton73.Visible = true;
			}
			else
			{
				panel14.Visible = false;
			}
		}

		private void radioButton39_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton39.Checked)
			{
				if (radioButton4.Checked)
				{
					panel10.Visible = true;
					panel13.Visible = false;
				}
			}
			else
			{
				panel10.Visible = false;
			}
		}

		private void radioButton36_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton36.Checked)
			{
				checkBox3.Location = new Point(111, 10);
				panel13.Visible = true;
				panel13.Location = new Point(10, 306);
			}
		}

		private void radioButton37_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton37.Checked)
			{
				checkBox3.Location = new Point(111, 44);
				panel13.Visible = true;
				panel13.Location = new Point(10, 306);
			}
		}

		private void radioButton4_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton4.Checked)
			{
				panel9.Visible = true;
				if (radioButton39.Checked)
				{
					panel10.Visible = true;
				}
				else
				{
					panel13.Visible = true;
				}
				radioButton69.Checked = true;
				radioButton71.Visible = true;
				radioButton72.Visible = true;
				radioButton73.Visible = false;
			}
			else
			{
				panel9.Visible = false;
				panel10.Visible = false;
				panel13.Visible = false;
			}
		}

		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton3.Checked)
			{
				panel7.Visible = true;
				panel8.Visible = true;
				panel27.Location = new Point(10, 306);
				panel27.Visible = true;
				radioButton69.Checked = true;
				radioButton70.Visible = false;
				radioButton71.Visible = false;
				radioButton72.Visible = false;
				radioButton73.Visible = false;
				radioButton90.Visible = true;
				radioButton90.Location = new Point(10, 78);
				radioButton91.Visible = true;
				radioButton91.Location = new Point(10, 112);
			}
			else
			{
				panel7.Visible = false;
				panel8.Visible = false;
				panel27.Visible = false;
				radioButton70.Visible = true;
				radioButton71.Visible = true;
				radioButton72.Visible = true;
				radioButton73.Visible = true;
				radioButton90.Visible = false;
				radioButton91.Visible = false;
			}
		}

		private void radioButton34_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton34.Checked)
			{
				radioButton15.Checked = true;
				if (comboBox16.SelectedIndex != 0)
				{
					comboBox8.Visible = true;
				}
				comboBox9.Visible = true;
				comboBox16.Visible = true;
			}
			else
			{
				radioButton16.Checked = true;
				comboBox8.Visible = false;
				comboBox9.Visible = false;
				comboBox16.Visible = false;
			}
		}

		private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
		{
			comboBox10.SelectedIndex = comboBox9.SelectedIndex;
			JCHSDPcheck2_Yg_Htitle = comboBox9.Text;
			comboBox2.Text = JCHSDPcheck2_Yg_Htitle;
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
				JCHSDPcheck2_Ygyy = comboBox8.Text;
				comboBox1.Text = JCHSDPcheck2_Ygyy;
			}
			catch (Exception)
			{
				comboBox9.Text = "";
				comboBox10.Text = "";
				JCHSDPcheck2_Ygyy = comboBox8.Text;
				comboBox1.Text = JCHSDPcheck2_Ygyy;
			}
		}

		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton2.Checked)
			{
				panel4.Visible = true;
				panel5.Visible = true;
				radioButton69.Checked = true;
				radioButton71.Visible = false;
				radioButton72.Visible = false;
				radioButton73.Visible = false;
			}
			else
			{
				panel4.Visible = false;
				panel5.Visible = false;
			}
		}

		private void radioButton17_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton2.Checked && radioButton17.Checked)
			{
				panel5.Visible = true;
			}
		}

		private void radioButton18_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton2.Checked && radioButton18.Checked)
			{
				panel5.Visible = true;
			}
		}

		private void radioButton19_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton2.Checked && radioButton19.Checked)
			{
				panel5.Visible = true;
			}
		}

		private void radioButton21_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton21.Checked)
			{
				comboBox4.Visible = true;
				comboBox5.Visible = true;
				comboBox6.Visible = true;
				checkBox6.Visible = true;
			}
			else
			{
				comboBox4.Visible = false;
				comboBox5.Visible = false;
				comboBox6.Visible = false;
				checkBox6.Visible = false;
			}
		}

		private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!radioButton21.Checked)
			{
				return;
			}
			if (comboBox4.SelectedIndex == 1)
			{
				comboBox5.Visible = false;
				try
				{
					comboBox6.Items.Clear();
					comboBox6.Items.AddRange(dbc.h_title(comboBox4.Text));
					comboBox7.Items.Clear();
					comboBox7.Items.AddRange(dbc.h_num(comboBox4.Text));
					comboBox6.SelectedIndex = 0;
					return;
				}
				catch (Exception)
				{
					comboBox6.Text = "";
					comboBox7.Text = "";
					return;
				}
			}
			comboBox5.Visible = true;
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
		}

		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!radioButton21.Checked)
			{
				return;
			}
			if (comboBox4.SelectedIndex == 1)
			{
				comboBox6.Items.Clear();
				comboBox6.Items.AddRange(dbc.h_title(comboBox4.Text));
				comboBox7.Items.Clear();
				comboBox7.Items.AddRange(dbc.h_num(comboBox4.Text));
				if (comboBox6.Items.Count > 0)
				{
					comboBox6.SelectedIndex = 0;
					return;
				}
				comboBox6.Text = "";
				comboBox7.Text = "";
			}
			else
			{
				comboBox6.Items.Clear();
				comboBox6.Items.AddRange(dbc.hyy_title(comboBox4.Text, comboBox5.Text));
				comboBox7.Items.Clear();
				comboBox7.Items.AddRange(dbc.h_nums(comboBox4.Text, comboBox5.Text));
				if (comboBox6.Items.Count > 0)
				{
					comboBox6.SelectedIndex = 0;
					return;
				}
				comboBox6.Text = "";
				comboBox7.Text = "";
			}
		}

		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
			comboBox7.SelectedIndex = comboBox6.SelectedIndex;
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
				JCHSDPcheck2_Ygyy = comboBox1.Text;
				comboBox8.Text = JCHSDPcheck2_Ygyy;
			}
			catch (Exception)
			{
				comboBox2.Text = "";
				comboBox3.Text = "";
				JCHSDPcheck2_Ygyy = comboBox1.Text;
				comboBox8.Text = JCHSDPcheck2_Ygyy;
			}
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			comboBox3.SelectedIndex = comboBox2.SelectedIndex;
			JCHSDPcheck2_Yg_Htitle = comboBox2.Text;
			comboBox9.Text = JCHSDPcheck2_Yg_Htitle;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			int selectedIndex = main.tabControl1.SelectedIndex;
			string text = main.tabControl1.TabPages[selectedIndex].Text;
			if (text == "전체신도인쇄")
			{
				Main.lblc11 = 0;
			}
			int num = main.tabControl1.TabCount - 1;
			main.tabControl1.TabPages.Remove(main.tabControl1.SelectedTab);
			Main.totTappage--;
			JCHSDP1();
			if (selectedIndex == num)
			{
				if (selectedIndex != 0)
				{
					main.tabControl1.SelectedTab = main.tabControl1.TabPages[selectedIndex - 1];
				}
			}
			else
			{
				main.tabControl1.SelectedTab = main.tabControl1.TabPages[selectedIndex];
			}
			if (main.tabControl1.TabCount == 0)
			{
				main.menuStrip1.Items[0].PerformClick();
			}
		}

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				panel2.Visible = true;
				if (radioButton9.Checked)
				{
					panel3.Visible = true;
				}
				else if (radioButton10.Checked)
				{
					panel3.Visible = true;
				}
				else if (radioButton12.Checked)
				{
					panel3.Visible = true;
				}
				panel26.Location = new Point(10, 306);
				panel26.Visible = true;
				radioButton69.Checked = true;
				radioButton71.Visible = false;
				radioButton72.Visible = false;
				radioButton73.Visible = false;
			}
			else
			{
				panel2.Visible = false;
				panel3.Visible = false;
				panel26.Visible = false;
			}
		}

		private void radioButton9_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton9.Checked)
			{
				if (radioButton1.Checked)
				{
					panel3.Visible = true;
				}
			}
			else
			{
				panel3.Visible = false;
			}
		}

		private void radioButton10_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton10.Checked)
			{
				if (radioButton1.Checked)
				{
					panel3.Visible = true;
				}
			}
			else
			{
				panel3.Visible = false;
			}
		}

		private void radioButton12_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton12.Checked)
			{
				if (radioButton1.Checked)
				{
					panel3.Visible = true;
				}
			}
			else
			{
				panel3.Visible = false;
			}
		}

		private void radioButton15_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton15.Checked)
			{
				radioButton34.Checked = true;
				if (comboBox15.SelectedIndex != 0)
				{
					comboBox1.Visible = true;
				}
				comboBox2.Visible = true;
				comboBox15.Visible = true;
			}
			else
			{
				radioButton35.Checked = true;
				comboBox1.Visible = false;
				comboBox2.Visible = false;
				comboBox15.Visible = false;
			}
		}

		private void DpNo()
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			int num = 0;
			int num2 = 0;
			int num3 = 1;
			qry2 = "";
			qry2 = "select rcode, birum, mcode from youngga order by mcode, ycnt";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				arrayList.Add(dr[0].ToString());
				arrayList2.Add(dr[1].ToString());
				arrayList3.Add(dr[2].ToString());
			}
			dr.Close();
			text = arrayList2[0].ToString();
			text3 = arrayList3[0].ToString();
			for (int i = 0; i < arrayList.Count; i++)
			{
				text2 = arrayList2[i].ToString();
				text4 = arrayList3[i].ToString();
				if (text == text2 && text3 == text4 && num2 < 4)
				{
					num++;
					num2++;
					qry2 = "";
					qry2 = string.Concat("update youngga set dpno = ", num, ", gno2 = ", num3, " where mcode = '", text4, "' and rcode = '", arrayList[i], "'");
					dbc.DataUpdate(qry2);
				}
				else
				{
					num = 1;
					num2 = 1;
					num3++;
					qry2 = "";
					qry2 = string.Concat("update youngga set dpno = ", num, ", gno2 = ", num3, " where mcode = '", text4, "' and rcode = '", arrayList[i], "'");
					dbc.DataUpdate(qry2);
				}
				text = text2;
				text3 = text4;
			}
		}

		private void YpNo()
		{
			qry2 = "";
			qry2 = "select mang_sel from yg_set";
			string dataValue = dbc.GetDataValue(qry2);
			string text = "";
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			qry2 = "";
			qry2 = "select max(gno1) from youngga";
			num3 = Convert.ToInt32(dbc.GetDataValue(qry2));
			qry2 = "";
			qry2 = "select rcode, birum, mang, mcode from youngga order by mcode, ycnt";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				arrayList.Add(dr[0].ToString());
				arrayList2.Add(dr[1].ToString());
				arrayList3.Add(dr[2].ToString());
				arrayList4.Add(dr[3].ToString());
			}
			dr.Close();
			text2 = arrayList2[0].ToString();
			text4 = arrayList4[0].ToString();
			for (int i = 0; i < arrayList.Count; i++)
			{
				text3 = arrayList2[i].ToString();
				text = arrayList3[i].ToString();
				text5 = arrayList4[i].ToString();
				if (dataValue == text && text4 == text5)
				{
					num = 1;
					num2 = 1;
					num3++;
					qry2 = "";
					qry2 = string.Concat("update youngga set ypno = ", num, ", gno1 = ", num3, " where mcode = '", text5, "' and rcode = '", arrayList[i], "'");
					dbc.DataUpdate(qry2);
				}
				else if (dataValue != text && text4 == text5 && text2 == text3 && num2 < 4)
				{
					num++;
					num2++;
					qry2 = "";
					qry2 = string.Concat("update youngga set ypno = ", num, ", gno1 = ", num3, " where mcode = '", text5, "' and rcode = '", arrayList[i], "'");
					dbc.DataUpdate(qry2);
				}
				else if (dataValue != text && text4 == text5 && text2 != text3 && num2 < 4)
				{
					num = 1;
					num2 = 1;
					num3++;
					qry2 = "";
					qry2 = string.Concat("update youngga set ypno = ", num, ", gno1 = ", num3, " where mcode = '", text5, "' and rcode = '", arrayList[i], "'");
					dbc.DataUpdate(qry2);
				}
				else
				{
					num = 1;
					num2 = 1;
					num3++;
					qry2 = "";
					qry2 = string.Concat("update youngga set ypno = ", num, ", gno1 = ", num3, " where mcode = '", text5, "' and rcode = '", arrayList[i], "'");
					dbc.DataUpdate(qry2);
				}
				text2 = text3;
				text4 = text5;
			}
		}

		private void BgCnt()
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			int num = 0;
			qry2 = "";
			qry2 = "select rcode, birum, bgcnt, mcode from youngga order by mcode, ycnt";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				arrayList.Add(dr[0].ToString());
				arrayList2.Add(dr[1].ToString());
				arrayList3.Add(dr[2].ToString());
				arrayList4.Add(dr[3].ToString());
			}
			dr.Close();
			text = arrayList2[0].ToString();
			num = Convert.ToInt32(arrayList3[0].ToString());
			text3 = arrayList4[0].ToString();
			for (int i = 0; i < arrayList.Count; i++)
			{
				text2 = arrayList2[i].ToString();
				text4 = arrayList4[i].ToString();
				if (text == text2 && text3 == text4)
				{
					qry2 = "";
					qry2 = string.Concat("update youngga set bgcnt = ", num, " where mcode = '", text4, "' and rcode = '", arrayList[i], "'");
					dbc.DataUpdate(qry2);
				}
				else
				{
					num++;
					qry2 = "";
					qry2 = string.Concat("update youngga set bgcnt = ", num, " where mcode = '", text4, "' and rcode = '", arrayList[i], "'");
					dbc.DataUpdate(qry2);
				}
				text = text2;
				text3 = text4;
			}
		}

		private void SinDpNo1()
		{
			Cursor = Cursors.WaitCursor;
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			ArrayList arrayList5 = new ArrayList();
			string text = "";
			string text2 = "";
			int num = 0;
			int num2 = 0;
			int num3 = 1;
			int num4 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			qry2 = "";
			qry2 = "update sindo2 set dpno = 0 where chck = 0";
			dbc.DataUpdate(qry2);
			try
			{
				qry2 = "";
				qry2 = "select D.mcode, D.daeju, D.rcode from sindo1 C join sindo2 D on C.mcode = D.mcode " + Where + Where2 + "and D.chck = 1 order by D.mcode, D.fno";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					arrayList.Add(dr[0].ToString());
					arrayList2.Add(dr[1].ToString());
					arrayList3.Add(dr[2].ToString());
				}
				dr.Close();
				num4 = arrayList.Count;
				text = arrayList2[0].ToString();
				for (int i = 0; i < num4; i++)
				{
					text2 = arrayList2[i].ToString();
					if (text == text2 && num2 < 10)
					{
						num++;
						num2++;
						arrayList4.Add(num);
						arrayList5.Add(num3);
					}
					else
					{
						num = 1;
						num2 = 1;
						num3++;
						arrayList4.Add(num);
						arrayList5.Add(num3);
					}
					stringBuilder.Append(string.Concat("update sindo2 set dpno = ", arrayList4[i], ", gno1 = ", arrayList5[i], " where mcode = '", arrayList[i], "' and rcode = '", arrayList3[i], "';"));
					text = text2;
				}
				dbc.DataUpdate(stringBuilder.ToString());
				Cursor = Cursors.Default;
			}
			catch
			{
			}
		}

		private void SinDpNo2()
		{
			Cursor = Cursors.WaitCursor;
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			ArrayList arrayList5 = new ArrayList();
			string text = "";
			string text2 = "";
			int num = 0;
			int num2 = 0;
			int num3 = 1;
			int num4 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			qry2 = "";
			qry2 = "update sindo2 set dpno = 0 where chck = 0";
			dbc.DataUpdate(qry2);
			try
			{
				qry2 = "";
				qry2 = "select D.mcode, D.daeju, D.rcode from sindo2 D join (select * from haengsa where hnum = " + JCHSDPcheck6_Hs_Hnum + ") hs on D.rcode = hs.rcode join sindo1 C on C.mcode = D.mcode " + Where + Where2 + "and D.chck = 1 order by D.mcode, D.fno";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					arrayList.Add(dr[0].ToString());
					arrayList2.Add(dr[1].ToString());
					arrayList3.Add(dr[2].ToString());
				}
				dr.Close();
				num4 = arrayList.Count;
				text = arrayList2[0].ToString();
				for (int i = 0; i < num4; i++)
				{
					text2 = arrayList2[i].ToString();
					if (text == text2 && num2 < 10)
					{
						num++;
						num2++;
						arrayList4.Add(num);
						arrayList5.Add(num3);
					}
					else
					{
						num = 1;
						num2 = 1;
						num3++;
						arrayList4.Add(num);
						arrayList5.Add(num3);
					}
					stringBuilder.Append(string.Concat("update sindo2 set dpno = ", arrayList4[i], ", gno1 = ", arrayList5[i], " where mcode = '", arrayList[i], "' and rcode = '", arrayList3[i], "';"));
					text = text2;
				}
				dbc.DataUpdate(stringBuilder.ToString());
				Cursor = Cursors.Default;
			}
			catch
			{
			}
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
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button6 = new System.Windows.Forms.Button();
			this.radioButton7 = new System.Windows.Forms.RadioButton();
			this.radioButton6 = new System.Windows.Forms.RadioButton();
			this.radioButton5 = new System.Windows.Forms.RadioButton();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.label1 = new System.Windows.Forms.Label();
			this.checkBox6 = new System.Windows.Forms.CheckBox();
			this.panel2 = new System.Windows.Forms.Panel();
			this.radioButton14 = new System.Windows.Forms.RadioButton();
			this.radioButton12 = new System.Windows.Forms.RadioButton();
			this.radioButton13 = new System.Windows.Forms.RadioButton();
			this.radioButton10 = new System.Windows.Forms.RadioButton();
			this.radioButton11 = new System.Windows.Forms.RadioButton();
			this.radioButton9 = new System.Windows.Forms.RadioButton();
			this.radioButton8 = new System.Windows.Forms.RadioButton();
			this.panel3 = new System.Windows.Forms.Panel();
			this.comboBox15 = new System.Windows.Forms.ComboBox();
			this.comboBox3 = new System.Windows.Forms.ComboBox();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.radioButton15 = new System.Windows.Forms.RadioButton();
			this.radioButton16 = new System.Windows.Forms.RadioButton();
			this.label2 = new System.Windows.Forms.Label();
			this.dataGridView20 = new System.Windows.Forms.DataGridView();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.panel4 = new System.Windows.Forms.Panel();
			this.radioButton19 = new System.Windows.Forms.RadioButton();
			this.radioButton18 = new System.Windows.Forms.RadioButton();
			this.radioButton17 = new System.Windows.Forms.RadioButton();
			this.panel5 = new System.Windows.Forms.Panel();
			this.panel6 = new System.Windows.Forms.Panel();
			this.radioButton20 = new System.Windows.Forms.RadioButton();
			this.comboBox7 = new System.Windows.Forms.ComboBox();
			this.radioButton21 = new System.Windows.Forms.RadioButton();
			this.comboBox6 = new System.Windows.Forms.ComboBox();
			this.comboBox4 = new System.Windows.Forms.ComboBox();
			this.comboBox5 = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.radioButton22 = new System.Windows.Forms.RadioButton();
			this.radioButton23 = new System.Windows.Forms.RadioButton();
			this.radioButton24 = new System.Windows.Forms.RadioButton();
			this.radioButton25 = new System.Windows.Forms.RadioButton();
			this.label3 = new System.Windows.Forms.Label();
			this.panel7 = new System.Windows.Forms.Panel();
			this.panel21 = new System.Windows.Forms.Panel();
			this.radioButton80 = new System.Windows.Forms.RadioButton();
			this.radioButton81 = new System.Windows.Forms.RadioButton();
			this.radioButton82 = new System.Windows.Forms.RadioButton();
			this.label13 = new System.Windows.Forms.Label();
			this.radioButton33 = new System.Windows.Forms.RadioButton();
			this.radioButton32 = new System.Windows.Forms.RadioButton();
			this.radioButton31 = new System.Windows.Forms.RadioButton();
			this.radioButton30 = new System.Windows.Forms.RadioButton();
			this.radioButton29 = new System.Windows.Forms.RadioButton();
			this.radioButton28 = new System.Windows.Forms.RadioButton();
			this.radioButton27 = new System.Windows.Forms.RadioButton();
			this.radioButton26 = new System.Windows.Forms.RadioButton();
			this.panel8 = new System.Windows.Forms.Panel();
			this.comboBox16 = new System.Windows.Forms.ComboBox();
			this.comboBox10 = new System.Windows.Forms.ComboBox();
			this.comboBox9 = new System.Windows.Forms.ComboBox();
			this.comboBox8 = new System.Windows.Forms.ComboBox();
			this.radioButton34 = new System.Windows.Forms.RadioButton();
			this.radioButton35 = new System.Windows.Forms.RadioButton();
			this.label5 = new System.Windows.Forms.Label();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.panel9 = new System.Windows.Forms.Panel();
			this.checkBox3 = new System.Windows.Forms.CheckBox();
			this.radioButton39 = new System.Windows.Forms.RadioButton();
			this.radioButton38 = new System.Windows.Forms.RadioButton();
			this.radioButton37 = new System.Windows.Forms.RadioButton();
			this.radioButton36 = new System.Windows.Forms.RadioButton();
			this.panel10 = new System.Windows.Forms.Panel();
			this.panel11 = new System.Windows.Forms.Panel();
			this.radioButton52 = new System.Windows.Forms.RadioButton();
			this.radioButton53 = new System.Windows.Forms.RadioButton();
			this.radioButton54 = new System.Windows.Forms.RadioButton();
			this.radioButton55 = new System.Windows.Forms.RadioButton();
			this.radioButton56 = new System.Windows.Forms.RadioButton();
			this.radioButton57 = new System.Windows.Forms.RadioButton();
			this.radioButton46 = new System.Windows.Forms.RadioButton();
			this.radioButton47 = new System.Windows.Forms.RadioButton();
			this.radioButton48 = new System.Windows.Forms.RadioButton();
			this.radioButton49 = new System.Windows.Forms.RadioButton();
			this.radioButton50 = new System.Windows.Forms.RadioButton();
			this.radioButton51 = new System.Windows.Forms.RadioButton();
			this.radioButton45 = new System.Windows.Forms.RadioButton();
			this.radioButton44 = new System.Windows.Forms.RadioButton();
			this.radioButton43 = new System.Windows.Forms.RadioButton();
			this.radioButton40 = new System.Windows.Forms.RadioButton();
			this.radioButton41 = new System.Windows.Forms.RadioButton();
			this.radioButton42 = new System.Windows.Forms.RadioButton();
			this.panel12 = new System.Windows.Forms.Panel();
			this.radioButton58 = new System.Windows.Forms.RadioButton();
			this.radioButton59 = new System.Windows.Forms.RadioButton();
			this.radioButton60 = new System.Windows.Forms.RadioButton();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.panel13 = new System.Windows.Forms.Panel();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			this.panel14 = new System.Windows.Forms.Panel();
			this.radioButton63 = new System.Windows.Forms.RadioButton();
			this.radioButton62 = new System.Windows.Forms.RadioButton();
			this.radioButton61 = new System.Windows.Forms.RadioButton();
			this.panel15 = new System.Windows.Forms.Panel();
			this.radioButton64 = new System.Windows.Forms.RadioButton();
			this.radioButton65 = new System.Windows.Forms.RadioButton();
			this.label12 = new System.Windows.Forms.Label();
			this.panel16 = new System.Windows.Forms.Panel();
			this.panel31 = new System.Windows.Forms.Panel();
			this.button8 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.dataGridView7 = new System.Windows.Forms.DataGridView();
			this.textBox11 = new System.Windows.Forms.TextBox();
			this.label32 = new System.Windows.Forms.Label();
			this.panel30 = new System.Windows.Forms.Panel();
			this.button7 = new System.Windows.Forms.Button();
			this.textBox10 = new System.Windows.Forms.TextBox();
			this.comboBox12 = new System.Windows.Forms.ComboBox();
			this.radioButton96 = new System.Windows.Forms.RadioButton();
			this.radioButton97 = new System.Windows.Forms.RadioButton();
			this.radioButton98 = new System.Windows.Forms.RadioButton();
			this.label30 = new System.Windows.Forms.Label();
			this.label31 = new System.Windows.Forms.Label();
			this.panel24 = new System.Windows.Forms.Panel();
			this.radioButton83 = new System.Windows.Forms.RadioButton();
			this.radioButton84 = new System.Windows.Forms.RadioButton();
			this.radioButton85 = new System.Windows.Forms.RadioButton();
			this.radioButton86 = new System.Windows.Forms.RadioButton();
			this.numericUpDown3 = new System.Windows.Forms.NumericUpDown();
			this.numericUpDown4 = new System.Windows.Forms.NumericUpDown();
			this.label18 = new System.Windows.Forms.Label();
			this.label20 = new System.Windows.Forms.Label();
			this.label21 = new System.Windows.Forms.Label();
			this.panel23 = new System.Windows.Forms.Panel();
			this.label17 = new System.Windows.Forms.Label();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.label19 = new System.Windows.Forms.Label();
			this.panel29 = new System.Windows.Forms.Panel();
			this.radioButton92 = new System.Windows.Forms.RadioButton();
			this.radioButton93 = new System.Windows.Forms.RadioButton();
			this.radioButton94 = new System.Windows.Forms.RadioButton();
			this.radioButton95 = new System.Windows.Forms.RadioButton();
			this.textBox9 = new System.Windows.Forms.TextBox();
			this.textBox8 = new System.Windows.Forms.TextBox();
			this.textBox7 = new System.Windows.Forms.TextBox();
			this.label29 = new System.Windows.Forms.Label();
			this.label27 = new System.Windows.Forms.Label();
			this.label26 = new System.Windows.Forms.Label();
			this.label28 = new System.Windows.Forms.Label();
			this.panel28 = new System.Windows.Forms.Panel();
			this.label24 = new System.Windows.Forms.Label();
			this.textBox6 = new System.Windows.Forms.TextBox();
			this.label25 = new System.Windows.Forms.Label();
			this.panel22 = new System.Windows.Forms.Panel();
			this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
			this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
			this.label16 = new System.Windows.Forms.Label();
			this.label15 = new System.Windows.Forms.Label();
			this.label14 = new System.Windows.Forms.Label();
			this.panel25 = new System.Windows.Forms.Panel();
			this.comboBox11 = new System.Windows.Forms.ComboBox();
			this.radioButton87 = new System.Windows.Forms.RadioButton();
			this.radioButton88 = new System.Windows.Forms.RadioButton();
			this.radioButton89 = new System.Windows.Forms.RadioButton();
			this.label22 = new System.Windows.Forms.Label();
			this.label23 = new System.Windows.Forms.Label();
			this.panel27 = new System.Windows.Forms.Panel();
			this.panel26 = new System.Windows.Forms.Panel();
			this.panel20 = new System.Windows.Forms.Panel();
			this.radioButton79 = new System.Windows.Forms.RadioButton();
			this.radioButton78 = new System.Windows.Forms.RadioButton();
			this.radioButton77 = new System.Windows.Forms.RadioButton();
			this.panel19 = new System.Windows.Forms.Panel();
			this.radioButton76 = new System.Windows.Forms.RadioButton();
			this.radioButton75 = new System.Windows.Forms.RadioButton();
			this.radioButton74 = new System.Windows.Forms.RadioButton();
			this.panel18 = new System.Windows.Forms.Panel();
			this.radioButton91 = new System.Windows.Forms.RadioButton();
			this.radioButton90 = new System.Windows.Forms.RadioButton();
			this.radioButton73 = new System.Windows.Forms.RadioButton();
			this.radioButton72 = new System.Windows.Forms.RadioButton();
			this.radioButton71 = new System.Windows.Forms.RadioButton();
			this.radioButton70 = new System.Windows.Forms.RadioButton();
			this.radioButton69 = new System.Windows.Forms.RadioButton();
			this.radioButton68 = new System.Windows.Forms.RadioButton();
			this.panel17 = new System.Windows.Forms.Panel();
			this.radioButton67 = new System.Windows.Forms.RadioButton();
			this.radioButton66 = new System.Windows.Forms.RadioButton();
			this.label8 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView20).BeginInit();
			this.panel4.SuspendLayout();
			this.panel5.SuspendLayout();
			this.panel6.SuspendLayout();
			this.panel7.SuspendLayout();
			this.panel21.SuspendLayout();
			this.panel8.SuspendLayout();
			this.panel9.SuspendLayout();
			this.panel10.SuspendLayout();
			this.panel11.SuspendLayout();
			this.panel12.SuspendLayout();
			this.panel13.SuspendLayout();
			this.panel14.SuspendLayout();
			this.panel15.SuspendLayout();
			this.panel16.SuspendLayout();
			this.panel31.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView7).BeginInit();
			this.panel30.SuspendLayout();
			this.panel24.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown3).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown4).BeginInit();
			this.panel23.SuspendLayout();
			this.panel29.SuspendLayout();
			this.panel28.SuspendLayout();
			this.panel22.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
			this.panel25.SuspendLayout();
			this.panel27.SuspendLayout();
			this.panel26.SuspendLayout();
			this.panel20.SuspendLayout();
			this.panel19.SuspendLayout();
			this.panel18.SuspendLayout();
			this.panel17.SuspendLayout();
			base.SuspendLayout();
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderSize = 0;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(1484, 673);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 36);
			this.button1.TabIndex = 2;
			this.button1.Text = "종 료";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.FlatAppearance.BorderSize = 0;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(1398, 673);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 36);
			this.button2.TabIndex = 3;
			this.button2.Text = "인 쇄";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Visible = false;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.FlatAppearance.BorderSize = 0;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(1378, 673);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 36);
			this.button3.TabIndex = 4;
			this.button3.Text = "미리보기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.FlatAppearance.BorderSize = 0;
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(1146, 673);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(120, 36);
			this.button4.TabIndex = 5;
			this.button4.Text = "우편봉투 규격";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Visible = false;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.button6);
			this.panel1.Controls.Add(this.radioButton7);
			this.panel1.Controls.Add(this.radioButton6);
			this.panel1.Controls.Add(this.radioButton5);
			this.panel1.Controls.Add(this.radioButton4);
			this.panel1.Controls.Add(this.radioButton3);
			this.panel1.Controls.Add(this.radioButton2);
			this.panel1.Controls.Add(this.radioButton1);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Location = new System.Drawing.Point(12, 12);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(235, 696);
			this.panel1.TabIndex = 6;
			this.button6.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.FlatAppearance.BorderSize = 0;
			this.button6.ForeColor = System.Drawing.Color.Black;
			this.button6.Location = new System.Drawing.Point(122, 183);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(80, 31);
			this.button6.TabIndex = 10;
			this.button6.Text = "편지설정";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.radioButton7.AutoSize = true;
			this.radioButton7.Location = new System.Drawing.Point(30, 253);
			this.radioButton7.Name = "radioButton7";
			this.radioButton7.Size = new System.Drawing.Size(144, 23);
			this.radioButton7.TabIndex = 9;
			this.radioButton7.Text = "회비수납카드 인쇄";
			this.radioButton7.UseVisualStyleBackColor = true;
			this.radioButton7.CheckedChanged += new System.EventHandler(this.radioButton7_CheckedChanged);
			this.radioButton6.AutoSize = true;
			this.radioButton6.Location = new System.Drawing.Point(30, 219);
			this.radioButton6.Name = "radioButton6";
			this.radioButton6.Size = new System.Drawing.Size(135, 23);
			this.radioButton6.TabIndex = 8;
			this.radioButton6.Text = "각종 인명부 인쇄";
			this.radioButton6.UseVisualStyleBackColor = true;
			this.radioButton6.CheckedChanged += new System.EventHandler(this.radioButton6_CheckedChanged);
			this.radioButton5.AutoSize = true;
			this.radioButton5.Location = new System.Drawing.Point(30, 185);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new System.Drawing.Size(88, 23);
			this.radioButton5.TabIndex = 7;
			this.radioButton5.Text = "편지 인쇄";
			this.radioButton5.UseVisualStyleBackColor = true;
			this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton5_CheckedChanged);
			this.radioButton4.AutoSize = true;
			this.radioButton4.Location = new System.Drawing.Point(30, 151);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(193, 23);
			this.radioButton4.TabIndex = 6;
			this.radioButton4.Text = "우편 봉투, 엽서, 라벨 인쇄";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
			this.radioButton3.AutoSize = true;
			this.radioButton3.Location = new System.Drawing.Point(30, 117);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(193, 23);
			this.radioButton3.TabIndex = 5;
			this.radioButton3.Text = "영가 위패, 축원, 등표 인쇄";
			this.radioButton3.UseVisualStyleBackColor = true;
			this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new System.Drawing.Point(30, 83);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(121, 23);
			this.radioButton2.TabIndex = 4;
			this.radioButton2.Text = "양면 등표 인쇄";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
			this.radioButton1.AutoSize = true;
			this.radioButton1.Checked = true;
			this.radioButton1.Location = new System.Drawing.Point(30, 49);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(102, 23);
			this.radioButton1.TabIndex = 3;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "축원문 인쇄";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("굴림", 12f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(10, 10);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(99, 16);
			this.label1.TabIndex = 2;
			this.label1.Text = "▶ 양식설정";
			this.checkBox6.AutoSize = true;
			this.checkBox6.Location = new System.Drawing.Point(94, 98);
			this.checkBox6.Name = "checkBox6";
			this.checkBox6.Size = new System.Drawing.Size(98, 23);
			this.checkBox6.TabIndex = 26;
			this.checkBox6.Text = "동참회원만";
			this.checkBox6.UseVisualStyleBackColor = true;
			this.checkBox6.Visible = false;
			this.panel2.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.radioButton14);
			this.panel2.Controls.Add(this.radioButton12);
			this.panel2.Controls.Add(this.radioButton13);
			this.panel2.Controls.Add(this.radioButton10);
			this.panel2.Controls.Add(this.radioButton11);
			this.panel2.Controls.Add(this.radioButton9);
			this.panel2.Controls.Add(this.radioButton8);
			this.panel2.Location = new System.Drawing.Point(253, 696);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(199, 186);
			this.panel2.TabIndex = 7;
			this.panel2.Visible = false;
			this.radioButton14.AutoSize = true;
			this.radioButton14.Location = new System.Drawing.Point(10, 154);
			this.radioButton14.Name = "radioButton14";
			this.radioButton14.Size = new System.Drawing.Size(116, 23);
			this.radioButton14.TabIndex = 10;
			this.radioButton14.Text = "가로 행사축원";
			this.radioButton14.UseVisualStyleBackColor = true;
			this.radioButton14.Visible = false;
			this.radioButton12.AutoSize = true;
			this.radioButton12.Location = new System.Drawing.Point(10, 130);
			this.radioButton12.Name = "radioButton12";
			this.radioButton12.Size = new System.Drawing.Size(181, 23);
			this.radioButton12.TabIndex = 9;
			this.radioButton12.Text = "가로 小축원 (생축+망축)";
			this.radioButton12.UseVisualStyleBackColor = true;
			this.radioButton12.CheckedChanged += new System.EventHandler(this.radioButton12_CheckedChanged);
			this.radioButton13.AutoSize = true;
			this.radioButton13.Location = new System.Drawing.Point(10, 106);
			this.radioButton13.Name = "radioButton13";
			this.radioButton13.Size = new System.Drawing.Size(157, 23);
			this.radioButton13.TabIndex = 8;
			this.radioButton13.Text = "가로 小축원 (생축만)";
			this.radioButton13.UseVisualStyleBackColor = true;
			this.radioButton10.AutoSize = true;
			this.radioButton10.Location = new System.Drawing.Point(10, 82);
			this.radioButton10.Name = "radioButton10";
			this.radioButton10.Size = new System.Drawing.Size(175, 23);
			this.radioButton10.TabIndex = 7;
			this.radioButton10.Text = "가로 B축원 (생축+망축)";
			this.radioButton10.UseVisualStyleBackColor = true;
			this.radioButton10.CheckedChanged += new System.EventHandler(this.radioButton10_CheckedChanged);
			this.radioButton11.AutoSize = true;
			this.radioButton11.Location = new System.Drawing.Point(10, 58);
			this.radioButton11.Name = "radioButton11";
			this.radioButton11.Size = new System.Drawing.Size(151, 23);
			this.radioButton11.TabIndex = 6;
			this.radioButton11.Text = "가로 B축원 (생축만)";
			this.radioButton11.UseVisualStyleBackColor = true;
			this.radioButton9.AutoSize = true;
			this.radioButton9.Location = new System.Drawing.Point(10, 34);
			this.radioButton9.Name = "radioButton9";
			this.radioButton9.Size = new System.Drawing.Size(176, 23);
			this.radioButton9.TabIndex = 5;
			this.radioButton9.Text = "가로 A축원 (생축+망축)";
			this.radioButton9.UseVisualStyleBackColor = true;
			this.radioButton9.CheckedChanged += new System.EventHandler(this.radioButton9_CheckedChanged);
			this.radioButton8.AutoSize = true;
			this.radioButton8.Checked = true;
			this.radioButton8.Location = new System.Drawing.Point(10, 10);
			this.radioButton8.Name = "radioButton8";
			this.radioButton8.Size = new System.Drawing.Size(152, 23);
			this.radioButton8.TabIndex = 4;
			this.radioButton8.TabStop = true;
			this.radioButton8.Text = "가로 A축원 (생축만)";
			this.radioButton8.UseVisualStyleBackColor = true;
			this.panel3.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.comboBox15);
			this.panel3.Controls.Add(this.comboBox3);
			this.panel3.Controls.Add(this.comboBox2);
			this.panel3.Controls.Add(this.comboBox1);
			this.panel3.Controls.Add(this.radioButton15);
			this.panel3.Controls.Add(this.radioButton16);
			this.panel3.Controls.Add(this.label2);
			this.panel3.Location = new System.Drawing.Point(253, 450);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(260, 166);
			this.panel3.TabIndex = 12;
			this.panel3.Visible = false;
			this.comboBox15.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox15.FormattingEnabled = true;
			this.comboBox15.Items.AddRange(new object[3] { "일반", "연등", "영가" });
			this.comboBox15.Location = new System.Drawing.Point(95, 68);
			this.comboBox15.Name = "comboBox15";
			this.comboBox15.Size = new System.Drawing.Size(60, 23);
			this.comboBox15.TabIndex = 15;
			this.comboBox15.Visible = false;
			this.comboBox15.SelectedIndexChanged += new System.EventHandler(this.comboBox15_SelectedIndexChanged);
			this.comboBox3.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Location = new System.Drawing.Point(95, 126);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new System.Drawing.Size(60, 23);
			this.comboBox3.TabIndex = 13;
			this.comboBox3.Visible = false;
			this.comboBox2.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new System.Drawing.Point(95, 97);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(154, 23);
			this.comboBox2.TabIndex = 12;
			this.comboBox2.Visible = false;
			this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
			this.comboBox1.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(161, 68);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(60, 23);
			this.comboBox1.TabIndex = 11;
			this.comboBox1.Visible = false;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.radioButton15.AutoSize = true;
			this.radioButton15.Location = new System.Drawing.Point(40, 71);
			this.radioButton15.Name = "radioButton15";
			this.radioButton15.Size = new System.Drawing.Size(55, 23);
			this.radioButton15.TabIndex = 10;
			this.radioButton15.Text = "선택";
			this.radioButton15.UseVisualStyleBackColor = true;
			this.radioButton15.CheckedChanged += new System.EventHandler(this.radioButton15_CheckedChanged);
			this.radioButton16.AutoSize = true;
			this.radioButton16.Checked = true;
			this.radioButton16.Location = new System.Drawing.Point(40, 42);
			this.radioButton16.Name = "radioButton16";
			this.radioButton16.Size = new System.Drawing.Size(83, 23);
			this.radioButton16.TabIndex = 9;
			this.radioButton16.TabStop = true;
			this.radioButton16.Text = "선택없이";
			this.radioButton16.UseVisualStyleBackColor = true;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(12, 14);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(175, 15);
			this.label2.TabIndex = 2;
			this.label2.Text = "▶ 영가 동참 행사 선택";
			this.dataGridView20.AllowUserToAddRows = false;
			this.dataGridView20.AllowUserToDeleteRows = false;
			this.dataGridView20.AllowUserToResizeRows = false;
			this.dataGridView20.BackgroundColor = System.Drawing.SystemColors.Window;
			this.dataGridView20.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView20.Location = new System.Drawing.Point(1526, 628);
			this.dataGridView20.MultiSelect = false;
			this.dataGridView20.Name = "dataGridView20";
			this.dataGridView20.RowHeadersVisible = false;
			this.dataGridView20.RowTemplate.Height = 23;
			this.dataGridView20.Size = new System.Drawing.Size(38, 28);
			this.dataGridView20.TabIndex = 102;
			this.dataGridView20.Visible = false;
			this.textBox2.Location = new System.Drawing.Point(15, 34);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(482, 25);
			this.textBox2.TabIndex = 103;
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label7.Location = new System.Drawing.Point(12, 9);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(77, 15);
			this.label7.TabIndex = 104;
			this.label7.Text = "▶ 기원문";
			this.panel4.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel4.Controls.Add(this.radioButton19);
			this.panel4.Controls.Add(this.radioButton18);
			this.panel4.Controls.Add(this.radioButton17);
			this.panel4.Location = new System.Drawing.Point(264, 562);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(199, 118);
			this.panel4.TabIndex = 105;
			this.panel4.Visible = false;
			this.radioButton19.AutoSize = true;
			this.radioButton19.Location = new System.Drawing.Point(10, 78);
			this.radioButton19.Name = "radioButton19";
			this.radioButton19.Size = new System.Drawing.Size(107, 23);
			this.radioButton19.TabIndex = 6;
			this.radioButton19.Text = "양면 등표 小";
			this.radioButton19.UseVisualStyleBackColor = true;
			this.radioButton19.CheckedChanged += new System.EventHandler(this.radioButton19_CheckedChanged);
			this.radioButton18.AutoSize = true;
			this.radioButton18.Location = new System.Drawing.Point(10, 44);
			this.radioButton18.Name = "radioButton18";
			this.radioButton18.Size = new System.Drawing.Size(107, 23);
			this.radioButton18.TabIndex = 5;
			this.radioButton18.Text = "양면 등표 中";
			this.radioButton18.UseVisualStyleBackColor = true;
			this.radioButton18.CheckedChanged += new System.EventHandler(this.radioButton18_CheckedChanged);
			this.radioButton17.AutoSize = true;
			this.radioButton17.Checked = true;
			this.radioButton17.Location = new System.Drawing.Point(10, 10);
			this.radioButton17.Name = "radioButton17";
			this.radioButton17.Size = new System.Drawing.Size(107, 23);
			this.radioButton17.TabIndex = 4;
			this.radioButton17.TabStop = true;
			this.radioButton17.Text = "양면 등표 大";
			this.radioButton17.UseVisualStyleBackColor = true;
			this.radioButton17.CheckedChanged += new System.EventHandler(this.radioButton17_CheckedChanged);
			this.panel5.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel5.Controls.Add(this.panel6);
			this.panel5.Controls.Add(this.label4);
			this.panel5.Controls.Add(this.radioButton22);
			this.panel5.Controls.Add(this.radioButton23);
			this.panel5.Controls.Add(this.radioButton24);
			this.panel5.Controls.Add(this.radioButton25);
			this.panel5.Controls.Add(this.label3);
			this.panel5.Location = new System.Drawing.Point(772, 400);
			this.panel5.Name = "panel5";
			this.panel5.Size = new System.Drawing.Size(260, 305);
			this.panel5.TabIndex = 106;
			this.panel5.Visible = false;
			this.panel6.Controls.Add(this.checkBox6);
			this.panel6.Controls.Add(this.radioButton20);
			this.panel6.Controls.Add(this.comboBox7);
			this.panel6.Controls.Add(this.radioButton21);
			this.panel6.Controls.Add(this.comboBox6);
			this.panel6.Controls.Add(this.comboBox4);
			this.panel6.Controls.Add(this.comboBox5);
			this.panel6.Location = new System.Drawing.Point(-1, 173);
			this.panel6.Name = "panel6";
			this.panel6.Size = new System.Drawing.Size(260, 131);
			this.panel6.TabIndex = 21;
			this.radioButton20.AutoSize = true;
			this.radioButton20.Checked = true;
			this.radioButton20.Location = new System.Drawing.Point(39, 11);
			this.radioButton20.Name = "radioButton20";
			this.radioButton20.Size = new System.Drawing.Size(83, 23);
			this.radioButton20.TabIndex = 15;
			this.radioButton20.TabStop = true;
			this.radioButton20.Text = "선택없이";
			this.radioButton20.UseVisualStyleBackColor = true;
			this.comboBox7.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox7.FormattingEnabled = true;
			this.comboBox7.Location = new System.Drawing.Point(94, 102);
			this.comboBox7.Name = "comboBox7";
			this.comboBox7.Size = new System.Drawing.Size(62, 23);
			this.comboBox7.TabIndex = 20;
			this.comboBox7.Visible = false;
			this.radioButton21.AutoSize = true;
			this.radioButton21.Location = new System.Drawing.Point(39, 37);
			this.radioButton21.Name = "radioButton21";
			this.radioButton21.Size = new System.Drawing.Size(55, 23);
			this.radioButton21.TabIndex = 16;
			this.radioButton21.Text = "선택";
			this.radioButton21.UseVisualStyleBackColor = true;
			this.radioButton21.CheckedChanged += new System.EventHandler(this.radioButton21_CheckedChanged);
			this.comboBox6.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox6.FormattingEnabled = true;
			this.comboBox6.Location = new System.Drawing.Point(94, 67);
			this.comboBox6.Name = "comboBox6";
			this.comboBox6.Size = new System.Drawing.Size(154, 23);
			this.comboBox6.TabIndex = 19;
			this.comboBox6.Visible = false;
			this.comboBox6.SelectedIndexChanged += new System.EventHandler(this.comboBox6_SelectedIndexChanged);
			this.comboBox4.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox4.FormattingEnabled = true;
			this.comboBox4.Location = new System.Drawing.Point(94, 38);
			this.comboBox4.Name = "comboBox4";
			this.comboBox4.Size = new System.Drawing.Size(60, 23);
			this.comboBox4.TabIndex = 17;
			this.comboBox4.Visible = false;
			this.comboBox4.SelectedIndexChanged += new System.EventHandler(this.comboBox4_SelectedIndexChanged);
			this.comboBox5.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox5.FormattingEnabled = true;
			this.comboBox5.Location = new System.Drawing.Point(160, 38);
			this.comboBox5.Name = "comboBox5";
			this.comboBox5.Size = new System.Drawing.Size(86, 23);
			this.comboBox5.TabIndex = 18;
			this.comboBox5.Visible = false;
			this.comboBox5.SelectedIndexChanged += new System.EventHandler(this.comboBox5_SelectedIndexChanged);
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(12, 155);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(175, 15);
			this.label4.TabIndex = 14;
			this.label4.Text = "▶ 신도 동참 행사 선택";
			this.radioButton22.AutoSize = true;
			this.radioButton22.Location = new System.Drawing.Point(38, 114);
			this.radioButton22.Name = "radioButton22";
			this.radioButton22.Size = new System.Drawing.Size(83, 23);
			this.radioButton22.TabIndex = 13;
			this.radioButton22.Text = "사업등표";
			this.radioButton22.UseVisualStyleBackColor = true;
			this.radioButton23.AutoSize = true;
			this.radioButton23.Location = new System.Drawing.Point(38, 90);
			this.radioButton23.Name = "radioButton23";
			this.radioButton23.Size = new System.Drawing.Size(83, 23);
			this.radioButton23.TabIndex = 12;
			this.radioButton23.Text = "차량등표";
			this.radioButton23.UseVisualStyleBackColor = true;
			this.radioButton24.AutoSize = true;
			this.radioButton24.Location = new System.Drawing.Point(38, 66);
			this.radioButton24.Name = "radioButton24";
			this.radioButton24.Size = new System.Drawing.Size(83, 23);
			this.radioButton24.TabIndex = 11;
			this.radioButton24.Text = "개인등표";
			this.radioButton24.UseVisualStyleBackColor = true;
			this.radioButton25.AutoSize = true;
			this.radioButton25.Checked = true;
			this.radioButton25.Location = new System.Drawing.Point(38, 42);
			this.radioButton25.Name = "radioButton25";
			this.radioButton25.Size = new System.Drawing.Size(83, 23);
			this.radioButton25.TabIndex = 10;
			this.radioButton25.TabStop = true;
			this.radioButton25.Text = "가족등표";
			this.radioButton25.UseVisualStyleBackColor = true;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(12, 14);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(99, 15);
			this.label3.TabIndex = 2;
			this.label3.Text = "▶ 선별 선택";
			this.panel7.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel7.Controls.Add(this.panel21);
			this.panel7.Controls.Add(this.label13);
			this.panel7.Controls.Add(this.radioButton33);
			this.panel7.Controls.Add(this.radioButton32);
			this.panel7.Controls.Add(this.radioButton31);
			this.panel7.Controls.Add(this.radioButton30);
			this.panel7.Controls.Add(this.radioButton29);
			this.panel7.Controls.Add(this.radioButton28);
			this.panel7.Controls.Add(this.radioButton27);
			this.panel7.Controls.Add(this.radioButton26);
			this.panel7.Location = new System.Drawing.Point(540, 218);
			this.panel7.Name = "panel7";
			this.panel7.Size = new System.Drawing.Size(199, 438);
			this.panel7.TabIndex = 107;
			this.panel7.Visible = false;
			this.panel21.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel21.Controls.Add(this.radioButton80);
			this.panel21.Controls.Add(this.radioButton81);
			this.panel21.Controls.Add(this.radioButton82);
			this.panel21.Location = new System.Drawing.Point(34, 324);
			this.panel21.Name = "panel21";
			this.panel21.Size = new System.Drawing.Size(140, 79);
			this.panel21.TabIndex = 137;
			this.radioButton80.AutoSize = true;
			this.radioButton80.Location = new System.Drawing.Point(3, 3);
			this.radioButton80.Name = "radioButton80";
			this.radioButton80.Size = new System.Drawing.Size(55, 23);
			this.radioButton80.TabIndex = 17;
			this.radioButton80.Text = "가로";
			this.radioButton80.UseVisualStyleBackColor = true;
			this.radioButton81.AutoSize = true;
			this.radioButton81.Checked = true;
			this.radioButton81.Location = new System.Drawing.Point(64, 3);
			this.radioButton81.Name = "radioButton81";
			this.radioButton81.Size = new System.Drawing.Size(55, 23);
			this.radioButton81.TabIndex = 16;
			this.radioButton81.TabStop = true;
			this.radioButton81.Text = "세로";
			this.radioButton81.UseVisualStyleBackColor = true;
			this.radioButton82.AutoSize = true;
			this.radioButton82.Location = new System.Drawing.Point(3, 32);
			this.radioButton82.Name = "radioButton82";
			this.radioButton82.Size = new System.Drawing.Size(55, 23);
			this.radioButton82.TabIndex = 13;
			this.radioButton82.Text = "개인";
			this.radioButton82.UseVisualStyleBackColor = true;
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label13.Location = new System.Drawing.Point(10, 302);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(169, 15);
			this.label13.TabIndex = 136;
			this.label13.Text = "▶ 영가 양면등표 양식";
			this.radioButton33.AutoSize = true;
			this.radioButton33.Location = new System.Drawing.Point(10, 248);
			this.radioButton33.Name = "radioButton33";
			this.radioButton33.Size = new System.Drawing.Size(135, 23);
			this.radioButton33.TabIndex = 11;
			this.radioButton33.Text = "영가 양면등표 小";
			this.radioButton33.UseVisualStyleBackColor = true;
			this.radioButton33.CheckedChanged += new System.EventHandler(this.radioButton33_CheckedChanged);
			this.radioButton32.AutoSize = true;
			this.radioButton32.Location = new System.Drawing.Point(10, 214);
			this.radioButton32.Name = "radioButton32";
			this.radioButton32.Size = new System.Drawing.Size(135, 23);
			this.radioButton32.TabIndex = 10;
			this.radioButton32.Text = "영가 양면등표 中";
			this.radioButton32.UseVisualStyleBackColor = true;
			this.radioButton32.CheckedChanged += new System.EventHandler(this.radioButton32_CheckedChanged);
			this.radioButton31.AutoSize = true;
			this.radioButton31.Location = new System.Drawing.Point(10, 180);
			this.radioButton31.Name = "radioButton31";
			this.radioButton31.Size = new System.Drawing.Size(135, 23);
			this.radioButton31.TabIndex = 9;
			this.radioButton31.Text = "영가 양면등표 大";
			this.radioButton31.UseVisualStyleBackColor = true;
			this.radioButton31.CheckedChanged += new System.EventHandler(this.radioButton31_CheckedChanged);
			this.radioButton30.AutoSize = true;
			this.radioButton30.Location = new System.Drawing.Point(10, 146);
			this.radioButton30.Name = "radioButton30";
			this.radioButton30.Size = new System.Drawing.Size(110, 23);
			this.radioButton30.TabIndex = 8;
			this.radioButton30.Text = "영가 B천혼문";
			this.radioButton30.UseVisualStyleBackColor = true;
			this.radioButton30.CheckedChanged += new System.EventHandler(this.radioButton30_CheckedChanged);
			this.radioButton29.AutoSize = true;
			this.radioButton29.Location = new System.Drawing.Point(10, 112);
			this.radioButton29.Name = "radioButton29";
			this.radioButton29.Size = new System.Drawing.Size(111, 23);
			this.radioButton29.TabIndex = 7;
			this.radioButton29.Text = "영가 A천혼문";
			this.radioButton29.UseVisualStyleBackColor = true;
			this.radioButton29.CheckedChanged += new System.EventHandler(this.radioButton29_CheckedChanged);
			this.radioButton28.AutoSize = true;
			this.radioButton28.Location = new System.Drawing.Point(10, 78);
			this.radioButton28.Name = "radioButton28";
			this.radioButton28.Size = new System.Drawing.Size(74, 23);
			this.radioButton28.TabIndex = 6;
			this.radioButton28.Text = "위패 小";
			this.radioButton28.UseVisualStyleBackColor = true;
			this.radioButton27.AutoSize = true;
			this.radioButton27.Location = new System.Drawing.Point(10, 44);
			this.radioButton27.Name = "radioButton27";
			this.radioButton27.Size = new System.Drawing.Size(74, 23);
			this.radioButton27.TabIndex = 5;
			this.radioButton27.Text = "위패 中";
			this.radioButton27.UseVisualStyleBackColor = true;
			this.radioButton26.AutoSize = true;
			this.radioButton26.Checked = true;
			this.radioButton26.Location = new System.Drawing.Point(10, 10);
			this.radioButton26.Name = "radioButton26";
			this.radioButton26.Size = new System.Drawing.Size(74, 23);
			this.radioButton26.TabIndex = 4;
			this.radioButton26.TabStop = true;
			this.radioButton26.Text = "위패 大";
			this.radioButton26.UseVisualStyleBackColor = true;
			this.panel8.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel8.Controls.Add(this.comboBox16);
			this.panel8.Controls.Add(this.comboBox10);
			this.panel8.Controls.Add(this.comboBox9);
			this.panel8.Controls.Add(this.comboBox8);
			this.panel8.Controls.Add(this.radioButton34);
			this.panel8.Controls.Add(this.radioButton35);
			this.panel8.Controls.Add(this.label5);
			this.panel8.Location = new System.Drawing.Point(458, 12);
			this.panel8.Name = "panel8";
			this.panel8.Size = new System.Drawing.Size(260, 166);
			this.panel8.TabIndex = 13;
			this.panel8.Visible = false;
			this.comboBox16.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox16.FormattingEnabled = true;
			this.comboBox16.Items.AddRange(new object[3] { "일반", "연등", "영가" });
			this.comboBox16.Location = new System.Drawing.Point(95, 68);
			this.comboBox16.Name = "comboBox16";
			this.comboBox16.Size = new System.Drawing.Size(60, 23);
			this.comboBox16.TabIndex = 21;
			this.comboBox16.Visible = false;
			this.comboBox16.SelectedIndexChanged += new System.EventHandler(this.comboBox16_SelectedIndexChanged);
			this.comboBox10.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox10.FormattingEnabled = true;
			this.comboBox10.Location = new System.Drawing.Point(95, 126);
			this.comboBox10.Name = "comboBox10";
			this.comboBox10.Size = new System.Drawing.Size(60, 23);
			this.comboBox10.TabIndex = 17;
			this.comboBox10.Visible = false;
			this.comboBox9.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox9.FormattingEnabled = true;
			this.comboBox9.Location = new System.Drawing.Point(95, 97);
			this.comboBox9.Name = "comboBox9";
			this.comboBox9.Size = new System.Drawing.Size(154, 23);
			this.comboBox9.TabIndex = 16;
			this.comboBox9.Visible = false;
			this.comboBox9.SelectedIndexChanged += new System.EventHandler(this.comboBox9_SelectedIndexChanged);
			this.comboBox8.Font = new System.Drawing.Font("굴림", 11f);
			this.comboBox8.FormattingEnabled = true;
			this.comboBox8.Location = new System.Drawing.Point(161, 68);
			this.comboBox8.Name = "comboBox8";
			this.comboBox8.Size = new System.Drawing.Size(60, 23);
			this.comboBox8.TabIndex = 15;
			this.comboBox8.Visible = false;
			this.comboBox8.SelectedIndexChanged += new System.EventHandler(this.comboBox8_SelectedIndexChanged);
			this.radioButton34.AutoSize = true;
			this.radioButton34.Location = new System.Drawing.Point(40, 71);
			this.radioButton34.Name = "radioButton34";
			this.radioButton34.Size = new System.Drawing.Size(55, 23);
			this.radioButton34.TabIndex = 10;
			this.radioButton34.Text = "선택";
			this.radioButton34.UseVisualStyleBackColor = true;
			this.radioButton34.CheckedChanged += new System.EventHandler(this.radioButton34_CheckedChanged);
			this.radioButton35.AutoSize = true;
			this.radioButton35.Checked = true;
			this.radioButton35.Location = new System.Drawing.Point(40, 42);
			this.radioButton35.Name = "radioButton35";
			this.radioButton35.Size = new System.Drawing.Size(83, 23);
			this.radioButton35.TabIndex = 9;
			this.radioButton35.TabStop = true;
			this.radioButton35.Text = "선택없이";
			this.radioButton35.UseVisualStyleBackColor = true;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(12, 14);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(184, 15);
			this.label5.TabIndex = 2;
			this.label5.Text = "▶ 영가 동참 행사 선택2";
			this.textBox1.Location = new System.Drawing.Point(15, 34);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(482, 25);
			this.textBox1.TabIndex = 2;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(12, 9);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(77, 15);
			this.label6.TabIndex = 17;
			this.label6.Text = "▶ 기도문";
			this.panel9.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel9.Controls.Add(this.checkBox3);
			this.panel9.Controls.Add(this.radioButton39);
			this.panel9.Controls.Add(this.radioButton38);
			this.panel9.Controls.Add(this.radioButton37);
			this.panel9.Controls.Add(this.radioButton36);
			this.panel9.Location = new System.Drawing.Point(264, 203);
			this.panel9.Name = "panel9";
			this.panel9.Size = new System.Drawing.Size(199, 241);
			this.panel9.TabIndex = 108;
			this.panel9.Visible = false;
			this.checkBox3.AutoSize = true;
			this.checkBox3.Location = new System.Drawing.Point(111, 10);
			this.checkBox3.Name = "checkBox3";
			this.checkBox3.Size = new System.Drawing.Size(50, 23);
			this.checkBox3.TabIndex = 14;
			this.checkBox3.Text = "2단";
			this.checkBox3.UseVisualStyleBackColor = true;
			this.radioButton39.AutoSize = true;
			this.radioButton39.Location = new System.Drawing.Point(10, 112);
			this.radioButton39.Name = "radioButton39";
			this.radioButton39.Size = new System.Drawing.Size(152, 23);
			this.radioButton39.TabIndex = 7;
			this.radioButton39.Text = "A4용지 스티카 라벨";
			this.radioButton39.UseVisualStyleBackColor = true;
			this.radioButton39.CheckedChanged += new System.EventHandler(this.radioButton39_CheckedChanged);
			this.radioButton38.AutoSize = true;
			this.radioButton38.Location = new System.Drawing.Point(10, 78);
			this.radioButton38.Name = "radioButton38";
			this.radioButton38.Size = new System.Drawing.Size(55, 23);
			this.radioButton38.TabIndex = 6;
			this.radioButton38.Text = "엽서";
			this.radioButton38.UseVisualStyleBackColor = true;
			this.radioButton38.CheckedChanged += new System.EventHandler(this.radioButton38_CheckedChanged);
			this.radioButton37.AutoSize = true;
			this.radioButton37.Location = new System.Drawing.Point(10, 44);
			this.radioButton37.Name = "radioButton37";
			this.radioButton37.Size = new System.Drawing.Size(97, 23);
			this.radioButton37.TabIndex = 5;
			this.radioButton37.Text = "받는사람만";
			this.radioButton37.UseVisualStyleBackColor = true;
			this.radioButton37.CheckedChanged += new System.EventHandler(this.radioButton37_CheckedChanged);
			this.radioButton36.AutoSize = true;
			this.radioButton36.Checked = true;
			this.radioButton36.Location = new System.Drawing.Point(10, 10);
			this.radioButton36.Name = "radioButton36";
			this.radioButton36.Size = new System.Drawing.Size(69, 23);
			this.radioButton36.TabIndex = 4;
			this.radioButton36.TabStop = true;
			this.radioButton36.Text = "백봉투";
			this.radioButton36.UseVisualStyleBackColor = true;
			this.radioButton36.CheckedChanged += new System.EventHandler(this.radioButton36_CheckedChanged);
			this.panel10.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel10.Controls.Add(this.panel11);
			this.panel10.Controls.Add(this.panel12);
			this.panel10.Controls.Add(this.label11);
			this.panel10.Controls.Add(this.label10);
			this.panel10.Location = new System.Drawing.Point(499, 219);
			this.panel10.Name = "panel10";
			this.panel10.Size = new System.Drawing.Size(175, 241);
			this.panel10.TabIndex = 109;
			this.panel10.Visible = false;
			this.panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel11.Controls.Add(this.radioButton52);
			this.panel11.Controls.Add(this.radioButton53);
			this.panel11.Controls.Add(this.radioButton54);
			this.panel11.Controls.Add(this.radioButton55);
			this.panel11.Controls.Add(this.radioButton56);
			this.panel11.Controls.Add(this.radioButton57);
			this.panel11.Controls.Add(this.radioButton46);
			this.panel11.Controls.Add(this.radioButton47);
			this.panel11.Controls.Add(this.radioButton48);
			this.panel11.Controls.Add(this.radioButton49);
			this.panel11.Controls.Add(this.radioButton50);
			this.panel11.Controls.Add(this.radioButton51);
			this.panel11.Controls.Add(this.radioButton45);
			this.panel11.Controls.Add(this.radioButton44);
			this.panel11.Controls.Add(this.radioButton43);
			this.panel11.Controls.Add(this.radioButton40);
			this.panel11.Controls.Add(this.radioButton41);
			this.panel11.Controls.Add(this.radioButton42);
			this.panel11.Location = new System.Drawing.Point(83, 32);
			this.panel11.Name = "panel11";
			this.panel11.Size = new System.Drawing.Size(68, 177);
			this.panel11.TabIndex = 17;
			this.radioButton52.AutoSize = true;
			this.radioButton52.Location = new System.Drawing.Point(37, 154);
			this.radioButton52.Name = "radioButton52";
			this.radioButton52.Size = new System.Drawing.Size(14, 13);
			this.radioButton52.TabIndex = 27;
			this.radioButton52.UseVisualStyleBackColor = true;
			this.radioButton53.AutoSize = true;
			this.radioButton53.Location = new System.Drawing.Point(37, 136);
			this.radioButton53.Name = "radioButton53";
			this.radioButton53.Size = new System.Drawing.Size(14, 13);
			this.radioButton53.TabIndex = 26;
			this.radioButton53.UseVisualStyleBackColor = true;
			this.radioButton54.AutoSize = true;
			this.radioButton54.Location = new System.Drawing.Point(37, 118);
			this.radioButton54.Name = "radioButton54";
			this.radioButton54.Size = new System.Drawing.Size(14, 13);
			this.radioButton54.TabIndex = 25;
			this.radioButton54.UseVisualStyleBackColor = true;
			this.radioButton55.AutoSize = true;
			this.radioButton55.Location = new System.Drawing.Point(17, 154);
			this.radioButton55.Name = "radioButton55";
			this.radioButton55.Size = new System.Drawing.Size(14, 13);
			this.radioButton55.TabIndex = 24;
			this.radioButton55.UseVisualStyleBackColor = true;
			this.radioButton56.AutoSize = true;
			this.radioButton56.Location = new System.Drawing.Point(17, 136);
			this.radioButton56.Name = "radioButton56";
			this.radioButton56.Size = new System.Drawing.Size(14, 13);
			this.radioButton56.TabIndex = 23;
			this.radioButton56.UseVisualStyleBackColor = true;
			this.radioButton57.AutoSize = true;
			this.radioButton57.Location = new System.Drawing.Point(17, 118);
			this.radioButton57.Name = "radioButton57";
			this.radioButton57.Size = new System.Drawing.Size(14, 13);
			this.radioButton57.TabIndex = 22;
			this.radioButton57.UseVisualStyleBackColor = true;
			this.radioButton46.AutoSize = true;
			this.radioButton46.Location = new System.Drawing.Point(37, 100);
			this.radioButton46.Name = "radioButton46";
			this.radioButton46.Size = new System.Drawing.Size(14, 13);
			this.radioButton46.TabIndex = 21;
			this.radioButton46.UseVisualStyleBackColor = true;
			this.radioButton47.AutoSize = true;
			this.radioButton47.Location = new System.Drawing.Point(37, 82);
			this.radioButton47.Name = "radioButton47";
			this.radioButton47.Size = new System.Drawing.Size(14, 13);
			this.radioButton47.TabIndex = 20;
			this.radioButton47.UseVisualStyleBackColor = true;
			this.radioButton48.AutoSize = true;
			this.radioButton48.Location = new System.Drawing.Point(37, 64);
			this.radioButton48.Name = "radioButton48";
			this.radioButton48.Size = new System.Drawing.Size(14, 13);
			this.radioButton48.TabIndex = 19;
			this.radioButton48.UseVisualStyleBackColor = true;
			this.radioButton49.AutoSize = true;
			this.radioButton49.Location = new System.Drawing.Point(17, 100);
			this.radioButton49.Name = "radioButton49";
			this.radioButton49.Size = new System.Drawing.Size(14, 13);
			this.radioButton49.TabIndex = 18;
			this.radioButton49.UseVisualStyleBackColor = true;
			this.radioButton50.AutoSize = true;
			this.radioButton50.Location = new System.Drawing.Point(17, 82);
			this.radioButton50.Name = "radioButton50";
			this.radioButton50.Size = new System.Drawing.Size(14, 13);
			this.radioButton50.TabIndex = 17;
			this.radioButton50.UseVisualStyleBackColor = true;
			this.radioButton51.AutoSize = true;
			this.radioButton51.Location = new System.Drawing.Point(17, 64);
			this.radioButton51.Name = "radioButton51";
			this.radioButton51.Size = new System.Drawing.Size(14, 13);
			this.radioButton51.TabIndex = 16;
			this.radioButton51.UseVisualStyleBackColor = true;
			this.radioButton45.AutoSize = true;
			this.radioButton45.Location = new System.Drawing.Point(37, 46);
			this.radioButton45.Name = "radioButton45";
			this.radioButton45.Size = new System.Drawing.Size(14, 13);
			this.radioButton45.TabIndex = 15;
			this.radioButton45.UseVisualStyleBackColor = true;
			this.radioButton44.AutoSize = true;
			this.radioButton44.Location = new System.Drawing.Point(37, 28);
			this.radioButton44.Name = "radioButton44";
			this.radioButton44.Size = new System.Drawing.Size(14, 13);
			this.radioButton44.TabIndex = 14;
			this.radioButton44.UseVisualStyleBackColor = true;
			this.radioButton43.AutoSize = true;
			this.radioButton43.Location = new System.Drawing.Point(37, 10);
			this.radioButton43.Name = "radioButton43";
			this.radioButton43.Size = new System.Drawing.Size(14, 13);
			this.radioButton43.TabIndex = 13;
			this.radioButton43.UseVisualStyleBackColor = true;
			this.radioButton40.AutoSize = true;
			this.radioButton40.Location = new System.Drawing.Point(17, 46);
			this.radioButton40.Name = "radioButton40";
			this.radioButton40.Size = new System.Drawing.Size(14, 13);
			this.radioButton40.TabIndex = 12;
			this.radioButton40.UseVisualStyleBackColor = true;
			this.radioButton41.AutoSize = true;
			this.radioButton41.Location = new System.Drawing.Point(17, 28);
			this.radioButton41.Name = "radioButton41";
			this.radioButton41.Size = new System.Drawing.Size(14, 13);
			this.radioButton41.TabIndex = 11;
			this.radioButton41.UseVisualStyleBackColor = true;
			this.radioButton42.AutoSize = true;
			this.radioButton42.Checked = true;
			this.radioButton42.Location = new System.Drawing.Point(17, 10);
			this.radioButton42.Name = "radioButton42";
			this.radioButton42.Size = new System.Drawing.Size(14, 13);
			this.radioButton42.TabIndex = 10;
			this.radioButton42.TabStop = true;
			this.radioButton42.UseVisualStyleBackColor = true;
			this.panel12.Controls.Add(this.radioButton58);
			this.panel12.Controls.Add(this.radioButton59);
			this.panel12.Controls.Add(this.radioButton60);
			this.panel12.Location = new System.Drawing.Point(6, 32);
			this.panel12.Name = "panel12";
			this.panel12.Size = new System.Drawing.Size(68, 88);
			this.panel12.TabIndex = 16;
			this.radioButton58.AutoSize = true;
			this.radioButton58.Location = new System.Drawing.Point(3, 58);
			this.radioButton58.Name = "radioButton58";
			this.radioButton58.Size = new System.Drawing.Size(57, 23);
			this.radioButton58.TabIndex = 12;
			this.radioButton58.Text = "18매";
			this.radioButton58.UseVisualStyleBackColor = true;
			this.radioButton59.AutoSize = true;
			this.radioButton59.Location = new System.Drawing.Point(3, 34);
			this.radioButton59.Name = "radioButton59";
			this.radioButton59.Size = new System.Drawing.Size(57, 23);
			this.radioButton59.TabIndex = 11;
			this.radioButton59.Text = "16매";
			this.radioButton59.UseVisualStyleBackColor = true;
			this.radioButton60.AutoSize = true;
			this.radioButton60.Checked = true;
			this.radioButton60.Location = new System.Drawing.Point(3, 10);
			this.radioButton60.Name = "radioButton60";
			this.radioButton60.Size = new System.Drawing.Size(57, 23);
			this.radioButton60.TabIndex = 10;
			this.radioButton60.TabStop = true;
			this.radioButton60.Text = "14매";
			this.radioButton60.UseVisualStyleBackColor = true;
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label11.Location = new System.Drawing.Point(80, 14);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(71, 15);
			this.label11.TabIndex = 15;
			this.label11.Text = "출력위치";
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(3, 14);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(71, 15);
			this.label10.TabIndex = 14;
			this.label10.Text = "라벨매수";
			this.panel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel13.Controls.Add(this.textBox3);
			this.panel13.Controls.Add(this.label9);
			this.panel13.Location = new System.Drawing.Point(10, 306);
			this.panel13.Name = "panel13";
			this.panel13.Size = new System.Drawing.Size(512, 78);
			this.panel13.TabIndex = 110;
			this.panel13.Visible = false;
			this.textBox3.Location = new System.Drawing.Point(15, 34);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(482, 25);
			this.textBox3.TabIndex = 19;
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label9.Location = new System.Drawing.Point(12, 9);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(249, 15);
			this.label9.TabIndex = 13;
			this.label9.Text = "우편봉투에 간단한 안내문구 넣기";
			this.panel14.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel14.Controls.Add(this.radioButton63);
			this.panel14.Controls.Add(this.radioButton62);
			this.panel14.Controls.Add(this.radioButton61);
			this.panel14.Location = new System.Drawing.Point(253, 12);
			this.panel14.Name = "panel14";
			this.panel14.Size = new System.Drawing.Size(199, 149);
			this.panel14.TabIndex = 111;
			this.panel14.Visible = false;
			this.radioButton63.AutoSize = true;
			this.radioButton63.Location = new System.Drawing.Point(10, 78);
			this.radioButton63.Name = "radioButton63";
			this.radioButton63.Size = new System.Drawing.Size(121, 23);
			this.radioButton63.TabIndex = 6;
			this.radioButton63.Text = "색인 小 인명부";
			this.radioButton63.UseVisualStyleBackColor = true;
			this.radioButton62.AutoSize = true;
			this.radioButton62.Location = new System.Drawing.Point(10, 44);
			this.radioButton62.Name = "radioButton62";
			this.radioButton62.Size = new System.Drawing.Size(164, 23);
			this.radioButton62.TabIndex = 5;
			this.radioButton62.Text = "전화/휴대전화 색인부";
			this.radioButton62.UseVisualStyleBackColor = true;
			this.radioButton62.CheckedChanged += new System.EventHandler(this.radioButton62_CheckedChanged);
			this.radioButton61.AutoSize = true;
			this.radioButton61.Checked = true;
			this.radioButton61.Location = new System.Drawing.Point(10, 10);
			this.radioButton61.Name = "radioButton61";
			this.radioButton61.Size = new System.Drawing.Size(97, 23);
			this.radioButton61.TabIndex = 4;
			this.radioButton61.TabStop = true;
			this.radioButton61.Text = "주소인명부";
			this.radioButton61.UseVisualStyleBackColor = true;
			this.radioButton61.CheckedChanged += new System.EventHandler(this.radioButton61_CheckedChanged);
			this.panel15.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel15.Controls.Add(this.radioButton64);
			this.panel15.Controls.Add(this.radioButton65);
			this.panel15.Controls.Add(this.label12);
			this.panel15.Location = new System.Drawing.Point(1323, 641);
			this.panel15.Name = "panel15";
			this.panel15.Size = new System.Drawing.Size(260, 166);
			this.panel15.TabIndex = 112;
			this.panel15.Visible = false;
			this.radioButton64.AutoSize = true;
			this.radioButton64.Location = new System.Drawing.Point(40, 71);
			this.radioButton64.Name = "radioButton64";
			this.radioButton64.Size = new System.Drawing.Size(138, 23);
			this.radioButton64.TabIndex = 10;
			this.radioButton64.Text = "3년단위 수납카드";
			this.radioButton64.UseVisualStyleBackColor = true;
			this.radioButton65.AutoSize = true;
			this.radioButton65.Checked = true;
			this.radioButton65.Location = new System.Drawing.Point(40, 42);
			this.radioButton65.Name = "radioButton65";
			this.radioButton65.Size = new System.Drawing.Size(138, 23);
			this.radioButton65.TabIndex = 9;
			this.radioButton65.TabStop = true;
			this.radioButton65.Text = "1년단위 수납카드";
			this.radioButton65.UseVisualStyleBackColor = true;
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label12.Location = new System.Drawing.Point(12, 14);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(225, 15);
			this.label12.TabIndex = 2;
			this.label12.Text = "▶ 회비수납카드(회원만) 인쇄";
			this.panel16.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel16.Controls.Add(this.panel31);
			this.panel16.Controls.Add(this.panel30);
			this.panel16.Controls.Add(this.panel24);
			this.panel16.Controls.Add(this.panel23);
			this.panel16.Controls.Add(this.panel29);
			this.panel16.Controls.Add(this.panel28);
			this.panel16.Controls.Add(this.panel22);
			this.panel16.Controls.Add(this.panel25);
			this.panel16.Controls.Add(this.panel27);
			this.panel16.Controls.Add(this.panel26);
			this.panel16.Controls.Add(this.panel13);
			this.panel16.Controls.Add(this.panel20);
			this.panel16.Controls.Add(this.panel19);
			this.panel16.Controls.Add(this.panel18);
			this.panel16.Controls.Add(this.panel17);
			this.panel16.Controls.Add(this.label8);
			this.panel16.Location = new System.Drawing.Point(734, 12);
			this.panel16.Name = "panel16";
			this.panel16.Size = new System.Drawing.Size(830, 550);
			this.panel16.TabIndex = 113;
			this.panel16.Paint += new System.Windows.Forms.PaintEventHandler(this.panel16_Paint);
			this.panel31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel31.Controls.Add(this.button8);
			this.panel31.Controls.Add(this.button5);
			this.panel31.Controls.Add(this.dataGridView7);
			this.panel31.Controls.Add(this.textBox11);
			this.panel31.Controls.Add(this.label32);
			this.panel31.Location = new System.Drawing.Point(442, 19);
			this.panel31.Name = "panel31";
			this.panel31.Size = new System.Drawing.Size(370, 424);
			this.panel31.TabIndex = 120;
			this.panel31.Visible = false;
			this.button8.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button8.FlatAppearance.BorderSize = 0;
			this.button8.ForeColor = System.Drawing.Color.Black;
			this.button8.Location = new System.Drawing.Point(272, 383);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(85, 36);
			this.button8.TabIndex = 23;
			this.button8.Text = "닫 기";
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.button8_Click);
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.FlatAppearance.BorderSize = 0;
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(186, 383);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(85, 36);
			this.button5.TabIndex = 22;
			this.button5.Text = "선 택";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.dataGridView7.AllowUserToAddRows = false;
			this.dataGridView7.AllowUserToDeleteRows = false;
			this.dataGridView7.AllowUserToResizeRows = false;
			this.dataGridView7.BackgroundColor = System.Drawing.Color.White;
			this.dataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView7.Location = new System.Drawing.Point(15, 41);
			this.dataGridView7.MultiSelect = false;
			this.dataGridView7.Name = "dataGridView7";
			this.dataGridView7.ReadOnly = true;
			this.dataGridView7.RowHeadersVisible = false;
			this.dataGridView7.RowTemplate.Height = 23;
			this.dataGridView7.Size = new System.Drawing.Size(340, 340);
			this.dataGridView7.TabIndex = 21;
			this.dataGridView7.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView7_CellMouseDoubleClick);
			this.textBox11.Location = new System.Drawing.Point(107, 11);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new System.Drawing.Size(120, 25);
			this.textBox11.TabIndex = 20;
			this.textBox11.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox11_KeyDown);
			this.label32.AutoSize = true;
			this.label32.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label32.Location = new System.Drawing.Point(12, 14);
			this.label32.Name = "label32";
			this.label32.Size = new System.Drawing.Size(93, 15);
			this.label32.TabIndex = 13;
			this.label32.Text = "▶ 주소찾기";
			this.panel30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel30.Controls.Add(this.button7);
			this.panel30.Controls.Add(this.textBox10);
			this.panel30.Controls.Add(this.comboBox12);
			this.panel30.Controls.Add(this.radioButton96);
			this.panel30.Controls.Add(this.radioButton97);
			this.panel30.Controls.Add(this.radioButton98);
			this.panel30.Controls.Add(this.label30);
			this.panel30.Controls.Add(this.label31);
			this.panel30.Location = new System.Drawing.Point(6, 397);
			this.panel30.Name = "panel30";
			this.panel30.Size = new System.Drawing.Size(810, 149);
			this.panel30.TabIndex = 119;
			this.panel30.Visible = false;
			this.button7.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button7.FlatAppearance.BorderSize = 0;
			this.button7.ForeColor = System.Drawing.Color.Black;
			this.button7.Location = new System.Drawing.Point(276, 68);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(80, 31);
			this.button7.TabIndex = 27;
			this.button7.Text = "찾 기";
			this.button7.UseVisualStyleBackColor = false;
			this.button7.Visible = false;
			this.button7.Click += new System.EventHandler(this.button7_Click);
			this.textBox10.Font = new System.Drawing.Font("굴림", 12f);
			this.textBox10.Location = new System.Drawing.Point(170, 41);
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new System.Drawing.Size(100, 26);
			this.textBox10.TabIndex = 26;
			this.textBox10.Visible = false;
			this.textBox10.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox10_KeyDown);
			this.comboBox12.Font = new System.Drawing.Font("굴림", 12f);
			this.comboBox12.FormattingEnabled = true;
			this.comboBox12.Items.AddRange(new object[17]
			{
				"강원", "경기", "경남", "경북", "광주", "대구", "대전", "부산", "서울", "세종",
				"울산", "인천", "전남", "전북", "제주", "충남", "충북"
			});
			this.comboBox12.Location = new System.Drawing.Point(170, 72);
			this.comboBox12.Name = "comboBox12";
			this.comboBox12.Size = new System.Drawing.Size(100, 24);
			this.comboBox12.TabIndex = 25;
			this.comboBox12.Visible = false;
			this.radioButton96.AutoSize = true;
			this.radioButton96.Location = new System.Drawing.Point(30, 106);
			this.radioButton96.Name = "radioButton96";
			this.radioButton96.Size = new System.Drawing.Size(96, 23);
			this.radioButton96.TabIndex = 24;
			this.radioButton96.Text = "동, 면 단위";
			this.radioButton96.UseVisualStyleBackColor = true;
			this.radioButton96.CheckedChanged += new System.EventHandler(this.radioButton96_CheckedChanged);
			this.radioButton97.AutoSize = true;
			this.radioButton97.Location = new System.Drawing.Point(30, 72);
			this.radioButton97.Name = "radioButton97";
			this.radioButton97.Size = new System.Drawing.Size(96, 23);
			this.radioButton97.TabIndex = 23;
			this.radioButton97.Text = "구, 군 단위";
			this.radioButton97.UseVisualStyleBackColor = true;
			this.radioButton97.CheckedChanged += new System.EventHandler(this.radioButton97_CheckedChanged);
			this.radioButton98.AutoSize = true;
			this.radioButton98.Checked = true;
			this.radioButton98.Location = new System.Drawing.Point(30, 38);
			this.radioButton98.Name = "radioButton98";
			this.radioButton98.Size = new System.Drawing.Size(124, 23);
			this.radioButton98.TabIndex = 22;
			this.radioButton98.TabStop = true;
			this.radioButton98.Text = "도, 광역시 단위";
			this.radioButton98.UseVisualStyleBackColor = true;
			this.radioButton98.CheckedChanged += new System.EventHandler(this.radioButton98_CheckedChanged);
			this.label30.AutoSize = true;
			this.label30.Font = new System.Drawing.Font("굴림", 9f);
			this.label30.Location = new System.Drawing.Point(167, 104);
			this.label30.Name = "label30";
			this.label30.Size = new System.Drawing.Size(165, 12);
			this.label30.TabIndex = 21;
			this.label30.Text = "선택된 도, 시, 군, 동, 면 입력";
			this.label31.AutoSize = true;
			this.label31.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label31.Location = new System.Drawing.Point(10, 10);
			this.label31.Name = "label31";
			this.label31.Size = new System.Drawing.Size(147, 15);
			this.label31.TabIndex = 4;
			this.label31.Text = "▶ 지역순 범위설정";
			this.panel24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel24.Controls.Add(this.radioButton83);
			this.panel24.Controls.Add(this.radioButton84);
			this.panel24.Controls.Add(this.radioButton85);
			this.panel24.Controls.Add(this.radioButton86);
			this.panel24.Controls.Add(this.numericUpDown3);
			this.panel24.Controls.Add(this.numericUpDown4);
			this.panel24.Controls.Add(this.label18);
			this.panel24.Controls.Add(this.label20);
			this.panel24.Controls.Add(this.label21);
			this.panel24.Location = new System.Drawing.Point(663, 209);
			this.panel24.Name = "panel24";
			this.panel24.Size = new System.Drawing.Size(810, 149);
			this.panel24.TabIndex = 115;
			this.panel24.Visible = false;
			this.radioButton83.AutoSize = true;
			this.radioButton83.Location = new System.Drawing.Point(431, 112);
			this.radioButton83.Name = "radioButton83";
			this.radioButton83.Size = new System.Drawing.Size(69, 23);
			this.radioButton83.TabIndex = 18;
			this.radioButton83.Text = "나이순";
			this.radioButton83.UseVisualStyleBackColor = true;
			this.radioButton84.AutoSize = true;
			this.radioButton84.Location = new System.Drawing.Point(431, 78);
			this.radioButton84.Name = "radioButton84";
			this.radioButton84.Size = new System.Drawing.Size(69, 23);
			this.radioButton84.TabIndex = 17;
			this.radioButton84.Text = "성명순";
			this.radioButton84.UseVisualStyleBackColor = true;
			this.radioButton85.AutoSize = true;
			this.radioButton85.Location = new System.Drawing.Point(431, 44);
			this.radioButton85.Name = "radioButton85";
			this.radioButton85.Size = new System.Drawing.Size(97, 23);
			this.radioButton85.TabIndex = 16;
			this.radioButton85.Text = "축원번호순";
			this.radioButton85.UseVisualStyleBackColor = true;
			this.radioButton86.AutoSize = true;
			this.radioButton86.Checked = true;
			this.radioButton86.Location = new System.Drawing.Point(431, 10);
			this.radioButton86.Name = "radioButton86";
			this.radioButton86.Size = new System.Drawing.Size(69, 23);
			this.radioButton86.TabIndex = 15;
			this.radioButton86.TabStop = true;
			this.radioButton86.Text = "지역순";
			this.radioButton86.UseVisualStyleBackColor = true;
			this.numericUpDown3.Location = new System.Drawing.Point(200, 72);
			this.numericUpDown3.Maximum = new decimal(new int[4] { 150, 0, 0, 0 });
			this.numericUpDown3.Name = "numericUpDown3";
			this.numericUpDown3.Size = new System.Drawing.Size(100, 25);
			this.numericUpDown3.TabIndex = 6;
			this.numericUpDown3.Value = new decimal(new int[4] { 99, 0, 0, 0 });
			this.numericUpDown4.Location = new System.Drawing.Point(30, 72);
			this.numericUpDown4.Maximum = new decimal(new int[4] { 150, 0, 0, 0 });
			this.numericUpDown4.Name = "numericUpDown4";
			this.numericUpDown4.Size = new System.Drawing.Size(100, 25);
			this.numericUpDown4.TabIndex = 5;
			this.label18.AutoSize = true;
			this.label18.Location = new System.Drawing.Point(300, 75);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(117, 19);
			this.label18.TabIndex = 8;
			this.label18.Text = "歲인 사람만 인쇄";
			this.label20.AutoSize = true;
			this.label20.Location = new System.Drawing.Point(130, 75);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(56, 19);
			this.label20.TabIndex = 7;
			this.label20.Text = "歲 에서";
			this.label21.AutoSize = true;
			this.label21.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label21.Location = new System.Drawing.Point(10, 10);
			this.label21.Name = "label21";
			this.label21.Size = new System.Drawing.Size(131, 15);
			this.label21.TabIndex = 4;
			this.label21.Text = "▶ 나이 범위설정";
			this.panel23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel23.Controls.Add(this.label17);
			this.panel23.Controls.Add(this.textBox5);
			this.panel23.Controls.Add(this.label19);
			this.panel23.Location = new System.Drawing.Point(694, 156);
			this.panel23.Name = "panel23";
			this.panel23.Size = new System.Drawing.Size(810, 149);
			this.panel23.TabIndex = 114;
			this.panel23.Visible = false;
			this.label17.AutoSize = true;
			this.label17.Location = new System.Drawing.Point(132, 75);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(111, 19);
			this.label17.TabIndex = 21;
			this.label17.Text = "씨 성(性)만 인쇄";
			this.textBox5.Location = new System.Drawing.Point(30, 72);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(100, 25);
			this.textBox5.TabIndex = 20;
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label19.Location = new System.Drawing.Point(10, 10);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(183, 15);
			this.label19.TabIndex = 4;
			this.label19.Text = "▶ 대주 성(性) 범위설정";
			this.panel29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel29.Controls.Add(this.radioButton92);
			this.panel29.Controls.Add(this.radioButton93);
			this.panel29.Controls.Add(this.radioButton94);
			this.panel29.Controls.Add(this.radioButton95);
			this.panel29.Controls.Add(this.textBox9);
			this.panel29.Controls.Add(this.textBox8);
			this.panel29.Controls.Add(this.textBox7);
			this.panel29.Controls.Add(this.label29);
			this.panel29.Controls.Add(this.label27);
			this.panel29.Controls.Add(this.label26);
			this.panel29.Controls.Add(this.label28);
			this.panel29.Location = new System.Drawing.Point(531, 446);
			this.panel29.Name = "panel29";
			this.panel29.Size = new System.Drawing.Size(810, 149);
			this.panel29.TabIndex = 118;
			this.panel29.Visible = false;
			this.radioButton92.AutoSize = true;
			this.radioButton92.Location = new System.Drawing.Point(431, 112);
			this.radioButton92.Name = "radioButton92";
			this.radioButton92.Size = new System.Drawing.Size(97, 23);
			this.radioButton92.TabIndex = 30;
			this.radioButton92.Text = "제사날짜순";
			this.radioButton92.UseVisualStyleBackColor = true;
			this.radioButton93.AutoSize = true;
			this.radioButton93.Location = new System.Drawing.Point(431, 78);
			this.radioButton93.Name = "radioButton93";
			this.radioButton93.Size = new System.Drawing.Size(69, 23);
			this.radioButton93.TabIndex = 29;
			this.radioButton93.Text = "성명순";
			this.radioButton93.UseVisualStyleBackColor = true;
			this.radioButton94.AutoSize = true;
			this.radioButton94.Location = new System.Drawing.Point(431, 44);
			this.radioButton94.Name = "radioButton94";
			this.radioButton94.Size = new System.Drawing.Size(97, 23);
			this.radioButton94.TabIndex = 28;
			this.radioButton94.Text = "축원번호순";
			this.radioButton94.UseVisualStyleBackColor = true;
			this.radioButton95.AutoSize = true;
			this.radioButton95.Checked = true;
			this.radioButton95.Location = new System.Drawing.Point(431, 10);
			this.radioButton95.Name = "radioButton95";
			this.radioButton95.Size = new System.Drawing.Size(69, 23);
			this.radioButton95.TabIndex = 27;
			this.radioButton95.TabStop = true;
			this.radioButton95.Text = "지역순";
			this.radioButton95.UseVisualStyleBackColor = true;
			this.textBox9.Location = new System.Drawing.Point(181, 72);
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new System.Drawing.Size(50, 25);
			this.textBox9.TabIndex = 23;
			this.textBox8.Location = new System.Drawing.Point(86, 72);
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new System.Drawing.Size(50, 25);
			this.textBox8.TabIndex = 22;
			this.textBox7.Location = new System.Drawing.Point(30, 72);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new System.Drawing.Size(50, 25);
			this.textBox7.TabIndex = 21;
			this.label29.AutoSize = true;
			this.label29.Location = new System.Drawing.Point(65, 108);
			this.label29.Name = "label29";
			this.label29.Size = new System.Drawing.Size(225, 19);
			this.label29.TabIndex = 26;
			this.label29.Text = "인쇄를 원하는 제사날짜 범위 지정";
			this.label27.AutoSize = true;
			this.label27.Location = new System.Drawing.Point(230, 75);
			this.label27.Name = "label27";
			this.label27.Size = new System.Drawing.Size(150, 19);
			this.label27.TabIndex = 25;
			this.label27.Text = "일 까지인 영가만 출력";
			this.label26.AutoSize = true;
			this.label26.Location = new System.Drawing.Point(135, 75);
			this.label26.Name = "label26";
			this.label26.Size = new System.Drawing.Size(37, 19);
			this.label26.TabIndex = 24;
			this.label26.Text = "부터";
			this.label28.AutoSize = true;
			this.label28.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label28.Location = new System.Drawing.Point(10, 10);
			this.label28.Name = "label28";
			this.label28.Size = new System.Drawing.Size(163, 15);
			this.label28.TabIndex = 4;
			this.label28.Text = "▶ 제사날짜 범위설정";
			this.panel28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel28.Controls.Add(this.label24);
			this.panel28.Controls.Add(this.textBox6);
			this.panel28.Controls.Add(this.label25);
			this.panel28.Location = new System.Drawing.Point(588, 385);
			this.panel28.Name = "panel28";
			this.panel28.Size = new System.Drawing.Size(810, 149);
			this.panel28.TabIndex = 117;
			this.panel28.Visible = false;
			this.label24.AutoSize = true;
			this.label24.Location = new System.Drawing.Point(132, 75);
			this.label24.Name = "label24";
			this.label24.Size = new System.Drawing.Size(111, 19);
			this.label24.TabIndex = 21;
			this.label24.Text = "씨 성(性)만 인쇄";
			this.textBox6.Location = new System.Drawing.Point(30, 72);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new System.Drawing.Size(100, 25);
			this.textBox6.TabIndex = 20;
			this.label25.AutoSize = true;
			this.label25.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label25.Location = new System.Drawing.Point(10, 10);
			this.label25.Name = "label25";
			this.label25.Size = new System.Drawing.Size(183, 15);
			this.label25.TabIndex = 4;
			this.label25.Text = "▶ 복위 성(性) 범위설정";
			this.panel22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel22.Controls.Add(this.numericUpDown2);
			this.panel22.Controls.Add(this.numericUpDown1);
			this.panel22.Controls.Add(this.label16);
			this.panel22.Controls.Add(this.label15);
			this.panel22.Controls.Add(this.label14);
			this.panel22.Location = new System.Drawing.Point(713, 54);
			this.panel22.Name = "panel22";
			this.panel22.Size = new System.Drawing.Size(810, 149);
			this.panel22.TabIndex = 113;
			this.panel22.Visible = false;
			this.numericUpDown2.Location = new System.Drawing.Point(200, 72);
			this.numericUpDown2.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
			this.numericUpDown2.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numericUpDown2.Name = "numericUpDown2";
			this.numericUpDown2.Size = new System.Drawing.Size(100, 25);
			this.numericUpDown2.TabIndex = 6;
			this.numericUpDown2.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numericUpDown1.Location = new System.Drawing.Point(30, 72);
			this.numericUpDown1.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
			this.numericUpDown1.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numericUpDown1.Name = "numericUpDown1";
			this.numericUpDown1.Size = new System.Drawing.Size(100, 25);
			this.numericUpDown1.TabIndex = 5;
			this.numericUpDown1.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.label16.AutoSize = true;
			this.label16.Location = new System.Drawing.Point(300, 75);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(150, 19);
			this.label16.TabIndex = 8;
			this.label16.Text = "번 사이인 축원만 인쇄";
			this.label15.AutoSize = true;
			this.label15.Location = new System.Drawing.Point(130, 75);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(56, 19);
			this.label15.TabIndex = 7;
			this.label15.Text = "번 에서";
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label14.Location = new System.Drawing.Point(10, 10);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(163, 15);
			this.label14.TabIndex = 4;
			this.label14.Text = "▶ 축원번호 범위설정";
			this.panel25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel25.Controls.Add(this.comboBox11);
			this.panel25.Controls.Add(this.radioButton87);
			this.panel25.Controls.Add(this.radioButton88);
			this.panel25.Controls.Add(this.radioButton89);
			this.panel25.Controls.Add(this.label22);
			this.panel25.Controls.Add(this.label23);
			this.panel25.Location = new System.Drawing.Point(629, 288);
			this.panel25.Name = "panel25";
			this.panel25.Size = new System.Drawing.Size(810, 149);
			this.panel25.TabIndex = 116;
			this.panel25.Visible = false;
			this.comboBox11.FormattingEnabled = true;
			this.comboBox11.Items.AddRange(new object[4] { "사,유,축", "신,자,진", "해,묘,미", "인,오,술" });
			this.comboBox11.Location = new System.Drawing.Point(30, 72);
			this.comboBox11.Name = "comboBox11";
			this.comboBox11.Size = new System.Drawing.Size(100, 25);
			this.comboBox11.TabIndex = 25;
			this.radioButton87.AutoSize = true;
			this.radioButton87.Location = new System.Drawing.Point(186, 106);
			this.radioButton87.Name = "radioButton87";
			this.radioButton87.Size = new System.Drawing.Size(69, 23);
			this.radioButton87.TabIndex = 24;
			this.radioButton87.Text = "성명순";
			this.radioButton87.UseVisualStyleBackColor = true;
			this.radioButton88.AutoSize = true;
			this.radioButton88.Location = new System.Drawing.Point(186, 72);
			this.radioButton88.Name = "radioButton88";
			this.radioButton88.Size = new System.Drawing.Size(97, 23);
			this.radioButton88.TabIndex = 23;
			this.radioButton88.Text = "축원번호순";
			this.radioButton88.UseVisualStyleBackColor = true;
			this.radioButton89.AutoSize = true;
			this.radioButton89.Checked = true;
			this.radioButton89.Location = new System.Drawing.Point(186, 38);
			this.radioButton89.Name = "radioButton89";
			this.radioButton89.Size = new System.Drawing.Size(69, 23);
			this.radioButton89.TabIndex = 22;
			this.radioButton89.TabStop = true;
			this.radioButton89.Text = "지역순";
			this.radioButton89.UseVisualStyleBackColor = true;
			this.label22.AutoSize = true;
			this.label22.Font = new System.Drawing.Font("굴림", 9f);
			this.label22.Location = new System.Drawing.Point(30, 103);
			this.label22.Name = "label22";
			this.label22.Size = new System.Drawing.Size(109, 12);
			this.label22.TabIndex = 21;
			this.label22.Text = "해당되는 삼재 선택";
			this.label23.AutoSize = true;
			this.label23.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label23.Location = new System.Drawing.Point(10, 10);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(163, 15);
			this.label23.TabIndex = 4;
			this.label23.Text = "▶ 삼재신도 범위설정";
			this.panel27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel27.Controls.Add(this.label7);
			this.panel27.Controls.Add(this.textBox2);
			this.panel27.Location = new System.Drawing.Point(10, 508);
			this.panel27.Name = "panel27";
			this.panel27.Size = new System.Drawing.Size(512, 78);
			this.panel27.TabIndex = 115;
			this.panel27.Visible = false;
			this.panel26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel26.Controls.Add(this.label6);
			this.panel26.Controls.Add(this.textBox1);
			this.panel26.Location = new System.Drawing.Point(10, 468);
			this.panel26.Name = "panel26";
			this.panel26.Size = new System.Drawing.Size(512, 78);
			this.panel26.TabIndex = 114;
			this.panel26.Visible = false;
			this.panel20.Controls.Add(this.radioButton79);
			this.panel20.Controls.Add(this.radioButton78);
			this.panel20.Controls.Add(this.radioButton77);
			this.panel20.Location = new System.Drawing.Point(206, 146);
			this.panel20.Name = "panel20";
			this.panel20.Size = new System.Drawing.Size(187, 125);
			this.panel20.TabIndex = 7;
			this.radioButton79.AutoSize = true;
			this.radioButton79.Location = new System.Drawing.Point(10, 78);
			this.radioButton79.Name = "radioButton79";
			this.radioButton79.Size = new System.Drawing.Size(169, 23);
			this.radioButton79.TabIndex = 17;
			this.radioButton79.Text = "신도/비신도 모두 인쇄";
			this.radioButton79.UseVisualStyleBackColor = true;
			this.radioButton78.AutoSize = true;
			this.radioButton78.Location = new System.Drawing.Point(10, 44);
			this.radioButton78.Name = "radioButton78";
			this.radioButton78.Size = new System.Drawing.Size(121, 23);
			this.radioButton78.TabIndex = 16;
			this.radioButton78.Text = "비 신도만 인쇄";
			this.radioButton78.UseVisualStyleBackColor = true;
			this.radioButton77.AutoSize = true;
			this.radioButton77.Checked = true;
			this.radioButton77.Location = new System.Drawing.Point(10, 10);
			this.radioButton77.Name = "radioButton77";
			this.radioButton77.Size = new System.Drawing.Size(102, 23);
			this.radioButton77.TabIndex = 13;
			this.radioButton77.TabStop = true;
			this.radioButton77.Text = "신도만 인쇄";
			this.radioButton77.UseVisualStyleBackColor = true;
			this.panel19.Controls.Add(this.radioButton76);
			this.panel19.Controls.Add(this.radioButton75);
			this.panel19.Controls.Add(this.radioButton74);
			this.panel19.Location = new System.Drawing.Point(206, 44);
			this.panel19.Name = "panel19";
			this.panel19.Size = new System.Drawing.Size(187, 103);
			this.panel19.TabIndex = 6;
			this.radioButton76.AutoSize = true;
			this.radioButton76.Location = new System.Drawing.Point(10, 78);
			this.radioButton76.Name = "radioButton76";
			this.radioButton76.Size = new System.Drawing.Size(130, 23);
			this.radioButton76.TabIndex = 14;
			this.radioButton76.Text = "주소불명 체크만";
			this.radioButton76.UseVisualStyleBackColor = true;
			this.radioButton75.AutoSize = true;
			this.radioButton75.Location = new System.Drawing.Point(10, 44);
			this.radioButton75.Name = "radioButton75";
			this.radioButton75.Size = new System.Drawing.Size(116, 23);
			this.radioButton75.TabIndex = 13;
			this.radioButton75.Text = "주소불명 제외";
			this.radioButton75.UseVisualStyleBackColor = true;
			this.radioButton74.AutoSize = true;
			this.radioButton74.Checked = true;
			this.radioButton74.Location = new System.Drawing.Point(10, 10);
			this.radioButton74.Name = "radioButton74";
			this.radioButton74.Size = new System.Drawing.Size(116, 23);
			this.radioButton74.TabIndex = 12;
			this.radioButton74.TabStop = true;
			this.radioButton74.Text = "주소불명 포함";
			this.radioButton74.UseVisualStyleBackColor = true;
			this.panel18.Controls.Add(this.radioButton91);
			this.panel18.Controls.Add(this.radioButton90);
			this.panel18.Controls.Add(this.radioButton73);
			this.panel18.Controls.Add(this.radioButton72);
			this.panel18.Controls.Add(this.radioButton71);
			this.panel18.Controls.Add(this.radioButton70);
			this.panel18.Controls.Add(this.radioButton69);
			this.panel18.Controls.Add(this.radioButton68);
			this.panel18.Location = new System.Drawing.Point(13, 44);
			this.panel18.Name = "panel18";
			this.panel18.Size = new System.Drawing.Size(187, 227);
			this.panel18.TabIndex = 5;
			this.radioButton91.AutoSize = true;
			this.radioButton91.Location = new System.Drawing.Point(117, 132);
			this.radioButton91.Name = "radioButton91";
			this.radioButton91.Size = new System.Drawing.Size(102, 23);
			this.radioButton91.TabIndex = 18;
			this.radioButton91.Text = "제사 날짜순";
			this.radioButton91.UseVisualStyleBackColor = true;
			this.radioButton91.Visible = false;
			this.radioButton91.CheckedChanged += new System.EventHandler(this.radioButton91_CheckedChanged);
			this.radioButton90.AutoSize = true;
			this.radioButton90.Location = new System.Drawing.Point(106, 103);
			this.radioButton90.Name = "radioButton90";
			this.radioButton90.Size = new System.Drawing.Size(124, 23);
			this.radioButton90.TabIndex = 17;
			this.radioButton90.Text = "복위 성(性)씨별";
			this.radioButton90.UseVisualStyleBackColor = true;
			this.radioButton90.Visible = false;
			this.radioButton90.CheckedChanged += new System.EventHandler(this.radioButton90_CheckedChanged);
			this.radioButton73.AutoSize = true;
			this.radioButton73.Location = new System.Drawing.Point(10, 180);
			this.radioButton73.Name = "radioButton73";
			this.radioButton73.Size = new System.Drawing.Size(130, 23);
			this.radioButton73.TabIndex = 16;
			this.radioButton73.Text = "불명있는 신도만";
			this.radioButton73.UseVisualStyleBackColor = true;
			this.radioButton73.CheckedChanged += new System.EventHandler(this.radioButton73_CheckedChanged);
			this.radioButton72.AutoSize = true;
			this.radioButton72.Location = new System.Drawing.Point(10, 146);
			this.radioButton72.Name = "radioButton72";
			this.radioButton72.Size = new System.Drawing.Size(97, 23);
			this.radioButton72.TabIndex = 15;
			this.radioButton72.Text = "삼재신도만";
			this.radioButton72.UseVisualStyleBackColor = true;
			this.radioButton72.CheckedChanged += new System.EventHandler(this.radioButton72_CheckedChanged);
			this.radioButton71.AutoSize = true;
			this.radioButton71.Location = new System.Drawing.Point(10, 112);
			this.radioButton71.Name = "radioButton71";
			this.radioButton71.Size = new System.Drawing.Size(69, 23);
			this.radioButton71.TabIndex = 14;
			this.radioButton71.Text = "나이별";
			this.radioButton71.UseVisualStyleBackColor = true;
			this.radioButton71.CheckedChanged += new System.EventHandler(this.radioButton71_CheckedChanged);
			this.radioButton70.AutoSize = true;
			this.radioButton70.Location = new System.Drawing.Point(10, 78);
			this.radioButton70.Name = "radioButton70";
			this.radioButton70.Size = new System.Drawing.Size(124, 23);
			this.radioButton70.TabIndex = 13;
			this.radioButton70.Text = "대주 성(性)씨별";
			this.radioButton70.UseVisualStyleBackColor = true;
			this.radioButton70.CheckedChanged += new System.EventHandler(this.radioButton70_CheckedChanged);
			this.radioButton69.AutoSize = true;
			this.radioButton69.Location = new System.Drawing.Point(10, 44);
			this.radioButton69.Name = "radioButton69";
			this.radioButton69.Size = new System.Drawing.Size(97, 23);
			this.radioButton69.TabIndex = 12;
			this.radioButton69.Text = "축원번호순";
			this.radioButton69.UseVisualStyleBackColor = true;
			this.radioButton69.CheckedChanged += new System.EventHandler(this.radioButton69_CheckedChanged);
			this.radioButton68.AutoSize = true;
			this.radioButton68.Checked = true;
			this.radioButton68.Location = new System.Drawing.Point(10, 10);
			this.radioButton68.Name = "radioButton68";
			this.radioButton68.Size = new System.Drawing.Size(69, 23);
			this.radioButton68.TabIndex = 11;
			this.radioButton68.TabStop = true;
			this.radioButton68.Text = "지역순";
			this.radioButton68.UseVisualStyleBackColor = true;
			this.radioButton68.CheckedChanged += new System.EventHandler(this.radioButton68_CheckedChanged);
			this.panel17.Controls.Add(this.radioButton67);
			this.panel17.Controls.Add(this.radioButton66);
			this.panel17.Location = new System.Drawing.Point(109, 0);
			this.panel17.Name = "panel17";
			this.panel17.Size = new System.Drawing.Size(218, 38);
			this.panel17.TabIndex = 4;
			this.radioButton67.AutoSize = true;
			this.radioButton67.Location = new System.Drawing.Point(97, 10);
			this.radioButton67.Name = "radioButton67";
			this.radioButton67.Size = new System.Drawing.Size(116, 23);
			this.radioButton67.TabIndex = 11;
			this.radioButton67.Text = "인쇄범위 설정";
			this.radioButton67.UseVisualStyleBackColor = true;
			this.radioButton67.CheckedChanged += new System.EventHandler(this.radioButton67_CheckedChanged);
			this.radioButton66.AutoSize = true;
			this.radioButton66.Checked = true;
			this.radioButton66.Location = new System.Drawing.Point(10, 10);
			this.radioButton66.Name = "radioButton66";
			this.radioButton66.Size = new System.Drawing.Size(83, 23);
			this.radioButton66.TabIndex = 10;
			this.radioButton66.TabStop = true;
			this.radioButton66.Text = "전체인쇄";
			this.radioButton66.UseVisualStyleBackColor = true;
			this.radioButton66.CheckedChanged += new System.EventHandler(this.radioButton66_CheckedChanged);
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label8.Location = new System.Drawing.Point(10, 10);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(93, 15);
			this.label8.TabIndex = 3;
			this.label8.Text = "▶ 정렬방식";
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1576, 720);
			base.Controls.Add(this.panel5);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.dataGridView20);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.panel7);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.panel16);
			base.Controls.Add(this.panel15);
			base.Controls.Add(this.panel14);
			base.Controls.Add(this.panel9);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.panel10);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel8);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.Name = "Prt_Ch2";
			base.Load += new System.EventHandler(this.Prt_Ch2_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView20).EndInit();
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			this.panel5.ResumeLayout(false);
			this.panel5.PerformLayout();
			this.panel6.ResumeLayout(false);
			this.panel6.PerformLayout();
			this.panel7.ResumeLayout(false);
			this.panel7.PerformLayout();
			this.panel21.ResumeLayout(false);
			this.panel21.PerformLayout();
			this.panel8.ResumeLayout(false);
			this.panel8.PerformLayout();
			this.panel9.ResumeLayout(false);
			this.panel9.PerformLayout();
			this.panel10.ResumeLayout(false);
			this.panel10.PerformLayout();
			this.panel11.ResumeLayout(false);
			this.panel11.PerformLayout();
			this.panel12.ResumeLayout(false);
			this.panel12.PerformLayout();
			this.panel13.ResumeLayout(false);
			this.panel13.PerformLayout();
			this.panel14.ResumeLayout(false);
			this.panel14.PerformLayout();
			this.panel15.ResumeLayout(false);
			this.panel15.PerformLayout();
			this.panel16.ResumeLayout(false);
			this.panel16.PerformLayout();
			this.panel31.ResumeLayout(false);
			this.panel31.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView7).EndInit();
			this.panel30.ResumeLayout(false);
			this.panel30.PerformLayout();
			this.panel24.ResumeLayout(false);
			this.panel24.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown3).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown4).EndInit();
			this.panel23.ResumeLayout(false);
			this.panel23.PerformLayout();
			this.panel29.ResumeLayout(false);
			this.panel29.PerformLayout();
			this.panel28.ResumeLayout(false);
			this.panel28.PerformLayout();
			this.panel22.ResumeLayout(false);
			this.panel22.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
			this.panel25.ResumeLayout(false);
			this.panel25.PerformLayout();
			this.panel27.ResumeLayout(false);
			this.panel27.PerformLayout();
			this.panel26.ResumeLayout(false);
			this.panel26.PerformLayout();
			this.panel20.ResumeLayout(false);
			this.panel20.PerformLayout();
			this.panel19.ResumeLayout(false);
			this.panel19.PerformLayout();
			this.panel18.ResumeLayout(false);
			this.panel18.PerformLayout();
			this.panel17.ResumeLayout(false);
			this.panel17.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
