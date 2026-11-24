using DVLD.WinForms.People;
using DVLD.WinForms.Users;
using DVLD.WinForms.UI;
using System;
using System.Windows.Forms;
using DVLD.WinForms.People.Controls;
using DVLD.WinForms.Users.Controls;
using DVLD.Business.Auth;

namespace DVLD.WinForms.Forms
{
    public partial class frmMain : frmBase
    {
        public frmMain()
        {
            InitializeComponent();

            clsUIHelper.ApplyTheme(this);
            InitializeFooter();
        }

        private void InitializeFooter()
        {
            usrLogininfo logininfo = new usrLogininfo();
            logininfo.User = clsAuth.CurrentUser;
            logininfo.Dock = DockStyle.Fill;
            pnlFooter.Controls.Add(logininfo);
        }

        private void OpenConttrolInPanel(Control subctlr)
        {
            if (pnlContent.Controls.Count > 0)
            {
                Control oldControl = pnlContent.Controls[0];
                oldControl.Dispose();
            }

            subctlr.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(subctlr);
            pnlContent.Tag = subctlr;
            subctlr.Show();
        }

        private void menuPeople_Click(object sender, EventArgs e)
        {
            UserControl control = new usrListPeople();
            OpenConttrolInPanel(control);
        }

        private void menuUsers_Click(object sender, EventArgs e)
        {
            UserControl control = new usrListUsers();
            OpenConttrolInPanel(control);
        }
    }
}
