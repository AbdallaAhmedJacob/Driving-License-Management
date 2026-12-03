using DataAccessTest;
using DVLD.Business.Applications;
using DVLD.Business.Country;
using DVLD.Business.Test.Auth;
using DVLD.Business.Test.PeopleTest;
using System;


namespace DVLD.Business.Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //clsPersonTest.GetAllPeopleTest();
            //clsPersonTest.AddNewPerson_AddPersonData_ReturnPersonID();
            //clsPersonTest.FindPersonByID_SetPersonID_ReturnPersonObject();
            //clsPersonTest.UpdatePerson_EditPersonData_Return1();
            //clsPersonTest.IsExistNationalNo_ReturnBoolean("N009");
            //clsPersonTest.Delete_SetPersonID_ReturnBoolean(512);
            //clsCountryTest.GetAllContris_ReturnAllCountry();
            //clsPersonTest.FindPersonByNationalNo_SetPersonNationalNo_ReturnPersonObject();


            //clsUserTest.AddNewUser_AddUserData_ReturnUserID();
            //clsUserTest.GetAllUsersTest_ReurnAllUsersData();
            //clsUserTest.UpdateUser_SetUserData_ReturnUserBoolean();
            //clsUserTest.FindUsersByID_SetUserID_ReurUserData();
            //clsUserTest.DeleteUser_SetUserID_ReturnBoolean();


            //clsAuthTests.Login_SetUserNameAndPassword_ReturnBoolean();
            //clsAuthTests.SignOut_ReturnBoolean();

            clsApplicationTypesTests.GetAllAplications_ReturnAll();

        }
    }
}
