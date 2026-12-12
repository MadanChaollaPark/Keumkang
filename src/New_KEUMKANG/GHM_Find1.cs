using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace New_KEUMKANG
{
	public class GHM_Find1 : Form
	{
		private DBControls dbc = new DBControls();

		private string qry2 = "";

		private int FormStart;

		private int ghm_gubun1;

		private int suji1 = 1;

		private string ghm1 = "";

		public static string sele_ghm1 = "";

		private string g_ghm1 = "";

		private string h_ghm1 = "";

		private string m_ghm1 = "";

		private IContainer components;

		private ComboBox comboBox1;

		private DataGridView dataGridView1;

		private Button button1;

		private Button button2;

		public GHM_Find1(string GHM1)
		{
			InitializeComponent();
			if (Accountcode.dgvck == 0 || Accountcode.dgvck == 1)
			{
				ghm_gubun1 = 1;
			}
			else if (Accountcode.dgvck == 2)
			{
				ghm_gubun1 = 2;
			}
			else if (Accountcode.dgvck == 3)
			{
				ghm_gubun1 = 3;
			}
			ghm1 = GHM1;
		}

		private void GHM_Find1_Load(object sender, EventArgs e)
		{
			comboBox1.SelectedIndex = 0;
			if (ghm_gubun1 == 1)
			{
				qry2 = "SELECT ghm, IF(suji = 1, '수입', '지출') 구분, gcd '계정명(관)' FROM sujicd WHERE suji = " + suji1 + " AND MID(ghm, 4, LENGTH(ghm)) = '0000000' AND LEFT(ghm, 3) NOT IN ('192', '198', '199') ORDER BY suji, ghm";
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[0].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.RowTemplate.Height = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				foreach (DataGridViewColumn column in dataGridView1.Columns)
				{
					column.SortMode = DataGridViewColumnSortMode.NotSortable;
				}
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].Width = 44;
				dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
			else if (ghm_gubun1 == 2)
			{
				qry2 = "SELECT ghm, IF(suji = 1, '수입', '지출') 구분, gcd '계정명(관)', hcd '계정명(항)' FROM sujicd WHERE suji = " + suji1 + " AND (MID(ghm, 4, LENGTH(ghm)) = '0000000' OR MID(ghm, 6, LENGTH(ghm)) = '00000') AND LEFT(ghm, 3) NOT IN ('192', '198', '199') ORDER BY suji, ghm";
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[0].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.RowTemplate.Height = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				foreach (DataGridViewColumn column2 in dataGridView1.Columns)
				{
					column2.SortMode = DataGridViewColumnSortMode.NotSortable;
				}
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].Width = 44;
				dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dataGridView1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
			else if (ghm_gubun1 == 3)
			{
				qry2 = "SELECT ghm, IF(suji = 1, '수입', '지출') 구분, gcd '계정명(관)', hcd '계정명(항)', mcd '계정명(목)' FROM sujicd WHERE suji = " + suji1 + " AND LEFT(ghm, 3) NOT IN ('192', '198', '199') ORDER BY suji, ghm";
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[0].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.RowTemplate.Height = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				foreach (DataGridViewColumn column3 in dataGridView1.Columns)
				{
					column3.SortMode = DataGridViewColumnSortMode.NotSortable;
				}
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].Width = 44;
				dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dataGridView1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dataGridView1.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
			FormStart = 1;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			sele_ghm1 = dataGridView1.CurrentRow.Cells[0].FormattedValue.ToString();
			if (ghm_gubun1 == 1)
			{
				if (ghm1 == sele_ghm1)
				{
					sele_ghm1 = "";
				}
			}
			else if (ghm_gubun1 == 2)
			{
				if (Strings.Mid(sele_ghm1, 4, Strings.Len(sele_ghm1)) == "0000000" && Strings.Left(ghm1, 3) == Strings.Left(sele_ghm1, 3))
				{
					sele_ghm1 = "";
				}
				else if (Strings.Mid(sele_ghm1, 6, Strings.Len(sele_ghm1)) == "00000" && ghm1 == sele_ghm1)
				{
					sele_ghm1 = "";
				}
			}
			else if (ghm_gubun1 == 3)
			{
				if (Strings.Mid(sele_ghm1, 4, Strings.Len(sele_ghm1)) == "0000000")
				{
					sele_ghm1 = "";
				}
				else if (Strings.Mid(sele_ghm1, 6, Strings.Len(sele_ghm1)) == "00000" && Strings.Left(ghm1, 5) == Strings.Left(sele_ghm1, 5))
				{
					sele_ghm1 = "";
				}
				else if (ghm1 == sele_ghm1)
				{
					sele_ghm1 = "";
				}
			}
			button2.PerformClick();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
		{
			if (FormStart == 0)
			{
				return;
			}
			if (comboBox1.SelectedIndex == 0)
			{
				suji1 = 1;
			}
			else
			{
				suji1 = 2;
			}
			if (ghm_gubun1 == 1)
			{
				qry2 = "SELECT ghm, IF(suji = 1, '수입', '지출') 구분, gcd '계정명(관)' FROM sujicd WHERE suji = " + suji1 + " AND MID(ghm, 4, LENGTH(ghm)) = '0000000' ORDER BY suji, ghm";
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[0].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.RowTemplate.Height = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				foreach (DataGridViewColumn column in dataGridView1.Columns)
				{
					column.SortMode = DataGridViewColumnSortMode.NotSortable;
				}
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].Width = 44;
				dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
			else if (ghm_gubun1 == 2)
			{
				qry2 = "SELECT ghm, IF(suji = 1, '수입', '지출') 구분, gcd '계정명(관)', hcd '계정명(항)' FROM sujicd WHERE suji = " + suji1 + " AND (MID(ghm, 4, LENGTH(ghm)) = '0000000' OR MID(ghm, 6, LENGTH(ghm)) = '00000') ORDER BY suji, ghm";
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[0].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.RowTemplate.Height = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				foreach (DataGridViewColumn column2 in dataGridView1.Columns)
				{
					column2.SortMode = DataGridViewColumnSortMode.NotSortable;
				}
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].Width = 44;
				dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dataGridView1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
			else if (ghm_gubun1 == 3)
			{
				qry2 = "SELECT ghm, IF(suji = 1, '수입', '지출') 구분, gcd '계정명(관)', hcd '계정명(항)', mcd '계정명(목)' FROM sujicd WHERE suji = " + suji1 + " ORDER BY suji, ghm";
				dataGridView1.DataSource = "";
				dataGridView1.DataSource = dbc.GetDataAll(qry2);
				dataGridView1.Columns[0].Visible = false;
				dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
				dataGridView1.ColumnHeadersHeight = 30;
				dataGridView1.RowTemplate.Height = 30;
				dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
				dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
				dataGridView1.DefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 10f);
				foreach (DataGridViewColumn column3 in dataGridView1.Columns)
				{
					column3.SortMode = DataGridViewColumnSortMode.NotSortable;
				}
				dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
				dataGridView1.Columns[1].Width = 44;
				dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dataGridView1.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dataGridView1.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
			if (dataGridView1.RowCount > 0)
			{
				dataGridView1.Rows[0].Cells[1].Selected = true;
			}
		}

		private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (dataGridView1.RowCount != 0 && e.RowIndex >= 0)
			{
				button1.PerformClick();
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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.GHM_Find1));
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[2] { "수입", "지출" });
			this.comboBox1.Location = new System.Drawing.Point(10, 10);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(121, 25);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.TabStop = false;
			this.comboBox1.SelectionChangeCommitted += new System.EventHandler(this.comboBox1_SelectionChangeCommitted);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			dataGridViewCellStyle.BackColor = System.Drawing.Color.WhiteSmoke;
			this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("맑은 고딕", 10f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dataGridView1.ColumnHeadersHeight = 35;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(10, 46);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 30;
			this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dataGridView1.Size = new System.Drawing.Size(922, 332);
			this.dataGridView1.TabIndex = 1;
			this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(766, 389);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 35);
			this.button1.TabIndex = 2;
			this.button1.Text = "선 택";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(852, 389);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 35);
			this.button2.TabIndex = 3;
			this.button2.Text = "닫 기";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(942, 434);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.comboBox1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "GHM_Find1";
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "계정찾기";
			base.Load += new System.EventHandler(this.GHM_Find1_Load);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
		}
	}
}
