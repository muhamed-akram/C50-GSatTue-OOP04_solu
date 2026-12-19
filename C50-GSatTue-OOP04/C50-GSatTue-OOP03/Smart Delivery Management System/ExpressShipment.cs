using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public class ExpressShipment : Shipment
    {

        private decimal extraFees;
        public ExpressShipment(string trackingcode, string description, decimal weight,
                                  decimal deliveryFee, string city, string street, int buildingNumber, decimal extrafees)
                                : base(trackingcode, description, weight, deliveryFee,city,street,buildingNumber)
        {
            ExtraFees = extrafees;
        }

        public decimal ExtraFees
        {
            get => extraFees;
            set
            {
                if (value >= 0)
                    extraFees = value;
            }
        }

        //allready done from previous task
        public override decimal EstimatedCost
        {
            get => DeliveryFee + (Weight * 5) + ExtraFees;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee      : {ExtraFees} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }

        public override decimal CalculateInsurance() => EstimatedCost * .08m;
        
    }
}