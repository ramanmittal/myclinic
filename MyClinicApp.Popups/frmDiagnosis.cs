using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.Popups;

public class frmDiagnosis : Form
{
	private IContainer components = null;

	private GroupBox groupBox1;

	private DataGridView dgvDiagnosis;

	private Button btnOK;

	private Button btnAddRow;

	private Button btnRemoveRow;

	public frmDiagnosis()
	{
		try
		{
			InitializeComponent();
			Bind_Grid(IsLoad: true, (VisitDiagnosisCollection)Main_Form.visitdiagnosislist);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		try
		{
			VisitDiagnosisCollection visitdiglist = new VisitDiagnosisCollection();
			for (int irow = 0; irow <= dgvDiagnosis.Rows.Count - 1; irow++)
			{
				if (Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["Dig_Name"].Value) > 0)
				{
					VisitDiagnosis dignosis = new VisitDiagnosis();
					dignosis.VisitDiagnosisId = Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["VisitDiagnosisId"].Value);
					dignosis.PatId = Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["PatId"].Value);
					dignosis.DiagnosisId = Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["Dig_Name"].Value);
					dignosis.VisitId = Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["VisitId"].Value);
					visitdiglist.Add(dignosis);
				}
			}
			Main_Form.visitdiagnosislist = visitdiglist;
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvDiagnosis_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
	{
		try
		{
			if (e.Control is DataGridViewComboBoxEditingControl)
			{
				((ComboBox)e.Control).DropDownStyle = ComboBoxStyle.DropDown;
				((ComboBox)e.Control).AutoCompleteSource = AutoCompleteSource.ListItems;
				((ComboBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnAddRow_Click(object sender, EventArgs e)
	{
		try
		{
			Bind_Grid(IsLoad: false, (VisitDiagnosisCollection)dgvDiagnosis.DataSource);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void Bind_Grid(bool IsLoad, VisitDiagnosisCollection visitdigcollect)
	{
		try
		{
			if (visitdigcollect.Count <= 0 || !IsLoad)
			{
				visitdigcollect.Add(new VisitDiagnosis(0, -100, Main_Form.PatientId, 0));
				//visitdigcollect.Add(new VisitDiagnosis(0, 0, Main_Form.PatientId, 0));
			}
			dgvDiagnosis.DataSource = null;
			dgvDiagnosis.DataSource = visitdigcollect;
			DataGridViewComboBoxColumn cmbDig = new DataGridViewComboBoxColumn();
			cmbDig.DataSource = DiagnosisNameController.GetDiagnosisName();
			cmbDig.DisplayMember = "Diagnosis_Name";
			cmbDig.ValueMember = "DiagnosisId";
			cmbDig.Width = Convert.ToInt32((double)dgvDiagnosis.Width * 0.9);
			cmbDig.HeaderText = "Diagnosis Name";
			cmbDig.Name = "Dig_Name";
			cmbDig.DataPropertyName = "DiagnosisId";
			dgvDiagnosis.Columns.Add(cmbDig);
			dgvDiagnosis.Columns["DiagnosisId"].Visible = false;
			dgvDiagnosis.Columns["VisitDiagnosisId"].Visible = false;
			dgvDiagnosis.Columns["PatId"].Visible = false;
			dgvDiagnosis.Columns["VisitId"].Visible = false;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnRemoveRow_Click(object sender, EventArgs e)
	{
		try
		{
			VisitDiagnosisCollection visitdiglist = new VisitDiagnosisCollection();
			for (int irow = 0; irow <= dgvDiagnosis.Rows.Count - 1; irow++)
			{
				if (Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["Dig_Name"].Value) > 0 && !dgvDiagnosis.Rows[irow].Selected)
				{
					VisitDiagnosis dignosis = new VisitDiagnosis();
					dignosis.VisitDiagnosisId = Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["VisitDiagnosisId"].Value);
					dignosis.PatId = Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["PatId"].Value);
					dignosis.DiagnosisId = Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["Dig_Name"].Value);
					dignosis.VisitId = Convert.ToInt32(dgvDiagnosis.Rows[irow].Cells["VisitId"].Value);
					visitdiglist.Add(dignosis);
				}
			}
			Bind_Grid(IsLoad: true, visitdiglist);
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.btnAddRow = new System.Windows.Forms.Button();
		this.dgvDiagnosis = new System.Windows.Forms.DataGridView();
		this.btnOK = new System.Windows.Forms.Button();
		this.btnRemoveRow = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvDiagnosis).BeginInit();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.btnAddRow);
		this.groupBox1.Controls.Add(this.dgvDiagnosis);
		this.groupBox1.Controls.Add(this.btnOK);
		this.groupBox1.Controls.Add(this.btnRemoveRow);
		this.groupBox1.Location = new System.Drawing.Point(5, 0);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Size = new System.Drawing.Size(517, 382);
		this.groupBox1.TabIndex = 2;
		this.groupBox1.TabStop = false;
		this.btnAddRow.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddRow.Location = new System.Drawing.Point(253, 350);
		this.btnAddRow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnAddRow.Name = "btnAddRow";
		this.btnAddRow.Size = new System.Drawing.Size(111, 28);
		this.btnAddRow.TabIndex = 3;
		this.btnAddRow.Text = "&Add New Row";
		this.btnAddRow.UseVisualStyleBackColor = true;
		this.btnAddRow.Click += new System.EventHandler(btnAddRow_Click);
		this.dgvDiagnosis.AllowUserToDeleteRows = false;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvDiagnosis.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
		this.dgvDiagnosis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvDiagnosis.Location = new System.Drawing.Point(4, 11);
		this.dgvDiagnosis.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvDiagnosis.MultiSelect = false;
		this.dgvDiagnosis.Name = "dgvDiagnosis";
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvDiagnosis.RowsDefaultCellStyle = dataGridViewCellStyle4;
		this.dgvDiagnosis.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvDiagnosis.Size = new System.Drawing.Size(506, 331);
		this.dgvDiagnosis.TabIndex = 1;
		this.dgvDiagnosis.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(dgvDiagnosis_EditingControlShowing);
		this.btnOK.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.Location = new System.Drawing.Point(134, 350);
		this.btnOK.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(111, 28);
		this.btnOK.TabIndex = 2;
		this.btnOK.Text = "&OK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(btnOK_Click);
		this.btnRemoveRow.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnRemoveRow.Location = new System.Drawing.Point(320, 350);
		this.btnRemoveRow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnRemoveRow.Name = "btnRemoveRow";
		this.btnRemoveRow.Size = new System.Drawing.Size(119, 28);
		this.btnRemoveRow.TabIndex = 82;
		this.btnRemoveRow.Text = "&Remove Selected";
		this.btnRemoveRow.UseVisualStyleBackColor = true;
		this.btnRemoveRow.Visible = false;
		this.btnRemoveRow.Click += new System.EventHandler(btnRemoveRow_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(525, 384);
		base.ControlBox = false;
		base.Controls.Add(this.groupBox1);
		base.Name = "frmDiagnosis";
		this.Text = "Diagnosis";
		this.groupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvDiagnosis).EndInit();
		base.ResumeLayout(false);
	}
}
