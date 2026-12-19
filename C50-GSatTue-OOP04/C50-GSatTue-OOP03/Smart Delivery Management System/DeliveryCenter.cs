using C50_GSatTue_OOP03.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public class DeliveryCenter
    {
        #region Fields
        private Shipment[] shipments;
        private const int size = 20;

        private string centerName;
        #endregion

        #region Ctor
        public DeliveryCenter(string centerName)
        {
            shipments = new Shipment[size];
            this.centerName = centerName;
        }
        #endregion

        #region Properties
        public string CenterName => centerName;

        public Driver Driver { get; set; }   // NEW: Aggregation
        #endregion

        #region Indexers
        public Shipment this[int index]
        {
            get
            {
                if (index >= size || index < 0)
                    return default;

                return shipments[index];
            }
            set
            {
                if (index < size && index >= 0)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < size; i++)
                {
                    // FIXED: skip empty slots
                    if (shipments[i] != null &&
                        string.Equals(shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                        return shipments[i];
                }
                return default;
            }
        }
        #endregion

        #region Methods
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < size; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < size; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            bool flag = false;
            for (int i = 0; i < size; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();   // Dynamic binding
                    Console.WriteLine("------------------------------------------");
                    flag = true;
                }
            }

            if (!flag)
                Console.WriteLine("No shipments in this center.");
        }
        #endregion

        public void PrintTrackingStatuses()
        {
            foreach(ITrackable trackable in shipments)
            Console.WriteLine(trackable.GetTrackingStatus());
            
        }

        public void printInsurance()
        {
            foreach(IInsurable insurable in shipments)
                Console.WriteLine(insurable.CalculateInsurance());
        }

    }
}