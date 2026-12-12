using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class Dongchamsiju : PRT_Class
	{
		private Chukwonmun1 chukwonmun1 = new Chukwonmun1();

		private HSJeobsu hsjeobsu = new HSJeobsu();

		private Main main = new Main();

		private DBControls dbc = new DBControls();

		public static DataSet ds;

		private DataTable dt;

		private MySqlDataReader dr;

		public static string H_CLASS = "";

		public static string YY = "";

		public static string YY2 = "";

		public static string D_GUBUN = "";

		public static string HSJH_TEMP1 = "";

		public static string HSJH_TEMP2 = "";

		public static string HSJH_TEMP3 = "";

		public static string HSJH_TEMP4 = "";

		public static string HSJH_TEMP5 = "";

		public static string HSJH_TEMP6 = "";

		public static string HSJH_TEMP7 = "";

		public static string RCODE1 = "";

		public static bool frmChild1 = false;

		public static bool frmChild2 = false;

		public static bool frmChild3 = false;

		public static bool frmChild4 = false;

		public static int formclsd1 = 1;

		private string qry2 = "";

		private string qry3 = "";

		private string mcode = "";

		private string hnum = "";

		private string hb_gubun1 = "";

		private string btn4Txt1 = "현재년도만";

		private string btn7Txt1 = "전체보기";

		private string hs_sdate = "";

		public static string Dchsj = "";

		private string old_bigo = "";

		public static string dch_MCODE1 = "";

		public static string dch_DAEJU1 = "";

		private IContainer components;

		private Panel panel1;

		private ComboBox comboBox3;

		private ComboBox comboBox2;

		private ComboBox comboBox1;

		private ComboBox comboBox5;

		private ComboBox comboBox4;

		private Label label1;

		private ComboBox comboBox6;

		private DataGridView dataGridView2;

		private Label label2;

		private ComboBox comboBox7;

		private DataGridView dataGridView1;

		private Button button3;

		private Button button2;

		private Button button1;

		private DateTimePicker dateTimePicker2;

		private Label label3;

		private DateTimePicker dateTimePicker1;

		private ComboBox comboBox8;

		private Label label4;

		private Label label9;

		private Label label8;

		private Label label7;

		private Label label6;

		private Label label5;

		private Label label10;

		private Button button4;

		private ComboBox comboBox9;

		private ComboBox comboBox10;

		private DateTimePicker dateTimePicker3;

		private Label label11;

		private DateTimePicker dateTimePicker4;

		private Button button5;

		private Button button6;

		private Button button7;

		private Button button8;

		public Dongchamsiju()
		{
			InitializeComponent();
		}

		public Dongchamsiju(Chukwonmun1 _chukwonmun1)
		{
			InitializeComponent();
			chukwonmun1 = _chukwonmun1;
		}

		public Dongchamsiju(HSJeobsu _hsjeobsu)
		{
			InitializeComponent();
			hsjeobsu = _hsjeobsu;
		}

		public Dongchamsiju(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private void Dongchamsiju1(string h_class, string yy)
		{
			int num = 0;
			int num2 = 0;
			string[] array;
			string[] array2;
			if (h_class == "002")
			{
				qry2 = "";
				qry2 = "select count(h_title) from hmaster where h_class = '" + h_class + "'";
				array = new string[Convert.ToInt32(dbc.GetDataValue(qry2))];
				qry2 = "";
				qry2 = "select h_title from hmaster where h_class = '" + h_class + "' order by hnum*1";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					array[num] = dr[0].ToString();
					num++;
				}
				dr.Close();
				qry2 = "";
				qry2 = "select count(hnum) from hmaster where h_class = '" + h_class + "'";
				array2 = new string[Convert.ToInt32(dbc.GetDataValue(qry2))];
				qry2 = "";
				qry2 = "select hnum from hmaster where h_class = '" + h_class + "' order by hnum*1";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					array2[num2] = dr[0].ToString();
					num2++;
				}
				dr.Close();
				comboBox8.Items.Clear();
				comboBox8.Items.Add("전체");
				comboBox8.Items.AddRange(array2);
				comboBox4.Items.Clear();
				comboBox4.Items.Add("전체");
				comboBox4.Items.AddRange(array);
				if (comboBox4.Items.Count == 0)
				{
					dataGridView1.DataSource = "";
					Dongchamsiju5();
				}
				else
				{
					comboBox4.SelectedIndex = 0;
				}
				return;
			}
			qry2 = "";
			qry2 = "select count(h_title) from hmaster where h_class = '" + h_class + "' and yy = '" + yy + "'";
			array = new string[Convert.ToInt32(dbc.GetDataValue(qry2))];
			qry2 = "";
			qry2 = "select h_title from hmaster where h_class = '" + h_class + "' and yy = '" + yy + "' order by hnum*1";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				array[num] = dr[0].ToString();
				num++;
			}
			dr.Close();
			qry2 = "";
			qry2 = "select count(hnum) from hmaster where h_class = '" + h_class + "' and yy = '" + yy + "'";
			array2 = new string[Convert.ToInt32(dbc.GetDataValue(qry2))];
			qry2 = "";
			qry2 = "select hnum from hmaster where h_class = '" + h_class + "' and yy = '" + yy + "' order by hnum*1";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				array2[num2] = dr[0].ToString();
				num2++;
			}
			dr.Close();
			comboBox8.Items.Clear();
			comboBox8.Items.Add("전체");
			comboBox8.Items.AddRange(array2);
			comboBox4.Items.Clear();
			comboBox4.Items.Add("전체");
			comboBox4.Items.AddRange(array);
			if (comboBox4.Items.Count == 0)
			{
				dataGridView1.DataSource = "";
				Dongchamsiju5();
			}
			else
			{
				comboBox4.SelectedIndex = 0;
			}
		}

		public void Dongchamsiju2()
		{
			if (comboBox7.Text == "전체보기")
			{
				qry2 = "";
				qry2 = "select chck, mcd as '계정과목', nalja as '날짜', case si_gb when 1 then bigo when 2 then concat(bigo, ' ', '(현금)') when 3 then concat(bigo, ' ', '(카드)') when 4 then concat(bigo, ' ', '(통장1)') when 5 then concat(bigo, ' ', '(통장2)') when 6 then concat(bigo, ' ', '(기타)') end 내역, keum as '금액', irum as '이름', num, '' from suib where mcode = '" + mcode + "' and del_gb = 1 order by nalja desc, (select gubun_cd from hmaster where hnum = suib.hnum), sny desc, if(snm = '', 0, cast(snm as int)) desc, num desc";
			}
			else
			{
				qry2 = "";
				qry2 = "select chck, mcd as '계정과목', nalja as '날짜', case si_gb when 1 then bigo when 2 then concat(bigo, ' ', '(현금)') when 3 then concat(bigo, ' ', '(카드)') when 4 then concat(bigo, ' ', '(통장1)') when 5 then concat(bigo, ' ', '(통장2)') when 6 then concat(bigo, ' ', '(기타)') end 내역, keum as '금액', irum as '이름', num, '' from suib where left(nalja, 4) = " + comboBox7.Text + " and mcode = '" + mcode + "' and del_gb = 1 order by nalja desc, (select gubun_cd from hmaster where hnum = suib.hnum), sny desc, if(snm = '', 0, cast(snm as int)) desc, num desc";
			}
			dataGridView2.DataSource = "";
			dataGridView2.DataSource = dbc.GetDataAll(qry2);
			dataGridView2.Columns[6].Visible = false;
			dataGridView2.Columns[7].HeaderText = "";
			dataGridView2.Columns.Remove("chck");
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			dataGridViewCheckBoxColumn.DataPropertyName = "chck";
			dataGridView2.Columns.Insert(0, dataGridViewCheckBoxColumn);
			dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView2.ColumnHeadersHeight = 30;
			dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView2.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView2.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView2.Columns[0].Width = 30;
			dataGridView2.Columns[1].Width = 200;
			dataGridView2.Columns[2].Width = 97;
			dataGridView2.Columns[4].Width = 120;
			dataGridView2.Columns[5].Width = 120;
			dataGridView2.Columns[7].Width = 500;
			if (dataGridView2.RowCount <= 10)
			{
				dataGridView2.Columns[3].Width = 365;
			}
			else
			{
				dataGridView2.Columns[3].Width = 348;
			}
			int num = 0;
			if (dataGridView2.RowCount > 0)
			{
				for (int i = 0; i < dataGridView2.RowCount; i++)
				{
					num += Convert.ToInt32(dataGridView2.Rows[i].Cells[4].Value);
				}
			}
			label10.Text = num.ToString("#,##0원");
		}

		public void Dongchamsiju3()
		{
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				if (comboBox2.Text == "전체보기")
				{
					qry2 = "";
					qry2 = "select (select concat(yy, ' ', h_title) from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' " + hb_gubun1 + hs_sdate + "order by cast(hsyy as int) desc, (select h_title from hmaster where hnum = haengsa.hnum)";
				}
				else
				{
					YY2 = comboBox2.Text;
					qry2 = "";
					qry2 = "select (select h_title from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' and hsyy = " + YY2 + " " + hb_gubun1 + hs_sdate;
				}
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[8].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 200;
				dataGridView1.Columns[1].Width = 120;
				dataGridView1.Columns[2].Width = 80;
				dataGridView1.Columns[3].Width = 80;
				dataGridView1.Columns[4].Width = 80;
				dataGridView1.Columns[5].Width = 100;
				dataGridView1.Columns[6].Width = 100;
				dataGridView1.Columns[7].Width = 100;
				dataGridView1.Columns[12].Width = 300;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 100;
				if (dataGridView1.RowCount > 10)
				{
					dataGridView1.Columns[8].Width = 55;
				}
				else
				{
					dataGridView1.Columns[8].Width = 72;
				}
				break;
			case 1:
				if (comboBox4.SelectedIndex > 0)
				{
					qry2 = "";
					qry2 = "select (select h_title from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' and hnum = " + hnum + " " + hb_gubun1 + hs_sdate;
				}
				else
				{
					qry2 = "";
					qry2 = "select (select h_title from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' and (select h_class from hmaster where hnum = haengsa.hnum) = '" + H_CLASS + "' and hsyy = '" + comboBox5.Text + "' " + hb_gubun1 + hs_sdate;
				}
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[8].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 200;
				dataGridView1.Columns[1].Width = 120;
				dataGridView1.Columns[2].Width = 80;
				dataGridView1.Columns[3].Width = 80;
				dataGridView1.Columns[4].Width = 80;
				dataGridView1.Columns[5].Width = 100;
				dataGridView1.Columns[6].Width = 100;
				dataGridView1.Columns[7].Width = 100;
				dataGridView1.Columns[12].Width = 300;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 100;
				if (dataGridView1.RowCount > 10)
				{
					dataGridView1.Columns[8].Width = 55;
				}
				else
				{
					dataGridView1.Columns[8].Width = 72;
				}
				break;
			}
			Dongchamsiju5();
		}

		public void Dongchamsiju4()
		{
			hsjeobsu.HSJ5();
			hsjeobsu.HSJ6();
		}

		private void Dongchamsiju5()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (dataGridView1.RowCount == 0)
			{
				label5.Text = "0원";
				label7.Text = "0원";
				label9.Text = "0원";
				return;
			}
			foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
			{
				num += Convert.ToInt32(item.Cells[5].Value);
				num3 += Convert.ToInt32(item.Cells[6].Value);
				num2 += Convert.ToInt32(item.Cells[7].Value);
			}
			label5.Text = num.ToString("#,##0원");
			label7.Text = num3.ToString("#,##0원");
			label9.Text = num2.ToString("#,##0원");
		}

		private void Dongchamsiju_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (Chukwonmun1.frmChild7)
			{
				Chukwonmun1.frmChild7 = false;
				Chukwonmun1.formclsd1 = 1;
			}
			else if (HSJeobsu.frmChild13)
			{
				HSJeobsu.frmChild13 = false;
			}
			else if (Main.frmChild5)
			{
				Main.frmChild5 = false;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void Dongchamsiju_Load(object sender, EventArgs e)
		{
			formclsd1 = 1;
			if (Chukwonmun1.frmChild7)
			{
				mcode = Chukwonmun1.MCODE1;
			}
			else if (HSJeobsu.frmChild13)
			{
				mcode = HSJSincheongja.MCODE;
			}
			else if (Main.frmChild5)
			{
				mcode = Main.MCODE1;
			}
			comboBox2.Items.Clear();
			comboBox2.Items.Add("전체보기");
			for (int i = 2006; i <= 2050; i++)
			{
				comboBox2.Items.Add(i.ToString());
			}
			comboBox2.SelectedIndex = 0;
			comboBox2.DropDownHeight = 110;
			comboBox5.Items.Clear();
			comboBox5.Items.Add("전체보기");
			for (int j = 2006; j <= 2050; j++)
			{
				comboBox5.Items.Add(j.ToString());
			}
			comboBox5.Text = DateTime.Now.ToString("yyyy");
			comboBox5.DropDownHeight = 110;
			YY = comboBox5.Text;
			comboBox7.Items.Clear();
			comboBox7.Items.Add("전체보기");
			for (int k = 2006; k <= 2050; k++)
			{
				comboBox7.Items.Add(k.ToString());
			}
			comboBox7.Text = DateTime.Now.ToString("yyyy");
			comboBox7.DropDownHeight = 110;
			comboBox1.SelectedIndex = 0;
			comboBox9.SelectedIndex = 0;
			comboBox10.SelectedIndex = 0;
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				comboBox2.Location = new Point(139, 14);
				comboBox2.Visible = true;
				comboBox3.Visible = false;
				label1.Visible = false;
				comboBox4.Visible = false;
				comboBox5.Visible = false;
				button4.Location = new Point(276, 9);
				button4.Visible = true;
				comboBox9.Location = new Point(397, 14);
				comboBox10.Location = new Point(503, 14);
				if (comboBox2.Text == "전체보기")
				{
					qry2 = "";
					qry2 = "select (select concat(yy, ' ', h_title) from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' " + hb_gubun1 + hs_sdate + "order by cast(hsyy as int) desc, (select h_title from hmaster where hnum = haengsa.hnum)";
				}
				else
				{
					YY2 = comboBox2.Text;
					qry2 = "";
					qry2 = "select (select h_title from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' and hsyy = " + YY2 + " " + hb_gubun1 + hs_sdate;
				}
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[8].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 200;
				dataGridView1.Columns[1].Width = 120;
				dataGridView1.Columns[2].Width = 80;
				dataGridView1.Columns[3].Width = 80;
				dataGridView1.Columns[4].Width = 80;
				dataGridView1.Columns[5].Width = 100;
				dataGridView1.Columns[6].Width = 100;
				dataGridView1.Columns[7].Width = 100;
				dataGridView1.Columns[12].Width = 300;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 100;
				if (dataGridView1.RowCount > 10)
				{
					dataGridView1.Columns[8].Width = 55;
				}
				else
				{
					dataGridView1.Columns[8].Width = 72;
				}
				break;
			case 1:
				comboBox2.Visible = false;
				button4.Visible = false;
				comboBox3.Visible = true;
				label1.Visible = true;
				comboBox4.Visible = true;
				comboBox3.Items.Clear();
				comboBox3.Items.Add("일반");
				comboBox3.Items.Add("인등");
				comboBox3.Items.Add("연등");
				comboBox3.Items.Add("영가");
				comboBox3.Items.Add("불사");
				comboBox3.Items.Add("정기행사");
				comboBox3.SelectedIndex = 0;
				comboBox9.Location = new Point(685, 14);
				comboBox10.Location = new Point(791, 14);
				break;
			}
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				dateTimePicker3.Location = new Point(624, 14);
				label11.Location = new Point(753, 19);
				dateTimePicker4.Location = new Point(784, 14);
				break;
			case 1:
				dateTimePicker3.Location = new Point(912, 14);
				label11.Location = new Point(1041, 19);
				dateTimePicker4.Location = new Point(1072, 14);
				break;
			}
			Dongchamsiju5();
		}

		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox1.SelectedIndex == 1)
			{
				switch (comboBox3.SelectedIndex)
				{
				case 0:
					H_CLASS = "001";
					Dongchamsiju1(H_CLASS, YY);
					comboBox9.Location = new Point(685, 14);
					comboBox10.Location = new Point(791, 14);
					comboBox5.Visible = true;
					break;
				case 1:
					H_CLASS = "002";
					Dongchamsiju1(H_CLASS, YY);
					comboBox5.Visible = false;
					comboBox9.Location = new Point(608, 14);
					break;
				case 2:
					H_CLASS = "003";
					Dongchamsiju1(H_CLASS, YY);
					comboBox9.Location = new Point(685, 14);
					comboBox10.Location = new Point(791, 14);
					comboBox5.Visible = true;
					break;
				case 3:
					H_CLASS = "004";
					Dongchamsiju1(H_CLASS, YY);
					comboBox9.Location = new Point(685, 14);
					comboBox10.Location = new Point(791, 14);
					comboBox5.Visible = true;
					break;
				case 4:
					H_CLASS = "005";
					Dongchamsiju1(H_CLASS, YY);
					comboBox9.Location = new Point(685, 14);
					comboBox10.Location = new Point(791, 14);
					comboBox5.Visible = true;
					break;
				case 5:
					H_CLASS = "006";
					Dongchamsiju1(H_CLASS, YY);
					comboBox9.Location = new Point(685, 14);
					comboBox10.Location = new Point(791, 14);
					comboBox5.Visible = true;
					break;
				}
			}
		}

		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox1.SelectedIndex == 1)
			{
				YY = comboBox5.Text;
				Dongchamsiju1(H_CLASS, YY);
			}
		}

		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox1.SelectedIndex == 0)
			{
				if (comboBox2.Text == "전체보기")
				{
					qry2 = "";
					qry2 = "select (select concat(yy, ' ', h_title) from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' " + hb_gubun1 + hs_sdate + "order by cast(hsyy as int) desc, (select h_title from hmaster where hnum = haengsa.hnum)";
				}
				else
				{
					YY2 = comboBox2.Text;
					qry2 = "";
					qry2 = "select (select h_title from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' and hsyy = " + YY2 + " " + hb_gubun1 + hs_sdate;
				}
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[8].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 200;
				dataGridView1.Columns[1].Width = 120;
				dataGridView1.Columns[2].Width = 80;
				dataGridView1.Columns[3].Width = 80;
				dataGridView1.Columns[4].Width = 80;
				dataGridView1.Columns[5].Width = 100;
				dataGridView1.Columns[6].Width = 100;
				dataGridView1.Columns[7].Width = 100;
				dataGridView1.Columns[12].Width = 300;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 100;
				if (dataGridView1.RowCount > 10)
				{
					dataGridView1.Columns[8].Width = 55;
				}
				else
				{
					dataGridView1.Columns[8].Width = 72;
				}
				Dongchamsiju5();
			}
		}

		private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex == 5 && e.Value != null && int.TryParse(e.Value.ToString(), out var result))
			{
				e.Value = result.ToString("#,##0");
			}
			if (e.ColumnIndex == 6 && e.Value != null && int.TryParse(e.Value.ToString(), out var result2))
			{
				e.Value = result2.ToString("#,##0");
			}
			if (e.ColumnIndex == 7 && e.Value != null && int.TryParse(e.Value.ToString(), out var result3))
			{
				e.Value = result3.ToString("#,##0");
			}
		}

		private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox1.SelectedIndex == 1)
			{
				comboBox8.SelectedIndex = comboBox4.SelectedIndex;
				hnum = comboBox8.Text;
				if (comboBox4.SelectedIndex > 0)
				{
					qry2 = "";
					qry2 = "select (select h_title from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' and hnum = " + hnum + " " + hb_gubun1 + hs_sdate;
				}
				else
				{
					qry2 = "";
					qry2 = "select (select h_title from hmaster where hnum = haengsa.hnum) '행사명', irum '신청자', hsjsno '접수번호', hcode '등번호', (select gubun_na from hmaster where hnum = haengsa.hnum) '회비구분', keum '동참금', ibkeum '입금액', misu '미납금', if(misu=0, '완납','미납') '구분', hnum, (select h_class from hmaster where hnum = haengsa.hnum), rcode, bigo '비고', s_date '시작일', e_date '만료일' from haengsa where mcode = '" + mcode + "' and (select h_class from hmaster where hnum = haengsa.hnum) = '" + H_CLASS + "' and hsyy = '" + comboBox5.Text + "' " + hb_gubun1 + hs_sdate;
				}
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[8].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 200;
				dataGridView1.Columns[1].Width = 120;
				dataGridView1.Columns[2].Width = 80;
				dataGridView1.Columns[3].Width = 80;
				dataGridView1.Columns[4].Width = 80;
				dataGridView1.Columns[5].Width = 100;
				dataGridView1.Columns[6].Width = 100;
				dataGridView1.Columns[7].Width = 100;
				dataGridView1.Columns[12].Width = 300;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 100;
				if (dataGridView1.RowCount > 10)
				{
					dataGridView1.Columns[8].Width = 55;
				}
				else
				{
					dataGridView1.Columns[8].Width = 72;
				}
			}
			Dongchamsiju5();
		}

		private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
		{
		}

		private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
		{
		}

		private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox7.Text == "전체보기")
			{
				qry2 = "";
				qry2 = "select chck, mcd as '계정과목', nalja as '날짜', case si_gb when 1 then bigo when 2 then concat(bigo, ' ', '(현금)') when 3 then concat(bigo, ' ', '(카드)') when 4 then concat(bigo, ' ', '(통장1)') when 5 then concat(bigo, ' ', '(통장2)') when 6 then concat(bigo, ' ', '(기타)') end 내역, keum as '금액', irum as '이름', num, '' from suib where mcode = '" + mcode + "' and del_gb = 1 order by nalja desc, (select gubun_cd from hmaster where hnum = suib.hnum), sny desc, if(snm = '', 0, cast(snm as int)) desc, num desc";
			}
			else
			{
				qry2 = "";
				qry2 = "select chck, mcd as '계정과목', nalja as '날짜', case si_gb when 1 then bigo when 2 then concat(bigo, ' ', '(현금)') when 3 then concat(bigo, ' ', '(카드)') when 4 then concat(bigo, ' ', '(통장1)') when 5 then concat(bigo, ' ', '(통장2)') when 6 then concat(bigo, ' ', '(기타)') end 내역, keum as '금액', irum as '이름', num, '' from suib where left(nalja, 4) = " + comboBox7.Text + " and mcode = '" + mcode + "' and del_gb = 1 order by nalja desc, (select gubun_cd from hmaster where hnum = suib.hnum), sny desc, if(snm = '', 0, cast(snm as int)) desc, num desc";
			}
			dataGridView2.DataSource = "";
			dataGridView2.DataSource = dbc.GetDataAll(qry2);
			dataGridView2.Columns[6].Visible = false;
			dataGridView2.Columns[7].HeaderText = "";
			dataGridView2.Columns.Remove("chck");
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			dataGridViewCheckBoxColumn.DataPropertyName = "chck";
			dataGridView2.Columns.Insert(0, dataGridViewCheckBoxColumn);
			dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView2.ColumnHeadersHeight = 30;
			dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView2.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView2.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView2.Columns[0].Width = 30;
			dataGridView2.Columns[1].Width = 200;
			dataGridView2.Columns[2].Width = 97;
			dataGridView2.Columns[4].Width = 120;
			dataGridView2.Columns[5].Width = 120;
			dataGridView2.Columns[7].Width = 500;
			if (dataGridView2.RowCount <= 10)
			{
				dataGridView2.Columns[3].Width = 365;
			}
			else
			{
				dataGridView2.Columns[3].Width = 348;
			}
			int num = 0;
			if (dataGridView2.RowCount > 0)
			{
				for (int i = 0; i < dataGridView2.RowCount; i++)
				{
					num += Convert.ToInt32(dataGridView2.Rows[i].Cells[4].Value);
				}
			}
			label10.Text = num.ToString("#,##0원");
		}

		private void dataGridView2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex == 4 && e.Value != null && int.TryParse(e.Value.ToString(), out var result))
			{
				e.Value = result.ToString("#,##0");
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			string caption = "축원에서 시주 내역 삭제";
			MessageBoxButtons buttons = MessageBoxButtons.YesNo;
			formclsd1 = 2;
			if (MessageBox.Show("축원에서 시주하신 내역만 삭제됩니다.", caption, buttons) == DialogResult.Yes)
			{
				int num = 0;
				for (int i = 0; i < dataGridView2.RowCount; i++)
				{
					_ = new string[dataGridView2.RowCount];
					DataGridViewRow dataGridViewRow = dataGridView2.Rows[i];
					if (dataGridViewRow.Cells[1].FormattedValue.ToString() == "축원에서 시주" && dataGridViewRow.Cells[0].FormattedValue.ToString() == "True")
					{
						string text = dataGridViewRow.Cells[6].FormattedValue.ToString();
						qry2 = "";
						qry2 = "delete from suib where num = '" + text + "'";
						dbc.DataUpdate(qry2);
						num++;
					}
				}
				if (num > 0)
				{
					MessageBox.Show("총 " + num + "건이 삭제되었습니다.");
					Dongchamsiju2();
				}
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE suib SET num = lpad(@COUNT:= @COUNT + 1, 12, '0')";
				dbc.DataUpdate2(qry2, qry3);
			}
			formclsd1 = 1;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			formclsd1 = 2;
			Sijuinfo1 sijuinfo = new Sijuinfo1(this);
			if (!frmChild1)
			{
				sijuinfo.TopLevel = true;
				sijuinfo.Owner = Application.OpenForms["Main"];
				sijuinfo.ShowInTaskbar = false;
				dch_MCODE1 = mcode;
				qry2 = "";
				qry2 = "select daeju from sindo1 where mcode = '" + dch_MCODE1 + "'";
				dch_DAEJU1 = dbc.GetDataValue(qry2);
				frmChild1 = true;
				sijuinfo.Show();
				sijuinfo.Sijuinfo2(1, "");
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Sijuinfo1")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void dataGridView2_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (dataGridView2.RowCount == 0 || dataGridView2.CurrentRow.Index < 0)
			{
				return;
			}
			if (e.Button == MouseButtons.Right)
			{
				if (e.ColumnIndex != 1)
				{
					return;
				}
				if (dataGridView2.Rows[e.RowIndex].Cells[1].FormattedValue.ToString() == "축원에서 시주")
				{
					formclsd1 = 2;
					string num = dataGridView2.Rows[e.RowIndex].Cells[6].FormattedValue.ToString();
					Sijuinfo1 sijuinfo = new Sijuinfo1(this);
					if (!frmChild1)
					{
						sijuinfo.TopLevel = true;
						sijuinfo.Owner = Application.OpenForms["Main"];
						sijuinfo.ShowInTaskbar = false;
						frmChild1 = true;
						sijuinfo.Show();
						sijuinfo.Sijuinfo2(2, num);
					}
					{
						foreach (Form openForm in Application.OpenForms)
						{
							if (openForm.Name == "Sijuinfo1")
							{
								openForm.Activate();
								break;
							}
						}
						return;
					}
				}
				formclsd1 = 2;
				MessageBox.Show("불사/행사/영가 내역은 수정할 수 없습니다.");
				formclsd1 = 1;
			}
			else if (e.Button == MouseButtons.Left)
			{
				DataGridViewRow currentRow = dataGridView2.CurrentRow;
				if (currentRow.Cells[0].Value.ToString() == "True")
				{
					currentRow.Cells[0].Value = 0;
				}
				else
				{
					currentRow.Cells[0].Value = 1;
				}
			}
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (dataGridView1.RowCount == 0 || e.RowIndex < 0)
			{
				return;
			}
			if (e.Button == MouseButtons.Right)
			{
				dataGridView1.Rows[e.RowIndex].Cells[1].Selected = true;
				HSJH_TEMP5 = dataGridView1.CurrentRow.Cells[9].FormattedValue.ToString();
				qry2 = "";
				qry2 = ("select gubun_na from hmaster where hnum = " + HSJH_TEMP5) ?? "";
				string dataValue = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = ("select d_gubun from hmaster where hnum = " + HSJH_TEMP5) ?? "";
				D_GUBUN = dbc.GetDataValue(qry2);
				HSJH_TEMP1 = dataGridView1.CurrentRow.Cells[11].FormattedValue.ToString();
				HSJH_TEMP2 = mcode;
				HSJH_TEMP3 = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				HSJH_TEMP4 = "";
				HSJH_TEMP6 = dataGridView1.CurrentRow.Cells[2].FormattedValue.ToString();
				H_CLASS = dataGridView1.Rows[e.RowIndex].Cells[10].FormattedValue.ToString();
				RCODE1 = dataGridView1.Rows[e.RowIndex].Cells[11].FormattedValue.ToString();
				if (comboBox1.SelectedIndex == 0)
				{
					if (comboBox2.SelectedIndex == 0)
					{
						qry2 = "";
						qry2 = ("select yy from hmaster where hnum = " + HSJH_TEMP5) ?? "";
						HSJH_TEMP7 = dbc.GetDataValue(qry2);
					}
					else
					{
						HSJH_TEMP7 = comboBox2.Text;
					}
				}
				else
				{
					HSJH_TEMP7 = comboBox5.Text;
				}
				if (frmChild2)
				{
					Application.OpenForms["HSJHoebi"].Close();
				}
				formclsd1 = 2;
				HSJHoebi hSJHoebi = new HSJHoebi(this);
				if (dataValue == "동참금")
				{
					if (!frmChild2)
					{
						hSJHoebi.TopLevel = true;
						hSJHoebi.Owner = Application.OpenForms["Main"];
						hSJHoebi.ShowInTaskbar = false;
						frmChild2 = true;
						hSJHoebi.Show();
					}
					{
						foreach (Form openForm in Application.OpenForms)
						{
							if (openForm.Name == "HSJHoebi")
							{
								openForm.Activate();
								break;
							}
						}
						return;
					}
				}
				if (!frmChild2)
				{
					hSJHoebi.TopLevel = true;
					hSJHoebi.Owner = Application.OpenForms["Main"];
					hSJHoebi.ShowInTaskbar = false;
					frmChild2 = true;
					hSJHoebi.Show();
				}
				{
					foreach (Form openForm2 in Application.OpenForms)
					{
						if (openForm2.Name == "HSJHoebi")
						{
							openForm2.Activate();
							break;
						}
					}
					return;
				}
			}
			if (e.Button == MouseButtons.Left && e.ColumnIndex == 12)
			{
				old_bigo = dataGridView1.Rows[e.RowIndex].Cells[12].FormattedValue.ToString();
				SendKeys.Send("{F2}");
			}
		}

		private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (Main.lblc100 == 1)
			{
				if (e.RowIndex >= 0 && dataGridView1.RowCount > 0)
				{
					dataGridView1.Rows[e.RowIndex].Cells[10].FormattedValue.ToString();
					DateTime.Now.ToString("yyyy");
					DateTime.Now.ToString("MM월");
					string text = dataGridView1.Rows[e.RowIndex].Cells[9].FormattedValue.ToString();
					qry2 = "";
					qry2 = "select h_title from hmaster where hnum = '" + text + "'";
					dbc.GetDataValue(qry2);
					string text2 = mcode;
					dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					qry2 = "";
					qry2 = "select trim(concat(juso, ' ', bunji)) from sindo1 where mcode = '" + text2 + "'";
					dbc.GetDataValue(qry2);
					dataGridView1.Rows[e.RowIndex].Cells[11].FormattedValue.ToString();
					button3.PerformClick();
				}
			}
			else
			{
				if (dataGridView1.RowCount <= 0 || e.RowIndex < 0)
				{
					return;
				}
				string text3 = mcode;
				string sNAME = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
				qry2 = "";
				qry2 = "select trim(concat(juso, ' ', bunji)) from sindo1 where mcode = '" + text3 + "'";
				string dataValue = dbc.GetDataValue(qry2);
				string text4 = "";
				string text5 = dataGridView1.Rows[e.RowIndex].Cells[9].FormattedValue.ToString();
				string text6 = dataGridView1.Rows[e.RowIndex].Cells[10].FormattedValue.ToString();
				string rCODE = dataGridView1.Rows[e.RowIndex].Cells[11].FormattedValue.ToString();
				qry2 = "";
				qry2 = ("select h_title from hmaster where hnum = " + text5) ?? "";
				text4 = dbc.GetDataValue(qry2);
				if (frmChild3)
				{
					Application.OpenForms["HSJeobsuM"].Close();
				}
				formclsd1 = 2;
				HSJeobsuM hSJeobsuM = new HSJeobsuM(this);
				if (!frmChild3)
				{
					hSJeobsuM.TopLevel = true;
					hSJeobsuM.Owner = Application.OpenForms["Main"];
					hSJeobsuM.ShowInTaskbar = false;
					frmChild3 = true;
					HSList.H_TITLE = text4;
					HSList.HNUM = text5;
					HSList.H_CLASS = text6;
					HSJSincheongja.MCODE = text3;
					HSJSincheongja.SNAME = sNAME;
					HSJSincheongja.JUSO = dataValue;
					HSJSincheongja.RCODE = rCODE;
					if (text6 == "006")
					{
						HSList.YY = DateTime.Now.ToString("yyyy");
						HSList.MM = DateTime.Now.ToString("MM월");
					}
					hSJeobsuM.Show();
				}
				foreach (Form openForm in Application.OpenForms)
				{
					if (openForm.Name == "HSJeobsuM")
					{
						openForm.Activate();
						break;
					}
				}
			}
		}

		private void Dongchamsiju_Deactivate(object sender, EventArgs e)
		{
		}

		private void Dongchamsiju_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
		}

		private void button4_Click(object sender, EventArgs e)
		{
			btn4Txt1 = button4.Text;
			if (btn4Txt1 == "현재년도만")
			{
				comboBox2.Text = DateTime.Now.Year.ToString();
				button4.Text = "전체보기";
				btn4Txt1 = button4.Text;
			}
			else
			{
				comboBox2.SelectedIndex = 0;
				button4.Text = "현재년도만";
				btn4Txt1 = button4.Text;
			}
		}

		private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox9.SelectedIndex)
			{
			case 0:
				hb_gubun1 = "";
				break;
			case 1:
				hb_gubun1 = "and if(misu=0, '완납','미납') = '완납' ";
				break;
			case 2:
				hb_gubun1 = "and if(misu=0, '완납','미납') = '미납' ";
				break;
			}
			Dongchamsiju3();
		}

		private void comboBox10_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				dateTimePicker3.Location = new Point(624, 14);
				label11.Location = new Point(753, 19);
				dateTimePicker4.Location = new Point(784, 14);
				break;
			case 1:
				dateTimePicker3.Location = new Point(912, 14);
				label11.Location = new Point(1041, 19);
				dateTimePicker4.Location = new Point(1072, 14);
				break;
			}
			switch (comboBox10.SelectedIndex)
			{
			case 0:
				dateTimePicker3.Visible = false;
				label11.Visible = false;
				dateTimePicker4.Visible = false;
				hs_sdate = "";
				break;
			case 1:
			{
				dateTimePicker3.Visible = true;
				label11.Visible = true;
				dateTimePicker4.Visible = true;
				string text = dateTimePicker3.Value.ToString("yyyy-MM-dd");
				string text2 = dateTimePicker4.Value.ToString("yyyy-MM-dd");
				hs_sdate = "and s_date between '" + text + "' and '" + text2 + "' ";
				break;
			}
			}
			Dongchamsiju3();
		}

		private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
		{
			string text = dateTimePicker3.Value.ToString("yyyy-MM-dd");
			string text2 = dateTimePicker4.Value.ToString("yyyy-MM-dd");
			hs_sdate = "and s_date between '" + text + "' and '" + text2 + "' ";
			Dongchamsiju3();
		}

		private void dateTimePicker4_ValueChanged(object sender, EventArgs e)
		{
			string text = dateTimePicker3.Value.ToString("yyyy-MM-dd");
			string text2 = dateTimePicker4.Value.ToString("yyyy-MM-dd");
			hs_sdate = "and s_date between '" + text + "' and '" + text2 + "' ";
			Dongchamsiju3();
		}

		private void button7_Click(object sender, EventArgs e)
		{
			btn7Txt1 = button7.Text;
			if (btn7Txt1 == "현재년도만")
			{
				comboBox7.Text = DateTime.Now.Year.ToString();
				button7.Text = "전체보기";
				btn7Txt1 = button7.Text;
			}
			else
			{
				comboBox7.SelectedIndex = 0;
				button7.Text = "현재년도만";
				btn7Txt1 = button7.Text;
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			ds = new DataSet();
			dt = new DataTable();
			dt.Columns.Add("t_daeju", typeof(string));
			dt.Columns.Add("t_h_title", typeof(string));
			dt.Columns.Add("t_s_date", typeof(string));
			dt.Columns.Add("t_mcode", typeof(string));
			dt.Columns.Add("h_title", typeof(string));
			dt.Columns.Add("irum", typeof(string));
			dt.Columns.Add("keum", typeof(int));
			dt.Columns.Add("misu", typeof(int));
			dt.Columns.Add("nalja", typeof(string));
			dt.Columns.Add("gido", typeof(string));
			string text = "";
			qry2 = "";
			qry2 = "select daeju from sindo1 where mcode = '" + mcode + "'";
			string dataValue = dbc.GetDataValue(qry2);
			string text2 = "";
			string text3 = "";
			string text4 = mcode;
			switch (comboBox10.SelectedIndex)
			{
			case 0:
				text3 = "전체";
				break;
			case 1:
				text3 = dateTimePicker3.Value.ToString("yyyy-MM-dd") + "~" + dateTimePicker4.Value.ToString("yyyy-MM-dd");
				break;
			}
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				if (comboBox2.Text == "전체보기")
				{
					text = "";
					text = "where mcode = '" + mcode + "' " + hb_gubun1 + hs_sdate;
				}
				else
				{
					YY2 = comboBox2.Text;
					text = "";
					text = "where mcode = '" + mcode + "' and hsyy = " + YY2 + " " + hb_gubun1 + hs_sdate;
				}
				text2 = "전체";
				break;
			case 1:
				if (comboBox4.SelectedIndex > 0)
				{
					text = "";
					text = "where mcode = '" + mcode + "' and hnum = " + hnum + " " + hb_gubun1 + hs_sdate;
				}
				else
				{
					text = "";
					text = "where mcode = '" + mcode + "' and (select h_class from hmaster where hnum = haengsa.hnum) = '" + H_CLASS + "' and hsyy = '" + comboBox5.Text + "' " + hb_gubun1 + hs_sdate;
				}
				text2 = comboBox3.Text + "의 " + comboBox4.Text;
				break;
			}
			qry2 = "";
			qry2 = "select count(*) from haengsa " + text;
			if (dbc.TBCOUNT(qry2) > 0)
			{
				qry2 = "";
				qry2 = "select (select h_title from hmaster where hnum = haengsa.hnum) '행사명', concat(irum, ' (', lpad(hcode, 6, ' '), ' )') '이름', keum '동참금', misu '미납금', concat(s_date, '~', e_date) '만료일', gido '기도' from haengsa " + text;
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					dt.Rows.Add(dataValue, text2, text3, text4, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString());
				}
				dr.Close();
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\dchsj1.xml");
				Pre_Dchsj1 pre_Dchsj = new Pre_Dchsj1();
				if (!frmChild4)
				{
					pre_Dchsj.TopLevel = true;
					pre_Dchsj.Owner = Application.OpenForms["Main"];
					pre_Dchsj.ShowInTaskbar = false;
					frmChild4 = true;
					Dchsj = "1";
					pre_Dchsj.Show();
				}
				{
					foreach (Form openForm in Application.OpenForms)
					{
						if (openForm.Name == "Pre_Dchsj1")
						{
							openForm.Activate();
							break;
						}
					}
					return;
				}
			}
			MessageBox.Show("출력할 수 있는 자료가 없습니다.");
		}

		private void button6_Click(object sender, EventArgs e)
		{
			ds = new DataSet();
			dt = new DataTable();
			dt.Columns.Add("t_title", typeof(string));
			dt.Columns.Add("nalja", typeof(string));
			dt.Columns.Add("mcd", typeof(string));
			dt.Columns.Add("bigo", typeof(string));
			dt.Columns.Add("keum", typeof(int));
			dt.Columns.Add("irum", typeof(string));
			string text = "";
			qry2 = "";
			qry2 = "select daeju from sindo1 where mcode = '" + mcode + "'";
			string dataValue = dbc.GetDataValue(qry2);
			string text2 = "";
			if (comboBox7.Text == "전체보기")
			{
				text = "";
				text = "where mcode = '" + mcode + "' and del_gb = 1 order by nalja";
				text2 = dataValue + " 씨댁 시주내역[전체]";
			}
			else
			{
				text = "";
				text = "where left(nalja, 4) = " + comboBox7.Text + " and mcode = '" + mcode + "' and del_gb = 1 order by nalja";
				text2 = dataValue + " 씨댁 시주내역[" + comboBox7.Text + "년]";
			}
			qry2 = "";
			qry2 = "select count(*) from suib " + text;
			if (dbc.TBCOUNT(qry2) > 0)
			{
				qry2 = "";
				qry2 = "select chck, mcd as '계정과목', nalja as '날짜', case si_gb when 1 then bigo when 2 then concat(bigo, ' ', '(현금)') when 3 then concat(bigo, ' ', '(카드)') when 4 then concat(bigo, ' ', '(통장1)') when 5 then concat(bigo, ' ', '(통장2)') when 6 then concat(bigo, ' ', '(기타)') end 내역, keum as '금액', irum as '이름', num, '' from suib " + text;
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					dt.Rows.Add(text2, dr[2].ToString(), dr[1].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString());
				}
				dr.Close();
				ds.Tables.Add(dt);
				ds.WriteXmlSchema("xml\\dchsj2.xml");
				Pre_Dchsj1 pre_Dchsj = new Pre_Dchsj1();
				if (!frmChild4)
				{
					pre_Dchsj.TopLevel = true;
					pre_Dchsj.Owner = Application.OpenForms["Main"];
					pre_Dchsj.ShowInTaskbar = false;
					frmChild4 = true;
					Dchsj = "2";
					pre_Dchsj.Show();
				}
				{
					foreach (Form openForm in Application.OpenForms)
					{
						if (openForm.Name == "Pre_Dchsj1")
						{
							openForm.Activate();
							break;
						}
					}
					return;
				}
			}
			MessageBox.Show("출력할 수 있는 자료가 없습니다.");
		}

		private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == 12)
			{
				dataGridView1.ReadOnly = false;
			}
			else
			{
				dataGridView1.ReadOnly = true;
			}
		}

		private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			HSJH_TEMP5 = dataGridView1.Rows[e.RowIndex].Cells[9].FormattedValue.ToString();
			RCODE1 = dataGridView1.Rows[e.RowIndex].Cells[11].FormattedValue.ToString();
			string text = "";
			string caption = "금강장사3.0";
			MessageBoxButtons buttons = MessageBoxButtons.YesNo;
			if (MessageBox.Show("저장 하시겠습니까?", caption, buttons, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				text = dataGridView1.Rows[e.RowIndex].Cells[12].FormattedValue.ToString();
				qry2 = "";
				qry2 = "update haengsa set bigo = '" + text + "' where hnum = " + HSJH_TEMP5 + " and rcode = '" + RCODE1 + "'";
				dbc.DataUpdate(qry2);
			}
			else
			{
				dataGridView1.Rows[e.RowIndex].Cells[12].Value = old_bigo;
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			if (dataGridView2.RowCount == 0)
			{
				MessageBox.Show("시주내역이 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (DataGridViewRow item in (IEnumerable)dataGridView2.Rows)
			{
				if (item.Cells[0].Value.ToString() == "True")
				{
					num = 1;
					num2++;
				}
			}
			if (num == 0)
			{
				MessageBox.Show("시주내역을 선택해 주세요.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if (num2 > 15)
			{
				MessageBox.Show("한 번에 인쇄할 수 있는 시주내역은 최대 15개입니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				new Receipt(mcode, dataGridView2).ShowDialog();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.Dongchamsiju));
			this.panel1 = new System.Windows.Forms.Panel();
			this.button8 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.dateTimePicker4 = new System.Windows.Forms.DateTimePicker();
			this.label11 = new System.Windows.Forms.Label();
			this.dateTimePicker3 = new System.Windows.Forms.DateTimePicker();
			this.comboBox10 = new System.Windows.Forms.ComboBox();
			this.comboBox9 = new System.Windows.Forms.ComboBox();
			this.button4 = new System.Windows.Forms.Button();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.comboBox8 = new System.Windows.Forms.ComboBox();
			this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
			this.label3 = new System.Windows.Forms.Label();
			this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			this.comboBox6 = new System.Windows.Forms.ComboBox();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dataGridView2 = new System.Windows.Forms.DataGridView();
			this.label2 = new System.Windows.Forms.Label();
			this.comboBox7 = new System.Windows.Forms.ComboBox();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.comboBox5 = new System.Windows.Forms.ComboBox();
			this.comboBox4 = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.comboBox3 = new System.Windows.Forms.ComboBox();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.button8);
			this.panel1.Controls.Add(this.button7);
			this.panel1.Controls.Add(this.button6);
			this.panel1.Controls.Add(this.button5);
			this.panel1.Controls.Add(this.dateTimePicker4);
			this.panel1.Controls.Add(this.label11);
			this.panel1.Controls.Add(this.dateTimePicker3);
			this.panel1.Controls.Add(this.comboBox10);
			this.panel1.Controls.Add(this.comboBox9);
			this.panel1.Controls.Add(this.button4);
			this.panel1.Controls.Add(this.label10);
			this.panel1.Controls.Add(this.label9);
			this.panel1.Controls.Add(this.label8);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.comboBox8);
			this.panel1.Controls.Add(this.dateTimePicker2);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.dateTimePicker1);
			this.panel1.Controls.Add(this.comboBox6);
			this.panel1.Controls.Add(this.button3);
			this.panel1.Controls.Add(this.button2);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Controls.Add(this.dataGridView2);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.comboBox7);
			this.panel1.Controls.Add(this.dataGridView1);
			this.panel1.Controls.Add(this.comboBox5);
			this.panel1.Controls.Add(this.comboBox4);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.comboBox3);
			this.panel1.Controls.Add(this.comboBox2);
			this.panel1.Controls.Add(this.comboBox1);
			this.panel1.Location = new System.Drawing.Point(12, 12);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1460, 738);
			this.panel1.TabIndex = 0;
			this.button8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button8.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button8.ForeColor = System.Drawing.Color.Black;
			this.button8.Location = new System.Drawing.Point(929, 408);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(120, 45);
			this.button8.TabIndex = 65;
			this.button8.Text = "영수증 인쇄";
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.button8_Click);
			this.button7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button7.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button7.ForeColor = System.Drawing.Color.Black;
			this.button7.Location = new System.Drawing.Point(557, 413);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(110, 40);
			this.button7.TabIndex = 64;
			this.button7.Text = "전체보기";
			this.button7.UseVisualStyleBackColor = false;
			this.button7.Click += new System.EventHandler(this.button7_Click);
			this.button6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button6.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.ForeColor = System.Drawing.Color.Black;
			this.button6.Location = new System.Drawing.Point(1055, 408);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(120, 45);
			this.button6.TabIndex = 63;
			this.button6.Text = "시주내역 인쇄";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.button5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(1221, 12);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(120, 45);
			this.button5.TabIndex = 62;
			this.button5.Text = "동참내역 인쇄";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.dateTimePicker4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dateTimePicker4.CustomFormat = "yyyy-MM-dd";
			this.dateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker4.Location = new System.Drawing.Point(1072, 14);
			this.dateTimePicker4.Name = "dateTimePicker4";
			this.dateTimePicker4.Size = new System.Drawing.Size(123, 29);
			this.dateTimePicker4.TabIndex = 61;
			this.dateTimePicker4.ValueChanged += new System.EventHandler(this.dateTimePicker4_ValueChanged);
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("휴먼둥근헤드라인", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
			this.label11.Location = new System.Drawing.Point(1041, 19);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(25, 22);
			this.label11.TabIndex = 60;
			this.label11.Text = "~";
			this.dateTimePicker3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dateTimePicker3.CustomFormat = "yyyy-MM-dd";
			this.dateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker3.Location = new System.Drawing.Point(912, 14);
			this.dateTimePicker3.Name = "dateTimePicker3";
			this.dateTimePicker3.Size = new System.Drawing.Size(123, 29);
			this.dateTimePicker3.TabIndex = 59;
			this.dateTimePicker3.ValueChanged += new System.EventHandler(this.dateTimePicker3_ValueChanged);
			this.comboBox10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox10.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox10.FormattingEnabled = true;
			this.comboBox10.Items.AddRange(new object[2] { "시작일 전체", "시작일 설정" });
			this.comboBox10.Location = new System.Drawing.Point(791, 14);
			this.comboBox10.Name = "comboBox10";
			this.comboBox10.Size = new System.Drawing.Size(115, 29);
			this.comboBox10.TabIndex = 58;
			this.comboBox10.SelectedIndexChanged += new System.EventHandler(this.comboBox10_SelectedIndexChanged);
			this.comboBox9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox9.FormattingEnabled = true;
			this.comboBox9.Items.AddRange(new object[3] { "구분 전체", "구분 완납", "구분 미납" });
			this.comboBox9.Location = new System.Drawing.Point(685, 14);
			this.comboBox9.Name = "comboBox9";
			this.comboBox9.Size = new System.Drawing.Size(100, 29);
			this.comboBox9.TabIndex = 57;
			this.comboBox9.SelectedIndexChanged += new System.EventHandler(this.comboBox9_SelectedIndexChanged);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(276, 9);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(110, 40);
			this.button4.TabIndex = 56;
			this.button4.Text = "현재년도만";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Visible = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.label10.BackColor = System.Drawing.Color.White;
			this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(259, 417);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(292, 33);
			this.label10.TabIndex = 55;
			this.label10.Text = "0원";
			this.label10.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.label9.BackColor = System.Drawing.Color.White;
			this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label9.Location = new System.Drawing.Point(1154, 336);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(293, 33);
			this.label9.TabIndex = 54;
			this.label9.Text = "0원";
			this.label9.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.label8.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label8.Location = new System.Drawing.Point(1034, 336);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(121, 33);
			this.label8.TabIndex = 53;
			this.label8.Text = "미납금 합계 :";
			this.label7.BackColor = System.Drawing.Color.White;
			this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label7.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label7.Location = new System.Drawing.Point(743, 336);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(292, 33);
			this.label7.TabIndex = 52;
			this.label7.Text = "0원";
			this.label7.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.label6.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(623, 336);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(121, 33);
			this.label6.TabIndex = 51;
			this.label6.Text = "입금액 합계 :";
			this.label5.BackColor = System.Drawing.Color.White;
			this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(332, 336);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(292, 33);
			this.label5.TabIndex = 50;
			this.label5.Text = "0원";
			this.label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.label4.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(212, 336);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(121, 33);
			this.label4.TabIndex = 49;
			this.label4.Text = "동참금 합계 :";
			this.comboBox8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox8.FormattingEnabled = true;
			this.comboBox8.Location = new System.Drawing.Point(681, 68);
			this.comboBox8.Name = "comboBox8";
			this.comboBox8.Size = new System.Drawing.Size(121, 29);
			this.comboBox8.TabIndex = 48;
			this.comboBox8.Visible = false;
			this.dateTimePicker2.Location = new System.Drawing.Point(424, 68);
			this.dateTimePicker2.Name = "dateTimePicker2";
			this.dateTimePicker2.Size = new System.Drawing.Size(223, 29);
			this.dateTimePicker2.TabIndex = 47;
			this.dateTimePicker2.Visible = false;
			this.dateTimePicker2.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
			this.label3.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label3.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.label3.Location = new System.Drawing.Point(368, 68);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(50, 29);
			this.label3.TabIndex = 46;
			this.label3.Text = "부터";
			this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.label3.Visible = false;
			this.dateTimePicker1.Location = new System.Drawing.Point(139, 68);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(223, 29);
			this.dateTimePicker1.TabIndex = 45;
			this.dateTimePicker1.Visible = false;
			this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
			this.comboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox6.FormattingEnabled = true;
			this.comboBox6.Items.AddRange(new object[2] { "전체보기", "시작일설정" });
			this.comboBox6.Location = new System.Drawing.Point(12, 68);
			this.comboBox6.Name = "comboBox6";
			this.comboBox6.Size = new System.Drawing.Size(121, 29);
			this.comboBox6.TabIndex = 6;
			this.comboBox6.Visible = false;
			this.comboBox6.SelectedIndexChanged += new System.EventHandler(this.comboBox6_SelectedIndexChanged);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(1347, 12);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 45);
			this.button3.TabIndex = 44;
			this.button3.Text = "종 료";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(1347, 408);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 45);
			this.button2.TabIndex = 43;
			this.button2.Text = "삭 제";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(1181, 408);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(160, 45);
			this.button1.TabIndex = 42;
			this.button1.Text = "축원에서 시주입력";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.dataGridView2.AllowUserToAddRows = false;
			this.dataGridView2.AllowUserToDeleteRows = false;
			this.dataGridView2.AllowUserToResizeRows = false;
			this.dataGridView2.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView2.Location = new System.Drawing.Point(12, 463);
			this.dataGridView2.MultiSelect = false;
			this.dataGridView2.Name = "dataGridView2";
			this.dataGridView2.ReadOnly = true;
			this.dataGridView2.RowHeadersVisible = false;
			this.dataGridView2.RowTemplate.Height = 23;
			this.dataGridView2.Size = new System.Drawing.Size(1435, 262);
			this.dataGridView2.TabIndex = 41;
			this.dataGridView2.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView2_CellFormatting);
			this.dataGridView2.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView2_CellMouseClick);
			this.label2.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(139, 417);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(121, 33);
			this.label2.TabIndex = 40;
			this.label2.Text = "시주금 합계 :";
			this.comboBox7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox7.FormattingEnabled = true;
			this.comboBox7.Location = new System.Drawing.Point(12, 419);
			this.comboBox7.Name = "comboBox7";
			this.comboBox7.Size = new System.Drawing.Size(121, 29);
			this.comboBox7.TabIndex = 39;
			this.comboBox7.SelectedIndexChanged += new System.EventHandler(this.comboBox7_SelectedIndexChanged);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(12, 67);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(1435, 262);
			this.dataGridView1.TabIndex = 38;
			this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
			this.dataGridView1.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEnter);
			this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			this.comboBox5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox5.FormattingEnabled = true;
			this.comboBox5.Location = new System.Drawing.Point(558, 14);
			this.comboBox5.Name = "comboBox5";
			this.comboBox5.Size = new System.Drawing.Size(121, 29);
			this.comboBox5.TabIndex = 5;
			this.comboBox5.Visible = false;
			this.comboBox5.SelectedIndexChanged += new System.EventHandler(this.comboBox5_SelectedIndexChanged);
			this.comboBox4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox4.FormattingEnabled = true;
			this.comboBox4.Location = new System.Drawing.Point(352, 14);
			this.comboBox4.Name = "comboBox4";
			this.comboBox4.Size = new System.Drawing.Size(200, 29);
			this.comboBox4.TabIndex = 4;
			this.comboBox4.Visible = false;
			this.comboBox4.SelectedIndexChanged += new System.EventHandler(this.comboBox4_SelectedIndexChanged);
			this.label1.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(266, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(80, 33);
			this.label1.TabIndex = 3;
			this.label1.Text = "행사명 :";
			this.label1.Visible = false;
			this.comboBox3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Items.AddRange(new object[6] { "일반", "인등", "연등", "영가", "불사", "정기행사" });
			this.comboBox3.Location = new System.Drawing.Point(139, 14);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new System.Drawing.Size(121, 29);
			this.comboBox3.TabIndex = 2;
			this.comboBox3.Visible = false;
			this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
			this.comboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new System.Drawing.Point(631, 14);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(121, 29);
			this.comboBox2.TabIndex = 1;
			this.comboBox2.Visible = false;
			this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[2] { "전체행사", "행사분류" });
			this.comboBox1.Location = new System.Drawing.Point(12, 14);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(121, 29);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(1484, 762);
			base.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.MinimizeBox = false;
			base.Name = "Dongchamsiju";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "동참시주조회";
			base.Deactivate += new System.EventHandler(this.Dongchamsiju_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Dongchamsiju_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Dongchamsiju_FormClosed);
			base.Load += new System.EventHandler(this.Dongchamsiju_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
		}
	}
}
