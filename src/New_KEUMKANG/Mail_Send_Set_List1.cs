using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class Mail_Send_Set_List1 : Form
	{
		private DBControls dbc = new DBControls();

		private string qry2 = "";

		private int First_Rowindex1;

		private int Current_Rowindex1;

		private int Last_Rowindex1;

		private int New_Rowindex1;

		private IContainer components;

		private Label label1;

		private Panel panel1;

		private Button button3;

		private Button button2;

		private Button button1;

		private DataGridView dataGridView1;

		public Mail_Send_Set_List1()
		{
			InitializeComponent();
		}

		private void Mail_Send_Set_List1_1()
		{
			qry2 = "SELECT (@RowNum := @RowNum + 1) 행번호, A1.* FROM (SELECT num, name 리스트명 FROM mail_send_set_list1 ORDER BY num) A1, (SELECT @RowNum := 0) B1";
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			foreach (DataGridViewColumn column in dataGridView1.Columns)
			{
				column.SortMode = DataGridViewColumnSortMode.NotSortable;
			}
			dataGridView1.Columns[1].Visible = false;
			dataGridView1.Columns[0].HeaderText = "";
			dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[0].Width = 50;
			dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		}

		private void DataGridView_Load(DataGridView dgv, int ud, string num1)
		{
			int index = 1;
			switch (ud)
			{
			case 1:
			{
				foreach (DataGridViewRow item in (IEnumerable)dgv.Rows)
				{
					string text = item.Cells[index].FormattedValue.ToString();
					if (num1 == text)
					{
						dgv.FirstDisplayedScrollingRowIndex = First_Rowindex1;
						item.Cells[0].Selected = true;
						break;
					}
				}
				break;
			}
			case 2:
				if (dgv.RowCount > 0)
				{
					if (Current_Rowindex1 == Last_Rowindex1)
					{
						New_Rowindex1 = dgv.RowCount - 1;
						dgv.FirstDisplayedScrollingRowIndex = First_Rowindex1;
						dgv.Rows[New_Rowindex1].Cells[0].Selected = true;
					}
					else
					{
						New_Rowindex1 = Current_Rowindex1;
						dgv.FirstDisplayedScrollingRowIndex = First_Rowindex1;
						dgv.Rows[New_Rowindex1].Cells[0].Selected = true;
					}
				}
				break;
			}
		}

		private void Mail_Send_Set_List1_Load(object sender, EventArgs e)
		{
			qry2 = "SELECT (@RowNum := @RowNum + 1) 행번호, A1.* FROM (SELECT num, name 리스트명 FROM mail_send_set_list1 ORDER BY num) A1, (SELECT @RowNum := 0) B1";
			dataGridView1.DataSource = "";
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			foreach (DataGridViewColumn column in dataGridView1.Columns)
			{
				column.SortMode = DataGridViewColumnSortMode.NotSortable;
			}
			dataGridView1.Columns[1].Visible = false;
			dataGridView1.Columns[0].HeaderText = "";
			dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridView1.Columns[0].Width = 50;
			dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (dataGridView1.RowCount != 0)
			{
				Post1.mail_send_set_list1_num1 = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				Post1.mail_send_set_list1_name1 = dataGridView1.CurrentRow.Cells[2].FormattedValue.ToString();
				button3.PerformClick();
				DialogResult = DialogResult.OK;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (dataGridView1.RowCount != 0 && MessageBox.Show("선택하신 우편발송 리스트를 삭제하시겠습니까?", "금강장사3.0", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				string text = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				qry2 = "DELETE FROM mail_send_set_list1 WHERE num = " + text + ";SET @MaxNum = (SELECT IF(MAX(num) IS NULL, 1, (MAX(num) + 1)) MaxNum FROM mail_send_set_list1);SET @Query = CONCAT('ALTER TABLE mail_send_set_list1 AUTO_INCREMENT = ', @MaxNum);PREPARE st FROM @Query;EXECUTE st;DELETE FROM mail_send_list1 WHERE mail_send_set_list1_num = " + text + ";SET @MaxNum = (SELECT IF(MAX(num) IS NULL, 1, (MAX(num) + 1)) MaxNum FROM mail_send_list1);SET @Query = CONCAT('ALTER TABLE mail_send_list1 AUTO_INCREMENT = ', @MaxNum);PREPARE st FROM @Query;EXECUTE st";
				dbc.DataUpdate(qry2);
				First_Rowindex1 = dataGridView1.FirstDisplayedScrollingRowIndex;
				Current_Rowindex1 = dataGridView1.CurrentRow.Index;
				Last_Rowindex1 = dataGridView1.RowCount - 1;
				Mail_Send_Set_List1_1();
				DataGridView_Load(dataGridView1, 2, "");
				MessageBox.Show("삭제되었습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (dataGridView1.RowCount != 0 && e.RowIndex >= 0 && e.Button == MouseButtons.Left)
			{
				button1.PerformClick();
			}
		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{
			Panel panel = (Panel)sender;
			ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle, Color.Gray, 2, ButtonBorderStyle.Solid, Color.Gray, 2, ButtonBorderStyle.Solid, Color.Gray, 2, ButtonBorderStyle.Solid, Color.Gray, 2, ButtonBorderStyle.Solid);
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.Mail_Send_Set_List1));
			this.label1 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(18, 2);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(152, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "우편발송 리스트";
			this.panel1.Controls.Add(this.button3);
			this.panel1.Controls.Add(this.button2);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Controls.Add(this.dataGridView1);
			this.panel1.Location = new System.Drawing.Point(10, 14);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(402, 357);
			this.panel1.TabIndex = 1;
			this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.Location = new System.Drawing.Point(301, 314);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(80, 33);
			this.button3.TabIndex = 3;
			this.button3.Text = "닫기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Location = new System.Drawing.Point(215, 314);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 33);
			this.button2.TabIndex = 2;
			this.button2.Text = "삭제";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.Location = new System.Drawing.Point(129, 314);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 33);
			this.button1.TabIndex = 1;
			this.button1.Text = "불러오기";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			dataGridViewCellStyle.BackColor = System.Drawing.Color.WhiteSmoke;
			this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(248, 255, 255);
			dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
			dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
			dataGridViewCellStyle2.Font = new System.Drawing.Font("맑은 고딕", 10f);
			dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dataGridView1.ColumnHeadersHeight = 30;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(21, 21);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 25;
			this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dataGridView1.Size = new System.Drawing.Size(360, 282);
			this.dataGridView1.TabIndex = 0;
			this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(422, 381);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Mail_Send_Set_List1";
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			base.Load += new System.EventHandler(this.Mail_Send_Set_List1_Load);
			this.panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
