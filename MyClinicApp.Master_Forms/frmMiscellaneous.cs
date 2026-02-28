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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvMiscList = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMiscList)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgvMiscList);
            this.groupBox1.Location = new System.Drawing.Point(3, 5);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(836, 313);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Values";
            // 
            // dgvMiscList
            // 
			this.dgvMiscList.AutoSize = true;
			this.dgvMiscList.Dock = DockStyle.Fill;
			this.dgvMiscList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvMiscList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMiscList.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvMiscList.Location = new System.Drawing.Point(11, 20);
            this.dgvMiscList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvMiscList.Name = "dgvMiscList";
            this.dgvMiscList.ReadOnly = true;
            this.dgvMiscList.RowHeadersWidth = 51;
            this.dgvMiscList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMiscList.ShowEditingIcon = false;
            this.dgvMiscList.Size = new System.Drawing.Size(815, 282);
            this.dgvMiscList.TabIndex = 0;
            //this.dgvMiscList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMiscList_CellContentClick);
            //this.dgvMiscList.SelectionChanged += new System.EventHandler(this.dgvMiscList_SelectionChanged);
            // 
            // frmMiscellaneous
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(845, 420);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMiscellaneous";
            this.Text = "Miscellaneous";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMiscList)).EndInit();
            this.ResumeLayout(false);

	}

	public frmMiscellaneous()
	{
		InitializeComponent();
		dgvMiscList.DataSource = MiscController.GetMiscItems();
		//btnSave.Tag = string.Empty;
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
		//btnSave.Tag = miscDetails.Id;
		//txtKey.Text = miscDetails.Key;
		//txtValue.Text = miscDetails.Value;
		//chkDeactivate.Checked = miscDetails.Active;
	}

	//private void btnSave_Click(object sender, EventArgs e)
	//{
	//	if (Convert.ToString(btnSave.Tag) == string.Empty)
	//	{
	//		MessageBox.Show("Please select record to be updated.", Helpers.Caption, MessageBoxButtons.OK);
	//		return;
	//	}
	//	MiscController.Update(txtKey.Text, txtValue.Text, Convert.ToInt32(btnSave.Tag));
	//	MessageBox.Show("Record updated successfully.", Helpers.Caption, MessageBoxButtons.OK);
	//}

	//private void dgvMiscList_SelectionChanged(object sender, EventArgs e)
	//{
	//	if (dgvMiscList.SelectedRows.Count > 0)
	//	{
	//		filldetails(Convert.ToInt32(dgvMiscList.SelectedRows[0].Cells["id"].Value));
	//	}
	//}
}
