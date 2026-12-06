using System;
using System.Collections.Generic;
using System.Text;

namespace Assigments_Route_OOP.Session_01
{
    internal struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }    

            private set
            {
                trackingCode = !string.IsNullOrWhiteSpace(value) ? value : trackingCode;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                description = !string.IsNullOrWhiteSpace(value)
                    ? value
                    : description;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                weight = value > 0 ? value : weight;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }

            private set
            {
                deliveryFee = value > 0 ? value : deliveryFee;
            }
        }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        public Shipment(string trackingCode) 
            : this(
                  trackingCode, "UNKOWN" , 1, 50 ,
                  new DeliveryAddress ("main city", "main street", 1)
                  )
        {
            
        }

        public Shipment(
            string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

    }
}
