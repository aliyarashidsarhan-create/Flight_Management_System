using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flight_Management_System.Module
{
   public class Aircraft
    {
        public int aircraftId {  get; set; }//system generate
        public string model { get; set; }//user input 
        public int totalSeats { get; set; }//user input 
        public bool isOperational { get; set; }//defult


    }
}
