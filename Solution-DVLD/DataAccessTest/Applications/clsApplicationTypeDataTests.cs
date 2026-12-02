using System;
using System.Data;

namespace DVLD.DataAccess.Applcations
{
    public static class clsApplicationTypeDataTests
    {
        public static void GetAllApplicationTypes_ReturnAllApplicationTypes()
        {
            DataTable dataTable = clsApplicationTypeData.GetAllApplicationTypes();

            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                for (int j = 0; j < dataTable.Columns.Count; j++)
                {
                    Console.Write(dataTable.Rows[i][j]);
                    Console.Write("\t");
                }
                Console.WriteLine();
            }
        }


        public static void UpdateApplicationType()
        {
            int Id = 1;
            string title = "New Local Driving license Service";
            decimal fees = 15;

            clsApplicationTypeData.UpdateApplicationType(Id, ref title, ref fees);
        }

    }
}
