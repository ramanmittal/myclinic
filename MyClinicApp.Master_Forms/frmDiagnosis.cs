using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;

namespace MyClinicApp.Master_Forms;

public class frmDiagnosis : Form
{
	private IContainer components = null;
	private GroupBox groupBox1;
	private DataGridView dgvDiagnosis;
	private TextBox txtDiagnosisName;
	private Label lblName;
	private Button btnSave;
	private Button btnCancel;

	public frmDiagnosis()
	{
		InitializeComponent();
		LoadDiagnosisList();
	}

	private void LoadDiagnosisList()
	{
		try
		{
            var list = DiagnosisNameController.GetDiagnosisName();
            list = new DiagnosisNameCollection(list.Where(x => x.DiagnosisId != 0).ToList());
            dgvDiagnosis.DataSource = list;
            // Ensure columns: hide id, set header
            if (dgvDiagnosis.Columns["DiagnosisId"] != null)
			{
				dgvDiagnosis.Columns["DiagnosisId"].Visible = false;
			}
			if (dgvDiagnosis.Columns["Diagnosis_Name"] != null)
			{
				dgvDiagnosis.Columns["Diagnosis_Name"].HeaderText = "Diagnosis Name";
				dgvDiagnosis.Columns["Diagnosis_Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
			// Ensure delete button column exists once
			if (!dgvDiagnosis.Columns.Cast<DataGridViewColumn>().Any(c => c.Name == "colDelete"))
			{
				DataGridViewButtonColumn delCol = new DataGridViewButtonColumn();
				delCol.Name = "colDelete";
				delCol.HeaderText = "Delete";
				delCol.Text = "Delete";
				delCol.UseColumnTextForButtonValue = true;
				delCol.Width = 70;
				dgvDiagnosis.Columns.Add(delCol);
			}
		}
		catch (Exception ex)
		{
			Helpers.ErrorHandler(ex);
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			string name = (txtDiagnosisName.Text ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(name))
			{
				MessageBox.Show("Please enter diagnosis name.", Helpers.Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
				txtDiagnosisName.Focus();
				return;
			}
			DiagnosisNameController.Insert(name);
			txtDiagnosisName.Text = string.Empty;
			LoadDiagnosisList();
		}
		catch (Exception ex)
		{
			Helpers.ErrorHandler(ex);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void dgvDiagnosis_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (e.RowIndex >= 0 && dgvDiagnosis.Columns[e.ColumnIndex].Name == "colDelete")
			{
				int id = 0;
				object val = dgvDiagnosis.Rows[e.RowIndex].Cells["DiagnosisId"].Value;
				if (val != null && int.TryParse(val.ToString(), out id))
				{
					if (MessageBox.Show("Are you sure you want to delete this diagnosis?", Helpers.Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						DiagnosisNameController.Delete(id);
						LoadDiagnosisList();
					}
				}
			}
		}
		catch (Exception ex)
		{
			Helpers.ErrorHandler(ex);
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
		this.dgvDiagnosis = new System.Windows.Forms.DataGridView();
		this.txtDiagnosisName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)(this.dgvDiagnosis)).BeginInit();
		this.SuspendLayout();
		// 
		// groupBox1
		// 
		this.groupBox1.Controls.Add(this.dgvDiagnosis);
		this.groupBox1.Location = new System.Drawing.Point(8, 8);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(480, 260);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Diagnosis List";
		// 
		// dgvDiagnosis
		// 
		this.dgvDiagnosis.AllowUserToAddRows = false;
		this.dgvDiagnosis.AllowUserToDeleteRows = false;
		this.dgvDiagnosis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvDiagnosis.Location = new System.Drawing.Point(10, 20);
		this.dgvDiagnosis.MultiSelect = false;
		this.dgvDiagnosis.Name = "dgvDiagnosis";
		this.dgvDiagnosis.ReadOnly = true;
		this.dgvDiagnosis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvDiagnosis.Size = new System.Drawing.Size(460, 230);
		this.dgvDiagnosis.TabIndex = 0;
		this.dgvDiagnosis.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiagnosis_CellContentClick);
		// 
		// txtDiagnosisName
		// 
		this.txtDiagnosisName.Location = new System.Drawing.Point(110, 280);
		this.txtDiagnosisName.Name = "txtDiagnosisName";
		this.txtDiagnosisName.Size = new System.Drawing.Size(378, 22);
		this.txtDiagnosisName.TabIndex = 1;
		// 
		// lblName
		// 
		this.lblName.AutoSize = true;
		this.lblName.Location = new System.Drawing.Point(8, 283);
		this.lblName.Name = "lblName";
		this.lblName.Size = new System.Drawing.Size(96, 16);
		this.lblName.TabIndex = 4;
		this.lblName.Text = "Diagnosis Name";
		// 
		// btnSave
		// 
		this.btnSave.Location = new System.Drawing.Point(110, 310);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(86, 28);
		this.btnSave.TabIndex = 2;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
		// 
		// btnCancel
		// 
		this.btnCancel.Location = new System.Drawing.Point(206, 310);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(86, 28);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
		// 
		// frmDiagnosis
		// 
		this.ClientSize = new System.Drawing.Size(496, 350);
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.lblName);
		this.Controls.Add(this.txtDiagnosisName);
		this.Controls.Add(this.groupBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDiagnosis";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Diagnosis Names";
		this.groupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)(this.dgvDiagnosis)).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}
}