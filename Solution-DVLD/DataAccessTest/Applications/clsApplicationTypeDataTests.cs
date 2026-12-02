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
    

        //public static bool UpdateApplcationType(int applcationTypeID, ref string title, ref decimal fees)
        //{
        //    int result = 0;

        //    try
        //    {
        //        using (SqlConnection connection = new SqlConnection(ConnectionString))
        //        {
        //            string sqlString = @"UPDATE tblApplcationTypes
        //                                     SET Title = @title,
        //                                         Fees = @fees,                                                     
        //                                     WHERE ApplcationTypeID = @applcationTypeID";

        //            using (SqlCommand command = new SqlCommand(sqlString, connection))
        //            {
        //                command.Parameters.AddWithValue("@applcationTypeID", applcationTypeID);
        //                command.Parameters.AddWithValue("@title", title);
        //                command.Parameters.AddWithValue("@fees", fees);

        //                result = command.ExecuteNonQuery();                        
        //            }
        //        }
        //    }
        //    catch
        //    {

        //    }

        //    return result > 0;
        //}

    }
}
