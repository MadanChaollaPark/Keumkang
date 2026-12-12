using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class Modeum : FormClass
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		private string qry2 = "";

		private string qry3 = "";

		private string ORDER = "";

		private string TEXT1 = "";

		private string JOKWON = "";

		public static string mdName = "";

		public static int mdpIdx = 0;

		public static bool frmMdChild1 = false;

		public static bool frmSMSSend = false;

		private ArrayList McodeList1 = new ArrayList();

		private MySqlDataReader dr;

		private IContainer components;

		private GroupBox groupBox1;

		private RadioButton radioButton1;

		private RadioButton radioButton2;

		private Button button1;

		private Button button2;

		private Button button3;

		private Button button4;

		private Button button5;

		private Button button6;

		private Button button7;

		private RadioButton radioButton5;

		private RadioButton radioButton3;

		private RadioButton radioButton4;

		private TextBox textBox1;

		private ComboBox comboBox1;

		private DataGridView dataGridView1;

		private Button button8;

		private Panel panel1;

		private Label label1;

		private TextBox textBox6;

		private TextBox textBox5;

		private TextBox textBox4;

		private TextBox textBox3;

		private TextBox textBox2;

		private TextBox textBox7;

		private TextBox textBox11;

		private TextBox textBox10;

		private TextBox textBox9;

		private TextBox textBox8;

		private Label label2;

		private Label label6;

		private Label label5;

		private Label label4;

		private Label label3;

		private TextBox textBox21;

		private TextBox textBox20;

		private TextBox textBox19;

		private TextBox textBox18;

		private TextBox textBox17;

		private TextBox textBox16;

		private TextBox textBox15;

		private TextBox textBox14;

		private TextBox textBox13;

		private TextBox textBox12;

		private Button button9;

		private Label label9;

		private Label label8;

		private Label label7;

		private Button button10;

		private Button button11;

		private Button button12;

		private Button button13;

		private Panel panel3;

		private Label label13;

		private Label label12;

		private Button button14;

		private Button button15;

		private Button button16;

		private Panel panel2;

		private Panel panel4;

		private Label label10;

		private RadioButton radioButton8;

		private RadioButton radioButton7;

		private RadioButton radioButton6;

		private Panel panel5;

		private RadioButton radioButton9;

		private RadioButton radioButton10;

		private RadioButton radioButton11;

		private Panel panel9;

		private RadioButton radioButton18;

		private RadioButton radioButton19;

		private Panel panel8;

		private RadioButton radioButton16;

		private RadioButton radioButton17;

		private Panel panel7;

		private RadioButton radioButton12;

		private RadioButton radioButton15;

		private Panel panel6;

		private RadioButton radioButton13;

		private RadioButton radioButton14;

		private Button button18;

		private Button button17;

		private Panel panel30;

		private Button button19;

		private TextBox textBox22;

		private ComboBox comboBox12;

		private RadioButton radioButton96;

		private RadioButton radioButton97;

		private RadioButton radioButton98;

		private Label label30;

		private Label label31;

		private Panel panel31;

		private Button button20;

		private Button button21;

		private DataGridView dataGridView7;

		private TextBox textBox23;

		private Label label32;

		private Panel panel10;

		private TextBox textBox24;

		private Label label11;

		private Panel panel11;

		private NumericUpDown numericUpDown2;

		private Label label14;

		private NumericUpDown numericUpDown1;

		private Panel panel12;

		private DateTimePicker dateTimePicker2;

		private DateTimePicker dateTimePicker1;

		private Label label15;

		private Button button22;

		private Button button23;

		private Button button24;

		private Button button25;

		private Button button26;

		private Button button27;

		private Label label20;

		private Label label19;

		private Label label18;

		private Label label17;

		private Label label16;

		private TextBox textBox29;

		private TextBox textBox28;

		private TextBox textBox27;

		private TextBox textBox26;

		private TextBox textBox25;

		private TextBox textBox34;

		private TextBox textBox33;

		private TextBox textBox32;

		private TextBox textBox31;

		private TextBox textBox30;

		private TextBox textBox39;

		private TextBox textBox38;

		private TextBox textBox37;

		private TextBox textBox36;

		private TextBox textBox35;

		private TextBox textBox44;

		private TextBox textBox43;

		private TextBox textBox42;

		private TextBox textBox41;

		private TextBox textBox40;

		public Modeum()
		{
			InitializeComponent();
		}

		public Modeum(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private void Modeum_Load(object sender, EventArgs e)
		{
			textBox1.Focus();
			string[] array = dbc.MDname();
			button2.Text = array[0];
			button3.Text = array[1];
			button4.Text = array[2];
			button5.Text = array[3];
			button6.Text = array[4];
			button23.Text = array[5];
			button24.Text = array[6];
			button25.Text = array[7];
			button26.Text = array[8];
			button27.Text = array[9];
			comboBox1.SelectedIndex = 0;
			button1.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button1.PerformClick();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			mdName = "모두보기";
			MD0();
			button1.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = false;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			mdName = button2.Text;
			mdpIdx = 1;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			mdName = button3.Text;
			mdpIdx = 2;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void button4_Click(object sender, EventArgs e)
		{
			mdName = button4.Text;
			mdpIdx = 3;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void button5_Click(object sender, EventArgs e)
		{
			mdName = button5.Text;
			mdpIdx = 4;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			mdName = button6.Text;
			mdpIdx = 5;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void MD0()
		{
			if (radioButton1.Checked)
			{
				MD1();
				DGVFLoad1();
			}
			else if (radioButton2.Checked)
			{
				if (mdName == "모두보기")
				{
					MD2();
					DGVFLoad1();
				}
				else if (mdName == button2.Text)
				{
					MD3();
					DGVFLoad1();
				}
				else if (mdName == button3.Text)
				{
					MD4();
					DGVFLoad1();
				}
				else if (mdName == button4.Text)
				{
					MD5();
					DGVFLoad1();
				}
				else if (mdName == button5.Text)
				{
					MD6();
					DGVFLoad1();
				}
				else if (mdName == button6.Text)
				{
					MD7();
					DGVFLoad1();
				}
				else if (mdName == button23.Text)
				{
					MD8();
					DGVFLoad1();
				}
				else if (mdName == button24.Text)
				{
					MD9();
					DGVFLoad1();
				}
				else if (mdName == button25.Text)
				{
					MD10();
					DGVFLoad1();
				}
				else if (mdName == button26.Text)
				{
					MD11();
					DGVFLoad1();
				}
				else if (mdName == button27.Text)
				{
					MD12();
					DGVFLoad1();
				}
			}
		}

		private void MD1()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 order by " + ORDER) ?? "";
			}
		}

		private void MD2()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw1 = '1' or mdsw2 = '1' or mdsw3 = '1' or mdsw4 = '1' or mdsw5 = '1' or mdsw6 = '1' or mdsw7 = '1' or mdsw8 = '1' or mdsw9 = '1' or mdsw10 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw1 = '1' or gubun = 1 and mdsw2 = '1' or gubun = 1 and mdsw3 = '1' or gubun = 1 and mdsw4 = '1' or gubun = 1 and mdsw5 = '1' or gubun = 1 and mdsw6 = '1' or gubun = 1 and mdsw7 = '1' or gubun = 1 and mdsw8 = '1' or gubun = 1 and mdsw9 = '1' or gubun = 1 and mdsw10 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw1 = '1' or gubun = 2 and mdsw2 = '1' or gubun = 2 and mdsw3 = '1' or gubun = 2 and mdsw4 = '1' or gubun = 2 and mdsw5 = '1' or gubun = 2 and mdsw6 = '1' or gubun = 2 and mdsw7 = '1' or gubun = 2 and mdsw8 = '1' or gubun = 2 and mdsw9 = '1' or gubun = 2 and mdsw10 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD3()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw1 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw1 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw1 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD4()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw2 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw2 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw2 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD5()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw3 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw3 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw3 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD6()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw4 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw4 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw4 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD7()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw5 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw5 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw5 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD8()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw6 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw6 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw6 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD9()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw7 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw7 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw7 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD10()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw8 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw8 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw8 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD11()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw9 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw9 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw9 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MD12()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw10 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw10 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw10 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MDS0()
		{
			if (radioButton1.Checked)
			{
				MDS1();
				DGVFLoad1();
			}
			else if (radioButton2.Checked)
			{
				if (mdName == button1.Text)
				{
					MDS2();
					DGVFLoad1();
				}
				else if (mdName == button2.Text)
				{
					MDS3();
					DGVFLoad1();
				}
				else if (mdName == button3.Text)
				{
					MDS4();
					DGVFLoad1();
				}
				else if (mdName == button4.Text)
				{
					MDS5();
					DGVFLoad1();
				}
				else if (mdName == button5.Text)
				{
					MDS6();
					DGVFLoad1();
				}
				else if (mdName == button6.Text)
				{
					MDS7();
					DGVFLoad1();
				}
				else if (mdName == button23.Text)
				{
					MDS8();
					DGVFLoad1();
				}
				else if (mdName == button24.Text)
				{
					MDS9();
					DGVFLoad1();
				}
				else if (mdName == button25.Text)
				{
					MDS10();
					DGVFLoad1();
				}
				else if (mdName == button26.Text)
				{
					MDS11();
					DGVFLoad1();
				}
				else if (mdName == button27.Text)
				{
					MDS12();
					DGVFLoad1();
				}
			}
		}

		private void MDS1()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS2()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where " + JOKWON + "and mdsw1 = '1' or " + JOKWON + "and mdsw2 = '1' or " + JOKWON + "and mdsw3 = '1' or " + JOKWON + "and mdsw4 = '1' or " + JOKWON + "and mdsw5 = '1' or " + JOKWON + "and mdsw6 = '1' or " + JOKWON + "and mdsw7 = '1' or " + JOKWON + "and mdsw8 = '1' or " + JOKWON + "and mdsw9 = '1' or " + JOKWON + "and mdsw10 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and " + JOKWON + "and mdsw1 = '1' or gubun = 1 and " + JOKWON + "and mdsw2 = '1' or gubun = 1 and " + JOKWON + "and mdsw3 = '1' or gubun = 1 and " + JOKWON + "and mdsw4 = '1' or gubun = 1 and " + JOKWON + "and mdsw5 = '1' or gubun = 1 and " + JOKWON + "and mdsw6 = '1' or gubun = 1 and " + JOKWON + "and mdsw7 = '1' or gubun = 1 and " + JOKWON + "and mdsw8 = '1' or gubun = 1 and " + JOKWON + "and mdsw9 = '1' or gubun = 1 and " + JOKWON + "and mdsw10 = '1' order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and " + JOKWON + "and mdsw1 = '1' or gubun = 2 and " + JOKWON + "and mdsw2 = '1' or gubun = 2 and " + JOKWON + "and mdsw3 = '1' or gubun = 2 and " + JOKWON + "and mdsw4 = '1' or gubun = 2 and " + JOKWON + "and mdsw5 = '1' or gubun = 2 and " + JOKWON + "and mdsw6 = '1' or gubun = 2 and " + JOKWON + "and mdsw7 = '1' or gubun = 2 and " + JOKWON + "and mdsw8 = '1' or gubun = 2 and " + JOKWON + "and mdsw9 = '1' or gubun = 2 and " + JOKWON + "and mdsw10 = '1' order by " + ORDER) ?? "";
			}
		}

		private void MDS3()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw1 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw1 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw1 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS4()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw2 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw2 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw2 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS5()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw3 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw3 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw3 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS6()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw4 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw4 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw4 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS7()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw5 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw5 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw5 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS8()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw6 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw6 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw6 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS9()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw7 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw7 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw7 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS10()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw8 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw8 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw8 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS11()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw9 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw9 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw9 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void MDS12()
		{
			if (radioButton3.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where mdsw10 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton4.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 1 and mdsw10 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
			else if (radioButton5.Checked)
			{
				dataGridView1.DataSource = "";
				qry2 = "";
				qry2 = ("select if(gubun='1', '', '비') as '구분', mcode as '축원번호', daeju as '대주', if(mdsw1='1', '●', '') as '" + button2.Text + "', if(mdsw2='1', '●', '') as '" + button3.Text + "', if(mdsw3='1', '●', '') as '" + button4.Text + "', if(mdsw4='1', '●', '') as '" + button5.Text + "', if(mdsw5='1', '●', '') as '" + button6.Text + "', if(mdsw6='1', '●', '') as '" + button23.Text + "', if(mdsw7='1', '●', '') as '" + button24.Text + "', if(mdsw8='1', '●', '') as '" + button25.Text + "', if(mdsw9='1', '●', '') as '" + button26.Text + "', if(mdsw10='1', '●', '') as '" + button27.Text + "', phone1 as '전화번호', handphone as '휴대전화', if(addbm='1', 'X', '') as '주소불명', concat(juso, ' ', bunji) as '주소' from sindo1 where gubun = 2 and mdsw10 = '1' and " + JOKWON + "order by " + ORDER) ?? "";
			}
		}

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			MD0();
		}

		private void radioButton2_CheckedChanged(object sender, EventArgs e)
		{
			MD0();
		}

		private void radioButton3_CheckedChanged(object sender, EventArgs e)
		{
			MD0();
		}

		private void radioButton4_CheckedChanged(object sender, EventArgs e)
		{
			MD0();
		}

		private void radioButton5_CheckedChanged(object sender, EventArgs e)
		{
			MD0();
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
			dataGridView1.Columns[15].HeaderText = "";
			dataGridView1.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[11].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView1.Columns[15].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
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
			dataGridView1.Columns[15].SortMode = DataGridViewColumnSortMode.NotSortable;
			dataGridView1.Columns[16].SortMode = DataGridViewColumnSortMode.NotSortable;
			if (mdName == "모두보기")
			{
				dataGridView1.Columns[3].Visible = true;
				dataGridView1.Columns[4].Visible = true;
				dataGridView1.Columns[5].Visible = true;
				dataGridView1.Columns[6].Visible = true;
				dataGridView1.Columns[7].Visible = true;
				dataGridView1.Columns[8].Visible = true;
				dataGridView1.Columns[9].Visible = true;
				dataGridView1.Columns[10].Visible = true;
				dataGridView1.Columns[11].Visible = true;
				dataGridView1.Columns[12].Visible = true;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 457;
				}
				else
				{
					dataGridView1.Columns[16].Width = 440;
				}
			}
			else if (mdName == button2.Text)
			{
				dataGridView1.Columns[3].Visible = true;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button3.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = true;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button4.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = true;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button5.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = true;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button6.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = true;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button23.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = true;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button24.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = true;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button25.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = true;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button26.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = true;
				dataGridView1.Columns[12].Visible = false;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
			else if (mdName == button27.Text)
			{
				dataGridView1.Columns[3].Visible = false;
				dataGridView1.Columns[4].Visible = false;
				dataGridView1.Columns[5].Visible = false;
				dataGridView1.Columns[6].Visible = false;
				dataGridView1.Columns[7].Visible = false;
				dataGridView1.Columns[8].Visible = false;
				dataGridView1.Columns[9].Visible = false;
				dataGridView1.Columns[10].Visible = false;
				dataGridView1.Columns[11].Visible = false;
				dataGridView1.Columns[12].Visible = true;
				dataGridView1.Columns[0].Width = 50;
				dataGridView1.Columns[1].Width = 100;
				dataGridView1.Columns[2].Width = 150;
				dataGridView1.Columns[3].Width = 55;
				dataGridView1.Columns[4].Width = 55;
				dataGridView1.Columns[5].Width = 55;
				dataGridView1.Columns[6].Width = 55;
				dataGridView1.Columns[7].Width = 55;
				dataGridView1.Columns[8].Width = 55;
				dataGridView1.Columns[9].Width = 55;
				dataGridView1.Columns[10].Width = 55;
				dataGridView1.Columns[11].Width = 55;
				dataGridView1.Columns[12].Width = 55;
				dataGridView1.Columns[13].Width = 100;
				dataGridView1.Columns[14].Width = 112;
				dataGridView1.Columns[15].Width = 30;
				if (dataGridView1.RowCount <= 25)
				{
					dataGridView1.Columns[16].Width = 952;
				}
				else
				{
					dataGridView1.Columns[16].Width = 935;
				}
			}
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				ORDER = "daeju";
				JOKWON = "daeju like '" + TEXT1 + "%' ";
				MD0();
				break;
			case 1:
				ORDER = "juso";
				JOKWON = "juso like '" + TEXT1 + "%' ";
				MD0();
				break;
			case 2:
				ORDER = "mcode";
				JOKWON = "cast(mid(mcode, 3, 6) as int) = '" + TEXT1 + "' ";
				MD0();
				break;
			case 3:
				ORDER = "phone1";
				JOKWON = "phone1 like '" + TEXT1 + "%' ";
				MD0();
				break;
			case 4:
				ORDER = "handphone";
				JOKWON = "handphone like '" + TEXT1 + "%' ";
				MD0();
				break;
			}
			textBox1.Select();
		}

		private void button7_Click(object sender, EventArgs e)
		{
			MD0();
			textBox1.Select();
		}

		private void button10_Click(object sender, EventArgs e)
		{
			int selectedIndex = main.tabControl1.SelectedIndex;
			string text = main.tabControl1.TabPages[selectedIndex].Text;
			if (text == "모듬관리")
			{
				Main.lblc3 = 0;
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

		private void button12_Click(object sender, EventArgs e)
		{
			if (mdName == "모두보기")
			{
				MessageBox.Show("모두보기 상태에서는 SMS전송을 할 수 없습니다.");
				return;
			}
			SMS_Send sMS_Send = new SMS_Send(this);
			if (!frmSMSSend)
			{
				SMS_Send.SMS_SEND_GUBUN = 4;
				string text = "";
				switch (mdpIdx)
				{
				case 1:
					text = "sin1.mdsw1";
					break;
				case 2:
					text = "sin1.mdsw2";
					break;
				case 3:
					text = "sin1.mdsw3";
					break;
				case 4:
					text = "sin1.mdsw4";
					break;
				case 5:
					text = "sin1.mdsw5";
					break;
				case 6:
					text = "sin1.mdsw6";
					break;
				case 7:
					text = "sin1.mdsw7";
					break;
				case 8:
					text = "sin1.mdsw8";
					break;
				case 9:
					text = "sin1.mdsw9";
					break;
				case 10:
					text = "sin1.mdsw10";
					break;
				}
				SMS_Send.MDNAME = text;
				qry2 = "";
				qry2 = "SET @Rownum = 0";
				qry3 = "";
				qry3 = "select '●' as '해제', @Rownum := @Rownum + 1 as '순서', sin2.mcode as '축원번호', sin2.irum as '이름', sin2.yy as '생년', sin2.mm as '월', sin2.dd as '일', sin2.pm as '음양', if(sin2.handphone = '', sin1.handphone, sin2.handphone) as '휴대전화', if(sin1.addbm = 1, 'X', '') as '주소불명', concat(sin1.juso, ' ', sin1.bunji) as '주소' from sindo2 sin2 inner join sindo1 sin1 on sin2.mcode = sin1.mcode where sin2.handphone like '01%' and " + text + " = '1' and sin2.ox = '.' and sin1.sms = 1 or sin1.handphone like '01%' and " + text + " = '1' and sin2.ox = '.' and sin1.sms = 1 order by sin2.mcode";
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

		private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.ColumnIndex == 3)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[3].FormattedValue.ToString() == "")
					{
						string text2 = dbc.NewMD("md1").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw1 = '1', md1 = '" + text2 + "' where mcode = '" + text + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[3].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw1 = '0', md1 = '' where mcode = '" + text + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[3].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex == 4)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text3 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[4].FormattedValue.ToString() == "")
					{
						string text4 = dbc.NewMD("md2").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw2 = '1', md2 = '" + text4 + "' where mcode = '" + text3 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[4].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw2 = '0', md2 = '' where mcode = '" + text3 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[4].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex == 5)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text5 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[5].FormattedValue.ToString() == "")
					{
						string text6 = dbc.NewMD("md3").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw3 = '1', md3 = '" + text6 + "' where mcode = '" + text5 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[5].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw3 = '0', md3 = '' where mcode = '" + text5 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[5].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex == 6)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text7 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[6].FormattedValue.ToString() == "")
					{
						string text8 = dbc.NewMD("md4").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw4 = '1', md4 = '" + text8 + "' where mcode = '" + text7 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[6].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw4 = '0', md4 = '' where mcode = '" + text7 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[6].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex == 7)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text9 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[7].FormattedValue.ToString() == "")
					{
						string text10 = dbc.NewMD("md5").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw5 = '1', md5 = '" + text10 + "' where mcode = '" + text9 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[7].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw5 = '0', md5 = '' where mcode = '" + text9 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[7].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex == 8)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text11 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[8].FormattedValue.ToString() == "")
					{
						string text12 = dbc.NewMD("md6").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw6 = '1', md6 = '" + text12 + "' where mcode = '" + text11 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[8].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw6 = '0', md6 = '' where mcode = '" + text11 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[8].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex == 9)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text13 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[9].FormattedValue.ToString() == "")
					{
						string text14 = dbc.NewMD("md7").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw7 = '1', md7 = '" + text14 + "' where mcode = '" + text13 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[9].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw7 = '0', md7 = '' where mcode = '" + text13 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[9].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex == 10)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text15 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[10].FormattedValue.ToString() == "")
					{
						string text16 = dbc.NewMD("md8").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw8 = '1', md8 = '" + text16 + "' where mcode = '" + text15 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[10].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw8 = '0', md8 = '' where mcode = '" + text15 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[10].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex == 11)
			{
				if (e.Button != MouseButtons.Right)
				{
					return;
				}
				try
				{
					string text17 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
					if (dataGridView1.Rows[e.RowIndex].Cells[11].FormattedValue.ToString() == "")
					{
						string text18 = dbc.NewMD("md9").ToString("D8");
						qry2 = "";
						qry2 = "update sindo1 set mdsw9 = '1', md9 = '" + text18 + "' where mcode = '" + text17 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[11].Value = "●";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					else
					{
						qry2 = "";
						qry2 = "update sindo1 set mdsw9 = '0', md9 = '' where mcode = '" + text17 + "'";
						dbc.DataUpdate(qry2);
						dataGridView1.Rows[e.RowIndex].Cells[11].Value = "";
						dataGridView1.Rows[e.RowIndex].Selected = true;
					}
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (e.ColumnIndex != 12 || e.Button != MouseButtons.Right)
			{
				return;
			}
			try
			{
				string text19 = dataGridView1.Rows[e.RowIndex].Cells[1].FormattedValue.ToString();
				if (dataGridView1.Rows[e.RowIndex].Cells[12].FormattedValue.ToString() == "")
				{
					string text20 = dbc.NewMD("md10").ToString("D8");
					qry2 = "";
					qry2 = "update sindo1 set mdsw10 = '1', md10 = '" + text20 + "' where mcode = '" + text19 + "'";
					dbc.DataUpdate(qry2);
					dataGridView1.Rows[e.RowIndex].Cells[12].Value = "●";
					dataGridView1.Rows[e.RowIndex].Selected = true;
				}
				else
				{
					qry2 = "";
					qry2 = "update sindo1 set mdsw10 = '0', md10 = '' where mcode = '" + text19 + "'";
					dbc.DataUpdate(qry2);
					dataGridView1.Rows[e.RowIndex].Cells[12].Value = "";
					dataGridView1.Rows[e.RowIndex].Selected = true;
				}
			}
			catch (Exception)
			{
			}
		}

		private void button13_Click(object sender, EventArgs e)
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

		private void button11_Click(object sender, EventArgs e)
		{
			if (mdName == "모두보기")
			{
				MessageBox.Show("[모두보기] 상태에서는 인쇄를 할 수 없습니다. 모듬을 선택 후 다시 시도해주세요.");
				return;
			}
			Prt_Md1 prt_Md = new Prt_Md1(this);
			if (!frmMdChild1)
			{
				prt_Md.TopLevel = true;
				prt_Md.Owner = Application.OpenForms["Main"];
				prt_Md.ShowInTaskbar = false;
				prt_Md.Show();
				frmMdChild1 = true;
				prt_Md.Left = main.Left;
				prt_Md.Top = main.Top;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Prt_Md1")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void button14_Click(object sender, EventArgs e)
		{
			if (mdName == "모두보기")
			{
				MessageBox.Show("[모두보기] 상태에서는 지정축원 일괄 삭제를 할 수 없습니다.. 모듬을 선택 후 다시 시도해주세요.");
				return;
			}
			string caption = "축원삭제";
			MessageBoxButtons buttons = MessageBoxButtons.YesNo;
			if (MessageBox.Show("지정축원 일괄 삭제를 시작하시겠습니까?", caption, buttons) == DialogResult.Yes)
			{
				switch (mdpIdx)
				{
				case 1:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw1 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int j = 0; j < McodeList1.Count; j++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[j], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[j], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[j], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[j], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[j], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[j], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[j], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[j], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 2:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw2 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int k = 0; k < McodeList1.Count; k++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[k], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[k], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[k], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[k], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[k], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[k], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[k], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[k], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 3:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw3 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int num2 = 0; num2 < McodeList1.Count; num2++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[num2], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[num2], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[num2], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[num2], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[num2], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[num2], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[num2], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[num2], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 4:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw4 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int n = 0; n < McodeList1.Count; n++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[n], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[n], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[n], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[n], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[n], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[n], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[n], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[n], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 5:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw5 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int num = 0; num < McodeList1.Count; num++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[num], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[num], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[num], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[num], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[num], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[num], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[num], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[num], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 6:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw6 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int num4 = 0; num4 < McodeList1.Count; num4++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[num4], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[num4], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[num4], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[num4], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[num4], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[num4], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[num4], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[num4], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 7:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw7 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int l = 0; l < McodeList1.Count; l++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[l], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[l], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[l], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[l], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[l], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[l], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[l], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[l], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 8:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw8 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int num3 = 0; num3 < McodeList1.Count; num3++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[num3], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[num3], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[num3], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[num3], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[num3], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[num3], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[num3], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[num3], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 9:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw9 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int m = 0; m < McodeList1.Count; m++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[m], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[m], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[m], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[m], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[m], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[m], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[m], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[m], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				case 10:
				{
					McodeList1.Clear();
					qry2 = "";
					qry2 = "select mcode from sindo1 where mdsw10 = '1'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						McodeList1.Add(dr[0].ToString());
					}
					dr.Close();
					for (int i = 0; i < McodeList1.Count; i++)
					{
						qry2 = "";
						qry2 = string.Concat("delete from sindo1 where mcode='", McodeList1[i], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sindo2 where mcode='", McodeList1[i], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from youngga where mcode = '", McodeList1[i], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from haengsa where mcode = '", McodeList1[i], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from suib where mcode = '", McodeList1[i], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from sunab where mcode = '", McodeList1[i], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from chuck_memo where mcode = '", McodeList1[i], "'");
						dbc.DataUpdate(qry2);
						qry2 = "";
						qry2 = string.Concat("delete from yghs where mcode = '", McodeList1[i], "'");
						dbc.DataUpdate(qry2);
					}
					break;
				}
				}
			}
			MD0();
		}

		private void button15_Click(object sender, EventArgs e)
		{
			if (mdName == "모두보기")
			{
				MessageBox.Show("[모두보기] 상태에서는 모듬해제를 할 수 없습니다.. 모듬을 선택 후 다시 시도해주세요.");
				return;
			}
			string caption = "모듬해제";
			MessageBoxButtons buttons = MessageBoxButtons.YesNo;
			if (MessageBox.Show("모듬해제를 시작하시겠습니까?", caption, buttons) == DialogResult.Yes)
			{
				switch (mdpIdx)
				{
				case 1:
					qry2 = "";
					qry2 = "update sindo1 set mdsw1 = '0' where mdsw1 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 2:
					qry2 = "";
					qry2 = "update sindo1 set mdsw2 = '0' where mdsw2 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 3:
					qry2 = "";
					qry2 = "update sindo1 set mdsw3 = '0' where mdsw3 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 4:
					qry2 = "";
					qry2 = "update sindo1 set mdsw4 = '0' where mdsw4 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 5:
					qry2 = "";
					qry2 = "update sindo1 set mdsw5 = '0' where mdsw5 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 6:
					qry2 = "";
					qry2 = "update sindo1 set mdsw6 = '0' where mdsw6 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 7:
					qry2 = "";
					qry2 = "update sindo1 set mdsw7 = '0' where mdsw7 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 8:
					qry2 = "";
					qry2 = "update sindo1 set mdsw8 = '0' where mdsw8 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 9:
					qry2 = "";
					qry2 = "update sindo1 set mdsw9 = '0' where mdsw9 = '1'";
					dbc.DataUpdate(qry2);
					break;
				case 10:
					qry2 = "";
					qry2 = "update sindo1 set mdsw10 = '0' where mdsw10 = '1'";
					dbc.DataUpdate(qry2);
					break;
				}
			}
			MD0();
		}

		private void button16_Click(object sender, EventArgs e)
		{
			if (mdName == "모두보기")
			{
				MessageBox.Show("[모두보기] 상태에서는 집단설정을 할 수 없습니다.. 모듬을 선택 후 다시 시도해주세요.");
			}
			else
			{
				panel2.Visible = true;
			}
		}

		private void button18_Click(object sender, EventArgs e)
		{
			panel2.Visible = false;
		}

		private void button17_Click(object sender, EventArgs e)
		{
			if (mdName == "모두보기")
			{
				MessageBox.Show("[모두보기] 상태에서는 집단설정을 할 수 없습니다.. 모듬을 선택 후 다시 시도해주세요.");
				return;
			}
			string text = "";
			if (radioButton6.Checked)
			{
				if (radioButton11.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where daeju like '" + textBox24.Text + "%'") : "");
							}
							else if (radioButton19.Checked)
							{
								text = "where cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where juso like '%" + textBox22.Text + "%'") : ("where juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
				else if (radioButton10.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where addbm = '0' and daeju like '" + textBox24.Text + "%'") : "where addbm = '0'");
							}
							else if (radioButton19.Checked)
							{
								text = "where addbm = '0' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where addbm = '0' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where addbm = '0' and juso like '%" + textBox22.Text + "%'") : ("where addbm = '0' and juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where addbm = '0' and juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where addbm = '0' and juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
				else if (radioButton9.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where addbm = '1' and daeju like '" + textBox24.Text + "%'") : "where addbm = '1'");
							}
							else if (radioButton19.Checked)
							{
								text = "where addbm = '1' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where addbm = '1' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where addbm = '1' and juso like '%" + textBox22.Text + "%'") : ("where addbm = '1' and juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where addbm = '1' and juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where addbm = '1' and juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
			}
			else if (radioButton7.Checked)
			{
				if (radioButton11.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where gubun = 1 and daeju like '" + textBox24.Text + "%'") : "");
							}
							else if (radioButton19.Checked)
							{
								text = "where gubun = 1 and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 1 and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where gubun = 1 and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 1 and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where gubun = 1 and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 1 and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where gubun = 1 and juso like '%" + textBox22.Text + "%'") : ("where gubun = 1 and juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where gubun = 1 and juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where gubun = 1 and juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 1 and juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 1 and juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 1 and juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 1 and juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 1 and juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 1 and juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 1 and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 1 and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where gubun = 1 and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 1 and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where gubun = 1 and juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where gubun = 1 and juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
				else if (radioButton10.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where gubun = 1 and addbm = '0' and daeju like '" + textBox24.Text + "%'") : "where gubun = 1 and addbm = '0'");
							}
							else if (radioButton19.Checked)
							{
								text = "where gubun = 1 and addbm = '0' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '0' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where gubun = 1 and addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where gubun = 1 and addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 1 and addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where gubun = 1 and addbm = '0' and juso like '%" + textBox22.Text + "%'") : ("where gubun = 1 and addbm = '0' and juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where gubun = 1 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 1 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 1 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 1 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 1 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 1 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 1 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where gubun = 1 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 1 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where gubun = 1 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where gubun = 1 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
				else if (radioButton9.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where gubun = 1 and addbm = '1' and daeju like '" + textBox24.Text + "%'") : "where gubun = 1 and addbm = '1'");
							}
							else if (radioButton19.Checked)
							{
								text = "where gubun = 1 and addbm = '1' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '1' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where gubun = 1 and addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where gubun = 1 and addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 1 and addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where gubun = 1 and addbm = '1' and juso like '%" + textBox22.Text + "%'") : ("where gubun = 1 and addbm = '1' and juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where gubun = 1 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 1 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 1 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 1 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 1 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 1 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 1 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 1 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where gubun = 1 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 1 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where gubun = 1 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where gubun = 1 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
			}
			else if (radioButton8.Checked)
			{
				if (radioButton11.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where gubun = 2 and daeju like '" + textBox24.Text + "%'") : "");
							}
							else if (radioButton19.Checked)
							{
								text = "where gubun = 2 and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 2 and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where gubun = 2 and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 2 and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where gubun = 2 and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 2 and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where gubun = 2 and juso like '%" + textBox22.Text + "%'") : ("where gubun = 2 and juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where gubun = 2 and juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where gubun = 2 and juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 2 and juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 2 and juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 2 and juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 2 and juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 2 and juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 2 and juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 2 and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 2 and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where gubun = 2 and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 2 and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where gubun = 2 and juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where gubun = 2 and juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
				else if (radioButton10.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where gubun = 2 and addbm = '0' and daeju like '" + textBox24.Text + "%'") : "where gubun = 2 and addbm = '0'");
							}
							else if (radioButton19.Checked)
							{
								text = "where gubun = 2 and addbm = '0' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '0' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where gubun = 2 and addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where gubun = 2 and addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 2 and addbm = '0' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where gubun = 2 and addbm = '0' and juso like '%" + textBox22.Text + "%'") : ("where gubun = 2 and addbm = '0' and juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where gubun = 2 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 2 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 2 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 2 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 2 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 2 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 2 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where gubun = 2 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 2 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where gubun = 2 and addbm = '0' and juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where gubun = 2 and addbm = '0' and juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
				else if (radioButton9.Checked)
				{
					if (radioButton14.Checked)
					{
						if (radioButton15.Checked)
						{
							if (radioButton17.Checked)
							{
								text = ((!radioButton19.Checked) ? ("where gubun = 2 and addbm = '1' and daeju like '" + textBox24.Text + "%'") : "where gubun = 2 and addbm = '1'");
							}
							else if (radioButton19.Checked)
							{
								text = "where gubun = 2 and addbm = '1' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '1' and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = "where gubun = 2 and addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							text = "where gubun = 2 and addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 2 and addbm = '1' and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton15.Checked)
					{
						if (radioButton17.Checked)
						{
							if (radioButton19.Checked)
							{
								text = ((!radioButton98.Checked) ? ("where gubun = 2 and addbm = '1' and juso like '%" + textBox22.Text + "%'") : ("where gubun = 2 and addbm = '1' and juso like '" + comboBox12.Text + "%'"));
							}
							else if (radioButton98.Checked)
							{
								text = "where gubun = 2 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and daeju like '" + textBox24.Text + "%'";
							}
						}
						else if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 2 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 2 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 2 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton17.Checked)
					{
						if (radioButton19.Checked)
						{
							if (radioButton98.Checked)
							{
								text = "where gubun = 2 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
							else
							{
								text = "where gubun = 2 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
								text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "'";
							}
						}
						else if (radioButton98.Checked)
						{
							text = "where gubun = 2 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
						else
						{
							text = "where gubun = 2 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and daeju like '" + textBox24.Text + "%'";
						}
					}
					else if (radioButton19.Checked)
					{
						if (radioButton98.Checked)
						{
							text = "where gubun = 2 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						}
						else
						{
							text = "where gubun = 2 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
							text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
							text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						}
					}
					else if (radioButton98.Checked)
					{
						text = "where gubun = 2 and addbm = '1' and juso like '" + comboBox12.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "' ";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
					else
					{
						text = "where gubun = 2 and addbm = '1' and juso like '%" + textBox22.Text + "%' ";
						text = text + "and nalja between '" + dateTimePicker1.Text + "' and '" + dateTimePicker2.Text + "' ";
						text = text + "and cast(mid(mcode,3,6) as int) between '" + numericUpDown1.Value + "' and '" + numericUpDown2.Value + "'";
						text = text + "and daeju like '" + textBox24.Text + "%'";
					}
				}
			}
			string caption = "집단설정";
			MessageBoxButtons buttons = MessageBoxButtons.YesNo;
			if (MessageBox.Show("집단설정을 시작하시겠습니까?", caption, buttons) == DialogResult.Yes)
			{
				switch (mdpIdx)
				{
				case 1:
					qry2 = "";
					qry2 = "update sindo1 set mdsw1 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 2:
					qry2 = "";
					qry2 = "update sindo1 set mdsw2 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 3:
					qry2 = "";
					qry2 = "update sindo1 set mdsw3 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 4:
					qry2 = "";
					qry2 = "update sindo1 set mdsw4 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 5:
					qry2 = "";
					qry2 = "update sindo1 set mdsw5 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 6:
					qry2 = "";
					qry2 = "update sindo1 set mdsw6 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 7:
					qry2 = "";
					qry2 = "update sindo1 set mdsw7 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 8:
					qry2 = "";
					qry2 = "update sindo1 set mdsw8 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 9:
					qry2 = "";
					qry2 = "update sindo1 set mdsw9 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				case 10:
					qry2 = "";
					qry2 = "update sindo1 set mdsw10 = '1' " + text;
					dbc.DataUpdate(qry2);
					break;
				}
			}
			MD0();
		}

		private void radioButton98_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton98.Checked)
			{
				textBox22.Visible = false;
				comboBox12.Visible = true;
				button19.Visible = false;
			}
			else
			{
				textBox22.Visible = true;
				comboBox12.Visible = false;
				button19.Visible = true;
			}
		}

		private void radioButton97_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton97.Checked)
			{
				textBox22.Visible = true;
				textBox22.Location = new Point(170, 72);
				comboBox12.Visible = false;
				button19.Visible = true;
				textBox22.Select();
			}
			else
			{
				textBox22.Visible = false;
				comboBox12.Visible = true;
				button19.Visible = false;
			}
		}

		private void radioButton96_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton96.Checked)
			{
				textBox22.Visible = true;
				textBox22.Location = new Point(170, 72);
				comboBox12.Visible = false;
				button19.Visible = true;
				textBox22.Select();
			}
			else
			{
				textBox22.Visible = false;
				comboBox12.Visible = true;
				button19.Visible = false;
			}
		}

		private void button19_Click(object sender, EventArgs e)
		{
			panel31.Visible = true;
			panel31.Location = new Point(207, 174);
			panel31.BringToFront();
			dataGridView7.DataSource = "";
			if (radioButton97.Checked)
			{
				qry2 = "";
				qry2 = "select distinct(sido) as '시도', sigungu as '구,군' from jibun order by sigungu";
			}
			else if (radioButton96.Checked)
			{
				qry2 = "";
				qry2 = "select distinct(sido) as '시도', sigungu as '구,군', eupmyeon as '동,면,읍' from jibun order by eupmyeon";
			}
			dataGridView7.DataSource = dbc.GetDataAll(qry2);
			dataGridView7.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView7.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView7.ColumnHeadersHeight = 30;
			dataGridView7.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView7.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView7.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			if (textBox22.Text == "")
			{
				if (radioButton97.Checked)
				{
					dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[0].Width = 50;
					dataGridView7.Columns[1].Width = 270;
					if (dataGridView7.RowCount > 0)
					{
						dataGridView7.Rows[0].Cells[1].Selected = true;
					}
				}
				else if (radioButton96.Checked)
				{
					dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[0].Width = 50;
					dataGridView7.Columns[1].Width = 135;
					dataGridView7.Columns[2].Width = 135;
					if (dataGridView7.RowCount > 0)
					{
						dataGridView7.Rows[0].Cells[2].Selected = true;
					}
				}
			}
			else if (radioButton97.Checked)
			{
				dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[0].Width = 50;
				dataGridView7.Columns[1].Width = 270;
				if (dataGridView7.RowCount <= 0)
				{
					return;
				}
				for (int i = 0; i < dataGridView7.RowCount; i++)
				{
					if (dataGridView7.Rows[i].Cells[1].FormattedValue.ToString().Contains(textBox22.Text))
					{
						dataGridView7.Rows[i].Cells[1].Selected = true;
					}
				}
			}
			else
			{
				if (!radioButton96.Checked)
				{
					return;
				}
				dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[0].Width = 50;
				dataGridView7.Columns[1].Width = 135;
				dataGridView7.Columns[2].Width = 135;
				if (dataGridView7.RowCount <= 0)
				{
					return;
				}
				for (int j = 0; j < dataGridView7.RowCount; j++)
				{
					if (dataGridView7.Rows[j].Cells[2].FormattedValue.ToString().Contains(textBox22.Text))
					{
						dataGridView7.Rows[j].Cells[2].Selected = true;
					}
				}
			}
		}

		private void textBox22_KeyDown(object sender, KeyEventArgs e)
		{
			if (textBox22.Text != "" && e.KeyCode == Keys.Return)
			{
				button19.PerformClick();
			}
		}

		private void radioButton13_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton13.Checked)
			{
				panel30.Visible = true;
				textBox22.Visible = false;
				comboBox12.Visible = true;
				button19.Visible = false;
				comboBox12.SelectedIndex = 0;
			}
			else
			{
				panel30.Visible = false;
			}
		}

		private void button20_Click(object sender, EventArgs e)
		{
			panel31.Visible = false;
		}

		private void button21_Click(object sender, EventArgs e)
		{
			string text = "";
			text = ((!radioButton97.Checked) ? dataGridView7.CurrentRow.Cells[2].FormattedValue.ToString() : dataGridView7.CurrentRow.Cells[1].FormattedValue.ToString());
			textBox22.Text = text;
			panel31.Visible = false;
		}

		private void dataGridView7_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			string text = "";
			if (radioButton97.Checked)
			{
				text = dataGridView7.CurrentRow.Cells[1].FormattedValue.ToString();
			}
			else if (radioButton96.Checked)
			{
				text = dataGridView7.CurrentRow.Cells[2].FormattedValue.ToString();
			}
			textBox22.Text = text;
			panel31.Visible = false;
		}

		private void textBox23_KeyDown(object sender, KeyEventArgs e)
		{
			if (!(textBox23.Text != "") || e.KeyCode != Keys.Return)
			{
				return;
			}
			dataGridView7.DataSource = "";
			if (radioButton97.Checked)
			{
				qry2 = "";
				qry2 = "select distinct(sido) as '시도', sigungu as '구,군' from jibun order by sigungu";
			}
			else if (radioButton96.Checked)
			{
				qry2 = "";
				qry2 = "select distinct(sido) as '시도', sigungu as '구,군', eupmyeon as '동,면,읍' from jibun order by eupmyeon";
			}
			dataGridView7.DataSource = dbc.GetDataAll(qry2);
			dataGridView7.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			dataGridView7.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
			dataGridView7.ColumnHeadersHeight = 30;
			dataGridView7.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView7.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
			dataGridView7.DefaultCellStyle.Font = new Font("굴림", 10f);
			dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("굴림", 10f);
			if (textBox23.Text == "")
			{
				if (radioButton97.Checked)
				{
					dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[0].Width = 50;
					dataGridView7.Columns[1].Width = 270;
					if (dataGridView7.RowCount > 0)
					{
						dataGridView7.Rows[0].Cells[1].Selected = true;
					}
				}
				else if (radioButton96.Checked)
				{
					dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
					dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
					dataGridView7.Columns[0].Width = 50;
					dataGridView7.Columns[1].Width = 135;
					dataGridView7.Columns[2].Width = 135;
					if (dataGridView7.RowCount > 0)
					{
						dataGridView7.Rows[0].Cells[2].Selected = true;
					}
				}
			}
			else if (radioButton97.Checked)
			{
				dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[0].Width = 50;
				dataGridView7.Columns[1].Width = 270;
				if (dataGridView7.RowCount <= 0)
				{
					return;
				}
				for (int i = 0; i < dataGridView7.RowCount; i++)
				{
					if (dataGridView7.Rows[i].Cells[1].FormattedValue.ToString().Contains(textBox23.Text))
					{
						dataGridView7.Rows[i].Cells[1].Selected = true;
					}
				}
			}
			else
			{
				if (!radioButton96.Checked)
				{
					return;
				}
				dataGridView7.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
				dataGridView7.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
				dataGridView7.Columns[0].Width = 50;
				dataGridView7.Columns[1].Width = 135;
				dataGridView7.Columns[2].Width = 135;
				if (dataGridView7.RowCount <= 0)
				{
					return;
				}
				for (int j = 0; j < dataGridView7.RowCount; j++)
				{
					if (dataGridView7.Rows[j].Cells[2].FormattedValue.ToString().Contains(textBox23.Text))
					{
						dataGridView7.Rows[j].Cells[2].Selected = true;
					}
				}
			}
		}

		private void radioButton18_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton18.Checked)
			{
				panel10.Visible = true;
			}
			else
			{
				panel10.Visible = false;
			}
		}

		private void radioButton16_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton16.Checked)
			{
				panel11.Visible = true;
			}
			else
			{
				panel11.Visible = false;
			}
		}

		private void button22_Click(object sender, EventArgs e)
		{
			if (dataGridView1.RowCount != 0)
			{
				Main.lblc106 = 1;
				string str = dataGridView1.CurrentRow.Cells[1].FormattedValue.ToString();
				main.main_chukwonmun_open1(2, str);
			}
		}

		private void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				button22.PerformClick();
			}
		}

		private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				e.SuppressKeyPress = true;
				button22.PerformClick();
			}
		}

		private void button23_Click(object sender, EventArgs e)
		{
			mdName = button23.Text;
			mdpIdx = 6;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void button24_Click(object sender, EventArgs e)
		{
			mdName = button24.Text;
			mdpIdx = 7;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void button25_Click(object sender, EventArgs e)
		{
			mdName = button25.Text;
			mdpIdx = 8;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void button26_Click(object sender, EventArgs e)
		{
			mdName = button26.Text;
			mdpIdx = 9;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button27.Font = new Font("맑은 고딕", 12f);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void button27_Click(object sender, EventArgs e)
		{
			mdName = button27.Text;
			mdpIdx = 10;
			MD0();
			button1.Font = new Font("맑은 고딕", 12f);
			button2.Font = new Font("맑은 고딕", 12f);
			button3.Font = new Font("맑은 고딕", 12f);
			button4.Font = new Font("맑은 고딕", 12f);
			button5.Font = new Font("맑은 고딕", 12f);
			button6.Font = new Font("맑은 고딕", 12f);
			button23.Font = new Font("맑은 고딕", 12f);
			button24.Font = new Font("맑은 고딕", 12f);
			button25.Font = new Font("맑은 고딕", 12f);
			button26.Font = new Font("맑은 고딕", 12f);
			button27.Font = new Font("맑은 고딕", 12f, FontStyle.Bold);
			button13.Enabled = true;
			textBox1.Select();
		}

		private void radioButton12_CheckedChanged(object sender, EventArgs e)
		{
			if (radioButton12.Checked)
			{
				panel12.Visible = true;
			}
			else
			{
				panel12.Visible = false;
			}
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode != Keys.Return)
			{
				return;
			}
			if (textBox1.Text == "")
			{
				MessageBox.Show("입력되지 않았습니다.");
				return;
			}
			TEXT1 = textBox1.Text;
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				ORDER = "daeju";
				JOKWON = "daeju like '" + TEXT1 + "%' ";
				break;
			case 1:
				ORDER = "juso";
				JOKWON = "juso like '" + TEXT1 + "%' ";
				break;
			case 2:
				ORDER = "mcode";
				JOKWON = "cast(mid(mcode, 3, 6) as int) = '" + TEXT1 + "' ";
				break;
			case 3:
				ORDER = "phone1";
				JOKWON = "phone1 like '" + TEXT1 + "%' ";
				break;
			case 4:
				ORDER = "handphone";
				JOKWON = "handphone like '" + TEXT1 + "%' ";
				break;
			}
			MDS0();
			if (dataGridView1.RowCount == 0)
			{
				MessageBox.Show("찾으시는 자료가없습니다.");
				MD0();
			}
			else
			{
				dataGridView1.Select();
			}
		}

		private void button8_Click(object sender, EventArgs e)
		{
			panel1.Visible = true;
			string[] array = dbc.MDname();
			string[] array2 = dbc.MDhnum();
			textBox2.Text = array[0];
			textBox3.Text = array[1];
			textBox4.Text = array[2];
			textBox5.Text = array[3];
			textBox6.Text = array[4];
			textBox25.Text = array[5];
			textBox26.Text = array[6];
			textBox27.Text = array[7];
			textBox28.Text = array[8];
			textBox29.Text = array[9];
			textBox7.Text = array2[0];
			textBox8.Text = array2[1];
			textBox9.Text = array2[2];
			textBox10.Text = array2[3];
			textBox11.Text = array2[4];
			textBox40.Text = array2[5];
			textBox41.Text = array2[6];
			textBox42.Text = array2[7];
			textBox43.Text = array2[8];
			textBox44.Text = array2[9];
			qry2 = "";
			qry2 = "select count(mdsw1) from sindo1 where mdsw1 = '1'";
			textBox12.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw2) from sindo1 where mdsw2 = '1'";
			textBox13.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw3) from sindo1 where mdsw3 = '1'";
			textBox14.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw4) from sindo1 where mdsw4 = '1'";
			textBox15.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw5) from sindo1 where mdsw5 = '1'";
			textBox16.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw6) from sindo1 where mdsw6 = '1'";
			textBox30.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw7) from sindo1 where mdsw7 = '1'";
			textBox31.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw8) from sindo1 where mdsw8 = '1'";
			textBox32.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw9) from sindo1 where mdsw9 = '1'";
			textBox33.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw10) from sindo1 where mdsw10 = '1'";
			textBox34.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw1) from sindo1 where mdsw1 = '1' and addbm = '0'";
			textBox17.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw2) from sindo1 where mdsw2 = '1' and addbm = '0'";
			textBox18.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw3) from sindo1 where mdsw3 = '1' and addbm = '0'";
			textBox19.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw4) from sindo1 where mdsw4 = '1' and addbm = '0'";
			textBox20.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw5) from sindo1 where mdsw5 = '1' and addbm = '0'";
			textBox21.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw6) from sindo1 where mdsw6 = '1' and addbm = '0'";
			textBox35.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw7) from sindo1 where mdsw7 = '1' and addbm = '0'";
			textBox36.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw8) from sindo1 where mdsw8 = '1' and addbm = '0'";
			textBox37.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw9) from sindo1 where mdsw9 = '1' and addbm = '0'";
			textBox38.Text = dbc.MDcnt(qry2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(mdsw10) from sindo1 where mdsw10 = '1' and addbm = '0'";
			textBox39.Text = dbc.MDcnt(qry2).ToString("#,##0");
		}

		private void button9_Click(object sender, EventArgs e)
		{
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox2.Text + "' where hnum = '" + textBox7.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox3.Text + "' where hnum = '" + textBox8.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox4.Text + "' where hnum = '" + textBox9.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox5.Text + "' where hnum = '" + textBox10.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox6.Text + "' where hnum = '" + textBox11.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox25.Text + "' where hnum = '" + textBox40.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox26.Text + "' where hnum = '" + textBox41.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox27.Text + "' where hnum = '" + textBox42.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox28.Text + "' where hnum = '" + textBox43.Text + "'";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "update modum set mdtit = '" + textBox29.Text + "' where hnum = '" + textBox44.Text + "'";
			dbc.DataUpdate(qry2);
			panel1.Visible = false;
			string[] array = dbc.MDname();
			button2.Text = array[0];
			button3.Text = array[1];
			button4.Text = array[2];
			button5.Text = array[3];
			button6.Text = array[4];
			button23.Text = array[5];
			button24.Text = array[6];
			button25.Text = array[7];
			button26.Text = array[8];
			button27.Text = array[9];
			MD0();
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
			this.button10 = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.label9 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.button9 = new System.Windows.Forms.Button();
			this.textBox21 = new System.Windows.Forms.TextBox();
			this.textBox20 = new System.Windows.Forms.TextBox();
			this.textBox19 = new System.Windows.Forms.TextBox();
			this.textBox18 = new System.Windows.Forms.TextBox();
			this.textBox17 = new System.Windows.Forms.TextBox();
			this.textBox16 = new System.Windows.Forms.TextBox();
			this.textBox15 = new System.Windows.Forms.TextBox();
			this.textBox14 = new System.Windows.Forms.TextBox();
			this.textBox13 = new System.Windows.Forms.TextBox();
			this.textBox12 = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.textBox11 = new System.Windows.Forms.TextBox();
			this.textBox10 = new System.Windows.Forms.TextBox();
			this.textBox9 = new System.Windows.Forms.TextBox();
			this.textBox8 = new System.Windows.Forms.TextBox();
			this.textBox7 = new System.Windows.Forms.TextBox();
			this.textBox6 = new System.Windows.Forms.TextBox();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.textBox39 = new System.Windows.Forms.TextBox();
			this.textBox38 = new System.Windows.Forms.TextBox();
			this.textBox37 = new System.Windows.Forms.TextBox();
			this.textBox36 = new System.Windows.Forms.TextBox();
			this.textBox35 = new System.Windows.Forms.TextBox();
			this.textBox34 = new System.Windows.Forms.TextBox();
			this.textBox33 = new System.Windows.Forms.TextBox();
			this.textBox32 = new System.Windows.Forms.TextBox();
			this.textBox31 = new System.Windows.Forms.TextBox();
			this.textBox30 = new System.Windows.Forms.TextBox();
			this.textBox29 = new System.Windows.Forms.TextBox();
			this.textBox28 = new System.Windows.Forms.TextBox();
			this.textBox27 = new System.Windows.Forms.TextBox();
			this.textBox26 = new System.Windows.Forms.TextBox();
			this.textBox25 = new System.Windows.Forms.TextBox();
			this.label20 = new System.Windows.Forms.Label();
			this.label19 = new System.Windows.Forms.Label();
			this.label18 = new System.Windows.Forms.Label();
			this.label17 = new System.Windows.Forms.Label();
			this.label16 = new System.Windows.Forms.Label();
			this.textBox44 = new System.Windows.Forms.TextBox();
			this.textBox43 = new System.Windows.Forms.TextBox();
			this.textBox42 = new System.Windows.Forms.TextBox();
			this.textBox41 = new System.Windows.Forms.TextBox();
			this.textBox40 = new System.Windows.Forms.TextBox();
			this.button8 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.button7 = new System.Windows.Forms.Button();
			this.radioButton5 = new System.Windows.Forms.RadioButton();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.button6 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.button11 = new System.Windows.Forms.Button();
			this.button12 = new System.Windows.Forms.Button();
			this.button13 = new System.Windows.Forms.Button();
			this.panel3 = new System.Windows.Forms.Panel();
			this.label13 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.button14 = new System.Windows.Forms.Button();
			this.button15 = new System.Windows.Forms.Button();
			this.button16 = new System.Windows.Forms.Button();
			this.panel2 = new System.Windows.Forms.Panel();
			this.panel12 = new System.Windows.Forms.Panel();
			this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
			this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
			this.label15 = new System.Windows.Forms.Label();
			this.panel11 = new System.Windows.Forms.Panel();
			this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
			this.label14 = new System.Windows.Forms.Label();
			this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
			this.panel10 = new System.Windows.Forms.Panel();
			this.textBox24 = new System.Windows.Forms.TextBox();
			this.label11 = new System.Windows.Forms.Label();
			this.panel31 = new System.Windows.Forms.Panel();
			this.button20 = new System.Windows.Forms.Button();
			this.button21 = new System.Windows.Forms.Button();
			this.dataGridView7 = new System.Windows.Forms.DataGridView();
			this.textBox23 = new System.Windows.Forms.TextBox();
			this.label32 = new System.Windows.Forms.Label();
			this.panel30 = new System.Windows.Forms.Panel();
			this.button19 = new System.Windows.Forms.Button();
			this.textBox22 = new System.Windows.Forms.TextBox();
			this.comboBox12 = new System.Windows.Forms.ComboBox();
			this.radioButton96 = new System.Windows.Forms.RadioButton();
			this.radioButton97 = new System.Windows.Forms.RadioButton();
			this.radioButton98 = new System.Windows.Forms.RadioButton();
			this.label30 = new System.Windows.Forms.Label();
			this.label31 = new System.Windows.Forms.Label();
			this.button18 = new System.Windows.Forms.Button();
			this.button17 = new System.Windows.Forms.Button();
			this.panel9 = new System.Windows.Forms.Panel();
			this.radioButton18 = new System.Windows.Forms.RadioButton();
			this.radioButton19 = new System.Windows.Forms.RadioButton();
			this.panel8 = new System.Windows.Forms.Panel();
			this.radioButton16 = new System.Windows.Forms.RadioButton();
			this.radioButton17 = new System.Windows.Forms.RadioButton();
			this.panel7 = new System.Windows.Forms.Panel();
			this.radioButton12 = new System.Windows.Forms.RadioButton();
			this.radioButton15 = new System.Windows.Forms.RadioButton();
			this.panel6 = new System.Windows.Forms.Panel();
			this.radioButton13 = new System.Windows.Forms.RadioButton();
			this.radioButton14 = new System.Windows.Forms.RadioButton();
			this.panel5 = new System.Windows.Forms.Panel();
			this.radioButton9 = new System.Windows.Forms.RadioButton();
			this.radioButton10 = new System.Windows.Forms.RadioButton();
			this.radioButton11 = new System.Windows.Forms.RadioButton();
			this.panel4 = new System.Windows.Forms.Panel();
			this.radioButton8 = new System.Windows.Forms.RadioButton();
			this.radioButton7 = new System.Windows.Forms.RadioButton();
			this.radioButton6 = new System.Windows.Forms.RadioButton();
			this.label10 = new System.Windows.Forms.Label();
			this.button22 = new System.Windows.Forms.Button();
			this.button23 = new System.Windows.Forms.Button();
			this.button24 = new System.Windows.Forms.Button();
			this.button25 = new System.Windows.Forms.Button();
			this.button26 = new System.Windows.Forms.Button();
			this.button27 = new System.Windows.Forms.Button();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
			this.groupBox1.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel12.SuspendLayout();
			this.panel11.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown2).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown1).BeginInit();
			this.panel10.SuspendLayout();
			this.panel31.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView7).BeginInit();
			this.panel30.SuspendLayout();
			this.panel9.SuspendLayout();
			this.panel8.SuspendLayout();
			this.panel7.SuspendLayout();
			this.panel6.SuspendLayout();
			this.panel5.SuspendLayout();
			this.panel4.SuspendLayout();
			base.SuspendLayout();
			this.button10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button10.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button10.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button10.FlatAppearance.BorderSize = 0;
			this.button10.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button10.ForeColor = System.Drawing.Color.Black;
			this.button10.Location = new System.Drawing.Point(1484, 62);
			this.button10.Name = "button10";
			this.button10.Size = new System.Drawing.Size(80, 36);
			this.button10.TabIndex = 99;
			this.button10.Text = "종 료";
			this.button10.UseVisualStyleBackColor = false;
			this.button10.Click += new System.EventHandler(this.button10_Click);
			this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.label9);
			this.panel1.Controls.Add(this.label8);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.button9);
			this.panel1.Controls.Add(this.textBox21);
			this.panel1.Controls.Add(this.textBox20);
			this.panel1.Controls.Add(this.textBox19);
			this.panel1.Controls.Add(this.textBox18);
			this.panel1.Controls.Add(this.textBox17);
			this.panel1.Controls.Add(this.textBox16);
			this.panel1.Controls.Add(this.textBox15);
			this.panel1.Controls.Add(this.textBox14);
			this.panel1.Controls.Add(this.textBox13);
			this.panel1.Controls.Add(this.textBox12);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.textBox11);
			this.panel1.Controls.Add(this.textBox10);
			this.panel1.Controls.Add(this.textBox9);
			this.panel1.Controls.Add(this.textBox8);
			this.panel1.Controls.Add(this.textBox7);
			this.panel1.Controls.Add(this.textBox6);
			this.panel1.Controls.Add(this.textBox5);
			this.panel1.Controls.Add(this.textBox4);
			this.panel1.Controls.Add(this.textBox3);
			this.panel1.Controls.Add(this.textBox2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.textBox39);
			this.panel1.Controls.Add(this.textBox38);
			this.panel1.Controls.Add(this.textBox37);
			this.panel1.Controls.Add(this.textBox36);
			this.panel1.Controls.Add(this.textBox35);
			this.panel1.Controls.Add(this.textBox34);
			this.panel1.Controls.Add(this.textBox33);
			this.panel1.Controls.Add(this.textBox32);
			this.panel1.Controls.Add(this.textBox31);
			this.panel1.Controls.Add(this.textBox30);
			this.panel1.Controls.Add(this.textBox29);
			this.panel1.Controls.Add(this.textBox28);
			this.panel1.Controls.Add(this.textBox27);
			this.panel1.Controls.Add(this.textBox26);
			this.panel1.Controls.Add(this.textBox25);
			this.panel1.Controls.Add(this.label20);
			this.panel1.Controls.Add(this.label19);
			this.panel1.Controls.Add(this.label18);
			this.panel1.Controls.Add(this.label17);
			this.panel1.Controls.Add(this.label16);
			this.panel1.Controls.Add(this.textBox44);
			this.panel1.Controls.Add(this.textBox43);
			this.panel1.Controls.Add(this.textBox42);
			this.panel1.Controls.Add(this.textBox41);
			this.panel1.Controls.Add(this.textBox40);
			this.panel1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.panel1.Location = new System.Drawing.Point(22, 120);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(957, 256);
			this.panel1.TabIndex = 98;
			this.panel1.Visible = false;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label9.Location = new System.Drawing.Point(12, 160);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(75, 24);
			this.label9.TabIndex = 120;
			this.label9.Text = "우편물수";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label8.Location = new System.Drawing.Point(12, 125);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(75, 24);
			this.label8.TabIndex = 119;
			this.label8.Text = "모듬집계";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label7.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label7.Location = new System.Drawing.Point(12, 90);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(75, 24);
			this.label7.TabIndex = 118;
			this.label7.Text = "모 듬 명";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.button9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button9.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button9.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button9.FlatAppearance.BorderSize = 0;
			this.button9.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button9.ForeColor = System.Drawing.Color.Black;
			this.button9.Location = new System.Drawing.Point(842, 207);
			this.button9.Name = "button9";
			this.button9.Size = new System.Drawing.Size(100, 35);
			this.button9.TabIndex = 117;
			this.button9.Text = "닫 기";
			this.button9.UseVisualStyleBackColor = false;
			this.button9.Click += new System.EventHandler(this.button9_Click);
			this.textBox21.BackColor = System.Drawing.SystemColors.Control;
			this.textBox21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox21.Enabled = false;
			this.textBox21.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox21.Location = new System.Drawing.Point(432, 160);
			this.textBox21.Name = "textBox21";
			this.textBox21.Size = new System.Drawing.Size(80, 29);
			this.textBox21.TabIndex = 116;
			this.textBox21.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox20.BackColor = System.Drawing.SystemColors.Control;
			this.textBox20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox20.Enabled = false;
			this.textBox20.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox20.Location = new System.Drawing.Point(346, 160);
			this.textBox20.Name = "textBox20";
			this.textBox20.Size = new System.Drawing.Size(80, 29);
			this.textBox20.TabIndex = 115;
			this.textBox20.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox19.BackColor = System.Drawing.SystemColors.Control;
			this.textBox19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox19.Enabled = false;
			this.textBox19.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox19.Location = new System.Drawing.Point(260, 160);
			this.textBox19.Name = "textBox19";
			this.textBox19.Size = new System.Drawing.Size(80, 29);
			this.textBox19.TabIndex = 114;
			this.textBox19.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox18.BackColor = System.Drawing.SystemColors.Control;
			this.textBox18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox18.Enabled = false;
			this.textBox18.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox18.Location = new System.Drawing.Point(174, 160);
			this.textBox18.Name = "textBox18";
			this.textBox18.Size = new System.Drawing.Size(80, 29);
			this.textBox18.TabIndex = 113;
			this.textBox18.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox17.BackColor = System.Drawing.SystemColors.Control;
			this.textBox17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox17.Enabled = false;
			this.textBox17.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox17.Location = new System.Drawing.Point(88, 160);
			this.textBox17.Name = "textBox17";
			this.textBox17.Size = new System.Drawing.Size(80, 29);
			this.textBox17.TabIndex = 112;
			this.textBox17.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox16.BackColor = System.Drawing.SystemColors.Control;
			this.textBox16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox16.Enabled = false;
			this.textBox16.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox16.Location = new System.Drawing.Point(432, 125);
			this.textBox16.Name = "textBox16";
			this.textBox16.Size = new System.Drawing.Size(80, 29);
			this.textBox16.TabIndex = 111;
			this.textBox16.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox15.BackColor = System.Drawing.SystemColors.Control;
			this.textBox15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox15.Enabled = false;
			this.textBox15.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox15.Location = new System.Drawing.Point(346, 125);
			this.textBox15.Name = "textBox15";
			this.textBox15.Size = new System.Drawing.Size(80, 29);
			this.textBox15.TabIndex = 110;
			this.textBox15.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox14.BackColor = System.Drawing.SystemColors.Control;
			this.textBox14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox14.Enabled = false;
			this.textBox14.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox14.Location = new System.Drawing.Point(260, 125);
			this.textBox14.Name = "textBox14";
			this.textBox14.Size = new System.Drawing.Size(80, 29);
			this.textBox14.TabIndex = 109;
			this.textBox14.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox13.BackColor = System.Drawing.SystemColors.Control;
			this.textBox13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox13.Enabled = false;
			this.textBox13.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox13.Location = new System.Drawing.Point(174, 125);
			this.textBox13.Name = "textBox13";
			this.textBox13.Size = new System.Drawing.Size(80, 29);
			this.textBox13.TabIndex = 108;
			this.textBox13.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox12.BackColor = System.Drawing.SystemColors.Control;
			this.textBox12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox12.Enabled = false;
			this.textBox12.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox12.Location = new System.Drawing.Point(88, 125);
			this.textBox12.Name = "textBox12";
			this.textBox12.Size = new System.Drawing.Size(80, 29);
			this.textBox12.TabIndex = 107;
			this.textBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label6.Location = new System.Drawing.Point(432, 51);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(80, 24);
			this.label6.TabIndex = 106;
			this.label6.Text = "모듬5";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label5.Location = new System.Drawing.Point(346, 51);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(80, 24);
			this.label5.TabIndex = 105;
			this.label5.Text = "모듬4";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label4.Location = new System.Drawing.Point(260, 51);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(80, 24);
			this.label4.TabIndex = 104;
			this.label4.Text = "모듬3";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label3.Location = new System.Drawing.Point(174, 51);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(80, 24);
			this.label3.TabIndex = 103;
			this.label3.Text = "모듬2";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label2.Location = new System.Drawing.Point(88, 51);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(80, 24);
			this.label2.TabIndex = 102;
			this.label2.Text = "모듬1";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.textBox11.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox11.Location = new System.Drawing.Point(230, 206);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new System.Drawing.Size(30, 29);
			this.textBox11.TabIndex = 101;
			this.textBox11.Visible = false;
			this.textBox10.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox10.Location = new System.Drawing.Point(194, 206);
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new System.Drawing.Size(30, 29);
			this.textBox10.TabIndex = 100;
			this.textBox10.Visible = false;
			this.textBox9.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox9.Location = new System.Drawing.Point(160, 206);
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new System.Drawing.Size(30, 29);
			this.textBox9.TabIndex = 99;
			this.textBox9.Visible = false;
			this.textBox8.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox8.Location = new System.Drawing.Point(124, 206);
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new System.Drawing.Size(30, 29);
			this.textBox8.TabIndex = 98;
			this.textBox8.Visible = false;
			this.textBox7.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox7.Location = new System.Drawing.Point(88, 206);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new System.Drawing.Size(30, 29);
			this.textBox7.TabIndex = 97;
			this.textBox7.Visible = false;
			this.textBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox6.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox6.Location = new System.Drawing.Point(432, 90);
			this.textBox6.MaxLength = 3;
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new System.Drawing.Size(80, 29);
			this.textBox6.TabIndex = 96;
			this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox5.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox5.Location = new System.Drawing.Point(346, 90);
			this.textBox5.MaxLength = 3;
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(80, 29);
			this.textBox5.TabIndex = 95;
			this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox4.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox4.Location = new System.Drawing.Point(260, 90);
			this.textBox4.MaxLength = 3;
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(80, 29);
			this.textBox4.TabIndex = 94;
			this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox3.Location = new System.Drawing.Point(174, 90);
			this.textBox3.MaxLength = 3;
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(80, 29);
			this.textBox3.TabIndex = 93;
			this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox2.Location = new System.Drawing.Point(88, 90);
			this.textBox2.MaxLength = 3;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(80, 29);
			this.textBox2.TabIndex = 92;
			this.textBox2.Text = "모듬1";
			this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(12, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(154, 24);
			this.label1.TabIndex = 17;
			this.label1.Text = "▶ 집계, 이름바꾸기";
			this.textBox39.BackColor = System.Drawing.SystemColors.Control;
			this.textBox39.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox39.Enabled = false;
			this.textBox39.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox39.Location = new System.Drawing.Point(862, 160);
			this.textBox39.Name = "textBox39";
			this.textBox39.Size = new System.Drawing.Size(80, 29);
			this.textBox39.TabIndex = 140;
			this.textBox39.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox38.BackColor = System.Drawing.SystemColors.Control;
			this.textBox38.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox38.Enabled = false;
			this.textBox38.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox38.Location = new System.Drawing.Point(776, 160);
			this.textBox38.Name = "textBox38";
			this.textBox38.Size = new System.Drawing.Size(80, 29);
			this.textBox38.TabIndex = 139;
			this.textBox38.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox37.BackColor = System.Drawing.SystemColors.Control;
			this.textBox37.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox37.Enabled = false;
			this.textBox37.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox37.Location = new System.Drawing.Point(690, 160);
			this.textBox37.Name = "textBox37";
			this.textBox37.Size = new System.Drawing.Size(80, 29);
			this.textBox37.TabIndex = 138;
			this.textBox37.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox36.BackColor = System.Drawing.SystemColors.Control;
			this.textBox36.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox36.Enabled = false;
			this.textBox36.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox36.Location = new System.Drawing.Point(604, 160);
			this.textBox36.Name = "textBox36";
			this.textBox36.Size = new System.Drawing.Size(80, 29);
			this.textBox36.TabIndex = 137;
			this.textBox36.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox35.BackColor = System.Drawing.SystemColors.Control;
			this.textBox35.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox35.Enabled = false;
			this.textBox35.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox35.Location = new System.Drawing.Point(518, 160);
			this.textBox35.Name = "textBox35";
			this.textBox35.Size = new System.Drawing.Size(80, 29);
			this.textBox35.TabIndex = 136;
			this.textBox35.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox34.BackColor = System.Drawing.SystemColors.Control;
			this.textBox34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox34.Enabled = false;
			this.textBox34.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox34.Location = new System.Drawing.Point(862, 125);
			this.textBox34.Name = "textBox34";
			this.textBox34.Size = new System.Drawing.Size(80, 29);
			this.textBox34.TabIndex = 135;
			this.textBox34.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox33.BackColor = System.Drawing.SystemColors.Control;
			this.textBox33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox33.Enabled = false;
			this.textBox33.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox33.Location = new System.Drawing.Point(776, 125);
			this.textBox33.Name = "textBox33";
			this.textBox33.Size = new System.Drawing.Size(80, 29);
			this.textBox33.TabIndex = 134;
			this.textBox33.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox32.BackColor = System.Drawing.SystemColors.Control;
			this.textBox32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox32.Enabled = false;
			this.textBox32.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox32.Location = new System.Drawing.Point(690, 125);
			this.textBox32.Name = "textBox32";
			this.textBox32.Size = new System.Drawing.Size(80, 29);
			this.textBox32.TabIndex = 133;
			this.textBox32.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox31.BackColor = System.Drawing.SystemColors.Control;
			this.textBox31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox31.Enabled = false;
			this.textBox31.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox31.Location = new System.Drawing.Point(604, 125);
			this.textBox31.Name = "textBox31";
			this.textBox31.Size = new System.Drawing.Size(80, 29);
			this.textBox31.TabIndex = 132;
			this.textBox31.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox30.BackColor = System.Drawing.SystemColors.Control;
			this.textBox30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox30.Enabled = false;
			this.textBox30.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox30.Location = new System.Drawing.Point(518, 125);
			this.textBox30.Name = "textBox30";
			this.textBox30.Size = new System.Drawing.Size(80, 29);
			this.textBox30.TabIndex = 131;
			this.textBox30.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox29.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox29.Location = new System.Drawing.Point(862, 90);
			this.textBox29.MaxLength = 3;
			this.textBox29.Name = "textBox29";
			this.textBox29.Size = new System.Drawing.Size(80, 29);
			this.textBox29.TabIndex = 130;
			this.textBox29.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox28.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox28.Location = new System.Drawing.Point(776, 90);
			this.textBox28.MaxLength = 3;
			this.textBox28.Name = "textBox28";
			this.textBox28.Size = new System.Drawing.Size(80, 29);
			this.textBox28.TabIndex = 129;
			this.textBox28.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox27.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox27.Location = new System.Drawing.Point(690, 90);
			this.textBox27.MaxLength = 3;
			this.textBox27.Name = "textBox27";
			this.textBox27.Size = new System.Drawing.Size(80, 29);
			this.textBox27.TabIndex = 128;
			this.textBox27.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox26.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox26.Location = new System.Drawing.Point(604, 90);
			this.textBox26.MaxLength = 3;
			this.textBox26.Name = "textBox26";
			this.textBox26.Size = new System.Drawing.Size(80, 29);
			this.textBox26.TabIndex = 127;
			this.textBox26.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox25.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox25.Location = new System.Drawing.Point(518, 90);
			this.textBox25.MaxLength = 3;
			this.textBox25.Name = "textBox25";
			this.textBox25.Size = new System.Drawing.Size(80, 29);
			this.textBox25.TabIndex = 126;
			this.textBox25.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label20.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label20.Location = new System.Drawing.Point(862, 51);
			this.label20.Name = "label20";
			this.label20.Size = new System.Drawing.Size(80, 24);
			this.label20.TabIndex = 125;
			this.label20.Text = "모듬10";
			this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label19.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label19.Location = new System.Drawing.Point(776, 51);
			this.label19.Name = "label19";
			this.label19.Size = new System.Drawing.Size(80, 24);
			this.label19.TabIndex = 124;
			this.label19.Text = "모듬9";
			this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label18.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label18.Location = new System.Drawing.Point(690, 51);
			this.label18.Name = "label18";
			this.label18.Size = new System.Drawing.Size(80, 24);
			this.label18.TabIndex = 123;
			this.label18.Text = "모듬8";
			this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label17.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label17.Location = new System.Drawing.Point(604, 51);
			this.label17.Name = "label17";
			this.label17.Size = new System.Drawing.Size(80, 24);
			this.label17.TabIndex = 122;
			this.label17.Text = "모듬7";
			this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label16.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label16.Location = new System.Drawing.Point(518, 51);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(80, 24);
			this.label16.TabIndex = 121;
			this.label16.Text = "모듬6";
			this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.textBox44.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox44.Location = new System.Drawing.Point(410, 206);
			this.textBox44.Name = "textBox44";
			this.textBox44.Size = new System.Drawing.Size(30, 29);
			this.textBox44.TabIndex = 145;
			this.textBox44.Visible = false;
			this.textBox43.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox43.Location = new System.Drawing.Point(374, 206);
			this.textBox43.Name = "textBox43";
			this.textBox43.Size = new System.Drawing.Size(30, 29);
			this.textBox43.TabIndex = 144;
			this.textBox43.Visible = false;
			this.textBox42.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox42.Location = new System.Drawing.Point(338, 206);
			this.textBox42.Name = "textBox42";
			this.textBox42.Size = new System.Drawing.Size(30, 29);
			this.textBox42.TabIndex = 143;
			this.textBox42.Visible = false;
			this.textBox41.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox41.Location = new System.Drawing.Point(302, 206);
			this.textBox41.Name = "textBox41";
			this.textBox41.Size = new System.Drawing.Size(30, 29);
			this.textBox41.TabIndex = 142;
			this.textBox41.Visible = false;
			this.textBox40.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox40.Location = new System.Drawing.Point(266, 206);
			this.textBox40.Name = "textBox40";
			this.textBox40.Size = new System.Drawing.Size(30, 29);
			this.textBox40.TabIndex = 141;
			this.textBox40.Visible = false;
			this.button8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button8.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button8.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button8.FlatAppearance.BorderSize = 0;
			this.button8.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button8.ForeColor = System.Drawing.Color.Black;
			this.button8.Location = new System.Drawing.Point(1151, 20);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(125, 36);
			this.button8.TabIndex = 97;
			this.button8.Text = "집계, 이름바꾸기";
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.button8_Click);
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.dataGridView1.Location = new System.Drawing.Point(12, 109);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.RowTemplate.Height = 23;
			this.dataGridView1.Size = new System.Drawing.Size(1552, 607);
			this.dataGridView1.TabIndex = 96;
			this.dataGridView1.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseClick);
			this.dataGridView1.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
			this.button7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button7.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button7.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button7.FlatAppearance.BorderSize = 0;
			this.button7.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button7.ForeColor = System.Drawing.Color.Black;
			this.button7.Location = new System.Drawing.Point(409, 62);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(85, 36);
			this.button7.TabIndex = 95;
			this.button7.Text = "전체보기";
			this.button7.UseVisualStyleBackColor = false;
			this.button7.Click += new System.EventHandler(this.button7_Click);
			this.radioButton5.AutoSize = true;
			this.radioButton5.BackColor = System.Drawing.Color.Transparent;
			this.radioButton5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton5.Location = new System.Drawing.Point(397, 19);
			this.radioButton5.Name = "radioButton5";
			this.radioButton5.Size = new System.Drawing.Size(83, 23);
			this.radioButton5.TabIndex = 94;
			this.radioButton5.Text = "비신도만";
			this.radioButton5.UseVisualStyleBackColor = false;
			this.radioButton5.CheckedChanged += new System.EventHandler(this.radioButton5_CheckedChanged);
			this.radioButton3.AutoSize = true;
			this.radioButton3.BackColor = System.Drawing.Color.Transparent;
			this.radioButton3.Checked = true;
			this.radioButton3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton3.Location = new System.Drawing.Point(235, 19);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(83, 23);
			this.radioButton3.TabIndex = 92;
			this.radioButton3.TabStop = true;
			this.radioButton3.Text = "모두보기";
			this.radioButton3.UseVisualStyleBackColor = false;
			this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
			this.radioButton4.AutoSize = true;
			this.radioButton4.BackColor = System.Drawing.Color.Transparent;
			this.radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton4.Location = new System.Drawing.Point(323, 19);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(69, 23);
			this.radioButton4.TabIndex = 93;
			this.radioButton4.Text = "신도만";
			this.radioButton4.UseVisualStyleBackColor = false;
			this.radioButton4.CheckedChanged += new System.EventHandler(this.radioButton4_CheckedChanged);
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.ImeMode = System.Windows.Forms.ImeMode.Hangul;
			this.textBox1.Location = new System.Drawing.Point(118, 69);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(285, 25);
			this.textBox1.TabIndex = 91;
			this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox1_KeyDown);
			this.comboBox1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[5] { "대주성명순", "주소순", "축원번호순", "전화번호순", "휴대전화순" });
			this.comboBox1.Location = new System.Drawing.Point(12, 69);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(100, 25);
			this.comboBox1.TabIndex = 90;
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.button6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button6.BackColor = System.Drawing.Color.Ivory;
			this.button6.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button6.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button6.Location = new System.Drawing.Point(1060, 20);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(85, 36);
			this.button6.TabIndex = 87;
			this.button6.Text = "모듬5";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			this.button5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button5.BackColor = System.Drawing.Color.Ivory;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button5.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button5.Location = new System.Drawing.Point(969, 20);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(85, 36);
			this.button5.TabIndex = 86;
			this.button5.Text = "모듬4";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.Ivory;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button4.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button4.Location = new System.Drawing.Point(878, 20);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(85, 36);
			this.button4.TabIndex = 85;
			this.button4.Text = "모듬3";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.Ivory;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button3.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button3.Location = new System.Drawing.Point(787, 20);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(85, 36);
			this.button3.TabIndex = 84;
			this.button3.Text = "모듬2";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.Ivory;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button2.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button2.Location = new System.Drawing.Point(696, 20);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(85, 36);
			this.button2.TabIndex = 83;
			this.button2.Text = "모듬1";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderSize = 0;
			this.button1.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(608, 62);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(82, 36);
			this.button1.TabIndex = 82;
			this.button1.Text = "모두보기";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.groupBox1.BackColor = System.Drawing.Color.Transparent;
			this.groupBox1.Controls.Add(this.radioButton1);
			this.groupBox1.Controls.Add(this.radioButton2);
			this.groupBox1.Location = new System.Drawing.Point(12, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(197, 47);
			this.groupBox1.TabIndex = 81;
			this.groupBox1.TabStop = false;
			this.radioButton1.AutoSize = true;
			this.radioButton1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton1.Location = new System.Drawing.Point(10, 16);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(83, 23);
			this.radioButton1.TabIndex = 81;
			this.radioButton1.Text = "전체신도";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
			this.radioButton2.AutoSize = true;
			this.radioButton2.Checked = true;
			this.radioButton2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.radioButton2.Location = new System.Drawing.Point(97, 16);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(97, 23);
			this.radioButton2.TabIndex = 82;
			this.radioButton2.TabStop = true;
			this.radioButton2.Text = "모듬신도만";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
			this.button11.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button11.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button11.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button11.FlatAppearance.BorderSize = 0;
			this.button11.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button11.ForeColor = System.Drawing.Color.Black;
			this.button11.Location = new System.Drawing.Point(1282, 20);
			this.button11.Name = "button11";
			this.button11.Size = new System.Drawing.Size(110, 36);
			this.button11.TabIndex = 100;
			this.button11.Text = "모듬신도 인쇄";
			this.button11.UseVisualStyleBackColor = false;
			this.button11.Click += new System.EventHandler(this.button11_Click);
			this.button12.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button12.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button12.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button12.FlatAppearance.BorderSize = 0;
			this.button12.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button12.ForeColor = System.Drawing.Color.Black;
			this.button12.Location = new System.Drawing.Point(1398, 20);
			this.button12.Name = "button12";
			this.button12.Size = new System.Drawing.Size(80, 36);
			this.button12.TabIndex = 101;
			this.button12.Text = "SMS전송";
			this.button12.UseVisualStyleBackColor = false;
			this.button12.Click += new System.EventHandler(this.button12_Click);
			this.button13.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button13.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button13.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button13.FlatAppearance.BorderSize = 0;
			this.button13.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button13.ForeColor = System.Drawing.Color.Black;
			this.button13.Location = new System.Drawing.Point(1484, 20);
			this.button13.Name = "button13";
			this.button13.Size = new System.Drawing.Size(80, 36);
			this.button13.TabIndex = 102;
			this.button13.Text = "Excel변환";
			this.button13.UseVisualStyleBackColor = false;
			this.button13.Click += new System.EventHandler(this.button13_Click);
			this.panel3.AutoScroll = true;
			this.panel3.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.label13);
			this.panel3.Controls.Add(this.label12);
			this.panel3.Font = new System.Drawing.Font("굴림", 10f);
			this.panel3.Location = new System.Drawing.Point(700, 376);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(200, 100);
			this.panel3.TabIndex = 103;
			this.panel3.Visible = false;
			this.label13.AutoSize = true;
			this.label13.Font = new System.Drawing.Font("굴림", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label13.Location = new System.Drawing.Point(13, 51);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(173, 16);
			this.label13.TabIndex = 1;
			this.label13.Text = "잠시만 기다려주세요.";
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("굴림", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 129);
			this.label12.Location = new System.Drawing.Point(13, 30);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(173, 16);
			this.label12.TabIndex = 0;
			this.label12.Text = "엑셀로 저장중입니다.";
			this.button14.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button14.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button14.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button14.FlatAppearance.BorderSize = 0;
			this.button14.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button14.ForeColor = System.Drawing.Color.Black;
			this.button14.Location = new System.Drawing.Point(1151, 62);
			this.button14.Name = "button14";
			this.button14.Size = new System.Drawing.Size(155, 36);
			this.button14.TabIndex = 104;
			this.button14.Text = "지정축원 일괄삭제";
			this.button14.UseVisualStyleBackColor = false;
			this.button14.Click += new System.EventHandler(this.button14_Click);
			this.button15.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button15.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button15.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button15.FlatAppearance.BorderSize = 0;
			this.button15.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button15.ForeColor = System.Drawing.Color.Black;
			this.button15.Location = new System.Drawing.Point(1312, 62);
			this.button15.Name = "button15";
			this.button15.Size = new System.Drawing.Size(80, 36);
			this.button15.TabIndex = 105;
			this.button15.Text = "모듬해제";
			this.button15.UseVisualStyleBackColor = false;
			this.button15.Click += new System.EventHandler(this.button15_Click);
			this.button16.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button16.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button16.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button16.FlatAppearance.BorderSize = 0;
			this.button16.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button16.ForeColor = System.Drawing.Color.Black;
			this.button16.Location = new System.Drawing.Point(1398, 62);
			this.button16.Name = "button16";
			this.button16.Size = new System.Drawing.Size(80, 36);
			this.button16.TabIndex = 106;
			this.button16.Text = "집단설정";
			this.button16.UseVisualStyleBackColor = false;
			this.button16.Click += new System.EventHandler(this.button16_Click);
			this.panel2.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.panel12);
			this.panel2.Controls.Add(this.panel11);
			this.panel2.Controls.Add(this.panel10);
			this.panel2.Controls.Add(this.panel31);
			this.panel2.Controls.Add(this.panel30);
			this.panel2.Controls.Add(this.button18);
			this.panel2.Controls.Add(this.button17);
			this.panel2.Controls.Add(this.panel9);
			this.panel2.Controls.Add(this.panel8);
			this.panel2.Controls.Add(this.panel7);
			this.panel2.Controls.Add(this.panel6);
			this.panel2.Controls.Add(this.panel5);
			this.panel2.Controls.Add(this.panel4);
			this.panel2.Controls.Add(this.label10);
			this.panel2.Location = new System.Drawing.Point(986, 109);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(578, 599);
			this.panel2.TabIndex = 107;
			this.panel2.Visible = false;
			this.panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel12.Controls.Add(this.dateTimePicker2);
			this.panel12.Controls.Add(this.dateTimePicker1);
			this.panel12.Controls.Add(this.label15);
			this.panel12.Location = new System.Drawing.Point(228, 301);
			this.panel12.Name = "panel12";
			this.panel12.Size = new System.Drawing.Size(335, 51);
			this.panel12.TabIndex = 124;
			this.panel12.Visible = false;
			this.dateTimePicker2.CustomFormat = "yyyy-MM-dd";
			this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker2.Location = new System.Drawing.Point(153, 10);
			this.dateTimePicker2.Name = "dateTimePicker2";
			this.dateTimePicker2.Size = new System.Drawing.Size(120, 25);
			this.dateTimePicker2.TabIndex = 24;
			this.dateTimePicker1.CustomFormat = "yyyy-MM-dd";
			this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dateTimePicker1.Location = new System.Drawing.Point(10, 10);
			this.dateTimePicker1.Name = "dateTimePicker1";
			this.dateTimePicker1.Size = new System.Drawing.Size(120, 25);
			this.dateTimePicker1.TabIndex = 23;
			this.label15.AutoSize = true;
			this.label15.Font = new System.Drawing.Font("휴먼둥근헤드라인", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
			this.label15.Location = new System.Drawing.Point(132, 13);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(19, 17);
			this.label15.TabIndex = 22;
			this.label15.Text = "~";
			this.panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel11.Controls.Add(this.numericUpDown2);
			this.panel11.Controls.Add(this.label14);
			this.panel11.Controls.Add(this.numericUpDown1);
			this.panel11.Location = new System.Drawing.Point(228, 388);
			this.panel11.Name = "panel11";
			this.panel11.Size = new System.Drawing.Size(335, 51);
			this.panel11.TabIndex = 123;
			this.panel11.Visible = false;
			this.numericUpDown2.Location = new System.Drawing.Point(153, 10);
			this.numericUpDown2.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
			this.numericUpDown2.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numericUpDown2.Name = "numericUpDown2";
			this.numericUpDown2.Size = new System.Drawing.Size(120, 25);
			this.numericUpDown2.TabIndex = 23;
			this.numericUpDown2.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.label14.AutoSize = true;
			this.label14.Font = new System.Drawing.Font("휴먼둥근헤드라인", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 129);
			this.label14.Location = new System.Drawing.Point(132, 13);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(19, 17);
			this.label14.TabIndex = 22;
			this.label14.Text = "~";
			this.numericUpDown1.Location = new System.Drawing.Point(10, 10);
			this.numericUpDown1.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
			this.numericUpDown1.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
			this.numericUpDown1.Name = "numericUpDown1";
			this.numericUpDown1.Size = new System.Drawing.Size(120, 25);
			this.numericUpDown1.TabIndex = 0;
			this.numericUpDown1.Value = new decimal(new int[4] { 1, 0, 0, 0 });
			this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel10.Controls.Add(this.textBox24);
			this.panel10.Controls.Add(this.label11);
			this.panel10.Location = new System.Drawing.Point(228, 475);
			this.panel10.Name = "panel10";
			this.panel10.Size = new System.Drawing.Size(335, 51);
			this.panel10.TabIndex = 122;
			this.panel10.Visible = false;
			this.textBox24.Font = new System.Drawing.Font("굴림", 12f);
			this.textBox24.Location = new System.Drawing.Point(10, 10);
			this.textBox24.Name = "textBox24";
			this.textBox24.Size = new System.Drawing.Size(100, 26);
			this.textBox24.TabIndex = 26;
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("굴림", 10f);
			this.label11.Location = new System.Drawing.Point(112, 15);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(113, 14);
			this.label11.TabIndex = 21;
			this.label11.Text = "씨 성(性)만 모듬";
			this.panel31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel31.Controls.Add(this.button20);
			this.panel31.Controls.Add(this.button21);
			this.panel31.Controls.Add(this.dataGridView7);
			this.panel31.Controls.Add(this.textBox23);
			this.panel31.Controls.Add(this.label32);
			this.panel31.Cursor = System.Windows.Forms.Cursors.Hand;
			this.panel31.Location = new System.Drawing.Point(569, 585);
			this.panel31.Name = "panel31";
			this.panel31.Size = new System.Drawing.Size(370, 424);
			this.panel31.TabIndex = 121;
			this.panel31.Visible = false;
			this.button20.BackColor = System.Drawing.Color.FromArgb(178, 0, 0);
			this.button20.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button20.FlatAppearance.BorderSize = 0;
			this.button20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button20.ForeColor = System.Drawing.Color.White;
			this.button20.Location = new System.Drawing.Point(272, 383);
			this.button20.Name = "button20";
			this.button20.Size = new System.Drawing.Size(85, 36);
			this.button20.TabIndex = 23;
			this.button20.Text = "닫 기";
			this.button20.UseVisualStyleBackColor = false;
			this.button20.Click += new System.EventHandler(this.button20_Click);
			this.button21.BackColor = System.Drawing.Color.FromArgb(178, 0, 0);
			this.button21.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button21.FlatAppearance.BorderSize = 0;
			this.button21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button21.ForeColor = System.Drawing.Color.White;
			this.button21.Location = new System.Drawing.Point(186, 383);
			this.button21.Name = "button21";
			this.button21.Size = new System.Drawing.Size(85, 36);
			this.button21.TabIndex = 22;
			this.button21.Text = "선 택";
			this.button21.UseVisualStyleBackColor = false;
			this.button21.Click += new System.EventHandler(this.button21_Click);
			this.dataGridView7.AllowUserToAddRows = false;
			this.dataGridView7.AllowUserToDeleteRows = false;
			this.dataGridView7.AllowUserToResizeRows = false;
			this.dataGridView7.BackgroundColor = System.Drawing.Color.FromArgb(252, 247, 231);
			this.dataGridView7.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView7.Location = new System.Drawing.Point(15, 41);
			this.dataGridView7.MultiSelect = false;
			this.dataGridView7.Name = "dataGridView7";
			this.dataGridView7.RowHeadersVisible = false;
			this.dataGridView7.RowTemplate.Height = 23;
			this.dataGridView7.Size = new System.Drawing.Size(340, 340);
			this.dataGridView7.TabIndex = 21;
			this.dataGridView7.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView7_CellMouseDoubleClick);
			this.textBox23.Location = new System.Drawing.Point(107, 11);
			this.textBox23.Name = "textBox23";
			this.textBox23.Size = new System.Drawing.Size(120, 25);
			this.textBox23.TabIndex = 20;
			this.textBox23.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox23_KeyDown);
			this.label32.AutoSize = true;
			this.label32.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label32.Location = new System.Drawing.Point(12, 14);
			this.label32.Name = "label32";
			this.label32.Size = new System.Drawing.Size(93, 15);
			this.label32.TabIndex = 13;
			this.label32.Text = "▶ 주소찾기";
			this.panel30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel30.Controls.Add(this.button19);
			this.panel30.Controls.Add(this.textBox22);
			this.panel30.Controls.Add(this.comboBox12);
			this.panel30.Controls.Add(this.radioButton96);
			this.panel30.Controls.Add(this.radioButton97);
			this.panel30.Controls.Add(this.radioButton98);
			this.panel30.Controls.Add(this.label30);
			this.panel30.Controls.Add(this.label31);
			this.panel30.Location = new System.Drawing.Point(228, 154);
			this.panel30.Name = "panel30";
			this.panel30.Size = new System.Drawing.Size(335, 132);
			this.panel30.TabIndex = 120;
			this.panel30.Visible = false;
			this.button19.BackColor = System.Drawing.Color.Snow;
			this.button19.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button19.ForeColor = System.Drawing.Color.Black;
			this.button19.Location = new System.Drawing.Point(276, 68);
			this.button19.Name = "button19";
			this.button19.Size = new System.Drawing.Size(50, 30);
			this.button19.TabIndex = 27;
			this.button19.Text = "찾 기";
			this.button19.UseVisualStyleBackColor = false;
			this.button19.Visible = false;
			this.button19.Click += new System.EventHandler(this.button19_Click);
			this.textBox22.Font = new System.Drawing.Font("굴림", 12f);
			this.textBox22.Location = new System.Drawing.Point(170, 41);
			this.textBox22.Name = "textBox22";
			this.textBox22.Size = new System.Drawing.Size(100, 26);
			this.textBox22.TabIndex = 26;
			this.textBox22.Visible = false;
			this.textBox22.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox22_KeyDown);
			this.comboBox12.Font = new System.Drawing.Font("굴림", 12f);
			this.comboBox12.FormattingEnabled = true;
			this.comboBox12.Items.AddRange(new object[17]
			{
				"강원", "경기", "경남", "경북", "광주", "대구", "대전", "부산", "서울", "세종",
				"울산", "인천", "전남", "전북", "제주", "충남", "충북"
			});
			this.comboBox12.Location = new System.Drawing.Point(170, 72);
			this.comboBox12.Name = "comboBox12";
			this.comboBox12.Size = new System.Drawing.Size(100, 24);
			this.comboBox12.TabIndex = 25;
			this.comboBox12.Visible = false;
			this.radioButton96.AutoSize = true;
			this.radioButton96.Location = new System.Drawing.Point(30, 86);
			this.radioButton96.Name = "radioButton96";
			this.radioButton96.Size = new System.Drawing.Size(96, 23);
			this.radioButton96.TabIndex = 24;
			this.radioButton96.Text = "동, 면 단위";
			this.radioButton96.UseVisualStyleBackColor = true;
			this.radioButton96.CheckedChanged += new System.EventHandler(this.radioButton96_CheckedChanged);
			this.radioButton97.AutoSize = true;
			this.radioButton97.Location = new System.Drawing.Point(30, 62);
			this.radioButton97.Name = "radioButton97";
			this.radioButton97.Size = new System.Drawing.Size(96, 23);
			this.radioButton97.TabIndex = 23;
			this.radioButton97.Text = "구, 군 단위";
			this.radioButton97.UseVisualStyleBackColor = true;
			this.radioButton97.CheckedChanged += new System.EventHandler(this.radioButton97_CheckedChanged);
			this.radioButton98.AutoSize = true;
			this.radioButton98.Checked = true;
			this.radioButton98.Location = new System.Drawing.Point(30, 38);
			this.radioButton98.Name = "radioButton98";
			this.radioButton98.Size = new System.Drawing.Size(124, 23);
			this.radioButton98.TabIndex = 22;
			this.radioButton98.TabStop = true;
			this.radioButton98.Text = "도, 광역시 단위";
			this.radioButton98.UseVisualStyleBackColor = true;
			this.radioButton98.CheckedChanged += new System.EventHandler(this.radioButton98_CheckedChanged);
			this.label30.AutoSize = true;
			this.label30.Font = new System.Drawing.Font("굴림", 9f);
			this.label30.Location = new System.Drawing.Point(167, 104);
			this.label30.Name = "label30";
			this.label30.Size = new System.Drawing.Size(165, 12);
			this.label30.TabIndex = 21;
			this.label30.Text = "선택된 도, 시, 군, 동, 면 입력";
			this.label31.AutoSize = true;
			this.label31.Font = new System.Drawing.Font("굴림", 11f, System.Drawing.FontStyle.Bold);
			this.label31.Location = new System.Drawing.Point(10, 10);
			this.label31.Name = "label31";
			this.label31.Size = new System.Drawing.Size(147, 15);
			this.label31.TabIndex = 4;
			this.label31.Text = "▶ 지역순 범위설정";
			this.button18.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button18.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button18.FlatAppearance.BorderSize = 0;
			this.button18.Font = new System.Drawing.Font("굴림", 10f);
			this.button18.ForeColor = System.Drawing.Color.Black;
			this.button18.Location = new System.Drawing.Point(478, 549);
			this.button18.Name = "button18";
			this.button18.Size = new System.Drawing.Size(85, 36);
			this.button18.TabIndex = 115;
			this.button18.Text = "닫 기";
			this.button18.UseVisualStyleBackColor = false;
			this.button18.Click += new System.EventHandler(this.button18_Click);
			this.button17.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button17.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button17.FlatAppearance.BorderSize = 0;
			this.button17.Font = new System.Drawing.Font("굴림", 10f);
			this.button17.ForeColor = System.Drawing.Color.Black;
			this.button17.Location = new System.Drawing.Point(352, 549);
			this.button17.Name = "button17";
			this.button17.Size = new System.Drawing.Size(120, 36);
			this.button17.TabIndex = 114;
			this.button17.Text = "모듬설정 시작";
			this.button17.UseVisualStyleBackColor = false;
			this.button17.Click += new System.EventHandler(this.button17_Click);
			this.panel9.Controls.Add(this.radioButton18);
			this.panel9.Controls.Add(this.radioButton19);
			this.panel9.Location = new System.Drawing.Point(13, 475);
			this.panel9.Name = "panel9";
			this.panel9.Size = new System.Drawing.Size(200, 51);
			this.panel9.TabIndex = 113;
			this.radioButton18.AutoSize = true;
			this.radioButton18.Location = new System.Drawing.Point(13, 27);
			this.radioButton18.Name = "radioButton18";
			this.radioButton18.Size = new System.Drawing.Size(143, 23);
			this.radioButton18.TabIndex = 94;
			this.radioButton18.Text = "특정 성(性)만 모듬";
			this.radioButton18.UseVisualStyleBackColor = true;
			this.radioButton18.CheckedChanged += new System.EventHandler(this.radioButton18_CheckedChanged);
			this.radioButton19.AutoSize = true;
			this.radioButton19.Checked = true;
			this.radioButton19.Location = new System.Drawing.Point(13, 3);
			this.radioButton19.Name = "radioButton19";
			this.radioButton19.Size = new System.Drawing.Size(171, 23);
			this.radioButton19.TabIndex = 93;
			this.radioButton19.TabStop = true;
			this.radioButton19.Text = "대주 성(性)씨 조건없이";
			this.radioButton19.UseVisualStyleBackColor = true;
			this.panel8.Controls.Add(this.radioButton16);
			this.panel8.Controls.Add(this.radioButton17);
			this.panel8.Location = new System.Drawing.Point(13, 388);
			this.panel8.Name = "panel8";
			this.panel8.Size = new System.Drawing.Size(200, 51);
			this.panel8.TabIndex = 112;
			this.radioButton16.AutoSize = true;
			this.radioButton16.Location = new System.Drawing.Point(13, 27);
			this.radioButton16.Name = "radioButton16";
			this.radioButton16.Size = new System.Drawing.Size(144, 23);
			this.radioButton16.TabIndex = 94;
			this.radioButton16.Text = "축원번호 범위설정";
			this.radioButton16.UseVisualStyleBackColor = true;
			this.radioButton16.CheckedChanged += new System.EventHandler(this.radioButton16_CheckedChanged);
			this.radioButton17.AutoSize = true;
			this.radioButton17.Checked = true;
			this.radioButton17.Location = new System.Drawing.Point(13, 3);
			this.radioButton17.Name = "radioButton17";
			this.radioButton17.Size = new System.Drawing.Size(144, 23);
			this.radioButton17.TabIndex = 93;
			this.radioButton17.TabStop = true;
			this.radioButton17.Text = "축원번호 구분없이";
			this.radioButton17.UseVisualStyleBackColor = true;
			this.panel7.Controls.Add(this.radioButton12);
			this.panel7.Controls.Add(this.radioButton15);
			this.panel7.Location = new System.Drawing.Point(13, 301);
			this.panel7.Name = "panel7";
			this.panel7.Size = new System.Drawing.Size(200, 51);
			this.panel7.TabIndex = 111;
			this.radioButton12.AutoSize = true;
			this.radioButton12.Location = new System.Drawing.Point(13, 27);
			this.radioButton12.Name = "radioButton12";
			this.radioButton12.Size = new System.Drawing.Size(158, 23);
			this.radioButton12.TabIndex = 94;
			this.radioButton12.Text = "축원작성일 범위설정";
			this.radioButton12.UseVisualStyleBackColor = true;
			this.radioButton12.CheckedChanged += new System.EventHandler(this.radioButton12_CheckedChanged);
			this.radioButton15.AutoSize = true;
			this.radioButton15.Checked = true;
			this.radioButton15.Location = new System.Drawing.Point(13, 3);
			this.radioButton15.Name = "radioButton15";
			this.radioButton15.Size = new System.Drawing.Size(158, 23);
			this.radioButton15.TabIndex = 93;
			this.radioButton15.TabStop = true;
			this.radioButton15.Text = "축원작성일 구분없이";
			this.radioButton15.UseVisualStyleBackColor = true;
			this.panel6.Controls.Add(this.radioButton13);
			this.panel6.Controls.Add(this.radioButton14);
			this.panel6.Location = new System.Drawing.Point(13, 154);
			this.panel6.Name = "panel6";
			this.panel6.Size = new System.Drawing.Size(200, 51);
			this.panel6.TabIndex = 110;
			this.radioButton13.AutoSize = true;
			this.radioButton13.Location = new System.Drawing.Point(13, 27);
			this.radioButton13.Name = "radioButton13";
			this.radioButton13.Size = new System.Drawing.Size(116, 23);
			this.radioButton13.TabIndex = 94;
			this.radioButton13.Text = "원하는 지역만";
			this.radioButton13.UseVisualStyleBackColor = true;
			this.radioButton13.CheckedChanged += new System.EventHandler(this.radioButton13_CheckedChanged);
			this.radioButton14.AutoSize = true;
			this.radioButton14.Checked = true;
			this.radioButton14.Location = new System.Drawing.Point(13, 3);
			this.radioButton14.Name = "radioButton14";
			this.radioButton14.Size = new System.Drawing.Size(111, 23);
			this.radioButton14.TabIndex = 93;
			this.radioButton14.TabStop = true;
			this.radioButton14.Text = "지역구분없이";
			this.radioButton14.UseVisualStyleBackColor = true;
			this.panel5.Controls.Add(this.radioButton9);
			this.panel5.Controls.Add(this.radioButton10);
			this.panel5.Controls.Add(this.radioButton11);
			this.panel5.Location = new System.Drawing.Point(363, 47);
			this.panel5.Name = "panel5";
			this.panel5.Size = new System.Drawing.Size(200, 81);
			this.panel5.TabIndex = 109;
			this.radioButton9.AutoSize = true;
			this.radioButton9.Location = new System.Drawing.Point(13, 51);
			this.radioButton9.Name = "radioButton9";
			this.radioButton9.Size = new System.Drawing.Size(130, 23);
			this.radioButton9.TabIndex = 95;
			this.radioButton9.Text = "주소불명 신도만";
			this.radioButton9.UseVisualStyleBackColor = true;
			this.radioButton10.AutoSize = true;
			this.radioButton10.Location = new System.Drawing.Point(13, 27);
			this.radioButton10.Name = "radioButton10";
			this.radioButton10.Size = new System.Drawing.Size(163, 23);
			this.radioButton10.TabIndex = 94;
			this.radioButton10.Text = "우편발송 가능 신도만";
			this.radioButton10.UseVisualStyleBackColor = true;
			this.radioButton11.AutoSize = true;
			this.radioButton11.Checked = true;
			this.radioButton11.Location = new System.Drawing.Point(13, 3);
			this.radioButton11.Name = "radioButton11";
			this.radioButton11.Size = new System.Drawing.Size(144, 23);
			this.radioButton11.TabIndex = 93;
			this.radioButton11.TabStop = true;
			this.radioButton11.Text = "주소불명 조건없이";
			this.radioButton11.UseVisualStyleBackColor = true;
			this.panel4.Controls.Add(this.radioButton8);
			this.panel4.Controls.Add(this.radioButton7);
			this.panel4.Controls.Add(this.radioButton6);
			this.panel4.Location = new System.Drawing.Point(13, 47);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(200, 81);
			this.panel4.TabIndex = 108;
			this.radioButton8.AutoSize = true;
			this.radioButton8.Location = new System.Drawing.Point(13, 51);
			this.radioButton8.Name = "radioButton8";
			this.radioButton8.Size = new System.Drawing.Size(88, 23);
			this.radioButton8.TabIndex = 95;
			this.radioButton8.Text = "비 신도만";
			this.radioButton8.UseVisualStyleBackColor = true;
			this.radioButton7.AutoSize = true;
			this.radioButton7.Location = new System.Drawing.Point(13, 27);
			this.radioButton7.Name = "radioButton7";
			this.radioButton7.Size = new System.Drawing.Size(69, 23);
			this.radioButton7.TabIndex = 94;
			this.radioButton7.Text = "신도만";
			this.radioButton7.UseVisualStyleBackColor = true;
			this.radioButton6.AutoSize = true;
			this.radioButton6.Checked = true;
			this.radioButton6.Location = new System.Drawing.Point(13, 3);
			this.radioButton6.Name = "radioButton6";
			this.radioButton6.Size = new System.Drawing.Size(164, 23);
			this.radioButton6.TabIndex = 93;
			this.radioButton6.TabStop = true;
			this.radioButton6.Text = "신도/비신도 조건없이";
			this.radioButton6.UseVisualStyleBackColor = true;
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("굴림", 10f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(10, 10);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(202, 14);
			this.label10.TabIndex = 18;
			this.label10.Text = "▶ 모듬 조건을 설정 하세요.";
			this.button22.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button22.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button22.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button22.FlatAppearance.BorderSize = 0;
			this.button22.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.button22.ForeColor = System.Drawing.Color.Black;
			this.button22.Location = new System.Drawing.Point(500, 62);
			this.button22.Name = "button22";
			this.button22.Size = new System.Drawing.Size(85, 36);
			this.button22.TabIndex = 108;
			this.button22.Text = "축원보기";
			this.button22.UseVisualStyleBackColor = false;
			this.button22.Click += new System.EventHandler(this.button22_Click);
			this.button23.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button23.BackColor = System.Drawing.Color.Ivory;
			this.button23.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button23.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button23.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button23.Location = new System.Drawing.Point(696, 62);
			this.button23.Name = "button23";
			this.button23.Size = new System.Drawing.Size(85, 36);
			this.button23.TabIndex = 109;
			this.button23.Text = "모듬6";
			this.button23.UseVisualStyleBackColor = false;
			this.button23.Click += new System.EventHandler(this.button23_Click);
			this.button24.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button24.BackColor = System.Drawing.Color.Ivory;
			this.button24.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button24.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button24.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button24.Location = new System.Drawing.Point(787, 62);
			this.button24.Name = "button24";
			this.button24.Size = new System.Drawing.Size(85, 36);
			this.button24.TabIndex = 110;
			this.button24.Text = "모듬7";
			this.button24.UseVisualStyleBackColor = false;
			this.button24.Click += new System.EventHandler(this.button24_Click);
			this.button25.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button25.BackColor = System.Drawing.Color.Ivory;
			this.button25.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button25.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button25.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button25.Location = new System.Drawing.Point(878, 62);
			this.button25.Name = "button25";
			this.button25.Size = new System.Drawing.Size(85, 36);
			this.button25.TabIndex = 111;
			this.button25.Text = "모듬8";
			this.button25.UseVisualStyleBackColor = false;
			this.button25.Click += new System.EventHandler(this.button25_Click);
			this.button26.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button26.BackColor = System.Drawing.Color.Ivory;
			this.button26.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button26.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button26.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button26.Location = new System.Drawing.Point(969, 62);
			this.button26.Name = "button26";
			this.button26.Size = new System.Drawing.Size(85, 36);
			this.button26.TabIndex = 112;
			this.button26.Text = "모듬9";
			this.button26.UseVisualStyleBackColor = false;
			this.button26.Click += new System.EventHandler(this.button26_Click);
			this.button27.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button27.BackColor = System.Drawing.Color.Ivory;
			this.button27.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button27.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.button27.ForeColor = System.Drawing.SystemColors.ControlText;
			this.button27.Location = new System.Drawing.Point(1060, 62);
			this.button27.Name = "button27";
			this.button27.Size = new System.Drawing.Size(85, 36);
			this.button27.TabIndex = 113;
			this.button27.Text = "모듬10";
			this.button27.UseVisualStyleBackColor = false;
			this.button27.Click += new System.EventHandler(this.button27_Click);
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(1576, 743);
			base.Controls.Add(this.button22);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.button16);
			base.Controls.Add(this.button15);
			base.Controls.Add(this.button14);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.button13);
			base.Controls.Add(this.button12);
			base.Controls.Add(this.button11);
			base.Controls.Add(this.button10);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.button8);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.button7);
			base.Controls.Add(this.radioButton5);
			base.Controls.Add(this.radioButton3);
			base.Controls.Add(this.radioButton4);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.comboBox1);
			base.Controls.Add(this.button6);
			base.Controls.Add(this.button5);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.button27);
			base.Controls.Add(this.button26);
			base.Controls.Add(this.button25);
			base.Controls.Add(this.button24);
			base.Controls.Add(this.button23);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.MaximumSize = new System.Drawing.Size(0, 0);
			base.Name = "Modeum";
			base.Load += new System.EventHandler(this.Modeum_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel12.ResumeLayout(false);
			this.panel12.PerformLayout();
			this.panel11.ResumeLayout(false);
			this.panel11.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown2).EndInit();
			((System.ComponentModel.ISupportInitialize)this.numericUpDown1).EndInit();
			this.panel10.ResumeLayout(false);
			this.panel10.PerformLayout();
			this.panel31.ResumeLayout(false);
			this.panel31.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.dataGridView7).EndInit();
			this.panel30.ResumeLayout(false);
			this.panel30.PerformLayout();
			this.panel9.ResumeLayout(false);
			this.panel9.PerformLayout();
			this.panel8.ResumeLayout(false);
			this.panel8.PerformLayout();
			this.panel7.ResumeLayout(false);
			this.panel7.PerformLayout();
			this.panel6.ResumeLayout(false);
			this.panel6.PerformLayout();
			this.panel5.ResumeLayout(false);
			this.panel5.PerformLayout();
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
