using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace New_KEUMKANG
{
	public class Gysel01 : PRT_Class
	{
		private Main main = new Main();

		public static bool FrmChild1;

		public static bool FrmChild2;

		public static bool FrmChild3;

		public static bool FrmChild4;

		private string FormGb1 = "1";

		private IContainer components;

		private ComboBox comboBox1;

		private Button button1;

		private Button button2;

		private Label label1;

		public Gysel01()
		{
			InitializeComponent();
		}

		private void Gysel01_Load(object sender, EventArgs e)
		{
			comboBox1.SelectedIndex = 0;
		}

		private void Gysel01_FormClosing(object sender, FormClosingEventArgs e)
		{
			Chukwon.frmChild2 = false;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			string formGb = FormGb1;
			switch (formGb)
			{
			default:
				_ = formGb == "4";
				break;
			case "1":
			{
				GibukA01 gibukA2 = new GibukA01();
				if (!FrmChild1)
				{
					gibukA2.Show();
					gibukA2.TopMost = false;
					FrmChild1 = true;
				}
				{
					foreach (Form openForm in Application.OpenForms)
					{
						if (openForm.Name == "GibukA01")
						{
							openForm.Activate();
							break;
						}
					}
					break;
				}
			}
			case "2":
			{
				GibukB01 gibukB2 = new GibukB01();
				if (!FrmChild2)
				{
					gibukB2.Show();
					gibukB2.TopMost = false;
					FrmChild2 = true;
				}
				{
					foreach (Form openForm2 in Application.OpenForms)
					{
						if (openForm2.Name == "GibukB01")
						{
							openForm2.Activate();
							break;
						}
					}
					break;
				}
			}
			case "3":
				break;
			}
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (comboBox1.SelectedIndex)
			{
			case 0:
				FormGb1 = "1";
				break;
			case 1:
				FormGb1 = "2";
				break;
			case 2:
				FormGb1 = "3";
				break;
			case 3:
				FormGb1 = "4";
				break;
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
			this.comboBox1 = new System.Windows.Forms.ComboBox();
			this.button1 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			base.SuspendLayout();
			this.comboBox1.Font = new System.Drawing.Font("굴림", 12f);
			this.comboBox1.FormattingEnabled = true;
			this.comboBox1.Items.AddRange(new object[2] { "개인 기부금 증명서 (양식A)", "개인 기부금 증명서 (양식B)" });
			this.comboBox1.Location = new System.Drawing.Point(12, 38);
			this.comboBox1.Name = "comboBox1";
			this.comboBox1.Size = new System.Drawing.Size(230, 24);
			this.comboBox1.TabIndex = 0;
			this.comboBox1.Text = "개인 기부금 증명서 (양식A)";
			this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
			this.button1.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button1.FlatAppearance.BorderSize = 0;
			this.button1.Font = new System.Drawing.Font("굴림", 10f);
			this.button1.Location = new System.Drawing.Point(276, 38);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 30);
			this.button1.TabIndex = 1;
			this.button1.Text = "작 성";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			this.button2.BackColor = System.Drawing.Color.WhiteSmoke;
			this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
			this.button2.FlatAppearance.BorderSize = 0;
			this.button2.Font = new System.Drawing.Font("굴림", 10f);
			this.button2.Location = new System.Drawing.Point(362, 38);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(80, 30);
			this.button2.TabIndex = 2;
			this.button2.Text = "닫 기";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("맑은 고딕", 12f, System.Drawing.FontStyle.Bold);
			this.label1.Location = new System.Drawing.Point(10, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(272, 21);
			this.label1.TabIndex = 3;
			this.label1.Text = "기부금 증명서 양식을 선택해주세요.";
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(454, 112);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.comboBox1);
			this.Font = new System.Drawing.Font("맑은 고딕", 10f);
			base.Name = "Gysel01";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "금강장사3.0";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Gysel01_FormClosing);
			base.Load += new System.EventHandler(this.Gysel01_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
