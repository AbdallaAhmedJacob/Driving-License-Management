using System;
using DVLD.Business.Users;

namespace DVLD.Business.Auth
{
    public class clsAuth
    {
        public static clsUser CurrentUser = null;
        public static bool IsLogged = false;

        public static bool Login(string  username, string password)
        {
            CurrentUser = clsUser.GetUserByUserNameAndPassword(username, password);
            if (CurrentUser != null)
            {
                if (CurrentUser.IsActive == true)
                {
                    IsLogged = true;
                    return true;
                }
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
