using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTMS.BL
{
    public class Bus
    {
        private string busNo;
        private string busType;
        private int busSeats;
        private string busStatus;
        private int bookedSeats;

        public Bus(string busNo, string busType, int busSeats, string busStatus, int bookedSeats)
        {
            this.busNo = busNo;
            this.busType = busType;
            this.busSeats = busSeats;
            this.busStatus = busStatus;
            this.bookedSeats = bookedSeats;
        }
        public string BusNo
        {
            get { return busNo; }
            set { busNo = value; }
        }

        public string BusType
        {
            get { return busType; }
            set { busType = value; }
        }
        public int BusSeats
        {
            get { return busSeats; }
            set { busSeats = value; }
        }
        public string BusStatus
        {
            get { return busStatus; }
            set { busStatus = value; }
        }
        public int BookedSeats
        {
            get { return bookedSeats; }
            set { bookedSeats = value; }
        }
    }
}
