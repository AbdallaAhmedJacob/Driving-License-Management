using DVLD.Business.People;
using DVLD.Business.Users;
using DVLD.WinForms.People;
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

namespace DVLD.WinForms.Users
{
    public partial class frmListUsers : frmBase
    {
        DataTable _dtUsers = clsUser.GetAllUsers();

        public frmListUsers()
        {
            InitializeComponent();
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
            usrManageUsers.AddNewClick += AddNewPerson_Click;
        }

        private void PopulateContextMenuStrip()
        {
            ContextMenuStrip peopleMenu = new ContextMenuStrip();
            peopleMenu.Items.Add("Show Details", null, ShowDetails_Click);
            peopleMenu.Items.Add("-");
            peopleMenu.Items.Add("Add New User", null, AddNewPerson_Click);
            peopleMenu.Items.Add("Edit", null, Edit_Click);
            peopleMenu.Items.Add("Delete", null, Delete_Click);
            // Change Password

            usrManageUsers.GridContextMenu = peopleMenu;
        
        }
        private void PopulatecmIsActive()
        {
            cmIsActive.Items.Add("All");
            cmIsActive.Items.Add("-");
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
                    break;
                case "Is Active":
                    usrManageUsers.IsSearchTextBoxVisible = false;
                    PopulatecmIsActive();
                    break;
                default:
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
                        usrManageUsers.IsSearchTextBoxVisible = true;
                        filterValue = usrManageUsers.SearchText.Trim();
                        if (int.TryParse(filterValue, out int UserID))
                            _dtUsers.DefaultView.RowFilter = $"[{filterColumn}] = {UserID}";
                        break;
                    case "Person ID":
                        usrManageUsers.IsSearchTextBoxVisible = true;
                        filterValue = usrManageUsers.SearchText.Trim();
                        if (int.TryParse(filterValue, out int PersonID))
                            _dtUsers.DefaultView.RowFilter = $"[{filterColumn}] = {PersonID}";
                        break;
                    case "Is Active":
                        usrManageUsers.IsSearchTextBoxVisible = false;
                        filterValue = cmIsActive.SelectedItem.ToString();
                        switch(filterValue)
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
            ////MessageBox.Show("Show Details Will Be Here");
            //Form form = new frmPersonDetails(usrManageUsers.SelectedID);
            //form.ShowDialog();
            
        }

        private void AddNewPerson_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Add New Person Will Be Here");

            //_OpenPersonCard(-1, clsPerson.enMode.AddNew);
        }
        private void Edit_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Edit Will Be Here");

            //_OpenPersonCard(usrManageUsers.SelectedID, clsPerson.enMode.Update);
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

        // ===================================
        // Helpers
        // ===================================

        private void _RefreshUsersList()
        {
            _dtUsers = clsUser.GetAllUsers();
            usrManageUsers.DataSource = _dtUsers;
            usrManageUsers.RecordsCount = _dtUsers.Rows.Count;
        }        
    }
}
