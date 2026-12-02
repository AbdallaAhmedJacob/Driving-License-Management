using DVLD.DataAccess.Users;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.DataAccess.Test.PeopleDataAccessTest
{
    public class clsUserDataTest
    {
        internal static void GetAllUsersTest_ReturnAllUsersData()
        {
            DataTable dtUsers = clsUserData.GetAllUsers();

            foreach (DataRow row in dtUsers.Rows)
            {
                for (int i = 0; i < dtUsers.Columns.Count; i++)
                {
                    Console.Write($"{row[i].ToString().Trim()} | ");
                }
                Console.Write("\n");
            }
        }

        internal static bool GetUserByID_SetUserID_ReturnUserData(int ID)
        {
            int userID = ID;
            int personID = -1;
            string userName = "";
            string password = "";
            int permissions = 0;
            bool isActive = false;

            if (clsUserData.GetUserByID(ref userID,
                                        ref personID,
                                        ref userName,
                                        ref password,
                                        ref permissions,
                                        ref isActive))
            {
                Console.WriteLine(userID);
                Console.WriteLine(personID);
                Console.WriteLine(userName);
                Console.WriteLine(password);
                Console.WriteLine(permissions);
                Console.WriteLine(isActive);

                return true;
            }
            else
                return false;
        }

        internal static bool GetUserByUserName_SetUserName_ReturnUserData(string UserName)
        {

            int userID = -1;
            int personID = -1;
            string userName = UserName;
            string password = "";
            int permissions = 0;
            bool isActive = false;

            if (clsUserData.GetUserByUserName(ref userID,
                                              ref personID,
                                              ref userName,
                                              ref password,
                                              ref permissions,
                                              ref isActive))
            {
                Console.WriteLine(userID);
                Console.WriteLine(personID);
                Console.WriteLine(userName);
                Console.WriteLine(password);
                Console.WriteLine(permissions);
                Console.WriteLine(isActive);

                return true;
            }
            else
                return false;
        }


        internal static void AddNewUser_AddUserData_ReturnUserID()
        {
            Console.WriteLine(clsUserData.AddNewUser(4, "user2", "1234", -1, true));
        }

        internal static void UpdateUser_AddUserData_ReturnBoolean()
        {
            //Console.WriteLine(clsUserData.UpdateUser(10, "user89", "123456789", 1, false));
        }

        internal static void DeleteUser_SetUserId_ReturnBoolean()
        {
            Console.WriteLine(clsUserData.DeleteUserByID(5));
        }

        internal static void IsExsitsUserName_SetUserName_ReturnBoolean(string userName)
        {
            Console.WriteLine(clsUserData.IsExistUserName(userName));
        }

    }
}
