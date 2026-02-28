using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Popups;

namespace MyClinicApp.Transaction_Forms;

public class frmVisitChanges : Form
{
	private IContainer components = null;

	private GroupBox groupBox1;

	private Label lblVisitNo;

	private Label label3;

	private Label label2;

	private Label lblVisitDate;

	private Button btnCancel;

	private Button btnSave;

	private ComboBox cmbPaymentMode;

	private Label lblModeofPayment;

	private TextBox txtPaid;

	private Label lblAmountPaid;

	private DataGridView dgvVisitPayment;

	private TextBox txtUpdateDate;

	private Label label1;

	private Label lblBalanceAmount;

	private Label lblTotalAmount;

	private Label lblNewMedicine;

	private TextBox txtMedicine;

	private TextBox txtComplaint;

	private Label lblNewComplaint;

	private Button btnAddNew;

	public int VisitID;

	public int PatId;

	public int TotalAmount;

	public int BalanceAmount;

	public int PatPrice;

	public string VisitNo;

	public string Complaint;

	public string PrescripList;

	public DateTime VisitDt;

	public bool InsertMode = true;

	private int VisitChangesID;

	private PrescriptionPerVisitCollection prescripPerVisitCollection = new PrescriptionPerVisitCollection();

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
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.lblNewMedicine = new System.Windows.Forms.Label();
		this.txtMedicine = new System.Windows.Forms.TextBox();
		this.txtComplaint = new System.Windows.Forms.TextBox();
		this.lblNewComplaint = new System.Windows.Forms.Label();
		this.lblBalanceAmount = new System.Windows.Forms.Label();
		this.lblTotalAmount = new System.Windows.Forms.Label();
		this.txtUpdateDate = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
		this.lblModeofPayment = new System.Windows.Forms.Label();
		this.txtPaid = new System.Windows.Forms.TextBox();
		this.lblAmountPaid = new System.Windows.Forms.Label();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.lblVisitNo = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.lblVisitDate = new System.Windows.Forms.Label();
		this.dgvVisitPayment = new System.Windows.Forms.DataGridView();
		this.btnAddNew = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvVisitPayment).BeginInit();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.btnAddNew);
		this.groupBox1.Controls.Add(this.lblNewMedicine);
		this.groupBox1.Controls.Add(this.txtMedicine);
		this.groupBox1.Controls.Add(this.txtComplaint);
		this.groupBox1.Controls.Add(this.lblNewComplaint);
		this.groupBox1.Controls.Add(this.lblBalanceAmount);
		this.groupBox1.Controls.Add(this.lblTotalAmount);
		this.groupBox1.Controls.Add(this.txtUpdateDate);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Controls.Add(this.cmbPaymentMode);
		this.groupBox1.Controls.Add(this.lblModeofPayment);
		this.groupBox1.Controls.Add(this.txtPaid);
		this.groupBox1.Controls.Add(this.lblAmountPaid);
		this.groupBox1.Controls.Add(this.btnCancel);
		this.groupBox1.Controls.Add(this.btnSave);
		this.groupBox1.Controls.Add(this.lblVisitNo);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Controls.Add(this.label2);
		this.groupBox1.Controls.Add(this.lblVisitDate);
		this.groupBox1.Location = new System.Drawing.Point(7, 0);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(494, 216);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.lblNewMedicine.AutoSize = true;
		this.lblNewMedicine.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewMedicine.ForeColor = System.Drawing.Color.Black;
		this.lblNewMedicine.Location = new System.Drawing.Point(8, 145);
		this.lblNewMedicine.Name = "lblNewMedicine";
		this.lblNewMedicine.Size = new System.Drawing.Size(60, 16);
		this.lblNewMedicine.TabIndex = 105;
		this.lblNewMedicine.Text = "Medicine";
		this.txtMedicine.BackColor = System.Drawing.Color.LightGreen;
		this.txtMedicine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtMedicine.Font = new System.Drawing.Font("Arial", 14.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtMedicine.ForeColor = System.Drawing.Color.Gray;
		this.txtMedicine.Location = new System.Drawing.Point(14, 163);
		this.txtMedicine.Multiline = true;
		this.txtMedicine.Name = "txtMedicine";
		this.txtMedicine.ReadOnly = true;
		this.txtMedicine.Size = new System.Drawing.Size(473, 51);
		this.txtMedicine.TabIndex = 103;
		this.txtMedicine.KeyDown += new System.Windows.Forms.KeyEventHandler(txtMedicine_KeyDown);
		this.txtComplaint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtComplaint.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtComplaint.ForeColor = System.Drawing.Color.Black;
		this.txtComplaint.Location = new System.Drawing.Point(12, 106);
		this.txtComplaint.Multiline = true;
		this.txtComplaint.Name = "txtComplaint";
		this.txtComplaint.Size = new System.Drawing.Size(474, 33);
		this.txtComplaint.TabIndex = 102;
		this.lblNewComplaint.AutoSize = true;
		this.lblNewComplaint.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewComplaint.ForeColor = System.Drawing.Color.Black;
		this.lblNewComplaint.Location = new System.Drawing.Point(6, 87);
		this.lblNewComplaint.Name = "lblNewComplaint";
		this.lblNewComplaint.Size = new System.Drawing.Size(66, 16);
		this.lblNewComplaint.TabIndex = 104;
		this.lblNewComplaint.Text = "Complaint";
		this.lblBalanceAmount.AutoSize = true;
		this.lblBalanceAmount.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBalanceAmount.ForeColor = System.Drawing.Color.Black;
		this.lblBalanceAmount.Location = new System.Drawing.Point(127, 64);
		this.lblBalanceAmount.Name = "lblBalanceAmount";
		this.lblBalanceAmount.Size = new System.Drawing.Size(74, 16);
		this.lblBalanceAmount.TabIndex = 101;
		this.lblBalanceAmount.Text = "Balance : 0";
		this.lblTotalAmount.AutoSize = true;
		this.lblTotalAmount.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTotalAmount.ForeColor = System.Drawing.Color.Black;
		this.lblTotalAmount.Location = new System.Drawing.Point(9, 64);
		this.lblTotalAmount.Name = "lblTotalAmount";
		this.lblTotalAmount.Size = new System.Drawing.Size(54, 16);
		this.lblTotalAmount.TabIndex = 100;
		this.lblTotalAmount.Text = "Total : 0";
		this.txtUpdateDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtUpdateDate.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtUpdateDate.ForeColor = System.Drawing.Color.Black;
		this.txtUpdateDate.Location = new System.Drawing.Point(312, 39);
		this.txtUpdateDate.Multiline = true;
		this.txtUpdateDate.Name = "txtUpdateDate";
		this.txtUpdateDate.Size = new System.Drawing.Size(92, 20);
		this.txtUpdateDate.TabIndex = 3;
		this.txtUpdateDate.KeyDown += new System.Windows.Forms.KeyEventHandler(txtUpdateDate_KeyDown);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.Color.Black;
		this.label1.Location = new System.Drawing.Point(277, 39);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(35, 16);
		this.label1.TabIndex = 99;
		this.label1.Text = "Date";
		this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPaymentMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cmbPaymentMode.FormattingEnabled = true;
		this.cmbPaymentMode.Location = new System.Drawing.Point(183, 38);
		this.cmbPaymentMode.Name = "cmbPaymentMode";
		this.cmbPaymentMode.Size = new System.Drawing.Size(93, 21);
		this.cmbPaymentMode.TabIndex = 2;
		this.lblModeofPayment.AutoSize = true;
		this.lblModeofPayment.Font = new System.Drawing.Font("Arial", 9f);
		this.lblModeofPayment.ForeColor = System.Drawing.Color.Black;
		this.lblModeofPayment.Location = new System.Drawing.Point(121, 40);
		this.lblModeofPayment.Name = "lblModeofPayment";
		this.lblModeofPayment.Size = new System.Drawing.Size(60, 15);
		this.lblModeofPayment.TabIndex = 96;
		this.lblModeofPayment.Text = "Pay Mode";
		this.txtPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPaid.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.txtPaid.ForeColor = System.Drawing.Color.Black;
		this.txtPaid.Location = new System.Drawing.Point(44, 38);
		this.txtPaid.Multiline = true;
		this.txtPaid.Name = "txtPaid";
		this.txtPaid.Size = new System.Drawing.Size(69, 20);
		this.txtPaid.TabIndex = 1;
		this.txtPaid.KeyDown += new System.Windows.Forms.KeyEventHandler(txtPaid_KeyDown);
		this.txtPaid.Leave += new System.EventHandler(txtPaid_Leave);
		this.lblAmountPaid.AutoSize = true;
		this.lblAmountPaid.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAmountPaid.ForeColor = System.Drawing.Color.Black;
		this.lblAmountPaid.Location = new System.Drawing.Point(10, 38);
		this.lblAmountPaid.Name = "lblAmountPaid";
		this.lblAmountPaid.Size = new System.Drawing.Size(34, 16);
		this.lblAmountPaid.TabIndex = 95;
		this.lblAmountPaid.Text = "Paid";
		this.btnCancel.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.ForeColor = System.Drawing.Color.Black;
		this.btnCancel.Location = new System.Drawing.Point(413, 45);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(70, 23);
		this.btnCancel.TabIndex = 5;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.btnSave.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSave.ForeColor = System.Drawing.Color.Black;
		this.btnSave.Location = new System.Drawing.Point(413, 13);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(70, 24);
		this.btnSave.TabIndex = 4;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		this.lblVisitNo.BackColor = System.Drawing.Color.LightBlue;
		this.lblVisitNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVisitNo.ForeColor = System.Drawing.Color.Black;
		this.lblVisitNo.Location = new System.Drawing.Point(274, 15);
		this.lblVisitNo.Name = "lblVisitNo";
		this.lblVisitNo.Size = new System.Drawing.Size(123, 16);
		this.lblVisitNo.TabIndex = 25;
		this.label3.BackColor = System.Drawing.Color.LightBlue;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.Color.Blue;
		this.label3.Location = new System.Drawing.Point(202, 15);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(71, 15);
		this.label3.TabIndex = 24;
		this.label3.Text = "Visit No";
		this.label2.BackColor = System.Drawing.Color.LightBlue;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.Color.Blue;
		this.label2.Location = new System.Drawing.Point(12, 14);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(75, 16);
		this.label2.TabIndex = 23;
		this.label2.Text = "Visit Date";
		this.lblVisitDate.BackColor = System.Drawing.Color.LightBlue;
		this.lblVisitDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVisitDate.ForeColor = System.Drawing.Color.Black;
		this.lblVisitDate.Location = new System.Drawing.Point(84, 14);
		this.lblVisitDate.Name = "lblVisitDate";
		this.lblVisitDate.Size = new System.Drawing.Size(123, 16);
		this.lblVisitDate.TabIndex = 22;
		dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvVisitPayment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
		this.dgvVisitPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvVisitPayment.Location = new System.Drawing.Point(20, 221);
		this.dgvVisitPayment.MultiSelect = false;
		this.dgvVisitPayment.Name = "dgvVisitPayment";
		this.dgvVisitPayment.ReadOnly = true;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dgvVisitPayment.RowsDefaultCellStyle = dataGridViewCellStyle2;
		this.dgvVisitPayment.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvVisitPayment.Size = new System.Drawing.Size(474, 177);
		this.dgvVisitPayment.TabIndex = 6;
		this.dgvVisitPayment.TabStop = false;
		this.dgvVisitPayment.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvVisitPayment_CellContentClick);
		this.btnAddNew.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddNew.ForeColor = System.Drawing.Color.Black;
		this.btnAddNew.Location = new System.Drawing.Point(413, 75);
		this.btnAddNew.Name = "btnAddNew";
		this.btnAddNew.Size = new System.Drawing.Size(70, 24);
		this.btnAddNew.TabIndex = 106;
		this.btnAddNew.Text = "&Add New";
		this.btnAddNew.UseVisualStyleBackColor = true;
		this.btnAddNew.Click += new System.EventHandler(btnAddNew_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(506, 402);
		base.Controls.Add(this.dgvVisitPayment);
		base.Controls.Add(this.groupBox1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmVisitChanges";
		this.Text = "Update Payment";
		base.Load += new System.EventHandler(frmVisitChanges_Load);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvVisitPayment).EndInit();
		base.ResumeLayout(false);
	}

	public frmVisitChanges()
	{
		InitializeComponent();
	}

	private void FillDetails()
	{
		Main_Form.ChangesDoneinPrescrip = false;
		lblVisitDate.Text = VisitDt.ToString();
		lblVisitNo.Text = VisitNo;
		txtUpdateDate.Text = DateTime.Now.ToShortDateString();
		lblTotalAmount.Text = "Total : " + TotalAmount;
		lblBalanceAmount.Text = "Balance : " + BalanceAmount;
		txtComplaint.Text = Complaint;
		txtMedicine.Text = PrescripList;
		prescripPerVisitCollection = PrescriptionPerVisitController.GetPrescriptionperVisit(PatId, VisitID);
		Main_Form.prescriptionlist_Changes = prescripPerVisitCollection;
		cmbPaymentMode.DataSource = PaymentModeController.GetPaymentMode();
		cmbPaymentMode.DisplayMember = "PaymentModeDesc";
		cmbPaymentMode.ValueMember = "PaymentModeId";
		cmbPaymentMode.SelectedValue = 1;
		VisitChangesCollection vscollect = VisitChangesController.GetVisitChangesList(VisitID);
		dgvVisitPayment.DataSource = (from i in vscollect
			select new
			{
				VisitChangesId = i.VisitChangesId,
				PatId = i.PatId,
				VisitId = i.VisitId,
				PaymentModeId = i.PaymentModeId,
				VisitDt = i.VisitDt.ToString("dd/MM/yyyy").Trim(),
				AmountPaid = i.PaidAmount,
				PaymentMode = i.PaymentModeDesc,
				PaidOn = i.UpdateDate
			} into i
			orderby i.VisitChangesId descending
			select i).ToArray();
		dgvVisitPayment.Columns["VisitChangesId"].Visible = false;
		dgvVisitPayment.Columns["PatId"].Visible = false;
		dgvVisitPayment.Columns["VisitId"].Visible = false;
		dgvVisitPayment.Columns["PaymentModeId"].Visible = false;
		dgvVisitPayment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
		dgvVisitPayment.AutoResizeColumns();
	}

	private void frmVisitChanges_Load(object sender, EventArgs e)
	{
		FillDetails();
		if (dgvVisitPayment.Rows.Count > 0)
		{
			VisitChangesID = Convert.ToInt32(dgvVisitPayment.Rows[0].Cells[0].Value);
			cmbPaymentMode.SelectedValue = Convert.ToInt32(dgvVisitPayment.Rows[0].Cells[3].Value);
			txtPaid.Text = Convert.ToString(dgvVisitPayment.Rows[0].Cells[5].Value);
			txtUpdateDate.Text = Convert.ToString(dgvVisitPayment.Rows[0].Cells[7].Value);
			dgvVisitPayment.Rows[0].Selected = true;
			InsertMode = false;
		}
		else
		{
			InsertMode = true;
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
			if (InsertMode)
			{
				if (txtPaid.Text.Trim() != string.Empty)
				{
					VisitChangesController.Insert(VisitID, PatId, VisitDt, Convert.ToInt32(cmbPaymentMode.SelectedValue), txtPaid.Text, txtUpdateDate.Text, txtComplaint.Text);
				}
			}
			else
			{
				VisitChangesController.Update(VisitChangesID, VisitID, PatId, VisitDt, Convert.ToInt32(cmbPaymentMode.SelectedValue), txtPaid.Text, txtUpdateDate.Text, txtComplaint.Text.Trim());
			}
			VisitsController.UpdatePaymentDetails(VisitID, txtPaid.Text, Convert.ToInt32(cmbPaymentMode.SelectedValue), txtComplaint.Text);
			if (Main_Form.ChangesDoneinPrescrip)
			{
				VisitChangesCollection vschangescollect = VisitChangesController.GetVisitChangesList(VisitID);
				int MaxVisitChangesId = vschangescollect.Max((VisitChanges x) => x.VisitChangesId);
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
				PrescriptionPerVisitController.DeleteAllMedforVisit(VisitID);
				PrescriptionPerVisitCollection prescripPVCollection = (PrescriptionPerVisitCollection)Main_Form.prescriptionlist_Changes;
				foreach (PrescriptionperVisit prescripPV in prescripPVCollection)
				{
					prescripPV.VisitId = VisitID;
					PrescriptionPerVisitController.Insert(prescripPV);
				}
			}
			Close();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtPaid_Leave(object sender, EventArgs e)
	{
		if (txtPaid.Text.Trim() != "")
		{
			lblBalanceAmount.Text = "Balance : " + (BalanceAmount - Convert.ToInt32(txtPaid.Text.Trim()));
		}
	}

	private void txtPaid_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.Back)
			{
				e.SuppressKeyPress = true;
				MessageBox.Show("Only Numeric values are allowed to enter like 123 or 450", "My Clicic App", MessageBoxButtons.OK);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtUpdateDate_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode != Keys.D0 && e.KeyCode != Keys.D1 && e.KeyCode != Keys.D2 && e.KeyCode != Keys.D3 && e.KeyCode != Keys.D4 && e.KeyCode != Keys.D5 && e.KeyCode != Keys.D6 && e.KeyCode != Keys.D7 && e.KeyCode != Keys.D8 && e.KeyCode != Keys.D9 && e.KeyCode != Keys.Back && e.KeyCode != Keys.OemBackslash && e.KeyCode != Keys.Divide && e.KeyCode != Keys.Delete && e.KeyCode != Keys.OemMinus)
			{
				e.SuppressKeyPress = true;
				MessageBox.Show("Only date such as 12/12/2021 are allowed", "My Clicic App", MessageBoxButtons.OK);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtMedicine_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F1)
			{
				Main_Form.precriptionCancel_Changes = false;
				Main_Form.prescriptionlist_CalledFrom = "VisitChanges";
				frmPrescriptions newForm = new frmPrescriptions();
				newForm.ShowDialog(this);
				if (!Main_Form.precriptionCancel_Changes)
				{
					prescripPerVisitCollection = (PrescriptionPerVisitCollection)Main_Form.prescriptionlist_Changes;
					txtMedicine.Text = PrescriptionPerVisitController.ConvertListToString(prescripPerVisitCollection);
					PatPrice = Main_Form.PatentPrice_Changes;
				}
			}
			txtMedicine.ForeColor = Color.Black;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvVisitPayment_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (dgvVisitPayment.SelectedRows.Count !=0 && dgvVisitPayment.Rows.Count !=0)
		{
			VisitChangesID = Convert.ToInt32(dgvVisitPayment.Rows[dgvVisitPayment.SelectedRows[0].Index].Cells[0].Value);
			InsertMode = false;
			cmbPaymentMode.SelectedValue = Convert.ToInt32(dgvVisitPayment.Rows[dgvVisitPayment.SelectedRows[0].Index].Cells[3].Value);
			txtPaid.Text = Convert.ToString(dgvVisitPayment.Rows[dgvVisitPayment.SelectedRows[0].Index].Cells[5].Value);
			txtUpdateDate.Text = Convert.ToString(dgvVisitPayment.Rows[dgvVisitPayment.SelectedRows[0].Index].Cells[7].Value); 
		}
	}

	private void btnAddNew_Click(object sender, EventArgs e)
	{
		InsertMode = true;
		VisitChangesID = 0;
		cmbPaymentMode.SelectedValue = 1;
		txtPaid.Text = string.Empty;
		txtUpdateDate.Text = DateTime.Now.ToShortDateString();
	}
}
