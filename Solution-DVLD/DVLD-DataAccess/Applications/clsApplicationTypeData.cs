using DVLD.DataAccess.Settings;
using System;
using System.Data;
using System.Data.SqlClient;
using static DVLD.DataAccess.Settings.DataAccessSettings;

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

        public static bool GetApplicationTypeByID(ref short? ID,
                                                  ref string Title,
                                                  ref decimal Fees)
        {
            bool IsFound = false;
            if (ID == null || ID < 1) return IsFound;

            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    string sql = @"SELECT ApplicationTypeID,
                                  ApplicationTypeTitle,
                                  ApplicationFees
                           FROM tblApplicationTypes 
                           WHERE ApplicationTypeID = @ApplicationTypeID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ApplicationTypeID", ID);

                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                            if (reader.Read())
                            {
                                ID = (byte)reader["ApplicationTypeID"];
                                Title = (string)reader["ApplicationTypeTitle"];
                                Fees = (decimal)reader["ApplicationFees"];

                                IsFound = true;
                            }
                    }
                }
            }
            catch (Exception ex)
            {

            }


            return IsFound;
        }


        public static bool UpdateApplicationType(int applicationTypeID, string title, decimal fees)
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
