using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using New_KEUMKANG.Properties;

namespace New_KEUMKANG
{
	public class Chuck_Tot : PRT_Class
	{
		private Main main = new Main();

		private DBControls dbc = new DBControls();

		private string qry2 = "";

		private string txt1 = "0";

		private string txt2 = "0";

		private string txt3 = "0";

		private string txt4 = "0";

		private string txt5 = "0";

		private string txt6 = "0";

		private string txt7 = "0";

		private string txt8 = "0";

		private string txt9 = "0";

		private IContainer components;

		private Label label1;

		private Label label2;

		private Label label3;

		private Label label4;

		private Label label5;

		private Label label6;

		private Label label7;

		private Label label8;

		private Label label9;

		private Panel panel1;

		private Label label15;

		private Label label14;

		private Label label13;

		private Label label12;

		private Label label11;

		private Label label10;

		public Chuck_Tot()
		{
			InitializeComponent();
		}

		public Chuck_Tot(Main _main)
		{
			InitializeComponent();
			main = _main;
		}

		private void Chuck_Tot_Load(object sender, EventArgs e)
		{
			qry2 = "";
			qry2 = "select count(*) from sindo1 where gubun = 1";
			txt1 = dbc.GetDataCnt(qry2);
			label1.Text = Convert.ToInt32(txt1).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(*) from sindo2 where gubun = 1";
			txt2 = dbc.GetDataCnt(qry2);
			label2.Text = Convert.ToInt32(txt2).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(*) from sindo1 where gubun = 1 and addbm = '0' and zcode != ''";
			txt3 = dbc.GetDataCnt(qry2);
			label3.Text = Convert.ToInt32(txt3).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(*) from sindo1 where gubun = 2";
			txt4 = dbc.GetDataCnt(qry2);
			label4.Text = Convert.ToInt32(txt4).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(*) from sindo2 where gubun = 2";
			txt5 = dbc.GetDataCnt(qry2);
			label5.Text = Convert.ToInt32(txt5).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(*) from sindo1 where gubun = 2 and addbm = '0' and zcode != ''";
			txt6 = dbc.GetDataCnt(qry2);
			label6.Text = Convert.ToInt32(txt6).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(*) from sindo1";
			txt7 = dbc.GetDataCnt(qry2);
			label7.Text = Convert.ToInt32(txt7).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(*) from sindo2";
			txt8 = dbc.GetDataCnt(qry2);
			label8.Text = Convert.ToInt32(txt8).ToString("#,##0");
			qry2 = "";
			qry2 = "select count(*) from sindo1 where addbm = '0' and zcode != ''";
			txt9 = dbc.GetDataCnt(qry2);
			label9.Text = Convert.ToInt32(txt9).ToString("#,##0");
		}

		private void Chuck_Tot_FormClosing(object sender, FormClosingEventArgs e)
		{
			Main.lblc12 = 0;
			try
			{
				main.TAB1(main.tabControl1.SelectedTab.Text);
			}
			catch
			{
				main.menuStrip1.Items[0].PerformClick();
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(New_KEUMKANG.Chuck_Tot));
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.label15 = new System.Windows.Forms.Label();
			this.label14 = new System.Windows.Forms.Label();
			this.label13 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Location = new System.Drawing.Point(164, 70);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(107, 19);
			this.label1.TabIndex = 0;
			this.label1.Text = "label1";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label2.BackColor = System.Drawing.Color.Transparent;
			this.label2.Location = new System.Drawing.Point(304, 70);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(107, 19);
			this.label2.TabIndex = 1;
			this.label2.Text = "label2";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label3.BackColor = System.Drawing.Color.Transparent;
			this.label3.Location = new System.Drawing.Point(443, 70);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(107, 19);
			this.label3.TabIndex = 2;
			this.label3.Text = "label3";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label4.BackColor = System.Drawing.Color.Transparent;
			this.label4.Location = new System.Drawing.Point(164, 153);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(107, 19);
			this.label4.TabIndex = 3;
			this.label4.Text = "label4";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label5.BackColor = System.Drawing.Color.Transparent;
			this.label5.Location = new System.Drawing.Point(304, 153);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(107, 19);
			this.label5.TabIndex = 4;
			this.label5.Text = "label5";
			this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label6.BackColor = System.Drawing.Color.Transparent;
			this.label6.Location = new System.Drawing.Point(443, 153);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(107, 19);
			this.label6.TabIndex = 5;
			this.label6.Text = "label6";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label7.BackColor = System.Drawing.Color.Transparent;
			this.label7.Location = new System.Drawing.Point(164, 236);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(107, 19);
			this.label7.TabIndex = 6;
			this.label7.Text = "label7";
			this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label8.BackColor = System.Drawing.Color.Transparent;
			this.label8.Location = new System.Drawing.Point(304, 236);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(107, 19);
			this.label8.TabIndex = 7;
			this.label8.Text = "label8";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label9.BackColor = System.Drawing.Color.Transparent;
			this.label9.Location = new System.Drawing.Point(443, 236);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(107, 19);
			this.label9.TabIndex = 8;
			this.label9.Text = "label9";
			this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.panel1.BackgroundImage = New_KEUMKANG.Properties.Resources.table;
			this.panel1.Controls.Add(this.label15);
			this.panel1.Controls.Add(this.label14);
			this.panel1.Controls.Add(this.label13);
			this.panel1.Controls.Add(this.label12);
			this.panel1.Controls.Add(this.label11);
			this.panel1.Controls.Add(this.label10);
			this.panel1.Controls.Add(this.label9);
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label8);
			this.panel1.Controls.Add(this.label3);
			this.panel1.Controls.Add(this.label7);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.label6);
			this.panel1.Controls.Add(this.label4);
			this.panel1.Controls.Add(this.label5);
			this.panel1.Location = new System.Drawing.Point(12, 12);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(565, 291);
			this.panel1.TabIndex = 9;
			this.label15.AutoSize = true;
			this.label15.BackColor = System.Drawing.Color.Transparent;
			this.label15.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label15.Location = new System.Drawing.Point(459, 10);
			this.label15.Name = "label15";
			this.label15.Size = new System.Drawing.Size(65, 19);
			this.label15.TabIndex = 14;
			this.label15.Text = "우편물수";
			this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label14.AutoSize = true;
			this.label14.BackColor = System.Drawing.Color.Transparent;
			this.label14.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label14.Location = new System.Drawing.Point(285, 10);
			this.label14.Name = "label14";
			this.label14.Size = new System.Drawing.Size(136, 19);
			this.label14.TabIndex = 13;
			this.label14.Text = "총 신도수(가족포함)";
			this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label13.AutoSize = true;
			this.label13.BackColor = System.Drawing.Color.Transparent;
			this.label13.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label13.Location = new System.Drawing.Point(180, 10);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(70, 19);
			this.label13.TabIndex = 12;
			this.label13.Text = "총 축원수";
			this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label12.AutoSize = true;
			this.label12.BackColor = System.Drawing.Color.Transparent;
			this.label12.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label12.Location = new System.Drawing.Point(92, 236);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(37, 19);
			this.label12.TabIndex = 11;
			this.label12.Text = "합계";
			this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label11.AutoSize = true;
			this.label11.BackColor = System.Drawing.Color.Transparent;
			this.label11.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label11.Location = new System.Drawing.Point(40, 153);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(89, 19);
			this.label11.TabIndex = 10;
			this.label11.Text = "비 신도 축원";
			this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.label10.AutoSize = true;
			this.label10.BackColor = System.Drawing.Color.Transparent;
			this.label10.Font = new System.Drawing.Font("맑은 고딕", 10f, System.Drawing.FontStyle.Bold);
			this.label10.Location = new System.Drawing.Point(59, 70);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(70, 19);
			this.label10.TabIndex = 9;
			this.label10.Text = "신도 축원";
			this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.BackColor = System.Drawing.Color.FromArgb(250, 246, 243);
			base.ClientSize = new System.Drawing.Size(589, 315);
			base.Controls.Add(this.panel1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
			base.Name = "Chuck_Tot";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "축원집계";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Chuck_Tot_FormClosing);
			base.Load += new System.EventHandler(this.Chuck_Tot_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}
	}
}
