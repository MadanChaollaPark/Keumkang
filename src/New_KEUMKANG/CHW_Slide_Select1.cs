using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class CHW_Slide_Select1 : Form
	{
		private DBControls dbc = new DBControls();

		private MySqlDataReader dr;

		private string qry2 = "";

		private int sv1;

		private int sv2;

		private int sv3;

		private int sv4;

		private int gubun1;

		private int hnum1;

		private int select_form1;

		private int monitorIndex1;

		private int dongchamja1;

		private int slidingtime1;

		private IContainer components;

		private Label label1;

		private ComboBox comboBox1;

		private Label label2;

		private ComboBox comboBox2;

		private Button button1;

		private Button button2;

		private CheckBox checkBox1;

		private Label label3;

		private NumericUpDown numericUpDown1;

		public CHW_Slide_Select1(int GUBUN1, int HNUM1)
		{
			InitializeComponent();
			gubun1 = GUBUN1;
			hnum1 = HNUM1;
			qry2 = "SELECT * FROM chw_slide_set";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				sv1 = Convert.ToInt32(dr[0].ToString());
				sv2 = Convert.ToInt32(dr[1].ToString());
				sv3 = Convert.ToInt32(dr[2].ToString());
				sv4 = Convert.ToInt32(dr[3].ToString());
			}
			dr.Close();
			comboBox1.SelectedIndex = sv1;
			Screen[] allScreens = Screen.AllScreens;
			for (int i = 0; i < allScreens.Length; i++)
			{
				comboBox2.Items.Add(i + 1 + "번째 모니터");
			}
			try
			{
				comboBox2.SelectedIndex = sv2;
			}
			catch
			{
				comboBox2.SelectedIndex = 0;
			}
			if (gubun1 == 1)
			{
				checkBox1.Visible = true;
			}
			else
			{
				checkBox1.Visible = false;
			}
			if (sv3 == 1)
			{
				checkBox1.Checked = true;
			}
			else
			{
				checkBox1.Checked = false;
			}
			if (sv4 > 0)
			{
				numericUpDown1.Value = sv4;
			}
			else
			{
				numericUpDown1.Value = 1m;
			}
		}

		private void control_KeyPress_OnlyNum(object sender, KeyPressEventArgs e)
		{
			if (Control.ModifierKeys != Keys.Control && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		private void CHW_Slide_Select1_FormClosing(object sender, FormClosingEventArgs e)
		{
			sv1 = comboBox1.SelectedIndex;
			sv2 = comboBox2.SelectedIndex;
			if (checkBox1.Checked)
			{
				sv3 = 1;
			}
			else
			{
				sv3 = 0;
			}
			sv4 = Convert.ToInt32(numericUpDown1.Value);
			qry2 = ("UPDATE chw_slide_set SET sv1 = " + sv1 + ", sv2 = " + sv2 + ", sv3 = " + sv3 + ", sv4 = " + sv4) ?? "";
			dbc.DataUpdate(qry2);
		}

		private void button1_Click(object sender, EventArgs e)
		{
			select_form1 = comboBox1.SelectedIndex;
			monitorIndex1 = comboBox2.SelectedIndex;
			if (checkBox1.Checked)
			{
				dongchamja1 = 1;
			}
			else
			{
				dongchamja1 = 0;
			}
			slidingtime1 = Convert.ToInt32(numericUpDown1.Value);
			int num = 0;
			if (select_form1 == 0)
			{
				foreach (Form openForm in Application.OpenForms)
				{
					if (openForm.Name == "CHW_Slide1")
					{
						num = 1;
						openForm.Activate();
						return;
					}
				}
				if (num == 0)
				{
					new CHW_Slide1(gubun1, hnum1, monitorIndex1, dongchamja1, slidingtime1).Show();
					Close();
				}
			}
			else if (select_form1 == 1)
			{
				foreach (Form openForm2 in Application.OpenForms)
				{
					if (openForm2.Name == "CHW_Slide2")
					{
						num = 1;
						openForm2.Activate();
						return;
					}
				}
				if (num == 0)
				{
					new CHW_Slide2(gubun1, hnum1, monitorIndex1, dongchamja1, slidingtime1).Show();
					Close();
				}
			}
			else
			{
				_ = select_form1;
				_ = 2;
			}
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.CHW_Slide_Select1));
			this.label1 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.checkBox1 = new System.Windows.Forms.CheckBox();
			this.label3 = new System.Windows.Forms.Label();
			this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label1.Location = new System.Drawing.Point(12, 16);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(74, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "양식선택";
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[2] { "생축", "망축" });
			this.comboBox1.Location = new System.Drawing.Point(130, 12);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(130, 29);
			this.comboBox1.TabIndex = 1;
			this.comboBox1.TabStop = false;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label2.Location = new System.Drawing.Point(12, 56);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(90, 21);
			this.label2.TabIndex = 2;
			this.label2.Text = "모니터선택";
			this.comboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Location = new System.Drawing.Point(130, 52);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(130, 29);
			this.comboBox2.TabIndex = 3;
			this.comboBox2.TabStop = false;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button1.Location = new System.Drawing.Point(134, 132);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(60, 45);
			this.button1.TabIndex = 7;
			this.button1.Text = "보기";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button2.Location = new System.Drawing.Point(200, 132);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(60, 45);
			this.button2.TabIndex = 8;
			this.button2.Text = "닫기";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.checkBox1.AutoSize = true;
			this.checkBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.checkBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.checkBox1.Location = new System.Drawing.Point(34, 142);
			this.checkBox1.Name = "checkBox1";
			this.checkBox1.Size = new System.Drawing.Size(93, 25);
			this.checkBox1.TabIndex = 6;
			this.checkBox1.TabStop = false;
			this.checkBox1.Text = "동참자만";
			this.checkBox1.UseVisualStyleBackColor = true;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label3.Location = new System.Drawing.Point(12, 96);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(112, 21);
			this.label3.TabIndex = 4;
			this.label3.Text = "슬라이딩 시간";
			this.numericUpDown1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.numericUpDown1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.numericUpDown1.Location = new System.Drawing.Point(130, 92);
			this.numericUpDown1.Maximum = new decimal(new int[4] { 3600, 0, 0, 0 });
			this.numericUpDown1.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numericUpDown1.Name = "numericUpDown1";
			this.numericUpDown1.Size = new System.Drawing.Size(130, 29);
			this.numericUpDown1.TabIndex = 5;
			this.numericUpDown1.TabStop = false;
			this.numericUpDown1.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numericUpDown1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.control_KeyPress_OnlyNum);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(270, 187);
			base.Controls.Add(this.numericUpDown1);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.checkBox1);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.comboBox2);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "CHW_Slide_Select1";
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "슬라이드축원";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CHW_Slide_Select1_FormClosing);
			((System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
