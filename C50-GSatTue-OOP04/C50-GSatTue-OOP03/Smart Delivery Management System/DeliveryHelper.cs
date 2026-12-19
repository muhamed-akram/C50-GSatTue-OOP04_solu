using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03.Smart_Delivery_Management_System
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment?.PrintShipment();
        }
    }
}