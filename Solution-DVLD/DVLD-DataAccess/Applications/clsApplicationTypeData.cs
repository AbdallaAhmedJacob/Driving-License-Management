using static DVLD.DataAccess.Settings.DataAccessSettings;
using System.Data;
using System.Data.SqlClient;

namespace DVLD.DataAccess.Applcations
{
    public static class clsApplicationTypeData
    {
        public static DataTable GetAllApplicationTypes()
        {
            DataTable dtApplicationTypes = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string sqlString = @"SELECT * FROM vwApplicationTypes";
                    using (SqlCommand command = new SqlCommand(sqlString, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dtApplicationTypes.Load(reader);                           
                        }
                    }
                }
            }
            catch
            {

            }

            return dtApplicationTypes;
        }

        public static bool UpdateApplicationType(int applicationTypeID, ref string title, ref decimal fees)
        {
            int result = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string sqlString = @"UPDATE tblApplicationTypes
                                             SET ApplicationTypeTitle = @title,
                                                 ApplicationFees = @fees                                                   
                                             WHERE ApplicationTypeID = @applicationTypeID";

                    using (SqlCommand command = new SqlCommand(sqlString, connection))
                    {
                        command.Parameters.AddWithValue("@applicationTypeID", applicationTypeID);
                        command.Parameters.AddWithValue("@title", title);
                        command.Parameters.AddWithValue("@fees", fees);

                        result = command.ExecuteNonQuery();                        
                    }
                }
            }
            catch
            {

            }

            return result > 0;
        }

    }
}
