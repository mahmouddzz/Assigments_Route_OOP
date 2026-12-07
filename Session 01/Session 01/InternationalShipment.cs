using Assigments_Route_OOP.Session_01;
using System;
using System.Collections.Generic;
using System.Text;

namespace Session_01.Session_01
{
    internal class InternationalShipment : Shipment 
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                destinationCountry = !string.IsNullOrWhiteSpace(value)
                    ? value
                    : destinationCountry;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                customsFee = value >= 0 ? value : customsFee;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }


    }
}
