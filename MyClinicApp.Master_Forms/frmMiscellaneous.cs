using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;

namespace MyClinicApp.Master_Forms;

public class frmMiscellaneous : Form
{
	private IContainer components = null;

	private GroupBox groupBox2;

	private Button btnSave;

	private Button btnCancel;

	private CheckBox chkDeactivate;

	private TextBox txtValue;

	private Label lblValue;

	private TextBox txtKey;

	private Label label4;

	private GroupBox groupBox1;

	private DataGridView dgvMiscList;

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
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.chkDeactivate = new System.Windows.Forms.CheckBox();
		this.txtValue = new System.Windows.Forms.TextBox();
		this.lblValue = new System.Windows.Forms.Label();
		this.txtKey = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.dgvMiscList = new System.Windows.Forms.DataGridView();
		this.groupBox2.SuspendLayout();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvMiscList).BeginInit();
		base.SuspendLayout();
		this.groupBox2.Controls.Add(this.btnSave);
		this.groupBox2.Controls.Add(this.btnCancel);
		this.groupBox2.Controls.Add(this.chkDeactivate);
		this.groupBox2.Controls.Add(this.txtValue);
		this.groupBox2.Controls.Add(this.lblValue);
		this.groupBox2.Controls.Add(this.txtKey);
		this.groupBox2.Controls.Add(this.label4);
		this.groupBox2.Location = new System.Drawing.Point(2, 266);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(627, 76);
		this.groupBox2.TabIndex = 5;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Miscellaneous Details";
		this.btnSave.Location = new System.Drawing.Point(431, 46);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(87, 23);
		this.btnSave.TabIndex = 26;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		this.btnCancel.Location = new System.Drawing.Point(529, 47);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(87, 23);
		this.btnCancel.TabIndex = 25;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.chkDeactivate.AutoSize = true;
		this.chkDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.chkDeactivate.Location = new System.Drawing.Point(535, 18);
		this.chkDeactivate.Name = "chkDeactivate";
		this.chkDeactivate.Size = new System.Drawing.Size(75, 17);
		this.chkDeactivate.TabIndex = 24;
		this.chkDeactivate.Text = "Deactivate";
		this.chkDeactivate.UseVisualStyleBackColor = true;
		this.chkDeactivate.Visible = false;
		this.txtValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtValue.Location = new System.Drawing.Point(284, 17);
		this.txtValue.Name = "txtValue";
		this.txtValue.Size = new System.Drawing.Size(332, 20);
		this.txtValue.TabIndex = 15;
		this.lblValue.AutoSize = true;
		this.lblValue.Location = new System.Drawing.Point(241, 20);
		this.lblValue.Name = "lblValue";
		this.lblValue.Size = new System.Drawing.Size(34, 13);
		this.lblValue.TabIndex = 14;
		this.lblValue.Text = "Value";
		this.txtKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtKey.Location = new System.Drawing.Point(35, 17);
		this.txtKey.Name = "txtKey";
		this.txtKey.ReadOnly = true;
		this.txtKey.Size = new System.Drawing.Size(197, 20);
		this.txtKey.TabIndex = 13;
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(5, 21);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(25, 13);
		this.label4.TabIndex = 12;
		this.label4.Text = "Key";
		this.groupBox1.Controls.Add(this.dgvMiscList);
		this.groupBox1.Location = new System.Drawing.Point(2, 4);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(627, 254);
		this.groupBox1.TabIndex = 4;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Values";
		this.dgvMiscList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvMiscList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		this.dgvMiscList.Location = new System.Drawing.Point(8, 16);
		this.dgvMiscList.Name = "dgvMiscList";
		this.dgvMiscList.ReadOnly = true;
		this.dgvMiscList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvMiscList.ShowEditingIcon = false;
		this.dgvMiscList.Size = new System.Drawing.Size(611, 229);
		this.dgvMiscList.TabIndex = 0;
		this.dgvMiscList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvMiscList_CellContentClick);
		this.dgvMiscList.SelectionChanged += new System.EventHandler(dgvMiscList_SelectionChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(634, 341);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.groupBox1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmMiscellaneous";
		this.Text = "Miscellaneous";
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvMiscList).EndInit();
		base.ResumeLayout(false);
	}

	public frmMiscellaneous()
	{
		InitializeComponent();
		dgvMiscList.DataSource = MiscController.GetMiscList();
		btnSave.Tag = string.Empty;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void dgvMiscList_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex >= 0)
		{
			filldetails(Convert.ToInt32(dgvMiscList.Rows[e.RowIndex].Cells[0].Value));
		}
	}

	private void filldetails(int VisitId)
	{
		Misc miscInitial = new Misc();
		miscInitial.Id = VisitId;
		Misc miscDetails = MiscController.GetMiscItem(miscInitial);
		btnSave.Tag = miscDetails.Id;
		txtKey.Text = miscDetails.Key;
		txtValue.Text = miscDetails.Value;
		chkDeactivate.Checked = miscDetails.Active;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		if (Convert.ToString(btnSave.Tag) == string.Empty)
		{
			MessageBox.Show("Please select record to be updated.", Helpers.Caption, MessageBoxButtons.OK);
			return;
		}
		MiscController.Update(txtKey.Text, txtValue.Text, Convert.ToInt32(btnSave.Tag));
		MessageBox.Show("Record updated successfully.", Helpers.Caption, MessageBoxButtons.OK);
	}

	private void dgvMiscList_SelectionChanged(object sender, EventArgs e)
	{
		if (dgvMiscList.SelectedRows.Count > 0)
		{
			filldetails(Convert.ToInt32(dgvMiscList.SelectedRows[0].Cells["id"].Value));
		}
	}
}
