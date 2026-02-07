using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.Reports;

public class frmPatientBill : Form
{
	private IContainer components = null;

	private Label lblBillAmount;

	private Label lblFrom;

	private Label lblTo;

	private GroupBox groupBox2;

	private TextBox txtBillAmount;

	private TextBox txtSoWoDo;

	private TextBox txtDate;

	private TextBox txtName;

	private Label label3;

	private TextBox txtFrom;

	private Label lblName;

	private GroupBox groupBox1;

	private DataGridView dgvVisitCharges;

	private Label lblDate;

	private TextBox txtTo;

	private TextBox txtRemarks;

	private Label lblOtherRemarks;

	private TextBox txtDisease;

	private Label lblDisease;

	private Button btnPrint;

	private Button btnCancel;

	private GroupBox groupBox3;

	private TextBox txtPrevRemarks;

	private Label label1;

	private TextBox txtPrevDisease;

	private Label label2;

	private Button btnPrevPrint;

	private Button btnPrevCancel;

	private Label label4;

	private TextBox txtPrevTo;

	private Label label5;

	private Label label6;

	private Label label7;

	private TextBox txtPrevBillAmount;

	private TextBox txtPrevSoWoDo;

	private TextBox txtPrevDate;

	private TextBox txtPrevName;

	private Label label8;

	private TextBox txtPrevFrom;

	private Label label9;

	private Button btnReset;

	private Label label10;

	private TextBox txtPrevBillNo;

	private Label label11;

	private TextBox txtBillNo;

	private Button btnEdit;

	public frmPatientBill()
	{
		InitializeComponent();
	}

	private void frmPatientBill_Load(object sender, EventArgs e)
	{
		Filldetails();
	}

	private void Filldetails()
	{
		try
		{
			if (Main_Form.PatientId > 0)
			{
				Patient patientDetails = new Patient();
				patientDetails = PatientController.GetPatient(Main_Form.PatientId);
				VisitsCollection vscollect = VisitsController.GetVisits(Main_Form.PatientId);
				PatientBill LastBillDetails = new PatientBill();
				LastBillDetails = PatientBillController.GetLastPatientBill(Main_Form.PatientId);
				txtBillNo.Text = Convert.ToString(PatientBillController.GetLastBillNo() + 1);
				DateTime LastBillVisitDate;
				if (LastBillDetails != null)
				{
					LastBillVisitDate = LastBillDetails.BillTo;
				}
				else
				{
					LastBillVisitDate = Convert.ToDateTime("01/01/1900");
				}
				dgvVisitCharges.DataSource = (from i in vscollect
					select new { i.PatId, i.VisitId, i.VisitDt, i.MED_Prc, i.SUG_Prc, i.PAT_Prc, i.CONSUL_Prc } into i
					where i.VisitDt > LastBillVisitDate
					orderby i.VisitId
					select i).ToArray();
				dgvVisitCharges.Columns["PatId"].Visible = false;
				dgvVisitCharges.Columns["VisitId"].Visible = false;
				string Salutation = string.Empty;
				decimal CurrentAge = Convert.ToDecimal(Helpers.CalculateAge(patientDetails.DoB, DateTime.Now));
				if (patientDetails.Gender == "M")
				{
					Salutation = ((!(CurrentAge < 10m)) ? "Mr." : "Master");
				}
				else if (patientDetails.Gender == "F")
				{
					Salutation = ((!(CurrentAge < 10m)) ? "Ms." : "Baby");
				}
				txtName.Text = Salutation + " " + patientDetails.First_Name.Trim() + " " + patientDetails.Last_Name.Trim();
				txtDate.Text = DateTime.Now.ToShortDateString();
				txtFrom.Text = Convert.ToDateTime(dgvVisitCharges.Rows[0].Cells[2].Value.ToString()).ToShortDateString();
				txtTo.Text = Convert.ToDateTime(dgvVisitCharges.Rows[0].Cells[2].Value.ToString()).ToShortDateString();
				int Amount = 0;
				for (int iCount = 0; iCount < dgvVisitCharges.Rows.Count && Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[1].Value) <= Convert.ToInt32(dgvVisitCharges.SelectedRows[0].Cells[1].Value); iCount++)
				{
					Amount += Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[3].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[4].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[5].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[6].Value);
				}
				txtBillAmount.Text = Amount.ToString();
				if (LastBillDetails != null)
				{
					Salutation = string.Empty;
					if (patientDetails.Gender == "M")
					{
						Salutation = ((!(CurrentAge < 10m)) ? "Mr." : "Master");
					}
					else if (patientDetails.Gender == "F")
					{
						Salutation = ((!(CurrentAge < 10m)) ? "Ms." : "Baby");
					}
					txtPrevBillNo.Text = LastBillDetails.BillNo.ToString();
					txtPrevName.Text = Salutation + " " + patientDetails.First_Name.Trim() + " " + patientDetails.Last_Name.Trim();
					txtPrevDate.Text = LastBillDetails.BillDate.ToShortDateString();
					txtPrevFrom.Text = LastBillDetails.BillFrom.ToShortDateString();
					txtPrevTo.Text = LastBillDetails.BillTo.ToShortDateString();
					txtPrevBillAmount.Text = LastBillDetails.BillAmount.ToString();
					txtPrevDisease.Text = LastBillDetails.Disease;
					txtPrevRemarks.Text = LastBillDetails.Remarks;
					txtPrevSoWoDo.Text = LastBillDetails.So_Wo_Do;
					txtDisease.Text = LastBillDetails.Disease;
					txtRemarks.Text = LastBillDetails.Remarks;
					txtSoWoDo.Text = LastBillDetails.So_Wo_Do;
				}
			}
			else
			{
				MessageBox.Show("Please select the search criteria. No patient selected.", Helpers.Caption, MessageBoxButtons.OK);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvVisitCharges_RowEnter(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			txtTo.Text = Convert.ToDateTime(dgvVisitCharges.Rows[e.RowIndex].Cells[2].Value.ToString()).ToShortDateString();
			int Amount = 0;
			for (int iCount = 0; iCount < dgvVisitCharges.Rows.Count && Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[1].Value) <= Convert.ToInt32(dgvVisitCharges.Rows[e.RowIndex].Cells[1].Value); iCount++)
			{
				Amount += Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[3].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[4].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[5].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[6].Value);
			}
			txtBillAmount.Text = Amount.ToString();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnPrevCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		try
		{
			Patient patientDetails = new Patient();
			patientDetails = PatientController.GetPatient(Main_Form.PatientId);
			string Salutation = string.Empty;
			Salutation = ((patientDetails.Gender == "M") ? ((patientDetails.Age >= 10) ? "Mr." : "Master") : ((patientDetails.Age >= 10) ? "Ms." : "Baby"));
			txtName.Text = Salutation + " " + patientDetails.First_Name.Trim() + " " + patientDetails.Last_Name.Trim();
			txtDate.Text = DateTime.Now.ToShortDateString();
			txtFrom.Text = Convert.ToDateTime(dgvVisitCharges.Rows[0].Cells[2].Value.ToString()).ToShortDateString();
			txtTo.Text = Convert.ToDateTime(dgvVisitCharges.Rows[0].Cells[2].Value.ToString()).ToShortDateString();
			int Amount = 0;
			for (int iCount = 0; iCount < dgvVisitCharges.Rows.Count && Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[1].Value) <= Convert.ToInt32(dgvVisitCharges.SelectedRows[0].Cells[1].Value); iCount++)
			{
				Amount += Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[3].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[4].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[5].Value) + Convert.ToInt32(dgvVisitCharges.Rows[iCount].Cells[6].Value);
			}
			txtBillAmount.Text = Amount.ToString();
			txtDisease.Text = string.Empty;
			txtRemarks.Text = string.Empty;
			txtSoWoDo.Text = string.Empty;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Helpers.ValidateDate(txtTo.Text))
			{
				MessageBox.Show("To date mentioned in the 'Bill Details' Section is not valid. Please correct it and then click 'Print' again!", Helpers.Caption, MessageBoxButtons.OK);
				txtTo.Focus();
				return;
			}
			if (!Helpers.ValidateDate(txtFrom.Text))
			{
				MessageBox.Show("From date mentioned in the 'Bill Details' Section is not valid. Please correct it and then click 'Print' again!", Helpers.Caption, MessageBoxButtons.OK);
				txtFrom.Focus();
				return;
			}
			if (!Helpers.ValidateDate(txtDate.Text))
			{
				MessageBox.Show("Date mentioned in the 'Bill Details' Section is not valid. Please correct it and then click 'Print' again!", Helpers.Caption, MessageBoxButtons.OK);
				txtDate.Focus();
				return;
			}
			bool saveChanges = true;
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			string path = string.Empty;
			path = Path.Combine(MiscController.GetMiscItem("BillTemplatePath").Value.ToString(), MiscController.GetMiscItem("BillDocumentName").Value.ToString());
			string pathNew = path.Replace(".doc", "New.doc");
			if (File.Exists(pathNew))
			{
				File.Delete(pathNew);
			}
			dynamic doc = wordApplication.Documents.Open(path);
			int iTotalCount = doc.Content.Paragraphs.Count;
			for (int iCount = 1; iCount <= iTotalCount; iCount++)
			{
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Name", txtName.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@SWDName", txtSoWoDo.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillNo", txtBillNo.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillAmount", txtBillAmount.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Disease", txtDisease.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillFrom", txtFrom.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillTo", txtTo.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillDate", txtDate.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Remarks", txtRemarks.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@AmountInWords", ConvertInWords(Convert.ToInt32(txtBillAmount.Text)));
			}
			doc.SaveAs(pathNew);
			doc.Close(saveChanges);
			doc = null;
			wordApplication.Quit(saveChanges);
			wordApplication = null;
			PatientBillController.Insert(Main_Form.PatientId, Convert.ToInt32(txtBillNo.Text), Convert.ToDateTime(txtDate.Text), Convert.ToDateTime(txtFrom.Text), Convert.ToDateTime(txtTo.Text), Convert.ToInt32(txtBillAmount.Text), txtSoWoDo.Text.Trim(), txtDisease.Text, txtRemarks.Text, Duplicate: false);
			OpenFile(pathNew);
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private string ConvertInWords(int number)
	{
		string words = string.Empty;
		try
		{
			if (number == 0)
			{
				return "zero";
			}
			if (number / 1000000 > 0)
			{
				words = words + ConvertInWords(number / 1000000) + " million ";
				number %= 1000000;
			}
			if (number / 1000 > 0)
			{
				words = words + ConvertInWords(number / 1000) + " thousand ";
				number %= 1000;
			}
			if (number / 100 > 0)
			{
				words = words + ConvertInWords(number / 100) + " hundred ";
				number %= 100;
			}
			if (number > 0)
			{
				if (words != "")
				{
					words += "and ";
				}
				string[] unitsMap = new string[20]
				{
					"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
					"ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"
				};
				string[] tensMap = new string[10] { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
				if (number < 20)
				{
					words += unitsMap[number];
				}
				else
				{
					words += tensMap[number / 10];
					if (number % 10 > 0)
					{
						words = words + "-" + unitsMap[number % 10];
					}
				}
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
		return words;
	}

	private void OpenFile(string path)
	{
		Type wordType = Type.GetTypeFromProgID("Word.Application");
		dynamic wordApplication = Activator.CreateInstance(wordType);
		object doc = wordApplication.Documents.Open(path);
		wordApplication.Visible = true;
	}

	private void btnPrevPrint_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Helpers.ValidateDate(txtPrevTo.Text))
			{
				MessageBox.Show("To date mentioned in the Previous Bill Section is not valid. Please correct it and then click 'Print Duplicate Bill' again!", Helpers.Caption, MessageBoxButtons.OK);
				txtPrevTo.Focus();
				return;
			}
			if (!Helpers.ValidateDate(txtPrevFrom.Text))
			{
				MessageBox.Show("From date mentioned in the Previous Bill Section is not valid. Please correct it and then click 'Print Duplicate Bill' again!", Helpers.Caption, MessageBoxButtons.OK);
				txtPrevFrom.Focus();
				return;
			}
			if (!Helpers.ValidateDate(txtPrevDate.Text))
			{
				MessageBox.Show("Date mentioned in the Previous Bill Section is not valid. Please correct it and then click 'Print Duplicate Bill' again!", Helpers.Caption, MessageBoxButtons.OK);
				txtPrevDate.Focus();
				return;
			}
			PatientBillController.Insert(Main_Form.PatientId, Convert.ToInt32(txtPrevBillNo.Text), Convert.ToDateTime(txtPrevDate.Text), Convert.ToDateTime(txtPrevFrom.Text), Convert.ToDateTime(txtPrevTo.Text), Convert.ToInt32(txtPrevBillAmount.Text), txtPrevSoWoDo.Text, txtPrevDisease.Text, txtPrevRemarks.Text, Duplicate: true);
			bool saveChanges = true;
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			string path = string.Empty;
			path = Path.Combine(MiscController.GetMiscItem("BillTemplatePath").Value.ToString(), MiscController.GetMiscItem("BillDocumentName").Value.ToString());
			string pathNew = path.Replace(".doc", "New.doc");
			if (File.Exists(pathNew))
			{
				File.Delete(pathNew);
			}
			dynamic doc = wordApplication.Documents.Open(path);
			int iTotalCount = doc.Content.Paragraphs.Count;
			for (int iCount = 1; iCount <= iTotalCount; iCount++)
			{
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Name", txtPrevName.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@SWDName", txtPrevSoWoDo.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillNo", txtPrevBillNo.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillAmount", txtPrevBillAmount.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Disease", txtPrevDisease.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillFrom", txtPrevFrom.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillTo", txtPrevTo.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@BillDate", txtPrevDate.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Remarks", txtPrevRemarks.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@AmountInWords", ConvertInWords(Convert.ToInt32(txtPrevBillAmount.Text)));
			}
			doc.SaveAs(pathNew);
			doc.Close(saveChanges);
			doc = null;
			wordApplication.Quit(saveChanges);
			wordApplication = null;
			if (MessageBox.Show("Patient Duplicate Bill has been created successfully and is available at " + pathNew + ". Would you like to open the file?", Helpers.Caption, MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				OpenFile(pathNew);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnEdit_Click(object sender, EventArgs e)
	{
		txtPrevName.BackColor = Color.White;
		txtPrevName.ReadOnly = false;
		txtPrevSoWoDo.BackColor = Color.White;
		txtPrevSoWoDo.ReadOnly = false;
		txtPrevDisease.BackColor = Color.White;
		txtPrevDisease.ReadOnly = false;
		txtPrevFrom.BackColor = Color.White;
		txtPrevFrom.ReadOnly = false;
		txtPrevTo.BackColor = Color.White;
		txtPrevTo.ReadOnly = false;
		txtPrevDate.BackColor = Color.White;
		txtPrevDate.ReadOnly = false;
		txtPrevRemarks.BackColor = Color.White;
		txtPrevRemarks.ReadOnly = false;
		txtPrevBillAmount.BackColor = Color.White;
		txtPrevBillAmount.ReadOnly = false;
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
		this.lblBillAmount = new System.Windows.Forms.Label();
		this.lblFrom = new System.Windows.Forms.Label();
		this.lblTo = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.label11 = new System.Windows.Forms.Label();
		this.txtBillNo = new System.Windows.Forms.TextBox();
		this.btnReset = new System.Windows.Forms.Button();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.lblOtherRemarks = new System.Windows.Forms.Label();
		this.txtDisease = new System.Windows.Forms.TextBox();
		this.lblDisease = new System.Windows.Forms.Label();
		this.btnPrint = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.lblDate = new System.Windows.Forms.Label();
		this.txtTo = new System.Windows.Forms.TextBox();
		this.txtBillAmount = new System.Windows.Forms.TextBox();
		this.txtSoWoDo = new System.Windows.Forms.TextBox();
		this.txtDate = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.txtFrom = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.dgvVisitCharges = new System.Windows.Forms.DataGridView();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.label10 = new System.Windows.Forms.Label();
		this.txtPrevBillNo = new System.Windows.Forms.TextBox();
		this.txtPrevRemarks = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.txtPrevDisease = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.btnPrevPrint = new System.Windows.Forms.Button();
		this.btnPrevCancel = new System.Windows.Forms.Button();
		this.label4 = new System.Windows.Forms.Label();
		this.txtPrevTo = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.txtPrevBillAmount = new System.Windows.Forms.TextBox();
		this.txtPrevSoWoDo = new System.Windows.Forms.TextBox();
		this.txtPrevDate = new System.Windows.Forms.TextBox();
		this.txtPrevName = new System.Windows.Forms.TextBox();
		this.label8 = new System.Windows.Forms.Label();
		this.txtPrevFrom = new System.Windows.Forms.TextBox();
		this.label9 = new System.Windows.Forms.Label();
		this.btnEdit = new System.Windows.Forms.Button();
		this.groupBox2.SuspendLayout();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvVisitCharges).BeginInit();
		this.groupBox3.SuspendLayout();
		base.SuspendLayout();
		this.lblBillAmount.AutoSize = true;
		this.lblBillAmount.Location = new System.Drawing.Point(4, 151);
		this.lblBillAmount.Name = "lblBillAmount";
		this.lblBillAmount.Size = new System.Drawing.Size(59, 13);
		this.lblBillAmount.TabIndex = 30;
		this.lblBillAmount.Text = "Bill Amount";
		this.lblFrom.AutoSize = true;
		this.lblFrom.Location = new System.Drawing.Point(4, 125);
		this.lblFrom.Name = "lblFrom";
		this.lblFrom.Size = new System.Drawing.Size(30, 13);
		this.lblFrom.TabIndex = 29;
		this.lblFrom.Text = "From";
		this.lblTo.AutoSize = true;
		this.lblTo.Location = new System.Drawing.Point(194, 125);
		this.lblTo.Name = "lblTo";
		this.lblTo.Size = new System.Drawing.Size(20, 13);
		this.lblTo.TabIndex = 27;
		this.lblTo.Text = "To";
		this.groupBox2.Controls.Add(this.label11);
		this.groupBox2.Controls.Add(this.txtBillNo);
		this.groupBox2.Controls.Add(this.btnReset);
		this.groupBox2.Controls.Add(this.txtRemarks);
		this.groupBox2.Controls.Add(this.lblOtherRemarks);
		this.groupBox2.Controls.Add(this.txtDisease);
		this.groupBox2.Controls.Add(this.lblDisease);
		this.groupBox2.Controls.Add(this.btnPrint);
		this.groupBox2.Controls.Add(this.btnCancel);
		this.groupBox2.Controls.Add(this.lblDate);
		this.groupBox2.Controls.Add(this.txtTo);
		this.groupBox2.Controls.Add(this.lblBillAmount);
		this.groupBox2.Controls.Add(this.lblFrom);
		this.groupBox2.Controls.Add(this.lblTo);
		this.groupBox2.Controls.Add(this.txtBillAmount);
		this.groupBox2.Controls.Add(this.txtSoWoDo);
		this.groupBox2.Controls.Add(this.txtDate);
		this.groupBox2.Controls.Add(this.txtName);
		this.groupBox2.Controls.Add(this.label3);
		this.groupBox2.Controls.Add(this.txtFrom);
		this.groupBox2.Controls.Add(this.lblName);
		this.groupBox2.Location = new System.Drawing.Point(600, 6);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(328, 258);
		this.groupBox2.TabIndex = 6;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Bill Details";
		this.label11.AutoSize = true;
		this.label11.Location = new System.Drawing.Point(4, 19);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(40, 13);
		this.label11.TabIndex = 40;
		this.label11.Text = "Bill No.";
		this.txtBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtBillNo.Location = new System.Drawing.Point(91, 15);
		this.txtBillNo.Name = "txtBillNo";
		this.txtBillNo.Size = new System.Drawing.Size(94, 20);
		this.txtBillNo.TabIndex = 39;
		this.btnReset.Location = new System.Drawing.Point(132, 226);
		this.btnReset.Name = "btnReset";
		this.btnReset.Size = new System.Drawing.Size(87, 23);
		this.btnReset.TabIndex = 11;
		this.btnReset.Text = "&Reset";
		this.btnReset.UseVisualStyleBackColor = true;
		this.btnReset.Click += new System.EventHandler(btnReset_Click);
		this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtRemarks.Location = new System.Drawing.Point(91, 174);
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		this.txtRemarks.Size = new System.Drawing.Size(232, 47);
		this.txtRemarks.TabIndex = 9;
		this.lblOtherRemarks.AutoSize = true;
		this.lblOtherRemarks.Location = new System.Drawing.Point(4, 174);
		this.lblOtherRemarks.Name = "lblOtherRemarks";
		this.lblOtherRemarks.Size = new System.Drawing.Size(49, 13);
		this.lblOtherRemarks.TabIndex = 38;
		this.lblOtherRemarks.Text = "Remarks";
		this.txtDisease.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtDisease.Location = new System.Drawing.Point(91, 94);
		this.txtDisease.Name = "txtDisease";
		this.txtDisease.Size = new System.Drawing.Size(231, 20);
		this.txtDisease.TabIndex = 4;
		this.lblDisease.AutoSize = true;
		this.lblDisease.Location = new System.Drawing.Point(4, 98);
		this.lblDisease.Name = "lblDisease";
		this.lblDisease.Size = new System.Drawing.Size(45, 13);
		this.lblDisease.TabIndex = 36;
		this.lblDisease.Text = "Disease";
		this.btnPrint.Location = new System.Drawing.Point(26, 226);
		this.btnPrint.Name = "btnPrint";
		this.btnPrint.Size = new System.Drawing.Size(87, 23);
		this.btnPrint.TabIndex = 10;
		this.btnPrint.Text = "&Print";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.btnPrint.Click += new System.EventHandler(btnPrint_Click);
		this.btnCancel.Location = new System.Drawing.Point(236, 226);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(87, 23);
		this.btnCancel.TabIndex = 12;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.lblDate.AutoSize = true;
		this.lblDate.Location = new System.Drawing.Point(194, 151);
		this.lblDate.Name = "lblDate";
		this.lblDate.Size = new System.Drawing.Size(30, 13);
		this.lblDate.TabIndex = 32;
		this.lblDate.Text = "Date";
		this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtTo.Location = new System.Drawing.Point(228, 121);
		this.txtTo.Name = "txtTo";
		this.txtTo.Size = new System.Drawing.Size(94, 20);
		this.txtTo.TabIndex = 6;
		this.txtBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtBillAmount.Location = new System.Drawing.Point(91, 147);
		this.txtBillAmount.Name = "txtBillAmount";
		this.txtBillAmount.Size = new System.Drawing.Size(94, 20);
		this.txtBillAmount.TabIndex = 7;
		this.txtSoWoDo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtSoWoDo.Location = new System.Drawing.Point(91, 68);
		this.txtSoWoDo.Name = "txtSoWoDo";
		this.txtSoWoDo.Size = new System.Drawing.Size(231, 20);
		this.txtSoWoDo.TabIndex = 3;
		this.txtDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtDate.Location = new System.Drawing.Point(229, 147);
		this.txtDate.Name = "txtDate";
		this.txtDate.Size = new System.Drawing.Size(94, 20);
		this.txtDate.TabIndex = 8;
		this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtName.Location = new System.Drawing.Point(91, 42);
		this.txtName.Name = "txtName";
		this.txtName.Size = new System.Drawing.Size(231, 20);
		this.txtName.TabIndex = 2;
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(4, 72);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(78, 13);
		this.label3.TabIndex = 14;
		this.label3.Text = "S/o_W/o_D/o";
		this.txtFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtFrom.Location = new System.Drawing.Point(91, 121);
		this.txtFrom.Name = "txtFrom";
		this.txtFrom.Size = new System.Drawing.Size(94, 20);
		this.txtFrom.TabIndex = 5;
		this.lblName.AutoSize = true;
		this.lblName.Location = new System.Drawing.Point(4, 46);
		this.lblName.Name = "lblName";
		this.lblName.Size = new System.Drawing.Size(35, 13);
		this.lblName.TabIndex = 12;
		this.lblName.Text = "Name";
		this.groupBox1.Controls.Add(this.dgvVisitCharges);
		this.groupBox1.Location = new System.Drawing.Point(4, 5);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(590, 259);
		this.groupBox1.TabIndex = 5;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Visit Charges";
		this.dgvVisitCharges.AllowUserToAddRows = false;
		this.dgvVisitCharges.AllowUserToDeleteRows = false;
		this.dgvVisitCharges.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvVisitCharges.Location = new System.Drawing.Point(8, 16);
		this.dgvVisitCharges.MultiSelect = false;
		this.dgvVisitCharges.Name = "dgvVisitCharges";
		this.dgvVisitCharges.ReadOnly = true;
		this.dgvVisitCharges.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvVisitCharges.ShowEditingIcon = false;
		this.dgvVisitCharges.Size = new System.Drawing.Size(575, 214);
		this.dgvVisitCharges.StandardTab = true;
		this.dgvVisitCharges.TabIndex = 1;
		this.dgvVisitCharges.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgvVisitCharges_RowEnter);
		this.groupBox3.Controls.Add(this.btnEdit);
		this.groupBox3.Controls.Add(this.label10);
		this.groupBox3.Controls.Add(this.txtPrevBillNo);
		this.groupBox3.Controls.Add(this.txtPrevRemarks);
		this.groupBox3.Controls.Add(this.label1);
		this.groupBox3.Controls.Add(this.txtPrevDisease);
		this.groupBox3.Controls.Add(this.label2);
		this.groupBox3.Controls.Add(this.btnPrevPrint);
		this.groupBox3.Controls.Add(this.btnPrevCancel);
		this.groupBox3.Controls.Add(this.label4);
		this.groupBox3.Controls.Add(this.txtPrevTo);
		this.groupBox3.Controls.Add(this.label5);
		this.groupBox3.Controls.Add(this.label6);
		this.groupBox3.Controls.Add(this.label7);
		this.groupBox3.Controls.Add(this.txtPrevBillAmount);
		this.groupBox3.Controls.Add(this.txtPrevSoWoDo);
		this.groupBox3.Controls.Add(this.txtPrevDate);
		this.groupBox3.Controls.Add(this.txtPrevName);
		this.groupBox3.Controls.Add(this.label8);
		this.groupBox3.Controls.Add(this.txtPrevFrom);
		this.groupBox3.Controls.Add(this.label9);
		this.groupBox3.Location = new System.Drawing.Point(6, 266);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(926, 99);
		this.groupBox3.TabIndex = 40;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Previous Bill Details";
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(765, 49);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(40, 13);
		this.label10.TabIndex = 40;
		this.label10.Text = "Bill No.";
		this.txtPrevBillNo.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevBillNo.Location = new System.Drawing.Point(830, 45);
		this.txtPrevBillNo.Name = "txtPrevBillNo";
		this.txtPrevBillNo.ReadOnly = true;
		this.txtPrevBillNo.Size = new System.Drawing.Size(90, 20);
		this.txtPrevBillNo.TabIndex = 39;
		this.txtPrevRemarks.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevRemarks.Location = new System.Drawing.Point(364, 48);
		this.txtPrevRemarks.Multiline = true;
		this.txtPrevRemarks.Name = "txtPrevRemarks";
		this.txtPrevRemarks.ReadOnly = true;
		this.txtPrevRemarks.Size = new System.Drawing.Size(252, 47);
		this.txtPrevRemarks.TabIndex = 20;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(310, 51);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(49, 13);
		this.label1.TabIndex = 38;
		this.label1.Text = "Remarks";
		this.txtPrevDisease.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevDisease.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevDisease.Location = new System.Drawing.Point(84, 75);
		this.txtPrevDisease.Name = "txtPrevDisease";
		this.txtPrevDisease.ReadOnly = true;
		this.txtPrevDisease.Size = new System.Drawing.Size(215, 20);
		this.txtPrevDisease.TabIndex = 19;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(4, 76);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(45, 13);
		this.label2.TabIndex = 36;
		this.label2.Text = "Disease";
		this.btnPrevPrint.Location = new System.Drawing.Point(625, 69);
		this.btnPrevPrint.Name = "btnPrevPrint";
		this.btnPrevPrint.Size = new System.Drawing.Size(129, 23);
		this.btnPrevPrint.TabIndex = 21;
		this.btnPrevPrint.Text = "Print &Duplicate Bill";
		this.btnPrevPrint.UseVisualStyleBackColor = true;
		this.btnPrevPrint.Click += new System.EventHandler(btnPrevPrint_Click);
		this.btnPrevCancel.Location = new System.Drawing.Point(840, 69);
		this.btnPrevCancel.Name = "btnPrevCancel";
		this.btnPrevCancel.Size = new System.Drawing.Size(81, 23);
		this.btnPrevCancel.TabIndex = 22;
		this.btnPrevCancel.Text = "&Cancel";
		this.btnPrevCancel.UseVisualStyleBackColor = true;
		this.btnPrevCancel.Click += new System.EventHandler(btnPrevCancel_Click);
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(621, 25);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(30, 13);
		this.label4.TabIndex = 32;
		this.label4.Text = "Date";
		this.txtPrevTo.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevTo.Location = new System.Drawing.Point(525, 21);
		this.txtPrevTo.Name = "txtPrevTo";
		this.txtPrevTo.ReadOnly = true;
		this.txtPrevTo.Size = new System.Drawing.Size(90, 20);
		this.txtPrevTo.TabIndex = 15;
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(765, 25);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(59, 13);
		this.label5.TabIndex = 30;
		this.label5.Text = "Bill Amount";
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(310, 25);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(30, 13);
		this.label6.TabIndex = 29;
		this.label6.Text = "From";
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(489, 25);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(20, 13);
		this.label7.TabIndex = 27;
		this.label7.Text = "To";
		this.txtPrevBillAmount.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevBillAmount.Location = new System.Drawing.Point(830, 21);
		this.txtPrevBillAmount.Name = "txtPrevBillAmount";
		this.txtPrevBillAmount.ReadOnly = true;
		this.txtPrevBillAmount.Size = new System.Drawing.Size(90, 20);
		this.txtPrevBillAmount.TabIndex = 17;
		this.txtPrevSoWoDo.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevSoWoDo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevSoWoDo.Location = new System.Drawing.Point(84, 48);
		this.txtPrevSoWoDo.Name = "txtPrevSoWoDo";
		this.txtPrevSoWoDo.ReadOnly = true;
		this.txtPrevSoWoDo.Size = new System.Drawing.Size(215, 20);
		this.txtPrevSoWoDo.TabIndex = 18;
		this.txtPrevDate.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevDate.Location = new System.Drawing.Point(657, 21);
		this.txtPrevDate.Name = "txtPrevDate";
		this.txtPrevDate.ReadOnly = true;
		this.txtPrevDate.Size = new System.Drawing.Size(90, 20);
		this.txtPrevDate.TabIndex = 16;
		this.txtPrevName.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevName.Location = new System.Drawing.Point(84, 21);
		this.txtPrevName.Name = "txtPrevName";
		this.txtPrevName.ReadOnly = true;
		this.txtPrevName.Size = new System.Drawing.Size(215, 20);
		this.txtPrevName.TabIndex = 13;
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(4, 50);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(78, 13);
		this.label8.TabIndex = 14;
		this.label8.Text = "S/o_W/o_D/o";
		this.txtPrevFrom.BackColor = System.Drawing.SystemColors.ControlLight;
		this.txtPrevFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPrevFrom.Location = new System.Drawing.Point(363, 21);
		this.txtPrevFrom.Name = "txtPrevFrom";
		this.txtPrevFrom.ReadOnly = true;
		this.txtPrevFrom.Size = new System.Drawing.Size(90, 20);
		this.txtPrevFrom.TabIndex = 14;
		this.label9.AutoSize = true;
		this.label9.Location = new System.Drawing.Point(4, 25);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(35, 13);
		this.label9.TabIndex = 12;
		this.label9.Text = "Name";
		this.btnEdit.Location = new System.Drawing.Point(761, 69);
		this.btnEdit.Name = "btnEdit";
		this.btnEdit.Size = new System.Drawing.Size(71, 23);
		this.btnEdit.TabIndex = 41;
		this.btnEdit.Text = "&Edit";
		this.btnEdit.UseVisualStyleBackColor = true;
		this.btnEdit.Click += new System.EventHandler(btnEdit_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(934, 370);
		base.Controls.Add(this.groupBox3);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.groupBox1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmPatientBill";
		this.Text = "Bill";
		base.Load += new System.EventHandler(frmPatientBill_Load);
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvVisitCharges).EndInit();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		base.ResumeLayout(false);
	}
}
