using System.ComponentModel;
using System.Windows.Forms;

namespace MyClinicApp.Master_Forms;

public class frmHoliday : Form
{
	private IContainer components = null;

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
		this.components = new System.ComponentModel.Container();
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Text = "frmHoliday";
	}

	public frmHoliday()
	{
		InitializeComponent();
	}
}
