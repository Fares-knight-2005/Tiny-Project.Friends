
using System;
using System.Data;
using DataAccess.BookingServices;

namespace Business
{
    public class BookingService
    {
        public int BookingID { get; set; }
        public int ServiceID { get; set; }
        public int DetailID { get; set; }
        public decimal Price { get; set; }

        public BookingService()

        {
            BookingID = -1;
            ServiceID = -1;
            DetailID = -1;
            Price = 0;
        }

        private BookingService(
            int bookingID,
            int serviceID,
            int detailID,
            decimal price)
        {
            BookingID = bookingID;
            ServiceID = serviceID;
            DetailID = detailID;
            Price = price;
        }

        public bool AddNewBookingService()
        {
            if (BookingID <= 0 ||
                ServiceID <= 0 ||
                DetailID <= 0 ||
                Price < 0)
                return false;

            int ID = BookingService.AddNewBookingService(
                BookingID, ServiceID, DetailID, Price);

            return ID != -1;
        }

        public bool UpdateBookingService()
        {
            if (BookingID <= 0 ||
                ServiceID <= 0 ||
                DetailID <= 0 ||
                Price < 0)
                return false;

            return BookingService.UpdateBookingService(
                BookingID, ServiceID, DetailID, Price);
        }

        public bool DeleteBookingService()
        {
            if (BookingID <= 0)
                return false;

            return BookingService.DeleteBookingService(BookingID);
        }

        public static DataTable GetAllBookingServices()
        {
            return BookingService.GetAllBookingServices();
        }

        public static bool IsBookingExistByBookingID(int bookingID)
        {
            if (bookingID <= 0)
                return false;

            return BookingService.IsBookingExistByBookingID(bookingID);
        }

        public static BookingService GetBookingServiceByID(
            int bookingID)
        {
            if (bookingID <= 0)
                return null;

            DataTable dt = BookingService.GetBookingServiceByID(bookingID);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new BookingServiceBusiness(
                Convert.ToInt32(row["BookingID"]),
                Convert.ToInt32(row["ServiceID"]),
                Convert.ToInt32(row["DetailID"]),
                Convert.ToDecimal(row["Price"])
            );
        }
    }
}
