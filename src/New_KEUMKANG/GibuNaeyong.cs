using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class GibuNaeyong : PRT_Class
	{
		private GibukAN01 gibukan01 = new GibukAN01();

		private DBControls dbc = new DBControls();

		public static ArrayList SijuList1 = new ArrayList();

		public static ArrayList SijuList2 = new ArrayList();

		public static ArrayList SijuList3 = new ArrayList();

		private string qry2 = "";

		public static int formclsd1 = 1;

		public static string yyyy1 = "";

		public static int Gubun1 = 0;

		public static int TotKeum1 = 0;

		private int totkeum1;

		private int totkeum2;

		private int si_gb_3;

		private string where_si_gb3 = "";

		private IContainer components;

		private ComboBox comboBox1;

		private Label label1;

		private Button button1;

		private Button button2;

		private DataGridView dataGridView1;

		private CheckBox checkBox1;

		private Button button3;

		private Button button4;

		private CheckBox checkBox2;

		public GibuNaeyong()
		{
			InitializeComponent();
		}

		public GibuNaeyong(GibukAN01 _gibukan01)
		{
			InitializeComponent();
			gibukan01 = _gibukan01;
		}

		public void GBKAN01()
		{
			dataGridView1.DataSource = "";
			string mCODE = GibujaSelect.MCODE;
			if (si_gb_3 == 1)
			{
				where_si_gb3 = "and A.si_gb != 3 ";
			}
			else
			{
				where_si_gb3 = "";
			}
			if (mCODE != "")
			{
				qry2 = "";
				if (comboBox1.Text == "전체")
				{
					qry2 = "select A.chck, case when left(B.hcd_1,2)='일반' then '일반동참금' when left(B.hcd_1,2)='인등' then '인등동참금' when left(B.hcd_1,2)='연등' then '연등동참금' when left(B.hcd_1,2)='영가' then '영가동참금' when left(B.hcd_1,2)='불사' then '불사동참금' when left(B.hcd_1,2)='정기' then '정기행사동참금' else B.hcd_1 end as '계정과목', '' as '날짜', '' as '내용', sum(A.keum) as '금액', '' as '이름', A.num from suib A join sujicd B on A.ghm = B.ghm where A.mcode = '" + mCODE + "' and A.del_gb = 1 " + where_si_gb3 + "group by left(A.ghm, 5) order by 계정과목";
				}
				else
				{
					qry2 = "select A.chck, case when left(B.hcd_1,2)='일반' then '일반동참금' when left(B.hcd_1,2)='인등' then '인등동참금' when left(B.hcd_1,2)='연등' then '연등동참금' when left(B.hcd_1,2)='영가' then '영가동참금' when left(B.hcd_1,2)='불사' then '불사동참금' when left(B.hcd_1,2)='정기' then '정기행사동참금' else B.hcd_1 end as '계정과목', '' as '날짜', '' as '내용', sum(A.keum) as '금액', '' as '이름', A.num from suib A join sujicd B on A.ghm = B.ghm where left(A.nalja, 4) = '" + comboBox1.Text + "' and A.mcode = '" + mCODE + "' and A.del_gb = 1 " + where_si_gb3 + "group by left(A.ghm, 5) order by 계정과목";
				}
				dataGridView1.DataSource = "";
				dataGridView1.RowTemplate.Height = 30;
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns.Remove("chck");
				DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
				dataGridViewCheckBoxColumn.DataPropertyName = "chck";
				dataGridView1.Columns.Insert(0, dataGridViewCheckBoxColumn);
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
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
				dataGridView1.Columns[0].Width = 30;
				dataGridView1.Columns[1].Width = 200;
				dataGridView1.Columns[2].Width = 125;
				if (dataGridView1.RowCount <= 10)
				{
					dataGridView1.Columns[3].Width = 388;
				}
				else
				{
					dataGridView1.Columns[3].Width = 371;
				}
				dataGridView1.Columns[4].Width = 200;
				int num = 0;
				if (dataGridView1.RowCount > 0)
				{
					for (int i = 0; i < dataGridView1.RowCount; i++)
					{
						num += Convert.ToInt32(dataGridView1.Rows[i].Cells[4].Value);
					}
				}
				totkeum1 = num;
				totkeum2 = num;
				label1.Text = "합\u3000계 :\u3000\u3000￦ " + num.ToString("#,##0");
				checkBox1.Checked = true;
				{
					foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
					{
						item.Cells[0].Value = 1;
					}
					return;
				}
			}
			MessageBox.Show("기부자를 먼저 선택해주시기 바랍니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			button2.PerformClick();
			gibukan01.GBKAN02();
		}

		private void GibuNaeyong_FormClosing(object sender, FormClosingEventArgs e)
		{
			GibukAN01.FrmChild3 = false;
			GibukAN01.formclsd1 = 1;
		}

		private void GibuNaeyong_Load(object sender, EventArgs e)
		{
			formclsd1 = 1;
			qry2 = "";
			qry2 = "select stv11 from prg_set";
			si_gb_3 = Convert.ToInt32(dbc.GetDataValue(qry2));
			if (si_gb_3 == 1)
			{
				checkBox2.Checked = true;
			}
			comboBox1.Items.Clear();
			comboBox1.Items.Add("전체");
			for (int i = 2006; i <= 2050; i++)
			{
				comboBox1.Items.Add(i.ToString());
			}
			string text = GibukAN01.yyyy1;
			comboBox1.Text = text;
			comboBox1.DropDownHeight = 117;
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			GBKAN01();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.ColumnIndex == 4 && e.Value != null && int.TryParse(e.Value.ToString(), out var result))
			{
				e.Value = result.ToString("#,##0");
			}
		}

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				if (e.ColumnIndex == 0)
				{
					DataGridViewRow dataGridViewRow = dataGridView1.Rows[e.RowIndex];
					if (dataGridViewRow.Cells[0].Value.ToString() == "True")
					{
						dataGridViewRow.Cells[0].Value = 0;
						totkeum2 -= Convert.ToInt32(dataGridViewRow.Cells[4].Value);
					}
					else
					{
						dataGridViewRow.Cells[0].Value = 1;
						totkeum2 += Convert.ToInt32(dataGridViewRow.Cells[4].Value);
					}
				}
				label1.Text = "합\u3000계 :\u3000\u3000￦ " + totkeum2.ToString("#,##0");
			}
			catch
			{
			}
		}

		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
			totkeum2 = 0;
			switch (checkBox1.Checked)
			{
			case true:
				foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
				{
					item.Cells[0].Value = 1;
				}
				foreach (DataGridViewRow item2 in (IEnumerable)dataGridView1.Rows)
				{
					totkeum2 += Convert.ToInt32(item2.Cells[4].Value);
				}
				break;
			case false:
				foreach (DataGridViewRow item3 in (IEnumerable)dataGridView1.Rows)
				{
					item3.Cells[0].Value = 0;
				}
				totkeum2 = 0;
				break;
			}
			label1.Text = "합\u3000계 :\u3000\u3000￦ " + totkeum2.ToString("#,##0");
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentCell == null)
			{
				return;
			}
			Gubun1 = 2;
			int num = 0;
			foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
			{
				if (item.Cells[0].Value.ToString() == "True")
				{
					num++;
				}
			}
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			for (int i = 0; i < dataGridView1.RowCount; i++)
			{
				if (dataGridView1.Rows[i].Cells[0].FormattedValue.ToString() == "True")
				{
					num2++;
				}
			}
			if (num2 > 8)
			{
				MessageBox.Show("시주내역은 최대 8개까지 선택할 수 있습니다.");
				return;
			}
			SijuList1.Clear();
			SijuList2.Clear();
			SijuList3.Clear();
			for (int j = 0; j < dataGridView1.RowCount; j++)
			{
				DataGridViewRow dataGridViewRow = dataGridView1.Rows[j];
				if (dataGridViewRow.Cells[0].FormattedValue.ToString() == "True")
				{
					SijuList1.Add(dataGridViewRow.Cells[2].FormattedValue.ToString());
					SijuList2.Add(dataGridViewRow.Cells[1].FormattedValue.ToString());
					SijuList3.Add(dataGridViewRow.Cells[4].FormattedValue.ToString().Replace(",", ""));
				}
			}
			yyyy1 = comboBox1.Text;
			gibukan01.GBKAN03();
			button2.PerformClick();
		}

		private void GibuNaeyong_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
		}

		private void GibuNaeyong_Deactivate(object sender, EventArgs e)
		{
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex < 0)
			{
				dataGridView1.CurrentCell = null;
			}
		}

		private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex < 0)
			{
				dataGridView1.CurrentCell = null;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentCell != null)
			{
				Gubun1 = 0;
				TotKeum1 = totkeum1;
				yyyy1 = comboBox1.Text;
				gibukan01.GBKAN03();
				button2.PerformClick();
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			if (dataGridView1.CurrentCell == null)
			{
				return;
			}
			Gubun1 = 1;
			int num = 0;
			foreach (DataGridViewRow item in (IEnumerable)dataGridView1.Rows)
			{
				if (item.Cells[0].Value.ToString() == "True")
				{
					num++;
				}
			}
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			for (int i = 0; i < dataGridView1.RowCount; i++)
			{
				if (dataGridView1.Rows[i].Cells[0].FormattedValue.ToString() == "True")
				{
					num2++;
				}
			}
			if (num2 > 8)
			{
				MessageBox.Show("시주내역은 최대 8개까지 선택할 수 있습니다.");
				return;
			}
			TotKeum1 = totkeum2;
			yyyy1 = comboBox1.Text;
			gibukan01.GBKAN03();
			button2.PerformClick();
		}

		private void checkBox2_CheckedChanged(object sender, EventArgs e)
		{
			if (checkBox2.Checked)
			{
				si_gb_3 = 1;
			}
			else
			{
				si_gb_3 = 0;
			}
			qry2 = "";
			qry2 = ("update prg_set set stv11 = " + si_gb_3) ?? "";
			dbc.DataUpdate(qry2);
			GBKAN01();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.GibuNaeyong));
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.checkBox1 = new System.Windows.Forms.CheckBox();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.checkBox2 = new System.Windows.Forms.CheckBox();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 13f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(12, 17);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(121, 31);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(658, 410);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(300, 25);
			this.label1.TabIndex = 8;
			this.label1.Text = "합\u3000계 :\u3000\u3000￦ ";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(788, 12);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(82, 42);
			this.button1.TabIndex = 4;
			this.button1.Text = "선\u3000택";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(876, 12);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(82, 42);
			this.button2.TabIndex = 5;
			this.button2.Text = "종\u3000료";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(12, 73);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(946, 332);
			this.dataGridView1.TabIndex = 6;
			this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
			this.dataGridView1.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView1_CellFormatting);
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			this.checkBox1.AutoSize = true;
			this.checkBox1.BackColor = System.Drawing.Color.Transparent;
			this.checkBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox1.Location = new System.Drawing.Point(22, 83);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new System.Drawing.Size(15, 14);
			this.checkBox1.TabIndex = 7;
			this.checkBox1.UseVisualStyleBackColor = false;
			this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(512, 12);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(92, 42);
			this.button3.TabIndex = 2;
			this.button3.Text = "전체합계";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(610, 12);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(172, 42);
			this.button4.TabIndex = 3;
			this.button4.Text = "선택한 내역의 합계";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.checkBox2.AutoSize = true;
			this.checkBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox2.Location = new System.Drawing.Point(149, 21);
			this.checkBox2.Name = "checkBox2";
			this.checkBox2.Size = new System.Drawing.Size(137, 25);
			this.checkBox2.TabIndex = 1;
			this.checkBox2.Text = "카드 입금 제외";
			this.checkBox2.UseVisualStyleBackColor = true;
			this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(970, 446);
			base.Controls.Add(this.checkBox2);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.checkBox1);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.comboBox1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.MinimizeBox = false;
			base.Name = "GibuNaeyong";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "기부내용";
			base.Deactivate += new System.EventHandler(this.GibuNaeyong_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GibuNaeyong_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.GibuNaeyong_FormClosed);
			base.Load += new System.EventHandler(this.GibuNaeyong_Load);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
