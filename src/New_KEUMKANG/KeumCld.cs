using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class KeumCld : FormClass
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		public static DataSet ds;

		private DataTable dt;

		private DataView dv;

		private MySqlDataReader dr;

		private ReportDocument rd = new ReportDocument();

		private string filePath = Application.StartupPath;

		public static bool frmSMSSend1;

		public static bool frmSMSSend2;

		public static bool frmChild1;

		public static int Jea49_Gubun1;

		private string qry1 = "";

		private string qry2 = "";

		private string qry3 = "";

		private string DNO = "";

		private string lcDate = DateTime.Now.ToString("yyyy-MM-dd");

		private string NowDate = DateTime.Now.ToString("yyyy-MM-dd");

		private string cldNo = DateTime.Now.ToString("dd");

		private string no;

		private string temp1 = "";

		private Label[] lbl = new Label[42];

		private Label[] lblm = new Label[42];

		private Label[] lbl2 = new Label[42];

		private int keumcld;

		private int save;

		private int ym1;

		private int yy1;

		private string[] kanji = new string[60];

		private string sad1 = "계임신경기무정병을갑";

		private string sad2 = "해술유신미오사진묘인축자";

		private IContainer components;

		public GroupBox groupBox1;

		private ComboBox comboBox1;

		private Label label13;

		private Button button5;

		private Button button4;

		private GroupBox groupBox2;

		private Button button3;

		private Button button2;

		private TextBox textBox1;

		private DataGridView dataGridView2;

		private Button btn_Next;

		private Button btn_Pre;

		private Label lblMonth;

		private Label lblYear;

		private Label label3;

		private DataGridView dataGridView1;

		private Label label2;

		private DataGridView dataGridView7;

		private Button button1;

		private TextBox textBox2;

		private Label label4;

		private Label label1;

		private Button button6;

		private Button button7;

		private Button button8;

		private Panel panel1;

		private Panel panel2;

		private Label label5;

		private RadioButton radioButton5;

		private RadioButton radioButton4;

		private RadioButton radioButton3;

		private RadioButton radioButton2;

		private RadioButton radioButton1;

		private Button button11;

		private Button button10;

		private Button button9;

		private Panel panel3;

		private Panel panel4;

		private TextBox textBox9;

		private Label label14;

		private TextBox textBox8;

		private Label label12;

		private TextBox textBox7;

		private Label label11;

		private TextBox textBox6;

		private Label label10;

		private TextBox textBox5;

		private Label label9;

		private TextBox textBox4;

		private Label label8;

		private TextBox textBox3;

		private Label label7;

		private Label label6;

		private Button button14;

		private Button button13;

		private Button button12;

		private Panel panel5;

		private Panel panel6;

		private TextBox textBox11;

		private Label label16;

		private TextBox textBox10;

		private Label label15;

		private Panel panel7;

		private Panel panel8;

		private TextBox textBox20;

		private Label label26;

		private TextBox textBox19;

		private Label label25;

		private TextBox textBox18;

		private Label label24;

		private TextBox textBox17;

		private Label label23;

		private TextBox textBox16;

		private Label label22;

		private TextBox textBox15;

		private Label label21;

		private TextBox textBox14;

		private Label label20;

		private TextBox textBox13;

		private Label label19;

		private TextBox textBox12;

		private Label label18;

		private Label label17;

		private Button button17;

		private Button button16;

		private Button button15;

		private Panel panel9;

		private Panel panel10;

		private TextBox textBox22;

		private Label label28;

		private TextBox textBox21;

		private Label label27;

		private Button button18;

		public KeumCld()
		{
			InitializeComponent();
		}

		public KeumCld(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private string 일진계산(string date)
		{
			qry2 = "SELECT (ddkj - 1) ddkj FROM yymmdd WHERE pymd = '" + date + "'";
			return kanji[Convert.ToInt32(dbc.GetDataValue(qry2))];
		}

		private string 음력변환(DateTime dt)
		{
			bool flag = false;
			KoreanLunisolarCalendar koreanLunisolarCalendar = new KoreanLunisolarCalendar();
			int year = koreanLunisolarCalendar.GetYear(dt);
			int num = koreanLunisolarCalendar.GetMonth(dt);
			int dayOfMonth = koreanLunisolarCalendar.GetDayOfMonth(dt);
			if (koreanLunisolarCalendar.GetMonthsInYear(year) > 12)
			{
				flag = koreanLunisolarCalendar.IsLeapMonth(year, num);
				int leapMonth = koreanLunisolarCalendar.GetLeapMonth(year);
				if (num >= leapMonth)
				{
					num--;
				}
			}
			return (flag ? "윤 " : "음 ") + num + "." + dayOfMonth;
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

		private void KeumCld_Load(object sender, EventArgs e)
		{
			for (int i = 0; i <= 5; i++)
			{
				for (int j = 0; j <= 9; j++)
				{
					kanji[i * 10 + j] = Strings.Mid(sad1, 11 - (j + 1), 1);
				}
			}
			for (int k = 0; k <= 4; k++)
			{
				for (int l = 0; l <= 11; l++)
				{
					kanji[k * 12 + l] = kanji[k * 12 + l].ToString() + Strings.Mid(sad2, 13 - (l + 1), 1);
				}
			}
			label2.Text = DateTime.Now.ToString("yyyy-MM-dd dddd") + " 생일자";
			label3.Text = "행사만료현황";
			comboBox1.SelectedIndex = 0;
			DGVF7Load();
			DGVF1Load();
			KeumCLD();
			comboBox1.Visible = true;
			button6.Location = new Point(561, 682);
			button7.Location = new Point(667, 682);
			button8.Location = new Point(455, 682);
			panel1.Location = new Point(218, 192);
			panel3.Location = new Point(404, 99);
			panel7.Location = new Point(404, 53);
			textBox10.Text = DateTime.Now.ToString("yyyy-MM-dd");
			textBox21.Text = DateTime.Now.ToString("yyyy-MM-dd");
			radioButton1.Checked = true;
		}

		private void DGVF7Load()
		{
			int num = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
			int num2 = Convert.ToInt32(DateTime.Now.ToString("MM"));
			int num3 = Convert.ToInt32(DateTime.Now.ToString("dd"));
			string text = num2.ToString();
			string text2 = num3.ToString();
			yy1 = num2 * 100 + num3;
			string str = dbc.yyforym(num.ToString("D4") + "-" + num2.ToString("D2") + "-" + num3.ToString("D2"));
			Convert.ToInt32(Strings.Left(str, 4));
			int num4 = Convert.ToInt32(Strings.Mid(str, 6, 2));
			int num5 = Convert.ToInt32(Strings.Right(str, 2));
			ym1 = num4 * 100 + num5;
			qry1 = "";
			qry1 = "select if(b.gubun=2,'비','') AS '구분', b.mcode as '축원번호', a.daeju as '대주', concat(b.ox, b.irum) as '생일자이름', if(a.addbm=1,'X','') as '\u3000', concat(a.juso, a.bunji) as '주소' from sindo1 a inner join sindo2 b on a.mcode = b.mcode where pm = '양' and mm * 1 = " + text + " and dd * 1 = " + text2 + " or pm = '음' and mm * 1 = '" + num4 + "' and dd * 1 = '" + num5 + "'";
			dataGridView7.DataSource = dbc.GetDataAll(qry1);
			dataGridView7.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView7.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView7.ColumnHeadersHeight = 30;
			dataGridView7.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView7.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView7.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView7.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView7.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView7.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView7.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView7.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView7.Columns[0].Width = 50;
			dataGridView7.Columns[1].Width = 100;
			dataGridView7.Columns[2].Width = 100;
			dataGridView7.Columns[3].Width = 100;
			dataGridView7.Columns[4].Width = 27;
			if (dataGridView7.RowCount >= 14)
			{
				dataGridView7.Columns[5].Width = 373;
			}
			else
			{
				dataGridView7.Columns[5].Width = 390;
			}
		}

		private void DGVF1Load()
		{
			string text = DateTime.Now.ToString("yyyy-MM-dd");
			qry1 = "";
			qry1 = ("select sin2.rcode, hs.h_title as '행사명', sin2.famiry as '관계', sin2.irum as '이름', hs.hcode as '회원번호', if(hs.gubun_cd=1,'동참금','월회비') as '회비구분', hs.keum as '동참금', hs.misu as '미납금', hs.s_date as '시작일', hs.e_date as '만료일', hs.bigo as '비고' from sindo2 sin2 join (select hs.rcode, hs.hcode, hs.keum, hs.misu, hs.s_date, hs.e_date, hs.gido, hs.bigo, hm.h_title, hm.yy, hm.gubun_cd, hm.notice from haengsa hs join hmaster hm on hs.hnum = hm.hnum) hs on sin2.rcode = hs.rcode where hs.notice = '1' and datediff(hs.e_date, '" + text + "') = " + DNO) ?? "";
			dataGridView1.DataSource = dbc.GetDataAll(qry1);
			dataGridView1.Columns[0].Visible = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[8].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[9].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[10].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].Width = 180;
			dataGridView1.Columns[2].Width = 50;
			dataGridView1.Columns[3].Width = 120;
			dataGridView1.Columns[4].Width = 70;
			dataGridView1.Columns[5].Width = 80;
			dataGridView1.Columns[6].Width = 100;
			dataGridView1.Columns[7].Width = 100;
			dataGridView1.Columns[8].Width = 90;
			dataGridView1.Columns[9].Width = 90;
			dataGridView1.Columns[10].Width = 300;
		}

		private void KeumCLD()
		{
			groupBox2.Controls.Clear();
			if (Convert.ToInt32(Strings.Left(lcDate, 4)) < 1911)
			{
				lcDate = "1911-01" + Strings.Right(lcDate, 3);
			}
			else if (Convert.ToInt32(Strings.Left(lcDate, 4)) > 2050)
			{
				lcDate = "2050-12" + Strings.Right(lcDate, 3);
			}
			DateTime dateTime = Convert.ToDateTime(Strings.Left(lcDate, 8) + "01");
			int year = dateTime.Year;
			int month = dateTime.Month;
			string text = DateTime.DaysInMonth(year, month).ToString("D2");
			int num = Convert.ToInt32(Convert.ToDateTime(Strings.Left(lcDate, 8) + text).ToString("dd"));
			string value = dbc.yymmdd_day(dateTime.ToString("yyyy-MM-dd"));
			string text2 = dbc.tjcode_month_gan(dateTime.ToString("yyyy-MM-dd"));
			string text3 = dbc.tjcode_year_gan(dateTime.ToString("yyyy-MM-dd"));
			lblYear.Text = Strings.Left(lcDate, 4) + "년(" + text3 + ")";
			lblMonth.Text = Strings.Mid(lcDate, 6, 2) + "월(" + text2 + ")";
			groupBox2.Controls.Add(lblYear);
			groupBox2.Controls.Add(lblMonth);
			groupBox2.Controls.Add(btn_Pre);
			groupBox2.Controls.Add(btn_Next);
			int num2 = 0;
			int num3 = 0;
			int num4 = 52;
			string[] array = new string[7] { "일", "월", "화", "수", "목", "금", "토" };
			Label[] array2 = new Label[7];
			for (int i = 0; i < 7; i++)
			{
				array2[i] = new Label();
				array2[i].Location = new Point(num3 * 108 + 10, num4);
				array2[i].Size = new Size(109, 30);
				array2[i].Name = "Label" + i;
				array2[i].Font = new Font("맑은 고딕", 10f, FontStyle.Bold);
				array2[i].TextAlign = ContentAlignment.MiddleCenter;
				array2[i].BorderStyle = BorderStyle.FixedSingle;
				array2[i].BackColor = Color.WhiteSmoke;
				array2[i].Text = array[i].ToString();
				array2[i].TabIndex = i;
				groupBox2.Controls.Add(array2[i]);
				num3++;
				groupBox2.Focus();
			}
			int num5 = 7;
			int num6 = 0;
			int num7 = 81;
			int num8 = 6;
			int num9 = 7;
			int num10 = 0;
			int num11 = 100;
			if (num < Convert.ToInt32(cldNo))
			{
				cldNo = Convert.ToString(num);
			}
			for (int j = 0; j < 42; j++)
			{
				if (j == num5)
				{
					num6 = 0;
					num7 += 55;
					lbl[j] = new Label();
					lbl[j].Location = new Point(num6 * 108 + 10, num7);
					lbl[j].Size = new Size(109, 56);
					lbl[j].Name = "Label" + j;
					lbl[j].Font = new Font("맑은 고딕", 11f, FontStyle.Bold);
					lbl[j].BorderStyle = BorderStyle.FixedSingle;
					lbl[j].BackColor = Color.LightSalmon;
					lbl2[j] = new Label();
					lbl2[j].Location = new Point(num6 * 108 + 10 + 26, num7 + 3);
					lbl2[j].Size = new Size(82, 14);
					lbl2[j].Name = "Label" + j;
					lbl2[j].Font = new Font("맑은 고딕", 9f, FontStyle.Bold);
					lbl2[j].BackColor = Color.LightSalmon;
					lbl2[j].TextAlign = ContentAlignment.TopRight;
					num10 = 0;
					num11 += 55;
					lblm[j] = new Label();
					lblm[j].Location = new Point(num10 * 108 + 11, num11);
					lblm[j].Size = new Size(107, 32);
					lblm[j].Name = "lblMemo" + j;
					lblm[j].Font = new Font("맑은 고딕", 9f, FontStyle.Bold);
					lblm[j].BackColor = Color.LightSalmon;
					lblm[j].Cursor = Cursors.Hand;
					string value2 = j.ToString("D2");
					if (Convert.ToInt32(value2) + 1 >= Convert.ToInt32(value) && Convert.ToInt32(value2) + 1 <= num + Convert.ToInt32(value) - 1)
					{
						num2++;
						string text4 = Convert.ToString(num2);
						lbl[j].Font = new Font("맑은 고딕", 11f, FontStyle.Bold);
						lbl[j].Text = text4;
						lbl2[j].Font = new Font("맑은 고딕", 9f, FontStyle.Bold);
						lcDate = Strings.Left(lcDate, 8) + text4;
						lbl2[j].Text = 일진계산(lcDate) + " " + 음력변환(Convert.ToDateTime(lcDate));
						if (dbc.memo_cnt(lcDate) != "")
						{
							lblm[j].TextAlign = ContentAlignment.MiddleRight;
							qry2 = "";
							qry2 = "select head from keumcld where nalja = '" + lcDate + "'";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								Label obj = lblm[j];
								obj.Text = obj.Text + dr[0].ToString() + "\r\n";
							}
							dr.Close();
						}
						else
						{
							lblm[j].Text = "";
						}
					}
					else
					{
						lbl[j].Font = new Font("맑은 고딕", 11f, FontStyle.Bold);
						lbl[j].Text = "";
						lbl2[j].Font = new Font("맑은 고딕", 9f, FontStyle.Bold);
						lbl2[j].Text = "";
						lblm[j].Text = "";
					}
					lbl[j].Click += lbl_Click;
					lblm[j].Click += lbl_Click2;
					lbl[j].DoubleClick += lbl_DoubleClick1;
					lblm[j].DoubleClick += lbl_DoubleClick2;
					lbl2[j].Click += lbl2_Click;
					lbl2[j].DoubleClick += lbl2_DoubleClick1;
					lbl[j].TabIndex = j;
					lblm[j].TabIndex = j;
					lbl2[j].TabIndex = j;
					groupBox2.Controls.Add(lbl[j]);
					groupBox2.Controls.Add(lblm[j]);
					groupBox2.Controls.Add(lbl2[j]);
					num6++;
					num5 += 7;
					num10++;
					num9 += 7;
					lblm[j].BringToFront();
					lbl2[j].BringToFront();
					groupBox2.Focus();
				}
				else
				{
					lbl[j] = new Label();
					lbl[j].Location = new Point(num6 * 108 + 10, num7);
					lbl[j].Size = new Size(109, 56);
					lbl[j].Name = "Label" + j;
					lbl[j].Font = new Font("맑은 고딕", 11f, FontStyle.Bold);
					lbl[j].BorderStyle = BorderStyle.FixedSingle;
					lbl2[j] = new Label();
					lbl2[j].Location = new Point(num6 * 108 + 10 + 26, num7 + 3);
					lbl2[j].Size = new Size(82, 14);
					lbl2[j].Name = "Label" + j;
					lbl2[j].Font = new Font("맑은 고딕", 9f, FontStyle.Bold);
					lbl2[j].TextAlign = ContentAlignment.TopRight;
					lblm[j] = new Label();
					lblm[j].Location = new Point(num10 * 108 + 11, num11);
					lblm[j].Size = new Size(107, 32);
					lblm[j].Name = "lblMemo" + j;
					lblm[j].Font = new Font("맑은 고딕", 9f, FontStyle.Bold);
					lblm[j].Cursor = Cursors.Hand;
					if (j == 0)
					{
						lbl[j].BackColor = Color.LightSalmon;
						lblm[j].BackColor = Color.LightSalmon;
						lbl2[j].BackColor = Color.LightSalmon;
					}
					else if (j == num8)
					{
						lbl[j].BackColor = Color.LightSkyBlue;
						lblm[j].BackColor = Color.LightSkyBlue;
						lbl2[j].BackColor = Color.LightSkyBlue;
						num8 += 7;
					}
					else
					{
						lbl[j].BackColor = Color.White;
						lblm[j].BackColor = Color.White;
						lbl2[j].BackColor = Color.White;
					}
					string value3 = j.ToString("D2");
					if (Convert.ToInt32(value3) + 1 >= Convert.ToInt32(value) && Convert.ToInt32(value3) + 1 <= num + Convert.ToInt32(value) - 1)
					{
						num2++;
						string text5 = Convert.ToString(num2);
						lbl[j].Font = new Font("맑은 고딕", 11f, FontStyle.Bold);
						lbl[j].Text = text5;
						lbl2[j].Font = new Font("맑은 고딕", 9f, FontStyle.Bold);
						lcDate = Strings.Left(lcDate, 8) + text5;
						lbl2[j].Text = 일진계산(lcDate) + " " + 음력변환(Convert.ToDateTime(lcDate));
						if (dbc.memo_cnt(lcDate) != "")
						{
							lblm[j].TextAlign = ContentAlignment.MiddleRight;
							qry2 = "";
							qry2 = "select head from keumcld where nalja = '" + lcDate + "'";
							dr = dbc.GetData(qry2);
							while (dr.Read())
							{
								Label obj2 = lblm[j];
								obj2.Text = obj2.Text + dr[0].ToString() + "\r\n";
							}
							dr.Close();
						}
						else
						{
							lblm[j].Text = "";
						}
					}
					else
					{
						lbl[j].Font = new Font("맑은 고딕", 11f, FontStyle.Bold);
						lbl[j].Text = "";
						lbl2[j].Font = new Font("맑은 고딕", 9f, FontStyle.Bold);
						lbl2[j].Text = "";
						lblm[j].Text = "";
					}
					lbl[j].Click += lbl_Click;
					lblm[j].Click += lbl_Click2;
					lbl[j].DoubleClick += lbl_DoubleClick1;
					lblm[j].DoubleClick += lbl_DoubleClick2;
					lbl2[j].Click += lbl2_Click;
					lbl2[j].DoubleClick += lbl2_DoubleClick1;
					lbl[j].TabIndex = j;
					lblm[j].TabIndex = j;
					lbl2[j].TabIndex = j;
					groupBox2.Controls.Add(lbl[j]);
					groupBox2.Controls.Add(lblm[j]);
					groupBox2.Controls.Add(lbl2[j]);
					num6++;
					num10++;
					lblm[j].BringToFront();
					lbl2[j].BringToFront();
					groupBox2.Focus();
				}
				int num12 = Convert.ToInt32(cldNo);
				if (lbl[j].Text == num12.ToString())
				{
					lbl[j].ForeColor = Color.Red;
					lbl[j].BackColor = Color.Ivory;
					lbl2[j].ForeColor = Color.Red;
					lbl2[j].BackColor = Color.Ivory;
					lblm[j].BackColor = Color.Ivory;
					temp1 = Strings.Left(lcDate, 8) + lbl[j].Text;
				}
				if (save != 1)
				{
					continue;
				}
				for (int k = 0; k < 42; k++)
				{
					switch (k)
					{
					case 0:
					case 7:
					case 14:
					case 21:
					case 28:
					case 35:
						lbl[k].BackColor = Color.LightSalmon;
						lblm[k].BackColor = Color.LightSalmon;
						lbl2[k].BackColor = Color.LightSalmon;
						lbl[k].ForeColor = Color.Black;
						lblm[k].ForeColor = Color.Black;
						lbl2[k].ForeColor = Color.Black;
						break;
					case 6:
					case 13:
					case 20:
					case 27:
					case 34:
					case 41:
						lbl[k].BackColor = Color.LightSkyBlue;
						lblm[k].BackColor = Color.LightSkyBlue;
						lbl2[k].BackColor = Color.LightSkyBlue;
						lbl[k].ForeColor = Color.Black;
						lblm[k].ForeColor = Color.Black;
						lbl2[k].ForeColor = Color.Black;
						break;
					default:
						lbl[k].BackColor = Color.White;
						lblm[k].BackColor = Color.White;
						lbl2[k].BackColor = Color.White;
						lbl[k].ForeColor = Color.Black;
						lblm[k].ForeColor = Color.Black;
						lbl2[k].ForeColor = Color.Black;
						break;
					}
				}
				int num13 = Convert.ToInt32(Strings.Mid(NowDate, 9, Strings.Len(NowDate)));
				for (int l = 0; l < 42; l++)
				{
					if (lbl[l].Text == num13.ToString())
					{
						lbl[l].ForeColor = Color.Red;
						lbl[l].BackColor = Color.Ivory;
						lbl2[l].ForeColor = Color.Red;
						lbl2[l].BackColor = Color.Ivory;
						lblm[l].BackColor = Color.Ivory;
						temp1 = Strings.Left(lcDate, 8) + lbl[l].Text;
					}
				}
			}
			groupBox2.Controls.Add(dataGridView2);
			groupBox2.Controls.Add(textBox1);
			groupBox2.Controls.Add(textBox2);
			groupBox2.Controls.Add(label1);
			groupBox2.Controls.Add(label4);
			groupBox2.Controls.Add(button2);
			groupBox2.Controls.Add(button3);
			groupBox2.Controls.Add(button1);
			groupBox2.Controls.Add(button6);
			groupBox2.Controls.Add(button7);
			groupBox2.Controls.Add(button8);
			groupBox2.Controls.Add(panel1);
			groupBox2.Controls.Add(panel3);
			groupBox2.Controls.Add(panel7);
			groupBox2.Controls.Add(button18);
			NowDate = temp1;
			DGVF2Load();
			Button[] array3 = new Button[7];
			int num14 = 0;
			int num15 = 417;
			for (int m = 0; m < 7; m++)
			{
				array3[m] = new Button();
				array3[m].Location = new Point(num14 * 84 + 95, num15);
				array3[m].Size = new Size(80, 31);
				array3[m].Name = "Button" + m;
				array3[m].Font = new Font("맑은 고딕", 10f);
				array3[m].TabIndex = m;
				groupBox2.Controls.Add(array3[m]);
				num14++;
				array3[m].MouseEnter += mouseEnter;
				array3[m].MouseLeave += mouseLeave;
				groupBox2.Focus();
			}
			array3[0].BackColor = Color.WhiteSmoke;
			array3[1].BackColor = Color.WhiteSmoke;
			array3[2].BackColor = Color.WhiteSmoke;
			array3[3].BackColor = Color.WhiteSmoke;
			array3[4].BackColor = Color.WhiteSmoke;
			array3[5].BackColor = Color.WhiteSmoke;
			array3[6].BackColor = Color.WhiteSmoke;
			array3[0].FlatStyle = FlatStyle.Standard;
			array3[1].FlatStyle = FlatStyle.Standard;
			array3[2].FlatStyle = FlatStyle.Standard;
			array3[3].FlatStyle = FlatStyle.Standard;
			array3[4].FlatStyle = FlatStyle.Standard;
			array3[5].FlatStyle = FlatStyle.Standard;
			array3[6].FlatStyle = FlatStyle.Standard;
			array3[0].FlatAppearance.BorderSize = 0;
			array3[1].FlatAppearance.BorderSize = 0;
			array3[2].FlatAppearance.BorderSize = 0;
			array3[3].FlatAppearance.BorderSize = 0;
			array3[4].FlatAppearance.BorderSize = 0;
			array3[5].FlatAppearance.BorderSize = 0;
			array3[6].FlatAppearance.BorderSize = 0;
			array3[0].Text = "10년전";
			array3[1].Text = "1년전";
			array3[2].Text = "이전달";
			array3[3].Text = "오 늘";
			array3[4].Text = "다음달";
			array3[5].Text = "1년후";
			array3[6].Text = "10년후";
			array3[0].Click += (object senders, EventArgs es) =>
			{
				lcDate = Convert.ToDateTime(lcDate).AddYears(-10).ToString("yyyy-MM-dd");
				KeumCLD();
			};
			array3[1].Click += (object senders, EventArgs es) =>
			{
				lcDate = Convert.ToDateTime(lcDate).AddYears(-1).ToString("yyyy-MM-dd");
				KeumCLD();
			};
			array3[2].Click += (object senders, EventArgs es) =>
			{
				lcDate = Convert.ToDateTime(lcDate).AddMonths(-1).ToString("yyyy-MM-dd");
				KeumCLD();
			};
			array3[3].Click += (object senders, EventArgs es) =>
			{
				lcDate = DateTime.Now.ToString("yyyy-MM-dd");
				NowDate = DateTime.Now.ToString("yyyy-MM-dd");
				KeumCLD();
			};
			array3[4].Click += (object senders, EventArgs es) =>
			{
				lcDate = Convert.ToDateTime(lcDate).AddMonths(1).ToString("yyyy-MM-dd");
				KeumCLD();
			};
			array3[5].Click += (object senders, EventArgs es) =>
			{
				lcDate = Convert.ToDateTime(lcDate).AddYears(1).ToString("yyyy-MM-dd");
				KeumCLD();
			};
			array3[6].Click += (object senders, EventArgs es) =>
			{
				lcDate = Convert.ToDateTime(lcDate).AddYears(10).ToString("yyyy-MM-dd");
				KeumCLD();
			};
		}

		private void mouseEnter(object sender, EventArgs e)
		{
			((Button)sender).Cursor = Cursors.Hand;
		}

		private void mouseLeave(object sender, EventArgs e)
		{
			((Button)sender).Cursor = Cursors.Default;
		}

		private void DGVF2Load()
		{
			qry1 = "";
			qry1 = "select no as '일정', head as '일정 제목' from keumcld where nalja = '" + NowDate + "'";
			dataGridView2.DataSource = dbc.GetDataAll(qry1);
			dataGridView2.Columns[0].Visible = false;
			dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView2.ColumnHeadersHeight = 30;
			dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView2.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView2.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			if (dataGridView2.RowCount >= 11)
			{
				dataGridView2.Columns[1].Width = 741;
			}
			else
			{
				dataGridView2.Columns[1].Width = 758;
			}
			if (dataGridView2.RowCount > 0)
			{
				dataGridView2.Rows[0].Selected = true;
			}
		}

		private void lbl_Click(object sender, EventArgs e)
		{
			Label label = (Label)sender;
			for (int i = 0; i < 42; i++)
			{
				switch (i)
				{
				case 0:
				case 7:
				case 14:
				case 21:
				case 28:
				case 35:
					lbl[i].BackColor = Color.LightSalmon;
					lblm[i].BackColor = Color.LightSalmon;
					lbl2[i].BackColor = Color.LightSalmon;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				case 6:
				case 13:
				case 20:
				case 27:
				case 34:
				case 41:
					lbl[i].BackColor = Color.LightSkyBlue;
					lblm[i].BackColor = Color.LightSkyBlue;
					lbl2[i].BackColor = Color.LightSkyBlue;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				default:
					lbl[i].BackColor = Color.White;
					lblm[i].BackColor = Color.White;
					lbl2[i].BackColor = Color.White;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				}
			}
			label.ForeColor = Color.Red;
			label.BackColor = Color.Ivory;
			lbl2[label.TabIndex].ForeColor = Color.Red;
			lbl2[label.TabIndex].BackColor = Color.Ivory;
			lblm[label.TabIndex].BackColor = Color.Ivory;
			NowDate = Strings.Left(lcDate, 8) + label.Text;
			DGVF2Load();
		}

		private void lbl_Click2(object sender, EventArgs e)
		{
			Label label = (Label)sender;
			for (int i = 0; i < 42; i++)
			{
				switch (i)
				{
				case 0:
				case 7:
				case 14:
				case 21:
				case 28:
				case 35:
					lbl[i].BackColor = Color.LightSalmon;
					lblm[i].BackColor = Color.LightSalmon;
					lbl2[i].BackColor = Color.LightSalmon;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				case 6:
				case 13:
				case 20:
				case 27:
				case 34:
				case 41:
					lbl[i].BackColor = Color.LightSkyBlue;
					lblm[i].BackColor = Color.LightSkyBlue;
					lbl2[i].BackColor = Color.LightSkyBlue;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				default:
					lbl[i].BackColor = Color.White;
					lblm[i].BackColor = Color.White;
					lbl2[i].BackColor = Color.White;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				}
			}
			label.BackColor = Color.Ivory;
			lbl[label.TabIndex].BackColor = Color.Ivory;
			lbl[label.TabIndex].ForeColor = Color.Red;
			lbl2[label.TabIndex].BackColor = Color.Ivory;
			lbl2[label.TabIndex].ForeColor = Color.Red;
			NowDate = Strings.Left(lcDate, 8) + lbl[label.TabIndex].Text;
			DGVF2Load();
		}

		private void lbl2_Click(object sender, EventArgs e)
		{
			Label label = (Label)sender;
			for (int i = 0; i < 42; i++)
			{
				switch (i)
				{
				case 0:
				case 7:
				case 14:
				case 21:
				case 28:
				case 35:
					lbl[i].BackColor = Color.LightSalmon;
					lblm[i].BackColor = Color.LightSalmon;
					lbl2[i].BackColor = Color.LightSalmon;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				case 6:
				case 13:
				case 20:
				case 27:
				case 34:
				case 41:
					lbl[i].BackColor = Color.LightSkyBlue;
					lblm[i].BackColor = Color.LightSkyBlue;
					lbl2[i].BackColor = Color.LightSkyBlue;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				default:
					lbl[i].BackColor = Color.White;
					lblm[i].BackColor = Color.White;
					lbl2[i].BackColor = Color.White;
					lbl[i].ForeColor = Color.Black;
					lblm[i].ForeColor = Color.Black;
					lbl2[i].ForeColor = Color.Black;
					break;
				}
			}
			label.ForeColor = Color.Red;
			label.BackColor = Color.Ivory;
			lblm[label.TabIndex].BackColor = Color.Ivory;
			lbl[label.TabIndex].ForeColor = Color.Red;
			lbl[label.TabIndex].BackColor = Color.Ivory;
			NowDate = Strings.Left(lcDate, 8) + lbl[label.TabIndex].Text;
			DGVF2Load();
		}

		private void lbl_DoubleClick1(object sender, EventArgs e)
		{
			Label label = (Label)sender;
			lcDate = Strings.Left(lcDate, 8) + label.Text;
			dataGridView2.Visible = false;
			textBox1.Visible = true;
			textBox2.Visible = true;
			label1.Visible = true;
			label4.Visible = true;
			button6.Visible = false;
			button7.Visible = false;
			button2.Visible = true;
			button3.Visible = true;
			button8.Visible = false;
			textBox1.Text = "";
			textBox2.Text = "";
			textBox1.Select();
			keumcld = 0;
		}

		private void lbl_DoubleClick2(object sender, EventArgs e)
		{
			dataGridView2.Visible = false;
			textBox1.Visible = true;
			textBox2.Visible = true;
			label1.Visible = true;
			label4.Visible = true;
			button6.Visible = false;
			button7.Visible = false;
			button2.Visible = true;
			button3.Visible = true;
			button8.Visible = false;
			textBox1.Text = "";
			textBox2.Text = "";
			textBox1.Select();
			keumcld = 0;
		}

		private void lbl2_DoubleClick1(object sender, EventArgs e)
		{
			Label label = (Label)sender;
			lcDate = Strings.Left(lcDate, 8) + lbl[label.TabIndex].Text;
			dataGridView2.Visible = false;
			textBox1.Visible = true;
			textBox2.Visible = true;
			label1.Visible = true;
			label4.Visible = true;
			button6.Visible = false;
			button7.Visible = false;
			button2.Visible = true;
			button3.Visible = true;
			button8.Visible = false;
			textBox1.Text = "";
			textBox2.Text = "";
			textBox1.Select();
			keumcld = 0;
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				DNO = "0";
				DGVF1Load();
				break;
			case 1:
				DNO = "1";
				DGVF1Load();
				break;
			case 2:
				DNO = "3";
				DGVF1Load();
				break;
			case 3:
				DNO = "7";
				DGVF1Load();
				break;
			}
		}

		private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex == 6 && e.Value != null && int.TryParse(e.Value.ToString(), out var result))
			{
				e.Value = result.ToString("#,##0");
			}
			if (e.ColumnIndex == 7 && e.Value != null && int.TryParse(e.Value.ToString(), out var result2))
			{
				e.Value = result2.ToString("#,##0");
			}
		}

		private void btn_Pre_Click(object sender, EventArgs e)
		{
			lcDate = Convert.ToDateTime(lcDate).AddMonths(-1).ToString("yyyy-MM-dd");
			KeumCLD();
		}

		private void btn_Next_Click(object sender, EventArgs e)
		{
			lcDate = Convert.ToDateTime(lcDate).AddMonths(1).ToString("yyyy-MM-dd");
			KeumCLD();
		}

		private void dataGridView2_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try
			{
				if (e.Button == MouseButtons.Right)
				{
					dataGridView2.Rows[e.RowIndex].Selected = true;
					string caption = "일정삭제";
					MessageBoxButtons buttons = MessageBoxButtons.YesNo;
					if (MessageBox.Show("일정을 삭제하시겠습니까?", caption, buttons) == DialogResult.Yes)
					{
						no = dataGridView2.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
						qry1 = "";
						qry1 = ("delete from keumcld where no = " + no) ?? "";
						dbc.DataUpdate(qry1);
						DGVF2Load();
						KeumCLD();
					}
				}
			}
			catch (Exception)
			{
			}
		}

		private void dataGridView2_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				no = dataGridView2.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
				dataGridView2.Visible = false;
				textBox1.Visible = true;
				textBox2.Visible = true;
				label1.Visible = true;
				label4.Visible = true;
				button6.Visible = false;
				button7.Visible = false;
				button2.Visible = true;
				button3.Visible = true;
				button8.Visible = false;
				textBox1.Text = dbc.keumcld1(no);
				textBox2.Text = dbc.keumcld2(no);
				textBox2.Select();
				keumcld = 1;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (textBox1.Text == "")
			{
				MessageBox.Show("일정 제목이 입력되지 않았습니다.", "일정저장", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				textBox1.Select();
				return;
			}
			string caption = "일정저장";
			MessageBoxButtons buttons = MessageBoxButtons.YesNo;
			if (MessageBox.Show("일정을 저장하시겠습니까?", caption, buttons, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				string text = textBox1.Text;
				string text2 = textBox2.Text;
				if (keumcld == 0)
				{
					qry1 = "";
					qry1 = "insert into keumcld(nalja,memo,head) values('" + NowDate + "', '" + text2 + "', '" + text + "')";
				}
				else
				{
					qry1 = "";
					qry1 = ("update keumcld set nalja = '" + NowDate + "', memo = '" + text2 + "', head = '" + text + "' where no = " + no) ?? "";
				}
				dbc.DataUpdate(qry1);
				button3.PerformClick();
				DGVF2Load();
				save = 1;
				KeumCLD();
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			dataGridView2.Visible = true;
			textBox1.Visible = false;
			textBox2.Visible = false;
			label1.Visible = false;
			label4.Visible = false;
			button6.Visible = true;
			button7.Visible = true;
			button2.Visible = false;
			button3.Visible = false;
			button8.Visible = true;
		}

		private void button4_Click(object sender, EventArgs e)
		{
			SMS_Send sMS_Send = new SMS_Send(this);
			if (!frmSMSSend1)
			{
				SMS_Send.SMS_SEND_GUBUN = 5;
				SMS_Send.YMYYYUN = 1;
				SMS_Send.YM1 = ym1;
				SMS_Send.YY1 = yy1;
				qry2 = "";
				qry2 = "SET @Rownum = 0";
				qry3 = "";
				qry3 = "select '●' as '해제', @Rownum := @Rownum + 1 as '순서', sin2.mcode as '축원번호', sin2.irum as '이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', if(sin1.addbm = 1, 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소' from sindo2 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.handphone like '01%' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym1 + " and sin1.sms = 1 or sin2.handphone like '01%' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy1 + " and sin1.sms = 1 or sin1.handphone like '01%' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym1 + " and sin1.sms = 1 or sin1.handphone like '01%' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy1 + " and sin1.sms = 1 order by sin2.mcode";
				SMS_Send.QRY1 = qry2;
				SMS_Send.QRY2 = qry3;
				sMS_Send.TopLevel = true;
				sMS_Send.Owner = Application.OpenForms["Main"];
				sMS_Send.ShowInTaskbar = false;
				sMS_Send.Show();
				frmSMSSend1 = true;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "SMS_Send")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			SMS_Send sMS_Send = new SMS_Send(this);
			if (!frmSMSSend2)
			{
				string text = DateTime.Now.ToString("yyyy-MM-dd");
				SMS_Send.SMS_SEND_GUBUN = 6;
				SMS_Send.EDATE = text;
				SMS_Send.DNO = DNO;
				qry2 = "";
				qry2 = "SET @Rownum = 0";
				qry3 = "";
				qry3 = "select '●' as '해제', @Rownum := @Rownum + 1 as '순서', sin2.mcode as '축원번호', sin2.irum as '이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', sin2.handphone as '휴대전화', if(sin2.addbm = 1, 'X', '') as '주소불명', concat(sin2.juso, ' ', sin2.bunji) as '주소' from (select s2.mcode, s2.irum, s2.yy, s2.mm, s2.dd, s2.pm, if(s2.handphone = '', s1.handphone, s2.handphone) as 'handphone', s1.addbm, s1.juso, s1.bunji, s2.rcode from sindo2 s2 inner join sindo1 s1 on s2.mcode = s1.mcode where s2.handphone like '01%' and s1.sms = 1 or s1.handphone like '01%' and s1.sms = 1) sin2 join (select hs.rcode, hs.e_date from haengsa hs join hmaster hm on hs.hnum = hm.hnum) hs on sin2.rcode = hs.rcode where datediff(hs.e_date, '" + text + "') = " + DNO + " order by sin2.mcode";
				SMS_Send.QRY1 = qry2;
				SMS_Send.QRY2 = qry3;
				sMS_Send.TopLevel = true;
				sMS_Send.Owner = Application.OpenForms["Main"];
				sMS_Send.ShowInTaskbar = false;
				sMS_Send.Show();
				frmSMSSend2 = true;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "SMS_Send")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			int selectedIndex = main.tabControl1.SelectedIndex;
			Main.lblc14 = 0;
			int num = main.tabControl1.TabCount - 1;
			main.tabControl1.TabPages.Remove(main.tabControl1.SelectedTab);
			main.tabControl1.Refresh();
			Main.totTappage--;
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
			else
			{
				main.TAB1(main.tabControl1.SelectedTab.Text);
			}
		}

		private void button6_Click(object sender, EventArgs e)
		{
			dataGridView2.Visible = false;
			textBox1.Visible = true;
			textBox2.Visible = true;
			label1.Visible = true;
			label4.Visible = true;
			button6.Visible = false;
			button7.Visible = false;
			button2.Visible = true;
			button3.Visible = true;
			button8.Visible = false;
			textBox1.Text = "";
			textBox2.Text = "";
			textBox1.Select();
			keumcld = 0;
		}

		private void button7_Click(object sender, EventArgs e)
		{
			if (dataGridView2.RowCount > 0)
			{
				string text = "일정을 삭제하시겠습니까?";
				string caption = "일정삭제";
				MessageBoxButtons buttons = MessageBoxButtons.YesNo;
				string text2 = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
				if (MessageBox.Show("[" + text2 + "] " + text, caption, buttons) == DialogResult.Yes)
				{
					no = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					qry1 = "";
					qry1 = ("delete from keumcld where no = " + no) ?? "";
					dbc.DataUpdate(qry1);
					DGVF2Load();
					KeumCLD();
				}
			}
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox2_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void button11_Click(object sender, EventArgs e)
		{
			panel1.Visible = false;
		}

		private void button8_Click(object sender, EventArgs e)
		{
			panel1.BringToFront();
			panel1.Visible = true;
		}

		private void radioButton4_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton4.Checked)
			{
				panel7.Visible = false;
				panel3.BringToFront();
				panel3.Visible = true;
				Jea49_Gubun1 = 4;
				textBox3.Select();
			}
		}

		private void button14_Click(object sender, EventArgs e)
		{
			panel3.Visible = false;
		}

		private void radioButton5_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton5.Checked)
			{
				panel3.Visible = false;
				panel7.BringToFront();
				panel7.Visible = true;
				Jea49_Gubun1 = 5;
				textBox12.Select();
			}
		}

		private void button17_Click(object sender, EventArgs e)
		{
			panel7.Visible = false;
		}

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				panel3.Visible = false;
				panel7.Visible = false;
				Jea49_Gubun1 = 1;
			}
		}

		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton2.Checked)
			{
				panel3.Visible = false;
				panel7.Visible = false;
				Jea49_Gubun1 = 2;
			}
		}

		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton3.Checked)
			{
				panel3.Visible = false;
				panel7.Visible = false;
				Jea49_Gubun1 = 3;
			}
		}

		private void textBox10_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back) && e.KeyChar != '-')
			{
				e.Handled = true;
			}
		}

		private void textBox21_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back) && e.KeyChar != '-')
			{
				e.Handled = true;
			}
		}

		private void textBox10_Leave(object sender, EventArgs e)
		{
			try
			{
				string text = Strings.Trim(textBox10.Text).Replace(" ", "");
				text = text.Replace("-", "");
				if (Strings.Len(text) == 8)
				{
					textBox10.Text = Strings.Left(text, 4) + "-" + Strings.Mid(text, 5, 2) + "-" + Strings.Mid(text, 7, 2);
				}
				else
				{
					textBox10.Text = DateTime.Now.ToString("yyyy-MM-dd");
				}
				Convert.ToDateTime(textBox10.Text);
			}
			catch
			{
				MessageBox.Show("날짜 형식이 맞는지 확인해주세요", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				textBox10.Select();
			}
		}

		private void textBox21_Leave(object sender, EventArgs e)
		{
			try
			{
				string text = Strings.Trim(textBox21.Text).Replace(" ", "");
				text = text.Replace("-", "");
				if (Strings.Len(text) == 8)
				{
					textBox21.Text = Strings.Left(text, 4) + "-" + Strings.Mid(text, 5, 2) + "-" + Strings.Mid(text, 7, 2);
				}
				else
				{
					textBox21.Text = DateTime.Now.ToString("yyyy-MM-dd");
				}
				Convert.ToDateTime(textBox21.Text);
			}
			catch
			{
				MessageBox.Show("날짜 형식이 맞는지 확인해주세요", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				textBox21.Select();
			}
		}

		private void textBox10_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox21_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox11_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox22_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void button12_Click(object sender, EventArgs e)
		{
			DateTime dateTime = Convert.ToDateTime(textBox10.Text);
			string text = textBox11.Text + " 씨댁 49재 일정";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string text9 = "";
			string text10 = "";
			string text11 = "";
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
			text9 = dateTime.AddDays(6.0).ToString("yyyy-MM-dd");
			text10 = dateTime.AddDays(13.0).ToString("yyyy-MM-dd");
			text11 = dateTime.AddDays(20.0).ToString("yyyy-MM-dd");
			text12 = dateTime.AddDays(27.0).ToString("yyyy-MM-dd");
			text13 = dateTime.AddDays(34.0).ToString("yyyy-MM-dd");
			text14 = dateTime.AddDays(41.0).ToString("yyyy-MM-dd");
			text15 = dateTime.AddDays(48.0).ToString("yyyy-MM-dd");
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text9 + "'";
			text16 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text9 + "')";
			text23 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text10 + "'";
			text17 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text10 + "')";
			text24 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text11 + "'";
			text18 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text11 + "')";
			text25 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text12 + "'";
			text19 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text12 + "')";
			text26 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text13 + "'";
			text20 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text13 + "')";
			text27 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text14 + "'";
			text21 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text14 + "')";
			text28 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text15 + "'";
			text22 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text15 + "')";
			text29 = dbc.GetDataValue(qry2);
			text2 = "양력 : " + text9 + " (음)" + text16 + " [" + text23 + "]";
			text3 = "양력 : " + text10 + " (음)" + text17 + " [" + text24 + "]";
			text4 = "양력 : " + text11 + " (음)" + text18 + " [" + text25 + "]";
			text5 = "양력 : " + text12 + " (음)" + text19 + " [" + text26 + "]";
			text6 = "양력 : " + text13 + " (음)" + text20 + " [" + text27 + "]";
			text7 = "양력 : " + text14 + " (음)" + text21 + " [" + text28 + "]";
			text8 = "양력 : " + text15 + " (음)" + text22 + " [" + text29 + "]";
			string text30 = textBox3.Text;
			string text31 = textBox4.Text;
			string text32 = textBox5.Text;
			string text33 = textBox6.Text;
			string text34 = textBox7.Text;
			string text35 = textBox8.Text;
			string text36 = textBox9.Text;
			ds = new DataSet();
			dt = new DataTable();
			dt.Columns.Add("head", typeof(string));
			dt.Columns.Add("gubun", typeof(string));
			dt.Columns.Add("nalja", typeof(string));
			dt.Columns.Add("ready", typeof(string));
			dt.Rows.Add(text, "초재", text2, text30);
			dt.Rows.Add(text, "2재", text3, text31);
			dt.Rows.Add(text, "3재", text4, text32);
			dt.Rows.Add(text, "4재", text5, text33);
			dt.Rows.Add(text, "5재", text6, text34);
			dt.Rows.Add(text, "6재", text7, text35);
			dt.Rows.Add(text, "막재", text8, text36);
			ds.Tables.Add(dt);
			ds.WriteXmlSchema("xml\\Jea49.xml");
			Pre_Jea49 pre_Jea = new Pre_Jea49();
			if (!frmChild1)
			{
				pre_Jea.TopLevel = true;
				pre_Jea.Owner = Application.OpenForms["Main"];
				pre_Jea.ShowInTaskbar = false;
				frmChild1 = true;
				pre_Jea.Show();
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Pre_Jea49")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void button15_Click(object sender, EventArgs e)
		{
			DateTime dateTime = Convert.ToDateTime(textBox21.Text);
			string text = textBox22.Text + " 씨댁 100재 일정";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string text9 = "";
			string text10 = "";
			string text11 = "";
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
			text11 = dateTime.AddDays(2.0).ToString("yyyy-MM-dd");
			text12 = dateTime.AddDays(6.0).ToString("yyyy-MM-dd");
			text13 = dateTime.AddDays(13.0).ToString("yyyy-MM-dd");
			text14 = dateTime.AddDays(20.0).ToString("yyyy-MM-dd");
			text15 = dateTime.AddDays(27.0).ToString("yyyy-MM-dd");
			text16 = dateTime.AddDays(34.0).ToString("yyyy-MM-dd");
			text17 = dateTime.AddDays(41.0).ToString("yyyy-MM-dd");
			text18 = dateTime.AddDays(48.0).ToString("yyyy-MM-dd");
			text19 = dateTime.AddDays(99.0).ToString("yyyy-MM-dd");
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text11 + "'";
			text20 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text11 + "')";
			text29 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text12 + "'";
			text21 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text12 + "')";
			text30 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text13 + "'";
			text22 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text13 + "')";
			text31 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text14 + "'";
			text23 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text14 + "')";
			text32 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text15 + "'";
			text24 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text15 + "')";
			text33 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text16 + "'";
			text25 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text16 + "')";
			text34 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text17 + "'";
			text26 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text17 + "')";
			text35 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text18 + "'";
			text27 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text18 + "')";
			text36 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text19 + "'";
			text28 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text19 + "')";
			text37 = dbc.GetDataValue(qry2);
			text2 = "양력 : " + text11 + " (음)" + text20 + " [" + text29 + "]";
			text3 = "양력 : " + text12 + " (음)" + text21 + " [" + text30 + "]";
			text4 = "양력 : " + text13 + " (음)" + text22 + " [" + text31 + "]";
			text5 = "양력 : " + text14 + " (음)" + text23 + " [" + text32 + "]";
			text6 = "양력 : " + text15 + " (음)" + text24 + " [" + text33 + "]";
			text7 = "양력 : " + text16 + " (음)" + text25 + " [" + text34 + "]";
			text8 = "양력 : " + text17 + " (음)" + text26 + " [" + text35 + "]";
			text9 = "양력 : " + text18 + " (음)" + text27 + " [" + text36 + "]";
			text10 = "양력 : " + text19 + " (음)" + text28 + " [" + text37 + "]";
			string text38 = textBox12.Text;
			string text39 = textBox13.Text;
			string text40 = textBox14.Text;
			string text41 = textBox15.Text;
			string text42 = textBox16.Text;
			string text43 = textBox17.Text;
			string text44 = textBox18.Text;
			string text45 = textBox19.Text;
			string text46 = textBox20.Text;
			ds = new DataSet();
			dt = new DataTable();
			dt.Columns.Add("head", typeof(string));
			dt.Columns.Add("gubun", typeof(string));
			dt.Columns.Add("nalja", typeof(string));
			dt.Columns.Add("ready", typeof(string));
			dt.Rows.Add(text, "반혼재", text2, text38);
			dt.Rows.Add(text, "초재", text3, text39);
			dt.Rows.Add(text, "2재", text4, text40);
			dt.Rows.Add(text, "3재", text5, text41);
			dt.Rows.Add(text, "4재", text6, text42);
			dt.Rows.Add(text, "5재", text7, text43);
			dt.Rows.Add(text, "6재", text8, text44);
			dt.Rows.Add(text, "7재", text9, text45);
			dt.Rows.Add(text, "100재", text10, text46);
			ds.Tables.Add(dt);
			ds.WriteXmlSchema("xml\\Jea100.xml");
			Pre_Jea49 pre_Jea = new Pre_Jea49();
			if (!frmChild1)
			{
				pre_Jea.TopLevel = true;
				pre_Jea.Owner = Application.OpenForms["Main"];
				pre_Jea.ShowInTaskbar = false;
				frmChild1 = true;
				pre_Jea.Show();
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Pre_Jea49")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void button9_Click(object sender, EventArgs e)
		{
			if (Jea49_Gubun1 == 1)
			{
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				string text5 = "";
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + NowDate + "'";
				text2 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + NowDate + "')";
				text3 = dbc.GetDataValue(qry2);
				text = NowDate + "(음)" + text2 + " [" + text3 + "]";
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("memo", typeof(string));
				qry2 = "";
				qry2 = "select nalja, head, memo from keumcld where nalja = '" + NowDate + "' order by no";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					dr[0].ToString();
					text4 = dr[1].ToString();
					text5 = dr[2].ToString();
					dt.Rows.Add(text, text4, text5);
				}
				dr.Close();
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Cld1.xml");
				Pre_Jea49 pre_Jea = new Pre_Jea49();
				if (!frmChild1)
				{
					pre_Jea.TopLevel = true;
					pre_Jea.Owner = Application.OpenForms["Main"];
					pre_Jea.ShowInTaskbar = false;
					frmChild1 = true;
					pre_Jea.Show();
				}
				{
					foreach (Form openForm in Application.OpenForms)
					{
						if (openForm.Name == "Pre_Jea49")
						{
							openForm.Activate();
							break;
						}
					}
					return;
				}
			}
			if (Jea49_Gubun1 == 2)
			{
				DateTime dateTime = Convert.ToDateTime(NowDate);
				string text6 = "";
				string text7 = "";
				string text8 = "";
				string text9 = "";
				string text10 = "";
				string text11 = "";
				string text12 = "";
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("memo", typeof(string));
				text11 = dateTime.AddDays(Convert.ToInt32(DayOfWeek.Sunday) - Convert.ToInt32(dateTime.DayOfWeek)).ToString("yyyy-MM-dd");
				for (int i = 0; i < 7; i++)
				{
					text12 = Convert.ToDateTime(text11).AddDays(i).ToString("yyyy-MM-dd");
					qry2 = "";
					qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text12 + "'";
					text7 = dbc.GetDataValue(qry2);
					qry2 = "";
					qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text12 + "')";
					text8 = dbc.GetDataValue(qry2);
					text6 = text12 + "(음)" + text7 + " [" + text8 + "]";
					qry2 = "";
					qry2 = "select nalja from keumcld where nalja = '" + text12 + "' order by no";
					if (dbc.GetDataValue(qry2) == "")
					{
						dt.Rows.Add(text6, "", "");
					}
					qry2 = "";
					qry2 = "select nalja, head, memo from keumcld where nalja = '" + text12 + "' order by no";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dr[0].ToString();
						text9 = dr[1].ToString();
						text10 = dr[2].ToString();
						dt.Rows.Add(text6, text9, text10);
					}
					dr.Close();
				}
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Cld2.xml");
				Pre_Jea49 pre_Jea2 = new Pre_Jea49();
				if (!frmChild1)
				{
					pre_Jea2.TopLevel = true;
					pre_Jea2.Owner = Application.OpenForms["Main"];
					pre_Jea2.ShowInTaskbar = false;
					frmChild1 = true;
					pre_Jea2.Show();
				}
				{
					foreach (Form openForm2 in Application.OpenForms)
					{
						if (openForm2.Name == "Pre_Jea49")
						{
							openForm2.Activate();
							break;
						}
					}
					return;
				}
			}
			if (Jea49_Gubun1 == 3)
			{
				DateTime dateTime2 = Convert.ToDateTime(NowDate);
				string text13 = "";
				string text14 = "";
				string text15 = "";
				string text16 = "";
				string text17 = "";
				string text18 = "";
				string text19 = "";
				int num = 0;
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("memo", typeof(string));
				text18 = dateTime2.AddDays(1 - dateTime2.Day).ToString("yyyy-MM-dd");
				num = DateTime.DaysInMonth(dateTime2.Year, dateTime2.Month);
				for (int j = 0; j < num; j++)
				{
					text19 = Convert.ToDateTime(text18).AddDays(j).ToString("yyyy-MM-dd");
					qry2 = "";
					qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text19 + "'";
					text14 = dbc.GetDataValue(qry2);
					qry2 = "";
					qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text19 + "')";
					text15 = dbc.GetDataValue(qry2);
					text13 = text19 + "(음)" + text14 + " [" + text15 + "]";
					qry2 = "";
					qry2 = "select nalja from keumcld where nalja = '" + text19 + "' order by no";
					if (dbc.GetDataValue(qry2) == "")
					{
						dt.Rows.Add(text13, "", "");
					}
					qry2 = "";
					qry2 = "select nalja, head, memo from keumcld where nalja = '" + text19 + "' order by no";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dr[0].ToString();
						text16 = dr[1].ToString();
						text17 = dr[2].ToString();
						dt.Rows.Add(text13, text16, text17);
					}
					dr.Close();
				}
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Cld3.xml");
				Pre_Jea49 pre_Jea3 = new Pre_Jea49();
				if (!frmChild1)
				{
					pre_Jea3.TopLevel = true;
					pre_Jea3.Owner = Application.OpenForms["Main"];
					pre_Jea3.ShowInTaskbar = false;
					frmChild1 = true;
					pre_Jea3.Show();
				}
				{
					foreach (Form openForm3 in Application.OpenForms)
					{
						if (openForm3.Name == "Pre_Jea49")
						{
							openForm3.Activate();
							break;
						}
					}
					return;
				}
			}
			if (Jea49_Gubun1 == 4)
			{
				DateTime dateTime3 = Convert.ToDateTime(textBox10.Text);
				string text20 = textBox11.Text + " 씨댁 49재 일정";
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
				string text40 = "";
				string text41 = "";
				string text42 = "";
				string text43 = "";
				string text44 = "";
				string text45 = "";
				string text46 = "";
				string text47 = "";
				string text48 = "";
				text28 = dateTime3.AddDays(6.0).ToString("yyyy-MM-dd");
				text29 = dateTime3.AddDays(13.0).ToString("yyyy-MM-dd");
				text30 = dateTime3.AddDays(20.0).ToString("yyyy-MM-dd");
				text31 = dateTime3.AddDays(27.0).ToString("yyyy-MM-dd");
				text32 = dateTime3.AddDays(34.0).ToString("yyyy-MM-dd");
				text33 = dateTime3.AddDays(41.0).ToString("yyyy-MM-dd");
				text34 = dateTime3.AddDays(48.0).ToString("yyyy-MM-dd");
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text28 + "'";
				text35 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text28 + "')";
				text42 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text29 + "'";
				text36 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text29 + "')";
				text43 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text30 + "'";
				text37 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text30 + "')";
				text44 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text31 + "'";
				text38 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text31 + "')";
				text45 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text32 + "'";
				text39 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text32 + "')";
				text46 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text33 + "'";
				text40 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text33 + "')";
				text47 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text34 + "'";
				text41 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text34 + "')";
				text48 = dbc.GetDataValue(qry2);
				text21 = "양력 : " + text28 + " (음)" + text35 + " [" + text42 + "]";
				text22 = "양력 : " + text29 + " (음)" + text36 + " [" + text43 + "]";
				text23 = "양력 : " + text30 + " (음)" + text37 + " [" + text44 + "]";
				text24 = "양력 : " + text31 + " (음)" + text38 + " [" + text45 + "]";
				text25 = "양력 : " + text32 + " (음)" + text39 + " [" + text46 + "]";
				text26 = "양력 : " + text33 + " (음)" + text40 + " [" + text47 + "]";
				text27 = "양력 : " + text34 + " (음)" + text41 + " [" + text48 + "]";
				string text49 = textBox3.Text;
				string text50 = textBox4.Text;
				string text51 = textBox5.Text;
				string text52 = textBox6.Text;
				string text53 = textBox7.Text;
				string text54 = textBox8.Text;
				string text55 = textBox9.Text;
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("gubun", typeof(string));
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("ready", typeof(string));
				dt.Rows.Add(text20, "초재", text21, text49);
				dt.Rows.Add(text20, "2재", text22, text50);
				dt.Rows.Add(text20, "3재", text23, text51);
				dt.Rows.Add(text20, "4재", text24, text52);
				dt.Rows.Add(text20, "5재", text25, text53);
				dt.Rows.Add(text20, "6재", text26, text54);
				dt.Rows.Add(text20, "막재", text27, text55);
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Jea49.xml");
				Pre_Jea49 pre_Jea4 = new Pre_Jea49();
				if (!frmChild1)
				{
					pre_Jea4.TopLevel = true;
					pre_Jea4.Owner = Application.OpenForms["Main"];
					pre_Jea4.ShowInTaskbar = false;
					frmChild1 = true;
					pre_Jea4.Show();
				}
				{
					foreach (Form openForm4 in Application.OpenForms)
					{
						if (openForm4.Name == "Pre_Jea49")
						{
							openForm4.Activate();
							break;
						}
					}
					return;
				}
			}
			if (Jea49_Gubun1 != 5)
			{
				return;
			}
			DateTime dateTime4 = Convert.ToDateTime(textBox21.Text);
			string text56 = textBox22.Text + " 씨댁 100재 일정";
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
			string text77 = "";
			string text78 = "";
			string text79 = "";
			string text80 = "";
			string text81 = "";
			string text82 = "";
			string text83 = "";
			string text84 = "";
			string text85 = "";
			string text86 = "";
			string text87 = "";
			string text88 = "";
			string text89 = "";
			string text90 = "";
			string text91 = "";
			string text92 = "";
			text66 = dateTime4.AddDays(2.0).ToString("yyyy-MM-dd");
			text67 = dateTime4.AddDays(6.0).ToString("yyyy-MM-dd");
			text68 = dateTime4.AddDays(13.0).ToString("yyyy-MM-dd");
			text69 = dateTime4.AddDays(20.0).ToString("yyyy-MM-dd");
			text70 = dateTime4.AddDays(27.0).ToString("yyyy-MM-dd");
			text71 = dateTime4.AddDays(34.0).ToString("yyyy-MM-dd");
			text72 = dateTime4.AddDays(41.0).ToString("yyyy-MM-dd");
			text73 = dateTime4.AddDays(48.0).ToString("yyyy-MM-dd");
			text74 = dateTime4.AddDays(99.0).ToString("yyyy-MM-dd");
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text66 + "'";
			text75 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text66 + "')";
			text84 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text67 + "'";
			text76 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text67 + "')";
			text85 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text68 + "'";
			text77 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text68 + "')";
			text86 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text69 + "'";
			text78 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text69 + "')";
			text87 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text70 + "'";
			text79 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text70 + "')";
			text88 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text71 + "'";
			text80 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text71 + "')";
			text89 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text72 + "'";
			text81 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text72 + "')";
			text90 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text73 + "'";
			text82 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text73 + "')";
			text91 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text74 + "'";
			text83 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text74 + "')";
			text92 = dbc.GetDataValue(qry2);
			text57 = "양력 : " + text66 + " (음)" + text75 + " [" + text84 + "]";
			text58 = "양력 : " + text67 + " (음)" + text76 + " [" + text85 + "]";
			text59 = "양력 : " + text68 + " (음)" + text77 + " [" + text86 + "]";
			text60 = "양력 : " + text69 + " (음)" + text78 + " [" + text87 + "]";
			text61 = "양력 : " + text70 + " (음)" + text79 + " [" + text88 + "]";
			text62 = "양력 : " + text71 + " (음)" + text80 + " [" + text89 + "]";
			text63 = "양력 : " + text72 + " (음)" + text81 + " [" + text90 + "]";
			text64 = "양력 : " + text73 + " (음)" + text82 + " [" + text91 + "]";
			text65 = "양력 : " + text74 + " (음)" + text83 + " [" + text92 + "]";
			string text93 = textBox12.Text;
			string text94 = textBox13.Text;
			string text95 = textBox14.Text;
			string text96 = textBox15.Text;
			string text97 = textBox16.Text;
			string text98 = textBox17.Text;
			string text99 = textBox18.Text;
			string text100 = textBox19.Text;
			string text101 = textBox20.Text;
			ds = new DataSet();
			dt = new DataTable();
			dt.Columns.Add("head", typeof(string));
			dt.Columns.Add("gubun", typeof(string));
			dt.Columns.Add("nalja", typeof(string));
			dt.Columns.Add("ready", typeof(string));
			dt.Rows.Add(text56, "반혼재", text57, text93);
			dt.Rows.Add(text56, "초재", text58, text94);
			dt.Rows.Add(text56, "2재", text59, text95);
			dt.Rows.Add(text56, "3재", text60, text96);
			dt.Rows.Add(text56, "4재", text61, text97);
			dt.Rows.Add(text56, "5재", text62, text98);
			dt.Rows.Add(text56, "6재", text63, text99);
			dt.Rows.Add(text56, "7재", text64, text100);
			dt.Rows.Add(text56, "100재", text65, text101);
			ds.Tables.Add(dt);
			ds.WriteXmlSchema("xml\\Jea100.xml");
			Pre_Jea49 pre_Jea5 = new Pre_Jea49();
			if (!frmChild1)
			{
				pre_Jea5.TopLevel = true;
				pre_Jea5.Owner = Application.OpenForms["Main"];
				pre_Jea5.ShowInTaskbar = false;
				frmChild1 = true;
				pre_Jea5.Show();
			}
			foreach (Form openForm5 in Application.OpenForms)
			{
				if (openForm5.Name == "Pre_Jea49")
				{
					openForm5.Activate();
					break;
				}
			}
		}

		private void button10_Click(object sender, EventArgs e)
		{
			if (Jea49_Gubun1 == 1)
			{
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				string text5 = "";
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + NowDate + "'";
				text2 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + NowDate + "')";
				text3 = dbc.GetDataValue(qry2);
				text = NowDate + "(음)" + text2 + " [" + text3 + "]";
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("memo", typeof(string));
				qry2 = "";
				qry2 = "select nalja, head, memo from keumcld where nalja = '" + NowDate + "' order by no";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					dr[0].ToString();
					text4 = dr[1].ToString();
					text5 = dr[2].ToString();
					dt.Rows.Add(text, text4, text5);
				}
				dr.Close();
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Cld1.xml");
			}
			else if (Jea49_Gubun1 == 2)
			{
				DateTime dateTime = Convert.ToDateTime(NowDate);
				string text6 = "";
				string text7 = "";
				string text8 = "";
				string text9 = "";
				string text10 = "";
				string text11 = "";
				string text12 = "";
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("memo", typeof(string));
				text11 = dateTime.AddDays(Convert.ToInt32(DayOfWeek.Sunday) - Convert.ToInt32(dateTime.DayOfWeek)).ToString("yyyy-MM-dd");
				for (int i = 0; i < 7; i++)
				{
					text12 = Convert.ToDateTime(text11).AddDays(i).ToString("yyyy-MM-dd");
					qry2 = "";
					qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text12 + "'";
					text7 = dbc.GetDataValue(qry2);
					qry2 = "";
					qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text12 + "')";
					text8 = dbc.GetDataValue(qry2);
					text6 = text12 + "(음)" + text7 + " [" + text8 + "]";
					qry2 = "";
					qry2 = "select nalja from keumcld where nalja = '" + text12 + "' order by no";
					if (dbc.GetDataValue(qry2) == "")
					{
						dt.Rows.Add(text6, "", "");
					}
					qry2 = "";
					qry2 = "select nalja, head, memo from keumcld where nalja = '" + text12 + "' order by no";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dr[0].ToString();
						text9 = dr[1].ToString();
						text10 = dr[2].ToString();
						dt.Rows.Add(text6, text9, text10);
					}
					dr.Close();
				}
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Cld2.xml");
			}
			else if (Jea49_Gubun1 == 3)
			{
				DateTime dateTime2 = Convert.ToDateTime(NowDate);
				string text13 = "";
				string text14 = "";
				string text15 = "";
				string text16 = "";
				string text17 = "";
				string text18 = "";
				string text19 = "";
				int num = 0;
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("memo", typeof(string));
				text18 = dateTime2.AddDays(1 - dateTime2.Day).ToString("yyyy-MM-dd");
				num = DateTime.DaysInMonth(dateTime2.Year, dateTime2.Month);
				for (int j = 0; j < num; j++)
				{
					text19 = Convert.ToDateTime(text18).AddDays(j).ToString("yyyy-MM-dd");
					qry2 = "";
					qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text19 + "'";
					text14 = dbc.GetDataValue(qry2);
					qry2 = "";
					qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text19 + "')";
					text15 = dbc.GetDataValue(qry2);
					text13 = text19 + "(음)" + text14 + " [" + text15 + "]";
					qry2 = "";
					qry2 = "select nalja from keumcld where nalja = '" + text19 + "' order by no";
					if (dbc.GetDataValue(qry2) == "")
					{
						dt.Rows.Add(text13, "", "");
					}
					qry2 = "";
					qry2 = "select nalja, head, memo from keumcld where nalja = '" + text19 + "' order by no";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						dr[0].ToString();
						text16 = dr[1].ToString();
						text17 = dr[2].ToString();
						dt.Rows.Add(text13, text16, text17);
					}
					dr.Close();
				}
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Cld3.xml");
			}
			else if (Jea49_Gubun1 == 4)
			{
				DateTime dateTime3 = Convert.ToDateTime(textBox10.Text);
				string text20 = textBox11.Text + " 씨댁 49재 일정";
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
				string text40 = "";
				string text41 = "";
				string text42 = "";
				string text43 = "";
				string text44 = "";
				string text45 = "";
				string text46 = "";
				string text47 = "";
				string text48 = "";
				text28 = dateTime3.AddDays(6.0).ToString("yyyy-MM-dd");
				text29 = dateTime3.AddDays(13.0).ToString("yyyy-MM-dd");
				text30 = dateTime3.AddDays(20.0).ToString("yyyy-MM-dd");
				text31 = dateTime3.AddDays(27.0).ToString("yyyy-MM-dd");
				text32 = dateTime3.AddDays(34.0).ToString("yyyy-MM-dd");
				text33 = dateTime3.AddDays(41.0).ToString("yyyy-MM-dd");
				text34 = dateTime3.AddDays(48.0).ToString("yyyy-MM-dd");
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text28 + "'";
				text35 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text28 + "')";
				text42 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text29 + "'";
				text36 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text29 + "')";
				text43 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text30 + "'";
				text37 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text30 + "')";
				text44 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text31 + "'";
				text38 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text31 + "')";
				text45 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text32 + "'";
				text39 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text32 + "')";
				text46 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text33 + "'";
				text40 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text33 + "')";
				text47 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text34 + "'";
				text41 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text34 + "')";
				text48 = dbc.GetDataValue(qry2);
				text21 = "양력 : " + text28 + " (음)" + text35 + " [" + text42 + "]";
				text22 = "양력 : " + text29 + " (음)" + text36 + " [" + text43 + "]";
				text23 = "양력 : " + text30 + " (음)" + text37 + " [" + text44 + "]";
				text24 = "양력 : " + text31 + " (음)" + text38 + " [" + text45 + "]";
				text25 = "양력 : " + text32 + " (음)" + text39 + " [" + text46 + "]";
				text26 = "양력 : " + text33 + " (음)" + text40 + " [" + text47 + "]";
				text27 = "양력 : " + text34 + " (음)" + text41 + " [" + text48 + "]";
				string text49 = textBox3.Text;
				string text50 = textBox4.Text;
				string text51 = textBox5.Text;
				string text52 = textBox6.Text;
				string text53 = textBox7.Text;
				string text54 = textBox8.Text;
				string text55 = textBox9.Text;
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("gubun", typeof(string));
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("ready", typeof(string));
				dt.Rows.Add(text20, "초재", text21, text49);
				dt.Rows.Add(text20, "2재", text22, text50);
				dt.Rows.Add(text20, "3재", text23, text51);
				dt.Rows.Add(text20, "4재", text24, text52);
				dt.Rows.Add(text20, "5재", text25, text53);
				dt.Rows.Add(text20, "6재", text26, text54);
				dt.Rows.Add(text20, "막재", text27, text55);
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Jea49.xml");
			}
			else if (Jea49_Gubun1 == 5)
			{
				DateTime dateTime4 = Convert.ToDateTime(textBox21.Text);
				string text56 = textBox22.Text + " 씨댁 100재 일정";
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
				string text77 = "";
				string text78 = "";
				string text79 = "";
				string text80 = "";
				string text81 = "";
				string text82 = "";
				string text83 = "";
				string text84 = "";
				string text85 = "";
				string text86 = "";
				string text87 = "";
				string text88 = "";
				string text89 = "";
				string text90 = "";
				string text91 = "";
				string text92 = "";
				text66 = dateTime4.AddDays(2.0).ToString("yyyy-MM-dd");
				text67 = dateTime4.AddDays(6.0).ToString("yyyy-MM-dd");
				text68 = dateTime4.AddDays(13.0).ToString("yyyy-MM-dd");
				text69 = dateTime4.AddDays(20.0).ToString("yyyy-MM-dd");
				text70 = dateTime4.AddDays(27.0).ToString("yyyy-MM-dd");
				text71 = dateTime4.AddDays(34.0).ToString("yyyy-MM-dd");
				text72 = dateTime4.AddDays(41.0).ToString("yyyy-MM-dd");
				text73 = dateTime4.AddDays(48.0).ToString("yyyy-MM-dd");
				text74 = dateTime4.AddDays(99.0).ToString("yyyy-MM-dd");
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text66 + "'";
				text75 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text66 + "')";
				text84 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text67 + "'";
				text76 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text67 + "')";
				text85 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text68 + "'";
				text77 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text68 + "')";
				text86 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text69 + "'";
				text78 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text69 + "')";
				text87 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text70 + "'";
				text79 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text70 + "')";
				text88 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text71 + "'";
				text80 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text71 + "')";
				text89 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text72 + "'";
				text81 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text72 + "')";
				text90 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text73 + "'";
				text82 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text73 + "')";
				text91 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text74 + "'";
				text83 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text74 + "')";
				text92 = dbc.GetDataValue(qry2);
				text57 = "양력 : " + text66 + " (음)" + text75 + " [" + text84 + "]";
				text58 = "양력 : " + text67 + " (음)" + text76 + " [" + text85 + "]";
				text59 = "양력 : " + text68 + " (음)" + text77 + " [" + text86 + "]";
				text60 = "양력 : " + text69 + " (음)" + text78 + " [" + text87 + "]";
				text61 = "양력 : " + text70 + " (음)" + text79 + " [" + text88 + "]";
				text62 = "양력 : " + text71 + " (음)" + text80 + " [" + text89 + "]";
				text63 = "양력 : " + text72 + " (음)" + text81 + " [" + text90 + "]";
				text64 = "양력 : " + text73 + " (음)" + text82 + " [" + text91 + "]";
				text65 = "양력 : " + text74 + " (음)" + text83 + " [" + text92 + "]";
				string text93 = textBox12.Text;
				string text94 = textBox13.Text;
				string text95 = textBox14.Text;
				string text96 = textBox15.Text;
				string text97 = textBox16.Text;
				string text98 = textBox17.Text;
				string text99 = textBox18.Text;
				string text100 = textBox19.Text;
				string text101 = textBox20.Text;
				ds = new DataSet();
				dt = new DataTable();
				dt.Columns.Add("head", typeof(string));
				dt.Columns.Add("gubun", typeof(string));
				dt.Columns.Add("nalja", typeof(string));
				dt.Columns.Add("ready", typeof(string));
				dt.Rows.Add(text56, "반혼재", text57, text93);
				dt.Rows.Add(text56, "초재", text58, text94);
				dt.Rows.Add(text56, "2재", text59, text95);
				dt.Rows.Add(text56, "3재", text60, text96);
				dt.Rows.Add(text56, "4재", text61, text97);
				dt.Rows.Add(text56, "5재", text62, text98);
				dt.Rows.Add(text56, "6재", text63, text99);
				dt.Rows.Add(text56, "7재", text64, text100);
				dt.Rows.Add(text56, "100재", text65, text101);
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\Jea100.xml");
			}
			switch (Jea49_Gubun1)
			{
			case 1:
				dv = ds.Tables[0].DefaultView;
				filePath += "\\report\\Cld1.rpt";
				rd.Load(filePath);
				rd.SetDataSource(dv);
				rd.PrintToPrinter(1, collated: false, 0, 0);
				break;
			case 2:
				dv = ds.Tables[0].DefaultView;
				filePath += "\\report\\Cld2.rpt";
				rd.Load(filePath);
				rd.SetDataSource(dv);
				rd.PrintToPrinter(1, collated: false, 0, 0);
				break;
			case 3:
				dv = ds.Tables[0].DefaultView;
				filePath += "\\report\\Cld3.rpt";
				rd.Load(filePath);
				rd.SetDataSource(dv);
				rd.PrintToPrinter(1, collated: false, 0, 0);
				break;
			case 4:
				dv = ds.Tables[0].DefaultView;
				filePath += "\\report\\Jea49.rpt";
				rd.Load(filePath);
				rd.SetDataSource(dv);
				rd.PrintToPrinter(1, collated: false, 0, 0);
				break;
			case 5:
				dv = ds.Tables[0].DefaultView;
				filePath += "\\report\\Jea100.rpt";
				rd.Load(filePath);
				rd.SetDataSource(dv);
				rd.PrintToPrinter(1, collated: false, 0, 0);
				break;
			}
		}

		private void button16_Click(object sender, EventArgs e)
		{
			DateTime dateTime = Convert.ToDateTime(textBox21.Text);
			string text = textBox22.Text + " 씨댁 100재 일정";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string text9 = "";
			string text10 = "";
			string text11 = "";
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
			text11 = dateTime.AddDays(2.0).ToString("yyyy-MM-dd");
			text12 = dateTime.AddDays(6.0).ToString("yyyy-MM-dd");
			text13 = dateTime.AddDays(13.0).ToString("yyyy-MM-dd");
			text14 = dateTime.AddDays(20.0).ToString("yyyy-MM-dd");
			text15 = dateTime.AddDays(27.0).ToString("yyyy-MM-dd");
			text16 = dateTime.AddDays(34.0).ToString("yyyy-MM-dd");
			text17 = dateTime.AddDays(41.0).ToString("yyyy-MM-dd");
			text18 = dateTime.AddDays(48.0).ToString("yyyy-MM-dd");
			text19 = dateTime.AddDays(99.0).ToString("yyyy-MM-dd");
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text11 + "'";
			text20 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text11 + "')";
			text29 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text12 + "'";
			text21 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text12 + "')";
			text30 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text13 + "'";
			text22 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text13 + "')";
			text31 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text14 + "'";
			text23 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text14 + "')";
			text32 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text15 + "'";
			text24 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text15 + "')";
			text33 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text16 + "'";
			text25 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text16 + "')";
			text34 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text17 + "'";
			text26 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text17 + "')";
			text35 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text18 + "'";
			text27 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text18 + "')";
			text36 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text19 + "'";
			text28 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text19 + "')";
			text37 = dbc.GetDataValue(qry2);
			text2 = "양력 : " + text11 + " (음)" + text20 + " [" + text29 + "]";
			text3 = "양력 : " + text12 + " (음)" + text21 + " [" + text30 + "]";
			text4 = "양력 : " + text13 + " (음)" + text22 + " [" + text31 + "]";
			text5 = "양력 : " + text14 + " (음)" + text23 + " [" + text32 + "]";
			text6 = "양력 : " + text15 + " (음)" + text24 + " [" + text33 + "]";
			text7 = "양력 : " + text16 + " (음)" + text25 + " [" + text34 + "]";
			text8 = "양력 : " + text17 + " (음)" + text26 + " [" + text35 + "]";
			text9 = "양력 : " + text18 + " (음)" + text27 + " [" + text36 + "]";
			text10 = "양력 : " + text19 + " (음)" + text28 + " [" + text37 + "]";
			string text38 = textBox12.Text;
			string text39 = textBox13.Text;
			string text40 = textBox14.Text;
			string text41 = textBox15.Text;
			string text42 = textBox16.Text;
			string text43 = textBox17.Text;
			string text44 = textBox18.Text;
			string text45 = textBox19.Text;
			string text46 = textBox20.Text;
			ds = new DataSet();
			dt = new DataTable();
			dt.Columns.Add("head", typeof(string));
			dt.Columns.Add("gubun", typeof(string));
			dt.Columns.Add("nalja", typeof(string));
			dt.Columns.Add("ready", typeof(string));
			dt.Rows.Add(text, "반혼재", text2, text38);
			dt.Rows.Add(text, "초재", text3, text39);
			dt.Rows.Add(text, "2재", text4, text40);
			dt.Rows.Add(text, "3재", text5, text41);
			dt.Rows.Add(text, "4재", text6, text42);
			dt.Rows.Add(text, "5재", text7, text43);
			dt.Rows.Add(text, "6재", text8, text44);
			dt.Rows.Add(text, "7재", text9, text45);
			dt.Rows.Add(text, "100재", text10, text46);
			ds.Tables.Add(dt);
			ds.WriteXmlSchema("xml\\Jea100.xml");
			dv = ds.Tables[0].DefaultView;
			filePath += "\\report\\Jea100.rpt";
			rd.Load(filePath);
			rd.SetDataSource(dv);
			rd.PrintToPrinter(1, collated: false, 0, 0);
		}

		private void button13_Click(object sender, EventArgs e)
		{
			DateTime dateTime = Convert.ToDateTime(textBox10.Text);
			string text = textBox11.Text + " 씨댁 49재 일정";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string text9 = "";
			string text10 = "";
			string text11 = "";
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
			text9 = dateTime.AddDays(6.0).ToString("yyyy-MM-dd");
			text10 = dateTime.AddDays(13.0).ToString("yyyy-MM-dd");
			text11 = dateTime.AddDays(20.0).ToString("yyyy-MM-dd");
			text12 = dateTime.AddDays(27.0).ToString("yyyy-MM-dd");
			text13 = dateTime.AddDays(34.0).ToString("yyyy-MM-dd");
			text14 = dateTime.AddDays(41.0).ToString("yyyy-MM-dd");
			text15 = dateTime.AddDays(48.0).ToString("yyyy-MM-dd");
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text9 + "'";
			text16 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text9 + "')";
			text23 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text10 + "'";
			text17 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text10 + "')";
			text24 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text11 + "'";
			text18 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text11 + "')";
			text25 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text12 + "'";
			text19 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text12 + "')";
			text26 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text13 + "'";
			text20 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text13 + "')";
			text27 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text14 + "'";
			text21 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text14 + "')";
			text28 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select concat(mmmm, '.', mddd) from yymmdd where pymd = '" + text15 + "'";
			text22 = dbc.GetDataValue(qry2);
			qry2 = "";
			qry2 = "select gan from tjcode where no = (select ddkj from yymmdd where pymd = '" + text15 + "')";
			text29 = dbc.GetDataValue(qry2);
			text2 = "양력 : " + text9 + " (음)" + text16 + " [" + text23 + "]";
			text3 = "양력 : " + text10 + " (음)" + text17 + " [" + text24 + "]";
			text4 = "양력 : " + text11 + " (음)" + text18 + " [" + text25 + "]";
			text5 = "양력 : " + text12 + " (음)" + text19 + " [" + text26 + "]";
			text6 = "양력 : " + text13 + " (음)" + text20 + " [" + text27 + "]";
			text7 = "양력 : " + text14 + " (음)" + text21 + " [" + text28 + "]";
			text8 = "양력 : " + text15 + " (음)" + text22 + " [" + text29 + "]";
			string text30 = textBox3.Text;
			string text31 = textBox4.Text;
			string text32 = textBox5.Text;
			string text33 = textBox6.Text;
			string text34 = textBox7.Text;
			string text35 = textBox8.Text;
			string text36 = textBox9.Text;
			ds = new DataSet();
			dt = new DataTable();
			dt.Columns.Add("head", typeof(string));
			dt.Columns.Add("gubun", typeof(string));
			dt.Columns.Add("nalja", typeof(string));
			dt.Columns.Add("ready", typeof(string));
			dt.Rows.Add(text, "초재", text2, text30);
			dt.Rows.Add(text, "2재", text3, text31);
			dt.Rows.Add(text, "3재", text4, text32);
			dt.Rows.Add(text, "4재", text5, text33);
			dt.Rows.Add(text, "5재", text6, text34);
			dt.Rows.Add(text, "6재", text7, text35);
			dt.Rows.Add(text, "막재", text8, text36);
			ds.Tables.Add(dt);
			ds.WriteXmlSchema("xml\\Jea49.xml");
			dv = ds.Tables[0].DefaultView;
			filePath += "\\report\\Jea49.rpt";
			rd.Load(filePath);
			rd.SetDataSource(dv);
			rd.PrintToPrinter(1, collated: false, 0, 0);
		}

		private void button18_Click(object sender, EventArgs e)
		{
			KeumCldM keumCldM = new KeumCldM();
			if (Main.lblc127 == 0)
			{
				keumCldM.TopLevel = true;
				keumCldM.Owner = Application.OpenForms["Main"];
				keumCldM.ShowInTaskbar = false;
				Main.lblc127 = 1;
				keumCldM.Show();
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "KeumCldM")
				{
					openForm.Activate();
					break;
				}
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
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.label13 = new System.Windows.Forms.Label();
			this.button5 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.button18 = new System.Windows.Forms.Button();
			this.panel7 = new System.Windows.Forms.Panel();
			this.panel8 = new System.Windows.Forms.Panel();
			this.button17 = new System.Windows.Forms.Button();
			this.button16 = new System.Windows.Forms.Button();
			this.button15 = new System.Windows.Forms.Button();
			this.panel9 = new System.Windows.Forms.Panel();
			this.panel10 = new System.Windows.Forms.Panel();
			this.textBox22 = new System.Windows.Forms.TextBox();
			this.label28 = new System.Windows.Forms.Label();
			this.textBox21 = new System.Windows.Forms.TextBox();
			this.label27 = new System.Windows.Forms.Label();
			this.textBox20 = new System.Windows.Forms.TextBox();
			this.label26 = new System.Windows.Forms.Label();
			this.textBox19 = new System.Windows.Forms.TextBox();
			this.label25 = new System.Windows.Forms.Label();
			this.textBox18 = new System.Windows.Forms.TextBox();
			this.label24 = new System.Windows.Forms.Label();
			this.textBox17 = new System.Windows.Forms.TextBox();
			this.label23 = new System.Windows.Forms.Label();
			this.textBox16 = new System.Windows.Forms.TextBox();
			this.label22 = new System.Windows.Forms.Label();
			this.textBox15 = new System.Windows.Forms.TextBox();
			this.label21 = new System.Windows.Forms.Label();
			this.textBox14 = new System.Windows.Forms.TextBox();
			this.label20 = new System.Windows.Forms.Label();
			this.textBox13 = new System.Windows.Forms.TextBox();
			this.label19 = new System.Windows.Forms.Label();
			this.textBox12 = new System.Windows.Forms.TextBox();
			this.label18 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.panel3 = new System.Windows.Forms.Panel();
			this.panel4 = new System.Windows.Forms.Panel();
			this.button14 = new System.Windows.Forms.Button();
			this.button13 = new System.Windows.Forms.Button();
			this.button12 = new System.Windows.Forms.Button();
			this.panel5 = new System.Windows.Forms.Panel();
			this.panel6 = new System.Windows.Forms.Panel();
			this.textBox11 = new System.Windows.Forms.TextBox();
			this.label16 = new System.Windows.Forms.Label();
			this.textBox10 = new System.Windows.Forms.TextBox();
			this.label15 = new System.Windows.Forms.Label();
			this.textBox9 = new System.Windows.Forms.TextBox();
			this.label14 = new System.Windows.Forms.Label();
			this.textBox8 = new System.Windows.Forms.TextBox();
			this.label12 = new System.Windows.Forms.Label();
			this.textBox7 = new System.Windows.Forms.TextBox();
			this.label11 = new System.Windows.Forms.Label();
			this.textBox6 = new System.Windows.Forms.TextBox();
			this.label10 = new System.Windows.Forms.Label();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.panel2 = new System.Windows.Forms.Panel();
			this.button11 = new System.Windows.Forms.Button();
			this.button10 = new System.Windows.Forms.Button();
			this.button9 = new System.Windows.Forms.Button();
			this.radioButton5 = new System.Windows.Forms.RadioButton();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.label5 = new System.Windows.Forms.Label();
			this.button8 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.dataGridView2 = new System.Windows.Forms.DataGridView();
			this.button1 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.btn_Next = new System.Windows.Forms.Button();
			this.btn_Pre = new System.Windows.Forms.Button();
			this.lblMonth = new System.Windows.Forms.Label();
			this.lblYear = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.label2 = new System.Windows.Forms.Label();
			this.dataGridView7 = new System.Windows.Forms.DataGridView();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.panel7.SuspendLayout();
			this.panel8.SuspendLayout();
			this.panel9.SuspendLayout();
			this.panel10.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel4.SuspendLayout();
			this.panel5.SuspendLayout();
			this.panel6.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView7).BeginInit();
			base.SuspendLayout();
			this.groupBox1.BackColor = System.Drawing.Color.Transparent;
			this.groupBox1.Controls.Add(this.comboBox1);
			this.groupBox1.Controls.Add(this.label13);
			this.groupBox1.Controls.Add(this.button5);
			this.groupBox1.Controls.Add(this.button4);
			this.groupBox1.Controls.Add(this.groupBox2);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.dataGridView1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.dataGridView7);
			this.groupBox1.Location = new System.Drawing.Point(9, 1);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(1559, 725);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[4] { "오늘", "하루전", "3일전", "일주일전" });
			this.comboBox1.Location = new System.Drawing.Point(549, 414);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(100, 29);
			this.comboBox1.TabIndex = 3;
			this.comboBox1.Visible = false;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label13.Location = new System.Drawing.Point(381, 414);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(162, 25);
			this.label13.TabIndex = 0;
			this.label13.Text = "행사만료현황 기간";
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.FlatAppearance.BorderSize = 0;
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(655, 414);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(125, 31);
			this.button5.TabIndex = 4;
			this.button5.Text = "SMS문자 보내기";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.FlatAppearance.BorderSize = 0;
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(655, 16);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(125, 31);
			this.button4.TabIndex = 1;
			this.button4.Text = "SMS문자 보내기";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.groupBox2.Controls.Add(this.button18);
			this.groupBox2.Controls.Add(this.panel7);
			this.groupBox2.Controls.Add(this.panel3);
			this.groupBox2.Controls.Add(this.panel1);
			this.groupBox2.Controls.Add(this.button8);
			this.groupBox2.Controls.Add(this.button7);
			this.groupBox2.Controls.Add(this.button6);
			this.groupBox2.Controls.Add(this.dataGridView2);
			this.groupBox2.Controls.Add(this.button1);
			this.groupBox2.Controls.Add(this.button3);
			this.groupBox2.Controls.Add(this.button2);
			this.groupBox2.Controls.Add(this.btn_Next);
			this.groupBox2.Controls.Add(this.btn_Pre);
			this.groupBox2.Controls.Add(this.lblMonth);
			this.groupBox2.Controls.Add(this.lblYear);
			this.groupBox2.Controls.Add(this.label4);
			this.groupBox2.Controls.Add(this.label1);
			this.groupBox2.Controls.Add(this.textBox1);
			this.groupBox2.Controls.Add(this.textBox2);
			this.groupBox2.Location = new System.Drawing.Point(786, 0);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(773, 725);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.button18.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button18.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button18.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button18.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button18.FlatAppearance.BorderSize = 3;
			this.button18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button18.ForeColor = System.Drawing.Color.White;
			this.button18.Location = new System.Drawing.Point(601, 14);
			this.button18.Name = "button18";
			this.button18.Size = new System.Drawing.Size(80, 34);
			this.button18.TabIndex = 19;
			this.button18.Text = "창모드";
			this.button18.UseVisualStyleBackColor = false;
			this.button18.Click += new System.EventHandler(this.button18_Click);
			this.panel7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel7.BackColor = System.Drawing.Color.Gray;
			this.panel7.Controls.Add(this.panel8);
			this.panel7.Location = new System.Drawing.Point(-144, 53);
			this.panel7.Name = "panel7";
			this.panel7.Size = new System.Drawing.Size(363, 579);
			this.panel7.TabIndex = 18;
			this.panel7.Visible = false;
			this.panel8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel8.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel8.Controls.Add(this.button17);
			this.panel8.Controls.Add(this.button16);
			this.panel8.Controls.Add(this.button15);
			this.panel8.Controls.Add(this.panel9);
			this.panel8.Controls.Add(this.textBox20);
			this.panel8.Controls.Add(this.label26);
			this.panel8.Controls.Add(this.textBox19);
			this.panel8.Controls.Add(this.label25);
			this.panel8.Controls.Add(this.textBox18);
			this.panel8.Controls.Add(this.label24);
			this.panel8.Controls.Add(this.textBox17);
			this.panel8.Controls.Add(this.label23);
			this.panel8.Controls.Add(this.textBox16);
			this.panel8.Controls.Add(this.label22);
			this.panel8.Controls.Add(this.textBox15);
			this.panel8.Controls.Add(this.label21);
			this.panel8.Controls.Add(this.textBox14);
			this.panel8.Controls.Add(this.label20);
			this.panel8.Controls.Add(this.textBox13);
			this.panel8.Controls.Add(this.label19);
			this.panel8.Controls.Add(this.textBox12);
			this.panel8.Controls.Add(this.label18);
			this.panel8.Controls.Add(this.label17);
			this.panel8.Location = new System.Drawing.Point(4, 4);
			this.panel8.Name = "panel8";
			this.panel8.Size = new System.Drawing.Size(355, 571);
			this.panel8.TabIndex = 0;
			this.button17.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button17.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button17.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button17.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button17.Location = new System.Drawing.Point(243, 524);
			this.button17.Name = "button17";
			this.button17.Size = new System.Drawing.Size(100, 35);
			this.button17.TabIndex = 23;
			this.button17.Text = "닫기";
			this.button17.UseVisualStyleBackColor = false;
			this.button17.Click += new System.EventHandler(this.button17_Click);
			this.button16.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button16.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button16.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button16.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button16.Location = new System.Drawing.Point(243, 483);
			this.button16.Name = "button16";
			this.button16.Size = new System.Drawing.Size(100, 35);
			this.button16.TabIndex = 22;
			this.button16.Text = "인쇄";
			this.button16.UseVisualStyleBackColor = false;
			this.button16.Click += new System.EventHandler(this.button16_Click);
			this.button15.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button15.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button15.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button15.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button15.Location = new System.Drawing.Point(243, 442);
			this.button15.Name = "button15";
			this.button15.Size = new System.Drawing.Size(100, 35);
			this.button15.TabIndex = 21;
			this.button15.Text = "미리보기";
			this.button15.UseVisualStyleBackColor = false;
			this.button15.Click += new System.EventHandler(this.button15_Click);
			this.panel9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel9.BackColor = System.Drawing.Color.Gray;
			this.panel9.Controls.Add(this.panel10);
			this.panel9.Location = new System.Drawing.Point(12, 442);
			this.panel9.Name = "panel9";
			this.panel9.Size = new System.Drawing.Size(225, 117);
			this.panel9.TabIndex = 20;
			this.panel10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel10.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel10.Controls.Add(this.textBox22);
			this.panel10.Controls.Add(this.label28);
			this.panel10.Controls.Add(this.textBox21);
			this.panel10.Controls.Add(this.label27);
			this.panel10.Location = new System.Drawing.Point(4, 4);
			this.panel10.Name = "panel10";
			this.panel10.Size = new System.Drawing.Size(217, 109);
			this.panel10.TabIndex = 0;
			this.textBox22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox22.Location = new System.Drawing.Point(85, 62);
			this.textBox22.Name = "textBox22";
			this.textBox22.Size = new System.Drawing.Size(120, 25);
			this.textBox22.TabIndex = 4;
			this.textBox22.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox22_KeyDown);
			this.label28.AutoSize = true;
			this.label28.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label28.Location = new System.Drawing.Point(29, 62);
			this.label28.Name = "label28";
			this.label28.Size = new System.Drawing.Size(50, 25);
			this.label28.TabIndex = 3;
			this.label28.Text = "상주";
			this.textBox21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox21.Location = new System.Drawing.Point(85, 20);
			this.textBox21.MaxLength = 10;
			this.textBox21.Name = "textBox21";
			this.textBox21.Size = new System.Drawing.Size(120, 25);
			this.textBox21.TabIndex = 2;
			this.textBox21.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox21_KeyDown);
			this.textBox21.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox21_KeyPress);
			this.textBox21.Leave += new System.EventHandler(this.textBox21_Leave);
			this.label27.AutoSize = true;
			this.label27.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label27.Location = new System.Drawing.Point(10, 20);
			this.label27.Name = "label27";
			this.label27.Size = new System.Drawing.Size(69, 25);
			this.label27.TabIndex = 1;
			this.label27.Text = "사망일";
			this.textBox20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox20.Location = new System.Drawing.Point(98, 398);
			this.textBox20.Multiline = true;
			this.textBox20.Name = "textBox20";
			this.textBox20.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox20.Size = new System.Drawing.Size(245, 38);
			this.textBox20.TabIndex = 19;
			this.label26.AutoSize = true;
			this.label26.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label26.Location = new System.Drawing.Point(33, 398);
			this.label26.Name = "label26";
			this.label26.Size = new System.Drawing.Size(53, 21);
			this.label26.TabIndex = 18;
			this.label26.Text = "100재";
			this.textBox19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox19.Location = new System.Drawing.Point(98, 355);
			this.textBox19.Multiline = true;
			this.textBox19.Name = "textBox19";
			this.textBox19.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox19.Size = new System.Drawing.Size(245, 38);
			this.textBox19.TabIndex = 17;
			this.label25.AutoSize = true;
			this.label25.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label25.Location = new System.Drawing.Point(40, 355);
			this.label25.Name = "label25";
			this.label25.Size = new System.Drawing.Size(35, 21);
			this.label25.TabIndex = 16;
			this.label25.Text = "7재";
			this.textBox18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox18.Location = new System.Drawing.Point(98, 311);
			this.textBox18.Multiline = true;
			this.textBox18.Name = "textBox18";
			this.textBox18.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox18.Size = new System.Drawing.Size(245, 38);
			this.textBox18.TabIndex = 15;
			this.label24.AutoSize = true;
			this.label24.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label24.Location = new System.Drawing.Point(40, 311);
			this.label24.Name = "label24";
			this.label24.Size = new System.Drawing.Size(35, 21);
			this.label24.TabIndex = 14;
			this.label24.Text = "6재";
			this.textBox17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox17.Location = new System.Drawing.Point(98, 267);
			this.textBox17.Multiline = true;
			this.textBox17.Name = "textBox17";
			this.textBox17.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox17.Size = new System.Drawing.Size(245, 38);
			this.textBox17.TabIndex = 13;
			this.label23.AutoSize = true;
			this.label23.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label23.Location = new System.Drawing.Point(40, 267);
			this.label23.Name = "label23";
			this.label23.Size = new System.Drawing.Size(35, 21);
			this.label23.TabIndex = 12;
			this.label23.Text = "5재";
			this.textBox16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox16.Location = new System.Drawing.Point(98, 223);
			this.textBox16.Multiline = true;
			this.textBox16.Name = "textBox16";
			this.textBox16.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox16.Size = new System.Drawing.Size(245, 38);
			this.textBox16.TabIndex = 11;
			this.label22.AutoSize = true;
			this.label22.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label22.Location = new System.Drawing.Point(40, 223);
			this.label22.Name = "label22";
			this.label22.Size = new System.Drawing.Size(35, 21);
			this.label22.TabIndex = 10;
			this.label22.Text = "4재";
			this.textBox15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox15.Location = new System.Drawing.Point(98, 179);
			this.textBox15.Multiline = true;
			this.textBox15.Name = "textBox15";
			this.textBox15.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox15.Size = new System.Drawing.Size(245, 38);
			this.textBox15.TabIndex = 9;
			this.label21.AutoSize = true;
			this.label21.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label21.Location = new System.Drawing.Point(40, 179);
			this.label21.Name = "label21";
			this.label21.Size = new System.Drawing.Size(35, 21);
			this.label21.TabIndex = 8;
			this.label21.Text = "3재";
			this.textBox14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox14.Location = new System.Drawing.Point(98, 135);
			this.textBox14.Multiline = true;
			this.textBox14.Name = "textBox14";
			this.textBox14.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox14.Size = new System.Drawing.Size(245, 38);
			this.textBox14.TabIndex = 7;
			this.label20.AutoSize = true;
			this.label20.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label20.Location = new System.Drawing.Point(40, 135);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(35, 21);
			this.label20.TabIndex = 6;
			this.label20.Text = "2재";
			this.textBox13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox13.Location = new System.Drawing.Point(98, 91);
			this.textBox13.Multiline = true;
			this.textBox13.Name = "textBox13";
			this.textBox13.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox13.Size = new System.Drawing.Size(245, 38);
			this.textBox13.TabIndex = 5;
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label19.Location = new System.Drawing.Point(40, 91);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(42, 21);
			this.label19.TabIndex = 4;
			this.label19.Text = "초재";
			this.textBox12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox12.Location = new System.Drawing.Point(98, 47);
			this.textBox12.Multiline = true;
			this.textBox12.Name = "textBox12";
			this.textBox12.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox12.Size = new System.Drawing.Size(245, 38);
			this.textBox12.TabIndex = 3;
			this.label18.AutoSize = true;
			this.label18.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label18.Location = new System.Drawing.Point(33, 47);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(58, 21);
			this.label18.TabIndex = 2;
			this.label18.Text = "반혼재";
			this.label17.AutoSize = true;
			this.label17.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label17.Location = new System.Drawing.Point(10, 10);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(88, 25);
			this.label17.TabIndex = 1;
			this.label17.Text = "▶준비물";
			this.panel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel3.BackColor = System.Drawing.Color.Gray;
			this.panel3.Controls.Add(this.panel4);
			this.panel3.Location = new System.Drawing.Point(445, 99);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(363, 492);
			this.panel3.TabIndex = 17;
			this.panel3.Visible = false;
			this.panel4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel4.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel4.Controls.Add(this.button14);
			this.panel4.Controls.Add(this.button13);
			this.panel4.Controls.Add(this.button12);
			this.panel4.Controls.Add(this.panel5);
			this.panel4.Controls.Add(this.textBox9);
			this.panel4.Controls.Add(this.label14);
			this.panel4.Controls.Add(this.textBox8);
			this.panel4.Controls.Add(this.label12);
			this.panel4.Controls.Add(this.textBox7);
			this.panel4.Controls.Add(this.label11);
			this.panel4.Controls.Add(this.textBox6);
			this.panel4.Controls.Add(this.label10);
			this.panel4.Controls.Add(this.textBox5);
			this.panel4.Controls.Add(this.label9);
			this.panel4.Controls.Add(this.textBox4);
			this.panel4.Controls.Add(this.label8);
			this.panel4.Controls.Add(this.textBox3);
			this.panel4.Controls.Add(this.label7);
			this.panel4.Controls.Add(this.label6);
			this.panel4.Location = new System.Drawing.Point(4, 4);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(355, 484);
			this.panel4.TabIndex = 0;
			this.button14.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button14.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button14.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button14.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button14.Location = new System.Drawing.Point(243, 437);
			this.button14.Name = "button14";
			this.button14.Size = new System.Drawing.Size(100, 35);
			this.button14.TabIndex = 20;
			this.button14.Text = "닫기";
			this.button14.UseVisualStyleBackColor = false;
			this.button14.Click += new System.EventHandler(this.button14_Click);
			this.button13.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button13.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button13.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button13.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button13.Location = new System.Drawing.Point(243, 396);
			this.button13.Name = "button13";
			this.button13.Size = new System.Drawing.Size(100, 35);
			this.button13.TabIndex = 19;
			this.button13.Text = "인쇄";
			this.button13.UseVisualStyleBackColor = false;
			this.button13.Click += new System.EventHandler(this.button13_Click);
			this.button12.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button12.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button12.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button12.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button12.Location = new System.Drawing.Point(243, 355);
			this.button12.Name = "button12";
			this.button12.Size = new System.Drawing.Size(100, 35);
			this.button12.TabIndex = 18;
			this.button12.Text = "미리보기";
			this.button12.UseVisualStyleBackColor = false;
			this.button12.Click += new System.EventHandler(this.button12_Click);
			this.panel5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel5.BackColor = System.Drawing.Color.Gray;
			this.panel5.Controls.Add(this.panel6);
			this.panel5.Location = new System.Drawing.Point(12, 355);
			this.panel5.Name = "panel5";
			this.panel5.Size = new System.Drawing.Size(225, 117);
			this.panel5.TabIndex = 17;
			this.panel6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel6.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel6.Controls.Add(this.textBox11);
			this.panel6.Controls.Add(this.label16);
			this.panel6.Controls.Add(this.textBox10);
			this.panel6.Controls.Add(this.label15);
			this.panel6.Location = new System.Drawing.Point(4, 4);
			this.panel6.Name = "panel6";
			this.panel6.Size = new System.Drawing.Size(217, 109);
			this.panel6.TabIndex = 0;
			this.textBox11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox11.Location = new System.Drawing.Point(85, 62);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new System.Drawing.Size(120, 25);
			this.textBox11.TabIndex = 3;
			this.textBox11.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox11_KeyDown);
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label16.Location = new System.Drawing.Point(29, 62);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(50, 25);
			this.label16.TabIndex = 2;
			this.label16.Text = "상주";
			this.textBox10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox10.Location = new System.Drawing.Point(85, 20);
			this.textBox10.MaxLength = 10;
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new System.Drawing.Size(120, 25);
			this.textBox10.TabIndex = 1;
			this.textBox10.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox10_KeyDown);
			this.textBox10.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox10_KeyPress);
			this.textBox10.Leave += new System.EventHandler(this.textBox10_Leave);
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label15.Location = new System.Drawing.Point(10, 20);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(69, 25);
			this.label15.TabIndex = 0;
			this.label15.Text = "사망일";
			this.textBox9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox9.Location = new System.Drawing.Point(98, 311);
			this.textBox9.Multiline = true;
			this.textBox9.Name = "textBox9";
			this.textBox9.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox9.Size = new System.Drawing.Size(245, 38);
			this.textBox9.TabIndex = 14;
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label14.Location = new System.Drawing.Point(40, 311);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(42, 21);
			this.label14.TabIndex = 13;
			this.label14.Text = "막재";
			this.textBox8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox8.Location = new System.Drawing.Point(98, 267);
			this.textBox8.Multiline = true;
			this.textBox8.Name = "textBox8";
			this.textBox8.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox8.Size = new System.Drawing.Size(245, 38);
			this.textBox8.TabIndex = 12;
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label12.Location = new System.Drawing.Point(40, 267);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(35, 21);
			this.label12.TabIndex = 11;
			this.label12.Text = "6재";
			this.textBox7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox7.Location = new System.Drawing.Point(98, 223);
			this.textBox7.Multiline = true;
			this.textBox7.Name = "textBox7";
			this.textBox7.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox7.Size = new System.Drawing.Size(245, 38);
			this.textBox7.TabIndex = 10;
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label11.Location = new System.Drawing.Point(40, 223);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(35, 21);
			this.label11.TabIndex = 9;
			this.label11.Text = "5재";
			this.textBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox6.Location = new System.Drawing.Point(98, 179);
			this.textBox6.Multiline = true;
			this.textBox6.Name = "textBox6";
			this.textBox6.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox6.Size = new System.Drawing.Size(245, 38);
			this.textBox6.TabIndex = 8;
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(40, 179);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(35, 21);
			this.label10.TabIndex = 7;
			this.label10.Text = "4재";
			this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox5.Location = new System.Drawing.Point(98, 135);
			this.textBox5.Multiline = true;
			this.textBox5.Name = "textBox5";
			this.textBox5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox5.Size = new System.Drawing.Size(245, 38);
			this.textBox5.TabIndex = 6;
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label9.Location = new System.Drawing.Point(40, 135);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(35, 21);
			this.label9.TabIndex = 5;
			this.label9.Text = "3재";
			this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox4.Location = new System.Drawing.Point(98, 91);
			this.textBox4.Multiline = true;
			this.textBox4.Name = "textBox4";
			this.textBox4.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox4.Size = new System.Drawing.Size(245, 38);
			this.textBox4.TabIndex = 4;
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label8.Location = new System.Drawing.Point(40, 91);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(35, 21);
			this.label8.TabIndex = 3;
			this.label8.Text = "2재";
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Location = new System.Drawing.Point(98, 47);
			this.textBox3.Multiline = true;
			this.textBox3.Name = "textBox3";
			this.textBox3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox3.Size = new System.Drawing.Size(245, 38);
			this.textBox3.TabIndex = 2;
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label7.Location = new System.Drawing.Point(40, 47);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(42, 21);
			this.label7.TabIndex = 1;
			this.label7.Text = "초재";
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(10, 10);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(88, 25);
			this.label6.TabIndex = 0;
			this.label6.Text = "▶준비물";
			this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel1.BackColor = System.Drawing.Color.Gray;
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Location = new System.Drawing.Point(218, 192);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(340, 290);
			this.panel1.TabIndex = 16;
			this.panel1.Visible = false;
			this.panel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel2.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel2.Controls.Add(this.button11);
			this.panel2.Controls.Add(this.button10);
			this.panel2.Controls.Add(this.button9);
			this.panel2.Controls.Add(this.radioButton5);
			this.panel2.Controls.Add(this.radioButton4);
			this.panel2.Controls.Add(this.radioButton3);
			this.panel2.Controls.Add(this.radioButton2);
			this.panel2.Controls.Add(this.radioButton1);
			this.panel2.Controls.Add(this.label5);
			this.panel2.Location = new System.Drawing.Point(4, 4);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(332, 282);
			this.panel2.TabIndex = 0;
			this.button11.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button11.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button11.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button11.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button11.Location = new System.Drawing.Point(222, 237);
			this.button11.Name = "button11";
			this.button11.Size = new System.Drawing.Size(100, 35);
			this.button11.TabIndex = 8;
			this.button11.Text = "닫기";
			this.button11.UseVisualStyleBackColor = false;
			this.button11.Click += new System.EventHandler(this.button11_Click);
			this.button10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button10.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button10.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button10.Location = new System.Drawing.Point(116, 237);
			this.button10.Name = "button10";
			this.button10.Size = new System.Drawing.Size(100, 35);
			this.button10.TabIndex = 7;
			this.button10.Text = "인쇄";
			this.button10.UseVisualStyleBackColor = false;
			this.button10.Click += new System.EventHandler(this.button10_Click);
			this.button9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button9.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button9.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button9.Location = new System.Drawing.Point(10, 237);
			this.button9.Name = "button9";
			this.button9.Size = new System.Drawing.Size(100, 35);
			this.button9.TabIndex = 6;
			this.button9.Text = "미리보기";
			this.button9.UseVisualStyleBackColor = false;
			this.button9.Click += new System.EventHandler(this.button9_Click);
			this.radioButton5.AutoSize = true;
			this.radioButton5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton5.Font = new System.Drawing.Font("맑은 고딕", 14f);
			this.radioButton5.Location = new System.Drawing.Point(94, 190);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new System.Drawing.Size(143, 29);
			this.radioButton5.TabIndex = 5;
			this.radioButton5.TabStop = true;
			this.radioButton5.Text = "100재 일정표";
			this.radioButton5.UseVisualStyleBackColor = true;
			this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton5_CheckedChanged);
			this.radioButton4.AutoSize = true;
			this.radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton4.Font = new System.Drawing.Font("맑은 고딕", 14f);
			this.radioButton4.Location = new System.Drawing.Point(94, 155);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(133, 29);
			this.radioButton4.TabIndex = 4;
			this.radioButton4.TabStop = true;
			this.radioButton4.Text = "49재 일정표";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
			this.radioButton3.AutoSize = true;
			this.radioButton3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton3.Font = new System.Drawing.Font("맑은 고딕", 14f);
			this.radioButton3.Location = new System.Drawing.Point(94, 120);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(132, 29);
			this.radioButton3.TabIndex = 3;
			this.radioButton3.TabStop = true;
			this.radioButton3.Text = "월간 일정표";
			this.radioButton3.UseVisualStyleBackColor = true;
			this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
			this.radioButton2.AutoSize = true;
			this.radioButton2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton2.Font = new System.Drawing.Font("맑은 고딕", 14f);
			this.radioButton2.Location = new System.Drawing.Point(94, 85);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(132, 29);
			this.radioButton2.TabIndex = 2;
			this.radioButton2.TabStop = true;
			this.radioButton2.Text = "주간 일정표";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
			this.radioButton1.AutoSize = true;
			this.radioButton1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton1.Font = new System.Drawing.Font("맑은 고딕", 14f);
			this.radioButton1.Location = new System.Drawing.Point(94, 50);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(132, 29);
			this.radioButton1.TabIndex = 1;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "오늘 일정표";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(10, 10);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(133, 25);
			this.label5.TabIndex = 0;
			this.label5.Text = "▶일정표 인쇄";
			this.button8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button8.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button8.Location = new System.Drawing.Point(455, 682);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(100, 35);
			this.button8.TabIndex = 15;
			this.button8.Text = "일정표인쇄";
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.button8_Click);
			this.button7.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button7.Location = new System.Drawing.Point(331, 684);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(100, 35);
			this.button7.TabIndex = 10;
			this.button7.Text = "일정삭제";
			this.button7.UseVisualStyleBackColor = false;
			this.button7.Click += new System.EventHandler(this.button7_Click);
			this.button6.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.Location = new System.Drawing.Point(561, 682);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(100, 35);
			this.button6.TabIndex = 9;
			this.button6.Text = "일정추가";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.dataGridView2.AllowUserToAddRows = false;
			this.dataGridView2.AllowUserToDeleteRows = false;
			this.dataGridView2.AllowUserToResizeRows = false;
			this.dataGridView2.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView2.Location = new System.Drawing.Point(6, 453);
			this.dataGridView2.MultiSelect = false;
			this.dataGridView2.Name = "dataGridView2";
			this.dataGridView2.ReadOnly = true;
			this.dataGridView2.RowHeadersVisible = false;
			this.dataGridView2.RowTemplate.Height = 23;
			this.dataGridView2.Size = new System.Drawing.Size(761, 221);
			this.dataGridView2.TabIndex = 8;
			this.dataGridView2.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView2_CellMouseClick);
			this.dataGridView2.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView2_CellMouseDoubleClick);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button1.FlatAppearance.BorderSize = 3;
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.ForeColor = System.Drawing.Color.White;
			this.button1.Location = new System.Drawing.Point(687, 14);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 34);
			this.button1.TabIndex = 0;
			this.button1.Text = "종 료";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.Location = new System.Drawing.Point(687, 682);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(80, 35);
			this.button3.TabIndex = 14;
			this.button3.Text = "닫 기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Visible = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Location = new System.Drawing.Point(601, 682);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 35);
			this.button2.TabIndex = 13;
			this.button2.Text = "저 장";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Visible = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.btn_Next.BackColor = System.Drawing.Color.WhiteSmoke;
			this.btn_Next.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btn_Next.FlatAppearance.BorderSize = 0;
			this.btn_Next.Font = new System.Drawing.Font("굴림", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.btn_Next.ForeColor = System.Drawing.Color.Black;
			this.btn_Next.Location = new System.Drawing.Point(317, 16);
			this.btn_Next.Name = "btn_Next";
			this.btn_Next.Size = new System.Drawing.Size(30, 31);
			this.btn_Next.TabIndex = 7;
			this.btn_Next.Text = ">";
			this.btn_Next.UseVisualStyleBackColor = false;
			this.btn_Next.Click += new System.EventHandler(this.btn_Next_Click);
			this.btn_Pre.BackColor = System.Drawing.Color.WhiteSmoke;
			this.btn_Pre.Cursor = System.Windows.Forms.Cursors.Hand;
			this.btn_Pre.FlatAppearance.BorderSize = 0;
			this.btn_Pre.Font = new System.Drawing.Font("굴림", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.btn_Pre.ForeColor = System.Drawing.Color.Black;
			this.btn_Pre.Location = new System.Drawing.Point(10, 16);
			this.btn_Pre.Name = "btn_Pre";
			this.btn_Pre.Size = new System.Drawing.Size(30, 31);
			this.btn_Pre.TabIndex = 6;
			this.btn_Pre.Text = "<";
			this.btn_Pre.UseVisualStyleBackColor = false;
			this.btn_Pre.Click += new System.EventHandler(this.btn_Pre_Click);
			this.lblMonth.AutoSize = true;
			this.lblMonth.Font = new System.Drawing.Font("맑은 고딕", 16f, System.Drawing.FontStyle.Bold);
			this.lblMonth.Location = new System.Drawing.Point(196, 14);
			this.lblMonth.Name = "lblMonth";
			this.lblMonth.Size = new System.Drawing.Size(121, 30);
			this.lblMonth.TabIndex = 0;
			this.lblMonth.Text = "06월(계사)";
			this.lblYear.AutoSize = true;
			this.lblYear.Font = new System.Drawing.Font("맑은 고딕", 16f, System.Drawing.FontStyle.Bold);
			this.lblYear.Location = new System.Drawing.Point(46, 14);
			this.lblYear.Name = "lblYear";
			this.lblYear.Size = new System.Drawing.Size(147, 30);
			this.lblYear.TabIndex = 0;
			this.lblYear.Text = "2016년(병신)";
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(6, 491);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(54, 25);
			this.label4.TabIndex = 0;
			this.label4.Text = "내 용";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(6, 453);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(54, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "제 목";
			this.textBox1.BackColor = System.Drawing.Color.White;
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Font = new System.Drawing.Font("맑은 고딕", 13f);
			this.textBox1.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox1.Location = new System.Drawing.Point(66, 453);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(701, 31);
			this.textBox1.TabIndex = 11;
			this.textBox1.Text = "제목입니다.";
			this.textBox1.Visible = false;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.textBox2.BackColor = System.Drawing.Color.White;
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Font = new System.Drawing.Font("맑은 고딕", 13f);
			this.textBox2.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox2.Location = new System.Drawing.Point(66, 491);
			this.textBox2.Multiline = true;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(701, 183);
			this.textBox2.TabIndex = 12;
			this.textBox2.Visible = false;
			this.textBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox2_KeyDown);
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 17.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label3.ForeColor = System.Drawing.Color.Black;
			this.label3.Location = new System.Drawing.Point(5, 412);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(152, 31);
			this.label3.TabIndex = 0;
			this.label3.Text = "행사만료현황";
			this.label3.Visible = false;
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(10, 450);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(770, 257);
			this.dataGridView1.TabIndex = 5;
			this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 17f, System.Drawing.FontStyle.Bold);
			this.label2.ForeColor = System.Drawing.Color.Black;
			this.label2.Location = new System.Drawing.Point(5, 14);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(78, 31);
			this.label2.TabIndex = 0;
			this.label2.Text = "label2";
			this.dataGridView7.AllowUserToAddRows = false;
			this.dataGridView7.AllowUserToDeleteRows = false;
			this.dataGridView7.AllowUserToResizeRows = false;
			this.dataGridView7.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView7.Location = new System.Drawing.Point(10, 52);
			this.dataGridView7.MultiSelect = false;
			this.dataGridView7.Name = "dataGridView7";
			this.dataGridView7.ReadOnly = true;
			this.dataGridView7.RowHeadersVisible = false;
			this.dataGridView7.RowTemplate.Height = 23;
			this.dataGridView7.Size = new System.Drawing.Size(770, 354);
			this.dataGridView7.TabIndex = 2;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1576, 743);
			base.Controls.Add(this.groupBox1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.MaximumSize = new System.Drawing.Size(0, 0);
			base.Name = "KeumCld";
			base.Load += new System.EventHandler(this.KeumCld_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.panel7.ResumeLayout(false);
			this.panel8.ResumeLayout(false);
			this.panel8.PerformLayout();
			this.panel9.ResumeLayout(false);
			this.panel10.ResumeLayout(false);
			this.panel10.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			this.panel5.ResumeLayout(false);
			this.panel6.ResumeLayout(false);
			this.panel6.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView7).EndInit();
			base.ResumeLayout(false);
		}
	}
}
