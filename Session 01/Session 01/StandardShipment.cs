using Assigments_Route_OOP.Session_01;
using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01.Session_01
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment

           (string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {  
        }
    }
}
