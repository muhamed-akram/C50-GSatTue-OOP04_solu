using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingcode, string description, decimal weight,
                                     decimal deliveryFee, string city, string street, int buildingNumber, string destinationCountry, decimal customFess)
               : base(trackingcode, description, weight, deliveryFee,  city,  street, buildingNumber, destinationCountry, customFess)
        {
        }


        public override void PrintShipment()
        {
            Console.WriteLine("Priority International Shipment");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight}");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee}");
            Console.WriteLine($"EstimatedCost : {this.EstimatedCost}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Custom Fees: {CustomFess}");
        }

        // Sealed method: classes derived from this one cannot override it again.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"PRIORITY customs report for {TrackingCode}: {DestinationCountry}, fee {CustomFess} EGP");
        }
    }
}
