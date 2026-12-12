using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace New_KEUMKANG
{
	public class Hpf : FormClass
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		public static bool frmHPChild1;

		public static bool frmSMSSend;

		private string qry2 = "";

		private string qry3 = "";

		private string ORDER = "";

		private string h_name = "";

		private string h_title = "";

		private int hnum;

		private string yyDate = "";

		private string ymDate = "";

		private int yyYy1;

		private int yyYy2;

		private int yyMm1;

		private int yyMm2;

		private int yyDd1;

		private int yyDd2;

		private int ymYy1;

		private int ymYy2;

		private int ymMm1;

		private int ymMm2;

		private int ymDd1;

		private int ymDd2;

		public static int Nai1;

		public static int Nai2;

		public static int yy1;

		public static int yy2;

		public static int ym1;

		public static int ym2;

		public static int HP_Idx1;

		public static int HP_Idx4;

		public static int HP_Idx5;

		public static DateTime HP_Idx2;

		public static DateTime HP_Idx3;

		public static int smsHNUM;

		public static int smsHSGUBUN;

		private string sgubun1 = "";

		private string addbm1 = "";

		private string sgubun2 = "";

		private string addbm2 = "";

		private IContainer components;

		private Label lbl1;

		private Label label1;

		private Label lbl2;

		private Label label2;

		private Label label3;

		private Label lbl3;

		private Label label4;

		private Label lbl4;

		private Label label5;

		private Label lbl5;

		private RadioButton radioButton3;

		private RadioButton radioButton1;

		private RadioButton radioButton2;

		private DataGridView dataGridView1;

		private Button button1;

		private Button button2;

		private Button button3;

		private Button button4;

		private Panel panel1;

		private Label label6;

		private ComboBox comboBox2;

		private ComboBox comboBox1;

		private TextBox textBox3;

		private TextBox textBox2;

		private TextBox textBox1;

		private GroupBox groupBox2;

		private RadioButton radioButton10;

		private RadioButton radioButton9;

		private GroupBox groupBox1;

		private RadioButton radioButton6;

		private RadioButton radioButton8;

		private RadioButton radioButton7;

		private RadioButton radioButton5;

		private RadioButton radioButton4;

		private Button button6;

		private Button button5;

		private Label label14;

		private Label label13;

		private Label label12;

		private Label label11;

		private Label label10;

		private Label label9;

		private Label label8;

		private Label label7;

		private Label label15;

		private ComboBox comboBox6;

		private Label label16;

		private ComboBox comboBox5;

		private DateTimePicker dateTimePicker2;

		private DateTimePicker dateTimePicker1;

		private Label label17;

		private TextBox textBox10;

		private TextBox txtDay2;

		private TextBox txtMonth2;

		private TextBox txtYear2;

		private TextBox txtDay1;

		private TextBox txtMonth1;

		private TextBox txtYear1;

		private TextBox textBox11;

		private Button button7;

		private Button button8;

		private Panel panel3;

		private Label label18;

		private Label label19;

		private Button button9;

		private ComboBox comboBox7;

		private Label label20;

		private ComboBox comboBox8;

		private ComboBox comboBox9;

		private Label label21;

		private NumericUpDown numericUpDown1;

		private NumericUpDown numericUpDown2;

		public Hpf()
		{
			InitializeComponent();
		}

		public Hpf(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private bool NextFocus(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return || e.KeyCode == Keys.Return)
			{
				SelectNextControl((Control)sender, forward: true, tabStopOnly: true, nested: true, wrap: true);
				return true;
			}
			return false;
		}

		private void Hpf_Load(object sender, EventArgs e)
		{
			comboBox1.Items.Clear();
			for (int i = 2006; i <= 2050; i++)
			{
				comboBox1.Items.Add(i.ToString());
			}
			comboBox1.Text = DateTime.Now.ToString("yyyy");
			comboBox1.DropDownHeight = 107;
			comboBox2.SelectedIndex = 1;
			yyDate = DateTime.Now.ToString("yyyy-MM-dd");
			ymDate = dbc.yymmdd2();
			ymMm1 = Convert.ToInt32(Strings.Mid(ymDate, 6, 2));
			ymDd1 = Convert.ToInt32(Strings.Right(ymDate, 2));
			ymMm2 = Convert.ToInt32(Strings.Mid(ymDate, 6, 2));
			ymDd2 = Convert.ToInt32(Strings.Right(ymDate, 2));
			yyMm1 = Convert.ToInt32(Strings.Mid(yyDate, 6, 2));
			yyDd1 = Convert.ToInt32(Strings.Right(yyDate, 2));
			yyMm2 = Convert.ToInt32(Strings.Mid(yyDate, 6, 2));
			yyDd2 = Convert.ToInt32(Strings.Right(yyDate, 2));
			lbl1.Text = "음력   " + ymMm1 + "-" + ymDd1;
			lbl2.Text = ymDd2.ToString();
			Nai1 = Convert.ToInt32(numericUpDown1.Value);
			Nai2 = Convert.ToInt32(numericUpDown2.Value);
			yy1 = yyMm1 * 100 + yyDd1;
			yy2 = yyMm2 * 100 + yyDd2;
			ym1 = ymMm1 * 100 + ymDd1;
			ym2 = ymMm2 * 100 + ymDd2;
			comboBox8.SelectedIndex = 0;
			comboBox9.SelectedIndex = 0;
			ORDER = "order by sin2.pm, sin2.mm * 1 asc, sin2.dd * 1 asc";
			HP0();
			lbl5.Text = "총 " + dataGridView1.RowCount + "명";
			textBox1.Text = ymMm1.ToString();
			textBox2.Text = ymDd1.ToString();
			textBox3.Text = ymDd2.ToString();
		}

		private void button8_Click(object sender, EventArgs e)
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

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				e.Handled = NextFocus(sender, e);
			}
		}

		private void textBox2_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				e.Handled = NextFocus(sender, e);
			}
		}

		private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
		{
			textBox1.Select();
		}

		private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
			{
				e.Handled = true;
			}
		}

		private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
			{
				e.Handled = true;
			}
		}

		private void textBox2_Leave(object sender, EventArgs e)
		{
			string text = textBox2.Text;
			if (text == "")
			{
				text = "0";
			}
			int num = Convert.ToInt32(text);
			string text2 = textBox3.Text;
			if (text2 == "")
			{
				text2 = "0";
			}
			int num2 = Convert.ToInt32(text2);
			if (num > num2)
			{
				textBox3.Text = num.ToString();
			}
			if (num == 0)
			{
				textBox2.Text = text;
			}
		}

		private void textBox3_Leave(object sender, EventArgs e)
		{
			string text = textBox2.Text;
			if (text == "")
			{
				text = "0";
			}
			int num = Convert.ToInt32(text);
			string text2 = textBox3.Text;
			if (text2 == "")
			{
				text2 = "0";
			}
			int num2 = Convert.ToInt32(text2);
			if (num > num2)
			{
				textBox2.Text = num2.ToString();
			}
			if (num2 == 0)
			{
				textBox3.Text = text2;
			}
		}

		private void button9_Click(object sender, EventArgs e)
		{
			if (dataGridView1.RowCount > 0)
			{
				Main.lblc106 = 1;
				string str = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				main.main_chukwonmun_open1(2, str);
			}
		}

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (dataGridView1.RowCount > 0 && e.RowIndex >= 0 && e.Button == MouseButtons.Right)
			{
				dataGridView1.Rows[e.RowIndex].Cells[1].Selected = true;
				button9.PerformClick();
			}
		}

		private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && e.KeyChar != Convert.ToChar(Keys.Back))
			{
				e.Handled = true;
			}
		}

		private void textBox1_Leave(object sender, EventArgs e)
		{
			string text = textBox1.Text;
			if (text == "")
			{
				text = "0";
			}
			if (Convert.ToInt32(text) == 0)
			{
				textBox1.Text = text;
			}
		}

		private void textBox3_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				button5.Select();
			}
		}

		private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox8.SelectedIndex)
			{
			case 0:
				sgubun1 = "sin2.gubun = 1 and ";
				sgubun2 = "Sin.구분2 = '' and ";
				break;
			case 1:
				sgubun1 = "";
				sgubun2 = "";
				break;
			}
		}

		private void comboBox9_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox9.SelectedIndex)
			{
			case 0:
				addbm1 = "sin1.addbm = 0 and ";
				addbm2 = "Sin.주소불명2 = '' and ";
				break;
			case 1:
				addbm1 = "";
				addbm2 = "";
				break;
			}
		}

		private void numericUpDown1_Leave(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(numericUpDown1.Value);
			int num2 = Convert.ToInt32(numericUpDown2.Value);
			if (num > num2)
			{
				numericUpDown2.Value = num;
			}
		}

		private void numericUpDown2_Leave(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(numericUpDown1.Value);
			int num2 = Convert.ToInt32(numericUpDown2.Value);
			if (num > num2)
			{
				numericUpDown1.Value = num2;
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (radioButton4.Checked)
			{
				smsHSGUBUN = 0;
			}
			else if (radioButton9.Checked)
			{
				smsHSGUBUN = 1;
			}
			else
			{
				smsHSGUBUN = 2;
			}
			Prt_Hp1 prt_Hp = new Prt_Hp1(this);
			if (!frmHPChild1)
			{
				prt_Hp.TopLevel = true;
				prt_Hp.Owner = Application.OpenForms["Main"];
				prt_Hp.ShowInTaskbar = false;
				prt_Hp.Show();
				frmHPChild1 = true;
				prt_Hp.Left = main.Left;
				prt_Hp.Top = main.Top;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Prt_Hp1")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void HP0()
		{
			if (radioButton4.Checked)
			{
				HP1();
				DGVFLoad1();
			}
			else if (radioButton5.Checked)
			{
				HP2();
				DGVFLoad1();
			}
		}

		private void HP1()
		{
			if (radioButton1.Checked)
			{
				dataGridView1.DataSource = "";
				ORDER = "order by sin2.pm, sin2.mm * 1 asc, sin2.dd * 1 asc";
				qry2 = "";
				qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where " + sgubun1 + addbm1 + "sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or " + sgubun1 + addbm1 + "sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
			}
			else if (radioButton2.Checked)
			{
				dataGridView1.DataSource = "";
				ORDER = "order by sin2.irum";
				qry2 = "";
				qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where " + sgubun1 + addbm1 + "sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or " + sgubun1 + addbm1 + "sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
			}
			else if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				ORDER = "order by sin2.mcode";
				qry2 = "";
				qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where " + sgubun1 + addbm1 + "sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or " + sgubun1 + addbm1 + "sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
			}
		}

		private void button7_Click(object sender, EventArgs e)
		{
			SMS_Send sMS_Send = new SMS_Send(this);
			if (!frmSMSSend)
			{
				SMS_Send.SMS_SEND_GUBUN = 3;
				if (radioButton4.Checked)
				{
					smsHSGUBUN = 0;
				}
				else if (radioButton9.Checked)
				{
					smsHSGUBUN = 1;
				}
				else
				{
					smsHSGUBUN = 2;
				}
				switch (comboBox2.Text)
				{
				case "양력":
					SMS_Send.YMYYYUN = 1;
					break;
				case "음력":
					SMS_Send.YMYYYUN = 1;
					break;
				case "윤달":
					SMS_Send.YMYYYUN = 2;
					break;
				}
				SMS_Send.sinYY = comboBox1.Text;
				SMS_Send.YM1 = ym1;
				SMS_Send.YM2 = ym2;
				SMS_Send.YY1 = yy1;
				SMS_Send.YY2 = yy2;
				SMS_Send.NAI1 = Nai1;
				SMS_Send.NAI2 = Nai2;
				qry2 = "";
				qry2 = "SET @Rownum = 0";
				switch (SMS_Send.YMYYYUN)
				{
				case 1:
					qry3 = "";
					qry3 = "select '●' as '해제', @Rownum := @Rownum + 1 as '순서', sin2.mcode as '축원번호', sin2.irum as '이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', if(sin1.addbm = 1, 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.handphone like '01%' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin1.sms = 1 or sin2.handphone like '01%' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin1.sms = 1 or sin1.handphone like '01%' and sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin1.sms = 1 or sin1.handphone like '01%' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin1.sms = 1 order by sin2.mcode";
					break;
				case 2:
					qry3 = "";
					qry3 = "select '●' as '해제', @Rownum := @Rownum + 1 as '순서', sin2.mcode as '축원번호', sin2.irum as '이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', if(sin1.addbm = 1, 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.handphone like '01%' and sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin1.sms = 1 or sin2.handphone like '01%' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin1.sms = 1 or sin1.handphone like '01%' and sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin1.sms = 1 or sin1.handphone like '01%' and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin1.sms = 1 order by sin2.mcode";
					break;
				}
				SMS_Send.QRY1 = qry2;
				SMS_Send.QRY2 = qry3;
				sMS_Send.TopLevel = true;
				sMS_Send.Owner = Application.OpenForms["Main"];
				sMS_Send.ShowInTaskbar = false;
				sMS_Send.Show();
				frmSMSSend = true;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "SMS_Send")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void HP2()
		{
			if (radioButton9.Checked)
			{
				if (radioButton1.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by Sin.음양2, Sin.월2 * 1 asc, Sin.일2 * 1 asc";
					qry2 = "";
					qry2 = "select 구분2 as '구분', 축원번호2 as '축원번호', 대주2 as '대주', 생일자이름2 as '생일자이름', 생년2 as '생년', 월2 as '월', 일2 as '일', 음양2 as '음양', 나이2 as '나이', DDD2 as 'DDD', 전화번호2 as '전화번호', 주소불명2 as '주소불명', 주소2 as '주소', 휴대전화2 as '휴대전화', 비고2 as '비고' from (select if(sin2.gubun=2, '비', '') as '구분2', sin2.mcode as '축원번호2', sin2.daeju as '대주2', sin2.irum as '생일자이름2', sin2.yy as '생년2', sin2.mm as '월2', sin2.dd as '일2', sin2.pm as '음양2', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이2', sin1.ddd as 'DDD2', sin1.phone1 as '전화번호2', if(sin1.addbm='1', 'X', '') as '주소불명2', concat(sin1.juso, ' ', sin1.bunji) as '주소2', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화2', sin1.bigo as '비고2', sin2.rcode as '신도번호2' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode) Sin inner join haengsa Hs on Sin.신도번호2 = Hs.rcode where " + sgubun2 + addbm2 + "Hs.hnum = '" + hnum + "' and Sin.음양2 = '음' and Sin.월2 * 100 + Sin.일2 >= " + ym1 + " and Sin.월2 * 100 + Sin.일2 <= " + ym2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " or " + sgubun2 + addbm2 + "Hs.hnum = '" + hnum + "' and Sin.음양2 = '양' and Sin.월2 * 100 + Sin.일2 >= " + yy1 + " and Sin.월2 * 100 + Sin.일2 <= " + yy2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton2.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by Sin.생일자이름2";
					qry2 = "";
					qry2 = "select 구분2 as '구분', 축원번호2 as '축원번호', 대주2 as '대주', 생일자이름2 as '생일자이름', 생년2 as '생년', 월2 as '월', 일2 as '일', 음양2 as '음양', 나이2 as '나이', DDD2 as 'DDD', 전화번호2 as '전화번호', 주소불명2 as '주소불명', 주소2 as '주소', 휴대전화2 as '휴대전화', 비고2 as '비고' from (select if(sin2.gubun=2, '비', '') as '구분2', sin2.mcode as '축원번호2', sin2.daeju as '대주2', sin2.irum as '생일자이름2', sin2.yy as '생년2', sin2.mm as '월2', sin2.dd as '일2', sin2.pm as '음양2', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이2', sin1.ddd as 'DDD2', sin1.phone1 as '전화번호2', if(sin1.addbm='1', 'X', '') as '주소불명2', concat(sin1.juso, ' ', sin1.bunji) as '주소2', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화2', sin1.bigo as '비고2', sin2.rcode as '신도번호2' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode) Sin inner join haengsa Hs on Sin.신도번호2 = Hs.rcode where " + sgubun2 + addbm2 + "Hs.hnum = '" + hnum + "' and Sin.음양2 = '음' and Sin.월2 * 100 + Sin.일2 >= " + ym1 + " and Sin.월2 * 100 + Sin.일2 <= " + ym2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " or " + sgubun2 + addbm2 + "Hs.hnum = '" + hnum + "' and Sin.음양2 = '양' and Sin.월2 * 100 + Sin.일2 >= " + yy1 + " and Sin.월2 * 100 + Sin.일2 <= " + yy2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton3.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by Sin.축원번호2";
					qry2 = "";
					qry2 = "select 구분2 as '구분', 축원번호2 as '축원번호', 대주2 as '대주', 생일자이름2 as '생일자이름', 생년2 as '생년', 월2 as '월', 일2 as '일', 음양2 as '음양', 나이2 as '나이', DDD2 as 'DDD', 전화번호2 as '전화번호', 주소불명2 as '주소불명', 주소2 as '주소', 휴대전화2 as '휴대전화', 비고2 as '비고' from (select if(sin2.gubun=2, '비', '') as '구분2', sin2.mcode as '축원번호2', sin2.daeju as '대주2', sin2.irum as '생일자이름2', sin2.yy as '생년2', sin2.mm as '월2', sin2.dd as '일2', sin2.pm as '음양2', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이2', sin1.ddd as 'DDD2', sin1.phone1 as '전화번호2', if(sin1.addbm='1', 'X', '') as '주소불명2', concat(sin1.juso, ' ', sin1.bunji) as '주소2', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화2', sin1.bigo as '비고2', sin2.rcode as '신도번호2' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode) Sin inner join haengsa Hs on Sin.신도번호2 = Hs.rcode where " + sgubun2 + addbm2 + "Hs.hnum = '" + hnum + "' and Sin.음양2 = '음' and Sin.월2 * 100 + Sin.일2 >= " + ym1 + " and Sin.월2 * 100 + Sin.일2 <= " + ym2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " or " + sgubun2 + addbm2 + "Hs.hnum = '" + hnum + "' and Sin.음양2 = '양' and Sin.월2 * 100 + Sin.일2 >= " + yy1 + " and Sin.월2 * 100 + Sin.일2 <= " + yy2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " " + ORDER;
				}
			}
			else if (radioButton10.Checked)
			{
				if (radioButton1.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.pm, sin2.mm * 1 asc, sin2.dd * 1 asc";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where " + sgubun1 + addbm1 + "sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') or " + sgubun1 + addbm1 + "sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') " + ORDER;
				}
				else if (radioButton2.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.irum";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where " + sgubun1 + addbm1 + "sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') or " + sgubun1 + addbm1 + "sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') " + ORDER;
				}
				else if (radioButton3.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.mcode";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where " + sgubun1 + addbm1 + "sin2.pm = '음' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') or " + sgubun1 + addbm1 + "sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') " + ORDER;
				}
			}
		}

		private void HPYUN0()
		{
			if (radioButton4.Checked)
			{
				HPYUN1();
				DGVFLoad1();
			}
			else if (radioButton5.Checked)
			{
				HPYUN2();
				DGVFLoad1();
			}
		}

		private void HPYUN1()
		{
			if (radioButton6.Checked)
			{
				if (radioButton1.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.pm, sin2.mm * 1 asc, sin2.dd * 1 asc";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.gubun = 1 and sin1.addbm = 0 and sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin2.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton2.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.irum";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.gubun = 1 and sin1.addbm = 0 and sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin2.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton3.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.mcode";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.gubun = 1 and sin1.addbm = 0 and sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin2.gubun = 1 and sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
			}
			else if (radioButton7.Checked)
			{
				if (radioButton1.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.pm, sin2.mm * 1 asc, sin2.dd * 1 asc";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin1.addbm = 0 and sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton2.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.irum";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin1.addbm = 0 and sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton3.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.mcode";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin1.addbm = 0 and sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin1.addbm = 0 and sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
			}
			else if (radioButton8.Checked)
			{
				if (radioButton1.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.pm, sin2.mm * 1 asc, sin2.dd * 1 asc";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton2.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.irum";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton3.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.mcode";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " or sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " " + ORDER;
				}
			}
		}

		private void HPYUN2()
		{
			if (radioButton9.Checked)
			{
				if (radioButton1.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by Sin.음양2, Sin.월2 * 1 asc, Sin.일2 * 1 asc";
					qry2 = "";
					qry2 = "select 구분2 as '구분', 축원번호2 as '축원번호', 대주2 as '대주', 생일자이름2 as '생일자이름', 생년2 as '생년', 월2 as '월', 일2 as '일', 음양2 as '음양', 나이2 as '나이', DDD2 as 'DDD', 전화번호2 as '전화번호', 주소불명2 as '주소불명', 주소2 as '주소', 휴대전화2 as '휴대전화', 비고2 as '비고' from (select if(sin2.gubun=2, '비', '') as '구분2', sin2.mcode as '축원번호2', sin2.daeju as '대주2', sin2.irum as '생일자이름2', sin2.yy as '생년2', sin2.mm as '월2', sin2.dd as '일2', sin2.pm as '음양2', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이2', sin1.ddd as 'DDD2', sin1.phone1 as '전화번호2', if(sin1.addbm='1', 'X', '') as '주소불명2', concat(sin1.juso, ' ', sin1.bunji) as '주소2', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화2', sin1.bigo as '비고2', sin2.rcode as '신도번호2' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode) Sin inner join haengsa Hs on Sin.신도번호2 = Hs.rcode where Sin.구분2 = '' and Sin.주소불명2 = '' and Hs.hnum = '" + hnum + "' and Sin.음양2 = '윤' and Sin.월2 * 100 + Sin.일2 >= " + yy1 + " and Sin.월2 * 100 + Sin.일2 <= " + yy2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " or Sin.구분2 = '' and Sin.주소불명2 = '' and Hs.hnum = '" + hnum + "' and Sin.음양2 = '양' and Sin.월2 * 100 + Sin.일2 >= " + ym1 + " and Sin.월2 * 100 + Sin.일2 <= " + ym2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton2.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by Sin.생일자이름2";
					qry2 = "";
					qry2 = "select 구분2 as '구분', 축원번호2 as '축원번호', 대주2 as '대주', 생일자이름2 as '생일자이름', 생년2 as '생년', 월2 as '월', 일2 as '일', 음양2 as '음양', 나이2 as '나이', DDD2 as 'DDD', 전화번호2 as '전화번호', 주소불명2 as '주소불명', 주소2 as '주소', 휴대전화2 as '휴대전화', 비고2 as '비고' from (select if(sin2.gubun=2, '비', '') as '구분2', sin2.mcode as '축원번호2', sin2.daeju as '대주2', sin2.irum as '생일자이름2', sin2.yy as '생년2', sin2.mm as '월2', sin2.dd as '일2', sin2.pm as '음양2', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이2', sin1.ddd as 'DDD2', sin1.phone1 as '전화번호2', if(sin1.addbm='1', 'X', '') as '주소불명2', concat(sin1.juso, ' ', sin1.bunji) as '주소2', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화2', sin1.bigo as '비고2', sin2.rcode as '신도번호2' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode) Sin inner join haengsa Hs on Sin.신도번호2 = Hs.rcode where Sin.구분2 = '' and Sin.주소불명2 = '' and Hs.hnum = '" + hnum + "' and Sin.음양2 = '윤' and Sin.월2 * 100 + Sin.일2 >= " + yy1 + " and Sin.월2 * 100 + Sin.일2 <= " + yy2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " or Sin.구분2 = '' and Sin.주소불명2 = '' and Hs.hnum = '" + hnum + "' and Sin.음양2 = '양' and Sin.월2 * 100 + Sin.일2 >= " + ym1 + " and Sin.월2 * 100 + Sin.일2 <= " + ym2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " " + ORDER;
				}
				else if (radioButton3.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by Sin.축원번호2";
					qry2 = "";
					qry2 = "select 구분2 as '구분', 축원번호2 as '축원번호', 대주2 as '대주', 생일자이름2 as '생일자이름', 생년2 as '생년', 월2 as '월', 일2 as '일', 음양2 as '음양', 나이2 as '나이', DDD2 as 'DDD', 전화번호2 as '전화번호', 주소불명2 as '주소불명', 주소2 as '주소', 휴대전화2 as '휴대전화', 비고2 as '비고' from (select if(sin2.gubun=2, '비', '') as '구분2', sin2.mcode as '축원번호2', sin2.daeju as '대주2', sin2.irum as '생일자이름2', sin2.yy as '생년2', sin2.mm as '월2', sin2.dd as '일2', sin2.pm as '음양2', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이2', sin1.ddd as 'DDD2', sin1.phone1 as '전화번호2', if(sin1.addbm='1', 'X', '') as '주소불명2', concat(sin1.juso, ' ', sin1.bunji) as '주소2', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화2', sin1.bigo as '비고2', sin2.rcode as '신도번호2' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode) Sin inner join haengsa Hs on Sin.신도번호2 = Hs.rcode where Sin.구분2 = '' and Sin.주소불명2 = '' and Hs.hnum = '" + hnum + "' and Sin.음양2 = '윤' and Sin.월2 * 100 + Sin.일2 >= " + yy1 + " and Sin.월2 * 100 + Sin.일2 <= " + yy2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " or Sin.구분2 = '' and Sin.주소불명2 = '' and Hs.hnum = '" + hnum + "' and Sin.음양2 = '양' and Sin.월2 * 100 + Sin.일2 >= " + ym1 + " and Sin.월2 * 100 + Sin.일2 <= " + ym2 + " and Sin.나이2 >= " + Nai1 + " and Sin.나이2 <= " + Nai2 + " " + ORDER;
				}
			}
			else if (radioButton10.Checked)
			{
				if (radioButton1.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.pm, sin2.mm * 1 asc, sin2.dd * 1 asc";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') or sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') " + ORDER;
				}
				else if (radioButton2.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.irum";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') or sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') " + ORDER;
				}
				else if (radioButton3.Checked)
				{
					dataGridView1.DataSource = "";
					ORDER = "order by sin2.mcode";
					qry2 = "";
					qry2 = "select if(sin2.gubun=2, '비', '') as '구분', sin2.mcode as '축원번호', sin2.daeju as '대주', sin2.irum as '생일자이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(cast(sin2.nai as int) > 1900, sin2.age, '') as '나이', sin1.ddd as 'DDD', sin1.phone1 as '전화번호', if(sin1.addbm='1', 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', sin1.bigo as '비고' from sindo2_vw1 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.pm = '윤' and sin2.mm * 100 + sin2.dd >= " + yy1 + " and sin2.mm * 100 + sin2.dd <= " + yy2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') or sin2.pm = '양' and sin2.mm * 100 + sin2.dd >= " + ym1 + " and sin2.mm * 100 + sin2.dd <= " + ym2 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') >= " + Nai1 + " and if (cast(sin2.nai as int) > 1900, sin2.age, '0') <= " + Nai2 + " and sin2.mcode in (select mcode from haengsa where hnum = '" + hnum + "') " + ORDER;
				}
			}
		}

		private void DGVFLoad1()
		{
			dataGridView1.DataSource = dbc.GetDataAll(qry2);
			dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView1.ColumnHeadersHeight = 30;
			dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView1.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView1.Columns[11].HeaderText = "";
			dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[8].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[9].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[10].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[11].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[12].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[13].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[14].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[0].Width = 50;
			dataGridView1.Columns[1].Width = 100;
			dataGridView1.Columns[2].Width = 120;
			dataGridView1.Columns[3].Width = 120;
			dataGridView1.Columns[4].Width = 50;
			dataGridView1.Columns[5].Width = 50;
			dataGridView1.Columns[6].Width = 50;
			dataGridView1.Columns[7].Width = 50;
			dataGridView1.Columns[8].Width = 50;
			dataGridView1.Columns[9].Width = 50;
			dataGridView1.Columns[10].Width = 100;
			dataGridView1.Columns[11].Width = 30;
			if (dataGridView1.RowCount >= 26)
			{
				dataGridView1.Columns[12].Width = 392;
			}
			else
			{
				dataGridView1.Columns[12].Width = 409;
			}
			dataGridView1.Columns[13].Width = 120;
			dataGridView1.Columns[14].Width = 200;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			panel1.Visible = true;
			comboBox2.SelectedIndex = 1;
			comboBox5.Items.Clear();
			comboBox5.Items.AddRange(dbc.Hname());
			comboBox5.SelectedIndex = 0;
			button5.Select();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			int selectedIndex = main.tabControl1.SelectedIndex;
			string text = main.tabControl1.TabPages[selectedIndex].Text;
			if (text == "생일관리")
			{
				Main.lblc4 = 0;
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

		private void button6_Click(object sender, EventArgs e)
		{
			panel1.Visible = false;
		}

		private void button5_Click(object sender, EventArgs e)
		{
			int num = Convert.ToInt32(textBox1.Text);
			int num2 = Convert.ToInt32(textBox2.Text);
			int num3 = Convert.ToInt32(textBox3.Text);
			string text = "";
			string text2 = "";
			int num4 = 0;
			int num5 = 0;
			if (num > 0 && num <= 12)
			{
				if (num2 > 0 && num2 <= 31)
				{
					if (num3 > 0 && num3 <= 31)
					{
						switch (comboBox2.SelectedIndex)
						{
						case 0:
							text = comboBox1.Text + "-" + num.ToString("D2") + "-" + num2.ToString("D2");
							text2 = comboBox1.Text + "-" + num.ToString("D2") + "-" + num3.ToString("D2");
							qry2 = "";
							qry2 = "select count(*) from yymmdd where pymd = '" + text + "'";
							num4 = Convert.ToInt32(dbc.GetDataValue(qry2));
							qry2 = "";
							qry2 = "select count(*) from yymmdd where pymd = '" + text2 + "'";
							num5 = Convert.ToInt32(dbc.GetDataValue(qry2));
							break;
						case 1:
							text = comboBox1.Text + "-" + num.ToString("D2") + "-" + num2.ToString("D2");
							text2 = comboBox1.Text + "-" + num.ToString("D2") + "-" + num3.ToString("D2");
							qry2 = "";
							qry2 = "select count(*) from yymmdd where pmgb = '*' and concat(myyy, '-', lpad(trim(mmmm), 2, '0'), '-', lpad(trim(mddd), 2, '0')) = '" + text + "'";
							num4 = Convert.ToInt32(dbc.GetDataValue(qry2));
							qry2 = "";
							qry2 = "select count(*) from yymmdd where pmgb = '*' and concat(myyy, '-', lpad(trim(mmmm), 2, '0'), '-', lpad(trim(mddd), 2, '0')) = '" + text2 + "'";
							num5 = Convert.ToInt32(dbc.GetDataValue(qry2));
							break;
						case 2:
							text = comboBox1.Text + "-" + num.ToString("D2") + "-" + num2.ToString("D2");
							text2 = comboBox1.Text + "-" + num.ToString("D2") + "-" + num3.ToString("D2");
							qry2 = "";
							qry2 = "select count(*) from yymmdd where pmgb = '' and concat(myyy, '-', lpad(trim(mmmm), 2, '0'), '-', lpad(trim(mddd), 2, '0')) = '" + text + "'";
							num4 = Convert.ToInt32(dbc.GetDataValue(qry2));
							qry2 = "";
							qry2 = "select count(*) from yymmdd where pmgb = '' and concat(myyy, '-', lpad(trim(mmmm), 2, '0'), '-', lpad(trim(mddd), 2, '0')) = '" + text2 + "'";
							num5 = Convert.ToInt32(dbc.GetDataValue(qry2));
							break;
						}
						if (num4 > 0 && num5 > 0)
						{
							switch (comboBox2.SelectedIndex)
							{
							case 0:
							{
								yyYy1 = Convert.ToInt32(comboBox1.Text);
								yyMm1 = Convert.ToInt32(textBox1.Text);
								yyDd1 = Convert.ToInt32(textBox2.Text);
								yyYy2 = Convert.ToInt32(comboBox1.Text);
								yyMm2 = Convert.ToInt32(textBox1.Text);
								yyDd2 = Convert.ToInt32(textBox3.Text);
								string text3 = dbc.yyforym(yyYy1 + "-" + yyMm1.ToString("D2") + "-" + yyDd1.ToString("D2"));
								string text4 = dbc.yyforym(yyYy2 + "-" + yyMm2.ToString("D2") + "-" + yyDd2.ToString("D2"));
								string str5 = text3;
								string str6 = text4;
								ymYy1 = Convert.ToInt32(Strings.Left(str5, 4));
								ymMm1 = Convert.ToInt32(Strings.Mid(str5, 6, 2));
								ymDd1 = Convert.ToInt32(Strings.Right(str5, 2));
								ymYy2 = Convert.ToInt32(Strings.Left(str6, 4));
								ymMm2 = Convert.ToInt32(Strings.Mid(str6, 6, 2));
								ymDd2 = Convert.ToInt32(Strings.Right(str6, 2));
								Nai1 = Convert.ToInt32(numericUpDown1.Value);
								Nai2 = Convert.ToInt32(numericUpDown2.Value);
								yy1 = yyMm1 * 100 + yyDd1;
								yy2 = yyMm2 * 100 + yyDd2;
								ym1 = ymMm1 * 100 + ymDd1;
								ym2 = ymMm2 * 100 + ymDd2;
								HP0();
								break;
							}
							case 1:
							{
								ymYy1 = Convert.ToInt32(comboBox1.Text);
								ymMm1 = Convert.ToInt32(textBox1.Text);
								ymDd1 = Convert.ToInt32(textBox2.Text);
								ymYy2 = Convert.ToInt32(comboBox1.Text);
								ymMm2 = Convert.ToInt32(textBox1.Text);
								ymDd2 = Convert.ToInt32(textBox3.Text);
								string value3 = dbc.ymforyy(ymYy1, ymMm1, ymDd1);
								string value4 = dbc.ymforyy(ymYy2, ymMm2, ymDd2);
								DateTime dateTime3 = Convert.ToDateTime(value3);
								DateTime dateTime4 = Convert.ToDateTime(value4);
								string str3 = dateTime3.ToString("yyyy-MM-dd");
								string str4 = dateTime4.ToString("yyyy-MM-dd");
								yyYy1 = Convert.ToInt32(Strings.Left(str3, 4));
								yyMm1 = Convert.ToInt32(Strings.Mid(str3, 6, 2));
								yyDd1 = Convert.ToInt32(Strings.Right(str3, 2));
								yyYy2 = Convert.ToInt32(Strings.Left(str4, 4));
								yyMm2 = Convert.ToInt32(Strings.Mid(str4, 6, 2));
								yyDd2 = Convert.ToInt32(Strings.Right(str4, 2));
								Nai1 = Convert.ToInt32(numericUpDown1.Value);
								Nai2 = Convert.ToInt32(numericUpDown2.Value);
								yy1 = yyMm1 * 100 + yyDd1;
								yy2 = yyMm2 * 100 + yyDd2;
								ym1 = ymMm1 * 100 + ymDd1;
								ym2 = ymMm2 * 100 + ymDd2;
								HP0();
								break;
							}
							case 2:
							{
								yyYy1 = Convert.ToInt32(comboBox1.Text);
								yyMm1 = Convert.ToInt32(textBox1.Text);
								yyDd1 = Convert.ToInt32(textBox2.Text);
								yyYy2 = Convert.ToInt32(comboBox1.Text);
								yyMm2 = Convert.ToInt32(textBox1.Text);
								yyDd2 = Convert.ToInt32(textBox3.Text);
								string value = dbc.ynforyy(yyYy1, yyMm1, yyDd1);
								string value2 = dbc.ynforyy(yyYy2, yyMm2, yyDd2);
								DateTime dateTime = Convert.ToDateTime(value);
								DateTime dateTime2 = Convert.ToDateTime(value2);
								string str = dateTime.ToString("yyyy-MM-dd");
								string str2 = dateTime2.ToString("yyyy-MM-dd");
								ymYy1 = Convert.ToInt32(Strings.Left(str, 4));
								ymMm1 = Convert.ToInt32(Strings.Mid(str, 6, 2));
								ymDd1 = Convert.ToInt32(Strings.Right(str, 2));
								ymYy2 = Convert.ToInt32(Strings.Left(str2, 4));
								ymMm2 = Convert.ToInt32(Strings.Mid(str2, 6, 2));
								ymDd2 = Convert.ToInt32(Strings.Right(str2, 2));
								Nai1 = Convert.ToInt32(numericUpDown1.Value);
								Nai2 = Convert.ToInt32(numericUpDown2.Value);
								yy1 = yyMm1 * 100 + yyDd1;
								yy2 = yyMm2 * 100 + yyDd2;
								ym1 = ymMm1 * 100 + ymDd1;
								ym2 = ymMm2 * 100 + ymDd2;
								HPYUN0();
								break;
							}
							}
							lbl1.Text = comboBox2.Text + "   " + num + "-" + num2;
							lbl2.Text = num3.ToString();
							lbl3.Text = numericUpDown1.Value.ToString();
							lbl4.Text = numericUpDown2.Value.ToString();
							lbl5.Text = "총 " + dataGridView1.RowCount + "명";
						}
						else
						{
							MessageBox.Show("지정된 날짜의 범위를 벗어났습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						}
					}
					else
					{
						MessageBox.Show("지정된 날짜의 범위를 벗어났습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
				}
				else
				{
					MessageBox.Show("지정된 날짜의 범위를 벗어났습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			else
			{
				MessageBox.Show("지정된 날짜의 범위를 벗어났습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton4.Checked)
			{
				ORDER = "order by sin2.pm, sin2.mm * 1 asc, sin2.dd * 1 asc";
			}
			else if (radioButton5.Checked)
			{
				ORDER = "order by Sin.음양2, Sin.월2 * 1 asc, Sin.일2 * 1 asc";
			}
			HP0();
		}

		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton4.Checked)
			{
				ORDER = "order by sin2.irum";
			}
			else if (radioButton5.Checked)
			{
				ORDER = "order by sin2.생일자이름2";
			}
			HP0();
		}

		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton4.Checked)
			{
				ORDER = "order by sin2.mcode";
			}
			else if (radioButton5.Checked)
			{
				ORDER = "order by sin2.축원번호2";
			}
			HP0();
		}

		private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
		{
			comboBox7.SelectedIndex = comboBox6.SelectedIndex;
			hnum = Convert.ToInt32(comboBox7.Text);
			smsHNUM = hnum;
		}

		private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
		{
			h_name = comboBox5.Text;
			comboBox6.Items.Clear();
			comboBox6.Items.AddRange(dbc.yy_htitle(h_name));
			comboBox6.DropDownHeight = 212;
			comboBox7.Items.Clear();
			comboBox7.Items.AddRange(dbc.yy_hnum(h_name));
			comboBox7.DropDownHeight = 212;
			if (comboBox6.Items.Count > 0)
			{
				comboBox6.SelectedIndex = 0;
			}
		}

		private void radioButton4_CheckedChanged(object sender, EventArgs e)
		{
			groupBox1.Visible = false;
			groupBox2.Visible = false;
		}

		private void radioButton5_CheckedChanged(object sender, EventArgs e)
		{
			groupBox1.Visible = false;
			groupBox2.Visible = true;
		}

		private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
		{
		}

		private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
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
			this.panel3 = new System.Windows.Forms.Panel();
			this.label18 = new System.Windows.Forms.Label();
			this.label19 = new System.Windows.Forms.Label();
			this.button8 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.comboBox9 = new System.Windows.Forms.ComboBox();
			this.label21 = new System.Windows.Forms.Label();
			this.comboBox8 = new System.Windows.Forms.ComboBox();
			this.label20 = new System.Windows.Forms.Label();
			this.textBox11 = new System.Windows.Forms.TextBox();
			this.textBox10 = new System.Windows.Forms.TextBox();
			this.txtDay2 = new System.Windows.Forms.TextBox();
			this.txtMonth2 = new System.Windows.Forms.TextBox();
			this.txtYear2 = new System.Windows.Forms.TextBox();
			this.txtDay1 = new System.Windows.Forms.TextBox();
			this.txtMonth1 = new System.Windows.Forms.TextBox();
			this.txtYear1 = new System.Windows.Forms.TextBox();
			this.label17 = new System.Windows.Forms.Label();
			this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
			this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			this.label14 = new System.Windows.Forms.Label();
			this.label13 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.comboBox7 = new System.Windows.Forms.ComboBox();
			this.radioButton10 = new System.Windows.Forms.RadioButton();
			this.radioButton9 = new System.Windows.Forms.RadioButton();
			this.label15 = new System.Windows.Forms.Label();
			this.comboBox6 = new System.Windows.Forms.ComboBox();
			this.label16 = new System.Windows.Forms.Label();
			this.comboBox5 = new System.Windows.Forms.ComboBox();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.button6 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.radioButton6 = new System.Windows.Forms.RadioButton();
			this.radioButton8 = new System.Windows.Forms.RadioButton();
			this.radioButton7 = new System.Windows.Forms.RadioButton();
			this.radioButton5 = new System.Windows.Forms.RadioButton();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.comboBox2 = new System.Windows.Forms.ComboBox();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.label6 = new System.Windows.Forms.Label();
			this.button4 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.lbl5 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.lbl4 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.lbl3 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lbl2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.lbl1 = new System.Windows.Forms.Label();
			this.button9 = new System.Windows.Forms.Button();
			this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
			this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
			this.panel3.SuspendLayout();
			this.panel1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown2).BeginInit();
			base.SuspendLayout();
			this.panel3.AutoScroll = true;
			this.panel3.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.label18);
			this.panel3.Controls.Add(this.label19);
			this.panel3.Font = new System.Drawing.Font("굴림", 10f);
			this.panel3.Location = new System.Drawing.Point(700, 376);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(200, 100);
			this.panel3.TabIndex = 100;
			this.panel3.Visible = false;
			this.label18.AutoSize = true;
			this.label18.Font = new System.Drawing.Font("굴림", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label18.Location = new System.Drawing.Point(13, 51);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(173, 16);
			this.label18.TabIndex = 1;
			this.label18.Text = "잠시만 기다려주세요.";
			this.label19.AutoSize = true;
			this.label19.Font = new System.Drawing.Font("굴림", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label19.Location = new System.Drawing.Point(13, 30);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(173, 16);
			this.label19.TabIndex = 0;
			this.label19.Text = "엑셀로 저장중입니다.";
			this.button8.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button8.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button8.FlatAppearance.BorderSize = 3;
			this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button8.Font = new System.Drawing.Font("굴림", 10f);
			this.button8.ForeColor = System.Drawing.Color.White;
			this.button8.Location = new System.Drawing.Point(1395, 48);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(86, 31);
			this.button8.TabIndex = 99;
			this.button8.Text = "Excel변환";
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.button8_Click);
			this.button7.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button7.FlatAppearance.BorderSize = 3;
			this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button7.Font = new System.Drawing.Font("굴림", 10f);
			this.button7.ForeColor = System.Drawing.Color.White;
			this.button7.Location = new System.Drawing.Point(1310, 48);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(81, 31);
			this.button7.TabIndex = 98;
			this.button7.Text = "SMS전송";
			this.button7.UseVisualStyleBackColor = false;
			this.button7.Click += new System.EventHandler(this.button7_Click);
			this.panel1.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.numericUpDown2);
			this.panel1.Controls.Add(this.numericUpDown1);
			this.panel1.Controls.Add(this.comboBox9);
			this.panel1.Controls.Add(this.label21);
			this.panel1.Controls.Add(this.comboBox8);
			this.panel1.Controls.Add(this.label20);
			this.panel1.Controls.Add(this.textBox11);
			this.panel1.Controls.Add(this.textBox10);
			this.panel1.Controls.Add(this.txtDay2);
			this.panel1.Controls.Add(this.txtMonth2);
			this.panel1.Controls.Add(this.txtYear2);
			this.panel1.Controls.Add(this.txtDay1);
			this.panel1.Controls.Add(this.txtMonth1);
			this.panel1.Controls.Add(this.txtYear1);
			this.panel1.Controls.Add(this.label17);
			this.panel1.Controls.Add(this.dateTimePicker2);
			this.panel1.Controls.Add(this.dateTimePicker1);
			this.panel1.Controls.Add(this.label14);
			this.panel1.Controls.Add(this.label13);
			this.panel1.Controls.Add(this.label12);
			this.panel1.Controls.Add(this.groupBox2);
			this.panel1.Controls.Add(this.label11);
			this.panel1.Controls.Add(this.label10);
			this.panel1.Controls.Add(this.label9);
			this.panel1.Controls.Add(this.label8);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.button6);
			this.panel1.Controls.Add(this.button5);
			this.panel1.Controls.Add(this.groupBox1);
			this.panel1.Controls.Add(this.radioButton5);
			this.panel1.Controls.Add(this.radioButton4);
			this.panel1.Controls.Add(this.textBox3);
			this.panel1.Controls.Add(this.textBox2);
			this.panel1.Controls.Add(this.textBox1);
			this.panel1.Controls.Add(this.comboBox2);
			this.panel1.Controls.Add(this.comboBox1);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.panel1.Location = new System.Drawing.Point(909, 84);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(655, 624);
			this.panel1.TabIndex = 97;
			this.panel1.Visible = false;
			this.comboBox9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox9.FormattingEnabled = true;
			this.comboBox9.Items.AddRange(new object[2] { "제외", "포함" });
			this.comboBox9.Location = new System.Drawing.Point(530, 115);
			this.comboBox9.Name = "comboBox9";
			this.comboBox9.Size = new System.Drawing.Size(60, 29);
			this.comboBox9.TabIndex = 19;
			this.comboBox9.SelectedIndexChanged += new System.EventHandler(this.comboBox9_SelectedIndexChanged);
			this.label21.AutoSize = true;
			this.label21.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label21.Location = new System.Drawing.Point(450, 119);
			this.label21.Name = "label21";
			this.label21.Size = new System.Drawing.Size(74, 21);
			this.label21.TabIndex = 18;
			this.label21.Text = "주소불명";
			this.comboBox8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox8.FormattingEnabled = true;
			this.comboBox8.Items.AddRange(new object[2] { "제외", "포함" });
			this.comboBox8.Location = new System.Drawing.Point(384, 115);
			this.comboBox8.Name = "comboBox8";
			this.comboBox8.Size = new System.Drawing.Size(60, 29);
			this.comboBox8.TabIndex = 17;
			this.comboBox8.SelectedIndexChanged += new System.EventHandler(this.comboBox8_SelectedIndexChanged);
			this.label20.AutoSize = true;
			this.label20.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label20.Location = new System.Drawing.Point(320, 119);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(58, 21);
			this.label20.TabIndex = 16;
			this.label20.Text = "비신도";
			this.textBox11.Font = new System.Drawing.Font("굴림", 10f);
			this.textBox11.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox11.Location = new System.Drawing.Point(180, 514);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new System.Drawing.Size(50, 23);
			this.textBox11.TabIndex = 33;
			this.textBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox11.Visible = false;
			this.textBox10.Font = new System.Drawing.Font("굴림", 10f);
			this.textBox10.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox10.Location = new System.Drawing.Point(124, 514);
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new System.Drawing.Size(50, 23);
			this.textBox10.TabIndex = 32;
			this.textBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox10.Visible = false;
			this.txtDay2.Font = new System.Drawing.Font("굴림", 10f);
			this.txtDay2.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.txtDay2.Location = new System.Drawing.Point(180, 473);
			this.txtDay2.Name = "txtDay2";
			this.txtDay2.Size = new System.Drawing.Size(50, 23);
			this.txtDay2.TabIndex = 31;
			this.txtDay2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtDay2.Visible = false;
			this.txtMonth2.Font = new System.Drawing.Font("굴림", 10f);
			this.txtMonth2.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.txtMonth2.Location = new System.Drawing.Point(124, 473);
			this.txtMonth2.Name = "txtMonth2";
			this.txtMonth2.Size = new System.Drawing.Size(50, 23);
			this.txtMonth2.TabIndex = 30;
			this.txtMonth2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtMonth2.Visible = false;
			this.txtYear2.Font = new System.Drawing.Font("굴림", 10f);
			this.txtYear2.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.txtYear2.Location = new System.Drawing.Point(59, 473);
			this.txtYear2.Name = "txtYear2";
			this.txtYear2.Size = new System.Drawing.Size(50, 23);
			this.txtYear2.TabIndex = 29;
			this.txtYear2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtYear2.Visible = false;
			this.txtDay1.Font = new System.Drawing.Font("굴림", 10f);
			this.txtDay1.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.txtDay1.Location = new System.Drawing.Point(180, 444);
			this.txtDay1.Name = "txtDay1";
			this.txtDay1.Size = new System.Drawing.Size(50, 23);
			this.txtDay1.TabIndex = 28;
			this.txtDay1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtDay1.Visible = false;
			this.txtMonth1.Font = new System.Drawing.Font("굴림", 10f);
			this.txtMonth1.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.txtMonth1.Location = new System.Drawing.Point(124, 444);
			this.txtMonth1.Name = "txtMonth1";
			this.txtMonth1.Size = new System.Drawing.Size(50, 23);
			this.txtMonth1.TabIndex = 27;
			this.txtMonth1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtMonth1.Visible = false;
			this.txtYear1.Font = new System.Drawing.Font("굴림", 10f);
			this.txtYear1.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.txtYear1.Location = new System.Drawing.Point(59, 444);
			this.txtYear1.Name = "txtYear1";
			this.txtYear1.Size = new System.Drawing.Size(50, 23);
			this.txtYear1.TabIndex = 26;
			this.txtYear1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.txtYear1.Visible = false;
			this.label17.AutoSize = true;
			this.label17.Font = new System.Drawing.Font("HY견고딕", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label17.Location = new System.Drawing.Point(205, 553);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(27, 24);
			this.label17.TabIndex = 35;
			this.label17.Text = "~";
			this.label17.Visible = false;
			this.dateTimePicker2.Location = new System.Drawing.Point(234, 554);
			this.dateTimePicker2.Name = "dateTimePicker2";
			this.dateTimePicker2.Size = new System.Drawing.Size(183, 29);
			this.dateTimePicker2.TabIndex = 36;
			this.dateTimePicker2.Visible = false;
			this.dateTimePicker2.ValueChanged += new System.EventHandler(this.dateTimePicker2_ValueChanged);
			this.dateTimePicker1.Location = new System.Drawing.Point(20, 554);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(183, 29);
			this.dateTimePicker1.TabIndex = 34;
			this.dateTimePicker1.Visible = false;
			this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label14.Location = new System.Drawing.Point(256, 119);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(58, 21);
			this.label14.TabIndex = 15;
			this.label14.Text = "세까지";
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label13.Location = new System.Drawing.Point(130, 119);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(58, 21);
			this.label13.TabIndex = 13;
			this.label13.Text = "세에서";
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label12.Location = new System.Drawing.Point(20, 119);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(42, 21);
			this.label12.TabIndex = 11;
			this.label12.Text = "나이";
			this.groupBox2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.groupBox2.Controls.Add(this.comboBox7);
			this.groupBox2.Controls.Add(this.radioButton10);
			this.groupBox2.Controls.Add(this.radioButton9);
			this.groupBox2.Controls.Add(this.label15);
			this.groupBox2.Controls.Add(this.comboBox6);
			this.groupBox2.Controls.Add(this.label16);
			this.groupBox2.Controls.Add(this.comboBox5);
			this.groupBox2.Location = new System.Drawing.Point(210, 197);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(380, 167);
			this.groupBox2.TabIndex = 23;
			this.groupBox2.TabStop = false;
			this.groupBox2.Visible = false;
			this.comboBox7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox7.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox7.FormattingEnabled = true;
			this.comboBox7.Location = new System.Drawing.Point(200, 86);
			this.comboBox7.Name = "comboBox7";
			this.comboBox7.Size = new System.Drawing.Size(100, 29);
			this.comboBox7.TabIndex = 4;
			this.comboBox7.Visible = false;
			this.radioButton10.AutoSize = true;
			this.radioButton10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton10.Location = new System.Drawing.Point(6, 55);
			this.radioButton10.Name = "radioButton10";
			this.radioButton10.Size = new System.Drawing.Size(103, 25);
			this.radioButton10.TabIndex = 1;
			this.radioButton10.Text = "회원+가족";
			this.radioButton10.UseVisualStyleBackColor = true;
			this.radioButton9.AutoSize = true;
			this.radioButton9.Checked = true;
			this.radioButton9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton9.Location = new System.Drawing.Point(6, 22);
			this.radioButton9.Name = "radioButton9";
			this.radioButton9.Size = new System.Drawing.Size(76, 25);
			this.radioButton9.TabIndex = 0;
			this.radioButton9.TabStop = true;
			this.radioButton9.Text = "회원만";
			this.radioButton9.UseVisualStyleBackColor = true;
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label15.Location = new System.Drawing.Point(6, 88);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(84, 21);
			this.label15.TabIndex = 2;
			this.label15.Text = "행사분류 :";
			this.comboBox6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox6.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox6.FormattingEnabled = true;
			this.comboBox6.Location = new System.Drawing.Point(94, 123);
			this.comboBox6.Name = "comboBox6";
			this.comboBox6.Size = new System.Drawing.Size(270, 29);
			this.comboBox6.TabIndex = 6;
			this.comboBox6.SelectedIndexChanged += new System.EventHandler(this.comboBox6_SelectedIndexChanged);
			this.label16.AutoSize = true;
			this.label16.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label16.Location = new System.Drawing.Point(6, 125);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(80, 21);
			this.label16.TabIndex = 5;
			this.label16.Text = "행 사 명 :";
			this.comboBox5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox5.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox5.FormattingEnabled = true;
			this.comboBox5.Location = new System.Drawing.Point(94, 86);
			this.comboBox5.Name = "comboBox5";
			this.comboBox5.Size = new System.Drawing.Size(100, 29);
			this.comboBox5.TabIndex = 3;
			this.comboBox5.SelectedIndexChanged += new System.EventHandler(this.comboBox5_SelectedIndexChanged);
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label11.Location = new System.Drawing.Point(500, 62);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(58, 21);
			this.label11.TabIndex = 10;
			this.label11.Text = "일까지";
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label10.Location = new System.Drawing.Point(379, 62);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(58, 21);
			this.label10.TabIndex = 8;
			this.label10.Text = "일부터";
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label9.Location = new System.Drawing.Point(290, 62);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(26, 21);
			this.label9.TabIndex = 6;
			this.label9.Text = "월";
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label8.Location = new System.Drawing.Point(135, 62);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(26, 21);
			this.label8.TabIndex = 3;
			this.label8.Text = "년";
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label7.Location = new System.Drawing.Point(20, 62);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(42, 21);
			this.label7.TabIndex = 1;
			this.label7.Text = "음력";
			this.button6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button6.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.FlatAppearance.BorderSize = 0;
			this.button6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button6.ForeColor = System.Drawing.Color.Black;
			this.button6.Location = new System.Drawing.Point(510, 375);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(80, 40);
			this.button6.TabIndex = 25;
			this.button6.Text = "종 료";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.button5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.FlatAppearance.BorderSize = 0;
			this.button5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(287, 375);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(220, 40);
			this.button5.TabIndex = 24;
			this.button5.Text = "현재의 조건으로 다시 찾기";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.groupBox1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.groupBox1.Controls.Add(this.radioButton6);
			this.groupBox1.Controls.Add(this.radioButton8);
			this.groupBox1.Controls.Add(this.radioButton7);
			this.groupBox1.Location = new System.Drawing.Point(23, 197);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(567, 167);
			this.groupBox1.TabIndex = 22;
			this.groupBox1.TabStop = false;
			this.groupBox1.Visible = false;
			this.radioButton6.AutoSize = true;
			this.radioButton6.Checked = true;
			this.radioButton6.Location = new System.Drawing.Point(6, 22);
			this.radioButton6.Name = "radioButton6";
			this.radioButton6.Size = new System.Drawing.Size(114, 25);
			this.radioButton6.TabIndex = 0;
			this.radioButton6.TabStop = true;
			this.radioButton6.Text = "비신도 제외";
			this.radioButton6.UseVisualStyleBackColor = true;
			this.radioButton8.AutoSize = true;
			this.radioButton8.Location = new System.Drawing.Point(6, 88);
			this.radioButton8.Name = "radioButton8";
			this.radioButton8.Size = new System.Drawing.Size(184, 25);
			this.radioButton8.TabIndex = 2;
			this.radioButton8.Text = "비신도/주소불명 포함";
			this.radioButton8.UseVisualStyleBackColor = true;
			this.radioButton7.AutoSize = true;
			this.radioButton7.Location = new System.Drawing.Point(6, 55);
			this.radioButton7.Name = "radioButton7";
			this.radioButton7.Size = new System.Drawing.Size(114, 25);
			this.radioButton7.TabIndex = 1;
			this.radioButton7.Text = "비신도 포함";
			this.radioButton7.UseVisualStyleBackColor = true;
			this.radioButton5.AutoSize = true;
			this.radioButton5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton5.Location = new System.Drawing.Point(210, 173);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new System.Drawing.Size(108, 25);
			this.radioButton5.TabIndex = 21;
			this.radioButton5.Text = "행사회원만";
			this.radioButton5.UseVisualStyleBackColor = true;
			this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton5_CheckedChanged);
			this.radioButton4.AutoSize = true;
			this.radioButton4.Checked = true;
			this.radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton4.Location = new System.Drawing.Point(23, 173);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(182, 25);
			this.radioButton4.TabIndex = 20;
			this.radioButton4.TabStop = true;
			this.radioButton4.Text = "전체신도(비신도제외)";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox3.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox3.Location = new System.Drawing.Point(448, 58);
			this.textBox3.MaxLength = 2;
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(50, 29);
			this.textBox3.TabIndex = 9;
			this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox3_KeyDown);
			this.textBox3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox3_KeyPress);
			this.textBox3.Leave += new System.EventHandler(this.textBox3_Leave);
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox2.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox2.Location = new System.Drawing.Point(327, 58);
			this.textBox2.MaxLength = 2;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(50, 29);
			this.textBox2.TabIndex = 7;
			this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox2_KeyDown);
			this.textBox2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
			this.textBox2.Leave += new System.EventHandler(this.textBox2_Leave);
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.textBox1.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox1.Location = new System.Drawing.Point(238, 58);
			this.textBox1.MaxLength = 2;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(50, 29);
			this.textBox1.TabIndex = 5;
			this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.textBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
			this.textBox1.Leave += new System.EventHandler(this.textBox1_Leave);
			this.comboBox2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox2.FormattingEnabled = true;
			this.comboBox2.Items.AddRange(new object[3] { "양력", "음력", "윤달" });
			this.comboBox2.Location = new System.Drawing.Point(172, 59);
			this.comboBox2.Name = "comboBox2";
			this.comboBox2.Size = new System.Drawing.Size(60, 29);
			this.comboBox2.TabIndex = 4;
			this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Location = new System.Drawing.Point(68, 59);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(65, 29);
			this.comboBox1.TabIndex = 2;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 14f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(10, 10);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(152, 25);
			this.label6.TabIndex = 0;
			this.label6.Text = "생일자 조건설정";
			this.button4.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button4.FlatAppearance.BorderSize = 3;
			this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button4.Font = new System.Drawing.Font("굴림", 10f);
			this.button4.ForeColor = System.Drawing.Color.White;
			this.button4.Location = new System.Drawing.Point(1484, 48);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(80, 31);
			this.button4.TabIndex = 96;
			this.button4.Text = "종 료";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.button3.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button3.FlatAppearance.BorderSize = 3;
			this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button3.Font = new System.Drawing.Font("굴림", 10f);
			this.button3.ForeColor = System.Drawing.Color.White;
			this.button3.Location = new System.Drawing.Point(1395, 48);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(80, 31);
			this.button3.TabIndex = 95;
			this.button3.Text = "축원보기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Visible = false;
			this.button2.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button2.FlatAppearance.BorderSize = 3;
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.Font = new System.Drawing.Font("굴림", 10f);
			this.button2.ForeColor = System.Drawing.Color.White;
			this.button2.Location = new System.Drawing.Point(1192, 48);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(115, 31);
			this.button2.TabIndex = 94;
			this.button2.Text = "조건 다시 설정";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button1.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button1.FlatAppearance.BorderSize = 3;
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.Font = new System.Drawing.Font("굴림", 10f);
			this.button1.ForeColor = System.Drawing.Color.White;
			this.button1.Location = new System.Drawing.Point(909, 48);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(280, 31);
			this.button1.TabIndex = 93;
			this.button1.Text = "생일축원, 우편봉투, 명부, 축하편지 인쇄";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(12, 84);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(1552, 624);
			this.dataGridView1.TabIndex = 92;
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.radioButton3.AutoSize = true;
			this.radioButton3.BackColor = System.Drawing.Color.Transparent;
			this.radioButton3.Location = new System.Drawing.Point(158, 49);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(97, 23);
			this.radioButton3.TabIndex = 91;
			this.radioButton3.Text = "축원번호순";
			this.radioButton3.UseVisualStyleBackColor = false;
			this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
			this.radioButton1.AutoSize = true;
			this.radioButton1.BackColor = System.Drawing.Color.Transparent;
			this.radioButton1.Checked = true;
			this.radioButton1.Location = new System.Drawing.Point(12, 49);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(69, 23);
			this.radioButton1.TabIndex = 89;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "생일순";
			this.radioButton1.UseVisualStyleBackColor = false;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
			this.radioButton2.AutoSize = true;
			this.radioButton2.BackColor = System.Drawing.Color.Transparent;
			this.radioButton2.Location = new System.Drawing.Point(85, 49);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(69, 23);
			this.radioButton2.TabIndex = 90;
			this.radioButton2.Text = "성명순";
			this.radioButton2.UseVisualStyleBackColor = false;
			this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
			this.lbl5.AutoSize = true;
			this.lbl5.BackColor = System.Drawing.Color.Transparent;
			this.lbl5.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.lbl5.Location = new System.Drawing.Point(536, 9);
			this.lbl5.Name = "lbl5";
			this.lbl5.Size = new System.Drawing.Size(50, 19);
			this.lbl5.TabIndex = 26;
			this.lbl5.Text = "총 0명";
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label5.Location = new System.Drawing.Point(404, 9);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(126, 19);
			this.label5.TabIndex = 25;
			this.label5.Text = "세 사이 신도들 만)";
			this.lbl4.BackColor = System.Drawing.Color.Transparent;
			this.lbl4.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.lbl4.Location = new System.Drawing.Point(380, 9);
			this.lbl4.Name = "lbl4";
			this.lbl4.Size = new System.Drawing.Size(25, 17);
			this.lbl4.TabIndex = 24;
			this.lbl4.Text = "99";
			this.lbl4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label4.Location = new System.Drawing.Point(330, 9);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(38, 19);
			this.label4.TabIndex = 23;
			this.label4.Text = "세 ~";
			this.lbl3.BackColor = System.Drawing.Color.Transparent;
			this.lbl3.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.lbl3.Location = new System.Drawing.Point(306, 9);
			this.lbl3.Name = "lbl3";
			this.lbl3.Size = new System.Drawing.Size(25, 17);
			this.lbl3.TabIndex = 22;
			this.lbl3.Text = "1";
			this.lbl3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label3.Location = new System.Drawing.Point(252, 9);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(41, 19);
			this.label3.TabIndex = 21;
			this.label3.Text = "(나이";
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label2.Location = new System.Drawing.Point(192, 9);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(56, 19);
			this.label2.TabIndex = 20;
			this.label2.Text = "일 까지";
			this.lbl2.AutoSize = true;
			this.lbl2.BackColor = System.Drawing.Color.Transparent;
			this.lbl2.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.lbl2.Location = new System.Drawing.Point(167, 9);
			this.lbl2.Name = "lbl2";
			this.lbl2.Size = new System.Drawing.Size(25, 19);
			this.lbl2.TabIndex = 19;
			this.lbl2.Text = "10";
			this.lbl2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label1.Location = new System.Drawing.Point(101, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(56, 19);
			this.label1.TabIndex = 18;
			this.label1.Text = "일 부터";
			this.lbl1.AutoSize = true;
			this.lbl1.BackColor = System.Drawing.Color.Transparent;
			this.lbl1.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.lbl1.Location = new System.Drawing.Point(12, 9);
			this.lbl1.Name = "lbl1";
			this.lbl1.Size = new System.Drawing.Size(72, 19);
			this.lbl1.TabIndex = 17;
			this.lbl1.Text = "음력   6.1";
			this.lbl1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.button9.BackColor = System.Drawing.Color.FromArgb(53, 156, 231);
			this.button9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button9.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(7, 122, 202);
			this.button9.FlatAppearance.BorderSize = 3;
			this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button9.Font = new System.Drawing.Font("굴림", 10f);
			this.button9.ForeColor = System.Drawing.Color.White;
			this.button9.Location = new System.Drawing.Point(825, 48);
			this.button9.Name = "button9";
			this.button9.Size = new System.Drawing.Size(81, 31);
			this.button9.TabIndex = 101;
			this.button9.Text = "축원보기";
			this.button9.UseVisualStyleBackColor = false;
			this.button9.Click += new System.EventHandler(this.button9_Click);
			this.numericUpDown1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.numericUpDown1.ImeMode = System.Windows.Forms.ImeMode.Off;
			this.numericUpDown1.Location = new System.Drawing.Point(68, 116);
			this.numericUpDown1.Name = "numericUpDown1";
			this.numericUpDown1.Size = new System.Drawing.Size(60, 29);
			this.numericUpDown1.TabIndex = 12;
			this.numericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.numericUpDown1.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numericUpDown1.Leave += new System.EventHandler(this.numericUpDown1_Leave);
			this.numericUpDown2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.numericUpDown2.ImeMode = System.Windows.Forms.ImeMode.Off;
			this.numericUpDown2.Location = new System.Drawing.Point(194, 116);
			this.numericUpDown2.Name = "numericUpDown2";
			this.numericUpDown2.Size = new System.Drawing.Size(60, 29);
			this.numericUpDown2.TabIndex = 14;
			this.numericUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.numericUpDown2.Value = new decimal(new int[4] { 100, 0, 0, 0 });
			this.numericUpDown2.Leave += new System.EventHandler(this.numericUpDown2_Leave);
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1576, 743);
			base.Controls.Add(this.button9);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.button8);
			base.Controls.Add(this.button7);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.radioButton3);
			base.Controls.Add(this.radioButton1);
			base.Controls.Add(this.radioButton2);
			base.Controls.Add(this.lbl5);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.lbl4);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.lbl3);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.lbl2);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.lbl1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.MaximumSize = new System.Drawing.Size(0, 0);
			base.Name = "Hpf";
			base.Load += new System.EventHandler(this.Hpf_Load);
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown2).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
