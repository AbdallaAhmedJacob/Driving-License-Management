using System;
using DVLD.Business.Auth;

namespace DVLD.Business.Test.Auth
{
    internal class clsAuthTests
    {
        internal static void Login_SetUserNameAndPassword_ReturnBoolean()
        {
            Console.WriteLine(clsAuth.Login("user4", "1234", out string message));
        }
        internal static void SignOut_ReturnBoolean()
        {
            Console.WriteLine(clsAuth.SignOut());
        }
    }
}
