using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BTMS.BL
{
    public class Passenger
    {
        private string email;
        private string password;

        public Passenger(string email, string password)
        {
            this.email = email;
            this.password = password;
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
    }
}
