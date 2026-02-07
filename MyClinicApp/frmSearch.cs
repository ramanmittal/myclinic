using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;
using MyClinicApp.Transaction_Forms;

namespace MyClinicApp;

public class frmSearch : Form
{
	private const string msg_Default = "Click on Column Name to sort, F1=>First Name, F2=>Second Name, F3=>Address";

	private const string msg_PatientName = "Please type initial characters of First Name or Last Name of the patient. Then, press Alt+'E' to view results.";

	private const string msg_PatientAddress = "Please type initial characters of House No., Block, Locality, Area or City of the address. Then, press Alt+'E' to view results.";

	private const string msg_Phone = "Please type initial digits of phone number of the patient. Then, press Alt+'E' to view results.";

	private const string msg_Chambers = "Please select different chamber or 'All' option, if record not found.Then, press Alt+'E' to view results.";

	private const string msg_PatientStatus = "Please select type of patient to search such as Active, InActive or 'Both' option, if record not found.Then, press Alt+'E' to view results.";

	private const string msg_Search = "Please click to search button a patient as per the selected criteria or press Alt+'E' to view results.";

	private const string msg_Reset = "Please click reset button to clear the currently entered selection criteria or press Alt+'R' to clear.";

	private IContainer components = null;

	private GroupBox groupBox1;

	private TextBox txtAddress;

	private Label label2;

	private Button btnSearch;

	private TextBox txtName;

	private Label label1;

	private DataGridView dgvSearch;

	private Splitter splitter1;

	private TextBox txtPhone;

	private Label label3;

	private Button btnReset;

	private Label label4;

	private ComboBox cmbChambers;

	private GroupBox grpHelp;

	private Label lblHelp;

	private ComboBox cmbPatientStatus;

	private Label lblPatientStatus;

	private PictureBox profilePic;

	private Button btnAddPatient;

	public frmSearch()
	{
		try
		{
			InitializeComponent();
			cmbChambers.DataSource = ChamberController.GetChambers();
			cmbChambers.DisplayMember = "ChamberName";
			cmbChambers.ValueMember = "ChamberId";
			cmbChambers.SelectedValue = Convert.ToInt32(Main_Form.ChamberId);
			cmbPatientStatus.DisplayMember = "Key";
			cmbPatientStatus.ValueMember = "Value";
			cmbPatientStatus.DataSource = new BindingSource(Helpers.GetPatientStatus(), null);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			Search(IsFromButton: true);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvSearch_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (dgvSearch.Rows.Count > 0)
			{
				Main_Form.PatientId = Convert.ToInt32(dgvSearch.Rows[dgvSearch.SelectedRows[0].Index].Cells[0].Value);
				frmVisitEntry newform = new frmVisitEntry();
				newform.MdiParent = base.MdiParent;
				newform.Show();
			}
			else
			{
				MessageBox.Show("Please select the search criteria. No patient selected.", Helpers.Caption, MessageBoxButtons.OK);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnReset_Click(object sender, EventArgs e)
	{
		try
		{
			txtName.Text = string.Empty;
			txtAddress.Text = string.Empty;
			txtPhone.Text = string.Empty;
			dgvSearch.DataSource = PatientController.SearchPatient("00000000", txtAddress.Text.Trim(), txtPhone.Text.Trim(), "-1", "-1");
			dgvSearch.Columns["PatId"].Visible = false;
			dgvSearch.Columns["ProfilePic"].Visible = false;
			dgvSearch.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			dgvSearch.AutoResizeColumns();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvSearch_RowEnter(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			Main_Form.PatientId = Convert.ToInt32(dgvSearch.Rows[e.RowIndex].Cells[0].Value);
			profilePic.ImageLocation = Convert.ToString(dgvSearch.Rows[e.RowIndex].Cells["ProfilePic"].Value);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtName_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please type initial characters of First Name or Last Name of the patient. Then, press Alt+'E' to view results.";
	}

	private void txtName_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on Column Name to sort, F1=>First Name, F2=>Second Name, F3=>Address";
	}

	private void txtAddress_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please type initial characters of House No., Block, Locality, Area or City of the address. Then, press Alt+'E' to view results.";
	}

	private void txtAddress_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on Column Name to sort, F1=>First Name, F2=>Second Name, F3=>Address";
	}

	private void txtPhone_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please type initial digits of phone number of the patient. Then, press Alt+'E' to view results.";
	}

	private void txtPhone_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on Column Name to sort, F1=>First Name, F2=>Second Name, F3=>Address";
	}

	private void btnSearch_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please click to search button a patient as per the selected criteria or press Alt+'E' to view results.";
	}

	private void btnSearch_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on Column Name to sort, F1=>First Name, F2=>Second Name, F3=>Address";
	}

	private void btnReset_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please click reset button to clear the currently entered selection criteria or press Alt+'R' to clear.";
	}

	private void btnReset_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on Column Name to sort, F1=>First Name, F2=>Second Name, F3=>Address";
	}

	private void cmbPatientStatus_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please select type of patient to search such as Active, InActive or 'Both' option, if record not found.Then, press Alt+'E' to view results.";
	}

	private void cmbPatientStatus_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on Column Name to sort, F1=>First Name, F2=>Second Name, F3=>Address";
	}

	private void cmbChambers_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please select different chamber or 'All' option, if record not found.Then, press Alt+'E' to view results.";
	}

	private void cmbChambers_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on Column Name to sort, F1=>First Name, F2=>Second Name, F3=>Address";
	}

	private void Search(bool IsFromButton)
	{
		try
		{
			Main_Form.PatientId = -1;
			PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text, txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
			dgvSearch.DataSource = (from i in patcollect
				select new
				{
					PatId = i.PatId,
					FirstName = i.First_Name,
					LastName = i.Last_Name,
					HouseNo = i.Address_1,
					Block = i.Address_2,
					Locality = i.Address_3,
					Area = i.Address_4,
					City_State = i.Address_5,
					Phone = i.Phone,
					ProfilePic = i.ProfilePic
				} into i
				orderby i.FirstName, i.LastName
				select i).ToArray();
			dgvSearch.Columns["PatId"].Visible = false;
			dgvSearch.Columns["ProfilePic"].Visible = false;
			if (dgvSearch.Rows.Count > 0)
			{
				Main_Form.PatientId = Convert.ToInt32(dgvSearch.Rows[0].Cells[0].Value);
			}
			dgvSearch.Focus();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void OpenVisitEntry()
	{
		try
		{
			if (Main_Form.PatientId != -1)
			{
				if (!IsFormExists("frmVisitEntry"))
				{
					Main_Form.PatientId = Convert.ToInt32(dgvSearch.Rows[dgvSearch.SelectedRows[0].Index].Cells[0].Value);
					frmVisitEntry newform = new frmVisitEntry();
					newform.MdiParent = base.ParentForm;
					newform.Show();
				}
			}
			else
			{
				MessageBox.Show("Please select the search criteria. No patient selected.", Helpers.Caption, MessageBoxButtons.OK);
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private bool IsFormExists(string FormName)
	{
		bool formFound = false;
		try
		{
			if (base.Parent.HasChildren)
			{
				Form[] mdiChildren = base.ParentForm.MdiChildren;
				foreach (Form childForm in mdiChildren)
				{
					if (childForm.GetType().Name == FormName)
					{
						formFound = true;
						childForm.Show();
						childForm.Activate();
					}
				}
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
		return formFound;
	}

	private void dgvSearch_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Return)
			{
				OpenVisitEntry();
				e.SuppressKeyPress = true;
			}
			else if (e.KeyCode == Keys.F1)
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.FirstName
					select i).ToArray();
			}
			else if (e.KeyCode == Keys.F2)
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.LastName, i.FirstName
					select i).ToArray();
			}
			else if (e.KeyCode == Keys.F3)
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.Locality, i.Area, i.HouseNo
					select i).ToArray();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtName_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void btnAddPatient_Click(object sender, EventArgs e)
	{
		try
		{
			Main_Form.PatientId = -1;
			if (!IsFormExists("frmPatientDetails"))
			{
				frmPatientDetails newform = new frmPatientDetails();
				newform.MdiParent = base.ParentForm;
				newform.Show();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void txtName_TextChanged(object sender, EventArgs e)
	{
		Search(IsFromButton: false);
		txtName.Focus();
	}

	private void txtAddress_TextChanged(object sender, EventArgs e)
	{
		Search(IsFromButton: false);
		txtAddress.Focus();
	}

	private void txtPhone_TextChanged(object sender, EventArgs e)
	{
		Search(IsFromButton: false);
		txtPhone.Focus();
	}

	private void dgvSearch_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void frmSearch_Activated(object sender, EventArgs e)
	{
		txtName.Focus();
		txtName.SelectAll();
	}

	private void dgvSearch_ColumnSortModeChanged(object sender, DataGridViewColumnEventArgs e)
	{
		try
		{
			if (e.Column.HeaderText == "First Name")
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.FirstName
					select i).ToArray();
			}
			else if (e.Column.HeaderText == "Last Name")
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.LastName, i.FirstName
					select i).ToArray();
			}
			else if (e.Column.HeaderText == "Address")
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.Locality, i.Block, i.HouseNo
					select i).ToArray();
			}
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void dgvSearch_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		try
		{
			if (dgvSearch.Columns[e.ColumnIndex].HeaderText.ToLower() == "firstname")
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.FirstName
					select i).ToArray();
			}
			else if (dgvSearch.Columns[e.ColumnIndex].HeaderText.ToLower() == "lastname")
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.LastName, i.FirstName
					select i).ToArray();
			}
			else if (dgvSearch.Columns[e.ColumnIndex].HeaderText.ToLower() == "houseno")
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.HouseNo
					select i).ToArray();
			}
			else if (dgvSearch.Columns[e.ColumnIndex].HeaderText.ToLower() == "block")
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.Block, i.HouseNo
					select i).ToArray();
			}
			else if (dgvSearch.Columns[e.ColumnIndex].HeaderText.ToLower() == "locality")
			{
				PatientCollection patcollect = PatientController.SearchPatient(txtName.Text, txtAddress.Text.Trim(), txtPhone.Text.Trim(), cmbChambers.SelectedValue.ToString(), cmbPatientStatus.SelectedValue.ToString());
				dgvSearch.DataSource = (from i in patcollect
					select new
					{
						PatId = i.PatId,
						FirstName = i.First_Name,
						LastName = i.Last_Name,
						HouseNo = i.Address_1,
						Block = i.Address_2,
						Locality = i.Address_3,
						Area = i.Address_4,
						City_State = i.Address_5,
						Phone = i.Phone,
						ProfilePic = i.ProfilePic
					} into i
					orderby i.Locality, i.Block, i.HouseNo
					select i).ToArray();
			}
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
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbPatientStatus = new System.Windows.Forms.ComboBox();
		this.lblPatientStatus = new System.Windows.Forms.Label();
		this.cmbChambers = new System.Windows.Forms.ComboBox();
		this.label4 = new System.Windows.Forms.Label();
		this.btnReset = new System.Windows.Forms.Button();
		this.txtPhone = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.txtAddress = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.txtName = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.dgvSearch = new System.Windows.Forms.DataGridView();
		this.splitter1 = new System.Windows.Forms.Splitter();
		this.grpHelp = new System.Windows.Forms.GroupBox();
		this.lblHelp = new System.Windows.Forms.Label();
		this.profilePic = new System.Windows.Forms.PictureBox();
		this.btnAddPatient = new System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvSearch).BeginInit();
		this.grpHelp.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.profilePic).BeginInit();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.cmbPatientStatus);
		this.groupBox1.Controls.Add(this.lblPatientStatus);
		this.groupBox1.Controls.Add(this.cmbChambers);
		this.groupBox1.Controls.Add(this.label4);
		this.groupBox1.Controls.Add(this.btnReset);
		this.groupBox1.Controls.Add(this.txtPhone);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Controls.Add(this.txtAddress);
		this.groupBox1.Controls.Add(this.label2);
		this.groupBox1.Controls.Add(this.btnSearch);
		this.groupBox1.Controls.Add(this.txtName);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.Location = new System.Drawing.Point(10, 10);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(1062, 77);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Quick Search";
		this.cmbPatientStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPatientStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cmbPatientStatus.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPatientStatus.ForeColor = System.Drawing.Color.Black;
		this.cmbPatientStatus.FormattingEnabled = true;
		this.cmbPatientStatus.Location = new System.Drawing.Point(100, 48);
		this.cmbPatientStatus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmbPatientStatus.Name = "cmbPatientStatus";
		this.cmbPatientStatus.Size = new System.Drawing.Size(150, 24);
		this.cmbPatientStatus.TabIndex = 4;
		this.cmbPatientStatus.MouseEnter += new System.EventHandler(cmbPatientStatus_MouseEnter);
		this.cmbPatientStatus.MouseLeave += new System.EventHandler(cmbPatientStatus_MouseLeave);
		this.lblPatientStatus.AutoSize = true;
		this.lblPatientStatus.Location = new System.Drawing.Point(8, 53);
		this.lblPatientStatus.Name = "lblPatientStatus";
		this.lblPatientStatus.Size = new System.Drawing.Size(91, 16);
		this.lblPatientStatus.TabIndex = 64;
		this.lblPatientStatus.Text = "Patient Status";
		this.cmbChambers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbChambers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cmbChambers.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbChambers.ForeColor = System.Drawing.Color.Black;
		this.cmbChambers.FormattingEnabled = true;
		this.cmbChambers.Location = new System.Drawing.Point(394, 46);
		this.cmbChambers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmbChambers.Name = "cmbChambers";
		this.cmbChambers.Size = new System.Drawing.Size(258, 24);
		this.cmbChambers.TabIndex = 5;
		this.cmbChambers.MouseEnter += new System.EventHandler(cmbChambers_MouseEnter);
		this.cmbChambers.MouseLeave += new System.EventHandler(cmbChambers_MouseLeave);
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(290, 51);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(60, 16);
		this.label4.TabIndex = 12;
		this.label4.Text = "Chamber";
		this.btnReset.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnReset.Location = new System.Drawing.Point(937, 45);
		this.btnReset.Name = "btnReset";
		this.btnReset.Size = new System.Drawing.Size(118, 25);
		this.btnReset.TabIndex = 7;
		this.btnReset.Text = "&Reset";
		this.btnReset.UseVisualStyleBackColor = true;
		this.btnReset.Click += new System.EventHandler(btnReset_Click);
		this.btnReset.MouseEnter += new System.EventHandler(btnReset_MouseEnter);
		this.btnReset.MouseLeave += new System.EventHandler(btnReset_MouseLeave);
		this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPhone.Location = new System.Drawing.Point(778, 18);
		this.txtPhone.Name = "txtPhone";
		this.txtPhone.Size = new System.Drawing.Size(143, 22);
		this.txtPhone.TabIndex = 3;
		this.txtPhone.TextChanged += new System.EventHandler(txtPhone_TextChanged);
		this.txtPhone.MouseEnter += new System.EventHandler(txtPhone_MouseEnter);
		this.txtPhone.MouseLeave += new System.EventHandler(txtPhone_MouseLeave);
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(674, 21);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(94, 16);
		this.label3.TabIndex = 7;
		this.label3.Text = "Phone Number";
		this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtAddress.Location = new System.Drawing.Point(393, 18);
		this.txtAddress.Name = "txtAddress";
		this.txtAddress.Size = new System.Drawing.Size(255, 22);
		this.txtAddress.TabIndex = 2;
		this.txtAddress.TextChanged += new System.EventHandler(txtAddress_TextChanged);
		this.txtAddress.MouseEnter += new System.EventHandler(txtAddress_MouseEnter);
		this.txtAddress.MouseLeave += new System.EventHandler(txtAddress_MouseLeave);
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(289, 21);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(100, 16);
		this.label2.TabIndex = 5;
		this.label2.Text = "Patient Address";
		this.btnSearch.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnSearch.Location = new System.Drawing.Point(937, 15);
		this.btnSearch.Name = "btnSearch";
		this.btnSearch.Size = new System.Drawing.Size(118, 25);
		this.btnSearch.TabIndex = 6;
		this.btnSearch.Text = "S&earch";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.btnSearch.Click += new System.EventHandler(btnSearch_Click);
		this.btnSearch.MouseEnter += new System.EventHandler(btnSearch_MouseEnter);
		this.btnSearch.MouseLeave += new System.EventHandler(btnSearch_MouseLeave);
		this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtName.Location = new System.Drawing.Point(99, 18);
		this.txtName.Name = "txtName";
		this.txtName.Size = new System.Drawing.Size(153, 22);
		this.txtName.TabIndex = 1;
		this.txtName.TextChanged += new System.EventHandler(txtName_TextChanged);
		this.txtName.KeyDown += new System.Windows.Forms.KeyEventHandler(txtName_KeyDown);
		this.txtName.MouseEnter += new System.EventHandler(txtName_MouseEnter);
		this.txtName.MouseLeave += new System.EventHandler(txtName_MouseLeave);
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(9, 21);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(87, 16);
		this.label1.TabIndex = 2;
		this.label1.Text = "Patient Name";
		this.dgvSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvSearch.Location = new System.Drawing.Point(13, 95);
		this.dgvSearch.MultiSelect = false;
		this.dgvSearch.Name = "dgvSearch";
		this.dgvSearch.ReadOnly = true;
		this.dgvSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvSearch.Size = new System.Drawing.Size(924, 347);
		this.dgvSearch.TabIndex = 9;
		this.dgvSearch.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvSearch_CellContentClick);
		this.dgvSearch.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgvSearch_ColumnHeaderMouseClick);
		this.dgvSearch.ColumnSortModeChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgvSearch_ColumnSortModeChanged);
		this.dgvSearch.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgvSearch_RowEnter);
		this.dgvSearch.DoubleClick += new System.EventHandler(dgvSearch_DoubleClick);
		this.dgvSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(dgvSearch_KeyDown);
		this.splitter1.Location = new System.Drawing.Point(0, 0);
		this.splitter1.Name = "splitter1";
		this.splitter1.Size = new System.Drawing.Size(3, 499);
		this.splitter1.TabIndex = 2;
		this.splitter1.TabStop = false;
		this.grpHelp.Controls.Add(this.lblHelp);
		this.grpHelp.Location = new System.Drawing.Point(11, 445);
		this.grpHelp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpHelp.Name = "grpHelp";
		this.grpHelp.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpHelp.Size = new System.Drawing.Size(1061, 49);
		this.grpHelp.TabIndex = 63;
		this.grpHelp.TabStop = false;
		this.lblHelp.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblHelp.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblHelp.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.lblHelp.Location = new System.Drawing.Point(3, 17);
		this.lblHelp.Name = "lblHelp";
		this.lblHelp.Size = new System.Drawing.Size(1055, 28);
		this.lblHelp.TabIndex = 0;
		this.lblHelp.Text = "Move cursor on different options to view help here.";
		this.profilePic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.profilePic.Location = new System.Drawing.Point(942, 96);
		this.profilePic.Name = "profilePic";
		this.profilePic.Size = new System.Drawing.Size(128, 147);
		this.profilePic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.profilePic.TabIndex = 64;
		this.profilePic.TabStop = false;
		this.btnAddPatient.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAddPatient.Location = new System.Drawing.Point(949, 95);
		this.btnAddPatient.Name = "btnAddPatient";
		this.btnAddPatient.Size = new System.Drawing.Size(118, 25);
		this.btnAddPatient.TabIndex = 8;
		this.btnAddPatient.Text = "Add Patient";
		this.btnAddPatient.UseVisualStyleBackColor = true;
		this.btnAddPatient.Visible = false;
		this.btnAddPatient.Click += new System.EventHandler(btnAddPatient_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Lavender;
		base.ClientSize = new System.Drawing.Size(1078, 499);
		base.Controls.Add(this.btnAddPatient);
		base.Controls.Add(this.profilePic);
		base.Controls.Add(this.grpHelp);
		base.Controls.Add(this.splitter1);
		base.Controls.Add(this.dgvSearch);
		base.Controls.Add(this.groupBox1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmSearch";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "My Clinic";
		base.Activated += new System.EventHandler(frmSearch_Activated);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvSearch).EndInit();
		this.grpHelp.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.profilePic).EndInit();
		base.ResumeLayout(false);
	}
}
