using System.Drawing;
using System.Windows.Forms;

namespace MyClinicApp.Master_Forms
{
    partial class frmChamber
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);            

            this.Text = "Add Chamber";
            this.Name = "frmChamber";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(380, 160);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Arial", 9.75f, FontStyle.Regular);

            lblName = new Label();
            lblName.Text = "Chamber Name:";
            lblName.Location = new Point(12, 15);
            lblName.AutoSize = true;

            txtName = new TextBox();
            txtName.Location = new Point(130, 12);
            txtName.Size = new Size(230, 22);
            txtName.MaxLength = 255; // required maximum up to 255

            lblCode = new Label();
            lblCode.Text = "Chamber Code:";
            lblCode.Location = new Point(12, 50);
            lblCode.AutoSize = true;

            txtCode = new TextBox();
            txtCode.Location = new Point(130, 47);
            txtCode.Size = new Size(40, 22);
            txtCode.MaxLength = 1; // exactly 1 character required

            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(200, 100);
            btnSave.Size = new Size(75, 28);
            btnSave.Click += btnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(285, 100);
            btnCancel.Size = new Size(75, 28);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblCode);
            this.Controls.Add(txtCode);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        #endregion
    }
}