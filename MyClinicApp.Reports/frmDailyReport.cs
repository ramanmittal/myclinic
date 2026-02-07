using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.DAL;

namespace MyClinicApp.Reports;

public class frmDailyReport : Form
{
	private IContainer components = null;

	private Button btnClose;

	private Label lblReport;

	private DataGridView dgvReport;

	private Label lblStartDate;

	private Label lblEndDate;

	private TextBox txtStartDate;

	private TextBox txtEndDate;

	private Button btnGenerateReport;

	private ProgressBar pgStatus;

	private Label lblStatus;

	private GroupBox grpYearlyReportFormat;

	private RadioButton rdbName;

	private RadioButton rdbVisits;

	public frmDailyReport()
	{
		InitializeComponent();
		pgStatus.Minimum = 0;
		pgStatus.Maximum = 10;
	}

	private void frmDailyReport_Load(object sender, EventArgs e)
	{
		SetProgress(1, isComplete: false);
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			DateTime StartDate = Convert.ToDateTime(txtStartDate.Text);
			DateTime EndDate = Convert.ToDateTime(txtEndDate.Text);
			SetProgress(1, isComplete: false);
			if (rdbName.Checked)
			{
				dgvReport.DataSource = MiscDB.GetDailyDetailsByName(StartDate, EndDate);
			}
			else
			{
				dgvReport.DataSource = MiscDB.GetDailyDetailsByVisits(StartDate, EndDate);
			}
			SetProgress(1, isComplete: false);
			lblReport.Text = VisitsController.GetVisitsDailyReport(StartDate, EndDate).Replace(":::", Environment.NewLine);
			SetProgress(1, isComplete: true);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void frmDailyReport_Activated(object sender, EventArgs e)
	{
		try
		{
			Form.ActiveForm.Activate();
			txtStartDate.Text = DateTime.Now.Date.AddDays(-1 * (DateTime.Now.Day - 1)).ToString("dd/MM/yyyy");
			txtEndDate.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
			DateTime StartDate = Convert.ToDateTime(txtStartDate.Text);
			DateTime EndDate = Convert.ToDateTime(txtEndDate.Text);
			SetProgress(1, isComplete: false);
			if (rdbName.Checked)
			{
				dgvReport.DataSource = MiscDB.GetDailyDetailsByName(DateTime.Now.Date, DateTime.Now.Date);
			}
			else
			{
				dgvReport.DataSource = MiscDB.GetDailyDetailsByVisits(DateTime.Now.Date, DateTime.Now.Date);
			}
			SetProgress(1, isComplete: false);
			lblReport.Text = VisitsController.GetVisitsDailyReport(StartDate, EndDate).Replace(":::", Environment.NewLine);
			SetProgress(1, isComplete: true);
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
		Application.DoEvents();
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
		this.btnClose = new System.Windows.Forms.Button();
		this.lblReport = new System.Windows.Forms.Label();
		this.dgvReport = new System.Windows.Forms.DataGridView();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.lblEndDate = new System.Windows.Forms.Label();
		this.txtStartDate = new System.Windows.Forms.TextBox();
		this.txtEndDate = new System.Windows.Forms.TextBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.pgStatus = new System.Windows.Forms.ProgressBar();
		this.lblStatus = new System.Windows.Forms.Label();
		this.grpYearlyReportFormat = new System.Windows.Forms.GroupBox();
		this.rdbName = new System.Windows.Forms.RadioButton();
		this.rdbVisits = new System.Windows.Forms.RadioButton();
		((System.ComponentModel.ISupportInitialize)this.dgvReport).BeginInit();
		this.grpYearlyReportFormat.SuspendLayout();
		base.SuspendLayout();
		this.btnClose.Location = new System.Drawing.Point(735, 385);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new System.Drawing.Size(147, 23);
		this.btnClose.TabIndex = 1;
		this.btnClose.Text = "Close";
		this.btnClose.UseVisualStyleBackColor = true;
		this.btnClose.Click += new System.EventHandler(btnClose_Click);
		this.lblReport.AutoSize = true;
		this.lblReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblReport.Location = new System.Drawing.Point(12, 68);
		this.lblReport.Name = "lblReport";
		this.lblReport.Size = new System.Drawing.Size(41, 13);
		this.lblReport.TabIndex = 2;
		this.lblReport.Text = "label1";
		this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvReport.Location = new System.Drawing.Point(197, 8);
		this.dgvReport.Name = "dgvReport";
		this.dgvReport.Size = new System.Drawing.Size(685, 368);
		this.dgvReport.TabIndex = 3;
		this.lblStartDate.AutoSize = true;
		this.lblStartDate.Location = new System.Drawing.Point(12, 9);
		this.lblStartDate.Name = "lblStartDate";
		this.lblStartDate.Size = new System.Drawing.Size(55, 13);
		this.lblStartDate.TabIndex = 4;
		this.lblStartDate.Text = "Start Date";
		this.lblEndDate.AutoSize = true;
		this.lblEndDate.Location = new System.Drawing.Point(12, 35);
		this.lblEndDate.Name = "lblEndDate";
		this.lblEndDate.Size = new System.Drawing.Size(52, 13);
		this.lblEndDate.TabIndex = 5;
		this.lblEndDate.Text = "End Date";
		this.txtStartDate.Location = new System.Drawing.Point(77, 6);
		this.txtStartDate.Name = "txtStartDate";
		this.txtStartDate.Size = new System.Drawing.Size(100, 20);
		this.txtStartDate.TabIndex = 6;
		this.txtStartDate.Text = "01/10/2018";
		this.txtEndDate.Location = new System.Drawing.Point(77, 30);
		this.txtEndDate.Name = "txtEndDate";
		this.txtEndDate.Size = new System.Drawing.Size(100, 20);
		this.txtEndDate.TabIndex = 7;
		this.txtEndDate.Text = "30/10/2018";
		this.btnGenerateReport.Location = new System.Drawing.Point(584, 384);
		this.btnGenerateReport.Name = "btnGenerateReport";
		this.btnGenerateReport.Size = new System.Drawing.Size(144, 23);
		this.btnGenerateReport.TabIndex = 8;
		this.btnGenerateReport.Text = "Generate Report";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.btnGenerateReport.Click += new System.EventHandler(btnGenerateReport_Click);
		this.pgStatus.Location = new System.Drawing.Point(12, 385);
		this.pgStatus.Name = "pgStatus";
		this.pgStatus.Size = new System.Drawing.Size(207, 20);
		this.pgStatus.TabIndex = 30;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Location = new System.Drawing.Point(227, 389);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(0, 13);
		this.lblStatus.TabIndex = 31;
		this.grpYearlyReportFormat.Controls.Add(this.rdbName);
		this.grpYearlyReportFormat.Controls.Add(this.rdbVisits);
		this.grpYearlyReportFormat.Location = new System.Drawing.Point(12, 340);
		this.grpYearlyReportFormat.Name = "grpYearlyReportFormat";
		this.grpYearlyReportFormat.Size = new System.Drawing.Size(179, 39);
		this.grpYearlyReportFormat.TabIndex = 35;
		this.grpYearlyReportFormat.TabStop = false;
		this.grpYearlyReportFormat.Text = "Sort By";
		this.rdbName.AutoSize = true;
		this.rdbName.Location = new System.Drawing.Point(91, 17);
		this.rdbName.Name = "rdbName";
		this.rdbName.Size = new System.Drawing.Size(53, 17);
		this.rdbName.TabIndex = 1;
		this.rdbName.Text = "Name";
		this.rdbName.UseVisualStyleBackColor = true;
		this.rdbVisits.AutoSize = true;
		this.rdbVisits.Checked = true;
		this.rdbVisits.Location = new System.Drawing.Point(6, 17);
		this.rdbVisits.Name = "rdbVisits";
		this.rdbVisits.Size = new System.Drawing.Size(70, 17);
		this.rdbVisits.TabIndex = 0;
		this.rdbVisits.TabStop = true;
		this.rdbVisits.Text = "Visit Date";
		this.rdbVisits.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(888, 416);
		base.Controls.Add(this.grpYearlyReportFormat);
		base.Controls.Add(this.lblStatus);
		base.Controls.Add(this.pgStatus);
		base.Controls.Add(this.btnGenerateReport);
		base.Controls.Add(this.txtEndDate);
		base.Controls.Add(this.txtStartDate);
		base.Controls.Add(this.lblEndDate);
		base.Controls.Add(this.lblStartDate);
		base.Controls.Add(this.dgvReport);
		base.Controls.Add(this.lblReport);
		base.Controls.Add(this.btnClose);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmDailyReport";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Daily Report";
		base.Activated += new System.EventHandler(frmDailyReport_Activated);
		base.Load += new System.EventHandler(frmDailyReport_Load);
		((System.ComponentModel.ISupportInitialize)this.dgvReport).EndInit();
		this.grpYearlyReportFormat.ResumeLayout(false);
		this.grpYearlyReportFormat.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
