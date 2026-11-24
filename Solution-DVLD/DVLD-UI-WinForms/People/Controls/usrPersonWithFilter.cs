using DVLD.Business.People;
using DVLD.WinForms.Cntrols.People;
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

namespace DVLD.WinForms.People.Controls
{
    public partial class usrPersonWithFilter : UserControl
    {
        public usrPersonWithFilter()
        {
            InitializeComponent();
            clsUIHelper.ApplyTheme(this);
        }

        private void usrPersonWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 1;
            txtFilter.Text = "";
            txtFilter.Focus();
        }

        private void _FindPerson()
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                if (int.TryParse(txtFilter.Text, out int personID))
                {
                    usrPersonCard1.LoadPersonData(personID);
                }
            }
            else
            {
                usrPersonCard1.LoadPersonData(txtFilter.Text);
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
