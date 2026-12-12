using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace New_KEUMKANG
{
	public class Accountcode : FormClass
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		public static bool frmChild = false;

		public static string IUmode = "";

		private string qry2 = "";

		private string GHM2 = "";

		private string GCD = "";

		public static string gubun = "";

		public static string GHM = "";

		public static string HCD = "";

		public static int dgvck = 0;

		public static string DGV1GCD = "";

		public static string DGV1GHM = "";

		public static string DGV2HCD = "";

		public static string DGV2GHM = "";

		public static string DGV3MCD = "";

		public static string DGV3BIGO = "";

		public static string DGV3GHM = "";

		private string GHMyyyy = "";

		public static string ys_yy1 = "";

		private int FormStart;

		private IContainer components;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label label4;

		private Button button1;

		private Button button2;

		private Label label5;

		private TextBox textBox1;

		private Button button3;

		private Button button4;

		public DataGridView dataGridView1;

		public DataGridView dataGridView2;

		public DataGridView dataGridView3;

		public ComboBox comboBox1;

		private Label label6;

		public ComboBox comboBox2;

		public Accountcode()
		{
			InitializeComponent();
		}

		public Accountcode(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private void Accountcode_Load(object sender, EventArgs e)
		{
			dgvck = 0;
			comboBox1.SelectedIndex = 0;
			GHMyyyy = DateTime.Now.ToString("yyyy");
			qry2 = "SELECT COUNT(*) FROM ysgs WHERE yyyy = '" + GHMyyyy + "'";
			if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
			{
				qry2 = "INSERT INTO ysgs(ghm,yyyy) SELECT ghm, '" + GHMyyyy + "' FROM sujicd";
				dbc.DataUpdate(qry2);
			}
			comboBox2.Items.Clear();
			for (int i = 2006; i <= 2100; i++)
			{
				comboBox2.Items.Add(i.ToString());
			}
			comboBox2.Text = GHMyyyy;
			comboBox2.DropDownHeight = 107;
			gubun = "1";
			DGVFLoad1();
			GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
			DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
			DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
			DGVFLoad2();
			HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
			DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
			DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
			DGVFLoad3();
			FormStart = 1;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			int selectedIndex = main.tabControl1.SelectedIndex;
			string text = main.tabControl1.TabPages[selectedIndex].Text;
			if (text == "계정과목관리")
			{
				Main.lblc9 = 0;
			}
			int num = main.tabControl1.TabCount - 1;
			main.tabControl1.TabPages.Remove(main.tabControl1.SelectedTab);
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

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (FormStart == 0)
			{
				return;
			}
			string text = comboBox1.Text;
			if (!(text == "수입"))
			{
				if (text == "지출")
				{
					gubun = "2";
					DGVFLoad1();
					GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
				}
			}
			else
			{
				gubun = "1";
				DGVFLoad1();
				GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				DGVFLoad2();
				HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
				DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
				DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
				DGVFLoad3();
			}
			dataGridView2.CurrentCell = null;
			dataGridView3.CurrentCell = null;
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try
			{
				GHM = dataGridView1.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
				GHM2 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
				DGV1GCD = dataGridView1.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
				DGV1GHM = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
				DGVFLoad2();
				HCD = dataGridView2.Rows[0].Cells[0].FormattedValue.ToString();
				DGV2HCD = dataGridView2.Rows[0].Cells[0].FormattedValue.ToString();
				DGV2GHM = dataGridView2.Rows[0].Cells[1].FormattedValue.ToString();
				DGVFLoad3();
				dgvck = 1;
				dataGridView2.CurrentCell = null;
				dataGridView3.CurrentCell = null;
			}
			catch (Exception)
			{
				dataGridView2.DataSource = null;
				dataGridView3.DataSource = null;
				dgvck = 1;
			}
		}

		private void dataGridView2_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try
			{
				HCD = dataGridView2.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
				GHM2 = dataGridView2.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
				DGV2HCD = dataGridView2.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
				DGV2GHM = dataGridView2.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
				DGVFLoad3();
				dgvck = 2;
				dataGridView1.CurrentCell = null;
				dataGridView3.CurrentCell = null;
			}
			catch (Exception)
			{
				dataGridView3.DataSource = null;
				dgvck = 2;
			}
		}

		private void dataGridView3_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try
			{
				textBox1.Text = dataGridView3.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
				GHM2 = dataGridView3.Rows[e.RowIndex].Cells[2].FormattedValue.ToString();
				dgvck = 3;
				DGV3MCD = dataGridView3.Rows[e.RowIndex].Cells[0].FormattedValue.ToString();
				DGV3BIGO = dataGridView3.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
				DGV3GHM = dataGridView3.Rows[e.RowIndex].Cells[2].FormattedValue.ToString();
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
			}
			catch (Exception)
			{
			}
		}

		public void DGVFLoad1()
		{
			qry2 = "";
			qry2 = "select gcd '계정명(관)', ghm from sujicd where suji = '" + gubun + "' and gcd != '' order by ghm";
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[1].Visible = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.RowTemplate.Height = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[0].Width = 497;
			if (dataGridView1.RowCount <= 19)
			{
				dataGridView1.Columns[0].Width = 497;
			}
			else
			{
				dataGridView1.Columns[0].Width = 480;
			}
			dataGridView1.ColumnHeadersVisible = false;
			dataGridView1.CurrentRow.Selected = true;
			DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
			DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
		}

		public void DGVFLoad2()
		{
			qry2 = "";
			qry2 = "select hcd '계정명(항)', ghm from sujicd where suji = '" + gubun + "' and hcd != '' and left(ghm, 3) = '" + Strings.Left(DGV1GHM, 3) + "' order by ghm";
			dataGridView2.DataSource = "";
			dataGridView2.DataSource = dbc.GetDataAll(qry2);
			dataGridView2.Columns[1].Visible = false;
			dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView2.ColumnHeadersHeight = 30;
			dataGridView2.RowTemplate.Height = 30;
			dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView2.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView2.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView2.Columns[0].Width = 497;
			if (dataGridView2.RowCount <= 19)
			{
				dataGridView2.Columns[0].Width = 497;
			}
			else
			{
				dataGridView2.Columns[0].Width = 480;
			}
			dataGridView2.ColumnHeadersVisible = false;
			dataGridView2.CurrentRow.Selected = true;
			DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
			DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
		}

		public void DGVFLoad3()
		{
			if (Strings.Left(DGV2GHM, 3) == "192")
			{
				if (Strings.Left(DGV2GHM, 5) == "19207")
				{
					qry2 = "SELECT mcd '계정명(목)', bigo, ghm FROM sujicd WHERE suji = '" + gubun + "' AND mcd != '' AND LEFT(ghm, 5) = '" + Strings.Left(DGV2GHM, 5) + "' ORDER BY ghm";
				}
				else
				{
					qry2 = "SELECT mcd '계정명(목)', bigo, ghm FROM sujicd WHERE suji = '" + gubun + "' AND mcd != '' AND LEFT(ghm, 5) = '" + Strings.Left(DGV2GHM, 5) + "' AND MID(ghm, 6, LENGTH(ghm)) <> '99999' AND yy = '" + comboBox2.Text + "' UNION ALL SELECT mcd '계정명(목)', bigo, ghm FROM sujicd WHERE suji = '" + gubun + "' AND mcd != '' AND LEFT(ghm, 5) = '" + Strings.Left(DGV2GHM, 5) + "' AND MID(ghm, 6, LENGTH(ghm)) = '99999' ORDER BY ghm";
				}
			}
			else
			{
				qry2 = "SELECT mcd '계정명(목)', bigo, ghm FROM sujicd WHERE suji = '" + gubun + "' AND mcd != '' AND LEFT(ghm, 5) = '" + Strings.Left(DGV2GHM, 5) + "' ORDER BY ghm";
			}
			dataGridView3.DataSource = "";
			dataGridView3.DataSource = dbc.GetDataAll(qry2);
			dataGridView3.Columns[1].Visible = false;
			dataGridView3.Columns[2].Visible = false;
			dataGridView3.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView3.ColumnHeadersHeight = 30;
			dataGridView3.RowTemplate.Height = 30;
			dataGridView3.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView3.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView3.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView3.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView3.Columns[0].Width = 497;
			if (dataGridView3.RowCount <= 15)
			{
				dataGridView3.Columns[0].Width = 497;
			}
			else
			{
				dataGridView3.Columns[0].Width = 480;
			}
			dataGridView3.ColumnHeadersVisible = false;
			dataGridView3.CurrentRow.Selected = true;
			DGV3MCD = dataGridView3.CurrentRow.Cells[0].FormattedValue.ToString();
			DGV3BIGO = dataGridView3.CurrentRow.Cells[1].FormattedValue.ToString();
			DGV3GHM = dataGridView3.CurrentRow.Cells[2].FormattedValue.ToString();
			textBox1.Text = dataGridView3.Rows[0].Cells[1].FormattedValue.ToString();
		}

		private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
		{
			int num = dataGridView1.CurrentRow.Index;
			if (e.KeyCode == Keys.Up)
			{
				if (num > 0)
				{
					num--;
				}
			}
			else if (e.KeyCode == Keys.Down && dataGridView1.RowCount - 1 > num)
			{
				num++;
			}
			try
			{
				GHM = dataGridView1.Rows[num].Cells[0].FormattedValue.ToString();
				DGV1GCD = dataGridView1.Rows[num].Cells[0].FormattedValue.ToString();
				DGV1GHM = dataGridView1.Rows[num].Cells[1].FormattedValue.ToString();
				DGVFLoad2();
				HCD = dataGridView2.Rows[0].Cells[0].FormattedValue.ToString();
				DGV2HCD = dataGridView2.Rows[0].Cells[0].FormattedValue.ToString();
				DGV2GHM = dataGridView2.Rows[0].Cells[1].FormattedValue.ToString();
				DGVFLoad3();
				dgvck = 1;
				dataGridView2.CurrentCell = null;
				dataGridView3.CurrentCell = null;
			}
			catch (Exception)
			{
				dataGridView2.DataSource = null;
				dataGridView3.DataSource = null;
				dgvck = 1;
			}
		}

		private void dataGridView2_KeyDown(object sender, KeyEventArgs e)
		{
			int num = dataGridView2.CurrentRow.Index;
			if (e.KeyCode == Keys.Up)
			{
				if (num > 0)
				{
					num--;
				}
			}
			else if (e.KeyCode == Keys.Down && dataGridView2.RowCount - 1 > num)
			{
				num++;
			}
			try
			{
				HCD = dataGridView2.Rows[num].Cells[0].FormattedValue.ToString();
				DGV2HCD = dataGridView2.Rows[num].Cells[0].FormattedValue.ToString();
				DGV2GHM = dataGridView2.Rows[num].Cells[1].FormattedValue.ToString();
				DGVFLoad3();
				dgvck = 2;
				dataGridView1.CurrentCell = null;
				dataGridView3.CurrentCell = null;
			}
			catch (Exception)
			{
				dataGridView3.DataSource = null;
				dgvck = 2;
			}
		}

		private void dataGridView3_KeyDown(object sender, KeyEventArgs e)
		{
			int num = dataGridView3.CurrentRow.Index;
			if (e.KeyCode == Keys.Up)
			{
				if (num > 0)
				{
					num--;
				}
			}
			else if (e.KeyCode == Keys.Down && dataGridView3.RowCount - 1 > num)
			{
				num++;
			}
			try
			{
				DGV3MCD = dataGridView3.Rows[num].Cells[0].FormattedValue.ToString();
				DGV3BIGO = dataGridView3.Rows[num].Cells[1].FormattedValue.ToString();
				DGV3GHM = dataGridView3.Rows[num].Cells[2].FormattedValue.ToString();
				textBox1.Text = dataGridView3.Rows[num].Cells[1].FormattedValue.ToString();
				dgvck = 3;
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
			}
			catch (Exception)
			{
				dgvck = 3;
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (Strings.Left(DGV1GHM, 3) == "192")
			{
				MessageBox.Show("이 항목은 종무관리 행사설정에서 추가,수정,삭제 할 수 있습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			ys_yy1 = comboBox2.Text;
			Accountcodedetail accountcodedetail = new Accountcodedetail(this);
			if (!frmChild)
			{
				accountcodedetail.TopLevel = true;
				accountcodedetail.Owner = Application.OpenForms["Main"];
				accountcodedetail.ShowInTaskbar = false;
				IUmode = "I";
				frmChild = true;
				accountcodedetail.ShowDialog();
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Accountcodedetail")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void Accountcode_Shown(object sender, EventArgs e)
		{
			dataGridView2.CurrentCell = null;
			dataGridView3.CurrentCell = null;
		}

		private void dataGridView1_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentCell == null)
			{
				dataGridView1.Rows[0].Cells[0].Selected = true;
				GHM = dataGridView1.Rows[0].Cells[0].FormattedValue.ToString();
				GHM2 = dataGridView1.Rows[0].Cells[1].FormattedValue.ToString();
				DGV1GCD = dataGridView1.Rows[0].Cells[0].FormattedValue.ToString();
				DGV1GHM = dataGridView1.Rows[0].Cells[1].FormattedValue.ToString();
				DGVFLoad2();
				HCD = dataGridView2.Rows[0].Cells[0].FormattedValue.ToString();
				DGV2HCD = dataGridView2.Rows[0].Cells[0].FormattedValue.ToString();
				DGV2GHM = dataGridView2.Rows[0].Cells[1].FormattedValue.ToString();
				DGVFLoad3();
				dgvck = 1;
				dataGridView2.CurrentCell = null;
				dataGridView3.CurrentCell = null;
			}
		}

		private void dataGridView2_Click(object sender, EventArgs e)
		{
			if (dataGridView2.CurrentCell == null)
			{
				dataGridView2.Rows[0].Cells[0].Selected = true;
				HCD = dataGridView2.Rows[0].Cells[0].FormattedValue.ToString();
				GHM2 = dataGridView2.Rows[0].Cells[1].FormattedValue.ToString();
				DGV2HCD = dataGridView2.Rows[0].Cells[0].FormattedValue.ToString();
				DGV2GHM = dataGridView2.Rows[0].Cells[1].FormattedValue.ToString();
				DGVFLoad3();
				dgvck = 2;
				dataGridView1.CurrentCell = null;
				dataGridView3.CurrentCell = null;
			}
		}

		private void dataGridView3_Click(object sender, EventArgs e)
		{
			if (dataGridView3.CurrentCell == null)
			{
				dataGridView3.Rows[0].Cells[0].Selected = true;
				textBox1.Text = dataGridView3.Rows[0].Cells[1].FormattedValue.ToString();
				GHM2 = dataGridView3.Rows[0].Cells[2].FormattedValue.ToString();
				dgvck = 3;
				DGV3MCD = dataGridView3.Rows[0].Cells[0].FormattedValue.ToString();
				DGV3BIGO = dataGridView3.Rows[0].Cells[1].FormattedValue.ToString();
				DGV3GHM = dataGridView3.Rows[0].Cells[2].FormattedValue.ToString();
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
			}
		}

		private void comboBox2_SelectionChangeCommitted(object sender, EventArgs e)
		{
			if (FormStart == 0 || !(Strings.Left(DGV1GHM, 3) == "192"))
			{
				return;
			}
			try
			{
				DGVFLoad3();
				textBox1.Text = dataGridView3.CurrentRow.Cells[1].FormattedValue.ToString();
				GHM2 = dataGridView3.CurrentRow.Cells[2].FormattedValue.ToString();
				dgvck = 3;
				DGV3MCD = dataGridView3.CurrentRow.Cells[0].FormattedValue.ToString();
				DGV3BIGO = dataGridView3.CurrentRow.Cells[1].FormattedValue.ToString();
				DGV3GHM = dataGridView3.CurrentRow.Cells[2].FormattedValue.ToString();
				dataGridView1.CurrentCell = null;
				dataGridView2.CurrentCell = null;
			}
			catch
			{
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			if (dgvck < 3 && Strings.Left(DGV1GHM, 3) == "192")
			{
				MessageBox.Show("이 항목은 종무관리 행사설정에서 추가,수정,삭제 할 수 있습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			ys_yy1 = comboBox2.Text;
			Accountcodedetail accountcodedetail = new Accountcodedetail(this);
			if (!frmChild)
			{
				accountcodedetail.TopLevel = true;
				accountcodedetail.Owner = Application.OpenForms["Main"];
				accountcodedetail.ShowInTaskbar = false;
				IUmode = "U";
				frmChild = true;
				accountcodedetail.ShowDialog();
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Accountcodedetail")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			if (Strings.Left(DGV1GHM, 3) == "192")
			{
				MessageBox.Show("이 항목은 종무관리 행사설정에서 추가,수정,삭제 할 수 있습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			string text = "";
			string text2 = "";
			string text3 = "";
			if (dgvck == 0 || dgvck == 1)
			{
				string dGV1GCD = DGV1GCD;
				string text4 = " 을(를) 삭제하시겠습니까?";
				string caption = "계정과목삭제";
				MessageBoxButtons buttons = MessageBoxButtons.YesNo;
				if (MessageBox.Show("계정과목(관) " + dGV1GCD + text4, caption, buttons, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
				{
					return;
				}
				text = Strings.Left(DGV1GHM, 3);
				qry2 = "";
				qry2 = "select count(*) from suib where left(ghm, 3) = '" + text + "'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) > 0)
				{
					MessageBox.Show("회비내역을 삭제하시고 시도해주세요.");
					return;
				}
				qry2 = "";
				qry2 = "delete from sujicd where left(ghm, 3) = '" + text + "'";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "delete from ysgs where left(ghm, 3) = '" + text + "'";
				dbc.DataUpdate(qry2);
				string text5 = comboBox1.Text;
				if (!(text5 == "수입"))
				{
					if (text5 == "지출")
					{
						gubun = "2";
						DGVFLoad1();
						GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad2();
						HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad3();
					}
				}
				else
				{
					gubun = "1";
					DGVFLoad1();
					GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
				}
			}
			else if (dgvck == 2)
			{
				string dGV2HCD = DGV2HCD;
				string text6 = " 을(를) 삭제하시겠습니까?";
				string caption2 = "계정과목삭제";
				MessageBoxButtons buttons2 = MessageBoxButtons.YesNo;
				if (MessageBox.Show("계정과목(항) " + dGV2HCD + text6, caption2, buttons2, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
				{
					return;
				}
				string text7 = Strings.Left(DGV2GHM, 3);
				text2 = Strings.Left(DGV2GHM, 5);
				qry2 = "";
				qry2 = "select count(*) from suib where left(ghm, 5) = '" + text2 + "'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) > 0)
				{
					MessageBox.Show("회비내역을 삭제하시고 시도해주세요.");
					return;
				}
				qry2 = "";
				qry2 = "select count(*) from sujicd where ghm like '" + text7 + "%' and hcd != '' and left(ghm, 5) > '" + text7 + "00'";
				if (dbc.GetDataCnt(qry2) == "1")
				{
					text = Strings.Left(DGV1GHM, 3);
					qry2 = "";
					qry2 = "delete from sujicd where left(ghm, 3) = '" + text + "'";
					dbc.DataUpdate(qry2);
					qry2 = "";
					qry2 = "delete from ysgs where left(ghm, 3) = '" + text + "'";
					dbc.DataUpdate(qry2);
				}
				else
				{
					qry2 = "";
					qry2 = "delete from sujicd where left(ghm, 5) = '" + text2 + "'";
					dbc.DataUpdate(qry2);
					qry2 = "";
					qry2 = "delete from ysgs where left(ghm, 5) = '" + text2 + "'";
					dbc.DataUpdate(qry2);
				}
				string text5 = comboBox1.Text;
				if (!(text5 == "수입"))
				{
					if (text5 == "지출")
					{
						gubun = "2";
						DGVFLoad1();
						GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad2();
						HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad3();
					}
				}
				else
				{
					gubun = "1";
					DGVFLoad1();
					GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
				}
			}
			else
			{
				if (dgvck != 3)
				{
					return;
				}
				string dGV3MCD = DGV3MCD;
				string text8 = " 을(를) 삭제하시겠습니까?";
				string caption3 = "계정과목삭제";
				MessageBoxButtons buttons3 = MessageBoxButtons.YesNo;
				if (MessageBox.Show("계정과목(목) " + dGV3MCD + text8, caption3, buttons3, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
				{
					return;
				}
				string text9 = Strings.Left(DGV3GHM, 5);
				text3 = DGV3GHM;
				qry2 = "";
				qry2 = "select count(*) from suib where ghm = '" + text3 + "'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) > 0)
				{
					MessageBox.Show("회비내역을 삭제하시고 시도해주세요.");
					return;
				}
				qry2 = "";
				qry2 = "select count(*) from sujicd where ghm like '" + text9 + "%' and mcd != '' and ghm > '" + text9 + "000'";
				if (dbc.GetDataCnt(qry2) == "1")
				{
					string text10 = Strings.Left(DGV2GHM, 3);
					text2 = Strings.Left(DGV2GHM, 5);
					qry2 = "";
					qry2 = "select count(*) from sujicd where ghm like '" + text10 + "%' and hcd != '' and left(ghm, 5) > '" + text10 + "00'";
					if (dbc.GetDataCnt(qry2) == "1")
					{
						text = Strings.Left(DGV1GHM, 3);
						qry2 = "";
						qry2 = "delete from sujicd where left(ghm, 3) = '" + text + "'";
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = "delete from ysgs where left(ghm, 3) = '" + text + "'";
						dbc.DataUpdate(qry2);
					}
					else
					{
						qry2 = "";
						qry2 = "delete from sujicd where left(ghm, 5) = '" + text2 + "'";
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = "delete from ysgs where left(ghm, 5) = '" + text2 + "'";
						dbc.DataUpdate(qry2);
					}
				}
				else
				{
					qry2 = "";
					qry2 = "delete from sujicd where ghm = '" + text3 + "'";
					dbc.DataUpdate(qry2);
					qry2 = "";
					qry2 = "delete from ysgs where ghm = '" + text3 + "'";
					dbc.DataUpdate(qry2);
				}
				string text5 = comboBox1.Text;
				if (!(text5 == "수입"))
				{
					if (text5 == "지출")
					{
						gubun = "2";
						DGVFLoad1();
						GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad2();
						HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
						DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
						DGVFLoad3();
					}
				}
				else
				{
					gubun = "1";
					DGVFLoad1();
					GHM = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV1GCD = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV1GHM = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad2();
					HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV2HCD = dataGridView2.CurrentRow.Cells[0].FormattedValue.ToString();
					DGV2GHM = dataGridView2.CurrentRow.Cells[1].FormattedValue.ToString();
					DGVFLoad3();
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
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.dataGridView2 = new System.Windows.Forms.DataGridView();
			this.dataGridView3 = new System.Windows.Forms.DataGridView();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.label6 = new System.Windows.Forms.Label();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView3).BeginInit();
			base.SuspendLayout();
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[2] { "수입", "지출" });
			this.comboBox1.Location = new System.Drawing.Point(121, 14);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(60, 29);
			this.comboBox1.TabIndex = 1;
			this.comboBox1.TabStop = false;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(12, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(103, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "수입/지출 :";
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(9, 74);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(96, 25);
			this.label2.TabIndex = 2;
			this.label2.Text = "계정명(관)";
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(535, 74);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(96, 25);
			this.label3.TabIndex = 3;
			this.label3.Text = "계정명(항)";
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(1058, 74);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(96, 25);
			this.label4.TabIndex = 4;
			this.label4.Text = "계정명(목)";
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(15, 106);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(500, 603);
			this.dataGridView1.TabIndex = 5;
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.dataGridView1.Click += new System.EventHandler(this.dataGridView1_Click);
			this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
			this.dataGridView2.AllowUserToAddRows = false;
			this.dataGridView2.AllowUserToDeleteRows = false;
			this.dataGridView2.AllowUserToResizeColumns = false;
			this.dataGridView2.AllowUserToResizeRows = false;
			this.dataGridView2.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView2.Location = new System.Drawing.Point(541, 106);
			this.dataGridView2.MultiSelect = false;
			this.dataGridView2.Name = "dataGridView2";
			this.dataGridView2.ReadOnly = true;
			this.dataGridView2.RowHeadersVisible = false;
			this.dataGridView2.RowTemplate.Height = 23;
			this.dataGridView2.Size = new System.Drawing.Size(500, 603);
			this.dataGridView2.TabIndex = 6;
			this.dataGridView2.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView2_CellMouseClick);
			this.dataGridView2.Click += new System.EventHandler(this.dataGridView2_Click);
			this.dataGridView2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView2_KeyDown);
			this.dataGridView3.AllowUserToAddRows = false;
			this.dataGridView3.AllowUserToDeleteRows = false;
			this.dataGridView3.AllowUserToResizeColumns = false;
			this.dataGridView3.AllowUserToResizeRows = false;
			this.dataGridView3.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView3.Location = new System.Drawing.Point(1064, 106);
			this.dataGridView3.MultiSelect = false;
			this.dataGridView3.Name = "dataGridView3";
			this.dataGridView3.ReadOnly = true;
			this.dataGridView3.RowHeadersVisible = false;
			this.dataGridView3.RowTemplate.Height = 23;
			this.dataGridView3.Size = new System.Drawing.Size(500, 463);
			this.dataGridView3.TabIndex = 7;
			this.dataGridView3.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView3_CellMouseClick);
			this.dataGridView3.Click += new System.EventHandler(this.dataGridView3_Click);
			this.dataGridView3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView3_KeyDown);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(1226, 54);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 40);
			this.button1.TabIndex = 9;
			this.button1.Text = "추 가";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(1484, 54);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 40);
			this.button2.TabIndex = 10;
			this.button2.Text = "종 료";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(1058, 577);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(126, 25);
			this.label5.TabIndex = 11;
			this.label5.Text = "계정과목 설명";
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox1.Location = new System.Drawing.Point(1064, 609);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.textBox1.Size = new System.Drawing.Size(500, 100);
			this.textBox1.TabIndex = 12;
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(1312, 54);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(80, 40);
			this.button3.TabIndex = 13;
			this.button3.Text = "수 정";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(1398, 54);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(80, 40);
			this.button4.TabIndex = 14;
			this.button4.Text = "삭 제";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.Transparent;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(197, 12);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(95, 25);
			this.label6.TabIndex = 15;
			this.label6.Text = "회계년도 :";
			this.comboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new System.Drawing.Point(298, 14);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(65, 29);
			this.comboBox2.TabIndex = 16;
			this.comboBox2.TabStop = false;
			this.comboBox2.SelectionChangeCommitted += new System.EventHandler(this.comboBox2_SelectionChangeCommitted);
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1576, 743);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.dataGridView3);
			base.Controls.Add(this.dataGridView2);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.MaximumSize = new System.Drawing.Size(1576, 765);
			base.Name = "Accountcode";
			base.Load += new System.EventHandler(this.Accountcode_Load);
			base.Shown += new System.EventHandler(this.Accountcode_Shown);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.dataGridView3).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
