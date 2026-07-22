using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BTMS.BL;

namespace BTMS.DL
{
    public class BusDL
    {
        private List<Bus> buses;
        private string filePath;
        private int maxBuses;

        public BusDL(string filePath, int maxBuses)
        {
            this.filePath = filePath;
            this.maxBuses = maxBuses;
            buses = new List<Bus>();
            LoadFromFile();
        }

        public List<Bus> Buses
        {
            get { return buses; }
        }

        public int MaxBuses
        {
            get { return maxBuses; }
        }

        public void LoadFromFile()
        {
            buses.Clear();

            if (File.Exists(filePath) == false)
            {
                return;
            }

            StreamReader reader = new StreamReader(filePath);
            string line = reader.ReadLine();

            while (line != null)
            {
                if (line.Trim().Length > 0)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        string no = parts[0];
                        string type = parts[1];

                        int seats = 0;
                        int booked = 0;

                        int.TryParse(parts[2], out seats);
                        string status = parts[3];
                        int.TryParse(parts[4], out booked);

                        Bus b = new Bus(no, type, seats, status, booked);
                        buses.Add(b);
                    }
                }

                line = reader.ReadLine();
            }

            reader.Close();
        }

        public void StoreToFile()
        {
            StreamWriter writer = new StreamWriter(filePath, false);

            for (int i = 0; i < buses.Count; i++)
            {
                Bus b = buses[i];
                string line = b.BusNo + "|" + b.BusType + "|" + b.BusSeats + "|" + b.BusStatus + "|" + b.BookedSeats;
                writer.WriteLine(line);
            }

            writer.Flush();
            writer.Close();
        }
    }
}
