using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class Prt_Hp1 : PRT_Class
	{
		private Main main = new Main();

		private Hpf hpf = new Hpf();

		private DBControls dbc = new DBControls();

		public static DataSet ds;

		private DataTable dt;

		private MySqlDataReader dr;

		private MySqlDataReader dr2;

		private MySqlDataReader dr3;

		private DataView dv;

		private ReportDocument rd = new ReportDocument();

		private string filePath = Application.StartupPath;

		private string sorttext = "";

		private ParameterFieldDefinitions crParameterFieldDefinitions;

		private ParameterFieldDefinition crParameterFieldDefinition;

		private ParameterValues crParameterValues;

		private ParameterDiscreteValue crParameterDiscreteValue;

		private ExportOptions CrExportOptions;

		private DiskFileDestinationOptions CrDiskFileDestinationOptions;

		private PdfRtfWordFormatOptions CrFormatTypeOptions;

		public static bool frmHpChild1 = false;

		public static string hpcheck1 = "1";

		public static string hpcheck1_bt_form = "1";

		public static string hpcheck1_bt_dan = "1";

		public static string hpcheck1_bt_lb = "1";

		public static string hpcheck1_bt_start = "1";

		public static string hpcheck1_bt_start2 = "1";

		public static string CHW_BTMESSAGE = "";

		public static int sortidx = 1;

		private int hpidx1;

		private int hpidx2;

		private int hpidx3;

		private int hpidx4;

		private int hpidx5;

		private int hpidx5_2;

		private string Where = "";

		private string pm1 = "";

		private string sorttext2 = "";

		private string qry2 = "";

		private string sort1 = "";

		private IContainer components;

		private Panel panel1;

		private RadioButton radioButton4;

		private RadioButton radioButton3;

		private RadioButton radioButton2;

		private RadioButton radioButton1;

		private Label label1;

		private Panel panel16;

		private Panel panel20;

		private RadioButton radioButton79;

		private RadioButton radioButton78;

		private RadioButton radioButton77;

		private Panel panel19;

		private RadioButton radioButton76;

		private RadioButton radioButton75;

		private RadioButton radioButton74;

		private Panel panel18;

		private RadioButton radioButton71;

		private RadioButton radioButton70;

		private RadioButton radioButton69;

		private RadioButton radioButton68;

		private Label label8;

		private Panel panel10;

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

		private Panel panel12;

		private RadioButton radioButton58;

		private RadioButton radioButton59;

		private RadioButton radioButton60;

		private Label label11;

		private Label label10;

		private Panel panel9;

		private CheckBox checkBox3;

		private RadioButton radioButton39;

		private RadioButton radioButton38;

		private RadioButton radioButton37;

		private RadioButton radioButton36;

		private Button button1;

		private Button button2;

		private Button button3;

		private Button button4;

		private Button button5;

		private CheckBox checkBox2;

		private CheckBox checkBox1;

		private RadioButton radioButton5;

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

		public Prt_Hp1()
		{
			InitializeComponent();
		}

		public Prt_Hp1(Hpf _hpf)
		{
			InitializeComponent();
			hpf = _hpf;
		}

		private void SendToPrinter(string num)
		{
			if (num == "봉투")
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo();
				processStartInfo.FileName = Application.StartupPath + "\\봉투.pdf";
				processStartInfo.CreateNoWindow = true;
				Process process = new Process();
				process.StartInfo = processStartInfo;
				process.Start();
			}
		}

		private void HPP1()
		{
			if (radioButton1.Checked)
			{
				hpcheck1 = "1";
			}
			else if (radioButton2.Checked)
			{
				hpcheck1 = "2";
			}
			else if (radioButton3.Checked)
			{
				hpcheck1 = "3";
			}
			else if (radioButton4.Checked)
			{
				hpcheck1 = "4";
			}
			if (radioButton36.Checked)
			{
				hpcheck1_bt_form = "1";
			}
			else if (radioButton37.Checked)
			{
				hpcheck1_bt_form = "2";
			}
			else if (radioButton38.Checked)
			{
				hpcheck1_bt_form = "3";
			}
			else if (radioButton39.Checked)
			{
				hpcheck1_bt_form = "4";
			}
			if (checkBox3.Checked)
			{
				hpcheck1_bt_dan = "2";
			}
			else if (!checkBox3.Checked)
			{
				hpcheck1_bt_dan = "1";
			}
			if (radioButton60.Checked)
			{
				hpcheck1_bt_lb = "1";
			}
			else if (radioButton59.Checked)
			{
				hpcheck1_bt_lb = "2";
			}
			else if (radioButton58.Checked)
			{
				hpcheck1_bt_lb = "3";
			}
			else if (radioButton5.Checked)
			{
				hpcheck1_bt_lb = "4";
			}
			if (outpLct2_1.Checked)
			{
				hpcheck1_bt_start = "1";
			}
			else if (outpLct2_2.Checked)
			{
				hpcheck1_bt_start = "2";
			}
			else if (outpLct2_3.Checked)
			{
				hpcheck1_bt_start = "3";
			}
			else if (outpLct2_4.Checked)
			{
				hpcheck1_bt_start = "4";
			}
			else if (outpLct2_5.Checked)
			{
				hpcheck1_bt_start = "5";
			}
			else if (outpLct2_6.Checked)
			{
				hpcheck1_bt_start = "6";
			}
			else if (outpLct2_7.Checked)
			{
				hpcheck1_bt_start = "7";
			}
			else if (outpLct2_8.Checked)
			{
				hpcheck1_bt_start = "8";
			}
			else if (outpLct2_9.Checked)
			{
				hpcheck1_bt_start = "9";
			}
			else if (outpLct2_10.Checked)
			{
				hpcheck1_bt_start = "10";
			}
			else if (outpLct2_11.Checked)
			{
				hpcheck1_bt_start = "11";
			}
			else if (outpLct2_12.Checked)
			{
				hpcheck1_bt_start = "12";
			}
			else if (outpLct2_13.Checked)
			{
				hpcheck1_bt_start = "13";
			}
			else if (outpLct2_14.Checked)
			{
				hpcheck1_bt_start = "14";
			}
			else if (outpLct2_15.Checked)
			{
				hpcheck1_bt_start = "15";
			}
			else if (outpLct2_16.Checked)
			{
				hpcheck1_bt_start = "16";
			}
			else if (outpLct2_17.Checked)
			{
				hpcheck1_bt_start = "17";
			}
			else if (outpLct2_18.Checked)
			{
				hpcheck1_bt_start = "18";
			}
			if (outpLct3_1.Checked)
			{
				hpcheck1_bt_start2 = "1";
			}
			else if (outpLct3_2.Checked)
			{
				hpcheck1_bt_start2 = "2";
			}
			else if (outpLct3_3.Checked)
			{
				hpcheck1_bt_start2 = "3";
			}
			else if (outpLct3_4.Checked)
			{
				hpcheck1_bt_start2 = "4";
			}
			else if (outpLct3_5.Checked)
			{
				hpcheck1_bt_start2 = "5";
			}
			else if (outpLct3_6.Checked)
			{
				hpcheck1_bt_start2 = "6";
			}
			else if (outpLct3_7.Checked)
			{
				hpcheck1_bt_start2 = "7";
			}
			else if (outpLct3_8.Checked)
			{
				hpcheck1_bt_start2 = "8";
			}
			else if (outpLct3_9.Checked)
			{
				hpcheck1_bt_start2 = "9";
			}
			else if (outpLct3_10.Checked)
			{
				hpcheck1_bt_start2 = "10";
			}
			else if (outpLct3_11.Checked)
			{
				hpcheck1_bt_start2 = "11";
			}
			else if (outpLct3_12.Checked)
			{
				hpcheck1_bt_start2 = "12";
			}
			else if (outpLct3_13.Checked)
			{
				hpcheck1_bt_start2 = "13";
			}
			else if (outpLct3_14.Checked)
			{
				hpcheck1_bt_start2 = "14";
			}
			else if (outpLct3_15.Checked)
			{
				hpcheck1_bt_start2 = "15";
			}
			else if (outpLct3_16.Checked)
			{
				hpcheck1_bt_start2 = "16";
			}
			else if (outpLct3_17.Checked)
			{
				hpcheck1_bt_start2 = "17";
			}
			else if (outpLct3_18.Checked)
			{
				hpcheck1_bt_start2 = "18";
			}
			else if (outpLct3_19.Checked)
			{
				hpcheck1_bt_start2 = "19";
			}
			else if (outpLct3_20.Checked)
			{
				hpcheck1_bt_start2 = "20";
			}
			else if (outpLct3_21.Checked)
			{
				hpcheck1_bt_start2 = "21";
			}
			else if (outpLct3_22.Checked)
			{
				hpcheck1_bt_start2 = "22";
			}
			else if (outpLct3_23.Checked)
			{
				hpcheck1_bt_start2 = "23";
			}
			else if (outpLct3_24.Checked)
			{
				hpcheck1_bt_start2 = "24";
			}
			else if (outpLct3_25.Checked)
			{
				hpcheck1_bt_start2 = "25";
			}
			else if (outpLct3_26.Checked)
			{
				hpcheck1_bt_start2 = "26";
			}
			else if (outpLct3_27.Checked)
			{
				hpcheck1_bt_start2 = "27";
			}
			qry2 = "";
			qry2 = string.Concat("update psetting set hpcheck1 = " + hpcheck1 + ", hpcheck1_bt_form = " + hpcheck1_bt_form + ", hpcheck1_bt_dan = " + hpcheck1_bt_dan, ", hpcheck1_bt_lb = ", hpcheck1_bt_lb, ", hpcheck1_bt_lb_start = ", hpcheck1_bt_start, ", hpcheck1_bt_lb_start2 = ", hpcheck1_bt_start2) ?? "";
			dbc.DataUpdate(qry2);
		}

		private void Prt_Hp1_Load(object sender, EventArgs e)
		{
			panel11.Location = new Point(84, 35);
			panel32.Location = new Point(78, 35);
			qry2 = "";
			qry2 = "select hpcheck1, hpcheck1_bt_form, hpcheck1_bt_dan, hpcheck1_bt_lb, hpcheck1_bt_lb_start, hpcheck1_bt_lb_start2 from psetting";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				hpidx1 = Convert.ToInt32(dr[0].ToString());
				hpidx2 = Convert.ToInt32(dr[1].ToString());
				hpidx3 = Convert.ToInt32(dr[2].ToString());
				hpidx4 = Convert.ToInt32(dr[3].ToString());
				hpidx5 = Convert.ToInt32(dr[4].ToString());
				hpidx5_2 = Convert.ToInt32(dr[5].ToString());
			}
			dr.Close();
			switch (hpidx1)
			{
			case 1:
				radioButton1.Checked = true;
				panel9.Visible = true;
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
			}
			switch (hpidx2)
			{
			case 1:
				radioButton36.Checked = true;
				break;
			case 2:
				radioButton37.Checked = true;
				break;
			case 3:
				radioButton38.Checked = true;
				break;
			case 4:
				radioButton39.Checked = true;
				break;
			}
			switch (hpidx3)
			{
			case 1:
				checkBox3.Checked = false;
				break;
			case 2:
				checkBox3.Checked = true;
				break;
			}
			switch (hpidx4)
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
			case 4:
				radioButton5.Checked = true;
				break;
			}
			switch (hpidx5)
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
			switch (hpidx5_2)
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
		}

		private void Prt_Hp1_FormClosing(object sender, FormClosingEventArgs e)
		{
			Hpf.frmHPChild1 = false;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			HPP1();
			Close();
		}

		private void radioButton39_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				if (radioButton39.Checked)
				{
					panel10.Visible = true;
				}
				else
				{
					panel10.Visible = false;
				}
			}
			else
			{
				panel10.Visible = false;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			HPP1();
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
				sortidx = 4;
			}
			switch (sortidx)
			{
			case 1:
				sorttext = "";
				sort1 = "ORDER BY sin1.juso, sin1.bunji, sin1.mcode, sin2.fno";
				break;
			case 2:
				sorttext = "";
				sort1 = "ORDER BY sin1.mcode, sin2.fno";
				break;
			case 3:
				sorttext = "";
				sort1 = "ORDER BY sin2.irum, sin1.mcode, sin2.fno";
				break;
			case 4:
				sorttext = "";
				sort1 = "ORDER BY sin2.pm, sin2.mm * 1, sin2.dd * 1, sin1.mcode, sin2.fno";
				break;
			}
			switch (hpcheck1)
			{
			case "1":
				qry2 = "";
				qry2 = "delete from bt_tb";
				dbc.DataUpdate(qry2);
				switch (hpcheck1_bt_form)
				{
				case "1":
				{
					string text151 = hpcheck1_bt_dan;
					if (!(text151 == "1"))
					{
						if (!(text151 == "2"))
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
						dt.Columns.Add("arrcnponm", typeof(string));
						dt.Columns.Add("delivponm", typeof(string));
						dt.Columns.Add("delivareacd", typeof(string));
						if (Hpf.smsHSGUBUN == 0)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
						}
						else if (Hpf.smsHSGUBUN == 1)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
						}
						else if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text226 = "";
							string text227 = "";
							string text228 = "";
							string text229 = "";
							string text230 = "";
							string text231 = "";
							string text232 = "";
							string text233 = "";
							string text234 = "";
							while (dr.Read())
							{
								text226 = dr[0].ToString();
								text227 = dr[1].ToString();
								text228 = dr[2].ToString();
								text229 = dr[3].ToString();
								text230 = dr[4].ToString();
								text231 = dr[5].ToString();
								text232 = dr[6].ToString();
								text233 = dr[7].ToString();
								text234 = dr[8].ToString();
							}
							dr.Close();
							qry2 = "";
							qry2 = "select sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.arrcnponm, sin1.delivponm, sin1.delivareacd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
							dr = dbc.GetData(qry2);
							string text235 = "";
							string text236 = "";
							string text237 = "";
							string text238 = "";
							string text239 = "";
							string text240 = "";
							string text241 = "";
							string text242 = "";
							string text243 = "";
							string text244 = "";
							string text245 = "";
							string text246 = "";
							string text247 = "";
							string text248 = "";
							string text249 = "";
							string text250 = "";
							string text251 = "";
							string text252 = "";
							string text253 = "";
							string text254 = "";
							string text255 = "";
							string text256 = "";
							string text257 = "";
							string text258 = "";
							string text259 = "";
							string text260 = "";
							string text261 = "";
							string text262 = "";
							while (dr.Read())
							{
								text236 = dr[0].ToString();
								text237 = dr[1].ToString();
								text238 = dr[2].ToString();
								text241 = dr[3].ToString();
								text242 = dr[4].ToString();
								text243 = dr[5].ToString();
								text244 = dr[6].ToString();
								text245 = dr[7].ToString();
								text246 = dr[8].ToString();
								text247 = dr[9].ToString();
								text249 = dr[10].ToString();
								text250 = dr[11].ToString();
								text251 = dr[12].ToString();
								text253 = dr[13].ToString();
								text255 = dr[0].ToString();
								text260 = dr[14].ToString();
								text261 = dr[15].ToString();
								text262 = dr[16].ToString();
								if (text253 == "음")
								{
									pm1 = "음력";
								}
								else if (text253 == "양")
								{
									pm1 = "양력";
								}
								if (checkBox1.Checked)
								{
									text255 = ((!checkBox2.Checked) ? (pm1 + " " + text250 + "월" + text251 + "일 생일을 축하합니다.") : (pm1 + " " + text250 + "월" + text251 + "일 생일을 축하합니다. " + text236));
								}
								else
								{
									text255 = ((!checkBox2.Checked) ? "" : text236);
								}
								qry2 = "";
								qry2 = "insert into bt_tb values('" + text235 + "', '" + text226 + "', '" + text227 + "', '" + text228 + "', '" + text229 + "', '" + text230 + "', '" + text231 + "', '" + text232 + "', '" + text233 + "', '" + text234 + "', '" + text236 + "', '" + text237 + "', '" + text238 + "', '" + text239 + "', '" + text240 + "', '" + text241 + "', '" + text242 + "', '" + text243 + "', '" + text244 + "', '" + text245 + "', '" + text246 + "', '" + text247 + "', '" + text248 + "', '" + text249 + "', '" + text250 + "', '" + text251 + "', '" + text252 + "', '" + text253 + "', '" + text254 + "', '" + text255 + "', '" + text256 + "', '" + text257 + "', '" + text258 + "', '" + text259 + "', '', '', '', '" + text260 + "', '" + text261 + "', '" + text262 + "')";
								dbc.DataUpdate(qry2);
							}
							dr.Close();
							qry2 = "";
							qry2 = "select * from bt_tb " + sorttext2;
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), "", "", "", dr[37].ToString(), dr[38].ToString(), dr[39].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt045_1_02.xml");
							dv = ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath = Application.StartupPath + "\\report\\Bt045_1_02.rpt";
							rd.Load(filePath);
							rd.SetDataSource(dv);
							crParameterValues = new ParameterValues();
							crParameterDiscreteValue = new ParameterDiscreteValue();
							if (CHW_BTMESSAGE == "")
							{
								CHW_BTMESSAGE = "";
							}
							crParameterDiscreteValue.Value = CHW_BTMESSAGE;
							crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
							crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
							crParameterValues = crParameterFieldDefinition.CurrentValues;
							crParameterValues.Clear();
							crParameterValues.Add(crParameterDiscreteValue);
							crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
							CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
							CrFormatTypeOptions = new PdfRtfWordFormatOptions();
							CrDiskFileDestinationOptions.DiskFileName = Application.StartupPath + "\\봉투.pdf";
							CrExportOptions = rd.ExportOptions;
							CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
							CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
							CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
							CrExportOptions.FormatOptions = CrFormatTypeOptions;
							rd.Export();
							SendToPrinter("봉투");
						}
						else
						{
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						}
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
					dt.Columns.Add("arrcnponm", typeof(string));
					dt.Columns.Add("delivponm", typeof(string));
					dt.Columns.Add("delivareacd", typeof(string));
					if (Hpf.smsHSGUBUN == 0)
					{
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
						}
					}
					else if (Hpf.smsHSGUBUN == 1)
					{
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
					}
					else if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select * from prtaddsn";
						dr = dbc.GetData(qry2);
						string text263 = "";
						string text264 = "";
						string text265 = "";
						string text266 = "";
						string text267 = "";
						string text268 = "";
						string text269 = "";
						string text270 = "";
						string text271 = "";
						while (dr.Read())
						{
							text263 = dr[0].ToString();
							text264 = dr[1].ToString();
							text265 = dr[2].ToString();
							text266 = dr[3].ToString();
							text267 = dr[4].ToString();
							text268 = dr[5].ToString();
							text269 = dr[6].ToString();
							text270 = dr[7].ToString();
							text271 = dr[8].ToString();
						}
						dr.Close();
						qry2 = "";
						qry2 = "select sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.arrcnponm, sin1.delivponm, sin1.delivareacd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
						dr = dbc.GetData(qry2);
						string text272 = "";
						string text273 = "";
						string text274 = "";
						string text275 = "";
						string text276 = "";
						string text277 = "";
						string text278 = "";
						string text279 = "";
						string text280 = "";
						string text281 = "";
						string text282 = "";
						string text283 = "";
						string text284 = "";
						string text285 = "";
						string text286 = "";
						string text287 = "";
						string text288 = "";
						string text289 = "";
						string text290 = "";
						string text291 = "";
						string text292 = "";
						string text293 = "";
						string text294 = "";
						string text295 = "";
						string text296 = "";
						string text297 = "";
						string text298 = "";
						string text299 = "";
						while (dr.Read())
						{
							text273 = dr[0].ToString();
							text274 = dr[1].ToString();
							text275 = dr[2].ToString();
							text278 = dr[3].ToString();
							text279 = dr[4].ToString();
							text280 = dr[5].ToString();
							text281 = dr[6].ToString();
							text282 = dr[7].ToString();
							text283 = dr[8].ToString();
							text284 = dr[9].ToString();
							text286 = dr[10].ToString();
							text287 = dr[11].ToString();
							text288 = dr[12].ToString();
							text290 = dr[13].ToString();
							text292 = dr[0].ToString();
							text297 = dr[14].ToString();
							text298 = dr[15].ToString();
							text299 = dr[16].ToString();
							if (text290 == "음")
							{
								pm1 = "음력";
							}
							else if (text290 == "양")
							{
								pm1 = "양력";
							}
							if (checkBox1.Checked)
							{
								text292 = ((!checkBox2.Checked) ? (pm1 + " " + text287 + "월" + text288 + "일 생일을 축하합니다.") : (pm1 + " " + text287 + "월" + text288 + "일 생일을 축하합니다. " + text273));
							}
							else
							{
								text292 = ((!checkBox2.Checked) ? "" : text273);
							}
							qry2 = "";
							qry2 = "insert into bt_tb values('" + text272 + "', '" + text263 + "', '" + text264 + "', '" + text265 + "', '" + text266 + "', '" + text267 + "', '" + text268 + "', '" + text269 + "', '" + text270 + "', '" + text271 + "', '" + text273 + "', '" + text274 + "', '" + text275 + "', '" + text276 + "', '" + text277 + "', '" + text278 + "', '" + text279 + "', '" + text280 + "', '" + text281 + "', '" + text282 + "', '" + text283 + "', '" + text284 + "', '" + text285 + "', '" + text286 + "', '" + text287 + "', '" + text288 + "', '" + text289 + "', '" + text290 + "', '" + text291 + "', '" + text292 + "', '" + text293 + "', '" + text294 + "', '" + text295 + "', '" + text296 + "', '', '', '', '" + text297 + "', '" + text298 + "', '" + text299 + "')";
							dbc.DataUpdate(qry2);
						}
						dr.Close();
						qry2 = "";
						qry2 = "select * from bt_tb " + sorttext2;
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), "", "", "", dr[37].ToString(), dr[38].ToString(), dr[39].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Bt045_1_01.xml");
						Pre_Hp1 pre_Hp9 = new Pre_Hp1();
						if (!frmHpChild1)
						{
							pre_Hp9.TopLevel = true;
							pre_Hp9.Owner = Application.OpenForms["Main"];
							pre_Hp9.ShowInTaskbar = false;
							pre_Hp9.Show();
							pre_Hp9.Left = Left;
							pre_Hp9.Top = Top;
							frmHpChild1 = true;
						}
						{
							foreach (Form openForm in Application.OpenForms)
							{
								if (openForm.Name == "Pre_Hp1")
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
				}
				case "2":
				{
					string text151 = hpcheck1_bt_dan;
					if (!(text151 == "1"))
					{
						if (!(text151 == "2"))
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
						dt.Columns.Add("arrcnponm", typeof(string));
						dt.Columns.Add("delivponm", typeof(string));
						dt.Columns.Add("delivareacd", typeof(string));
						if (Hpf.smsHSGUBUN == 0)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
						}
						else if (Hpf.smsHSGUBUN == 1)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
						}
						else if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text152 = "";
							string text153 = "";
							string text154 = "";
							string text155 = "";
							string text156 = "";
							string text157 = "";
							string text158 = "";
							string text159 = "";
							string text160 = "";
							while (dr.Read())
							{
								text152 = dr[0].ToString();
								text153 = dr[1].ToString();
								text154 = dr[2].ToString();
								text155 = dr[3].ToString();
								text156 = dr[4].ToString();
								text157 = dr[5].ToString();
								text158 = dr[6].ToString();
								text159 = dr[7].ToString();
								text160 = dr[8].ToString();
							}
							dr.Close();
							qry2 = "";
							qry2 = "select sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.arrcnponm, sin1.delivponm, sin1.delivareacd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
							dr = dbc.GetData(qry2);
							string text161 = "";
							string text162 = "";
							string text163 = "";
							string text164 = "";
							string text165 = "";
							string text166 = "";
							string text167 = "";
							string text168 = "";
							string text169 = "";
							string text170 = "";
							string text171 = "";
							string text172 = "";
							string text173 = "";
							string text174 = "";
							string text175 = "";
							string text176 = "";
							string text177 = "";
							string text178 = "";
							string text179 = "";
							string text180 = "";
							string text181 = "";
							string text182 = "";
							string text183 = "";
							string text184 = "";
							string text185 = "";
							string text186 = "";
							string text187 = "";
							string text188 = "";
							while (dr.Read())
							{
								text162 = dr[0].ToString();
								text163 = dr[1].ToString();
								text164 = dr[2].ToString();
								text167 = dr[3].ToString();
								text168 = dr[4].ToString();
								text169 = dr[5].ToString();
								text170 = dr[6].ToString();
								text171 = dr[7].ToString();
								text172 = dr[8].ToString();
								text173 = dr[9].ToString();
								text175 = dr[10].ToString();
								text176 = dr[11].ToString();
								text177 = dr[12].ToString();
								text179 = dr[13].ToString();
								text181 = dr[0].ToString();
								text186 = dr[14].ToString();
								text187 = dr[15].ToString();
								text188 = dr[16].ToString();
								if (text179 == "음")
								{
									pm1 = "음력";
								}
								else if (text179 == "양")
								{
									pm1 = "양력";
								}
								if (checkBox1.Checked)
								{
									text181 = ((!checkBox2.Checked) ? (pm1 + " " + text176 + "월" + text177 + "일 생일을 축하합니다.") : (pm1 + " " + text176 + "월" + text177 + "일 생일을 축하합니다. " + text162));
								}
								else
								{
									text181 = ((!checkBox2.Checked) ? "" : text162);
								}
								qry2 = "";
								qry2 = "insert into bt_tb values('" + text161 + "', '" + text152 + "', '" + text153 + "', '" + text154 + "', '" + text155 + "', '" + text156 + "', '" + text157 + "', '" + text158 + "', '" + text159 + "', '" + text160 + "', '" + text162 + "', '" + text163 + "', '" + text164 + "', '" + text165 + "', '" + text166 + "', '" + text167 + "', '" + text168 + "', '" + text169 + "', '" + text170 + "', '" + text171 + "', '" + text172 + "', '" + text173 + "', '" + text174 + "', '" + text175 + "', '" + text176 + "', '" + text177 + "', '" + text178 + "', '" + text179 + "', '" + text180 + "', '" + text181 + "', '" + text182 + "', '" + text183 + "', '" + text184 + "', '" + text185 + "', '', '', '', '" + text186 + "', '" + text187 + "', '" + text188 + "')";
								dbc.DataUpdate(qry2);
							}
							dr.Close();
							qry2 = "";
							qry2 = "select * from bt_tb " + sorttext2;
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), "", "", "", dr[37].ToString(), dr[38].ToString(), dr[39].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt045_3_02.xml");
							dv = ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath = Application.StartupPath + "\\report\\Bt045_3_02.rpt";
							rd.Load(filePath);
							rd.SetDataSource(dv);
							crParameterValues = new ParameterValues();
							crParameterDiscreteValue = new ParameterDiscreteValue();
							if (CHW_BTMESSAGE == "")
							{
								CHW_BTMESSAGE = "";
							}
							crParameterDiscreteValue.Value = CHW_BTMESSAGE;
							crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
							crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
							crParameterValues = crParameterFieldDefinition.CurrentValues;
							crParameterValues.Clear();
							crParameterValues.Add(crParameterDiscreteValue);
							crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
							CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
							CrFormatTypeOptions = new PdfRtfWordFormatOptions();
							CrDiskFileDestinationOptions.DiskFileName = Application.StartupPath + "\\봉투.pdf";
							CrExportOptions = rd.ExportOptions;
							CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
							CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
							CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
							CrExportOptions.FormatOptions = CrFormatTypeOptions;
							rd.Export();
							SendToPrinter("봉투");
						}
						else
						{
							MessageBox.Show("출력할 수 있는 자료가 없습니다.");
						}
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
					dt.Columns.Add("arrcnponm", typeof(string));
					dt.Columns.Add("delivponm", typeof(string));
					dt.Columns.Add("delivareacd", typeof(string));
					if (Hpf.smsHSGUBUN == 0)
					{
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
							}
						}
					}
					else if (Hpf.smsHSGUBUN == 1)
					{
						if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
					}
					else if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					qry2 = "";
					qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
					if (dbc.TBCOUNT(qry2) > 0)
					{
						qry2 = "";
						qry2 = "select * from prtaddsn";
						dr = dbc.GetData(qry2);
						string text189 = "";
						string text190 = "";
						string text191 = "";
						string text192 = "";
						string text193 = "";
						string text194 = "";
						string text195 = "";
						string text196 = "";
						string text197 = "";
						while (dr.Read())
						{
							text189 = dr[0].ToString();
							text190 = dr[1].ToString();
							text191 = dr[2].ToString();
							text192 = dr[3].ToString();
							text193 = dr[4].ToString();
							text194 = dr[5].ToString();
							text195 = dr[6].ToString();
							text196 = dr[7].ToString();
							text197 = dr[8].ToString();
						}
						dr.Close();
						qry2 = "";
						qry2 = "select sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.arrcnponm, sin1.delivponm, sin1.delivareacd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
						dr = dbc.GetData(qry2);
						string text198 = "";
						string text199 = "";
						string text200 = "";
						string text201 = "";
						string text202 = "";
						string text203 = "";
						string text204 = "";
						string text205 = "";
						string text206 = "";
						string text207 = "";
						string text208 = "";
						string text209 = "";
						string text210 = "";
						string text211 = "";
						string text212 = "";
						string text213 = "";
						string text214 = "";
						string text215 = "";
						string text216 = "";
						string text217 = "";
						string text218 = "";
						string text219 = "";
						string text220 = "";
						string text221 = "";
						string text222 = "";
						string text223 = "";
						string text224 = "";
						string text225 = "";
						while (dr.Read())
						{
							text199 = dr[0].ToString();
							text200 = dr[1].ToString();
							text201 = dr[2].ToString();
							text204 = dr[3].ToString();
							text205 = dr[4].ToString();
							text206 = dr[5].ToString();
							text207 = dr[6].ToString();
							text208 = dr[7].ToString();
							text209 = dr[8].ToString();
							text210 = dr[9].ToString();
							text212 = dr[10].ToString();
							text213 = dr[11].ToString();
							text214 = dr[12].ToString();
							text216 = dr[13].ToString();
							text218 = dr[0].ToString();
							text223 = dr[14].ToString();
							text224 = dr[15].ToString();
							text225 = dr[16].ToString();
							if (text216 == "음")
							{
								pm1 = "음력";
							}
							else if (text216 == "양")
							{
								pm1 = "양력";
							}
							if (checkBox1.Checked)
							{
								text218 = ((!checkBox2.Checked) ? (pm1 + " " + text213 + "월" + text214 + "일 생일을 축하합니다.") : (pm1 + " " + text213 + "월" + text214 + "일 생일을 축하합니다. " + text199));
							}
							else
							{
								text218 = ((!checkBox2.Checked) ? "" : text199);
							}
							qry2 = "";
							qry2 = "insert into bt_tb values('" + text198 + "', '" + text189 + "', '" + text190 + "', '" + text191 + "', '" + text192 + "', '" + text193 + "', '" + text194 + "', '" + text195 + "', '" + text196 + "', '" + text197 + "', '" + text199 + "', '" + text200 + "', '" + text201 + "', '" + text202 + "', '" + text203 + "', '" + text204 + "', '" + text205 + "', '" + text206 + "', '" + text207 + "', '" + text208 + "', '" + text209 + "', '" + text210 + "', '" + text211 + "', '" + text212 + "', '" + text213 + "', '" + text214 + "', '" + text215 + "', '" + text216 + "', '" + text217 + "', '" + text218 + "', '" + text219 + "', '" + text220 + "', '" + text221 + "', '" + text222 + "', '', '', '', '" + text223 + "', '" + text224 + "', '" + text225 + "')";
							dbc.DataUpdate(qry2);
						}
						dr.Close();
						qry2 = "";
						qry2 = "select * from bt_tb " + sorttext2;
						dr = dbc.GetData(qry2);
						while (dr.Read())
						{
							dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), "", "", "", dr[37].ToString(), dr[38].ToString(), dr[39].ToString());
						}
						dr.Close();
						ds.Tables.Add(dt);
						ds.WriteXmlSchema("xml\\Bt045_3_01.xml");
						Pre_Hp1 pre_Hp8 = new Pre_Hp1();
						if (!frmHpChild1)
						{
							pre_Hp8.TopLevel = true;
							pre_Hp8.Owner = Application.OpenForms["Main"];
							pre_Hp8.ShowInTaskbar = false;
							pre_Hp8.Show();
							pre_Hp8.Left = Left;
							pre_Hp8.Top = Top;
							frmHpChild1 = true;
						}
						{
							foreach (Form openForm2 in Application.OpenForms)
							{
								if (openForm2.Name == "Pre_Hp1")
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
				}
				case "4":
					switch (hpcheck1_bt_lb)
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
						dt.Columns.Add("arrcnponm", typeof(string));
						dt.Columns.Add("delivponm", typeof(string));
						dt.Columns.Add("delivareacd", typeof(string));
						if (Hpf.smsHSGUBUN == 0)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
						}
						else if (Hpf.smsHSGUBUN == 1)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
						}
						else if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text40 = "";
							string text41 = "";
							string text42 = "";
							string text43 = "";
							string text44 = "";
							string text45 = "";
							string text46 = "";
							string text47 = "";
							string text48 = "";
							while (dr.Read())
							{
								text40 = dr[0].ToString();
								text41 = dr[1].ToString();
								text42 = dr[2].ToString();
								text43 = dr[3].ToString();
								text44 = dr[4].ToString();
								text45 = dr[5].ToString();
								text46 = dr[6].ToString();
								text47 = dr[7].ToString();
								text48 = dr[8].ToString();
							}
							dr.Close();
							for (int k = 0; k < Convert.ToInt32(hpcheck1_bt_start) - 1; k++)
							{
								qry2 = "";
								qry2 = "insert into bt_tb (grouping) values('')";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "select sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.arrcnponm, sin1.delivponm, sin1.delivareacd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
							dr = dbc.GetData(qry2);
							string text49 = "";
							string text50 = "";
							string text51 = "";
							string text52 = "";
							string text53 = "";
							string text54 = "";
							string text55 = "";
							string text56 = "";
							string text57 = "";
							string text58 = "";
							string text59 = "";
							string text60 = "";
							string text61 = "";
							string text62 = "";
							string text63 = "";
							string text64 = "";
							string text65 = "";
							string text66 = "";
							string text67 = "";
							string text68 = "";
							string text69 = "";
							string text70 = "";
							string text71 = "";
							string text72 = "";
							string text73 = "";
							string text74 = "";
							string text75 = "";
							string text76 = "";
							while (dr.Read())
							{
								text50 = dr[0].ToString();
								text51 = dr[1].ToString();
								text52 = dr[2].ToString();
								text55 = dr[3].ToString();
								text56 = dr[4].ToString();
								text57 = dr[5].ToString();
								text58 = dr[6].ToString();
								text59 = dr[7].ToString();
								text60 = dr[8].ToString();
								text61 = dr[9].ToString();
								text63 = dr[10].ToString();
								text64 = dr[11].ToString();
								text65 = dr[12].ToString();
								text67 = dr[13].ToString();
								text69 = dr[0].ToString();
								text74 = dr[14].ToString();
								text75 = dr[15].ToString();
								text76 = dr[16].ToString();
								if (text67 == "음")
								{
									pm1 = "음력";
								}
								else if (text67 == "양")
								{
									pm1 = "양력";
								}
								if (checkBox1.Checked)
								{
									text69 = ((!checkBox2.Checked) ? (pm1 + " " + text64 + "월" + text65 + "일 생일을 축하합니다.") : (pm1 + " " + text64 + "월" + text65 + "일 생일을 축하합니다. " + text50));
								}
								else
								{
									text69 = ((!checkBox2.Checked) ? "" : text50);
								}
								qry2 = "";
								qry2 = "insert into bt_tb values('" + text49 + "', '" + text40 + "', '" + text41 + "', '" + text42 + "', '" + text43 + "', '" + text44 + "', '" + text45 + "', '" + text46 + "', '" + text47 + "', '" + text48 + "', '" + text50 + "', '" + text51 + "', '" + text52 + "', '" + text53 + "', '" + text54 + "', '" + text55 + "', '" + text56 + "', '" + text57 + "', '" + text58 + "', '" + text59 + "', '" + text60 + "', '" + text61 + "', '" + text62 + "', '" + text63 + "', '" + text64 + "', '" + text65 + "', '" + text66 + "', '" + text67 + "', '" + text68 + "', '" + text69 + "', '" + text70 + "', '" + text71 + "', '" + text72 + "', '" + text73 + "', '', '', '', '" + text74 + "', '" + text75 + "', '" + text76 + "')";
								dbc.DataUpdate(qry2);
							}
							dr.Close();
							qry2 = "";
							qry2 = "select * from bt_tb " + sorttext2;
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), "", "", "", dr[37].ToString(), dr[38].ToString(), dr[39].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt_lba4_14.xml");
							Pre_Hp1 pre_Hp5 = new Pre_Hp1();
							if (!frmHpChild1)
							{
								pre_Hp5.TopLevel = true;
								pre_Hp5.Owner = Application.OpenForms["Main"];
								pre_Hp5.ShowInTaskbar = false;
								pre_Hp5.Show();
								pre_Hp5.Left = Left;
								pre_Hp5.Top = Top;
								frmHpChild1 = true;
							}
							{
								foreach (Form openForm3 in Application.OpenForms)
								{
									if (openForm3.Name == "Pre_Hp1")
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
						dt.Columns.Add("arrcnponm", typeof(string));
						dt.Columns.Add("delivponm", typeof(string));
						dt.Columns.Add("delivareacd", typeof(string));
						if (Hpf.smsHSGUBUN == 0)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
						}
						else if (Hpf.smsHSGUBUN == 1)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
						}
						else if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text77 = "";
							string text78 = "";
							string text79 = "";
							string text80 = "";
							string text81 = "";
							string text82 = "";
							string text83 = "";
							string text84 = "";
							string text85 = "";
							while (dr.Read())
							{
								text77 = dr[0].ToString();
								text78 = dr[1].ToString();
								text79 = dr[2].ToString();
								text80 = dr[3].ToString();
								text81 = dr[4].ToString();
								text82 = dr[5].ToString();
								text83 = dr[6].ToString();
								text84 = dr[7].ToString();
								text85 = dr[8].ToString();
							}
							dr.Close();
							for (int l = 0; l < Convert.ToInt32(hpcheck1_bt_start) - 1; l++)
							{
								qry2 = "";
								qry2 = "insert into bt_tb (grouping) values('')";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "select sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.arrcnponm, sin1.delivponm, sin1.delivareacd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
							dr = dbc.GetData(qry2);
							string text86 = "";
							string text87 = "";
							string text88 = "";
							string text89 = "";
							string text90 = "";
							string text91 = "";
							string text92 = "";
							string text93 = "";
							string text94 = "";
							string text95 = "";
							string text96 = "";
							string text97 = "";
							string text98 = "";
							string text99 = "";
							string text100 = "";
							string text101 = "";
							string text102 = "";
							string text103 = "";
							string text104 = "";
							string text105 = "";
							string text106 = "";
							string text107 = "";
							string text108 = "";
							string text109 = "";
							string text110 = "";
							string text111 = "";
							string text112 = "";
							string text113 = "";
							while (dr.Read())
							{
								text87 = dr[0].ToString();
								text88 = dr[1].ToString();
								text89 = dr[2].ToString();
								text92 = dr[3].ToString();
								text93 = dr[4].ToString();
								text94 = dr[5].ToString();
								text95 = dr[6].ToString();
								text96 = dr[7].ToString();
								text97 = dr[8].ToString();
								text98 = dr[9].ToString();
								text100 = dr[10].ToString();
								text101 = dr[11].ToString();
								text102 = dr[12].ToString();
								text104 = dr[13].ToString();
								text106 = dr[0].ToString();
								text111 = dr[14].ToString();
								text112 = dr[15].ToString();
								text113 = dr[16].ToString();
								if (text104 == "음")
								{
									pm1 = "음력";
								}
								else if (text104 == "양")
								{
									pm1 = "양력";
								}
								if (checkBox1.Checked)
								{
									text106 = ((!checkBox2.Checked) ? (pm1 + " " + text101 + "월" + text102 + "일 생일을 축하합니다.") : (pm1 + " " + text101 + "월" + text102 + "일 생일을 축하합니다. " + text87));
								}
								else
								{
									text106 = ((!checkBox2.Checked) ? "" : text87);
								}
								qry2 = "";
								qry2 = "insert into bt_tb values('" + text86 + "', '" + text77 + "', '" + text78 + "', '" + text79 + "', '" + text80 + "', '" + text81 + "', '" + text82 + "', '" + text83 + "', '" + text84 + "', '" + text85 + "', '" + text87 + "', '" + text88 + "', '" + text89 + "', '" + text90 + "', '" + text91 + "', '" + text92 + "', '" + text93 + "', '" + text94 + "', '" + text95 + "', '" + text96 + "', '" + text97 + "', '" + text98 + "', '" + text99 + "', '" + text100 + "', '" + text101 + "', '" + text102 + "', '" + text103 + "', '" + text104 + "', '" + text105 + "', '" + text106 + "', '" + text107 + "', '" + text108 + "', '" + text109 + "', '" + text110 + "', '', '', '', '" + text111 + "', '" + text112 + "', '" + text113 + "')";
								dbc.DataUpdate(qry2);
							}
							dr.Close();
							qry2 = "";
							qry2 = "select * from bt_tb " + sorttext2;
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), "", "", "", dr[37].ToString(), dr[38].ToString(), dr[39].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt_lba4_16.xml");
							Pre_Hp1 pre_Hp6 = new Pre_Hp1();
							if (!frmHpChild1)
							{
								pre_Hp6.TopLevel = true;
								pre_Hp6.Owner = Application.OpenForms["Main"];
								pre_Hp6.ShowInTaskbar = false;
								pre_Hp6.Show();
								pre_Hp6.Left = Left;
								pre_Hp6.Top = Top;
								frmHpChild1 = true;
							}
							{
								foreach (Form openForm4 in Application.OpenForms)
								{
									if (openForm4.Name == "Pre_Hp1")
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
						dt.Columns.Add("arrcnponm", typeof(string));
						dt.Columns.Add("delivponm", typeof(string));
						dt.Columns.Add("delivareacd", typeof(string));
						if (Hpf.smsHSGUBUN == 0)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
						}
						else if (Hpf.smsHSGUBUN == 1)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
						}
						else if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text114 = "";
							string text115 = "";
							string text116 = "";
							string text117 = "";
							string text118 = "";
							string text119 = "";
							string text120 = "";
							string text121 = "";
							string text122 = "";
							while (dr.Read())
							{
								text114 = dr[0].ToString();
								text115 = dr[1].ToString();
								text116 = dr[2].ToString();
								text117 = dr[3].ToString();
								text118 = dr[4].ToString();
								text119 = dr[5].ToString();
								text120 = dr[6].ToString();
								text121 = dr[7].ToString();
								text122 = dr[8].ToString();
							}
							dr.Close();
							for (int m = 0; m < Convert.ToInt32(hpcheck1_bt_start) - 1; m++)
							{
								qry2 = "";
								qry2 = "insert into bt_tb (grouping) values('')";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "select sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.arrcnponm, sin1.delivponm, sin1.delivareacd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
							dr = dbc.GetData(qry2);
							string text123 = "";
							string text124 = "";
							string text125 = "";
							string text126 = "";
							string text127 = "";
							string text128 = "";
							string text129 = "";
							string text130 = "";
							string text131 = "";
							string text132 = "";
							string text133 = "";
							string text134 = "";
							string text135 = "";
							string text136 = "";
							string text137 = "";
							string text138 = "";
							string text139 = "";
							string text140 = "";
							string text141 = "";
							string text142 = "";
							string text143 = "";
							string text144 = "";
							string text145 = "";
							string text146 = "";
							string text147 = "";
							string text148 = "";
							string text149 = "";
							string text150 = "";
							while (dr.Read())
							{
								text124 = dr[0].ToString();
								text125 = dr[1].ToString();
								text126 = dr[2].ToString();
								text129 = dr[3].ToString();
								text130 = dr[4].ToString();
								text131 = dr[5].ToString();
								text132 = dr[6].ToString();
								text133 = dr[7].ToString();
								text134 = dr[8].ToString();
								text135 = dr[9].ToString();
								text137 = dr[10].ToString();
								text138 = dr[11].ToString();
								text139 = dr[12].ToString();
								text141 = dr[13].ToString();
								text143 = dr[0].ToString();
								text148 = dr[14].ToString();
								text149 = dr[15].ToString();
								text150 = dr[16].ToString();
								if (text141 == "음")
								{
									pm1 = "음력";
								}
								else if (text141 == "양")
								{
									pm1 = "양력";
								}
								if (checkBox1.Checked)
								{
									text143 = ((!checkBox2.Checked) ? (pm1 + " " + text138 + "월" + text139 + "일 생일을 축하합니다.") : (pm1 + " " + text138 + "월" + text139 + "일 생일을 축하합니다. " + text124));
								}
								else
								{
									text143 = ((!checkBox2.Checked) ? "" : text124);
								}
								qry2 = "";
								qry2 = "insert into bt_tb values('" + text123 + "', '" + text114 + "', '" + text115 + "', '" + text116 + "', '" + text117 + "', '" + text118 + "', '" + text119 + "', '" + text120 + "', '" + text121 + "', '" + text122 + "', '" + text124 + "', '" + text125 + "', '" + text126 + "', '" + text127 + "', '" + text128 + "', '" + text129 + "', '" + text130 + "', '" + text131 + "', '" + text132 + "', '" + text133 + "', '" + text134 + "', '" + text135 + "', '" + text136 + "', '" + text137 + "', '" + text138 + "', '" + text139 + "', '" + text140 + "', '" + text141 + "', '" + text142 + "', '" + text143 + "', '" + text144 + "', '" + text145 + "', '" + text146 + "', '" + text147 + "', '', '', '', '" + text148 + "', '" + text149 + "', '" + text150 + "')";
								dbc.DataUpdate(qry2);
							}
							dr.Close();
							qry2 = "";
							qry2 = "select * from bt_tb " + sorttext2;
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), "", "", "", dr[37].ToString(), dr[38].ToString(), dr[39].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt_lba4_18.xml");
							Pre_Hp1 pre_Hp7 = new Pre_Hp1();
							if (!frmHpChild1)
							{
								pre_Hp7.TopLevel = true;
								pre_Hp7.Owner = Application.OpenForms["Main"];
								pre_Hp7.ShowInTaskbar = false;
								pre_Hp7.Show();
								pre_Hp7.Left = Left;
								pre_Hp7.Top = Top;
								frmHpChild1 = true;
							}
							{
								foreach (Form openForm5 in Application.OpenForms)
								{
									if (openForm5.Name == "Pre_Hp1")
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
					case "4":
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
						dt.Columns.Add("arrcnponm", typeof(string));
						dt.Columns.Add("delivponm", typeof(string));
						dt.Columns.Add("delivareacd", typeof(string));
						if (Hpf.smsHSGUBUN == 0)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
								}
							}
						}
						else if (Hpf.smsHSGUBUN == 1)
						{
							if (radioButton74.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton75.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
							else if (radioButton76.Checked)
							{
								if (radioButton77.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton78.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
								else if (radioButton79.Checked)
								{
									Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
								}
							}
						}
						else if (radioButton74.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton75.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						else if (radioButton76.Checked)
						{
							if (radioButton77.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton78.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
							else if (radioButton79.Checked)
							{
								Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin1.zcode != '' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
							}
						}
						qry2 = "";
						qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
						if (dbc.TBCOUNT(qry2) > 0)
						{
							qry2 = "";
							qry2 = "select * from prtaddsn";
							dr = dbc.GetData(qry2);
							string text3 = "";
							string text4 = "";
							string text5 = "";
							string text6 = "";
							string text7 = "";
							string text8 = "";
							string text9 = "";
							string text10 = "";
							string text11 = "";
							while (dr.Read())
							{
								text3 = dr[0].ToString();
								text4 = dr[1].ToString();
								text5 = dr[2].ToString();
								text6 = dr[3].ToString();
								text7 = dr[4].ToString();
								text8 = dr[5].ToString();
								text9 = dr[6].ToString();
								text10 = dr[7].ToString();
								text11 = dr[8].ToString();
							}
							dr.Close();
							for (int j = 0; j < Convert.ToInt32(hpcheck1_bt_start2) - 1; j++)
							{
								qry2 = "";
								qry2 = "insert into bt_tb (grouping) values('')";
								dbc.DataUpdate(qry2);
							}
							qry2 = "";
							qry2 = "select sin1.mcode, sin2.rcode, sin1.gubun, sin1.daeju, sin1.zcode, sin1.addbm, sin1.juso, sin1.bunji, sin2.ox, sin2.irum, sin2.yy, sin2.mm, sin2.dd, sin2.pm, sin1.arrcnponm, sin1.delivponm, sin1.delivareacd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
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
							string text21 = "";
							string text22 = "";
							string text23 = "";
							string text24 = "";
							string text25 = "";
							string text26 = "";
							string text27 = "";
							string text28 = "";
							string text29 = "";
							string text30 = "";
							string text31 = "";
							string text32 = "";
							string text33 = "";
							string text34 = "";
							string text35 = "";
							string text36 = "";
							string text37 = "";
							string text38 = "";
							string text39 = "";
							while (dr.Read())
							{
								text13 = dr[0].ToString();
								text14 = dr[1].ToString();
								text15 = dr[2].ToString();
								text18 = dr[3].ToString();
								text19 = dr[4].ToString();
								text20 = dr[5].ToString();
								text21 = dr[6].ToString();
								text22 = dr[7].ToString();
								text23 = dr[8].ToString();
								text24 = dr[9].ToString();
								text26 = dr[10].ToString();
								text27 = dr[11].ToString();
								text28 = dr[12].ToString();
								text30 = dr[13].ToString();
								text32 = dr[0].ToString();
								text37 = dr[14].ToString();
								text38 = dr[15].ToString();
								text39 = dr[16].ToString();
								if (text30 == "음")
								{
									pm1 = "음력";
								}
								else if (text30 == "양")
								{
									pm1 = "양력";
								}
								if (checkBox1.Checked)
								{
									text32 = ((!checkBox2.Checked) ? (pm1 + " " + text27 + "월" + text28 + "일 생일을 축하합니다.") : (pm1 + " " + text27 + "월" + text28 + "일 생일을 축하합니다. " + text13));
								}
								else
								{
									text32 = ((!checkBox2.Checked) ? "" : text13);
								}
								qry2 = "";
								qry2 = "insert into bt_tb values('" + text12 + "', '" + text3 + "', '" + text4 + "', '" + text5 + "', '" + text6 + "', '" + text7 + "', '" + text8 + "', '" + text9 + "', '" + text10 + "', '" + text11 + "', '" + text13 + "', '" + text14 + "', '" + text15 + "', '" + text16 + "', '" + text17 + "', '" + text18 + "', '" + text19 + "', '" + text20 + "', '" + text21 + "', '" + text22 + "', '" + text23 + "', '" + text24 + "', '" + text25 + "', '" + text26 + "', '" + text27 + "', '" + text28 + "', '" + text29 + "', '" + text30 + "', '" + text31 + "', '" + text32 + "', '" + text33 + "', '" + text34 + "', '" + text35 + "', '" + text36 + "', '', '', '', '" + text37 + "', '" + text38 + "', '" + text39 + "')";
								dbc.DataUpdate(qry2);
							}
							dr.Close();
							qry2 = "";
							qry2 = "select * from bt_tb " + sorttext2;
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), dr[25].ToString(), dr[26].ToString(), dr[27].ToString(), dr[28].ToString(), dr[29].ToString(), dr[30].ToString(), "", "", "", dr[37].ToString(), dr[38].ToString(), dr[39].ToString());
							}
							dr.Close();
							ds.Tables.Add(dt);
							ds.WriteXmlSchema("xml\\Bt_lba4_21.xml");
							Pre_Hp1 pre_Hp4 = new Pre_Hp1();
							if (!frmHpChild1)
							{
								pre_Hp4.TopLevel = true;
								pre_Hp4.Owner = Application.OpenForms["Main"];
								pre_Hp4.ShowInTaskbar = false;
								pre_Hp4.Show();
								pre_Hp4.Left = Left;
								pre_Hp4.Top = Top;
								frmHpChild1 = true;
							}
							{
								foreach (Form openForm6 in Application.OpenForms)
								{
									if (openForm6.Name == "Pre_Hp1")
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
				case "3":
					break;
				}
				break;
			case "2":
				dt = new DataTable();
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("rcode", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("mm", typeof(string));
				dt.Columns.Add("dd", typeof(string));
				dt.Columns.Add("rpt_head", typeof(string));
				dt.Columns.Add("letter", typeof(string));
				dt.Columns.Add("juso", typeof(string));
				dt.Columns.Add("bunji", typeof(string));
				if (Hpf.smsHSGUBUN == 0)
				{
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
				}
				else if (Hpf.smsHSGUBUN == 1)
				{
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
				}
				else if (radioButton74.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				else if (radioButton75.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				else if (radioButton76.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				qry2 = "";
				qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
				if (dbc.TBCOUNT(qry2) > 0)
				{
					int num = 0;
					qry2 = "";
					qry2 = "select count(*) from php_let";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						num = Convert.ToInt32(dr[0].ToString());
					}
					dr.Close();
					string[] array = new string[num];
					string[] array2 = new string[num];
					qry2 = "";
					qry2 = "select nai, let_no from php_let";
					dr = dbc.GetData(qry2);
					int num2 = 0;
					while (dr.Read())
					{
						array[num2] = dr[0].ToString();
						array2[num2] = dr[1].ToString();
						num2++;
					}
					dr.Close();
					qry2 = "";
					qry2 = "select sin1.mcode, sin2.rcode, sin2.irum, sin2.mm, sin2.dd, if(cast(sin2.nai as int) > 1900, sin2.age, ''), sin1.juso, sin1.bunji from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
					dr = dbc.GetData(qry2);
					string text = "";
					string text2 = "";
					while (dr.Read())
					{
						for (int i = 0; i < num; i++)
						{
							if (Convert.ToInt32(dr[5].ToString()) <= Convert.ToInt32(array[i]))
							{
								qry2 = "";
								qry2 = ("select dm_ism, letter from php_let where let_no = " + array2[i]) ?? "";
								dr2 = dbc.GetData(qry2);
								while (dr2.Read())
								{
									text = dr2[0].ToString();
									text2 = dr2[1].ToString();
								}
								dr2.Close();
								break;
							}
						}
						dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), text, text2, dr[6].ToString(), dr[7].ToString());
					}
					dr.Close();
					ds.Tables.Add(dt);
					ds.WriteXmlSchema("xml\\Pj_Hp.xml");
					Pre_Hp1 pre_Hp2 = new Pre_Hp1();
					if (!frmHpChild1)
					{
						pre_Hp2.TopLevel = true;
						pre_Hp2.Owner = Application.OpenForms["Main"];
						pre_Hp2.ShowInTaskbar = false;
						pre_Hp2.Show();
						pre_Hp2.Left = Left;
						pre_Hp2.Top = Top;
						frmHpChild1 = true;
					}
					{
						foreach (Form openForm7 in Application.OpenForms)
						{
							if (openForm7.Name == "Pre_Hp1")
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
			case "3":
				dt = new DataTable();
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("juso", typeof(string));
				dt.Columns.Add("bunji", typeof(string));
				dt.Columns.Add("yy", typeof(string));
				dt.Columns.Add("nai", typeof(string));
				dt.Columns.Add("pm", typeof(string));
				dt.Columns.Add("mm", typeof(string));
				dt.Columns.Add("dd", typeof(string));
				if (Hpf.smsHSGUBUN == 0)
				{
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
				}
				else if (Hpf.smsHSGUBUN == 1)
				{
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
				}
				else if (radioButton74.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				else if (radioButton75.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				else if (radioButton76.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				qry2 = "";
				qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
				if (dbc.TBCOUNT(qry2) > 0)
				{
					qry2 = "";
					qry2 = "select sin1.mcode, sin2.irum, sin1.juso, sin1.bunji, sin2.yy, if(cast(sin2.nai as int) > 1900, sin2.age, ''), sin2.pm, sin2.mm, sin2.dd from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString());
					}
					dr.Close();
					ds.Tables.Add(dt);
					ds.WriteXmlSchema("xml\\Hp_Gch.xml");
					Pre_Hp1 pre_Hp3 = new Pre_Hp1();
					if (!frmHpChild1)
					{
						pre_Hp3.TopLevel = true;
						pre_Hp3.Owner = Application.OpenForms["Main"];
						pre_Hp3.ShowInTaskbar = false;
						pre_Hp3.Show();
						pre_Hp3.Left = Left;
						pre_Hp3.Top = Top;
						frmHpChild1 = true;
					}
					{
						foreach (Form openForm8 in Application.OpenForms)
						{
							if (openForm8.Name == "Pre_Hp1")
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
			case "4":
				dt = new DataTable();
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("juso", typeof(string));
				dt.Columns.Add("bunji", typeof(string));
				dt.Columns.Add("yy", typeof(string));
				dt.Columns.Add("nai", typeof(string));
				dt.Columns.Add("pm", typeof(string));
				dt.Columns.Add("mm", typeof(string));
				dt.Columns.Add("dd", typeof(string));
				dt.Columns.Add("daeju", typeof(string));
				dt.Columns.Add("zcode", typeof(string));
				dt.Columns.Add("ddd", typeof(string));
				dt.Columns.Add("phone1", typeof(string));
				if (Hpf.smsHSGUBUN == 0)
				{
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " ";
						}
					}
				}
				else if (Hpf.smsHSGUBUN == 1)
				{
					if (radioButton74.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton75.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
					else if (radioButton76.Checked)
					{
						if (radioButton77.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton78.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
						else if (radioButton79.Checked)
						{
							Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.rcode in (select rcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
						}
					}
				}
				else if (radioButton74.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				else if (radioButton75.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				else if (radioButton76.Checked)
				{
					if (radioButton77.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton78.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.gubun = 2 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
					else if (radioButton79.Checked)
					{
						Where = "where sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + Hpf.ym1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.ym2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") or sin2.chck = 1 and sin1.addbm = 1 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + Hpf.yy1 + " and sin2.mm * 100 + sin2.dd <= " + Hpf.yy2 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') >= " + Hpf.Nai1 + " and if(cast(sin2.nai as int) > 1900, sin2.age, '') <= " + Hpf.Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = " + Hpf.smsHNUM + ") ";
					}
				}
				qry2 = "";
				qry2 = "select count(*) from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
				if (dbc.TBCOUNT(qry2) > 0)
				{
					qry2 = "";
					qry2 = "select sin1.mcode, sin2.irum, sin1.juso, sin1.bunji, sin2.yy, if(cast(sin2.nai as int) > 1900, sin2.age, ''), sin2.pm, sin2.mm, sin2.dd, sin1.daeju, sin1.zcode, sin1.ddd, sin1.phone1 from sindo1 sin1 join sindo2_vw1 sin2 on sin1.mcode = sin2.mcode " + Where + sort1;
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString());
					}
					dr.Close();
					ds.Tables.Add(dt);
					ds.WriteXmlSchema("xml\\Hp_List.xml");
					Pre_Hp1 pre_Hp = new Pre_Hp1();
					if (!frmHpChild1)
					{
						pre_Hp.TopLevel = true;
						pre_Hp.Owner = Application.OpenForms["Main"];
						pre_Hp.ShowInTaskbar = false;
						pre_Hp.Show();
						pre_Hp.Left = Left;
						pre_Hp.Top = Top;
						frmHpChild1 = true;
					}
					{
						foreach (Form openForm9 in Application.OpenForms)
						{
							if (openForm9.Name == "Pre_Hp1")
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
		}

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				panel9.Visible = true;
				if (radioButton39.Checked)
				{
					panel10.Visible = true;
				}
				else
				{
					panel10.Visible = false;
				}
			}
			else
			{
				panel9.Visible = false;
				panel10.Visible = false;
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			Php_Let1 php_Let = new Php_Let1();
			if (!Php_Let1.frmPhpChild1)
			{
				php_Let.TopLevel = true;
				php_Let.Owner = Application.OpenForms["Main"];
				php_Let.ShowInTaskbar = false;
				php_Let.Show();
				php_Let.Left = Left;
				php_Let.Top = Top;
				Php_Let1.frmPhpChild1 = true;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Php_Let1")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
		}

		private void radioButton60_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton60.Checked)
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

		private void radioButton59_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton59.Checked)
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

		private void radioButton58_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton58.Checked)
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

		private void radioButton5_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton5.Checked)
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

		private void radioButton36_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton36.Checked)
			{
				checkBox3.Location = new Point(133, 12);
			}
		}

		private void radioButton37_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton37.Checked)
			{
				checkBox3.Location = new Point(133, 52);
			}
		}

		private void radioButton38_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton38.Checked)
			{
				checkBox3.Location = new Point(133, 92);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.Prt_Hp1));
			this.panel1 = new System.Windows.Forms.Panel();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.label1 = new System.Windows.Forms.Label();
			this.panel16 = new System.Windows.Forms.Panel();
			this.panel20 = new System.Windows.Forms.Panel();
			this.radioButton79 = new System.Windows.Forms.RadioButton();
			this.radioButton78 = new System.Windows.Forms.RadioButton();
			this.radioButton77 = new System.Windows.Forms.RadioButton();
			this.panel19 = new System.Windows.Forms.Panel();
			this.radioButton76 = new System.Windows.Forms.RadioButton();
			this.radioButton75 = new System.Windows.Forms.RadioButton();
			this.radioButton74 = new System.Windows.Forms.RadioButton();
			this.panel18 = new System.Windows.Forms.Panel();
			this.radioButton71 = new System.Windows.Forms.RadioButton();
			this.radioButton70 = new System.Windows.Forms.RadioButton();
			this.radioButton69 = new System.Windows.Forms.RadioButton();
			this.radioButton68 = new System.Windows.Forms.RadioButton();
			this.label8 = new System.Windows.Forms.Label();
			this.panel10 = new System.Windows.Forms.Panel();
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
			this.panel12 = new System.Windows.Forms.Panel();
			this.radioButton5 = new System.Windows.Forms.RadioButton();
			this.radioButton58 = new System.Windows.Forms.RadioButton();
			this.radioButton59 = new System.Windows.Forms.RadioButton();
			this.radioButton60 = new System.Windows.Forms.RadioButton();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.panel9 = new System.Windows.Forms.Panel();
			this.checkBox2 = new System.Windows.Forms.CheckBox();
			this.checkBox1 = new System.Windows.Forms.CheckBox();
			this.checkBox3 = new System.Windows.Forms.CheckBox();
			this.radioButton39 = new System.Windows.Forms.RadioButton();
			this.radioButton38 = new System.Windows.Forms.RadioButton();
			this.radioButton37 = new System.Windows.Forms.RadioButton();
			this.radioButton36 = new System.Windows.Forms.RadioButton();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.panel1.SuspendLayout();
			this.panel16.SuspendLayout();
			this.panel20.SuspendLayout();
			this.panel19.SuspendLayout();
			this.panel18.SuspendLayout();
			this.panel10.SuspendLayout();
			this.panel32.SuspendLayout();
			this.panel11.SuspendLayout();
			this.panel12.SuspendLayout();
			this.panel9.SuspendLayout();
			base.SuspendLayout();
			this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.radioButton4);
			this.panel1.Controls.Add(this.radioButton3);
			this.panel1.Controls.Add(this.radioButton2);
			this.panel1.Controls.Add(this.radioButton1);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Location = new System.Drawing.Point(12, 12);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(235, 798);
			this.panel1.TabIndex = 0;
			this.radioButton4.AutoSize = true;
			this.radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton4.Location = new System.Drawing.Point(30, 170);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(152, 25);
			this.radioButton4.TabIndex = 4;
			this.radioButton4.Text = "생일자 명부 인쇄";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.radioButton3.AutoSize = true;
			this.radioButton3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton3.Location = new System.Drawing.Point(30, 130);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(130, 25);
			this.radioButton3.TabIndex = 3;
			this.radioButton3.Text = "가로 생일축원";
			this.radioButton3.UseVisualStyleBackColor = true;
			this.radioButton2.AutoSize = true;
			this.radioButton2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton2.Location = new System.Drawing.Point(30, 90);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(194, 25);
			this.radioButton2.TabIndex = 2;
			this.radioButton2.Text = "생일 축하편지(큰 글씨)";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton1.AutoSize = true;
			this.radioButton1.Checked = true;
			this.radioButton1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton1.Location = new System.Drawing.Point(30, 50);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(130, 25);
			this.radioButton1.TabIndex = 1;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "우편봉투 인쇄";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(10, 10);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(108, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "▶ 양식설정";
			this.panel16.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel16.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			this.panel16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel16.Controls.Add(this.panel20);
			this.panel16.Controls.Add(this.panel19);
			this.panel16.Controls.Add(this.panel18);
			this.panel16.Controls.Add(this.label8);
			this.panel16.Location = new System.Drawing.Point(742, 12);
			this.panel16.Name = "panel16";
			this.panel16.Size = new System.Drawing.Size(1010, 550);
			this.panel16.TabIndex = 3;
			this.panel20.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel20.Controls.Add(this.radioButton79);
			this.panel20.Controls.Add(this.radioButton78);
			this.panel20.Controls.Add(this.radioButton77);
			this.panel20.Location = new System.Drawing.Point(143, 178);
			this.panel20.Name = "panel20";
			this.panel20.Size = new System.Drawing.Size(203, 125);
			this.panel20.TabIndex = 3;
			this.radioButton79.AutoSize = true;
			this.radioButton79.Checked = true;
			this.radioButton79.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton79.Location = new System.Drawing.Point(10, 90);
			this.radioButton79.Name = "radioButton79";
			this.radioButton79.Size = new System.Drawing.Size(190, 25);
			this.radioButton79.TabIndex = 2;
			this.radioButton79.TabStop = true;
			this.radioButton79.Text = "신도/비신도 모두 인쇄";
			this.radioButton79.UseVisualStyleBackColor = true;
			this.radioButton78.AutoSize = true;
			this.radioButton78.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton78.Location = new System.Drawing.Point(10, 50);
			this.radioButton78.Name = "radioButton78";
			this.radioButton78.Size = new System.Drawing.Size(136, 25);
			this.radioButton78.TabIndex = 1;
			this.radioButton78.Text = "비 신도만 인쇄";
			this.radioButton78.UseVisualStyleBackColor = true;
			this.radioButton77.AutoSize = true;
			this.radioButton77.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton77.Location = new System.Drawing.Point(10, 10);
			this.radioButton77.Name = "radioButton77";
			this.radioButton77.Size = new System.Drawing.Size(114, 25);
			this.radioButton77.TabIndex = 0;
			this.radioButton77.Text = "신도만 인쇄";
			this.radioButton77.UseVisualStyleBackColor = true;
			this.panel19.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel19.Controls.Add(this.radioButton76);
			this.panel19.Controls.Add(this.radioButton75);
			this.panel19.Controls.Add(this.radioButton74);
			this.panel19.Location = new System.Drawing.Point(143, 44);
			this.panel19.Name = "panel19";
			this.panel19.Size = new System.Drawing.Size(203, 125);
			this.panel19.TabIndex = 2;
			this.radioButton76.AutoSize = true;
			this.radioButton76.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton76.Location = new System.Drawing.Point(10, 90);
			this.radioButton76.Name = "radioButton76";
			this.radioButton76.Size = new System.Drawing.Size(146, 25);
			this.radioButton76.TabIndex = 2;
			this.radioButton76.Text = "주소불명 체크만";
			this.radioButton76.UseVisualStyleBackColor = true;
			this.radioButton75.AutoSize = true;
			this.radioButton75.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton75.Location = new System.Drawing.Point(10, 50);
			this.radioButton75.Name = "radioButton75";
			this.radioButton75.Size = new System.Drawing.Size(130, 25);
			this.radioButton75.TabIndex = 1;
			this.radioButton75.Text = "주소불명 제외";
			this.radioButton75.UseVisualStyleBackColor = true;
			this.radioButton74.AutoSize = true;
			this.radioButton74.Checked = true;
			this.radioButton74.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton74.Location = new System.Drawing.Point(10, 10);
			this.radioButton74.Name = "radioButton74";
			this.radioButton74.Size = new System.Drawing.Size(130, 25);
			this.radioButton74.TabIndex = 0;
			this.radioButton74.TabStop = true;
			this.radioButton74.Text = "주소불명 포함";
			this.radioButton74.UseVisualStyleBackColor = true;
			this.panel18.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel18.Controls.Add(this.radioButton71);
			this.panel18.Controls.Add(this.radioButton70);
			this.panel18.Controls.Add(this.radioButton69);
			this.panel18.Controls.Add(this.radioButton68);
			this.panel18.Location = new System.Drawing.Point(13, 44);
			this.panel18.Name = "panel18";
			this.panel18.Size = new System.Drawing.Size(121, 259);
			this.panel18.TabIndex = 1;
			this.radioButton71.AutoSize = true;
			this.radioButton71.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton71.Location = new System.Drawing.Point(10, 130);
			this.radioButton71.Name = "radioButton71";
			this.radioButton71.Size = new System.Drawing.Size(76, 25);
			this.radioButton71.TabIndex = 3;
			this.radioButton71.Text = "생일순";
			this.radioButton71.UseVisualStyleBackColor = true;
			this.radioButton70.AutoSize = true;
			this.radioButton70.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton70.Location = new System.Drawing.Point(10, 90);
			this.radioButton70.Name = "radioButton70";
			this.radioButton70.Size = new System.Drawing.Size(76, 25);
			this.radioButton70.TabIndex = 2;
			this.radioButton70.Text = "성명순";
			this.radioButton70.UseVisualStyleBackColor = true;
			this.radioButton69.AutoSize = true;
			this.radioButton69.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton69.Location = new System.Drawing.Point(10, 50);
			this.radioButton69.Name = "radioButton69";
			this.radioButton69.Size = new System.Drawing.Size(108, 25);
			this.radioButton69.TabIndex = 1;
			this.radioButton69.Text = "축원번호순";
			this.radioButton69.UseVisualStyleBackColor = true;
			this.radioButton68.AutoSize = true;
			this.radioButton68.Checked = true;
			this.radioButton68.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton68.Location = new System.Drawing.Point(10, 10);
			this.radioButton68.Name = "radioButton68";
			this.radioButton68.Size = new System.Drawing.Size(76, 25);
			this.radioButton68.TabIndex = 0;
			this.radioButton68.TabStop = true;
			this.radioButton68.Text = "지역순";
			this.radioButton68.UseVisualStyleBackColor = true;
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label8.Location = new System.Drawing.Point(10, 10);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(108, 25);
			this.label8.TabIndex = 0;
			this.label8.Text = "▶ 정렬방식";
			this.panel10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel10.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel10.Controls.Add(this.panel32);
			this.panel10.Controls.Add(this.panel11);
			this.panel10.Controls.Add(this.panel12);
			this.panel10.Controls.Add(this.label11);
			this.panel10.Controls.Add(this.label10);
			this.panel10.Location = new System.Drawing.Point(500, 12);
			this.panel10.Name = "panel10";
			this.panel10.Size = new System.Drawing.Size(175, 241);
			this.panel10.TabIndex = 2;
			this.panel10.Visible = false;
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
			this.panel32.Location = new System.Drawing.Point(78, 101);
			this.panel32.Name = "panel32";
			this.panel32.Size = new System.Drawing.Size(80, 179);
			this.panel32.TabIndex = 5;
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
			this.panel11.Location = new System.Drawing.Point(84, 35);
			this.panel11.Name = "panel11";
			this.panel11.Size = new System.Drawing.Size(68, 177);
			this.panel11.TabIndex = 3;
			this.outpLct2_18.AutoSize = true;
			this.outpLct2_18.Location = new System.Drawing.Point(37, 154);
			this.outpLct2_18.Name = "outpLct2_18";
			this.outpLct2_18.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_18.TabIndex = 17;
			this.outpLct2_18.UseVisualStyleBackColor = true;
			this.outpLct2_16.AutoSize = true;
			this.outpLct2_16.Location = new System.Drawing.Point(37, 136);
			this.outpLct2_16.Name = "outpLct2_16";
			this.outpLct2_16.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_16.TabIndex = 15;
			this.outpLct2_16.UseVisualStyleBackColor = true;
			this.outpLct2_14.AutoSize = true;
			this.outpLct2_14.Location = new System.Drawing.Point(37, 118);
			this.outpLct2_14.Name = "outpLct2_14";
			this.outpLct2_14.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_14.TabIndex = 13;
			this.outpLct2_14.UseVisualStyleBackColor = true;
			this.outpLct2_17.AutoSize = true;
			this.outpLct2_17.Location = new System.Drawing.Point(14, 154);
			this.outpLct2_17.Name = "outpLct2_17";
			this.outpLct2_17.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_17.TabIndex = 16;
			this.outpLct2_17.UseVisualStyleBackColor = true;
			this.outpLct2_15.AutoSize = true;
			this.outpLct2_15.Location = new System.Drawing.Point(14, 136);
			this.outpLct2_15.Name = "outpLct2_15";
			this.outpLct2_15.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_15.TabIndex = 14;
			this.outpLct2_15.UseVisualStyleBackColor = true;
			this.outpLct2_13.AutoSize = true;
			this.outpLct2_13.Location = new System.Drawing.Point(14, 118);
			this.outpLct2_13.Name = "outpLct2_13";
			this.outpLct2_13.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_13.TabIndex = 12;
			this.outpLct2_13.UseVisualStyleBackColor = true;
			this.outpLct2_12.AutoSize = true;
			this.outpLct2_12.Location = new System.Drawing.Point(37, 100);
			this.outpLct2_12.Name = "outpLct2_12";
			this.outpLct2_12.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_12.TabIndex = 11;
			this.outpLct2_12.UseVisualStyleBackColor = true;
			this.outpLct2_10.AutoSize = true;
			this.outpLct2_10.Location = new System.Drawing.Point(37, 82);
			this.outpLct2_10.Name = "outpLct2_10";
			this.outpLct2_10.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_10.TabIndex = 9;
			this.outpLct2_10.UseVisualStyleBackColor = true;
			this.outpLct2_8.AutoSize = true;
			this.outpLct2_8.Location = new System.Drawing.Point(37, 64);
			this.outpLct2_8.Name = "outpLct2_8";
			this.outpLct2_8.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_8.TabIndex = 7;
			this.outpLct2_8.UseVisualStyleBackColor = true;
			this.outpLct2_11.AutoSize = true;
			this.outpLct2_11.Location = new System.Drawing.Point(14, 100);
			this.outpLct2_11.Name = "outpLct2_11";
			this.outpLct2_11.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_11.TabIndex = 10;
			this.outpLct2_11.UseVisualStyleBackColor = true;
			this.outpLct2_9.AutoSize = true;
			this.outpLct2_9.Location = new System.Drawing.Point(14, 82);
			this.outpLct2_9.Name = "outpLct2_9";
			this.outpLct2_9.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_9.TabIndex = 8;
			this.outpLct2_9.UseVisualStyleBackColor = true;
			this.outpLct2_7.AutoSize = true;
			this.outpLct2_7.Location = new System.Drawing.Point(14, 64);
			this.outpLct2_7.Name = "outpLct2_7";
			this.outpLct2_7.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_7.TabIndex = 6;
			this.outpLct2_7.UseVisualStyleBackColor = true;
			this.outpLct2_6.AutoSize = true;
			this.outpLct2_6.Location = new System.Drawing.Point(37, 46);
			this.outpLct2_6.Name = "outpLct2_6";
			this.outpLct2_6.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_6.TabIndex = 5;
			this.outpLct2_6.UseVisualStyleBackColor = true;
			this.outpLct2_4.AutoSize = true;
			this.outpLct2_4.Location = new System.Drawing.Point(37, 28);
			this.outpLct2_4.Name = "outpLct2_4";
			this.outpLct2_4.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_4.TabIndex = 3;
			this.outpLct2_4.UseVisualStyleBackColor = true;
			this.outpLct2_2.AutoSize = true;
			this.outpLct2_2.Location = new System.Drawing.Point(37, 10);
			this.outpLct2_2.Name = "outpLct2_2";
			this.outpLct2_2.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_2.TabIndex = 1;
			this.outpLct2_2.UseVisualStyleBackColor = true;
			this.outpLct2_5.AutoSize = true;
			this.outpLct2_5.Location = new System.Drawing.Point(14, 46);
			this.outpLct2_5.Name = "outpLct2_5";
			this.outpLct2_5.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_5.TabIndex = 4;
			this.outpLct2_5.UseVisualStyleBackColor = true;
			this.outpLct2_3.AutoSize = true;
			this.outpLct2_3.Location = new System.Drawing.Point(14, 28);
			this.outpLct2_3.Name = "outpLct2_3";
			this.outpLct2_3.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_3.TabIndex = 2;
			this.outpLct2_3.UseVisualStyleBackColor = true;
			this.outpLct2_1.AutoSize = true;
			this.outpLct2_1.Checked = true;
			this.outpLct2_1.Location = new System.Drawing.Point(14, 10);
			this.outpLct2_1.Name = "outpLct2_1";
			this.outpLct2_1.Size = new System.Drawing.Size(14, 13);
			this.outpLct2_1.TabIndex = 0;
			this.outpLct2_1.TabStop = true;
			this.outpLct2_1.UseVisualStyleBackColor = true;
			this.panel12.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel12.Controls.Add(this.radioButton5);
			this.panel12.Controls.Add(this.radioButton58);
			this.panel12.Controls.Add(this.radioButton59);
			this.panel12.Controls.Add(this.radioButton60);
			this.panel12.Location = new System.Drawing.Point(6, 32);
			this.panel12.Name = "panel12";
			this.panel12.Size = new System.Drawing.Size(68, 128);
			this.panel12.TabIndex = 1;
			this.radioButton5.AutoSize = true;
			this.radioButton5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton5.Location = new System.Drawing.Point(3, 100);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new System.Drawing.Size(62, 25);
			this.radioButton5.TabIndex = 3;
			this.radioButton5.Text = "21매";
			this.radioButton5.UseVisualStyleBackColor = true;
			this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton5_CheckedChanged);
			this.radioButton58.AutoSize = true;
			this.radioButton58.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton58.Location = new System.Drawing.Point(3, 70);
			this.radioButton58.Name = "radioButton58";
			this.radioButton58.Size = new System.Drawing.Size(62, 25);
			this.radioButton58.TabIndex = 2;
			this.radioButton58.Text = "18매";
			this.radioButton58.UseVisualStyleBackColor = true;
			this.radioButton58.CheckedChanged += new System.EventHandler(this.radioButton58_CheckedChanged);
			this.radioButton59.AutoSize = true;
			this.radioButton59.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton59.Location = new System.Drawing.Point(3, 40);
			this.radioButton59.Name = "radioButton59";
			this.radioButton59.Size = new System.Drawing.Size(62, 25);
			this.radioButton59.TabIndex = 1;
			this.radioButton59.Text = "16매";
			this.radioButton59.UseVisualStyleBackColor = true;
			this.radioButton59.CheckedChanged += new System.EventHandler(this.radioButton59_CheckedChanged);
			this.radioButton60.AutoSize = true;
			this.radioButton60.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton60.Location = new System.Drawing.Point(3, 10);
			this.radioButton60.Name = "radioButton60";
			this.radioButton60.Size = new System.Drawing.Size(62, 25);
			this.radioButton60.TabIndex = 0;
			this.radioButton60.Text = "14매";
			this.radioButton60.UseVisualStyleBackColor = true;
			this.radioButton60.CheckedChanged += new System.EventHandler(this.radioButton60_CheckedChanged);
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label11.Location = new System.Drawing.Point(81, 5);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(74, 21);
			this.label11.TabIndex = 2;
			this.label11.Text = "출력위치";
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label10.Location = new System.Drawing.Point(2, 5);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(74, 21);
			this.label10.TabIndex = 0;
			this.label10.Text = "라벨매수";
			this.panel9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel9.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel9.Controls.Add(this.checkBox2);
			this.panel9.Controls.Add(this.checkBox1);
			this.panel9.Controls.Add(this.checkBox3);
			this.panel9.Controls.Add(this.radioButton39);
			this.panel9.Controls.Add(this.radioButton38);
			this.panel9.Controls.Add(this.radioButton37);
			this.panel9.Controls.Add(this.radioButton36);
			this.panel9.Location = new System.Drawing.Point(256, 12);
			this.panel9.Name = "panel9";
			this.panel9.Size = new System.Drawing.Size(235, 798);
			this.panel9.TabIndex = 1;
			this.panel9.Visible = false;
			this.checkBox2.AutoSize = true;
			this.checkBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox2.Location = new System.Drawing.Point(79, 200);
			this.checkBox2.Name = "checkBox2";
			this.checkBox2.Size = new System.Drawing.Size(131, 25);
			this.checkBox2.TabIndex = 5;
			this.checkBox2.Text = "축원번호 넣기";
			this.checkBox2.UseVisualStyleBackColor = true;
			this.checkBox1.AutoSize = true;
			this.checkBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox1.Location = new System.Drawing.Point(79, 165);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new System.Drawing.Size(131, 25);
			this.checkBox1.TabIndex = 4;
			this.checkBox1.Text = "생일날짜 넣기";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.checkBox3.AutoSize = true;
			this.checkBox3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox3.Location = new System.Drawing.Point(133, 12);
			this.checkBox3.Name = "checkBox3";
			this.checkBox3.Size = new System.Drawing.Size(54, 25);
			this.checkBox3.TabIndex = 6;
			this.checkBox3.Text = "2단";
			this.checkBox3.UseVisualStyleBackColor = true;
			this.radioButton39.AutoSize = true;
			this.radioButton39.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton39.Location = new System.Drawing.Point(10, 130);
			this.radioButton39.Name = "radioButton39";
			this.radioButton39.Size = new System.Drawing.Size(172, 25);
			this.radioButton39.TabIndex = 3;
			this.radioButton39.Text = "A4용지 스티카 라벨";
			this.radioButton39.UseVisualStyleBackColor = true;
			this.radioButton39.CheckedChanged += new System.EventHandler(this.radioButton39_CheckedChanged);
			this.radioButton38.AutoSize = true;
			this.radioButton38.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton38.Location = new System.Drawing.Point(10, 90);
			this.radioButton38.Name = "radioButton38";
			this.radioButton38.Size = new System.Drawing.Size(60, 25);
			this.radioButton38.TabIndex = 2;
			this.radioButton38.Text = "엽서";
			this.radioButton38.UseVisualStyleBackColor = true;
			this.radioButton38.CheckedChanged += new System.EventHandler(this.radioButton38_CheckedChanged);
			this.radioButton37.AutoSize = true;
			this.radioButton37.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton37.Location = new System.Drawing.Point(10, 50);
			this.radioButton37.Name = "radioButton37";
			this.radioButton37.Size = new System.Drawing.Size(108, 25);
			this.radioButton37.TabIndex = 1;
			this.radioButton37.Text = "받는사람만";
			this.radioButton37.UseVisualStyleBackColor = true;
			this.radioButton37.CheckedChanged += new System.EventHandler(this.radioButton37_CheckedChanged);
			this.radioButton36.AutoSize = true;
			this.radioButton36.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton36.Location = new System.Drawing.Point(10, 10);
			this.radioButton36.Name = "radioButton36";
			this.radioButton36.Size = new System.Drawing.Size(76, 25);
			this.radioButton36.TabIndex = 0;
			this.radioButton36.Text = "백봉투";
			this.radioButton36.UseVisualStyleBackColor = true;
			this.radioButton36.CheckedChanged += new System.EventHandler(this.radioButton36_CheckedChanged);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderSize = 0;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(1652, 770);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 40);
			this.button1.TabIndex = 8;
			this.button1.Text = "종 료";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Enabled = false;
			this.button2.FlatAppearance.BorderSize = 0;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(1546, 770);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 40);
			this.button2.TabIndex = 6;
			this.button2.Text = "인 쇄";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Visible = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.FlatAppearance.BorderSize = 0;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(1546, 770);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 40);
			this.button3.TabIndex = 7;
			this.button3.Text = "미리보기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.FlatAppearance.BorderSize = 0;
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(1360, 770);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(130, 40);
			this.button4.TabIndex = 5;
			this.button4.Text = "축하편지 편집";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.button5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.FlatAppearance.BorderSize = 0;
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(1224, 770);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(130, 40);
			this.button5.TabIndex = 4;
			this.button5.Text = "우편봉투 규격";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Visible = false;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(1764, 822);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button5);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.panel10);
			base.Controls.Add(this.panel9);
			base.Controls.Add(this.panel16);
			base.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MinimizeBox = false;
			base.Name = "Prt_Hp1";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Prt_Hp1_FormClosing);
			base.Load += new System.EventHandler(this.Prt_Hp1_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel16.ResumeLayout(false);
			this.panel16.PerformLayout();
			this.panel20.ResumeLayout(false);
			this.panel20.PerformLayout();
			this.panel19.ResumeLayout(false);
			this.panel19.PerformLayout();
			this.panel18.ResumeLayout(false);
			this.panel18.PerformLayout();
			this.panel10.ResumeLayout(false);
			this.panel10.PerformLayout();
			this.panel32.ResumeLayout(false);
			this.panel32.PerformLayout();
			this.panel11.ResumeLayout(false);
			this.panel11.PerformLayout();
			this.panel12.ResumeLayout(false);
			this.panel12.PerformLayout();
			this.panel9.ResumeLayout(false);
			this.panel9.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
