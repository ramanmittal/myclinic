using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;

namespace MyClinicApp.Transaction_Forms;

public class frmPatientDetails : Form
{
	private Patient patientDetails = new Patient();

	private IContainer components = null;

	private GroupBox grpCurrentVisitDetails;

	private TextBox txtFirstName;

	private Label lblNewComplaint;

	private Button btnSave;

	private Button btnCancel;

	private TextBox txtLastName;

	private Label label1;

	private TextBox txtEmail;

	private Label label14;

	private TextBox txtPhone;

	private Label label15;

	private TextBox txtAllergy2;

	private Label label12;

	private TextBox txtAllergy1;

	private Label label13;

	private TextBox txtAddress5;

	private Label label8;

	private TextBox txtAddress3;

	private Label label9;

	private TextBox txtAddress4;

	private Label label6;

	private TextBox txtAddress2;

	private Label label7;

	private TextBox txtAddress1;

	private Label label5;

	private Label label4;

	private Label label3;

	private Label label2;

	private TextBox txtPatHistory;

	private Label label20;

	private TextBox txtProfilePic;

	private Label label18;

	private TextBox txtDesignation;

	private Label label19;

	private TextBox txtCompanyName;

	private Label label16;

	private TextBox txtOccupation;

	private Label label17;

	private ComboBox cmbDiet;

	private RadioButton rdbFemale;

	private RadioButton rdbMale;

	private TextBox txtDiagnosis;

	private Label lblDiagnosis;

	private GroupBox grpHelp;

	private Label lblHelp;

	private CheckBox chkActive;

	private Button btnBrowsePic;

	private OpenFileDialog openPictureFile;

	private PictureBox profilePic;

	private MaskedTextBox mskdDoB;

	private Label label21;

	private Label label11;

	private Label label10;

	public frmPatientDetails()
	{
		try
		{
			InitializeComponent();
			if (Main_Form.ChamberId == "-1")
			{
				MessageBox.Show("Please select specific Chamber to add a patient.", Helpers.Caption, MessageBoxButtons.OK);
				return;
			}
			cmbDiet.DataSource = new BindingSource(Helpers.GetDietTypes(), null);
			cmbDiet.DisplayMember = "Key";
			cmbDiet.ValueMember = "Value";
			if (Main_Form.PatientId > 0)
			{
				patientDetails = PatientController.GetPatient(Main_Form.PatientId);
				FillPatientInformation();
			}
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

	private void txtDiagnosis_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void FillPatientInformation()
	{
		try
		{
			txtFirstName.Text = patientDetails.First_Name;
			txtLastName.Text = patientDetails.Last_Name;
			mskdDoB.Text = patientDetails.DoB.ToString();
			if (patientDetails.Gender == "M")
			{
				rdbMale.Checked = true;
			}
			if (patientDetails.Gender == "F")
			{
				rdbFemale.Checked = true;
			}
			cmbDiet.SelectedValue = patientDetails.Diet;
			txtAddress1.Text = patientDetails.Address_1;
			txtAddress2.Text = patientDetails.Address_2;
			txtAddress3.Text = patientDetails.Address_3;
			txtAddress4.Text = patientDetails.Address_4;
			txtAddress5.Text = patientDetails.Address_5;
			txtAllergy1.Text = patientDetails.Allergies;
			txtAllergy2.Text = patientDetails.Allergies1;
			txtPatHistory.Text = patientDetails.PatHistory;
			txtPhone.Text = patientDetails.Phone;
			txtEmail.Text = patientDetails.email;
			txtOccupation.Text = patientDetails.Occupation;
			txtCompanyName.Text = patientDetails.CompanyName;
			txtDesignation.Text = patientDetails.Designation;
			chkActive.Checked = patientDetails.DeActTag;
			txtProfilePic.Text = patientDetails.ProfilePic;
			profilePic.ImageLocation = txtProfilePic.Text;
			PatDiagnosisCollection patdigcollection = PatDiagnosisController.GetPatDiagnosisList(patientDetails.PatId);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (txtFirstName.Text.Trim() == string.Empty || txtFirstName.Text.Trim() == string.Empty || (!rdbMale.Checked && !rdbFemale.Checked))
			{
				MessageBox.Show("Please enter mandatory details such as first name, last name and gender.", Helpers.Caption, MessageBoxButtons.OK);
				return;
			}
			patientDetails.First_Name = txtFirstName.Text.ToUpper();
			patientDetails.Last_Name = txtLastName.Text.ToUpper();
			if (mskdDoB.Text.Trim() == "/  /")
			{
				patientDetails.DoB = Convert.ToDateTime("01/01/1900");
			}
			else
			{
				if (!Helpers.ValidateDate(mskdDoB.Text))
				{
					MessageBox.Show("Date of Birth is not valid. Please correct it and then click 'Save' again!", Helpers.Caption, MessageBoxButtons.OK);
					mskdDoB.Focus();
					return;
				}
				patientDetails.DoB = Convert.ToDateTime(mskdDoB.Text);
			}
			if (rdbMale.Checked)
			{
				patientDetails.Gender = "M";
			}
			if (rdbFemale.Checked)
			{
				patientDetails.Gender = "F";
			}
			patientDetails.ChamberInfo = Main_Form.ChamberId;
			patientDetails.Diet = cmbDiet.SelectedValue.ToString();
			patientDetails.Address_1 = Helpers.ToTitleCase(txtAddress1.Text).ToUpper();
			patientDetails.Address_2 = Helpers.ToTitleCase(txtAddress2.Text).ToUpper();
			patientDetails.Address_3 = Helpers.ToTitleCase(txtAddress3.Text).ToUpper();
			patientDetails.Address_4 = Helpers.ToTitleCase(txtAddress4.Text).ToUpper();
			patientDetails.Address_5 = Helpers.ToTitleCase(txtAddress5.Text).ToUpper();
			patientDetails.Allergies = Helpers.ToTitleCase(txtAllergy1.Text).ToUpper();
			patientDetails.Allergies1 = Helpers.ToTitleCase(txtAllergy2.Text).ToUpper();
			patientDetails.PatHistory = txtPatHistory.Text.ToUpper();
			patientDetails.Phone = txtPhone.Text.ToUpper();
			patientDetails.email = txtEmail.Text.ToUpper();
			patientDetails.Occupation = Helpers.ToTitleCase(txtOccupation.Text).ToUpper();
			patientDetails.CompanyName = Helpers.ToTitleCase(txtCompanyName.Text).ToUpper();
			patientDetails.Designation = Helpers.ToTitleCase(txtDesignation.Text).ToUpper();
			patientDetails.DeActTag = chkActive.Checked;
			if (txtProfilePic.Text.Trim() != string.Empty)
			{
				FileInfo finfo = new FileInfo(txtProfilePic.Text);
				var directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "ProfilePics");
				if (!Directory.Exists(directoryPath))
				{
					Directory.CreateDirectory(directoryPath);
				}

                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "ProfilePics", finfo.Name);
				if (File.Exists(path))
				{
					MessageBox.Show("File already exists! Thus, cannot overwrite", Helpers.Caption, MessageBoxButtons.OK);
				}
				else
				{
					File.Copy(txtProfilePic.Text, path);
				}
				patientDetails.ProfilePic = path;
			}
			else
			{
				patientDetails.ProfilePic = string.Empty;
			}
			if (Main_Form.PatientId > 0)
			{
				PatientController.Update(Main_Form.PatientId, patientDetails.PatCode, patientDetails.ChamberInfo, patientDetails.EntryDate, patientDetails.Gender, patientDetails.DoB, patientDetails.Age, patientDetails.First_Name, patientDetails.Last_Name, patientDetails.Address_1, patientDetails.Address_2, patientDetails.Address_3, patientDetails.Address_4, patientDetails.Address_5, patientDetails.Allergies, patientDetails.Allergies1, patientDetails.Phone, patientDetails.email, patientDetails.PatHistory, patientDetails.Diagnosis1, patientDetails.Diagnosis2, patientDetails.Diet, patientDetails.Occupation, patientDetails.CompanyName, patientDetails.Designation, patientDetails.NextDt, patientDetails.ProfilePic, patientDetails.DeActTag, patientDetails.DeActDate);
				MessageBox.Show("Details saved successfully.", Helpers.Caption, MessageBoxButtons.OK);
				Close();
			}
			else
			{
				Main_Form.PatientId = PatientController.Insert(patientDetails.PatCode, patientDetails.ChamberInfo, patientDetails.EntryDate, patientDetails.Gender, patientDetails.DoB, patientDetails.Age, patientDetails.First_Name, patientDetails.Last_Name, patientDetails.Address_1, patientDetails.Address_2, patientDetails.Address_3, patientDetails.Address_4, patientDetails.Address_5, patientDetails.Allergies, patientDetails.Allergies1, patientDetails.Phone, patientDetails.email, patientDetails.PatHistory, patientDetails.Diagnosis1, patientDetails.Diagnosis2, patientDetails.Diet, patientDetails.Occupation, patientDetails.CompanyName, patientDetails.Designation, patientDetails.NextDt, patientDetails.ProfilePic, patientDetails.DeActTag, patientDetails.DeActDate);
				MessageBox.Show("Details saved successfully.", Helpers.Caption, MessageBoxButtons.OK);
				OpenVisitEntry();
				Close();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnBrowsePic_Click(object sender, EventArgs e)
	{
		try
		{
			openPictureFile.Filter = "bmp(*.bmp)|*.bmp|png(*.png)|*.png|jpeg(*.jpg)|*.jpg|All files(*.*)|*.*";
			openPictureFile.ShowDialog();
			txtProfilePic.Text = openPictureFile.FileName;
			profilePic.ImageLocation = txtProfilePic.Text;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void OpenVisitEntry()
	{
		try
		{
			if (Main_Form.PatientId != -1)
			{
				if (!IsFormExists("frmVisitEntry"))
				{
					frmVisitEntry newform = new frmVisitEntry();
					newform.MdiParent = base.ParentForm;
					newform.Show();
				}
			}
			else
			{
				MessageBox.Show("There is problem in opening visit entry. Please use search to get patient and then to visit entry from.", Helpers.Caption, MessageBoxButtons.OK);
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
			if (base.Parent.HasChildren)
			{
				Form[] mdiChildren = base.ParentForm.MdiChildren;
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
		this.grpCurrentVisitDetails = new System.Windows.Forms.GroupBox();
		this.label21 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.mskdDoB = new System.Windows.Forms.MaskedTextBox();
		this.chkActive = new System.Windows.Forms.CheckBox();
		this.btnBrowsePic = new System.Windows.Forms.Button();
		this.grpHelp = new System.Windows.Forms.GroupBox();
		this.lblHelp = new System.Windows.Forms.Label();
		this.txtDiagnosis = new System.Windows.Forms.TextBox();
		this.lblDiagnosis = new System.Windows.Forms.Label();
		this.cmbDiet = new System.Windows.Forms.ComboBox();
		this.rdbFemale = new System.Windows.Forms.RadioButton();
		this.rdbMale = new System.Windows.Forms.RadioButton();
		this.txtPatHistory = new System.Windows.Forms.TextBox();
		this.label20 = new System.Windows.Forms.Label();
		this.txtProfilePic = new System.Windows.Forms.TextBox();
		this.label18 = new System.Windows.Forms.Label();
		this.txtDesignation = new System.Windows.Forms.TextBox();
		this.label19 = new System.Windows.Forms.Label();
		this.txtCompanyName = new System.Windows.Forms.TextBox();
		this.label16 = new System.Windows.Forms.Label();
		this.txtOccupation = new System.Windows.Forms.TextBox();
		this.label17 = new System.Windows.Forms.Label();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.label14 = new System.Windows.Forms.Label();
		this.txtPhone = new System.Windows.Forms.TextBox();
		this.label15 = new System.Windows.Forms.Label();
		this.txtAllergy2 = new System.Windows.Forms.TextBox();
		this.label12 = new System.Windows.Forms.Label();
		this.txtAllergy1 = new System.Windows.Forms.TextBox();
		this.label13 = new System.Windows.Forms.Label();
		this.txtAddress5 = new System.Windows.Forms.TextBox();
		this.label8 = new System.Windows.Forms.Label();
		this.txtAddress3 = new System.Windows.Forms.TextBox();
		this.label9 = new System.Windows.Forms.Label();
		this.txtAddress4 = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.txtAddress2 = new System.Windows.Forms.TextBox();
		this.label7 = new System.Windows.Forms.Label();
		this.txtAddress1 = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.txtLastName = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.txtFirstName = new System.Windows.Forms.TextBox();
		this.lblNewComplaint = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.openPictureFile = new System.Windows.Forms.OpenFileDialog();
		this.profilePic = new System.Windows.Forms.PictureBox();
		this.grpCurrentVisitDetails.SuspendLayout();
		this.grpHelp.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.profilePic).BeginInit();
		base.SuspendLayout();
		this.grpCurrentVisitDetails.Controls.Add(this.label21);
		this.grpCurrentVisitDetails.Controls.Add(this.label11);
		this.grpCurrentVisitDetails.Controls.Add(this.label10);
		this.grpCurrentVisitDetails.Controls.Add(this.mskdDoB);
		this.grpCurrentVisitDetails.Controls.Add(this.chkActive);
		this.grpCurrentVisitDetails.Controls.Add(this.btnBrowsePic);
		this.grpCurrentVisitDetails.Controls.Add(this.grpHelp);
		this.grpCurrentVisitDetails.Controls.Add(this.txtDiagnosis);
		this.grpCurrentVisitDetails.Controls.Add(this.lblDiagnosis);
		this.grpCurrentVisitDetails.Controls.Add(this.cmbDiet);
		this.grpCurrentVisitDetails.Controls.Add(this.rdbFemale);
		this.grpCurrentVisitDetails.Controls.Add(this.rdbMale);
		this.grpCurrentVisitDetails.Controls.Add(this.txtPatHistory);
		this.grpCurrentVisitDetails.Controls.Add(this.label20);
		this.grpCurrentVisitDetails.Controls.Add(this.txtProfilePic);
		this.grpCurrentVisitDetails.Controls.Add(this.label18);
		this.grpCurrentVisitDetails.Controls.Add(this.txtDesignation);
		this.grpCurrentVisitDetails.Controls.Add(this.label19);
		this.grpCurrentVisitDetails.Controls.Add(this.txtCompanyName);
		this.grpCurrentVisitDetails.Controls.Add(this.label16);
		this.grpCurrentVisitDetails.Controls.Add(this.txtOccupation);
		this.grpCurrentVisitDetails.Controls.Add(this.label17);
		this.grpCurrentVisitDetails.Controls.Add(this.txtEmail);
		this.grpCurrentVisitDetails.Controls.Add(this.label14);
		this.grpCurrentVisitDetails.Controls.Add(this.txtPhone);
		this.grpCurrentVisitDetails.Controls.Add(this.label15);
		this.grpCurrentVisitDetails.Controls.Add(this.txtAllergy2);
		this.grpCurrentVisitDetails.Controls.Add(this.label12);
		this.grpCurrentVisitDetails.Controls.Add(this.txtAllergy1);
		this.grpCurrentVisitDetails.Controls.Add(this.label13);
		this.grpCurrentVisitDetails.Controls.Add(this.txtAddress5);
		this.grpCurrentVisitDetails.Controls.Add(this.label8);
		this.grpCurrentVisitDetails.Controls.Add(this.txtAddress3);
		this.grpCurrentVisitDetails.Controls.Add(this.label9);
		this.grpCurrentVisitDetails.Controls.Add(this.txtAddress4);
		this.grpCurrentVisitDetails.Controls.Add(this.label6);
		this.grpCurrentVisitDetails.Controls.Add(this.txtAddress2);
		this.grpCurrentVisitDetails.Controls.Add(this.label7);
		this.grpCurrentVisitDetails.Controls.Add(this.txtAddress1);
		this.grpCurrentVisitDetails.Controls.Add(this.label5);
		this.grpCurrentVisitDetails.Controls.Add(this.label4);
		this.grpCurrentVisitDetails.Controls.Add(this.label3);
		this.grpCurrentVisitDetails.Controls.Add(this.label2);
		this.grpCurrentVisitDetails.Controls.Add(this.txtLastName);
		this.grpCurrentVisitDetails.Controls.Add(this.label1);
		this.grpCurrentVisitDetails.Controls.Add(this.txtFirstName);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewComplaint);
		this.grpCurrentVisitDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grpCurrentVisitDetails.ForeColor = System.Drawing.Color.Maroon;
		this.grpCurrentVisitDetails.Location = new System.Drawing.Point(6, 4);
		this.grpCurrentVisitDetails.Name = "grpCurrentVisitDetails";
		this.grpCurrentVisitDetails.Size = new System.Drawing.Size(615, 396);
		this.grpCurrentVisitDetails.TabIndex = 10;
		this.grpCurrentVisitDetails.TabStop = false;
		this.grpCurrentVisitDetails.Text = "Enter Patient's Information";
		this.label21.AutoSize = true;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.Color.Red;
		this.label21.Location = new System.Drawing.Point(77, 26);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(13, 16);
		this.label21.TabIndex = 96;
		this.label21.Text = "*";
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.ForeColor = System.Drawing.Color.Red;
		this.label11.Location = new System.Drawing.Point(377, 23);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(13, 16);
		this.label11.TabIndex = 95;
		this.label11.Text = "*";
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label10.ForeColor = System.Drawing.Color.Red;
		this.label10.Location = new System.Drawing.Point(356, 48);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(13, 16);
		this.label10.TabIndex = 94;
		this.label10.Text = "*";
		this.mskdDoB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.mskdDoB.Location = new System.Drawing.Point(99, 49);
		this.mskdDoB.Mask = "00/00/0000";
		this.mskdDoB.Name = "mskdDoB";
		this.mskdDoB.Size = new System.Drawing.Size(194, 22);
		this.mskdDoB.TabIndex = 3;
		this.mskdDoB.ValidatingType = typeof(System.DateTime);
		this.chkActive.AutoSize = true;
		this.chkActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.chkActive.ForeColor = System.Drawing.Color.Black;
		this.chkActive.Location = new System.Drawing.Point(413, 229);
		this.chkActive.Name = "chkActive";
		this.chkActive.Size = new System.Drawing.Size(154, 20);
		this.chkActive.TabIndex = 18;
		this.chkActive.Text = "Make Patient Inactive";
		this.chkActive.UseVisualStyleBackColor = true;
		this.btnBrowsePic.ForeColor = System.Drawing.Color.Black;
		this.btnBrowsePic.Location = new System.Drawing.Point(527, 296);
		this.btnBrowsePic.Name = "btnBrowsePic";
		this.btnBrowsePic.Size = new System.Drawing.Size(75, 23);
		this.btnBrowsePic.TabIndex = 20;
		this.btnBrowsePic.Text = "&Browse.....";
		this.btnBrowsePic.UseVisualStyleBackColor = true;
		this.btnBrowsePic.Click += new System.EventHandler(btnBrowsePic_Click);
		this.grpHelp.Controls.Add(this.lblHelp);
		this.grpHelp.Location = new System.Drawing.Point(6, 355);
		this.grpHelp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpHelp.Name = "grpHelp";
		this.grpHelp.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpHelp.Size = new System.Drawing.Size(605, 38);
		this.grpHelp.TabIndex = 90;
		this.grpHelp.TabStop = false;
		this.lblHelp.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblHelp.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.lblHelp.Location = new System.Drawing.Point(3, 14);
		this.lblHelp.Name = "lblHelp";
		this.lblHelp.Size = new System.Drawing.Size(958, 17);
		this.lblHelp.TabIndex = 0;
		this.lblHelp.Text = "Move cursor on different options to view help here.";
		this.txtDiagnosis.BackColor = System.Drawing.Color.LightGreen;
		this.txtDiagnosis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtDiagnosis.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtDiagnosis.ForeColor = System.Drawing.Color.Black;
		this.txtDiagnosis.Location = new System.Drawing.Point(99, 256);
		this.txtDiagnosis.Multiline = true;
		this.txtDiagnosis.Name = "txtDiagnosis";
		this.txtDiagnosis.ReadOnly = true;
		this.txtDiagnosis.Size = new System.Drawing.Size(508, 33);
		this.txtDiagnosis.TabIndex = 19;
		this.txtDiagnosis.Visible = false;
		this.txtDiagnosis.KeyDown += new System.Windows.Forms.KeyEventHandler(txtDiagnosis_KeyDown);
		this.lblDiagnosis.AutoSize = true;
		this.lblDiagnosis.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDiagnosis.ForeColor = System.Drawing.Color.Black;
		this.lblDiagnosis.Location = new System.Drawing.Point(8, 260);
		this.lblDiagnosis.Name = "lblDiagnosis";
		this.lblDiagnosis.Size = new System.Drawing.Size(65, 16);
		this.lblDiagnosis.TabIndex = 89;
		this.lblDiagnosis.Text = "Diagnosis";
		this.lblDiagnosis.Visible = false;
		this.cmbDiet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbDiet.FormattingEnabled = true;
		this.cmbDiet.Location = new System.Drawing.Point(411, 71);
		this.cmbDiet.Name = "cmbDiet";
		this.cmbDiet.Size = new System.Drawing.Size(196, 24);
		this.cmbDiet.TabIndex = 6;
		this.rdbFemale.AutoSize = true;
		this.rdbFemale.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.rdbFemale.ForeColor = System.Drawing.Color.Black;
		this.rdbFemale.Location = new System.Drawing.Point(478, 50);
		this.rdbFemale.Name = "rdbFemale";
		this.rdbFemale.Size = new System.Drawing.Size(72, 20);
		this.rdbFemale.TabIndex = 86;
		this.rdbFemale.Text = "Female";
		this.rdbFemale.UseVisualStyleBackColor = true;
		this.rdbMale.AutoSize = true;
		this.rdbMale.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.rdbMale.ForeColor = System.Drawing.Color.Black;
		this.rdbMale.Location = new System.Drawing.Point(415, 51);
		this.rdbMale.Name = "rdbMale";
		this.rdbMale.Size = new System.Drawing.Size(56, 20);
		this.rdbMale.TabIndex = 4;
		this.rdbMale.TabStop = true;
		this.rdbMale.Text = "Male";
		this.rdbMale.UseVisualStyleBackColor = true;
		this.txtPatHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPatHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPatHistory.ForeColor = System.Drawing.Color.Black;
		this.txtPatHistory.Location = new System.Drawing.Point(99, 258);
		this.txtPatHistory.Multiline = true;
		this.txtPatHistory.Name = "txtPatHistory";
		this.txtPatHistory.Size = new System.Drawing.Size(507, 31);
		this.txtPatHistory.TabIndex = 83;
		this.label20.AutoSize = true;
		this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label20.ForeColor = System.Drawing.Color.Black;
		this.label20.Location = new System.Drawing.Point(7, 261);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(94, 16);
		this.label20.TabIndex = 82;
		this.label20.Text = "Patient History";
		this.txtProfilePic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtProfilePic.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtProfilePic.ForeColor = System.Drawing.Color.Black;
		this.txtProfilePic.Location = new System.Drawing.Point(101, 297);
		this.txtProfilePic.Multiline = true;
		this.txtProfilePic.Name = "txtProfilePic";
		this.txtProfilePic.Size = new System.Drawing.Size(419, 22);
		this.txtProfilePic.TabIndex = 81;
		this.txtProfilePic.TabStop = false;
		this.label18.AutoSize = true;
		this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label18.ForeColor = System.Drawing.Color.Black;
		this.label18.Location = new System.Drawing.Point(7, 300);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(90, 16);
		this.label18.TabIndex = 80;
		this.label18.Text = "Profile Picture";
		this.txtDesignation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtDesignation.ForeColor = System.Drawing.Color.Black;
		this.txtDesignation.Location = new System.Drawing.Point(99, 231);
		this.txtDesignation.Multiline = true;
		this.txtDesignation.Name = "txtDesignation";
		this.txtDesignation.Size = new System.Drawing.Size(197, 20);
		this.txtDesignation.TabIndex = 17;
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label19.ForeColor = System.Drawing.Color.Black;
		this.label19.Location = new System.Drawing.Point(8, 234);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(80, 16);
		this.label19.TabIndex = 78;
		this.label19.Text = "Designation";
		this.txtCompanyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtCompanyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtCompanyName.ForeColor = System.Drawing.Color.Black;
		this.txtCompanyName.Location = new System.Drawing.Point(411, 205);
		this.txtCompanyName.Multiline = true;
		this.txtCompanyName.Name = "txtCompanyName";
		this.txtCompanyName.Size = new System.Drawing.Size(197, 20);
		this.txtCompanyName.TabIndex = 16;
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label16.ForeColor = System.Drawing.Color.Black;
		this.label16.Location = new System.Drawing.Point(307, 206);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(106, 16);
		this.label16.TabIndex = 76;
		this.label16.Text = "Company Name";
		this.txtOccupation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtOccupation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtOccupation.ForeColor = System.Drawing.Color.Black;
		this.txtOccupation.Location = new System.Drawing.Point(99, 206);
		this.txtOccupation.Multiline = true;
		this.txtOccupation.Name = "txtOccupation";
		this.txtOccupation.Size = new System.Drawing.Size(197, 20);
		this.txtOccupation.TabIndex = 15;
		this.label17.AutoSize = true;
		this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label17.ForeColor = System.Drawing.Color.Black;
		this.label17.Location = new System.Drawing.Point(8, 209);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(76, 16);
		this.label17.TabIndex = 74;
		this.label17.Text = "Occupation";
		this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtEmail.ForeColor = System.Drawing.Color.Black;
		this.txtEmail.Location = new System.Drawing.Point(411, 178);
		this.txtEmail.Multiline = true;
		this.txtEmail.Name = "txtEmail";
		this.txtEmail.Size = new System.Drawing.Size(197, 20);
		this.txtEmail.TabIndex = 14;
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label14.ForeColor = System.Drawing.Color.Black;
		this.label14.Location = new System.Drawing.Point(307, 179);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(42, 16);
		this.label14.TabIndex = 72;
		this.label14.Text = "Email";
		this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPhone.ForeColor = System.Drawing.Color.Black;
		this.txtPhone.Location = new System.Drawing.Point(98, 179);
		this.txtPhone.Multiline = true;
		this.txtPhone.Name = "txtPhone";
		this.txtPhone.Size = new System.Drawing.Size(197, 20);
		this.txtPhone.TabIndex = 13;
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label15.ForeColor = System.Drawing.Color.Black;
		this.label15.Location = new System.Drawing.Point(7, 182);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(47, 16);
		this.label15.TabIndex = 70;
		this.label15.Text = "Phone";
		this.txtAllergy2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtAllergy2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtAllergy2.ForeColor = System.Drawing.Color.Black;
		this.txtAllergy2.Location = new System.Drawing.Point(411, 153);
		this.txtAllergy2.Multiline = true;
		this.txtAllergy2.Name = "txtAllergy2";
		this.txtAllergy2.Size = new System.Drawing.Size(197, 20);
		this.txtAllergy2.TabIndex = 12;
		this.label12.AutoSize = true;
		this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label12.ForeColor = System.Drawing.Color.Black;
		this.label12.Location = new System.Drawing.Point(307, 154);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(60, 16);
		this.label12.TabIndex = 68;
		this.label12.Text = "Allergy 2";
		this.txtAllergy1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtAllergy1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtAllergy1.ForeColor = System.Drawing.Color.Black;
		this.txtAllergy1.Location = new System.Drawing.Point(98, 154);
		this.txtAllergy1.Multiline = true;
		this.txtAllergy1.Name = "txtAllergy1";
		this.txtAllergy1.Size = new System.Drawing.Size(197, 20);
		this.txtAllergy1.TabIndex = 11;
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label13.ForeColor = System.Drawing.Color.Black;
		this.label13.Location = new System.Drawing.Point(7, 157);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(60, 16);
		this.label13.TabIndex = 66;
		this.label13.Text = "Allergy 1";
		this.txtAddress5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtAddress5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtAddress5.ForeColor = System.Drawing.Color.Black;
		this.txtAddress5.Location = new System.Drawing.Point(411, 127);
		this.txtAddress5.Multiline = true;
		this.txtAddress5.Name = "txtAddress5";
		this.txtAddress5.Size = new System.Drawing.Size(197, 20);
		this.txtAddress5.TabIndex = 10;
		this.label8.AutoSize = true;
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.Color.Black;
		this.label8.Location = new System.Drawing.Point(307, 128);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(71, 16);
		this.label8.TabIndex = 60;
		this.label8.Text = "City / State";
		this.txtAddress3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtAddress3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtAddress3.ForeColor = System.Drawing.Color.Black;
		this.txtAddress3.Location = new System.Drawing.Point(98, 128);
		this.txtAddress3.Multiline = true;
		this.txtAddress3.Name = "txtAddress3";
		this.txtAddress3.Size = new System.Drawing.Size(197, 20);
		this.txtAddress3.TabIndex = 9;
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.Color.Black;
		this.label9.Location = new System.Drawing.Point(7, 131);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(54, 16);
		this.label9.TabIndex = 58;
		this.label9.Text = "Locality";
		this.txtAddress4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtAddress4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtAddress4.ForeColor = System.Drawing.Color.Black;
		this.txtAddress4.Location = new System.Drawing.Point(411, 102);
		this.txtAddress4.Multiline = true;
		this.txtAddress4.Name = "txtAddress4";
		this.txtAddress4.Size = new System.Drawing.Size(197, 20);
		this.txtAddress4.TabIndex = 8;
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.Color.Black;
		this.label6.Location = new System.Drawing.Point(307, 103);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(37, 16);
		this.label6.TabIndex = 56;
		this.label6.Text = "Area";
		this.txtAddress2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtAddress2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtAddress2.ForeColor = System.Drawing.Color.Black;
		this.txtAddress2.Location = new System.Drawing.Point(99, 103);
		this.txtAddress2.Multiline = true;
		this.txtAddress2.Name = "txtAddress2";
		this.txtAddress2.Size = new System.Drawing.Size(197, 20);
		this.txtAddress2.TabIndex = 7;
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.Color.Black;
		this.label7.Location = new System.Drawing.Point(8, 106);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(91, 16);
		this.label7.TabIndex = 54;
		this.label7.Text = "Sector / Block";
		this.txtAddress1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtAddress1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtAddress1.ForeColor = System.Drawing.Color.Black;
		this.txtAddress1.Location = new System.Drawing.Point(98, 78);
		this.txtAddress1.Multiline = true;
		this.txtAddress1.Name = "txtAddress1";
		this.txtAddress1.Size = new System.Drawing.Size(197, 20);
		this.txtAddress1.TabIndex = 5;
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.Color.Black;
		this.label5.Location = new System.Drawing.Point(9, 81);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(72, 16);
		this.label5.TabIndex = 52;
		this.label5.Text = "House No.";
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.Color.Black;
		this.label4.Location = new System.Drawing.Point(307, 78);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(32, 16);
		this.label4.TabIndex = 51;
		this.label4.Text = "Diet";
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.Color.Black;
		this.label3.Location = new System.Drawing.Point(307, 51);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(53, 16);
		this.label3.TabIndex = 50;
		this.label3.Text = "Gender";
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.Color.Black;
		this.label2.Location = new System.Drawing.Point(8, 55);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(80, 16);
		this.label2.TabIndex = 48;
		this.label2.Text = "Date of Birth";
		this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtLastName.ForeColor = System.Drawing.Color.Black;
		this.txtLastName.Location = new System.Drawing.Point(411, 23);
		this.txtLastName.Multiline = true;
		this.txtLastName.Name = "txtLastName";
		this.txtLastName.Size = new System.Drawing.Size(197, 20);
		this.txtLastName.TabIndex = 2;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.Black;
		this.label1.Location = new System.Drawing.Point(307, 24);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(73, 16);
		this.label1.TabIndex = 46;
		this.label1.Text = "Last Name";
		this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtFirstName.ForeColor = System.Drawing.Color.Black;
		this.txtFirstName.Location = new System.Drawing.Point(98, 24);
		this.txtFirstName.Multiline = true;
		this.txtFirstName.Name = "txtFirstName";
		this.txtFirstName.Size = new System.Drawing.Size(197, 20);
		this.txtFirstName.TabIndex = 1;
		this.lblNewComplaint.AutoSize = true;
		this.lblNewComplaint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewComplaint.ForeColor = System.Drawing.Color.Black;
		this.lblNewComplaint.Location = new System.Drawing.Point(7, 27);
		this.lblNewComplaint.Name = "lblNewComplaint";
		this.lblNewComplaint.Size = new System.Drawing.Size(73, 16);
		this.lblNewComplaint.TabIndex = 44;
		this.lblNewComplaint.Text = "First Name";
		this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSave.ForeColor = System.Drawing.Color.Black;
		this.btnSave.Location = new System.Drawing.Point(210, 333);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(87, 23);
		this.btnSave.TabIndex = 21;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.ForeColor = System.Drawing.Color.Black;
		this.btnCancel.Location = new System.Drawing.Point(311, 333);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(87, 23);
		this.btnCancel.TabIndex = 22;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.openPictureFile.FileName = "openFileDialog1";
		this.profilePic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.profilePic.Location = new System.Drawing.Point(625, 10);
		this.profilePic.Name = "profilePic";
		this.profilePic.Size = new System.Drawing.Size(128, 147);
		this.profilePic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.profilePic.TabIndex = 63;
		this.profilePic.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(756, 401);
		base.ControlBox = false;
		base.Controls.Add(this.profilePic);
		base.Controls.Add(this.btnSave);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.grpCurrentVisitDetails);
		base.Name = "frmPatientDetails";
		this.Text = "Patient Details";
		this.grpCurrentVisitDetails.ResumeLayout(false);
		this.grpCurrentVisitDetails.PerformLayout();
		this.grpHelp.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.profilePic).EndInit();
		base.ResumeLayout(false);
	}
}
