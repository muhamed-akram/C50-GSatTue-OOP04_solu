using C50_GSatTue_OOP03.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurane is {shipment.CalculateInsurance()}");
        }
    }
}
