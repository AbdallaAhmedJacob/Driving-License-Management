
using System;
using System.IO;
using System.Text.RegularExpressions;

namespace DVLD.Shared.Validation
{
    public static class clsUserValidation
    {
        public static bool ValidateUserInfo(int personID,
                                            string username,
                                            string password,
                                            out string errorMessage)
        {
            errorMessage = string.Empty;

            if (personID < 1)
            {
                errorMessage = "Person ID is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                errorMessage = "User Name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Password is required.";
                return false;
            }

            return true;
        }
    }
}
