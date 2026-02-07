using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.Popups;

public class frmHistory : Form
{
	private IContainer components = null;

	private Label label1;

	private TextBox txtConstitution;

	private Label label2;

	private TextBox txtHistory;

	private Button btnOk;

	private Button btnEdit;

	public frmHistory()
	{
		try
		{
			InitializeComponent();
			RefreshData();
			btnOk.Text = "&Ok";
			btnEdit.Text = "&Edit";
			txtHistory.ReadOnly = true;
			txtHistory.BackColor = Color.LightGray;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		try
		{
			if (btnOk.Text.ToUpper() == "&OK")
			{
				Close();
			}
			else if (MessageBox.Show("Are you sure, you want to close without saving changes?", Helpers.Caption, MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				Close();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnEdit_Click(object sender, EventArgs e)
	{
		try
		{
			Patient patientDetails = new Patient();
			if (btnEdit.Text.ToUpper() == "&EDIT")
			{
				btnOk.Text = "&Cancel";
				btnEdit.Text = "&Save";
				txtHistory.ReadOnly = false;
				txtHistory.BackColor = Color.White;
				return;
			}
			patientDetails = PatientController.GetPatient(Main_Form.PatientId);
			patientDetails.PatHistory = txtHistory.Text.Trim().Replace(Environment.NewLine, "|$|");
			PatientController.Update(patientDetails);
			btnOk.Text = "&Ok";
			btnEdit.Text = "&Edit";
			txtHistory.ReadOnly = true;
			txtHistory.BackColor = Color.LightGray;
			RefreshData();
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void RefreshData()
	{
		Patient patientDetails = new Patient();
		patientDetails = PatientController.GetPatient(Main_Form.PatientId);
		txtHistory.Text = patientDetails.PatHistory.ToString().Replace("|$|", Environment.NewLine);
		txtConstitution.Text = Helpers.CreateConstitution(patientDetails.PatHistory);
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
		this.label1 = new System.Windows.Forms.Label();
		this.txtConstitution = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.txtHistory = new System.Windows.Forms.TextBox();
		this.btnOk = new System.Windows.Forms.Button();
		this.btnEdit = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.Black;
		this.label1.Location = new System.Drawing.Point(11, 11);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(77, 16);
		this.label1.TabIndex = 77;
		this.label1.Text = "Constitution";
		this.txtConstitution.BackColor = System.Drawing.Color.LightGray;
		this.txtConstitution.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtConstitution.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtConstitution.ForeColor = System.Drawing.Color.Black;
		this.txtConstitution.Location = new System.Drawing.Point(94, 10);
		this.txtConstitution.Multiline = true;
		this.txtConstitution.Name = "txtConstitution";
		this.txtConstitution.ReadOnly = true;
		this.txtConstitution.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtConstitution.Size = new System.Drawing.Size(727, 103);
		this.txtConstitution.TabIndex = 76;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.Color.Black;
		this.label2.Location = new System.Drawing.Point(12, 123);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(49, 16);
		this.label2.TabIndex = 79;
		this.label2.Text = "History";
		this.txtHistory.BackColor = System.Drawing.Color.LightGray;
		this.txtHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtHistory.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtHistory.ForeColor = System.Drawing.Color.Black;
		this.txtHistory.Location = new System.Drawing.Point(95, 122);
		this.txtHistory.Multiline = true;
		this.txtHistory.Name = "txtHistory";
		this.txtHistory.ReadOnly = true;
		this.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtHistory.Size = new System.Drawing.Size(727, 213);
		this.txtHistory.TabIndex = 78;
		this.btnOk.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOk.ForeColor = System.Drawing.Color.Black;
		this.btnOk.Location = new System.Drawing.Point(336, 339);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new System.Drawing.Size(87, 24);
		this.btnOk.TabIndex = 80;
		this.btnOk.Text = "&Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new System.EventHandler(btnOk_Click);
		this.btnEdit.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnEdit.ForeColor = System.Drawing.Color.Black;
		this.btnEdit.Location = new System.Drawing.Point(440, 339);
		this.btnEdit.Name = "btnEdit";
		this.btnEdit.Size = new System.Drawing.Size(87, 24);
		this.btnEdit.TabIndex = 81;
		this.btnEdit.Text = "&Edit";
		this.btnEdit.UseVisualStyleBackColor = true;
		this.btnEdit.Click += new System.EventHandler(btnEdit_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(824, 368);
		base.ControlBox = false;
		base.Controls.Add(this.btnEdit);
		base.Controls.Add(this.btnOk);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.txtHistory);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.txtConstitution);
		base.Name = "frmHistory";
		this.Text = "History View";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
