using System;
using DVLD.WinForms.Cntrols.People;
using DVLD.Business.People;
using System.Windows.Forms;
using DVLD.WinForms.UI;

namespace DVLD.WinForms.People
{
    public partial class frmAddEditPerson : frmBase
    {
        private int _PersonID = -1;
        private clsPerson.enMode _Mode;

        public frmAddEditPerson(int personID, clsPerson.enMode mode)
        {
            InitializeComponent();
            _PersonID = personID;
            _Mode = mode;

            usrPerson.SavedClick += _Save;
        }

        public event Action<int> DataBack;

        // ===================================
        // Manage Person
        // ===================================

        private void frmPersonCard_Load(object sender, EventArgs e)
        {
            usrPerson.LoadInfo(_PersonID, _Mode);

        }

        private void _Save(int personID, clsPerson.enMode mode)
        {
            _PersonID = personID;
            _Mode = mode;
            frmPersonCard_Load(this, EventArgs.Empty);

            DataBack?.Invoke(personID);
        }

    }
}
