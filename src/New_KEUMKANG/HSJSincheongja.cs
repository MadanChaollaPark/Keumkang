using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace New_KEUMKANG
{
	public class HSJSincheongja : PRT_Class
	{
		private HSJeobsu hsjeobsu = new HSJeobsu();

		private HSJeobsuM hsjeobsum = new HSJeobsuM();

		private DBControls dbc = new DBControls();

		public static string MCODE = "";

		public static string SNAME = "";

		public static string JUSO = "";

		public static string RCODE = "";

		public static string HP = "";

		private string qry2 = "";

		private string column = "";

		private string where1 = "";

		private string where2 = "";

		private string orderby = "";

		public static int formclsd1 = 1;

		private IContainer components;

		private ComboBox comboBox1;

		private TextBox textBox1;

		private Button button1;

		private DataGridView dataGridView1;

		private Button button2;

		private Button button3;

		private Button button4;

		public HSJSincheongja()
		{
			InitializeComponent();
		}

		public HSJSincheongja(HSJeobsu _hsjeobsu)
		{
			InitializeComponent();
			hsjeobsu = _hsjeobsu;
		}

		public HSJSincheongja(HSJeobsuM _hsjeobsum)
		{
			InitializeComponent();
			hsjeobsum = _hsjeobsum;
		}

		public void HSJSincheongja1(string mcode1)
		{
			comboBox1.SelectedIndex = 2;
			textBox1.Text = mcode1;
			button4.PerformClick();
		}

		private void HSJSincheongja_Load(object sender, EventArgs e)
		{
			formclsd1 = 1;
			if (HSJeobsu.frmChild1)
			{
				comboBox1.SelectedIndex = 0;
				textBox1.Select();
				textBox1.Text = "";
			}
			else if (HSJeobsuM.frmChild1)
			{
				comboBox1.SelectedIndex = 0;
				textBox1.Select();
				textBox1.Text = "";
			}
		}

		private void HSJSincheongja_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (HSJeobsu.frmChild1)
			{
				HSJeobsu.frmChild1 = false;
			}
			else if (HSJeobsuM.frmChild1)
			{
				HSJeobsuM.frmChild1 = false;
				HSJeobsuM.formclsd1 = 1;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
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
				MessageBox.Show("검색어를 입력해주세요.", "검색어입력", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
				return;
			}
			if (HSList.HNUM == "")
			{
				formclsd1 = 2;
				MessageBox.Show("행사를 먼저 선택해주세요.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
				button2.PerformClick();
				hsjeobsu.HSJ3();
				return;
			}
			qry2 = "";
			qry2 = "select sin1.mcode 축원번호, sin2.ox 대주, sin2.irum 이름, if(hs.hcode is null, 'X', 'O') 가입여부, if(sin1.ddd = '', sin1.phone1, concat(sin1.ddd, '-', sin1.phone1)) 전화번호, sin2.handphone 휴대전화, concat(sin1.juso, ' ', sin1.bunji) 주소, sin2.rcode from sindo2 sin2 left outer join (select * from haengsa where hnum = " + HSList.HNUM + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + where1 + "'" + text + where2 + orderby;
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[1].HeaderText = "";
			dataGridView1.Columns[3].HeaderText = "";
			dataGridView1.Columns[7].Visible = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[0].Width = 110;
			dataGridView1.Columns[1].Width = 20;
			dataGridView1.Columns[2].Width = 120;
			dataGridView1.Columns[3].Width = 23;
			dataGridView1.Columns[4].Width = 125;
			dataGridView1.Columns[5].Width = 125;
			if (dataGridView1.RowCount <= 21)
			{
				dataGridView1.Columns[6].Width = 420;
			}
			else
			{
				dataGridView1.Columns[6].Width = 403;
			}
			if (dataGridView1.RowCount > 0)
			{
				dataGridView1.Rows[0].Selected = true;
				dataGridView1.Select();
			}
			if (dataGridView1.RowCount == 0)
			{
				formclsd1 = 2;
				MessageBox.Show("검색된 자료가 없습니다.", "자료없음", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
				dataGridView1.DataSource = "";
			}
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				column = "sin2.irum";
				where1 = "where " + column + " like ";
				where2 = "%' ";
				orderby = "order by sin2.irum, sin1.mcode, sin2.fno";
				break;
			case 1:
				column = "sin2.handphone";
				where1 = "where " + column + " like ";
				where2 = "%' ";
				orderby = "order by sin2.handphone, sin1.mcode, sin2.fno";
				break;
			case 2:
				column = "cast(mid(sin1.mcode, 3, 6) as int)";
				where1 = "where sin2.ox = '.' and " + column + " = ";
				where2 = "' ";
				orderby = "order by sin1.mcode, sin2.fno";
				break;
			case 3:
				column = "sin1.phone1";
				where1 = "where " + column + " like ";
				where2 = "%' ";
				orderby = "order by sin1.phone1, sin1.mcode, sin2.fno";
				break;
			case 4:
				column = "sin1.juso";
				where1 = "where " + column + " like ";
				where2 = "%' ";
				orderby = "order by sin1.juso, sin1.mcode, sin2.fno";
				break;
			}
			textBox1.Text = "";
			textBox1.Select();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (dataGridView1.RowCount > 0)
			{
				MCODE = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				SNAME = dataGridView1.CurrentRow.Cells[2].FormattedValue.ToString();
				JUSO = dataGridView1.CurrentRow.Cells[6].FormattedValue.ToString();
				RCODE = dataGridView1.CurrentRow.Cells[7].FormattedValue.ToString();
				if (HSJeobsu.frmChild1)
				{
					hsjeobsu.HSJ1();
					hsjeobsu.HSJ2();
					button2.PerformClick();
				}
				else if (HSJeobsuM.frmChild1)
				{
					hsjeobsum.HSJ1();
					hsjeobsum.HSJ2();
					button2.PerformClick();
				}
			}
		}

		private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
		{
			if (dataGridView1.RowCount > 0 && e.KeyCode == Keys.Return)
			{
				MCODE = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				SNAME = dataGridView1.CurrentRow.Cells[2].FormattedValue.ToString();
				JUSO = dataGridView1.CurrentRow.Cells[6].FormattedValue.ToString();
				RCODE = dataGridView1.CurrentRow.Cells[7].FormattedValue.ToString();
				if (HSJeobsu.frmChild1)
				{
					hsjeobsu.HSJ1();
					hsjeobsu.HSJ2();
					button2.PerformClick();
				}
				else if (HSJeobsuM.frmChild1)
				{
					hsjeobsum.HSJ1();
					hsjeobsum.HSJ2();
					button2.PerformClick();
				}
			}
		}

		private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			button1.PerformClick();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			string text = textBox1.Text;
			if (text == "")
			{
				formclsd1 = 2;
				MessageBox.Show("검색어를 입력해주세요.", "검색어입력", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
				return;
			}
			if (HSList.HNUM == "")
			{
				formclsd1 = 2;
				MessageBox.Show("행사를 먼저 선택해주세요.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
				button2.PerformClick();
				hsjeobsu.HSJ3();
				return;
			}
			if (comboBox1.SelectedIndex == 2 && Strings.Len(Strings.Trim(text)) == 11)
			{
				column = "sin1.mcode";
				where1 = "where " + column + " = ";
				where2 = "' ";
				orderby = "order by sin1.mcode, sin2.fno";
			}
			qry2 = "";
			qry2 = "select sin1.mcode 축원번호, sin2.ox 대주, sin2.irum 이름, if(hs.hcode is null, 'X', 'O') 가입여부, if(sin1.ddd = '', sin1.phone1, concat(sin1.ddd, '-', sin1.phone1)) 전화번호, sin2.handphone 휴대전화, concat(sin1.juso, ' ', sin1.bunji) 주소, sin2.rcode from sindo2 sin2 left outer join (select * from haengsa where hnum = " + HSList.HNUM + ") hs on sin2.rcode = hs.rcode join sindo1 sin1 on sin1.mcode = sin2.mcode " + where1 + "'" + text + where2 + orderby;
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.Columns[1].HeaderText = "";
			dataGridView1.Columns[3].HeaderText = "";
			dataGridView1.Columns[7].Visible = false;
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[0].Width = 110;
			dataGridView1.Columns[1].Width = 20;
			dataGridView1.Columns[2].Width = 120;
			dataGridView1.Columns[3].Width = 23;
			dataGridView1.Columns[4].Width = 125;
			dataGridView1.Columns[5].Width = 125;
			if (dataGridView1.RowCount <= 21)
			{
				dataGridView1.Columns[6].Width = 420;
			}
			else
			{
				dataGridView1.Columns[6].Width = 403;
			}
			if (dataGridView1.RowCount > 0)
			{
				dataGridView1.Rows[0].Selected = true;
				dataGridView1.Select();
			}
			if (dataGridView1.RowCount == 0)
			{
				formclsd1 = 2;
				MessageBox.Show("검색된 자료가 없습니다.", "자료없음", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
				dataGridView1.DataSource = "";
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

		private void HSJSincheongja_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
		}

		private void HSJSincheongja_Deactivate(object sender, EventArgs e)
		{
		}

		private void button3_Click(object sender, EventArgs e)
		{
			formclsd1 = 2;
			Chukwonmun1 chukwonmun = new Chukwonmun1();
			if (Main.lblc106 == 0)
			{
				chukwonmun.TopLevel = true;
				chukwonmun.Owner = Application.OpenForms["Main"];
				chukwonmun.ShowInTaskbar = false;
				Main.lblc106 = 1;
				Chukwonmun1.IUGUBUN = 1;
				chukwonmun.Show();
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Chukwonmun1")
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.HSJSincheongja));
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 13f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[5] { "성명순", "휴대전화순", "축원번호순", "전화번호순", "주소순" });
			this.comboBox1.Location = new System.Drawing.Point(12, 22);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(121, 31);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Font = new System.Drawing.Font("맑은 고딕", 13f);
			this.textBox1.Location = new System.Drawing.Point(139, 22);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(200, 31);
			this.textBox1.TabIndex = 1;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(752, 12);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 45);
			this.button1.TabIndex = 3;
			this.button1.Text = "선 택";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(12, 73);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(946, 565);
			this.dataGridView1.TabIndex = 2;
			this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			this.dataGridView1.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellMouseEnter);
			this.dataGridView1.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellMouseLeave);
			this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(858, 12);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 45);
			this.button2.TabIndex = 4;
			this.button2.Text = "종 료";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(646, 12);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 45);
			this.button3.TabIndex = 5;
			this.button3.Text = "신규축원";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(345, 15);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(100, 45);
			this.button4.TabIndex = 6;
			this.button4.Text = "검 색";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(970, 650);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.comboBox1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.MinimizeBox = false;
			base.Name = "HSJSincheongja";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "신청자검색";
			base.Deactivate += new System.EventHandler(this.HSJSincheongja_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.HSJSincheongja_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.HSJSincheongja_FormClosed);
			base.Load += new System.EventHandler(this.HSJSincheongja_Load);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
