
using System;
using System.Data;
using DataAccess.Repositories;

namespace Business
{
    public class Types
    {
        public int TypeID { get; set; }
        public string TypeName { get; set; }

        public Types()
        {
            TypeID = -1;
            TypeName = string.Empty;
        }

        private Types(int typeID, string typeName)
        {
            TypeID = typeID;
            TypeName = typeName;
        }

        public static string GetReservationTypeByID(int TypeID)
        {
            if (TypeID <= 0)
                return string.Empty;

            return TypesRepository.GetReservationTypeByID(TypeID);
        }

        public static DataTable GetBookingsByTypeName(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return new DataTable();

            return TypesRepository.GetBookingsByTypeName(typeName);
        }

        public bool AddNewReservationType()
        {
            if (string.IsNullOrWhiteSpace(TypeName))
                return false;

            return TypesRepository.AddNewReservationType(TypeName);
        }
    }
}
