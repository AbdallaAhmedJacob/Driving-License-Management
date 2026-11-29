using DVLD.Business.Auth;
using DVLD.Business.People;
using DVLD.Business.Users;
using DVLD.WinForms.UI;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD.WinForms.Users.Controls
{
    public partial class usrListUsers : UserControl
    {
        DataTable _dtUsers = clsUser.GetAllUsers();

        public usrListUsers()
        {
            InitializeComponent();
            clsUIHelper.ApplyTheme(this);
        }

        // ===================================
        // Load
        // ===================================

        private void usrManageUsers_Load(object sender, EventArgs e)
        {
            LoadUsersData();
        }

        private void LoadUsersData()
        {
            usrManageUsers.NumericFilterFields = new string[] { "User ID", "Person ID" };
            usrManageUsers.DataSource = _dtUsers;
            usrManageUsers.RecordsCount = _dtUsers.Rows.Count;
            usrManageUsers.PopulateFilterOptionsFromGrid();
            PopulateContextMenuStrip();

            usrManageUsers.SearchTextChanged += usrManageUsers_SearchTextChanged;
            usrManageUsers.FilterByIndexChanged += usrManageUsers_FilterByIndexChanged;
            usrManageUsers.AddNewClick += AddNewUser_Click;
        }

        private void PopulateContextMenuStrip()
        {
            ContextMenuStrip usersMenu = new ContextMenuStrip();
            usersMenu.Items.Add("Show Details", null, ShowDetails_Click);
            usersMenu.Items.Add("-");
            usersMenu.Items.Add("Add New User", null, AddNewUser_Click);
            usersMenu.Items.Add("Edit", null, Edit_Click);
            usersMenu.Items.Add("Delete", null, Delete_Click);
            usersMenu.Items.Add("Change Password", null, ChangePassword_Click);

            usrManageUsers.GridContextMenu = usersMenu;

        }
        private void PopulatecmIsActive()
        {
            cmIsActive.Items.Add("All");
            cmIsActive.Items.Add("Active");
            cmIsActive.Items.Add("Inactive");

            cmIsActive.SelectedItem = cmIsActive.Items[0];

            cmIsActive.Visible = true;
        }

        // ===================================
        // Filter
        // ===================================

        private void usrManageUsers_SearchTextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void usrManageUsers_FilterByIndexChanged(object sender, EventArgs e)
        {
            string filterColumn = usrManageUsers.SelectedFilterItem?.ToString();
            usrManageUsers.SearchText = "";

            switch (filterColumn)
            {
                case "None":
                    usrManageUsers.IsSearchTextBoxVisible = false;
                    cmIsActive.Visible = false;
                    break;
                case "Is Active":
                    usrManageUsers.IsSearchTextBoxVisible = false;
                    PopulatecmIsActive();
                    break;
                default:
                    cmIsActive.Visible = false;
                    usrManageUsers.IsSearchTextBoxVisible = true;
                    break;
            }
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_dtUsers == null) return;

            string filterColumn = usrManageUsers.SelectedFilterItem?.ToString();
            string filterValue = "";

            if (filterColumn == "None")
            {
                _dtUsers.DefaultView.RowFilter = "";
            }
            else
            {
                switch (filterColumn)
                {
                    case "User ID":
                        filterValue = usrManageUsers.SearchText.Trim();
                        if (int.TryParse(filterValue, out int UserID))
                            _dtUsers.DefaultView.RowFilter = $"[{filterColumn}] = {UserID}";
                        break;
                    case "Person ID":
                        filterValue = usrManageUsers.SearchText.Trim();
                        if (int.TryParse(filterValue, out int PersonID))
                            _dtUsers.DefaultView.RowFilter = $"[{filterColumn}] = {PersonID}";
                        break;
                    case "Is Active":
                        filterValue = cmIsActive.SelectedItem.ToString();
                        switch (filterValue)
                        {
                            case "Active":
                                _dtUsers.DefaultView.RowFilter = $"[{filterColumn}] = {true}";
                                break;
                            case "Inactive":
                                _dtUsers.DefaultView.RowFilter = $"[{filterColumn}] = {false}";
                                break;
                            default:
                                _dtUsers.DefaultView.RowFilter = string.Empty;
                                break;
                        }
                        break;
                    default:
                        filterValue = usrManageUsers.SearchText.Trim();

                        _dtUsers.DefaultView.RowFilter = $"[{filterColumn}] LIKE '%{filterValue}%'";
                        break;
                }
            }

            usrManageUsers.RecordsCount = _dtUsers.DefaultView.Count;
        }


        // ===================================
        // Manage User
        // ===================================
        private void _OpenPersonCard(int personID, clsPerson.enMode mode)
        {
            //using (var frm = new frmPerson(personID, mode))
            //{
            //    if (frm.ShowDialog(this) == DialogResult.OK)
            //    {
            //        _RefreshUsersList();
            //    }
            //}
        }

        private void ShowDetails_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Show Details Will Be Here");
            clsUser user = clsUser.FindUserByID(usrManageUsers.SelectedID);
            if (user != null)
            {
                Form form = new frmUserInfo(user);
                form.ShowDialog();
            }
        }

        private void AddNewUser_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Add New User Will Be Here");

            frmAddEditUser frm = new frmAddEditUser(-1, clsUser.enMode.AddNew);
            frm.DataBack += Databak;
            frm.ShowDialog();
        }
        private void Edit_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Edit Will Be Here");

            frmAddEditUser frm = new frmAddEditUser(usrManageUsers.SelectedID, clsUser.enMode.Update);
            frm.DataBack += Databak;
            frm.ShowDialog();
        }
        private void Delete_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Delete Will Be Here");

            //int personID = usrManageUsers.SelectedID;
            //if (personID == -1) return;

            //if (MessageBox.Show("Are you sure you want to delete this person?", "Confirm Delete",
            //    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            //{
            //    if (clsPerson.Delete(personID))
            //    {
            //        MessageBox.Show("Person deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        _RefreshPeopleList();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Could not delete person because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
        }

        private void ChangePassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Change Password Will Be Here");
        }


        // ===================================
        // Helpers
        // ===================================

        private void Databak(object sender, int userID)
        {
            _RefreshUsersList();
        }

        private void _RefreshUsersList()
        {
            _dtUsers = clsUser.GetAllUsers();
            usrManageUsers.DataSource = _dtUsers;
            usrManageUsers.RecordsCount = _dtUsers.Rows.Count;
        }

        private void cmIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }
    }
}