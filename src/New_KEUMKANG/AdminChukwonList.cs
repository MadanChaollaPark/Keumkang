using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class AdminChukwonList : FormClass
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		private string qry2 = "";

		private string where1 = "";

		private string where2 = "";

		private string where3 = "";

		private string where4 = "";

		private string column = "";

		private string orderby = "";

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

		private Panel panel3;

		private Label label13;

		private Label label12;

		private DateTimePicker dateTimePicker2;

		private Label label2;

		public AdminChukwonList()
		{
			InitializeComponent();
		}

		public AdminChukwonList(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private void ChukwonListFind1()
		{
			string text = textBox1.Text;
			if (text == "")
			{
				qry2 = "";
				qry2 = "select if(gubun = 1, '', '비') 구분, mcode 축원번호, daeju 이름, concat(juso, ' ', bunji) 주소, nalja 입력일, worker 작업자 from sindo1 where mcode != '' " + where3 + where4 + orderby;
			}
			else
			{
				if (textBox1.Text == "")
				{
					MessageBox.Show("검색어를 입력해주세요.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				qry2 = "";
				qry2 = "select if(gubun = 1, '', '비') 구분, mcode 축원번호, daeju 이름, concat(juso, ' ', bunji) 주소, nalja 입력일, worker 작업자 from sindo1 where mcode != '' " + where1 + text + where2 + where3 + where4 + orderby;
			}
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 12f);
			dataGridView1.Columns[0].HeaderText = "";
			dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[0].Width = 29;
			dataGridView1.Columns[1].Width = 110;
			dataGridView1.Columns[2].Width = 150;
			if (dataGridView1.RowCount <= 25)
			{
				dataGridView1.Columns[3].Width = 1040;
			}
			else
			{
				dataGridView1.Columns[3].Width = 1023;
			}
			dataGridView1.Columns[4].Width = 100;
			dataGridView1.Columns[5].Width = 120;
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

		private void AdminChukwonList_Load(object sender, EventArgs e)
		{
			comboBox1.SelectedIndex = 0;
			comboBox2.Items.Add("전체보기");
			comboBox2.Items.AddRange(dbc.GetKeumid());
			comboBox2.SelectedIndex = 0;
			comboBox3.SelectedIndex = 0;
			textBox1.Focus();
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
				where4 = string.Concat("and nalja between '", dateTimePicker1.Value, "' and '", dateTimePicker2.Value, "' ");
				break;
			}
			ChukwonListFind1();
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
				column = "daeju";
				where1 = "and " + column + " like '";
				where2 = "%' ";
				orderby = "order by daeju, mcode";
				break;
			case 1:
				column = "juso";
				where1 = "and " + column + " like '";
				where2 = "%' ";
				orderby = "order by juso, mcode";
				break;
			case 2:
				column = "cast(mid(mcode, 3, 6) as int)";
				where1 = "and " + column + " = '";
				where2 = "' ";
				orderby = "order by mcode, daeju";
				break;
			case 3:
				column = "phone1";
				where1 = "and " + column + " like '";
				where2 = "%' ";
				orderby = "order by phone1, mcode, daeju";
				break;
			case 4:
				column = "handphone";
				where1 = "and " + column + " like '";
				where2 = "%' ";
				orderby = "order by handphone, mcode, daeju";
				break;
			}
			ChukwonListFind1();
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
			ChukwonListFind1();
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (comboBox2.SelectedIndex == 0)
			{
				where3 = "";
			}
			else
			{
				where3 = "and worker = '" + comboBox2.Text + "' ";
			}
			ChukwonListFind1();
		}

		private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
		{
			where4 = string.Concat("and nalja between '", dateTimePicker1.Value, "' and '", dateTimePicker2.Value, "' ");
			ChukwonListFind1();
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
			Main.lblc120 = 0;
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

		private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
		{
			where4 = string.Concat("and nalja between '", dateTimePicker1.Value, "' and '", dateTimePicker2.Value, "' ");
			ChukwonListFind1();
		}

		private void AdminChukwonList_Shown(object sender, EventArgs e)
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
			this.panel3 = new System.Windows.Forms.Panel();
			this.label13 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
			this.label2 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.panel3.SuspendLayout();
			base.SuspendLayout();
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Location = new System.Drawing.Point(140, 47);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(773, 29);
			this.textBox1.TabIndex = 0;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(919, 33);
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
			this.button2.Location = new System.Drawing.Point(1358, 33);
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
			this.button3.Location = new System.Drawing.Point(1464, 33);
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
			this.dataGridView1.Location = new System.Drawing.Point(12, 92);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(1552, 626);
			this.dataGridView1.TabIndex = 4;
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[5] { "성명순", "주소순", "축원번호순", "전화번호순", "휴대전화순" });
			this.comboBox1.Location = new System.Drawing.Point(12, 47);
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
			this.label1.Text = "입력일 :";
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
			this.panel3.TabIndex = 13;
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
			this.dateTimePicker2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dateTimePicker2.CustomFormat = "yyyy년 MM월 dd일";
			this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker2.Location = new System.Drawing.Point(700, 12);
			this.dateTimePicker2.Name = "dateTimePicker2";
			this.dateTimePicker2.Size = new System.Drawing.Size(213, 29);
			this.dateTimePicker2.TabIndex = 12;
			this.dateTimePicker2.Visible = false;
			this.dateTimePicker2.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(646, 10);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(48, 25);
			this.label2.TabIndex = 11;
			this.label2.Text = "부터";
			this.label2.Visible = false;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1576, 743);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.dateTimePicker2);
			base.Controls.Add(this.panel3);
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
			base.Name = "AdminChukwonList";
			this.Text = "축원문 리스트";
			base.Load += new System.EventHandler(this.AdminChukwonList_Load);
			base.Shown += new System.EventHandler(this.AdminChukwonList_Shown);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
