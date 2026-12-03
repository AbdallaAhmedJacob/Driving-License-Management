using DVLD.DataAccess.Applcations;
using System;
using System.Data;

namespace DVLD.Business.Applications
{
    public class clsApplicationTypes
    {
        public int AplicationID { get; set; }
        public string Title { get; set; }
        public decimal Fees { get; set; }

        public clsApplicationTypes(int aplicationID, string title, decimal fees)
        {
            AplicationID = aplicationID;
            Title = title;
            Fees = fees;
        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();
        }
    }
}
