using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp.Popups;

public class frmPrescriptions : Form
{
	private object oldprescrippervisit = new object();

	private IContainer components = null;

	private GroupBox groupBox1;

	private DataGridView dgvPrescription;

	private Button btnOK;

	private Button btnAddRow;

	private Button btnRemoveRow;

	private Button btnCancel;

	public frmPrescriptions()
	{
		try
		{
			InitializeComponent();
			base.StartPosition = FormStartPosition.Manual;
			base.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - base.Width, Screen.PrimaryScreen.WorkingArea.Height - base.Height);
			if (Main_Form.prescriptionlist_CalledFrom == "VisitEntry")
			{
				oldprescrippervisit = Main_Form.prescriptionlist;
				Bind_Grid(IsLoad: true, (PrescriptionPerVisitCollection)Main_Form.prescriptionlist);
			}
			else
			{
				oldprescrippervisit = Main_Form.prescriptionlist_Changes;
				Bind_Grid(IsLoad: true, (PrescriptionPerVisitCollection)Main_Form.prescriptionlist_Changes);
			}
			dgvPrescription.Focus();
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
			PrescriptionPerVisitCollection Newprescrippervisit = new PrescriptionPerVisitCollection();
			PrescriptionPerVisitCollection prescrippervisit = (PrescriptionPerVisitCollection)dgvPrescription.DataSource;
			if (Main_Form.prescriptionlist_CalledFrom == "VisitEntry")
			{
				Main_Form.PatentPrice = 0;
			}
			else
			{
				Main_Form.PatentPrice_Changes = 0;
			}
			foreach (PrescriptionperVisit precrip in prescrippervisit)
			{
				Medicine NewMed = MedicineController.GetMedicine(precrip.MedId);
				if (NewMed.MedType == "1")
				{
					if (Convert.ToInt32(NewMed.Quantity) < Convert.ToInt32(precrip.Dose))
					{
						MessageBox.Show("Medicine " + NewMed.MedName + "(" + NewMed.MedCode + ") is limited in Stock, available quantity (" + NewMed.Quantity + ")." + Environment.NewLine + "Thus, please change the dose to continue.", "My Clinic App", MessageBoxButtons.OK);
						return;
					}
					if (Main_Form.prescriptionlist_CalledFrom == "VisitEntry")
					{
						Main_Form.PatentPrice += Convert.ToInt32(NewMed.Price) * Convert.ToInt32(precrip.Dose);
					}
					else
					{
						Main_Form.PatentPrice_Changes += Convert.ToInt32(NewMed.Price) * Convert.ToInt32(precrip.Dose);
					}
				}
				if (precrip.Dose != "0" && precrip.Dose != string.Empty)
				{
					Newprescrippervisit.Add(precrip);
				}
			}
			if (Main_Form.prescriptionlist_CalledFrom == "VisitEntry")
			{
				Main_Form.prescriptionlist = Newprescrippervisit;
			}
			else
			{
				Main_Form.prescriptionlist_Changes = Newprescrippervisit;
				Main_Form.ChangesDoneinPrescrip = true;
			}
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvPrescription_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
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
			Bind_Grid(IsLoad: false, (PrescriptionPerVisitCollection)dgvPrescription.DataSource);
			dgvPrescription.Focus();
			dgvPrescription.Rows[dgvPrescription.Rows.Count - 1].Selected = true;
			dgvPrescription.CurrentCell = dgvPrescription.Rows[dgvPrescription.Rows.Count - 1].Cells[8];
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void Bind_Grid(bool IsLoad, PrescriptionPerVisitCollection prescrippervisit)
	{
		try
		{
			if (prescrippervisit == null || !IsLoad || prescrippervisit.Count <= 0)
			{
				if (prescrippervisit == null)
				{
					prescrippervisit = new PrescriptionPerVisitCollection();
				}
				prescrippervisit.Add(new PrescriptionperVisit(0, Main_Form.PatientId, 0, 0, 1, string.Empty));
			}
			dgvPrescription.DataSource = null;
			dgvPrescription.DataSource = prescrippervisit;
			for (int iCol = 0; iCol <= dgvPrescription.Columns.Count - 1; iCol++)
			{
				dgvPrescription.Columns[iCol].Visible = false;
			}
			DataGridViewComboBoxColumn cmbMed = new DataGridViewComboBoxColumn();
			cmbMed.DataSource = MedicineController.GetMedicineWithCode();
			cmbMed.DisplayMember = "MedName";
			cmbMed.ValueMember = "MedId";
			cmbMed.Width = Convert.ToInt32((double)dgvPrescription.Width * 0.5);
			cmbMed.HeaderText = "Medicine Name";
			cmbMed.DataPropertyName = "MedId";
			dgvPrescription.Columns.Add(cmbMed);
			DataGridViewComboBoxColumn cmbPrescrip = new DataGridViewComboBoxColumn();
			cmbPrescrip.DataSource = PrescriptionNameController.GetPrescriptionName(GetAll: true);
			cmbPrescrip.DisplayMember = "PrescripName";
			cmbPrescrip.ValueMember = "PrescripId";
			cmbPrescrip.Width = Convert.ToInt32((double)dgvPrescription.Width * 0.3);
			cmbPrescrip.HeaderText = "Type";
			cmbPrescrip.DataPropertyName = "PrescripId";
			dgvPrescription.Columns.Add(cmbPrescrip);
			DataGridViewTextBoxColumn txtDosage = new DataGridViewTextBoxColumn();
			txtDosage.Width = Convert.ToInt32((double)dgvPrescription.Width * 0.2);
			txtDosage.HeaderText = "Dose";
			txtDosage.DataPropertyName = "Dose";
			dgvPrescription.Columns.Add(txtDosage);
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
			PrescriptionPerVisitCollection prescriplist = new PrescriptionPerVisitCollection();
			for (int irow = 0; irow <= dgvPrescription.Rows.Count - 1; irow++)
			{
				if (!dgvPrescription.Rows[irow].Selected)
				{
					PrescriptionperVisit prescrip = new PrescriptionperVisit();
					prescrip.PrescripId = Convert.ToInt32(dgvPrescription.Rows[irow].Cells["PrescripId"].Value);
					prescrip.PatId = Convert.ToInt32(dgvPrescription.Rows[irow].Cells["PatId"].Value);
					prescrip.MedId = Convert.ToInt32(dgvPrescription.Rows[irow].Cells["MedId"].Value);
					prescrip.Dose = Convert.ToString(dgvPrescription.Rows[irow].Cells["Dose"].Value);
					prescriplist.Add(prescrip);
				}
			}
			Bind_Grid(IsLoad: true, prescriplist);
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
			if (Main_Form.prescriptionlist_CalledFrom == "VisitEntry")
			{
				Main_Form.precriptionCancel = true;
			}
			else
			{
				Main_Form.precriptionCancel_Changes = true;
			}
			Close();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnRemoveRow = new System.Windows.Forms.Button();
		this.btnAddRow = new System.Windows.Forms.Button();
		this.dgvPrescription = new System.Windows.Forms.DataGridView();
		this.btnOK = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvPrescription).BeginInit();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.btnCancel);
		this.groupBox1.Controls.Add(this.btnRemoveRow);
		this.groupBox1.Controls.Add(this.btnAddRow);
		this.groupBox1.Controls.Add(this.dgvPrescription);
		this.groupBox1.Controls.Add(this.btnOK);
		this.groupBox1.Location = new System.Drawing.Point(7, 3);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Size = new System.Drawing.Size(653, 274);
		this.groupBox1.TabIndex = 1;
		this.groupBox1.TabStop = false;
		this.btnCancel.Location = new System.Drawing.Point(452, 242);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(88, 29);
		this.btnCancel.TabIndex = 5;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnRemoveRow.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnRemoveRow.Location = new System.Drawing.Point(327, 242);
		this.btnRemoveRow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnRemoveRow.Name = "btnRemoveRow";
		this.btnRemoveRow.Size = new System.Drawing.Size(119, 28);
		this.btnRemoveRow.TabIndex = 4;
		this.btnRemoveRow.Text = "&Remove Selected";
		this.btnRemoveRow.UseVisualStyleBackColor = true;
		this.btnRemoveRow.Click += new System.EventHandler(btnRemoveRow_Click);
		this.btnAddRow.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddRow.Location = new System.Drawing.Point(210, 242);
		this.btnAddRow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnAddRow.Name = "btnAddRow";
		this.btnAddRow.Size = new System.Drawing.Size(111, 28);
		this.btnAddRow.TabIndex = 3;
		this.btnAddRow.Text = "&Add New Row";
		this.btnAddRow.UseVisualStyleBackColor = true;
		this.btnAddRow.Click += new System.EventHandler(btnAddRow_Click);
		this.dgvPrescription.AllowUserToDeleteRows = false;
		dataGridViewCellStyle1.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvPrescription.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
		this.dgvPrescription.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvPrescription.DefaultCellStyle = dataGridViewCellStyle2;
		this.dgvPrescription.Location = new System.Drawing.Point(4, 11);
		this.dgvPrescription.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvPrescription.Name = "dgvPrescription";
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvPrescription.RowsDefaultCellStyle = dataGridViewCellStyle3;
		this.dgvPrescription.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvPrescription.Size = new System.Drawing.Size(642, 224);
		this.dgvPrescription.TabIndex = 1;
		this.dgvPrescription.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(dgvPrescription_EditingControlShowing);
		this.btnOK.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnOK.Location = new System.Drawing.Point(93, 242);
		this.btnOK.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnOK.Name = "btnOK";
		this.btnOK.Size = new System.Drawing.Size(111, 28);
		this.btnOK.TabIndex = 2;
		this.btnOK.Text = "&OK";
		this.btnOK.UseVisualStyleBackColor = true;
		this.btnOK.Click += new System.EventHandler(btnOk_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(663, 279);
		base.ControlBox = false;
		base.Controls.Add(this.groupBox1);
		base.Name = "frmPrescriptions";
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Medicine Prescriptions";
		this.groupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvPrescription).EndInit();
		base.ResumeLayout(false);
	}
}
