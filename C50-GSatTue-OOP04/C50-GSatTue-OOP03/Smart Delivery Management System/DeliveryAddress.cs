using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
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
}