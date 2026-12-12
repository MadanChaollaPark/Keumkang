using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Windows.Forms;

namespace New_KEUMKANG
{
	public class Pre_Suji1 : PRT_Class
	{
		private DBControls dbc = new DBControls();

		private DataView dv;

		private ReportDocument rd = new ReportDocument();

		private string filePath = Application.StartupPath;

		private string sorttext = "";

		private int totRowCnt1;

		private int totPageCnt1;

		private string totRowCnt2 = "";

		private string totPageCnt2 = "";

		private string qry2 = "";

		private IContainer components;

		private CrystalReportViewer crystalReportViewer1;

		public Pre_Suji1()
		{
			InitializeComponent();
		}

		private void Pre_Suji1_Load(object sender, EventArgs e)
		{
			crystalReportViewer1.ToolPanelView = ToolPanelViewType.None;
			switch (Gyeolsan.formgb)
			{
			case 1:
				switch (Gyeolsan.gpprintgb)
				{
				case "1":
					dv = Gyeolsan.ds.Tables[0].DefaultView;
					dv.Sort = "suji";
					filePath += "\\report\\Sij01.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "2":
					dv = Gyeolsan.ds.Tables[0].DefaultView;
					dv.Sort = "suji";
					filePath += "\\report\\Sij01.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "3":
					dv = Gyeolsan.ds.Tables[0].DefaultView;
					dv.Sort = "suji";
					filePath += "\\report\\Sij01.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				}
				break;
			case 2:
			{
				string thmgb = Gyeolsan.thmgb1;
				if (!(thmgb == "1"))
				{
					if (thmgb == "2")
					{
						dv = Gyeolsan.ds.Tables[0].DefaultView;
						filePath += "\\report\\Sij03.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					}
				}
				else
				{
					dv = Gyeolsan.ds.Tables[0].DefaultView;
					filePath += "\\report\\Sij02.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
				}
				break;
			}
			case 3:
				if (Gyeolsan.jangbu_gb1 == 2)
				{
					dv = Gyeolsan.ds.Tables[0].DefaultView;
					filePath += "\\report\\Sij04_2.rpt";
				}
				else
				{
					dv = Gyeolsan.ds.Tables[0].DefaultView;
					filePath += "\\report\\Sij04.rpt";
				}
				rd.Load(filePath);
				rd.SetDataSource(dv);
				crystalReportViewer1.ReportSource = rd;
				totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
				totPageCnt2 = $"{totPageCnt1:#,###}";
				MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
				break;
			case 4:
				dv = Gyeolsan.ds.Tables[0].DefaultView;
				dv.Sort = "suji";
				filePath += "\\report\\Sij07.rpt";
				rd.Load(filePath);
				rd.SetDataSource(dv);
				crystalReportViewer1.ReportSource = rd;
				totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
				totPageCnt2 = $"{totPageCnt1:#,###}";
				MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
				break;
			}
		}

		private void Pre_Suji1_FormClosing(object sender, FormClosingEventArgs e)
		{
			qry2 = "";
			qry2 = "delete from suib_tb";
			dbc.DataUpdate(qry2);
			Gyeolsan.frmChild1 = false;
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
			this.crystalReportViewer1.TabIndex = 2;
			this.BackColor = System.Drawing.Color.FromArgb(247, 249, 244);
			base.ClientSize = new System.Drawing.Size(1584, 822);
			base.Controls.Add(this.crystalReportViewer1);
			base.Name = "Pre_Suji1";
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Pre_Suji1_FormClosing);
			base.Load += new System.EventHandler(this.Pre_Suji1_Load);
			base.ResumeLayout(false);
		}
	}
}
