using DVLD.Business.Users;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Business.Test.PeopleTest
{
    internal class clsUserTest
    {
        internal static void GetAllUsersTest_ReurnAllUsersData()
        {
            DataTable dtUsers = clsUser.GetAllUsers();

            foreach (DataRow row in dtUsers.Rows)
            {
                for (int i = 0; i < dtUsers.Columns.Count; i++)
                {
                    Console.Write($"{row[i].ToString().Trim()} | ");
                }
                Console.Write("\n");
            }
        }

        internal static void FindUsersByID_SetUserID_ReurUserData()
        {
            clsUser user = clsUser.FindUserByID(1);
            if (user == null)
            {
                Console.WriteLine("User Is Not Found");
                return;
            }

            Console.WriteLine(user.Mode.ToString());
            Console.WriteLine(user.PersonID.ToString());
            Console.WriteLine(user.UserName.ToString());
            Console.WriteLine(user.Password.ToString());
            Console.WriteLine(user.Permissions.ToString());
            Console.WriteLine(user.IsActive.ToString());
        }

        internal static void AddNewUser_AddUserData_ReturnUserID()
        {
            clsUser user = new clsUser();
            user.Mode = clsUser.enMode.AddNew;
            user.PersonID = 89;
            user.UserName = "user6";
            user.Password = "1234";
            user.Permissions = -1;
            user.IsActive = true;


            Console.WriteLine(user.Save());
            Console.WriteLine(user.UserID);
        }

        internal static void UpdateUser_SetUserData_ReturnUserBoolean()
        {
            clsUser user = new clsUser();
            user.Mode = clsUser.enMode.Update;
            user.UserID = 12;
            user.PersonID = 89;
            user.UserName = "user009";
            user.Password = "1234";
            user.Permissions = -1;
            user.IsActive = true;

            Console.WriteLine(user.Save());
        }

        internal static void DeleteUser_SetUserID_ReturnBoolean()
        {
            Console.WriteLine(clsUser.Delete(10));
        }
    }
}
