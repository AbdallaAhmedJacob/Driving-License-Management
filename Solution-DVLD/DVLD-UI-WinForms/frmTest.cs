using DVLD.Business.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.WinForms
{
    public partial class frmTest : Form
    {
        public frmTest()
        {
            InitializeComponent();
            usrLogininfo1.User = clsUser.FindUserByID(11);
        }
    }
}
