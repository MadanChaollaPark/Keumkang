using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class GibukBGList2 : PRT_Class
	{
		private string Msg = "";

		private string Cpt = "금강장사3.0";

		private MessageBoxButtons Btn;

		private MessageBoxIcon Ico;

		private MessageBoxDefaultButton DftBtn;

		private DialogResult Rst;

		private DBControls dbc = new DBControls();

		private Main main = new Main();

		private Chukwonmun1 chukwonmun1 = new Chukwonmun1();

		public static string sno = "";

		public static string mcode = "";

		public static string SNAME = "";

		public static string JUSO = "";

		public static bool frmChild1 = false;

		private string qry2 = "";

		private string column = "";

		private string where1 = "";

		private string where2 = "";

		private string orderby = "";

		private string jbk = "1";

		private string bkch = "1";

		private string cbo4 = "";

		private string cbo2 = "";

		public static int formclsd1 = 1;

		private int formStart;

		private int First_Rowindex1;

		private int Current_Rowindex1;

		private int Last_Rowindex1;

		private int New_Rowindex1;

		private IContainer components;

		private DataGridView dataGridView1;

		private Button button2;

		private Button button3;

		private Button button1;

		private ComboBox comboBox4;

		private Label label4;

		private Label label3;

		private ComboBox comboBox3;

		private Label label1;

		private ComboBox comboBox1;

		private Label label2;

		private ComboBox comboBox2;

		private Button button4;

		private DateTimePicker dtp1;

		private Label lbl1;

		private DateTimePicker dtp3;

		private Label lbl2;

		private DateTimePicker dtp2;

		public GibukBGList2()
		{
			InitializeComponent();
		}

		public GibukBGList2(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		public GibukBGList2(Chukwonmun1 _chukwonmun1)
		{
			InitializeComponent();
			chukwonmun1 = _chukwonmun1;
		}

		public void GibukBGList1()
		{
			qry2 = "";
			qry2 = "select no, sno 일련번호, mcode 축원번호, nalja 날짜, irum 기부자, keum 금액, yyyy 기준년도 from gbk_plist1 where jbk = '" + jbk + "' and bkch = '" + bkch + "' and mcode = '" + mcode + "' " + cbo4 + cbo2 + "order by nalja, replace(sno, '-', '')*1";
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[0].Visible = false;
			dataGridView1.Columns[6].HeaderText = "기준년도";
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].Width = 120;
			dataGridView1.Columns[2].Width = 120;
			dataGridView1.Columns[3].Width = 120;
			dataGridView1.Columns[4].Width = 200;
			dataGridView1.Columns[5].Width = 200;
			dataGridView1.Columns[6].Width = 80;
			if (dataGridView1.RowCount <= 22)
			{
				dataGridView1.Columns[5].Width = 217;
			}
			else
			{
				dataGridView1.Columns[5].Width = 200;
			}
			comboBox1.SelectedIndex = 0;
			if (dataGridView1.RowCount > 0)
			{
				int rowCount = dataGridView1.RowCount;
				dataGridView1.Rows[rowCount - 1].Cells[1].Selected = true;
				dataGridView1.Select();
			}
		}

		private void DGV1()
		{
			qry2 = "";
			qry2 = "select no, sno 일련번호, mcode 축원번호, nalja 날짜, irum 기부자, keum 금액, yyyy 기준년도 from gbk_plist1 where jbk = '" + jbk + "' and bkch = '" + bkch + "' and mcode = '" + mcode + "' " + cbo4 + cbo2 + "order by nalja, replace(sno, '-', '')*1";
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[0].Visible = false;
			dataGridView1.Columns[6].HeaderText = "기준년도";
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].Width = 120;
			dataGridView1.Columns[2].Width = 120;
			dataGridView1.Columns[3].Width = 120;
			dataGridView1.Columns[4].Width = 200;
			dataGridView1.Columns[5].Width = 200;
			dataGridView1.Columns[6].Width = 80;
			if (dataGridView1.RowCount <= 22)
			{
				dataGridView1.Columns[5].Width = 217;
			}
			else
			{
				dataGridView1.Columns[5].Width = 200;
			}
		}

		private void GibukBGList_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (Chukwonmun1.frmChild11)
			{
				Chukwonmun1.frmChild11 = false;
			}
			else if (Main.frmChild7)
			{
				Main.frmChild7 = false;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void GibukBGList2_1()
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			if (comboBox1.SelectedIndex == 0)
			{
				text = "";
			}
			else if (comboBox1.SelectedIndex == 1)
			{
				text = "AND P.code1 = '01' ";
			}
			else if (comboBox1.SelectedIndex == 2)
			{
				text = "AND P.code1 = '02' ";
			}
			else if (comboBox1.SelectedIndex == 3)
			{
				text = "AND P.code1 = '03' ";
			}
			if (comboBox2.SelectedIndex == 0)
			{
				text2 = "";
			}
			else if (comboBox2.SelectedIndex == 1)
			{
				text2 = "AND P.code2 = 1 ";
			}
			else if (comboBox2.SelectedIndex == 2)
			{
				text2 = "AND P.code2 = 2 ";
			}
			text3 = ((comboBox3.SelectedIndex != 0) ? ("AND P.yyyy = '" + comboBox3.Text + "' ") : "");
			if (comboBox4.SelectedIndex == 0)
			{
				text4 = "";
			}
			else if (comboBox4.SelectedIndex == 1)
			{
				text5 = dtp1.Value.ToString("yyyy-MM-dd");
				text4 = "AND P.nalja = '" + text5 + "' ";
			}
			else if (comboBox4.SelectedIndex == 2)
			{
				text5 = dtp1.Value.ToString("yyyy");
				text6 = dtp2.Value.ToString("MM");
				text7 = text5 + "-" + text6;
				text4 = "AND DATE_FORMAT(P.nalja, '%Y-%m') = '" + text7 + "' ";
			}
			else if (comboBox4.SelectedIndex == 3)
			{
				text5 = dtp1.Value.ToString("yyyy");
				text4 = "AND DATE_FORMAT(P.nalja, '%Y') = '" + text5 + "' ";
			}
			else if (comboBox4.SelectedIndex == 4)
			{
				text5 = dtp1.Value.ToString("yyyy-MM-dd");
				text6 = dtp3.Value.ToString("yyyy-MM-dd");
				text4 = "AND P.nalja BETWEEN '" + text5 + "' AND '" + text6 + "' ";
			}
			text8 = ((comboBox1.SelectedIndex != 0) ? "ORDER BY (CASE WHEN INSTR(P.sno, '-') = 0 THEN 1 ELSE 0 END), CAST(LEFT(P.sno, INSTR(P.sno, '-') - 1) AS INT), CAST(MID(P.sno, INSTR(P.sno, '-') + 1, LENGTH(P.sno)) AS INT), P.gbk_p_num" : "ORDER BY P.code1, (CASE WHEN INSTR(P.sno, '-') = 0 THEN 1 ELSE 0 END), CAST(LEFT(P.sno, INSTR(P.sno, '-') - 1) AS INT), CAST(MID(P.sno, INSTR(P.sno, '-') + 1, LENGTH(P.sno)) AS INT), P.gbk_p_num");
			qry2 = "SELECT P.gbk_p_num, (CASE WHEN P.code1 = '01' THEN '신규' WHEN P.code1 = '02' THEN '수정' WHEN P.code1 = '03' THEN '삭제' END) 신청구분, (CASE WHEN P.code2 = 1 THEN '금전기부' WHEN P.code2 = 2 THEN '현물기부' END) 기부내용, P.yyyy 기준년도, P.sno 일련번호, P.mcode 축원번호, P.irum 기부자, P.keum 금액, DATE_FORMAT(P.nalja, '%Y-%m-%d') 날짜, D.jsno1 고유번호, P.code3 관리번호 FROM gbk_p_list1 P JOIN (SELECT * FROM gbk_d_list1 GROUP BY gbk_p_num) D ON P.gbk_p_num = D.gbk_p_num WHERE P.gbk_p_num <> 0 AND P.mcode = '" + mcode + "' " + text + text2 + text3 + text4 + text8;
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[0].Visible = false;
			dataGridView1.Columns[9].Visible = false;
			dataGridView1.Columns[10].Visible = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			foreach (DataGridViewColumn column in dataGridView1.Columns)
			{
				column.SortMode = DataGridViewColumnSortMode.NotSortable;
			}
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].Width = 121;
			dataGridView1.Columns[2].Width = 121;
			dataGridView1.Columns[3].Width = 121;
			dataGridView1.Columns[4].Width = 141;
			dataGridView1.Columns[5].Width = 121;
			dataGridView1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			dataGridView1.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			dataGridView1.Columns[8].Width = 121;
			if (dataGridView1.RowCount > 0)
			{
				dataGridView1.Rows[0].Cells[1].Selected = true;
				dataGridView1.Select();
			}
		}

		private void GibukBGList2_2(int iud, string send_gbk_p_num)
		{
			string text = "";
			switch (iud)
			{
			case 0:
				text = send_gbk_p_num;
				GibukBGList2_1();
				{
					foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
					{
						string text3 = item.Cells[0].FormattedValue.ToString();
						if (text == text3)
						{
							item.Cells[1].Selected = true;
							dataGridView1.Select();
							break;
						}
					}
					break;
				}
			case 1:
				if (dataGridView1.CurrentRow == null)
				{
					break;
				}
				First_Rowindex1 = dataGridView1.FirstDisplayedScrollingRowIndex;
				text = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				GibukBGList2_1();
				{
					foreach (DataGridViewRow item2 in (IEnumerable)dataGridView1.Rows)
					{
						string text2 = item2.Cells[0].FormattedValue.ToString();
						if (text == text2)
						{
							dataGridView1.FirstDisplayedScrollingRowIndex = First_Rowindex1;
							item2.Cells[1].Selected = true;
							dataGridView1.Select();
							break;
						}
					}
					break;
				}
			case 2:
				if (dataGridView1.CurrentRow == null)
				{
					break;
				}
				First_Rowindex1 = dataGridView1.FirstDisplayedScrollingRowIndex;
				Current_Rowindex1 = dataGridView1.CurrentRow.Index;
				Last_Rowindex1 = dataGridView1.RowCount - 1;
				GibukBGList2_1();
				if (dataGridView1.CurrentRow != null)
				{
					if (Current_Rowindex1 == Last_Rowindex1)
					{
						New_Rowindex1 = dataGridView1.RowCount - 1;
						dataGridView1.FirstDisplayedScrollingRowIndex = First_Rowindex1;
						dataGridView1.Rows[New_Rowindex1].Cells[1].Selected = true;
						dataGridView1.Select();
					}
					else
					{
						New_Rowindex1 = Current_Rowindex1;
						dataGridView1.FirstDisplayedScrollingRowIndex = First_Rowindex1;
						dataGridView1.Rows[New_Rowindex1].Cells[1].Selected = true;
						dataGridView1.Select();
					}
				}
				break;
			}
		}

		public void GibukBGList2_2A(int iud, string send_gbk_p_num)
		{
			string text = "";
			switch (iud)
			{
			case 0:
				text = send_gbk_p_num;
				GibukBGList2_1();
				{
					foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
					{
						string text3 = item.Cells[0].FormattedValue.ToString();
						if (text == text3)
						{
							item.Cells[1].Selected = true;
							dataGridView1.Select();
							break;
						}
					}
					break;
				}
			case 1:
				if (dataGridView1.CurrentRow == null)
				{
					break;
				}
				First_Rowindex1 = dataGridView1.FirstDisplayedScrollingRowIndex;
				text = send_gbk_p_num;
				GibukBGList2_1();
				{
					foreach (DataGridViewRow item2 in (IEnumerable)dataGridView1.Rows)
					{
						string text2 = item2.Cells[0].FormattedValue.ToString();
						if (text == text2)
						{
							dataGridView1.FirstDisplayedScrollingRowIndex = First_Rowindex1;
							item2.Cells[1].Selected = true;
							dataGridView1.Select();
							break;
						}
					}
					break;
				}
			case 2:
				if (dataGridView1.CurrentRow == null)
				{
					break;
				}
				First_Rowindex1 = dataGridView1.FirstDisplayedScrollingRowIndex;
				Current_Rowindex1 = dataGridView1.CurrentRow.Index;
				Last_Rowindex1 = dataGridView1.RowCount - 1;
				GibukBGList2_1();
				if (dataGridView1.CurrentRow != null)
				{
					if (Current_Rowindex1 == Last_Rowindex1)
					{
						New_Rowindex1 = dataGridView1.RowCount - 1;
						dataGridView1.FirstDisplayedScrollingRowIndex = First_Rowindex1;
						dataGridView1.Rows[New_Rowindex1].Cells[1].Selected = true;
						dataGridView1.Select();
					}
					else
					{
						New_Rowindex1 = Current_Rowindex1;
						dataGridView1.FirstDisplayedScrollingRowIndex = First_Rowindex1;
						dataGridView1.Rows[New_Rowindex1].Cells[1].Selected = true;
						dataGridView1.Select();
					}
				}
				break;
			}
		}

		private void GibukBGList_Load(object sender, EventArgs e)
		{
			comboBox1.SelectedIndex = 1;
			comboBox2.SelectedIndex = 0;
			comboBox4.SelectedIndex = 0;
			comboBox3.Items.Clear();
			comboBox3.Items.Add("전체");
			for (int i = 2006; i <= 2050; i++)
			{
				comboBox3.Items.Add(i.ToString());
			}
			comboBox3.DropDownHeight = 212;
			qry2 = "SELECT yyyy FROM gbk_set";
			string dataValue = dbc.GetDataValue(qry2);
			comboBox3.Text = dataValue;
			qry2 = "SELECT P.gbk_p_num, (CASE WHEN P.code1 = '01' THEN '신규' WHEN P.code1 = '02' THEN '수정' WHEN P.code1 = '03' THEN '삭제' END) 신청구분, (CASE WHEN P.code2 = 1 THEN '금전기부' WHEN P.code2 = 2 THEN '현물기부' END) 기부내용, P.yyyy 기준년도, P.sno 일련번호, P.mcode 축원번호, P.irum 기부자, P.keum 금액, DATE_FORMAT(P.nalja, '%Y-%m-%d') 날짜, D.jsno1 고유번호, P.code3 관리번호 FROM gbk_p_list1 P JOIN (SELECT * FROM gbk_d_list1 GROUP BY gbk_p_num) D ON P.gbk_p_num = D.gbk_p_num WHERE P.gbk_p_num <> 0 AND P.code1 = '01' AND P.yyyy = '" + dataValue + "' AND P.mcode = '" + mcode + "' ORDER BY (CASE WHEN INSTR(P.sno, '-') = 0 THEN 1 ELSE 0 END), CAST(LEFT(P.sno, INSTR(P.sno, '-') - 1) AS INT), CAST(MID(P.sno, INSTR(P.sno, '-') + 1, LENGTH(P.sno)) AS INT), P.gbk_p_num";
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[0].Visible = false;
			dataGridView1.Columns[9].Visible = false;
			dataGridView1.Columns[10].Visible = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			foreach (DataGridViewColumn column in dataGridView1.Columns)
			{
				column.SortMode = DataGridViewColumnSortMode.NotSortable;
			}
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].Width = 121;
			dataGridView1.Columns[2].Width = 121;
			dataGridView1.Columns[3].Width = 121;
			dataGridView1.Columns[4].Width = 141;
			dataGridView1.Columns[5].Width = 121;
			dataGridView1.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			dataGridView1.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			dataGridView1.Columns[8].Width = 121;
			if (dataGridView1.RowCount > 0)
			{
				dataGridView1.Rows[0].Cells[1].Selected = true;
				dataGridView1.Select();
			}
			formStart = 1;
			button3.Select();
		}

		private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex == 7 && e.Value != null && int.TryParse(e.Value.ToString(), out var result))
			{
				e.Value = result.ToString("#,##0");
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow == null)
			{
				return;
			}
			GibukAN02.gbk_p_num = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
			GibukAN02.mcode = dataGridView1.CurrentRow.Cells[5].FormattedValue.ToString();
			GibukAN02 gibukAN = new GibukAN02(this);
			if (!frmChild1)
			{
				gibukAN.TopLevel = true;
				gibukAN.Owner = Application.OpenForms["Main"];
				gibukAN.ShowInTaskbar = false;
				gibukAN.Show();
				frmChild1 = true;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "GibukAN02")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right && e.RowIndex > -1)
			{
				dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;
				dataGridView1.Select();
				button2.PerformClick();
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			GibukAN01 gibukAN = new GibukAN01(this);
			if (Main.lblc103 == 0)
			{
				gibukAN.TopLevel = true;
				gibukAN.Owner = Application.OpenForms["Main"];
				gibukAN.ShowInTaskbar = false;
				GibujaSelect.MCODE = mcode;
				Main.lblc103 = 1;
				GibukAN01.IUGUBUN = 1;
				gibukAN.Show();
				gibukAN.GBKAN01(SNAME, JUSO);
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "GibukAN01")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void GibukBGList2_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
		}

		private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
		{
			if (formStart != 0)
			{
				if (comboBox1.SelectedIndex == 3)
				{
					button4.Visible = true;
				}
				else
				{
					button4.Visible = false;
				}
				GibukBGList2_1();
			}
		}

		private void comboBox2_SelectionChangeCommitted(object sender, EventArgs e)
		{
			if (formStart != 0)
			{
				GibukBGList2_1();
			}
		}

		private void comboBox3_SelectionChangeCommitted(object sender, EventArgs e)
		{
			if (formStart != 0)
			{
				GibukBGList2_1();
			}
		}

		private void comboBox4_SelectionChangeCommitted(object sender, EventArgs e)
		{
			if (formStart != 0)
			{
				if (comboBox4.SelectedIndex == 0)
				{
					dtp1.Visible = false;
					dtp2.Visible = false;
					lbl1.Visible = false;
					dtp3.Visible = false;
					lbl2.Visible = false;
				}
				else if (comboBox4.SelectedIndex == 1)
				{
					dtp2.Visible = false;
					lbl1.Visible = false;
					dtp3.Visible = false;
					lbl2.Visible = false;
					dtp1.CustomFormat = "yyyy년 MM월 dd일";
					dtp1.ShowUpDown = false;
					dtp1.Location = new Point(449, 65);
					dtp1.Size = new Size(169, 29);
					dtp1.Visible = true;
				}
				else if (comboBox4.SelectedIndex == 2)
				{
					lbl1.Visible = false;
					dtp3.Visible = false;
					lbl2.Visible = false;
					dtp1.CustomFormat = "yyyy년";
					dtp1.ShowUpDown = true;
					dtp1.Location = new Point(449, 65);
					dtp1.Size = new Size(85, 29);
					dtp2.Location = new Point(544, 65);
					dtp1.Visible = true;
					dtp2.Visible = true;
				}
				else if (comboBox4.SelectedIndex == 3)
				{
					dtp2.Visible = false;
					lbl1.Visible = false;
					dtp3.Visible = false;
					lbl2.Visible = false;
					dtp1.CustomFormat = "yyyy년";
					dtp1.ShowUpDown = true;
					dtp1.Location = new Point(449, 65);
					dtp1.Size = new Size(85, 29);
					dtp1.Visible = true;
				}
				else if (comboBox4.SelectedIndex == 4)
				{
					dtp2.Visible = false;
					dtp1.CustomFormat = "yyyy년 MM월 dd일";
					dtp1.ShowUpDown = false;
					dtp1.Location = new Point(449, 65);
					dtp1.Size = new Size(169, 29);
					dtp3.CustomFormat = "yyyy년 MM월 dd일";
					dtp3.ShowUpDown = false;
					dtp3.Location = new Point(672, 65);
					dtp3.Size = new Size(169, 29);
					int year = Convert.ToInt32(dtp1.Value.ToString("yyyy"));
					DateTime value = new DateTime(year, 1, 1);
					DateTime value2 = value.AddYears(1).AddDays(-1.0);
					formStart = 0;
					dtp1.Value = value;
					dtp3.Value = value2;
					formStart = 1;
					dtp1.Visible = true;
					lbl1.Visible = true;
					dtp3.Visible = true;
					lbl2.Visible = true;
				}
				GibukBGList2_1();
			}
		}

		private void dtp1_ValueChanged(object sender, EventArgs e)
		{
			if (formStart != 0)
			{
				DateTime dateTime = Convert.ToDateTime(dtp1.Value.ToString("yyyy-MM-dd"));
				DateTime t = Convert.ToDateTime(dtp3.Value.ToString("yyyy-MM-dd"));
				int num = DateTime.Compare(dateTime, t);
				formStart = 0;
				if (num == 1)
				{
					dtp3.Value = dateTime;
				}
				formStart = 1;
				GibukBGList2_1();
			}
		}

		private void dtp2_ValueChanged(object sender, EventArgs e)
		{
			if (formStart != 0)
			{
				GibukBGList2_1();
			}
		}

		private void dtp3_ValueChanged(object sender, EventArgs e)
		{
			if (formStart != 0)
			{
				DateTime t = Convert.ToDateTime(dtp1.Value.ToString("yyyy-MM-dd"));
				DateTime dateTime = Convert.ToDateTime(dtp3.Value.ToString("yyyy-MM-dd"));
				int num = DateTime.Compare(t, dateTime);
				formStart = 0;
				if (num == 1)
				{
					dtp1.Value = dateTime;
				}
				formStart = 1;
				GibukBGList2_1();
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentRow != null)
			{
				Msg = "기부금 영수증을 삭제하시겠습니까?";
				Btn = MessageBoxButtons.YesNo;
				Ico = MessageBoxIcon.Question;
				DftBtn = MessageBoxDefaultButton.Button2;
				Rst = MessageBox.Show(Msg, Cpt, Btn, Ico, DftBtn);
				if (Rst == DialogResult.Yes)
				{
					string text = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					qry2 = "DELETE FROM gbk_p_list1 WHERE gbk_p_num = " + text + ";SET @MaxNum = (SELECT IF(MAX(gbk_p_num) IS NULL, 1, (MAX(gbk_p_num) + 1)) MaxNum FROM gbk_p_list1);SET @Query = CONCAT('ALTER TABLE gbk_p_list1 AUTO_INCREMENT = ', @MaxNum);PREPARE st FROM @Query;EXECUTE st;DELETE FROM gbk_d_list1 WHERE gbk_p_num = " + text + ";SET @MaxNum = (SELECT IF(MAX(gbk_d_num) IS NULL, 1, (MAX(gbk_d_num) + 1)) MaxNum FROM gbk_d_list1);SET @Query = CONCAT('ALTER TABLE gbk_d_list1 AUTO_INCREMENT = ', @MaxNum);PREPARE st FROM @Query;EXECUTE st";
					dbc.DataUpdate(qry2);
					GibukBGList2_2(2, "0");
					Msg = "기부금 영수증이 삭제되었습니다.";
					Btn = MessageBoxButtons.OK;
					Ico = MessageBoxIcon.Asterisk;
					MessageBox.Show(Msg, Cpt, Btn, Ico);
				}
			}
		}

		private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				e.SuppressKeyPress = true;
				if (dataGridView1.CurrentRow != null)
				{
					button2.PerformClick();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.GibukBGList2));
			this.comboBox3 = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.comboBox4 = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.label1 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.button4 = new System.Windows.Forms.Button();
			this.dtp1 = new System.Windows.Forms.DateTimePicker();
			this.lbl1 = new System.Windows.Forms.Label();
			this.dtp3 = new System.Windows.Forms.DateTimePicker();
			this.lbl2 = new System.Windows.Forms.Label();
			this.dtp2 = new System.Windows.Forms.DateTimePicker();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.comboBox3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox3.FormattingEnabled = true;
			this.comboBox3.Items.AddRange(new object[4] { "일", "월", "년", "기간" });
			this.comboBox3.Location = new System.Drawing.Point(100, 65);
			this.comboBox3.Name = "comboBox3";
			this.comboBox3.Size = new System.Drawing.Size(101, 29);
			this.comboBox3.TabIndex = 5;
			this.comboBox3.SelectionChangeCommitted += new System.EventHandler(this.comboBox3_SelectionChangeCommitted);
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label3.Location = new System.Drawing.Point(10, 69);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(84, 21);
			this.label3.TabIndex = 4;
			this.label3.Text = "기준년도 :";
			this.comboBox4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox4.FormattingEnabled = true;
			this.comboBox4.Items.AddRange(new object[5] { "전체", "일", "월", "년", "기간" });
			this.comboBox4.Location = new System.Drawing.Point(338, 65);
			this.comboBox4.Name = "comboBox4";
			this.comboBox4.Size = new System.Drawing.Size(101, 29);
			this.comboBox4.TabIndex = 7;
			this.comboBox4.SelectionChangeCommitted += new System.EventHandler(this.comboBox4_SelectionChangeCommitted);
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label4.Location = new System.Drawing.Point(211, 69);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(121, 21);
			this.label4.TabIndex = 6;
			this.label4.Text = "일/월/년/기간 :";
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(846, 10);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(101, 45);
			this.button1.TabIndex = 14;
			this.button1.Text = "영수증발급";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(1060, 10);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(101, 45);
			this.button3.TabIndex = 16;
			this.button3.Text = "닫 기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(953, 10);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(101, 45);
			this.button2.TabIndex = 15;
			this.button2.Text = "불러오기";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(10, 109);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(1151, 262);
			this.dataGridView1.TabIndex = 17;
			this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label1.Location = new System.Drawing.Point(10, 30);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(84, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "신청구분 :";
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[4] { "전체", "신규", "수정", "삭제" });
			this.comboBox1.Location = new System.Drawing.Point(100, 26);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(101, 29);
			this.comboBox1.TabIndex = 1;
			this.comboBox1.TabStop = false;
			this.comboBox1.SelectionChangeCommitted += new System.EventHandler(this.comboBox1_SelectionChangeCommitted);
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label2.Location = new System.Drawing.Point(248, 30);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(84, 21);
			this.label2.TabIndex = 2;
			this.label2.Text = "기부내용 :";
			this.comboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Items.AddRange(new object[3] { "전체", "금전기부", "현물기부" });
			this.comboBox2.Location = new System.Drawing.Point(338, 26);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(101, 29);
			this.comboBox2.TabIndex = 3;
			this.comboBox2.TabStop = false;
			this.comboBox2.SelectionChangeCommitted += new System.EventHandler(this.comboBox2_SelectionChangeCommitted);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(739, 10);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(101, 45);
			this.button4.TabIndex = 13;
			this.button4.Text = "영수증삭제";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Visible = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.dtp1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dtp1.CustomFormat = "yyyy년 MM월 dd일";
			this.dtp1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp1.Location = new System.Drawing.Point(449, 65);
			this.dtp1.Name = "dtp1";
			this.dtp1.Size = new System.Drawing.Size(169, 29);
			this.dtp1.TabIndex = 8;
			this.dtp1.TabStop = false;
			this.dtp1.Visible = false;
			this.dtp1.ValueChanged += new System.EventHandler(this.dtp1_ValueChanged);
			this.lbl1.AutoSize = true;
			this.lbl1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.lbl1.Location = new System.Drawing.Point(624, 69);
			this.lbl1.Name = "lbl1";
			this.lbl1.Size = new System.Drawing.Size(42, 21);
			this.lbl1.TabIndex = 10;
			this.lbl1.Text = "부터";
			this.lbl1.Visible = false;
			this.dtp3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dtp3.CustomFormat = "yyyy년 MM월 dd일";
			this.dtp3.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp3.Location = new System.Drawing.Point(672, 65);
			this.dtp3.Name = "dtp3";
			this.dtp3.Size = new System.Drawing.Size(169, 29);
			this.dtp3.TabIndex = 11;
			this.dtp3.TabStop = false;
			this.dtp3.Visible = false;
			this.dtp3.ValueChanged += new System.EventHandler(this.dtp3_ValueChanged);
			this.lbl2.AutoSize = true;
			this.lbl2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.lbl2.Location = new System.Drawing.Point(847, 69);
			this.lbl2.Name = "lbl2";
			this.lbl2.Size = new System.Drawing.Size(42, 21);
			this.lbl2.TabIndex = 12;
			this.lbl2.Text = "까지";
			this.lbl2.Visible = false;
			this.dtp2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dtp2.CustomFormat = "MM월";
			this.dtp2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtp2.Location = new System.Drawing.Point(895, 65);
			this.dtp2.Name = "dtp2";
			this.dtp2.ShowUpDown = true;
			this.dtp2.Size = new System.Drawing.Size(85, 29);
			this.dtp2.TabIndex = 9;
			this.dtp2.TabStop = false;
			this.dtp2.Visible = false;
			this.dtp2.ValueChanged += new System.EventHandler(this.dtp2_ValueChanged);
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(1171, 381);
			base.Controls.Add(this.dtp2);
			base.Controls.Add(this.lbl2);
			base.Controls.Add(this.dtp3);
			base.Controls.Add(this.lbl1);
			base.Controls.Add(this.dtp1);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.comboBox3);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.comboBox4);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.dataGridView1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.MinimizeBox = false;
			base.Name = "GibukBGList2";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GibukBGList_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.GibukBGList2_FormClosed);
			base.Load += new System.EventHandler(this.GibukBGList_Load);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
