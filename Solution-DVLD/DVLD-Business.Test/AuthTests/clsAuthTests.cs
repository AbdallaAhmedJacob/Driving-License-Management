using System;
using DVLD.Business.Auth;

namespace DVLD.Business.Test.Auth
{
    internal class clsAuthTests
    {
        internal static void Login_SetUserNameAndPassword_ReturnBoolean()
        {
            Console.WriteLine(clsAuth.Login("user1", "1234"));
        }
    }
}
