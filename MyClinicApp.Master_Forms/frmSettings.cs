using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using MyClinicApp.BO;

namespace MyClinicApp.Master_Forms;

public class frmSettings : Form
{
	private IContainer components = null;

	private GroupBox groupBox2;

	private TextBox txtPassword;

	private Label label3;

	private TextBox txtSecurityInfo;

	private Label label2;

	private TextBox txtProvider;

	private Label label1;

	private Button btnSave;

	private Button btnCancel;

	private TextBox txtDataSource;

	private Label lblValue;

	private TextBox txtBackup;

	private Label lblBackup;

	private TextBox txtLicensedKey;

	private Label label6;

	private TextBox txtLicensedFor;

	private Label label5;

	private TextBox txtLicensedTo;

	private Label label4;

	private TextBox txtCurrentDetails;

	private Label label7;

	private TextBox txtEncrypt;

	private Button btnEncrypt;

	private TextBox txtDecrypt;

	private Button btnDecrypt;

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
		this.txtCurrentDetails = new System.Windows.Forms.TextBox();
		this.label7 = new System.Windows.Forms.Label();
		this.txtLicensedKey = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.txtLicensedFor = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.txtLicensedTo = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.txtBackup = new System.Windows.Forms.TextBox();
		this.lblBackup = new System.Windows.Forms.Label();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.txtSecurityInfo = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.txtProvider = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.txtDataSource = new System.Windows.Forms.TextBox();
		this.lblValue = new System.Windows.Forms.Label();
		this.txtEncrypt = new System.Windows.Forms.TextBox();
		this.btnEncrypt = new System.Windows.Forms.Button();
		this.txtDecrypt = new System.Windows.Forms.TextBox();
		this.btnDecrypt = new System.Windows.Forms.Button();
		this.groupBox2.SuspendLayout();
		base.SuspendLayout();
		this.groupBox2.Controls.Add(this.txtCurrentDetails);
		this.groupBox2.Controls.Add(this.label7);
		this.groupBox2.Controls.Add(this.txtLicensedKey);
		this.groupBox2.Controls.Add(this.label6);
		this.groupBox2.Controls.Add(this.txtLicensedFor);
		this.groupBox2.Controls.Add(this.label5);
		this.groupBox2.Controls.Add(this.txtLicensedTo);
		this.groupBox2.Controls.Add(this.label4);
		this.groupBox2.Controls.Add(this.txtBackup);
		this.groupBox2.Controls.Add(this.lblBackup);
		this.groupBox2.Controls.Add(this.txtPassword);
		this.groupBox2.Controls.Add(this.label3);
		this.groupBox2.Controls.Add(this.txtSecurityInfo);
		this.groupBox2.Controls.Add(this.label2);
		this.groupBox2.Controls.Add(this.txtProvider);
		this.groupBox2.Controls.Add(this.label1);
		this.groupBox2.Controls.Add(this.btnSave);
		this.groupBox2.Controls.Add(this.btnCancel);
		this.groupBox2.Controls.Add(this.txtDataSource);
		this.groupBox2.Controls.Add(this.lblValue);
		this.groupBox2.Location = new System.Drawing.Point(6, 8);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(475, 317);
		this.groupBox2.TabIndex = 6;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Settings";
		this.txtCurrentDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtCurrentDetails.Location = new System.Drawing.Point(75, 226);
		this.txtCurrentDetails.Multiline = true;
		this.txtCurrentDetails.Name = "txtCurrentDetails";
		this.txtCurrentDetails.Size = new System.Drawing.Size(394, 57);
		this.txtCurrentDetails.TabIndex = 40;
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(2, 229);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(76, 13);
		this.label7.TabIndex = 41;
		this.label7.Text = "Current Details";
		this.txtLicensedKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtLicensedKey.Location = new System.Drawing.Point(75, 199);
		this.txtLicensedKey.Name = "txtLicensedKey";
		this.txtLicensedKey.Size = new System.Drawing.Size(394, 20);
		this.txtLicensedKey.TabIndex = 38;
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(6, 202);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(65, 13);
		this.label6.TabIndex = 39;
		this.label6.Text = "License Key";
		this.txtLicensedFor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtLicensedFor.Location = new System.Drawing.Point(75, 174);
		this.txtLicensedFor.Name = "txtLicensedFor";
		this.txtLicensedFor.Size = new System.Drawing.Size(394, 20);
		this.txtLicensedFor.TabIndex = 36;
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(6, 177);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(68, 13);
		this.label5.TabIndex = 37;
		this.label5.Text = "Licensed For";
		this.txtLicensedTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtLicensedTo.Location = new System.Drawing.Point(75, 149);
		this.txtLicensedTo.Name = "txtLicensedTo";
		this.txtLicensedTo.Size = new System.Drawing.Size(394, 20);
		this.txtLicensedTo.TabIndex = 34;
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(6, 152);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(66, 13);
		this.label4.TabIndex = 35;
		this.label4.Text = "Licensed To";
		this.txtBackup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtBackup.Location = new System.Drawing.Point(75, 123);
		this.txtBackup.Name = "txtBackup";
		this.txtBackup.Size = new System.Drawing.Size(394, 20);
		this.txtBackup.TabIndex = 32;
		this.lblBackup.AutoSize = true;
		this.lblBackup.Location = new System.Drawing.Point(6, 126);
		this.lblBackup.Name = "lblBackup";
		this.lblBackup.Size = new System.Drawing.Size(69, 13);
		this.lblBackup.TabIndex = 33;
		this.lblBackup.Text = "Backup Path";
		this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtPassword.Location = new System.Drawing.Point(75, 97);
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.Size = new System.Drawing.Size(394, 20);
		this.txtPassword.TabIndex = 4;
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(6, 100);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(53, 13);
		this.label3.TabIndex = 31;
		this.label3.Text = "Password";
		this.txtSecurityInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtSecurityInfo.Location = new System.Drawing.Point(75, 70);
		this.txtSecurityInfo.Name = "txtSecurityInfo";
		this.txtSecurityInfo.Size = new System.Drawing.Size(394, 20);
		this.txtSecurityInfo.TabIndex = 3;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(6, 73);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(66, 13);
		this.label2.TabIndex = 29;
		this.label2.Text = "Security Info";
		this.txtProvider.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtProvider.Location = new System.Drawing.Point(75, 16);
		this.txtProvider.Name = "txtProvider";
		this.txtProvider.Size = new System.Drawing.Size(394, 20);
		this.txtProvider.TabIndex = 1;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(6, 19);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(46, 13);
		this.label1.TabIndex = 27;
		this.label1.Text = "Provider";
		this.btnSave.Location = new System.Drawing.Point(128, 289);
		this.btnSave.Name = "btnSave";
		this.btnSave.Size = new System.Drawing.Size(87, 23);
		this.btnSave.TabIndex = 5;
		this.btnSave.Text = "&Save";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Click += new System.EventHandler(btnSave_Click);
		this.btnCancel.Location = new System.Drawing.Point(226, 290);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new System.Drawing.Size(87, 23);
		this.btnCancel.TabIndex = 6;
		this.btnCancel.Text = "&Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new System.EventHandler(btnCancel_Click);
		this.txtDataSource.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtDataSource.Location = new System.Drawing.Point(75, 43);
		this.txtDataSource.Name = "txtDataSource";
		this.txtDataSource.Size = new System.Drawing.Size(395, 20);
		this.txtDataSource.TabIndex = 2;
		this.lblValue.AutoSize = true;
		this.lblValue.Location = new System.Drawing.Point(6, 46);
		this.lblValue.Name = "lblValue";
		this.lblValue.Size = new System.Drawing.Size(67, 13);
		this.lblValue.TabIndex = 14;
		this.lblValue.Text = "Data Source";
		this.txtEncrypt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtEncrypt.Location = new System.Drawing.Point(6, 331);
		this.txtEncrypt.Name = "txtEncrypt";
		this.txtEncrypt.Size = new System.Drawing.Size(338, 20);
		this.txtEncrypt.TabIndex = 7;
		this.btnEncrypt.Location = new System.Drawing.Point(350, 331);
		this.btnEncrypt.Name = "btnEncrypt";
		this.btnEncrypt.Size = new System.Drawing.Size(87, 23);
		this.btnEncrypt.TabIndex = 42;
		this.btnEncrypt.Text = "&Encrypt";
		this.btnEncrypt.UseVisualStyleBackColor = true;
		this.btnEncrypt.Click += new System.EventHandler(btnEncrypt_Click);
		this.txtDecrypt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtDecrypt.Location = new System.Drawing.Point(6, 358);
		this.txtDecrypt.Name = "txtDecrypt";
		this.txtDecrypt.Size = new System.Drawing.Size(338, 20);
		this.txtDecrypt.TabIndex = 43;
		this.btnDecrypt.Location = new System.Drawing.Point(350, 358);
		this.btnDecrypt.Name = "btnDecrypt";
		this.btnDecrypt.Size = new System.Drawing.Size(87, 23);
		this.btnDecrypt.TabIndex = 44;
		this.btnDecrypt.Text = "&Decrypt";
		this.btnDecrypt.UseVisualStyleBackColor = true;
		this.btnDecrypt.Click += new System.EventHandler(btnDecrypt_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(486, 390);
		base.Controls.Add(this.btnDecrypt);
		base.Controls.Add(this.txtDecrypt);
		base.Controls.Add(this.btnEncrypt);
		base.Controls.Add(this.txtEncrypt);
		base.Controls.Add(this.groupBox2);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmSettings";
		this.Text = "Settings";
		base.Load += new System.EventHandler(frmSettings_Load);
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public frmSettings()
	{
		InitializeComponent();
	}

	private void frmSettings_Load(object sender, EventArgs e)
	{
		try
		{
			ReadXML();
			string strCurrentSystemDetails = string.Concat("Mac_Name=", Environment.MachineName, ";OS=", Environment.OSVersion, ";64BitOS=", Environment.Is64BitOperatingSystem, ";64BitProcess=", Environment.Is64BitProcess, "Details:", Helpers.PullSysSett());
			txtCurrentDetails.Text = strCurrentSystemDetails;
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void ReadXML()
	{
		FileStream filestream = new FileStream("McA.xml", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		string filepath = filestream.Name.ToString();
		filestream.Close();
		XmlDocument doc = new XmlDocument();
		doc.Load(filepath);
		XmlNodeList aNodes = doc.SelectNodes("/Equipment/DataCollections/Data");
		foreach (XmlNode aNode in aNodes)
		{
			if (aNode != null)
			{
				switch (aNode.Attributes["id"].Value.ToString().ToLower())
				{
				case "provider":
					txtProvider.Text = aNode.Attributes["value"].Value.ToString();
					break;
				case "datasource":
					txtDataSource.Text = aNode.Attributes["value"].Value.ToString();
					break;
				case "persistsecurityinfo":
					txtSecurityInfo.Text = aNode.Attributes["value"].Value.ToString();
					break;
				case "pwdstring":
					txtPassword.Text = aNode.Attributes["value"].Value.ToString();
					break;
				case "backuppath":
					txtBackup.Text = aNode.Attributes["value"].Value.ToString();
					break;
				case "licenseid":
					txtLicensedKey.Text = aNode.Attributes["value"].Value;
					break;
				case "licensedto":
					txtLicensedTo.Text = aNode.Attributes["value"].Value;
					break;
				case "licensedforcomp":
					txtLicensedFor.Text = aNode.Attributes["value"].Value;
					break;
				}
			}
		}
	}

	private void WriteXML()
	{
		FileStream filestream = new FileStream("McA.xml", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		string filepath = filestream.Name.ToString();
		filestream.Close();
		XmlDocument doc = new XmlDocument();
		doc.Load(filepath);
		XmlNodeList aNodes = doc.SelectNodes("/Equipment/DataCollections/Data");
		foreach (XmlNode aNode in aNodes)
		{
			if (aNode != null)
			{
				switch (aNode.Attributes["id"].Value.ToString().ToLower())
				{
				case "provider":
					aNode.Attributes["value"].Value = txtProvider.Text;
					break;
				case "datasource":
					aNode.Attributes["value"].Value = txtDataSource.Text;
					break;
				case "persistsecurityinfo":
					aNode.Attributes["value"].Value = txtSecurityInfo.Text;
					break;
				case "pwdstring":
					aNode.Attributes["value"].Value = txtPassword.Text;
					break;
				case "backuppath":
					aNode.Attributes["value"].Value = txtBackup.Text;
					break;
				case "licenseid":
					aNode.Attributes["value"].Value = txtLicensedKey.Text;
					break;
				case "licensedto":
					aNode.Attributes["value"].Value = txtLicensedTo.Text;
					break;
				case "licensedforcomp":
					aNode.Attributes["value"].Value = txtLicensedFor.Text;
					break;
				}
			}
		}
		doc.Save(filepath);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			WriteXML();
			MessageBox.Show("Details have been saved successfully. Please close the application and open again to let the changes take affect in the application.", "Settings Changed", MessageBoxButtons.OK);
		}
		catch (Exception excep)
		{
			Helpers.ErrorHandler(excep);
		}
	}

	private void WriteFile()
	{
		FileStream filestream = new FileStream("MyClinicApp.txt", FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
		StreamWriter file = new StreamWriter(filestream);
		string data = "";
		data = "Provider=" + txtProvider.Text + "; Data Source=" + txtDataSource.Text + ";Persist Security Info=" + txtSecurityInfo.Text + "; " + txtPassword.Text;
		file.WriteLine(data);
		filestream.Flush();
		filestream.Close();
	}

	private void btnEncrypt_Click(object sender, EventArgs e)
	{
		MessageBox.Show(Helpers.Encrypt(txtEncrypt.Text));
	}

	private void btnDecrypt_Click(object sender, EventArgs e)
	{
		MessageBox.Show(Helpers.Decrypt(txtDecrypt.Text));
	}
}
