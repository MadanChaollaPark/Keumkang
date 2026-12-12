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
	public class Pre_Ch2 : PRT_Class
	{
		private DBControls dbc = new DBControls();

		private ParameterFieldDefinitions crParameterFieldDefinitions;

		private ParameterFieldDefinition crParameterFieldDefinition;

		private ParameterValues crParameterValues;

		private ParameterDiscreteValue crParameterDiscreteValue;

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

		public Pre_Ch2()
		{
			InitializeComponent();
		}

		private void Pre_Ch2_Load(object sender, EventArgs e)
		{
			crystalReportViewer1.ToolPanelView = ToolPanelViewType.None;
			switch (Prt_Ch2.sortidx)
			{
			case 1:
				sorttext = "juso, bunji";
				break;
			case 2:
				sorttext = "mcode";
				break;
			case 3:
				sorttext = "daeju";
				break;
			case 4:
				sorttext = "juso, bunji";
				break;
			case 5:
				sorttext = "irum";
				break;
			case 6:
				sorttext = "nai";
				break;
			case 7:
				sorttext = "birum";
				break;
			case 8:
				sorttext = "birum";
				break;
			case 9:
				sorttext = "jsmm, jsdd";
				break;
			}
			switch (Prt_Ch2.JCHSDPcheck1)
			{
			case "1":
				switch (Prt_Ch2.JCHSDPcheck1_1)
				{
				case "1":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\ChukwonA1.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "2":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\ChukwonA2.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "3":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\ChukwonB1.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crParameterValues = new ParameterValues();
					crParameterDiscreteValue = new ParameterDiscreteValue();
					if (Prt_Ch2.CHW_GIDOMOON == "")
					{
						Prt_Ch2.CHW_GIDOMOON = "";
					}
					crParameterDiscreteValue.Value = Prt_Ch2.CHW_GIDOMOON;
					crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
					crParameterFieldDefinition = crParameterFieldDefinitions["GIDOMOON"];
					crParameterValues = crParameterFieldDefinition.CurrentValues;
					crParameterValues.Clear();
					crParameterValues.Add(crParameterDiscreteValue);
					crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "4":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\ChukwonB2.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crParameterValues = new ParameterValues();
					crParameterDiscreteValue = new ParameterDiscreteValue();
					if (Prt_Ch2.CHW_GIDOMOON == "")
					{
						Prt_Ch2.CHW_GIDOMOON = "";
					}
					crParameterDiscreteValue.Value = Prt_Ch2.CHW_GIDOMOON;
					crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
					crParameterFieldDefinition = crParameterFieldDefinitions["GIDOMOON"];
					crParameterValues = crParameterFieldDefinition.CurrentValues;
					crParameterValues.Clear();
					crParameterValues.Add(crParameterDiscreteValue);
					crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "5":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\ChukwonC1.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crParameterValues = new ParameterValues();
					crParameterDiscreteValue = new ParameterDiscreteValue();
					if (Prt_Ch2.CHW_GIDOMOON == "")
					{
						Prt_Ch2.CHW_GIDOMOON = "";
					}
					crParameterDiscreteValue.Value = Prt_Ch2.CHW_GIDOMOON;
					crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
					crParameterFieldDefinition = crParameterFieldDefinitions["GIDOMOON"];
					crParameterValues = crParameterFieldDefinition.CurrentValues;
					crParameterValues.Clear();
					crParameterValues.Add(crParameterDiscreteValue);
					crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "6":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\ChukwonC2.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				}
				break;
			case "2":
				switch (Prt_Ch2.JCHSDPcheck3_Dpy1)
				{
				case "1":
					switch (Prt_Ch2.JCHSDPcheck3_Dpy2)
					{
					case "1":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "2":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy1_G1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "3":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy1_C1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "4":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy1_T1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					}
					break;
				case "2":
					switch (Prt_Ch2.JCHSDPcheck3_Dpy2)
					{
					case "1":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy2.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "2":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy2_G1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "3":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy2_C1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "4":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy2_T1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					}
					break;
				case "3":
					switch (Prt_Ch2.JCHSDPcheck3_Dpy2)
					{
					case "1":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy3.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "2":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy3_G1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "3":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy3_C1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "4":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Dpy3_T1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					}
					break;
				}
				break;
			case "3":
				switch (Prt_Ch2.JCHSDPcheck8_Yg_Form)
				{
				case "1":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\Yg01.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "2":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\Yg02.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "3":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\Yg03.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "4":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\Yg04_1.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "5":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\Yg04_2.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crParameterValues = new ParameterValues();
					crParameterDiscreteValue = new ParameterDiscreteValue();
					if (Prt_Ch2.YG_GIWONMOON == "")
					{
						Prt_Ch2.YG_GIWONMOON = "";
					}
					crParameterDiscreteValue.Value = Prt_Ch2.YG_GIWONMOON;
					crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
					crParameterFieldDefinition = crParameterFieldDefinitions["GIWONMOON"];
					crParameterValues = crParameterFieldDefinition.CurrentValues;
					crParameterValues.Clear();
					crParameterValues.Add(crParameterDiscreteValue);
					crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "6":
				{
					string jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck9_Yg_Dp_Ck1;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (jCHSDPcheck11_Hbsncd == "2")
						{
							dv = Prt_Ch2.ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath += "\\report\\Yg06_GS1.rpt";
							rd.Load(filePath);
							rd.SetDataSource(dv);
							crystalReportViewer1.ReportSource = rd;
							totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
							totPageCnt2 = $"{totPageCnt1:#,###}";
							MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						}
						break;
					}
					jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck9_Yg_Dp_Ck2;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (jCHSDPcheck11_Hbsncd == "2")
						{
							dv = Prt_Ch2.ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath += "\\report\\Yg06.rpt";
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
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Yg06_S1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					}
					break;
				}
				case "7":
				{
					string jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck9_Yg_Dp_Ck1;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (jCHSDPcheck11_Hbsncd == "2")
						{
							dv = Prt_Ch2.ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath += "\\report\\Yg07_GS1.rpt";
							rd.Load(filePath);
							rd.SetDataSource(dv);
							crystalReportViewer1.ReportSource = rd;
							totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
							totPageCnt2 = $"{totPageCnt1:#,###}";
							MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						}
						break;
					}
					jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck9_Yg_Dp_Ck2;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (jCHSDPcheck11_Hbsncd == "2")
						{
							dv = Prt_Ch2.ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath += "\\report\\Yg07.rpt";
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
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Yg07_S1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					}
					break;
				}
				case "8":
				{
					string jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck9_Yg_Dp_Ck1;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (jCHSDPcheck11_Hbsncd == "2")
						{
							dv = Prt_Ch2.ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath += "\\report\\Yg08_GS1.rpt";
							rd.Load(filePath);
							rd.SetDataSource(dv);
							crystalReportViewer1.ReportSource = rd;
							totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
							totPageCnt2 = $"{totPageCnt1:#,###}";
							MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
						}
						break;
					}
					jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck9_Yg_Dp_Ck2;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (jCHSDPcheck11_Hbsncd == "2")
						{
							dv = Prt_Ch2.ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath += "\\report\\Yg08.rpt";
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
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Yg08_S1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
					}
					break;
				}
				}
				break;
			case "4":
				switch (Prt_Ch2.JCHSDPcheck10_Bt_Form)
				{
				case "1":
				{
					string jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck10_Bt_Dan;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (jCHSDPcheck11_Hbsncd == "2")
						{
							dv = Prt_Ch2.ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath += "\\report\\Bt045_1_02.rpt";
							rd.Load(filePath);
							rd.SetDataSource(dv);
							crParameterValues = new ParameterValues();
							crParameterDiscreteValue = new ParameterDiscreteValue();
							if (Prt_Ch2.CHW_BTMESSAGE == "")
							{
								Prt_Ch2.CHW_BTMESSAGE = "";
							}
							crParameterDiscreteValue.Value = Prt_Ch2.CHW_BTMESSAGE;
							crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
							crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
							crParameterValues = crParameterFieldDefinition.CurrentValues;
							crParameterValues.Clear();
							crParameterValues.Add(crParameterDiscreteValue);
							crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
							crystalReportViewer1.ReportSource = rd;
							totRowCnt1 = rd.Rows.Count;
							totRowCnt2 = $"{totRowCnt1:#,###}";
							totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
							totPageCnt2 = $"{totPageCnt1:#,###}";
							MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						}
					}
					else
					{
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Bt045_1_01.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crParameterValues = new ParameterValues();
						crParameterDiscreteValue = new ParameterDiscreteValue();
						if (Prt_Ch2.CHW_BTMESSAGE == "")
						{
							Prt_Ch2.CHW_BTMESSAGE = "";
						}
						crParameterDiscreteValue.Value = Prt_Ch2.CHW_BTMESSAGE;
						crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
						crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
						crParameterValues = crParameterFieldDefinition.CurrentValues;
						crParameterValues.Clear();
						crParameterValues.Add(crParameterDiscreteValue);
						crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
					}
					break;
				}
				case "2":
				{
					string jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck10_Bt_Dan;
					if (!(jCHSDPcheck11_Hbsncd == "1"))
					{
						if (jCHSDPcheck11_Hbsncd == "2")
						{
							dv = Prt_Ch2.ds.Tables[0].DefaultView;
							dv.Sort = sorttext;
							filePath += "\\report\\Bt045_3_02.rpt";
							rd.Load(filePath);
							rd.SetDataSource(dv);
							crParameterValues = new ParameterValues();
							crParameterDiscreteValue = new ParameterDiscreteValue();
							if (Prt_Ch2.CHW_BTMESSAGE == "")
							{
								Prt_Ch2.CHW_BTMESSAGE = "";
							}
							crParameterDiscreteValue.Value = Prt_Ch2.CHW_BTMESSAGE;
							crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
							crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
							crParameterValues = crParameterFieldDefinition.CurrentValues;
							crParameterValues.Clear();
							crParameterValues.Add(crParameterDiscreteValue);
							crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
							crystalReportViewer1.ReportSource = rd;
							totRowCnt1 = rd.Rows.Count;
							totRowCnt2 = $"{totRowCnt1:#,###}";
							totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
							totPageCnt2 = $"{totPageCnt1:#,###}";
							MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						}
					}
					else
					{
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Bt045_3_01.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crParameterValues = new ParameterValues();
						crParameterDiscreteValue = new ParameterDiscreteValue();
						if (Prt_Ch2.CHW_BTMESSAGE == "")
						{
							Prt_Ch2.CHW_BTMESSAGE = "";
						}
						crParameterDiscreteValue.Value = Prt_Ch2.CHW_BTMESSAGE;
						crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
						crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
						crParameterValues = crParameterFieldDefinition.CurrentValues;
						crParameterValues.Clear();
						crParameterValues.Add(crParameterDiscreteValue);
						crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
					}
					break;
				}
				case "3":
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\Bt040_1_02.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crParameterValues = new ParameterValues();
					crParameterDiscreteValue = new ParameterDiscreteValue();
					if (Prt_Ch2.CHW_BTMESSAGE == "")
					{
						Prt_Ch2.CHW_BTMESSAGE = "";
					}
					crParameterDiscreteValue.Value = Prt_Ch2.CHW_BTMESSAGE;
					crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
					crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
					crParameterValues = crParameterFieldDefinition.CurrentValues;
					crParameterValues.Clear();
					crParameterValues.Add(crParameterDiscreteValue);
					crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
					crystalReportViewer1.ReportSource = rd;
					totRowCnt1 = rd.Rows.Count;
					totRowCnt2 = $"{totRowCnt1:#,###}";
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
					break;
				case "4":
					switch (Prt_Ch2.JCHSDPcheck10_Bt_Lb)
					{
					case "1":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Bt_lba4_14.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crParameterValues = new ParameterValues();
						crParameterDiscreteValue = new ParameterDiscreteValue();
						if (Prt_Ch2.CHW_BTMESSAGE == "")
						{
							Prt_Ch2.CHW_BTMESSAGE = "";
						}
						crParameterDiscreteValue.Value = Prt_Ch2.CHW_BTMESSAGE;
						crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
						crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
						crParameterValues = crParameterFieldDefinition.CurrentValues;
						crParameterValues.Clear();
						crParameterValues.Add(crParameterDiscreteValue);
						crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "2":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Bt_lba4_16.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crParameterValues = new ParameterValues();
						crParameterDiscreteValue = new ParameterDiscreteValue();
						if (Prt_Ch2.CHW_BTMESSAGE == "")
						{
							Prt_Ch2.CHW_BTMESSAGE = "";
						}
						crParameterDiscreteValue.Value = Prt_Ch2.CHW_BTMESSAGE;
						crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
						crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
						crParameterValues = crParameterFieldDefinition.CurrentValues;
						crParameterValues.Clear();
						crParameterValues.Add(crParameterDiscreteValue);
						crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "3":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Bt_lba4_18.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crParameterValues = new ParameterValues();
						crParameterDiscreteValue = new ParameterDiscreteValue();
						if (Prt_Ch2.CHW_BTMESSAGE == "")
						{
							Prt_Ch2.CHW_BTMESSAGE = "";
						}
						crParameterDiscreteValue.Value = Prt_Ch2.CHW_BTMESSAGE;
						crParameterFieldDefinitions = rd.DataDefinition.ParameterFields;
						crParameterFieldDefinition = crParameterFieldDefinitions["BTMESSAGE"];
						crParameterValues = crParameterFieldDefinition.CurrentValues;
						crParameterValues.Clear();
						crParameterValues.Add(crParameterDiscreteValue);
						crParameterFieldDefinition.ApplyCurrentValues(crParameterValues);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					}
					break;
				}
				break;
			case "5":
				dv = Prt_Ch2.ds.Tables[0].DefaultView;
				dv.Sort = sorttext;
				filePath += "\\report\\Pj_Ch.rpt";
				rd.Load(filePath);
				rd.SetDataSource(dv);
				crystalReportViewer1.ReportSource = rd;
				totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
				totPageCnt2 = $"{totPageCnt1:#,###}";
				MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
				break;
			case "6":
				switch (Prt_Ch2.JCHSDPcheck12_List_Ch)
				{
				case "1":
					switch (Prt_Ch2.List1_Ch)
					{
					case "1":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List1_Ch1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "2":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List1_Ch4.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "3":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List1_Ch6.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					}
					break;
				case "2":
					switch (Prt_Ch2.List1_Ch)
					{
					case "1":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List2_Ch1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "2":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List2_Ch4.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "3":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List2_Ch6.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					}
					break;
				case "3":
					switch (Prt_Ch2.List1_Ch)
					{
					case "1":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List5_Ch1.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "2":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List5_Ch4.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					case "3":
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\List5_Ch6.rpt";
						rd.Load(filePath);
						rd.SetDataSource(dv);
						crystalReportViewer1.ReportSource = rd;
						totRowCnt1 = rd.Rows.Count;
						totRowCnt2 = $"{totRowCnt1:#,###}";
						totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
						totPageCnt2 = $"{totPageCnt1:#,###}";
						MessageBox.Show(totRowCnt2 + " 자료, 총 " + totPageCnt2 + " 페이지 입니다.");
						break;
					}
					break;
				}
				break;
			case "7":
			{
				string jCHSDPcheck11_Hbsncd = Prt_Ch2.JCHSDPcheck11_Hbsncd2;
				if (!(jCHSDPcheck11_Hbsncd == "1"))
				{
					if (jCHSDPcheck11_Hbsncd == "2")
					{
						dv = Prt_Ch2.ds.Tables[0].DefaultView;
						dv.Sort = sorttext;
						filePath += "\\report\\Snp3.rpt";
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
					dv = Prt_Ch2.ds.Tables[0].DefaultView;
					dv.Sort = sorttext;
					filePath += "\\report\\Snp1.rpt";
					rd.Load(filePath);
					rd.SetDataSource(dv);
					crystalReportViewer1.ReportSource = rd;
					totPageCnt1 = rd.FormatEngine.GetLastPageNumber(new ReportPageRequestContext());
					totPageCnt2 = $"{totPageCnt1:#,###}";
					MessageBox.Show("총 " + totPageCnt2 + " 페이지 입니다.");
				}
				break;
			}
			}
		}

		private void Pre_Ch2_FormClosing(object sender, FormClosingEventArgs e)
		{
			qry2 = "";
			qry2 = "delete from chwpretb";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "delete from sdp_tb";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "delete from yg_tb";
			dbc.DataUpdate(qry2);
			qry2 = "";
			qry2 = "delete from bt_tb";
			dbc.DataUpdate(qry2);
			Prt_Ch2.frmJchsdp1 = false;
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
			base.Name = "Pre_Ch2";
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Pre_Ch2_FormClosing);
			base.Load += new System.EventHandler(this.Pre_Ch2_Load);
			base.ResumeLayout(false);
		}
	}
}
