using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace MyClinicApp.Master_Forms
{
    partial class frmPaymentMode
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
            this.components = new Container();
            this.grpGrid = new GroupBox();
            this.dgvPaymentModes = new DataGridView();
            this.grpDetails = new GroupBox();
            this.lblCode = new Label();
            this.lblDesc = new Label();
            this.txtCode = new TextBox();
            this.txtDesc = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.btnDelete = new Button();
            this.grpGrid.SuspendLayout();
            ((ISupportInitialize)this.dgvPaymentModes).BeginInit();
            this.grpDetails.SuspendLayout();
            base.SuspendLayout();
            // 
            // grpGrid
            // 
            this.grpGrid.Controls.Add(this.dgvPaymentModes);
            this.grpGrid.Location = new Point(6, 6);
            this.grpGrid.Name = "grpGrid";
            this.grpGrid.Size = new Size(460, 220);
            this.grpGrid.TabIndex = 0;
            this.grpGrid.TabStop = false;
            this.grpGrid.Text = "Payment Modes";
            // 
            // dgvPaymentModes
            // 
            this.dgvPaymentModes.AllowUserToAddRows = false;
            this.dgvPaymentModes.AllowUserToDeleteRows = false;
            this.dgvPaymentModes.AutoGenerateColumns = false;
            this.dgvPaymentModes.Location = new Point(8, 18);
            this.dgvPaymentModes.Name = "dgvPaymentModes";
            this.dgvPaymentModes.Size = new Size(444, 196);
            this.dgvPaymentModes.TabIndex = 0;
            this.dgvPaymentModes.ReadOnly = true;
            this.dgvPaymentModes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvPaymentModes.MultiSelect = false;
            this.dgvPaymentModes.RowHeadersVisible = false;
            this.dgvPaymentModes.AllowUserToResizeRows = false;
            this.dgvPaymentModes.SelectionChanged += new EventHandler(dgvPaymentModes_SelectionChanged);
            // columns
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "PaymentModeID";
            colId.DataPropertyName = "PaymentModeID";
            colId.Visible = false;
            this.dgvPaymentModes.Columns.Add(colId);
            DataGridViewTextBoxColumn colCode = new DataGridViewTextBoxColumn();
            colCode.Name = "PaymentModeCode";
            colCode.DataPropertyName = "PaymentModeCode";
            colCode.HeaderText = "Code";
            colCode.Width = 80;
            this.dgvPaymentModes.Columns.Add(colCode);
            DataGridViewTextBoxColumn colDesc = new DataGridViewTextBoxColumn();
            colDesc.Name = "PaymentModeDesc";
            colDesc.DataPropertyName = "PaymentModeDesc";
            colDesc.HeaderText = "Description";
            colDesc.Width = 340;
            this.dgvPaymentModes.Columns.Add(colDesc);
            // 
            // grpDetails
            // 
            this.grpDetails.Controls.Add(this.lblCode);
            this.grpDetails.Controls.Add(this.lblDesc);
            this.grpDetails.Controls.Add(this.txtCode);
            this.grpDetails.Controls.Add(this.txtDesc);
            this.grpDetails.Controls.Add(this.btnSave);
            this.grpDetails.Controls.Add(this.btnCancel);
            this.grpDetails.Controls.Add(this.btnDelete);
            this.grpDetails.Location = new Point(6, 232);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new Size(460, 120);
            this.grpDetails.TabIndex = 1;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Details";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new Point(8, 26);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new Size(35, 16);
            this.lblCode.Text = "Code";
            // 
            // txtCode
            // 
            this.txtCode.Location = new Point(110, 22);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new Size(120, 22);
            this.txtCode.MaxLength = 10;
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new Point(8, 56);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new Size(70, 16);
            this.lblDesc.Text = "Description";
            // 
            // txtDesc
            // 
            this.txtDesc.Location = new Point(110, 52);
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Size = new Size(336, 22);
            this.txtDesc.MaxLength = 255;
            // 
            // btnSave
            // 
            this.btnSave.Location = new Point(248, 82);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(75, 26);
            this.btnSave.Text = "&Save";
            this.btnSave.Click += new EventHandler(btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new Point(336, 82);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(75, 26);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new EventHandler(btnCancel_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new Point(160, 82);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(75, 26);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new EventHandler(btnDelete_Click);
            // 
            // frmPaymentMode
            // 
            base.ClientSize = new Size(472, 360);
            base.Controls.Add(this.grpDetails);
            base.Controls.Add(this.grpGrid);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "frmPaymentMode";
            base.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Payment Modes";
            this.grpGrid.ResumeLayout(false);
            ((ISupportInitialize)this.dgvPaymentModes).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            base.ResumeLayout(false);
        }


        #endregion
    }
}