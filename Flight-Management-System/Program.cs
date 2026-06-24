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

            Console.WriteLine("Enter pilot flight Hours");
            int flightHour = int.Parse(Console.ReadLine());

            int pilotId = context.Pilots.Count + 1;

            context.Pilots.Add(new Pilot
            {
                pilotId = pilotId,
                pilotName=pilotName,
                pilotPhone=pilotPhone,
                licenseNumber=pilotLicense,
                flightHours=flightHour,
                isAvailable=true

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
                                   $"pilotId:{F.pilotId} | origin:{F.origin}| destination:{F.destination}",
                                   $"DepDate:{F.departureDate}|DepTime:{F.departureTime} price:{F.ticketPrice}",
                                   $"available:{F.availableSeats} |status:{F.status}");
            }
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
                    case 3: break;
                    case 4:break;
                    case 5:  break;
                    case 6: break;
                    case 7:  break;
                    case 8: break;
                    case 9:  break;
                    case 10: break;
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

