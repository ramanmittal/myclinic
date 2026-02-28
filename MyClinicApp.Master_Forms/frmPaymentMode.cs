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
    public partial class frmPaymentMode : Form
    {        
        private DataGridView dgvPaymentModes;
        private Label lblCode;
        private Label lblDesc;
        private TextBox txtCode;
        private TextBox txtDesc;
        private Button btnSave;
        private Button btnCancel;
        private Button btnDelete;
        private GroupBox grpGrid;
        private GroupBox grpDetails;

        public frmPaymentMode()
        {
            InitializeComponent();

            // hide the separate Delete button because delete is now in-grid
            if (btnDelete != null)
            {
                btnDelete.Visible = false;
            }

            // ensure grid selection is single-row
            if (dgvPaymentModes != null)
            {
                dgvPaymentModes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPaymentModes.MultiSelect = false;
                dgvPaymentModes.RowHeadersVisible = false;
                dgvPaymentModes.AllowUserToAddRows = false;
                dgvPaymentModes.AllowUserToDeleteRows = false;
                dgvPaymentModes.ReadOnly = true;
                dgvPaymentModes.CellContentClick -= dgvPaymentModes_CellContentClick;
                dgvPaymentModes.CellContentClick += dgvPaymentModes_CellContentClick;
                dgvPaymentModes.SelectionChanged -= dgvPaymentModes_SelectionChanged;
                dgvPaymentModes.SelectionChanged += dgvPaymentModes_SelectionChanged;
            }

            LoadPaymentModes();
        }

        private void LoadPaymentModes()
        {
            try
            {
                var list = PaymentModeController.GetPaymentMode();

                // configure columns explicitly and add a Delete button column
                dgvPaymentModes.AutoGenerateColumns = false;
                dgvPaymentModes.Columns.Clear();

                // ID (hidden)
                var colId = new DataGridViewTextBoxColumn
                {
                    Name = "PaymentModeID",
                    DataPropertyName = "PaymentModeID",
                    Visible = false
                };
                dgvPaymentModes.Columns.Add(colId);

                // Code
                var colCode = new DataGridViewTextBoxColumn
                {
                    Name = "PaymentModeCode",
                    DataPropertyName = "PaymentModeCode",
                    HeaderText = "Code",
                    Width = 100
                };
                dgvPaymentModes.Columns.Add(colCode);

                // Description
                var colDesc = new DataGridViewTextBoxColumn
                {
                    Name = "PaymentModeDesc",
                    DataPropertyName = "PaymentModeDesc",
                    HeaderText = "Description",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
                };
                dgvPaymentModes.Columns.Add(colDesc);

                // Delete button column
                var colDelete = new DataGridViewButtonColumn
                {
                    Name = "colDelete",
                    HeaderText = "",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true,
                    Width = 70
                };
                dgvPaymentModes.Columns.Add(colDelete);

                dgvPaymentModes.DataSource = null;
                dgvPaymentModes.DataSource = list;

                // clear detail inputs so they are used for creating new records
                ClearEntryFields();
            }
            catch (Exception ex)
            {
                Helpers.ErrorHandler(ex);
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string code = (txtCode.Text ?? string.Empty).Trim();
                string desc = (txtDesc.Text ?? string.Empty).Trim();

                if (string.IsNullOrEmpty(code))
                {
                    MessageBox.Show("Payment mode code is required.", Helpers.Caption, MessageBoxButtons.OK);
                    txtCode.Focus();
                    return;
                }
                if (code.Length > 10)
                {
                    MessageBox.Show("Payment mode code must be at most 10 characters.", Helpers.Caption, MessageBoxButtons.OK);
                    txtCode.Focus();
                    return;
                }
                if (string.IsNullOrEmpty(desc))
                {
                    MessageBox.Show("Payment mode description is required.", Helpers.Caption, MessageBoxButtons.OK);
                    txtDesc.Focus();
                    return;
                }
                if (desc.Length > 255)
                {
                    MessageBox.Show("Payment mode description must be at most 255 characters.", Helpers.Caption, MessageBoxButtons.OK);
                    txtDesc.Focus();
                    return;
                }

                int rowEffected = PaymentModeController.Insert(code, desc);
                if (rowEffected > 0)
                {
                    MessageBox.Show("Payment mode saved.", Helpers.Caption, MessageBoxButtons.OK);
                    txtCode.Text = string.Empty;
                    txtDesc.Text = string.Empty;
                    LoadPaymentModes();
                }
                else
                {
                    MessageBox.Show("Failed to save payment mode.", Helpers.Caption, MessageBoxButtons.OK);
                }
            }
            catch (Exception ex)
            {
                Helpers.ErrorHandler(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        // kept for compatibility but not used visually (delete is in-grid)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // no-op (delete handled in-grid)
        }

        // Handle clicks on the Delete button column
        private void dgvPaymentModes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                if (dgvPaymentModes.Columns[e.ColumnIndex].Name == "colDelete")
                {
                    var row = dgvPaymentModes.Rows[e.RowIndex];
                    if (row == null)
                    {
                        return;
                    }

                    object idVal = row.Cells["PaymentModeID"].Value;
                    if (idVal == null || Convert.ToInt32(idVal) <= 0)
                    {
                        MessageBox.Show("Invalid payment mode selected.", Helpers.Caption, MessageBoxButtons.OK);
                        return;
                    }

                    int id = Convert.ToInt32(idVal);
                    if (MessageBox.Show("Are you sure you want to delete the selected payment mode?", Helpers.Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (PaymentModeController.Delete(id))
                        {
                            MessageBox.Show("Deleted.", Helpers.Caption, MessageBoxButtons.OK);
                            LoadPaymentModes();
                        }
                        else
                        {
                            MessageBox.Show("Delete failed.", Helpers.Caption, MessageBoxButtons.OK);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Helpers.ErrorHandler(ex);
            }
        }

        // When selection changes we do NOT populate details (fields are for creating new mode).
        // We'll clear entry fields to emphasize creation role.
        private void dgvPaymentModes_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                ClearEntryFields();
            }
            catch (Exception ex)
            {
                Helpers.ErrorHandler(ex);
            }
        }

        private void ClearEntryFields()
        {
            if (txtCode != null && txtDesc != null)
            {
                txtCode.Text = string.Empty;
                txtDesc.Text = string.Empty;
            }
        }


    }
}
