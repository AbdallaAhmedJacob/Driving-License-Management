using DVLD.Business.Users;
using DVLD.WinForms.UI;
using System;
using System.Windows.Forms;

namespace DVLD.WinForms.Users.Controls
{
    public partial class usrLogininfo : UserControl
    {
        public clsUser User { set; get; }

        public usrLogininfo()
        {
            InitializeComponent();
            clsUIHelper.ApplyTheme(this);
        }

        private void usrLogininfo_Load(object sender, EventArgs e)
        {
            if (User != null)
            {
                lblUserID.Text = User.UserID.ToString();
                lblUserName.Text = User.UserName.ToString();
                lblIsActive.Text = (User.IsActive) ? "YES" : "NO";
            }
        }



    }
}
