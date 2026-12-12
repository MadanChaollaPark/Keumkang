using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class GibukB01 : PRT_Class
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		public static DataSet ds;

		private DataTable dt;

		private MySqlDataReader dr;

		public static bool FrmChild1;

		private string qry2 = "";

		private string qry3 = "";

		private int Chusk1;

		private string txt1 = "";

		private string txt2 = "";

		private string txt3 = "";

		private string txt4 = "";

		private string txt5 = "";

		private string txt6 = "";

		private string txt7 = "";

		private string txt8 = "";

		private string txt9 = "";

		private string txt10 = "";

		private IContainer components;

		private Label label1;

		private Button button1;

		private Button button2;

		private Label label4;

		private Label label2;

		private Label label3;

		private Label label5;

		private Panel panel2;

		private TextBox textBox2;

		private Label label6;

		private Panel panel1;

		private TextBox textBox1;

		private Panel panel3;

		private TextBox textBox3;

		private Panel panel4;

		private TextBox textBox4;

		private Label label7;

		private Label label8;

		private Label label9;

		private Label label10;

		private Label label11;

		private Panel panel5;

		private TextBox textBox8;

		private TextBox textBox7;

		private TextBox textBox6;

		private TextBox textBox5;

		private Panel panel6;

		private TextBox textBox9;

		private TextBox textBox10;

		private TextBox textBox11;

		private TextBox textBox12;

		private Panel panel7;

		private TextBox textBox13;

		private TextBox textBox14;

		private TextBox textBox15;

		private TextBox textBox16;

		private Panel panel8;

		private TextBox textBox17;

		private TextBox textBox18;

		private TextBox textBox19;

		private TextBox textBox20;

		private Panel panel9;

		private TextBox textBox21;

		private TextBox textBox22;

		private TextBox textBox23;

		private TextBox textBox24;

		private Panel panel10;

		private TextBox textBox25;

		private TextBox textBox26;

		private TextBox textBox27;

		private TextBox textBox28;

		private Panel panel11;

		private TextBox textBox29;

		private TextBox textBox30;

		private TextBox textBox31;

		private TextBox textBox32;

		private Panel panel12;

		private TextBox textBox33;

		private TextBox textBox34;

		private TextBox textBox35;

		private TextBox textBox36;

		private Panel panel13;

		private TextBox textBox37;

		private TextBox textBox38;

		private TextBox textBox39;

		private TextBox textBox40;

		private Panel panel14;

		private TextBox textBox41;

		private TextBox textBox42;

		private TextBox textBox43;

		private TextBox textBox44;

		private Panel panel15;

		private TextBox textBox45;

		private TextBox textBox46;

		private TextBox textBox47;

		private TextBox textBox48;

		private Panel panel16;

		private TextBox textBox49;

		private TextBox textBox50;

		private TextBox textBox51;

		private TextBox textBox52;

		private Label label13;

		private TextBox textBox54;

		private Panel panel18;

		public GibukB01()
		{
			InitializeComponent();
		}

		private void GibukB01_FormClosing(object sender, FormClosingEventArgs e)
		{
			Gysel01.FrmChild2 = false;
		}

		private void GibukB01_Load(object sender, EventArgs e)
		{
			textBox2.Text = Chukwon.Chuk_Daeju;
			textBox3.Text = Chukwon.Chuk_Juso;
			for (int i = 0; i < Chukwon.SijuList1.Count; i++)
			{
				switch (i)
				{
				case 0:
					textBox5.Text = Chukwon.SijuList1[i].ToString();
					textBox8.Text = Chukwon.SijuList2[i].ToString();
					textBox7.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 1:
					textBox12.Text = Chukwon.SijuList1[i].ToString();
					textBox9.Text = Chukwon.SijuList2[i].ToString();
					textBox10.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 2:
					textBox20.Text = Chukwon.SijuList1[i].ToString();
					textBox17.Text = Chukwon.SijuList2[i].ToString();
					textBox18.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 3:
					textBox16.Text = Chukwon.SijuList1[i].ToString();
					textBox13.Text = Chukwon.SijuList2[i].ToString();
					textBox14.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 4:
					textBox24.Text = Chukwon.SijuList1[i].ToString();
					textBox21.Text = Chukwon.SijuList2[i].ToString();
					textBox22.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 5:
					textBox44.Text = Chukwon.SijuList1[i].ToString();
					textBox41.Text = Chukwon.SijuList2[i].ToString();
					textBox42.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 6:
					textBox40.Text = Chukwon.SijuList1[i].ToString();
					textBox37.Text = Chukwon.SijuList2[i].ToString();
					textBox38.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 7:
					textBox36.Text = Chukwon.SijuList1[i].ToString();
					textBox33.Text = Chukwon.SijuList2[i].ToString();
					textBox34.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 8:
					textBox32.Text = Chukwon.SijuList1[i].ToString();
					textBox29.Text = Chukwon.SijuList2[i].ToString();
					textBox30.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 9:
					textBox28.Text = Chukwon.SijuList1[i].ToString();
					textBox25.Text = Chukwon.SijuList2[i].ToString();
					textBox26.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 10:
					textBox52.Text = Chukwon.SijuList1[i].ToString();
					textBox49.Text = Chukwon.SijuList2[i].ToString();
					textBox50.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				case 11:
					textBox48.Text = Chukwon.SijuList1[i].ToString();
					textBox45.Text = Chukwon.SijuList2[i].ToString();
					textBox46.Text = Convert.ToInt32(Chukwon.SijuList3[i]).ToString("#,##0");
					break;
				}
			}
			textBox54.Text = Convert.ToInt32(DateTime.Now.ToString("yyyy")) + 544 + DateTime.Now.ToString(" (yyyy)년 MM월 dd일");
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			ds = new DataSet();
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("no", typeof(string));
			dataTable.Columns.Add("irum1", typeof(string));
			dataTable.Columns.Add("jsno1", typeof(string));
			dataTable.Columns.Add("juso1", typeof(string));
			dataTable.Columns.Add("juso2", typeof(string));
			dataTable.Columns.Add("gubun", typeof(string));
			dataTable.Columns.Add("nalja", typeof(string));
			dataTable.Columns.Add("pname", typeof(string));
			dataTable.Columns.Add("keum", typeof(long));
			dataTable.Columns.Add("irum4", typeof(string));
			dataTable.Columns.Add("juso3", typeof(string));
			dataTable.Columns.Add("irum5", typeof(string));
			dataTable.Columns.Add("bnalja", typeof(string));
			txt1 = "1";
			txt2 = textBox2.Text;
			txt3 = textBox1.Text;
			txt4 = textBox3.Text;
			txt5 = textBox4.Text;
			txt7 = textBox54.Text;
			txt8 = textBox2.Text;
			qry2 = "";
			qry2 = "select txt1, txt3 from gbk_set";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				txt9 = dr[0].ToString();
				txt10 = dr[1].ToString();
			}
			dr.Close();
			if (textBox5.Text != "")
			{
				string text = textBox7.Text.Replace(",", "");
				if (text == "")
				{
					text = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox6.Text + "', '" + textBox5.Text + "', '" + textBox8.Text + "', " + text + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox12.Text != "")
			{
				string text2 = textBox10.Text.Replace(",", "");
				if (text2 == "")
				{
					text2 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox11.Text + "', '" + textBox12.Text + "', '" + textBox9.Text + "', " + text2 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox20.Text != "")
			{
				string text3 = textBox18.Text.Replace(",", "");
				if (text3 == "")
				{
					text3 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox19.Text + "', '" + textBox20.Text + "', '" + textBox17.Text + "', " + text3 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox16.Text != "")
			{
				string text4 = textBox14.Text.Replace(",", "");
				if (text4 == "")
				{
					text4 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox15.Text + "', '" + textBox16.Text + "', '" + textBox13.Text + "', " + text4 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox24.Text != "")
			{
				string text5 = textBox22.Text.Replace(",", "");
				if (text5 == "")
				{
					text5 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox23.Text + "', '" + textBox24.Text + "', '" + textBox21.Text + "', " + text5 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox44.Text != "")
			{
				string text6 = textBox42.Text.Replace(",", "");
				if (text6 == "")
				{
					text6 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox43.Text + "', '" + textBox44.Text + "', '" + textBox41.Text + "', " + text6 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox40.Text != "")
			{
				string text7 = textBox38.Text.Replace(",", "");
				if (text7 == "")
				{
					text7 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox39.Text + "', '" + textBox40.Text + "', '" + textBox37.Text + "', " + text7 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox36.Text != "")
			{
				string text8 = textBox34.Text.Replace(",", "");
				if (text8 == "")
				{
					text8 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox35.Text + "', '" + textBox36.Text + "', '" + textBox33.Text + "', " + text8 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox32.Text != "")
			{
				string text9 = textBox30.Text.Replace(",", "");
				if (text9 == "")
				{
					text9 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox31.Text + "', '" + textBox32.Text + "', '" + textBox29.Text + "', " + text9 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox28.Text != "")
			{
				string text10 = textBox26.Text.Replace(",", "");
				if (text10 == "")
				{
					text10 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox27.Text + "', '" + textBox28.Text + "', '" + textBox25.Text + "', " + text10 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox52.Text != "")
			{
				string text11 = textBox50.Text.Replace(",", "");
				if (text11 == "")
				{
					text11 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox51.Text + "', '" + textBox52.Text + "', '" + textBox49.Text + "', " + text11 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			if (textBox48.Text != "")
			{
				string text12 = textBox46.Text.Replace(",", "");
				if (text12 == "")
				{
					text12 = "0";
				}
				qry2 = "";
				qry2 = "insert into gbk_tb(no, irum1, jsno1, juso1, juso2, gubun, nalja, pname, keum, irum4, juso3, irum5, bnalja) values('" + txt1 + "', '" + txt2 + "', '" + txt3 + "', '" + txt4 + "', '" + txt5 + "', '" + textBox47.Text + "', '" + textBox48.Text + "', '" + textBox45.Text + "', " + text12 + ", '" + txt8 + "', '" + txt10 + "', '" + txt9 + "', '" + txt7 + "')";
				dbc.DataUpdate(qry2);
			}
			qry2 = "";
			qry2 = "select count(*) from gbk_tb";
			int num = Convert.ToInt32(dbc.GetDataCnt(qry2));
			for (int i = 0; i < 12 - num; i++)
			{
				qry2 = "";
				qry2 = "insert into gbk_tb (keum, bnalja, irum4, juso3, irum5) values(0, '" + txt7 + "', '" + txt8 + "', '" + txt10 + "', '" + txt9 + "')";
				dbc.DataUpdate(qry2);
			}
			qry2 = "";
			qry2 = "select * from gbk_tb order by nalja desc";
			dr = dbc.GetData(qry2);
			while (dr.Read())
			{
				dataTable.Rows.Add(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[6].ToString(), dr[13].ToString(), dr[14].ToString(), dr[15].ToString(), dr[18].ToString(), dr[22].ToString(), dr[10].ToString(), dr[26].ToString(), dr[27].ToString());
			}
			dr.Close();
			qry2 = "";
			qry2 = "delete from gbk_tb where keum = 0";
			dbc.DataUpdate(qry2);
			ds.Tables.Add(dataTable);
			ds.WriteXmlSchema("GibukB01.xml");
			Pre_gbkysg01 pre_gbkysg = new Pre_gbkysg01();
			if (!FrmChild1)
			{
				Pre_gbkysg01.FormGb = "2";
				pre_gbkysg.Show();
				FrmChild1 = true;
			}
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "Pre_gbkysg01")
				{
					openForm.Activate();
					break;
				}
			}
		}

		private void textBox7_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox7.Text.Replace(",", "");
				textBox7.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox7.SelectionStart = textBox7.TextLength;
				textBox7.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox10_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox10.Text.Replace(",", "");
				textBox10.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox10.SelectionStart = textBox10.TextLength;
				textBox10.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox18_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox18.Text.Replace(",", "");
				textBox18.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox18.SelectionStart = textBox18.TextLength;
				textBox18.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox14_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox14.Text.Replace(",", "");
				textBox14.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox14.SelectionStart = textBox14.TextLength;
				textBox14.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox22_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox22.Text.Replace(",", "");
				textBox22.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox22.SelectionStart = textBox22.TextLength;
				textBox22.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox42_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox42.Text.Replace(",", "");
				textBox42.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox42.SelectionStart = textBox42.TextLength;
				textBox42.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox38_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox38.Text.Replace(",", "");
				textBox38.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox38.SelectionStart = textBox38.TextLength;
				textBox38.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox34_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox34.Text.Replace(",", "");
				textBox34.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox34.SelectionStart = textBox34.TextLength;
				textBox34.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox30_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox30.Text.Replace(",", "");
				textBox30.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox30.SelectionStart = textBox30.TextLength;
				textBox30.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox26_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox26.Text.Replace(",", "");
				textBox26.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox26.SelectionStart = textBox26.TextLength;
				textBox26.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox50_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox50.Text.Replace(",", "");
				textBox50.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox50.SelectionStart = textBox50.TextLength;
				textBox50.SelectionLength = 0;
			}
			catch (Exception)
			{
			}
		}

		private void textBox46_TextChanged(object sender, EventArgs e)
		{
			try
			{
				string value = textBox46.Text.Replace(",", "");
				textBox46.Text = $"{Convert.ToDouble(value):#,##0}";
				textBox46.SelectionStart = textBox46.TextLength;
				textBox46.SelectionLength = 0;
			}
			catch (Exception)
			{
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
			this.panel18 = new System.Windows.Forms.Panel();
			this.textBox54 = new System.Windows.Forms.TextBox();
			this.label13 = new System.Windows.Forms.Label();
			this.panel15 = new System.Windows.Forms.Panel();
			this.textBox45 = new System.Windows.Forms.TextBox();
			this.textBox46 = new System.Windows.Forms.TextBox();
			this.textBox47 = new System.Windows.Forms.TextBox();
			this.textBox48 = new System.Windows.Forms.TextBox();
			this.panel16 = new System.Windows.Forms.Panel();
			this.textBox49 = new System.Windows.Forms.TextBox();
			this.textBox50 = new System.Windows.Forms.TextBox();
			this.textBox51 = new System.Windows.Forms.TextBox();
			this.textBox52 = new System.Windows.Forms.TextBox();
			this.panel10 = new System.Windows.Forms.Panel();
			this.textBox25 = new System.Windows.Forms.TextBox();
			this.textBox26 = new System.Windows.Forms.TextBox();
			this.textBox27 = new System.Windows.Forms.TextBox();
			this.textBox28 = new System.Windows.Forms.TextBox();
			this.panel11 = new System.Windows.Forms.Panel();
			this.textBox29 = new System.Windows.Forms.TextBox();
			this.textBox30 = new System.Windows.Forms.TextBox();
			this.textBox31 = new System.Windows.Forms.TextBox();
			this.textBox32 = new System.Windows.Forms.TextBox();
			this.panel12 = new System.Windows.Forms.Panel();
			this.textBox33 = new System.Windows.Forms.TextBox();
			this.textBox34 = new System.Windows.Forms.TextBox();
			this.textBox35 = new System.Windows.Forms.TextBox();
			this.textBox36 = new System.Windows.Forms.TextBox();
			this.panel13 = new System.Windows.Forms.Panel();
			this.textBox37 = new System.Windows.Forms.TextBox();
			this.textBox38 = new System.Windows.Forms.TextBox();
			this.textBox39 = new System.Windows.Forms.TextBox();
			this.textBox40 = new System.Windows.Forms.TextBox();
			this.panel14 = new System.Windows.Forms.Panel();
			this.textBox41 = new System.Windows.Forms.TextBox();
			this.textBox42 = new System.Windows.Forms.TextBox();
			this.textBox43 = new System.Windows.Forms.TextBox();
			this.textBox44 = new System.Windows.Forms.TextBox();
			this.panel9 = new System.Windows.Forms.Panel();
			this.textBox21 = new System.Windows.Forms.TextBox();
			this.textBox22 = new System.Windows.Forms.TextBox();
			this.textBox23 = new System.Windows.Forms.TextBox();
			this.textBox24 = new System.Windows.Forms.TextBox();
			this.panel7 = new System.Windows.Forms.Panel();
			this.textBox13 = new System.Windows.Forms.TextBox();
			this.textBox14 = new System.Windows.Forms.TextBox();
			this.textBox15 = new System.Windows.Forms.TextBox();
			this.textBox16 = new System.Windows.Forms.TextBox();
			this.panel8 = new System.Windows.Forms.Panel();
			this.textBox17 = new System.Windows.Forms.TextBox();
			this.textBox18 = new System.Windows.Forms.TextBox();
			this.textBox19 = new System.Windows.Forms.TextBox();
			this.textBox20 = new System.Windows.Forms.TextBox();
			this.panel6 = new System.Windows.Forms.Panel();
			this.textBox9 = new System.Windows.Forms.TextBox();
			this.textBox10 = new System.Windows.Forms.TextBox();
			this.textBox11 = new System.Windows.Forms.TextBox();
			this.textBox12 = new System.Windows.Forms.TextBox();
			this.panel5 = new System.Windows.Forms.Panel();
			this.textBox8 = new System.Windows.Forms.TextBox();
			this.textBox7 = new System.Windows.Forms.TextBox();
			this.textBox6 = new System.Windows.Forms.TextBox();
			this.textBox5 = new System.Windows.Forms.TextBox();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.panel4 = new System.Windows.Forms.Panel();
			this.textBox4 = new System.Windows.Forms.TextBox();
			this.panel3 = new System.Windows.Forms.Panel();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.panel1 = new System.Windows.Forms.Panel();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.panel2 = new System.Windows.Forms.Panel();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.panel18.SuspendLayout();
			this.panel15.SuspendLayout();
			this.panel16.SuspendLayout();
			this.panel10.SuspendLayout();
			this.panel11.SuspendLayout();
			this.panel12.SuspendLayout();
			this.panel13.SuspendLayout();
			this.panel14.SuspendLayout();
			this.panel9.SuspendLayout();
			this.panel7.SuspendLayout();
			this.panel8.SuspendLayout();
			this.panel6.SuspendLayout();
			this.panel5.SuspendLayout();
			this.panel4.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.panel18.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel18.Controls.Add(this.textBox54);
			this.panel18.Controls.Add(this.label13);
			this.panel18.Location = new System.Drawing.Point(12, 962);
			this.panel18.Name = "panel18";
			this.panel18.Size = new System.Drawing.Size(981, 179);
			this.panel18.TabIndex = 42;
			this.textBox54.BackColor = System.Drawing.Color.White;
			this.textBox54.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox54.Location = new System.Drawing.Point(401, 46);
			this.textBox54.Name = "textBox54";
			this.textBox54.Size = new System.Drawing.Size(290, 29);
			this.textBox54.TabIndex = 41;
			this.label13.BackColor = System.Drawing.Color.Transparent;
			this.label13.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label13.Location = new System.Drawing.Point(348, 31);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(55, 50);
			this.label13.TabIndex = 40;
			this.label13.Text = "날짜 : ";
			this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.panel15.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel15.Controls.Add(this.textBox45);
			this.panel15.Controls.Add(this.textBox46);
			this.panel15.Controls.Add(this.textBox47);
			this.panel15.Controls.Add(this.textBox48);
			this.panel15.Location = new System.Drawing.Point(12, 913);
			this.panel15.Name = "panel15";
			this.panel15.Size = new System.Drawing.Size(981, 50);
			this.panel15.TabIndex = 37;
			this.textBox45.BackColor = System.Drawing.Color.White;
			this.textBox45.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox45.Location = new System.Drawing.Point(761, 11);
			this.textBox45.Name = "textBox45";
			this.textBox45.Size = new System.Drawing.Size(212, 29);
			this.textBox45.TabIndex = 12;
			this.textBox45.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox46.BackColor = System.Drawing.Color.White;
			this.textBox46.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox46.Location = new System.Drawing.Point(453, 11);
			this.textBox46.Name = "textBox46";
			this.textBox46.Size = new System.Drawing.Size(297, 29);
			this.textBox46.TabIndex = 11;
			this.textBox46.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox46.TextChanged += new System.EventHandler(this.textBox46_TextChanged);
			this.textBox47.BackColor = System.Drawing.Color.White;
			this.textBox47.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox47.Location = new System.Drawing.Point(229, 11);
			this.textBox47.Name = "textBox47";
			this.textBox47.Size = new System.Drawing.Size(213, 29);
			this.textBox47.TabIndex = 10;
			this.textBox47.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox48.BackColor = System.Drawing.Color.White;
			this.textBox48.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox48.Location = new System.Drawing.Point(6, 11);
			this.textBox48.Name = "textBox48";
			this.textBox48.Size = new System.Drawing.Size(212, 29);
			this.textBox48.TabIndex = 9;
			this.textBox48.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel16.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel16.Controls.Add(this.textBox49);
			this.panel16.Controls.Add(this.textBox50);
			this.panel16.Controls.Add(this.textBox51);
			this.panel16.Controls.Add(this.textBox52);
			this.panel16.Location = new System.Drawing.Point(12, 864);
			this.panel16.Name = "panel16";
			this.panel16.Size = new System.Drawing.Size(981, 50);
			this.panel16.TabIndex = 36;
			this.textBox49.BackColor = System.Drawing.Color.White;
			this.textBox49.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox49.Location = new System.Drawing.Point(761, 11);
			this.textBox49.Name = "textBox49";
			this.textBox49.Size = new System.Drawing.Size(212, 29);
			this.textBox49.TabIndex = 12;
			this.textBox49.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox50.BackColor = System.Drawing.Color.White;
			this.textBox50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox50.Location = new System.Drawing.Point(453, 11);
			this.textBox50.Name = "textBox50";
			this.textBox50.Size = new System.Drawing.Size(297, 29);
			this.textBox50.TabIndex = 11;
			this.textBox50.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox50.TextChanged += new System.EventHandler(this.textBox50_TextChanged);
			this.textBox51.BackColor = System.Drawing.Color.White;
			this.textBox51.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox51.Location = new System.Drawing.Point(229, 11);
			this.textBox51.Name = "textBox51";
			this.textBox51.Size = new System.Drawing.Size(213, 29);
			this.textBox51.TabIndex = 10;
			this.textBox51.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox52.BackColor = System.Drawing.Color.White;
			this.textBox52.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox52.Location = new System.Drawing.Point(6, 11);
			this.textBox52.Name = "textBox52";
			this.textBox52.Size = new System.Drawing.Size(212, 29);
			this.textBox52.TabIndex = 9;
			this.textBox52.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel10.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel10.Controls.Add(this.textBox25);
			this.panel10.Controls.Add(this.textBox26);
			this.panel10.Controls.Add(this.textBox27);
			this.panel10.Controls.Add(this.textBox28);
			this.panel10.Location = new System.Drawing.Point(12, 815);
			this.panel10.Name = "panel10";
			this.panel10.Size = new System.Drawing.Size(981, 50);
			this.panel10.TabIndex = 35;
			this.textBox25.BackColor = System.Drawing.Color.White;
			this.textBox25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox25.Location = new System.Drawing.Point(761, 11);
			this.textBox25.Name = "textBox25";
			this.textBox25.Size = new System.Drawing.Size(212, 29);
			this.textBox25.TabIndex = 12;
			this.textBox25.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox26.BackColor = System.Drawing.Color.White;
			this.textBox26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox26.Location = new System.Drawing.Point(453, 11);
			this.textBox26.Name = "textBox26";
			this.textBox26.Size = new System.Drawing.Size(297, 29);
			this.textBox26.TabIndex = 11;
			this.textBox26.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox26.TextChanged += new System.EventHandler(this.textBox26_TextChanged);
			this.textBox27.BackColor = System.Drawing.Color.White;
			this.textBox27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox27.Location = new System.Drawing.Point(229, 11);
			this.textBox27.Name = "textBox27";
			this.textBox27.Size = new System.Drawing.Size(213, 29);
			this.textBox27.TabIndex = 10;
			this.textBox27.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox28.BackColor = System.Drawing.Color.White;
			this.textBox28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox28.Location = new System.Drawing.Point(6, 11);
			this.textBox28.Name = "textBox28";
			this.textBox28.Size = new System.Drawing.Size(212, 29);
			this.textBox28.TabIndex = 9;
			this.textBox28.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel11.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel11.Controls.Add(this.textBox29);
			this.panel11.Controls.Add(this.textBox30);
			this.panel11.Controls.Add(this.textBox31);
			this.panel11.Controls.Add(this.textBox32);
			this.panel11.Location = new System.Drawing.Point(12, 766);
			this.panel11.Name = "panel11";
			this.panel11.Size = new System.Drawing.Size(981, 50);
			this.panel11.TabIndex = 34;
			this.textBox29.BackColor = System.Drawing.Color.White;
			this.textBox29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox29.Location = new System.Drawing.Point(761, 11);
			this.textBox29.Name = "textBox29";
			this.textBox29.Size = new System.Drawing.Size(212, 29);
			this.textBox29.TabIndex = 12;
			this.textBox29.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox30.BackColor = System.Drawing.Color.White;
			this.textBox30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox30.Location = new System.Drawing.Point(453, 11);
			this.textBox30.Name = "textBox30";
			this.textBox30.Size = new System.Drawing.Size(297, 29);
			this.textBox30.TabIndex = 11;
			this.textBox30.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox30.TextChanged += new System.EventHandler(this.textBox30_TextChanged);
			this.textBox31.BackColor = System.Drawing.Color.White;
			this.textBox31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox31.Location = new System.Drawing.Point(229, 11);
			this.textBox31.Name = "textBox31";
			this.textBox31.Size = new System.Drawing.Size(213, 29);
			this.textBox31.TabIndex = 10;
			this.textBox31.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox32.BackColor = System.Drawing.Color.White;
			this.textBox32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox32.Location = new System.Drawing.Point(6, 11);
			this.textBox32.Name = "textBox32";
			this.textBox32.Size = new System.Drawing.Size(212, 29);
			this.textBox32.TabIndex = 9;
			this.textBox32.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel12.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel12.Controls.Add(this.textBox33);
			this.panel12.Controls.Add(this.textBox34);
			this.panel12.Controls.Add(this.textBox35);
			this.panel12.Controls.Add(this.textBox36);
			this.panel12.Location = new System.Drawing.Point(12, 717);
			this.panel12.Name = "panel12";
			this.panel12.Size = new System.Drawing.Size(981, 50);
			this.panel12.TabIndex = 33;
			this.textBox33.BackColor = System.Drawing.Color.White;
			this.textBox33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox33.Location = new System.Drawing.Point(761, 11);
			this.textBox33.Name = "textBox33";
			this.textBox33.Size = new System.Drawing.Size(212, 29);
			this.textBox33.TabIndex = 12;
			this.textBox33.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox34.BackColor = System.Drawing.Color.White;
			this.textBox34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox34.Location = new System.Drawing.Point(453, 11);
			this.textBox34.Name = "textBox34";
			this.textBox34.Size = new System.Drawing.Size(297, 29);
			this.textBox34.TabIndex = 11;
			this.textBox34.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox34.TextChanged += new System.EventHandler(this.textBox34_TextChanged);
			this.textBox35.BackColor = System.Drawing.Color.White;
			this.textBox35.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox35.Location = new System.Drawing.Point(229, 11);
			this.textBox35.Name = "textBox35";
			this.textBox35.Size = new System.Drawing.Size(213, 29);
			this.textBox35.TabIndex = 10;
			this.textBox35.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox36.BackColor = System.Drawing.Color.White;
			this.textBox36.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox36.Location = new System.Drawing.Point(6, 11);
			this.textBox36.Name = "textBox36";
			this.textBox36.Size = new System.Drawing.Size(212, 29);
			this.textBox36.TabIndex = 9;
			this.textBox36.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel13.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel13.Controls.Add(this.textBox37);
			this.panel13.Controls.Add(this.textBox38);
			this.panel13.Controls.Add(this.textBox39);
			this.panel13.Controls.Add(this.textBox40);
			this.panel13.Location = new System.Drawing.Point(12, 668);
			this.panel13.Name = "panel13";
			this.panel13.Size = new System.Drawing.Size(981, 50);
			this.panel13.TabIndex = 32;
			this.textBox37.BackColor = System.Drawing.Color.White;
			this.textBox37.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox37.Location = new System.Drawing.Point(761, 11);
			this.textBox37.Name = "textBox37";
			this.textBox37.Size = new System.Drawing.Size(212, 29);
			this.textBox37.TabIndex = 12;
			this.textBox37.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox38.BackColor = System.Drawing.Color.White;
			this.textBox38.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox38.Location = new System.Drawing.Point(453, 11);
			this.textBox38.Name = "textBox38";
			this.textBox38.Size = new System.Drawing.Size(297, 29);
			this.textBox38.TabIndex = 11;
			this.textBox38.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox38.TextChanged += new System.EventHandler(this.textBox38_TextChanged);
			this.textBox39.BackColor = System.Drawing.Color.White;
			this.textBox39.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox39.Location = new System.Drawing.Point(229, 11);
			this.textBox39.Name = "textBox39";
			this.textBox39.Size = new System.Drawing.Size(213, 29);
			this.textBox39.TabIndex = 10;
			this.textBox39.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox40.BackColor = System.Drawing.Color.White;
			this.textBox40.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox40.Location = new System.Drawing.Point(6, 11);
			this.textBox40.Name = "textBox40";
			this.textBox40.Size = new System.Drawing.Size(212, 29);
			this.textBox40.TabIndex = 9;
			this.textBox40.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel14.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel14.Controls.Add(this.textBox41);
			this.panel14.Controls.Add(this.textBox42);
			this.panel14.Controls.Add(this.textBox43);
			this.panel14.Controls.Add(this.textBox44);
			this.panel14.Location = new System.Drawing.Point(12, 619);
			this.panel14.Name = "panel14";
			this.panel14.Size = new System.Drawing.Size(981, 50);
			this.panel14.TabIndex = 31;
			this.textBox41.BackColor = System.Drawing.Color.White;
			this.textBox41.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox41.Location = new System.Drawing.Point(761, 11);
			this.textBox41.Name = "textBox41";
			this.textBox41.Size = new System.Drawing.Size(212, 29);
			this.textBox41.TabIndex = 12;
			this.textBox41.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox42.BackColor = System.Drawing.Color.White;
			this.textBox42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox42.Location = new System.Drawing.Point(453, 11);
			this.textBox42.Name = "textBox42";
			this.textBox42.Size = new System.Drawing.Size(297, 29);
			this.textBox42.TabIndex = 11;
			this.textBox42.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox42.TextChanged += new System.EventHandler(this.textBox42_TextChanged);
			this.textBox43.BackColor = System.Drawing.Color.White;
			this.textBox43.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox43.Location = new System.Drawing.Point(229, 11);
			this.textBox43.Name = "textBox43";
			this.textBox43.Size = new System.Drawing.Size(213, 29);
			this.textBox43.TabIndex = 10;
			this.textBox43.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox44.BackColor = System.Drawing.Color.White;
			this.textBox44.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox44.Location = new System.Drawing.Point(6, 11);
			this.textBox44.Name = "textBox44";
			this.textBox44.Size = new System.Drawing.Size(212, 29);
			this.textBox44.TabIndex = 9;
			this.textBox44.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel9.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel9.Controls.Add(this.textBox21);
			this.panel9.Controls.Add(this.textBox22);
			this.panel9.Controls.Add(this.textBox23);
			this.panel9.Controls.Add(this.textBox24);
			this.panel9.Location = new System.Drawing.Point(12, 570);
			this.panel9.Name = "panel9";
			this.panel9.Size = new System.Drawing.Size(981, 50);
			this.panel9.TabIndex = 30;
			this.textBox21.BackColor = System.Drawing.Color.White;
			this.textBox21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox21.Location = new System.Drawing.Point(761, 11);
			this.textBox21.Name = "textBox21";
			this.textBox21.Size = new System.Drawing.Size(212, 29);
			this.textBox21.TabIndex = 12;
			this.textBox21.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox22.BackColor = System.Drawing.Color.White;
			this.textBox22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox22.Location = new System.Drawing.Point(453, 11);
			this.textBox22.Name = "textBox22";
			this.textBox22.Size = new System.Drawing.Size(297, 29);
			this.textBox22.TabIndex = 11;
			this.textBox22.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox22.TextChanged += new System.EventHandler(this.textBox22_TextChanged);
			this.textBox23.BackColor = System.Drawing.Color.White;
			this.textBox23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox23.Location = new System.Drawing.Point(229, 11);
			this.textBox23.Name = "textBox23";
			this.textBox23.Size = new System.Drawing.Size(213, 29);
			this.textBox23.TabIndex = 10;
			this.textBox23.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox24.BackColor = System.Drawing.Color.White;
			this.textBox24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox24.Location = new System.Drawing.Point(6, 11);
			this.textBox24.Name = "textBox24";
			this.textBox24.Size = new System.Drawing.Size(212, 29);
			this.textBox24.TabIndex = 9;
			this.textBox24.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel7.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel7.Controls.Add(this.textBox13);
			this.panel7.Controls.Add(this.textBox14);
			this.panel7.Controls.Add(this.textBox15);
			this.panel7.Controls.Add(this.textBox16);
			this.panel7.Location = new System.Drawing.Point(12, 521);
			this.panel7.Name = "panel7";
			this.panel7.Size = new System.Drawing.Size(981, 50);
			this.panel7.TabIndex = 29;
			this.textBox13.BackColor = System.Drawing.Color.White;
			this.textBox13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox13.Location = new System.Drawing.Point(761, 11);
			this.textBox13.Name = "textBox13";
			this.textBox13.Size = new System.Drawing.Size(212, 29);
			this.textBox13.TabIndex = 12;
			this.textBox13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox14.BackColor = System.Drawing.Color.White;
			this.textBox14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox14.Location = new System.Drawing.Point(453, 11);
			this.textBox14.Name = "textBox14";
			this.textBox14.Size = new System.Drawing.Size(297, 29);
			this.textBox14.TabIndex = 11;
			this.textBox14.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox14.TextChanged += new System.EventHandler(this.textBox14_TextChanged);
			this.textBox15.BackColor = System.Drawing.Color.White;
			this.textBox15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox15.Location = new System.Drawing.Point(229, 11);
			this.textBox15.Name = "textBox15";
			this.textBox15.Size = new System.Drawing.Size(213, 29);
			this.textBox15.TabIndex = 10;
			this.textBox15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox16.BackColor = System.Drawing.Color.White;
			this.textBox16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox16.Location = new System.Drawing.Point(6, 11);
			this.textBox16.Name = "textBox16";
			this.textBox16.Size = new System.Drawing.Size(212, 29);
			this.textBox16.TabIndex = 9;
			this.textBox16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel8.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel8.Controls.Add(this.textBox17);
			this.panel8.Controls.Add(this.textBox18);
			this.panel8.Controls.Add(this.textBox19);
			this.panel8.Controls.Add(this.textBox20);
			this.panel8.Location = new System.Drawing.Point(12, 472);
			this.panel8.Name = "panel8";
			this.panel8.Size = new System.Drawing.Size(981, 50);
			this.panel8.TabIndex = 28;
			this.textBox17.BackColor = System.Drawing.Color.White;
			this.textBox17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox17.Location = new System.Drawing.Point(761, 11);
			this.textBox17.Name = "textBox17";
			this.textBox17.Size = new System.Drawing.Size(212, 29);
			this.textBox17.TabIndex = 12;
			this.textBox17.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox18.BackColor = System.Drawing.Color.White;
			this.textBox18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox18.Location = new System.Drawing.Point(453, 11);
			this.textBox18.Name = "textBox18";
			this.textBox18.Size = new System.Drawing.Size(297, 29);
			this.textBox18.TabIndex = 11;
			this.textBox18.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox18.TextChanged += new System.EventHandler(this.textBox18_TextChanged);
			this.textBox19.BackColor = System.Drawing.Color.White;
			this.textBox19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox19.Location = new System.Drawing.Point(229, 11);
			this.textBox19.Name = "textBox19";
			this.textBox19.Size = new System.Drawing.Size(213, 29);
			this.textBox19.TabIndex = 10;
			this.textBox19.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox20.BackColor = System.Drawing.Color.White;
			this.textBox20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox20.Location = new System.Drawing.Point(6, 11);
			this.textBox20.Name = "textBox20";
			this.textBox20.Size = new System.Drawing.Size(212, 29);
			this.textBox20.TabIndex = 9;
			this.textBox20.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel6.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel6.Controls.Add(this.textBox9);
			this.panel6.Controls.Add(this.textBox10);
			this.panel6.Controls.Add(this.textBox11);
			this.panel6.Controls.Add(this.textBox12);
			this.panel6.Location = new System.Drawing.Point(12, 423);
			this.panel6.Name = "panel6";
			this.panel6.Size = new System.Drawing.Size(981, 50);
			this.panel6.TabIndex = 27;
			this.textBox9.BackColor = System.Drawing.Color.White;
			this.textBox9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox9.Location = new System.Drawing.Point(761, 11);
			this.textBox9.Name = "textBox9";
			this.textBox9.Size = new System.Drawing.Size(212, 29);
			this.textBox9.TabIndex = 12;
			this.textBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox10.BackColor = System.Drawing.Color.White;
			this.textBox10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox10.Location = new System.Drawing.Point(453, 11);
			this.textBox10.Name = "textBox10";
			this.textBox10.Size = new System.Drawing.Size(297, 29);
			this.textBox10.TabIndex = 11;
			this.textBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox10.TextChanged += new System.EventHandler(this.textBox10_TextChanged);
			this.textBox11.BackColor = System.Drawing.Color.White;
			this.textBox11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox11.Location = new System.Drawing.Point(229, 11);
			this.textBox11.Name = "textBox11";
			this.textBox11.Size = new System.Drawing.Size(213, 29);
			this.textBox11.TabIndex = 10;
			this.textBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox12.BackColor = System.Drawing.Color.White;
			this.textBox12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox12.Location = new System.Drawing.Point(6, 11);
			this.textBox12.Name = "textBox12";
			this.textBox12.Size = new System.Drawing.Size(212, 29);
			this.textBox12.TabIndex = 9;
			this.textBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.panel5.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel5.Controls.Add(this.textBox8);
			this.panel5.Controls.Add(this.textBox7);
			this.panel5.Controls.Add(this.textBox6);
			this.panel5.Controls.Add(this.textBox5);
			this.panel5.Location = new System.Drawing.Point(12, 374);
			this.panel5.Name = "panel5";
			this.panel5.Size = new System.Drawing.Size(981, 50);
			this.panel5.TabIndex = 26;
			this.textBox8.BackColor = System.Drawing.Color.White;
			this.textBox8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox8.Location = new System.Drawing.Point(761, 11);
			this.textBox8.Name = "textBox8";
			this.textBox8.Size = new System.Drawing.Size(212, 29);
			this.textBox8.TabIndex = 12;
			this.textBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox7.BackColor = System.Drawing.Color.White;
			this.textBox7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox7.Location = new System.Drawing.Point(453, 11);
			this.textBox7.Name = "textBox7";
			this.textBox7.Size = new System.Drawing.Size(297, 29);
			this.textBox7.TabIndex = 11;
			this.textBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.textBox7.TextChanged += new System.EventHandler(this.textBox7_TextChanged);
			this.textBox6.BackColor = System.Drawing.Color.White;
			this.textBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox6.Location = new System.Drawing.Point(229, 11);
			this.textBox6.Name = "textBox6";
			this.textBox6.Size = new System.Drawing.Size(213, 29);
			this.textBox6.TabIndex = 10;
			this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.textBox5.BackColor = System.Drawing.Color.White;
			this.textBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox5.Location = new System.Drawing.Point(6, 11);
			this.textBox5.Name = "textBox5";
			this.textBox5.Size = new System.Drawing.Size(212, 29);
			this.textBox5.TabIndex = 9;
			this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label11.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label11.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label11.Location = new System.Drawing.Point(768, 325);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(225, 50);
			this.label11.TabIndex = 25;
			this.label11.Text = "비          고";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label10.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label10.Location = new System.Drawing.Point(460, 325);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(309, 50);
			this.label10.TabIndex = 24;
			this.label10.Text = "금          액";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label9.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label9.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label9.Location = new System.Drawing.Point(236, 325);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(225, 50);
			this.label9.TabIndex = 23;
			this.label9.Text = "구          분";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label8.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label8.Location = new System.Drawing.Point(12, 325);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(225, 50);
			this.label8.TabIndex = 22;
			this.label8.Text = "납부 년월일";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label7.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label7.Font = new System.Drawing.Font("맑은 고딕", 16f);
			this.label7.Location = new System.Drawing.Point(12, 276);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(981, 50);
			this.label7.TabIndex = 21;
			this.label7.Text = "기부금납입내역";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.panel4.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel4.Controls.Add(this.textBox4);
			this.panel4.Location = new System.Drawing.Point(290, 227);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(703, 50);
			this.panel4.TabIndex = 20;
			this.textBox4.BackColor = System.Drawing.Color.White;
			this.textBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox4.Location = new System.Drawing.Point(6, 11);
			this.textBox4.Name = "textBox4";
			this.textBox4.Size = new System.Drawing.Size(689, 29);
			this.textBox4.TabIndex = 9;
			this.panel3.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.textBox3);
			this.panel3.Location = new System.Drawing.Point(290, 178);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(703, 50);
			this.panel3.TabIndex = 19;
			this.textBox3.BackColor = System.Drawing.Color.White;
			this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox3.Location = new System.Drawing.Point(6, 11);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(689, 29);
			this.textBox3.TabIndex = 9;
			this.panel1.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.textBox1);
			this.panel1.Location = new System.Drawing.Point(757, 129);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(236, 50);
			this.panel1.TabIndex = 18;
			this.textBox1.BackColor = System.Drawing.Color.White;
			this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox1.Location = new System.Drawing.Point(6, 11);
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(222, 29);
			this.textBox1.TabIndex = 9;
			this.label6.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label6.Location = new System.Drawing.Point(561, 129);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(200, 50);
			this.label6.TabIndex = 18;
			this.label6.Text = "주민등록번호";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.panel2.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel2.Controls.Add(this.textBox2);
			this.panel2.Location = new System.Drawing.Point(290, 129);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(272, 50);
			this.panel2.TabIndex = 17;
			this.textBox2.BackColor = System.Drawing.Color.White;
			this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.textBox2.Location = new System.Drawing.Point(6, 11);
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(258, 29);
			this.textBox2.TabIndex = 9;
			this.label5.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label5.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label5.Location = new System.Drawing.Point(91, 227);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(200, 50);
			this.label5.TabIndex = 16;
			this.label5.Text = "근 무 지";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label3.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label3.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label3.Location = new System.Drawing.Point(91, 178);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(200, 50);
			this.label3.TabIndex = 15;
			this.label3.Text = "주     소";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label2.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label2.Location = new System.Drawing.Point(91, 129);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(200, 50);
			this.label2.TabIndex = 14;
			this.label2.Text = "성     명";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label4.BackColor = System.Drawing.Color.FromArgb(252, 252, 240);
			this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 12f);
			this.label4.Location = new System.Drawing.Point(12, 129);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(80, 148);
			this.label4.TabIndex = 13;
			this.label4.Text = "소\r\n\r\n득\r\n\r\n자";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.button2.BackColor = System.Drawing.Color.FromArgb(127, 56, 198);
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(82, 16, 150);
			this.button2.FlatAppearance.BorderSize = 3;
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.Font = new System.Drawing.Font("굴림", 10f);
			this.button2.ForeColor = System.Drawing.Color.White;
			this.button2.Location = new System.Drawing.Point(893, 88);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(100, 36);
			this.button2.TabIndex = 8;
			this.button2.Text = "종 료";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button1.BackColor = System.Drawing.Color.FromArgb(127, 56, 198);
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(82, 16, 150);
			this.button1.FlatAppearance.BorderSize = 3;
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.Font = new System.Drawing.Font("굴림", 10f);
			this.button1.ForeColor = System.Drawing.Color.White;
			this.button1.Location = new System.Drawing.Point(787, 88);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(100, 36);
			this.button1.TabIndex = 7;
			this.button1.Text = "미리보기";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 24f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
			this.label1.Location = new System.Drawing.Point(12, 50);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(981, 50);
			this.label1.TabIndex = 6;
			this.label1.Text = "기부금 납입 증명서";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.AutoScroll = true;
			this.BackColor = System.Drawing.Color.FromArgb(247, 244, 251);
			base.ClientSize = new System.Drawing.Size(1058, 822);
			base.Controls.Add(this.panel18);
			base.Controls.Add(this.panel15);
			base.Controls.Add(this.panel16);
			base.Controls.Add(this.panel10);
			base.Controls.Add(this.panel11);
			base.Controls.Add(this.panel12);
			base.Controls.Add(this.panel13);
			base.Controls.Add(this.panel14);
			base.Controls.Add(this.panel9);
			base.Controls.Add(this.panel7);
			base.Controls.Add(this.panel8);
			base.Controls.Add(this.panel6);
			base.Controls.Add(this.panel5);
			base.Controls.Add(this.label11);
			base.Controls.Add(this.label10);
			base.Controls.Add(this.label9);
			base.Controls.Add(this.label8);
			base.Controls.Add(this.label7);
			base.Controls.Add(this.panel4);
			base.Controls.Add(this.panel3);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.label6);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.label5);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label4);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("맑은 고딕", 12f);
			base.Name = "GibukB01";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GibukB01_FormClosing);
			base.Load += new System.EventHandler(this.GibukB01_Load);
			this.panel18.ResumeLayout(false);
			this.panel18.PerformLayout();
			this.panel15.ResumeLayout(false);
			this.panel15.PerformLayout();
			this.panel16.ResumeLayout(false);
			this.panel16.PerformLayout();
			this.panel10.ResumeLayout(false);
			this.panel10.PerformLayout();
			this.panel11.ResumeLayout(false);
			this.panel11.PerformLayout();
			this.panel12.ResumeLayout(false);
			this.panel12.PerformLayout();
			this.panel13.ResumeLayout(false);
			this.panel13.PerformLayout();
			this.panel14.ResumeLayout(false);
			this.panel14.PerformLayout();
			this.panel9.ResumeLayout(false);
			this.panel9.PerformLayout();
			this.panel7.ResumeLayout(false);
			this.panel7.PerformLayout();
			this.panel8.ResumeLayout(false);
			this.panel8.PerformLayout();
			this.panel6.ResumeLayout(false);
			this.panel6.PerformLayout();
			this.panel5.ResumeLayout(false);
			this.panel5.PerformLayout();
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			base.ResumeLayout(false);
		}
	}
	public class gibukB01 : ReportClass
	{
		public override string ResourceName
		{
			get
			{
				return "gibukB01.rpt";
			}
			set
			{
			}
		}

		public override bool NewGenerator
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		public override string FullResourceName
		{
			get
			{
				return "New_KEUMKANG.gibukB01.rpt";
			}
			set
			{
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1 => ReportDefinition.Sections[0];

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2 => ReportDefinition.Sections[1];

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3 => ReportDefinition.Sections[2];

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4 => ReportDefinition.Sections[3];

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5 => ReportDefinition.Sections[4];
	}
}
