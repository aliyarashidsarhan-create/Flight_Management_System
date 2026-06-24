using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Management_System.Module
{
    public class Flight
    {
        public int flightId { get; set; }//system generate
        public string flightCode { get; set; } // System generated
        public int aircraftId { get; set; }  // Selected from aircraft list
        public int pilotId { get; set; }// Selected from pilot list
        public string origin { get; set; }//user input
        public int flightDuration { get; set; }      // User input (hours)
        public string destination { get; set; }//user input
        public string departureDate { get; set; }//user input
        public string departureTime { get; set; }//user input
        public decimal ticketPrice { get; set; }//user input
        public int availableSeats { get; set; } // Taken from aircraft totalSeats
        public string status { get; set; }//defult value
    }
}
