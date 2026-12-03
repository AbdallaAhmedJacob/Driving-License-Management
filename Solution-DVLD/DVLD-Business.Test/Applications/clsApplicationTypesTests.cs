using System;
using System.Data;

namespace DVLD.Business.Applications
{
    internal static class clsApplicationTypesTests
    {
        public static void GetAllAplications_ReturnAll()
        {
            DataTable dataTable = clsApplicationTypes.GetAllApplicationTypes();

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
    }
}
