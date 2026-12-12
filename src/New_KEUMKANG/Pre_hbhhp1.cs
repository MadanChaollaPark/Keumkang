using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.Windows.Forms;

namespace New_KEUMKANG
{
	public class Pre_hbhhp1 : PRT_Class
	{
		private Hbhhp hbhhp = new Hbhhp();

		private DBControls dbc = new DBControls();

		private IContainer components;

		private CrystalReportViewer crystalReportViewer1;

		public Pre_hbhhp1()
		{
			InitializeComponent();
		}

		public Pre_hbhhp1(Hbhhp _hbhhp)
		{
			InitializeComponent();
			hbhhp = _hbhhp;
		}

		private void Pre_hbhhp1_Load(object sender, EventArgs e)
		{
			switch (Heangsa.hb_gubun)
			{
			case 1:
			{
				Gt_keum1 gt_keum2 = new Gt_keum1();
				gt_keum2.SetDataSource(Hbhhp.ds);
				crystalReportViewer1.ReportSource = gt_keum2;
				break;
			}
			case 2:
			{
				Gt_keum2 gt_keum = new Gt_keum2();
				gt_keum.SetDataSource(Hbhhp.ds);
				crystalReportViewer1.ReportSource = gt_keum;
				break;
			}
			}
		}

		private void Pre_hbhhp1_FormClosing(object sender, FormClosingEventArgs e)
		{
			Hbhhp.frmHbhhp2 = false;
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
			base.SuspendLayout();
			this.crystalReportViewer1.ActiveViewIndex = -1;
			this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
			this.crystalReportViewer1.Location = new System.Drawing.Point(12, 66);
			this.crystalReportViewer1.Name = "crystalReportViewer1";
			this.crystalReportViewer1.Size = new System.Drawing.Size(1560, 750);
			this.crystalReportViewer1.TabIndex = 1;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(1584, 822);
			base.Controls.Add(this.crystalReportViewer1);
			base.Name = "Pre_hbhhp1";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Pre_hbhhp1_FormClosing);
			base.Load += new System.EventHandler(this.Pre_hbhhp1_Load);
			base.ResumeLayout(false);
		}
	}
}
