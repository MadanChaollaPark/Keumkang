using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class Hbhhp : PRT_Class
	{
		private Heangsa heangsa = new Heangsa();

		private Main main = new Main();

		private DBControls dbc = new DBControls();

		public static bool frmHbhhp2;

		public static DataSet ds;

		private DataTable dt;

		private MySqlDataReader dr;

		private string ORDERBY = "";

		private string ORDERBY2 = "";

		private string ordername = "";

		private string WHERE1 = "";

		private string WHERE2 = "";

		private int btnClick1 = 1;

		private string qry2 = "";

		private string h_title = "";

		private IContainer components;

		private Label label1;

		private RadioButton radioButton1;

		private RadioButton radioButton2;

		private RadioButton radioButton3;

		private Button button1;

		private Button button2;

		private Button button3;

		private Button button4;

		private Button button5;

		private Panel panel1;

		private RadioButton radioButton8;

		private RadioButton radioButton7;

		private RadioButton radioButton6;

		private RadioButton radioButton5;

		private RadioButton radioButton4;

		private Panel panel2;

		private Button button6;

		private Button button7;

		private Button button8;

		private Label label5;

		private Label label4;

		private Label label3;

		private Label label2;

		private TextBox textBox1;

		private TextBox textBox2;

		private Label label6;

		private TextBox textBox3;

		private TextBox textBox4;

		private Label label7;

		private TextBox textBox5;

		private RadioButton radioButton9;

		private TextBox textBox6;

		private Label label8;

		private TextBox textBox7;

		private RadioButton radioButton10;

		private Label label9;

		private ComboBox comboBox1;

		public Hbhhp()
		{
			InitializeComponent();
		}

		public Hbhhp(Heangsa _heangsa)
		{
			InitializeComponent();
			heangsa = _heangsa;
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

		private void Hbhhp_Load(object sender, EventArgs e)
		{
			button1.BackColor = SystemColors.Info;
			textBox2.Location = new Point(762, 14);
			label6.Location = new Point(875, 14);
			textBox3.Location = new Point(910, 14);
			textBox4.Location = new Point(762, 14);
			label7.Location = new Point(875, 14);
			textBox5.Location = new Point(910, 14);
			textBox6.Location = new Point(762, 14);
			label8.Location = new Point(875, 14);
			textBox7.Location = new Point(910, 14);
			textBox2.Text = "1";
			textBox3.Text = "1";
			textBox6.Text = "1";
			textBox7.Text = "1";
			textBox4.Text = DateTime.Now.ToString("yyyy-MM-dd");
			textBox5.Text = DateTime.Now.ToString("yyyy-MM-dd");
			qry2 = "";
			qry2 = ("select h_title from hmaster where hnum = " + Heangsa.hnum) ?? "";
			h_title = dbc.GetDataValue(qry2);
			comboBox1.Items.Clear();
			for (int i = 2006; i <= 2050; i++)
			{
				comboBox1.Items.Add(i.ToString());
			}
			comboBox1.Text = DateTime.Now.ToString("yyyy");
			comboBox1.DropDownHeight = 107;
		}

		private void Hbhhp_FormClosing(object sender, FormClosingEventArgs e)
		{
			Heangsa.frmHbhhp1 = false;
		}

		private void button8_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				switch (btnClick1)
				{
				case 1:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 2:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu > 0 ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu > 0 and s.sny = " + comboBox1.Text + " ";
					break;
				case 3:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu = 0 ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu = 0 and s.sny = " + comboBox1.Text + " ";
					break;
				case 4:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu > 0 and h.ibkeum > 0 ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu > 0 and s.ibkeum > 0 and s.sny = " + comboBox1.Text + " ";
					break;
				case 5:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.ibkeum = 0 ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.ibkeum = 0 and s.ibkeum > 0 and s.sny = " + comboBox1.Text + " ";
					break;
				}
			}
			else if (radioButton2.Checked)
			{
				switch (btnClick1)
				{
				case 1:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 2:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu > 0 and h.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu > 0 and s.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 3:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu = 0 and h.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu = 0 and s.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 4:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu > 0 and h.ibkeum > 0 and h.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu > 0 and s.ibkeum > 0 and s.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 5:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.ibkeum = 0 and h.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.ibkeum = 0 and s.hsjsno between " + textBox2.Text + " and " + textBox3.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				}
			}
			else if (radioButton3.Checked)
			{
				switch (btnClick1)
				{
				case 1:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' and s.sny = " + comboBox1.Text + " ";
					break;
				case 2:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu > 0 and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu > 0 and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' and s.sny = " + comboBox1.Text + " ";
					break;
				case 3:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu = 0 and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu = 0 and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' and s.sny = " + comboBox1.Text + " ";
					break;
				case 4:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu > 0 and h.ibkeum > 0 and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu > 0 and s.ibkeum > 0 and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' and s.sny = " + comboBox1.Text + " ";
					break;
				case 5:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.ibkeum = 0 and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.ibkeum = 0 and h.e_date between '" + textBox4.Text + "' and '" + textBox5.Text + "' and s.sny = " + comboBox1.Text + " ";
					break;
				}
			}
			else if (radioButton10.Checked)
			{
				switch (btnClick1)
				{
				case 1:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 2:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu > 0 and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu > 0 and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 3:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu = 0 and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu = 0 and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 4:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.misu > 0 and h.ibkeum > 0 and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.misu > 0 and s.ibkeum > 0 and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				case 5:
					WHERE1 = "";
					WHERE1 = "where h.hnum = " + Heangsa.hnum + " and h.ibkeum = 0 and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " ";
					WHERE2 = "";
					WHERE2 = "where s.hnum = " + Heangsa.hnum + " and s.ibkeum = 0 and h.hcode between " + textBox6.Text + " and " + textBox7.Text + " and s.sny = " + comboBox1.Text + " ";
					break;
				}
			}
			if (radioButton4.Checked)
			{
				ORDERBY = "";
				ORDERBY = "order by h.hsjsno";
				ORDERBY2 = "";
				ORDERBY2 = "order by s.hsjsno";
				ordername = "접수번호순";
			}
			else if (radioButton5.Checked)
			{
				ORDERBY = "";
				ORDERBY = "order by h.irum";
				ORDERBY2 = "";
				ORDERBY2 = "order by s.irum";
				ordername = "신청자명순";
			}
			else if (radioButton6.Checked)
			{
				ORDERBY = "";
				ORDERBY = "order by s1.juso";
				ORDERBY2 = "";
				ORDERBY2 = "order by s1.juso";
				ordername = "주소순";
			}
			else if (radioButton7.Checked)
			{
				ORDERBY = "";
				ORDERBY = "order by h.mcode";
				ORDERBY2 = "";
				ORDERBY2 = "order by s.mcode";
				ordername = "축원번호순";
			}
			else if (radioButton8.Checked)
			{
				ORDERBY = "";
				ORDERBY = "order by s2.hwoaju";
				ORDERBY2 = "";
				ORDERBY2 = "order by s2.hwoaju";
				ordername = "화주 성명순";
			}
			else if (radioButton10.Checked)
			{
				ORDERBY = "";
				ORDERBY = "order by h.hcode * 1";
				ORDERBY2 = "";
				ORDERBY2 = "order by h.hcode * 1";
				ordername = "회원번호순";
			}
			ds = new DataSet();
			switch (Heangsa.hb_gubun)
			{
			case 1:
				dt = new DataTable();
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("handphone", typeof(string));
				dt.Columns.Add("hcode", typeof(int));
				dt.Columns.Add("keum", typeof(int));
				dt.Columns.Add("ibkeum", typeof(int));
				dt.Columns.Add("misu", typeof(int));
				dt.Columns.Add("bigo", typeof(string));
				dt.Columns.Add("gido", typeof(string));
				dt.Columns.Add("addbm", typeof(string));
				dt.Columns.Add("juso", typeof(string));
				dt.Columns.Add("bunji", typeof(string));
				dt.Columns.Add("h_title", typeof(string));
				dt.Columns.Add("orderby", typeof(string));
				dt.Columns.Add("e_date", typeof(string));
				qry2 = "";
				qry2 = "select count(*) from haengsa h join sindo2 s2 on h.rcode=s2.rcode join sindo1 s1 on s2.mcode=s1.mcode " + WHERE1 + ORDERBY;
				if (dbc.TBCOUNT(qry2) > 0)
				{
					if (ordername == "접수번호순")
					{
						qry2 = "";
						qry2 = "select h.mcode, h.irum, s1.handphone, h.hsjsno, h.keum, h.ibkeum, h.misu, h.bigo, '', if(s1.addbm = '1', 'X', ''), s1.juso, s1.bunji, h.e_date from haengsa h join sindo2 s2 on h.rcode=s2.rcode join sindo1 s1 on s2.mcode=s1.mcode " + WHERE1 + ORDERBY;
					}
					else
					{
						qry2 = "";
						qry2 = "select h.mcode, h.irum, s1.handphone, h.hcode, h.keum, h.ibkeum, h.misu, h.bigo, '', if(s1.addbm = '1', 'X', ''), s1.juso, s1.bunji, h.e_date from haengsa h join sindo2 s2 on h.rcode=s2.rcode join sindo1 s1 on s2.mcode=s1.mcode " + WHERE1 + ORDERBY;
					}
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), h_title, ordername, dr[12].ToString());
					}
					dr.Close();
					ds.Tables.Add(dt);
					ds.WriteXmlSchema("xml\\Gt_keum1.xml");
					Pre_hbhhp1 pre_hbhhp2 = new Pre_hbhhp1(this);
					if (!frmHbhhp2)
					{
						pre_hbhhp2.TopLevel = true;
						pre_hbhhp2.Owner = Application.OpenForms["Main"];
						pre_hbhhp2.ShowInTaskbar = false;
						pre_hbhhp2.Show();
						frmHbhhp2 = true;
						pre_hbhhp2.Left = Left;
						pre_hbhhp2.Top = Top;
					}
					{
						foreach (Form openForm in Application.OpenForms)
						{
							if (openForm.Name == "Pre_hbhhp1")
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
			case 2:
				dt = new DataTable();
				dt.Columns.Add("mcode", typeof(string));
				dt.Columns.Add("irum", typeof(string));
				dt.Columns.Add("handphone", typeof(string));
				dt.Columns.Add("hcode", typeof(int));
				dt.Columns.Add("keum", typeof(int));
				dt.Columns.Add("ibkeum", typeof(int));
				dt.Columns.Add("misu", typeof(int));
				dt.Columns.Add("bigo", typeof(string));
				dt.Columns.Add("gido", typeof(string));
				dt.Columns.Add("addbm", typeof(string));
				dt.Columns.Add("juso", typeof(string));
				dt.Columns.Add("bunji", typeof(string));
				dt.Columns.Add("e_date", typeof(string));
				dt.Columns.Add("m1", typeof(string));
				dt.Columns.Add("m2", typeof(string));
				dt.Columns.Add("m3", typeof(string));
				dt.Columns.Add("m4", typeof(string));
				dt.Columns.Add("m5", typeof(string));
				dt.Columns.Add("m6", typeof(string));
				dt.Columns.Add("m7", typeof(string));
				dt.Columns.Add("m8", typeof(string));
				dt.Columns.Add("m9", typeof(string));
				dt.Columns.Add("m10", typeof(string));
				dt.Columns.Add("m11", typeof(string));
				dt.Columns.Add("m12", typeof(string));
				dt.Columns.Add("h_title", typeof(string));
				dt.Columns.Add("orderby", typeof(string));
				qry2 = "";
				qry2 = "select count(*) from sunab s join sindo2 s2 on s.rcode = s2.rcode join sindo1 s1 on s2.mcode = s1.mcode join haengsa h on s.hnum = h.hnum and h.rcode = s.rcode " + WHERE2 + ORDERBY2;
				if (dbc.TBCOUNT(qry2) > 0)
				{
					if (ordername == "접수번호순")
					{
						qry2 = "";
						qry2 = "select s.mcode, s.irum, s1.handphone, s.hsjsno, s.keum, s.ibkeum, s.misu, h.bigo, '', if(s1.addbm = '1', 'X', ''), s1.juso, s1.bunji, h.e_date, if(s.m1 = '●', '①', 'X'), if(s.m2 = '●', '②', 'X'), if(s.m3 = '●', '③', 'X'), if(s.m4 = '●', '④', 'X'), if(s.m5 = '●', '⑤', 'X'), if(s.m6 = '●', '⑥', 'X'), if(s.m7 = '●', '⑦', 'X'), if(s.m8 = '●', '⑧', 'X'), if(s.m9 = '●', '⑨', 'X'), if(s.m10 = '●', '⑩', 'X'), if(s.m11 = '●', '⑪', 'X'), if(s.m12 = '●', '⑫', 'X') from sunab s join sindo2 s2 on s.rcode = s2.rcode join sindo1 s1 on s2.mcode = s1.mcode join haengsa h on s.hnum = h.hnum and h.rcode = s.rcode " + WHERE2 + ORDERBY2;
					}
					else
					{
						qry2 = "";
						qry2 = "select s.mcode, s.irum, s1.handphone, h.hcode, s.keum, s.ibkeum, s.misu, h.bigo, '', if(s1.addbm = '1', 'X', ''), s1.juso, s1.bunji, h.e_date, if(s.m1 = '●', '①', 'X'), if(s.m2 = '●', '②', 'X'), if(s.m3 = '●', '③', 'X'), if(s.m4 = '●', '④', 'X'), if(s.m5 = '●', '⑤', 'X'), if(s.m6 = '●', '⑥', 'X'), if(s.m7 = '●', '⑦', 'X'), if(s.m8 = '●', '⑧', 'X'), if(s.m9 = '●', '⑨', 'X'), if(s.m10 = '●', '⑩', 'X'), if(s.m11 = '●', '⑪', 'X'), if(s.m12 = '●', '⑫', 'X') from sunab s join sindo2 s2 on s.rcode = s2.rcode join sindo1 s1 on s2.mcode = s1.mcode join haengsa h on s.hnum = h.hnum and h.rcode = s.rcode " + WHERE2 + ORDERBY2;
					}
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dt.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), dr[10].ToString(), dr[11].ToString(), dr[12].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[16].ToString(), dr[17].ToString(), dr[18].ToString(), dr[19].ToString(), dr[20].ToString(), dr[21].ToString(), dr[22].ToString(), dr[23].ToString(), dr[24].ToString(), h_title, ordername);
					}
					dr.Close();
					ds.Tables.Add(dt);
					ds.WriteXmlSchema("xml\\Gt_keum2.xml");
					Pre_hbhhp1 pre_hbhhp = new Pre_hbhhp1(this);
					if (!frmHbhhp2)
					{
						pre_hbhhp.TopLevel = true;
						pre_hbhhp.Owner = Application.OpenForms["Main"];
						pre_hbhhp.ShowInTaskbar = false;
						pre_hbhhp.Show();
						frmHbhhp2 = true;
						pre_hbhhp.Left = Left;
						pre_hbhhp.Top = Top;
					}
					{
						foreach (Form openForm2 in Application.OpenForms)
						{
							if (openForm2.Name == "Pre_hbhhp1")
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
		}

		private void button1_Click(object sender, EventArgs e)
		{
			button1.BackColor = SystemColors.Info;
			button2.BackColor = SystemColors.Control;
			button3.BackColor = SystemColors.Control;
			button4.BackColor = SystemColors.Control;
			button5.BackColor = SystemColors.Control;
			btnClick1 = 1;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			button1.BackColor = SystemColors.Control;
			button2.BackColor = SystemColors.Info;
			button3.BackColor = SystemColors.Control;
			button4.BackColor = SystemColors.Control;
			button5.BackColor = SystemColors.Control;
			btnClick1 = 2;
		}

		private void button3_Click(object sender, EventArgs e)
		{
			button1.BackColor = SystemColors.Control;
			button2.BackColor = SystemColors.Control;
			button3.BackColor = SystemColors.Info;
			button4.BackColor = SystemColors.Control;
			button5.BackColor = SystemColors.Control;
			btnClick1 = 3;
		}

		private void button4_Click(object sender, EventArgs e)
		{
			button1.BackColor = SystemColors.Control;
			button2.BackColor = SystemColors.Control;
			button3.BackColor = SystemColors.Control;
			button4.BackColor = SystemColors.Info;
			button5.BackColor = SystemColors.Control;
			btnClick1 = 4;
		}

		private void button5_Click(object sender, EventArgs e)
		{
			button1.BackColor = SystemColors.Control;
			button2.BackColor = SystemColors.Control;
			button3.BackColor = SystemColors.Control;
			button4.BackColor = SystemColors.Control;
			button5.BackColor = SystemColors.Info;
			btnClick1 = 5;
		}

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				textBox2.Visible = false;
				label6.Visible = false;
				textBox3.Visible = false;
				textBox4.Visible = false;
				label7.Visible = false;
				textBox5.Visible = false;
				textBox6.Visible = false;
				label8.Visible = false;
				textBox7.Visible = false;
			}
		}

		private void radioButton2_CheckedChanged_1(object sender, EventArgs e)
		{
			if (radioButton2.Checked)
			{
				textBox4.Visible = false;
				label7.Visible = false;
				textBox5.Visible = false;
				textBox6.Visible = false;
				label8.Visible = false;
				textBox7.Visible = false;
				textBox2.Visible = true;
				label6.Visible = true;
				textBox3.Visible = true;
				textBox2.Select();
			}
		}

		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton3.Checked)
			{
				textBox2.Visible = false;
				label6.Visible = false;
				textBox3.Visible = false;
				textBox6.Visible = false;
				label8.Visible = false;
				textBox7.Visible = false;
				textBox4.Visible = true;
				label7.Visible = true;
				textBox5.Visible = true;
				textBox4.Select();
			}
		}

		private void textBox2_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox2_Leave(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(textBox2.Text);
			int num2 = Convert.ToInt32(textBox3.Text);
			if (num > num2)
			{
				textBox3.Text = num.ToString();
			}
		}

		private void textBox3_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox3_Leave(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(textBox2.Text);
			int num2 = Convert.ToInt32(textBox3.Text);
			if (num > num2)
			{
				textBox2.Text = num2.ToString();
			}
		}

		private void textBox4_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox4_Leave(object sender, EventArgs e)
		{
			try
			{
				string text = Strings.Trim(textBox4.Text).Replace(" ", "");
				text = text.Replace("-", "");
				if (Strings.Len(text) == 8)
				{
					textBox4.Text = Strings.Left(text, 4) + "-" + Strings.Mid(text, 5, 2) + "-" + Strings.Mid(text, 7, 2);
				}
				else
				{
					textBox4.Text = DateTime.Now.ToString("yyyy-MM-dd");
				}
				DateTime dateTime = Convert.ToDateTime(textBox4.Text);
				DateTime dateTime2 = Convert.ToDateTime(textBox5.Text);
				if (dateTime > dateTime2)
				{
					textBox5.Text = dateTime.ToString("yyyy-MM-dd");
				}
			}
			catch
			{
				MessageBox.Show("날짜 형식이 맞는지 확인해주세요", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				textBox4.Select();
			}
		}

		private void textBox5_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox5_Leave(object sender, EventArgs e)
		{
			try
			{
				string text = Strings.Trim(textBox5.Text).Replace(" ", "");
				text = text.Replace("-", "");
				if (Strings.Len(text) == 8)
				{
					textBox5.Text = Strings.Left(text, 4) + "-" + Strings.Mid(text, 5, 2) + "-" + Strings.Mid(text, 7, 2);
				}
				else
				{
					textBox5.Text = DateTime.Now.ToString("yyyy-MM-dd");
				}
				DateTime dateTime = Convert.ToDateTime(textBox4.Text);
				DateTime dateTime2 = Convert.ToDateTime(textBox5.Text);
				if (dateTime > dateTime2)
				{
					textBox4.Text = dateTime2.ToString("yyyy-MM-dd");
				}
			}
			catch
			{
				MessageBox.Show("날짜 형식이 맞는지 확인해주세요", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				textBox5.Select();
			}
		}

		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
			{
				e.Handled = true;
			}
		}

		private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
			{
				e.Handled = true;
			}
		}

		private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back) && e.KeyChar != '-')
			{
				e.Handled = true;
			}
		}

		private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back) && e.KeyChar != '-')
			{
				e.Handled = true;
			}
		}

		private void radioButton9_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton9.Checked)
			{
				textBox2.Visible = false;
				label6.Visible = false;
				textBox3.Visible = false;
				textBox4.Visible = false;
				label7.Visible = false;
				textBox5.Visible = false;
				textBox6.Visible = true;
				label8.Visible = true;
				textBox7.Visible = true;
				textBox6.Select();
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

		private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
			{
				e.Handled = true;
			}
		}

		private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
			{
				e.Handled = true;
			}
		}

		private void textBox6_Leave(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(textBox6.Text);
			int num2 = Convert.ToInt32(textBox7.Text);
			if (num > num2)
			{
				textBox7.Text = num.ToString();
			}
		}

		private void textBox7_Leave(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(textBox6.Text);
			int num2 = Convert.ToInt32(textBox7.Text);
			if (num > num2)
			{
				textBox6.Text = num2.ToString();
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
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.panel2 = new System.Windows.Forms.Panel();
			this.button6 = new System.Windows.Forms.Button();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.button7 = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.button8 = new System.Windows.Forms.Button();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.panel1 = new System.Windows.Forms.Panel();
			this.radioButton10 = new System.Windows.Forms.RadioButton();
			this.radioButton8 = new System.Windows.Forms.RadioButton();
			this.radioButton7 = new System.Windows.Forms.RadioButton();
			this.radioButton6 = new System.Windows.Forms.RadioButton();
			this.radioButton5 = new System.Windows.Forms.RadioButton();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.button5 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.label1 = new System.Windows.Forms.Label();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.radioButton9 = new System.Windows.Forms.RadioButton();
			this.textBox6 = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.textBox7 = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.panel2.SuspendLayout();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Location = new System.Drawing.Point(909, 14);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(110, 29);
			this.textBox3.TabIndex = 87;
			this.textBox3.Visible = false;
			this.textBox3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox3_KeyDown);
			this.textBox3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox3_KeyPress);
			this.textBox3.Leave += new System.EventHandler(this.textBox3_Leave);
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.Transparent;
			this.label6.Font = new System.Drawing.Font("휴먼둥근헤드라인", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label6.Location = new System.Drawing.Point(874, 14);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(32, 28);
			this.label6.TabIndex = 86;
			this.label6.Text = "~";
			this.label6.Visible = false;
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Location = new System.Drawing.Point(761, 14);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(110, 29);
			this.textBox2.TabIndex = 85;
			this.textBox2.Visible = false;
			this.textBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox2_KeyDown);
			this.textBox2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
			this.textBox2.Leave += new System.EventHandler(this.textBox2_Leave);
			this.panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel2.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.button6);
			this.panel2.Controls.Add(this.textBox1);
			this.panel2.Controls.Add(this.label5);
			this.panel2.Controls.Add(this.label4);
			this.panel2.Controls.Add(this.label3);
			this.panel2.Controls.Add(this.button7);
			this.panel2.Controls.Add(this.label2);
			this.panel2.Controls.Add(this.button8);
			this.panel2.Location = new System.Drawing.Point(149, 108);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(871, 199);
			this.panel2.TabIndex = 81;
			this.button6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button6.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.FlatAppearance.BorderSize = 0;
			this.button6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button6.ForeColor = System.Drawing.Color.Black;
			this.button6.Location = new System.Drawing.Point(651, 145);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(100, 40);
			this.button6.TabIndex = 82;
			this.button6.Text = "미리보기";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Location = new System.Drawing.Point(152, 38);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(100, 29);
			this.textBox1.TabIndex = 5;
			this.textBox1.Visible = false;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label5.Location = new System.Drawing.Point(50, 75);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(280, 21);
			this.label5.TabIndex = 4;
			this.label5.Text = "페이지 번호를 입력(축원번호가 아님)";
			this.label5.Visible = false;
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(258, 40);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(134, 21);
			this.label4.TabIndex = 3;
			this.label4.Text = "페이지 부터 인쇄";
			this.label4.Visible = false;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(50, 40);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(96, 21);
			this.label3.TabIndex = 2;
			this.label3.Text = "페이지 번호";
			this.label3.Visible = false;
			this.button7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button7.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button7.FlatAppearance.BorderSize = 0;
			this.button7.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button7.ForeColor = System.Drawing.Color.Black;
			this.button7.Location = new System.Drawing.Point(545, 145);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(100, 40);
			this.button7.TabIndex = 83;
			this.button7.Text = "인 쇄";
			this.button7.UseVisualStyleBackColor = false;
			this.button7.Visible = false;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(10, 10);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(166, 21);
			this.label2.TabIndex = 1;
			this.label2.Text = "페이지 연결하여 인쇄";
			this.label2.Visible = false;
			this.button8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button8.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button8.FlatAppearance.BorderSize = 0;
			this.button8.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button8.ForeColor = System.Drawing.Color.Black;
			this.button8.Location = new System.Drawing.Point(757, 145);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(100, 40);
			this.button8.TabIndex = 84;
			this.button8.Text = "종 료";
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.button8_Click);
			this.radioButton3.AutoSize = true;
			this.radioButton3.BackColor = System.Drawing.Color.Transparent;
			this.radioButton3.Location = new System.Drawing.Point(615, 14);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(140, 25);
			this.radioButton3.TabIndex = 3;
			this.radioButton3.Text = "만료일범위설정";
			this.radioButton3.UseVisualStyleBackColor = false;
			this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
			this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.radioButton10);
			this.panel1.Controls.Add(this.radioButton8);
			this.panel1.Controls.Add(this.radioButton7);
			this.panel1.Controls.Add(this.radioButton6);
			this.panel1.Controls.Add(this.radioButton5);
			this.panel1.Controls.Add(this.radioButton4);
			this.panel1.Location = new System.Drawing.Point(13, 108);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(130, 199);
			this.panel1.TabIndex = 80;
			this.radioButton10.AutoSize = true;
			this.radioButton10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton10.Location = new System.Drawing.Point(10, 40);
			this.radioButton10.Name = "radioButton10";
			this.radioButton10.Size = new System.Drawing.Size(108, 25);
			this.radioButton10.TabIndex = 1;
			this.radioButton10.Text = "회원번호순";
			this.radioButton10.UseVisualStyleBackColor = true;
			this.radioButton8.AutoSize = true;
			this.radioButton8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton8.Location = new System.Drawing.Point(10, 160);
			this.radioButton8.Name = "radioButton8";
			this.radioButton8.Size = new System.Drawing.Size(114, 25);
			this.radioButton8.TabIndex = 5;
			this.radioButton8.Text = "화주 성명순";
			this.radioButton8.UseVisualStyleBackColor = true;
			this.radioButton8.Visible = false;
			this.radioButton7.AutoSize = true;
			this.radioButton7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton7.Location = new System.Drawing.Point(10, 130);
			this.radioButton7.Name = "radioButton7";
			this.radioButton7.Size = new System.Drawing.Size(108, 25);
			this.radioButton7.TabIndex = 4;
			this.radioButton7.Text = "축원번호순";
			this.radioButton7.UseVisualStyleBackColor = true;
			this.radioButton6.AutoSize = true;
			this.radioButton6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton6.Location = new System.Drawing.Point(10, 100);
			this.radioButton6.Name = "radioButton6";
			this.radioButton6.Size = new System.Drawing.Size(76, 25);
			this.radioButton6.TabIndex = 3;
			this.radioButton6.Text = "주소순";
			this.radioButton6.UseVisualStyleBackColor = true;
			this.radioButton5.AutoSize = true;
			this.radioButton5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton5.Location = new System.Drawing.Point(10, 70);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new System.Drawing.Size(108, 25);
			this.radioButton5.TabIndex = 2;
			this.radioButton5.Text = "신청자명순";
			this.radioButton5.UseVisualStyleBackColor = true;
			this.radioButton4.AutoSize = true;
			this.radioButton4.Checked = true;
			this.radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton4.Location = new System.Drawing.Point(10, 10);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(108, 25);
			this.radioButton4.TabIndex = 0;
			this.radioButton4.TabStop = true;
			this.radioButton4.Text = "접수번호순";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.button5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.FlatAppearance.BorderColor = System.Drawing.Color.White;
			this.button5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(557, 62);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(130, 40);
			this.button5.TabIndex = 79;
			this.button5.Text = "납부금이~0~원";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.FlatAppearance.BorderColor = System.Drawing.Color.White;
			this.button4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(421, 62);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(130, 40);
			this.button4.TabIndex = 78;
			this.button4.Text = "일부납부 회원";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.FlatAppearance.BorderColor = System.Drawing.Color.White;
			this.button3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(285, 62);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(130, 40);
			this.button3.TabIndex = 77;
			this.button3.Text = "완납회원만";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.FlatAppearance.BorderColor = System.Drawing.Color.White;
			this.button2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(149, 62);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(130, 40);
			this.button2.TabIndex = 76;
			this.button2.Text = "미납회원만";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.White;
			this.button1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(13, 62);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(130, 40);
			this.button1.TabIndex = 75;
			this.button1.Text = "전체회원";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.radioButton2.AutoSize = true;
			this.radioButton2.BackColor = System.Drawing.Color.Transparent;
			this.radioButton2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton2.Location = new System.Drawing.Point(269, 14);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(168, 25);
			this.radioButton2.TabIndex = 2;
			this.radioButton2.Text = "접수번호 범위 설정";
			this.radioButton2.UseVisualStyleBackColor = false;
			this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged_1);
			this.radioButton1.AutoSize = true;
			this.radioButton1.BackColor = System.Drawing.Color.Transparent;
			this.radioButton1.Checked = true;
			this.radioButton1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton1.Location = new System.Drawing.Point(172, 14);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(92, 25);
			this.radioButton1.TabIndex = 1;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "전체인쇄";
			this.radioButton1.UseVisualStyleBackColor = false;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(12, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(144, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "▶회비현황 인쇄";
			this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox4.Location = new System.Drawing.Point(761, 34);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(110, 29);
			this.textBox4.TabIndex = 88;
			this.textBox4.Visible = false;
			this.textBox4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox4_KeyDown);
			this.textBox4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox4_KeyPress);
			this.textBox4.Leave += new System.EventHandler(this.textBox4_Leave);
			this.label7.AutoSize = true;
			this.label7.BackColor = System.Drawing.Color.Transparent;
			this.label7.Font = new System.Drawing.Font("휴먼둥근헤드라인", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label7.Location = new System.Drawing.Point(874, 34);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(32, 28);
			this.label7.TabIndex = 89;
			this.label7.Text = "~";
			this.label7.Visible = false;
			this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox5.Location = new System.Drawing.Point(909, 34);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(110, 29);
			this.textBox5.TabIndex = 90;
			this.textBox5.Visible = false;
			this.textBox5.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox5_KeyDown);
			this.textBox5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox5_KeyPress);
			this.textBox5.Leave += new System.EventHandler(this.textBox5_Leave);
			this.radioButton9.AutoSize = true;
			this.radioButton9.BackColor = System.Drawing.Color.Transparent;
			this.radioButton9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton9.Location = new System.Drawing.Point(442, 14);
			this.radioButton9.Name = "radioButton9";
			this.radioButton9.Size = new System.Drawing.Size(168, 25);
			this.radioButton9.TabIndex = 91;
			this.radioButton9.Text = "회원번호 범위 설정";
			this.radioButton9.UseVisualStyleBackColor = false;
			this.radioButton9.CheckedChanged += new System.EventHandler(this.radioButton9_CheckedChanged);
			this.textBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox6.Location = new System.Drawing.Point(761, 54);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new System.Drawing.Size(110, 29);
			this.textBox6.TabIndex = 92;
			this.textBox6.Visible = false;
			this.textBox6.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox6_KeyDown);
			this.textBox6.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox6_KeyPress);
			this.textBox6.Leave += new System.EventHandler(this.textBox6_Leave);
			this.label8.AutoSize = true;
			this.label8.BackColor = System.Drawing.Color.Transparent;
			this.label8.Font = new System.Drawing.Font("휴먼둥근헤드라인", 20.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label8.Location = new System.Drawing.Point(874, 54);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(32, 28);
			this.label8.TabIndex = 93;
			this.label8.Text = "~";
			this.label8.Visible = false;
			this.textBox7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox7.Location = new System.Drawing.Point(909, 54);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new System.Drawing.Size(110, 29);
			this.textBox7.TabIndex = 94;
			this.textBox7.Visible = false;
			this.textBox7.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox7_KeyDown);
			this.textBox7.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox7_KeyPress);
			this.textBox7.Leave += new System.EventHandler(this.textBox7_Leave);
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label9.Location = new System.Drawing.Point(780, 70);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(134, 21);
			this.label9.TabIndex = 95;
			this.label9.Text = "월회비 년도 선택";
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(920, 67);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(100, 29);
			this.comboBox1.TabIndex = 96;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(1032, 320);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.textBox7);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.textBox6);
			base.Controls.Add(this.radioButton9);
			base.Controls.Add(this.textBox5);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.textBox4);
			base.Controls.Add(this.textBox3);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.button5);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.radioButton3);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.radioButton2);
			base.Controls.Add(this.radioButton1);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Name = "Hbhhp";
			this.Text = "금강장사3.0";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Hbhhp_FormClosing);
			base.Load += new System.EventHandler(this.Hbhhp_Load);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
