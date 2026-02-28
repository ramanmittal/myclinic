using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.Reports;

public class frmMonthlyYearlyReport : Form
{
	private PrescriptionPerVisitCollection prescripPerVisitCollection = new PrescriptionPerVisitCollection();

	private Patient patientDetails = new Patient();

	private IContainer components = null;
    private Thread reportThread;
    private volatile bool cancelRequested = false;

    private GroupBox groupBox1;

	private TextBox txtStartDate;

	private TextBox txtEndDate;

	private Label lblEndDate;

	private Label lblStartDate;

	private Button btnGenerateReport;

	private Button btnCancel;

	private GroupBox groupBox2;

	private RadioButton rdbYearlyReport;

	private RadioButton rdbMonthlyReport;

	private ProgressBar pgStatus;

	private Label lblStatus;

	private RadioButton rdbMonthlyConciseReport;

	private GroupBox grpSortBy;

	private RadioButton rdbName;

	private RadioButton rdbDate;

	private GroupBox grpYearlyReportFormat;

	private RadioButton rdbYearlyExcelReport;

	private RadioButton rdbYearlyWordReport;

	private CheckBox chkPayMode;

	public frmMonthlyYearlyReport()
	{
		try
		{
			InitializeComponent();
			pgStatus.Minimum = 0;
			pgStatus.Maximum = 10;
			txtStartDate.Text = Convert.ToDateTime("01/" + DateTime.Now.Month + "/" + DateTime.Now.Year).ToString("dd/MM/yyyy");
			txtEndDate.Text = Convert.ToDateTime("01/" + DateTime.Now.AddMonths(1).Month + "/" + DateTime.Now.AddMonths(1).Year).AddDays(-1.0).ToString("dd/MM/yyyy");
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		try
		{
			// Signal cooperative cancellation and update UI without blocking
			if (reportThread != null && reportThread.IsAlive)
			{
				cancelRequested = true;
				btnCancel.Enabled = false; // avoid repeated clicks
				lblStatus.Text = "Cancelling...";

				// Do NOT wait on the worker here (avoids deadlock). Worker will finish cooperatively
				// and will close the form in its finally block if cancelRequested is true.
				return;
			}

			// No report running, just close
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void GenerateYearlyReportWord()
	{
		try
		{
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			SetProgress(1, isComplete: false);
			DateTime StartDate = Convert.ToDateTime(txtStartDate.Text);
			DateTime EndDate = Convert.ToDateTime(txtEndDate.Text);
			DataTable dtVisits = ((!chkPayMode.Checked) ? MiscDB.GetYearlyDetails(StartDate, EndDate) : MiscDB.GetYearlyPayModeDetails(StartDate, EndDate));
			SetProgress(1, isComplete: false);
			dynamic doc = wordApplication.Documents.Add;
			string strParagraph = string.Empty;
			string Gender = string.Empty;
			strParagraph = "Yearly A/c Report" + Environment.NewLine;
			WriteandFormatPara(doc.Content.Paragraphs(1).Range, strParagraph, 1, 1, "arial", 10, 1);
			dynamic firstTable = doc.Content.Tables.Add(doc.Content.Paragraphs(doc.Content.Paragraphs.Count).Range, dtVisits.Rows.Count, dtVisits.Columns.Count);
			firstTable.Borders.Enable = 0;
			int iRow = 0;
			int iColumn = 0;
			foreach (dynamic row in firstTable.Rows)
			{
				iColumn = 0;
				foreach (dynamic cell in row.Cells)
				{
					if (cell.RowIndex == 1)
					{
						cell.Range.Text = dtVisits.Columns[iColumn].ColumnName;
						cell.Range.Font.Bold = 1;
						cell.Range.Font.Underline = 0;
						cell.Range.Font.Name = "arial";
						cell.Range.Font.Size = 8;
					}
					else
					{
						cell.Range.Font.Bold = 0;
						cell.Range.Font.Underline = 0;
						cell.Range.Font.Name = "arial";
						cell.Range.Font.Size = 8;
						cell.Range.ParagraphFormat.Alignment = 2;
						if (dtVisits.Columns[iColumn].ColumnName == "VisitDate")
						{
							cell.Range.Text = Convert.ToDateTime(dtVisits.Rows[iRow][iColumn]).ToString("dd-MMM-yyyy");
						}
						else
						{
							cell.Range.Text = dtVisits.Rows[iRow][iColumn].ToString();
						}
					}
					iColumn++;
				}
				iRow++;
				SetProgress(1, isComplete: false);
			}
			firstTable.AllowAutoFit();
			wordApplication.Visible = true;
			SetProgress(1, isComplete: true);
		}
        catch (OperationCanceledException)
        {
            // propagate to worker thread so cancel is handled there
            throw;
        }
        catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void GenerateYearlyReportExcel()
	{
		try
		{
			Type excelType = Type.GetTypeFromProgID("Excel.Application");
			dynamic excelApplication = Activator.CreateInstance(excelType);
			SetProgress(1, isComplete: false);
			DateTime StartDate = Convert.ToDateTime(txtStartDate.Text);
			DateTime EndDate = Convert.ToDateTime(txtEndDate.Text);
			DataTable dtVisits = ((!chkPayMode.Checked) ? MiscDB.GetYearlyDetails(StartDate, EndDate) : MiscDB.GetYearlyPayModeDetails(StartDate, EndDate));
			SetProgress(1, isComplete: false);
			excelApplication.Visible = true;
			dynamic objworkbooks = excelApplication.GetType().InvokeMember("Workbooks", BindingFlags.GetProperty, null, excelApplication, null);
			dynamic objworkbook = objworkbooks.GetType().InvokeMember("Add", BindingFlags.InvokeMethod, null, objworkbooks, null);
			dynamic objsheets = objworkbook.GetType().InvokeMember("Worksheets", BindingFlags.GetProperty, null, objworkbook, null);
			object[] Parameters = new object[1] { 1 };
			dynamic objsheet = objsheets.GetType().InvokeMember("Item", BindingFlags.GetProperty, null, objsheets, Parameters);
			Parameters = new object[2]
			{
				'A' + "1:" + (char)(65 + (dtVisits.Columns.Count - 1)) + "1",
				Missing.Value
			};
			object objRange_Late = objsheet.GetType().InvokeMember("Range", BindingFlags.GetProperty, null, objsheet, Parameters);
			Parameters = new object[1] { "True" };
			objRange_Late.GetType().InvokeMember("MergeCells", BindingFlags.SetProperty, null, objRange_Late, Parameters);
			Parameters[0] = "Yearly A/c Report";
			objRange_Late.GetType().InvokeMember("Value", BindingFlags.SetProperty, null, objRange_Late, Parameters);
			object objFont = objRange_Late.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, objRange_Late, null);
			Parameters = new object[1] { "Bold" };
			objFont.GetType().InvokeMember("FontStyle", BindingFlags.SetProperty, null, objFont, Parameters);
			Parameters[0] = "arial";
			objFont.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, objFont, Parameters);
			Parameters[0] = "18";
			objFont.GetType().InvokeMember("Size", BindingFlags.SetProperty, null, objFont, Parameters);
			int iRow = 0;
			int iColumn = 0;
			foreach (object row in dtVisits.Rows)
			{
				iColumn = 0;
				foreach (object cell in dtVisits.Columns)
				{
					if (iRow == 0)
					{
						Parameters = new object[2]
						{
							(char)(65 + iColumn) + "2",
							Missing.Value
						};
						objRange_Late = objsheet.GetType().InvokeMember("Range", BindingFlags.GetProperty, null, objsheet, Parameters);
						Parameters = new object[1] { dtVisits.Columns[iColumn].ColumnName };
						objRange_Late.GetType().InvokeMember("Value", BindingFlags.SetProperty, null, objRange_Late, Parameters);
						objFont = objRange_Late.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, objRange_Late, null);
						Parameters = new object[1] { "Bold" };
						objFont.GetType().InvokeMember("FontStyle", BindingFlags.SetProperty, null, objFont, Parameters);
						Parameters[0] = "arial";
						objFont.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, objFont, Parameters);
						Parameters[0] = "10";
						objFont.GetType().InvokeMember("Size", BindingFlags.SetProperty, null, objFont, Parameters);
					}
					else
					{
						Parameters = new object[2]
						{
							(char)(65 + iColumn) + Convert.ToString(iRow + 2),
							Missing.Value
						};
						objRange_Late = objsheet.GetType().InvokeMember("Range", BindingFlags.GetProperty, null, objsheet, Parameters);
						Parameters = new object[1];
						if (dtVisits.Columns[iColumn].ColumnName == "VisitDate")
						{
							Parameters[0] = Convert.ToDateTime(dtVisits.Rows[iRow][iColumn]).ToString("dd-MMM-yyyy");
						}
						else
						{
							Parameters[0] = dtVisits.Rows[iRow][iColumn].ToString();
						}
						objRange_Late.GetType().InvokeMember("Value", BindingFlags.SetProperty, null, objRange_Late, Parameters);
						objFont = objRange_Late.GetType().InvokeMember("Font", BindingFlags.GetProperty, null, objRange_Late, null);
						Parameters = new object[1] { "arial" };
						objFont.GetType().InvokeMember("Name", BindingFlags.SetProperty, null, objFont, Parameters);
						Parameters[0] = "8";
						objFont.GetType().InvokeMember("Size", BindingFlags.SetProperty, null, objFont, Parameters);
					}
					iColumn++;
				}
				iRow++;
				SetProgress(1, isComplete: false);
			}
			excelApplication.Visible = true;
			SetProgress(1, isComplete: true);
		}
        catch (OperationCanceledException)
        {
            // propagate to worker thread so cancel is handled there
            throw;
        }
        catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void GenerateMonthlyReport()
	{
		try
		{
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			SetProgress(1, isComplete: false);
			DateTime StartDate = Convert.ToDateTime(txtStartDate.Text);
			DateTime EndDate = Convert.ToDateTime(txtEndDate.Text);
			DateTime tempDate = Convert.ToDateTime("01/01/1900");
			DataTable dtVisits = MiscDB.GetDailyDetailsByVisits(StartDate, EndDate);
			dynamic doc = wordApplication.Documents.Add;
			string strParagraph = string.Empty;
			string Gender = string.Empty;
			strParagraph = "Monthly Report" + Environment.NewLine;
			WriteandFormatPara(doc.Content.Paragraphs(1).Range, strParagraph, 1, 1, "arial", 10, 1);
			int iPara = 2;
			int iSno = 1;
			string sPrescriptions = string.Empty;
			strParagraph = string.Empty;
			foreach (DataRow row in dtVisits.Rows)
			{
				if (tempDate.ToShortDateString() != Convert.ToDateTime(row["VisitDt"]).ToShortDateString())
				{
					iPara = doc.Content.Paragraphs.Count;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
					iPara = doc.Content.Paragraphs.Count;
					strParagraph = Environment.NewLine + "Date : " + Convert.ToDateTime(row["VisitDt"]).ToString("dd-MMM-yyyy") + Environment.NewLine;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 1, 0, "arial", 10, 0);
					tempDate = Convert.ToDateTime(row["VisitDt"]);
					strParagraph = string.Empty;
				}
				PrescriptionPerVisitCollection ppvCollect = PrescriptionPerVisitController.GetPrescriptionperVisit(Convert.ToInt32(row["PatId"]), Convert.ToInt32(row["VisitId"]));
				sPrescriptions = PrescriptionPerVisitController.ConvertListToString(ppvCollect);
				string text = strParagraph;
				strParagraph = text + iSno + ".    " + row["First_Name"].ToString().Trim() + "  " + row["Last_Name"].ToString().Trim() + "    " + sPrescriptions + "    Charges : " + (Convert.ToInt32(row["Med_Prc"]) + Convert.ToInt32(row["Pat_Prc"]) + Convert.ToInt32(row["Sug_Prc"]) + Convert.ToInt32(row["Consul_Prc"])) + Environment.NewLine;
				strParagraph = strParagraph + "          Complaints : " + row["Complaints"].ToString() + Environment.NewLine;
				iSno++;
				SetProgress(1, isComplete: false);
				if (iSno == dtVisits.Rows.Count + 1)
				{
					iPara = doc.Content.Paragraphs.Count;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
				}
			}
			wordApplication.Visible = true;
			SetProgress(1, isComplete: true);
		}
        catch (OperationCanceledException)
        {
            // propagate to worker thread so cancel is handled there
            throw;
        }
        catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void WriteandFormatPara(dynamic objRange, string strtext, int iBold, int iUnderline, string strFont, int iSize, int iAlign)
	{
		if (!string.IsNullOrEmpty(strtext))
		{
			objRange.Text = strtext;
		}
		objRange.Font.Bold = iBold;
		objRange.Font.Underline = iUnderline;
		objRange.Font.Name = strFont;
		objRange.Font.Size = iSize;
		objRange.ParagraphFormat.Alignment = iAlign;
	}

	private void OpenFile(string path)
	{
		Type wordType = Type.GetTypeFromProgID("Word.Application");
		dynamic wordApplication = Activator.CreateInstance(wordType);
		object doc = wordApplication.Documents.Open(path);
		wordApplication.Visible = true;
	}

	private void SetProgress(int SetValue, bool isComplete)
	{
		// If call comes from a background thread, check for cancellation first and marshal to UI thread asynchronously.
		if (InvokeRequired)
		{
			// If cancellation was requested, throw on the background thread so caller can observe it.
			if (cancelRequested)
			{
				// Let caller observe cancellation quickly
				throw new OperationCanceledException();
			}

			Invoke((Action)(() => SetProgress(SetValue, isComplete)));
			return;
		}

		
		// Running on UI thread — safe to update controls.
		if (pgStatus.Value + SetValue >= pgStatus.Maximum)
		{
			pgStatus.Value = 1;
		}
		else
		{
			pgStatus.Value += SetValue;
		}
		lblStatus.Text = "Please Wait, while request is being processed....";
		if (isComplete)
		{
			pgStatus.Value = pgStatus.Maximum;
			lblStatus.Text = "Processing is complete.";
		}
	}

	private void btnGenerateReport_Click_1(object sender, EventArgs e)
	{
		try
		{
			// Prevent double start
			if (reportThread != null && reportThread.IsAlive)
			{
				return;
			}

			// Reset cancellation and update UI
			cancelRequested = false;
			btnGenerateReport.Enabled = false;
			btnCancel.Enabled = true;
			lblStatus.Text = "Preparing report...";

			// Create STA thread for Office COM automation
			Thread worker = new Thread(() =>
			{
				try
				{
					// Execute selected report. Methods call SetProgress repeatedly so cancellation is cooperative.
					if (rdbYearlyReport.Checked)
					{
						if (rdbYearlyWordReport.Checked)
						{
							GenerateYearlyReportWord();
						}
						else
						{
							GenerateYearlyReportExcel();
						}
					}
					else if (rdbMonthlyReport.Checked)
					{
						GenerateMonthlyReport();
					}
					else if (rdbMonthlyConciseReport.Checked)
					{
						if (rdbDate.Checked)
						{
							GenerateMonthlyConciseDateReport();
						}
						else
						{
							GenerateMonthlyConciseNameReport();
						}
					}
				}
                catch (OperationCanceledException)
                {
                    // cancellation requested — swallow silently
                }
                catch (ThreadAbortException)
				{
					// aborted thread — swallow
				}
				catch (Exception excep)
				{
					// marshal error handling back to UI thread asynchronously
					if (IsHandleCreated)
					{
						BeginInvoke((Action)(() => Helpers.ErrorHandler(excep)));
					}
					else
					{
						Helpers.ErrorHandler(excep);
					}
				}
				finally
				{
					// Update UI controls on the UI thread asynchronously
					if (IsHandleCreated)
					{
						BeginInvoke((Action)(() =>
						{
							btnGenerateReport.Enabled = true;
							btnCancel.Enabled = true;
							SetProgress(0, isComplete: true);
						}));
					}
					else
					{
						// If handle not created, try direct (form is closing/disposed)
						try
						{
							btnGenerateReport.Enabled = true;
							btnCancel.Enabled = true;
							SetProgress(0, isComplete: true);
						}
						catch { }
					}

					// If cancellation requested, close the form (marshal asynchronously)
					if (cancelRequested && IsHandleCreated)
					{
						BeginInvoke((Action)(() => Close()));
					}
				}
			})
			{
				IsBackground = true
			};

			// Required for Office COM
			worker.SetApartmentState(ApartmentState.STA);
			reportThread = worker;
			worker.Start();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
			// ensure UI reset on error
			btnGenerateReport.Enabled = true;
			btnCancel.Enabled = true;
		}
	}

	private void rdbMonthlyReport_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbMonthlyConciseReport.Checked)
		{
			grpSortBy.Visible = true;
		}
		else
		{
			grpSortBy.Visible = false;
		}
		grpYearlyReportFormat.Visible = rdbYearlyReport.Checked;
	}

	private void rdbMonthlyConciseReport_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbMonthlyConciseReport.Checked)
		{
			grpSortBy.Visible = true;
		}
		else
		{
			grpSortBy.Visible = false;
		}
		grpYearlyReportFormat.Visible = rdbYearlyReport.Checked;
	}

	private void rdbYearlyReport_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbMonthlyConciseReport.Checked)
		{
			grpSortBy.Visible = true;
		}
		else
		{
			grpSortBy.Visible = false;
		}
		grpYearlyReportFormat.Visible = rdbYearlyReport.Checked;
	}

	private void GenerateMonthlyConciseDateReport()
	{
		try
		{
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			SetProgress(1, isComplete: false);
			DateTime StartDate = Convert.ToDateTime(txtStartDate.Text);
			DateTime EndDate = Convert.ToDateTime(txtEndDate.Text);
			DateTime tempDate = Convert.ToDateTime("01/01/1900");
			DataTable dtVisits = MiscDB.GetDailyDetailsByVisits(StartDate, EndDate);
			dynamic doc = wordApplication.Documents.Add;
			string strParagraph = string.Empty;
			string Gender = string.Empty;
			strParagraph = "Monthly Concise Date Report" + Environment.NewLine;
			WriteandFormatPara(doc.Content.Paragraphs(1).Range, strParagraph, 1, 1, "arial", 10, 1);
			int iPara = 2;
			int iSno = 1;
			string sPrescriptions = string.Empty;
			strParagraph = string.Empty;
			foreach (DataRow row in dtVisits.Rows)
			{
				if (tempDate.ToShortDateString() != Convert.ToDateTime(row["VisitDt"]).ToShortDateString())
				{
					iPara = doc.Content.Paragraphs.Count;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
					iPara = doc.Content.Paragraphs.Count;
					strParagraph = Environment.NewLine + "Date : " + Convert.ToDateTime(row["VisitDt"]).ToString("dd-MMM-yyyy") + Environment.NewLine;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 1, 0, "arial", 10, 0);
					tempDate = Convert.ToDateTime(row["VisitDt"]);
					strParagraph = string.Empty;
				}
				PrescriptionPerVisitCollection ppvCollect = PrescriptionPerVisitController.GetPrescriptionperVisit(Convert.ToInt32(row["PatId"]), Convert.ToInt32(row["VisitId"]));
				sPrescriptions = PrescriptionPerVisitController.ConvertListToString(ppvCollect);
				string text = strParagraph;
				strParagraph = text + iSno + ".    " + row["First_Name"].ToString().Trim() + "  " + row["Last_Name"].ToString().Trim() + "    " + sPrescriptions + "    Charges : " + (Convert.ToInt32(row["Med_Prc"]) + Convert.ToInt32(row["Pat_Prc"]) + Convert.ToInt32(row["Sug_Prc"]) + Convert.ToInt32(row["Consul_Prc"])) + Environment.NewLine;
				iSno++;
				SetProgress(1, isComplete: false);
				if (iSno == dtVisits.Rows.Count + 1)
				{
					iPara = doc.Content.Paragraphs.Count;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
				}
			}
			wordApplication.Visible = true;
			SetProgress(1, isComplete: true);
		}
        catch (OperationCanceledException)
        {
            // propagate to worker thread so cancel is handled there
            throw;
        }
        catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void GenerateMonthlyConciseNameReport()
	{
		try
		{
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			SetProgress(1, isComplete: false);
			DataTable dtVisits = new DataTable();
			DataTable dtVisitsTemp = new DataTable();
			DateTime StartDate = Convert.ToDateTime(txtStartDate.Text);
			DateTime EndDate = Convert.ToDateTime(txtEndDate.Text);
			DateTime tempDate = Convert.ToDateTime("01/01/1900");
			dtVisitsTemp = MiscDB.GetDailyDetailsByVisits(StartDate, EndDate);
			DataView dvVisit = new DataView(dtVisitsTemp, string.Empty, "First_Name, Last_Name", DataViewRowState.CurrentRows);
			dtVisits = dvVisit.ToTable();
			dynamic doc = wordApplication.Documents.Add;
			string strParagraph = string.Empty;
			string Gender = string.Empty;
			strParagraph = "Monthly Concise Name Report" + Environment.NewLine;
			WriteandFormatPara(doc.Content.Paragraphs(1).Range, strParagraph, 1, 1, "arial", 10, 1);
			int iPara = 2;
			int iSno = 1;
			int iSnoName = 1;
			string tempname = string.Empty;
			string sPrescriptions = string.Empty;
			strParagraph = string.Empty;
			foreach (DataRow row in dtVisits.Rows)
			{
				if (tempname == string.Empty)
				{
					tempname = row["First_Name"].ToString().Trim() + "  " + row["Last_Name"].ToString().Trim();
				}
				if (tempname != row["First_Name"].ToString().Trim() + "  " + row["Last_Name"].ToString().Trim())
				{
					iSnoName++;
					tempname = row["First_Name"].ToString().Trim() + "  " + row["Last_Name"].ToString().Trim();
				}
				PrescriptionPerVisitCollection ppvCollect = PrescriptionPerVisitController.GetPrescriptionperVisit(Convert.ToInt32(row["PatId"]), Convert.ToInt32(row["VisitId"]));
				sPrescriptions = PrescriptionPerVisitController.ConvertListToString(ppvCollect);
				string text = strParagraph;
				strParagraph = text + iSnoName + ".    " + row["First_Name"].ToString().Trim() + "  " + row["Last_Name"].ToString().Trim() + "    Date : " + Convert.ToDateTime(row["VisitDt"]).ToString("dd-MMM-yyyy") + "    " + sPrescriptions + "    Charges : " + (Convert.ToInt32(row["Med_Prc"]) + Convert.ToInt32(row["Pat_Prc"]) + Convert.ToInt32(row["Sug_Prc"]) + Convert.ToInt32(row["Consul_Prc"])) + Environment.NewLine;
				iSno++;
				SetProgress(1, isComplete: false);
				if (iSno == dtVisits.Rows.Count + 1)
				{
					iPara = doc.Content.Paragraphs.Count;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
				}
			}
			wordApplication.Visible = true;
			SetProgress(1, isComplete: true);
		}
        catch (OperationCanceledException)
        {
            // propagate to worker thread so cancel is handled there
            throw;
        }
        catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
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
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.grpYearlyReportFormat = new System.Windows.Forms.GroupBox();
		this.rdbYearlyExcelReport = new System.Windows.Forms.RadioButton();
		this.rdbYearlyWordReport = new System.Windows.Forms.RadioButton();
		this.grpSortBy = new System.Windows.Forms.GroupBox();
		this.rdbName = new System.Windows.Forms.RadioButton();
		this.rdbDate = new System.Windows.Forms.RadioButton();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.rdbMonthlyConciseReport = new System.Windows.Forms.RadioButton();
		this.rdbYearlyReport = new System.Windows.Forms.RadioButton();
		this.rdbMonthlyReport = new System.Windows.Forms.RadioButton();
		this.txtStartDate = new System.Windows.Forms.TextBox();
		this.txtEndDate = new System.Windows.Forms.TextBox();
		this.lblEndDate = new System.Windows.Forms.Label();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.pgStatus = new System.Windows.Forms.ProgressBar();
		this.lblStatus = new System.Windows.Forms.Label();
		this.chkPayMode = new System.Windows.Forms.CheckBox();
		this.groupBox1.SuspendLayout();
		this.grpYearlyReportFormat.SuspendLayout();
		this.grpSortBy.SuspendLayout();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.grpYearlyReportFormat);
		this.groupBox1.Controls.Add(this.grpSortBy);
		this.groupBox1.Controls.Add(this.groupBox2);
		this.groupBox1.Controls.Add(this.txtStartDate);
		this.groupBox1.Controls.Add(this.txtEndDate);
		this.groupBox1.Controls.Add(this.lblEndDate);
		this.groupBox1.Controls.Add(this.lblStartDate);
		this.groupBox1.Controls.Add(this.btnGenerateReport);
		this.groupBox1.Controls.Add(this.btnCancel);
		this.groupBox1.Location = new System.Drawing.Point(6, 1);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(534, 188);
		this.groupBox1.TabIndex = 26;
		this.groupBox1.TabStop = false;
		this.grpYearlyReportFormat.Controls.Add(this.chkPayMode);
		this.grpYearlyReportFormat.Controls.Add(this.rdbYearlyExcelReport);
		this.grpYearlyReportFormat.Controls.Add(this.rdbYearlyWordReport);
		this.grpYearlyReportFormat.Location = new System.Drawing.Point(289, 72);
		this.grpYearlyReportFormat.Name = "grpYearlyReportFormat";
		this.grpYearlyReportFormat.Size = new System.Drawing.Size(230, 59);
		this.grpYearlyReportFormat.TabIndex = 34;
		this.grpYearlyReportFormat.TabStop = false;
		this.grpYearlyReportFormat.Text = "Report Format";
		this.grpYearlyReportFormat.Visible = false;
		this.rdbYearlyExcelReport.AutoSize = true;
		this.rdbYearlyExcelReport.Location = new System.Drawing.Point(91, 17);
		this.rdbYearlyExcelReport.Name = "rdbYearlyExcelReport";
		this.rdbYearlyExcelReport.Size = new System.Drawing.Size(51, 17);
		this.rdbYearlyExcelReport.TabIndex = 1;
		this.rdbYearlyExcelReport.Text = "Excel";
		this.rdbYearlyExcelReport.UseVisualStyleBackColor = true;
		this.rdbYearlyWordReport.AutoSize = true;
		this.rdbYearlyWordReport.Checked = true;
		this.rdbYearlyWordReport.Location = new System.Drawing.Point(6, 17);
		this.rdbYearlyWordReport.Name = "rdbYearlyWordReport";
		this.rdbYearlyWordReport.Size = new System.Drawing.Size(51, 17);
		this.rdbYearlyWordReport.TabIndex = 0;
		this.rdbYearlyWordReport.TabStop = true;
		this.rdbYearlyWordReport.Text = "Word";
		this.rdbYearlyWordReport.UseVisualStyleBackColor = true;
		this.grpSortBy.Controls.Add(this.rdbName);
		this.grpSortBy.Controls.Add(this.rdbDate);
		this.grpSortBy.Location = new System.Drawing.Point(296, 74);
		this.grpSortBy.Name = "grpSortBy";
		this.grpSortBy.Size = new System.Drawing.Size(230, 43);
		this.grpSortBy.TabIndex = 33;
		this.grpSortBy.TabStop = false;
		this.grpSortBy.Text = "Sort By";
		this.grpSortBy.Visible = false;
		this.rdbName.AutoSize = true;
		this.rdbName.Location = new System.Drawing.Point(91, 17);
		this.rdbName.Name = "rdbName";
		this.rdbName.Size = new System.Drawing.Size(53, 17);
		this.rdbName.TabIndex = 1;
		this.rdbName.Text = "Name";
		this.rdbName.UseVisualStyleBackColor = true;
		this.rdbDate.AutoSize = true;
		this.rdbDate.Checked = true;
		this.rdbDate.Location = new System.Drawing.Point(6, 17);
		this.rdbDate.Name = "rdbDate";
		this.rdbDate.Size = new System.Drawing.Size(48, 17);
		this.rdbDate.TabIndex = 0;
		this.rdbDate.TabStop = true;
		this.rdbDate.Text = "Date";
		this.rdbDate.UseVisualStyleBackColor = true;
		this.groupBox2.Controls.Add(this.rdbMonthlyConciseReport);
		this.groupBox2.Controls.Add(this.rdbYearlyReport);
		this.groupBox2.Controls.Add(this.rdbMonthlyReport);
		this.groupBox2.Location = new System.Drawing.Point(7, 19);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(269, 99);
		this.groupBox2.TabIndex = 32;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Report Type";
		this.rdbMonthlyConciseReport.AutoSize = true;
		this.rdbMonthlyConciseReport.Location = new System.Drawing.Point(6, 45);
		this.rdbMonthlyConciseReport.Name = "rdbMonthlyConciseReport";
		this.rdbMonthlyConciseReport.Size = new System.Drawing.Size(138, 17);
		this.rdbMonthlyConciseReport.TabIndex = 2;
		this.rdbMonthlyConciseReport.Text = "Monthly Concise Report";
		this.rdbMonthlyConciseReport.UseVisualStyleBackColor = true;
		this.rdbMonthlyConciseReport.CheckedChanged += new System.EventHandler(rdbMonthlyConciseReport_CheckedChanged);
		this.rdbYearlyReport.AutoSize = true;
		this.rdbYearlyReport.Location = new System.Drawing.Point(6, 67);
		this.rdbYearlyReport.Name = "rdbYearlyReport";
		this.rdbYearlyReport.Size = new System.Drawing.Size(110, 17);
		this.rdbYearlyReport.TabIndex = 1;
		this.rdbYearlyReport.Text = "Yearly A/c Report";
		this.rdbYearlyReport.UseVisualStyleBackColor = true;
		this.rdbYearlyReport.CheckedChanged += new System.EventHandler(rdbYearlyReport_CheckedChanged);
		this.rdbMonthlyReport.AutoSize = true;
		this.rdbMonthlyReport.Checked = true;
		this.rdbMonthlyReport.Location = new System.Drawing.Point(6, 23);
		this.rdbMonthlyReport.Name = "rdbMonthlyReport";
		this.rdbMonthlyReport.Size = new System.Drawing.Size(97, 17);
		this.rdbMonthlyReport.TabIndex = 0;
		this.rdbMonthlyReport.TabStop = true;
		this.rdbMonthlyReport.Text = "Monthly Report";
		this.rdbMonthlyReport.UseVisualStyleBackColor = true;
		this.rdbMonthlyReport.CheckedChanged += new System.EventHandler(rdbMonthlyReport_CheckedChanged);
		this.txtStartDate.Location = new System.Drawing.Point(358, 20);
		this.txtStartDate.Name = "txtStartDate";
		this.txtStartDate.Size = new System.Drawing.Size(100, 20);
		this.txtStartDate.TabIndex = 30;
		this.txtEndDate.Location = new System.Drawing.Point(358, 44);
		this.txtEndDate.Name = "txtEndDate";
		this.txtEndDate.Size = new System.Drawing.Size(100, 20);
		this.txtEndDate.TabIndex = 31;
		this.lblEndDate.AutoSize = true;
		this.lblEndDate.Location = new System.Drawing.Point(293, 49);
		this.lblEndDate.Name = "lblEndDate";
		this.lblEndDate.Size = new System.Drawing.Size(52, 13);
		this.lblEndDate.TabIndex = 29;
		this.lblEndDate.Text = "End Date";
		this.lblStartDate.AutoSize = true;
		this.lblStartDate.Location = new System.Drawing.Point(293, 23);
		this.lblStartDate.Name = "lblStartDate";
		this.lblStartDate.Size = new System.Drawing.Size(55, 13);
		this.lblStartDate.TabIndex = 28;
		this.lblStartDate.Text = "Start Date";
		this.btnGenerateReport.Location = new System.Drawing.Point(78, 139);
		this.btnGenerateReport.Name = "btnGenerateReport";
		this.btnGenerateReport.Size = new System.Drawing.Size(129, 39);
		this.btnGenerateReport.TabIndex = 27;
		this.btnGenerateReport.Text = "Generate Report";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.btnGenerateReport.Click += new System.EventHandler(btnGenerateReport_Click_1);
		this.btnCancel.Location = new System.Drawing.Point(289, 140);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(132, 36);
		this.btnCancel.TabIndex = 26;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.pgStatus.Location = new System.Drawing.Point(6, 195);
		this.pgStatus.Name = "pgStatus";
		this.pgStatus.Size = new System.Drawing.Size(207, 23);
		this.pgStatus.TabIndex = 27;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Location = new System.Drawing.Point(219, 200);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(0, 13);
		this.lblStatus.TabIndex = 28;
		this.chkPayMode.AutoSize = true;
		this.chkPayMode.Location = new System.Drawing.Point(5, 38);
		this.chkPayMode.Name = "chkPayMode";
		this.chkPayMode.Size = new System.Drawing.Size(135, 17);
		this.chkPayMode.TabIndex = 3;
		this.chkPayMode.Text = "Include Payment Mode";
		this.chkPayMode.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(544, 219);
		base.ControlBox = false;
		base.Controls.Add(this.lblStatus);
		base.Controls.Add(this.pgStatus);
		base.Controls.Add(this.groupBox1);
		base.Name = "frmMonthlyYearlyReport";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Monthly / Yearly Report";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.grpYearlyReportFormat.ResumeLayout(false);
		this.grpYearlyReportFormat.PerformLayout();
		this.grpSortBy.ResumeLayout(false);
		this.grpSortBy.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
