using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BTMS.BL;

namespace BTMS.DL
{
    public class PassengerDL
    {
        private List<Passenger> passengers;
        private string filePath;
        private int maxPassengers;

        public PassengerDL(string filePath, int maxPassengers)
        {
            this.filePath = filePath;
            this.maxPassengers = maxPassengers;
            passengers = new List<Passenger>();
            LoadFromFile();
        }

        public List<Passenger> Passengers
        {
            get { return passengers; }
        }

        public int MaxPassengers
        {
            get { return maxPassengers; }
        }

        public void LoadFromFile()
        {
            passengers.Clear();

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
                    if (parts.Length >= 2)
                    {
                        Passenger p = new Passenger(parts[0], parts[1]);
                        passengers.Add(p);
                    }
                }

                line = reader.ReadLine();
            }

            reader.Close();
        }

        public void StoreToFile()
        {
            StreamWriter writer = new StreamWriter(filePath, false);

            for (int i = 0; i < passengers.Count; i++)
            {
                Passenger p = passengers[i];
                writer.WriteLine(p.Email + "|" + p.Password);
            }

            writer.Flush();
            writer.Close();
        }
    }
}

