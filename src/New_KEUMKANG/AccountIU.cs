using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class AccountIU : Form
	{
		private Suib suib = new Suib();

		private HSJSuib hsjsuib = new HSJSuib();

		private DBControls dbc = new DBControls();

		private string qry2 = "";

		private string qry3 = "";

		private string gubun = "";

		private string NUM = "";

		private string TEXT = "";

		private int seleChck;

		private string gcd_ghm = "";

		private string hcd_ghm = "";

		private string ghm = "";

		private string gcd = "";

		private string hcd = "";

		private IContainer components;

		private Label label1;

		private Label label2;

		private ComboBox comboBox1;

		private Button button1;

		private Button button2;

		private DataGridView dataGridView1;

		private Label label3;

		private Label label4;

		private Label label5;

		private DataGridView dataGridView2;

		private DataGridView dataGridView3;

		private Button button3;

		private Label label6;

		private TextBox textBox2;

		private Label label7;

		private ComboBox comboBox2;

		private Label label8;

		private DateTimePicker dateTimePicker1;

		private Label label9;

		private TextBox textBox3;

		private Label label10;

		private TextBox textBox4;

		public TextBox textBox1;

		private Button button4;

		private Label label11;

		private TextBox textBox5;

		public AccountIU()
		{
			InitializeComponent();
		}

		public AccountIU(Suib _suib)
		{
			InitializeComponent();
			suib = _suib;
		}

		public AccountIU(HSJSuib _hsjsuib)
		{
			InitializeComponent();
			hsjsuib = _hsjsuib;
		}

		private void AccountCode_Load(object sender, EventArgs e)
		{
			comboBox1.SelectedIndex = HSJSuib.HSJSuib_idx1;
			comboBox1.Enabled = false;
			qry2 = "";
			qry2 = "SELECT stv3 FROM prg_set";
			int selectedIndex = Convert.ToInt32(dbc.GetDataValue(qry2)) - 1;
			comboBox2.SelectedIndex = selectedIndex;
			if (dataGridView3.RowCount < 0)
			{
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
				dataGridView3.CurrentCell = null;
			}
			else
			{
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
				dataGridView3.Select();
			}
		}

		public void SetActionValue(string param)
		{
			NUM = param;
			qry2 = "select nalja, mcd, bigo, keum, si_gb, ghm, irum from suib where num = '" + NUM + "'";
			MySqlDataReader data = dbc.GetData(qry2);
			while (data.Read())
			{
				textBox2.Text = data[1].ToString();
				dateTimePicker1.Text = data[0].ToString();
				textBox3.Text = data[3].ToString();
				textBox4.Text = data[2].ToString();
				switch (data[4].ToString())
				{
				case "1":
					comboBox2.SelectedIndex = 0;
					break;
				case "2":
					comboBox2.SelectedIndex = 1;
					break;
				case "3":
					comboBox2.SelectedIndex = 2;
					break;
				case "4":
					comboBox2.SelectedIndex = 3;
					break;
				case "5":
					comboBox2.SelectedIndex = 4;
					break;
				case "6":
					comboBox2.SelectedIndex = 5;
					break;
				}
				ghm = data[5].ToString();
				gcd = Strings.Left(ghm, 3) + "0000000";
				hcd = Strings.Left(ghm, 5) + "00000";
				textBox5.Text = data[6].ToString();
			}
			data.Close();
			foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
			{
				if (Strings.Left(item.Cells[1].FormattedValue.ToString(), 3) + "0000000" == gcd)
				{
					gcd_ghm = item.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					hcd_ghm = dataGridView2.Rows[0].Cells[1].FormattedValue.ToString();
					DGVFLoad3();
				}
			}
			foreach (DataGridViewRow item2 in (IEnumerable)dataGridView2.Rows)
			{
				if (Strings.Left(item2.Cells[1].FormattedValue.ToString(), 5) + "00000" == hcd)
				{
					hcd_ghm = item2.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
				}
			}
			foreach (DataGridViewRow item3 in (IEnumerable)dataGridView3.Rows)
			{
				if (item3.Cells[1].FormattedValue.ToString() == ghm)
				{
					item3.Cells[0].Selected = true;
					dataGridView1.CurrentCell = null;
					dataGridView2.CurrentCell = null;
					textBox2.Text = item3.Cells[0].FormattedValue.ToString();
					textBox4.Select();
				}
			}
		}

		public void DGVFLoad1()
		{
			dataGridView1.DataSource = "";
			qry2 = "";
			qry2 = "select gcd as '계정명(관)', ghm from sujicd where suji = " + gubun + " and gcd != '' and left(ghm, 3) not in ('192', '198', '199') order by gcd";
			dataGridView1.RowTemplate.Height = 30;
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[1].Visible = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			if (dataGridView1.RowCount <= 15)
			{
				dataGridView1.Columns[0].Width = 217;
			}
			else
			{
				dataGridView1.Columns[0].Width = 200;
			}
			dataGridView1.ColumnHeadersVisible = false;
			dataGridView1.CurrentRow.Selected = true;
			textBox3.Select();
		}

		public void DGVFLoad2()
		{
			dataGridView2.DataSource = "";
			qry2 = "";
			qry2 = "select hcd as '계정명(항)', ghm from sujicd where suji = " + gubun + " and hcd != '' and left(ghm, 3) = '" + Strings.Left(gcd_ghm, 3) + "' order by hcd";
			dataGridView2.RowTemplate.Height = 30;
			dataGridView2.DataSource = dbc.GetDataAll(qry2);
			dataGridView2.Columns[1].Visible = false;
			dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView2.ColumnHeadersHeight = 30;
			dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView2.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			if (dataGridView2.RowCount <= 15)
			{
				dataGridView2.Columns[0].Width = 217;
			}
			else
			{
				dataGridView2.Columns[0].Width = 200;
			}
			dataGridView2.ColumnHeadersVisible = false;
			dataGridView2.CurrentRow.Selected = true;
			textBox3.Select();
		}

		public void DGVFLoad3()
		{
			dataGridView3.DataSource = "";
			qry2 = "";
			qry2 = "select mcd as '계정명(목)', ghm from sujicd where suji = " + gubun + " and mcd != '' and left(ghm, 5) = '" + Strings.Left(hcd_ghm, 5) + "' order by mcd";
			dataGridView3.RowTemplate.Height = 30;
			dataGridView3.DataSource = dbc.GetDataAll(qry2);
			dataGridView3.Columns[1].Visible = false;
			dataGridView3.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView3.ColumnHeadersHeight = 30;
			dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView3.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView3.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView3.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			if (dataGridView3.RowCount <= 15)
			{
				dataGridView3.Columns[0].Width = 217;
			}
			else
			{
				dataGridView3.Columns[0].Width = 200;
			}
			dataGridView3.ColumnHeadersVisible = false;
			dataGridView3.CurrentRow.Selected = true;
			int index = dataGridView3.CurrentRow.Index;
			textBox2.Text = dataGridView3.Rows[index].Cells[0].FormattedValue.ToString();
			textBox3.Select();
		}

		public void DGVFLoadSelect()
		{
			seleChck = 1;
			dataGridView1.DataSource = "";
			qry2 = "";
			qry2 = "select gcd_1 '계정명(관)', ghm from sujicd where suji = " + gubun + " and left(ghm, 3) not in ('192', '198', '199') and mcd like '" + TEXT + "%'";
			dataGridView1.RowTemplate.Height = 30;
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[1].Visible = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			if (dataGridView1.RowCount <= 15)
			{
				dataGridView1.Columns[0].Width = 217;
			}
			else
			{
				dataGridView1.Columns[0].Width = 200;
			}
			dataGridView1.ColumnHeadersVisible = false;
			dataGridView2.DataSource = "";
			qry2 = "";
			qry2 = "select hcd_1 '계정명(항)', ghm from sujicd where suji = " + gubun + " and left(ghm, 3) not in ('192', '198', '199') and mcd like '" + TEXT + "%'";
			dataGridView2.RowTemplate.Height = 30;
			dataGridView2.DataSource = dbc.GetDataAll(qry2);
			dataGridView2.Columns[1].Visible = false;
			dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView2.ColumnHeadersHeight = 30;
			dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView2.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			if (dataGridView2.RowCount <= 15)
			{
				dataGridView2.Columns[0].Width = 217;
			}
			else
			{
				dataGridView2.Columns[0].Width = 200;
			}
			dataGridView2.ColumnHeadersVisible = false;
			dataGridView3.DataSource = "";
			qry2 = "";
			qry2 = "select mcd '계정명(목)', ghm from sujicd where suji = " + gubun + " and left(ghm, 3) not in ('192', '198', '199') and mcd != '' and mcd like '" + TEXT + "%'";
			dataGridView3.RowTemplate.Height = 30;
			dataGridView3.DataSource = dbc.GetDataAll(qry2);
			dataGridView3.Columns[1].Visible = false;
			dataGridView3.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView3.ColumnHeadersHeight = 30;
			dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView3.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView3.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView3.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			if (dataGridView3.RowCount <= 15)
			{
				dataGridView3.Columns[0].Width = 217;
			}
			else
			{
				dataGridView3.Columns[0].Width = 200;
			}
			dataGridView3.ColumnHeadersVisible = false;
			if (dataGridView3.RowCount > 0)
			{
				dataGridView3.CurrentRow.Selected = true;
				int index = dataGridView3.CurrentRow.Index;
				textBox2.Text = dataGridView3.Rows[index].Cells[0].FormattedValue.ToString();
				textBox3.Select();
			}
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try
			{
				if (seleChck == 0)
				{
					gcd_ghm = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					hcd_ghm = dataGridView2.Rows[0].Cells[1].FormattedValue.ToString();
					DGVFLoad3();
					textBox2.Text = "";
					dataGridView2.CurrentCell = null;
					dataGridView3.CurrentCell = null;
				}
			}
			catch (Exception)
			{
			}
		}

		private void dataGridView2_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try
			{
				if (seleChck == 0)
				{
					hcd_ghm = dataGridView2.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					DGVFLoad3();
					textBox2.Text = "";
					dataGridView1.CurrentCell = null;
					dataGridView3.CurrentCell = null;
				}
			}
			catch (Exception)
			{
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void comboBox2_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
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

		private bool NextFocus(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Return)
			{
				SelectNextControl((Control)sender, forward: true, tabStopOnly: true, nested: true, wrap: true);
				return true;
			}
			return false;
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Return)
			{
				return;
			}
			TEXT = textBox1.Text;
			if (TEXT == "")
			{
				MessageBox.Show("목을 입력해주세요");
				return;
			}
			DGVFLoadSelect();
			if (dataGridView1.RowCount <= 0)
			{
				MessageBox.Show("찾으시는 자료가없습니다.");
				seleChck = 0;
				string text = comboBox1.Text;
				if (!(text == "수입"))
				{
					if (text == "지출")
					{
						gubun = "2";
						DGVFLoad1();
						gcd_ghm = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad2();
						hcd_ghm = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad3();
					}
				}
				else
				{
					gubun = "1";
					DGVFLoad1();
					gcd_ghm = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					hcd_ghm = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
				}
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
				dataGridView3.Select();
				textBox1.Select();
			}
			else
			{
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			seleChck = 0;
			string text = comboBox1.Text;
			if (!(text == "수입"))
			{
				if (text == "지출")
				{
					gubun = "2";
					DGVFLoad1();
					gcd_ghm = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					hcd_ghm = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
				}
			}
			else
			{
				gubun = "1";
				DGVFLoad1();
				gcd_ghm = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				DGVFLoad2();
				hcd_ghm = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
				DGVFLoad3();
			}
			dataGridView1.CurrentCell = null;
			dataGridView2.CurrentCell = null;
			dataGridView3.Select();
		}

		private void label1_Click(object sender, EventArgs e)
		{
		}

		private void button1_Click(object sender, EventArgs e)
		{
			TEXT = textBox1.Text;
			if (TEXT == "")
			{
				MessageBox.Show("목을 입력해주세요");
				return;
			}
			DGVFLoadSelect();
			if (dataGridView1.RowCount <= 0)
			{
				MessageBox.Show("찾으시는 자료가없습니다.");
				seleChck = 0;
				string text = comboBox1.Text;
				if (!(text == "수입"))
				{
					if (text == "지출")
					{
						gubun = "2";
						DGVFLoad1();
						gcd_ghm = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad2();
						hcd_ghm = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad3();
					}
				}
				else
				{
					gubun = "1";
					DGVFLoad1();
					gcd_ghm = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					hcd_ghm = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
				}
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
				dataGridView3.Select();
				textBox1.Select();
			}
			else
			{
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
			}
		}

		private void textBox3_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox3.Text.Replace(",", "");
				textBox3.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox3.SelectionStart = textBox3.TextLength;
				textBox3.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox5_KeyDown(object sender, KeyEventArgs e)
		{
			e.Handled = NextFocus(sender, e);
		}

		private void dataGridView3_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			dataGridView1.CurrentCell = null;
			dataGridView2.CurrentCell = null;
			textBox2.Text = dataGridView3.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			string text = comboBox1.Text;
			if (!(text == "수입"))
			{
				if (text == "지출")
				{
					gubun = "2";
					DGVFLoad1();
					gcd_ghm = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					hcd_ghm = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
					label11.Text = "지  출  처";
				}
			}
			else
			{
				gubun = "1";
				DGVFLoad1();
				gcd_ghm = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				DGVFLoad2();
				hcd_ghm = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
				DGVFLoad3();
				label11.Text = "수  입  처";
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (dataGridView3.CurrentCell == null)
			{
				MessageBox.Show("계정명(목)을 선택해주세요.", "계정명(목) 선택", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			else if (HSJSuib.IUmode == "I")
			{
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				string text5 = "";
				string text6 = "";
				string text7 = "";
				string text8 = "";
				int num = 0;
				int num2 = 0;
				text = dateTimePicker1.Value.ToString("yyyy-MM-dd");
				switch (comboBox1.SelectedIndex)
				{
				case 0:
					text2 = "1";
					break;
				case 1:
					text2 = "2";
					break;
				}
				int index = dataGridView3.CurrentRow.Index;
				text3 = dataGridView3.Rows[index].Cells[1].FormattedValue.ToString();
				text4 = textBox2.Text;
				text5 = textBox4.Text;
				text6 = textBox3.Text.Replace(",", "");
				if (text6 == "")
				{
					text6 = "0";
				}
				switch (comboBox2.SelectedIndex)
				{
				case 0:
					text7 = "1";
					break;
				case 1:
					text7 = "2";
					break;
				case 2:
					text7 = "3";
					break;
				case 3:
					text7 = "4";
					break;
				case 4:
					text7 = "5";
					break;
				case 5:
					text7 = "6";
					break;
				}
				text8 = textBox5.Text;
				qry2 = "";
				qry2 = string.Concat("insert into suib(nalja, suji, ghm, mcd, bigo, keum, hnum, sny, si_gb, worker, irum) values('" + text + "', '" + text2 + "', '" + text3 + "', '" + text4 + "', '" + text5 + "', " + text6 + ", ", num, ",", num2, ",", text7, ",'", Main.KEUMID, "', '", text8, "')");
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE suib SET num = lpad(@COUNT:= @COUNT + 1, 12, '0')";
				dbc.DataUpdate2(qry2, qry3);
				Close();
				hsjsuib.DGVFLoad1();
				hsjsuib.DGVFLoad2();
			}
			else
			{
				string text9 = "";
				string text10 = "";
				string text11 = "";
				string text12 = "";
				string text13 = "";
				string text14 = "";
				string text15 = "";
				string text16 = "";
				text9 = dateTimePicker1.Value.ToString("yyyy-MM-dd");
				switch (comboBox1.SelectedIndex)
				{
				case 0:
					text10 = "1";
					break;
				case 1:
					text10 = "2";
					break;
				}
				int index2 = dataGridView3.CurrentRow.Index;
				text11 = dataGridView3.Rows[index2].Cells[1].FormattedValue.ToString();
				text12 = textBox2.Text;
				text13 = textBox4.Text;
				text14 = textBox3.Text.Replace(",", "");
				if (text14 == "")
				{
					text14 = "0";
				}
				switch (comboBox2.SelectedIndex)
				{
				case 0:
					text15 = "1";
					break;
				case 1:
					text15 = "2";
					break;
				case 2:
					text15 = "3";
					break;
				case 3:
					text15 = "4";
					break;
				case 4:
					text15 = "5";
					break;
				case 5:
					text15 = "6";
					break;
				}
				text16 = textBox5.Text;
				qry2 = "";
				qry2 = "update suib set nalja = '" + text9 + "', suji = '" + text10 + "', ghm = '" + text11 + "', mcd = '" + text12 + "', bigo = '" + text13 + "', keum = '" + text14 + "', si_gb = '" + text15 + "', irum = '" + text16 + "' where num = '" + NUM + "'";
				dbc.DataUpdate(qry2);
				Close();
				hsjsuib.DGVFLoad1();
				hsjsuib.DGVFLoad2();
			}
		}

		private void AccountCode_FormClosing(object sender, FormClosingEventArgs e)
		{
			HSJSuib.frmChild = false;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.AccountIU));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.dataGridView2 = new System.Windows.Forms.DataGridView();
			this.dataGridView3 = new System.Windows.Forms.DataGridView();
			this.button3 = new System.Windows.Forms.Button();
			this.label6 = new System.Windows.Forms.Label();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.label8 = new System.Windows.Forms.Label();
			this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			this.label9 = new System.Windows.Forms.Label();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label10 = new System.Windows.Forms.Label();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.button4 = new System.Windows.Forms.Button();
			this.label11 = new System.Windows.Forms.Label();
			this.textBox5 = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView3).BeginInit();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(12, 21);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(91, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "수입/지출 :";
			this.label1.Visible = false;
			this.label1.Click += new System.EventHandler(this.label1_Click);
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(140, 21);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(96, 21);
			this.label2.TabIndex = 2;
			this.label2.Text = "계정명(목) :";
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[2] { "수입", "지출" });
			this.comboBox1.Location = new System.Drawing.Point(109, 20);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(55, 29);
			this.comboBox1.TabIndex = 1;
			this.comboBox1.Visible = false;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox1.Location = new System.Drawing.Point(242, 20);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(250, 29);
			this.textBox1.TabIndex = 3;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(508, 12);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(82, 42);
			this.button1.TabIndex = 4;
			this.button1.Text = "검\u3000색";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(524, 693);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(82, 42);
			this.button2.TabIndex = 24;
			this.button2.Text = "저\u3000장";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(12, 101);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(220, 453);
			this.dataGridView1.TabIndex = 9;
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(12, 67);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(86, 21);
			this.label3.TabIndex = 6;
			this.label3.Text = "계정명(관)";
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(243, 67);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(86, 21);
			this.label4.TabIndex = 7;
			this.label4.Text = "계정명(항)";
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(474, 67);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(86, 21);
			this.label5.TabIndex = 8;
			this.label5.Text = "계정명(목)";
			this.dataGridView2.AllowUserToAddRows = false;
			this.dataGridView2.AllowUserToDeleteRows = false;
			this.dataGridView2.AllowUserToResizeColumns = false;
			this.dataGridView2.AllowUserToResizeRows = false;
			this.dataGridView2.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView2.Location = new System.Drawing.Point(243, 101);
			this.dataGridView2.MultiSelect = false;
			this.dataGridView2.Name = "dataGridView2";
			this.dataGridView2.ReadOnly = true;
			this.dataGridView2.RowHeadersVisible = false;
			this.dataGridView2.RowTemplate.Height = 23;
			this.dataGridView2.Size = new System.Drawing.Size(220, 453);
			this.dataGridView2.TabIndex = 10;
			this.dataGridView2.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView2_CellMouseClick);
			this.dataGridView3.AllowUserToAddRows = false;
			this.dataGridView3.AllowUserToDeleteRows = false;
			this.dataGridView3.AllowUserToResizeColumns = false;
			this.dataGridView3.AllowUserToResizeRows = false;
			this.dataGridView3.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView3.Location = new System.Drawing.Point(474, 101);
			this.dataGridView3.MultiSelect = false;
			this.dataGridView3.Name = "dataGridView3";
			this.dataGridView3.ReadOnly = true;
			this.dataGridView3.RowHeadersVisible = false;
			this.dataGridView3.RowTemplate.Height = 23;
			this.dataGridView3.Size = new System.Drawing.Size(220, 453);
			this.dataGridView3.TabIndex = 11;
			this.dataGridView3.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView3_CellMouseClick);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(612, 693);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(82, 42);
			this.button3.TabIndex = 25;
			this.button3.Text = "닫\u3000기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.Transparent;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label6.Location = new System.Drawing.Point(12, 574);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(86, 21);
			this.label6.TabIndex = 12;
			this.label6.Text = "계정명(목)";
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Enabled = false;
			this.textBox2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox2.Location = new System.Drawing.Point(104, 573);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(399, 29);
			this.textBox2.TabIndex = 13;
			this.label7.AutoSize = true;
			this.label7.BackColor = System.Drawing.Color.Transparent;
			this.label7.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label7.Location = new System.Drawing.Point(514, 574);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(74, 21);
			this.label7.TabIndex = 14;
			this.label7.Text = "구\u3000\u3000분";
			this.comboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Items.AddRange(new object[6] { "구분없음", "현금", "카드", "통장1", "통장2", "기타" });
			this.comboBox2.Location = new System.Drawing.Point(594, 573);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(100, 29);
			this.comboBox2.TabIndex = 15;
			this.comboBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBox2_KeyDown);
			this.label8.AutoSize = true;
			this.label8.BackColor = System.Drawing.Color.Transparent;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label8.Location = new System.Drawing.Point(12, 614);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(74, 21);
			this.label8.TabIndex = 16;
			this.label8.Text = "날\u3000\u3000짜";
			this.dateTimePicker1.CustomFormat = "yyyy년 MM월 dd일";
			this.dateTimePicker1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker1.Location = new System.Drawing.Point(104, 613);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(169, 29);
			this.dateTimePicker1.TabIndex = 17;
			this.dateTimePicker1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dateTimePicker1_KeyDown);
			this.label9.AutoSize = true;
			this.label9.BackColor = System.Drawing.Color.Transparent;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label9.Location = new System.Drawing.Point(279, 614);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(74, 21);
			this.label9.TabIndex = 18;
			this.label9.Text = "금\u3000\u3000액";
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox3.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox3.Location = new System.Drawing.Point(359, 613);
			this.textBox3.MaxLength = 14;
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(335, 29);
			this.textBox3.TabIndex = 19;
			this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
			this.textBox3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox3_KeyDown);
			this.label10.AutoSize = true;
			this.label10.BackColor = System.Drawing.Color.Transparent;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(12, 654);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(74, 21);
			this.label10.TabIndex = 20;
			this.label10.Text = "내\u3000\u3000역";
			this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox4.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox4.Location = new System.Drawing.Point(104, 653);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(590, 29);
			this.textBox4.TabIndex = 21;
			this.textBox4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox4_KeyDown);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(596, 12);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(98, 42);
			this.button4.TabIndex = 5;
			this.button4.Text = "모두보기";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.label11.AutoSize = true;
			this.label11.BackColor = System.Drawing.Color.Transparent;
			this.label11.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label11.Location = new System.Drawing.Point(12, 694);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(82, 21);
			this.label11.TabIndex = 22;
			this.label11.Text = "수  입  처";
			this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox5.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox5.Location = new System.Drawing.Point(104, 693);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(399, 29);
			this.textBox5.TabIndex = 23;
			this.textBox5.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox5_KeyDown);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(706, 747);
			base.Controls.Add(this.textBox5);
			base.Controls.Add(this.label11);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.textBox4);
			base.Controls.Add(this.label10);
			base.Controls.Add(this.textBox3);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.dateTimePicker1);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.dataGridView3);
			base.Controls.Add(this.dataGridView2);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "AccountIU";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AccountCode_FormClosing);
			base.Load += new System.EventHandler(this.AccountCode_Load);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView3).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
