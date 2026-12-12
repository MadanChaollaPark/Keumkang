using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.Windows.Forms;

namespace New_KEUMKANG
{
	public class Sijunaeyeog : Form
	{
		private IContainer components;

		private CrystalReportViewer crystalReportViewer1;

		private RadioButton radioButton1;

		private RadioButton radioButton2;

		private RadioButton radioButton3;

		private RadioButton radioButton4;

		private Button button1;

		public Sijunaeyeog()
		{
			InitializeComponent();
		}

		private void Sijunaeyeog_FormClosing(object sender, FormClosingEventArgs e)
		{
			Chukwon.frmChild2 = false;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			SijuTest1 sijuTest = new SijuTest1();
			sijuTest.SetDataSource(Chukwon.ds);
			crystalReportViewer1.ReportSource = sijuTest;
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
			this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
			this.radioButton1 = new System.Windows.Forms.RadioButton();
			this.radioButton2 = new System.Windows.Forms.RadioButton();
			this.radioButton3 = new System.Windows.Forms.RadioButton();
			this.radioButton4 = new System.Windows.Forms.RadioButton();
			this.button1 = new System.Windows.Forms.Button();
			base.SuspendLayout();
			this.crystalReportViewer1.ActiveViewIndex = -1;
			this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
			this.crystalReportViewer1.Location = new System.Drawing.Point(12, 80);
			this.crystalReportViewer1.Name = "crystalReportViewer1";
			this.crystalReportViewer1.Size = new System.Drawing.Size(1560, 730);
			this.crystalReportViewer1.TabIndex = 0;
			this.radioButton1.AutoSize = true;
			this.radioButton1.Checked = true;
			this.radioButton1.Location = new System.Drawing.Point(12, 12);
			this.radioButton1.Name = "radioButton1";
			this.radioButton1.Size = new System.Drawing.Size(168, 18);
			this.radioButton1.TabIndex = 1;
			this.radioButton1.TabStop = true;
			this.radioButton1.Text = "기부금 증명서 (양식A)";
			this.radioButton1.UseVisualStyleBackColor = true;
			this.radioButton2.AutoSize = true;
			this.radioButton2.Location = new System.Drawing.Point(11, 36);
			this.radioButton2.Name = "radioButton2";
			this.radioButton2.Size = new System.Drawing.Size(169, 18);
			this.radioButton2.TabIndex = 2;
			this.radioButton2.Text = "기부금 증명서 (양식B)";
			this.radioButton2.UseVisualStyleBackColor = true;
			this.radioButton3.AutoSize = true;
			this.radioButton3.Location = new System.Drawing.Point(186, 12);
			this.radioButton3.Name = "radioButton3";
			this.radioButton3.Size = new System.Drawing.Size(121, 18);
			this.radioButton3.TabIndex = 3;
			this.radioButton3.Text = "영수증 (양식A)";
			this.radioButton3.UseVisualStyleBackColor = true;
			this.radioButton4.AutoSize = true;
			this.radioButton4.Location = new System.Drawing.Point(186, 36);
			this.radioButton4.Name = "radioButton4";
			this.radioButton4.Size = new System.Drawing.Size(122, 18);
			this.radioButton4.TabIndex = 4;
			this.radioButton4.Text = "영수증 (양식B)";
			this.radioButton4.UseVisualStyleBackColor = true;
			this.button1.Location = new System.Drawing.Point(392, 30);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(80, 30);
			this.button1.TabIndex = 5;
			this.button1.Text = "미리보기";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			base.AutoScaleDimensions = new System.Drawing.SizeF(8f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(1584, 822);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.radioButton4);
			base.Controls.Add(this.radioButton3);
			base.Controls.Add(this.radioButton2);
			base.Controls.Add(this.radioButton1);
			base.Controls.Add(this.crystalReportViewer1);
			this.Font = new System.Drawing.Font("굴림", 10f);
			base.Name = "Sijunaeyeog";
			this.Text = "금강장사3.0";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Sijunaeyeog_FormClosing);
			base.ResumeLayout(false);
			base.PerformLayout();
		}
	}
}
