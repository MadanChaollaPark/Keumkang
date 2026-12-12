using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class IbChulKeumInfo : PRT_Class
	{
		private SujiStatus sujistatus = new SujiStatus();

		private HSJSuib hsjsuib = new HSJSuib();

		private DBControls dbc = new DBControls();

		private MySqlDataReader dr;

		private string SJ_HNUM1 = "";

		private string SJ_MCODE1 = "";

		private string SJ_NUM1 = "";

		private string SJ_YY1 = "";

		private string SJ_RCODE1 = "";

		private string qry2 = "";

		private string qry3 = "";

		public static int formclsd1 = 1;

		private IContainer components;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label label4;

		private ComboBox comboBox1;

		private TextBox textBox2;

		private TextBox textBox3;

		private Button button1;

		private Button button2;

		private Button button3;

		private Label label5;

		private TextBox textBox4;

		private DateTimePicker dateTimePicker1;

		public IbChulKeumInfo()
		{
			InitializeComponent();
		}

		public IbChulKeumInfo(SujiStatus _sujistatus)
		{
			InitializeComponent();
			sujistatus = _sujistatus;
		}

		public IbChulKeumInfo(HSJSuib _hsjsuib)
		{
			InitializeComponent();
			hsjsuib = _hsjsuib;
		}

		public void IbChulKeumInfo1(string num)
		{
			SJ_NUM1 = num;
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string str = "";
			string text5 = "";
			string text6 = "";
			qry2 = "";
			qry2 = "select nalja, keum, bigo, si_gb, hnum, mcode, sny, rcode, ghm, suji, irum from suib where num = '" + SJ_NUM1 + "'";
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
				str = dr[8].ToString();
				text5 = dr[9].ToString();
				text6 = dr[10].ToString();
			}
			dr.Close();
			dateTimePicker1.Text = text;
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
			textBox4.Text = text6;
			if (text5 == "1")
			{
				label5.Text = "수입처";
			}
			else
			{
				label5.Text = "지출처";
			}
			if (Strings.Left(str, 3) == "192")
			{
				textBox4.Enabled = false;
			}
			else
			{
				textBox4.Enabled = true;
			}
		}

		private void IbChulKeumInfo_Load(object sender, EventArgs e)
		{
			formclsd1 = 1;
		}

		private void IbChulKeumInfo_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (HSJeobsu.frmChild9)
			{
				HSJeobsu.frmChild9 = false;
			}
			else if (HSJeobsuM.frmChild9)
			{
				HSJeobsuM.frmChild9 = false;
			}
			else if (SujiStatus.frmChild9)
			{
				SujiStatus.frmChild9 = false;
			}
			else if (HSJSuib.frmChild9)
			{
				HSJSuib.frmChild9 = false;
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
			string text6 = "";
			string text7 = "";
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
				text6 = dateTimePicker1.Value.ToString("yyyy-MM-dd");
				text7 = textBox4.Text;
				qry2 = "";
				qry2 = ("update suib set nalja = '" + text6 + "', keum = " + text + ", bigo = '" + textBox3.Text + "', si_gb = " + text2 + ", irum = '" + text7 + "' where num = " + SJ_NUM1) ?? "";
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
				text6 = dateTimePicker1.Value.ToString("yyyy-MM-dd");
				text7 = textBox4.Text;
				qry2 = ("update suib set nalja = '" + text6 + "', keum = " + text + ", bigo = '" + textBox3.Text + "', si_gb = " + text2 + ", irum = '" + text7 + "' where num = " + SJ_NUM1) ?? "";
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
				text6 = dateTimePicker1.Value.ToString("yyyy-MM-dd");
				text7 = textBox4.Text;
				qry2 = ("update suib set nalja = '" + text6 + "', keum = " + text + ", bigo = '" + textBox3.Text + "', si_gb = " + text2 + ", irum = '" + text7 + "' where num = " + SJ_NUM1) ?? "";
				dbc.DataUpdate(qry2);
				qry2 = "";
				qry2 = "SET @COUNT = 0";
				qry3 = "";
				qry3 = "UPDATE suib SET num = lpad(@COUNT:= @COUNT + 1, 12, '0')";
				dbc.DataUpdate2(qry2, qry3);
			}
			Close();
			sujistatus.DGV1();
			hsjsuib.DGVFLoad2();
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
				string caption = "회비내역 변경";
				MessageBoxButtons buttons = MessageBoxButtons.YesNo;
				formclsd1 = 2;
				DialogResult dialogResult = MessageBox.Show("회비내역을 삭제된 회계내역으로 변경하시겠습니까?", caption, buttons);
				formclsd1 = 1;
				if (dialogResult == DialogResult.Yes)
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
				string caption2 = "회비내역 변경";
				MessageBoxButtons buttons2 = MessageBoxButtons.YesNo;
				formclsd1 = 2;
				DialogResult dialogResult2 = MessageBox.Show("회비내역을 삭제된 회계내역으로 변경하시겠습니까?", caption2, buttons2);
				formclsd1 = 1;
				if (dialogResult2 == DialogResult.Yes)
				{
					qry2 = "";
					qry2 = ("update suib set del_gb = 2 where num = " + SJ_NUM1) ?? "";
					dbc.DataUpdate(qry2);
				}
			}
			Close();
			sujistatus.DGV1();
			hsjsuib.DGVFLoad2();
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

		private void IbChulKeumInfo_FormClosed(object sender, FormClosedEventArgs e)
		{
			formclsd1 = 0;
		}

		private void IbChulKeumInfo_Deactivate(object sender, EventArgs e)
		{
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.IbChulKeumInfo));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(12, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(108, 25);
			this.label1.TabIndex = 0;
			this.label1.Text = "▶ 내역수정";
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(36, 49);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(66, 25);
			this.label2.TabIndex = 0;
			this.label2.Text = "입력일";
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(283, 49);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(66, 25);
			this.label3.TabIndex = 0;
			this.label3.Text = "금\u3000액";
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(36, 89);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(66, 25);
			this.label4.TabIndex = 0;
			this.label4.Text = "비\u3000고";
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[6] { "구분없음", "현금", "카드", "통장1", "통장2", "기타" });
			this.comboBox1.Location = new System.Drawing.Point(375, 12);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(100, 29);
			this.comboBox1.TabIndex = 1;
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Location = new System.Drawing.Point(355, 52);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(120, 29);
			this.textBox2.TabIndex = 3;
			this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Location = new System.Drawing.Point(108, 92);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(367, 29);
			this.textBox3.TabIndex = 4;
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(223, 172);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 45);
			this.button1.TabIndex = 5;
			this.button1.Text = "저 장";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(309, 172);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 45);
			this.button2.TabIndex = 6;
			this.button2.Text = "삭 제";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(395, 172);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(80, 45);
			this.button3.TabIndex = 7;
			this.button3.Text = "닫 기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 13f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(36, 129);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(66, 25);
			this.label5.TabIndex = 8;
			this.label5.Text = "수입처";
			this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox4.Location = new System.Drawing.Point(108, 132);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(367, 29);
			this.textBox4.TabIndex = 9;
			this.dateTimePicker1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dateTimePicker1.CustomFormat = "yyyy년 MM월 dd일";
			this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker1.Location = new System.Drawing.Point(108, 52);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(169, 29);
			this.dateTimePicker1.TabIndex = 10;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(487, 229);
			base.Controls.Add(this.dateTimePicker1);
			base.Controls.Add(this.textBox4);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.textBox3);
			base.Controls.Add(this.textBox2);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			base.MinimizeBox = false;
			base.Name = "IbChulKeumInfo";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			base.Deactivate += new System.EventHandler(this.IbChulKeumInfo_Deactivate);
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.IbChulKeumInfo_FormClosing);
			base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.IbChulKeumInfo_FormClosed);
			base.Load += new System.EventHandler(this.IbChulKeumInfo_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
