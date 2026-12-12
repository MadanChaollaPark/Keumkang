using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class Php_Let1 : PRT_Class
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		private MySqlDataReader dr;

		public static bool frmPhpChild1;

		private string qry2 = "";

		private string qry3 = "";

		private string let_no = "";

		private string dm_title = "";

		private string dm_ism = "";

		private string letter = "";

		private string nai = "";

		private string end = "";

		private string iu = "1";

		private IContainer components;

		private Panel panel2;

		private Label label1;

		private TextBox textBox1;

		private Panel panel3;

		private Label label2;

		private TextBox textBox2;

		private Label label3;

		private Panel panel1;

		private TextBox textBox3;

		private Button button6;

		private Button button5;

		private Button button4;

		private Button button3;

		private Button button2;

		private Button button1;

		public DataGridView dataGridView1;

		private TextBox textBox5;

		private TextBox textBox4;

		private Label label5;

		private Label label4;

		public Php_Let1()
		{
			InitializeComponent();
		}

		private void DGVLoad1()
		{
			dataGridView1.DataSource = "";
			qry2 = "";
			qry2 = "select let_no, dm_title, nai, end from php_let";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[0].Width = 50;
			dataGridView1.Columns[1].Width = 185;
			dataGridView1.Columns[2].Width = 50;
			dataGridView1.Columns[3].Width = 50;
			dataGridView1.Columns[0].HeaderText = "순서";
			dataGridView1.Columns[1].HeaderText = "편지이름";
			dataGridView1.Columns[2].HeaderText = "나이";
			dataGridView1.Columns[3].HeaderText = "";
			dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			if (dataGridView1.RowCount > 0)
			{
				dataGridView1.Rows[0].Cells[1].Selected = true;
				let_no = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				qry2 = "";
				qry2 = ("select dm_title, dm_ism, letter, nai from php_let where let_no = " + let_no) ?? "";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					textBox1.Text = dr[0].ToString();
					textBox2.Text = dr[1].ToString();
					textBox3.Text = dr[2].ToString();
					textBox4.Text = dr[3].ToString();
					textBox5.Text = let_no;
				}
				dr.Close();
			}
		}

		private void Php_Let1_Load(object sender, EventArgs e)
		{
			DGVLoad1();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			try
			{
				let_no = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
				qry2 = "";
				qry2 = ("select dm_title, dm_ism, letter, nai from php_let where let_no = " + let_no) ?? "";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					textBox1.Text = dr[0].ToString();
					textBox2.Text = dr[1].ToString();
					textBox3.Text = dr[2].ToString();
					textBox4.Text = dr[3].ToString();
					textBox5.Text = let_no;
				}
				dr.Close();
			}
			catch (Exception)
			{
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			iu = "2";
			if (iu == "2")
			{
				qry2 = "";
				qry2 = "insert into php_let (dm_title, dm_ism, letter, nai, end) values ('','','','','까지')";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE php_let SET let_no = @COUNT:= @COUNT + 1";
				dbc.DataUpdate2(qry2, qry3);
				DGVLoad1();
				qry2 = "";
				qry2 = "select max(let_no) from php_let";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					let_no = dr[0].ToString();
				}
				dr.Close();
				if (dataGridView1.RowCount > 0)
				{
					dataGridView1.Rows[Convert.ToInt32(let_no) - 1].Cells[1].Selected = true;
				}
				textBox1.Text = "";
				textBox2.Text = "";
				textBox3.Text = "";
				textBox4.Text = "";
				textBox1.Select();
				iu = "1";
			}
		}

		private void button4_Click(object sender, EventArgs e)
		{
			qry2 = "";
			qry2 = ("delete from php_let where let_no = " + let_no) ?? "";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "SET @COUNT = 0";
			qry3 = "";
			qry3 = "UPDATE php_let SET let_no = @COUNT:= @COUNT + 1";
			dbc.DataUpdate2(qry2, qry3);
			DGVLoad1();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			dm_title = textBox1.Text;
			dm_ism = textBox2.Text;
			letter = textBox3.Text;
			nai = textBox4.Text;
			if (iu == "2")
			{
				qry2 = "";
				qry2 = "insert into php_let (dm_title, dm_ism, letter, nai) values ('" + dm_title + "', '" + dm_ism + "', '" + letter + "', '" + nai + "')";
				dbc.DataUpdate(qry2);
				iu = "1";
			}
			else
			{
				qry2 = "";
				qry2 = ("update php_let set dm_title = '" + dm_title + "', dm_ism = '" + dm_ism + "', letter = '" + letter + "', nai = '" + nai + "' where let_no = " + let_no) ?? "";
				dbc.DataUpdate(qry2);
			}
			qry2 = "";
			qry2 = "SET @COUNT = 0";
			qry3 = "";
			qry3 = "UPDATE php_let SET let_no = @COUNT:= @COUNT + 1";
			dbc.DataUpdate2(qry2, qry3);
			DGVLoad1();
		}

		private void Php_Let1_FormClosing(object sender, FormClosingEventArgs e)
		{
			frmPhpChild1 = false;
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
			this.panel2 = new System.Windows.Forms.Panel();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.panel3 = new System.Windows.Forms.Panel();
			this.label2 = new System.Windows.Forms.Label();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.button6 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.panel2.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.panel2.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.textBox5);
			this.panel2.Controls.Add(this.textBox4);
			this.panel2.Controls.Add(this.label5);
			this.panel2.Controls.Add(this.label4);
			this.panel2.Controls.Add(this.label1);
			this.panel2.Controls.Add(this.textBox1);
			this.panel2.Location = new System.Drawing.Point(-1, -1);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(1216, 43);
			this.panel2.TabIndex = 9;
			this.textBox5.Enabled = false;
			this.textBox5.Location = new System.Drawing.Point(808, 8);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(100, 25);
			this.textBox5.TabIndex = 14;
			this.textBox4.Location = new System.Drawing.Point(614, 8);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(100, 25);
			this.textBox4.TabIndex = 13;
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 14.25f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(740, 7);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(57, 25);
			this.label5.TabIndex = 12;
			this.label5.Text = "순 서";
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 14.25f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(535, 7);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(64, 25);
			this.label4.TabIndex = 11;
			this.label4.Text = "나  이";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 14.25f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(10, 7);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(64, 25);
			this.label1.TabIndex = 7;
			this.label1.Text = "제  목";
			this.textBox1.Location = new System.Drawing.Point(109, 8);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(400, 25);
			this.textBox1.TabIndex = 10;
			this.panel3.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.label2);
			this.panel3.Controls.Add(this.textBox2);
			this.panel3.Controls.Add(this.label3);
			this.panel3.Location = new System.Drawing.Point(356, 108);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(1216, 43);
			this.panel3.TabIndex = 22;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(10, 7);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(64, 21);
			this.label2.TabIndex = 8;
			this.label2.Text = "홍 길동";
			this.textBox2.Location = new System.Drawing.Point(109, 8);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(380, 25);
			this.textBox2.TabIndex = 11;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label3.Location = new System.Drawing.Point(495, 9);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(316, 21);
			this.label3.TabIndex = 9;
			this.label3.Text = "(받는 사람 이름 뒤에 쓰이는 인사말, 존칭)";
			this.panel1.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.panel2);
			this.panel1.Controls.Add(this.textBox3);
			this.panel1.Location = new System.Drawing.Point(356, 66);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1216, 703);
			this.panel1.TabIndex = 29;
			this.textBox3.Location = new System.Drawing.Point(10, 95);
			this.textBox3.Multiline = true;
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(1194, 592);
			this.textBox3.TabIndex = 12;
			this.button6.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.FlatAppearance.BorderSize = 0;
			this.button6.Font = new System.Drawing.Font("굴림", 10f);
			this.button6.ForeColor = System.Drawing.Color.Black;
			this.button6.Location = new System.Drawing.Point(1487, 775);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(80, 36);
			this.button6.TabIndex = 28;
			this.button6.Text = "종 료";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.FlatAppearance.BorderSize = 0;
			this.button5.Font = new System.Drawing.Font("굴림", 10f);
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(1401, 775);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(80, 36);
			this.button5.TabIndex = 27;
			this.button5.Text = "새글작성";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.FlatAppearance.BorderSize = 0;
			this.button4.Font = new System.Drawing.Font("굴림", 10f);
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(1315, 775);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(80, 36);
			this.button4.TabIndex = 26;
			this.button4.Text = "삭 제";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.FlatAppearance.BorderSize = 0;
			this.button3.Font = new System.Drawing.Font("굴림", 10f);
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(1229, 775);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(80, 36);
			this.button3.TabIndex = 25;
			this.button3.Text = "저 장";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.FlatAppearance.BorderSize = 0;
			this.button2.Font = new System.Drawing.Font("굴림", 10f);
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(1103, 775);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 36);
			this.button2.TabIndex = 24;
			this.button2.Text = "견본인쇄";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Visible = false;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderSize = 0;
			this.button1.Font = new System.Drawing.Font("굴림", 10f);
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(1012, 775);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 36);
			this.button1.TabIndex = 23;
			this.button1.Text = "견본보기";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Visible = false;
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(12, 66);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(338, 703);
			this.dataGridView1.TabIndex = 21;
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1584, 822);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.button6);
			base.Controls.Add(this.button5);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.dataGridView1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.Name = "Php_Let1";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Php_Let1_FormClosing);
			base.Load += new System.EventHandler(this.Php_Let1_Load);
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
		}
	}
}
