using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                             decimal deliveryFee, string city, string street, int buildingNumber)
        : base(trackingCode, description, weight, deliveryFee,  city,  street,  buildingNumber)
        {

        }
        

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight}");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee}");
            Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}");

        }

        public override decimal CalculateInsurance()
        {
            return 0;
        }
        public override decimal EstimatedCost => 0;
    }
}
