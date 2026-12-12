using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class HSList : PRT_Class
	{
		private HSJeobsu hsjeobsu = new HSJeobsu();

		private HSJeobsuM hsjeobsum = new HSJeobsuM();

		private DBControls dbc = new DBControls();

		public static string H_CLASS = "001";

		public static string YY = "";

		public static string MM = "";

		public static string HNUM = "";

		public static string H_TITLE = "";

		public static bool frmChild1 = false;

		private string qry2 = "";

		public static int formclsd1 = 1;

		private IContainer components;

		private Button button1;

		private Button button2;

		private Button button3;

		private Button button4;

		private Button button5;

		private Button button6;

		private Button button7;

		private Button button8;

		private ComboBox comboBox1;

		private ComboBox comboBox2;

		private TextBox textBox1;

		private DataGridView dataGridView1;

		private Button button9;

		private Button button10;

		private ComboBox comboBox3;

		public HSList()
		{
			InitializeComponent();
		}

		public HSList(HSJeobsu _hsjeobsu)
		{
			InitializeComponent();
			hsjeobsu = _hsjeobsu;
		}

		public HSList(HSJeobsuM _hsjeobsum)
		{
			InitializeComponent();
			hsjeobsum = _hsjeobsum;
		}

		public void HSLOAD1(string h_class, string yy)
		{
			dataGridView1.DataSource = "";
			if (h_class == "002")
			{
				qry2 = "";
				qry2 = "select h_title as '행사명',gubun_na as '회비구분',keum as '금액',endcode as '연결번호',period as '행사기간',yy as '행사년도',hcnt as '총회원수',dmcnt as '우편물수',bigo as '비고',hnum as '행사번호' from hmaster where h_class = '" + h_class + "' order by h_title";
			}
			else if (h_class == "")
			{
				qry2 = "";
				qry2 = "select (case when h_class = '001' then '일반' when h_class = '002' then '인등' when h_class = '003' then '연등' when h_class = '004' then '영가' when h_class = '005' then '불사' when h_class = '006' then '정기' else '' end) 구분, h_title as '행사명',gubun_na as '회비구분',keum as '금액',endcode as '연결번호',period as '행사기간',yy as '행사년도',hcnt as '총회원수',dmcnt as '우편물수',bigo as '비고',hnum as '행사번호' from hmaster where yy = '" + yy + "' order by h_class, h_title";
			}
			else
			{
				qry2 = "";
				qry2 = "select h_title as '행사명',gubun_na as '회비구분',keum as '금액',endcode as '연결번호',period as '행사기간',yy as '행사년도',hcnt as '총회원수',dmcnt as '우편물수',bigo as '비고',hnum as '행사번호' from hmaster where h_class = '" + h_class + "' and yy = '" + yy + "' order by h_title";
			}
			dataGridView1.RowTemplate.Height = 40;
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 50;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			if (h_class == "")
			{
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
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
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 200;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 90;
				dataGridView1.Columns[4].Width = 70;
				dataGridView1.Columns[5].Width = 70;
				dataGridView1.Columns[6].Width = 70;
				dataGridView1.Columns[7].Width = 70;
				dataGridView1.Columns[8].Width = 70;
				if (dataGridView1.RowCount <= 11)
				{
					dataGridView1.Columns[9].Width = 183;
				}
				else
				{
					dataGridView1.Columns[9].Width = 166;
				}
			}
			else
			{
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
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
				dataGridView1.Columns[1].Width = 70;
				dataGridView1.Columns[2].Width = 90;
				dataGridView1.Columns[3].Width = 70;
				dataGridView1.Columns[4].Width = 70;
				dataGridView1.Columns[5].Width = 70;
				dataGridView1.Columns[6].Width = 70;
				dataGridView1.Columns[7].Width = 70;
				if (dataGridView1.RowCount <= 11)
				{
					dataGridView1.Columns[8].Width = 233;
				}
				else
				{
					dataGridView1.Columns[8].Width = 216;
				}
			}
			try
			{
				int index = dataGridView1.CurrentRow.Index;
				dataGridView1.Rows[index].Selected = true;
			}
			catch
			{
				dataGridView1.DataSource = "";
			}
		}

		private void HSLOAD2(string h_class, string yy, string h_title)
		{
			dataGridView1.DataSource = "";
			if (h_class == "002")
			{
				qry2 = "";
				qry2 = "select h_title as '행사명',gubun_na as '회비구분',keum as '금액',endcode as '연결번호',period as '행사기간',yy as '행사년도',hcnt as '총회원수',dmcnt as '우편물수',bigo as '비고',hnum as '행사번호' from hmaster where h_class = '" + h_class + "' and h_title like '" + h_title + "%' order by h_title";
			}
			else if (h_class == "")
			{
				qry2 = "";
				qry2 = "select (case when h_class = '001' then '일반' when h_class = '002' then '인등' when h_class = '003' then '연등' when h_class = '004' then '영가' when h_class = '005' then '불사' when h_class = '006' then '정기' else '' end) 구분, h_title as '행사명',gubun_na as '회비구분',keum as '금액',endcode as '연결번호',period as '행사기간',yy as '행사년도',hcnt as '총회원수',dmcnt as '우편물수',bigo as '비고',hnum as '행사번호' from hmaster where yy = '" + yy + "' and h_title like '" + h_title + "%' order by h_class, h_title";
			}
			else
			{
				qry2 = "";
				qry2 = "select h_title as '행사명',gubun_na as '회비구분',keum as '금액',endcode as '연결번호',period as '행사기간',yy as '행사년도',hcnt as '총회원수',dmcnt as '우편물수',bigo as '비고',hnum as '행사번호' from hmaster where h_class = '" + h_class + "' and yy = '" + yy + "' and h_title like '" + h_title + "%' order by h_title";
			}
			dataGridView1.RowTemplate.Height = 40;
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 50;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			if (h_class == "")
			{
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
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
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 200;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 90;
				dataGridView1.Columns[4].Width = 70;
				dataGridView1.Columns[5].Width = 70;
				dataGridView1.Columns[6].Width = 70;
				dataGridView1.Columns[7].Width = 70;
				dataGridView1.Columns[8].Width = 70;
				if (dataGridView1.RowCount <= 11)
				{
					dataGridView1.Columns[9].Width = 183;
				}
				else
				{
					dataGridView1.Columns[9].Width = 166;
				}
			}
			else
			{
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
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
				dataGridView1.Columns[1].Width = 70;
				dataGridView1.Columns[2].Width = 90;
				dataGridView1.Columns[3].Width = 70;
				dataGridView1.Columns[4].Width = 70;
				dataGridView1.Columns[5].Width = 70;
				dataGridView1.Columns[6].Width = 70;
				dataGridView1.Columns[7].Width = 70;
				if (dataGridView1.RowCount <= 11)
				{
					dataGridView1.Columns[8].Width = 233;
				}
				else
				{
					dataGridView1.Columns[8].Width = 216;
				}
			}
		}

		private void HSList_Load(object sender, EventArgs e)
		{
			formclsd1 = 1;
			comboBox1.Items.Clear();
			for (int i = 2006; i <= 2050; i++)
			{
				comboBox1.Items.Add(i.ToString());
			}
			comboBox1.Text = DateTime.Now.ToString("yyyy");
			comboBox1.DropDownHeight = 117;
			comboBox2.Text = DateTime.Now.ToString("MM월");
			comboBox2.DropDownHeight = 117;
			textBox1.Location = new Point(139, 73);
			textBox1.Select();
			switch (H_CLASS)
			{
			case "":
				comboBox3.SelectedIndex = 0;
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case "001":
				comboBox3.SelectedIndex = 1;
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case "002":
				comboBox3.SelectedIndex = 2;
				comboBox1.Enabled = false;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case "003":
				comboBox3.SelectedIndex = 3;
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case "004":
				comboBox3.SelectedIndex = 4;
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case "005":
				comboBox3.SelectedIndex = 5;
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case "006":
				comboBox3.SelectedIndex = 6;
				comboBox1.Enabled = true;
				comboBox2.Visible = true;
				textBox1.Location = new Point(225, 73);
				button9.Location = new Point(436, 66);
				button7.Location = new Point(542, 66);
				break;
			}
			comboBox3.SelectedIndex = 0;
		}

		private void HSList_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (HSJeobsuM.frmChild2)
			{
				HSJeobsuM.frmChild2 = false;
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			button1.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			H_CLASS = "001";
			HSLOAD1(H_CLASS, YY);
			comboBox1.Enabled = true;
			comboBox2.Visible = false;
			textBox1.Location = new Point(139, 73);
			button9.Location = new Point(350, 66);
			button7.Location = new Point(456, 66);
			textBox1.Select();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			H_CLASS = "002";
			HSLOAD1(H_CLASS, YY);
			comboBox1.Enabled = false;
			comboBox2.Visible = false;
			textBox1.Location = new Point(139, 73);
			button9.Location = new Point(350, 66);
			button7.Location = new Point(456, 66);
			textBox1.Select();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			H_CLASS = "003";
			HSLOAD1(H_CLASS, YY);
			comboBox1.Enabled = true;
			comboBox2.Visible = false;
			textBox1.Location = new Point(139, 73);
			button9.Location = new Point(350, 66);
			button7.Location = new Point(456, 66);
			textBox1.Select();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			H_CLASS = "004";
			HSLOAD1(H_CLASS, YY);
			comboBox1.Enabled = true;
			comboBox2.Visible = false;
			textBox1.Location = new Point(139, 73);
			button9.Location = new Point(350, 66);
			button7.Location = new Point(456, 66);
			textBox1.Select();
		}

		private void button5_Click(object sender, EventArgs e)
		{
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button6.Font = new Font("맑은 고딕", 12f);
			H_CLASS = "005";
			HSLOAD1(H_CLASS, YY);
			comboBox1.Enabled = true;
			comboBox2.Visible = false;
			textBox1.Location = new Point(139, 73);
			button9.Location = new Point(350, 66);
			button7.Location = new Point(456, 66);
			textBox1.Select();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			H_CLASS = "006";
			HSLOAD1(H_CLASS, YY);
			comboBox1.Enabled = true;
			comboBox2.Visible = true;
			textBox1.Location = new Point(225, 73);
			button9.Location = new Point(436, 66);
			button7.Location = new Point(542, 66);
			textBox1.Select();
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox3.SelectedIndex)
			{
			case 0:
				H_CLASS = "";
				break;
			case 1:
				H_CLASS = "001";
				break;
			case 2:
				H_CLASS = "002";
				break;
			case 3:
				H_CLASS = "003";
				break;
			case 4:
				H_CLASS = "004";
				break;
			case 5:
				H_CLASS = "005";
				break;
			case 6:
				H_CLASS = "006";
				break;
			}
			YY = comboBox1.Text;
			HSLOAD1(H_CLASS, YY);
			textBox1.Select();
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Return)
			{
				return;
			}
			string text = textBox1.Text;
			if (text == "")
			{
				formclsd1 = 2;
				MessageBox.Show("검색어를 입력해주세요.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				formclsd1 = 1;
				return;
			}
			switch (comboBox3.SelectedIndex)
			{
			case 0:
				H_CLASS = "";
				break;
			case 1:
				H_CLASS = "001";
				break;
			case 2:
				H_CLASS = "002";
				break;
			case 3:
				H_CLASS = "003";
				break;
			case 4:
				H_CLASS = "004";
				break;
			case 5:
				H_CLASS = "005";
				break;
			case 6:
				H_CLASS = "006";
				break;
			}
			HSLOAD2(H_CLASS, YY, text);
			if (dataGridView1.RowCount == 0)
			{
				formclsd1 = 2;
				MessageBox.Show("검색하신 행사가 존재하지 않습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
				textBox1.Text = "";
				HSLOAD1(H_CLASS, YY);
				textBox1.Select();
			}
			else
			{
				dataGridView1.Select();
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			if (dataGridView1.RowCount <= 0)
			{
				return;
			}
			if (comboBox3.SelectedIndex == 0)
			{
				H_CLASS = "";
			}
			if (H_CLASS == "")
			{
				switch (dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString())
				{
				case "일반":
					H_CLASS = "001";
					break;
				case "인등":
					H_CLASS = "002";
					break;
				case "연등":
					H_CLASS = "003";
					break;
				case "영가":
					H_CLASS = "004";
					break;
				case "불사":
					H_CLASS = "005";
					break;
				case "정기":
					H_CLASS = "006";
					break;
				}
				H_TITLE = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				HNUM = dataGridView1.CurrentRow.Cells[10].FormattedValue.ToString();
			}
			else
			{
				H_TITLE = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				HNUM = dataGridView1.CurrentRow.Cells[9].FormattedValue.ToString();
			}
			if (HSJeobsu.frmChild2)
			{
				hsjeobsu.HSJ1();
				hsjeobsu.HSJ2();
				button8.PerformClick();
				hsjeobsu.HSJSCHJ1();
			}
			else if (HSJeobsuM.frmChild2)
			{
				hsjeobsum.HSJ1();
				hsjeobsum.HSJ2();
				hsjeobsum.HSJSCHJ1();
				button8.PerformClick();
			}
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			MM = comboBox2.Text;
		}

		private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
		{
			if (dataGridView1.RowCount <= 0 || e.KeyCode != Keys.Return)
			{
				return;
			}
			if (comboBox3.SelectedIndex == 0)
			{
				H_CLASS = "";
			}
			if (H_CLASS == "")
			{
				switch (dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString())
				{
				case "일반":
					H_CLASS = "001";
					break;
				case "인등":
					H_CLASS = "002";
					break;
				case "연등":
					H_CLASS = "003";
					break;
				case "영가":
					H_CLASS = "004";
					break;
				case "불사":
					H_CLASS = "005";
					break;
				case "정기":
					H_CLASS = "006";
					break;
				}
				H_TITLE = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				HNUM = dataGridView1.CurrentRow.Cells[10].FormattedValue.ToString();
			}
			else
			{
				H_TITLE = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				HNUM = dataGridView1.CurrentRow.Cells[9].FormattedValue.ToString();
			}
			if (HSJeobsu.frmChild2)
			{
				hsjeobsu.HSJ1();
				hsjeobsu.HSJ2();
				button8.PerformClick();
				hsjeobsu.HSJSCHJ1();
			}
			else if (HSJeobsuM.frmChild2)
			{
				hsjeobsum.HSJ1();
				hsjeobsum.HSJ2();
				hsjeobsum.HSJSCHJ1();
				button8.PerformClick();
			}
		}

		private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			button7.PerformClick();
		}

		private void button9_Click(object sender, EventArgs e)
		{
			string text = textBox1.Text;
			if (text == "")
			{
				formclsd1 = 2;
				MessageBox.Show("검색어를 입력해주세요.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				formclsd1 = 1;
				return;
			}
			switch (comboBox3.SelectedIndex)
			{
			case 0:
				H_CLASS = "";
				break;
			case 1:
				H_CLASS = "001";
				break;
			case 2:
				H_CLASS = "002";
				break;
			case 3:
				H_CLASS = "003";
				break;
			case 4:
				H_CLASS = "004";
				break;
			case 5:
				H_CLASS = "005";
				break;
			case 6:
				H_CLASS = "006";
				break;
			}
			HSLOAD2(H_CLASS, YY, text);
			if (dataGridView1.RowCount == 0)
			{
				formclsd1 = 2;
				MessageBox.Show("검색하신 행사가 존재하지 않습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
				textBox1.Text = "";
				HSLOAD1(H_CLASS, YY);
				textBox1.Select();
			}
			else
			{
				dataGridView1.Select();
			}
		}

		private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			int result2;
			if (e.ColumnIndex == 2)
			{
				if (e.Value != null && int.TryParse(e.Value.ToString(), out var result))
				{
					e.Value = result.ToString("#,##0");
				}
			}
			else if (e.ColumnIndex == 3 && e.Value != null && int.TryParse(e.Value.ToString(), out result2))
			{
				e.Value = result2.ToString("#,##0");
			}
		}

		private void button10_Click(object sender, EventArgs e)
		{
			formclsd1 = 2;
			HsSet hsSet = new HsSet(this);
			if (!frmChild1)
			{
				hsSet.TopLevel = true;
				hsSet.Owner = Application.OpenForms["Main"];
				hsSet.ShowInTaskbar = false;
				hsSet.Show();
				frmChild1 = true;
				hsSet.comboBox8.Text = comboBox1.Text;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "HsSet")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void dataGridView1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
		{
			dataGridView1.Cursor = Cursors.Hand;
		}

		private void dataGridView1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
		{
			dataGridView1.Cursor = Cursors.Default;
		}

		private void HSList_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
		}

		private void HSList_Deactivate(object sender, EventArgs e)
		{
		}

		private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox3.SelectedIndex)
			{
			case 0:
				H_CLASS = "";
				HSLOAD1(H_CLASS, YY);
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case 1:
				H_CLASS = "001";
				HSLOAD1(H_CLASS, YY);
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case 2:
				H_CLASS = "002";
				HSLOAD1(H_CLASS, YY);
				comboBox1.Enabled = false;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case 3:
				H_CLASS = "003";
				HSLOAD1(H_CLASS, YY);
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case 4:
				H_CLASS = "004";
				HSLOAD1(H_CLASS, YY);
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case 5:
				H_CLASS = "005";
				HSLOAD1(H_CLASS, YY);
				comboBox1.Enabled = true;
				comboBox2.Visible = false;
				textBox1.Location = new Point(139, 73);
				button9.Location = new Point(350, 66);
				button7.Location = new Point(456, 66);
				break;
			case 6:
				H_CLASS = "006";
				HSLOAD1(H_CLASS, YY);
				comboBox1.Enabled = true;
				comboBox2.Visible = true;
				textBox1.Location = new Point(225, 73);
				button9.Location = new Point(436, 66);
				button7.Location = new Point(542, 66);
				break;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.HSList));
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.button8 = new System.Windows.Forms.Button();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.button9 = new System.Windows.Forms.Button();
			this.button10 = new System.Windows.Forms.Button();
			this.comboBox3 = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.FromArgb(0, 110, 47);
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 79, 27);
			this.button1.FlatAppearance.BorderSize = 3;
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.button1.ForeColor = System.Drawing.Color.White;
			this.button1.Location = new System.Drawing.Point(12, 593);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 45);
			this.button1.TabIndex = 0;
			this.button1.Text = "일 반";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Visible = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.FromArgb(0, 110, 47);
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 79, 27);
			this.button2.FlatAppearance.BorderSize = 3;
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button2.ForeColor = System.Drawing.Color.White;
			this.button2.Location = new System.Drawing.Point(118, 593);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 45);
			this.button2.TabIndex = 1;
			this.button2.Text = "인 등";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Visible = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.FromArgb(0, 110, 47);
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 79, 27);
			this.button3.FlatAppearance.BorderSize = 3;
			this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button3.ForeColor = System.Drawing.Color.White;
			this.button3.Location = new System.Drawing.Point(224, 593);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 45);
			this.button3.TabIndex = 2;
			this.button3.Text = "연 등";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Visible = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.FromArgb(0, 110, 47);
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 79, 27);
			this.button4.FlatAppearance.BorderSize = 3;
			this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button4.ForeColor = System.Drawing.Color.White;
			this.button4.Location = new System.Drawing.Point(330, 593);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(100, 45);
			this.button4.TabIndex = 3;
			this.button4.Text = "영 가";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Visible = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.button5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button5.BackColor = System.Drawing.Color.FromArgb(0, 110, 47);
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 79, 27);
			this.button5.FlatAppearance.BorderSize = 3;
			this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button5.ForeColor = System.Drawing.Color.White;
			this.button5.Location = new System.Drawing.Point(436, 593);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(100, 45);
			this.button5.TabIndex = 4;
			this.button5.Text = "불 사";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Visible = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.button6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button6.BackColor = System.Drawing.Color.FromArgb(0, 110, 47);
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(1, 79, 27);
			this.button6.FlatAppearance.BorderSize = 3;
			this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button6.ForeColor = System.Drawing.Color.White;
			this.button6.Location = new System.Drawing.Point(542, 593);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(100, 45);
			this.button6.TabIndex = 5;
			this.button6.Text = "정기행사";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Visible = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.button7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button7.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button7.ForeColor = System.Drawing.Color.Black;
			this.button7.Location = new System.Drawing.Point(542, 66);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(100, 45);
			this.button7.TabIndex = 10;
			this.button7.Text = "선 택";
			this.button7.UseVisualStyleBackColor = false;
			this.button7.Click += new System.EventHandler(this.button7_Click);
			this.button8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button8.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button8.ForeColor = System.Drawing.Color.Black;
			this.button8.Location = new System.Drawing.Point(858, 12);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(100, 45);
			this.button8.TabIndex = 12;
			this.button8.Text = "종 료";
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.button8_Click);
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 13f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(12, 73);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(121, 31);
			this.comboBox1.TabIndex = 6;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.comboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox2.Font = new System.Drawing.Font("맑은 고딕", 13f);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Items.AddRange(new object[12]
			{
				"01월", "02월", "03월", "04월", "05월", "06월", "07월", "08월", "09월", "10월",
				"11월", "12월"
			});
			this.comboBox2.Location = new System.Drawing.Point(139, 73);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(80, 31);
			this.comboBox2.TabIndex = 7;
			this.comboBox2.Visible = false;
			this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
			this.textBox1.Font = new System.Drawing.Font("맑은 고딕", 13f);
			this.textBox1.Location = new System.Drawing.Point(225, 73);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(200, 31);
			this.textBox1.TabIndex = 8;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(12, 120);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(946, 518);
			this.dataGridView1.TabIndex = 9;
			this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			this.dataGridView1.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellMouseEnter);
			this.dataGridView1.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellMouseLeave);
			this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
			this.button9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button9.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button9.ForeColor = System.Drawing.Color.Black;
			this.button9.Location = new System.Drawing.Point(436, 66);
			this.button9.Name = "button9";
			this.button9.Size = new System.Drawing.Size(100, 45);
			this.button9.TabIndex = 13;
			this.button9.Text = "검 색";
			this.button9.UseVisualStyleBackColor = false;
			this.button9.Click += new System.EventHandler(this.button9_Click);
			this.button10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button10.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button10.ForeColor = System.Drawing.Color.Black;
			this.button10.Location = new System.Drawing.Point(752, 12);
			this.button10.Name = "button10";
			this.button10.Size = new System.Drawing.Size(100, 45);
			this.button10.TabIndex = 11;
			this.button10.Text = "설 정";
			this.button10.UseVisualStyleBackColor = false;
			this.button10.Click += new System.EventHandler(this.button10_Click);
			this.comboBox3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox3.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Items.AddRange(new object[7] { "전체행사", "일반", "인등", "연등", "영가", "불사", "정기행사" });
			this.comboBox3.Location = new System.Drawing.Point(12, 30);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new System.Drawing.Size(121, 31);
			this.comboBox3.TabIndex = 14;
			this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(970, 650);
			base.Controls.Add(this.comboBox3);
			base.Controls.Add(this.button6);
			base.Controls.Add(this.button5);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.button10);
			base.Controls.Add(this.button9);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.button8);
			base.Controls.Add(this.button7);
			base.Controls.Add(this.dataGridView1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.MinimizeBox = false;
			base.Name = "HSList";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "행사선택";
			base.Deactivate += new System.EventHandler(this.HSList_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.HSList_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.HSList_FormClosed);
			base.Load += new System.EventHandler(this.HSList_Load);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
