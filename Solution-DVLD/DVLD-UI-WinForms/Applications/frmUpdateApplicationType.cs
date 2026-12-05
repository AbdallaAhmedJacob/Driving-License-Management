using DVLD.Business.Applications;
using DVLD.WinForms.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.WinForms.Applications
{
    public partial class frmUpdateApplicationType : frmBase
    {
        public Action OnUpdatingApplicationType;

        clsApplicationType ApplicationType;
        public frmUpdateApplicationType(clsApplicationType applicationType)
        {
            InitializeComponent();
            clsUIHelper.ApplyTheme(this);

            ApplicationType = applicationType;

            if (applicationType == null)
            {
                MessageBox.Show("Error, The application type is null");
                return;
            }
            ApplicationType = applicationType;

            lblID.Text = applicationType.AplicationID.ToString();
            txtTitle.Text = applicationType.Title;
            txtFees.Text = applicationType.Fees.ToString();
        }

        private void Save()
        {
            if (ApplicationType != null)
            {
                ApplicationType.Title = txtTitle.Text;
                ApplicationType.Fees = Convert.ToDecimal(txtFees.Text);

                if (ApplicationType.Save())
                {
                    OnUpdatingApplicationType?.Invoke();

                    MessageBox.Show("Application Updated Successfully", "Success");
                }
            }
            else
            {
                MessageBox.Show("Application Updated failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
            btnClose.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            if (txtTitle.Text.Length < 3)
            {
                e.Cancel = true;
                errorProvider.SetError(txtTitle, "This field can not be left blank");
            }
        }
        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
