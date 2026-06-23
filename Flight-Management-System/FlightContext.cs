using Flight_Management_System.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Management_System
{
    public class FlightContext
    {
        public List<Passenger> passengers {  get; set; }
        public List<Pilot > pilots { get; set; }
        public List<Aircraft> aircrafts { get; set; }
        public List<Booking> bookings { get; set; }
        public List<Flight> flights { get; set; }

    }
}
