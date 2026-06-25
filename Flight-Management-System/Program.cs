using Flight_Management_System.Module;
using System.Security.Cryptography.X509Certificates;

namespace Flight_Management_System
{
    public class Program
    {
        //system storage
        public static FlightContext context = new FlightContext()
        {
            Aircrafts=new List<Aircraft>(),
            Passengers=new List<Passenger>(),
            Bookings=new List<Booking>(),
            Flights=new List<Flight>(),
            Pilots=new List<Pilot>()

        };
        //register Passenger
        //----------------------------------------
        public static void RegisterPassenger()
        {
            Console.WriteLine("\n=== Register New Passenger ===");

            Console.WriteLine("passenger Name");
            string pName=Console.ReadLine();

            Console.WriteLine("passenger Emali");
            string pEmail = Console.ReadLine();

            Console.WriteLine("passenger Phone");
            string pPhone = Console.ReadLine();

            Console.WriteLine("passenger passport Number");
            string pPassport = Console.ReadLine();

            Console.WriteLine("passenger Nationaliity");
            string pNationality = Console.ReadLine();

            int passengerId=context.Passengers.Count+1;

            context.Passengers.Add(new Passenger
            {
                passengerId = passengerId,
                passengerName=pName,
                passengerEmail=pEmail,
                passengerPhone=pPhone,
                passportNumber=pPassport,
                nationality=pNationality

            });
            Console.WriteLine($"Passenger Added Succesfuly with Id:{passengerId}");
        }
        //add Aircraft
        //-------------------------------------
        public static void  AddAircraft()
        {
            Console.WriteLine("\n=== Add an Aircraft ===");

            Console.WriteLine("Enter Aircraft Model");
            string model = Console.ReadLine();

            Console.WriteLine("Enter Aircraft Total seats");
            int totalSeat=int.Parse(Console.ReadLine());

            int aircraftId=context.Aircrafts.Count+1;

            context.Aircrafts.Add(new Aircraft
                {
                aircraftId = aircraftId,
                model=model,
                totalSeats=totalSeat,
                isOperational=true

            });
            Console.WriteLine($"Aircraft Added Succesfuly with Id:{aircraftId}");


        }
        //Register pilot
        //------------------------------------------------
        public static void RegisterPilot()
        {

            Console.WriteLine("\n=== Register Pilot ===");

            Console.WriteLine("Enter pilot Name");
            string pilotName = Console.ReadLine();

            Console.WriteLine("Enter pilot Phone");
            string pilotPhone = Console.ReadLine();

            Console.WriteLine("Enter pilot license Number");
            string pilotLicense = Console.ReadLine();

            
            int pilotId = context.Pilots.Count + 1;

            context.Pilots.Add(new Pilot
            {
                pilotId = pilotId,
                pilotName=pilotName,
                pilotPhone=pilotPhone,
                licenseNumber=pilotLicense,
                flightHours=0,
                isAvailable=false

            });
            Console.WriteLine($"Pilot Added Succesfuly with Id:{pilotId}");
        }
        //view All Flight
        //------------------------------------------------
        public static void ViewAllFlight()
        {
            Console.WriteLine("\n=== All Flights ===");

            foreach(Flight F in context.Flights)
            {
                Console.WriteLine($"FId: {F.flightId }|Fcode :{F.flightCode} | aircraftId :{F.aircraftId}",
                                   $"pilotId:{F.pilotId} | origin:{F.origin}|deuration{F.flightDuration}| destination:{F.destination}",
                                   $"DepDate:{F.departureDate}|DepTime:{F.departureTime} price:{F.ticketPrice}",
                                   $"available:{F.availableSeats} |status:{F.status}");
            }
        }
        //Schedule Flight
        //------------------------------------------------
        public static void ScheduleFlight()
        {
            Console.WriteLine("\n=== Schedule Flight ===");

            //see available Aircraft
            foreach(Aircraft a in context.Aircrafts)
            {
                if(a.isOperational==true)
                {
                    Console.WriteLine($"ID :{a.aircraftId}|{a.model}");
                }
            }

            Console.WriteLine("Enter Aircraft Id");
            int aircraftId=int.Parse(Console.ReadLine());

            bool result=context.Aircrafts.Any(a=> a.aircraftId == aircraftId);
            if (result==false)
            {
                Console.WriteLine("Aircraft not found please insert a correct Id");
                return;
            }
            
            //see available Pilot
            foreach(Pilot p in context.Pilots)
            {
                if(p.isAvailable == true) 
                {
                    Console.WriteLine($"Id:{p.pilotId}|Name:{p.pilotName}");
                }
            }
             //select pilot
              Console.WriteLine("Enter Pilot Id");
              int pilotId=int.Parse(Console.ReadLine());

            bool selectPilot=context.Pilots.Any(p=>p.pilotId == pilotId);
            if(selectPilot==false) {
                Console.WriteLine("Pilot not found please insert a correct Id");
                return;
                    }
            // flight details
            Console.WriteLine(" Departure airport city ");
            string origin=Console.ReadLine();

            Console.Write("Flight Duration (hours): ");
            int duration = int.Parse(Console.ReadLine());

            Console.WriteLine(" Arrival airport city  ");
            string destination = Console.ReadLine();

            Console.WriteLine(" Scheduled departure date (e.g. 2026-07-10): ");
            string departDate = Console.ReadLine();

            Console.WriteLine("  Scheduled departure time (e.g. 10:00 AM):  ");
            string departTime = Console.ReadLine();

            Console.WriteLine("  ticket Price ");
            decimal price =Convert.ToDecimal(Console.ReadLine());

            //search for select Airaft
            Aircraft selectAircraft=context.Aircrafts.FirstOrDefault(a=>a.aircraftId == aircraftId);

            //flight id
            int flightId = context.Flights.Count + 1;

            //add flight
            context.Flights.Add(new Flight
            {
                flightId = flightId,
                flightCode="Fl-"+flightId,
                aircraftId=aircraftId,
                pilotId=pilotId,
                origin=origin,
                flightDuration=duration,
                destination=destination,
                departureDate=departDate,
                departureTime=departTime,
                ticketPrice=price,
                availableSeats=selectAircraft.totalSeats,
                status="Scheduled"
            }
                );
            Console.WriteLine("Flight Schedule Succesfully");

        }
        // Book a Flight
        //------------------------------------------------
        public static void BookFlight()
        {
            Console.WriteLine("\n=== Book a Flight ===");
           
            Console.WriteLine("Enter Passenger Id");
            int passengerId=int.Parse(Console.ReadLine());

            Console.WriteLine("Select Destination");
            string destination=Console.ReadLine();

            //search for flight
            List<Flight> flights = context.Flights
                .Where(f=>f.destination==destination && f.availableSeats>0 && f.status== "ScheduleFlight()")
                .ToList();

            //show flight
            Console.WriteLine("Available flight");
            foreach(Flight f in flights)
            {
                Console.WriteLine($"FlightId :{f.flightId} code:{f.flightCode} departure:{f.departureDate}");
             }
            Console.WriteLine("Enter Flight Id");
            int flightId = int.Parse(Console.ReadLine());

            //get flight
            Flight selectFlight=context.Flights.FirstOrDefault(f => f.flightId == flightId);
          

            int bookingId = context.Bookings.Count + 1;

            string seatNum = (selectFlight.availableSeats) + "A";

            //add new booking
            context.Bookings.Add(new Booking
                {
                bookingId=bookingId,
                passengerId=passengerId,
                flightId=flightId,
                seatNumber=seatNum,
                bookingDate=selectFlight.departureDate,
                totalPrice=selectFlight.ticketPrice,
                status="Confirmed"

            });
            selectFlight.availableSeats--;
            Console.WriteLine($"Flight book successfuly flightId{selectFlight.flightId} |date{selectFlight.departureDate}|Time{selectFlight.departureTime}");
        }


        //  Cancel a Booking
        //------------------------------------------------
        public static void CancelBooking()
        {
            Console.WriteLine("\n=== Cancel Booking ===");

            Console.WriteLine("Enter Booking Id");
            int bookingId=int.Parse(Console.ReadLine());

            Booking selectBooking=context.Bookings.FirstOrDefault(b=>b.bookingId == bookingId);
            if (selectBooking == null)
            {
                Console.WriteLine("Booking not found.");
                return;
            }
            Flight flight=context.Flights
                .FirstOrDefault(f=>f.flightId == selectBooking.bookingId);

            selectBooking.status ="Cancelled";
            flight.availableSeats++;

            Console.WriteLine($"Booking {bookingId} has been Cancelled The seat is Available ");
        }
        // Depart a Flight
        //------------------------------------------------
        public static void DepartFlight()
        {
            Console.WriteLine("\n=== Depart Flight ===");

            Console.WriteLine("Enter Flight id");
            int flightId=int.Parse(Console.ReadLine());

            //serch flight
            Flight flight=context.Flights
                .FirstOrDefault(f=>f.flightId == flightId);

            //change status
            flight.status = "Departed";

            //search for pilot
            Pilot pilot=context.Pilots.FirstOrDefault(p=>p.pilotId==flight.pilotId);

            pilot.flightHours+=flight.flightDuration;

            Console.WriteLine("flight Depart ");
        }

        // Cancel a Flight
        //------------------------------------------------
        public static void CancelFlight()
        {
            Console.WriteLine("\n=== Cancel Flight ===");

            Console.WriteLine("Enter Flight Id");
            int flightId=int.Parse(Console.ReadLine());

            //serch flight
            Flight flight = context.Flights.FirstOrDefault
                (f => f.flightId == flightId);
            
            if (flight == null)
            {
                Console.WriteLine("Flight not found.");
                return;
            }
            //change status
            flight.status = "Cancelled";

            //serch for booking
            List<Booking> bookings = context.Bookings
                .Where(b => b.flightId == flightId).ToList();
            //cancell all booking
            foreach (Booking b in bookings)
            {
                b.status = "Cancelled";
            }
            //serch for pilot
            Pilot pilot = context.Pilots.FirstOrDefault
                (p => p.pilotId == flight.pilotId);
            
            //make pilot available
            pilot.isAvailable = true;

            Console.WriteLine($"Number of Cancelled Bookings: {bookings.Count}");

        }
        //  Passenger Booking History
        //------------------------------------------------
        public static void PassengerBookingHistory()
        {
            Console.WriteLine("\n=== Passenger Booking History ===");

            Console.WriteLine("Enter Passenger Id");
            int PassengerId = int.Parse(Console.ReadLine());

            //serch for bookings
            List<Booking>bookings=context.Bookings
                .Where(b=> b.passengerId == PassengerId).ToList();

            decimal total = 0;
            //all booking

            foreach (Booking b in bookings)
            {
                //srech for flight
                Flight flight = context.Flights.FirstOrDefault(f => f.flightId == b.flightId);
                //display booking
                Console.WriteLine($"FligtCode:{flight.flightCode}| origin:{flight.origin}|" +
                    $"Destination:{flight.destination}|set:{b.seatNumber}|price{b.totalPrice}" +
                    $"status:{flight.status}");

                //check status 
                if (b.status == "Confirmed")
                {
                    total += b.totalPrice;
                }

            }
         
           

            //print total spent
            Console.WriteLine($"TotalSpent{total}");
        }
        // Flight Revenue & Load Factor Report
        //------------------------------------------------
        public static void FlightRevenueAndLoadFactorReport()
        {

        }
        static void Main(string[] args)
        {
            bool exit=false;
            while(exit==false)
            {

                Console.WriteLine(" Flight Management System");
                Console.WriteLine("========================================");
                Console.WriteLine(" 1  - Register a Passenger");
                Console.WriteLine(" 2  -  Add an Aircraft");
                Console.WriteLine(" 3  -  Register a Pilot");
                Console.WriteLine(" 4  - View All Flights");
                Console.WriteLine(" 5  -  Schedule a Flight");
                Console.WriteLine(" 6  - Book a Flight");
                Console.WriteLine(" 7  -  Cancel a Booking");
                Console.WriteLine(" 8  -  Depart a Flight");
                Console.WriteLine(" 9  - Cancel a Flight");
                Console.WriteLine(" 10 - Passenger Booking History");
                Console.WriteLine(" 11 - Flight Revenue & Load Factor Report");
                Console.WriteLine(" 0  - Exit");
                Console.WriteLine("========================================");
                Console.Write("Select option: ");

                int option =int.Parse(Console.ReadLine());
                switch (option)
                {
                    case 1: RegisterPassenger();  break;
                    case 2: AddAircraft(); break;
                    case 3: RegisterPilot(); break;
                    case 4: ViewAllFlight(); break;
                    case 5: ScheduleFlight(); break;
                    case 6: BookFlight(); break;
                    case 7: CancelBooking(); break;
                    case 8: DepartFlight(); break;
                    case 9: CancelFlight(); break;
                    case 10: PassengerBookingHistory(); break;
                    case 11: FlightRevenueAndLoadFactorReport(); break;
                    case 0: exit = true; break;
                    default: Console.WriteLine("Invalid option. Please try again."); break;

                }
                if(!exit)
                {
                    Console.WriteLine("\nPress Any Key to continue ..");
                    Console.ReadKey();
                    Console.Clear();
                }
           }
            Console.WriteLine("GoodBye!");
}
}
}

