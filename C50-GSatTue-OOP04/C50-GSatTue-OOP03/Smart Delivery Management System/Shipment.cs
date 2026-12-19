using C50_GSatTue_OOP03.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;


namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System

{
    public abstract class Shipment : ITrackable,IInsurable
    {

        #region compositon
        public struct DeliveryAddress
        {
            #region Fields
            string city = default!;
            string street = default!;
            int buildingNumber;
            #endregion

            #region Ctor
            public DeliveryAddress()
            {

            }

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;

                Street = street;

                BuildingNumber = buildingNumber;
            }
            #endregion

            #region Propetries


            public string City
            {
                get
                {
                    return city;
                }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        city = value;
                }
            }

            public string Street
            {
                get => street;

                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        street = value;
                }
            }

            public int BuildingNumber
            {
                get => buildingNumber;

                set
                {
                    if (value > 0)
                        buildingNumber = value;
                }
            }
            #endregion

            #region Methods
            public string GetFullAddress()
            {
                return $"City : {City}\nStreet : {Street}\nBuilding Number : {BuildingNumber}";
            }
            #endregion
        }
        #endregion

        #region Fields
        private string trackingCode = default!;
        private string description = default!;
        private decimal weight;
        private decimal deliveryFees;
        #endregion

        #region Ctor
        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, "Unknown", "Unknown", 1)
        {
        }

        public Shipment(string trackingCode, string description, decimal weight,
                      decimal deliveryFee, string city, string street, int buildingNumber)
        {
            if (!string.IsNullOrEmpty(trackingCode))
                this.trackingCode = trackingCode;


            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street, buildingNumber);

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

        public abstract decimal EstimatedCost
        {
            get;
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
            if (newWeight > 0)
                Weight = newWeight;

        }

        public void weight_update(decimal newWeight, decimal PacckingWeight)
        {
            if (newWeight > 0 || PacckingWeight > 0)
                Weight = newWeight + PacckingWeight;
        }

        // print method is implemented from last assignment so i just changed from virtual to abstract
        public abstract void PrintShipment();

        public string Status
        {
            set;
            get;
        } = "Ready";
        //i think here other sub classes will inherit this behaviour and we don't need to make every class implement his own behaviour
        public string GetTrackingStatus()
        {
            if (Status == "Delivered")
                return $"Shipment {TrackingCode} has been Delivered.";

            return $"Shipment {TrackingCode} is {Status}.";
        }

        //is this right to make shipment implement interface only? or do you want each class implement?
        //and i made the method here abstarct to force sub classes to imolement thier formula? this right?
        public abstract decimal CalculateInsurance();

        #endregion

    }
}

