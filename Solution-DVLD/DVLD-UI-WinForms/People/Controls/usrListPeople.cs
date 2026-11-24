using DVLD.Business.People;
using DVLD.WinForms.Cntrols;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.WinForms.People.Controls
{
    public partial class usrListPeople : usrManagementScreen
    {
        DataTable _dtPeople = clsPerson.GetAllPeople();
        
        public usrListPeople()
        {
            InitializeComponent();
        }

        // ===================================
        // Load
        // ===================================

        private void usrPeopleList_Load(object sender, EventArgs e)
        {
            pnlGenderFilter.Visible = false;
            dtpDateFilter.Visible = false;
            txtSearch.Visible = false;
            dtpDateFilter.MaxDate = DateTime.Now;

            LoadPeopleData();
        }

        private void LoadPeopleData()
        {
            NumericFilterFields = new string[] { "Person ID", "Phone" };
            DataSource = _dtPeople;
            RecordsCount = _dtPeople.Rows.Count;
            PopulateFilterOptionsFromGrid();
            PopulateContextMenuStrip();

            SearchTextChanged += usrManagePeople_SearchTextChanged;
            FilterByIndexChanged += usrManagePeople_FilterByIndexChanged;
            AddNewClick += AddNewPerson_Click;
        }

        private void PopulateContextMenuStrip()
        {
            ContextMenuStrip peopleMenu = new ContextMenuStrip();
            peopleMenu.Items.Add("Show Details", null, ShowDetails_Click);
            peopleMenu.Items.Add("-");
            peopleMenu.Items.Add("Add New Person", null, AddNewPerson_Click);
            peopleMenu.Items.Add("Edit", null, Edit_Click);
            peopleMenu.Items.Add("Delete", null, Delete_Click);
            peopleMenu.Items.Add("-");
            peopleMenu.Items.Add("Send Email", null, SendEmail_Click);
            peopleMenu.Items.Add("Phone Call", null, PhoneCall_Click);

            GridContextMenu = peopleMenu;
        }

        // ===================================
        // Filter
        // ===================================

        private void usrManagePeople_SearchTextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void usrManagePeople_FilterByIndexChanged(object sender, EventArgs e)
        {
            string filterColumn = SelectedFilterItem?.ToString();
            SearchText = "";
            rdMale.Checked = false;
            rdFemale.Checked = false;

            switch (filterColumn)
            {
                case "None":
                    IsSearchTextBoxVisible = false;
                    pnlGenderFilter.Visible = false;
                    dtpDateFilter.Visible = false;
                    break;
                case "Person ID":
                    pnlGenderFilter.Visible = false;
                    dtpDateFilter.Visible = false;

                    IsSearchTextBoxVisible = true;
                    break;
                case "Gender":
                    IsSearchTextBoxVisible = false;
                    dtpDateFilter.Visible = false;

                    pnlGenderFilter.Visible = true;
                    break;
                case "Date Of Birth":
                    IsSearchTextBoxVisible = false;
                    pnlGenderFilter.Visible = false;

                    dtpDateFilter.Visible = true;
                    break;
                default:
                    pnlGenderFilter.Visible = false;
                    dtpDateFilter.Visible = false;
                    IsSearchTextBoxVisible = true;
                    break;
            }
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_dtPeople == null) return;

            string filterColumn = SelectedFilterItem?.ToString();
            string filterValue = "";

            if (filterColumn == "None")
            {
                _dtPeople.DefaultView.RowFilter = "";
            }
            else
            {
                switch (filterColumn)
                {
                    case "Person ID":
                        IsSearchTextBoxVisible = true;
                        filterValue = SearchText.Trim();
                        if (int.TryParse(filterValue, out int ID))
                            _dtPeople.DefaultView.RowFilter = $"[{filterColumn}] = {ID}";
                        break;
                    case "Gender":
                        if (rdMale.Checked)
                            _dtPeople.DefaultView.RowFilter = $"[{filterColumn}] = 'Male'";
                        else if (rdFemale.Checked)
                            _dtPeople.DefaultView.RowFilter = $"[{filterColumn}] = 'Female'";
                        break;
                    case "Date Of Birth":
                        filterValue = dtpDateFilter.Value.ToString("MM/dd/yyyy");
                        _dtPeople.DefaultView.RowFilter = $"[{filterColumn}] = #{filterValue}#";
                        break;
                    default:
                        filterValue = SearchText.Trim();
                        if(!string.IsNullOrEmpty(filterValue))
                        _dtPeople.DefaultView.RowFilter = $"[{filterColumn}] LIKE '%{filterValue}%'";
                        break;
                }
            }

            RecordsCount = _dtPeople.DefaultView.Count;
        }

        private void dtpDateFilter_ValueChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void rdMale_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked)
            {
                ApplyFilter();
            }
        }
        // ===================================
        // Manage Person
        // ===================================
        private void _OpenPersonCard(int personID, clsPerson.enMode mode)
        {
            using (var frm = new frmAddEditPerson(personID, mode))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    _RefreshPeopleList();
                }
            }
        }

        private void ShowDetails_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Show Details Will Be Here");
            Form form = new frmPersonDetails(SelectedID);
            form.ShowDialog();
            _RefreshPeopleList();
        }

        private void AddNewPerson_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Add New Person Will Be Here");

            _OpenPersonCard(-1, clsPerson.enMode.AddNew);
        }
        private void Edit_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Edit Will Be Here");

            _OpenPersonCard(SelectedID, clsPerson.enMode.Update);
        }
        private void Delete_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Delete Will Be Here");

            int personID = SelectedID;
            if (personID == -1) return;

            if (MessageBox.Show("Are you sure you want to delete this person?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsPerson.Delete(personID))
                {
                    MessageBox.Show("Person deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshPeopleList();
                }
                else
                {
                    MessageBox.Show("Could not delete person because it has data linked to it.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void SendEmail_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Send Email Will Be Here");
        }
        private void PhoneCall_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phone Call Will Be Here");
        }

        // ===================================
        // Helpers
        // ===================================

        private void _RefreshPeopleList()
        {
            _dtPeople = clsPerson.GetAllPeople();
            DataSource = _dtPeople;
            RecordsCount = _dtPeople.Rows.Count;
        }

    }
}