using DVLD.Business.Auth;
using DVLD.WinForms.Forms;
using DVLD.WinForms.UI;
using System;
using System.IO;
using System.Windows.Forms;

namespace DVLD.WinForms
{
    public partial class frmLogin : frmBase
    {
        private string UserName;
        private string Password;
        private static string CurrentDirectory = System.IO.Directory.GetCurrentDirectory();
        private string FilePath = CurrentDirectory + "\\data.txt";

        public frmLogin()
        {
            InitializeComponent();
            clsUIHelper.ApplyTheme(this);
        }

        private void Login()
        {
            UserName = txtUserName.Text;
            Password = txtPassword.Text;

            if (clsAuth.Login(UserName, Password, out string message))
            {
                if (cbRememberMe.Checked)
                {
                    RememberUsernameAndPassword();
                }
                else
                {
                    File.Delete(FilePath);
                }
                this.Hide();

                Form form = new frmMain();
                form.ShowDialog();
                clsAuth.SignOut();
                
                this.Close();
            }
            else
            {
                MessageBox.Show(message);
            }
        }

        private bool RememberUsernameAndPassword()
        {
            try
            {
                if (UserName == "" && File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                    return true;
                }

                string dataToSave = UserName + "#//#" + Password;

                using (StreamWriter writer = new StreamWriter(FilePath))
                {
                    writer.WriteLine(dataToSave);
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public bool GetStoredCredential()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    using (StreamReader reader = new StreamReader(FilePath))
                    {
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                            UserName = result[0];
                            Password = result[1];
                        }
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            GetStoredCredential();
            txtUserName.Text = UserName;
            txtPassword.Text = Password;
            btnLogin.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
