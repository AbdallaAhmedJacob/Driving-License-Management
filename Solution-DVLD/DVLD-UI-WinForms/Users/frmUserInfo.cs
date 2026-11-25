using DVLD.Business.Auth;
using DVLD.Business.Users;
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
    public partial class frmUserInfo : Form
    {
        public frmUserInfo(clsUser user)
        {
            InitializeComponent();

            clsUIHelper.ApplyTheme(this);

            usrPersonCard1.LoadPersonData(user.PersonID);
            usrLogininfo1.User = user;
        }
    }
}
