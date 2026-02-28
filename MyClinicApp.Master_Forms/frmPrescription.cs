using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;

namespace MyClinicApp.Master_Forms;

public class frmPrescription : Form
{
	private IContainer components = null;
	private GroupBox groupBox1;
	private DataGridView dgvPrescription;
	private TextBox txtPrescriptionName;
	private Label lblName;
	private Button btnSave;
	private Button btnCancel;

	public frmPrescription()
	{
		InitializeComponent();
		LoadPrescriptionList();
	}

	private void LoadPrescriptionList()
	{
		try
		{
			var list = PrescriptionNameController.GetPrescriptionName(true);
			dgvPrescription.DataSource = list;
			// hide id column, adjust name column
			if (dgvPrescription.Columns["PrescripId"] != null)
			{
				dgvPrescription.Columns["PrescripId"].Visible = false;
			}
			if (dgvPrescription.Columns["PrescripName"] != null)
			{
				dgvPrescription.Columns["PrescripName"].HeaderText = "Prescription Name";
				dgvPrescription.Columns["PrescripName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
			// add delete button column if missing
			if (!dgvPrescription.Columns.Cast<DataGridViewColumn>().Any(c => c.Name == "colDelete"))
			{
				DataGridViewButtonColumn delCol = new DataGridViewButtonColumn();
				delCol.Name = "colDelete";
				delCol.HeaderText = "Delete";
				delCol.Text = "Delete";
				delCol.UseColumnTextForButtonValue = true;
				delCol.Width = 70;
				dgvPrescription.Columns.Add(delCol);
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
			string name = (txtPrescriptionName.Text ?? string.Empty).Trim();
			if (string.IsNullOrEmpty(name))
			{
				MessageBox.Show("Please enter prescription name.", Helpers.Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
				txtPrescriptionName.Focus();
				return;
			}
			PrescriptionNameController.Insert(name);
			txtPrescriptionName.Text = string.Empty;
			LoadPrescriptionList();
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

	private void dgvPrescription_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (e.RowIndex >= 0 && dgvPrescription.Columns[e.ColumnIndex].Name == "colDelete")
			{
				object val = dgvPrescription.Rows[e.RowIndex].Cells["PrescripId"].Value;
				if (val != null && int.TryParse(val.ToString(), out int id))
				{
					if (MessageBox.Show("Are you sure you want to delete this prescription name?", Helpers.Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						PrescriptionNameController.Delete(id);
						LoadPrescriptionList();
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
            this.dgvPrescription = new System.Windows.Forms.DataGridView();
            this.txtPrescriptionName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescription)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvPrescription);
            this.groupBox1.Location = new System.Drawing.Point(8, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(480, 260);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Prescription List";
            // 
            // dgvPrescription
            // 
            this.dgvPrescription.AllowUserToAddRows = false;
            this.dgvPrescription.AllowUserToDeleteRows = false;
            this.dgvPrescription.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrescription.Location = new System.Drawing.Point(10, 20);
            this.dgvPrescription.MultiSelect = false;
            this.dgvPrescription.Name = "dgvPrescription";
            this.dgvPrescription.ReadOnly = true;
            this.dgvPrescription.RowHeadersWidth = 51;
            this.dgvPrescription.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrescription.Size = new System.Drawing.Size(460, 230);
            this.dgvPrescription.TabIndex = 0;
            this.dgvPrescription.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrescription_CellContentClick);
            // 
            // txtPrescriptionName
            // 
            this.txtPrescriptionName.Location = new System.Drawing.Point(132, 280);
            this.txtPrescriptionName.Name = "txtPrescriptionName";
            this.txtPrescriptionName.Size = new System.Drawing.Size(356, 22);
            this.txtPrescriptionName.TabIndex = 1;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(8, 283);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(118, 16);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Prescription Name";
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
            // frmPrescription
            // 
            this.ClientSize = new System.Drawing.Size(496, 350);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtPrescriptionName);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPrescription";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Prescription Names";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrescription)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

	}
}