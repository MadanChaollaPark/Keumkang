using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class AdminHaengsaList : FormClass
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		private MySqlDataReader dr;

		private string qry2 = "";

		private string where1 = "";

		private string where2 = "";

		private string where3 = "";

		private string where4 = "";

		private string where5 = "";

		private string where6 = "";

		private string column = "";

		private string orderby = "";

		private string H_CLASS = "";

		private string HNUM = "0";

		private string H_TITLE = "";

		private string hsyy = DateTime.Now.ToString("yyyy-MM-dd");

		private int cbo4;

		private IContainer components;

		private TextBox textBox1;

		private Button button1;

		private Button button2;

		private Button button3;

		private DataGridView dataGridView1;

		private ComboBox comboBox1;

		private Label label3;

		private ComboBox comboBox2;

		private Label label1;

		private ComboBox comboBox3;

		private DateTimePicker dateTimePicker1;

		private Label label2;

		private DateTimePicker dateTimePicker2;

		private Label label4;

		private ComboBox comboBox4;

		private ComboBox comboBox5;

		private Label label5;

		private ComboBox comboBox6;

		private ComboBox comboBox7;

		private Panel panel3;

		private Label label13;

		private Label label12;

		public AdminHaengsaList()
		{
			InitializeComponent();
		}

		public AdminHaengsaList(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private void HaengsaListFind1()
		{
			string text = textBox1.Text;
			if (text == "")
			{
				qry2 = "";
				qry2 = "select (select h_name from hclass where h_class = (select h_class from hmaster where hnum = h.hnum)) 구분, (select h_title from hmaster where hnum = h.hnum) 행사명, h.mcode 축원번호, h.irum 이름, s2.handphone 휴대전화, h.hsjsno 접수번호, h.hcode 등번호, (select gubun_na from hmaster where hnum = h.hnum) 회비구분, h.keum 동참금, h.ibkeum 입금액, h.misu 미납금, if(h.misu=0,'완납','미납') 회비, h.s_date 시작일, h.e_date 만료일, h.worker 작업자, concat(s1.juso, ' ', s1.bunji) 주소 from haengsa h join sindo2 s2 on h.rcode=s2.rcode join sindo1 s1 on s2.mcode=s1.mcode where h.mcode != '' " + where3 + where4 + where5 + where6 + orderby;
			}
			else
			{
				if (textBox1.Text == "")
				{
					MessageBox.Show("검색어를 입력해주세요.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				qry2 = "";
				qry2 = "select (select h_name from hclass where h_class = (select h_class from hmaster where hnum = h.hnum)) 구분, (select h_title from hmaster where hnum = h.hnum) 행사명, h.mcode 축원번호, h.irum 이름, s2.handphone 휴대전화, h.hsjsno 접수번호, h.hcode 등번호, (select gubun_na from hmaster where hnum = h.hnum) 회비구분, h.keum 동참금, h.ibkeum 입금액, h.misu 미납금, if(h.misu=0,'완납','미납') 회비, h.s_date 시작일, h.e_date 만료일, h.worker 작업자, concat(s1.juso, ' ', s1.bunji) 주소 from haengsa h join sindo2 s2 on h.rcode=s2.rcode join sindo1 s1 on s2.mcode=s1.mcode where h.mcode != '' " + where1 + text + where2 + where3 + where4 + where5 + where6 + orderby;
			}
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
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
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[13].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[14].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[15].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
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
			dataGridView1.Columns[11].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[12].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[13].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[14].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[15].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[0].Width = 75;
			dataGridView1.Columns[1].Width = 200;
			dataGridView1.Columns[2].Width = 106;
			dataGridView1.Columns[3].Width = 150;
			dataGridView1.Columns[4].Width = 124;
			dataGridView1.Columns[5].Width = 80;
			dataGridView1.Columns[6].Width = 80;
			dataGridView1.Columns[7].Width = 80;
			dataGridView1.Columns[8].Width = 90;
			dataGridView1.Columns[9].Width = 90;
			dataGridView1.Columns[10].Width = 90;
			dataGridView1.Columns[11].Width = 48;
			dataGridView1.Columns[12].Width = 97;
			dataGridView1.Columns[13].Width = 97;
			dataGridView1.Columns[14].Width = 100;
			dataGridView1.Columns[15].Width = 500;
			if (text != "")
			{
				if (dataGridView1.RowCount == 0)
				{
					dataGridView1.DataSource = "";
					MessageBox.Show("찾는 자료가 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					textBox1.Focus();
				}
				else
				{
					dataGridView1.Rows[0].Cells[1].Selected = true;
					dataGridView1.Select();
				}
			}
			else
			{
				textBox1.Focus();
			}
		}

		private static string translateColumnIndexToName(int index)
		{
			int num = index / 26;
			if (num > 0)
			{
				return translateColumnIndexToName(num - 1) + (char)(index % 26 + 65);
			}
			return ((char)(index % 26 + 65)).ToString() ?? "";
		}

		private void AdminHaengsaList_Load(object sender, EventArgs e)
		{
			comboBox1.SelectedIndex = 0;
			comboBox2.Items.Add("전체보기");
			comboBox2.Items.AddRange(dbc.GetKeumid());
			comboBox2.SelectedIndex = 0;
			comboBox3.SelectedIndex = 0;
			comboBox4.SelectedIndex = 0;
			comboBox5.Items.Clear();
			for (int i = 2006; i <= 2050; i++)
			{
				comboBox5.Items.Add(i.ToString());
			}
			comboBox5.Text = DateTime.Now.ToString("yyyy");
			comboBox5.DropDownHeight = 107;
			textBox1.Focus();
		}

		private void CBO6()
		{
			if (cbo4 == 2)
			{
				qry2 = "";
				qry2 = "select count(h_title) from hmaster where h_class = '002'";
				string[] array = new string[Convert.ToInt32(dbc.GetDataValue(qry2))];
				qry2 = "";
				qry2 = "select h_title from hmaster where h_class = '002' order by hnum*1";
				dr = dbc.GetData(qry2);
				int num = 0;
				while (dr.Read())
				{
					array[num] = dr[0].ToString();
					num++;
				}
				dr.Close();
				comboBox6.Items.Clear();
				comboBox6.Items.Add("전체보기");
				comboBox6.Items.AddRange(array);
				if (comboBox6.Items.Count > 0)
				{
					comboBox6.SelectedIndex = 0;
				}
			}
			else if (cbo4 == 1 || cbo4 > 2)
			{
				string text = "";
				switch (cbo4)
				{
				case 1:
					text = "001";
					break;
				case 3:
					text = "003";
					break;
				case 4:
					text = "004";
					break;
				case 5:
					text = "005";
					break;
				case 6:
					text = "006";
					break;
				}
				qry2 = "";
				qry2 = "select count(h_title) from hmaster where h_class = '" + text + "' and yy = '" + hsyy + "'";
				string[] array = new string[Convert.ToInt32(dbc.GetDataValue(qry2))];
				qry2 = "";
				qry2 = "select h_title from hmaster where h_class = '" + text + "' and yy = '" + hsyy + "' order by hnum*1";
				dr = dbc.GetData(qry2);
				int num2 = 0;
				while (dr.Read())
				{
					array[num2] = dr[0].ToString();
					num2++;
				}
				dr.Close();
				comboBox6.Items.Clear();
				comboBox6.Items.Add("전체보기");
				comboBox6.Items.AddRange(array);
				if (comboBox6.Items.Count > 0)
				{
					comboBox6.SelectedIndex = 0;
				}
			}
		}

		private void CBO7()
		{
			if (cbo4 == 2)
			{
				qry2 = "";
				qry2 = "select count(hnum) from hmaster where h_class = '002'";
				string[] array = new string[Convert.ToInt32(dbc.GetDataValue(qry2))];
				qry2 = "";
				qry2 = "select hnum from hmaster where h_class = '002' order by hnum*1";
				dr = dbc.GetData(qry2);
				int num = 0;
				while (dr.Read())
				{
					array[num] = dr[0].ToString();
					num++;
				}
				dr.Close();
				comboBox7.Items.Clear();
				comboBox7.Items.Add("전체보기");
				comboBox7.Items.AddRange(array);
				if (comboBox7.Items.Count > 0)
				{
					comboBox7.SelectedIndex = 0;
				}
			}
			else if (cbo4 == 1 || cbo4 > 2)
			{
				string text = "";
				switch (cbo4)
				{
				case 1:
					text = "001";
					break;
				case 3:
					text = "003";
					break;
				case 4:
					text = "004";
					break;
				case 5:
					text = "005";
					break;
				case 6:
					text = "006";
					break;
				}
				qry2 = "";
				qry2 = "select count(hnum) from hmaster where h_class = '" + text + "' and yy = '" + hsyy + "'";
				string[] array = new string[Convert.ToInt32(dbc.GetDataValue(qry2))];
				qry2 = "";
				qry2 = "select hnum from hmaster where h_class = '" + text + "' and yy = '" + hsyy + "' order by hnum*1";
				dr = dbc.GetData(qry2);
				int num2 = 0;
				while (dr.Read())
				{
					array[num2] = dr[0].ToString();
					num2++;
				}
				dr.Close();
				comboBox7.Items.Clear();
				comboBox7.Items.Add("전체보기");
				comboBox7.Items.AddRange(array);
				if (comboBox7.Items.Count > 0)
				{
					comboBox7.SelectedIndex = 0;
				}
			}
		}

		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox3.SelectedIndex)
			{
			case 0:
				dateTimePicker1.Visible = false;
				label2.Visible = false;
				dateTimePicker2.Visible = false;
				where4 = "";
				break;
			case 1:
				dateTimePicker1.Visible = true;
				label2.Visible = true;
				dateTimePicker2.Visible = true;
				where4 = string.Concat("and h.s_date between '", dateTimePicker1.Value, "' and '", dateTimePicker2.Value, "' ");
				break;
			}
			HaengsaListFind1();
		}

		private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
		{
			cbo4 = comboBox4.SelectedIndex;
			if (cbo4 == 0)
			{
				comboBox6.Enabled = false;
				comboBox5.Enabled = false;
			}
			else if (cbo4 == 2)
			{
				comboBox6.Enabled = true;
				comboBox5.Enabled = false;
			}
			else
			{
				comboBox6.Enabled = true;
				comboBox5.Enabled = true;
			}
			switch (cbo4)
			{
			case 0:
				where5 = "";
				where6 = "";
				H_CLASS = "";
				break;
			case 1:
				where5 = "";
				where5 = "and (select h_class from hmaster where hnum = h.hnum) = '001' ";
				H_CLASS = "001";
				break;
			case 2:
				where5 = "";
				where5 = "and (select h_class from hmaster where hnum = h.hnum) = '002' ";
				H_CLASS = "002";
				break;
			case 3:
				where5 = "";
				where5 = "and (select h_class from hmaster where hnum = h.hnum) = '003' ";
				H_CLASS = "003";
				break;
			case 4:
				where5 = "";
				where5 = "and (select h_class from hmaster where hnum = h.hnum) = '004' ";
				H_CLASS = "004";
				break;
			case 5:
				where5 = "";
				where5 = "and (select h_class from hmaster where hnum = h.hnum) = '005' ";
				H_CLASS = "005";
				break;
			case 6:
				where5 = "";
				where5 = "and (select h_class from hmaster where hnum = h.hnum) = '006' ";
				H_CLASS = "006";
				break;
			}
			CBO7();
			CBO6();
		}

		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
			hsyy = comboBox5.Text;
			CBO7();
			CBO6();
		}

		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox6.Items.Count > 0)
			{
				H_TITLE = comboBox6.Text;
				comboBox7.SelectedIndex = comboBox6.SelectedIndex;
				if (comboBox7.Text == "전체보기")
				{
					HNUM = "0";
					where6 = "";
				}
				else
				{
					HNUM = comboBox7.Text;
					where6 = "";
					where6 = "and h.hnum = " + comboBox7.Text + " ";
				}
			}
			HaengsaListFind1();
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox2.SelectedIndex == 0)
			{
				where3 = "";
			}
			else
			{
				where3 = "and h.worker = '" + comboBox2.Text + "' ";
			}
			HaengsaListFind1();
		}

		private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
		{
			where4 = string.Concat("and h.s_date between '", dateTimePicker1.Value, "' and '", dateTimePicker2.Value, "' ");
			HaengsaListFind1();
		}

		private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
		{
			where4 = string.Concat("and h.s_date between '", dateTimePicker1.Value, "' and '", dateTimePicker2.Value, "' ");
			HaengsaListFind1();
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				button1.PerformClick();
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			HaengsaListFind1();
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (textBox1.Text != "")
			{
				textBox1.Text = "";
			}
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				column = "h.irum";
				where1 = "and " + column + " like '";
				where2 = "%' ";
				orderby = "order by h.irum, h.mcode, s2.fno";
				break;
			case 1:
				column = "s1.juso";
				where1 = "and " + column + " like '";
				where2 = "%' ";
				orderby = "order by s1.juso, h.mcode, s2.fno";
				break;
			case 2:
				column = "cast(mid(h.mcode, 3, 6) as int)";
				where1 = "and " + column + " = '";
				where2 = "' ";
				orderby = "order by h.mcode, s2.fno";
				break;
			case 3:
				column = "s2.handphone";
				where1 = "and " + column + " like '";
				where2 = "%' ";
				orderby = "order by s2.handphone, h.mcode, s2.fno";
				break;
			case 4:
				column = "h.hsjsno";
				where1 = "and " + column + " = '";
				where2 = "' ";
				orderby = "order by h.hsjsno, h.mcode, h.hcode, s2.fno";
				break;
			case 5:
				column = "h.hcode";
				where1 = "and " + column + " = '";
				where2 = "' ";
				orderby = "order by h.hcode, h.mcode, s2.fno";
				break;
			}
			HaengsaListFind1();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (dataGridView1.RowCount == 0)
			{
				MessageBox.Show("엑셀로 변환시킬 자료가 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.FileName = "";
			saveFileDialog.DefaultExt = "xlsx";
			saveFileDialog.Filter = "Excel 통합 문서|*.xlsx|Excel 97 - 2003 통합 문서|*.xls";
			saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				dbc.Export_Excel(dataGridView1, saveFileDialog.FileName);
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			int selectedIndex = main.tabControl1.SelectedIndex;
			Main.lblc123 = 0;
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

		private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			int result3;
			if (e.ColumnIndex == 8)
			{
				if (e.Value != null && int.TryParse(e.Value.ToString(), out var result))
				{
					e.Value = result.ToString("#,##0");
				}
			}
			else if (e.ColumnIndex == 9)
			{
				if (e.Value != null && int.TryParse(e.Value.ToString(), out var result2))
				{
					e.Value = result2.ToString("#,##0");
				}
			}
			else if (e.ColumnIndex == 10 && e.Value != null && int.TryParse(e.Value.ToString(), out result3))
			{
				e.Value = result3.ToString("#,##0");
			}
		}

		private void AdminHaengsaList_Shown(object sender, EventArgs e)
		{
			textBox1.Focus();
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
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.comboBox3 = new System.Windows.Forms.ComboBox();
			this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			this.label2 = new System.Windows.Forms.Label();
			this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
			this.label4 = new System.Windows.Forms.Label();
			this.comboBox4 = new System.Windows.Forms.ComboBox();
			this.comboBox5 = new System.Windows.Forms.ComboBox();
			this.label5 = new System.Windows.Forms.Label();
			this.comboBox6 = new System.Windows.Forms.ComboBox();
			this.comboBox7 = new System.Windows.Forms.ComboBox();
			this.panel3 = new System.Windows.Forms.Panel();
			this.label13 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.panel3.SuspendLayout();
			base.SuspendLayout();
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Location = new System.Drawing.Point(140, 82);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(773, 29);
			this.textBox1.TabIndex = 0;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(919, 68);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 45);
			this.button1.TabIndex = 1;
			this.button1.Text = "검 색";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(1358, 68);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 45);
			this.button2.TabIndex = 2;
			this.button2.Text = "Excel변환";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(1464, 68);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 45);
			this.button3.TabIndex = 3;
			this.button3.Text = "종 료";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(12, 119);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(1552, 612);
			this.dataGridView1.TabIndex = 4;
			this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[6] { "성명순", "주소순", "축원번호순", "휴대전화순", "접수번호순", "등번호순" });
			this.comboBox1.Location = new System.Drawing.Point(12, 82);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(121, 29);
			this.comboBox1.TabIndex = 5;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(7, 10);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(77, 25);
			this.label3.TabIndex = 6;
			this.label3.Text = "작업자 :";
			this.comboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new System.Drawing.Point(90, 12);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(121, 29);
			this.comboBox2.TabIndex = 7;
			this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(217, 10);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(77, 25);
			this.label1.TabIndex = 8;
			this.label1.Text = "시작일 :";
			this.comboBox3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Items.AddRange(new object[2] { "전체보기", "선택" });
			this.comboBox3.Location = new System.Drawing.Point(300, 12);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new System.Drawing.Size(121, 29);
			this.comboBox3.TabIndex = 9;
			this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
			this.dateTimePicker1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dateTimePicker1.CustomFormat = "yyyy년 MM월 dd일";
			this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker1.Location = new System.Drawing.Point(427, 12);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(213, 29);
			this.dateTimePicker1.TabIndex = 10;
			this.dateTimePicker1.Visible = false;
			this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(646, 10);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(48, 25);
			this.label2.TabIndex = 11;
			this.label2.Text = "부터";
			this.label2.Visible = false;
			this.dateTimePicker2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dateTimePicker2.CustomFormat = "yyyy년 MM월 dd일";
			this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker2.Location = new System.Drawing.Point(700, 12);
			this.dateTimePicker2.Name = "dateTimePicker2";
			this.dateTimePicker2.Size = new System.Drawing.Size(213, 29);
			this.dateTimePicker2.TabIndex = 12;
			this.dateTimePicker2.Visible = false;
			this.dateTimePicker2.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(7, 45);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(77, 25);
			this.label4.TabIndex = 13;
			this.label4.Text = "구\u3000분 :";
			this.comboBox4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox4.FormattingEnabled = true;
			this.comboBox4.Items.AddRange(new object[7] { "전체보기", "일반", "인등", "연등", "영가", "불사", "정기행사" });
			this.comboBox4.Location = new System.Drawing.Point(90, 47);
			this.comboBox4.Name = "comboBox4";
			this.comboBox4.Size = new System.Drawing.Size(121, 29);
			this.comboBox4.TabIndex = 14;
			this.comboBox4.SelectedIndexChanged += new System.EventHandler(this.comboBox4_SelectedIndexChanged);
			this.comboBox5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox5.FormattingEnabled = true;
			this.comboBox5.Location = new System.Drawing.Point(217, 47);
			this.comboBox5.Name = "comboBox5";
			this.comboBox5.Size = new System.Drawing.Size(121, 29);
			this.comboBox5.TabIndex = 15;
			this.comboBox5.SelectedIndexChanged += new System.EventHandler(this.comboBox5_SelectedIndexChanged);
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(344, 45);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(77, 25);
			this.label5.TabIndex = 16;
			this.label5.Text = "행사명 :";
			this.comboBox6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox6.FormattingEnabled = true;
			this.comboBox6.Location = new System.Drawing.Point(427, 47);
			this.comboBox6.Name = "comboBox6";
			this.comboBox6.Size = new System.Drawing.Size(213, 29);
			this.comboBox6.TabIndex = 17;
			this.comboBox6.SelectedIndexChanged += new System.EventHandler(this.comboBox6_SelectedIndexChanged);
			this.comboBox7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox7.FormattingEnabled = true;
			this.comboBox7.Location = new System.Drawing.Point(646, 47);
			this.comboBox7.Name = "comboBox7";
			this.comboBox7.Size = new System.Drawing.Size(121, 29);
			this.comboBox7.TabIndex = 18;
			this.comboBox7.Visible = false;
			this.panel3.AutoScroll = true;
			this.panel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel3.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.label13);
			this.panel3.Controls.Add(this.label12);
			this.panel3.Font = new System.Drawing.Font("굴림", 10f);
			this.panel3.Location = new System.Drawing.Point(688, 310);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(200, 100);
			this.panel3.TabIndex = 19;
			this.panel3.Visible = false;
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label13.Location = new System.Drawing.Point(10, 47);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(185, 25);
			this.label13.TabIndex = 1;
			this.label13.Text = "잠시만 기다려주세요.";
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label12.Location = new System.Drawing.Point(10, 22);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(185, 25);
			this.label12.TabIndex = 0;
			this.label12.Text = "엑셀로 저장중입니다.";
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1576, 743);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.comboBox7);
			base.Controls.Add(this.comboBox6);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.comboBox5);
			base.Controls.Add(this.comboBox4);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.dateTimePicker2);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.dateTimePicker1);
			base.Controls.Add(this.comboBox3);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.MaximizeBox = false;
			this.MaximumSize = new System.Drawing.Size(0, 0);
			base.MinimizeBox = false;
			base.Name = "AdminHaengsaList";
			this.Text = "기도 리스트";
			base.Load += new System.EventHandler(this.AdminHaengsaList_Load);
			base.Shown += new System.EventHandler(this.AdminHaengsaList_Shown);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
