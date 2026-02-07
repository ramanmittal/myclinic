using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using MyClinicApp.BLL;
using MyClinicApp.BO;

namespace MyClinicApp.Transaction_Forms;

public class frmWelcomeScreen : Form
{
	private const string msg_Default = "Move cursor on different options to view help here.";

	private const string msg_PrintOptions = "Please select printing option through which you would like to inform compounder about the medicines for each patient. Press 'F4' to see all availble options.";

	private const string msg_Chambers = "Please select your current chamber you are in. This will be used throughout the application. Press 'F4' to see all available options.";

	private const string msg_EnterButton = "Click on the button to open the Search screen.";

	private IContainer components = null;

	private Label label1;

	private GroupBox groupBox1;

	private ComboBox cmbPrintOptions;

	private Label label2;

	private ComboBox cmbChambers;

	private Label lblNewKentObs;

	private Button btnEnter;

	private GroupBox grpHelp;

	private Label lblHelp;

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
		this.label1 = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.btnEnter = new System.Windows.Forms.Button();
		this.cmbPrintOptions = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.cmbChambers = new System.Windows.Forms.ComboBox();
		this.lblNewKentObs = new System.Windows.Forms.Label();
		this.grpHelp = new System.Windows.Forms.GroupBox();
		this.lblHelp = new System.Windows.Forms.Label();
		this.groupBox1.SuspendLayout();
		this.grpHelp.SuspendLayout();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.BackColor = System.Drawing.Color.MintCream;
		this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.label1.Font = new System.Drawing.Font("Monotype Corsiva", 29.25f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.label1.Location = new System.Drawing.Point(33, 17);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(563, 49);
		this.label1.TabIndex = 0;
		this.label1.Text = "Welcome to My Clinic Application!!!";
		this.groupBox1.Controls.Add(this.btnEnter);
		this.groupBox1.Controls.Add(this.cmbPrintOptions);
		this.groupBox1.Controls.Add(this.label2);
		this.groupBox1.Controls.Add(this.cmbChambers);
		this.groupBox1.Controls.Add(this.lblNewKentObs);
		this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.groupBox1.Font = new System.Drawing.Font("Arial", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = System.Drawing.Color.Maroon;
		this.groupBox1.Location = new System.Drawing.Point(28, 98);
		this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Size = new System.Drawing.Size(672, 181);
		this.groupBox1.TabIndex = 61;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Please choose the general setting before moving forward";
		this.btnEnter.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnEnter.ForeColor = System.Drawing.Color.Black;
		this.btnEnter.Location = new System.Drawing.Point(209, 137);
		this.btnEnter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.btnEnter.Name = "btnEnter";
		this.btnEnter.Size = new System.Drawing.Size(247, 28);
		this.btnEnter.TabIndex = 65;
		this.btnEnter.Text = "&Go To Search";
		this.btnEnter.UseVisualStyleBackColor = true;
		this.btnEnter.Click += new System.EventHandler(btnEnter_Click);
		this.btnEnter.Enter += new System.EventHandler(btnEnter_Enter);
		this.btnEnter.Leave += new System.EventHandler(btnEnter_Leave);
		this.btnEnter.MouseEnter += new System.EventHandler(btnEnter_MouseEnter);
		this.btnEnter.MouseLeave += new System.EventHandler(btnEnter_MouseLeave);
		this.cmbPrintOptions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPrintOptions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cmbPrintOptions.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbPrintOptions.ForeColor = System.Drawing.Color.Black;
		this.cmbPrintOptions.FormattingEnabled = true;
		this.cmbPrintOptions.Location = new System.Drawing.Point(316, 80);
		this.cmbPrintOptions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmbPrintOptions.Name = "cmbPrintOptions";
		this.cmbPrintOptions.Size = new System.Drawing.Size(332, 24);
		this.cmbPrintOptions.TabIndex = 64;
		this.cmbPrintOptions.Enter += new System.EventHandler(cmbPrintOptions_Enter);
		this.cmbPrintOptions.KeyDown += new System.Windows.Forms.KeyEventHandler(cmbPrintOptions_KeyDown);
		this.cmbPrintOptions.Leave += new System.EventHandler(cmbPrintOptions_Leave);
		this.cmbPrintOptions.MouseEnter += new System.EventHandler(cmbPrintOptions_MouseEnter);
		this.cmbPrintOptions.MouseLeave += new System.EventHandler(cmbPrintOptions_MouseLeave);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.Color.Black;
		this.label2.Location = new System.Drawing.Point(17, 84);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(233, 16);
		this.label2.TabIndex = 63;
		this.label2.Text = "Select Printing Format for Compounder";
		this.cmbChambers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbChambers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cmbChambers.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbChambers.ForeColor = System.Drawing.Color.Black;
		this.cmbChambers.FormattingEnabled = true;
		this.cmbChambers.Location = new System.Drawing.Point(317, 41);
		this.cmbChambers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmbChambers.Name = "cmbChambers";
		this.cmbChambers.Size = new System.Drawing.Size(331, 24);
		this.cmbChambers.TabIndex = 62;
		this.cmbChambers.Enter += new System.EventHandler(cmbChambers_Enter);
		this.cmbChambers.KeyDown += new System.Windows.Forms.KeyEventHandler(cmbChambers_KeyDown);
		this.cmbChambers.Leave += new System.EventHandler(cmbChambers_Leave);
		this.cmbChambers.MouseEnter += new System.EventHandler(cmbChambers_MouseEnter);
		this.cmbChambers.MouseLeave += new System.EventHandler(cmbChambers_MouseLeave);
		this.lblNewKentObs.AutoSize = true;
		this.lblNewKentObs.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblNewKentObs.ForeColor = System.Drawing.Color.Black;
		this.lblNewKentObs.Location = new System.Drawing.Point(17, 44);
		this.lblNewKentObs.Name = "lblNewKentObs";
		this.lblNewKentObs.Size = new System.Drawing.Size(147, 16);
		this.lblNewKentObs.TabIndex = 61;
		this.lblNewKentObs.Text = "Select Current Chamber";
		this.grpHelp.Controls.Add(this.lblHelp);
		this.grpHelp.Location = new System.Drawing.Point(2, 278);
		this.grpHelp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpHelp.Name = "grpHelp";
		this.grpHelp.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpHelp.Size = new System.Drawing.Size(716, 63);
		this.grpHelp.TabIndex = 62;
		this.grpHelp.TabStop = false;
		this.lblHelp.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblHelp.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblHelp.ForeColor = System.Drawing.SystemColors.HotTrack;
		this.lblHelp.Location = new System.Drawing.Point(3, 19);
		this.lblHelp.Name = "lblHelp";
		this.lblHelp.Size = new System.Drawing.Size(710, 40);
		this.lblHelp.TabIndex = 0;
		this.lblHelp.Text = "Move cursor on different options to view help here.";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Lavender;
		base.ClientSize = new System.Drawing.Size(722, 342);
		base.Controls.Add(this.grpHelp);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.label1);
		this.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmWelcomeScreen";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Home Screen";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.grpHelp.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public frmWelcomeScreen()
	{
		try
		{
			InitializeComponent();
			cmbPrintOptions.DataSource = new BindingSource(Helpers.GetPrintingOptions(), null);
			cmbPrintOptions.DisplayMember = "Key";
			cmbPrintOptions.ValueMember = "Value";
			cmbChambers.DataSource = ChamberController.GetChambers();
			cmbChambers.DisplayMember = "ChamberName";
			cmbChambers.ValueMember = "ChamberId";
			Main_Form.ChamberId = cmbChambers.SelectedValue.ToString();
			Main_Form.PrintOption = cmbPrintOptions.SelectedValue.ToString();
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void btnEnter_Click(object sender, EventArgs e)
	{
		try
		{
			Main_Form.ChamberId = cmbChambers.SelectedValue.ToString();
			Main_Form.PrintOption = cmbPrintOptions.SelectedValue.ToString();
			frmSearch newform = new frmSearch();
			newform.MdiParent = base.MdiParent;
			newform.Show();
			Close();
			Dispose(disposing: true);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void cmbChambers_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please select your current chamber you are in. This will be used throughout the application. Press 'F4' to see all available options.";
	}

	private void cmbChambers_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Move cursor on different options to view help here.";
	}

	private void cmbChambers_Leave(object sender, EventArgs e)
	{
		lblHelp.Text = "Move cursor on different options to view help here.";
	}

	private void cmbChambers_Enter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please select your current chamber you are in. This will be used throughout the application. Press 'F4' to see all available options.";
	}

	private void cmbPrintOptions_Enter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please select printing option through which you would like to inform compounder about the medicines for each patient. Press 'F4' to see all availble options.";
	}

	private void cmbPrintOptions_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Please select printing option through which you would like to inform compounder about the medicines for each patient. Press 'F4' to see all availble options.";
	}

	private void cmbPrintOptions_Leave(object sender, EventArgs e)
	{
		lblHelp.Text = "Move cursor on different options to view help here.";
	}

	private void cmbPrintOptions_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Move cursor on different options to view help here.";
	}

	private void btnEnter_Enter(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on the button to open the Search screen.";
	}

	private void btnEnter_Leave(object sender, EventArgs e)
	{
		lblHelp.Text = "Move cursor on different options to view help here.";
	}

	private void btnEnter_MouseEnter(object sender, EventArgs e)
	{
		lblHelp.Text = "Click on the button to open the Search screen.";
	}

	private void btnEnter_MouseLeave(object sender, EventArgs e)
	{
		lblHelp.Text = "Move cursor on different options to view help here.";
	}

	private void cmbChambers_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnEnter_Click(sender, e);
		}
	}

	private void cmbPrintOptions_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnEnter_Click(sender, e);
		}
	}
}
