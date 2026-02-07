using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.Reports;

public class frmCertificate : Form
{
	private Patient pat = new Patient();

	private Certificate cert = new Certificate();

	private IContainer components = null;

	private GroupBox groupBox1;

	private Label lblPAtFitnessDate;

	private TextBox txtNumberOfDays;

	private Label label12;

	private Label label11;

	private Label label10;

	private TextBox txtDisease;

	private Label label8;

	private TextBox txtClass;

	private Label lblclass;

	private TextBox txtlname;

	private Label label6;

	private TextBox txtfname;

	private Label label5;

	private TextBox txtTitle;

	private Label label4;

	private Button btnCancel;

	private TextBox txtFHDSName;

	private Label label3;

	private Label label2;

	private Button btnAccept;

	private Label label1;

	private GroupBox groupBox3;

	private RadioButton rdbFitness;

	private RadioButton rdbIllness;

	private GroupBox groupBox2;

	private RadioButton rdbSchool;

	private RadioButton rdbOffice;

	private MaskedTextBox mskdPatFitnessDate;

	private MaskedTextBox mskdTreatmentTo;

	private MaskedTextBox mskdTreatmentFrom;

	private MaskedTextBox mskdLastCertificateIssueDate;

	private MaskedTextBox mskdCertificateIssueDate;

	public frmCertificate()
	{
		InitializeComponent();
		pat = PatientController.GetPatient(Main_Form.PatientId);
		if (pat.Gender == "M")
		{
			txtTitle.Text = "Mr.";
		}
		else
		{
			txtTitle.Text = "Ms.";
		}
		txtfname.Text = pat.First_Name;
		txtlname.Text = pat.Last_Name;
		mskdCertificateIssueDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
		cert = CertificateController.GetLastCertificate(Main_Form.PatientId);
		if (cert != null)
		{
			mskdLastCertificateIssueDate.Text = cert.IssueDate.ToString("dd/MM/yyyy");
			txtTitle.Text = cert.Title;
			txtfname.Text = cert.FirstName;
			txtlname.Text = cert.LastName;
			txtFHDSName.Text = cert.F_H_D_S_Name;
			txtClass.Text = cert.Class;
			txtDisease.Text = cert.DiseaseName;
			mskdTreatmentFrom.Text = cert.TreatmentFrom.ToString("dd/MM/yyyy");
			mskdTreatmentTo.Text = cert.TreatmentFrom.ToString("dd/MM/yyyy");
			mskdPatFitnessDate.Text = cert.PatFitnessDate.ToString("dd/MM/yyyy");
			if (mskdTreatmentFrom.Text.Trim() != "/  /" && mskdTreatmentTo.Text.Trim() != "/  /")
			{
				txtNumberOfDays.Text = ((Convert.ToDateTime(mskdTreatmentTo.Text) - Convert.ToDateTime(mskdTreatmentFrom.Text)).TotalDays + 1.0).ToString();
			}
			if (cert.CertificateFor == "school")
			{
				rdbSchool.Checked = true;
				rdbOffice.Checked = false;
			}
			if (cert.CertificateFor == "office")
			{
				rdbOffice.Checked = true;
				rdbSchool.Checked = false;
			}
			if (cert.CertificateType == "fitness")
			{
				rdbFitness.Checked = true;
				rdbIllness.Checked = false;
			}
			if (cert.CertificateType == "illness")
			{
				rdbFitness.Checked = false;
				rdbIllness.Checked = true;
			}
		}
	}

	private void btnAccept_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Helpers.ValidateDate(mskdCertificateIssueDate.Text))
			{
				MessageBox.Show("Certificate Issue Date is not valid. Please correct it and then click 'Accept' again!", Helpers.Caption, MessageBoxButtons.OK);
				mskdCertificateIssueDate.Focus();
				return;
			}
			if (!Helpers.ValidateDate(mskdLastCertificateIssueDate.Text))
			{
				MessageBox.Show("Last Certificate Issue Date is not valid. Please correct it and then click 'Accept' again!", Helpers.Caption, MessageBoxButtons.OK);
				mskdLastCertificateIssueDate.Focus();
				return;
			}
			if (!Helpers.ValidateDate(mskdTreatmentFrom.Text))
			{
				MessageBox.Show("Treatment From Date is not valid. Please correct it and then click 'Accept' again!", Helpers.Caption, MessageBoxButtons.OK);
				mskdTreatmentFrom.Focus();
				return;
			}
			if (!Helpers.ValidateDate(mskdTreatmentTo.Text))
			{
				MessageBox.Show("Treatment To Date is not valid. Please correct it and then click 'Accept' again!", Helpers.Caption, MessageBoxButtons.OK);
				mskdTreatmentTo.Focus();
				return;
			}
			if (!Helpers.ValidateDate(mskdPatFitnessDate.Text))
			{
				MessageBox.Show("Patient Fitness Date is not valid. Please correct it and then click 'Accept' again!", Helpers.Caption, MessageBoxButtons.OK);
				mskdPatFitnessDate.Focus();
				return;
			}
			bool saveChanges = true;
			Type wordType = Type.GetTypeFromProgID("Word.Application");
			dynamic wordApplication = Activator.CreateInstance(wordType);
			string path = string.Empty;
			if (rdbOffice.Checked)
			{
				path = ((!rdbFitness.Checked) ? Path.Combine(MiscController.GetMiscItem("CertificateTemplatePath").Value.ToString(), MiscController.GetMiscItem("OfficeCertificate").Value.ToString()) : Path.Combine(MiscController.GetMiscItem("CertificateTemplatePath").Value.ToString(), MiscController.GetMiscItem("OfficeCertificateFitness").Value.ToString()));
			}
			else if (rdbSchool.Checked)
			{
				path = ((!rdbFitness.Checked) ? Path.Combine(MiscController.GetMiscItem("CertificateTemplatePath").Value.ToString(), MiscController.GetMiscItem("SchoolCertificate").Value.ToString()) : Path.Combine(MiscController.GetMiscItem("CertificateTemplatePath").Value.ToString(), MiscController.GetMiscItem("SchoolCertificateFitness").Value.ToString()));
			}
			string pathNew = path.Replace(".doc", "New.doc");
			if (File.Exists(pathNew))
			{
				File.Delete(pathNew);
			}
			dynamic doc = wordApplication.Documents.Open(path);
			int iTotalCount = doc.Content.Paragraphs.Count;
			for (int iCount = 1; iCount <= iTotalCount; iCount++)
			{
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@CertificateIssueDate", mskdCertificateIssueDate.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@LastCertificateIssueDate", mskdLastCertificateIssueDate.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Title", txtTitle.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@FName", txtfname.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@LName", txtlname.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@FHDSName", txtFHDSName.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Class", txtClass.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@Disease", txtDisease.Text.Trim());
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@TreatmentFrom", mskdTreatmentFrom.Text);
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@TreatmentTo", mskdTreatmentTo.Text);
				if (Convert.ToInt32(txtNumberOfDays.Text) <= 1)
				{
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@NumberOfDays", txtNumberOfDays.Text + " day");
				}
				else
				{
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@NumberOfDays", txtNumberOfDays.Text + " days");
				}
				doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("@@PatFitnessDate", mskdPatFitnessDate.Text);
				if (pat.Gender == "M")
				{
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("him/her", "him");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("his/her", "his");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("he/she", "he");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("Him/her", "Him");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("His/her", "His");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("He/she", "He");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("Him/Her", "Him");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("His/Her", "His");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("He/She", "He");
				}
				else
				{
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("him/her", "her");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("his/her", "her");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("he/she", "she");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("Him/her", "Her");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("His/her", "Her");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("He/she", "She");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("Him/Her", "Her");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("His/Her", "Her");
					doc.Content.Paragraphs(iCount).Range.Text = doc.Content.Paragraphs(iCount).Range.Text.Replace("He/She", "She");
				}
			}
			doc.SaveAs(pathNew);
			doc.Close(saveChanges);
			doc = null;
			wordApplication.Quit(saveChanges);
			wordApplication = null;
			string strCertFor = string.Empty;
			string strCertType = string.Empty;
			if (rdbSchool.Checked)
			{
				strCertFor = "school";
			}
			else if (rdbOffice.Checked)
			{
				strCertFor = "office";
			}
			if (rdbFitness.Checked)
			{
				strCertType = "fitness";
			}
			else if (rdbIllness.Checked)
			{
				strCertType = "illness";
			}
			if (mskdCertificateIssueDate.Text.ToString().Replace("/", "").Trim() == "" || mskdTreatmentFrom.Text.ToString().Replace("/", "").Trim() == "" || mskdTreatmentTo.Text.ToString().Replace("/", "").Trim() == "" || mskdPatFitnessDate.Text.ToString().Replace("/", "").Trim() == "")
			{
				MessageBox.Show("Certificate Issue date, Treatment From date, Treatment To date and Patient Fitness date cannot be left blank. Please fill the same.", Helpers.Caption, MessageBoxButtons.OK);
			}
			else
			{
				if (mskdLastCertificateIssueDate.Text.ToString().Replace("/", "").Trim() == "" || mskdLastCertificateIssueDate.Text.Trim().Length < 10)
				{
					mskdLastCertificateIssueDate.Text = "01/01/1900";
				}
				CertificateController.Insert(Main_Form.PatientId, strCertFor, strCertType, Convert.ToDateTime(mskdCertificateIssueDate.Text), Convert.ToDateTime(mskdLastCertificateIssueDate.Text), txtTitle.Text, txtfname.Text, txtlname.Text, txtFHDSName.Text, txtClass.Text, txtDisease.Text, Convert.ToDateTime(mskdTreatmentFrom.Text), Convert.ToDateTime(mskdTreatmentTo.Text), Convert.ToDateTime(mskdPatFitnessDate.Text));
			}
			OpenFile(pathNew);
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void OpenFile(string path)
	{
		Type wordType = Type.GetTypeFromProgID("Word.Application");
		dynamic wordApplication = Activator.CreateInstance(wordType);
		object doc = wordApplication.Documents.Open(path);
		wordApplication.Visible = true;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void rdbSchool_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbSchool.Checked)
		{
			txtClass.Visible = true;
			lblclass.Visible = true;
		}
	}

	private void rdbOffice_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbOffice.Checked)
		{
			txtClass.Visible = false;
			lblclass.Visible = false;
		}
	}

	private void rdbFitness_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbFitness.Checked)
		{
			mskdPatFitnessDate.Visible = true;
			lblPAtFitnessDate.Visible = true;
		}
	}

	private void rdbIllness_CheckedChanged(object sender, EventArgs e)
	{
		if (rdbIllness.Checked)
		{
			mskdPatFitnessDate.Visible = false;
			lblPAtFitnessDate.Visible = false;
		}
	}

	private void mskdTreatmentTo_Leave(object sender, EventArgs e)
	{
		if (mskdTreatmentFrom.Text.ToString().Replace("/", "").Trim() == "")
		{
			mskdTreatmentFrom.Text = mskdTreatmentTo.Text;
		}
		if (mskdTreatmentTo.Text.Trim() != "/  /")
		{
			mskdPatFitnessDate.Text = Convert.ToDateTime(mskdTreatmentTo.Text).AddDays(1.0).ToString();
		}
		if (mskdTreatmentFrom.Text.Trim() != "/  /" && mskdTreatmentTo.Text.Trim() != "/  /")
		{
			txtNumberOfDays.Text = ((Convert.ToDateTime(mskdTreatmentTo.Text) - Convert.ToDateTime(mskdTreatmentFrom.Text)).TotalDays + 1.0).ToString();
		}
	}

	private void mskdTreatmentFrom_Click(object sender, EventArgs e)
	{
		mskdTreatmentFrom.Focus();
	}

	private void mskdTreatmentFrom_TextChanged(object sender, EventArgs e)
	{
		if (mskdTreatmentFrom.Text.Trim().Length == 10)
		{
			mskdTreatmentTo.Focus();
		}
	}

	private void mskdTreatmentTo_TextChanged(object sender, EventArgs e)
	{
		if (mskdTreatmentTo.Text.Trim().Length == 10)
		{
			mskdPatFitnessDate.Focus();
		}
	}

	private void mskdPatFitnessDate_TextChanged(object sender, EventArgs e)
	{
		if (mskdPatFitnessDate.Text.Trim().Length == 10)
		{
			btnAccept.Focus();
		}
	}

	private void mskdCertificateIssueDate_Enter(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(mskdCertificateIssueDate.Text))
		{
			mskdCertificateIssueDate.SelectionStart = 0;
			mskdCertificateIssueDate.SelectionLength = mskdCertificateIssueDate.Text.Length;
		}
	}

	private void mskdLastCertificateIssueDate_Enter(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(mskdLastCertificateIssueDate.Text))
		{
			mskdLastCertificateIssueDate.SelectionStart = 0;
			mskdLastCertificateIssueDate.SelectionLength = mskdLastCertificateIssueDate.Text.Length;
		}
	}

	private void mskdTreatmentFrom_Enter(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(mskdTreatmentFrom.Text))
		{
			mskdTreatmentFrom.SelectionStart = 0;
			mskdTreatmentFrom.SelectionLength = mskdTreatmentFrom.Text.Length;
		}
	}

	private void mskdTreatmentTo_Enter(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(mskdTreatmentTo.Text))
		{
			mskdTreatmentTo.SelectionStart = 0;
			mskdTreatmentTo.SelectionLength = mskdTreatmentTo.Text.Length;
		}
	}

	private void mskdPatFitnessDate_Enter(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(mskdPatFitnessDate.Text))
		{
			mskdPatFitnessDate.SelectionStart = 0;
			mskdPatFitnessDate.SelectionLength = mskdPatFitnessDate.Text.Length;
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
		this.mskdPatFitnessDate = new System.Windows.Forms.MaskedTextBox();
		this.mskdTreatmentTo = new System.Windows.Forms.MaskedTextBox();
		this.mskdTreatmentFrom = new System.Windows.Forms.MaskedTextBox();
		this.mskdLastCertificateIssueDate = new System.Windows.Forms.MaskedTextBox();
		this.mskdCertificateIssueDate = new System.Windows.Forms.MaskedTextBox();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.rdbFitness = new System.Windows.Forms.RadioButton();
		this.rdbIllness = new System.Windows.Forms.RadioButton();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.rdbSchool = new System.Windows.Forms.RadioButton();
		this.rdbOffice = new System.Windows.Forms.RadioButton();
		this.lblPAtFitnessDate = new System.Windows.Forms.Label();
		this.txtNumberOfDays = new System.Windows.Forms.TextBox();
		this.label12 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.txtDisease = new System.Windows.Forms.TextBox();
		this.label8 = new System.Windows.Forms.Label();
		this.txtClass = new System.Windows.Forms.TextBox();
		this.lblclass = new System.Windows.Forms.Label();
		this.txtlname = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.txtfname = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.txtTitle = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.txtFHDSName = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.btnAccept = new System.Windows.Forms.Button();
		this.label1 = new System.Windows.Forms.Label();
		this.groupBox1.SuspendLayout();
		this.groupBox3.SuspendLayout();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.mskdPatFitnessDate);
		this.groupBox1.Controls.Add(this.mskdTreatmentTo);
		this.groupBox1.Controls.Add(this.mskdTreatmentFrom);
		this.groupBox1.Controls.Add(this.mskdLastCertificateIssueDate);
		this.groupBox1.Controls.Add(this.mskdCertificateIssueDate);
		this.groupBox1.Controls.Add(this.groupBox3);
		this.groupBox1.Controls.Add(this.groupBox2);
		this.groupBox1.Controls.Add(this.lblPAtFitnessDate);
		this.groupBox1.Controls.Add(this.txtNumberOfDays);
		this.groupBox1.Controls.Add(this.label12);
		this.groupBox1.Controls.Add(this.label11);
		this.groupBox1.Controls.Add(this.label10);
		this.groupBox1.Controls.Add(this.txtDisease);
		this.groupBox1.Controls.Add(this.label8);
		this.groupBox1.Controls.Add(this.txtClass);
		this.groupBox1.Controls.Add(this.lblclass);
		this.groupBox1.Controls.Add(this.txtlname);
		this.groupBox1.Controls.Add(this.label6);
		this.groupBox1.Controls.Add(this.txtfname);
		this.groupBox1.Controls.Add(this.label5);
		this.groupBox1.Controls.Add(this.txtTitle);
		this.groupBox1.Controls.Add(this.label4);
		this.groupBox1.Controls.Add(this.btnCancel);
		this.groupBox1.Controls.Add(this.txtFHDSName);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Controls.Add(this.label2);
		this.groupBox1.Controls.Add(this.btnAccept);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.Location = new System.Drawing.Point(4, 1);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(584, 279);
		this.groupBox1.TabIndex = 1;
		this.groupBox1.TabStop = false;
		this.mskdPatFitnessDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.mskdPatFitnessDate.Location = new System.Drawing.Point(434, 217);
		this.mskdPatFitnessDate.Mask = "00/00/0000";
		this.mskdPatFitnessDate.Name = "mskdPatFitnessDate";
		this.mskdPatFitnessDate.Size = new System.Drawing.Size(90, 22);
		this.mskdPatFitnessDate.TabIndex = 15;
		this.mskdPatFitnessDate.ValidatingType = typeof(System.DateTime);
		this.mskdPatFitnessDate.TextChanged += new System.EventHandler(mskdPatFitnessDate_TextChanged);
		this.mskdPatFitnessDate.Enter += new System.EventHandler(mskdPatFitnessDate_Enter);
		this.mskdPatFitnessDate.MouseCaptureChanged += new System.EventHandler(mskdPatFitnessDate_Enter);
		this.mskdTreatmentTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.mskdTreatmentTo.Location = new System.Drawing.Point(434, 187);
		this.mskdTreatmentTo.Mask = "00/00/0000";
		this.mskdTreatmentTo.Name = "mskdTreatmentTo";
		this.mskdTreatmentTo.Size = new System.Drawing.Size(90, 22);
		this.mskdTreatmentTo.TabIndex = 14;
		this.mskdTreatmentTo.ValidatingType = typeof(System.DateTime);
		this.mskdTreatmentTo.TextChanged += new System.EventHandler(mskdTreatmentTo_TextChanged);
		this.mskdTreatmentTo.Enter += new System.EventHandler(mskdTreatmentTo_Enter);
		this.mskdTreatmentTo.Leave += new System.EventHandler(mskdTreatmentTo_Leave);
		this.mskdTreatmentTo.MouseCaptureChanged += new System.EventHandler(mskdTreatmentTo_Enter);
		this.mskdTreatmentFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.mskdTreatmentFrom.Location = new System.Drawing.Point(178, 187);
		this.mskdTreatmentFrom.Mask = "00/00/0000";
		this.mskdTreatmentFrom.Name = "mskdTreatmentFrom";
		this.mskdTreatmentFrom.Size = new System.Drawing.Size(90, 22);
		this.mskdTreatmentFrom.TabIndex = 13;
		this.mskdTreatmentFrom.ValidatingType = typeof(System.DateTime);
		this.mskdTreatmentFrom.Click += new System.EventHandler(mskdTreatmentFrom_Click);
		this.mskdTreatmentFrom.TextChanged += new System.EventHandler(mskdTreatmentFrom_TextChanged);
		this.mskdTreatmentFrom.Enter += new System.EventHandler(mskdTreatmentFrom_Enter);
		this.mskdTreatmentFrom.MouseCaptureChanged += new System.EventHandler(mskdTreatmentFrom_Enter);
		this.mskdLastCertificateIssueDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.mskdLastCertificateIssueDate.Location = new System.Drawing.Point(434, 67);
		this.mskdLastCertificateIssueDate.Mask = "00/00/0000";
		this.mskdLastCertificateIssueDate.Name = "mskdLastCertificateIssueDate";
		this.mskdLastCertificateIssueDate.Size = new System.Drawing.Size(90, 22);
		this.mskdLastCertificateIssueDate.TabIndex = 6;
		this.mskdLastCertificateIssueDate.TabStop = false;
		this.mskdLastCertificateIssueDate.ValidatingType = typeof(System.DateTime);
		this.mskdLastCertificateIssueDate.Enter += new System.EventHandler(mskdLastCertificateIssueDate_Enter);
		this.mskdLastCertificateIssueDate.MouseCaptureChanged += new System.EventHandler(mskdLastCertificateIssueDate_Enter);
		this.mskdCertificateIssueDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.mskdCertificateIssueDate.Location = new System.Drawing.Point(178, 67);
		this.mskdCertificateIssueDate.Mask = "00/00/0000";
		this.mskdCertificateIssueDate.Name = "mskdCertificateIssueDate";
		this.mskdCertificateIssueDate.Size = new System.Drawing.Size(90, 22);
		this.mskdCertificateIssueDate.TabIndex = 5;
		this.mskdCertificateIssueDate.ValidatingType = typeof(System.DateTime);
		this.mskdCertificateIssueDate.Enter += new System.EventHandler(mskdCertificateIssueDate_Enter);
		this.mskdCertificateIssueDate.MouseCaptureChanged += new System.EventHandler(mskdCertificateIssueDate_Enter);
		this.groupBox3.Controls.Add(this.rdbFitness);
		this.groupBox3.Controls.Add(this.rdbIllness);
		this.groupBox3.Location = new System.Drawing.Point(306, 13);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(207, 43);
		this.groupBox3.TabIndex = 36;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "Certificate Type";
		this.rdbFitness.AutoSize = true;
		this.rdbFitness.Checked = true;
		this.rdbFitness.Location = new System.Drawing.Point(20, 18);
		this.rdbFitness.Name = "rdbFitness";
		this.rdbFitness.Size = new System.Drawing.Size(69, 20);
		this.rdbFitness.TabIndex = 3;
		this.rdbFitness.TabStop = true;
		this.rdbFitness.Text = "Fitness";
		this.rdbFitness.UseVisualStyleBackColor = true;
		this.rdbFitness.CheckedChanged += new System.EventHandler(rdbFitness_CheckedChanged);
		this.rdbIllness.AutoSize = true;
		this.rdbIllness.Location = new System.Drawing.Point(114, 18);
		this.rdbIllness.Name = "rdbIllness";
		this.rdbIllness.Size = new System.Drawing.Size(63, 20);
		this.rdbIllness.TabIndex = 4;
		this.rdbIllness.Text = "Illness";
		this.rdbIllness.UseVisualStyleBackColor = true;
		this.rdbIllness.CheckedChanged += new System.EventHandler(rdbIllness_CheckedChanged);
		this.groupBox2.Controls.Add(this.rdbSchool);
		this.groupBox2.Controls.Add(this.rdbOffice);
		this.groupBox2.Location = new System.Drawing.Point(8, 13);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(207, 43);
		this.groupBox2.TabIndex = 34;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Certificate for";
		this.rdbSchool.AutoSize = true;
		this.rdbSchool.Checked = true;
		this.rdbSchool.Location = new System.Drawing.Point(15, 17);
		this.rdbSchool.Name = "rdbSchool";
		this.rdbSchool.Size = new System.Drawing.Size(66, 20);
		this.rdbSchool.TabIndex = 1;
		this.rdbSchool.TabStop = true;
		this.rdbSchool.Text = "School";
		this.rdbSchool.UseVisualStyleBackColor = true;
		this.rdbSchool.CheckedChanged += new System.EventHandler(rdbSchool_CheckedChanged);
		this.rdbOffice.AutoSize = true;
		this.rdbOffice.Location = new System.Drawing.Point(130, 18);
		this.rdbOffice.Name = "rdbOffice";
		this.rdbOffice.Size = new System.Drawing.Size(59, 20);
		this.rdbOffice.TabIndex = 2;
		this.rdbOffice.Text = "Office";
		this.rdbOffice.UseVisualStyleBackColor = true;
		this.rdbOffice.CheckedChanged += new System.EventHandler(rdbOffice_CheckedChanged);
		this.lblPAtFitnessDate.AutoSize = true;
		this.lblPAtFitnessDate.Location = new System.Drawing.Point(300, 220);
		this.lblPAtFitnessDate.Name = "lblPAtFitnessDate";
		this.lblPAtFitnessDate.Size = new System.Drawing.Size(127, 16);
		this.lblPAtFitnessDate.TabIndex = 30;
		this.lblPAtFitnessDate.Text = "Patient Fitness Date";
		this.txtNumberOfDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtNumberOfDays.Location = new System.Drawing.Point(178, 217);
		this.txtNumberOfDays.Name = "txtNumberOfDays";
		this.txtNumberOfDays.ReadOnly = true;
		this.txtNumberOfDays.Size = new System.Drawing.Size(90, 22);
		this.txtNumberOfDays.TabIndex = 15;
		this.txtNumberOfDays.TabStop = false;
		this.label12.AutoSize = true;
		this.label12.Location = new System.Drawing.Point(71, 220);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(101, 16);
		this.label12.TabIndex = 28;
		this.label12.Text = "Number of Days";
		this.label11.AutoSize = true;
		this.label11.Location = new System.Drawing.Point(406, 190);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(21, 16);
		this.label11.TabIndex = 26;
		this.label11.Text = "To";
		this.label10.AutoSize = true;
		this.label10.Location = new System.Drawing.Point(23, 190);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(149, 16);
		this.label10.TabIndex = 22;
		this.label10.Text = "Date of Treatment: From";
		this.txtDisease.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtDisease.Location = new System.Drawing.Point(178, 157);
		this.txtDisease.Name = "txtDisease";
		this.txtDisease.Size = new System.Drawing.Size(172, 22);
		this.txtDisease.TabIndex = 12;
		this.label8.AutoSize = true;
		this.label8.Location = new System.Drawing.Point(79, 160);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(93, 16);
		this.label8.TabIndex = 18;
		this.label8.Text = "Disease Name";
		this.txtClass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtClass.Location = new System.Drawing.Point(434, 127);
		this.txtClass.Name = "txtClass";
		this.txtClass.Size = new System.Drawing.Size(90, 22);
		this.txtClass.TabIndex = 11;
		this.lblclass.AutoSize = true;
		this.lblclass.Location = new System.Drawing.Point(386, 130);
		this.lblclass.Name = "lblclass";
		this.lblclass.Size = new System.Drawing.Size(41, 16);
		this.lblclass.TabIndex = 16;
		this.lblclass.Text = "Class";
		this.txtlname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtlname.Location = new System.Drawing.Point(434, 96);
		this.txtlname.Name = "txtlname";
		this.txtlname.Size = new System.Drawing.Size(139, 22);
		this.txtlname.TabIndex = 9;
		this.txtlname.TabStop = false;
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(356, 99);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(71, 16);
		this.label6.TabIndex = 14;
		this.label6.Text = "Last Name";
		this.txtfname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtfname.Location = new System.Drawing.Point(178, 96);
		this.txtfname.Name = "txtfname";
		this.txtfname.Size = new System.Drawing.Size(172, 22);
		this.txtfname.TabIndex = 8;
		this.txtfname.TabStop = false;
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(100, 99);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(72, 16);
		this.label5.TabIndex = 12;
		this.label5.Text = "First Name";
		this.txtTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtTitle.Location = new System.Drawing.Point(49, 96);
		this.txtTitle.Name = "txtTitle";
		this.txtTitle.Size = new System.Drawing.Size(42, 22);
		this.txtTitle.TabIndex = 7;
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(12, 99);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(32, 16);
		this.label4.TabIndex = 10;
		this.label4.Text = "Title";
		this.btnCancel.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.Location = new System.Drawing.Point(298, 250);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(118, 25);
		this.btnCancel.TabIndex = 17;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.txtFHDSName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtFHDSName.Location = new System.Drawing.Point(178, 127);
		this.txtFHDSName.Name = "txtFHDSName";
		this.txtFHDSName.Size = new System.Drawing.Size(172, 22);
		this.txtFHDSName.TabIndex = 10;
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(11, 130);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(161, 16);
		this.label3.TabIndex = 7;
		this.label3.Text = "F_H_D_S Name With Title";
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(301, 70);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(126, 16);
		this.label2.TabIndex = 5;
		this.label2.Text = "Last Certificate Date";
		this.btnAccept.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAccept.Location = new System.Drawing.Point(154, 250);
		this.btnAccept.Name = "btnAccept";
		this.btnAccept.Size = new System.Drawing.Size(118, 25);
		this.btnAccept.TabIndex = 16;
		this.btnAccept.Text = "&Accept";
		this.btnAccept.UseVisualStyleBackColor = true;
		this.btnAccept.Click += new System.EventHandler(btnAccept_Click);
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(40, 70);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(132, 16);
		this.label1.TabIndex = 2;
		this.label1.Text = "Certificate Issue Date";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(592, 281);
		base.ControlBox = false;
		base.Controls.Add(this.groupBox1);
		base.MaximizeBox = false;
		base.Name = "frmCertificate";
		this.Text = "Issuing of Certificate to the Patients";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		base.ResumeLayout(false);
	}
}
