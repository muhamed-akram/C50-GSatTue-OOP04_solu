using System;
using System.Collections.Generic;
using System.Text;
using C50_GSatTue_OOP03.Interfaces;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public class StandardShipment : Shipment 
    {
        public StandardShipment(string trackingcode, string description, decimal weight,
                                  decimal deliveryFee, string city, string street, int buildingNumber)
                                : base(trackingcode, description, weight, deliveryFee, city, street, buildingNumber)
        {

        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight}");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee}");
            Console.WriteLine($"EstimatedCost : {this.EstimatedCost}");
        }
        public override decimal CalculateInsurance() => EstimatedCost * .05m;        
    }
}
