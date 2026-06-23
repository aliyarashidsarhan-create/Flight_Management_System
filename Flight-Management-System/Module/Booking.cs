using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Management_System.Module
{
    public  class Booking
    {
        public int bookingId {  get; set; }//system generate
        public int passengerId { get; set; }  // Selected passenger
        public int flightId { get; set; }// Selected flight
        public string seatNumber { get; set; } // System generated
        public string bookingDate { get; set; } // System generated
        public decimal totalPrice { get; set; } // Taken from flight ticketPrice
        public string status { get; set; }//defult 
    }
}
