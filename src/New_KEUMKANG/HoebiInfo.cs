using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class HoebiInfo : PRT_Class
	{
		private HSJeobsu hsjeobsu = new HSJeobsu();

		private HSJeobsuM hsjeobsum = new HSJeobsuM();

		private DBControls dbc = new DBControls();

		private MySqlDataReader dr;

		public static int formclsd1 = 1;

		private string SJ_HNUM1 = "";

		private string SJ_MCODE1 = "";

		private string SJ_NUM1 = "";

		private string SJ_YY1 = "";

		private string SJ_RCODE1 = "";

		private string qry2 = "";

		private string qry3 = "";

		private IContainer components;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label label4;

		private ComboBox comboBox1;

		private TextBox textBox1;

		private TextBox textBox2;

		private TextBox textBox3;

		private Button button1;

		private Button button2;

		private Button button3;

		public HoebiInfo()
		{
			InitializeComponent();
		}

		public HoebiInfo(HSJeobsu _hsjeobsu)
		{
			InitializeComponent();
			hsjeobsu = _hsjeobsu;
		}

		public HoebiInfo(HSJeobsuM _hsjeobsum)
		{
			InitializeComponent();
			hsjeobsum = _hsjeobsum;
		}

		public void HoebiInfo1(string num)
		{
			SJ_NUM1 = num;
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			qry2 = "";
			qry2 = "select nalja, keum, bigo, si_gb, hnum, mcode, sny, rcode from suib where num = '" + SJ_NUM1 + "'";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				text = Convert.ToDateTime(dr[0].ToString()).ToString("yyyy-MM-dd");
				text2 = dr[1].ToString();
				text3 = dr[2].ToString();
				text4 = dr[3].ToString();
				SJ_HNUM1 = dr[4].ToString();
				SJ_MCODE1 = dr[5].ToString();
				SJ_YY1 = dr[6].ToString();
				SJ_RCODE1 = dr[7].ToString();
			}
			dr.Close();
			textBox1.Text = text;
			textBox2.Text = text2;
			textBox3.Text = text3;
			switch (text4)
			{
			case "1":
				comboBox1.SelectedIndex = 0;
				break;
			case "2":
				comboBox1.SelectedIndex = 1;
				break;
			case "3":
				comboBox1.SelectedIndex = 2;
				break;
			case "4":
				comboBox1.SelectedIndex = 3;
				break;
			case "5":
				comboBox1.SelectedIndex = 4;
				break;
			case "6":
				comboBox1.SelectedIndex = 5;
				break;
			}
			qry2 = "";
			qry2 = ("select gubun_na from hmaster where hnum = " + SJ_HNUM1) ?? "";
			if (dbc.GetDataValue(qry2) == "동참금")
			{
				button2.Enabled = true;
			}
			else
			{
				button2.Enabled = false;
			}
		}

		private void IbChulKeumInfo_Load(object sender, EventArgs e)
		{
			formclsd1 = 1;
		}

		private void IbChulKeumInfo_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (HSJeobsu.frmChild10)
			{
				HSJeobsu.frmChild10 = false;
			}
			else if (HSJeobsuM.frmChild10)
			{
				HSJeobsuM.frmChild10 = false;
				HSJeobsuM.formclsd1 = 1;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			qry2 = "";
			qry2 = ("select gubun_na from hmaster where hnum = " + SJ_HNUM1) ?? "";
			string dataValue = dbc.GetDataValue(qry2);
			if (dataValue == "동참금")
			{
				qry2 = "";
				qry2 = ("select keum from suib where num = " + SJ_NUM1) ?? "";
				text4 = dbc.GetDataValue(qry2);
				text = textBox2.Text.Replace(",", "");
				if (text == "")
				{
					text = "0";
				}
				switch (comboBox1.SelectedIndex)
				{
				case 0:
					text2 = "1";
					break;
				case 1:
					text2 = "2";
					break;
				case 2:
					text2 = "3";
					break;
				case 3:
					text2 = "4";
					break;
				case 4:
					text2 = "5";
					break;
				case 5:
					text2 = "6";
					break;
				}
				qry2 = "";
				qry2 = ("update suib set nalja = '" + textBox1.Text + "', keum = " + text + ", bigo = '" + textBox3.Text + "', si_gb = " + text2 + " where num = " + SJ_NUM1) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "select keum from haengsa where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "'";
				text3 = dbc.GetDataValue(qry2).Replace(",", "");
				if (text3 == "")
				{
					text3 = "0";
				}
				qry2 = "";
				qry2 = "update haengsa set ibkeum = ibkeum - " + text4 + " where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "'";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "update haengsa set ibkeum = ibkeum + " + text + " where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "'";
				dbc.DataUpdate(qry2);
				text5 = Convert.ToString(Convert.ToInt32(text3) - dbc.IN_IBKEUM(Convert.ToInt32(SJ_HNUM1), SJ_RCODE1));
				if (Convert.ToInt32(text5) < 0)
				{
					text5 = "0";
				}
				qry2 = "";
				qry2 = "update haengsa set misu = " + text5 + " where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "'";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE suib SET num = lpad(@COUNT:= @COUNT + 1, 12, '0')";
				dbc.DataUpdate2(qry2, qry3);
			}
			else if (dataValue == "월회비")
			{
				qry2 = "";
				qry2 = ("select keum from suib where num = " + SJ_NUM1) ?? "";
				text4 = dbc.GetDataValue(qry2);
				text = textBox2.Text.Replace(",", "");
				if (text == "")
				{
					text = "0";
				}
				switch (comboBox1.SelectedIndex)
				{
				case 0:
					text2 = "1";
					break;
				case 1:
					text2 = "2";
					break;
				case 2:
					text2 = "3";
					break;
				case 3:
					text2 = "4";
					break;
				case 4:
					text2 = "5";
					break;
				case 5:
					text2 = "6";
					break;
				}
				qry2 = "";
				qry2 = ("update suib set nalja = '" + textBox1.Text + "', keum = " + text + ", bigo = '" + textBox3.Text + "', si_gb = " + text2 + " where num = " + SJ_NUM1) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = ("select keum from sunab where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "' and sny = " + SJ_YY1) ?? "";
				text3 = dbc.GetDataValue(qry2).Replace(",", "");
				if (text3 == "")
				{
					text3 = "0";
				}
				qry2 = "";
				qry2 = ("select sny from suib where num = " + SJ_NUM1) ?? "";
				string dataValue2 = dbc.GetDataValue(qry2);
				qry2 = "";
				qry2 = ("update sunab set ibkeum = ibkeum - " + text4 + " where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "' and sny = " + dataValue2) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = ("update sunab set ibkeum = ibkeum + " + text + " where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "' and sny = " + dataValue2) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "update haengsa set ibkeum = ibkeum - " + text4 + " where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "' and hsyy = '" + dataValue2 + "'";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "update haengsa set ibkeum = ibkeum + " + text + " where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "' and hsyy = '" + dataValue2 + "'";
				dbc.DataUpdate(qry2);
				text5 = Convert.ToString(Convert.ToInt32(text3) - dbc.IN_IBKEUM(Convert.ToInt32(SJ_HNUM1), SJ_RCODE1));
				if (Convert.ToInt32(text5) < 0)
				{
					text5 = "0";
				}
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE suib SET num = lpad(@COUNT:= @COUNT + 1, 12, '0')";
				dbc.DataUpdate2(qry2, qry3);
			}
			else
			{
				text = textBox2.Text.Replace(",", "");
				if (text == "")
				{
					text = "0";
				}
				switch (comboBox1.SelectedIndex)
				{
				case 0:
					text2 = "1";
					break;
				case 1:
					text2 = "2";
					break;
				case 2:
					text2 = "3";
					break;
				case 3:
					text2 = "4";
					break;
				case 4:
					text2 = "5";
					break;
				case 5:
					text2 = "6";
					break;
				}
				qry2 = "";
				qry2 = ("update suib set nalja = '" + textBox1.Text + "', keum = " + text + ", bigo = '" + textBox3.Text + "', si_gb = " + text2 + " where num = " + SJ_NUM1) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE suib SET num = lpad(@COUNT:= @COUNT + 1, 12, '0')";
				dbc.DataUpdate2(qry2, qry3);
			}
			if (HSJeobsu.frmChild10)
			{
				hsjeobsu.HSJ2();
			}
			else if (HSJeobsuM.frmChild10)
			{
				hsjeobsum.HSJ2();
			}
			Close();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			qry2 = "";
			qry2 = ("select gubun_na from hmaster where hnum = " + SJ_HNUM1) ?? "";
			string dataValue = dbc.GetDataValue(qry2);
			if (dataValue == "동참금")
			{
				qry2 = "";
				qry2 = "select settle from suib where num = '" + SJ_NUM1 + "'";
				if (dbc.GetDataValue(qry2) == "O")
				{
					formclsd1 = 2;
					MessageBox.Show("결산된 회비내역은 삭제할 수 없습니다.", "회비내역 삭제 불가");
					formclsd1 = 1;
					return;
				}
				formclsd1 = 2;
				string caption = "회비내역 변경";
				MessageBoxButtons buttons = MessageBoxButtons.YesNo;
				if (MessageBox.Show("회비내역을 삭제된 회계내역으로 변경하시겠습니까?", caption, buttons) == DialogResult.Yes)
				{
					qry2 = "";
					qry2 = ("update suib set del_gb = 2 where num = " + SJ_NUM1) ?? "";
					dbc.DataUpdate(qry2);
					qry2 = "";
					qry2 = "select keum from haengsa where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "'";
					text = dbc.GetDataValue(qry2).Replace(",", "");
					if (text == "")
					{
						text = "0";
					}
					qry2 = "";
					qry2 = "select ibkeum from haengsa where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "'";
					text2 = dbc.GetDataValue(qry2).Replace(",", "");
					if (text2 == "")
					{
						text2 = "0";
					}
					text3 = textBox2.Text.Replace(",", "");
					if (text3 == "")
					{
						text3 = "0";
					}
					text2 = Convert.ToString(Convert.ToInt32(text2) - Convert.ToInt32(text3));
					if (Convert.ToInt32(text2) < 0)
					{
						text2 = "0";
					}
					text4 = Convert.ToString(Convert.ToInt32(text) - Convert.ToInt32(text2));
					if (Convert.ToInt32(text4) < 0)
					{
						text4 = "0";
					}
					qry2 = "";
					qry2 = "update haengsa set ibkeum = " + text2 + ", misu = " + text4 + " where hnum = " + SJ_HNUM1 + " and mcode = '" + SJ_MCODE1 + "' and rcode = '" + SJ_RCODE1 + "'";
					dbc.DataUpdate(qry2);
				}
				formclsd1 = 1;
			}
			else if (dataValue == "월회비")
			{
				formclsd1 = 2;
				MessageBox.Show("월회비는 삭제할 수 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				formclsd1 = 1;
			}
			else
			{
				qry2 = "";
				qry2 = "select settle from suib where num = '" + SJ_NUM1 + "'";
				if (dbc.GetDataValue(qry2) == "O")
				{
					formclsd1 = 2;
					MessageBox.Show("결산된 회비내역은 삭제할 수 없습니다.", "회비내역 삭제 불가");
					formclsd1 = 1;
					return;
				}
				formclsd1 = 2;
				string caption2 = "회비내역 변경";
				MessageBoxButtons buttons2 = MessageBoxButtons.YesNo;
				if (MessageBox.Show("회비내역을 삭제된 회계내역으로 변경하시겠습니까?", caption2, buttons2) == DialogResult.Yes)
				{
					qry2 = "";
					qry2 = ("update suib set del_gb = 2 where num = " + SJ_NUM1) ?? "";
					dbc.DataUpdate(qry2);
				}
				formclsd1 = 1;
			}
			if (HSJeobsu.frmChild10)
			{
				hsjeobsu.HSJ2();
			}
			else if (HSJeobsuM.frmChild10)
			{
				hsjeobsum.HSJ2();
			}
			Close();
		}

		private void textBox2_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox2.Text.Replace(",", "");
				textBox2.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox2.SelectionStart = textBox2.TextLength;
				textBox2.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void HoebiInfo_Deactivate(object sender, EventArgs e)
		{
		}

		private void HoebiInfo_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.HoebiInfo));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label1.Location = new System.Drawing.Point(12, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(90, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "▶내역수정";
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label2.Location = new System.Drawing.Point(29, 59);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(70, 21);
			this.label2.TabIndex = 0;
			this.label2.Text = "입 력 일";
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label3.Location = new System.Drawing.Point(211, 59);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(72, 21);
			this.label3.TabIndex = 0;
			this.label3.Text = "금     액";
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label4.Location = new System.Drawing.Point(27, 104);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(72, 21);
			this.label4.TabIndex = 0;
			this.label4.Text = "비     고";
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[6] { "구분없음", "현금", "카드", "통장1", "통장2", "기타" });
			this.comboBox1.Location = new System.Drawing.Point(289, 12);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(100, 29);
			this.comboBox1.TabIndex = 1;
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Location = new System.Drawing.Point(105, 57);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(100, 29);
			this.textBox1.TabIndex = 2;
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Location = new System.Drawing.Point(289, 57);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(100, 29);
			this.textBox2.TabIndex = 3;
			this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Location = new System.Drawing.Point(105, 102);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(284, 29);
			this.textBox3.TabIndex = 4;
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(77, 147);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 45);
			this.button1.TabIndex = 5;
			this.button1.Text = "저 장";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(183, 147);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 45);
			this.button2.TabIndex = 6;
			this.button2.Text = "삭 제";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(289, 147);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(100, 45);
			this.button3.TabIndex = 7;
			this.button3.Text = "닫 기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(401, 204);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox3);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.MinimizeBox = false;
			base.Name = "HoebiInfo";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			base.Deactivate += new System.EventHandler(this.HoebiInfo_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.IbChulKeumInfo_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.HoebiInfo_FormClosed);
			base.Load += new System.EventHandler(this.IbChulKeumInfo_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
