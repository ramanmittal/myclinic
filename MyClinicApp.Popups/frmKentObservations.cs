using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.Popups;

public class frmKentObservations : Form
{
	private IContainer components = null;

	private GroupBox groupBox1;

	private Label label16;

	private Label txtKentRemarks;

	private Label txtKentInference;

	private ComboBox cmbKentObservation;

	private Label lblNewKentInference;

	private Label lblNewKentObs;

	private Button btnCancel;

	private Button btnOk;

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
		this.label16 = new System.Windows.Forms.Label();
		this.txtKentRemarks = new System.Windows.Forms.Label();
		this.txtKentInference = new System.Windows.Forms.Label();
		this.cmbKentObservation = new System.Windows.Forms.ComboBox();
		this.lblNewKentInference = new System.Windows.Forms.Label();
		this.lblNewKentObs = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnOk = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.label16);
		this.groupBox1.Controls.Add(this.txtKentRemarks);
		this.groupBox1.Controls.Add(this.txtKentInference);
		this.groupBox1.Controls.Add(this.cmbKentObservation);
		this.groupBox1.Controls.Add(this.lblNewKentInference);
		this.groupBox1.Controls.Add(this.lblNewKentObs);
		this.groupBox1.Location = new System.Drawing.Point(3, 2);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(714, 255);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label16.ForeColor = System.Drawing.Color.Black;
		this.label16.Location = new System.Drawing.Point(5, 145);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(91, 16);
		this.label16.TabIndex = 87;
		this.label16.Text = "Kent Remarks";
		this.txtKentRemarks.AutoEllipsis = true;
		this.txtKentRemarks.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtKentRemarks.ForeColor = System.Drawing.Color.Black;
		this.txtKentRemarks.Location = new System.Drawing.Point(115, 145);
		this.txtKentRemarks.Name = "txtKentRemarks";
		this.txtKentRemarks.Size = new System.Drawing.Size(593, 101);
		this.txtKentRemarks.TabIndex = 86;
		this.txtKentRemarks.Text = "remarks";
		this.txtKentInference.AutoEllipsis = true;
		this.txtKentInference.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtKentInference.ForeColor = System.Drawing.Color.Black;
		this.txtKentInference.Location = new System.Drawing.Point(114, 51);
		this.txtKentInference.Name = "txtKentInference";
		this.txtKentInference.Size = new System.Drawing.Size(592, 88);
		this.txtKentInference.TabIndex = 85;
		this.txtKentInference.Text = "inference";
		this.cmbKentObservation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbKentObservation.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbKentObservation.ForeColor = System.Drawing.Color.Black;
		this.cmbKentObservation.FormattingEnabled = true;
		this.cmbKentObservation.Location = new System.Drawing.Point(115, 19);
		this.cmbKentObservation.Name = "cmbKentObservation";
		this.cmbKentObservation.Size = new System.Drawing.Size(594, 24);
		this.cmbKentObservation.TabIndex = 84;
		this.cmbKentObservation.SelectedValueChanged += new System.EventHandler(cmbKentObservation_SelectedValueChanged);
		this.lblNewKentInference.AutoSize = true;
		this.lblNewKentInference.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewKentInference.ForeColor = System.Drawing.Color.Black;
		this.lblNewKentInference.Location = new System.Drawing.Point(6, 51);
		this.lblNewKentInference.Name = "lblNewKentInference";
		this.lblNewKentInference.Size = new System.Drawing.Size(91, 16);
		this.lblNewKentInference.TabIndex = 83;
		this.lblNewKentInference.Text = "Kent Inference";
		this.lblNewKentObs.AutoSize = true;
		this.lblNewKentObs.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewKentObs.ForeColor = System.Drawing.Color.Black;
		this.lblNewKentObs.Location = new System.Drawing.Point(6, 21);
		this.lblNewKentObs.Name = "lblNewKentObs";
		this.lblNewKentObs.Size = new System.Drawing.Size(107, 16);
		this.lblNewKentObs.TabIndex = 82;
		this.lblNewKentObs.Text = "Kent Observation";
		this.btnCancel.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.ForeColor = System.Drawing.Color.Black;
		this.btnCancel.Location = new System.Drawing.Point(354, 261);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(87, 24);
		this.btnCancel.TabIndex = 76;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnOk.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOk.ForeColor = System.Drawing.Color.Black;
		this.btnOk.Location = new System.Drawing.Point(254, 261);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new System.Drawing.Size(87, 24);
		this.btnOk.TabIndex = 75;
		this.btnOk.Text = "&Ok";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new System.EventHandler(btnOk_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(721, 288);
		base.ControlBox = false;
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOk);
		base.Controls.Add(this.groupBox1);
		base.Name = "frmKentObservations";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Kent Observations";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	public frmKentObservations()
	{
		try
		{
			InitializeComponent();
			cmbKentObservation.DisplayMember = Helpers.KentObservationKey;
			cmbKentObservation.ValueMember = Helpers.KentObservationValue;
			cmbKentObservation.DataSource = new BindingSource(KentObservationController.GetObservations(), null);
			FillKentObservation(Convert.ToInt32(cmbKentObservation.SelectedValue));
			if (Main_Form.KentObsID > 0)
			{
				cmbKentObservation.SelectedValue = Main_Form.KentObsID;
			}
			else
			{
				cmbKentObservation.SelectedValue = 1;
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void cmbKentObservation_SelectedValueChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbKentObservation.SelectedValue != null)
			{
				FillKentObservation(Convert.ToInt32(cmbKentObservation.SelectedValue));
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void FillKentObservation(int KentId)
	{
		try
		{
			KentObservation KentObs = new KentObservation();
			KentObs = KentObservationController.GetObservation(Convert.ToInt32(cmbKentObservation.SelectedValue));
			txtKentInference.Text = KentObs.Inference;
			txtKentRemarks.Text = KentObs.NextStep + KentObs.Remarks;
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

	private void btnOk_Click(object sender, EventArgs e)
	{
		try
		{
			Main_Form.KentObsText = ((KentObservation)cmbKentObservation.SelectedItem).KentDesc;
			Main_Form.KentObsID = Convert.ToInt32(cmbKentObservation.SelectedValue);
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}
}
