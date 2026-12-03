using DVLD.WinForms.People;
using DVLD.WinForms.Users;
using DVLD.WinForms.UI;
using System;
using System.Windows.Forms;
using DVLD.WinForms.People.Controls;
using DVLD.WinForms.Users.Controls;
using static DVLD.Business.Auth.clsAuth;
using DVLD.WinForms.Applications;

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
            logininfo.User = CurrentUser;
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

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentUser != null)
            {
                Form form = new frmUserInfo(CurrentUser);

                form.ShowDialog();

            }
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SignOut();
            this.Hide();
            this.Close();

            Form form = new frmLogin();
            form.ShowDialog();
        }

        private void chengPasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword form = new frmChangePassword(CurrentUser.UserID);
            form.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new frmApplicationTypes();
            form.ShowDialog();
        }
    }
}
