using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customFess;
        public InternationalShipment(string trackingcode, string description, decimal weight,
                                  decimal deliveryFee, string city, string street, int buildingNumber, string destinationCountry, decimal customFess)
                                : base(trackingcode, description, weight, deliveryFee,city,street, buildingNumber)
        {
            DestinationCountry = destinationCountry;
            CustomFess = customFess;
        }

        public string DestinationCountry
        {
            get => destinationCountry;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomFess
        {
            get => customFess;

            set
            {
                if (value >= 0)
                    customFess = value;
            }
        }
        //override done
        public override decimal EstimatedCost
        {
            get => DeliveryFee + (Weight * 5) + CustomFess;
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight}");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee}");
            Console.WriteLine($"EstimatedCost : {this.EstimatedCost}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Custom Fees: {CustomFess}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs report for {TrackingCode}: {DestinationCountry}, fee {CustomFess} EGP");
        }

        public override decimal CalculateInsurance() => EstimatedCost * .12m;
    }
}