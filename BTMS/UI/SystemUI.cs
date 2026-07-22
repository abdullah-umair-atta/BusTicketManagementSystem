using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using BTMS.DL;
using BTMS.BL;

namespace BTMS.UI
{
    public class SystemUI
    {
        private BusDL busDL;
        private PassengerDL passengerDL;

        private string managerEmail;
        private string managerPassword;

        public SystemUI(BusDL busDL, PassengerDL passengerDL)
        {
            this.busDL = busDL;
            this.passengerDL = passengerDL;

            managerEmail = "manager@btms.com";
            managerPassword = "manager@123";
        }

        public void Start()
        {
            char choice;
            while (true)
            {
                Console.Clear();
                header();
                Console.WriteLine("1. Login as Admin");
                Console.WriteLine("2. Login as Manager");
                Console.WriteLine("3. Login as Passenger");
                Console.WriteLine("4. Exit");
                Console.Write("Choice: ");

                string input = Console.ReadLine();
                if (input.Length == 0) return;
                choice = input[0];

                if (choice == '1')
                {
                    Console.Clear(); header();
                    adminEmailid();
                    Console.Clear(); header();
                    adminPassword();
                    adminMenu();
                }
                else if (choice == '2')
                {
                    Console.Clear();
                    header();
                    if (managerLogin())
                    {
                        managerMenu();
                    }
                }
                else if (choice == '3')
                {
                    while (true)
                    {
                        char pchoice;
                        Console.Clear();
                        header();
                        Console.WriteLine("1. Signup");
                        Console.WriteLine("2. Login");
                        Console.WriteLine("3. Back");
                        Console.Write("Choice: ");

                        string pin = Console.ReadLine();
                        if (pin.Length == 0) return;
                        pchoice = pin[0];

                        if (pchoice == '1')
                        {
                            Console.Clear();
                            header();
                            passengerSignup();
                            passengerMenu();
                        }
                        else if (pchoice == '2')
                        {
                            Console.Clear();
                            header();
                            if (passengerLogin())
                            {
                                passengerMenu();
                            }
                        }
                        else if (pchoice == '3')
                        {
                            break;
                        }
                    }                   
                }
                else if(choice == '4') 
                {
                    break; 
                }
            }
        }

        private void adminMenu()
        {
            char ch;
            while (true)
            {
                Console.Clear(); header();
                Console.WriteLine("--- ADMIN MENU ---");
                Console.WriteLine("1. Manage Buses");
                Console.WriteLine("2. Logout");
                Console.Write("Choice: ");

                string input = Console.ReadLine();
                if (input.Length == 0) continue;
                ch = input[0];

                if (ch == '1') manageBuses();
                else if (ch == '2') break;
            }
        }

        private void manageBuses()
        {
            char ch;
            while (true)
            {
                Console.Clear();
                header();
                Console.WriteLine("--- MANAGE BUSES ---");
                Console.WriteLine("1. Add Bus");
                Console.WriteLine("2. Update Bus");
                Console.WriteLine("3. Delete Bus");
                Console.WriteLine("4. Show Buses");
                Console.WriteLine("5. Change Bus Status");
                Console.WriteLine("6. Back");
                Console.Write("Choice: ");

                string input = Console.ReadLine();
                if (input.Length == 0) continue;
                ch = input[0];

                if (ch == '1') addBus();
                else if (ch == '2') updateBus();
                else if (ch == '3') deleteBus();
                else if (ch == '4') showBus();
                else if (ch == '5') changeBusStatus();
                else if (ch == '6') break;
            }
        }

        private void addBus()
        {
            char choice;

            while (busDL.Buses.Count < busDL.MaxBuses)
            {
                Console.Clear();
                header();
                Console.WriteLine("--- ADD NEW BUS ---");
                Console.Write("Bus Number: ");
                string no = Console.ReadLine();

                Console.Write("Bus Type: ");
                string type = Console.ReadLine();

                Console.Write("Seats: ");
                int seats = 0;
                int.TryParse(Console.ReadLine(), out seats);

                Bus b = new Bus(no, type, seats, "Active", 0);
                busDL.Buses.Add(b);

                Console.WriteLine();
                Console.WriteLine("Bus Added Successfully!");

                if (busDL.Buses.Count >= busDL.MaxBuses)
                {
                    Console.WriteLine("Bus limit reached!");
                    Thread.Sleep(2000);
                    break;
                }

                Console.Write("\nDo you want to add another bus? (Y/N): ");
                string input = Console.ReadLine();
                if (input.Length == 0) break;
                choice = input[0];

                if (choice != 'Y' && choice != 'y')
                {
                    break;
                }
            }
        }

        private void showBus()
        {
            if (busDL.Buses.Count == 0)
            {
                Console.WriteLine("No buses available");
                Thread.Sleep(2000);
                return;
            }

            Console.WriteLine("No\tNumber\tType\tSeats");
            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                Bus b = busDL.Buses[i];
                Console.WriteLine((i + 1) + "\t" + b.BusNo + "\t" + b.BusType + "\t" + b.BusSeats);
            }

            Console.Write("Press Enter...");
            Console.ReadLine();
        }

        private void updateBus()
        {
            Console.Write("Enter Bus Number: ");
            string search = Console.ReadLine();

            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BusNo == search)
                {
                    Console.Write("New Type: ");
                    busDL.Buses[i].BusType = Console.ReadLine();

                    Console.Write("New Seats: ");
                    int seats = 0;
                    int.TryParse(Console.ReadLine(), out seats);
                    busDL.Buses[i].BusSeats = seats;

                    Console.WriteLine("Updated!");
                    Thread.Sleep(2000);
                    return;
                }
            }

            Console.WriteLine("Bus not found");
            Thread.Sleep(2000);
        }

        private void deleteBus()
        {
            Console.Write("Enter Bus Number: ");
            string search = Console.ReadLine();

            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BusNo == search)
                {
                    busDL.Buses.RemoveAt(i);
                    Console.WriteLine("Bus Deleted");
                    Thread.Sleep(2000);
                    return;
                }
            }

            Console.WriteLine("Bus not found");
            Thread.Sleep(2000);
        }

        private void changeBusStatus()
        {
            Console.Write("Enter Bus Number: ");
            string search = Console.ReadLine();

            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BusNo == search)
                {
                    Console.WriteLine("Current Status: " + busDL.Buses[i].BusStatus);
                    Console.Write("Enter New Status (Active/Inactive): ");
                    busDL.Buses[i].BusStatus = Console.ReadLine();
                    Console.WriteLine("Status Updated!");
                    Thread.Sleep(2000);
                    return;
                }
            }

            Console.WriteLine("Bus not found!");
            Thread.Sleep(2000);
        }

        private void viewActiveBuses()
        {
            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BusStatus == "Active")
                {
                    Bus b = busDL.Buses[i];
                    Console.WriteLine(b.BusNo + " " + b.BusType + " Seats:" + b.BusSeats);
                }
            }
            Console.ReadLine();
        }

        private void searchBus()
        {
            Console.Write("Enter Bus Number: ");
            string search = Console.ReadLine();

            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BusNo == search)
                {
                    Console.WriteLine("Found!");
                    Console.WriteLine("Type: " + busDL.Buses[i].BusType);
                    Console.WriteLine("Seats: " + busDL.Buses[i].BusSeats);
                    Console.ReadLine();
                    return;
                }
            }

            Console.WriteLine("Bus not found");
            Thread.Sleep(2000);
        }

        private void viewSeats()
        {
            Console.Write("Enter Bus Number: ");
            string search = Console.ReadLine();

            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BusNo == search)
                {
                    Console.WriteLine("Total Seats: " + busDL.Buses[i].BusSeats);
                    Console.ReadLine();
                    return;
                }
            }
        }

        private void viewAvailableBuses()
        {
            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                Bus b = busDL.Buses[i];
                int available = b.BusSeats - b.BookedSeats;
                Console.WriteLine(b.BusNo + " Available Seats: " + available);
            }
            Console.ReadLine();
        }

        private void bookSeat()
        {
            Console.Write("Enter Bus Number: ");
            string search = Console.ReadLine();

            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BusNo == search)
                {
                    if (busDL.Buses[i].BookedSeats < busDL.Buses[i].BusSeats)
                    {
                        busDL.Buses[i].BookedSeats = busDL.Buses[i].BookedSeats + 1;
                        Console.WriteLine("Seat booked successfully!");
                    }
                    else
                    {
                        Console.WriteLine("No seats available!");
                        Thread.Sleep(2000);
                    }
                    return;
                }
            }
        }

        private void cancelBooking()
        {
            Console.Write("Enter Bus Number: ");
            string search = Console.ReadLine();

            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BusNo == search && busDL.Buses[i].BookedSeats > 0)
                {
                    busDL.Buses[i].BookedSeats = busDL.Buses[i].BookedSeats - 1;
                    Console.WriteLine("Booking cancelled!");
                    Thread.Sleep(2000);
                    return;
                }
            }
        }

        private void viewBookings()
        {
            for (int i = 0; i < busDL.Buses.Count; i++)
            {
                if (busDL.Buses[i].BookedSeats > 0)
                {
                    Console.WriteLine(busDL.Buses[i].BusNo + " Booked Seats: " + busDL.Buses[i].BookedSeats);
                }
            }
            Console.ReadLine();
        }

        private void managerMenu()
        {
            char ch;
            while (true)
            {
                Console.Clear();
                header();
                Console.WriteLine("--- MANAGER MENU ---");
                Console.WriteLine("1. View All Buses");
                Console.WriteLine("2. View Active Buses");
                Console.WriteLine("3. Search Bus");
                Console.WriteLine("4. View Seats");
                Console.WriteLine("5. Logout");
                Console.Write("Choice: ");

                string input = Console.ReadLine();
                if (input.Length == 0) continue;
                ch = input[0];

                if (ch == '1') showBus();
                else if (ch == '2') viewActiveBuses();
                else if (ch == '3') searchBus();
                else if (ch == '4') viewSeats();
                else if (ch == '5') break;
            }
        }

        private void passengerMenu()
        {
            char ch;
            while (true)
            {
                Console.Clear();
                header();
                Console.WriteLine("--- PASSENGER MENU ---");
                Console.WriteLine("1. View Available Buses");
                Console.WriteLine("2. Search Bus");
                Console.WriteLine("3. Book Seat");
                Console.WriteLine("4. Cancel Booking");
                Console.WriteLine("5. View Bookings");
                Console.WriteLine("6. Logout");
                Console.Write("Choice: ");

                string input = Console.ReadLine();
                if (input.Length == 0) continue;
                ch = input[0];

                if (ch == '1') viewAvailableBuses();
                else if (ch == '2') searchBus();
                else if (ch == '3') bookSeat();
                else if (ch == '4') cancelBooking();
                else if (ch == '5') viewBookings();
                else if (ch == '6') break;
            }
        }

        private void adminEmailid()
        {
            string adminEmail;
            bool hasAt, hasDot;

            while (true)
            {
                hasAt = false;
                hasDot = false;

                Console.WriteLine(" -------- Login using your credentials -------");
                Console.Write("Enter your email: ");
                adminEmail = Console.ReadLine();

                for (int i = 0; i < adminEmail.Length; i++)
                {
                    if (adminEmail[i] == '@') hasAt = true;
                    if (adminEmail[i] == '.') hasDot = true;
                }

                if (hasAt == true && hasDot == true && adminEmail[0] != '@' && adminEmail[adminEmail.Length - 1] != '.')
                {
                    Console.Write("Valid Email :");
                    for (int i = 0; i < 3; i++)
                    {
                        Console.Write(")");
                        Thread.Sleep(500);
                    }
                    Console.WriteLine();
                    break;
                }
                else
                {
                    Console.Write("Invalid Email. Please try again");
                    for (int i = 0; i < 3; i++)
                    {
                        Console.Write(".");
                        Thread.Sleep(500);
                    }
                    Console.Clear();
                    header();
                }
            }
        }

        private void adminPassword()
        {
            string adminPass;
            bool hasDigit, hasSpecial;

            while (true)
            {
                hasSpecial = false;
                hasDigit = false;

                Console.WriteLine(" -------- Login using your credentials -------");
                Console.Write("Enter password: ");
                adminPass = Console.ReadLine();

                for (int i = 0; i < adminPass.Length; i++)
                {
                    if (adminPass[i] == '@' || adminPass[i] == '!' || adminPass[i] == '#' || adminPass[i] == '&' || adminPass[i] == '$')
                        hasSpecial = true;

                    if (adminPass[i] >= '0' && adminPass[i] <= '9')
                        hasDigit = true;
                }

                if (hasDigit && hasSpecial)
                {
                    Console.Write("Login Successful");
                    for (int i = 0; i < 3; i++)
                    {
                        Console.Write("!");
                        Thread.Sleep(500);
                    }
                    Console.WriteLine();
                    break;
                }
                else
                {
                    Console.Write("Invalid Password");
                    for (int i = 0; i < 3; i++)
                    {
                        Console.Write(".");
                        Thread.Sleep(500);
                    }
                    Console.Clear();
                    header();
                }
            }
        }

        private bool validEmail(string email)
        {
            bool hasAt = false;
            bool hasDot = false;

            if (email.Length == 0) return false;

            if (email[0] == '@' || email[email.Length - 1] == '.')
                return false;

            for (int i = 0; i < email.Length; i++)
            {
                if (email[i] == '@') hasAt = true;
                if (email[i] == '.') hasDot = true;
            }

            if (hasAt && hasDot) return true;
            return false;
        }

        private bool validPassword(string pass)
        {
            bool hasDigit = false;
            bool hasSpecial = false;

            for (int i = 0; i < pass.Length; i++)
            {
                if (pass[i] >= '0' && pass[i] <= '9')
                    hasDigit = true;

                if (pass[i] == '@' || pass[i] == '!' || pass[i] == '#' || pass[i] == '$' || pass[i] == '&')
                    hasSpecial = true;
            }

            if (hasDigit && hasSpecial) return true;
            return false;
        }

        private void passengerSignup()
        {
            string email;
            string pass;

            if (passengerDL.Passengers.Count >= passengerDL.MaxPassengers)
            {
                Console.WriteLine("Passenger limit reached!");
                Thread.Sleep(2000);
                return;
            }

            while (true)
            {
                Console.Write("Enter Email: ");
                email = Console.ReadLine();

                if (validEmail(email) == false)
                {
                    Console.WriteLine("Invalid Email Format!");
                    continue;
                }

                bool exists = false;
                for (int i = 0; i < passengerDL.Passengers.Count; i++)
                {
                    if (passengerDL.Passengers[i].Email == email)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    Console.WriteLine("Email already registered!");
                    continue;
                }

                break;
            }

            while (true)
            {
                Console.Write("Enter Password: ");
                pass = Console.ReadLine();

                if (validPassword(pass) == false)
                {
                    Console.WriteLine("Password must contain digit & special character!");
                    continue;
                }
                break;
            }

            Passenger p = new Passenger(email, pass);
            passengerDL.Passengers.Add(p);

            Console.WriteLine("Signup Successful!");
            Thread.Sleep(2000);
        }

        private bool passengerLogin()
        {
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Password: ");
            string pass = Console.ReadLine();

            for (int i = 0; i < passengerDL.Passengers.Count; i++)
            {
                if (passengerDL.Passengers[i].Email == email && passengerDL.Passengers[i].Password == pass)
                {
                    Console.WriteLine("Login Successful!");
                    Thread.Sleep(1000);
                    return true;
                }
            }

            Console.WriteLine("Invalid Email or Password!");
            Thread.Sleep(2000);
            return false;
        }

        private bool managerLogin()
        {
            string email;
            string pass;
            int attempts = 3;

            while (attempts > 0)
            {
                Console.Write("Enter Manager Email: ");
                email = Console.ReadLine();

                if (validEmail(email) == false)
                {
                    Console.WriteLine("Invalid Email Format!");
                    attempts = attempts - 1;
                    continue;
                }

                Console.Write("Enter Password: ");
                pass = Console.ReadLine();

                if (email == managerEmail && pass == managerPassword)
                {
                    Console.WriteLine("Manager Login Successful!");
                    Thread.Sleep(1000);
                    return true;
                }
                else
                {
                    Console.WriteLine("Incorrect Email or Password!");
                    attempts = attempts - 1;
                    Console.WriteLine("Attempts left: " + attempts);
                }
            }

            Console.WriteLine("Too many failed attempts. Access denied!");
            Thread.Sleep(2000);
            return false;
        }

        private void header()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("####################################################################################################################################################");
            Console.WriteLine("#                                                                                                                                                  #");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("#                                                         == BUS TICKETS MANAGEMENT SYSTEM ==                                                      #");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("#                                                                                                                                                  #");
            Console.WriteLine("####################################################################################################################################################");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("#                                                      :---- FAST  EASY  SECURE BUS BOOKING ----:                                                   #");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("####################################################################################################################################################");

            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Loading Bus Tickets System");
            for (int i = 0; i < 3; i++)
            {
                Console.Write(".");
                Thread.Sleep(500);
            }
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("System Ready!");
            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine();
        }
    }
}