using DVLD.WinForms.UI;

namespace DVLD.WinForms.People
{
    public partial class frmPersonDetails : frmBase
    {
        public frmPersonDetails(int personID)
        {
            InitializeComponent();
            usrPersonCard1.LoadPersonData(personID);
        }
    }
}
