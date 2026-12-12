using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class YGCode : PRT_Class
	{
		private Chukwonmun1 chukwonmun1 = new Chukwonmun1();

		private HSJeobsu hsjeobsu = new HSJeobsu();

		private YounggaInfo younggainfo = new YounggaInfo();

		private DBControls dbc = new DBControls();

		private MySqlDataReader dr;

		private string qry2 = "";

		private string qry3 = "";

		private string num2 = "";

		private int iu_gb2 = 2;

		private int hghm = 1;

		public static int formclsd1 = 1;

		private IContainer components;

		private RadioButton radioButton1;

		private RadioButton radioButton2;

		private DataGridView dataGridView1;

		private Button button1;

		private Button button2;

		private Button button3;

		private Panel panel1;

		private Label label6;

		private Label label5;

		private Label label4;

		private Label label3;

		private Label label2;

		private Label label1;

		private TextBox textBox5;

		private TextBox textBox4;

		private TextBox textBox3;

		private TextBox textBox2;

		private TextBox textBox1;

		private Button button5;

		private Button button4;

		public YGCode()
		{
			InitializeComponent();
		}

		public YGCode(HSJeobsu _hsjeobsu)
		{
			InitializeComponent();
			hsjeobsu = _hsjeobsu;
		}

		public YGCode(YounggaInfo _younggainfo)
		{
			InitializeComponent();
			younggainfo = _younggainfo;
		}

		public YGCode(Chukwonmun1 _chukwonmun1)
		{
			InitializeComponent();
			chukwonmun1 = _chukwonmun1;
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

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton1.Checked)
			{
				hghm = 2;
				qry2 = "";
				qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hm";
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[5].Visible = false;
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
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 100;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 100;
				dataGridView1.Columns[4].Width = 87;
				if (dataGridView1.RowCount <= 10)
				{
					dataGridView1.Columns[4].Width = 87;
				}
				else
				{
					dataGridView1.Columns[4].Width = 70;
				}
				if (dataGridView1.RowCount > 0)
				{
					dataGridView1.Rows[0].Selected = true;
					dataGridView1.Select();
				}
			}
		}

		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton2.Checked)
			{
				hghm = 1;
				qry2 = "";
				qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hg";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[5].Visible = false;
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
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 100;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 100;
				dataGridView1.Columns[4].Width = 87;
				if (dataGridView1.RowCount <= 10)
				{
					dataGridView1.Columns[4].Width = 87;
				}
				else
				{
					dataGridView1.Columns[4].Width = 70;
				}
				if (dataGridView1.RowCount > 0)
				{
					dataGridView1.Rows[0].Selected = true;
					dataGridView1.Select();
				}
			}
		}

		private void YGCode_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (YounggaInfo.frmChild1)
			{
				YounggaInfo.frmChild1 = false;
			}
			if (Chukwonmun1.frmChild13)
			{
				Chukwonmun1.frmChild13 = false;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void YGCode_Load(object sender, EventArgs e)
		{
			formclsd1 = 1;
			qry2 = "";
			qry2 = "select ygcode_sel from yg_set";
			if (dbc.GetDataValue(qry2) == "2")
			{
				radioButton1.Checked = true;
			}
			else
			{
				radioButton2.Checked = true;
			}
			if (radioButton1.Checked)
			{
				hghm = 2;
				qry2 = "";
				qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hm";
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[5].Visible = false;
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
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 100;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 100;
				dataGridView1.Columns[4].Width = 87;
				if (dataGridView1.RowCount <= 10)
				{
					dataGridView1.Columns[4].Width = 87;
				}
				else
				{
					dataGridView1.Columns[4].Width = 70;
				}
				if (dataGridView1.RowCount > 0)
				{
					dataGridView1.Rows[0].Selected = true;
					dataGridView1.Select();
				}
			}
			else if (radioButton2.Checked)
			{
				hghm = 1;
				qry2 = "";
				qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hg";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[5].Visible = false;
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
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 100;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 100;
				dataGridView1.Columns[4].Width = 87;
				if (dataGridView1.RowCount <= 10)
				{
					dataGridView1.Columns[4].Width = 87;
				}
				else
				{
					dataGridView1.Columns[4].Width = 70;
				}
				if (dataGridView1.RowCount > 0)
				{
					dataGridView1.Rows[0].Selected = true;
					dataGridView1.Select();
				}
			}
		}

		private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex < 0)
			{
				dataGridView1.CurrentCell = null;
				return;
			}
			string temp = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
			string temp2 = dataGridView1.Rows[e.RowIndex].Cells[2].FormattedValue.ToString();
			string temp3 = dataGridView1.Rows[e.RowIndex].Cells[3].FormattedValue.ToString();
			string temp4 = dataGridView1.Rows[e.RowIndex].Cells[4].FormattedValue.ToString();
			if (YounggaInfo.frmChild1)
			{
				younggainfo.YounggaInfo2(temp, temp2, temp3, temp4);
			}
			if (Chukwonmun1.frmChild13)
			{
				chukwonmun1.YounggaInfo2(temp, temp2, temp3, temp4);
			}
			button3.PerformClick();
		}

		private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
		{
			if (dataGridView1.RowCount > 0 && e.KeyCode == Keys.Return)
			{
				dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				dataGridView1.CurrentRow.Cells[2].FormattedValue.ToString();
				dataGridView1.CurrentRow.Cells[3].FormattedValue.ToString();
				dataGridView1.CurrentRow.Cells[4].FormattedValue.ToString();
				button3.PerformClick();
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentCell == null)
			{
				return;
			}
			if (hghm == 1)
			{
				int index = dataGridView1.CurrentRow.Index;
				string text = dataGridView1.Rows[index].Cells[0].FormattedValue.ToString();
				num2 = dataGridView1.Rows[index].Cells[5].FormattedValue.ToString();
				string text2 = "[" + text + "] 영가코드를 삭제하시겠습니까?";
				string caption = "영가코드 삭제";
				MessageBoxButtons buttons = MessageBoxButtons.YesNo;
				formclsd1 = 2;
				if (MessageBox.Show(text2, caption, buttons) == DialogResult.Yes)
				{
					qry2 = "";
					qry2 = ("delete from ygcd_hg where num = " + num2) ?? "";
					dbc.DataUpdate(qry2);
					qry2 = "";
					qry2 = "SET @COUNT = 0";
					qry3 = "";
					qry3 = "UPDATE ygcd_hg SET num = @COUNT:= @COUNT + 1";
					dbc.DataUpdate2(qry2, qry3);
					qry2 = "";
					qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hg";
					dataGridView1.DataSource = dbc.GetDataAll(qry2);
					dataGridView1.Columns[5].Visible = false;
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
					dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[0].Width = 100;
					dataGridView1.Columns[1].Width = 100;
					dataGridView1.Columns[2].Width = 70;
					dataGridView1.Columns[3].Width = 100;
					dataGridView1.Columns[4].Width = 87;
					if (dataGridView1.RowCount <= 10)
					{
						dataGridView1.Columns[4].Width = 87;
					}
					else
					{
						dataGridView1.Columns[4].Width = 70;
					}
					if (dataGridView1.RowCount > 0)
					{
						dataGridView1.Rows[0].Selected = true;
						dataGridView1.Select();
					}
				}
				formclsd1 = 1;
				return;
			}
			int index2 = dataGridView1.CurrentRow.Index;
			string text3 = dataGridView1.Rows[index2].Cells[0].FormattedValue.ToString();
			num2 = dataGridView1.Rows[index2].Cells[5].FormattedValue.ToString();
			string text4 = "[" + text3 + "] 영가코드를 삭제하시겠습니까?";
			string caption2 = "영가코드 삭제";
			MessageBoxButtons buttons2 = MessageBoxButtons.YesNo;
			formclsd1 = 2;
			if (MessageBox.Show(text4, caption2, buttons2) == DialogResult.Yes)
			{
				qry2 = "";
				qry2 = ("delete from ygcd_hm where num = " + num2) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE ygcd_hg SET num = @COUNT:= @COUNT + 1";
				dbc.DataUpdate2(qry2, qry3);
				qry2 = "";
				qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hm";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[5].Visible = false;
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
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 100;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 100;
				dataGridView1.Columns[4].Width = 87;
				if (dataGridView1.RowCount <= 10)
				{
					dataGridView1.Columns[4].Width = 87;
				}
				else
				{
					dataGridView1.Columns[4].Width = 70;
				}
				if (dataGridView1.RowCount > 0)
				{
					dataGridView1.Rows[0].Selected = true;
					dataGridView1.Select();
				}
			}
			formclsd1 = 1;
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex < 0)
			{
				dataGridView1.CurrentCell = null;
			}
			else if (e.Button == MouseButtons.Right)
			{
				iu_gb2 = 2;
				num2 = dataGridView1.Rows[e.RowIndex].Cells[5].FormattedValue.ToString();
				dataGridView1.Rows[e.RowIndex].Cells[0].Selected = true;
				string text = "";
				switch (hghm)
				{
				case 1:
					text = "ygcd_hg";
					break;
				case 2:
					text = "ygcd_hm";
					break;
				}
				qry2 = "";
				qry2 = ("select * from " + text + " where num = " + num2) ?? "";
				dr = dbc.GetData(qry2);
				label1.Text = "▶영가코드수정";
				while (dr.Read())
				{
					textBox1.Text = dr[2].ToString();
					textBox2.Text = dr[1].ToString();
					textBox3.Text = dr[4].ToString();
					textBox4.Text = dr[3].ToString();
					textBox5.Text = dr[6].ToString();
				}
				dr.Close();
				panel1.Visible = true;
				panel1.Location = new Point(12, 47);
				textBox1.Select();
			}
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox2_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox3_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox4_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void textBox5_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			iu_gb2 = 1;
			label1.Text = "▶신규입력";
			textBox1.Text = "";
			textBox2.Text = "";
			textBox3.Text = "";
			textBox4.Text = "";
			textBox5.Text = "";
			panel1.Visible = true;
			panel1.Location = new Point(12, 47);
			textBox1.Select();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			if (iu_gb2 == 1)
			{
				if (hghm == 1)
				{
					text = textBox1.Text;
					text2 = textBox2.Text;
					text3 = textBox3.Text;
					if (!(text3 == "후인"))
					{
						if (text3 == "유인")
						{
							text4 = "씨";
						}
					}
					else
					{
						text4 = "공";
					}
					text5 = textBox4.Text;
					text6 = textBox5.Text;
					qry2 = "";
					qry2 = "insert into ygcd_hg(bgwoan, gwoan, ygwoan, sex, sex1, end) values('" + text2 + "', '" + text + "', '" + text5 + "', '" + text3 + "', '" + text4 + "', '" + text6 + "')";
					dbc.DataUpdate(qry2);
					qry2 = "";
					qry2 = "SET @COUNT = 0";
					qry3 = "";
					qry3 = "UPDATE ygcd_hg SET num = @COUNT:= @COUNT + 1";
					dbc.DataUpdate2(qry2, qry3);
					qry2 = "";
					qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hg";
					dataGridView1.DataSource = dbc.GetDataAll(qry2);
					dataGridView1.Columns[5].Visible = false;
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
					dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[0].Width = 100;
					dataGridView1.Columns[1].Width = 100;
					dataGridView1.Columns[2].Width = 70;
					dataGridView1.Columns[3].Width = 100;
					dataGridView1.Columns[4].Width = 87;
					if (dataGridView1.RowCount <= 10)
					{
						dataGridView1.Columns[4].Width = 87;
					}
					else
					{
						dataGridView1.Columns[4].Width = 70;
					}
					if (dataGridView1.RowCount > 0)
					{
						int index = dataGridView1.RowCount - 1;
						dataGridView1.Rows[index].Cells[0].Selected = true;
						dataGridView1.Focus();
					}
				}
				else
				{
					text = textBox1.Text;
					text2 = textBox2.Text;
					text3 = textBox3.Text;
					if (!(text3 == "后人"))
					{
						if (text3 == "孺人")
						{
							text4 = "氏";
						}
					}
					else
					{
						text4 = "公";
					}
					text5 = textBox4.Text;
					text6 = textBox5.Text;
					qry2 = "";
					qry2 = "insert into ygcd_hm(bgwoan, gwoan, ygwoan, sex, sex1, end) values('" + text2 + "', '" + text + "', '" + text5 + "', '" + text3 + "', '" + text4 + "', '" + text6 + "')";
					dbc.DataUpdate(qry2);
					qry2 = "";
					qry2 = "SET @COUNT = 0";
					qry3 = "";
					qry3 = "UPDATE ygcd_hm SET num = @COUNT:= @COUNT + 1";
					dbc.DataUpdate2(qry2, qry3);
					qry2 = "";
					qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hm";
					dataGridView1.DataSource = dbc.GetDataAll(qry2);
					dataGridView1.Columns[5].Visible = false;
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
					dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView1.Columns[0].Width = 100;
					dataGridView1.Columns[1].Width = 100;
					dataGridView1.Columns[2].Width = 70;
					dataGridView1.Columns[3].Width = 100;
					dataGridView1.Columns[4].Width = 87;
					if (dataGridView1.RowCount <= 10)
					{
						dataGridView1.Columns[4].Width = 87;
					}
					else
					{
						dataGridView1.Columns[4].Width = 70;
					}
					if (dataGridView1.RowCount > 0)
					{
						int index2 = dataGridView1.RowCount - 1;
						dataGridView1.Rows[index2].Cells[0].Selected = true;
						dataGridView1.Focus();
					}
				}
			}
			else if (hghm == 1)
			{
				text = textBox1.Text;
				text2 = textBox2.Text;
				text3 = textBox3.Text;
				if (!(text3 == "후인"))
				{
					if (text3 == "유인")
					{
						text4 = "씨";
					}
				}
				else
				{
					text4 = "공";
				}
				text5 = textBox4.Text;
				text6 = textBox5.Text;
				qry2 = "";
				qry2 = ("update ygcd_hg set bgwoan = '" + text2 + "', gwoan = '" + text + "', sex = '" + text3 + "', sex1 = '" + text4 + "', ygwoan = '" + text5 + "', end = '" + text6 + "' where num = " + num2) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE ygcd_hg SET num = @COUNT:= @COUNT + 1";
				dbc.DataUpdate2(qry2, qry3);
				qry2 = "";
				qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hg";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[5].Visible = false;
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
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 100;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 100;
				dataGridView1.Columns[4].Width = 87;
				if (dataGridView1.RowCount <= 10)
				{
					dataGridView1.Columns[4].Width = 87;
				}
				else
				{
					dataGridView1.Columns[4].Width = 70;
				}
				if (dataGridView1.RowCount > 0)
				{
					for (int i = 0; i < dataGridView1.RowCount; i++)
					{
						string text7 = dataGridView1.Rows[i].Cells[5].FormattedValue.ToString();
						if (num2 == text7)
						{
							dataGridView1.Rows[i].Cells[0].Selected = true;
							dataGridView1.Focus();
						}
					}
				}
			}
			else
			{
				text = textBox1.Text;
				text2 = textBox2.Text;
				text3 = textBox3.Text;
				if (!(text3 == "后人"))
				{
					if (text3 == "孺人")
					{
						text4 = "氏";
					}
				}
				else
				{
					text4 = "公";
				}
				text5 = textBox4.Text;
				text6 = textBox5.Text;
				qry2 = "";
				qry2 = ("update ygcd_hm set bgwoan = '" + text2 + "', gwoan = '" + text + "', sex = '" + text3 + "', sex1 = '" + text4 + "', ygwoan = '" + text5 + "', end = '" + text6 + "' where num = " + num2) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE ygcd_hm SET num = @COUNT:= @COUNT + 1";
				dbc.DataUpdate2(qry2, qry3);
				qry2 = "";
				qry2 = "select gwoan as '복위의...', bgwoan as '복위와 관계', sex as '성별', ygwoan as '영가의...', end as '복위', num from ygcd_hm";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[5].Visible = false;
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
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView1.Columns[0].Width = 100;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 70;
				dataGridView1.Columns[3].Width = 100;
				dataGridView1.Columns[4].Width = 87;
				if (dataGridView1.RowCount <= 10)
				{
					dataGridView1.Columns[4].Width = 87;
				}
				else
				{
					dataGridView1.Columns[4].Width = 70;
				}
				if (dataGridView1.RowCount > 0)
				{
					for (int j = 0; j < dataGridView1.RowCount; j++)
					{
						string text8 = dataGridView1.Rows[j].Cells[5].FormattedValue.ToString();
						if (num2 == text8)
						{
							dataGridView1.Rows[j].Cells[0].Selected = true;
							dataGridView1.Focus();
						}
					}
				}
			}
			panel1.Visible = false;
		}

		private void button5_Click(object sender, EventArgs e)
		{
			panel1.Visible = false;
		}

		private void YGCode_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
		}

		private void YGCode_Deactivate(object sender, EventArgs e)
		{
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.YGCode));
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button5 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.radioButton1.AutoSize = true;
			this.radioButton1.BackColor = System.Drawing.Color.Transparent;
			this.radioButton1.Checked = true;
			this.radioButton1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton1.Location = new System.Drawing.Point(12, 12);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(92, 25);
			this.radioButton1.TabIndex = 0;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "한자코드";
			this.radioButton1.UseVisualStyleBackColor = false;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
			this.radioButton2.AutoSize = true;
			this.radioButton2.BackColor = System.Drawing.Color.Transparent;
			this.radioButton2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton2.Location = new System.Drawing.Point(110, 12);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(92, 25);
			this.radioButton2.TabIndex = 1;
			this.radioButton2.Text = "한글코드";
			this.radioButton2.UseVisualStyleBackColor = false;
			this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(12, 47);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(460, 262);
			this.dataGridView1.TabIndex = 2;
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(160, 315);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 45);
			this.button1.TabIndex = 6;
			this.button1.Text = "추 가";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(266, 315);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 45);
			this.button2.TabIndex = 7;
			this.button2.Text = "삭 제";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(372, 315);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 45);
			this.button3.TabIndex = 8;
			this.button3.Text = "종 료";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.button5);
			this.panel1.Controls.Add(this.button4);
			this.panel1.Controls.Add(this.textBox5);
			this.panel1.Controls.Add(this.textBox4);
			this.panel1.Controls.Add(this.textBox3);
			this.panel1.Controls.Add(this.textBox2);
			this.panel1.Controls.Add(this.textBox1);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Location = new System.Drawing.Point(12, 65);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(460, 262);
			this.panel1.TabIndex = 9;
			this.panel1.Visible = false;
			this.button5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(348, 204);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(100, 45);
			this.button5.TabIndex = 8;
			this.button5.Text = "닫 기";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(242, 204);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(100, 45);
			this.button4.TabIndex = 7;
			this.button4.Text = "저 장";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox5.Location = new System.Drawing.Point(308, 133);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(140, 29);
			this.textBox5.TabIndex = 5;
			this.textBox5.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox5_KeyDown);
			this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox4.Location = new System.Drawing.Point(114, 133);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(140, 29);
			this.textBox4.TabIndex = 4;
			this.textBox4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox4_KeyDown);
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Location = new System.Drawing.Point(308, 92);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(140, 29);
			this.textBox3.TabIndex = 3;
			this.textBox3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox3_KeyDown);
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Location = new System.Drawing.Point(114, 92);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(140, 29);
			this.textBox2.TabIndex = 2;
			this.textBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox2_KeyDown);
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Location = new System.Drawing.Point(114, 51);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(140, 29);
			this.textBox1.TabIndex = 1;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label6.Location = new System.Drawing.Point(260, 135);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(42, 21);
			this.label6.TabIndex = 0;
			this.label6.Text = "복위";
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label5.Location = new System.Drawing.Point(12, 135);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(70, 21);
			this.label5.TabIndex = 0;
			this.label5.Text = "영가의...";
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label4.Location = new System.Drawing.Point(260, 94);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(42, 21);
			this.label4.TabIndex = 0;
			this.label4.Text = "성별";
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label3.Location = new System.Drawing.Point(12, 94);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(96, 21);
			this.label3.TabIndex = 0;
			this.label3.Text = "복위의 관계";
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label2.Location = new System.Drawing.Point(12, 53);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(70, 21);
			this.label2.TabIndex = 0;
			this.label2.Text = "복위의...";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label1.Location = new System.Drawing.Point(12, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(90, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "▶신규입력";
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(484, 372);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.radioButton2);
			base.Controls.Add(this.radioButton1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.MinimizeBox = false;
			base.Name = "YGCode";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "영가코드";
			base.Deactivate += new System.EventHandler(this.YGCode_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.YGCode_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.YGCode_FormClosed);
			base.Load += new System.EventHandler(this.YGCode_Load);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
