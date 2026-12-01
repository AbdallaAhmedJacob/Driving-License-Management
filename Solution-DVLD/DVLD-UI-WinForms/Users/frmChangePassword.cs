using DVLD.Business.Users;
using DVLD.WinForms.UI;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static DVLD.Business.Users.clsUser;

namespace DVLD.WinForms.Users
{
    public partial class frmChangePassword : frmBase
    {
        clsUser user;
        public frmChangePassword(int userID)
        {
            InitializeComponent();

            clsUIHelper.ApplyTheme(this);
            user = FindUserByID(userID);
            InitializeForm();
        }

        private void InitializeForm()
        {
            if (user == null) return;

            usrPersonCard1.LoadPersonData(user.PersonID);
            usrLogininfo1.User = user;

            txtOldPassword.Text = string.Empty;
            txtOldPassword.Focus();
            txtNewPassword.Text = string.Empty;
            txtConfirmNewPassword.Text = string.Empty;
        }

        private bool IsOldPasswprdCorrect()
        {
            return (txtOldPassword.Text == user.Password);
        }
        private bool IsNewPasswprdEqualOldPassword()
        {
            return (txtNewPassword.Text == user.Password);
        }

        private bool IsPasswordConfirmed()
        {
            return (txtNewPassword.Text == txtConfirmNewPassword.Text);
        }

        private void SaveNewPassword()
        {
            if(string.IsNullOrEmpty(txtNewPassword.Text))
            {
                MessageBox.Show("The new password can not be empty!",
                    "Empty Passwword",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (IsNewPasswprdEqualOldPassword())
            {
                MessageBox.Show("The new password is the same as the old password, please enter a new password.",
                    "new Passwword",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                return;
            }

            if (!IsPasswordConfirmed())
            {
                MessageBox.Show("Password is not confirmed");
                return;
            }

            user.Password = txtNewPassword.Text;
            if (user.Save())
            {
                MessageBox.Show("The password hes been changed successfully.",
                                "Password Changed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.None);
                this.Close();
            }
            else
            {
                MessageBox.Show("Change Passord is fiald!", 
                    "Error",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }
        }

        private void txtOldPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(!IsOldPasswprdCorrect())
            {
                e.Cancel = true;
                errorProvider.SetError(txtOldPassword, "The old password is incorrect.");
            }
        }

        private void txtNewPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (IsNewPasswprdEqualOldPassword())
            {
                e.Cancel = true;
                errorProvider.SetError(txtNewPassword, "The new password is the same as the old password, please enter a new password.");
            }
        }

        private void txtConfirmNewPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!IsPasswordConfirmed())
            {
                e.Cancel = true;
                errorProvider.SetError(txtConfirmNewPassword, "Confirmation, the password is incorrect");
            }
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            SaveNewPassword();
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}
