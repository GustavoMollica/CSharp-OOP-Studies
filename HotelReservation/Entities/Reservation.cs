using System;
using System.Collections.Generic;
using System.Text;

namespace HotelReservation.Entities
{
    public class Reservation
    {
        public int RoomNumber { get; private set; }
        public DateOnly CheckInDate { get; private set; }
        public DateOnly CheckOutDate { get; private set; }
        public int DurationForDays => CheckOutDate.Day - CheckInDate.Day;

        public Reservation(int roomNumber, DateOnly checkInDate, DateOnly checkOutDate) 
        { 
            RoomNumber = roomNumber;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
        }

        public void UpdateReservation(DateOnly checkInDate, DateOnly checkOutDate)
        {

        }
    }
}
