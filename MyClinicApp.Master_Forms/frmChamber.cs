using MyClinicApp.BLL;
using MyClinicApp.BO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MyClinicApp.Master_Forms
{
    public partial class frmChamber : Form
    {
        private Label lblName;
        private Label lblCode;
        private TextBox txtName;
        private TextBox txtCode;
        private Button btnSave;
        private Button btnCancel;
        public frmChamber()
        {
            InitializeComponent();
        }

        

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string chamberName = (txtName.Text ?? string.Empty).Trim();
                string chamberCode = (txtCode.Text ?? string.Empty).Trim();

                // Validation
                if (string.IsNullOrEmpty(chamberName))
                {
                    MessageBox.Show("Chamber Name is required.", Helpers.Caption, MessageBoxButtons.OK);
                    txtName.Focus();
                    return;
                }
                if (chamberName.Length > 255)
                {
                    MessageBox.Show("Chamber Name cannot exceed 255 characters.", Helpers.Caption, MessageBoxButtons.OK);
                    txtName.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(chamberCode))
                {
                    MessageBox.Show("Chamber Code is required and must be exactly 1 character.", Helpers.Caption, MessageBoxButtons.OK);
                    txtCode.Focus();
                    return;
                }
                if (chamberCode.Length != 1)
                {
                    MessageBox.Show("Chamber Code must be exactly 1 character.", Helpers.Caption, MessageBoxButtons.OK);
                    txtCode.Focus();
                    return;
                }

                // Call controller (ChamberInfo, ChamberName)
                int newId = ChamberController.Insert(chamberName, chamberCode);
                if (newId > 0)
                {
                    MessageBox.Show("Chamber saved successfully.", Helpers.Caption, MessageBoxButtons.OK);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to save chamber. Please check and try again.", Helpers.Caption, MessageBoxButtons.OK);
                }
            }
            catch (Exception ex)
            {
                Helpers.ErrorHandler(ex);
            }
        }
    }
}
