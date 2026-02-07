using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MyClinicApp.Master_Forms;

public class frmPrinterInfo : Form
{
	private IContainer components = null;

	private PrintDialog printDialog1;

	public frmPrinterInfo()
	{
		InitializeComponent();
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
		this.printDialog1 = new System.Windows.Forms.PrintDialog();
		base.SuspendLayout();
		this.printDialog1.UseEXDialog = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(284, 262);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmPrinterInfo";
		this.Text = "Printer Information";
		base.ResumeLayout(false);
	}
}
