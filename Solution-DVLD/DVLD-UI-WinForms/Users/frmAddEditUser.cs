using DVLD.Business.People;
using DVLD.Business.Users;
using DVLD.Shared.Validation;
using DVLD.WinForms.UI;
using System;
using System.Windows.Forms;

namespace DVLD.WinForms.Users
{
    public partial class frmAddEditUser : frmBase
    {
        public event Action<object, int> DataBack;

        private clsUser user = new clsUser();

        public frmAddEditUser(int uerID, clsUser.enMode mode)
        {
            InitializeComponent();
            InitializeMode(uerID, mode);

            clsUIHelper.ApplyTheme(this);
        }

        //=======================================================
        // Initialize
        //=======================================================

        private void InitializeMode(int userID, clsUser.enMode mode)
        {
            switch (mode)
            {
                case clsUser.enMode.AddNew:
                    InitializeAddMode();
                    break;
                case clsUser.enMode.Update:
                    InitializeUpdateMode(userID);
                    break;

            }
        }
        private void InitializeAddMode()
        {
            usrHeader.Title = "Add New User";
            this.Text = "Add New User";
        }
        private void InitializeUpdateMode(int userID)
        {
            user = clsUser.FindUserByID(userID);

            usrHeader.Title = "Update User";
            this.Text = "Update User";

            usrPersonWithFilter.SelectedPerson = clsPerson.FindPersonByID(user.PersonID);
            txtUserName.Text = user.UserName;
            txtPassword.Text = user.Password;
            txtConfirmPassword.Text = user.Password;
        }

        //=======================================================
        // Manage User
        //=======================================================

        private void AddNewUser()
        {
            FillUserDataFromForm();
            if(!clsUserValidation.ValidateUserInfo(user.PersonID,
                                                  user.UserName,
                                                  user.Password,
                                                  out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsPasswordConfirmed())
            {
                MessageBox.Show("Password Confirmation does not match Password!",
                                "Warning",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (user.Save())
            {
                user.Mode = clsUser.enMode.Update;
                MessageBox.Show("User Added Successfuly", "Success", MessageBoxButtons.OK);
                this.Close();
            }
            else
            {
                MessageBox.Show("User Added Fiald", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateUser()
        {
            FillUserDataFromForm();
            if(!clsUserValidation.ValidateUserInfo(user.PersonID,
                                                  user.UserName,
                                                  user.Password,
                                                  out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }    

            if(!IsPasswordConfirmed())
            {
                MessageBox.Show("Password Confirmation does not match Password!",
                                "Warning",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (user.Save())
            {
                MessageBox.Show("User Updated Successfuly", "Success", MessageBoxButtons.OK);
                this.Close();
            }
            else
            {
                MessageBox.Show("User Updated Fiald", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Save()
        {
            switch (user.Mode)
            {
                case clsUser.enMode.AddNew:
                    AddNewUser();
                    break;
                case clsUser.enMode.Update:
                    UpdateUser();
                    break;
            }
        }

        //=======================================================
        // Helpers
        //=======================================================

        private void FillUserDataFromForm()
        {
            user.PersonID = usrPersonWithFilter.SelectedPerson?.PersonID ?? -1;
            user.UserName = txtUserName.Text;
            user.Password = txtPassword.Text;
            user.IsActive = chkIsActive.Checked;
        }

        private bool IsPasswordConfirmed()
        {
            return !(string.IsNullOrEmpty(txtPassword.Text)
                || string.IsNullOrEmpty(txtConfirmPassword.Text)
                || txtPassword.Text != txtConfirmPassword.Text);
            
        }

        //=======================================================
        // Events
        //=======================================================


        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();

            DataBack?.Invoke(this, user.UserID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NotBlank(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (textBox.Text == "")
            {
                errorProvider.SetError(textBox, "You can not leave this field blank!");
            }
        }

        private void txtUserName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            NotBlank(sender, e);
            if (clsUser.FindUserByUserName(txtUserName.Text) != null)
            {
                e.Cancel = false;
                errorProvider.SetError(txtUserName, "this user name is uses!");
            }
        }

        private void txtPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = false;
            NotBlank(sender, e);
        }

        private void txtConfirmPassword_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!IsPasswordConfirmed())
            {
                errorProvider.SetError(txtConfirmPassword, "Password Confirmation does not match Password!");
            }
        }
    }
}


