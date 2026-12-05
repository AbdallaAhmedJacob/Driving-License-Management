using DVLD.DataAccess.Applcations;
using System;
using System.Data;

namespace DVLD.Business.Applications
{
    public class clsApplicationType
    {
        public int AplicationID { get; set; }
        public string Title { get; set; }
        public decimal Fees { get; set; }

        public clsApplicationType(int aplicationID, string title, decimal fees)
        {
            AplicationID = aplicationID;
            Title = title;
            Fees = fees;
        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();
        }
        public static clsApplicationType FindApplicationTypeByID(short ID)
        {
            short? id = ID;
            string title ="";
            decimal fees =0;

            if (clsApplicationTypeData.GetApplicationTypeByID(ref id, ref title, ref fees))
            {
                return new clsApplicationType(id.Value, title, fees);
            }
            else
                return null;
        }
        private bool UpdateApplicationType()
        {
            return clsApplicationTypeData.UpdateApplicationType(AplicationID, Title, Fees);
        }

        public bool Save()
        {
            return UpdateApplicationType();
        }
    }
}
