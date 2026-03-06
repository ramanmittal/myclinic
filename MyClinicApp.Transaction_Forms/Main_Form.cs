using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using MyClinicApp.BO;
using MyClinicApp.Master_Forms;
using MyClinicApp.Properties;
using MyClinicApp.Reports;

namespace MyClinicApp.Transaction_Forms;

public class Main_Form : Form
{
	private IContainer components = null;

	private MenuStrip menuStrip;

	private StatusStrip statusStrip;

	private ToolStripStatusLabel tlstripCopyright;

	private ToolTip toolTip;

	private ToolStripMenuItem mnuWelcome;

	private ToolStripMenuItem mnuSearch;

	private ToolStripMenuItem mnuPatient;
	private ToolStripMenuItem mnuChamber;

    private ToolStripMenuItem mnuSpecialFunctions;

	private ToolStripMenuItem mnuAddPaymentMode;

	private ToolStripMenuItem mnuAddMedicine;

	private ToolStripMenuItem mnuAddHoliday;

	private ToolStripMenuItem mnuMiscellaneous;

	private ToolStripStatusLabel tlstripDateAndTime;

	private ToolStripStatusLabel toolStripStatusLabel1;

	private ToolStripMenuItem mnuAddPatient;
	private ToolStripMenuItem mnuAddChamber;

	private ToolStripMenuItem mnuUpdatePatient;

	private ToolStripMenuItem mnuVisitEntry;

	private ToolStripMenuItem mnuCertificate;

	private ToolStripMenuItem mnuSettings;

	private ToolStripMenuItem mnuStartUpPaths;
    private ToolStripMenuItem mnuAddDiagnosis;
    private ToolStripMenuItem mnuAddPrescription;

    private ToolStripMenuItem mnuStartUpPath;

	private ToolStripMenuItem mnuPatientBill;

	private ToolStripComboBox mnucmbMedicineOption;

	private ToolStripMenuItem mnuReports;

	private ToolStripMenuItem mnuPatDetailedReport;

	private ToolStripMenuItem mnuDailyReport;

	private ToolStripMenuItem mnuMonthlyYearlyReport;

	public static string ChamberId;

	public static string PrintOption;

	public static int PatientId;

	public static object visitdiagnosislist;

	public static string KentObsText;

	public static int KentObsID;

	public static bool precriptionCancel;

	public static object prescriptionlist;

	public static int PatentPrice;

	public static string prescriptionlist_CalledFrom;

	public static object prescriptionlist_Changes;

	public static bool precriptionCancel_Changes;

	public static bool ChangesDoneinPrescrip;

	public static int PatentPrice_Changes;

	public static string PatHistory;

	public static string PatConsitution;

	public static string MedicineDisplay;

	public static string strProvider = string.Empty;

	public static string strDataSource = string.Empty;

	public static string strSecurityInfo = string.Empty;

	public static string strPassword = string.Empty;

	public static string strBackupPath = string.Empty;

	public static string strLicenseTo = string.Empty;

	public static string strLicenseFor = string.Empty;

	public static string strLicenseKey = string.Empty;

	private Timer tmr = null;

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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyClinicApp.Transaction_Forms.Main_Form));
		this.menuStrip = new System.Windows.Forms.MenuStrip();
		this.mnuWelcome = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSearch = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuChamber = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuPatient = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAddPatient = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAddChamber = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuUpdatePatient = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuVisitEntry = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSpecialFunctions = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAddMedicine = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAddPaymentMode = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuAddDiagnosis = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuAddPrescription = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuAddHoliday = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuMiscellaneous = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSettings = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuStartUpPaths = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuCertificate = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuPatientBill = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuDailyReport = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuPatDetailedReport = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuMonthlyYearlyReport = new System.Windows.Forms.ToolStripMenuItem();
		this.mnucmbMedicineOption = new System.Windows.Forms.ToolStripComboBox();
		this.statusStrip = new System.Windows.Forms.StatusStrip();
		this.tlstripDateAndTime = new System.Windows.Forms.ToolStripStatusLabel();
		this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.tlstripCopyright = new System.Windows.Forms.ToolStripStatusLabel();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.mnuStartUpPath = new System.Windows.Forms.ToolStripMenuItem();
		this.menuStrip.SuspendLayout();
		this.statusStrip.SuspendLayout();
		base.SuspendLayout();
		this.menuStrip.BackColor = System.Drawing.SystemColors.ActiveCaption;
		this.menuStrip.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.mnuWelcome, this.mnuSearch, this.mnuChamber, this.mnuPatient, this.mnuVisitEntry, this.mnuSpecialFunctions, this.mnuCertificate, this.mnuPatientBill, this.mnuReports, this.mnucmbMedicineOption });
		this.menuStrip.Location = new System.Drawing.Point(0, 0);
		this.menuStrip.Name = "menuStrip";
		this.menuStrip.Padding = new System.Windows.Forms.Padding(7, 2, 0, 2);
		this.menuStrip.Size = new System.Drawing.Size(784, 27);
		this.menuStrip.TabIndex = 0;
		this.menuStrip.Text = "MenuStrip";
		this.mnuWelcome.Name = "mnuWelcome";
		this.mnuWelcome.Size = new System.Drawing.Size(54, 23);
		this.mnuWelcome.Text = "&Home";
		this.mnuWelcome.Click += new System.EventHandler(mnuWelcome_Click);
		this.mnuSearch.Name = "mnuSearch";
		this.mnuSearch.Size = new System.Drawing.Size(61, 23);
		this.mnuSearch.Text = "S&earch";
		this.mnuSearch.Click += new System.EventHandler(mnuSearch_Click);
		this.mnuPatient.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.mnuAddPatient, this.mnuUpdatePatient });		
		this.mnuPatient.Name = "mnuPatient";		
		this.mnuPatient.Size = new System.Drawing.Size(61, 23);
		this.mnuPatient.Text = "&Patient";		
		this.mnuAddPatient.Name = "mnuAddPatient";
		this.mnuAddPatient.Size = new System.Drawing.Size(162, 22);
		this.mnuAddPatient.Text = "&Add Patient";
		this.mnuAddPatient.Click += new System.EventHandler(mnuAddPatient_Click);
        this.mnuChamber.Name = "mnuChamber";
        this.mnuChamber.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.mnuAddChamber });
        this.mnuChamber.Text = "Chamber";
        this.mnuAddChamber.Name = "mnuAddChamber";        
        this.mnuAddChamber.Text = "Add Chamber";
		this.mnuAddChamber.Click += new System.EventHandler(mnuAddChamber_Click);
        this.mnuUpdatePatient.Name = "mnuUpdatePatient";
		this.mnuUpdatePatient.Size = new System.Drawing.Size(162, 22);
		this.mnuUpdatePatient.Text = "&Update Patient";
		this.mnuUpdatePatient.Click += new System.EventHandler(mnuUpdatePatient_Click);
		this.mnuVisitEntry.Name = "mnuVisitEntry";
		this.mnuVisitEntry.Size = new System.Drawing.Size(81, 23);
		this.mnuVisitEntry.Text = "&Visit Entry";
		this.mnuVisitEntry.Click += new System.EventHandler(mnuVisitEntry_Click);
        this.mnuSpecialFunctions.DropDownItems.AddRange(new ToolStripItem[7] { this.mnuAddPaymentMode, this.mnuAddMedicine, this.mnuAddDiagnosis, this.mnuAddPrescription, this.mnuAddHoliday, this.mnuMiscellaneous, this.mnuStartUpPaths });
		this.mnuSpecialFunctions.Name = "mnuSpecialFunctions";
		this.mnuSpecialFunctions.Size = new System.Drawing.Size(124, 23);
		this.mnuSpecialFunctions.Text = "Special &Functions";

        this.mnuAddPaymentMode.Name = "mnuAddPaymentMode";
        this.mnuAddPaymentMode.Size = new System.Drawing.Size(159, 22);
        this.mnuAddPaymentMode.Text = "Add PaymentMode";
		this.mnuAddPaymentMode.Click += new System.EventHandler(mnuAddPaymentMode_Click);

        this.mnuAddMedicine.Name = "mnuAddMedicine";
		this.mnuAddMedicine.Size = new System.Drawing.Size(159, 22);
		this.mnuAddMedicine.Text = "Add &Medicine";
		this.mnuAddMedicine.Click += new System.EventHandler(mnuAddMedicine_Click);

        this.mnuAddDiagnosis.Name = "mnuAddDiagnosis";
        this.mnuAddDiagnosis.Size = new System.Drawing.Size(159, 22);
        this.mnuAddDiagnosis.Text = "Add &Diagnosis";
        this.mnuAddDiagnosis.Click += new System.EventHandler(mnuAddDiagnosis_Click);

        this.mnuAddPrescription.Name = "mnuAddPrescription";
        this.mnuAddPrescription.Size = new System.Drawing.Size(159, 22);
        this.mnuAddPrescription.Text = "Add Prescription";
        this.mnuAddPrescription.Click += new System.EventHandler(mnuAddPrescription_Click);

        this.mnuAddHoliday.Name = "mnuAddHoliday";
		this.mnuAddHoliday.Size = new System.Drawing.Size(159, 22);
		this.mnuAddHoliday.Text = "Add &Holiday";
		this.mnuAddHoliday.Click += new System.EventHandler(mnuAddHoliday_Click);
		this.mnuMiscellaneous.Name = "mnuMiscellaneous";
		this.mnuMiscellaneous.Size = new System.Drawing.Size(159, 22);
		this.mnuMiscellaneous.Text = "Mis&cellaneous";
		this.mnuMiscellaneous.Click += new System.EventHandler(mnuMiscellaneous_Click);
		this.mnuSettings.Name = "mnuSettings";
		this.mnuSettings.Size = new System.Drawing.Size(159, 22);
		this.mnuSettings.Text = "Settings";
		this.mnuSettings.Click += new System.EventHandler(mnuSettings_Click);
		this.mnuStartUpPaths.Name = "mnuStartUpPaths";
		this.mnuStartUpPaths.Size = new System.Drawing.Size(159, 22);
		this.mnuStartUpPaths.Text = "StartUpPath";
		this.mnuStartUpPaths.Click += new System.EventHandler(mnuStartUpPaths_Click);
		this.mnuCertificate.Name = "mnuCertificate";
		this.mnuCertificate.Size = new System.Drawing.Size(78, 23);
		this.mnuCertificate.Text = "&Certificate";
		this.mnuCertificate.Click += new System.EventHandler(mnuCertificate_Click);
		this.mnuPatientBill.Name = "mnuPatientBill";
		this.mnuPatientBill.Size = new System.Drawing.Size(83, 23);
		this.mnuPatientBill.Text = "Patient Bill";
		this.mnuPatientBill.Click += new System.EventHandler(mnuPatientBill_Click);
		this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.mnuDailyReport, this.mnuPatDetailedReport, this.mnuMonthlyYearlyReport });
		this.mnuReports.Name = "mnuReports";
		this.mnuReports.Size = new System.Drawing.Size(65, 23);
		this.mnuReports.Text = "Reports";
		this.mnuDailyReport.Name = "mnuDailyReport";
		this.mnuDailyReport.Size = new System.Drawing.Size(210, 22);
		this.mnuDailyReport.Text = "Daily Report";
		this.mnuDailyReport.Click += new System.EventHandler(mnuDailyReport_Click);
		this.mnuPatDetailedReport.Name = "mnuPatDetailedReport";
		this.mnuPatDetailedReport.Size = new System.Drawing.Size(210, 22);
		this.mnuPatDetailedReport.Text = "Patient Detailed Report";
		this.mnuPatDetailedReport.Click += new System.EventHandler(mnuPatDetailedReport_Click);
		this.mnuMonthlyYearlyReport.Name = "mnuMonthlyYearlyReport";
		this.mnuMonthlyYearlyReport.Size = new System.Drawing.Size(210, 22);
		this.mnuMonthlyYearlyReport.Text = "Monthly/Yearly Report";
		this.mnuMonthlyYearlyReport.Click += new System.EventHandler(mnuMonthlyYearlyReport_Click);
		this.mnucmbMedicineOption.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.mnucmbMedicineOption.Items.AddRange(new object[2] { "Medicine by Code", "Medicine by Name" });
		this.mnucmbMedicineOption.MaxDropDownItems = 2;
		this.mnucmbMedicineOption.Name = "mnucmbMedicineOption";
		this.mnucmbMedicineOption.Size = new System.Drawing.Size(121, 23);
		this.mnucmbMedicineOption.SelectedIndexChanged += new System.EventHandler(mnucmbMedicineOption_SelectedIndexChanged);
		this.statusStrip.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.tlstripDateAndTime, this.toolStripStatusLabel1, this.tlstripCopyright });
		this.statusStrip.Location = new System.Drawing.Point(0, 536);
		this.statusStrip.Name = "statusStrip";
		this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
		this.statusStrip.Size = new System.Drawing.Size(784, 22);
		this.statusStrip.TabIndex = 2;
		this.statusStrip.Text = "StatusStrip";
		this.tlstripDateAndTime.Name = "tlstripDateAndTime";
		this.tlstripDateAndTime.Size = new System.Drawing.Size(239, 17);
		this.tlstripDateAndTime.Text = "27 August 2016, Saturday, 05:16:32 PM";
		this.tlstripDateAndTime.ToolTipText = "Showing current date time as per system";
		this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
		this.toolStripStatusLabel1.Size = new System.Drawing.Size(152, 17);
		this.toolStripStatusLabel1.Text = "                                    ";
		this.tlstripCopyright.Name = "tlstripCopyright";
		this.tlstripCopyright.Size = new System.Drawing.Size(252, 17);
		this.tlstripCopyright.Text = "(c) 2016 - Licensed to Dr. Manish Bhartiya";
		this.mnuStartUpPath.Name = "mnuStartUpPath";
		this.mnuStartUpPath.Size = new System.Drawing.Size(159, 22);
		this.mnuStartUpPath.Text = "StartUp&Path";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = MyClinicApp.Properties.Resources.download;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		base.ClientSize = new System.Drawing.Size(784, 558);
		base.Controls.Add(this.statusStrip);
		base.Controls.Add(this.menuStrip);
		this.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.IsMdiContainer = true;
		base.MainMenuStrip = this.menuStrip;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "Main_Form";
		this.Text = "My Clinic App";
		base.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(Main_Form_FormClosing);
		this.menuStrip.ResumeLayout(false);
		this.menuStrip.PerformLayout();
		this.statusStrip.ResumeLayout(false);
		this.statusStrip.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public Main_Form()
	{
		try
		{
			InitializeComponent();
			ReadXML();
			if (ValidateKey())
			{
				tlstripCopyright.Text = "© " + DateTime.Now.Year + " - Licensed to " + strLicenseTo;
				mnucmbMedicineOption.SelectedIndex = 0;
				StartTimer();
				tlstripDateAndTime.Text = DateTime.Now.ToString("DD MMM YYYY, hh:mm:sss");
				frmWelcomeScreen newform = new frmWelcomeScreen();
				newform.MdiParent = this;
				newform.Show();
			}
			else
			{
				menuStrip.Enabled = false;
				frmSettings newform2 = new frmSettings();
				newform2.MdiParent = this;
				newform2.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

    private void mnuAddChamber_Click(object sender, EventArgs e)
    {
        try
        {
            if (!IsFormExists("frmChamber"))
            {
                MyClinicApp.Master_Forms.frmChamber newform = new MyClinicApp.Master_Forms.frmChamber();
                newform.MdiParent = this;
                newform.Show();
            }
        }
        catch (Exception excep)
        {
            Helpers.ErrorHandler(excep);
        }
    }

    private void mnuAddPatient_Click(object sender, EventArgs e)
	{
		try
		{
			PatientId = -1;
			if (ChamberId == "-1")
			{
				MessageBox.Show("Please select specific Chamber to add a patient.", Helpers.Caption, MessageBoxButtons.OK);
			}
			else if (!IsFormExists("frmPatientDetails"))
			{
				frmPatientDetails newform = new frmPatientDetails();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuAddMedicine_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmMedicine"))
			{
				frmMedicine newform = new frmMedicine();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuWelcome_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmWelcomeScreen"))
			{
				frmWelcomeScreen newform = new frmWelcomeScreen();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmSearch"))
			{
				frmSearch newform = new frmSearch();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuUpdatePatient_Click(object sender, EventArgs e)
	{
		try
		{
			if (PatientId > 0)
			{
				if (!IsFormExists("frmPatientDetails"))
				{
					frmPatientDetails newform = new frmPatientDetails();
					newform.MdiParent = this;
					newform.Show();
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

	private void mnuVisitEntry_Click(object sender, EventArgs e)
	{
		try
		{
			if (PatientId > 0)
			{
				if (!IsFormExists("frmVisitEntry"))
				{
					frmVisitEntry newform = new frmVisitEntry();
					newform.MdiParent = this;
					newform.Show();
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

	private bool IsFormExists(string FormName)
	{
		bool formFound = false;
		try
		{
			if (base.HasChildren)
			{
				Form[] mdiChildren = base.MdiChildren;
				foreach (Form childForm in mdiChildren)
				{
					if (childForm.GetType().Name == FormName)
					{
						formFound = true;
						childForm.Show();
						childForm.Activate();
					}
				}
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
		return formFound;
	}

    private Form GetFormByType(string FormName)
    {
        Form form = null;
        try
        {
            if (base.HasChildren)
            {
                Form[] mdiChildren = base.MdiChildren;
                foreach (Form childForm in mdiChildren)
                {
                    if (childForm.GetType().Name == FormName)
                    {
                        form = childForm;
                    }
                }
            }
        }
        catch (Exception excep)
        {
            Helpers.ErrorHandler(excep);
        }
        return form;
    }

    private void StartTimer()
	{
		try
		{
			tmr = new Timer();
			tmr.Interval = 1000;
			tmr.Tick += tmr_Tick;
			tmr.Enabled = true;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void tmr_Tick(object sender, EventArgs e)
	{
		try
		{
			tlstripDateAndTime.Text = DateTime.Now.ToLongDateString() + " , " + DateTime.Now.DayOfWeek.ToString() + " , " + DateTime.Now.ToLongTimeString();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuAddHoliday_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmHoliday"))
			{
				frmHoliday newform = new frmHoliday();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuMiscellaneous_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmMiscellaneous"))
			{
				frmMiscellaneous newform = new frmMiscellaneous();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuCertificate_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmCertificate"))
			{
				if (PatientId <= 0)
				{
					MessageBox.Show("Please select a patient from search before proceeding to printing of certificate.", Helpers.Caption, MessageBoxButtons.OK);
					return;
				}
				frmCertificate newform = new frmCertificate();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void Main_Form_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if (MessageBox.Show("Are you sure, you want to close the application?", Helpers.Caption, MessageBoxButtons.YesNo) == DialogResult.No)
			{
				e.Cancel = true;
				return;
			}
			ReadXML();
			FileInfo Backupfile = new FileInfo(strBackupPath);
			string strRootPath = Backupfile.DirectoryName;
			int icount = DateTime.Now.Day - 7;
			int idiff = DateTime.Now.Day - 7;
			if (icount < 0)
			{
				icount = DateTime.Now.AddDays(-1 * DateTime.Now.Day).Day + icount;
			}
			while (icount > 0)
			{
				if (!Directory.Exists(Backupfile.DirectoryName))
				{
					Directory.CreateDirectory(Backupfile.DirectoryName);
                }
				string[] PulledFiles = ((idiff < 0) ? Directory.GetFiles(Backupfile.DirectoryName, Backupfile.Name.Replace(".mdb", "_" + icount.ToString().PadLeft(2, '0') + "_" + DateTime.Now.AddMonths(-1).ToString("MMM") + "_" + DateTime.Now.AddMonths(-1).ToString("yyyy") + "_*.mdb")) : Directory.GetFiles(Backupfile.DirectoryName, Backupfile.Name.Replace(".mdb", "_" + icount.ToString().PadLeft(2, '0') + "_" + DateTime.Now.ToString("MMM") + "_" + DateTime.Now.ToString("yyyy") + "_*.mdb")));
				if (PulledFiles.Length > 0)
				{
					string[] array = PulledFiles;
					foreach (string sfile in array)
					{
						File.Delete(sfile);
					}
				}
				icount--;
			}
			if (MessageBox.Show("Do you want to take backup at " + strBackupPath + "?", Helpers.Caption, MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				File.Copy(strDataSource, strBackupPath.Replace(".mdb", DateTime.Now.ToString("_dd_MMM_yyyy_hhmmss") + ".mdb"));
			}
			e.Cancel = false;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void ReadXML()
	{
		FileStream filestream = new FileStream("McA.xml", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		string filepath = filestream.Name.ToString();
		filestream.Close();
		XmlDocument doc = new XmlDocument();
		doc.Load(filepath);
		XmlNodeList aNodes = doc.SelectNodes("/Equipment/DataCollections/Data");
		foreach (XmlNode aNode in aNodes)
		{
			if (aNode != null)
			{
				switch (aNode.Attributes["id"].Value.ToString().ToLower())
				{
				case "provider":
					strProvider = aNode.Attributes["value"].Value.ToString();
					break;
				case "datasource":
					strDataSource = aNode.Attributes["value"].Value.ToString();
					break;
				case "persistsecurityinfo":
					strSecurityInfo = aNode.Attributes["value"].Value.ToString();
					break;
				case "pwdstring":
					strPassword = aNode.Attributes["value"].Value.ToString();
					break;
				case "backuppath":
					strBackupPath = aNode.Attributes["value"].Value.ToString();
					break;
				case "licenseid":
					strLicenseKey = aNode.Attributes["value"].Value.ToString();
					break;
				case "licensedto":
					strLicenseTo = aNode.Attributes["value"].Value.ToString();
					break;
				case "licensedforcomp":
					strLicenseFor = aNode.Attributes["value"].Value.ToString();
					break;
				}
			}
		}
	}

	private bool ValidateKey()
	{
		try
		{
			if (strLicenseFor.Trim() == string.Empty)
			{
				MessageBox.Show("Please check computer name for which this license has been taken.", Helpers.Caption, MessageBoxButtons.OK);
				return false;
			}
			if (strLicenseKey.Trim() == string.Empty)
			{
				MessageBox.Show("Please enter correct license key to continue.", Helpers.Caption, MessageBoxButtons.OK);
				return false;
			}
			string strMachineName = Environment.MachineName;
			string strCurrentSystemDetails = string.Concat("Mac_Name=", Environment.MachineName, ";OS=", Environment.OSVersion, ";64BitOS=", Environment.Is64BitOperatingSystem, ";64BitProcess=", Environment.Is64BitProcess, "Details:", Helpers.PullSysSett());
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void mnuSettings_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmSettings"))
			{
				frmSettings newform = new frmSettings();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuStartUpPaths_Click(object sender, EventArgs e)
	{
		FileStream filestream = new FileStream("McA.xml", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		string filepath = filestream.Name.ToString().Replace("McA.xml", "");
		MessageBox.Show(filepath);
		filestream.Close();
	}

	private void mnuPatientBill_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmPatientBill"))
			{
				if (PatientId <= 0)
				{
					MessageBox.Show("Please select a patient from search before proceeding to printing of bill.", Helpers.Caption, MessageBoxButtons.OK);
					return;
				}
				frmPatientBill newform = new frmPatientBill();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnucmbMedicineOption_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (mnucmbMedicineOption.Text == "Medicine by Code")
			{
				MedicineDisplay = "Code";
			}
			else
			{
				MedicineDisplay = "Name";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuPatDetailedReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (PatientId > 0)
			{
				if (!IsFormExists("frmPatDetailedReport"))
				{
					frmPatDetailedReport newform = new frmPatDetailedReport();
					newform.MdiParent = this;
					newform.Show();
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

	private void mnuDailyReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmDailyReport"))
			{
				frmDailyReport newform = new frmDailyReport();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void mnuMonthlyYearlyReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmMonthlyYearlyReport"))
			{
				frmMonthlyYearlyReport newform = new frmMonthlyYearlyReport();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

    private void mnuAddPaymentMode_Click(object sender, EventArgs e)
    {
        try
        {
            if (!IsFormExists("frmPaymentMode"))
            {
                frmPaymentMode newform = new frmPaymentMode();
                newform.MdiParent = this;
                newform.Show();
            }
        }
        catch (Exception excep)
        {
            Helpers.ErrorHandler(excep);
        }
    }

    // Add this handler alongside other menu handlers:
    private void mnuAddPrescription_Click(object sender, EventArgs e)
    {
        try
        {
            if (!IsFormExists("frmPrescription"))
            {
                MyClinicApp.Master_Forms.frmPrescription newform = new MyClinicApp.Master_Forms.frmPrescription();
                newform.MdiParent = this;
                newform.Show();
            }
        }
        catch (Exception excep)
        {
            Helpers.ErrorHandler(excep);
        }
    }

    private void mnuAddDiagnosis_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsFormExists("frmDiagnosis"))
			{
				MyClinicApp.Master_Forms.frmDiagnosis newform = new MyClinicApp.Master_Forms.frmDiagnosis();
				newform.MdiParent = this;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}
}
