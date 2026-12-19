using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public class Driver
    {
        public int DriverId { get; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
