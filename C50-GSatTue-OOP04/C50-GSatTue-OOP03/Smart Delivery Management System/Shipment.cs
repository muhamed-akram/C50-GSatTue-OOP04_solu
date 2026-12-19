using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System

{
    public class Shipment
    {
        #region Fields
        private string trackingCode = default!;
        private string description = default!;
        private decimal weight;
        private decimal deliveryFees;
        #endregion

        #region Ctor
        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
        {
        }

        public Shipment(string trackingCode, string description, decimal weight,
                      decimal deliveryFee, DeliveryAddress destination)
        {
            if (!string.IsNullOrEmpty(trackingCode))
                this.trackingCode = trackingCode;


            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;


        }
        #endregion

        #region Properties

        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get => trackingCode;
         
        }

        public string Description
        {
            get => description;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }

        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFees;
            private set
            {
                if (value > 0)
                    deliveryFees = value;
            }

        }

        public virtual decimal EstimatedCost 
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void weight_update(decimal newWeight)
        {
            if(newWeight  > 0)
            Weight = newWeight;

        }

        public void weight_update(decimal newWeight, decimal PacckingWeight)
        {
            if(newWeight > 0 ||  PacckingWeight > 0)
            Weight = newWeight + PacckingWeight;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight}");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee}");
            Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}");
        }
        #endregion

    }
}
