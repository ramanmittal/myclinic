using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;

namespace MyClinicApp.Master_Forms;

public class frmMedicine : Form
{
    private IContainer components = null;

    private GroupBox grpQuickSearch;

    private GroupBox groupBox1;

    private GroupBox groupBox2;

    private TextBox txtSearchName;

    private Label label2;

    private Button btnSearch;

    private TextBox txtSearchCode;

    private Label label1;

    private Button btnSave;

    private Button btnCancel;

    private CheckBox chkDeactivate;

    private TextBox txtPrice;

    private TextBox txtCompany;

    private TextBox txtQuantity;

    private Label label5;

    private TextBox txtName;

    private Label label3;

    private TextBox txtCode;

    private Label label4;

    private DataGridView dgvMedList;

    private TextBox txtSearchCompany;

    private Label label9;

    private Label label8;

    private Label label7;

    private Label label6;

    private ComboBox cmbType;

    private Button btnAddNew;

    public frmMedicine()
    {
        InitializeComponent();
        cmbType.DataSource = new BindingSource(Helpers.GetMedicineTypes(), null);
        cmbType.DisplayMember = "Key";
        cmbType.ValueMember = "Value";
        LoadMedicine();
        dgvMedList.Columns[0].Visible = false;
        dgvMedList.Columns["DeActTag"].ReadOnly = true;
        btnSave.Tag = string.Empty;
    }

    private void LoadMedicine()
    {
        dgvMedList.DataSource = MedicineController.GetMedicine(GetAll: true);
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            int units = 0;
            decimal price = 0;
            int.TryParse(txtQuantity.Text, out units);
            decimal.TryParse(txtPrice.Text, out price);
            if (Convert.ToString(btnSave.Tag) == string.Empty)
            {
                MedicineController.Insert(txtCode.Text, txtName.Text, Convert.ToString(cmbType.SelectedValue), price, units, txtCompany.Text);
            }
            else if (chkDeactivate.Checked)
            {
                MedicineController.Update(Convert.ToInt32(btnSave.Tag), txtCode.Text, txtName.Text, Convert.ToString(cmbType.SelectedValue), price, units, txtCompany.Text, chkDeactivate.Checked, DateTime.Now);
            }
            else
            {
                MedicineController.Update(Convert.ToInt32(btnSave.Tag), txtCode.Text, txtName.Text, Convert.ToString(cmbType.SelectedValue), price, units, txtCompany.Text, chkDeactivate.Checked, Convert.ToDateTime("01/02/1900"));
            }
            txtCode.Enabled = true;
            if (MessageBox.Show("Changes saved. Do you want to do more changes?", "MyClinicApp", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No)
            {
                Close();
            }
            LoadMedicine();
            dgvMedList.Update();
            dgvMedList.Refresh();

        }
        catch (Exception excep)
        {
            Helpers.ErrorHandler(excep);
        }
    }

    private void dgvMedList_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            Medicine medDetails = MedicineController.GetMedicine(Convert.ToInt32(dgvMedList.Rows[e.RowIndex].Cells[0].Value));
            btnSave.Tag = medDetails.MedId;
            txtCode.Text = medDetails.MedCode;
            txtName.Text = medDetails.MedName;
            cmbType.SelectedValue = medDetails.MedType;
            txtQuantity.Text = Convert.ToString(medDetails.Quantity);
            txtCompany.Text = medDetails.Company;
            txtPrice.Text = Convert.ToString(medDetails.Price);
            chkDeactivate.Checked = medDetails.DeActTag;
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        dgvMedList.DataSource = MedicineController.GetMedicine(txtSearchCode.Text, txtSearchName.Text, txtSearchCompany.Text);
    }

    private void btnAddNew_Click(object sender, EventArgs e)
    {
        //txtCode.Enabled = false;
        btnSave.Tag = string.Empty;
        //MedicineCollection medlist = MedicineController.GetMedicine(GetAll: true);
        //txtCode.Text = (medlist.Select((Medicine max) => Convert.ToInt32(max.MedCode)).Max() + 1).ToString();
        txtCode.Text = "";
        txtName.Text = string.Empty;
        txtPrice.Text = "0";
        txtQuantity.Text = "0";
        txtCompany.Text = string.Empty;
        chkDeactivate.Checked = false;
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
        this.grpQuickSearch = new System.Windows.Forms.GroupBox();
        this.txtSearchCompany = new System.Windows.Forms.TextBox();
        this.label9 = new System.Windows.Forms.Label();
        this.txtSearchName = new System.Windows.Forms.TextBox();
        this.label2 = new System.Windows.Forms.Label();
        this.btnSearch = new System.Windows.Forms.Button();
        this.txtSearchCode = new System.Windows.Forms.TextBox();
        this.label1 = new System.Windows.Forms.Label();
        this.groupBox1 = new System.Windows.Forms.GroupBox();
        this.dgvMedList = new System.Windows.Forms.DataGridView();
        this.groupBox2 = new System.Windows.Forms.GroupBox();
        this.cmbType = new System.Windows.Forms.ComboBox();
        this.label8 = new System.Windows.Forms.Label();
        this.label7 = new System.Windows.Forms.Label();
        this.label6 = new System.Windows.Forms.Label();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.chkDeactivate = new System.Windows.Forms.CheckBox();
        this.txtPrice = new System.Windows.Forms.TextBox();
        this.txtCompany = new System.Windows.Forms.TextBox();
        this.txtQuantity = new System.Windows.Forms.TextBox();
        this.label5 = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.label3 = new System.Windows.Forms.Label();
        this.txtCode = new System.Windows.Forms.TextBox();
        this.label4 = new System.Windows.Forms.Label();
        this.btnAddNew = new System.Windows.Forms.Button();
        this.grpQuickSearch.SuspendLayout();
        this.groupBox1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.dgvMedList).BeginInit();
        this.groupBox2.SuspendLayout();
        base.SuspendLayout();
        this.grpQuickSearch.Controls.Add(this.txtSearchCompany);
        this.grpQuickSearch.Controls.Add(this.label9);
        this.grpQuickSearch.Controls.Add(this.txtSearchName);
        this.grpQuickSearch.Controls.Add(this.label2);
        this.grpQuickSearch.Controls.Add(this.btnSearch);
        this.grpQuickSearch.Controls.Add(this.txtSearchCode);
        this.grpQuickSearch.Controls.Add(this.label1);
        this.grpQuickSearch.Location = new System.Drawing.Point(6, 5);
        this.grpQuickSearch.Name = "grpQuickSearch";
        this.grpQuickSearch.Size = new System.Drawing.Size(627, 40);
        this.grpQuickSearch.TabIndex = 0;
        this.grpQuickSearch.TabStop = false;
        this.grpQuickSearch.Text = "Quick Search";
        this.txtSearchCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearchCompany.Location = new System.Drawing.Point(388, 14);
        this.txtSearchCompany.Name = "txtSearchCompany";
        this.txtSearchCompany.Size = new System.Drawing.Size(128, 20);
        this.txtSearchCompany.TabIndex = 3;
        this.label9.AutoSize = true;
        this.label9.Location = new System.Drawing.Point(331, 18);
        this.label9.Name = "label9";
        this.label9.Size = new System.Drawing.Size(51, 13);
        this.label9.TabIndex = 24;
        this.label9.Text = "Company";
        this.txtSearchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearchName.Location = new System.Drawing.Point(191, 14);
        this.txtSearchName.Name = "txtSearchName";
        this.txtSearchName.Size = new System.Drawing.Size(128, 20);
        this.txtSearchName.TabIndex = 2;
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(149, 18);
        this.label2.Name = "label2";
        this.label2.Size = new System.Drawing.Size(35, 13);
        this.label2.TabIndex = 10;
        this.label2.Text = "Name";
        this.btnSearch.Location = new System.Drawing.Point(530, 12);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new System.Drawing.Size(87, 23);
        this.btnSearch.TabIndex = 4;
        this.btnSearch.Text = "&Search";
        this.btnSearch.UseVisualStyleBackColor = true;
        this.btnSearch.Click += new System.EventHandler(btnSearch_Click);
        this.txtSearchCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearchCode.Location = new System.Drawing.Point(47, 14);
        this.txtSearchCode.Name = "txtSearchCode";
        this.txtSearchCode.Size = new System.Drawing.Size(83, 20);
        this.txtSearchCode.TabIndex = 1;
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(8, 18);
        this.label1.Name = "label1";
        this.label1.Size = new System.Drawing.Size(32, 13);
        this.label1.TabIndex = 7;
        this.label1.Text = "Code";
        this.groupBox1.Controls.Add(this.dgvMedList);
        this.groupBox1.Location = new System.Drawing.Point(6, 47);
        this.groupBox1.Name = "groupBox1";
        this.groupBox1.Size = new System.Drawing.Size(627, 254);
        this.groupBox1.TabIndex = 2;
        this.groupBox1.TabStop = false;
        this.groupBox1.Text = "Medicine List";
        this.dgvMedList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvMedList.Location = new System.Drawing.Point(8, 16);
        this.dgvMedList.Name = "dgvMedList";
        this.dgvMedList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvMedList.ShowEditingIcon = false;
        this.dgvMedList.Size = new System.Drawing.Size(611, 229);
        this.dgvMedList.TabIndex = 5;
        this.dgvMedList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvMedList_CellContentClick);
        this.dgvMedList.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgvMedList_CellContentClick);
        this.groupBox2.Controls.Add(this.btnAddNew);
        this.groupBox2.Controls.Add(this.cmbType);
        this.groupBox2.Controls.Add(this.label8);
        this.groupBox2.Controls.Add(this.label7);
        this.groupBox2.Controls.Add(this.label6);
        this.groupBox2.Controls.Add(this.btnSave);
        this.groupBox2.Controls.Add(this.btnCancel);
        this.groupBox2.Controls.Add(this.chkDeactivate);
        this.groupBox2.Controls.Add(this.txtPrice);
        this.groupBox2.Controls.Add(this.txtCompany);
        this.groupBox2.Controls.Add(this.txtQuantity);
        this.groupBox2.Controls.Add(this.label5);
        this.groupBox2.Controls.Add(this.txtName);
        this.groupBox2.Controls.Add(this.label3);
        this.groupBox2.Controls.Add(this.txtCode);
        this.groupBox2.Controls.Add(this.label4);
        this.groupBox2.Location = new System.Drawing.Point(6, 309);
        this.groupBox2.Name = "groupBox2";
        this.groupBox2.Size = new System.Drawing.Size(627, 104);
        this.groupBox2.TabIndex = 3;
        this.groupBox2.TabStop = false;
        this.groupBox2.Text = "Medicine Details";
        this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbType.FormattingEnabled = true;
        this.cmbType.Location = new System.Drawing.Point(494, 16);
        this.cmbType.Name = "cmbType";
        this.cmbType.Size = new System.Drawing.Size(123, 21);
        this.cmbType.TabIndex = 8;
        this.label8.AutoSize = true;
        this.label8.Location = new System.Drawing.Point(437, 50);
        this.label8.Name = "label8";
        this.label8.Size = new System.Drawing.Size(31, 13);
        this.label8.TabIndex = 30;
        this.label8.Text = "Price";
        this.label7.AutoSize = true;
        this.label7.Location = new System.Drawing.Point(5, 49);
        this.label7.Name = "label7";
        this.label7.Size = new System.Drawing.Size(46, 13);
        this.label7.TabIndex = 29;
        this.label7.Text = "Quantity";
        this.label6.AutoSize = true;
        this.label6.Location = new System.Drawing.Point(151, 50);
        this.label6.Name = "label6";
        this.label6.Size = new System.Drawing.Size(51, 13);
        this.label6.TabIndex = 27;
        this.label6.Text = "Company";
        this.btnSave.Location = new System.Drawing.Point(348, 73);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(87, 23);
        this.btnSave.TabIndex = 13;
        this.btnSave.Text = "&Save";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(btnSave_Click);
        this.btnCancel.Location = new System.Drawing.Point(528, 73);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(87, 23);
        this.btnCancel.TabIndex = 15;
        this.btnCancel.Text = "&Cancel";
        this.btnCancel.UseVisualStyleBackColor = true;
        this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
        this.chkDeactivate.AutoSize = true;
        this.chkDeactivate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.chkDeactivate.Location = new System.Drawing.Point(62, 74);
        this.chkDeactivate.Name = "chkDeactivate";
        this.chkDeactivate.Size = new System.Drawing.Size(75, 17);
        this.chkDeactivate.TabIndex = 12;
        this.chkDeactivate.Text = "Deactivate";
        this.chkDeactivate.UseVisualStyleBackColor = true;
        this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPrice.Location = new System.Drawing.Point(493, 46);
        this.txtPrice.Name = "txtPrice";
        this.txtPrice.Size = new System.Drawing.Size(125, 20);
        this.txtPrice.TabIndex = 11;
        this.txtPrice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumeric_KeyPress);
        this.txtPrice.TextChanged += new System.EventHandler(this.txtNumeric_TextChanged);
        this.txtCompany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtCompany.Location = new System.Drawing.Point(209, 46);
        this.txtCompany.Name = "txtCompany";
        this.txtCompany.Size = new System.Drawing.Size(215, 20);
        this.txtCompany.TabIndex = 10;
        this.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtQuantity.Location = new System.Drawing.Point(63, 46);
        this.txtQuantity.Name = "txtQuantity";
        this.txtQuantity.Size = new System.Drawing.Size(79, 20);
        this.txtQuantity.TabIndex = 9;
        this.txtQuantity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumeric_KeyPress);
        this.txtQuantity.TextChanged += new System.EventHandler(this.txtNumeric_TextChanged);
        this.label5.AutoSize = true;
        this.label5.Location = new System.Drawing.Point(435, 21);
        this.label5.Name = "label5";
        this.label5.Size = new System.Drawing.Size(31, 13);
        this.label5.TabIndex = 16;
        this.label5.Text = "Type";
        this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtName.Location = new System.Drawing.Point(208, 17);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(215, 20);
        this.txtName.TabIndex = 7;
        this.label3.AutoSize = true;
        this.label3.Location = new System.Drawing.Point(151, 21);
        this.label3.Name = "label3";
        this.label3.Size = new System.Drawing.Size(35, 13);
        this.label3.TabIndex = 14;
        this.label3.Text = "Name";
        this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtCode.Location = new System.Drawing.Point(62, 17);
        this.txtCode.Name = "txtCode";
        this.txtCode.Size = new System.Drawing.Size(79, 20);
        this.txtCode.TabIndex = 6;
        this.label4.AutoSize = true;
        this.label4.Location = new System.Drawing.Point(4, 21);
        this.label4.Name = "label4";
        this.label4.Size = new System.Drawing.Size(32, 13);
        this.label4.TabIndex = 12;
        this.label4.Text = "Code";
        this.btnAddNew.Location = new System.Drawing.Point(438, 73);
        this.btnAddNew.Name = "btnAddNew";
        this.btnAddNew.Size = new System.Drawing.Size(87, 23);
        this.btnAddNew.TabIndex = 14;
        this.btnAddNew.Text = "&Add New";
        this.btnAddNew.UseVisualStyleBackColor = true;
        this.btnAddNew.Click += new System.EventHandler(btnAddNew_Click);
        base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
        base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        base.ClientSize = new System.Drawing.Size(638, 415);
        base.Controls.Add(this.groupBox2);
        base.Controls.Add(this.groupBox1);
        base.Controls.Add(this.grpQuickSearch);
        base.MaximizeBox = false;
        base.MinimizeBox = false;
        base.Name = "frmMedicine";
        base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Medicine Details";
        this.grpQuickSearch.ResumeLayout(false);
        this.grpQuickSearch.PerformLayout();
        this.groupBox1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)this.dgvMedList).EndInit();
        this.groupBox2.ResumeLayout(false);
        this.groupBox2.PerformLayout();
        base.ResumeLayout(false);
    }

    private void txtNumeric_KeyPress(object sender, KeyPressEventArgs e)
    {
        // Allow control chars (backspace), digits only
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private void txtNumeric_TextChanged(object sender, EventArgs e)
    {
        // Prevent non-digit characters if user pastes text
        if (sender is TextBox tb)
        {
            string digits = new string(tb.Text.Where(char.IsDigit).ToArray());
            if (tb.Text != digits)
            {
                int sel = tb.SelectionStart - (tb.Text.Length - digits.Length);
                tb.Text = digits;
                tb.SelectionStart = Math.Max(0, Math.Min(tb.Text.Length, sel));
            }
        }
    }
}
