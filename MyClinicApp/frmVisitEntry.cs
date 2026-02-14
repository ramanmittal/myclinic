using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Popups;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp;

public class frmVisitEntry : Form
{
	private IContainer components = null;

	private GroupBox grpPatientInfo;

	private Label lblPatientName;

	private GroupBox grpTotalVisits;

	private Label lblAllergies1;

	private Label lblDoB;

	private GroupBox grpLastVisitInfo;

	private Label lblMedPrc;

	private Label lblVisitDate;

	private GroupBox grpCurrentVisitDetails;

	private TextBox txtWt;

	private Label lblNewWt;

	private Label lblNewBP;

	private TextBox txtRandom;

	private Label lblNewRandom;

	private TextBox txtPostP;

	private Label lblNewPostP;

	private TextBox txtFasting;

	private Label lblNewFastingPrc;

	private TextBox txtConsPrc;

	private Label lblNewConsPrc;

	private TextBox txtSugPrc;

	private Label lblNewSugPrc;

	private TextBox txtPatPrc;

	private Label lblNewPatPrc;

	private TextBox txtMedPrc;

	private Label lblNewMed;

	private TextBox txtNextCall;

	private Label lblNewNextCall;

	private TextBox txtComplaint;

	private Label lblNewComplaint;

	private TextBox txtInvestigations;

	private Label lblNewInvestigations;

	private TextBox txtComments;

	private Label lblNewComment;

	private DataGridView dgvVisits;

	private Label lblMainAddress;

	private Label lblAllergies2;

	private Label lblSugPrc;

	private Label lblInvestigations;

	private Label lblVisitNo;

	private Label lblPatPrc;

	private Label lblConsPrc;

	private Label lblNewMedicine;

	private TextBox txtMedicine;

	private Label lblComplaint;

	private PictureBox profilePic;

	private Label lblMedicine;

	private Label lblKentObservation;

	private Label label2;

	private Label label3;

	private Label label12;

	private Label label11;

	private Label label10;

	private Label label9;

	private Label label8;

	private Label label7;

	private Label label6;

	private Label label5;

	private Label label4;

	private Label label15;

	private Label label14;

	private Label label13;

	private Label lblGender;

	private Label lblAge;

	private Button btnCancel;

	private Button btnSave;

	private Button btnClear;

	private TextBox txtPatHistory;

	private TextBox txtConstitution;

	private Label lblPatHistory;

	private Label label1;

	private TextBox txtDiagnosis;

	private Label lblDiagnosis;

	private GroupBox grpHelp;

	private Label lblHelp;

	private TextBox txtKentObs;

	private Label lblKentObs;

	private Label label17;

	private Label lblRandom;

	private Label label16;

	private Label lblSugFasting;

	private Label label18;

	private Label label19;

	private Label lblBP;

	private Label lblPostP;

	private Label lblFasting;

	private Label lblWeight;

	private TextBox txtTemp;

	private Label label20;

	private Label lblHistoryAvailable;

	private Label lblComments;

	private Label label21;

	private Label lblTemp;

	private TextBox txtBP2;

	private Label lblBPslash;

	private TextBox txtBP1;

	private Label lblFirstVisit;

	private Label label22;

	private Label lblStatus;

	private ProgressBar pgStatus;

	private Button btnPrint;

	private ComboBox cmbPaymentMode;

	private Label lblModeofPayment;

	private Label lblBalanceAmount;

	private Label lblTotalAmount;

	private TextBox txtPaid;

	private Label lblAmountPaid;

	private Label lblPatid;

	private Label label25;

	private Label lblPaymentMode;

	private Label label23;

	private Label lblPaidAmount;

	private Label label24;

	private Label lblLastBalance;

	private Label label26;

	private Label lblTotalBalance;

	private PrescriptionPerVisitCollection prescripPerVisitCollection = new PrescriptionPerVisitCollection();

	private Patient patientDetails = new Patient();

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
		this.grpPatientInfo = new System.Windows.Forms.GroupBox();
		this.lblPatid = new System.Windows.Forms.Label();
		this.lblFirstVisit = new System.Windows.Forms.Label();
		this.label22 = new System.Windows.Forms.Label();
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
		this.grpTotalVisits = new System.Windows.Forms.GroupBox();
		this.dgvVisits = new System.Windows.Forms.DataGridView();
		this.grpLastVisitInfo = new System.Windows.Forms.GroupBox();
		this.label24 = new System.Windows.Forms.Label();
		this.lblLastBalance = new System.Windows.Forms.Label();
		this.label25 = new System.Windows.Forms.Label();
		this.lblPaymentMode = new System.Windows.Forms.Label();
		this.label23 = new System.Windows.Forms.Label();
		this.lblPaidAmount = new System.Windows.Forms.Label();
		this.lblVisitNo = new System.Windows.Forms.Label();
		this.label21 = new System.Windows.Forms.Label();
		this.lblTemp = new System.Windows.Forms.Label();
		this.label17 = new System.Windows.Forms.Label();
		this.lblRandom = new System.Windows.Forms.Label();
		this.label16 = new System.Windows.Forms.Label();
		this.lblSugFasting = new System.Windows.Forms.Label();
		this.label18 = new System.Windows.Forms.Label();
		this.label19 = new System.Windows.Forms.Label();
		this.lblBP = new System.Windows.Forms.Label();
		this.lblPostP = new System.Windows.Forms.Label();
		this.lblFasting = new System.Windows.Forms.Label();
		this.lblWeight = new System.Windows.Forms.Label();
		this.label12 = new System.Windows.Forms.Label();
		this.label11 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.label8 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.profilePic = new System.Windows.Forms.PictureBox();
		this.lblMedicine = new System.Windows.Forms.Label();
		this.lblKentObservation = new System.Windows.Forms.Label();
		this.lblComplaint = new System.Windows.Forms.Label();
		this.lblPatPrc = new System.Windows.Forms.Label();
		this.lblConsPrc = new System.Windows.Forms.Label();
		this.lblSugPrc = new System.Windows.Forms.Label();
		this.lblInvestigations = new System.Windows.Forms.Label();
		this.lblMedPrc = new System.Windows.Forms.Label();
		this.lblVisitDate = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.grpCurrentVisitDetails = new System.Windows.Forms.GroupBox();
		this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
		this.lblModeofPayment = new System.Windows.Forms.Label();
		this.lblBalanceAmount = new System.Windows.Forms.Label();
		this.lblTotalAmount = new System.Windows.Forms.Label();
		this.txtPaid = new System.Windows.Forms.TextBox();
		this.lblAmountPaid = new System.Windows.Forms.Label();
		this.txtPatHistory = new System.Windows.Forms.TextBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.txtBP2 = new System.Windows.Forms.TextBox();
		this.lblBPslash = new System.Windows.Forms.Label();
		this.txtBP1 = new System.Windows.Forms.TextBox();
		this.lblHistoryAvailable = new System.Windows.Forms.Label();
		this.txtTemp = new System.Windows.Forms.TextBox();
		this.label20 = new System.Windows.Forms.Label();
		this.txtKentObs = new System.Windows.Forms.TextBox();
		this.lblKentObs = new System.Windows.Forms.Label();
		this.txtDiagnosis = new System.Windows.Forms.TextBox();
		this.lblDiagnosis = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnClear = new System.Windows.Forms.Button();
		this.txtConstitution = new System.Windows.Forms.TextBox();
		this.lblPatHistory = new System.Windows.Forms.Label();
		this.lblNewMedicine = new System.Windows.Forms.Label();
		this.txtMedicine = new System.Windows.Forms.TextBox();
		this.txtInvestigations = new System.Windows.Forms.TextBox();
		this.lblNewInvestigations = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.lblNewComment = new System.Windows.Forms.Label();
		this.txtComplaint = new System.Windows.Forms.TextBox();
		this.lblNewComplaint = new System.Windows.Forms.Label();
		this.txtWt = new System.Windows.Forms.TextBox();
		this.lblNewWt = new System.Windows.Forms.Label();
		this.lblNewBP = new System.Windows.Forms.Label();
		this.txtRandom = new System.Windows.Forms.TextBox();
		this.lblNewRandom = new System.Windows.Forms.Label();
		this.txtPostP = new System.Windows.Forms.TextBox();
		this.lblNewPostP = new System.Windows.Forms.Label();
		this.txtFasting = new System.Windows.Forms.TextBox();
		this.lblNewFastingPrc = new System.Windows.Forms.Label();
		this.txtConsPrc = new System.Windows.Forms.TextBox();
		this.lblNewConsPrc = new System.Windows.Forms.Label();
		this.txtSugPrc = new System.Windows.Forms.TextBox();
		this.lblNewSugPrc = new System.Windows.Forms.Label();
		this.txtPatPrc = new System.Windows.Forms.TextBox();
		this.lblNewPatPrc = new System.Windows.Forms.Label();
		this.txtMedPrc = new System.Windows.Forms.TextBox();
		this.lblNewMed = new System.Windows.Forms.Label();
		this.txtNextCall = new System.Windows.Forms.TextBox();
		this.lblNewNextCall = new System.Windows.Forms.Label();
		this.grpHelp = new System.Windows.Forms.GroupBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.pgStatus = new System.Windows.Forms.ProgressBar();
		this.lblHelp = new System.Windows.Forms.Label();
		this.label26 = new System.Windows.Forms.Label();
		this.lblTotalBalance = new System.Windows.Forms.Label();
		this.grpPatientInfo.SuspendLayout();
		this.grpTotalVisits.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvVisits).BeginInit();
		this.grpLastVisitInfo.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.profilePic).BeginInit();
		this.grpCurrentVisitDetails.SuspendLayout();
		this.grpHelp.SuspendLayout();
		base.SuspendLayout();
		this.grpPatientInfo.BackColor = System.Drawing.Color.LightYellow;
		this.grpPatientInfo.Controls.Add(this.lblPatid);
		this.grpPatientInfo.Controls.Add(this.lblFirstVisit);
		this.grpPatientInfo.Controls.Add(this.label22);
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
		this.grpPatientInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpPatientInfo.ForeColor = System.Drawing.Color.Maroon;
		this.grpPatientInfo.Location = new System.Drawing.Point(12, -1);
		this.grpPatientInfo.Name = "grpPatientInfo";
		this.grpPatientInfo.Size = new System.Drawing.Size(252, 122);
		this.grpPatientInfo.TabIndex = 1;
		this.grpPatientInfo.TabStop = false;
		this.grpPatientInfo.Text = "Patient Details";
		this.lblPatid.AutoSize = true;
		this.lblPatid.Dock = System.Windows.Forms.DockStyle.Right;
		this.lblPatid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPatid.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblPatid.Location = new System.Drawing.Point(228, 18);
		this.lblPatid.Name = "lblPatid";
		this.lblPatid.Size = new System.Drawing.Size(21, 16);
		this.lblPatid.TabIndex = 39;
		this.lblPatid.Text = "ID";
		this.lblFirstVisit.AutoSize = true;
		this.lblFirstVisit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFirstVisit.ForeColor = System.Drawing.SystemColors.ControlText;
		this.lblFirstVisit.Location = new System.Drawing.Point(170, 101);
		this.lblFirstVisit.Name = "lblFirstVisit";
		this.lblFirstVisit.Size = new System.Drawing.Size(0, 16);
		this.lblFirstVisit.TabIndex = 38;
		this.label22.AutoSize = true;
		this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label22.ForeColor = System.Drawing.Color.Blue;
		this.label22.Location = new System.Drawing.Point(106, 101);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(70, 16);
		this.label22.TabIndex = 37;
		this.label22.Text = "First Visit : ";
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
		this.grpTotalVisits.Controls.Add(this.dgvVisits);
		this.grpTotalVisits.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.grpTotalVisits.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grpTotalVisits.ForeColor = System.Drawing.Color.Maroon;
		this.grpTotalVisits.Location = new System.Drawing.Point(271, -1);
		this.grpTotalVisits.Name = "grpTotalVisits";
		this.grpTotalVisits.Size = new System.Drawing.Size(818, 204);
		this.grpTotalVisits.TabIndex = 7;
		this.grpTotalVisits.TabStop = false;
		this.grpTotalVisits.Text = "Total Visits";
		dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvVisits.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
		this.dgvVisits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvVisits.Location = new System.Drawing.Point(10, 19);
		this.dgvVisits.MultiSelect = false;
		this.dgvVisits.Name = "dgvVisits";
		this.dgvVisits.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvVisits.RowsDefaultCellStyle = dataGridViewCellStyle2;
		this.dgvVisits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvVisits.Size = new System.Drawing.Size(796, 182);
		this.dgvVisits.TabIndex = 0;
		this.dgvVisits.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvVisits_CellContentClick);
		this.dgvVisits.SelectionChanged += new System.EventHandler(dgvVisits_SelectionChanged);
		this.dgvVisits.DoubleClick += new System.EventHandler(dgvVisits_DoubleClick);
		this.grpLastVisitInfo.BackColor = System.Drawing.Color.LightCyan;
		this.grpLastVisitInfo.Controls.Add(this.label26);
		this.grpLastVisitInfo.Controls.Add(this.lblTotalBalance);
		this.grpLastVisitInfo.Controls.Add(this.label24);
		this.grpLastVisitInfo.Controls.Add(this.lblLastBalance);
		this.grpLastVisitInfo.Controls.Add(this.label25);
		this.grpLastVisitInfo.Controls.Add(this.lblPaymentMode);
		this.grpLastVisitInfo.Controls.Add(this.label23);
		this.grpLastVisitInfo.Controls.Add(this.lblPaidAmount);
		this.grpLastVisitInfo.Controls.Add(this.lblVisitNo);
		this.grpLastVisitInfo.Controls.Add(this.label21);
		this.grpLastVisitInfo.Controls.Add(this.lblTemp);
		this.grpLastVisitInfo.Controls.Add(this.label17);
		this.grpLastVisitInfo.Controls.Add(this.lblRandom);
		this.grpLastVisitInfo.Controls.Add(this.label16);
		this.grpLastVisitInfo.Controls.Add(this.lblSugFasting);
		this.grpLastVisitInfo.Controls.Add(this.label18);
		this.grpLastVisitInfo.Controls.Add(this.label19);
		this.grpLastVisitInfo.Controls.Add(this.lblBP);
		this.grpLastVisitInfo.Controls.Add(this.lblPostP);
		this.grpLastVisitInfo.Controls.Add(this.lblFasting);
		this.grpLastVisitInfo.Controls.Add(this.lblWeight);
		this.grpLastVisitInfo.Controls.Add(this.label12);
		this.grpLastVisitInfo.Controls.Add(this.label11);
		this.grpLastVisitInfo.Controls.Add(this.label10);
		this.grpLastVisitInfo.Controls.Add(this.label9);
		this.grpLastVisitInfo.Controls.Add(this.label8);
		this.grpLastVisitInfo.Controls.Add(this.label7);
		this.grpLastVisitInfo.Controls.Add(this.label5);
		this.grpLastVisitInfo.Controls.Add(this.label4);
		this.grpLastVisitInfo.Controls.Add(this.label3);
		this.grpLastVisitInfo.Controls.Add(this.label2);
		this.grpLastVisitInfo.Controls.Add(this.profilePic);
		this.grpLastVisitInfo.Controls.Add(this.lblMedicine);
		this.grpLastVisitInfo.Controls.Add(this.lblKentObservation);
		this.grpLastVisitInfo.Controls.Add(this.lblComplaint);
		this.grpLastVisitInfo.Controls.Add(this.lblPatPrc);
		this.grpLastVisitInfo.Controls.Add(this.lblConsPrc);
		this.grpLastVisitInfo.Controls.Add(this.lblSugPrc);
		this.grpLastVisitInfo.Controls.Add(this.lblInvestigations);
		this.grpLastVisitInfo.Controls.Add(this.lblMedPrc);
		this.grpLastVisitInfo.Controls.Add(this.lblVisitDate);
		this.grpLastVisitInfo.Controls.Add(this.lblComments);
		this.grpLastVisitInfo.Controls.Add(this.label6);
		this.grpLastVisitInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.grpLastVisitInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpLastVisitInfo.ForeColor = System.Drawing.Color.Maroon;
		this.grpLastVisitInfo.Location = new System.Drawing.Point(12, 121);
		this.grpLastVisitInfo.Name = "grpLastVisitInfo";
		this.grpLastVisitInfo.Size = new System.Drawing.Size(249, 387);
		this.grpLastVisitInfo.TabIndex = 8;
		this.grpLastVisitInfo.TabStop = false;
		this.grpLastVisitInfo.Text = "Last Visit Info.";
		this.label24.AutoSize = true;
		this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label24.ForeColor = System.Drawing.Color.Blue;
		this.label24.Location = new System.Drawing.Point(137, 335);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(61, 16);
		this.label24.TabIndex = 48;
		this.label24.Text = "Balance:";
		this.lblLastBalance.AutoSize = true;
		this.lblLastBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblLastBalance.ForeColor = System.Drawing.Color.Black;
		this.lblLastBalance.Location = new System.Drawing.Point(201, 335);
		this.lblLastBalance.Name = "lblLastBalance";
		this.lblLastBalance.Size = new System.Drawing.Size(11, 16);
		this.lblLastBalance.TabIndex = 47;
		this.lblLastBalance.Text = ".";
		this.label25.AutoSize = true;
		this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label25.ForeColor = System.Drawing.Color.Blue;
		this.label25.Location = new System.Drawing.Point(137, 369);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(49, 16);
		this.label25.TabIndex = 46;
		this.label25.Text = "Mode :";
		this.lblPaymentMode.AutoSize = true;
		this.lblPaymentMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPaymentMode.ForeColor = System.Drawing.Color.Black;
		this.lblPaymentMode.Location = new System.Drawing.Point(201, 369);
		this.lblPaymentMode.Name = "lblPaymentMode";
		this.lblPaymentMode.Size = new System.Drawing.Size(11, 16);
		this.lblPaymentMode.TabIndex = 45;
		this.lblPaymentMode.Text = ".";
		this.label23.AutoSize = true;
		this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label23.ForeColor = System.Drawing.Color.Blue;
		this.label23.Location = new System.Drawing.Point(137, 321);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(42, 16);
		this.label23.TabIndex = 44;
		this.label23.Text = "Paid :";
		this.lblPaidAmount.AutoSize = true;
		this.lblPaidAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPaidAmount.ForeColor = System.Drawing.Color.Black;
		this.lblPaidAmount.Location = new System.Drawing.Point(201, 321);
		this.lblPaidAmount.Name = "lblPaidAmount";
		this.lblPaidAmount.Size = new System.Drawing.Size(11, 16);
		this.lblPaidAmount.TabIndex = 43;
		this.lblPaidAmount.Text = ".";
		this.lblVisitNo.BackColor = System.Drawing.Color.LightBlue;
		this.lblVisitNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVisitNo.ForeColor = System.Drawing.Color.Black;
		this.lblVisitNo.Location = new System.Drawing.Point(216, 18);
		this.lblVisitNo.Name = "lblVisitNo";
		this.lblVisitNo.Size = new System.Drawing.Size(36, 16);
		this.lblVisitNo.TabIndex = 14;
		this.label21.AutoSize = true;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.Color.Blue;
		this.label21.Location = new System.Drawing.Point(137, 198);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(53, 16);
		this.label21.TabIndex = 42;
		this.label21.Text = "Temp : ";
		this.lblTemp.AutoSize = true;
		this.lblTemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTemp.ForeColor = System.Drawing.Color.Black;
		this.lblTemp.Location = new System.Drawing.Point(201, 198);
		this.lblTemp.Name = "lblTemp";
		this.lblTemp.Size = new System.Drawing.Size(11, 16);
		this.lblTemp.TabIndex = 41;
		this.lblTemp.Text = ".";
		this.label17.AutoSize = true;
		this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label17.ForeColor = System.Drawing.Color.Blue;
		this.label17.Location = new System.Drawing.Point(138, 245);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(66, 16);
		this.label17.TabIndex = 40;
		this.label17.Text = "Random :";
		this.lblRandom.AutoSize = true;
		this.lblRandom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblRandom.ForeColor = System.Drawing.Color.Black;
		this.lblRandom.Location = new System.Drawing.Point(202, 245);
		this.lblRandom.Name = "lblRandom";
		this.lblRandom.Size = new System.Drawing.Size(11, 16);
		this.lblRandom.TabIndex = 39;
		this.lblRandom.Text = ".";
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label16.ForeColor = System.Drawing.Color.Blue;
		this.label16.Location = new System.Drawing.Point(138, 228);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(38, 16);
		this.label16.TabIndex = 38;
		this.label16.Text = "P.P. :";
		this.lblSugFasting.AutoSize = true;
		this.lblSugFasting.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSugFasting.ForeColor = System.Drawing.Color.Blue;
		this.lblSugFasting.Location = new System.Drawing.Point(138, 212);
		this.lblSugFasting.Name = "lblSugFasting";
		this.lblSugFasting.Size = new System.Drawing.Size(58, 16);
		this.lblSugFasting.TabIndex = 37;
		this.lblSugFasting.Text = "Fasting :";
		this.label18.AutoSize = true;
		this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label18.ForeColor = System.Drawing.Color.Blue;
		this.label18.Location = new System.Drawing.Point(138, 170);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(41, 16);
		this.label18.TabIndex = 36;
		this.label18.Text = "B.P. : ";
		this.label19.AutoSize = true;
		this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label19.ForeColor = System.Drawing.Color.Blue;
		this.label19.Location = new System.Drawing.Point(138, 184);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(33, 16);
		this.label19.TabIndex = 35;
		this.label19.Text = "Wt. :";
		this.lblBP.AutoSize = true;
		this.lblBP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBP.ForeColor = System.Drawing.Color.Black;
		this.lblBP.Location = new System.Drawing.Point(202, 170);
		this.lblBP.Name = "lblBP";
		this.lblBP.Size = new System.Drawing.Size(11, 16);
		this.lblBP.TabIndex = 34;
		this.lblBP.Text = ".";
		this.lblPostP.AutoSize = true;
		this.lblPostP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPostP.ForeColor = System.Drawing.Color.Black;
		this.lblPostP.Location = new System.Drawing.Point(202, 228);
		this.lblPostP.Name = "lblPostP";
		this.lblPostP.Size = new System.Drawing.Size(11, 16);
		this.lblPostP.TabIndex = 33;
		this.lblPostP.Text = ".";
		this.lblFasting.AutoSize = true;
		this.lblFasting.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFasting.ForeColor = System.Drawing.Color.Black;
		this.lblFasting.Location = new System.Drawing.Point(202, 212);
		this.lblFasting.Name = "lblFasting";
		this.lblFasting.Size = new System.Drawing.Size(11, 16);
		this.lblFasting.TabIndex = 32;
		this.lblFasting.Text = ".";
		this.lblWeight.AutoSize = true;
		this.lblWeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblWeight.ForeColor = System.Drawing.Color.Black;
		this.lblWeight.Location = new System.Drawing.Point(202, 184);
		this.lblWeight.Name = "lblWeight";
		this.lblWeight.Size = new System.Drawing.Size(11, 16);
		this.lblWeight.TabIndex = 31;
		this.lblWeight.Text = ".";
		this.label12.AutoSize = true;
		this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label12.ForeColor = System.Drawing.Color.Blue;
		this.label12.Location = new System.Drawing.Point(137, 306);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(45, 16);
		this.label12.TabIndex = 30;
		this.label12.Text = "Cons :";
		this.label11.AutoSize = true;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.ForeColor = System.Drawing.Color.Blue;
		this.label11.Location = new System.Drawing.Point(137, 290);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(38, 16);
		this.label11.TabIndex = 29;
		this.label11.Text = "Sug :";
		this.label10.AutoSize = true;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label10.ForeColor = System.Drawing.Color.Blue;
		this.label10.Location = new System.Drawing.Point(138, 277);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(37, 16);
		this.label10.TabIndex = 28;
		this.label10.Text = "Pat : ";
		this.label9.AutoSize = true;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.Color.Blue;
		this.label9.Location = new System.Drawing.Point(138, 261);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(41, 16);
		this.label9.TabIndex = 27;
		this.label9.Text = "Med :";
		this.label8.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
		this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.Color.Blue;
		this.label8.Location = new System.Drawing.Point(3, 83);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(246, 16);
		this.label8.TabIndex = 26;
		this.label8.Text = "Medicine and Dosage";
		this.label7.AutoSize = true;
		this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.Color.Blue;
		this.label7.Location = new System.Drawing.Point(3, 179);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(126, 16);
		this.label7.TabIndex = 25;
		this.label7.Text = "Kent Observation";
		this.label5.BackColor = System.Drawing.Color.FromArgb(192, 192, 255);
		this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.Color.Blue;
		this.label5.Location = new System.Drawing.Point(3, 122);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(245, 16);
		this.label5.TabIndex = 23;
		this.label5.Text = "Investigations";
		this.label4.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
		this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.Color.Blue;
		this.label4.Location = new System.Drawing.Point(3, 34);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(246, 16);
		this.label4.TabIndex = 22;
		this.label4.Text = "Complaints";
		this.label3.BackColor = System.Drawing.Color.LightBlue;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.Color.Blue;
		this.label3.Location = new System.Drawing.Point(193, 18);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(28, 15);
		this.label3.TabIndex = 21;
		this.label3.Text = "No";
		this.label2.BackColor = System.Drawing.Color.LightBlue;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.Color.Blue;
		this.label2.Location = new System.Drawing.Point(3, 17);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(75, 16);
		this.label2.TabIndex = 20;
		this.label2.Text = "Visit Date";
		this.profilePic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.profilePic.Location = new System.Drawing.Point(7, 223);
		this.profilePic.Name = "profilePic";
		this.profilePic.Size = new System.Drawing.Size(128, 160);
		this.profilePic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.profilePic.TabIndex = 19;
		this.profilePic.TabStop = false;
		this.lblMedicine.AutoEllipsis = true;
		this.lblMedicine.BackColor = System.Drawing.Color.FromArgb(128, 255, 128);
		this.lblMedicine.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMedicine.ForeColor = System.Drawing.Color.Black;
		this.lblMedicine.Location = new System.Drawing.Point(3, 99);
		this.lblMedicine.Name = "lblMedicine";
		this.lblMedicine.Size = new System.Drawing.Size(246, 22);
		this.lblMedicine.TabIndex = 18;
		this.lblKentObservation.AutoEllipsis = true;
		this.lblKentObservation.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblKentObservation.ForeColor = System.Drawing.Color.Black;
		this.lblKentObservation.Location = new System.Drawing.Point(3, 195);
		this.lblKentObservation.Name = "lblKentObservation";
		this.lblKentObservation.Size = new System.Drawing.Size(132, 26);
		this.lblKentObservation.TabIndex = 17;
		this.lblComplaint.AutoEllipsis = true;
		this.lblComplaint.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
		this.lblComplaint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblComplaint.ForeColor = System.Drawing.Color.Black;
		this.lblComplaint.Location = new System.Drawing.Point(3, 50);
		this.lblComplaint.Name = "lblComplaint";
		this.lblComplaint.Size = new System.Drawing.Size(246, 42);
		this.lblComplaint.TabIndex = 16;
		this.lblPatPrc.AutoSize = true;
		this.lblPatPrc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPatPrc.ForeColor = System.Drawing.Color.Black;
		this.lblPatPrc.Location = new System.Drawing.Point(202, 277);
		this.lblPatPrc.Name = "lblPatPrc";
		this.lblPatPrc.Size = new System.Drawing.Size(11, 16);
		this.lblPatPrc.TabIndex = 12;
		this.lblPatPrc.Text = ".";
		this.lblConsPrc.AutoSize = true;
		this.lblConsPrc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblConsPrc.ForeColor = System.Drawing.Color.Black;
		this.lblConsPrc.Location = new System.Drawing.Point(201, 306);
		this.lblConsPrc.Name = "lblConsPrc";
		this.lblConsPrc.Size = new System.Drawing.Size(11, 16);
		this.lblConsPrc.TabIndex = 11;
		this.lblConsPrc.Text = ".";
		this.lblSugPrc.AutoSize = true;
		this.lblSugPrc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSugPrc.ForeColor = System.Drawing.Color.Black;
		this.lblSugPrc.Location = new System.Drawing.Point(201, 290);
		this.lblSugPrc.Name = "lblSugPrc";
		this.lblSugPrc.Size = new System.Drawing.Size(11, 16);
		this.lblSugPrc.TabIndex = 10;
		this.lblSugPrc.Text = ".";
		this.lblInvestigations.AutoEllipsis = true;
		this.lblInvestigations.BackColor = System.Drawing.Color.FromArgb(192, 192, 255);
		this.lblInvestigations.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblInvestigations.ForeColor = System.Drawing.Color.Black;
		this.lblInvestigations.Location = new System.Drawing.Point(3, 139);
		this.lblInvestigations.Name = "lblInvestigations";
		this.lblInvestigations.Size = new System.Drawing.Size(245, 31);
		this.lblInvestigations.TabIndex = 9;
		this.lblMedPrc.AutoSize = true;
		this.lblMedPrc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMedPrc.ForeColor = System.Drawing.Color.Black;
		this.lblMedPrc.Location = new System.Drawing.Point(202, 261);
		this.lblMedPrc.Name = "lblMedPrc";
		this.lblMedPrc.Size = new System.Drawing.Size(11, 16);
		this.lblMedPrc.TabIndex = 7;
		this.lblMedPrc.Text = ".";
		this.lblVisitDate.BackColor = System.Drawing.Color.LightBlue;
		this.lblVisitDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVisitDate.ForeColor = System.Drawing.Color.Black;
		this.lblVisitDate.Location = new System.Drawing.Point(75, 18);
		this.lblVisitDate.Name = "lblVisitDate";
		this.lblVisitDate.Size = new System.Drawing.Size(123, 16);
		this.lblVisitDate.TabIndex = 2;
		this.lblComments.AutoEllipsis = true;
		this.lblComments.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblComments.ForeColor = System.Drawing.Color.Black;
		this.lblComments.Location = new System.Drawing.Point(5, 356);
		this.lblComments.Name = "lblComments";
		this.lblComments.Size = new System.Drawing.Size(149, 23);
		this.lblComments.TabIndex = 15;
		this.lblComments.Text = "This section is for comments whicha re believed to be more than the Investigations";
		this.lblComments.Visible = false;
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
		this.label6.Location = new System.Drawing.Point(13, 327);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(72, 16);
		this.label6.TabIndex = 24;
		this.label6.Text = "Comments";
		this.grpCurrentVisitDetails.Controls.Add(this.cmbPaymentMode);
		this.grpCurrentVisitDetails.Controls.Add(this.lblModeofPayment);
		this.grpCurrentVisitDetails.Controls.Add(this.lblBalanceAmount);
		this.grpCurrentVisitDetails.Controls.Add(this.lblTotalAmount);
		this.grpCurrentVisitDetails.Controls.Add(this.txtPaid);
		this.grpCurrentVisitDetails.Controls.Add(this.lblAmountPaid);
		this.grpCurrentVisitDetails.Controls.Add(this.txtPatHistory);
		this.grpCurrentVisitDetails.Controls.Add(this.btnPrint);
		this.grpCurrentVisitDetails.Controls.Add(this.txtBP2);
		this.grpCurrentVisitDetails.Controls.Add(this.lblBPslash);
		this.grpCurrentVisitDetails.Controls.Add(this.txtBP1);
		this.grpCurrentVisitDetails.Controls.Add(this.lblHistoryAvailable);
		this.grpCurrentVisitDetails.Controls.Add(this.txtTemp);
		this.grpCurrentVisitDetails.Controls.Add(this.label20);
		this.grpCurrentVisitDetails.Controls.Add(this.txtKentObs);
		this.grpCurrentVisitDetails.Controls.Add(this.lblKentObs);
		this.grpCurrentVisitDetails.Controls.Add(this.txtDiagnosis);
		this.grpCurrentVisitDetails.Controls.Add(this.lblDiagnosis);
		this.grpCurrentVisitDetails.Controls.Add(this.label1);
		this.grpCurrentVisitDetails.Controls.Add(this.btnCancel);
		this.grpCurrentVisitDetails.Controls.Add(this.btnSave);
		this.grpCurrentVisitDetails.Controls.Add(this.btnClear);
		this.grpCurrentVisitDetails.Controls.Add(this.txtConstitution);
		this.grpCurrentVisitDetails.Controls.Add(this.lblPatHistory);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewMedicine);
		this.grpCurrentVisitDetails.Controls.Add(this.txtMedicine);
		this.grpCurrentVisitDetails.Controls.Add(this.txtInvestigations);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewInvestigations);
		this.grpCurrentVisitDetails.Controls.Add(this.txtComments);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewComment);
		this.grpCurrentVisitDetails.Controls.Add(this.txtComplaint);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewComplaint);
		this.grpCurrentVisitDetails.Controls.Add(this.txtWt);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewWt);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewBP);
		this.grpCurrentVisitDetails.Controls.Add(this.txtRandom);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewRandom);
		this.grpCurrentVisitDetails.Controls.Add(this.txtPostP);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewPostP);
		this.grpCurrentVisitDetails.Controls.Add(this.txtFasting);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewFastingPrc);
		this.grpCurrentVisitDetails.Controls.Add(this.txtConsPrc);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewConsPrc);
		this.grpCurrentVisitDetails.Controls.Add(this.txtSugPrc);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewSugPrc);
		this.grpCurrentVisitDetails.Controls.Add(this.txtPatPrc);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewPatPrc);
		this.grpCurrentVisitDetails.Controls.Add(this.txtMedPrc);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewMed);
		this.grpCurrentVisitDetails.Controls.Add(this.txtNextCall);
		this.grpCurrentVisitDetails.Controls.Add(this.lblNewNextCall);
		this.grpCurrentVisitDetails.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grpCurrentVisitDetails.ForeColor = System.Drawing.Color.Maroon;
		this.grpCurrentVisitDetails.Location = new System.Drawing.Point(269, 205);
		this.grpCurrentVisitDetails.Name = "grpCurrentVisitDetails";
		this.grpCurrentVisitDetails.Size = new System.Drawing.Size(820, 278);
		this.grpCurrentVisitDetails.TabIndex = 9;
		this.grpCurrentVisitDetails.TabStop = false;
		this.grpCurrentVisitDetails.Text = "Current Visit Details";
		this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPaymentMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cmbPaymentMode.FormattingEnabled = true;
		this.cmbPaymentMode.Location = new System.Drawing.Point(629, 156);
		this.cmbPaymentMode.Name = "cmbPaymentMode";
		this.cmbPaymentMode.Size = new System.Drawing.Size(93, 24);
		this.cmbPaymentMode.TabIndex = 13;
		this.lblModeofPayment.AutoSize = true;
		this.lblModeofPayment.Font = new System.Drawing.Font("Arial", 9f);
		this.lblModeofPayment.ForeColor = System.Drawing.Color.Black;
		this.lblModeofPayment.Location = new System.Drawing.Point(570, 159);
		this.lblModeofPayment.Name = "lblModeofPayment";
		this.lblModeofPayment.Size = new System.Drawing.Size(60, 15);
		this.lblModeofPayment.TabIndex = 92;
		this.lblModeofPayment.Text = "Pay Mode";
		this.lblBalanceAmount.AutoSize = true;
		this.lblBalanceAmount.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBalanceAmount.ForeColor = System.Drawing.Color.Black;
		this.lblBalanceAmount.Location = new System.Drawing.Point(639, 183);
		this.lblBalanceAmount.Name = "lblBalanceAmount";
		this.lblBalanceAmount.Size = new System.Drawing.Size(74, 16);
		this.lblBalanceAmount.TabIndex = 91;
		this.lblBalanceAmount.Text = "Balance : 0";
		this.lblTotalAmount.AutoSize = true;
		this.lblTotalAmount.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTotalAmount.ForeColor = System.Drawing.Color.Black;
		this.lblTotalAmount.Location = new System.Drawing.Point(570, 183);
		this.lblTotalAmount.Name = "lblTotalAmount";
		this.lblTotalAmount.Size = new System.Drawing.Size(54, 16);
		this.lblTotalAmount.TabIndex = 90;
		this.lblTotalAmount.Text = "Total : 0";
		this.txtPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPaid.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPaid.ForeColor = System.Drawing.Color.Black;
		this.txtPaid.Location = new System.Drawing.Point(629, 129);
		this.txtPaid.Multiline = true;
		this.txtPaid.Name = "txtPaid";
		this.txtPaid.Size = new System.Drawing.Size(71, 20);
		this.txtPaid.TabIndex = 12;
		this.txtPaid.Leave += new System.EventHandler(txtPaid_Leave);
		this.lblAmountPaid.AutoSize = true;
		this.lblAmountPaid.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAmountPaid.ForeColor = System.Drawing.Color.Black;
		this.lblAmountPaid.Location = new System.Drawing.Point(570, 135);
		this.lblAmountPaid.Name = "lblAmountPaid";
		this.lblAmountPaid.Size = new System.Drawing.Size(34, 16);
		this.lblAmountPaid.TabIndex = 89;
		this.lblAmountPaid.Text = "Paid";
		this.txtPatHistory.BackColor = System.Drawing.SystemColors.Window;
		this.txtPatHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPatHistory.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPatHistory.ForeColor = System.Drawing.Color.Black;
		this.txtPatHistory.Location = new System.Drawing.Point(90, 207);
		this.txtPatHistory.Multiline = true;
		this.txtPatHistory.Name = "txtPatHistory";
		this.txtPatHistory.Size = new System.Drawing.Size(628, 21);
		this.txtPatHistory.TabIndex = 6;
		this.txtPatHistory.KeyDown += new System.Windows.Forms.KeyEventHandler(txtPatHistory_KeyDown);
		this.btnPrint.ForeColor = System.Drawing.Color.Black;
		this.btnPrint.Location = new System.Drawing.Point(731, 247);
		this.btnPrint.Name = "btnPrint";
		this.btnPrint.Size = new System.Drawing.Size(86, 23);
		this.btnPrint.TabIndex = 24;
		this.btnPrint.Text = "&Print";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.btnPrint.Click += new System.EventHandler(btnPrint_Click);
		this.txtBP2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtBP2.Font = new System.Drawing.Font("Arial", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtBP2.Location = new System.Drawing.Point(792, 83);
		this.txtBP2.MaxLength = 3;
		this.txtBP2.Name = "txtBP2";
		this.txtBP2.Size = new System.Drawing.Size(20, 23);
		this.txtBP2.TabIndex = 18;
		this.lblBPslash.AutoSize = true;
		this.lblBPslash.Location = new System.Drawing.Point(782, 86);
		this.lblBPslash.Name = "lblBPslash";
		this.lblBPslash.Size = new System.Drawing.Size(12, 16);
		this.lblBPslash.TabIndex = 86;
		this.lblBPslash.Text = "/";
		this.txtBP1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtBP1.Font = new System.Drawing.Font("Arial", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtBP1.Location = new System.Drawing.Point(761, 83);
		this.txtBP1.MaxLength = 3;
		this.txtBP1.Name = "txtBP1";
		this.txtBP1.Size = new System.Drawing.Size(20, 23);
		this.txtBP1.TabIndex = 17;
		this.lblHistoryAvailable.AutoSize = true;
		this.lblHistoryAvailable.Font = new System.Drawing.Font("Calibri", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblHistoryAvailable.ForeColor = System.Drawing.Color.Red;
		this.lblHistoryAvailable.Location = new System.Drawing.Point(0, 222);
		this.lblHistoryAvailable.Name = "lblHistoryAvailable";
		this.lblHistoryAvailable.Size = new System.Drawing.Size(88, 13);
		this.lblHistoryAvailable.TabIndex = 83;
		this.lblHistoryAvailable.Text = "(Available on 'F1')";
		this.txtTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtTemp.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtTemp.ForeColor = System.Drawing.Color.Black;
		this.txtTemp.Location = new System.Drawing.Point(761, 137);
		this.txtTemp.Multiline = true;
		this.txtTemp.Name = "txtTemp";
		this.txtTemp.Size = new System.Drawing.Size(52, 20);
		this.txtTemp.TabIndex = 20;
		this.label20.AutoSize = true;
		this.label20.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label20.ForeColor = System.Drawing.Color.Black;
		this.label20.Location = new System.Drawing.Point(708, 138);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(43, 16);
		this.label20.TabIndex = 82;
		this.label20.Text = "Temp.";
		this.txtKentObs.BackColor = System.Drawing.Color.LightGreen;
		this.txtKentObs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtKentObs.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtKentObs.ForeColor = System.Drawing.Color.Black;
		this.txtKentObs.Location = new System.Drawing.Point(90, 180);
		this.txtKentObs.Name = "txtKentObs";
		this.txtKentObs.ReadOnly = true;
		this.txtKentObs.Size = new System.Drawing.Size(474, 26);
		this.txtKentObs.TabIndex = 5;
		this.txtKentObs.KeyDown += new System.Windows.Forms.KeyEventHandler(txtKentObs_KeyDown);
		this.lblKentObs.AutoSize = true;
		this.lblKentObs.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblKentObs.ForeColor = System.Drawing.Color.Black;
		this.lblKentObs.Location = new System.Drawing.Point(7, 181);
		this.lblKentObs.Name = "lblKentObs";
		this.lblKentObs.Size = new System.Drawing.Size(67, 16);
		this.lblKentObs.TabIndex = 78;
		this.lblKentObs.Text = "Kent Obs.";
		this.txtDiagnosis.BackColor = System.Drawing.Color.LightGreen;
		this.txtDiagnosis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtDiagnosis.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtDiagnosis.ForeColor = System.Drawing.Color.Black;
		this.txtDiagnosis.Location = new System.Drawing.Point(90, 91);
		this.txtDiagnosis.Multiline = true;
		this.txtDiagnosis.Name = "txtDiagnosis";
		this.txtDiagnosis.ReadOnly = true;
		this.txtDiagnosis.Size = new System.Drawing.Size(474, 33);
		this.txtDiagnosis.TabIndex = 3;
		this.txtDiagnosis.KeyDown += new System.Windows.Forms.KeyEventHandler(txtDiagnosis_KeyDown);
		this.lblDiagnosis.AutoSize = true;
		this.lblDiagnosis.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblDiagnosis.ForeColor = System.Drawing.Color.Black;
		this.lblDiagnosis.Location = new System.Drawing.Point(7, 95);
		this.lblDiagnosis.Name = "lblDiagnosis";
		this.lblDiagnosis.Size = new System.Drawing.Size(65, 16);
		this.lblDiagnosis.TabIndex = 76;
		this.lblDiagnosis.Text = "Diagnosis";
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.Black;
		this.label1.Location = new System.Drawing.Point(7, 238);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(77, 16);
		this.label1.TabIndex = 75;
		this.label1.Text = "Constitution";
		this.btnCancel.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.ForeColor = System.Drawing.Color.Black;
		this.btnCancel.Location = new System.Drawing.Point(729, 220);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(87, 23);
		this.btnCancel.TabIndex = 23;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnSave.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSave.ForeColor = System.Drawing.Color.Black;
		this.btnSave.Location = new System.Drawing.Point(728, 193);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(87, 24);
		this.btnSave.TabIndex = 22;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		this.btnClear.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnClear.ForeColor = System.Drawing.Color.Black;
		this.btnClear.Location = new System.Drawing.Point(728, 166);
		this.btnClear.Name = "btnClear";
		this.btnClear.Size = new System.Drawing.Size(87, 24);
		this.btnClear.TabIndex = 21;
		this.btnClear.Text = "C&lear";
		this.btnClear.UseVisualStyleBackColor = true;
		this.btnClear.Click += new System.EventHandler(btnClear_Click);
		this.txtConstitution.BackColor = System.Drawing.SystemColors.MenuBar;
		this.txtConstitution.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtConstitution.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtConstitution.ForeColor = System.Drawing.Color.Black;
		this.txtConstitution.Location = new System.Drawing.Point(90, 232);
		this.txtConstitution.Multiline = true;
		this.txtConstitution.Name = "txtConstitution";
		this.txtConstitution.ReadOnly = true;
		this.txtConstitution.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtConstitution.Size = new System.Drawing.Size(626, 40);
		this.txtConstitution.TabIndex = 65;
		this.lblPatHistory.AutoSize = true;
		this.lblPatHistory.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPatHistory.ForeColor = System.Drawing.Color.Black;
		this.lblPatHistory.Location = new System.Drawing.Point(7, 205);
		this.lblPatHistory.Name = "lblPatHistory";
		this.lblPatHistory.Size = new System.Drawing.Size(76, 16);
		this.lblPatHistory.TabIndex = 63;
		this.lblPatHistory.Text = "Add History";
		this.lblNewMedicine.AutoSize = true;
		this.lblNewMedicine.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewMedicine.ForeColor = System.Drawing.Color.Black;
		this.lblNewMedicine.Location = new System.Drawing.Point(7, 134);
		this.lblNewMedicine.Name = "lblNewMedicine";
		this.lblNewMedicine.Size = new System.Drawing.Size(60, 16);
		this.lblNewMedicine.TabIndex = 57;
		this.lblNewMedicine.Text = "Medicine";
		this.txtMedicine.BackColor = System.Drawing.Color.LightGreen;
		this.txtMedicine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtMedicine.Font = new System.Drawing.Font("Arial", 14.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtMedicine.ForeColor = System.Drawing.Color.Gray;
		this.txtMedicine.Location = new System.Drawing.Point(90, 127);
		this.txtMedicine.Multiline = true;
		this.txtMedicine.Name = "txtMedicine";
		this.txtMedicine.ReadOnly = true;
		this.txtMedicine.Size = new System.Drawing.Size(473, 51);
		this.txtMedicine.TabIndex = 4;
		this.txtMedicine.KeyDown += new System.Windows.Forms.KeyEventHandler(txtMedicines_KeyDown);
		this.txtMedicine.Leave += new System.EventHandler(txtMedicine_Leave);
		this.txtInvestigations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtInvestigations.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtInvestigations.ForeColor = System.Drawing.Color.Black;
		this.txtInvestigations.Location = new System.Drawing.Point(90, 55);
		this.txtInvestigations.Multiline = true;
		this.txtInvestigations.Name = "txtInvestigations";
		this.txtInvestigations.Size = new System.Drawing.Size(474, 33);
		this.txtInvestigations.TabIndex = 2;
		this.lblNewInvestigations.AutoSize = true;
		this.lblNewInvestigations.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewInvestigations.ForeColor = System.Drawing.Color.Black;
		this.lblNewInvestigations.Location = new System.Drawing.Point(5, 57);
		this.lblNewInvestigations.Name = "lblNewInvestigations";
		this.lblNewInvestigations.Size = new System.Drawing.Size(86, 16);
		this.lblNewInvestigations.TabIndex = 50;
		this.lblNewInvestigations.Text = "Investigations";
		this.txtComments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtComments.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtComments.ForeColor = System.Drawing.Color.Black;
		this.txtComments.Location = new System.Drawing.Point(177, 233);
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		this.txtComments.Size = new System.Drawing.Size(476, 33);
		this.txtComments.TabIndex = 49;
		this.txtComments.Visible = false;
		this.lblNewComment.AutoSize = true;
		this.lblNewComment.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewComment.ForeColor = System.Drawing.Color.Black;
		this.lblNewComment.Location = new System.Drawing.Point(94, 237);
		this.lblNewComment.Name = "lblNewComment";
		this.lblNewComment.Size = new System.Drawing.Size(71, 16);
		this.lblNewComment.TabIndex = 48;
		this.lblNewComment.Text = "Comments";
		this.lblNewComment.Visible = false;
		this.txtComplaint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtComplaint.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtComplaint.ForeColor = System.Drawing.Color.Black;
		this.txtComplaint.Location = new System.Drawing.Point(90, 19);
		this.txtComplaint.Multiline = true;
		this.txtComplaint.Name = "txtComplaint";
		this.txtComplaint.Size = new System.Drawing.Size(474, 33);
		this.txtComplaint.TabIndex = 1;
		this.lblNewComplaint.AutoSize = true;
		this.lblNewComplaint.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewComplaint.ForeColor = System.Drawing.Color.Black;
		this.lblNewComplaint.Location = new System.Drawing.Point(7, 19);
		this.lblNewComplaint.Name = "lblNewComplaint";
		this.lblNewComplaint.Size = new System.Drawing.Size(66, 16);
		this.lblNewComplaint.TabIndex = 44;
		this.lblNewComplaint.Text = "Complaint";
		this.txtWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtWt.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtWt.ForeColor = System.Drawing.Color.Black;
		this.txtWt.Location = new System.Drawing.Point(761, 110);
		this.txtWt.Multiline = true;
		this.txtWt.Name = "txtWt";
		this.txtWt.Size = new System.Drawing.Size(52, 20);
		this.txtWt.TabIndex = 19;
		this.txtWt.KeyDown += new System.Windows.Forms.KeyEventHandler(txtWt_KeyDown);
		this.lblNewWt.AutoSize = true;
		this.lblNewWt.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewWt.ForeColor = System.Drawing.Color.Black;
		this.lblNewWt.Location = new System.Drawing.Point(707, 111);
		this.lblNewWt.Name = "lblNewWt";
		this.lblNewWt.Size = new System.Drawing.Size(49, 16);
		this.lblNewWt.TabIndex = 42;
		this.lblNewWt.Text = "Weight";
		this.lblNewBP.AutoSize = true;
		this.lblNewBP.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewBP.ForeColor = System.Drawing.Color.Black;
		this.lblNewBP.Location = new System.Drawing.Point(707, 86);
		this.lblNewBP.Name = "lblNewBP";
		this.lblNewBP.Size = new System.Drawing.Size(36, 16);
		this.lblNewBP.TabIndex = 40;
		this.lblNewBP.Text = "B. P.";
		this.txtRandom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtRandom.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtRandom.ForeColor = System.Drawing.Color.Black;
		this.txtRandom.Location = new System.Drawing.Point(761, 60);
		this.txtRandom.Multiline = true;
		this.txtRandom.Name = "txtRandom";
		this.txtRandom.Size = new System.Drawing.Size(52, 20);
		this.txtRandom.TabIndex = 16;
		this.txtRandom.KeyDown += new System.Windows.Forms.KeyEventHandler(txtRandom_KeyDown);
		this.lblNewRandom.AutoSize = true;
		this.lblNewRandom.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewRandom.ForeColor = System.Drawing.Color.Black;
		this.lblNewRandom.Location = new System.Drawing.Point(707, 64);
		this.lblNewRandom.Name = "lblNewRandom";
		this.lblNewRandom.Size = new System.Drawing.Size(56, 16);
		this.lblNewRandom.TabIndex = 38;
		this.lblNewRandom.Text = "Random";
		this.txtPostP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPostP.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPostP.ForeColor = System.Drawing.Color.Black;
		this.txtPostP.Location = new System.Drawing.Point(761, 37);
		this.txtPostP.Multiline = true;
		this.txtPostP.Name = "txtPostP";
		this.txtPostP.Size = new System.Drawing.Size(52, 20);
		this.txtPostP.TabIndex = 15;
		this.txtPostP.KeyDown += new System.Windows.Forms.KeyEventHandler(txtPostP_KeyDown);
		this.lblNewPostP.AutoSize = true;
		this.lblNewPostP.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewPostP.ForeColor = System.Drawing.Color.Black;
		this.lblNewPostP.Location = new System.Drawing.Point(707, 40);
		this.lblNewPostP.Name = "lblNewPostP";
		this.lblNewPostP.Size = new System.Drawing.Size(54, 16);
		this.lblNewPostP.TabIndex = 36;
		this.lblNewPostP.Text = "Post. P.";
		this.txtFasting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtFasting.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtFasting.ForeColor = System.Drawing.Color.Black;
		this.txtFasting.Location = new System.Drawing.Point(761, 15);
		this.txtFasting.Multiline = true;
		this.txtFasting.Name = "txtFasting";
		this.txtFasting.Size = new System.Drawing.Size(52, 20);
		this.txtFasting.TabIndex = 14;
		this.txtFasting.KeyDown += new System.Windows.Forms.KeyEventHandler(txtFasting_KeyDown);
		this.lblNewFastingPrc.AutoSize = true;
		this.lblNewFastingPrc.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewFastingPrc.ForeColor = System.Drawing.Color.Black;
		this.lblNewFastingPrc.Location = new System.Drawing.Point(707, 17);
		this.lblNewFastingPrc.Name = "lblNewFastingPrc";
		this.lblNewFastingPrc.Size = new System.Drawing.Size(51, 16);
		this.lblNewFastingPrc.TabIndex = 34;
		this.lblNewFastingPrc.Text = "Fasting";
		this.txtConsPrc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtConsPrc.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtConsPrc.ForeColor = System.Drawing.Color.Black;
		this.txtConsPrc.Location = new System.Drawing.Point(629, 105);
		this.txtConsPrc.Multiline = true;
		this.txtConsPrc.Name = "txtConsPrc";
		this.txtConsPrc.Size = new System.Drawing.Size(71, 20);
		this.txtConsPrc.TabIndex = 11;
		this.txtConsPrc.KeyDown += new System.Windows.Forms.KeyEventHandler(txtConsPrc_KeyDown);
		this.txtConsPrc.Leave += new System.EventHandler(txtConsPrc_Leave);
		this.lblNewConsPrc.AutoSize = true;
		this.lblNewConsPrc.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewConsPrc.ForeColor = System.Drawing.Color.Black;
		this.lblNewConsPrc.Location = new System.Drawing.Point(570, 111);
		this.lblNewConsPrc.Name = "lblNewConsPrc";
		this.lblNewConsPrc.Size = new System.Drawing.Size(45, 16);
		this.lblNewConsPrc.TabIndex = 32;
		this.lblNewConsPrc.Text = "Consu";
		this.txtSugPrc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtSugPrc.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtSugPrc.ForeColor = System.Drawing.Color.Black;
		this.txtSugPrc.Location = new System.Drawing.Point(629, 82);
		this.txtSugPrc.Multiline = true;
		this.txtSugPrc.Name = "txtSugPrc";
		this.txtSugPrc.Size = new System.Drawing.Size(71, 20);
		this.txtSugPrc.TabIndex = 10;
		this.txtSugPrc.KeyDown += new System.Windows.Forms.KeyEventHandler(txtSugPrc_KeyDown);
		this.txtSugPrc.Leave += new System.EventHandler(txtSugPrc_Leave);
		this.lblNewSugPrc.AutoSize = true;
		this.lblNewSugPrc.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewSugPrc.ForeColor = System.Drawing.Color.Black;
		this.lblNewSugPrc.Location = new System.Drawing.Point(570, 87);
		this.lblNewSugPrc.Name = "lblNewSugPrc";
		this.lblNewSugPrc.Size = new System.Drawing.Size(31, 16);
		this.lblNewSugPrc.TabIndex = 30;
		this.lblNewSugPrc.Text = "Sug";
		this.txtPatPrc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPatPrc.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPatPrc.ForeColor = System.Drawing.Color.Black;
		this.txtPatPrc.Location = new System.Drawing.Point(629, 58);
		this.txtPatPrc.Multiline = true;
		this.txtPatPrc.Name = "txtPatPrc";
		this.txtPatPrc.Size = new System.Drawing.Size(71, 20);
		this.txtPatPrc.TabIndex = 9;
		this.txtPatPrc.KeyDown += new System.Windows.Forms.KeyEventHandler(txtPatPrc_KeyDown);
		this.txtPatPrc.Leave += new System.EventHandler(txtPatPrc_Leave);
		this.lblNewPatPrc.AutoSize = true;
		this.lblNewPatPrc.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewPatPrc.ForeColor = System.Drawing.Color.Black;
		this.lblNewPatPrc.Location = new System.Drawing.Point(570, 63);
		this.lblNewPatPrc.Name = "lblNewPatPrc";
		this.lblNewPatPrc.Size = new System.Drawing.Size(28, 16);
		this.lblNewPatPrc.TabIndex = 28;
		this.lblNewPatPrc.Text = "Pat";
		this.txtMedPrc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtMedPrc.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtMedPrc.ForeColor = System.Drawing.Color.Black;
		this.txtMedPrc.Location = new System.Drawing.Point(629, 35);
		this.txtMedPrc.Multiline = true;
		this.txtMedPrc.Name = "txtMedPrc";
		this.txtMedPrc.Size = new System.Drawing.Size(71, 20);
		this.txtMedPrc.TabIndex = 8;
		this.txtMedPrc.KeyDown += new System.Windows.Forms.KeyEventHandler(txtMedPrc_KeyDown);
		this.txtMedPrc.Leave += new System.EventHandler(txtMedPrc_Leave);
		this.lblNewMed.AutoSize = true;
		this.lblNewMed.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewMed.ForeColor = System.Drawing.Color.Black;
		this.lblNewMed.Location = new System.Drawing.Point(570, 39);
		this.lblNewMed.Name = "lblNewMed";
		this.lblNewMed.Size = new System.Drawing.Size(33, 16);
		this.lblNewMed.TabIndex = 26;
		this.lblNewMed.Text = "Med";
		this.txtNextCall.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtNextCall.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtNextCall.ForeColor = System.Drawing.Color.Black;
		this.txtNextCall.Location = new System.Drawing.Point(629, 13);
		this.txtNextCall.Multiline = true;
		this.txtNextCall.Name = "txtNextCall";
		this.txtNextCall.Size = new System.Drawing.Size(71, 20);
		this.txtNextCall.TabIndex = 7;
		this.txtNextCall.KeyDown += new System.Windows.Forms.KeyEventHandler(txtNextCall_KeyDown);
		this.txtNextCall.Leave += new System.EventHandler(txtNextCall_Leave);
		this.lblNewNextCall.AutoSize = true;
		this.lblNewNextCall.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewNextCall.ForeColor = System.Drawing.Color.Black;
		this.lblNewNextCall.Location = new System.Drawing.Point(570, 15);
		this.lblNewNextCall.Name = "lblNewNextCall";
		this.lblNewNextCall.Size = new System.Drawing.Size(61, 16);
		this.lblNewNextCall.TabIndex = 24;
		this.lblNewNextCall.Text = "Next Call";
		this.grpHelp.Controls.Add(this.lblStatus);
		this.grpHelp.Controls.Add(this.pgStatus);
		this.grpHelp.Controls.Add(this.lblHelp);
		this.grpHelp.Location = new System.Drawing.Point(265, 482);
		this.grpHelp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpHelp.Name = "grpHelp";
		this.grpHelp.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpHelp.Size = new System.Drawing.Size(822, 27);
		this.grpHelp.TabIndex = 63;
		this.grpHelp.TabStop = false;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Location = new System.Drawing.Point(542, 11);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(0, 13);
		this.lblStatus.TabIndex = 33;
		this.pgStatus.Location = new System.Drawing.Point(369, 7);
		this.pgStatus.Name = "pgStatus";
		this.pgStatus.Size = new System.Drawing.Size(166, 20);
		this.pgStatus.TabIndex = 32;
		this.lblHelp.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblHelp.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.lblHelp.Location = new System.Drawing.Point(3, 10);
		this.lblHelp.Name = "lblHelp";
		this.lblHelp.Size = new System.Drawing.Size(813, 17);
		this.lblHelp.TabIndex = 0;
		this.lblHelp.Text = "Move cursor on different options to view help here.";
		this.label26.AutoSize = true;
		this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label26.ForeColor = System.Drawing.Color.Blue;
		this.label26.Location = new System.Drawing.Point(137, 353);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(68, 16);
		this.label26.TabIndex = 50;
		this.label26.Text = "Total Bal.:";
		this.lblTotalBalance.AutoSize = true;
		this.lblTotalBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTotalBalance.ForeColor = System.Drawing.Color.Black;
		this.lblTotalBalance.Location = new System.Drawing.Point(201, 353);
		this.lblTotalBalance.Name = "lblTotalBalance";
		this.lblTotalBalance.Size = new System.Drawing.Size(11, 16);
		this.lblTotalBalance.TabIndex = 49;
		this.lblTotalBalance.Text = ".";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		this.BackColor = System.Drawing.Color.Lavender;
		base.ClientSize = new System.Drawing.Size(1093, 510);
		base.Controls.Add(this.grpHelp);
		base.Controls.Add(this.grpCurrentVisitDetails);
		base.Controls.Add(this.grpLastVisitInfo);
		base.Controls.Add(this.grpTotalVisits);
		base.Controls.Add(this.grpPatientInfo);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmVisitEntry";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Visit Entry";
		base.Activated += new System.EventHandler(frmVisitEntry_Activated);
		this.grpPatientInfo.ResumeLayout(false);
		this.grpPatientInfo.PerformLayout();
		this.grpTotalVisits.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvVisits).EndInit();
		this.grpLastVisitInfo.ResumeLayout(false);
		this.grpLastVisitInfo.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.profilePic).EndInit();
		this.grpCurrentVisitDetails.ResumeLayout(false);
		this.grpCurrentVisitDetails.PerformLayout();
		this.grpHelp.ResumeLayout(false);
		this.grpHelp.PerformLayout();
		base.ResumeLayout(false);
	}

	public frmVisitEntry()
	{
		try
		{
			InitializeComponent();
			cmbPaymentMode.DataSource = PaymentModeController.GetPaymentMode();
			cmbPaymentMode.DisplayMember = "PaymentModeDesc";
			cmbPaymentMode.ValueMember = "PaymentModeId";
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
			VisitsCollection vscollectTemp = VisitsController.GetVisits(Main_Form.PatientId);
			VisitsCollection vscollect = new VisitsCollection();
			prescripPerVisitCollection = new PrescriptionPerVisitCollection();
			prescripPerVisitCollection = PrescriptionPerVisitController.GetPrescriptionAllVisit(Main_Form.PatientId);
			foreach (Visits TmpVisit in vscollectTemp)
			{
				TmpVisit.Prescription = PrescriptionPerVisitController.ConvertListWithMedToString(prescripPerVisitCollection, TmpVisit.VisitId);
				vscollect.Add(TmpVisit);
			}
			dgvVisits.DataSource = (from i in vscollect
				select new
				{
					PatId = i.PatId,
					VisitId = i.VisitId,
					VisitNo = i.VisitNo.ToString().Trim(),
					VisitDt = i.VisitDt.ToString("dd/MM/yyyy").Trim(),
					COMPLAINTS = i.COMPLAINTS.Trim(),
					Prescription = i.Prescription.Trim(),
					INVESTIGAT = i.INVESTIGAT.Trim(),
					KentDesc = i.KentDesc,
					OB_KENT = i.OB_KENT,
					CLINIC_COD = i.CLINIC_COD,
					BP = i.BP,
					WT = i.WT,
					TEMPR = i.TEMPR,
					FASTING = i.FASTING,
					POST_P = i.POST_P,
					RANDOM = i.RANDOM,
					Total = i.MED_Prc + i.PAT_Prc + i.SUG_Prc + i.CONSUL_Prc,
					Balance = i.MED_Prc + i.PAT_Prc + i.SUG_Prc + i.CONSUL_Prc - i.PaidAmount,
					PAT_Prc = i.PAT_Prc
				} into i
				orderby i.VisitId descending
				select i).ToArray();
			dgvVisits.Columns["PatId"].Visible = false;
			dgvVisits.Columns["VisitId"].Visible = false;
			dgvVisits.Columns["CLINIC_COD"].HeaderText = "Next_Appointment";
			dgvVisits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			dgvVisits.AutoResizeColumns();
			dgvVisits.Columns["COMPLAINTS"].Width = 10;
			if (dgvVisits.Rows.Count > 0)
			{
				int result = vscollect.Max((Visits x) => x.VisitId);
				lblFirstVisit.Text = vscollect.Min((Visits x) => x.VisitDt).ToString("dd-MMM-yyyy");
				FillVisitPatientDetails(result, LastVisit: true);
			}
			else
			{
				FillVisitPatientDetails(0, LastVisit: false);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtMedicines_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F1)
			{
				Main_Form.precriptionCancel = false;
				Main_Form.prescriptionlist_CalledFrom = "VisitEntry";
				frmPrescriptions newForm = new frmPrescriptions();
				newForm.ShowDialog(this);
				if (!Main_Form.precriptionCancel)
				{
					prescripPerVisitCollection = (PrescriptionPerVisitCollection)Main_Form.prescriptionlist;
					txtMedicine.Text = PrescriptionPerVisitController.ConvertListToString(prescripPerVisitCollection);
					txtPatPrc.Text = Main_Form.PatentPrice.ToString();
				}
			}
			txtMedicine.ForeColor = Color.Black;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvVisits_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (e.RowIndex >= 0)
			{
				Visits visitDetails = VisitsController.GetVisit(Convert.ToInt32(dgvVisits.Rows[e.RowIndex].Cells[0].Value));
				lblSugPrc.Text = visitDetails.SUG_Prc.ToString();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvVisits_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (dgvVisits.SelectedRows.Count > 0)
			{
				FillVisitPatientDetails(Convert.ToInt32(dgvVisits.SelectedRows[0].Cells["Visitid"].Value), LastVisit: false);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		try
		{
			ClearData();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void ClearData()
	{
		try
		{
			txtComplaint.Text = "";
			txtComments.Text = "";
			txtInvestigations.Text = "";
			txtNextCall.Text = "";
			txtPatHistory.Text = "";
			txtPatPrc.Text = "";
			txtSugPrc.Text = "";
			txtConsPrc.Text = "";
			txtFasting.Text = "";
			txtRandom.Text = "";
			txtPostP.Text = "";
			txtMedPrc.Text = "";
			txtBP1.Text = "";
			txtBP2.Text = "";
			txtWt.Text = "";
			txtTemp.Text = "";
			txtPaid.Text = "";
			cmbPaymentMode.SelectedValue = 1;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void FillVisitPatientDetails(int iVisitId, bool LastVisit)
	{
		try
		{
			Visits visitDetails = VisitsController.GetVisit(iVisitId);
			lblPatid.Text = "(" + patientDetails.PatId + ")";
			lblPatientName.Text = patientDetails.First_Name.Trim() + " " + patientDetails.Last_Name.Trim();
			grpTotalVisits.Text = "Total Visits of " + lblPatientName.Text;
			lblGender.Text = patientDetails.Gender;
			lblMainAddress.Text = patientDetails.Address_1.Trim() + ", " + patientDetails.Address_2.Trim() + ", " + patientDetails.Address_3.Trim() + ", " + patientDetails.Address_4.Trim() + ", " + patientDetails.Address_5.Trim();
			lblDoB.Text = patientDetails.DoB.ToString("dd/MM/yyyy");
			lblAge.Text = Helpers.CalculateAge(patientDetails.DoB, DateTime.Now).ToString();
			lblAllergies1.Text = patientDetails.Allergies.Trim();
			lblAllergies2.Text = patientDetails.Allergies1.Trim();
			txtPatHistory.Text = string.Empty;
			profilePic.ImageLocation = patientDetails.ProfilePic;
			if (patientDetails.PatHistory.Trim() != string.Empty)
			{
				Main_Form.PatConsitution = Helpers.CreateConstitution(patientDetails.PatHistory.Trim());
				txtConstitution.Text = Main_Form.PatConsitution;
				Main_Form.PatHistory = patientDetails.PatHistory.Trim();
				lblHistoryAvailable.Visible = true;
			}
			else
			{
				lblHistoryAvailable.Visible = false;
			}
			lblWeight.Text = string.Empty;
			lblBP.Text = string.Empty;
			lblRandom.Text = string.Empty;
			lblPostP.Text = string.Empty;
			lblFasting.Text = string.Empty;
			lblMedPrc.Text = string.Empty;
			lblPatPrc.Text = string.Empty;
			lblSugPrc.Text = string.Empty;
			lblConsPrc.Text = string.Empty;
			lblTemp.Text = string.Empty;
			cmbPaymentMode.SelectedValue = 1;
			if (iVisitId > 0)
			{
				lblVisitDate.Text = visitDetails.VisitDt.ToString("dd/MM/yyyy hh:mm:ss");
				lblVisitNo.Text = visitDetails.VisitNo.ToString();
				lblComplaint.Text = visitDetails.COMPLAINTS.ToString();
				lblInvestigations.Text = visitDetails.INVESTIGAT.ToString();
				lblKentObservation.Text = visitDetails.KentDesc.ToString();
				prescripPerVisitCollection = PrescriptionPerVisitController.GetPrescriptionperVisit(patientDetails.PatId, iVisitId);
				lblMedicine.Text = PrescriptionPerVisitController.ConvertListToString(prescripPerVisitCollection);
				lblComments.Text = visitDetails.COMMENTS.ToString();
				lblWeight.Text = visitDetails.WT.ToString();
				lblBP.Text = visitDetails.BP.ToString();
				lblRandom.Text = visitDetails.RANDOM.ToString();
				lblPostP.Text = visitDetails.POST_P.ToString();
				lblFasting.Text = visitDetails.FASTING.ToString();
				lblMedPrc.Text = visitDetails.MED_Prc.ToString();
				lblPatPrc.Text = visitDetails.PAT_Prc.ToString();
				lblSugPrc.Text = visitDetails.SUG_Prc.ToString();
				lblConsPrc.Text = visitDetails.CONSUL_Prc.ToString();
				lblTemp.Text = visitDetails.TEMPR.ToString();
				lblPaymentMode.Text = visitDetails.PaymentModeDesc.ToString();
				lblPaidAmount.Text = visitDetails.PaidAmount.ToString();
				lblLastBalance.Text = (visitDetails.MED_Prc + visitDetails.PAT_Prc + visitDetails.SUG_Prc + visitDetails.CONSUL_Prc - visitDetails.PaidAmount).ToString();
				lblTotalBalance.Text = VisitsController.GetBalanceAmount(visitDetails.VisitId, visitDetails.PatId).ToString();
				if (Convert.ToInt32(lblLastBalance.Text) > 0)
				{
					lblLastBalance.ForeColor = Color.Red;
				}
				else
				{
					lblLastBalance.ForeColor = Color.Black;
				}
				if (LastVisit)
				{
					Main_Form.KentObsID = visitDetails.OB_KENT;
					Main_Form.KentObsText = visitDetails.KentDesc;
					txtKentObs.Text = visitDetails.KentDesc;
					VisitDiagnosisCollection visitdigcollection = VisitDiagnosisController.GetVisitDiagnosisList(patientDetails.PatId);
					txtDiagnosis.Text = VisitDiagnosisController.ConvertListToString(visitdigcollection);
					Main_Form.visitdiagnosislist = visitdigcollection;
					prescripPerVisitCollection = PrescriptionPerVisitController.GetPrescriptionperVisit(patientDetails.PatId, iVisitId);
					txtMedicine.Text = PrescriptionPerVisitController.ConvertListToString(prescripPerVisitCollection);
					Main_Form.prescriptionlist = prescripPerVisitCollection;
					txtMedPrc.Text = visitDetails.MED_Prc.ToString();
					txtPaid.Text = txtMedPrc.Text;
					cmbPaymentMode.SelectedValue = visitDetails.PaymentModeId;
				}
			}
			else
			{
				lblVisitDate.Text = string.Empty;
				lblVisitNo.Text = string.Empty;
				lblComplaint.Text = string.Empty;
				lblInvestigations.Text = string.Empty;
				lblKentObservation.Text = string.Empty;
				prescripPerVisitCollection = null;
				lblMedicine.Text = string.Empty;
				lblComments.Text = string.Empty;
				lblWeight.Text = string.Empty;
				lblBP.Text = string.Empty;
				lblRandom.Text = string.Empty;
				lblPostP.Text = string.Empty;
				lblFasting.Text = string.Empty;
				lblMedPrc.Text = string.Empty;
				lblPatPrc.Text = string.Empty;
				lblSugPrc.Text = string.Empty;
				lblConsPrc.Text = string.Empty;
				Main_Form.KentObsID = 0;
				Main_Form.KentObsText = string.Empty;
				txtKentObs.Text = string.Empty;
				VisitDiagnosisCollection visitdigcollection = VisitDiagnosisController.GetVisitDiagnosisList(patientDetails.PatId);
				txtDiagnosis.Text = VisitDiagnosisController.ConvertListToString(visitdigcollection);
				Main_Form.visitdiagnosislist = visitdigcollection;
				txtMedicine.Text = string.Empty;
				Main_Form.prescriptionlist = null;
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			int PatId = Main_Form.PatientId;
			lblStatus.Visible = true;
			pgStatus.Visible = true;
			SetProgress(1, isComplete: false);
			if (((txtMedPrc.Text.Trim() == "" && txtPatPrc.Text.Trim() == "" && txtSugPrc.Text.Trim() == "" && txtConsPrc.Text.Trim() == "") || (txtMedPrc.Text.Trim() == "0" && txtPatPrc.Text.Trim() == "0" && txtSugPrc.Text.Trim() == "0" && txtConsPrc.Text.Trim() == "0")) && MessageBox.Show("Are you sure to continue without entering fees?", "My Clinic App", MessageBoxButtons.YesNo).ToString().ToLower() == "no")
			{
				return;
			}
			SetProgress(1, isComplete: false);
			int VisitNo = ((dgvVisits.Rows.Count <= 0) ? 1 : (Convert.ToInt32(dgvVisits.Rows[0].Cells["VisitNo"].Value) + 1));
			DateTime VisitDt = Convert.ToDateTime(DateTime.Now.ToShortDateString());
			DateTime TIME = Convert.ToDateTime(DateTime.Now.ToLongTimeString());
			string Audio_Path = string.Empty;
			string Pic_Path = string.Empty;
			string Video_Path = string.Empty;
			int Kentobs = Main_Form.KentObsID;
			SetProgress(1, isComplete: false);
			if (txtNextCall.Tag == null)
			{
				txtNextCall.Tag = "01/01/1900";
			}
			VisitsController.Insert(PatId, VisitNo, VisitDt, txtInvestigations.Text, txtComplaint.Text, txtComplaint.Text, txtNextCall.Tag.ToString(), txtMedPrc.Text, txtPatPrc.Text, txtSugPrc.Text, txtConsPrc.Text, txtFasting.Text, txtPostP.Text, txtRandom.Text, txtWt.Text, txtBP1.Text + "/" + txtBP2.Text, txtTemp.Text, Kentobs, txtComments.Text, TIME, txtNextCall.Tag.ToString(), Audio_Path, Pic_Path, Video_Path, Convert.ToInt32(cmbPaymentMode.SelectedValue), txtPaid.Text);
			SetProgress(1, isComplete: false);
			if (txtPatHistory.Text.Trim() != string.Empty)
			{
				patientDetails.PatHistory = DateTime.Now.ToShortDateString() + " : " + txtPatHistory.Text.Trim() + "|$|" + patientDetails.PatHistory;
				PatientController.Update(patientDetails);
			}
			PrescriptionPerVisitCollection prescripPVCollection = (PrescriptionPerVisitCollection)Main_Form.prescriptionlist;
			SetProgress(1, isComplete: false);
			VisitsCollection vscollect = VisitsController.GetVisits(Main_Form.PatientId);
			int MaxVisitId = vscollect.Max((Visits x) => x.VisitId);
            if (prescripPVCollection != null)
            {
                foreach (PrescriptionperVisit prescripPV in prescripPVCollection)
                {
                    prescripPV.VisitId = MaxVisitId;
                    PrescriptionPerVisitController.Insert(prescripPV);
                }
            }
            SetProgress(1, isComplete: false);
			VisitDiagnosisCollection visitdigcollection = (VisitDiagnosisCollection)Main_Form.visitdiagnosislist;
            if (visitdigcollection != null)
            {
                foreach (VisitDiagnosis visitdig in visitdigcollection)
                {
                    if (visitdig.VisitDiagnosisId > 0)
                    {
                        VisitDiagnosisController.Update(visitdig);
                    }
                    else
                    {
                        VisitDiagnosisController.Insert(visitdig);
                    }
                }
            }
            SetProgress(1, isComplete: false);
            if (prescripPVCollection != null)
            {
                foreach (PrescriptionperVisit prescripPV in prescripPVCollection)
                {
                    MedicineController.Update_Qty(prescripPV.MedId.ToString(), prescripPV.Dose);
                }
            }
            VisitChangesController.Insert(MaxVisitId, PatId, VisitDt, Convert.ToInt32(cmbPaymentMode.SelectedValue), txtPaid.Text, Convert.ToString(VisitDt), txtComplaint.Text.Trim());
            VisitChangesCollection vschangescollect = VisitChangesController.GetVisitChangesList(MaxVisitId);
            int MaxVisitChangesId = vschangescollect.Any() ? vschangescollect.Max((VisitChanges x) => x.VisitChangesId) : 0;
            PrescriptionPerVisitCollection prescripPerVisitCollection = new PrescriptionPerVisitCollection();
            prescripPerVisitCollection = PrescriptionPerVisitController.GetPrescriptionperVisit(PatId, MaxVisitId);
			if (prescripPerVisitCollection != null)
			{
				foreach (PrescriptionperVisit prescripPVoldValue in prescripPerVisitCollection)
				{
					PrescriptionperVisitChanges prescripPVChanges = new PrescriptionperVisitChanges();
					prescripPVChanges.VisitChangesId = MaxVisitChangesId;
					prescripPVChanges.PatId = prescripPVoldValue.PatId;
					prescripPVChanges.PrescripId = prescripPVoldValue.PrescripId;
					prescripPVChanges.PresciptionId = prescripPVoldValue.PresciptionId;
					prescripPVChanges.MedId = prescripPVoldValue.MedId;
					prescripPVChanges.Dose = prescripPVoldValue.Dose;
					PrescriptionPerVisitChangesController.Insert(prescripPVChanges);
				} 
			}
			SetProgress(1, isComplete: true);
			Close();
		}
		catch (Exception excep)
		{
			MessageBox.Show("Visit Details NOT saved!!", Helpers.Caption, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtDiagnosis_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F1)
			{
				frmDiagnosis newForm = new frmDiagnosis();
				newForm.ShowDialog();
				VisitDiagnosisCollection visitdigcollection = (VisitDiagnosisCollection)Main_Form.visitdiagnosislist;
				txtDiagnosis.Text = VisitDiagnosisController.ConvertListToString(visitdigcollection);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtKentObs_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F1)
			{
				frmKentObservations newForm = new frmKentObservations();
				newForm.ShowDialog();
				txtKentObs.Text = Main_Form.KentObsText;
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtPatHistory_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F1)
			{
				frmHistory newForm = new frmHistory();
				newForm.ShowDialog();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtNextCall_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back && e.KeyCode != Keys.OemQuestion)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtMedPrc_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtPatPrc_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtSugPrc_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtConsPrc_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtFasting_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtPostP_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtRandom_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtBP_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemQuestion && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and / is allowed to enter like 140/80";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtWt_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.OemPeriod && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				lblHelp.Text = "Only Numeric values and . is allowed to enter like 123.32";
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtNextCall_Leave(object sender, EventArgs e)
	{
		try
		{
			if (!(txtNextCall.Text.Trim() != string.Empty))
			{
				return;
			}
			DateTime CLINIC_COD = HolidayController.NextWorkingDay(DateTime.Now, Convert.ToInt32(txtNextCall.Text));
			if (DateTime.Now.AddDays(Convert.ToDouble(txtNextCall.Text)).ToShortDateString() != CLINIC_COD.ToShortDateString())
			{
				object result = MessageBox.Show("Next Appointment is coming out to be : " + CLINIC_COD.ToShortDateString() + ". Do you want to set this?", "My Clicic App", MessageBoxButtons.YesNo);
				if (result.ToString().ToLower() == "yes")
				{
					txtNextCall.Tag = CLINIC_COD.ToString();
					return;
				}
				txtNextCall.Text = string.Empty;
				txtNextCall.Tag = string.Empty;
				txtNextCall.Focus();
			}
			else
			{
				txtNextCall.Tag = CLINIC_COD.ToString();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtMedicine_Leave(object sender, EventArgs e)
	{
		try
		{
			txtMedicine.ForeColor = Color.Black;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void frmVisitEntry_Activated(object sender, EventArgs e)
	{
		try
		{
			SetProgress(1, isComplete: false);
			Filldetails();
			SetProgress(1, isComplete: true);
			Calc_Total_Balance();
			lblStatus.Visible = false;
			pgStatus.Visible = false;
			txtComplaint.Focus();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void SetProgress(int SetValue, bool isComplete)
	{
		lblStatus.Text = "Please Wait, while request is being processed....";
		if (pgStatus.Value + SetValue >= pgStatus.Maximum)
		{
			pgStatus.Value = 1;
		}
		else
		{
			pgStatus.Value += SetValue;
		}
		if (isComplete)
		{
			pgStatus.Value = pgStatus.Maximum;
			lblStatus.Text = "Processing is complete.";
		}
	}

	private void Calc_Total_Balance(bool chkFromPaid = false)
	{
		try
		{
			int MedPrice = 0;
			int PatPrice = 0;
			int ConsultationPrice = 0;
			int SugarPrice = 0;
			int Total = 0;
			int Balance = 0;
			int Paid = 0;
			if (txtMedPrc.Text.Trim() != "")
			{
				MedPrice = Convert.ToInt32(txtMedPrc.Text);
			}
			if (txtPatPrc.Text.Trim() != "")
			{
				PatPrice = Convert.ToInt32(txtPatPrc.Text);
			}
			if (txtConsPrc.Text.Trim() != "")
			{
				ConsultationPrice = Convert.ToInt32(txtConsPrc.Text);
			}
			if (txtSugPrc.Text.Trim() != "")
			{
				SugarPrice = Convert.ToInt32(txtSugPrc.Text);
			}
			if (txtPaid.Text.Trim() != "")
			{
				Paid = Convert.ToInt32(txtPaid.Text);
			}
			Total = MedPrice + PatPrice + ConsultationPrice + SugarPrice;
			if (!chkFromPaid)
			{
				Paid = Total;
				txtPaid.Text = Total.ToString();
			}
			Balance = Total - Paid;
			lblTotalAmount.Text = "Total : " + Total;
			lblBalanceAmount.Text = "Balance : " + Balance;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		Helpers.printText(lblPatientName.Text + Environment.NewLine + txtMedicine.Text);
	}

	private void dgvVisits_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (dgvVisits.Rows.Count > 0)
			{
				frmVisitChanges newform = new frmVisitChanges();
				newform.VisitID = Convert.ToInt32(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[1].Value);
				newform.PatId = Convert.ToInt32(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[0].Value);
				newform.VisitNo = Convert.ToString(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[2].Value);
				newform.VisitDt = Convert.ToDateTime(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[3].Value);
				newform.TotalAmount = Convert.ToInt32(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[16].Value);
				newform.BalanceAmount = Convert.ToInt32(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[17].Value);
				newform.Complaint = Convert.ToString(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[4].Value);
				newform.PrescripList = Convert.ToString(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[5].Value);
				newform.PatPrice = Convert.ToInt32(dgvVisits.Rows[dgvVisits.SelectedRows[0].Index].Cells[18].Value);
				newform.MdiParent = base.MdiParent;
				newform.Show();
			}
			else
			{
				MessageBox.Show("Visits not available to select.", Helpers.Caption, MessageBoxButtons.OK);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtPaid_Leave(object sender, EventArgs e)
	{
		try
		{
			Calc_Total_Balance(chkFromPaid: true);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtMedPrc_Leave(object sender, EventArgs e)
	{
		try
		{
			Calc_Total_Balance();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtPatPrc_Leave(object sender, EventArgs e)
	{
		try
		{
			Calc_Total_Balance();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtSugPrc_Leave(object sender, EventArgs e)
	{
		try
		{
			Calc_Total_Balance();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtConsPrc_Leave(object sender, EventArgs e)
	{
		try
		{
			Calc_Total_Balance();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}
}
