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
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearch)).BeginInit();
            this.grpHelp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.profilePic)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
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
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(13, 12);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(1416, 95);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Quick Search";
            // 
            // cmbPatientStatus
            // 
            this.cmbPatientStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatientStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPatientStatus.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPatientStatus.ForeColor = System.Drawing.Color.Black;
            this.cmbPatientStatus.FormattingEnabled = true;
            this.cmbPatientStatus.Location = new System.Drawing.Point(133, 59);
            this.cmbPatientStatus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbPatientStatus.Name = "cmbPatientStatus";
            this.cmbPatientStatus.Size = new System.Drawing.Size(199, 26);
            this.cmbPatientStatus.TabIndex = 4;
            this.cmbPatientStatus.MouseEnter += new System.EventHandler(this.cmbPatientStatus_MouseEnter);
            this.cmbPatientStatus.MouseLeave += new System.EventHandler(this.cmbPatientStatus_MouseLeave);
            // 
            // lblPatientStatus
            // 
            this.lblPatientStatus.AutoSize = true;
            this.lblPatientStatus.Location = new System.Drawing.Point(11, 65);
            this.lblPatientStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPatientStatus.Name = "lblPatientStatus";
            this.lblPatientStatus.Size = new System.Drawing.Size(109, 19);
            this.lblPatientStatus.TabIndex = 64;
            this.lblPatientStatus.Text = "Patient Status";
            // 
            // cmbChambers
            // 
            this.cmbChambers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChambers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbChambers.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbChambers.ForeColor = System.Drawing.Color.Black;
            this.cmbChambers.FormattingEnabled = true;
            this.cmbChambers.Location = new System.Drawing.Point(525, 57);
            this.cmbChambers.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbChambers.Name = "cmbChambers";
            this.cmbChambers.Size = new System.Drawing.Size(343, 26);
            this.cmbChambers.TabIndex = 5;
            this.cmbChambers.MouseEnter += new System.EventHandler(this.cmbChambers_MouseEnter);
            this.cmbChambers.MouseLeave += new System.EventHandler(this.cmbChambers_MouseLeave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(387, 63);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 19);
            this.label4.TabIndex = 12;
            this.label4.Text = "Chamber";
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(1249, 55);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(157, 31);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            this.btnReset.MouseEnter += new System.EventHandler(this.btnReset_MouseEnter);
            this.btnReset.MouseLeave += new System.EventHandler(this.btnReset_MouseLeave);
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Location = new System.Drawing.Point(1037, 22);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(190, 26);
            this.txtPhone.TabIndex = 3;
            this.txtPhone.TextChanged += new System.EventHandler(this.txtPhone_TextChanged);
            this.txtPhone.MouseEnter += new System.EventHandler(this.txtPhone_MouseEnter);
            this.txtPhone.MouseLeave += new System.EventHandler(this.txtPhone_MouseLeave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(899, 26);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 19);
            this.label3.TabIndex = 7;
            this.label3.Text = "Phone Number";
            // 
            // txtAddress
            // 
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Location = new System.Drawing.Point(524, 22);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(339, 26);
            this.txtAddress.TabIndex = 2;
            this.txtAddress.TextChanged += new System.EventHandler(this.txtAddress_TextChanged);
            this.txtAddress.MouseEnter += new System.EventHandler(this.txtAddress_MouseEnter);
            this.txtAddress.MouseLeave += new System.EventHandler(this.txtAddress_MouseLeave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(385, 26);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 19);
            this.label2.TabIndex = 5;
            this.label2.Text = "Patient Address";
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(1249, 18);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(157, 31);
            this.btnSearch.TabIndex = 6;
            this.btnSearch.Text = "S&earch";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.btnSearch.MouseEnter += new System.EventHandler(this.btnSearch_MouseEnter);
            this.btnSearch.MouseLeave += new System.EventHandler(this.btnSearch_MouseLeave);
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Location = new System.Drawing.Point(132, 22);
            this.txtName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(203, 26);
            this.txtName.TabIndex = 1;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            this.txtName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_KeyDown);
            this.txtName.MouseEnter += new System.EventHandler(this.txtName_MouseEnter);
            this.txtName.MouseLeave += new System.EventHandler(this.txtName_MouseLeave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 19);
            this.label1.TabIndex = 2;
            this.label1.Text = "Patient Name";
            // 
            // dgvSearch
            // 
            this.dgvSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSearch.Location = new System.Drawing.Point(17, 117);
            this.dgvSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvSearch.MultiSelect = false;
            this.dgvSearch.Name = "dgvSearch";
            this.dgvSearch.ReadOnly = true;
            this.dgvSearch.RowHeadersWidth = 51;
            this.dgvSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSearch.Size = new System.Drawing.Size(1232, 427);
            this.dgvSearch.TabIndex = 9;
            this.dgvSearch.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSearch_CellContentClick);
            this.dgvSearch.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvSearch_ColumnHeaderMouseClick);
            this.dgvSearch.ColumnSortModeChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.dgvSearch_ColumnSortModeChanged);
            this.dgvSearch.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSearch_RowEnter);
            this.dgvSearch.DoubleClick += new System.EventHandler(this.dgvSearch_DoubleClick);
            this.dgvSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvSearch_KeyDown);
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(4, 614);
            this.splitter1.TabIndex = 2;
            this.splitter1.TabStop = false;
            // 
            // grpHelp
            // 
            this.grpHelp.Controls.Add(this.lblHelp);
            this.grpHelp.Location = new System.Drawing.Point(15, 548);
            this.grpHelp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpHelp.Name = "grpHelp";
            this.grpHelp.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grpHelp.Size = new System.Drawing.Size(1415, 60);
            this.grpHelp.TabIndex = 63;
            this.grpHelp.TabStop = false;
            // 
            // lblHelp
            // 
            this.lblHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHelp.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHelp.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblHelp.Location = new System.Drawing.Point(4, 20);
            this.lblHelp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(1407, 35);
            this.lblHelp.TabIndex = 0;
            this.lblHelp.Text = "Move cursor on different options to view help here.";
            // 
            // profilePic
            // 
            this.profilePic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.profilePic.Location = new System.Drawing.Point(1262, 156);
            this.profilePic.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.profilePic.Name = "profilePic";
            this.profilePic.Size = new System.Drawing.Size(170, 180);
            this.profilePic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.profilePic.TabIndex = 64;
            this.profilePic.TabStop = false;
            // 
            // btnAddPatient
            // 
            this.btnAddPatient.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPatient.Location = new System.Drawing.Point(1265, 117);
            this.btnAddPatient.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddPatient.Name = "btnAddPatient";
            this.btnAddPatient.Size = new System.Drawing.Size(157, 31);
            this.btnAddPatient.TabIndex = 8;
            this.btnAddPatient.Text = "Add Patient";
            this.btnAddPatient.UseVisualStyleBackColor = true;
            this.btnAddPatient.Visible = false;
            this.btnAddPatient.Click += new System.EventHandler(this.btnAddPatient_Click);
            // 
            // frmSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(1437, 614);
            this.Controls.Add(this.btnAddPatient);
            this.Controls.Add(this.profilePic);
            this.Controls.Add(this.grpHelp);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.dgvSearch);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSearch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "My Clinic";
            this.Activated += new System.EventHandler(this.frmSearch_Activated);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSearch)).EndInit();
            this.grpHelp.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.profilePic)).EndInit();
            this.ResumeLayout(false);

	}
}
