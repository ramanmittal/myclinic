using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.Reports;

public class frmPatDetailedReport : Form
{
	private PrescriptionPerVisitCollection prescripPerVisitCollection = new PrescriptionPerVisitCollection();

	private Patient patientDetails = new Patient();

	private IContainer components = null;

	private GroupBox grpTotalVisits;

	private DataGridView dgvVisits;

	private GroupBox grpPatientInfo;

	private Label lblAge;

	private Label label15;

	private Label label14;

	private Label label13;

	private Label lblAllergies2;

	private Label lblMainAddress;

	private Label lblAllergies1;

	private Label lblDoB;

	private Label lblPatientName;

	private Label lblGender;

	private Button btnCancel;

	private Button btnGenerateReport;

	private TextBox txtEndDate;

	private TextBox txtStartDate;

	private Label lblEndDate;

	private Label lblStartDate;

	private CheckBox chkDiagnosis;

	private CheckBox chkHistory;

	private Label lblStatus;

	private ProgressBar pgStatus;

	private RadioButton rdbAscending;

	private RadioButton rdbDescending;

	public frmPatDetailedReport()
	{
		try
		{
			InitializeComponent();
			pgStatus.Minimum = 0;
			pgStatus.Maximum = 10;
			Filldetails();
			fillGrid();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void Filldetails()
	{
		try
		{
			patientDetails = PatientController.GetPatient(Main_Form.PatientId);
			lblPatientName.Text = patientDetails.First_Name.Trim() + " " + patientDetails.Last_Name.Trim();
			lblDoB.Text = patientDetails.DoB.ToString("dd-MMM-yyyy");
			lblGender.Text = patientDetails.Gender;
			lblAge.Text = patientDetails.Age.ToString();
			lblMainAddress.Text = patientDetails.Address_1.Trim() + "," + patientDetails.Address_2.Trim() + "," + patientDetails.Address_3.Trim() + "," + patientDetails.Address_4.Trim() + "," + patientDetails.Address_5.Trim();
			lblMainAddress.Text = lblMainAddress.Text.Replace(",,", ",");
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
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			SetProgress(1, isComplete: false);
			fillGrid();
			dynamic doc = wordApplication.Documents.Add;
			string strParagraph = string.Empty;
			string Gender = string.Empty;
			SetProgress(1, isComplete: false);
			strParagraph = "Patient Detailed Report" + Environment.NewLine;
			WriteandFormatPara(doc.Content.Paragraphs(1).Range, strParagraph, 1, 1, "arial", 10, 1);
			Gender = ((!(patientDetails.Gender.Trim().ToUpper() == "M")) ? "Female" : "Male");
			strParagraph = "Patient Name : " + patientDetails.First_Name.Trim() + " " + patientDetails.Last_Name.Trim() + Environment.NewLine + "Age : " + patientDetails.Age + "    Date of Birth : " + patientDetails.DoB.ToString("dd-MMM-yyyy") + "    Gender : " + Gender + Environment.NewLine + "Address : " + patientDetails.Address_1.Trim() + ", " + patientDetails.Address_2.Trim() + ", " + patientDetails.Address_3.Trim() + ", " + patientDetails.Address_4.Trim() + ", " + patientDetails.Address_5.Trim() + Environment.NewLine + Environment.NewLine + Environment.NewLine;
			strParagraph.Replace(",,", ",");
			WriteandFormatPara(doc.Content.Paragraphs(doc.Content.Paragraphs.Count).Range, strParagraph, 0, 0, "arial", 10, 0);
			if (!chkHistory.Checked)
			{
				WriteandFormatPara(doc.Content.Paragraphs(doc.Content.Paragraphs.Count).Range, string.Empty, 0, 0, "arial", 10, 0);
			}
			else
			{
				strParagraph = "History : " + patientDetails.PatHistory.ToString() + Environment.NewLine;
				WriteandFormatPara(doc.Content.Paragraphs(doc.Content.Paragraphs.Count).Range, strParagraph, 1, 0, "arial", 10, 0);
			}
			if (!chkDiagnosis.Checked)
			{
				WriteandFormatPara(doc.Content.Paragraphs(doc.Content.Paragraphs.Count).Range, string.Empty, 0, 0, "arial", 10, 0);
			}
			else
			{
				strParagraph = "Diagnosis : " + patientDetails.Diagnosis1.ToString() + Environment.NewLine;
				WriteandFormatPara(doc.Content.Paragraphs(doc.Content.Paragraphs.Count).Range, strParagraph, 1, 0, "arial", 10, 0);
			}
			int iPara = doc.Content.Paragraphs.Count;
			foreach (DataGridViewRow row in (IEnumerable)dgvVisits.Rows)
			{
				strParagraph = "Date : " + Convert.ToDateTime(row.Cells["VisitDt"].Value).ToString("dd-MMM-yyyy") + Environment.NewLine;
				WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 1, 0, "arial", 10, 0);
				iPara++;
				strParagraph = "Complaints : " + row.Cells["Complaints"].Value.ToString() + Environment.NewLine;
				WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
				iPara++;
				if (row.Cells["INVESTIGAT"].Value.ToString().Trim() != string.Empty)
				{
					strParagraph = "Investigations : " + row.Cells["INVESTIGAT"].Value.ToString() + Environment.NewLine;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
					iPara++;
				}
				strParagraph = "Prescriptions : " + row.Cells["Prescription"].Value.ToString() + Environment.NewLine;
				WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
				iPara++;
				if (row.Cells["Tempr"].Value.ToString().Replace(" 0.00000000000000", "").Trim() != string.Empty || row.Cells["BP"].Value.ToString().Replace("-", "").Replace(" 0", "")
					.Trim() != string.Empty || row.Cells["WT"].Value.ToString().Replace("0", "").Trim() != string.Empty || row.Cells["FASTING"].Value.ToString().Replace("0", "").Trim() != string.Empty || row.Cells["POST_P"].Value.ToString().Replace("0", "").Trim() != string.Empty || row.Cells["RANDOM"].Value.ToString().Replace("0", "").Trim() != string.Empty)
				{
					strParagraph = "BP : " + row.Cells["BP"].Value.ToString() + "  Weight : " + row.Cells["WT"].Value.ToString() + "  Temperature : " + row.Cells["Tempr"].Value.ToString().Replace(" 0.00000000000000", "") + "  Fasting : " + row.Cells["FASTING"].Value.ToString() + "  Post_P : " + row.Cells["POST_P"].Value.ToString() + "  Random : " + row.Cells["RANDOM"].Value.ToString() + Environment.NewLine + Environment.NewLine;
					WriteandFormatPara(doc.Content.Paragraphs(iPara).Range, strParagraph, 0, 0, "arial", 10, 0);
					iPara += 2;
				}
				SetProgress(1, isComplete: false);
			}
			wordApplication.Visible = true;
			SetProgress(1, isComplete: true);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void fillGrid()
	{
		VisitsCollection vscollectTemp = VisitsController.GetVisits(Main_Form.PatientId);
		VisitsCollection vscollect = new VisitsCollection();
		prescripPerVisitCollection = new PrescriptionPerVisitCollection();
		prescripPerVisitCollection = PrescriptionPerVisitController.GetPrescriptionAllVisit(Main_Form.PatientId);
		foreach (Visits TmpVisit in vscollectTemp)
		{
			TmpVisit.Prescription = PrescriptionPerVisitController.ConvertListWithMedToString(prescripPerVisitCollection, TmpVisit.VisitId);
			vscollect.Add(TmpVisit);
		}
		if (txtStartDate.Text == string.Empty)
		{
			txtStartDate.Text = vscollect.Min((Visits x) => x.VisitDt).ToString("dd/MM/yyyy");
			txtEndDate.Text = vscollect.Max((Visits x) => x.VisitDt).ToString("dd/MM/yyyy");
		}
		if (rdbAscending.Checked)
		{
			dgvVisits.DataSource = (from i in vscollect
				select new
				{
					i.VisitNo, i.VisitDt, i.Prescription, i.BP, i.WT, i.TEMPR, i.FASTING, i.POST_P, i.RANDOM, i.COMPLAINTS,
					i.INVESTIGAT
				} into i
				where i.VisitDt >= Convert.ToDateTime(txtStartDate.Text)
				where i.VisitDt <= Convert.ToDateTime(txtEndDate.Text)
				orderby i.VisitNo
				select i).ToArray();
		}
		else
		{
			dgvVisits.DataSource = (from i in vscollect
				select new
				{
					i.VisitNo, i.VisitDt, i.Prescription, i.BP, i.WT, i.TEMPR, i.FASTING, i.POST_P, i.RANDOM, i.COMPLAINTS,
					i.INVESTIGAT
				} into i
				where i.VisitDt >= Convert.ToDateTime(txtStartDate.Text)
				where i.VisitDt <= Convert.ToDateTime(txtEndDate.Text)
				orderby i.VisitNo descending
				select i).ToArray();
		}
		dgvVisits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
		dgvVisits.AutoResizeColumns();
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

	private void SetProgress(int SetValue, bool isComplete)
	{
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

	private void OpenFile(string path)
	{
		Type wordType = Type.GetTypeFromProgID("Word.Application");
		dynamic wordApplication = Activator.CreateInstance(wordType);
		object doc = wordApplication.Documents.Open(path);
		wordApplication.Visible = true;
	}

	private void generateTable()
	{
		try
		{
			bool saveChanges = true;
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			string path = string.Empty;
			path = Path.Combine(MiscController.GetMiscItem("CertificateTemplatePath").Value.ToString(), MiscController.GetMiscItem("OfficeCertificate").Value.ToString());
			string pathNew = path.Replace(".doc", "Report.doc");
			if (File.Exists(pathNew))
			{
				File.Delete(pathNew);
			}
			dynamic doc = wordApplication.Documents.Open(path);
			wordApplication.Visible = true;
			doc.Content.Paragraphs(1).Range.Text = "Patient Detailed Report" + Environment.NewLine;
			doc.Content.Paragraphs(1).Range.Font.Bold = 1;
			doc.Content.Paragraphs(1).Range.Font.Underline = 1;
			doc.Content.Paragraphs(1).Range.Font.Name = "arial";
			doc.Content.Paragraphs(1).Range.Font.Size = 10;
			doc.Content.Paragraphs(1).Range.ParagraphFormat.Alignment = 1;
			string Gender = string.Empty;
			Gender = ((!(patientDetails.Gender.Trim().ToUpper() == "M")) ? "Female" : "Male");
			doc.Content.Paragraphs(3).Range.Text = "Patient Name : " + patientDetails.First_Name.Trim() + " " + patientDetails.Last_Name.Trim() + Environment.NewLine + "Age : " + patientDetails.Age + "    Date of Birth : " + patientDetails.DoB.ToString("dd-MMM-yyyy") + "    Gender : " + Gender + Environment.NewLine + "Address : " + patientDetails.Address_1.Trim() + ", " + patientDetails.Address_2.Trim() + ", " + patientDetails.Address_3.Trim() + ", " + patientDetails.Address_4.Trim() + ", " + patientDetails.Address_5.Trim() + Environment.NewLine + Environment.NewLine;
			doc.Content.Paragraphs(3).Range.Text.Replace(",,", ",");
			doc.Content.Paragraphs(2).Range.Font.Bold = 0;
			doc.Content.Paragraphs(2).Range.Font.Underline = 0;
			doc.Content.Paragraphs(2).Range.Font.Name = "arial";
			doc.Content.Paragraphs(2).Range.Font.Size = 10;
			doc.Content.Paragraphs(3).Range.Font.Bold = 0;
			doc.Content.Paragraphs(3).Range.Font.Underline = 0;
			doc.Content.Paragraphs(3).Range.Font.Name = "arial";
			doc.Content.Paragraphs(3).Range.Font.Size = 10;
			doc.Content.Paragraphs(4).Range.Font.Bold = 0;
			doc.Content.Paragraphs(4).Range.Font.Underline = 0;
			doc.Content.Paragraphs(4).Range.Font.Name = "arial";
			doc.Content.Paragraphs(4).Range.Font.Size = 10;
			doc.Content.Paragraphs(5).Range.Font.Bold = 0;
			doc.Content.Paragraphs(5).Range.Font.Underline = 0;
			doc.Content.Paragraphs(5).Range.Font.Name = "arial";
			doc.Content.Paragraphs(5).Range.Font.Size = 10;
			dynamic firstTable = doc.Content.Tables.Add(doc.Content.Paragraphs(doc.Content.Paragraphs.Count).Range, dgvVisits.Rows.Count * 3 + 1, dgvVisits.Columns.Count - 2);
			firstTable.Borders.Enable = 1;
			int iRow = 0;
			int iColumn = 0;
			int iOneRecord = 1;
			foreach (dynamic row in firstTable.Rows)
			{
				iColumn = 0;
				foreach (dynamic cell in row.Cells)
				{
					if (cell.RowIndex == 1)
					{
						cell.Range.Text = dgvVisits.Columns[iColumn].HeaderText;
						cell.Range.Font.Bold = 1;
						cell.Range.Font.Underline = 0;
						cell.Range.Font.Name = "arial";
						cell.Range.Font.Size = 8;
						if (iRow == 0)
						{
							iRow = -1;
						}
					}
					else
					{
						cell.Range.Font.Bold = 0;
						cell.Range.Font.Underline = 0;
						cell.Range.Font.Name = "arial";
						cell.Range.Font.Size = 8;
						switch (iOneRecord)
						{
						case 1:
							if (dgvVisits.Columns[iColumn].HeaderText != "COMPLAINTS" && dgvVisits.Columns[iColumn].HeaderText != "INVESTIGAT")
							{
								cell.Range.Text = dgvVisits.Rows[iRow].Cells[iColumn].Value;
							}
							break;
						case 2:
							if (cell.ColumnIndex == 1)
							{
								cell.Range.Text = "Complaints: " + dgvVisits.Rows[iRow].Cells["COMPLAINTS"].Value;
							}
							else
							{
								row.Cells[1].Merge(cell);
							}
							break;
						case 3:
							if (cell.ColumnIndex == 1)
							{
								cell.Range.Text = "Investigations: " + dgvVisits.Rows[iRow].Cells["INVESTIGAT"].Value;
							}
							else
							{
								row.Cells[1].Merge(cell);
							}
							break;
						}
					}
					iColumn++;
				}
				if (iRow == -1)
				{
					iRow++;
					iOneRecord = 0;
				}
				if (iOneRecord == 3)
				{
					iOneRecord = 1;
					iRow++;
				}
				else
				{
					iOneRecord++;
				}
			}
			firstTable.AllowAutoFit();
			doc.SaveAs(pathNew);
			doc.Close(saveChanges);
			doc = null;
			wordApplication.Quit(saveChanges);
			wordApplication = null;
			OpenFile(pathNew);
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this.grpTotalVisits = new System.Windows.Forms.GroupBox();
		this.dgvVisits = new System.Windows.Forms.DataGridView();
		this.grpPatientInfo = new System.Windows.Forms.GroupBox();
		this.lblAge = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.label14 = new System.Windows.Forms.Label();
		this.label13 = new System.Windows.Forms.Label();
		this.lblAllergies2 = new System.Windows.Forms.Label();
		this.lblMainAddress = new System.Windows.Forms.Label();
		this.lblAllergies1 = new System.Windows.Forms.Label();
		this.lblDoB = new System.Windows.Forms.Label();
		this.lblPatientName = new System.Windows.Forms.Label();
		this.lblGender = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.txtEndDate = new System.Windows.Forms.TextBox();
		this.txtStartDate = new System.Windows.Forms.TextBox();
		this.lblEndDate = new System.Windows.Forms.Label();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.chkDiagnosis = new System.Windows.Forms.CheckBox();
		this.chkHistory = new System.Windows.Forms.CheckBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.pgStatus = new System.Windows.Forms.ProgressBar();
		this.rdbAscending = new System.Windows.Forms.RadioButton();
		this.rdbDescending = new System.Windows.Forms.RadioButton();
		this.grpTotalVisits.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvVisits).BeginInit();
		this.grpPatientInfo.SuspendLayout();
		base.SuspendLayout();
		this.grpTotalVisits.Controls.Add(this.dgvVisits);
		this.grpTotalVisits.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grpTotalVisits.ForeColor = System.Drawing.Color.Maroon;
		this.grpTotalVisits.Location = new System.Drawing.Point(2, 140);
		this.grpTotalVisits.Name = "grpTotalVisits";
		this.grpTotalVisits.Size = new System.Drawing.Size(1031, 248);
		this.grpTotalVisits.TabIndex = 9;
		this.grpTotalVisits.TabStop = false;
		this.grpTotalVisits.Text = "Total Visits";
		dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvVisits.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
		this.dgvVisits.Location = new System.Drawing.Point(10, 19);
		this.dgvVisits.MultiSelect = false;
		this.dgvVisits.Name = "dgvVisits";
		this.dgvVisits.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvVisits.RowsDefaultCellStyle = dataGridViewCellStyle2;
		this.dgvVisits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvVisits.Size = new System.Drawing.Size(1015, 223);
		this.dgvVisits.TabIndex = 0;
		this.grpPatientInfo.BackColor = System.Drawing.Color.White;
		this.grpPatientInfo.Controls.Add(this.lblAge);
		this.grpPatientInfo.Controls.Add(this.label15);
		this.grpPatientInfo.Controls.Add(this.label14);
		this.grpPatientInfo.Controls.Add(this.label13);
		this.grpPatientInfo.Controls.Add(this.lblAllergies2);
		this.grpPatientInfo.Controls.Add(this.lblMainAddress);
		this.grpPatientInfo.Controls.Add(this.lblAllergies1);
		this.grpPatientInfo.Controls.Add(this.lblDoB);
		this.grpPatientInfo.Controls.Add(this.lblPatientName);
		this.grpPatientInfo.Controls.Add(this.lblGender);
		this.grpPatientInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.grpPatientInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grpPatientInfo.ForeColor = System.Drawing.Color.Maroon;
		this.grpPatientInfo.Location = new System.Drawing.Point(6, 12);
		this.grpPatientInfo.Name = "grpPatientInfo";
		this.grpPatientInfo.Size = new System.Drawing.Size(252, 122);
		this.grpPatientInfo.TabIndex = 8;
		this.grpPatientInfo.TabStop = false;
		this.grpPatientInfo.Text = "Patient Details";
		this.lblAge.AutoSize = true;
		this.lblAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAge.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblAge.Location = new System.Drawing.Point(220, 65);
		this.lblAge.Name = "lblAge";
		this.lblAge.Size = new System.Drawing.Size(0, 16);
		this.lblAge.TabIndex = 36;
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label15.ForeColor = System.Drawing.Color.Blue;
		this.label15.Location = new System.Drawing.Point(106, 65);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(56, 16);
		this.label15.TabIndex = 34;
		this.label15.Text = "Gender:";
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label14.ForeColor = System.Drawing.Color.Blue;
		this.label14.Location = new System.Drawing.Point(183, 65);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(42, 16);
		this.label14.TabIndex = 33;
		this.label14.Text = "Age : ";
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label13.ForeColor = System.Drawing.Color.Blue;
		this.label13.Location = new System.Drawing.Point(1, 65);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(38, 16);
		this.label13.TabIndex = 32;
		this.label13.Text = "DoB:";
		this.lblAllergies2.AutoSize = true;
		this.lblAllergies2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAllergies2.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblAllergies2.Location = new System.Drawing.Point(3, 101);
		this.lblAllergies2.Name = "lblAllergies2";
		this.lblAllergies2.Size = new System.Drawing.Size(0, 16);
		this.lblAllergies2.TabIndex = 11;
		this.lblMainAddress.AutoSize = true;
		this.lblMainAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMainAddress.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblMainAddress.Location = new System.Drawing.Point(5, 38);
		this.lblMainAddress.Name = "lblMainAddress";
		this.lblMainAddress.Size = new System.Drawing.Size(59, 16);
		this.lblMainAddress.TabIndex = 9;
		this.lblMainAddress.Text = "Address";
		this.lblAllergies1.AutoSize = true;
		this.lblAllergies1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAllergies1.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblAllergies1.Location = new System.Drawing.Point(5, 82);
		this.lblAllergies1.Name = "lblAllergies1";
		this.lblAllergies1.Size = new System.Drawing.Size(0, 16);
		this.lblAllergies1.TabIndex = 8;
		this.lblDoB.AutoSize = true;
		this.lblDoB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDoB.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblDoB.Location = new System.Drawing.Point(36, 65);
		this.lblDoB.Name = "lblDoB";
		this.lblDoB.Size = new System.Drawing.Size(0, 16);
		this.lblDoB.TabIndex = 6;
		this.lblPatientName.AutoSize = true;
		this.lblPatientName.Font = new System.Drawing.Font("Verdana", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPatientName.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblPatientName.Location = new System.Drawing.Point(3, 13);
		this.lblPatientName.Name = "lblPatientName";
		this.lblPatientName.Size = new System.Drawing.Size(80, 25);
		this.lblPatientName.TabIndex = 2;
		this.lblPatientName.Text = "Name";
		this.lblGender.AutoSize = true;
		this.lblGender.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblGender.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblGender.Location = new System.Drawing.Point(160, 65);
		this.lblGender.Name = "lblGender";
		this.lblGender.Size = new System.Drawing.Size(0, 16);
		this.lblGender.TabIndex = 35;
		this.btnCancel.Location = new System.Drawing.Point(591, 80);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(132, 36);
		this.btnCancel.TabIndex = 10;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnGenerateReport.Location = new System.Drawing.Point(591, 15);
		this.btnGenerateReport.Name = "btnGenerateReport";
		this.btnGenerateReport.Size = new System.Drawing.Size(129, 39);
		this.btnGenerateReport.TabIndex = 11;
		this.btnGenerateReport.Text = "Generate Report";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.btnGenerateReport.Click += new System.EventHandler(btnGenerateReport_Click);
		this.txtEndDate.Location = new System.Drawing.Point(338, 36);
		this.txtEndDate.Name = "txtEndDate";
		this.txtEndDate.Size = new System.Drawing.Size(100, 20);
		this.txtEndDate.TabIndex = 15;
		this.txtStartDate.Location = new System.Drawing.Point(338, 12);
		this.txtStartDate.Name = "txtStartDate";
		this.txtStartDate.Size = new System.Drawing.Size(100, 20);
		this.txtStartDate.TabIndex = 14;
		this.lblEndDate.AutoSize = true;
		this.lblEndDate.Location = new System.Drawing.Point(273, 41);
		this.lblEndDate.Name = "lblEndDate";
		this.lblEndDate.Size = new System.Drawing.Size(52, 13);
		this.lblEndDate.TabIndex = 13;
		this.lblEndDate.Text = "End Date";
		this.lblStartDate.AutoSize = true;
		this.lblStartDate.Location = new System.Drawing.Point(273, 15);
		this.lblStartDate.Name = "lblStartDate";
		this.lblStartDate.Size = new System.Drawing.Size(55, 13);
		this.lblStartDate.TabIndex = 12;
		this.lblStartDate.Text = "Start Date";
		this.chkDiagnosis.AutoSize = true;
		this.chkDiagnosis.Location = new System.Drawing.Point(276, 77);
		this.chkDiagnosis.Name = "chkDiagnosis";
		this.chkDiagnosis.Size = new System.Drawing.Size(102, 17);
		this.chkDiagnosis.TabIndex = 16;
		this.chkDiagnosis.Text = "Show Diagnosis";
		this.chkDiagnosis.UseVisualStyleBackColor = true;
		this.chkHistory.AutoSize = true;
		this.chkHistory.Location = new System.Drawing.Point(276, 100);
		this.chkHistory.Name = "chkHistory";
		this.chkHistory.Size = new System.Drawing.Size(88, 17);
		this.chkHistory.TabIndex = 17;
		this.chkHistory.Text = "Show History";
		this.chkHistory.UseVisualStyleBackColor = true;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Location = new System.Drawing.Point(226, 415);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(0, 13);
		this.lblStatus.TabIndex = 30;
		this.pgStatus.Location = new System.Drawing.Point(13, 410);
		this.pgStatus.Name = "pgStatus";
		this.pgStatus.Size = new System.Drawing.Size(207, 23);
		this.pgStatus.TabIndex = 29;
		this.rdbAscending.AutoSize = true;
		this.rdbAscending.Checked = true;
		this.rdbAscending.Location = new System.Drawing.Point(426, 74);
		this.rdbAscending.Name = "rdbAscending";
		this.rdbAscending.Size = new System.Drawing.Size(75, 17);
		this.rdbAscending.TabIndex = 31;
		this.rdbAscending.TabStop = true;
		this.rdbAscending.Text = "Ascending";
		this.rdbAscending.UseVisualStyleBackColor = true;
		this.rdbDescending.AutoSize = true;
		this.rdbDescending.Location = new System.Drawing.Point(426, 100);
		this.rdbDescending.Name = "rdbDescending";
		this.rdbDescending.Size = new System.Drawing.Size(82, 17);
		this.rdbDescending.TabIndex = 32;
		this.rdbDescending.Text = "Descending";
		this.rdbDescending.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1083, 452);
		base.ControlBox = false;
		base.Controls.Add(this.rdbDescending);
		base.Controls.Add(this.rdbAscending);
		base.Controls.Add(this.lblStatus);
		base.Controls.Add(this.pgStatus);
		base.Controls.Add(this.chkHistory);
		base.Controls.Add(this.chkDiagnosis);
		base.Controls.Add(this.txtEndDate);
		base.Controls.Add(this.txtStartDate);
		base.Controls.Add(this.lblEndDate);
		base.Controls.Add(this.lblStartDate);
		base.Controls.Add(this.btnGenerateReport);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.grpTotalVisits);
		base.Controls.Add(this.grpPatientInfo);
		base.Name = "frmPatDetailedReport";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Patient Detailed Report";
		this.grpTotalVisits.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvVisits).EndInit();
		this.grpPatientInfo.ResumeLayout(false);
		this.grpPatientInfo.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
