using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BTMS.DL;
using BTMS.UI;

namespace BTMS
{
    class Program
    {
        static void Main(string[] args)
        {
            int MaxBuses = 50;
            int MaxPassengers = 50;

            BusDL busDL = new BusDL("buses.txt", MaxBuses);
            PassengerDL passengerDL = new PassengerDL("passengers.txt", MaxPassengers);

            SystemUI ui = new SystemUI(busDL, passengerDL);
            ui.Start();

            busDL.StoreToFile();
            passengerDL.StoreToFile();
        }
    }
}