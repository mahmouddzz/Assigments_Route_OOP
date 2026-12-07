using Assigments_Route_OOP.Session_01;
using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01.Session_01
{
    internal class ExpressShipment : Shipment
    {
        private decimal Extrafee;

        public decimal ExtraFee
        {
            get { return Extrafee; }
            set
            {
                Extrafee = value >= 0 ? value : Extrafee;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

    }
}
