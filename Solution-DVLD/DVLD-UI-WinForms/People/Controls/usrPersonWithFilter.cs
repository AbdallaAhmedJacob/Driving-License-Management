using DVLD.Business.People;
using DVLD.WinForms.Cntrols.People;
using DVLD.WinForms.People;
using DVLD.WinForms.UI;
using DVLD.WinForms.Users;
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
    public partial class usrPersonWithFilter : UserControl
    {
        public clsPerson SelectedPerson = null;
        public usrPersonWithFilter()
        {
            InitializeComponent();
            clsUIHelper.ApplyTheme(this);
        }

        private void usrPersonWithFilter_Load(object sender, EventArgs e)
        {
            if (SelectedPerson != null)
            {
                usrPersonCard1.LoadPersonData(SelectedPerson.PersonID);
            }

            cbFilterBy.SelectedIndex = 1;
            txtFilter.Text = "";
            txtFilter.Focus();
        }

        private void _FindPerson()
        {
            var searchValue = txtFilter.Text;
            // Filter By Person ID
            if (cbFilterBy.SelectedIndex == 0)
            {
                if (int.TryParse(searchValue, out int personID))
                {
                    SelectedPerson = clsPerson.FindPersonByID(personID);
                    usrPersonCard1.LoadPersonData(personID);
                }
            }
            // Filter By National NO
            else
            {
                SelectedPerson = clsPerson.FindPersonByNationalNo(searchValue.ToString());
                usrPersonCard1.LoadPersonData(searchValue.ToString());
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _FindPerson();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddEditPerson form = new frmAddEditPerson(-1, clsPerson.enMode.AddNew);
            form.DataBack += _Save;
            form.ShowDialog();
        }

        private void _Save(int personID)
        {
            usrPersonCard1.LoadPersonData(personID);
        }
    }
}
