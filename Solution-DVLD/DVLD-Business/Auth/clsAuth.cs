using System;
using DVLD.Business.Users;

namespace DVLD.Business.Auth
{
    public class clsAuth
    {
        public static clsUser CurrentUser = null;
        public static bool IsLogged = false;

        public static bool Login(string  username, string password, out string message)
        {
            CurrentUser = clsUser.GetUserByUserNameAndPassword(username, password);
            if (CurrentUser != null)
            {
                if (CurrentUser.IsActive == true)
                {
                    IsLogged = true;
                    message = string.Empty;
                    return true;
                }
                else
                {
                    message = "Sorry, this account is not active. Contact the admin to activate the account.";
                    return false;
                }
            }
            else
            {
                message = "Sorry, User Name/ Password is incorrect.";
            }
            return false;
        }

        public static bool SignOut()
        {
            IsLogged = false;
            CurrentUser = null;
            return true;
        }
    }
}
