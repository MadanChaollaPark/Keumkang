using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;

namespace New_KEUMKANG
{
	public class GHM_Change1 : Form
	{
		private DBControls dbc = new DBControls();

		private MySqlDataReader dr;

		private string qry2 = "";

		private int FormStart;

		private int suji1;

		private string ghm1 = "";

		private string gcd1 = "";

		private string hcd1 = "";

		private string mcd1 = "";

		private IContainer components;

		private GroupBox groupBox1;

		private Label label1;

		private Label label2;

		private Label label4;

		private Label label3;

		private Label label8;

		private Label label7;

		private Label label6;

		private Label label5;

		private GroupBox groupBox2;

		private Label label9;

		private Label label16;

		private Label label15;

		private Label label14;

		private Label label13;

		private Label label12;

		private Label label11;

		private Label label10;

		private Button button1;

		private Button button2;

		private Button button3;

		private Button button4;

		private Button button5;

		public GHM_Change1(string GHM1, string GCD1, string HCD1, string MCD1)
		{
			InitializeComponent();
			ghm1 = GHM1;
			gcd1 = GCD1;
			hcd1 = HCD1;
			mcd1 = MCD1;
		}

		private void GHM_Change1_Load(object sender, EventArgs e)
		{
			qry2 = "SELECT suji FROM sujicd WHERE ghm = '" + ghm1 + "'";
			suji1 = Convert.ToInt32(dbc.GetDataValue(qry2));
			if (suji1 == 1)
			{
				label2.Text = "수입";
			}
			else
			{
				label2.Text = "지출";
			}
			label4.Text = gcd1;
			label6.Text = hcd1;
			label8.Text = mcd1;
			if (gcd1 != "" && hcd1 == "" && mcd1 == "")
			{
				button5.Enabled = true;
			}
			FormStart = 1;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm.Name == "GHM_Find1")
				{
					num = 1;
					openForm.Activate();
					return;
				}
			}
			if (num != 0)
			{
				return;
			}
			new GHM_Find1(ghm1).ShowDialog();
			if (Strings.Mid(ghm1, 4, Strings.Len(ghm1)) == "0000000")
			{
				if (GHM_Find1.sele_ghm1 == "")
				{
					label10.Text = "";
					label12.Text = "";
					button2.Enabled = false;
					button3.Enabled = false;
					return;
				}
				qry2 = "SELECT IF(suji = 1, '수입', '지출') 구분, gcd FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					label10.Text = dr[0].ToString();
					label12.Text = dr[1].ToString();
				}
				dr.Close();
				button2.Enabled = false;
				button3.Enabled = true;
			}
			else if (Strings.Mid(ghm1, 6, Strings.Len(ghm1)) == "00000")
			{
				if (GHM_Find1.sele_ghm1 == "")
				{
					label10.Text = "";
					label12.Text = "";
					label14.Text = "";
					button2.Enabled = false;
					button3.Enabled = false;
				}
				else if (Strings.Mid(GHM_Find1.sele_ghm1, 4, Strings.Len(GHM_Find1.sele_ghm1)) == "0000000")
				{
					qry2 = "SELECT IF(suji = 1, '수입', '지출') 구분, gcd FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						label10.Text = dr[0].ToString();
						label12.Text = dr[1].ToString();
						label14.Text = label6.Text;
					}
					dr.Close();
					button2.Enabled = true;
					button3.Enabled = false;
				}
				else if (Strings.Mid(GHM_Find1.sele_ghm1, 6, Strings.Len(GHM_Find1.sele_ghm1)) == "00000")
				{
					qry2 = "SELECT IF(suji = 1, '수입', '지출') 구분, gcd_1, hcd FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
					dr = dbc.GetData(qry2);
					while (dr.Read())
					{
						label10.Text = dr[0].ToString();
						label12.Text = dr[1].ToString();
						label14.Text = dr[2].ToString();
					}
					dr.Close();
					button2.Enabled = false;
					button3.Enabled = true;
				}
			}
			else if (GHM_Find1.sele_ghm1 == "")
			{
				label10.Text = "";
				label12.Text = "";
				label14.Text = "";
				label16.Text = "";
				button2.Enabled = false;
				button3.Enabled = false;
			}
			else if (Strings.Mid(GHM_Find1.sele_ghm1, 4, Strings.Len(GHM_Find1.sele_ghm1)) != "0000000" && Strings.Mid(GHM_Find1.sele_ghm1, 6, Strings.Len(GHM_Find1.sele_ghm1)) == "00000")
			{
				qry2 = "SELECT IF(suji = 1, '수입', '지출') 구분, gcd_1, hcd FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					label10.Text = dr[0].ToString();
					label12.Text = dr[1].ToString();
					label14.Text = dr[2].ToString();
					label16.Text = label8.Text;
				}
				dr.Close();
				button2.Enabled = true;
				button3.Enabled = false;
			}
			else if (Strings.Mid(GHM_Find1.sele_ghm1, 4, Strings.Len(GHM_Find1.sele_ghm1)) != "0000000")
			{
				qry2 = "SELECT IF(suji = 1, '수입', '지출') 구분, gcd_1, hcd_1, mcd FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					label10.Text = dr[0].ToString();
					label12.Text = dr[1].ToString();
					label14.Text = dr[2].ToString();
					label16.Text = dr[3].ToString();
				}
				dr.Close();
				button2.Enabled = false;
				button3.Enabled = true;
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{
			if (label2.Text == "수입")
			{
				label10.Text = "지출";
			}
			else
			{
				label10.Text = "수입";
			}
			label12.Text = label4.Text;
			button2.Enabled = true;
			button3.Enabled = false;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("계정과목을 변경하시겠습니까?", "금강장사3.0", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				return;
			}
			string text = label10.Text;
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			int num = 0;
			if (text == "수입")
			{
				suji1 = 1;
				text2 = "110";
			}
			else
			{
				suji1 = 2;
				text2 = "210";
			}
			if (Strings.Mid(ghm1, 4, Strings.Len(ghm1)) == "0000000")
			{
				for (num = dbc.GHM_SUJICD1(suji1, text2); num > 0; num = dbc.GHM_SUJICD1(suji1, text2))
				{
					text2 = Convert.ToString(Convert.ToInt32(text2) + 1);
				}
				if (suji1 == 1)
				{
					if (Convert.ToInt32(text2) >= 198)
					{
						MessageBox.Show("계정과목을 변경할 수 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
				}
				else if (Convert.ToInt32(text2) >= 300)
				{
					MessageBox.Show("계정과목을 변경할 수 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				qry2 = "UPDATE sujicd SET ghm = CONCAT('" + text2 + "', MID(ghm, 4, LENGTH(ghm))), suji = " + suji1 + " WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "';UPDATE suib SET ghm = CONCAT('" + text2 + "', MID(ghm, 4, LENGTH(ghm))), suji = " + suji1 + " WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "';UPDATE ysgs SET ghm = CONCAT('" + text2 + "', MID(ghm, 4, LENGTH(ghm))) WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "'";
				dbc.DataUpdate(qry2);
			}
			else if (Strings.Mid(ghm1, 6, Strings.Len(ghm1)) == "00000")
			{
				if (Strings.Mid(GHM_Find1.sele_ghm1, 4, Strings.Len(GHM_Find1.sele_ghm1)) == "0000000")
				{
					text3 = Convert.ToString(Convert.ToInt32(Strings.Left(GHM_Find1.sele_ghm1, 5)) + 1);
					for (num = dbc.GHM_SUJICD2(suji1, text3); num > 0; num = dbc.GHM_SUJICD2(suji1, text3))
					{
						text3 = Convert.ToString(Convert.ToInt32(text3) + 1);
					}
					if (Convert.ToInt32(Strings.Mid(text3, 4, 2)) >= 99)
					{
						MessageBox.Show("계정과목을 변경할 수 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					qry2 = "SELECT gcd_1 FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
					text5 = dbc.GetDataValue(qry2);
					qry2 = "UPDATE sujicd SET ghm = CONCAT('" + text3 + "', MID(ghm, 6, LENGTH(ghm))), suji = " + suji1 + ", gcd_1 = '" + text5 + "' WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "';UPDATE suib SET ghm = CONCAT('" + text3 + "', MID(ghm, 6, LENGTH(ghm))), suji = " + suji1 + " WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "';UPDATE ysgs SET ghm = CONCAT('" + text3 + "', MID(ghm, 6, LENGTH(ghm))) WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "'";
					dbc.DataUpdate(qry2);
					qry2 = "SELECT COUNT(*) FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "' AND MID(ghm, 4, LENGTH(ghm)) <> '0000000'";
					if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
					{
						qry2 = "DELETE FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "';DELETE FROM ysgs WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "'";
						dbc.DataUpdate(qry2);
					}
				}
			}
			else if (Strings.Mid(GHM_Find1.sele_ghm1, 4, Strings.Len(GHM_Find1.sele_ghm1)) != "0000000" && Strings.Mid(GHM_Find1.sele_ghm1, 6, Strings.Len(GHM_Find1.sele_ghm1)) == "00000")
			{
				text4 = Convert.ToString(Convert.ToInt32(GHM_Find1.sele_ghm1) + 1);
				for (num = dbc.GHM_SUJICD3(suji1, text4); num > 0; num = dbc.GHM_SUJICD3(suji1, text4))
				{
					text4 = Convert.ToString(Convert.ToInt32(text4) + 1);
				}
				if (Convert.ToInt32(Strings.Mid(text4, 6, Strings.Len(text4))) >= 99999)
				{
					MessageBox.Show("계정과목을 변경할 수 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				qry2 = "SELECT gcd_1, hcd_1 FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					text5 = dr[0].ToString();
					text6 = dr[1].ToString();
				}
				dr.Close();
				qry2 = "UPDATE sujicd SET ghm = '" + text4 + "', suji = " + suji1 + ", gcd_1 = '" + text5 + "', hcd_1 = '" + text6 + "' WHERE ghm = '" + ghm1 + "';UPDATE suib SET ghm = '" + text4 + "', suji = " + suji1 + " WHERE ghm = '" + ghm1 + "';UPDATE ysgs SET ghm = '" + text4 + "' WHERE ghm = '" + ghm1 + "'";
				dbc.DataUpdate(qry2);
				qry2 = "SELECT COUNT(*) FROM sujicd WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "' AND MID(ghm, 6, LENGTH(ghm)) <> '00000'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
				{
					qry2 = "DELETE FROM sujicd WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "';DELETE FROM ysgs WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "'";
					dbc.DataUpdate(qry2);
				}
				qry2 = "SELECT COUNT(*) FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "' AND MID(ghm, 4, LENGTH(ghm)) <> '0000000'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
				{
					qry2 = "DELETE FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "';DELETE FROM ysgs WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "'";
					dbc.DataUpdate(qry2);
				}
			}
			MessageBox.Show("계정과목이 변경되었습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			button4.PerformClick();
			DialogResult = DialogResult.OK;
		}

		private void button3_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("계정과목을 합치시겠습니까?", "금강장사3.0", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				return;
			}
			string str = "";
			string str2 = "";
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			List<string> list = new List<string>();
			if (Strings.Mid(ghm1, 4, Strings.Len(ghm1)) == "0000000")
			{
				qry2 = "SELECT MAX(MID(ghm, 4, 2)) FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(GHM_Find1.sele_ghm1, 3) + "'";
				str2 = dbc.GetDataValue(qry2);
				qry2 = "SELECT ghm FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "' AND MID(ghm, 4, LENGTH(ghm)) <> '0000000' AND MID(ghm, 6, LENGTH(ghm)) = '00000' ORDER BY ghm";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					list.Add(dr[0].ToString());
				}
				dr.Close();
				string[] array = list.ToArray();
				qry2 = "SELECT ghm, suji, gcd_1 FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					str = dr[0].ToString();
					suji1 = Convert.ToInt32(dr[1].ToString());
					text5 = dr[2].ToString();
				}
				dr.Close();
				string[] array2 = array;
				foreach (string str3 in array2)
				{
					str2 = Convert.ToString(Convert.ToInt32(str2) + 1).PadLeft(2, '0');
					if (Convert.ToInt32(str2) >= 99)
					{
						MessageBox.Show("계정과목을 변경할 수 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					text2 = Strings.Left(str, 3) + str2;
					qry2 = "UPDATE sujicd SET ghm = CONCAT('" + text2 + "', MID(ghm, 6, LENGTH(ghm))), suji = " + suji1 + ", gcd_1 = '" + text5 + "' WHERE LEFT(ghm, 5) = '" + Strings.Left(str3, 5) + "';UPDATE suib SET ghm = CONCAT('" + text2 + "', MID(ghm, 6, LENGTH(ghm))), suji = " + suji1 + " WHERE LEFT(ghm, 5) = '" + Strings.Left(str3, 5) + "';UPDATE ysgs SET ghm = CONCAT('" + text2 + "', MID(ghm, 6, LENGTH(ghm))) WHERE LEFT(ghm, 5) = '" + Strings.Left(str3, 5) + "'";
					dbc.DataUpdate(qry2);
				}
				qry2 = "SELECT COUNT(*) FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "' AND MID(ghm, 4, LENGTH(ghm)) <> '0000000'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
				{
					qry2 = "DELETE FROM sujicd WHERE ghm = '" + ghm1 + "';DELETE FROM ysgs WHERE ghm = '" + ghm1 + "'";
					dbc.DataUpdate(qry2);
				}
			}
			else if (Strings.Mid(ghm1, 6, Strings.Len(ghm1)) == "00000")
			{
				qry2 = "SELECT MAX(MID(ghm, 6, LENGTH(ghm))) FROM sujicd WHERE LEFT(ghm, 5) = '" + Strings.Left(GHM_Find1.sele_ghm1, 5) + "'";
				text = dbc.GetDataValue(qry2);
				qry2 = "SELECT ghm FROM sujicd WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "' AND MID(ghm, 6, LENGTH(ghm)) <> '00000' ORDER BY ghm";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					list.Add(dr[0].ToString());
				}
				dr.Close();
				string[] array3 = list.ToArray();
				qry2 = "SELECT ghm, suji, gcd_1, hcd_1 FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					str2 = dr[0].ToString();
					suji1 = Convert.ToInt32(dr[1].ToString());
					text5 = dr[2].ToString();
					text6 = dr[3].ToString();
				}
				dr.Close();
				string[] array2 = array3;
				foreach (string text8 in array2)
				{
					text = Convert.ToString(Convert.ToInt32(text) + 1).PadLeft(5, '0');
					if (Convert.ToInt32(text) >= 99999)
					{
						MessageBox.Show("계정과목을 변경할 수 없습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					text3 = Strings.Left(str2, 5) + text;
					qry2 = "UPDATE sujicd SET ghm = '" + text3 + "', suji = " + suji1 + ", gcd_1 = '" + text5 + "', hcd_1 = '" + text6 + "' WHERE ghm = '" + text8 + "';UPDATE suib SET ghm = '" + text3 + "', suji = " + suji1 + " WHERE ghm = '" + text8 + "';UPDATE ysgs SET ghm = '" + text3 + "' WHERE ghm = '" + text8 + "'";
					dbc.DataUpdate(qry2);
				}
				qry2 = "SELECT COUNT(*) FROM sujicd WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "' AND MID(ghm, 6, LENGTH(ghm)) <> '00000'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
				{
					qry2 = "DELETE FROM sujicd WHERE ghm = '" + ghm1 + "';DELETE FROM ysgs WHERE ghm = '" + ghm1 + "'";
					dbc.DataUpdate(qry2);
				}
				qry2 = "SELECT COUNT(*) FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "' AND MID(ghm, 4, LENGTH(ghm)) <> '0000000'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
				{
					qry2 = "DELETE FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "';DELETE FROM ysgs WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "'";
					dbc.DataUpdate(qry2);
				}
			}
			else
			{
				qry2 = "SELECT ghm, suji, gcd_1, hcd_1, mcd FROM sujicd WHERE ghm = '" + GHM_Find1.sele_ghm1 + "'";
				dr = dbc.GetData(qry2);
				while (dr.Read())
				{
					text4 = dr[0].ToString();
					suji1 = Convert.ToInt32(dr[1].ToString());
					text5 = dr[2].ToString();
					text6 = dr[3].ToString();
					text7 = dr[4].ToString();
				}
				dr.Close();
				qry2 = "DELETE FROM sujicd WHERE ghm = '" + ghm1 + "';UPDATE suib SET ghm = '" + text4 + "', suji = " + suji1 + ", mcd = '" + text7 + "' WHERE ghm = '" + ghm1 + "';UPDATE ysgs A SET A.keum_ys = A.keum_ys + (SELECT keum_ys FROM (SELECT * FROM ysgs WHERE ghm = '" + ghm1 + "') B WHERE B.yyyy = A.yyyy) WHERE A.ghm = '" + text4 + "';DELETE FROM ysgs WHERE ghm = '" + ghm1 + "'";
				dbc.DataUpdate(qry2);
				qry2 = "SELECT COUNT(*) FROM sujicd WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "' AND MID(ghm, 6, LENGTH(ghm)) <> '00000'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
				{
					qry2 = "DELETE FROM sujicd WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "';DELETE FROM ysgs WHERE LEFT(ghm, 5) = '" + Strings.Left(ghm1, 5) + "'";
					dbc.DataUpdate(qry2);
				}
				qry2 = "SELECT COUNT(*) FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "' AND MID(ghm, 4, LENGTH(ghm)) <> '0000000'";
				if (Convert.ToInt32(dbc.GetDataValue(qry2)) == 0)
				{
					qry2 = "DELETE FROM sujicd WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "';DELETE FROM ysgs WHERE LEFT(ghm, 3) = '" + Strings.Left(ghm1, 3) + "'";
					dbc.DataUpdate(qry2);
				}
			}
			MessageBox.Show("계정과목이 변경되었습니다.", "금강장사3.0", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			button4.PerformClick();
			DialogResult = DialogResult.OK;
		}

		private void button4_Click(object sender, EventArgs e)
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.GHM_Change1));
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label8 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.label16 = new System.Windows.Forms.Label();
			this.label15 = new System.Windows.Forms.Label();
			this.label14 = new System.Windows.Forms.Label();
			this.label13 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button4 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			base.SuspendLayout();
			this.groupBox1.Controls.Add(this.label8);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.groupBox1.Location = new System.Drawing.Point(12, 6);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(422, 224);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "변경전";
			this.label8.BackColor = System.Drawing.Color.White;
			this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label8.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label8.Location = new System.Drawing.Point(114, 165);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(291, 41);
			this.label8.TabIndex = 7;
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(22, 175);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(86, 21);
			this.label7.TabIndex = 6;
			this.label7.Text = "계정명(목)";
			this.label6.BackColor = System.Drawing.Color.White;
			this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label6.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label6.Location = new System.Drawing.Point(114, 114);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(291, 41);
			this.label6.TabIndex = 5;
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(22, 124);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(86, 21);
			this.label5.TabIndex = 4;
			this.label5.Text = "계정명(항)";
			this.label4.BackColor = System.Drawing.Color.White;
			this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label4.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label4.Location = new System.Drawing.Point(114, 63);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(291, 41);
			this.label4.TabIndex = 3;
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(22, 73);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(86, 21);
			this.label3.TabIndex = 2;
			this.label3.Text = "계정명(관)";
			this.label2.BackColor = System.Drawing.Color.White;
			this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label2.Font = new System.Drawing.Font("맑은 고딕", 10f);
			this.label2.Location = new System.Drawing.Point(114, 28);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(291, 25);
			this.label2.TabIndex = 1;
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(22, 30);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(74, 21);
			this.label1.TabIndex = 0;
			this.label1.Text = "계정구분";
			this.groupBox2.Controls.Add(this.label16);
			this.groupBox2.Controls.Add(this.label15);
			this.groupBox2.Controls.Add(this.label14);
			this.groupBox2.Controls.Add(this.label13);
			this.groupBox2.Controls.Add(this.label12);
			this.groupBox2.Controls.Add(this.label11);
			this.groupBox2.Controls.Add(this.label10);
			this.groupBox2.Controls.Add(this.label9);
			this.groupBox2.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.groupBox2.Location = new System.Drawing.Point(445, 6);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(422, 224);
			this.groupBox2.TabIndex = 1;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "변경후";
			this.label16.BackColor = System.Drawing.Color.White;
			this.label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label16.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label16.Location = new System.Drawing.Point(114, 165);
			this.label16.Name = "label16";
			this.label16.Size = new System.Drawing.Size(291, 41);
			this.label16.TabIndex = 7;
			this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label15.AutoSize = true;
			this.label15.Location = new System.Drawing.Point(22, 175);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(86, 21);
			this.label15.TabIndex = 6;
			this.label15.Text = "계정명(목)";
			this.label14.BackColor = System.Drawing.Color.White;
			this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label14.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label14.Location = new System.Drawing.Point(114, 114);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(291, 41);
			this.label14.TabIndex = 5;
			this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label13.AutoSize = true;
			this.label13.Location = new System.Drawing.Point(22, 124);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(86, 21);
			this.label13.TabIndex = 4;
			this.label13.Text = "계정명(항)";
			this.label12.BackColor = System.Drawing.Color.White;
			this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label12.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label12.Location = new System.Drawing.Point(114, 63);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(291, 41);
			this.label12.TabIndex = 3;
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label11.AutoSize = true;
			this.label11.Location = new System.Drawing.Point(22, 73);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(86, 21);
			this.label11.TabIndex = 2;
			this.label11.Text = "계정명(관)";
			this.label10.BackColor = System.Drawing.Color.White;
			this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(114, 28);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(291, 25);
			this.label10.TabIndex = 1;
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(22, 30);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(74, 21);
			this.label9.TabIndex = 0;
			this.label9.Text = "계정구분";
			this.button1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.ForeColor = System.Drawing.Color.Black;
			this.button1.Location = new System.Drawing.Point(529, 241);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 35);
			this.button1.TabIndex = 3;
			this.button1.Text = "찾 기";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.Enabled = false;
			this.button2.ForeColor = System.Drawing.Color.Black;
			this.button2.Location = new System.Drawing.Point(615, 241);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 35);
			this.button2.TabIndex = 4;
			this.button2.Text = "변 경";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.button3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button3.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button3.Enabled = false;
			this.button3.ForeColor = System.Drawing.Color.Black;
			this.button3.Location = new System.Drawing.Point(701, 241);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(80, 35);
			this.button3.TabIndex = 5;
			this.button3.Text = "합치기";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			this.button4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button4.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button4.ForeColor = System.Drawing.Color.Black;
			this.button4.Location = new System.Drawing.Point(787, 241);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(80, 35);
			this.button4.TabIndex = 6;
			this.button4.Text = "닫 기";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			this.button5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.button5.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button5.Enabled = false;
			this.button5.ForeColor = System.Drawing.Color.Black;
			this.button5.Location = new System.Drawing.Point(443, 241);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(80, 35);
			this.button5.TabIndex = 7;
			this.button5.Text = "구분변경";
			this.button5.UseVisualStyleBackColor = false;
			this.button5.Click += new System.EventHandler(this.button5_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(244, 248, 251);
			base.ClientSize = new System.Drawing.Size(879, 288);
			base.Controls.Add(this.button5);
			base.Controls.Add(this.button4);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.groupBox2);
			base.Controls.Add(this.groupBox1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "GHM_Change1";
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "계정변경";
			base.Load += new System.EventHandler(this.GHM_Change1_Load);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
